"""Shared game-aware path context for repository tools.

Every path is derived from this file. Tools may be invoked with the common options
``--game`` (``--profile``, its old spelling, is refused: it names a player profile now), ``--game-root``, and
``--extracted-root``; this module consumes those options once, by their exact names, and
exposes one immutable :class:`ToolContext`. With no options or environment variables, the
historical Himegari workspace remains the default.

Engine-wide generated ABI artifacts live directly in ``build/``. Game-derived
catalogs, corpora, maps, traces, and reports live in ``build/games/<game>/``.
"""
from __future__ import annotations

import argparse
import json
import os
import re
import sys
from dataclasses import dataclass
from pathlib import Path
from typing import Mapping, Sequence

import sys_generation

REPO = Path(__file__).resolve().parent.parent
WORKSPACE = REPO.parent
VM_MAP = REPO / "vm-map"
BIN = REPO / "bin"
SHARED_BUILD = REPO / "build"
PROFILE_MANIFEST_DIR = REPO / "engine" / "Ome.Engine" / "Profiles"

# Every install sits in one folder beside the repository, each under a name of its own. A game's conventional
# install is GAMES/<game id>, so a new game adds no entry here. An install with no profile of its own sits beside
# them: another install of a game (games/kamidori-translated) or a reference-only one (REFERENCE_INSTALLS).
GAMES = WORKSPACE / "games"


def conventional_game_root(game_id: str) -> Path:
    """The conventional install of a game: ``<workspace>/games/<game id>``."""
    return GAMES / game_id


_CONVENTIONAL_EXTRACTED_ROOTS = {
    "himegari": WORKSPACE / "extracted",
    "kamidori": WORKSPACE / "extracted-kamidori",
}

# Installs kept only for native-engine RE, with no port profile: reference id -> pristine install. Their scratch
# copies and engine dumps live in ENGINES_BUILD/<id>/ (tools/native_scratch.py and tools/frida/dump_engine.py
# take ``--reference ID``).
REFERENCE_INSTALLS: dict[str, Path] = {}   # none now: every install has a profile
ENGINES_BUILD = SHARED_BUILD / "engines"


def reference_install(reference_id: str) -> Path:
    """The pristine install of a reference-only game (REFERENCE_INSTALLS)."""
    if reference_id not in REFERENCE_INSTALLS:
        raise ValueError(f"unknown reference install '{reference_id}'; known: {', '.join(REFERENCE_INSTALLS)}")
    return REFERENCE_INSTALLS[reference_id]


def available_profiles() -> tuple[str, ...]:
    """Return authored profile ids from the same embedded manifests used by the runtime."""
    ids = []
    for manifest_path in sorted(PROFILE_MANIFEST_DIR.glob("*.json")):
        try:
            profile_id = json.loads(manifest_path.read_text(encoding="utf-8"))["id"]
        except (OSError, KeyError, TypeError, json.JSONDecodeError) as error:
            raise ValueError(f"invalid game profile manifest {manifest_path}: {error}") from error
        if not isinstance(profile_id, str) or not profile_id:
            raise ValueError(f"invalid game profile id in {manifest_path}")
        ids.append(profile_id)
    if not ids:
        raise ValueError(f"no game profile manifests found in {PROFILE_MANIFEST_DIR}")
    return tuple(ids)


@dataclass(frozen=True)
class ToolContext:
    """One resolved game/tooling identity. Construction does not require installed content."""

    profile_id: str
    game_root: Path
    extracted_root: Path
    shared_build: Path = SHARED_BUILD

    @property
    def game_build(self) -> Path:
        return self.shared_build / "games" / self.profile_id

    @property
    def data1(self) -> Path:
        """The extracted archive that holds the scripts: DATA1.ALF's folder, or DA.ALF's (めいどいんばに～'s one archive)."""
        folders = [self.extracted_root / name for name in ("DATA1", "DA")]
        return next((folder for folder in folders if folder.is_dir()), folders[0])

    @property
    def globals_toml(self) -> Path:
        """Hand-edited global registry for this game (global addresses are per game)."""
        name = "globals.toml" if self.profile_id == "himegari" else f"globals-{self.profile_id}.toml"
        return VM_MAP / name

    @property
    def global_reference_doc(self) -> Path:
        """Generated human reference for this game's global registry."""
        name = (
            "global-reference.md" if self.profile_id == "himegari"
            else f"global-reference-{self.profile_id}.md"
        )
        return REPO / "docs" / name

    @property
    def patch_point_reference_doc(self) -> Path:
        """Generated human reference for this game's patch points."""
        name = (
            "patch-point-reference.md" if self.profile_id == "himegari"
            else f"patch-point-reference-{self.profile_id}.md"
        )
        return REPO / "docs" / name

    @property
    def sys4ini(self) -> Path:
        """The install's catalog, whichever SYS generation it is of (catalog_file)."""
        return catalog_file(self.game_root)

    @property
    def age_exe(self) -> Path:
        """The install's engine (engine_file)."""
        return engine_file(self.game_root)

    def subprocess_environment(self) -> dict[str, str]:
        """Environment that preserves this exact context in child Python tools."""
        return {
            "OME_PROFILE": self.profile_id,
            "OME_GAME_ROOT": str(self.game_root),
            "OME_EXTRACTED_ROOT": str(self.extracted_root),
        }

    @classmethod
    def resolve(
        cls,
        profile_id: str | None = None,
        game_root: str | os.PathLike[str] | None = None,
        extracted_root: str | os.PathLike[str] | None = None,
        environ: Mapping[str, str] | None = None,
    ) -> "ToolContext":
        env = os.environ if environ is None else environ
        selected = profile_id or env.get("OME_PROFILE") or "himegari"
        profiles = available_profiles()
        if selected not in profiles:
            raise ValueError(
                f"unknown game '{selected}'; available games: {', '.join(profiles)}"
            )

        selected_game_root = (
            game_root
            or env.get("OME_GAME_ROOT")
            or conventional_game_root(selected)
        )
        selected_extracted_root = (
            extracted_root
            or env.get("OME_EXTRACTED_ROOT")
            or _CONVENTIONAL_EXTRACTED_ROOTS.get(selected)
            or WORKSPACE / f"extracted-{selected}"
        )
        return cls(
            selected,
            Path(selected_game_root).expanduser().resolve(strict=False),
            Path(selected_extracted_root).expanduser().resolve(strict=False),
        )


