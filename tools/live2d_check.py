"""Check the port's Live2D evaluation against native AGE 4.60B or 4.85Q on the frames a running game draws.

Usage:
  py -3.11 -X utf8 tools/live2d_check.py --model TITLE.MOC [--motion TITLE.MTN] [--frames 3] [--pid PID]
         [--context ADDRESS] [--game amayui] [--keep DIR]
  py -3.11 -X utf8 tools/live2d_check.py --game labyrinth --model BM850A.MOC3 [--frames 3] [--every N] [--wait S]
         [--context SLOT] [--keep DIR] [--native DIR/native.json]
  py -3.11 -X utf8 tools/live2d_check.py --game labyrinth --model BM240A.MOC3 --motion BM240A.MOTION3.JSON
         [--frames 1500] [--wait S] [--keep DIR] [--native DIR/native.json]

It attaches to a running native AGE late (never at its start, which trips the game's protection; start it with
`drive.py --game amayui native start`), and reads, for each model draw of the next frames:
- the model's parameter values as `live2d_ModelContext_draw@0x4c4320` starts;
- each mesh `live2d_DrawParam_D3D_drawTexture_buffered@0x4c1ea0` draws inside it: its texture number, opacity, blend
  and points;
- the elapsed time of the motion that last updated before it (`live2d_Live2DMotion_updateParamExe@0x4bdb40`).

Then `Ome.Cli live2d-pose` evaluates the model at native's parameters, and the points and opacities must equal native's
as float32 bit for bit. With `--motion`, it also plays the motion as the game's op 0x34e sites load it (looping, no
fade-in) to native's elapsed time, blending over the parameters of the same model's previous draw as native does, and
the parameters and points must equal native's; a model's first draw captured has no previous one, so its motion is not
checked. The motion's time is the last queue entry's, so the check holds while one motion plays, as at amayui's op
0x34e sites; two entries fading over each other are not checked.

A screen may draw several models, each through its own model context. A draw is the model's when it has at least the
model's parameters and the port, at its parameters, draws as many meshes; another model's draws are listed and
skipped. `--context ADDRESS` (as the listing prints it) keeps one context's draws alone, for two slots of one model.
Exit 0 when every draw of the model compared equal, 1 when one did not or none was the model's, 2 on a usage or attach
error. The addresses are 4.60B's (/amayui/4.60B in Ghidra); the live2d design's §5 says what the
check is for.

A game whose profile's engine build is 4.85Q (labyrinth, /labyrinth/4.85Q in Ghidra) draws Cubism 3 models, and the
check reads them through the Core's own accessors (the cubism3 design's §3.8): at each
`cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0`, under the manager's lock, the parameters' float bits
(`csmGetParameterValues@0x580590`), and for each mesh in the model's order its points (`…VertexPositions@0x580370`),
opacity (`…Opacities@0x580270`), render order (`…RenderOrders@0x5802b0`) and dynamic flags (`…DynamicFlags@0x5800f0`),
and the renderer's matrix (set by `cubism_CubismRenderer_set_mvp_matrix@0x564dd0`); and from
`age_live2d_manager_draw_slot@0x4a7d00` the slot, the record matrix's four elements it reads and the sizes. Then
`Ome.Cli live2d-pose --model X.MOC3 --param-bits FILE --projection …` evaluates the model at native's bits, and every
render order and visible and enabled flag (bits 0 and 5), every enabled mesh's opacity and points, and the matrix must
equal native's bit for bit. A draw is the model's when its parameter count and its meshes' vertex counts are the
model's; another model's draws are listed and skipped.

With `--motion` under 4.85Q it checks the motions instead, per update: at each `age_live2d_model_update@0x4a9380` of a
model drawn and not released, the step it takes (`age_live2d_timer_delta`'s double as a float), the model's time before
it (`+0x60`) and, after it, the parameters' float bits. For each model (its wrapper) whose parameter count is the
model's, from the update whose model time is 0, `live2d-pose --motion X.MOTION3.JSON --steps FILE` loads the motion as
labyrinth's BTL and INFOEN do (fade-in 0, a looping motion A) and runs the engine's own update for each of native's
steps, and every parameter after every update must equal native's bit for bit. Start the capture before the model
loads; a capture without the model's first update fails. `--frames` counts updates here, of every model.
"""
from __future__ import annotations

