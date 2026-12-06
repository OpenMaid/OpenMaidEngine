#!/usr/bin/env python3
"""Soak a game for memory growth: run a setup and a cycle of drive steps on one started target, reading its memory
after each, and summarize what grew.

The target is started first with ``drive.py <target> start`` (``--package DIR`` for a release); this tool connects to
that session as ``drive_lockstep.py`` does.

    py -3.11 -X utf8 tools/memory_soak.py --game ID run native|port --cycle FILE [--setup FILE] [--cycles N]
                                                         [--warmup N] [--tag TAG] [--no-collect]
    py -3.11 -X utf8 tools/memory_soak.py --game ID summary FILE.jsonl [--warmup N]

``run`` runs the setup steps once, then the cycle steps N times (default 20). After the setup and after each cycle it
sends ``memory collect`` (``memory`` with ``--no-collect``): on the port a full compacting collection runs first, so
what is left is what is still reachable. A cycle should bring the game back to the same state (load a save, step to the
same page), so what grows from one cycle to the next is what the game keeps. Each reading is one line of
``build/games/<game>/drive/memory/<TAG>-<target>.jsonl``: ``cycle`` (0 is the setup), ``seconds`` since the start and
the step's result. The summary, printed and written beside it as ``.summary.json``, leaves out the first ``--warmup``
cycles (default 3: caches fill on the first passes) and gives each figure's first and last value, its range and its
slope per cycle: the median of the slopes between every two cycles (Theil-Sen), which one odd reading does not move,
with the least-squares slope beside it in the JSON. The counts that changed are listed apart. The method and what counts as growth: the
memory check notes (docs/superpowers/specs/2026-12-04-memory-check-notes.md, §5 and §8). Full usage:
docs/tools-reference.md ("Game driver", "Memory soak").
"""
from __future__ import annotations

import argparse
import json
import sys
import time
from pathlib import Path
from typing import Any, Iterable

sys.path.insert(0, str(Path(__file__).resolve().parent))
import paths  # noqa: E402  (reads --game from argv)
import drive_core as core  # noqa: E402
from drive_core import DriveError  # noqa: E402

MB = 1024 * 1024
# Figures that are counts, not sizes, by the last part of their key; every other figure is in bytes.
COUNT_KEYS = {"handles", "gdi_objects", "user_objects", "pinned_objects", "finalization_pending", "objects",
              "resources", "nodes", "orphan_nodes", "entries", "mask_entries", "materials", "live2d_models",
              "live2d_motions", "history_records", "history_entries", "scripts_by_id", "scripts_by_name",
              "trace_call_scripts", "trace_call_script_ids", "trace_script_stack", "0", "1", "2",
              # the pixel array pool, the kept BGM sounds, and the caches' trims, uploads and decodes
              "rents", "hits", "returns", "dropped", "arrays", "waiting", "starts", "reads", "rereads", "forgotten",
              "kept", "device_sounds", "trimmed", "mask_trimmed", "creates", "mask_creates", "updates",
              "mask_updates", "recreates", "decodes", "redecodes"}
# Figures that only ever rise, which a slope says nothing about.
MONOTONIC_KEYS = {"process.peak_working_set", "process.peak_private", "process.peak_virtual",
                  "managed.total_allocated", "managed.collections.0", "managed.collections.1",
                  "managed.collections.2", "job_peak_private",
                  *(f"engine.pixel_arrays.{key}" for key in ("rents", "hits", "returns", "dropped")),
                  *(f"engine.bgm_sounds.{key}" for key in ("starts", "reads", "read_bytes", "rereads", "forgotten")),
                  *(f"engine.decoded_images.{key}"
                    for key in ("trimmed", "trimmed_bytes", "decodes", "decode_bytes", "redecodes")),
                  *(f"engine.gpu_textures.{mask}{key}" for mask in ("", "mask_")
                    for key in ("trimmed", "trimmed_bytes", "creates", "create_bytes", "updates", "update_bytes")),
                  "engine.gpu_textures.recreates"}
SKIPPED_KEYS = {"elapsed_ms", "seconds"}


def soak_dir() -> Path:
    return core.drive_root("port").parent / "memory"


