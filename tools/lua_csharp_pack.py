"""Build the Lua-CSharp packages the engine references from upstream's source at a pinned commit.

There is no NuGet release of Lua-CSharp after 0.5.8, and the fixes the Lua runtime needs are on upstream's main
(docs/superpowers/plans/2026-11-14-lua-scripting.md, section 5). So the packages are built from that source,
unmodified, under a version of our own, and kept in the repository's local feed ``engine/packages/``, which
``nuget.config`` names beside nuget.org.

  --build   clone upstream at COMMIT, pack the three projects as VERSION, and replace the feed's packages, its copy
            of upstream's LICENSE and its ``packages.sha256``. It also removes the three packages at VERSION from
            NuGet's global packages folder, which would otherwise keep serving the earlier build. The clone is made in a temporary folder outside the repository (or ``--work DIR``,
            which is kept): inside it, the repository's own Directory.Build.targets would join upstream's build.
  --check   the feed holds exactly the three packages at VERSION, each built from COMMIT (its nuspec says so) and
            unchanged since it was packed (``packages.sha256``, which covers the LICENSE too), and the engine's
            projects reference VERSION

To move to another commit: change COMMIT and VERSION here, run --build, set the version in the project files that
--check names, and bring THIRD_PARTY_NOTICES.md up to date.
"""
from __future__ import annotations

import argparse
import hashlib
import os
import re
import shutil
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path

from paths import REPO

UPSTREAM = "https://github.com/nuskey8/Lua-CSharp.git"
COMMIT = "0fb05ff0457b7174baec4b546c86d900090f0f5c"   # upstream main, 2026-11-12
VERSION = "0.5.9-ome.0fb05ff"

# Package id -> upstream project. LuaCSharp names the other two as dependencies, so all three are in the feed; the
# source generator is a build-time analyzer and ships nothing.
PACKAGES = {
    "LuaCSharp.Annotations": "src/Lua.Annotations/Lua.Annotations.csproj",
    "LuaCSharp.SourceGenerator": "src/Lua.SourceGenerator/Lua.SourceGenerator.csproj",
    "LuaCSharp": "src/Lua/Lua.csproj",
}
FEED = REPO / "engine" / "packages"
HASHES = FEED / "packages.sha256"
LICENSE = FEED / "Lua-CSharp-LICENSE.txt"   # upstream's LICENSE at COMMIT, as its Lua.dll embeds it
REFERENCING_PROJECTS = (
    REPO / "engine" / "Ome.Scripting.Lua" / "Ome.Scripting.Lua.csproj",
    REPO / "engine" / "Ome.Scripting.Lua.Spike" / "Ome.Scripting.Lua.Spike.csproj",
)