import argparse
import json
import struct
import subprocess
import sys
import tempfile
import time
from pathlib import Path

import paths
from frida_runtime import frida

AGENT = r"""
const base = Process.getModuleByName('AGE.EXE').base.sub(0x400000);
let left = %FRAMES%, frame = null, motion = null;
Interceptor.attach(base.add(0x4bdb40), {      // live2d_Live2DMotion_updateParamExe(model, int64 now, float w, ent)
  onEnter() {
    const sp = this.context.esp;
    const now = sp.add(8).readS64(), entry = sp.add(0x14).readPointer();
    motion = { elapsed: now.sub(entry.add(0x10).readS64()).toNumber(), weight: sp.add(0x10).readFloat() };
  }
});
Interceptor.attach(base.add(0x4c4320), {      // live2d_ModelContext_draw (this = the model context)
  onEnter() {
    if (left <= 0 || frame !== null) return;
    const values = this.context.ecx.add(0x14).readPointer();
    const data = values.add(4).readPointer(), count = values.add(8).readU32();
    const parameters = [];
    for (let i = 0; i < count; i++) parameters.push(data.add(4 * i).readFloat());
    frame = { context: this.context.ecx.toString(), parameters, meshes: [], motion };
    motion = null;
    this.capturing = true;
  },
  onLeave() {
    if (!this.capturing) return;
    send(frame);
    frame = null;
    left--;
  }
});
Interceptor.attach(base.add(0x4c1ea0), {      // live2d_DrawParam_D3D_drawTexture_buffered
  onEnter() {
    if (frame === null) return;
    const sp = this.context.esp;
    const count = sp.add(0xc).readU32(), points = sp.add(0x14).readPointer();
    const xy = [];
    for (let i = 0; i < count; i++) xy.push(points.add(20 * i).readFloat(), points.add(20 * i + 4).readFloat());
    frame.meshes.push({ texture: sp.add(4).readU32(), opacity: sp.add(0x1c).readFloat(), blend: sp.add(0x28).readU32(),
                        points: xy });
  }
});
"""


AGENT_485Q = r"""
const base = Process.getModuleByName('AGE.EXE').base.sub(0x400000);
const core = (address, type) => new NativeFunction(base.add(address), type, ['pointer'], 'mscdecl');
const parameterCount = core(0x580450, 'int'), parameterValues = core(0x580590, 'pointer');
const drawableCount = core(0x580070, 'int'), vertexCounts = core(0x580330, 'pointer');
const positions = core(0x580370, 'pointer'), opacities = core(0x580270, 'pointer');
const renderOrders = core(0x5802b0, 'pointer'), dynamicFlags = core(0x5800f0, 'pointer');
let left = %FRAMES%, every = %EVERY%, seen = 0, slot = null;
Interceptor.attach(base.add(0x4a7d00), {      // age_live2d_manager_draw_slot(this, slot, M, w, h, tw, th, fw, fh)
  onEnter() {
    const sp = this.context.esp, m = sp.add(8).readPointer();
    const sizes = [];
    for (let i = 0; i < 6; i++) sizes.push(sp.add(0xc + 4 * i).readS32());
    slot = { slot: sp.add(4).readU32(), m: [0, 5, 12, 13].map(i => m.add(4 * i).readFloat()), sizes };
  },
  onLeave() { slot = null; }
});
Interceptor.attach(base.add(0x55d6c0), {      // cubism_CubismRenderer_D3D11_do_draw_model (ecx = the renderer)
  onEnter() {
    if (left <= 0 || seen++ % every !== 0) return;
    const renderer = this.context.ecx;
    const model = renderer.add(0x64).readPointer().add(0x64).readPointer();    // CubismModel, then the Core's model
    const bits = [], matrix = [], meshes = [];
    const values = parameterValues(model);
    for (let i = 0, n = parameterCount(model); i < n; i++) bits.push(values.add(4 * i).readU32());
    for (let i = 0; i < 16; i++) matrix.push(renderer.add(8 + 4 * i).readFloat());
    const counts = vertexCounts(model), points = positions(model), opacity = opacities(model);
    const orders = renderOrders(model), flags = dynamicFlags(model);
    for (let d = 0, n = drawableCount(model); d < n; d++) {
      const count = counts.add(4 * d).readS32(), xy = points.add(4 * d).readPointer(), p = [];
      for (let j = 0; j < 2 * count; j++) p.push(xy.add(4 * j).readFloat());
      meshes.push({ opacity: opacity.add(4 * d).readFloat(), order: orders.add(4 * d).readS32(),
                    flags: flags.add(d).readU8(), points: p });
    }
    send({ draw: slot, parameters: bits, matrix, meshes });
    left--;
  }
});
"""

