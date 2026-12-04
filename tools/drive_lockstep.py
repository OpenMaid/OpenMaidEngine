#!/usr/bin/env python3
"""Drive native AGE and the port in lockstep and compare them: the P4 sweep's tool.

Both targets are started first with ``drive.py <target> start``; this tool connects to the two sessions and sends the
same steps to both at once, one thread a target, then compares where each VM is and what each screen shows.

    py -3.11 -X utf8 tools/drive_lockstep.py --game ID do STEP...
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID cmp NAME [--ignore X0,Y0,X1,Y1]...
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID act NAME STEP... [--ignore ...]
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID run N --tag TAG [--ignore ...] [--stop-diff PIXELS]
                                                                  [--through SCRIPT,...] [--settle S]
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID scout N [--target port] [--through SCRIPT,...] [--shots TAG]
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID shift NAME X0 Y0 X1 Y1 [--radius R]
    py -3.11 -X utf8 tools/drive_lockstep.py --game ID sync SLOT --native-sandbox A --port-sandbox B

``cmp`` shoots both canvases into ``build/games/<game>/drive/lockstep/NAME-native.png`` and ``NAME-port.png`` and
prints the two VM stacks, whether the positions match, and the pixels whose largest channel difference is over 8
(``over8``) with their bounding box; ``--ignore`` boxes are left out of the count (a wisp, a wait icon). A position
matches when the top frames are in the same script and the port is 0 to 3 words past native's (at a text wait both
read the instruction past the wait; an idle loop reads where each target was when asked), or when both wait in the
same script and the port waits on a menu. A diff over 8 writes ``NAME-diff.png``, the difference times eight.

``run`` pages through text in lockstep: settle both, compare (``TAG-NNN``), click the profile's advance point on both,
until N pages, a position that does not match, more than ``--stop-diff`` pixels over (after one more look 10 s later),
or a port wait that is not a text wait: a menu, or the field, which the sweep then drives by hand. A port wait in a
transition, a movie or a sleep is waited out (10 s at a time, 3 min at most) and compared again. A menu wait whose top
script is listed in ``--through`` (a message box such as MES) is clicked through like a page.

``scout`` clicks one target's advance point whenever it waits for text and prints each change of the stack, until N
clicks or a menu wait outside ``--through``: it finds a route on the port before the two are driven together.

``shift`` finds the offset between the two shots of NAME inside a box (a camera that drifted by a few pixels).
``sync`` copies native's ``SAVEnn.DAT`` and ``.STH`` into the port's sandbox, to resynchronise a drifted run: load the
slot on both afterwards. Full usage: docs/tools-reference.md ("Game driver", "Lockstep").
"""
from __future__ import annotations

import argparse
import shutil
import sys
import threading
import time
from pathlib import Path
from typing import Any, Callable

sys.path.insert(0, str(Path(__file__).resolve().parent))
import paths  # noqa: E402  (reads --game from argv)
import drive_core as core  # noqa: E402
from drive_core import DriveError  # noqa: E402

TARGETS = ("native", "port")
OVER = 8                    # a channel difference above this counts a pixel as differing
TEXT_WAIT = "input"
PASSING_WAITS = ("transition", "movie", "sleep")


class Side:
    """One target's session: a client and an executor over it."""

    def __init__(self, target: str) -> None:
        self.target = target
        self.client = core.connect(target)
        self.executor = core.Executor(self.client, core.load_profile(), core.drive_root(target) / "shots")

    def close(self) -> None:
        self.client.close()

    def run(self, steps: list[core.Step]) -> list[dict[str, Any]]:
        results: list[dict[str, Any]] = []
        self.executor.run(steps, results.append)
        return results

    def state(self) -> dict[str, Any]:
        return self.client.call("state")

    def shot(self, path: Path) -> None:
        path.parent.mkdir(parents=True, exist_ok=True)
        self.client.call("shot", path=str(path.resolve()))


def in_parallel(sides: list[Side], work: Callable[[Side], Any]) -> list[Any]:
    """Run ``work`` on every side at once; re-raise the first error after all have finished."""
    results: list[Any] = [None] * len(sides)
    errors: list[BaseException | None] = [None] * len(sides)

    def body(index: int) -> None:
        try:
            results[index] = work(sides[index])
        except BaseException as error:  # noqa: BLE001  (reported after the join)
            errors[index] = error

    threads = [threading.Thread(target=body, args=(i,)) for i in range(len(sides))]
    for thread in threads:
        thread.start()
    for thread in threads:
        thread.join()
    for error in errors:
        if error is not None:
            raise error
    return results


def lockstep_dir() -> Path:
    return core.drive_root("port").parent / "lockstep"