def flatten(value: Any, prefix: str = "") -> dict[str, float]:
    """The numeric figures of a memory reading, keyed by their dotted path (a list's items by index)."""
    flat: dict[str, float] = {}
    if isinstance(value, dict):
        items: Iterable[tuple[str, Any]] = value.items()
    elif isinstance(value, list):
        items = ((str(index), item) for index, item in enumerate(value))
    else:
        return flat
    for key, item in items:
        path = f"{prefix}{key}"
        if key in SKIPPED_KEYS:
            continue
        if isinstance(item, bool):
            continue
        if isinstance(item, (int, float)):
            flat[path] = float(item)
        else:
            flat.update(flatten(item, path + "."))
    return flat


def is_count(key: str) -> bool:
    return key.rsplit(".", 1)[-1] in COUNT_KEYS


def median_slope(points: list[tuple[float, float]]) -> float:
    """The Theil-Sen slope of y over x: the median of the slopes between every two points with distinct x; 0 for
    fewer than two. A buffer that one reading caught moves it no more than one pair's worth."""
    slopes = sorted((y2 - y1) / (x2 - x1) for i, (x1, y1) in enumerate(points) for x2, y2 in points[i + 1:]
                    if x2 != x1)
    if not slopes:
        return 0.0
    middle = len(slopes) // 2
    return slopes[middle] if len(slopes) % 2 else (slopes[middle - 1] + slopes[middle]) / 2


def slope(points: list[tuple[float, float]]) -> float:
    """The least-squares slope of y over x; 0 for fewer than two distinct x."""
    if len(points) < 2:
        return 0.0
    mean_x = sum(x for x, _ in points) / len(points)
    mean_y = sum(y for _, y in points) / len(points)
    spread = sum((x - mean_x) ** 2 for x, _ in points)
    if spread == 0:
        return 0.0
    return sum((x - mean_x) * (y - mean_y) for x, y in points) / spread


def summarize(readings: list[dict[str, Any]], warmup: int) -> dict[str, Any]:
    """Each figure's first and last value, range and slope per cycle over the cycles past the warm-up."""
    kept = [reading for reading in readings if reading["cycle"] > warmup]
    if len(kept) < 2:
        raise DriveError(f"{len(kept)} cycle(s) past a warm-up of {warmup}: nothing to compare")
    series: dict[str, list[tuple[float, float]]] = {}
    for reading in kept:
        for key, value in flatten(reading["memory"]).items():
            series.setdefault(key, []).append((float(reading["cycle"]), value))
    figures: dict[str, dict[str, Any]] = {}
    for key, points in sorted(series.items()):
        values = [y for _, y in points]
        figures[key] = {
            "unit": "count" if is_count(key) else "bytes",
            "first": values[0], "last": values[-1], "min": min(values), "max": max(values),
            "slope_per_cycle": round(median_slope(points), 3), "least_squares_slope": round(slope(points), 3),
            "monotonic": key in MONOTONIC_KEYS,
        }
    changed = sorted(key for key, figure in figures.items()
                     if figure["unit"] == "count" and not figure["monotonic"] and figure["min"] != figure["max"])
    return {"cycles": [kept[0]["cycle"], kept[-1]["cycle"]], "warmup": warmup, "figures": figures,
            "changed_counts": changed}


def format_figure(key: str, figure: dict[str, Any]) -> str:
    if figure["unit"] == "count":
        return (f"{key:<40} {figure['first']:>12.0f} {figure['last']:>12.0f} {figure['min']:>12.0f} "
                f"{figure['max']:>12.0f} {figure['slope_per_cycle']:>+12.2f}")
    return (f"{key:<40} {figure['first'] / MB:>10.1f}MB {figure['last'] / MB:>10.1f}MB {figure['min'] / MB:>10.1f}MB "
            f"{figure['max'] / MB:>10.1f}MB {figure['slope_per_cycle'] / MB:>+10.3f}MB")


def print_summary(summary: dict[str, Any]) -> None:
    first, last = summary["cycles"]
    print(f"cycles {first} to {last} (warm-up {summary['warmup']} left out); per figure: first, last, min, max, "
          f"median slope per cycle")
    for key, figure in summary["figures"].items():
        if figure["monotonic"]:
            continue
        print(format_figure(key, figure))
    changed = summary["changed_counts"]
    print(f"counts that changed: {', '.join(changed) if changed else 'none'}")


def read_jsonl(path: Path) -> list[dict[str, Any]]:
    return [json.loads(line) for line in path.read_text(encoding="utf-8").splitlines() if line.strip()]