AGENT_485Q_MOTION = r"""
const base = Process.getModuleByName('AGE.EXE').base.sub(0x400000);
const core = (address, type) => new NativeFunction(base.add(address), type, ['pointer'], 'mscdecl');
const parameterCount = core(0x580450, 'int'), parameterValues = core(0x580590, 'pointer');
const f32 = new Float32Array(1), u32 = new Uint32Array(f32.buffer);
let left = %FRAMES%;
Interceptor.attach(base.add(0x4a9380), {      // age_live2d_model_update (ecx = AGE's model wrapper)
  onEnter() {
    const w = this.context.ecx;
    this.w = null;
    if (left <= 0 || w.add(0x84).readU8() !== 0 || w.add(8).readPointer().isNull() || w.add(0x11c).readU8() === 0)
      return;
    this.w = w;
    f32[0] = base.add(0x742ed0).readDouble();                // age_live2d_timer_delta: the tick's step as a float
    this.step = u32[0];
    this.time = w.add(0x60).readU32();                        // the model's own time before this update
  },
  onLeave() {
    if (this.w === null) return;
    const model = this.w.add(8).readPointer().add(0x64).readPointer();
    const values = parameterValues(model), bits = [];
    for (let i = 0, n = parameterCount(model); i < n; i++) bits.push(values.add(4 * i).readU32());
    send({ wrapper: this.w.toString(), step: this.step, time: this.time, parameters: bits });
    left--;
  }
});
"""


def check_485q_motion(args: argparse.Namespace, pid: int | None) -> int:
    """The Cubism 3 motion check (4.85Q): every update of the model from its first, replayed by live2d-pose."""
    if args.native:
        updates = json.loads(args.native.read_text(encoding="utf-8"))
    else:
        try:
            updates = capture(pid, args.frames, AGENT_485Q_MOTION, 1, args.wait)
        except frida.ProcessNotFoundError as error:
            print(f"live2d_check: {error}", file=sys.stderr)
            return 2
    folder = args.keep or Path(tempfile.mkdtemp(prefix="live2d-check-"))
    folder.mkdir(parents=True, exist_ok=True)
    (folder / "native.json").write_text(json.dumps(updates, indent=1), encoding="utf-8")
    shape = pose(args.game, args.model, folder / "shape.json", [])
    runs: dict[str, list[dict]] = {}
    for update in updates:
        runs.setdefault(update["wrapper"], []).append(update)
    failed = False
    checked = 0
    for wrapper, run in runs.items():
        if len(run[0]["parameters"]) != len(shape["parameters"]):
            print(f"skip model {wrapper}: {len(run[0]['parameters'])} parameters, another model")
            continue
        first = next((i for i, update in enumerate(run) if update["time"] == 0), None)
        if first is None:
            print(f"FAIL model {wrapper}: the capture has {len(run)} updates but not the first, which the replay needs")
            failed = True
            continue
        run = run[first:]
        checked += 1
        steps_file = folder / f"steps-{wrapper}.txt"
        steps_file.write_text(" ".join(f"{update['step']:08x}" for update in run), encoding="utf-8")
        port = pose(args.game, args.model, folder / f"port-{wrapper}.json",
                    ["--motion", args.motion, "--steps", str(steps_file)])
        equal = 0
        first_difference = None
        for index, (native, ours) in enumerate(zip(run, port["steps"])):
            same = [f"{bits:08x}" for bits in native["parameters"]] == ours
            equal += same
            if not same and first_difference is None:
                first_difference = index
        seconds = sum(struct.unpack("f", struct.pack("I", update["step"]))[0] for update in run)
        ok = equal == len(run)
        print(("ok   " if ok else "FAIL ") + f"model {wrapper}: {equal}/{len(run)} updates over {seconds:.2f} s equal "
              f"in all {len(shape['parameters'])} parameters" +
              ("" if first_difference is None else f"; the first that differs is update {first_difference}"))
        failed |= not ok
    if checked == 0:
        print(f"live2d_check: none of the {len(runs)} models updated was {args.model}", file=sys.stderr)
        failed = True
    if args.keep:
        print(f"live2d_check: JSON in {folder}")
    return 1 if failed else 0


