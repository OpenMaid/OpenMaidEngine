"""Compare the Lua library's number text with C's "%.14g", the format Lua 5.2 writes a number in.

Reads the file the Lua spike's ``number-text`` command writes (docs/superpowers/plans/2026-11-14-lua-scripting.md,
section 5.5): one line a value, with its class, the number in round-trip form and the text ``tostring`` gave it.
Prints, for each class, how many values there are, how many texts differ from "%.14g", and the first that does.
Python's "%.14g" is the reference: it rounds correctly, as glibc's and the UCRT's printf do. A NaN's sign is the
processor's, so "nan" and "-nan" both pass. Exits 1 when ``--strict`` is given and any text differs.
"""
from __future__ import annotations

import argparse
import math
import sys
from pathlib import Path

from paths import SHARED_BUILD


def reference(value: float) -> tuple[str, ...]:
    if math.isnan(value):
        return ("nan", "-nan")
    return ("%.14g" % value,)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("file", nargs="?", type=Path, default=SHARED_BUILD / "lua-conformance" / "number-text.tsv")
    parser.add_argument("--strict", action="store_true", help="exit 1 when any text differs")
    arguments = parser.parse_args()

    classes: dict[str, list[tuple[str, str, tuple[str, ...]]]] = {}
    for line in arguments.file.read_text(encoding="utf-8").splitlines():
        name, number, text = line.split("\t")
        value = float(number.replace("Infinity", "inf").replace("NaN", "nan"))
        classes.setdefault(name, []).append((number, text, reference(value)))

    differing = 0
    for name, values in classes.items():
        wrong = [(number, text, expected) for number, text, expected in values if text not in expected]
        differing += len(wrong)
        share = f"{100 * len(wrong) / len(values):.0f} %" if wrong else "none"
        example = f"   {wrong[0][0]} reads {wrong[0][1]}, %.14g gives {wrong[0][2][0]}" if wrong else ""
        print(f"{len(values):6d}  {len(wrong):6d}  {share:>5}  {name}{example}")
    print(f"{sum(len(v) for v in classes.values())} values, {differing} differ from %.14g")
    return 1 if arguments.strict and differing else 0


if __name__ == "__main__":
    sys.exit(main())
