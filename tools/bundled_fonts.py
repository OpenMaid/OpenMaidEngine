#!/usr/bin/env python3
"""The fonts the Linux package ships in its fonts/ folder (docs/platform-portability.md, "Bundled fonts").

tools/fonts-linux-x64.json pins each file: its repository, release tag and commit, address, size and SHA-256. The
build fetches them into build/downloads/fonts-linux-x64/ (`fetch`), and the packager copies them into the package
after checking every pin again (`stage`). Their licenses are pinned notices (notices/biz-ud-*/), which the packagers
copy beside the program as they copy the others (tools/package_notices.py).

    python3 -X utf8 tools/bundled_fonts.py fetch      # download what is missing, check all, print the folder
    python3 -X utf8 tools/bundled_fonts.py check      # check the downloaded files without downloading
"""
from __future__ import annotations

import argparse
import hashlib
import json
import shutil
import sys
import urllib.request
from dataclasses import dataclass
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parent
MANIFEST = HERE / "fonts-linux-x64.json"
DOWNLOADS = REPO / "build/downloads/fonts-linux-x64"
NOTICE_MANIFESTS = (REPO / "notices/biz-ud-gothic/notices.json", REPO / "notices/biz-ud-mincho/notices.json")


@dataclass(frozen=True)
class PinnedFont:
    file: str
    family: str
    weight: int
    url: str
    sha256: str
    size: int
    release_tag: str
    commit: str


def load(manifest: Path | None = None) -> tuple[str, tuple[PinnedFont, ...]]:
    """The package folder the fonts go to, and the pinned fonts (MANIFEST's unless `manifest` is given)."""
    manifest = manifest or MANIFEST
    with manifest.open(encoding="utf-8") as stream:
        data = json.load(stream)
    fonts = tuple(
        PinnedFont(entry["file"], entry["family"], int(entry["weight"]), entry["url"], entry["sha256"].lower(),
                   int(entry["size"]), entry["release_tag"], entry["commit"])
        for entry in data["fonts"]
    )
    names = [font.file for font in fonts]
    if len(set(names)) != len(names) or any(Path(name).name != name for name in names):
        raise ValueError(f"{manifest}: each font needs a plain file name of its own")
    return data["directory"], fonts


def _digest(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def check(font: PinnedFont, path: Path) -> None:
    """Fail unless `path` is the pinned file: its size, then its SHA-256."""
    if not path.is_file():
        raise ValueError(f"bundled font was not found: {path}; run tools/bundled_fonts.py fetch")
    size = path.stat().st_size
    if size != font.size:
        raise ValueError(f"bundled font {font.file} size mismatch: expected {font.size}, got {size}")
    actual = _digest(path)
    if actual != font.sha256:
        raise ValueError(f"bundled font {font.file} SHA-256 mismatch: expected {font.sha256}, got {actual}")


def fetch(downloads: Path | None = None, manifest: Path | None = None) -> Path:
    """Download each pinned font that is not there yet into `downloads` (DOWNLOADS), through a partial file, and check
    them all."""
    downloads = downloads or DOWNLOADS
    _, fonts = load(manifest)
    downloads.mkdir(parents=True, exist_ok=True)
    for font in fonts:
        target = downloads / font.file
        if not target.is_file():
            partial = target.with_name(target.name + ".part")
            with urllib.request.urlopen(font.url, timeout=120) as response, partial.open("wb") as stream:
                shutil.copyfileobj(response, stream)
            try:
                check(font, partial)
            except ValueError:
                partial.unlink()
                raise
            partial.replace(target)
        check(font, target)
    return downloads


def stage(package_root: Path, downloads: Path | None = None, manifest: Path | None = None) -> list[str]:
    """Copy the checked fonts from `downloads` (DOWNLOADS) into the package's font folder; return their package paths.
    """
    downloads = downloads or DOWNLOADS
    directory, fonts = load(manifest)
    destination = package_root / directory
    destination.mkdir(parents=True, exist_ok=True)
    staged = []
    for font in fonts:
        source = downloads / font.file
        check(font, source)
        shutil.copyfile(source, destination / font.file)
        staged.append(f"{directory}/{font.file}")
    return staged


def provenance(manifest: Path | None = None) -> list[dict[str, object]]:
    """What BUILD-INFO.json records of each font."""
    directory, fonts = load(manifest)
    return [
        {"path": f"{directory}/{font.file}", "family": font.family, "weight": font.weight,
         "release_tag": font.release_tag, "commit": font.commit, "sha256": font.sha256}
        for font in fonts
    ]


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n", 1)[0])
    parser.add_argument("command", choices=("fetch", "check"))
    parser.add_argument("--downloads", type=Path, default=None, help=f"default: {DOWNLOADS.relative_to(REPO)}")
    args = parser.parse_args()
    try:
        if args.command == "fetch":
            print(fetch(args.downloads))
        else:
            _, fonts = load()
            for font in fonts:
                check(font, (args.downloads or DOWNLOADS) / font.file)
            print(f"{len(fonts)} bundled fonts match their pins")
    except (ValueError, OSError) as error:
        print(f"bundled fonts: {error}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
