#!/usr/bin/env python3
"""Parse SYS4INI.BIN (Eushully AGE asset index) -> build/games/<game>/asset-index.json.

SYS4INI.BIN is the authoritative directory the game (and BinExtractALF, which is
based on asmodean's exs4alf) uses to locate every asset inside the DATA*.ALF
archives. It maps  name <-> archive <-> offset <-> size  and is the reusable
"answer key" for resId->file resolution (see docs/asset-resolution-re.md): it
both names every asset and gives archive-offset->name (to rescue noisy Frida
file-I/O offsets).

Container format (little-endian x86): a signature ("S4IC422 "), the title, a few numbers, then the length of an LZSS stream
and the stream itself, to EOF. tools/sys_generation.py has the offsets, which in a SYS5 file are those of a UTF-16 header.

The LZSS stream (GARbro-style: 0x1000 ring buffer, zero-filled, init pos 0xFEE,
control bits LSB->MSB, 1=literal, 0=two-byte back-reference: offset=(hi&0xf0)<<4
| lo, length=3+(hi&0xf)) begins with a plain directory:

    uint32   arc_count
    { char name[256] } x arc_count        archive filenames (DATA1.ALF ..); a SYS5 char is two bytes
    uint32   file_count
    { char name[64]; uint32 arc_id;       one record per asset
      uint32 file_number; uint32 offset;
      uint32 size } x file_count          (80 bytes each, 144 in SYS5)

The directory is followed by VM-bank metadata and a per-game engine-settings
trailer (docs/sys4-format-notes.md). This tool emits only the asset directory;
`read_settings()` returns the trailer's ordered pairs for other tools (the native
driver derives the save root from USEAPPDATAFOLDER/REGFILEPATH).

Entries whose name is "@" are placeholders and skipped (matches GARbro/exs4alf).

A record at offset 0xffffffff only names a file: no archive holds it (docs/sys4-format-notes.md, "SYS3 catalogs and
scripts").

Usage: py -3.11 -X utf8 tools/parse_sys4ini.py [--check] [--extract]
  --check    cross-validate against the extracted/ ground truth and .ALF sizes
  --extract  write every archived record to <extracted root>/<archive>/<name>, the append catalogs' records too, from
             the install's own archives (bin/BinExtractALF.exe does not read a SYS3 catalog). A file already there with
             the record's size is kept.
"""
from __future__ import annotations
import json
import struct
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import paths
import sys_generation
from sys_generation import ARCHIVE_NAME_LENGTH, FILE_NAME_LENGTH, FileText

FRAME_SIZE = 0x1000
FRAME_INIT_POS = 0xFEE
NO_FILE = 0xFFFFFFFF                # a record's offset when no archive holds the file it names


def lzss_decompress(src: bytes) -> bytes:
    """GARbro-compatible LZSS (0x1000 ring buffer, init pos 0xFEE, threshold 3)."""
    frame = bytearray(FRAME_SIZE)          # zero-filled
    fpos = FRAME_INIT_POS
    out = bytearray()
    i, n = 0, len(src)
    while i < n:
        ctl = src[i]; i += 1
        for bit in (1, 2, 4, 8, 0x10, 0x20, 0x40, 0x80):
            if ctl & bit:                  # literal
                if i >= n:
                    return bytes(out)
                b = src[i]; i += 1
                out.append(b)
                frame[fpos] = b; fpos = (fpos + 1) & 0xFFF
            else:                          # back-reference
                if i + 1 >= n:
                    return bytes(out)
                lo, hi = src[i], src[i + 1]; i += 2
                off = ((hi & 0xF0) << 4) | lo
                for _ in range(3 + (hi & 0x0F)):
                    b = frame[off & 0xFFF]; off += 1
                    out.append(b)
                    frame[fpos] = b; fpos = (fpos + 1) & 0xFFF
    return bytes(out)