def engine_build(game: str) -> str:
    manifest = paths.PROFILE_MANIFEST_DIR / f"{game}.json"
    return json.loads(manifest.read_text(encoding="utf-8")).get("engineBuild", "")


def check_485q(args: argparse.Namespace, pid: int | None) -> int:
    """The Cubism 3 check (4.85Q): every captured draw of the model against live2d-pose at native's bits."""
    if args.motion:
        return check_485q_motion(args, pid)
    if args.native:
        draws = json.loads(args.native.read_text(encoding="utf-8"))
    else:
        try:
            draws = capture(pid, args.frames, AGENT_485Q, args.every, args.wait)
        except frida.ProcessNotFoundError as error:
            print(f"live2d_check: {error}", file=sys.stderr)
            return 2
    if not draws:
        print(f"live2d_check: native drew no Live2D model within {args.wait:g} seconds", file=sys.stderr)
        return 1
    folder = args.keep or Path(tempfile.mkdtemp(prefix="live2d-check-"))
    folder.mkdir(parents=True, exist_ok=True)
    (folder / "native.json").write_text(json.dumps(draws, indent=1), encoding="utf-8")
    shape = pose(args.game, args.model, folder / "shape.json", [])
    counts = [len(mesh["points"]) for mesh in shape["meshes"]]
    failed = False
    checked = 0
    for index, draw in enumerate(draws):
        where = draw["draw"] or {}
        label = f"slot {where.get('slot', '?')}"
        if args.context and str(where.get("slot")) != str(args.context):
            continue
        native_counts = [len(mesh["points"]) for mesh in draw["meshes"]]
        if len(draw["parameters"]) != len(shape["parameters"]) or native_counts != counts:
            print(f"skip draw {index}: {label} has {len(draw['parameters'])} parameters and "
                  f"{len(draw['meshes'])} meshes of other sizes: another model")
            continue
        checked += 1
        bits_file = folder / f"bits-{index}.txt"
        bits_file.write_text(" ".join(f"{bits:08x}" for bits in draw["parameters"]), encoding="utf-8")
        extra = ["--param-bits", str(bits_file)]
        if where:
            m = ",".join(repr(value) for value in where["m"])
            extra += ["--projection", m + "," + ",".join(str(size) for size in where["sizes"])]
        port = pose(args.game, args.model, folder / f"port-{index}.json", extra)
        orders = flags = opacities = 0
        equal = total = 0
        for n, p in zip(draw["meshes"], port["meshes"]):
            orders += n["order"] != p["renderOrder"]
            flags += (n["flags"] & 0x21) != (p["dynamicFlags"] & 0x21)
            if not n["flags"] & 0x20:
                continue
            opacities += f32(n["opacity"]) != f32(p["opacity"])
            for a, b in zip(n["points"], p["points"]):
                total += 1
                equal += f32(a) == f32(b)
        matrix_equal = bool(port.get("matrix")) and all(
            f32(a) == f32(b) for a, b in zip(draw["matrix"], port["matrix"]))
        ok = total > 0 and equal == total and orders == 0 and flags == 0 and opacities == 0 and (
            matrix_equal or not where)
        enabled = sum(1 for mesh in draw["meshes"] if mesh["flags"] & 0x20)
        print(("ok   " if ok else "FAIL ") +
              f"{label} draw {index}: {len(draw['meshes'])} meshes ({enabled} enabled), coordinates equal "
              f"{equal}/{total}, render orders differing {orders}, flags {flags}, opacities {opacities}, matrix "
              f"{'equal' if matrix_equal else 'differs'}; port: blended corners {port['blendedCorners']}, warp points "
              f"from outside {port['outsideWarpPoints']}")
        failed |= not ok
    if checked == 0:
        print(f"live2d_check: none of the {len(draws)} draws captured was {args.model}'s", file=sys.stderr)
        failed = True
    if args.keep:
        print(f"live2d_check: JSON in {folder}")
    return 1 if failed else 0