def parse_box(text: str) -> tuple[int, int, int, int]:
    parts = [int(part) for part in text.replace(" ", "").split(",")]
    if len(parts) != 4:
        raise DriveError(f"a box is X0,Y0,X1,Y1, not {text!r}")
    return parts[0], parts[1], parts[2], parts[3]


def main_chain(state: dict[str, Any]) -> list[dict[str, Any]]:
    """The VM's frames up to the first empty record. Native AGE runs its preloaded draw scripts in high records (4.72's
    SYSTEM4 puts four in records 28 to 31), so a state read while one draws holds the empty records between the main
    chain and the draw script; they and the draw script are no part of where the game is."""
    frames = state.get("frames") or []
    for index, frame in enumerate(frames):
        if str(frame.get("script", "")).startswith("#"):
            return frames[:index]
    return frames


def describe(state: dict[str, Any]) -> str:
    """The main chain, with a draw script that was running when the state was read named after it."""
    frames = state.get("frames") or []
    chain = main_chain(state)
    if len(chain) == len(frames):
        return core.describe_stack(state)
    drawing = [frame for frame in frames[len(chain):] if not str(frame.get("script", "")).startswith("#")]
    text = core.describe_stack({**state, "frames": chain})
    return text + f" (drawing: {' > '.join(core.frame_location(frame) for frame in drawing)})"


def top(state: dict[str, Any]) -> tuple[str, int] | None:
    frames = main_chain(state)
    if not frames:
        return None
    return frames[-1]["script"], int(frames[-1]["offset"])


def positions_match(native: dict[str, Any], port: dict[str, Any]) -> str:
    """'same', 'near' (the port 1 to 3 words on), 'menu' (both in one script, the port on a menu) or 'DIFF'."""
    a, b = top(native), top(port)
    if a is None or b is None:
        return "DIFF"
    if a == b:
        return "same"
    if a[0] == b[0] and 0 < b[1] - a[1] <= 3:
        return "near"
    if a[0] == b[0] and port.get("waiting") == "menu":
        return "menu"
    return "DIFF"


def picture_diff(first: Path, second: Path, ignore: list[tuple[int, int, int, int]],
                 diff_path: Path | None) -> dict[str, Any]:
    from PIL import Image, ImageChops

    a = Image.open(first).convert("RGB")
    b = Image.open(second).convert("RGB")
    if a.size != b.size:
        return {"over8": -1, "note": f"sizes differ: {a.size} and {b.size}"}
    difference = ImageChops.difference(a, b)
    bands = difference.split()
    largest = ImageChops.lighter(ImageChops.lighter(bands[0], bands[1]), bands[2])
    mask = largest.point(lambda value: 255 if value > OVER else 0)
    for box in ignore:
        mask.paste(0, box)
    over = mask.histogram()[255]
    result: dict[str, Any] = {"over8": over, "bbox": mask.getbbox()}
    if over and diff_path is not None:
        difference.point(lambda value: min(255, value * 8)).save(diff_path)
    return result


def compare(sides: list[Side], name: str, ignore: list[tuple[int, int, int, int]]) -> dict[str, Any]:
    folder = lockstep_dir()
    states = in_parallel(sides, lambda side: side.state())
    in_parallel(sides, lambda side: side.shot(folder / f"{name}-{side.target}.png"))
    by_target = {side.target: state for side, state in zip(sides, states)}
    result: dict[str, Any] = {"name": name, "states": by_target}
    if len(sides) == 2:
        result["position"] = positions_match(by_target["native"], by_target["port"])
        result.update(picture_diff(folder / f"{name}-native.png", folder / f"{name}-port.png", ignore,
                                   folder / f"{name}-diff.png"))
    return result


def describe_compare(result: dict[str, Any]) -> str:
    stacks = "  ".join(f"{target}: {describe(state)}" for target, state in result["states"].items())
    if "position" not in result:
        return f"{result['name']}  {stacks}"
    return (f"{result['name']}  pos={result['position']} over8={result.get('over8')} bbox={result.get('bbox')}"
            f"{'  ' + result['note'] if result.get('note') else ''}\n    {stacks}")


def sides_for(names: list[str]) -> list[Side]:
    sides: list[Side] = []
    try:
        for name in names:
            sides.append(Side(name))
    except DriveError:
        for side in sides:
            side.close()
        raise
    return sides


def report_results(sides: list[Side], results: list[list[dict[str, Any]]]) -> bool:
    ok = True
    for side, per_side in zip(sides, results):
        for result in per_side:
            print(f"[{side.target}] {core.describe(result)}", flush=True)
            ok = ok and bool(result.get("ok"))
    return ok