def package_file(package_id: str) -> Path:
    return FEED / f"{package_id}.{VERSION}.nupkg"


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(*command: str, cwd: Path | None = None) -> str:
    result = subprocess.run(command, cwd=cwd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if result.returncode != 0:
        raise SystemExit(f"{' '.join(command)} failed ({result.returncode}):\n{result.stdout}\n{result.stderr}")
    return result.stdout


def build(work: Path | None) -> int:
    if work is None:
        with tempfile.TemporaryDirectory(prefix="ome-lua-csharp-", ignore_cleanup_errors=True) as temporary:
            return build(Path(temporary))
    work = work.resolve()
    if work == REPO or REPO in work.parents:
        raise SystemExit(f"{work} is inside the repository; build outside it")
    source = work / "src"
    if not (source / ".git").is_dir():
        work.mkdir(parents=True, exist_ok=True)
        run("git", "clone", "--quiet", UPSTREAM, str(source))
    else:
        run("git", "fetch", "--quiet", "origin", cwd=source)
    # The source is upstream's, unmodified: a clean tree at the pinned commit, built files aside.
    run("git", "checkout", "--quiet", "--force", COMMIT, cwd=source)
    run("git", "clean", "--quiet", "-fdx", cwd=source)
    head = run("git", "rev-parse", "HEAD", cwd=source).strip()
    if head != COMMIT:
        raise SystemExit(f"the clone is at {head}, not {COMMIT}")

    packed = work / "packed"
    shutil.rmtree(packed, ignore_errors=True)
    for package_id, project in PACKAGES.items():
        run("dotnet", "pack", project, "-c", "Release", f"-p:PackageVersion={VERSION}", "-o", str(packed),
            "-nologo", "-v", "q", cwd=source)
        if not (packed / f"{package_id}.{VERSION}.nupkg").is_file():
            raise SystemExit(f"dotnet pack wrote no {package_id}.{VERSION}.nupkg")

    FEED.mkdir(parents=True, exist_ok=True)
    for old in FEED.glob("*.nupkg"):
        old.unlink()
    # With LF line ends whatever the clone's are, so the recorded hash does not depend on git's settings (the feed's
    # files are -text in .gitattributes).
    LICENSE.write_bytes((source / "LICENSE").read_bytes().replace(b"\r\n", b"\n"))
    lines = [f"{sha256(LICENSE)}  {LICENSE.name}\n"]
    cache = Path(os.environ.get("NUGET_PACKAGES") or Path.home() / ".nuget" / "packages")
    for package_id in sorted(PACKAGES):
        target = package_file(package_id)
        shutil.copyfile(packed / target.name, target)
        lines.append(f"{sha256(target)}  {target.name}\n")
        # A restore takes a version it has already unpacked from the global packages folder, not from the feed.
        shutil.rmtree(cache / package_id.lower() / VERSION, ignore_errors=True)
    HASHES.write_text("".join(lines), encoding="utf-8", newline="\n")
    print(f"packed {len(PACKAGES)} packages at {VERSION} from {COMMIT[:7]} into {FEED.relative_to(REPO).as_posix()}")
    return check()


def check() -> int:
    problems: list[str] = []
    expected = {package_file(package_id).name for package_id in PACKAGES}
    present = {path.name for path in FEED.glob("*.nupkg")} if FEED.is_dir() else set()
    for name in sorted(expected - present):
        problems.append(f"{name} is not in the feed")
    for name in sorted(present - expected):
        problems.append(f"{name} is in the feed, and is not one of the packages at {VERSION}")

    recorded: dict[str, str] = {}
    if HASHES.is_file():
        for line in HASHES.read_text(encoding="utf-8").splitlines():
            digest, _, name = line.partition("  ")
            recorded[name] = digest
    for package_id in PACKAGES:
        path = package_file(package_id)
        if not path.is_file():
            continue
        if recorded.get(path.name) != sha256(path):
            problems.append(f"{path.name} is not the file {HASHES.name} records")
        with zipfile.ZipFile(path) as archive:
            nuspec = archive.read(f"{package_id}.nuspec").decode("utf-8-sig")
        if f"<version>{VERSION}</version>" not in nuspec:
            problems.append(f"{path.name}: its nuspec is not version {VERSION}")
        if f'commit="{COMMIT}"' not in nuspec:
            problems.append(f"{path.name}: its nuspec does not name commit {COMMIT}")
    if not LICENSE.is_file():
        problems.append(f"{LICENSE.name} is not in the feed")
    elif recorded.get(LICENSE.name) != sha256(LICENSE):
        problems.append(f"{LICENSE.name} is not the file {HASHES.name} records")
    for name in sorted(set(recorded) - expected - {LICENSE.name}):
        problems.append(f"{HASHES.name} records {name}, which is not one of the packages")

    reference = re.compile(r'<PackageReference Include="LuaCSharp" Version="([^"]+)"')
    for project in REFERENCING_PROJECTS:
        found = reference.search(project.read_text(encoding="utf-8"))
        if found is None or found.group(1) != VERSION:
            problems.append(f"{project.relative_to(REPO).as_posix()} references LuaCSharp "
                            f"{found.group(1) if found else '(nothing)'}, not {VERSION}")

    for problem in problems:
        print(f"lua-csharp-pack: {problem}", file=sys.stderr)
    if not problems:
        print(f"lua-csharp-pack: the feed holds {len(PACKAGES)} packages at {VERSION}, built from {COMMIT[:7]}")
    return 1 if problems else 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--build", action="store_true", help="clone, pack and replace the feed's packages")
    mode.add_argument("--check", action="store_true", help="check the feed against COMMIT and VERSION")
    parser.add_argument("--work", type=Path, help="with --build: a folder outside the repository to clone and pack in")
    arguments = parser.parse_args()
    return build(arguments.work) if arguments.build else check()


if __name__ == "__main__":
    sys.exit(main())