def f32(value: float) -> float:
    return struct.unpack("f", struct.pack("f", value))[0]


def capture(pid: int, frames: int, agent: str = AGENT, every: int = 1, wait: float = 20) -> list[dict]:
    session = frida.attach(pid)
    received: list[dict] = []
    script = session.create_script(agent.replace("%FRAMES%", str(frames)).replace("%EVERY%", str(every)))
    script.on("message", lambda message, data: received.append(message["payload"]) if message["type"] == "send"
              else print(f"live2d_check: {message}", file=sys.stderr))
    script.load()
    deadline = time.time() + wait
    while len(received) < frames and time.time() < deadline:
        time.sleep(0.05)
    script.unload()
    session.detach()
    return received


def pose(game: str, model: str, out: Path, extra: list[str]) -> dict:
    command = ["dotnet", "run", "--project", "engine/Ome.Cli/Ome.Cli.csproj", "--no-build", "-c", "Release", "--",
               "live2d-pose", "--game", game, "--model", model, "--json", str(out), *extra]
    result = subprocess.run(command, cwd=paths.REPO, capture_output=True, text=True, encoding="utf-8")
    if result.returncode != 0:
        raise RuntimeError(f"live2d-pose failed: {result.stdout.strip()} {result.stderr.strip()}")
    return json.loads(out.read_text(encoding="utf-8"))


