#!/usr/bin/env python3
"""Synthetic tests for which *INIT extractions global_map.py labels from (no game content).
Run: py -3.11 -X utf8 tools/test_global_map.py"""
import json
import os
import sys
import tempfile
from pathlib import Path

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import global_map

FAILS = []


def check(cond, msg):
    print(("  ok  " if cond else " FAIL ") + msg)
    if not cond:
        FAILS.append(msg)


def write(folder: Path, stem: str, table: str, source: str | None, fields: list[dict], **extra):
    data = {"table": table, "records": [{"fields": f} for f in fields], **extra}
    if source is not None:
        data["source"] = source
    (folder / f"{stem}.json").write_text(json.dumps(data), encoding="utf-8")


def test_only_default_named_extractions_of_their_own_table():
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        write(folder, "BTINIT", "BTINIT", "BTINIT.BIN", [{"0x100": 1}])
        write(folder, "APPEND01-BTINIT", "BTINIT", "$1$BTINIT.BIN", [{"0x100": 2}])
        write(folder, "MERGED-BTINIT", "BTINIT", "init-image", [{"0x100": 3}])
        write(folder, "BTINIT-probe", "BTINIT", "BTINIT.BIN", [{"0x900": 1}])           # an OUTNAME experiment
        write(folder, "APPEND01-STINIT", "STINIT", "$1$STINIT2.BIN", [{"0x901": 1}])   # another table's script
        write(folder, "STINIT2", "STINIT", "STINIT2.BIN", [{"0x902": 1}])             # name and table disagree
        (folder / "BTINIT.layout.json").write_text(json.dumps({"table": "BTINIT"}), encoding="utf-8")
        names = [path.name for path, _ in global_map.init_table_files(folder)]
        check(names == ["BTINIT.json", "MERGED-BTINIT.json", "APPEND01-BTINIT.json"],
              f"the base, merged and append extractions are read, base first ({names})")
        labels = global_map.from_init_tables(folder)
        check(0x100 in labels and not {0x900, 0x901, 0x902} & set(labels),
              "an experiment's, a mislabelled file's and a misnamed file's columns label nothing")


def test_the_base_table_decides_a_columns_density():
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        # Four base records, one writing 0x200: sparse in the table. The append's one record writes it: dense there.
        write(folder, "UNINIT", "UNINIT", "UNINIT.BIN", [{"0x200": 1}, {"0x300": 1}, {"0x300": 2}, {"0x300": 3}])
        write(folder, "APPEND01-UNINIT", "UNINIT", "$1$UNINIT.BIN", [{"0x200": 9}])
        labels = global_map.from_init_tables(folder)
        check(labels[0x200][0].endswith("?") and labels[0x200][2] == "low",
              f"a column sparse in the base table stays low confidence whatever the append writes ({labels[0x200]})")
        check(labels[0x300][2] == "med", "a column dense in the base table is medium confidence")


if __name__ == "__main__":
    test_only_default_named_extractions_of_their_own_table()
    test_the_base_table_decides_a_columns_density()
    print(f"\n{len(FAILS)} failures")
    sys.exit(1 if FAILS else 0)