# The catalog of each SYS generation, in the order they are looked for (sys_generation.ALL).
CATALOG_FILES = tuple(generation.catalog_file for generation in sys_generation.ALL)


def catalog_file(root: Path) -> Path:
    """The catalog in an install's root: the first generation's that is there, else where SYS4's would be."""
    return next((root / name for name in CATALOG_FILES if (root / name).is_file()), root / sys_generation.SYS4.catalog_file)


# The engine's executable, in the order it is looked for (the runtime's InstallIntake): 0.87D's is the second.
ENGINE_FILES = ("AGE.EXE", "MAIN.EXE")


def engine_file(root: Path) -> Path:
    """The engine in an install's root: the first name that is there, else where AGE.EXE would be."""
    return next((root / name for name in ENGINE_FILES if (root / name).is_file()), root / ENGINE_FILES[0])


PROFILE_OPTION = "--profile"
PROFILE_REFUSAL = (
    "--profile names a player profile (OME-Tool and Ome.Cli), not the game: a tool takes --game ID, "
    "with --game-root DIR for an install"
)


def _context_from_process(
    argv: Sequence[str], environ: Mapping[str, str] | None = None
) -> tuple[ToolContext, list[str]]:
    """Consume common context flags while leaving every tool-specific argument untouched.

    Names match exactly (``allow_abbrev=False``): argparse's default reads an unambiguous
    prefix, which once read ``--game kamidori`` as ``--game-root kamidori``. The last ``--game``
    wins. ``--profile``, once its old name, names a player profile of OME-Tool and Ome.Cli
    since 2026-11-24 (modding from a release spec §6.3); it is refused here, since parsing
    known arguments would pass it through unread and a tool would run Himegari."""
    parser = argparse.ArgumentParser(add_help=False, allow_abbrev=False)
    for argument in argv:
        if argument == PROFILE_OPTION or argument.startswith(PROFILE_OPTION + "="):
            parser.error(PROFILE_REFUSAL)
    parser.add_argument("--game", dest="game")
    parser.add_argument("--game-root")
    parser.add_argument("--extracted-root")
    arguments, remaining = parser.parse_known_args(list(argv))
    try:
        context = ToolContext.resolve(
            arguments.game, arguments.game_root, arguments.extracted_root, environ
        )
    except ValueError as error:
        parser.error(str(error))
    return context, remaining


CONTEXT, _remaining_arguments = _context_from_process(sys.argv[1:])
sys.argv[1:] = _remaining_arguments

# Compatibility aliases. They are immutable projections of CONTEXT, not editable selection state.
GAME_DIR = CONTEXT.game_root
EXTRACTED = CONTEXT.extracted_root
DATA1 = CONTEXT.data1
GAME_BUILD = CONTEXT.game_build
BUILD = GAME_BUILD
AGE_EXE = CONTEXT.age_exe


def add_self_to_syspath() -> None:
    """Let a standalone script import sibling modules from tools/."""
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))


def _bin_files(directory: Path) -> list[Path]:
    """The directory's ``.BIN`` files in any letter case, sorted.

    AGE runs on Windows, where file names match regardless of case, and installs differ in letter case
    (a fan translation of Kamidori ships lowercase ``$n$*.bin``), so a case-sensitive glob would miss
    files on Linux.
    """
    return sorted(path for path in directory.iterdir() if path.suffix.upper() == ".BIN" and path.is_file())


def append_folders(context: ToolContext | None = None) -> list[Path]:
    """The extracted append catalogs' folders, in name order: ``APPEND01`` on, and ``APPEND`` where the game's one append
    has no number. A folder of another shape (a tool's ``APPEND03_01``) is none."""
    root = (context or CONTEXT).extracted_root
    return [folder for folder in sorted(root.glob("APPEND*")) if re.fullmatch(r"APPEND(?:\d\d)?", folder.name)]


def scripts(context: ToolContext | None = None) -> dict[str, Path]:
    """Legacy extracted/loose script map; catalog-aware scanners use ``script_corpus``.

    Loose files shadow extracted copies, and DATA1's shadow another archive's: 幻燐の姫将軍2 keeps five scripts in
    DATA4. Extracted append catalogs (``<extracted>/APPENDnn/``, or ``APPEND/`` for its one append without a number)
    contribute their literal ``$n$`` record names, which loose ``$n$`` files shadow in turn, as native AGE mounts
    them. Archive-only scripts are not represented. Names match in any letter case, as on Windows.
    """
    selected = context or CONTEXT
    files: dict[str, Path] = {}
    archives = [folder for folder in sorted(selected.extracted_root.glob("DATA[0-9]"), reverse=True)
                if folder != selected.data1]
    for archive in (*archives, selected.data1):
        if archive.is_dir():
            for path in _bin_files(archive):
                files[path.name.upper()] = path
    for append_dir in append_folders(selected):
        for path in _bin_files(append_dir):
            files[path.name.upper()] = path
    if selected.game_root.is_dir():
        for path in _bin_files(selected.game_root):
            files[path.name.upper()] = path
    return files