def compare_points(native: dict, port: dict) -> tuple[int, int, int]:
    """(coordinates equal, coordinates, meshes whose opacity, texture or point count differs)"""
    equal = total = meshes = 0
    if len(native["meshes"]) != len(port["meshes"]):
        return 0, 0, abs(len(native["meshes"]) - len(port["meshes"]))
    for n, p in zip(native["meshes"], port["meshes"]):
        if (len(n["points"]) != len(p["points"]) or f32(n["opacity"]) != f32(p["opacity"])
                or n["texture"] != p["texture"]):
            meshes += 1
        for a, b in zip(n["points"], p["points"]):
            total += 1
            equal += f32(a) == f32(b)
    return equal, total, meshes


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("--model", required=True, help="the .MOC (or 4.85Q's .MOC3) native draws")
    parser.add_argument("--motion", help="the .MTN its op 0x34e loaded, to check the motion too (4.60B); 4.85Q: the "
                        "motion3 JSON, to check every update's parameters instead")
    parser.add_argument("--frames", type=int, default=3, help="model draws to capture (default 3)")
    parser.add_argument("--pid", type=int, help="AGE.EXE's process (default: the only one running)")
    parser.add_argument("--context", help="keep only the draws of this model context (an address the run lists; "
                        "4.85Q: a slot number)")
    parser.add_argument("--game", default="amayui", help="the game id Ome.Cli reads the model from (default amayui)")
    parser.add_argument("--keep", type=Path, help="a folder to keep native's and the port's JSON in")
    parser.add_argument("--every", type=int, default=1, help="4.85Q: capture one model draw in this many (default 1)")
    parser.add_argument("--wait", type=float, default=20, help="4.85Q: seconds to wait for the draws (default 20)")
    parser.add_argument("--native", type=Path, help="4.85Q: check the draws a run kept (its native.json) instead of "
                        "capturing")
    args = parser.parse_args()
    # paths.py takes --game before the parser sees it; Himegari, its default, has no Live2D, so amayui stands in for it.
    args.game = paths.CONTEXT.profile_id if paths.CONTEXT.profile_id != "himegari" else "amayui"

    if args.native and engine_build(args.game) == "4.85Q":
        return check_485q(args, None)
    pid = args.pid
    if pid is None:
        running = [p.pid for p in frida.get_local_device().enumerate_processes() if p.name.upper() == "AGE.EXE"]
        if len(running) != 1:
            print(f"live2d_check: {len(running)} AGE.EXE processes run; give --pid", file=sys.stderr)
            return 2
        pid = running[0]
    if engine_build(args.game) == "4.85Q":
        return check_485q(args, pid)
    try:
        draws = capture(pid, args.frames)
    except frida.ProcessNotFoundError as error:
        print(f"live2d_check: {error}", file=sys.stderr)
        return 2
    if not draws:
        print("live2d_check: native drew no Live2D model within 20 seconds", file=sys.stderr)
        return 1

    folder = args.keep or Path(tempfile.mkdtemp(prefix="live2d-check-"))
    folder.mkdir(parents=True, exist_ok=True)
    (folder / "native.json").write_text(json.dumps(draws, indent=1), encoding="utf-8")
    ids = [parameter["id"] for parameter in pose(args.game, args.model, folder / "ids.json", [])["parameters"]]
    failed = False
    checked = 0
    previous: dict[str, dict] = {}
    for index, draw in enumerate(draws):
        before = previous.get(draw["context"])
        previous[draw["context"]] = draw
        if args.context and int(draw["context"], 16) != int(args.context, 16):
            continue
        if len(draw["parameters"]) < len(ids):
            print(f"skip draw {index}: context {draw['context']} has {len(draw['parameters'])} parameters, the model "
                  f"{len(ids)}: another model")
            continue
        params: list[str] = []
        for number, value in enumerate(draw["parameters"][:len(ids)]):
            params += ["--param", f"{ids[number]}={value!r}"]
        at_native = pose(args.game, args.model, folder / f"port-{index}.json", params)
        if not args.context and len(at_native["meshes"]) != len(draw["meshes"]):
            print(f"skip draw {index}: context {draw['context']} draws {len(draw['meshes'])} meshes, the model at its "
                  f"parameters {len(at_native['meshes'])}: another model")
            continue
        checked += 1
        equal, total, meshes = compare_points(draw, at_native)
        ok = total > 0 and equal == total and meshes == 0
        line = (f"draw {index}: at native's {len(draw['parameters'])} parameters, {len(draw['meshes'])} meshes, "
                f"coordinates equal {equal}/{total}, meshes differing {meshes}")
        if args.motion:
            motion = draw.get("motion")
            if motion is None:
                line += "; no motion updated before it"
                ok = False
            elif before is None:
                line += "; the model's first draw captured: its motion is not checked"
            else:
                over: list[str] = []
                for number, value in enumerate(before["parameters"][:len(ids)]):
                    over += ["--param", f"{ids[number]}={value!r}"]
                played = pose(args.game, args.model, folder / f"port-motion-{index}.json",
                              [*over, "--motion", args.motion, "--at", str(motion["elapsed"])])
                differing = [pid_ for number, pid_ in enumerate(ids)
                             if number < len(draw["parameters"])
                             and f32(draw["parameters"][number]) != f32(played["parameters"][number]["value"])]
                m_equal, m_total, m_meshes = compare_points(draw, played)
                ok = ok and not differing and m_total > 0 and m_equal == m_total and m_meshes == 0
                line += (f"; the motion at {motion['elapsed']} ms: parameters differing {len(differing)}"
                         f"{' ' + ', '.join(differing[:4]) if differing else ''}, coordinates equal "
                         f"{m_equal}/{m_total}")
        print(("ok   " if ok else "FAIL ") + f"context {draw['context']} " + line)
        failed |= not ok
    if checked == 0:
        print(f"live2d_check: none of the {len(draws)} draws captured was {args.model}'s", file=sys.stderr)
        failed = True
    if args.keep:
        print(f"live2d_check: JSON in {folder}")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
