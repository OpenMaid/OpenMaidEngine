#!/usr/bin/env python3
"""Pure tests for tools/parse_sys4ini.py: the extraction of a catalog's records from its archives, on synthetic files.
Run: py -3.11 -X utf8 tools/test_parse_sys4ini.py"""
from __future__ import annotations

import struct
import tempfile
import unittest
from pathlib import Path

import parse_sys4ini
import paths
import sys_generation


def record(index: int, name: str, offset: int, size: int, archive: str | None = "DA.ALF") -> dict:
    return {"raw_index": index, "name": name, "archive": archive, "arc_id": 0, "file_number": index,
            "offset": offset, "size": size}


def catalog(generation: sys_generation.Generation, append: bool, names: list[str], pairs: list[tuple[str, str]]) -> bytes:
    """A catalog of one archive, packed as literals; an append has selector 3 and no trailer."""
    text = generation.text

    def name(value: str, length: int) -> bytes:
        # A leftover after the NUL, as the installed files have.
        return (value + "\0残").encode(text.encoding).ljust(length * text.character_size, b"\0")

    blob = struct.pack("<I", 1) + name("DA.ALF", 256) + struct.pack("<I", len(names))
    blob += b"".join(name(value, 64) + struct.pack("<4I", 0, k, 8 * k, 8) for k, value in enumerate(names))
    if not append:
        strings = "".join(f"{key}\0{value}\0" for key, value in pairs).encode(text.encoding)
        blob += struct.pack("<III", 0, len(strings) // text.character_size, len(pairs)) + strings
    packed = b"".join(b"\xff" + blob[k:k + 8] for k in range(0, len(blob), 8))
    header = (sys_generation.append_header if append else sys_generation.list_header)(text)
    out = bytearray(header.stream_at)
    magic = (generation.append_magic if append else generation.catalog_magic) + "502 "
    out[:text.magic_size] = magic.encode(text.encoding)
    out[header.title_at:header.title_at + 8 * text.character_size] = name("題名", 8)
    if append:
        struct.pack_into("<I", out, header.selector_at, 3)
    struct.pack_into("<III", out, header.sizes_at, len(blob), len(blob), len(packed))
    return bytes(out) + packed


class CatalogTests(unittest.TestCase):
    def test_the_headers_offsets_are_the_installed_files(self) -> None:
        for text, base, append in ((sys_generation.CP932, (0xF0, 0x108, 0x114, 0x12C, 0x134, 0x138), (0x108, 0x10C, 0x114, 0x118)),
                                   (sys_generation.UTF16, (0x1E0, 0x1F8, 0x204, 0x21C, 0x224, 0x228), (0x210, 0x214, 0x21C, 0x220))):
            header = sys_generation.list_header(text)
            self.assertEqual(base, (header.saved_prefix_at, header.canvas_at, header.bank_sizes_at, header.sizes_at,
                                    header.packed_size_at, header.stream_at))
            header = sys_generation.append_header(text)
            self.assertEqual(append, (header.selector_at, header.sizes_at, header.packed_size_at, header.stream_at))

    def test_a_catalog_of_each_text_reads(self) -> None:
        pairs = [("SCREENX", "1600"), ("FONT", "メイリオ"), ("EMPTY", "")]
        with tempfile.TemporaryDirectory() as directory:
            for generation in (sys_generation.SYS4, sys_generation.SYS5):
                path = Path(directory) / generation.catalog_file
                path.write_bytes(catalog(generation, False, ["A.BIN", "@", "絵.AGF"], pairs))
                index = parse_sys4ini.parse(path)
                self.assertEqual((generation.catalog_magic + "502 ", ["DA.ALF"]), (index["magic"], index["archives"]))
                self.assertEqual([(0, "A.BIN", 0), (2, "絵.AGF", 16)],
                                 [(f["raw_index"], f["name"], f["offset"]) for f in index["files"]])
                self.assertEqual(pairs, parse_sys4ini.read_settings(path))
                self.assertIsNone(parse_sys4ini.append_selector(path))
                path.write_bytes(catalog(generation, True, ["$3$A.BIN"], []))
                self.assertEqual(3, parse_sys4ini.append_selector(path))
                self.assertEqual(["$3$A.BIN"], [f["name"] for f in parse_sys4ini.parse(path)["files"]])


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
