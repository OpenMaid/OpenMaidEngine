"""The SYS generations and what each one's files look like: the runtime's SysGeneration, FileText, CatalogHeaderLayout and
ScriptHeaderLayout (engine/Ome.Engine/Sys4), for the tools. docs/sys4-format-notes.md has the formats themselves.

A generation's files hold text in cp932 up to SYS4 and in UTF-16 in SYS5, their magics and names included, so every offset
after a name follows from how many bytes a character takes. Nothing here imports another tool.
"""
from __future__ import annotations

from dataclasses import dataclass

MAGIC_LENGTH = 8            # characters
ARCHIVE_NAME_LENGTH = 256
FILE_NAME_LENGTH = 64
LENGTH_FIELD = 6            # F6 of a script's header


@dataclass(frozen=True)
class FileText:
    """How a generation's files hold text."""
    encoding: str
    character_size: int     # bytes a character of a fixed-size field takes

    @property
    def magic_size(self) -> int:
        return MAGIC_LENGTH * self.character_size

    def until_nul(self, data: bytes) -> bytes | None:
        """The bytes before the first NUL character, or None when there is none."""
        size = self.character_size
        if size == 1:
            return None if (at := data.find(0)) < 0 else data[:at]
        for k in range(0, len(data) - size + 1, size):
            if not any(data[k:k + size]):
                return data[:k]
        return None

    def field(self, data: bytes) -> str:
        """A fixed-size field's text: up to its NUL, whatever the bytes after it hold, or all of it."""
        text = self.until_nul(data)
        return (data if text is None else text).decode(self.encoding, errors="replace")

    def strings(self, data: bytes) -> list[str]:
        """The texts of a block of NUL-terminated strings, which must end with a NUL."""
        text = data.decode(self.encoding)
        if text and not text.endswith("\0"):
            raise ValueError("the last string is not NUL-terminated")
        return text.split("\0")[:-1]

    def magic(self, data: bytes) -> str:
        """A file's eight-character magic, its trailing space included."""
        return self.field(data[:self.magic_size])


CP932 = FileText("cp932", 1)
UTF16 = FileText("utf-16-le", 2)


@dataclass(frozen=True)
class Generation:
    id: str
    catalog_file: str
    catalog_magic: str
    append_magic: str
    script_family: str
    settings_file: str
    text: FileText


SYS3 = Generation("SYS3", "SYS3INI.BIN", "S3IC", "S3AC", "SYS3", "SYS3REG.INI", CP932)
SYS4 = Generation("SYS4", "SYS4INI.BIN", "S4IC", "S4AC", "SYS4", "SYS4REG.INI", CP932)
SYS5 = Generation("SYS5", "SYS5INI.BIN", "S5IC", "S5AC", "SYS5", "SYS5REG.INI", UTF16)

# In the order a root's catalog is looked for: a later generation's first.
ALL = (SYS5, SYS4, SYS3)


def _of(data: bytes, mark: str) -> Generation | None:
    return next((known for known in ALL if data.startswith(getattr(known, mark).encode(known.text.encoding))), None)


def of_catalog(data: bytes) -> Generation | None:
    return _of(data, "catalog_magic")


def of_append(data: bytes) -> Generation | None:
    return _of(data, "append_magic")


def of_script(data: bytes) -> Generation | None:
    return _of(data, "script_family")


def of_revision(revision: str) -> Generation | None:
    """The generation of a script whose magic, or whose ABI's id, reads `revision` (SYS4433)."""
    return next((known for known in ALL if revision.startswith(known.script_family)), None)


@dataclass(frozen=True)
class CatalogHeader:
    """Where a catalog's header has its fields, in bytes; None for one its kind lacks."""
    title_at: int
    title_size: int
    sizes_at: int                       # the directory's expanded size, twice, then its packed size
    saved_prefix_at: int | None = None  # a list's six counts of saved cells, its default screen, its six bank sizes
    canvas_at: int | None = None
    bank_sizes_at: int | None = None
    selector_at: int | None = None      # an append's

    @property
    def packed_size_at(self) -> int:
        return self.sizes_at + 8

    @property
    def stream_at(self) -> int:
        return self.sizes_at + 12


def list_header(text: FileText) -> CatalogHeader:
    """The header of a game's own list, whose title has 232 characters."""
    size = 232 * text.character_size
    after = text.magic_size + size
    return CatalogHeader(text.magic_size, size, after + 0x3C, after, after + 0x18, after + 0x24)


def append_header(text: FileText) -> CatalogHeader:
    """The header of an append catalog, whose title has 256 characters."""
    size = 256 * text.character_size
    after = text.magic_size + size
    return CatalogHeader(text.magic_size, size, after + 4, selector_at=after)


def length_field_at(text: FileText) -> int:
    """Where a script's header has its length field, which counts the bytes from itself to the body."""
    return text.magic_size + LENGTH_FIELD * 4
