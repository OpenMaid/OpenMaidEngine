#!/usr/bin/env python3
"""Tests for tools/memory_soak.py: flattening a memory reading, the summary's slopes and changed counts, and a soak run
against test_drive_core's fake protocol server (no game, Godot or Frida).

    py -3.11 -X utf8 tools/test_memory_soak.py
"""
from __future__ import annotations

import io
import json
import sys
import tempfile
from contextlib import redirect_stdout
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import drive_core as core  # noqa: E402
import memory_soak as soak  # noqa: E402
from test_drive_core import FAILS, FakeServer, check, raises  # noqa: E402

MB = 1 << 20


def reading(cycle: int, live: int, entries: int, handles: int = 800) -> dict:
    return {"cycle": cycle, "seconds": float(cycle), "memory": {
        "collected": True, "runtime": "nativeaot", "elapsed_ms": 12,
        "managed": {"live": live, "collections": [cycle, cycle, cycle], "total_allocated": cycle * 100 * MB},
        "engine": {"history_entries": entries, "decoded_images": {"bytes": 60 * MB, "entries": 7}},
        "process": {"private": 900 * MB + live, "peak_private": 1400 * MB, "handles": handles},
    }}


def test_flatten():
    flat = soak.flatten(reading(2, 5 * MB, 16)["memory"])
    check(flat["managed.live"] == 5 * MB and flat["engine.decoded_images.entries"] == 7,
          "nested figures are keyed by their dotted path")
    check(flat["managed.collections.1"] == 2, "a list's items are keyed by index")
    check("collected" not in flat and "runtime" not in flat and "elapsed_ms" not in flat,
          "flags, words and the step's own timing are left out")
    check(soak.is_count("engine.history_entries") and soak.is_count("process.handles")
          and not soak.is_count("managed.live") and not soak.is_count("engine.decoded_images.bytes"),
          "counts are told from sizes by their key")
    check(soak.is_count("engine.gpu_textures.mask_creates") and soak.is_count("engine.decoded_images.redecodes")
          and not soak.is_count("engine.gpu_textures.create_bytes")
          and not soak.is_count("engine.gpu_textures.frame_peak"),
          "a cache's uploads and decodes are counts, their bytes and a frame's peak sizes")
    check({"engine.gpu_textures.creates", "engine.gpu_textures.mask_trimmed_bytes", "engine.gpu_textures.recreates",
           "engine.decoded_images.decode_bytes", "engine.bgm_sounds.reads", "engine.pixel_arrays.rents"}
          <= soak.MONOTONIC_KEYS
          and not {"engine.gpu_textures.frame_peak", "engine.gpu_textures.bytes", "engine.pixel_arrays.arrays",
                   "engine.bgm_sounds.kept"} & soak.MONOTONIC_KEYS,
          "the running totals of the caches, the pool and the BGM sounds only rise; what they hold does not")


def test_slope():
    check(soak.slope([(1, 10), (2, 12), (3, 14)]) == 2, "a straight line's slope")
    check(soak.slope([(1, 5)]) == 0 and soak.slope([(2, 1), (2, 3)]) == 0, "no slope without two distinct cycles")
    check(abs(soak.slope([(1, 0), (2, 3), (3, 0), (4, 3)]) - 0.6) < 1e-9, "a sawtooth's least-squares slope")
    check(soak.median_slope([(1, 10), (2, 12), (3, 14)]) == 2, "a straight line's median slope")
    flat_after_a_dip = [(4, 1184.0), *((cycle, 1192.0) for cycle in range(5, 24))]
    check(soak.median_slope(flat_after_a_dip) == 0 and soak.slope(flat_after_a_dip) > 0.1,
          "one low reading tilts the least-squares slope, not the median one (the release soak of 2026-12-04)")
    check(soak.median_slope([(1, 5)]) == 0 and soak.median_slope([(2, 1), (2, 3)]) == 0,
          "no median slope without two distinct cycles")