def command_do(sides: list[Side], step_texts: list[str]) -> bool:
    steps = [core.parse_step(text) for text in step_texts]
    for side in sides:
        core.check_capabilities(steps, side.client.capabilities, f"{side.target} target")
    return report_results(sides, in_parallel(sides, lambda side: side.run(steps)))


def wait_out_passing(sides: list[Side], limit_s: float = 180.0) -> None:
    """While the port waits in a transition, a movie or a sleep, wait 10 s at a time (3 min at most)."""
    port = next((side for side in sides if side.target == "port"), None)
    if port is None:
        return
    started = time.monotonic()
    while port.state().get("waiting") in PASSING_WAITS and time.monotonic() - started < limit_s:
        time.sleep(10)


def settle_all(sides: list[Side], seconds: float) -> None:
    in_parallel(sides, lambda side: side.executor.settle(seconds))


def command_run(sides: list[Side], pages: int, tag: str, ignore: list[tuple[int, int, int, int]],
                stop_diff: int | None, through: set[str], settle_s: float) -> bool:
    for page in range(pages):
        settle_all(sides, settle_s)
        wait_out_passing(sides)
        name = f"{tag}-{page:03d}"
        result = compare(sides, name, ignore)
        print(describe_compare(result), flush=True)
        port_state = result["states"].get("port") or {}
        waiting = port_state.get("waiting")
        mismatch = result.get("position") == "DIFF" or (
            stop_diff is not None and int(result.get("over8", 0)) > stop_diff)
        if mismatch:
            time.sleep(10)
            settle_all(sides, settle_s)
            wait_out_passing(sides)
            result = compare(sides, name + "b", ignore)
            print(describe_compare(result), flush=True)
            port_state = result["states"].get("port") or {}
            waiting = port_state.get("waiting")
            if result.get("position") == "DIFF" or (
                    stop_diff is not None and int(result.get("over8", 0)) > stop_diff):
                print(f"stop: {name} differs", flush=True)
                return False
        top_frame = top(port_state)
        if waiting not in (None, TEXT_WAIT) and not (waiting == "menu" and top_frame and top_frame[0] in through):
            print(f"stop: the port waits on {waiting} at {describe(port_state)}", flush=True)
            return True
        x, y = core.resolve_point((sides[0].executor.advance_point,), sides[0].executor.points)
        in_parallel(sides, lambda side: side.executor.click(x, y))
    return True


def command_scout(side: Side, clicks: int, through: set[str], shots: str | None) -> bool:
    x, y = core.resolve_point((side.executor.advance_point,), side.executor.points)
    last = ""
    seen_tops: set[str] = set()
    done = 0
    idle_since = time.monotonic()
    while done < clicks:
        state = side.state()
        stack = describe(state)
        scripts = " > ".join(frame["script"] for frame in state.get("frames") or [])
        if scripts != last:
            print(f"[{done}] {stack}", flush=True)
            last = scripts
            frame = top(state)
            if shots and frame and frame[0] not in seen_tops:
                seen_tops.add(frame[0])
                side.shot(lockstep_dir() / f"{shots}-{done:04d}-{frame[0]}.png")
        waiting = state.get("waiting")
        frame = top(state)
        if waiting == TEXT_WAIT or (waiting == "menu" and frame and frame[0] in through):
            side.executor.click(x, y)
            done += 1
            idle_since = time.monotonic()
            time.sleep(0.25)
        elif waiting == "menu":
            print(f"stop after {done} clicks: a menu at {stack}", flush=True)
            if shots:
                side.shot(lockstep_dir() / f"{shots}-{done:04d}-menu.png")
            return True
        else:
            time.sleep(0.25)
            if side.target == "native" and time.monotonic() - idle_since > 3:
                side.executor.click(x, y)
                done += 1
                idle_since = time.monotonic()
    print(f"stop after {done} clicks at {describe(side.state())}", flush=True)
    return True


def command_shift(name: str, box: tuple[int, int, int, int], radius: int) -> bool:
    from PIL import Image, ImageChops

    folder = lockstep_dir()
    a = Image.open(folder / f"{name}-native.png").convert("L")
    b = Image.open(folder / f"{name}-port.png").convert("L")
    reference = a.crop(box)
    best: tuple[float, int, int] | None = None
    for dy in range(-radius, radius + 1):
        for dx in range(-radius, radius + 1):
            moved = b.crop((box[0] + dx, box[1] + dy, box[2] + dx, box[3] + dy))
            histogram = ImageChops.difference(reference, moved).histogram()
            total = sum(value * count for value, count in enumerate(histogram))
            score = total / max(1, (box[2] - box[0]) * (box[3] - box[1]))
            if best is None or score < best[0]:
                best = (score, dx, dy)
    assert best is not None
    print(f"{name}: the port's picture matches native's at dx={best[1]} dy={best[2]} (mean difference {best[0]:.2f})")
    return True