def _entry_format(text: FileText) -> str:
    """A file record: name, arc_id, file_number, offset, size."""
    return f"<{FILE_NAME_LENGTH * text.character_size}s4I"


def _decompressed(path: Path) -> tuple[bytes, bytes, int, FileText]:
    """(raw file, decompressed stream, packed size, how it holds text) of a catalog of either kind."""
    raw = path.read_bytes()
    generation = sys_generation.of_append(raw)
    header_of = sys_generation.append_header if generation else sys_generation.list_header
    generation = generation or sys_generation.of_catalog(raw)
    if generation is None:
        raise SystemExit(f"{path.name}: unknown signature {raw[:8]!r}")
    header = header_of(generation.text)
    packed_size = struct.unpack_from("<I", raw, header.packed_size_at)[0]
    stream = raw[header.stream_at: header.stream_at + packed_size]
    if len(stream) != packed_size:
        raise SystemExit(f"{path.name}: packed stream truncated "
                         f"({len(stream)} of {packed_size} bytes)")
    return raw, lzss_decompress(stream), packed_size, generation.text


def append_selector(path: Path) -> int | None:
    """The selector an append catalog mounts at, or None for a file that is none."""
    raw = path.read_bytes()
    generation = sys_generation.of_append(raw)
    if generation is None:
        return None
    at = sys_generation.append_header(generation.text).selector_at
    return int.from_bytes(raw[at:at + 4], "little") if len(raw) >= at + 4 else None


def directory_end(blob: bytes, text: FileText) -> int:
    """Offset just past the archive-name list and the file records."""
    (arc_count,) = struct.unpack_from("<I", blob, 0)
    p = 4 + arc_count * ARCHIVE_NAME_LENGTH * text.character_size
    (file_count,) = struct.unpack_from("<I", blob, p)
    return p + 4 + file_count * struct.calcsize(_entry_format(text))


def settings_trailer(blob: bytes, offset: int, text: FileText) -> list[tuple[str, str]]:
    """Ordered (key, value) pairs after the directory: bgm_track_lists_bytes:u32, the two BGM track lists,
    settings_string_characters:u32 (bytes in cp932), pair_count:u32, then NUL-terminated key/value strings. Returns [] when the stream ends at the directory (append S4AC catalogs)."""
    if offset + 4 > len(blob):
        return []
    (track_list_bytes,) = struct.unpack_from("<I", blob, offset)
    p = offset + 4 + track_list_bytes
    if p + 8 > len(blob):
        raise ValueError(f"settings trailer truncated at {p:#x}")
    characters, count = struct.unpack_from("<II", blob, p)
    string_bytes = characters * text.character_size
    p += 8
    strings = blob[p:p + string_bytes]
    if len(strings) != string_bytes:
        raise ValueError(f"settings strings truncated ({len(strings)} of {string_bytes} bytes)")
    fields = text.strings(strings)
    if len(fields) != 2 * count:
        raise ValueError(f"settings trailer holds {len(fields)} strings, expected {2 * count}")
    return list(zip(fields[::2], fields[1::2]))


def read_settings(path: Path) -> list[tuple[str, str]]:
    """The per-game engine-settings pairs of a game's own catalog, in file order."""
    _, blob, _, text = _decompressed(path)
    return settings_trailer(blob, directory_end(blob, text), text)