def test_summarize():
    readings = [reading(cycle, (100 + cycle) * MB, 16 if cycle < 6 else 17) for cycle in range(0, 9)]
    summary = soak.summarize(readings, warmup=3)
    check(summary["cycles"] == [4, 8], "the warm-up cycles and the setup's reading are left out")
    live = summary["figures"]["managed.live"]
    check(live["first"] == 104 * MB and live["last"] == 108 * MB and live["slope_per_cycle"] == MB
          and live["least_squares_slope"] == MB, "a figure's first, last and both slopes per cycle")
    check(summary["changed_counts"] == ["engine.history_entries"], "only the counts that moved are listed")
    check(summary["figures"]["process.peak_private"]["monotonic"]
          and summary["figures"]["managed.collections.0"]["monotonic"],
          "peaks and running totals are marked: a slope says nothing of them")
    check(raises(soak.summarize, readings[:5], 3, contains="nothing to compare"),
          "too few cycles past the warm-up is refused")
    out = io.StringIO()
    with redirect_stdout(out):
        soak.print_summary(summary)
    text = out.getvalue()
    check("managed.live" in text and "+1.000MB" in text and "peak_private" not in text
          and "counts that changed: engine.history_entries" in text, "the printed summary")


def test_run_against_fake_server():
    calls = {"memory": 0}

    def replies(request):
        if request.get("op") != "memory":
            return {"ok": True, "result": {}}
        calls["memory"] += 1
        check(request.get("collect") is True, "the soak collects before each reading")
        return {"ok": True, "result": {"collected": True, "managed": {"live": (10 + calls["memory"]) * MB}}}

    server = FakeServer(replies, capabilities=("memory",))
    real_connect, real_profile, real_dir = core.connect, core.load_profile, soak.soak_dir
    with tempfile.TemporaryDirectory() as directory:
        root = Path(directory)
        (root / "setup.steps").write_text("point here 1 2\n", encoding="utf-8")
        (root / "cycle.steps").write_text("# one cycle\nstate\n", encoding="utf-8")
        core.connect = lambda target: core.Client(server.port, "secret")
        core.load_profile = lambda: core.Profile(points={})
        soak.soak_dir = lambda: root / "memory"
        try:
            with redirect_stdout(io.StringIO()):
                code = soak.run("port", root / "setup.steps", root / "cycle.steps", 6, 2, "test", True)
        finally:
            core.connect, core.load_profile, soak.soak_dir = real_connect, real_profile, real_dir
        lines = (root / "memory" / "test-port.jsonl").read_text(encoding="utf-8").splitlines()
        records = [json.loads(line) for line in lines]
        summary = json.loads((root / "memory" / "test-port.summary.json").read_text(encoding="utf-8"))
    check(code == 0 and [record["cycle"] for record in records] == list(range(0, 7)),
          "one reading after the setup and one after each cycle")
    check(server.ops().count("state") == 6 and calls["memory"] == 7, "the cycle's steps run once per cycle")
    check(records[-1]["memory"]["managed"]["live"] == 17 * MB, "the reading is the memory step's result")
    check(summary["cycles"] == [3, 6] and summary["figures"]["managed.live"]["slope_per_cycle"] == MB,
          "the summary is written beside the readings")

    refused = FakeServer(lambda request: {"ok": True, "result": {}}, capabilities=("speed",))
    with tempfile.TemporaryDirectory() as directory:
        root = Path(directory)
        (root / "cycle.steps").write_text("state\n", encoding="utf-8")
        core.connect = lambda target: core.Client(refused.port, "secret")
        core.load_profile = lambda: core.Profile(points={})
        try:
            check(raises(soak.run, "native", None, root / "cycle.steps", 3, 1, "test", True, contains="memory"),
                  "a target without the memory step is refused before anything runs")
        finally:
            core.connect, core.load_profile = real_connect, real_profile


def main():
    test_flatten()
    test_slope()
    test_summarize()
    test_run_against_fake_server()
    print("FAILURES:", len(FAILS))
    return 1 if FAILS else 0


if __name__ == "__main__":
    sys.exit(main())