def save_folder(target: str, sandbox: str) -> Path:
    root = core.sandbox_profile_root(target, core.sandbox_dir(target, sandbox))
    return root / "SAVE"


def command_sync(slot: int, native_sandbox: str, port_sandbox: str) -> bool:
    source, destination = save_folder("native", native_sandbox), save_folder("port", port_sandbox)
    destination.mkdir(parents=True, exist_ok=True)
    copied = []
    for suffix in ("DAT", "STH"):
        name = f"SAVE{slot:02d}.{suffix}"
        if (source / name).is_file():
            shutil.copy2(source / name, destination / name)
            copied.append(name)
    if not copied:
        raise DriveError(f"no SAVE{slot:02d} in {source}")
    print(f"copied {', '.join(copied)} from {source} to {destination}")
    return True


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--targets", default="native,port", help="the targets to drive (default both)")
    commands = parser.add_subparsers(dest="command", required=True)
    do = commands.add_parser("do", help="run steps on the targets at once")
    do.add_argument("steps", nargs="+")
    cmp = commands.add_parser("cmp", help="compare the VM positions and the screens")
    cmp.add_argument("name")
    cmp.add_argument("--ignore", action="append", default=[], metavar="X0,Y0,X1,Y1")
    act = commands.add_parser("act", help="run steps on the targets at once, then compare")
    act.add_argument("name")
    act.add_argument("steps", nargs="+")
    act.add_argument("--ignore", action="append", default=[], metavar="X0,Y0,X1,Y1")
    run = commands.add_parser("run", help="page through text in lockstep, comparing each page")
    run.add_argument("pages", type=int)
    run.add_argument("--tag", required=True)
    run.add_argument("--ignore", action="append", default=[], metavar="X0,Y0,X1,Y1")
    run.add_argument("--stop-diff", type=int, default=None)
    run.add_argument("--through", default="", help="scripts whose menu waits are clicked through like pages")
    run.add_argument("--settle", type=float, default=10.0, help="each page's settle timeout (s)")
    scout = commands.add_parser("scout", help="click one target through text until a menu")
    scout.add_argument("clicks", type=int)
    scout.add_argument("--target", default="port", choices=TARGETS)
    scout.add_argument("--through", default="")
    scout.add_argument("--shots", default=None, help="shoot each new top script under this tag")
    shift = commands.add_parser("shift", help="find the offset between the two shots inside a box")
    shift.add_argument("name")
    shift.add_argument("box", nargs=4, type=int)
    shift.add_argument("--radius", type=int, default=12)
    sync = commands.add_parser("sync", help="copy native's save slot into the port's sandbox")
    sync.add_argument("slot", type=int)
    sync.add_argument("--native-sandbox", required=True)
    sync.add_argument("--port-sandbox", required=True)
    return parser


def main(argv: list[str] | None = None) -> int:
    arguments = build_parser().parse_args(argv)
    try:
        if arguments.command == "shift":
            return 0 if command_shift(arguments.name, tuple(arguments.box), arguments.radius) else 1
        if arguments.command == "sync":
            return 0 if command_sync(arguments.slot, arguments.native_sandbox, arguments.port_sandbox) else 1
        names = [arguments.target] if arguments.command == "scout" else [
            name.strip() for name in arguments.targets.split(",") if name.strip()]
        for name in names:
            if name not in TARGETS:
                raise DriveError(f"unknown target {name!r}")
        sides = sides_for(names)
        try:
            through = {core.normalize_script(name) for name in getattr(arguments, "through", "").split(",") if name}
            ignore = [parse_box(text) for text in getattr(arguments, "ignore", [])]
            if arguments.command == "do":
                ok = command_do(sides, arguments.steps)
            elif arguments.command == "cmp":
                print(describe_compare(compare(sides, arguments.name, ignore)))
                ok = True
            elif arguments.command == "act":
                ok = command_do(sides, arguments.steps)
                print(describe_compare(compare(sides, arguments.name, ignore)))
            elif arguments.command == "run":
                ok = command_run(sides, arguments.pages, arguments.tag, ignore, arguments.stop_diff, through,
                                 arguments.settle)
            else:
                ok = command_scout(sides[0], arguments.clicks, through, arguments.shots)
        finally:
            for side in sides:
                side.close()
    except DriveError as error:
        print(f"drive_lockstep: {error}", file=sys.stderr)
        return 1
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
