#!/usr/bin/env python3
"""Focused sys4load regressions. Run: py -3.11 -X utf8 tools/test_sys4load.py"""
import struct
from pathlib import Path

from sys4load import (RAW_BASE, Instruction, Sys4Script, _decode_string, decode_text, encode_text,
                      is_single_byte_unit, load_bytes, render_listing, render_summary)


def test_semantic_annotation_uses_generated_registry() -> None:
    fields = (0,) * 13
    script = Sys4Script(
        Path("FRONTIER.BIN"), fields, (0x24,), magic="SYS4433 ",
        instructions=[Instruction(0, 0x24, "u00418A90", [])], code_end=1)

    listing = render_listing(script)

    assert "fade-surface-out-to-white" in listing
    assert "; op 0x24 investigated" in listing


def test_strings_keep_every_byte() -> None:
    # FileTextTests.KeepsBytesOutsideJisX0208ByteForByte, the runtime's twin.
    raw = bytes.fromhex("8740 FA40 ED40 F040 EB40 8041 A042 FD43 8120 00")
    padded = raw + bytes(-len(raw) % 4)
    dwords = [x ^ 0xFFFFFFFF for x in struct.unpack(f"<{len(padded) // 4}I", padded)]
    text, ndwords = _decode_string(dwords, 0)
    assert [ord(c) for c in text] == [
        0x2460, 0x2170, RAW_BASE + 0xED40, 0xE000, RAW_BASE + 0xEB40, RAW_BASE + 0x8041, 0xF8F0, 0x42,
        RAW_BASE + 0xFD43, RAW_BASE + 0x8120]
    assert ndwords == 5
    assert encode_text(text) == raw[:-1]


def test_every_unit_round_trips_as_windows_encodes() -> None:
    for lead in range(0x80, 0x100):
        if is_single_byte_unit(lead):
            continue
        for trail in range(1, 0x100):
            unit = bytes([lead, trail])
            text = decode_text(unit)
            assert len(text) == 1 and encode_text(text) == unit, unit.hex()
    # A character with a NEC-selected IBM and an IBM code takes the IBM one, as Windows' code page does.
    assert decode_text(bytes.fromhex("FA5C")) == "纊"
    assert encode_text("纊") == bytes.fromhex("FA5C")
    assert decode_text(bytes.fromhex("ED40")) == chr(RAW_BASE + 0xED40)
    assert decode_text(b"A\x82") == "A" + chr(RAW_BASE + 0x82)


def _script(magic: bytes, tables: int, length: int | None = None) -> bytes:
    """`exit` twice, a read-message entry and a call-script entry; a T3 entry too when the header has three tables."""
    code = [2, 2]
    body = code + [0, 1] + ([1] if tables == 3 else [])
    fields = [0] * 6 + [length if length is not None else 4 + 8 * tables, 1, 2, 1, 3]
    if tables == 3:
        fields += [1, 4]
    return magic + struct.pack(f"<{len(fields)}I", *fields) + struct.pack(f"<{len(body)}I", *body)


def test_a_sys5_script_reads_its_magic_and_strings_as_utf16() -> None:
    texts = ("「あ", "", "a\ud842")       # an odd and an even length, an empty one, a lone surrogate
    pool, starts = b"", []
    for text in texts:
        starts.append(3 * len(texts) + len(pool) // 4)
        raw = (text + "\0").encode("utf-16-le", "surrogatepass")
        pool += raw + bytes(-len(raw) % 4)
    code = [word for start in starts for word in (0x4, 2, start)]
    body = struct.pack(f"<{len(code)}I", *code) + bytes(byte ^ 0xFF for byte in pool)
    end = len(body) // 4
    script = load_bytes("SYS5502 ".encode("utf-16-le")
                        + struct.pack("<13I", *([0] * 6), 0x1C, 0, end, 0, end, 0, end) + body)
    assert (script.magic, script.body_off) == ("SYS5502 ", 0x44)
    assert [script.strings[start][0] for start in starts] == list(texts)
    assert [script.strings[start][1] for start in starts] == [2, 1, 2]


def test_both_script_headers_read() -> None:
    three, two = load_bytes(_script(b"SYS4422 ", 3)), load_bytes(_script(b"SYS3087 ", 2))
    assert (three.body_off, two.body_off) == (0x3C, 0x34)
    assert [ins.opcode for ins in two.instructions] == [2, 2] == [ins.opcode for ins in three.instructions]
    assert three.table_entries("T3") == (1,) and three.t2 == (1, 3, 4)
    assert two.table_entries("T3") == () and two.t2 == (1, 3, 4) and two.fields[11:] == (0, 0)
    assert two.dword_to_file_off(2) == 0x34 + 8
    assert "table T3    none" in render_summary(two)

    for data, wanted in ((_script(b"SYS4422 ", 3, length=0), "header length"), (_script(b"SYS5502 ", 3), "bad magic"),   # SYS5's, but not in its text
                         (_script(b"SYS6000 ", 3), "bad magic")):
        try:
            load_bytes(data)
        except ValueError as error:
            assert wanted in str(error), error
        else:
            raise AssertionError(f"a script with {wanted} was read")


if __name__ == "__main__":
    test_both_script_headers_read()
    test_a_sys5_script_reads_its_magic_and_strings_as_utf16()
    test_semantic_annotation_uses_generated_registry()
    test_strings_keep_every_byte()
    test_every_unit_round_trips_as_windows_encodes()
    print("ok: sys4load semantic annotation, strings")
