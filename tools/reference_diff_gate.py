#!/usr/bin/env python3
"""The reference-diff gate: drive the Godot port through its game's reference-diff scenario, which compares the GPU
renderer with the reference renderer on the same frames, and fail when a comparison is over its bound.

    py -3.11 -X utf8 tools/reference_diff_gate.py [--game ID] [--game-root DIR] [--godot PATH] [--build]

The scenario is tools/drive/scenarios/port/<game>-reference-diff.steps. The gate starts the port on a fresh sandbox
(`drive.py port start`, windowed at the bottom of the z-order, without a build unless --build), runs the scenario
and stops the port whatever the scenario did. A port session already running fails the gate before anything starts,
and is left as it is. validate.py's full level runs it for a game that has the scenario. Shots and the port's log:
build/games/<game>/drive/port/.

Full usage: docs/tools-reference.md ("Game driver").
"""
from __future__ import annotations

import argparse
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import paths  # noqa: E402  (consumes --game and --game-root at import)
import drive  # noqa: E402


def scenario_path(profile_id: str) -> Path:
    """The game's reference-diff scenario, which may not exist."""
    return paths.REPO / "tools" / "drive" / "scenarios" / "port" / f"{profile_id}-reference-diff.steps"


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    # paths.py consumes --game and --game-root at import (paths.CONTEXT); they are listed here for --help.
    parser.add_argument("--game", default=paths.CONTEXT.profile_id, help="game id (common tool-context option)")
    parser.add_argument("--game-root", help="AGE install containing SYS4INI.BIN (common tool-context option)")
    parser.add_argument("--godot", help="Godot .NET console binary (default: OME_GODOT_CONSOLE, then PATH)")
    parser.add_argument("--build", action="store_true",
                        help="build godot/OME.csproj first (default: run the build there is, as validate.py's "
                             "godot-build gate leaves it)")
    arguments = parser.parse_args(argv)
    scenario = scenario_path(paths.CONTEXT.profile_id)
    if not scenario.is_file():
        print(f"reference-diff gate: {paths.CONTEXT.profile_id} has no scenario {scenario}", file=sys.stderr)
        return 1
    start = ["port", "start"]
    if not arguments.build:
        start.append("--no-build")
    if arguments.godot:
        start += ["--godot", arguments.godot]
    if drive.main(start) != 0:
        return 1
    try:
        ran = drive.main(["port", "run", str(scenario)])
    finally:
        stopped = drive.main(["port", "stop"])
    if ran != 0:
        print(f"reference-diff gate: {scenario.name} failed; the shots are in "
              f"{paths.CONTEXT.game_build / 'drive' / 'port' / 'shots'}", file=sys.stderr)
    return ran or stopped


if __name__ == "__main__":
    sys.exit(main())