def describe_reading(reading: dict[str, Any]) -> str:
    memory = reading["memory"]
    process = memory.get("process") or {}
    parts = [f"cycle {reading['cycle']:>3}"]
    for key in ("private", "working_set", "peak_private"):
        if key in process:
            parts.append(f"{key}={process[key] / MB:.1f}MB")
    managed = memory.get("managed") or {}
    for key, name in (("live", "managed_live"), ("committed", "gc_committed")):
        if key in managed:
            parts.append(f"{name}={managed[key] / MB:.1f}MB")
    if "handles" in process:
        parts.append(f"handles={process['handles']} gdi={process.get('gdi_objects')}")
    if memory.get("job_peak_private"):
        parts.append(f"job_peak_private={memory['job_peak_private'] / MB:.1f}MB")
    return "  ".join(parts)


def load_steps(path: Path) -> list[core.Step]:
    return core.parse_steps(path.read_text(encoding="utf-8").splitlines())


def run(target: str, setup: Path | None, cycle: Path, cycles: int, warmup: int, tag: str, collect: bool) -> int:
    client = core.connect(target)
    try:
        executor = core.Executor(client, core.load_profile(), core.drive_root(target) / "shots")
        setup_steps = load_steps(setup) if setup else []
        cycle_steps = load_steps(cycle)
        memory_step = core.parse_step("memory collect" if collect else "memory")
        core.check_capabilities([*setup_steps, *cycle_steps, memory_step], client.capabilities, f"{target} target")
        out = soak_dir() / f"{tag}-{target}.jsonl"
        out.parent.mkdir(parents=True, exist_ok=True)
        started = time.monotonic()
        readings: list[dict[str, Any]] = []

        def steps(name: str, items: list[core.Step]) -> None:
            failures: list[dict[str, Any]] = []
            if not executor.run(items, lambda result: failures.append(result) if not result["ok"] else None):
                failure = failures[-1]
                raise DriveError(f"{name}: {failure['step']}: {failure['error']}")

        def read(cycle_number: int, sink: Any) -> None:
            result = executor.execute(memory_step)
            reading = {"cycle": cycle_number, "seconds": round(time.monotonic() - started, 1), "memory": result}
            readings.append(reading)
            sink.write(json.dumps(reading, ensure_ascii=False) + "\n")
            sink.flush()
            print(describe_reading(reading), flush=True)

        with out.open("w", encoding="utf-8") as sink:
            if setup_steps:
                steps("setup", setup_steps)
            read(0, sink)
            for number in range(1, cycles + 1):
                steps(f"cycle {number}", cycle_steps)
                read(number, sink)
        print(f"wrote {out}")
        if cycles > warmup + 1:
            summary = summarize(readings, warmup)
            summary_path = out.with_suffix(".summary.json")
            core.write_json_atomic(summary_path, summary)
            print_summary(summary)
            print(f"wrote {summary_path}")
        return 0
    finally:
        client.close()


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n", 1)[0])
    parser.add_argument("--game", default=None, help="the game profile (read by tools/paths.py)")
    commands = parser.add_subparsers(dest="command", required=True)
    run_parser = commands.add_parser("run", help="run a setup and N cycles on a started target, reading memory")
    run_parser.add_argument("target", choices=("native", "port"))
    run_parser.add_argument("--setup", type=Path, help="steps run once before the first reading")
    run_parser.add_argument("--cycle", type=Path, required=True, help="steps that bring the game back to one state")
    run_parser.add_argument("--cycles", type=int, default=20)
    run_parser.add_argument("--warmup", type=int, default=3, help="cycles the summary leaves out (default 3)")
    run_parser.add_argument("--tag", default="soak", help="the output's name: <TAG>-<target>.jsonl")
    run_parser.add_argument("--no-collect", action="store_true", help="read without a forced collection first")
    summary_parser = commands.add_parser("summary", help="summarize a soak's JSONL")
    summary_parser.add_argument("jsonl", type=Path)
    summary_parser.add_argument("--warmup", type=int, default=3)
    args = parser.parse_args(argv)
    try:
        if args.command == "run":
            if args.cycles < 1:
                raise DriveError("--cycles must be at least 1")
            return run(args.target, args.setup, args.cycle, args.cycles, args.warmup, args.tag, not args.no_collect)
        print_summary(summarize(read_jsonl(args.jsonl), args.warmup))
        return 0
    except DriveError as error:
        print(f"memory soak: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