def parse(path: Path) -> dict:
    raw, blob, packed_size, text = _decompressed(path)
    magic = text.magic(raw)
    archive_name_size, entry_format = ARCHIVE_NAME_LENGTH * text.character_size, _entry_format(text)
    entry_size = struct.calcsize(entry_format)

    p = 0
    (arc_count,) = struct.unpack_from("<I", blob, p); p += 4
    if not 0 < arc_count < 0x1000:
        raise SystemExit(f"{path.name}: implausible arc_count {arc_count}")
    archives = []
    for _ in range(arc_count):
        archives.append(text.field(blob[p:p + archive_name_size])); p += archive_name_size

    (file_count,) = struct.unpack_from("<I", blob, p); p += 4
    if not 0 < file_count < 0x400000:
        raise SystemExit(f"{path.name}: implausible file_count {file_count}")
    need = p + file_count * entry_size
    if need > len(blob):
        raise SystemExit(f"{path.name}: directory truncated (need {need}, "
                         f"have {len(blob)} decompressed bytes)")

    files = []
    for i in range(file_count):
        name_b, arc_id, file_number, offset, size = struct.unpack_from(entry_format, blob, p)
        p += entry_size
        name = text.field(name_b)
        if name == "@" or not name:
            continue
        files.append({
            # raw_index = the record's 0-based position in the SYS4INI table INCLUDING '@'
            # placeholders. This is the engine's universal file id: `call-script <id>` and every
            # script/asset load index by it (engine FUN_0044f390: record = base + id*0x50). It is
            # NOT the same as this entry's position in `files` (which omits placeholders).
            "raw_index": i,
            "name": name,
            "archive": archives[arc_id] if 0 <= arc_id < arc_count else None,
            "arc_id": arc_id,
            "file_number": file_number,
            "offset": offset,
            "size": size,
        })

    return {
        "source": path.name,
        "magic": magic,
        "packed_size": packed_size,
        "decompressed_size": len(blob),
        "archive_count": arc_count,
        "archives": archives,
        "file_count": file_count,
        "entry_count": len(files),
        "files": files,
    }


def check(index: dict) -> int:
    """Cross-validate against extracted/ counts and real .ALF file sizes."""
    problems = 0
    per_arc: dict[str, int] = {}
    for f in index["files"]:
        per_arc[f["archive"]] = per_arc.get(f["archive"], 0) + 1

    print("per-archive entry counts (from SYS4INI):")
    for a in index["archives"]:
        print(f"  {a:<16} {per_arc.get(a, 0)}")
    named = [f["name"] for f in index["files"] if f["offset"] == NO_FILE]
    if named:
        print(f"  {len(named)} records only name a file: {', '.join(named[:5])}{', …' if len(named) > 5 else ''}")

    # 1) offset+size must fit inside the real archive on disk.
    for a in index["archives"]:
        alf = paths.GAME_DIR / a
        if not alf.exists():
            print(f"  ! archive not on disk: {a}")
            continue
        asize = alf.stat().st_size
        over = [f for f in index["files"]
                if f["archive"] == a and f["offset"] != NO_FILE and f["offset"] + f["size"] > asize]
        if over:
            problems += len(over)
            print(f"  ! {a}: {len(over)} entries run past EOF ({asize} bytes); "
                  f"e.g. {over[0]['name']} @ {over[0]['offset']}+{over[0]['size']}")
        else:
            print(f"  ok {a}: all entries within {asize} bytes")

    # 2) spot-check extracted-folder file sizes against the index (name -> size).
    by_name = {f["name"].upper(): f for f in index["files"]}
    checked = mismatch = 0
    for a in index["archives"]:
        folder = paths.EXTRACTED / Path(a).stem
        if not folder.is_dir():
            continue
        for fp in list(folder.glob("*"))[:200]:
            if not fp.is_file():
                continue
            e = by_name.get(fp.name.upper())
            if e is None:
                continue
            checked += 1
            if e["size"] != fp.stat().st_size:
                mismatch += 1
                if mismatch <= 5:
                    print(f"  ! size mismatch {fp.name}: index {e['size']} "
                          f"vs extracted {fp.stat().st_size}")
    print(f"size spot-check: {checked} matched by name, {mismatch} size mismatches")
    problems += mismatch
    print("CHECK OK" if problems == 0 else f"CHECK: {problems} problems")
    return problems


