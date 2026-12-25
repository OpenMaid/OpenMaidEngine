#!/usr/bin/env python3
"""Pure tests for tools/parse_sys4ini.py: the extraction of a catalog's records from its archives, on synthetic files.
Run: py -3.11 -X utf8 tools/test_parse_sys4ini.py"""
from __future__ import annotations

import tempfile
import unittest
from pathlib import Path

import parse_sys4ini
import paths


def record(index: int, name: str, offset: int, size: int, archive: str | None = "DA.ALF") -> dict:
    return {"raw_index": index, "name": name, "archive": archive, "arc_id": 0, "file_number": index,
            "offset": offset, "size": size}


class ExtractTests(unittest.TestCase):
    def setUp(self) -> None:
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name)
        self.game = self.root / "game"
        self.out = self.root / "out"
        self.game.mkdir()
        (self.game / "DA.ALF").write_bytes(b"onetwothree")

    def extract(self, *records: dict) -> tuple[int, int]:
        return parse_sys4ini.extract({"files": list(records)}, self.game, self.out)

    def test_records_are_written_by_archive_and_kept_on_a_second_run(self) -> None:
        records = [record(0, "A.BIN", 0, 3), record(1, "B.AGF", 6, 5),
                   record(2, "SAVEX.DAT", parse_sys4ini.NO_FILE, 0)]      # a name without a file
        self.assertEqual((2, 0), self.extract(*records))
        self.assertEqual({"A.BIN": b"one", "B.AGF": b"three"},
                         {path.name: path.read_bytes() for path in (self.out / "DA").iterdir()})
        (self.out / "DA" / "A.BIN").write_bytes(b"short of its size")
        self.assertEqual((1, 1), self.extract(*records))
        self.assertEqual(b"one", (self.out / "DA" / "A.BIN").read_bytes())

    def test_a_name_that_leaves_its_folder_or_repeats_is_refused_before_anything_is_written(self) -> None:
        for bad in (record(1, "../B.BIN", 3, 3), record(1, "..\\B.BIN", 3, 3), record(1, "C:B.BIN", 3, 3),
                    record(1, "A.BIN", 3, 3), record(1, "B.BIN", 3, 3, archive=None)):
            with self.assertRaises(SystemExit):
                self.extract(record(0, "A.BIN", 0, 3), bad)
            self.assertFalse(self.out.exists())

    def test_a_record_past_its_archive_is_refused(self) -> None:
        with self.assertRaises(SystemExit):
            self.extract(record(0, "A.BIN", 8, 9))

    def test_the_scripts_of_a_one_archive_game_are_found(self) -> None:
        self.extract(record(0, "A.BIN", 0, 3))
        context = paths.ToolContext.resolve("maidinbunny", self.game, self.out, environ={})
        self.assertEqual({"A.BIN": self.out / "DA" / "A.BIN"}, paths.scripts(context))
        (self.game / "a.bin").write_bytes(b"loose")
        self.assertEqual({"A.BIN": self.game / "a.bin"}, paths.scripts(context))


if __name__ == "__main__":
    unittest.main()