def extract(index: dict, game_dir: Path, target: Path) -> tuple[int, int]:
    """Writes the archived records of ``index`` to ``target/<archive>/<name>`` and returns (written, kept). A name that
    would leave its folder, or that two records of one archive share, is refused before anything is written."""
    plan: dict[Path, tuple[str, int, int]] = {}
    for f in index["files"]:
        if f["offset"] == NO_FILE:
            continue
        if f["archive"] is None or Path(f["name"]).name != f["name"] or ":" in f["name"] or "\\" in f["name"]:
            raise SystemExit(f"record {f['raw_index']} names no file of an archive: {f['name']!r}")
        path = target / Path(f["archive"]).stem / f["name"]
        if path in plan:
            raise SystemExit(f"two records are {path}")
        plan[path] = (f["archive"], f["offset"], f["size"])
    written = kept = 0
    archives = {name: (game_dir / name).open("rb") for name in {archive for archive, _, _ in plan.values()}}
    try:
        for path, (archive, offset, size) in plan.items():
            if path.is_file() and path.stat().st_size == size:
                kept += 1
                continue
            source = archives[archive]
            source.seek(offset)
            data = source.read(size)
            if len(data) != size:
                raise SystemExit(f"{path.name}: {archive} ends inside it")
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
            written += 1
    finally:
        for source in archives.values():
            source.close()
    return written, kept


def main() -> int:
    do_check = "--check" in sys.argv[1:]
    src = paths.CONTEXT.sys4ini
    if not src.exists():
        raise SystemExit(f"not found: {src}")
    index = parse(src)
    print(f"{index['source']}: magic={index['magic']!r} "
          f"packed={index['packed_size']} -> {index['decompressed_size']} bytes")
    print(f"archives ({index['archive_count']}): {index['archives']}")
    print(f"files: {index['file_count']} declared, {index['entry_count']} real "
          f"(after skipping '@' placeholders)")
    for f in index["files"][:5]:
        print(f"  {f['name']:<16} {f['archive']:<12} "
              f"off={f['offset']:>12} size={f['size']:>10} #{f['file_number']}")

    out = paths.BUILD / "asset-index.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(index, ensure_ascii=False, indent=1), encoding="utf-8")
    print(f"-> {out.relative_to(paths.REPO)}")

    # call-script id -> name map (raw_index keyed). `call-script <id>` (opcode 0x03) is a direct
    # raw index into the SYS4INI file table, so this IS the call-graph name registry that
    # name-resolution.md #1 needed (confirmed via native-RE, see docs/engine-re.md). sys4load reads
    # it to annotate `call-script 0x1ab =ADDITEM`.
    cs = {str(f["raw_index"]): f["name"] for f in index["files"]}
    # Append catalogs: a nonzero high byte selects the AAI mounted at that selector
    # (append_selector) and the low 24 bits index its table (docs/asset-resolution-re.md). As in the native
    # mount loop, a later catalog with the same selector replaces the earlier one.
    appends: dict[int, dict] = {}
    for catalog_path in sorted(paths.GAME_DIR.glob("*.AAI")):
        selector = append_selector(catalog_path)
        if selector is not None and 0 < selector < 0x80:
            appends[selector] = parse(catalog_path)
    for selector, catalog in sorted(appends.items()):
        for f in catalog["files"]:
            cs[str((selector << 24) | f["raw_index"])] = f["name"]
    cs_out = paths.BUILD / "callscript-names.json"
    cs_out.write_text(json.dumps(cs, ensure_ascii=False, indent=0), encoding="utf-8")
    print(f"-> {cs_out.relative_to(paths.REPO)} ({len(cs)} ids)")

    if "--extract" in sys.argv[1:]:
        done = [extract(catalog, paths.GAME_DIR, paths.EXTRACTED) for catalog in (index, *appends.values())]
        print(f"-> {paths.EXTRACTED} ({sum(written for written, _ in done)} files written, "
              f"{sum(kept for _, kept in done)} already there)")

    if do_check:
        print("--- validation ---")
        return 1 if check(index) else 0
    return 0


if __name__ == "__main__":
    sys.exit(main())
