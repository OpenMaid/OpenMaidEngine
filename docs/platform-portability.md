# Platform Portability

Living inventory of operating-system dependencies in the reimplementation and the work needed for future
non-Windows builds. This is a tracking reference, not a commitment to expand the current Phase A slice.
Native-engine reverse engineering remains Windows-oriented because the original game is a Windows program;
that does not by itself make the authored runtime Windows-only.

## Current portability boundary

The VM and content pipeline are already mostly platform-neutral:

- `Ome.Engine` uses managed .NET for script loading, bytecode execution, SYS4 catalog parsing, bounded
  ALF/AAI reads, LZSS, AGF-to-RGBA8 decode, and retained graphics state.
- Godot owns ordinary graphics presentation, input, BGM, voice, and SFX playback.
- Effectful bytecode operations call the natives (`Ome.Engine/Natives/`), which reach the platform only through
  the device interfaces of `Ome.Engine.Devices`; the VM does not call native OS APIs.
- Movie payloads arrive from `IAssetStore` as owned bytes and decoded frames enter the compositor as the
  platform-neutral `RgbaImage` type.
- Files have no device of their own: `INativeDatStore` and `IAssetStore` reach the disk through .NET's file API.
  When a target has no file system that .NET can use, a device that reads and writes bytes by path is added below
  them (engine layering design, `docs/superpowers/specs/2026-11-12-engine-layering-design.md` §6.4).
- Native-compatible persistence uses managed streams behind `INativeDatStore`; the selected manifest owns
  identity/layout policy and Godot places native files below `user://games/<game>/`, retaining native
  filenames and formats. Himegari and Kamidori both support read/write persistence with profile-selected
  numbered-save graphics layouts. Probes and identity/version mismatches remain read-only.
- `Ome.Engine` embeds generated `build/opcodes.json` as profile runtime metadata, the copy the Godot host, the
  `omp` commands and the launcher link with (launcher spec §5.9). Exported
  builds never search for an `age-reimpl` repository ancestor; their automatic page-map diagnostics live
  under `user://games/<game>/diagnostics/page-maps`, while editor/development runs write them to the
  workspace's `build/games/<game>/`.
- `GodotTargetPlatform`, not the build host OS, selects the optional Windows GDI adapter. `OmeNativeRid`
  follows an explicit export `RuntimeIdentifier` and otherwise supplies the current x64 development default;
  mutually exclusive `win-x64` DLL and `linux-x64` shared-object groups stage to build and publish output.
  The managed FFmpeg resolver derives reserved Windows, Linux, and macOS x64/arm64 RIDs from the actual
  process and rejects unreserved architectures instead of silently looking in the wrong directory.

The sole movie path now uses the project-owned FFmpeg C ABI rather than a Windows multimedia API. Reproducible
Windows-x64 and Linux-x64 native bundles are built and staged. A committed Godot 4.7 .NET Linux-x64 preset and
guarded exporter produce a self-contained artifact whose headless self-test passes under Ubuntu/WSL with the
portable TextServer backend and installed Noto CJK fonts. A subsequent WSLg interactive run created the Linux
window, accepted title/menu input, rendered both opening movies with sound, and progressed naturally into SC0000.
This establishes the packaged loader, archive, font, window/input, movie audio/presentation, managed host, and
teardown paths. The shared Windows/Linux A/V follow-up identified skipped opening video preroll in the FFmpeg shim
rather than a Linux-only clock defect; the fix now awaits a manual LOGO/OP recheck. A complete combined game/export
installation copied to WSL ext4 passed
hash verification plus headless and windowed executable-directory runs; an install's files are found whatever their
case, as on Windows ("Filesystem semantics" below); fresh interactive profile/save behavior remains to validate. The accepted DirectShow fallback was deleted after the corpus and audible
LOGO/OP/CHAPTER gates passed. There are also softer Windows assumptions that should be tested or replaced before
claiming portable exports.

The distributable Linux build path was completed on 2026-08-03. `tools/godot-linux-x64.json` pins the official
Godot 4.7 .NET Linux editor and release template independently; the bootstrap range-fetches only the required
73,591,000-byte template member instead of transferring the 1,200,753,503-byte all-platform archive. The single
`tools/build-linux-x64.sh` entry point regenerates runtime metadata, builds the pinned FFmpeg bundle, performs a
real release export, rejects incomplete/cross-target payloads, and creates a normalized `.tar.gz` carrying the
project license, third-party notices, build provenance, and a complete SHA-256 ledger. The final staged runtime
passes an asset-independent headless gate before packaging success is reported: the embedded 558-opcode table
loads and the project-owned shim resolves its local FFmpeg libraries at ABI 4. This proves artifact assembly and
native loading without weakening the separate installed-game/font/render/audio acceptance gates. A local Ubuntu
20.04 WSL proof passed using isolated Python 3.11/.NET 8.0.408 toolchains; the hosted job provides those through
its pinned setup actions.

Since 2026-11-18 the Linux job publishes no .NET itself: it takes the engine's NativeAOT library from the
workflow's `linux-engine` job ("Fewer files in a package"). The managed publish and its memory measurements below are
history.

The hosted artifact wrapper is `.github/workflows/release-build.yml` on GitHub Actions' pinned `ubuntu-24.04` image
(until 2026-10-05 it ran as `.gitea/workflows/linux-release-build.yml` on the former Gitea host, where the
acceptance runs recorded below took place). It invokes that exact local command on `develop`, manual dispatch, and
`v*` tags while the independent source-only core workflow remains the fast integration gate. The cache key is
derived from both immutable dependency manifests and has no broad restore prefix; cached archives/templates are
still size/hash checked by their owning bootstrap before use. A successful job retains the archive, external
build/checksum manifests, and smoke log for 30 days. It has only read access to repository contents and does not use
private data, secrets, registry credentials, or release-write permission. The first hosted execution reached Godot's
managed publish but was killed with status 137. Local stage-level measurement reproduced the pressure: the resident
Godot export peaks at 772,476 KiB and an isolated managed publish peaks at 223,764 KiB, so nesting the latter under
the former can cross a roughly 1 GiB runner cgroup. The build now serializes those peaks: it creates the exact
self-contained publish first with compiler/build servers disabled, lets the real Godot export consume a strictly
validated one-assembly proxy publish, and stages the complete external managed payload only after Godot exits. The
complete revised path passes locally, including payload verification and the packaged opcode/FFmpeg smoke gate. The
hosted retry at `400f431` then completed successfully on 2026-08-03, accepting the mitigation and the complete
build/smoke/artifact-upload path on the target runner. The workflow reports both host memory and cgroup limits for
future diagnostics.

Tag-only release promotion is now part of the same workflow without changing that build trust boundary. The build
job always retains read-only contents permission and uploads one flat five-file artifact: the archive, its external
SHA-256, build metadata, payload checksum ledger, and smoke log. A dependent job runs only after a successful `v*`
tag build, downloads that exact artifact without rebuilding, and is the only job granted `contents: write` (which
covers releases on GitHub). It uses the run's built-in `github.token` with the GitHub Releases API; branch and
manual runs never receive write authority, and no personal secret or third-party release action is introduced.
Promotion rechecks the clean source commit, archive checksum, and accepted smoke result after artifact download, and
confirms through the git-ref API that the tag names that commit. It is retry-safe but fail-closed: assets are
uploaded to a draft that is published only after the exact asset set verifies, an interrupted draft resumes with
only its missing assets, and a published release, a mismatched release identity, or a same-name/different-size asset
is never edited, deleted, or overwritten. On the former Gitea host, the first hosted develop run containing
promotion completed successfully at `f0f5f12` on 2026-08-03 and reported the tag-only job as skipped, accepting the
non-tag permission boundary. The remaining acceptance gate was a deliberate first version tag and inspection of its
five release attachments. That gate passed with the lightweight `v0.1.0` tag at `5fe3cd6` on 2026-08-03: the tag
build and promotion job completed successfully, and that Gitea release carries the archive, archive checksum, build
metadata, payload ledger, and smoke log. The Linux CI/CD path is therefore accepted end to end.

## Windows x64 CI/CD artifact

Since 2026-11-18 the engine itself is not cross-built: NativeAOT compiles for its own system, so the workflow's
`windows-engine` job builds `OME.dll` on a `windows-2025` runner, and this job takes it ("Fewer files in a package").
The rest below still holds: the Godot export, the MinGW shim and the ZIP are built on the Linux runner, which never
runs the EXE. Where it lists the data folder's assemblies and runtime, that is history: the folder now holds exactly
the library, the runtime's notices and the FFmpeg bundle.

The Windows artifact will be cross-built on the existing Linux runner; neither a Windows runner nor Wine is part
of its build contract. The .NET SDK publishes `win-x64`, the Linux Godot editor exports through the pinned Windows
x86-64 template, and MinGW-w64 compiles the one project-owned native component. The pinned project-built Windows
FFmpeg SDK carries the required headers, runtime DLLs, MinGW `.dll.a` and MSVC `.lib` import libraries. The conditional
`Ome.Engine.Text.Windows` project contains managed P/Invoke declarations and therefore compiles on Linux without
loading GDI. Wine would add only an execution test, which is explicitly outside the requested CI gate.

The MinGW native foundation was completed and locally accepted on 2026-08-03. The Bash bootstrap resolves the
exact manifest-named SDK instead of an arbitrary previously extracted Windows archive; the matching build script
uses MinGW-w64, suppresses the PE timestamp, statically links its GCC support, and stages only the shim, five
pinned FFmpeg DLLs, and LGPL text. The source-only verifier checks all six images as AMD64 PE, requires the seven
AGE movie ABI exports and five FFmpeg imports, and rejects extra DLLs plus Cygwin/MSYS imports without executing
the result. Both the new MinGW output and the existing MSVC output pass that same contract. Two consecutive
MinGW builds produced the identical shim SHA-256
`9852680ca32bc37200d0b63ad89acb5453ad913bdcf4441a15c8ac9356d4da8c`. This is a compiler-independent contract
comparison, not an expectation that MSVC and MinGW produce byte-identical binaries.

The cross-export/package contract was completed and locally accepted on 2026-08-03. The shared Godot manifest
now pins both release-template members while each build range-fetches only its selected target; Windows adds the
109,405,184-byte `windows_release_x86_64.exe` member with independently recorded SHA-256. The guarded publish
proxy requires its driver-selected RID, so the same low-memory sequence produces exact self-contained
`ExportRelease/linux-x64` and `ExportRelease/win-x64` payloads without weakening the project/configuration/RID/
output-root checks. `tools/build-windows-x64.sh` composes the pinned editor/template, MinGW native bundle, .NET
publish, real Godot export, static verifier, and normalized ZIP. Its verifier requires the executable/PCK,
self-contained runtime, the five project assemblies (`OME`, `Ome.Engine`, `Ome.Engine.Devices`, `Ome.Engine.Vm`,
`Ome.Engine.Frontend`) plus `Ome.Engine.Text.Windows.dll`, native FFmpeg bundle and license; it rejects Linux
shared objects and checks the Godot EXE plus all six native DLLs as AMD64 PE. The ZIP contains project notices,
clean-source/dependency metadata, a complete payload checksum ledger, and the static verification report under one
stable root. A WSL cross-build completed in 91.3 seconds and two package passes
were byte-identical; the resulting packaged EXE also reported
`PACKAGE SMOKE OK: opcodes=548 ffmpeg-abi=3` when optionally run on the Windows host. CI remains structural and
will not execute that EXE.

The Windows build command mirrors the accepted Linux entry point while keeping target checks separate. It
regenerates opcode metadata, selectively installs the Windows template from the existing pinned Godot TPZ,
bootstrap/hash-checks the pinned Windows FFmpeg SDK, cross-builds and inspects `ome_movie_ffmpeg.dll`, performs an
exact self-contained `ExportRelease/win-x64` publish, and runs the real Godot Windows export. The accepted Linux
path retains its target selection and dynamic package-smoke behavior.

CI acceptance is structural because the produced executable does not run on the Linux host. The verifier
requires the Windows executable/PCK/self-contained managed directory, `Ome.Engine.Text.Windows.dll`, the project
shim, all five pinned FFmpeg DLLs, and the FFmpeg license; rejects Linux shared objects and incomplete/cross-target
payloads; and inspects the executable plus native DLLs as AMD64. The portable ZIP carries the project license,
third-party notices, clean source/dependency metadata, and a complete payload checksum ledger. A manual packaged
`--package-smoke` command remains available for real-Windows acceptance, but its result is not fabricated or
reported as a hosted CI gate.

The hosted Windows artifact job was added on 2026-08-03 beside the accepted Linux job. Develop, manual, and tag
events now run independent `ubuntu-latest` builds, each with inherited read-only repository permission and its
own manifest-keyed cache/workflow artifact. Windows installs Ubuntu MinGW-w64 GCC/binutils, reports the compiler
and PE inspector, calls only `tools/build-windows-x64.sh`, and retains the ZIP plus its external hash, build
metadata, payload ledger, and static verification report for 30 days. It has no secrets, Wine, EXE execution, or
release authority. Source-only workflow regressions pin those rules and preserve the current Linux-only
`publish-release` dependency. The first hosted dual-job develop run at `9d3ab30` succeeded on 2026-08-03: both
platform artifact jobs completed and the tag-only promotion job was skipped. The Windows hosted artifact path is
therefore accepted; dual-platform promotion is the remaining CI/CD slice.

Dual-platform promotion was implemented on 2026-08-03. The tag-only job now requires both successful build jobs and
downloads their retained artifacts into separate directories without rebuilding. The release helper rechecks both
external archive hashes, exact clean tag-commit metadata and target RID, matching build metadata/payload ledgers
inside each archive, Linux's accepted dynamic package smoke, and Windows's complete static AMD64/ABI/ import report.
It creates or resumes only a matching release, rejects unexpected or colliding assets, and exposes exactly two
distributable archives: `OME-linux-x64.tar.gz` and `OME-windows-x64.zip`. A third small `RELEASE-SHA256SUMS`
attachment authenticates both archives (the three-asset shape was originally chosen to stay below the former Gitea
host's observed five-attachment boundary and is kept unchanged on GitHub); detailed build metadata, payload ledgers,
and logs remain inside each archive and in the retained workflow artifacts. The release notes will state that Linux
received the dynamic package smoke and Windows received structural cross-target verification only. Source-only
paired creation/resume/refusal tests pass. The hosted develop run at `d657c63` completed both platform builds and
correctly skipped tag promotion on 2026-08-03, accepting the paired non-tag path. Its core job initially failed
before checkout on a transient runner DNS lookup for GitHub, then passed unchanged on retry; this was infrastructure
availability rather than a validation failure. The lightweight `v0.2.0` tag at `93d8236` then completed both
platform jobs and promotion on 2026-08-03. That historical release retains its then-current
`OpenMaidEngine-Himegari-*` archive names; future builds and releases use the `OME-*` names above. The resulting
Gitea release exposed exactly the Linux archive, Windows archive, and `RELEASE-SHA256SUMS`, accepting the
dual-platform CI/CD path end to end; `v0.1.0` remains unchanged.

Code signing, an installer, Windows-on-Linux execution, and retroactively modifying the accepted Linux-only
`v0.1.0` release are outside this effort. A future signing slice can use `osslsigncode` and protected credentials
without changing how the unsigned portable ZIP is assembled.

### Bundled fonts (2026-12-03)

The Linux package ships four fonts in a `fonts/` folder beside `OME`: BIZ UDGothic and BIZ UDMincho, Regular and
Bold, the unmodified TrueType files of their repositories' `v1.051` and `v1.06` tags under the SIL Open Font License
1.1 (`THIRD_PARTY_NOTICES.md`, "BIZ UDGothic and BIZ UDMincho"). `tools/fonts-linux-x64.json` pins each file to its
commit, size and SHA-256. The build fetches them, and the packager checks and stages them (tools reference, "Bundled
fonts"), so they are not committed: 22.6 MB, 14.8 MB of the compressed archive. Until then a Linux player needed a
Japanese-capable system font (the 2026-08-11 follow-up record, which named pinned Noto JP files as the first
candidate). The Windows package ships none: Windows draws through GDI and has the MS faces.

- **Why these.** The MS faces are fixed-width, and outside aspect mode the scripts size text by character count, so
  translated Latin text fits only in a face whose Latin letters are half-width (`docs/modding/languages.md`,
  "Fonts"). BIZ UD's are: 1024 of the em's 2048 units, its kanji 2048, and its TrueType files set
  `post.isFixedPitch`, so GDI's rules list it fixed-pitch as they list the MS faces (`docs/engine-re.md`, "What GDI
  derives from a font file"). Noto Sans JP and Noto Serif JP are proportional, and Noto Sans Mono CJK JP is a CFF face
  that carries neither mark. All four files cover the 7,484 characters of CP932 outside its user-defined area, so the
  game's own text never leaves them. Subsetting them to the game corpus stays out: mods and name entry use more.
- **How the engine finds them.** It reads the folder's files with the installed fonts, after them
  (`godot/BundledFonts.cs`, `Main.ScanInstalledFonts`), so the portable text backend finds them by name as it finds
  an installed face, and a game's font list shows them as Windows lists an installed face. A system with its own copy
  of a family draws that one. Windows 10 ships BIZ UDGothic, and a BIZ UDMincho Medium whose typographic family name
  the index also answers to.
- **The policy** (`godot/config/japanese-text-rendering.json`, now `sys4-japanese-godot-system-font-v3`) names them
  first among the stand-ins for ＭＳ ゴシック and ＭＳ 明朝, behind the face itself. It also names BIZ UDGothic, last
  but for `sans-serif`, for a face it does not map.
- **A character no font of the chain has** draws from the system's font for it, as Godot's shaping finds one
  (`OS.GetSystemFontPathForText`), where the policy allows system fallback (`raster.allowSystemFallback`). The face
  that has it joins the end of that chain, standing in, so the next such character looks there first
  (`GodotTextServerGlyphMaskRasterizer.SystemFallbackRid`). Until 2026-12-03 the backend relied on its system font's
  `AllowSystemFallback`, which Godot applies only when it shapes text, never to the glyph lookups the rasterizer
  makes. So a character outside the named faces was a missing glyph, whatever the system had; it still is where no
  system font has it.
- **The smoke.** In a package with the folder, the package smoke (`--package-smoke`, `godot/Main.PackageSmoke.cs`)
  checks the bundled files on their own:
  - each reads as a face, and each family has its regular and its bold face;
  - the policy stands each family in first for its MS face;
  - 漢 draws through both families at both weights;
  - a character none of them has (U+0531) goes on to the system's fonts.

  It also checks the files among the installed fonts: all are there, and the first face the policy names for each MS
  face that the system has is the face itself or the bundled family. Then it prints `BUNDLED FONTS OK: faces=4
  fallback=drawn` or `fallback=none` (whether a system font drew U+0531) before its own line. The build and the
  release require that line. Checked on Windows on 2026-12-03, with the four files beside an editor build: `faces=4
  fallback=drawn`, each MS face drawn from its bundled file standing in, and U+0531 from Segoe UI. The Linux package
  itself is built and smoked on Linux only, in the release workflow.

The text server rasterizer has drawn the face the game requests when the machine has it since 2026-11-14, with
fixed-width faces first among the substitutes for ＭＳ ゴシック and ＭＳ 明朝 and proportional ones last. A stand-in draws
in the room of the face it stands in for (half the height per half cell), not by its own file's metrics: Windows'
rules would squeeze Noto Sans Mono CJK JP to half its width, since its file marks it neither monospaced nor
fixed-pitch and its average width is its Japanese glyphs'.

The rasterizer also draws what GDI draws (localization spec §7.4): it reads the requested face's font file and
applies the rules GDI derives from it (`GdiFontRules`; `docs/engine-re.md`, "What GDI derives from a font file"):
the request's width (`lfWidth`), which aspect mode's calibration and `fit` set, scales by the face's own average;
the metrics probe reports GDI's average width, height, ascent and embedded-bitmap box; a face with no bold style
gets GDI's simulated bold. Off Windows the installed-font list comes from the same files
(`InstalledFontIndex`, `OpenTypeFontFamilySource`): the platform's font directories (on Linux the XDG data
directories' `fonts` and `~/.fonts`; on macOS the three Library/Fonts) and Godot's system fonts, read on a worker
thread from startup (about 40 ms for 361 families on the Windows machine, 80 to 340 ms for WSL Ubuntu's 14). Each
family carries the names, order and `lfPitchAndFamily` GDI enumerates. Checked on WSL Ubuntu 20.04 (2026-11-14) with
a self-contained linux-x64 build of the scanner: its Noto Sans and Serif CJK files list 14 families whose names,
order, pitch byte and checker answers equal GDI's for the same files (loaded privately on Windows), and the Windows
font folders read from Linux list the same 42 Shift-JIS families as GDI, with the same catalogs.

A font a game ships in its catalog (AGE 4.38D; `docs/sys4-format-notes.md`, "The font list") reaches both
backends as bytes, through `IGameFontRasterizer`: the GDI backend registers it for the process with
`AddFontMemResourceEx`, as native does, and the TextServer backend puts the file first in the chain of the face it
provides. Neither installs anything, and nothing is written to disk.

## Dependency inventory

| Area | Current dependency | Runtime impact | Portability status / future action |
|---|---|---|---|
| SYS4INI per-game startup profile | `Sys4AssetCatalog` parses and retains the bounded ordered startup trailer; `Sys4LogicalCanvas` applies `SCREENX`/`SCREENY` with AGE's independent `640x480` fallbacks. Native SYS4INI also carries text, ADV input/skip, save ABI/path, audio, legacy renderer, and Windows registration settings | Godot uses the selected canvas for content scaling, backbuffers/compositor bounds, primary surfaces, layout/input fallbacks, and the default windowed client. `--window-width`/`--window-height` vary only the physical client while preserving the canvas and letterbox policy. The port still does not source `CancelMesSkipOnClick`, `CoexistMesSkip`, cursor/redraw policy, or wheel action ids from the trailer | Validate the existing presentation policy on Linux/macOS window managers. Apply further semantic keys explicitly, translate save roots through the host, and classify DirectDraw/fullscreen-bit and registration/key settings as native compatibility metadata. Canonical inventory and consumers: `sys4-format-notes.md` and `engine-re.md` |
| Retained graphics presentation | Backend-neutral `GfxState`; accepted default Godot `Sprite2D` GPU stage plus the retained software pixel oracle, using runtime `ImageTexture`, canvas transforms/materials, and no native graphics API | GPU backend caches static/color-key variants, updates dynamic surfaces, handles retained range transitions, and draws every frame, whole-screen transitions included, into an offscreen canvas-sized target that keeps the pixels a redraw over the last frame does not cover; the software oracle draws the screen only under `--render-backend software`. `validate.py`'s full level compares the two on a driven scenario with a fade (the gate `reference-diff`), on Vulkan, and by hand on Direct3D 12 and OpenGL 3 (2026-12-03, the driver's `--godot-arg`); the mosaic by hand on Verita's debug battle | Godot owns D3D/Vulkan/Metal/OpenGL selection (with the project's settings Vulkan, then D3D12, then OpenGL 3, then ANGLE; the start's `[renderer]` line names the driver it got); validate shader/blend/filter behavior per target, the offscreen target included, rather than adding a platform renderer |
| AGE movie decode (`0x236` scene movies; `0x20f` modal LOGO/OP/ED; `0x24d` movie masks) | `FfmpegMovieDecoder` is the sole factory over the project-owned `native/ome_movie_ffmpeg` ABI | Windows-x64 and Linux-x64 both pass the complete 213-payload installed video/audio corpus gate. The Linux library bundle is present in a validated Godot export; Windows also passes audible LOGO/OP/CHAPTER playback and real TEST.AGF green-mask decode | Add macOS native builds, distributable source-offer packaging, and real Linux/macOS window/audio movie gates |
| Movie integration | Each surface owns a unique playback-instance id; `MovieRuntime` owns `IMovieDecoder` from an injected factory; video-only streams use monotonic pacing while audio-bearing streams use the Godot output clock. Opcode `0x24d` redirects decoded green bytes through the platform-neutral retained rasterizer and exact managed packed-alpha mask helper | Concurrent/restarted uses of one asset have independent frame/audio/completion/teardown state. Ordinary and mask movies share VFS/FFmpeg ownership; the mask result is a backend-neutral dynamic RGBA surface consumed by either Godot renderer. Managed code is no longer Windows-annotated, and target-aware builds stage either the win-x64 or Linux-x64 native bundle | Add macOS native builds and Linux/macOS in-engine smoke gates |
| Movie audio | ABI v3 returns timestamped stereo float PCM; bounded managed buffering feeds a per-playback Godot `AudioStreamGenerator` and routes native movie flags to engine buses | All 29 installed audio-bearing streams decode with signal. Video follows the output-latency-compensated hardware clock; video and audio both retain the common zero-based media timeline, and completion holds the terminal image through the audibly drained graph endpoint | Manually recheck the 2026-08-11 LOGO/OP synchronization fix on Windows and Linux; treat any remaining absent, distorted, or unsynchronized audio as a runtime bug |
| ADV font discovery/raster fidelity | `Ome.Engine.Text` remains OS-neutral. On compatible ACP-932 Windows, `auto` selects the separate exact-to-request `Ome.Engine.Text.Windows` GDI gray-4 backend. Otherwise Godot TextServer supplies Unicode masks and metrics from the selected profile's `portableTextRendering` metadata reference, falling back to the shared Japanese policy in `godot/config/japanese-text-rendering.json` when none is specified; portable rendering is explicitly not GDI pixel-exact. A portable glyph's cell is its font's ascent plus descent, as GDI's `GetTextExtentPoint32A` height is (2026-11-10): a retained glyph shows only its cell, so an em-high cell cut off Latin descenders. While a language presents text, every string uses the portable backend (localization spec §7.4), and a presented run tests a layout's bottom bound against the font height its rows advance by, not that taller cell (2026-11-11: Kamidori's 25-pixel name layout otherwise drew nothing). Immediate `0x204`/`0x205`, live ADV, retained History, and the wait atlas all enter ordinary RGBA surfaces/retained handles | Three Mincho/Gothic regular/bold samples byte-match an independent Unicode GDI oracle. A live `SC0000@0x869` trace proves that the `AGE Patch.exe`/`jprun.dll` wrapper overrides authored Mincho to MS Gothic: 13 captured masks match Gothic byte-for-byte and Mincho 0/13. This is wrapper behavior, not the true-native default, and reproducing it is outside the compatibility target. Forced exact and forced portable self-tests cover immediate, live, and History rasterization, bounded caching, complete-line materialization, retained ordering, alpha/tint/fade, transforms, clipping, capture, HIDEWIN suspension, partial erase/republication, reset, and teardown. Gameplay `Label` pools and overlay projection are gone | Add macOS runtime coverage and keep the GDI project out of non-Windows deliverables. The Linux package has shipped its own Japanese fonts since 2026-12-03 ("Bundled fonts") |
| Filesystem semantics | An install's files are found by name as AGE finds them on Windows, whatever their case (`InstallFileNames`): the name as written, else the one file whose name differs only in case, two such files refused; its append catalogs mount in the order Windows lists them. Containment checks compare with case ignored | Before 2026-11-24 a lookup on Linux matched the catalog's spelling only: on the site's first deploy, the importer found 696 of Kamidori's 732 scripts unchanged and translated 101 of 45,895 messages (on Windows, 302 and 44,336), and the export held 253 English texts where Windows' holds 10,595, since the translation's `patch/` folder holds `SC2600.bin` for `SC2600.BIN`. The second deploy, on `v0.10.1`, matched Windows' export row for row | Done: tests with mixed-case synthetic roots (a lower-case catalog, append catalogs, archives, loose and overlay files) run on Linux in core CI, and passed on WSL ext4, where two of them fail against the earlier lookups. A containment check compares a path built from its root with that root, so ignoring case lets nothing out |
| Kept window position (`SAVEWINPOS`) | `Main.ScreenMode.cs` reads the screens and places the window through Godot's `DisplayServer`; the position lives in `OME.INI`, never the registry (`engine-re.md`, "The kept window position") | A game that sets the key opens its window where it was left | Tested on Windows only. A display server that reports no window position or ignores a requested one (Wayland) would open the window where the platform puts it and keep a meaningless position; check there before relying on it. |
| Save/profile/settings storage | `GamePersistencePolicy` owns the game's native identity (magic, game id), expected SYS4INI `SAVEVERSION`, numbered-bank dimensions, capability, and stable namespace; the engine build's `SaveRules` (`Ome.Engine.Vm/EngineBuilds.cs`) supply the version stamp written at header `+0x04` and the numbered graphics-record size. `Sys4PersistencePaths` still models AGE's independent `SAVEPATH` and `REGFILEPATH`; Godot preserves their relationship below `user://games/<game>/`, so Himegari uses `games/himegari/SAVE` plus `games/himegari/SYS4REG.INI`. Diagnostics share that profile root. The preserving INI writer changes only its nine `[sound]` keys | Existing Himegari save payloads and engine options remain isolated without changing native formats. Cross-profile regressions exercise open/save/copy/delete against disjoint Himegari and Kamidori roots. Passing no store makes every VM save/delete/copy/thumbnail operation fail without a write and suppresses settings persistence; probes and mismatches use that path. Native/drop-in resolution remains available through `USEAPPDATAFOLDER` plus both SYS4INI paths | Validate CP932 availability, replace/flush, case, permissions, and interrupted-write behavior on each export target. Both numbered graphics layouts pass managed persistence tests; native-application acceptance of port-authored Kamidori slots remains untested |
| Game-install, runtime metadata, and repository discovery | `GameRootSelection` accepts `--game-root`, then probes the executable directory and current working directory for `SYS4INI.BIN`; on Unix the frontend prefers inherited shell `PWD` because Godot may change the process directory during project startup. Before catalog decompression, `GameProfileSelection` reads the fixed SYS4INI revision/title header and uniquely auto-selects an embedded Himegari or Kamidori manifest; explicit `--game` is authoritative, and `--probe` is read-only. Godot then injects the selected root into its catalog and loose-first ALF store. `OME.csproj` embeds generated `build/opcodes.json`, while `Ome.Engine` embeds authored content-free profiles whose runtime seeds and diagnostic boot/resource workarounds are isolated per game. Selected profiles choose evidence-scoped ABI snapshots; handler implementations remain engine-owned. Development/test `Paths.cs` is an explicitly Himegari-oriented installed fixture and is not used by packaged startup | Installed game data and packaged VM/profile metadata no longer depend on the workspace sibling layout. Himegari and Kamidori installed-data gates prove their catalog identities select direct `SYS4422` and `SYS4433` snapshots respectively. Kamidori's runtime/diagnostic policy is empty, so normal boot receives no Himegari global seed or resource bootstrap; its profile selects the supported extended save layout. The Linux export has separately passed an explicit absolute Himegari root outside the repository. Exported automatic page maps use `user://games/<game>/diagnostics/page-maps`; editor/development runs write `build/games/<game>/page-map-<SCENE>.jsonl` | Run automatic/explicit/probe startup plus executable-directory/CWD and case/permission smoke gates on Linux and macOS; continue live Kamidori route and save/load UI testing |
| Archive parity oracle | One integration test can launch a machine-local `bin/BinExtractALF.exe`; the binary and matching DLL are ignored and have unverified redistribution terms | Windows-only installed-data helper, not a shipped runtime dependency | Keep it in an explicit private workspace gate; runtime ALF/AAI readers do not depend on it |
| Native RE tools | Frida/Ghidra helpers target the original `AGE.EXE`; PE-sieve was tried and replaced by the Frida import-map workflow | Development/research only; no native RE executable is tracked | Keep separate from export requirements; document platform prerequisites per tool |
| Python workflow and core CI | The operating guide uses Windows `py -3.11`; `validate.py` launches child tools through `sys.executable` and has POSIX process-group cleanup plus `ps`-based leak auditing | The 613 engine cases are explicitly split into 522 source-only core cases and 91 `Workspace` installed-data/native-oracle cases; both selections pass with zero skips. The opcode-bootstrap unit injects synthetic observations while production bootstrap retains real-corpus scanning. `.github/workflows/core-validation.yml` runs the core driver on GitHub Actions' pinned `ubuntu-24.04` image with SHA-pinned official actions (checkout, setup-python, setup-dotnet, upload-artifact) kept current by Dependabot. A standalone arbitrary-name, corpus-free repository passes the complete core driver. The history is published on GitHub's default `develop` branch; the gate previously ran on the former Gitea host from 2026-08-03 (see the roadmap for that record) | Retain Windows-native GDI parity and private installed-game/runtime checks as separate trusted gates; keep the hosted core gate required for future integration policy |

Kamidori persistence now uses the shared profile-selected codecs; see the [supported layout and validation limits](sys4-format-notes.md#kamidori-320-layout).

No authored runtime code currently calls native DirectSound, Direct3D, Vulkan, Metal, or OpenGL. Mentions of
those APIs in `docs/engine-re.md` describe the original AGE implementation. Both the software-oracle display
and retained GPU prototype use Godot abstractions, so accepting the GPU backend does not add an OS graphics
dependency.

## Windows Vulkan startup and injected overlays

On 2026-09-21, Godot 4.7 stable (`5b4e0cb0f`) on the local RTX 4080 SUPER crashed with
signal 11 during Vulkan device creation, before the managed runtime started. The same failure occurred
in an empty project containing only a `Node`, excluding AGE scripts, translation assets, and the FPS
label as necessary triggers. Closing the overlay applications did not remove their implicit Vulkan
layers: loader diagnostics still showed RTSS and Overwolf in the device chain.

Controlled startup runs with the Kamidori translation overlay and FPS counter produced:

| Process-local change | Result |
|---|---|
| None | Access violation; RTSS and Overwolf layers loaded |
| `DISABLE_RTSS_LAYER=1` | Same crash; RTSS still loaded, so this did not isolate its absence |
| `DISABLE_VULKAN_OW_OVERLAY_LAYER=1` | Vulkan startup passed, retained GPU runtime initialized, exit 0 |
| Both variables | Startup passed, exit 0 |
| Godot `--rendering-driver d3d12` | Confirmed D3D12 startup and retained GPU initialization, exit 0 |

The empty project also passed with only Overwolf's overlay disabled. This identifies an interaction
involving the installed `VK_LAYER_OW_OVERLAY` (Overwolf `0.310.0.16`) as the reproducible trigger;
it does not establish sole vendor fault, the underlying memory error, or which update introduced it.
RTSS remained active in the successful Vulkan runs. These were bounded startup checks, not full
gameplay or renderer-equivalence validation. Disposable verbose logs and the minimal project are under
`build/validation/vulkan-startup/`.

For this failure, launch from PowerShell in the repository with:

```powershell
$env:DISABLE_VULKAN_OW_OVERLAY_LAYER = '1'
.\run-godot.cmd -Kamidori -TranslationPatch -FpsCounter
```

The variable is declared by the installed Overwolf layer manifest and affects the current terminal
and its child processes; closing that terminal restores normal inheritance. It does not change the
registry, uninstall overlays, or change the project's rendering settings. The launcher's
`-SoftwareRenderer` (like the player launcher's Software renderer) selects the AGE compositor oracle,
not Godot's graphics driver, so it does not bypass graphics-device initialization: its frames reach the
screen through the same Godot renderer.

## Movie backend replacement seam

The live connection is now backend-neutral:

```
VM op 0x236 (non-modal) / op 0x20f (modal) / op 0x24d (green-mask transition)
  -> the movie native, Movies.PlayToSurface / PlayMaskTransition (op 0x20f: the host's modal wait, Movies.StartModal)
  -> VFS-owned MoviePayload bytes (IMovieAssets)
  -> IMovieDecoderFactory
     -> FfmpegMovieDecoder
        -> FfmpegMovieSession -> ome_movie C ABI
  -> newest due RGBA frame -> retained movie surface -> Godot compositor
     or green byte -> exact captured-range alpha mask -> dynamic scratch surface
  -> timestamped stereo float PCM -> MovieAudioFeed -> IAudioStreamDevice (Godot: an AudioStreamGenerator per playback)
```

Everything before and after the selected decoder is portable. The replacement decision is an in-process FFmpeg backend
behind a project-owned C ABI, not raw FFmpeg structs in Godot/C# and not a subprocess. Since 2026-10-06 the shim links a
**project-built minimal FFmpeg 8.1.3** (step 6 of `docs/superpowers/plans/2026-10-05-github-cicd-refit.md`):
`build-ffmpeg-sdk.sh` builds the official, signature-checked release tarball pinned in `ffmpeg-source.json`, unmodified,
with every component disabled except what the games' movies and sounds need, `swscale`, and `swresample` — no external
libraries, no programs, LGPL version 2.1 or later. Revision 1 had the MPEG program-stream demuxer, the raw `mpegvideo`
demuxer that labels PES video during probing, the MPEG-1 video and Layer I/II audio decoders and their parsers, for
Himegari's and Kamidori's movies. Revision 2 (`ome-8.1.3-r2`) adds FFmpeg's own decoders for AGE 4.72's and 4.82J's
media: the `mov` demuxer with the `h264` and `aac` decoders and parsers for 天冥のコンキスタ's MP4 movies, the `asf` demuxer
with the `wmv2` and `wmav2` decoders for its LOGO.WMV, and the `xwma` and `wav` demuxers for 封緘のグラセスタ's xWMA voices and
BGM (`docs/engine-re.md`, "The movies are H.264 and Windows Media" and "xWMA"). H.264, AAC and the Windows Media formats
may be covered by patents in some countries, and FFmpeg's licence grants no patent rights; the user decided on
2026-11-30 to ship their decoders, since the project takes no money. Each target manifest pins its SDK by exact URL,
byte size, and SHA-256; this repository's release `deps-ffmpeg-ome-8.1.3-r2` (2026-11-30) holds both SDKs, the exact
source tarball they were built from, and each target's `BUILD-CONFIG.txt` (configure line and toolchain). The Linux SDK
rebuilds byte-identically; the Windows SDK differs between builds only in the PE timestamps and checksums MinGW stamps
at link time. The five Windows runtime libraries total about 6.8 MB (4.3 MB in revision 1), against 109 MB for the
previous BtbN `lgpl-shared` build (FFmpeg `n8.1.2-44-g7c533d0f86` plus about 50 bundled external libraries under LGPL
v3), which the project used until 2026-10-06. Changing the pin requires a new `deps-ffmpeg-*` release and a rerun of the
complete installed-movie gate for every game with movies: Himegari (213), Kamidori (280) and 天冥のコンキスタ (9), each of which
passed against revision 2 on 2026-11-30, the first two identical on every field but timings to revision 1. The shim
dynamically links `libavformat`, `libavcodec`, `libavutil`, `libswscale`, and `libswresample`. Release artifacts must
carry the matching FFmpeg source/configuration and notices required by FFmpeg's [license
checklist](https://ffmpeg.org/legal.html).

**FFmpeg license checklist walk-through (2026-10-06).** Each item of <https://ffmpeg.org/legal.html> against the
project-built SDK and the release packages:

| # | Item | Status |
|---|---|---|
| 1 | No `--enable-gpl` / `--enable-nonfree` | Met — neither flag (nor `--enable-version3`) is configured; `test_release_workflow.py` forbids all three. |
| 2 | Dynamic linking | Met — the shim links the five shared libraries; the packagers and `verify_windows_native.py` require them as separate files. |
| 3 | Distribute FFmpeg's source | Met — the exact tarball is an asset of each `deps-ffmpeg-*` release (`deps-ffmpeg-ome-8.1.3-r2` today); every package's `FFmpeg-SOURCE.txt` and every release description point to it. |
| 4 | Source corresponds exactly | Met — the build verifies the pinned size and SHA-256 and builds the tarball unmodified; the hosted copy carries the same hash. |
| 5 | Provide `changes.diff` | Met — there are no changes; `BUILD-CONFIG.txt` states that the diff would be empty. |
| 6 | Explain how it was compiled | Met — `BUILD-CONFIG.txt` (configure line, compiler, glibc ceiling or DLL imports) ships in the SDK, on the release, and inside `FFmpeg-SOURCE.txt`. |
| 7 | Tarball or zip | Met — the official `.tar.xz` release tarball. |
| 8 | Host source beside the binary | Met — the source and the binaries are both hosted on this repository's GitHub releases. |
| 9 | Attribution on download pages | Met — `publish_github_release.py` appends the FFmpeg credit and source link to every `v*` release description; the deps release states the license. |
| 10 | Mention FFmpeg in the "about box" | Met — the port's about box, the options panel's 情報 (ﾍﾙﾌﾟ > ﾊﾞｰｼﾞｮﾝ情報), says "This software uses FFmpeg, licensed under the LGPLv2.1; FFmpeg-SOURCE.txt links to its source." The panel's text holds no link, so it names the file that does: every package ships `FFmpeg-SOURCE.txt` beside the libraries. `README.md` credits FFmpeg too. |
| 11–14 | EULA wording | Not applicable — no EULA; the MIT-licensed project neither claims FFmpeg nor prohibits reverse engineering. |
| 15 | Spell "FFmpeg" correctly | Met — `test_write_ffmpeg_source_notice.py` rejects misspellings in the generated notice. |
| 16 | Do not rename the DLLs | Met — FFmpeg's own names (`avcodec-62.dll`, `libavcodec.so.62`, …). |
| 17 | Repeat for LGPL external libraries | Not applicable — `--disable-autodetect` and no `--enable-lib*`: no external library is compiled in. |
| 18 | No GPL libraries | Met — no external libraries at all. |

The boundary has two layers:

1. A small native `ome_movie` ABI owns all FFmpeg objects and version-sensitive calls. It accepts a borrowed
   byte span only for the duration of `open`, copies it once into native-owned memory, and creates independent
   seekable custom `AVIOContext` views for video and audio so either stream can be pulled without duplicating the
   payload or sharing a demux cursor. ABI v2 returns immutable video/audio metadata. Sequential video decode
   returns one top-down tightly packed RGBA8 frame; sequential audio decode returns one interleaved stereo float32
   PCM block. Both carry timestamps normalized to a common media origin. Video conversion occurs in an
   FFmpeg-owned aligned frame; only exact visible row bytes are copied into the caller's tightly packed buffer.
   It converts with the colour matrix and range the stream declares, as Media Foundation does, and BT.601 when it
   declares none (`docs/engine-re.md`, "The movies are H.264 and Windows Media").
   `libswresample` converts the source channel/sample layout to the Godot generator contract.
   Return statuses distinguish frame, EOF, invalid arguments, undersized output, and decoder failure; the open
   call returns a bounded UTF-8 diagnostic and an opened handle retains its last decode error. Close accepts a
   null handle, and managed `SafeHandle` ownership guarantees one close for each successfully opened handle. No
   FFmpeg pointer crosses the ABI.
2. Managed `IMovieDecoder` owns the native handle and cancellable video/audio workers. Synchronous construction
   provides `StopTimeMs` and audio format before `0x236` returns. Video remains at most one due frame ahead; PCM
   uses a bounded roughly half-second queue, so the 263-second ending never becomes a whole-file allocation.
   Video-only movies use the monotonic playback origin. Audio-bearing movies feed a per-instance
   `AudioStreamGenerator`; the monotonic-clamped Godot sound-hardware position
   (`playback + time-since-mix - cached output latency`) advances due video frames. Completion requires video
   endpoint, audio decode EOF, PCM submission, and audio-clock arrival at the common presentation endpoint. Disposal
   interrupts waits, joins both workers, and stops the generator without depending on native default-device
   playback.

`StopTimeMs` performs a bounded packet scan over the seekable in-memory payload and takes the longest usable
FFmpeg format duration, video-stream duration, timestamp span, or constant-frame-rate packet-count duration. This
accounts for the final MPEG presentation interval that FFmpeg's stream duration can omit (`MVB908` is ten 30 fps
frames: 333 ms, not the raw stream field's 316 ms). The result is converted to integer milliseconds with the same
positive truncation used by native op `0x23f`, then the demuxer rewinds before playback. Streams with no usable
duration evidence fail initialization for the stock-content path rather than inventing timing. The existing host
safety rule still converts any backend initialization failure into an
explicitly completed zero-duration movie identity, and the presentation watchdog remains a last-resort guard for
an initialized backend that never reaches EOF.

The factory is injection for tests and future decoder replacement, not runtime codec roulette. FFmpeg is the
sole backend; DirectShow was deleted rather than shipped as a fallback after the live gate passed. Modal
completion/cancel remains owned above the decoder by the existing `0x20f` host path and tears down its generator
with the video instance. Native movie flag overrides select mute/music/SE/voice audio buses; the ordinary path
uses the movie bus.

This replacement is now also required for Windows gameplay parity. Archive-backed probes on 2026-07-21
show that the current DirectShow graph accepts tested MPEG widths divisible by 16 (208, 288, 304, 400, and
800) but fails `Connect` with `0x80040217` for tested widths that are 8 mod 16 (280, 360, 520, and 600).
The dominant combat-effect family is 280x352 (125 installed `MVB` assets), so retaining DirectShow as the
only Windows decoder is insufficient even though SC0000's 800x600 `CHAPTER.AGF` works.

An archive scan on the same date classified all 213 installed movie payloads as MPEG-1 program streams with
MPEG-1 video and no MPEG-2 sequence extensions. Of those, 184 are video-only and 29 contain MPEG audio. The
large LOGO/OP/ED family uses MPEG Audio Layer II, while 25 small 120x120 `MVS` movies use Layer I. That inventory
is why the narrower `pl_mpeg` library was rejected as the primary backend: it fits every installed video stream
but only decodes Layer II audio and explicitly ignores program-stream PTS in its high-level synchronization.
FFmpeg covers the complete installed codec set and leaves the mod/profile boundary open without selecting a
different decoder per effect.

**Cross-profile codec inventory (2026-10-06).** A header-level scan of every catalog asset that begins with an MPEG
pack header, regardless of extension, re-confirmed Himegari exactly (213 `.AGF` streams: 184 video-only, 25 MPEG-1
Layer I, 4 Layer II, all 44.1 kHz stereo) and inventoried Kamidori for the first time: 280 `.MPG`-named streams, all
MPEG-1 system streams with MPEG-1 video (including the four 1024x576 titles, which carry no MPEG-2 extension
start codes), with 248 Layer II, 20 Layer I, and 12 video-only. Neither corpus contains MPEG-2 video, an MPEG-2
pack header, Layer III, or private/AC-3/LPCM streams. The complete decoder requirement for both supported profiles
is therefore the MPEG program-stream demuxer, the MPEG-1 video decoder, and the MPEG-1 Layer I/II audio decoders
(plus the matching parsers, `swscale`, and `swresample`) — the component set for the project-built FFmpeg in step 6
of `docs/superpowers/plans/2026-10-05-github-cicd-refit.md`. Enabling any other format later means enabling another
of FFmpeg's internal decoders. The installed-movie gate now discovers movies by pack header and takes
`--game-root`/`--overlay-root`, so it covers both corpora: on 2026-10-06 the BtbN build and the project-built minimal
FFmpeg (step 6) each passed Himegari 213/213 and Kamidori 280/280, with identical results on every non-timing field
(dimensions, frame counts and rates, timestamps, changed-frame counts, and audio counts/signal; 268 Kamidori titles
carry audio, 19 of them silent).

The minimal build omits FFmpeg's `extract_extradata` bitstream filter, which `avformat_find_stream_info` uses to
fill MPEG video extradata with the sequence header. The installed movies carry that header only at the start of
the stream. A decoder that was flushed and seeked before it decoded the first frame therefore had no picture
size and produced no frames (found and fixed on 2026-11-03; the gate above plays from the start, so it did not
notice). When extradata is empty, the shim's `capture_sequence_header_extradata` copies the header and its
extension from the first video packet, so the fix needs no SDK change.

ABI v2 and MPEG audio playback landed on 2026-07-25. The expanded installed-corpus gate passes all 213 assets:
184 remain strictly video-only and all 29 audio-bearing streams decode to finite 44.1 kHz stereo PCM with
monotonic timestamps and clean EOF/teardown. The gate decoded 17,537 audio blocks / 18,185,856 stereo PCM
frames in the same eight-second unpaced run. A headless natural boot completed audio-clocked `LOGO.AGF` at
7,288 ms, released it without generator errors, and opened `OP.AGF`. A first windowed run confirmed audible
LOGO/OP output but exposed crackle/warble. The decoded PCM was continuous; the sink had treated each whole-
millisecond PTS rounding error (up to 44 samples at 44.1 kHz) as a real boundary and inserted or removed samples
from every MPEG block. The sink now ignores established-timeline discrepancies within 2 ms while still honoring
the first timestamp and material later gaps/overlaps. A 4,093-block OP regression pins splice-free continuity.
The clean audible recheck passed for LOGO/OP and CHAPTER. DirectShow and the managed Windows platform annotations
were then deleted; missing, distorted, or unsynchronized audio on any of the 29 audio-bearing assets is now a bug.

Movie startup was first corrected on 2026-07-28 after a first-frame latch exposed a visible 600 ms freeze. That
pass correctly stopped pacing the first surviving frame against its raw PTS, but it misclassified the 600/601 ms
LOGO/OP video start as a harmless mux offset. The shim's initial seek had already skipped the actual PTS-0 opening
frames. The opacity portion of the old real-asset regression remains valid—returned frames are consecutive,
changing, and alpha 255—but completeness now has its own PTS-0 assertion and native-content fingerprint evidence.

The paced decoder still latches frame zero and Godot still waits to start its `AudioStreamGenerator` until that
image has been published. The defect was the native shim's initial video rewind: it sought to the video stream's
declared 600/601 ms `start_time`, skipping valid opening packets while audio began at the common zero origin.
LOGO consequently decoded 200 frames from PTS 600 and moved picture roughly 600 ms ahead. Rewinding video to the
format's common media origin recovers 218 consecutive LOGO frames beginning at PTS 0. Native DirectShow traces
show both output pins start at zero, native video fingerprints match FFmpeg at equal timestamps, and native PCM
first becomes non-silent around 2,351 ms. The corrected asset relation places FFmpeg audio onset around 2,380 ms
before the first `E` at video PTS 2,502 ms, rather than 478 ms after the prematurely displayed cue. Completion
retains the full common endpoint. Startup logs and F6 snapshots retain the raw first video PTS for diagnosis.

A separate compositor error amplified the symptom. MPEG-1 has no transparency and FFmpeg's RGBA conversion
produces opaque pixels, but the VM had replaced the existing mutable movie target with an invented RGB color key
of zero. Exact black became transparent and exposed the Godot clear color, producing the previously reported grey
MPEG speckles. Both movie opcodes now retain the existing surface's no-key state; the host's instance binding
supplies changing movie pixels without changing surface resource identity. Native `0x20f` likewise attaches its
DirectShow renderer to the existing D3D target without assigning an RGB key. The annotated native details and the
DirectShow preroll/stream-origin inference are recorded in `docs/engine-re.md`.

Native deliverables are RID-specific and bundled with the Godot export; the runtime must not discover an
arbitrary system FFmpeg. Windows x64 and Linux x64 now have pinned builds; the C ABI and loader paths also reserve
macOS x64 and macOS arm64. Builds use shared libraries, `$ORIGIN`/`@loader_path`-style local lookup on Unix
targets, recorded source hashes and configure arguments, and no committed original-game data. Packaging
automation is part of completing the backend, including the corresponding-source/configuration offer.

The current movie ABI is version 4 (version 4 added the whole-file sound decoder for AGE 4.72's xWMA). Its
position-seek entry point resets both independent demux/decoder
pipelines before managed keyframe/audio preroll, so opcode `0x241` has the same bounded, synchronized behavior
on every future native target rather than relying on a Windows-only DirectShow cursor.

The Windows-x64 spike is now complete. `bootstrap-win64.ps1` verifies the immutable archive SHA before
extraction, and `build-win64.ps1` builds the shim with MSVC and places the DLL, import artifacts, required LGPL
shared libraries, and license under disposable `build/native/win-x64`. The Linux-hosted
`bootstrap-win64.sh`/`build-win64.sh` path builds the same exported ABI with MinGW and applies the shared static
PE/bundle verifier. The managed resolver accepts
`OME_FFMPEG_NATIVE_DIR` for the isolated gate and otherwise reserves application-local and
`runtimes/<rid>/native` lookup. Representative VFS results are `MVB961` 280x352/500 ms, `MVB238`
280x352/866 ms, `MVB908` 400x400/333 ms, and `CHAPTER` 800x600/12016 ms, all with changing frames and
nondecreasing timestamps. Malformed input and repeated teardown are covered. This is not yet distributable
packaging. `FfmpegMovieDecoder` now adds cancellable timestamp pacing and is the live selection. The Godot build
copies the shim, five required shared libraries, and FFmpeg license beside `OME.dll`; a natural SYSTEM4
smoke completed 7288 ms `LOGO.AGF`, opened 106919 ms `OP.AGF`, and published frames from both without loading
DirectShow; the user subsequently confirmed both opening movies work in normal windowed playback. DirectShow
was deleted after the later synchronized-audio gate. Full export/source-offer packaging, Linux Godot runtime
smoke coverage, and macOS native builds remain outstanding.

The Linux-x64 bundle landed on 2026-07-31 from the matching pinned BtbN LGPL shared build. Its bootstrap verified
the immutable archive hash and reported FFmpeg commit (since 2026-10-06 it verifies the project-built SDK's hash and
the version in `include/libavutil/ffversion.h`, because that SDK ships no programs); its build emits an ELF64 x86-64
ABI v3 shim plus only the five required SONAME libraries and license under disposable `build/native/linux-x64`. The
shim records `RUNPATH=$ORIGIN`, every FFmpeg dependency resolves beside it, and the bundle's newest required glibc
symbol is 2.28, matching the provider baseline enforced by the build script. A self-contained Linux corpus-gate
executable under Ubuntu 20.04 decoded all 213 installed payloads with 0 failures in 10.696 seconds. A zero-warning
`ExportRelease` Linux-target assembly build staged the shim, five libraries, and license beside `OME.dll` without
the Windows GDI assembly or DLLs.

The Godot Linux-x64 artifact pipeline landed the same day. `godot/export_presets.cfg` and the .NET-export-required
`godot/OME.sln` are committed; `tools/export-linux-x64.ps1` (retired 2026-11-18) replaced only its exact disposable output,
performs a bounded Godot shutdown, verifies the complete artifact, and rejects Windows-only runtime files.
`godot/build/.gdignore` prevents historical capture frames from being imported and packed. The exported ELF64
x86-64 executable, PCK, self-contained .NET runtime, and local FFmpeg bundle passed `--selftest` under Ubuntu/WSL
against an explicit installed-game path using the portable text backend, with a clean exit and no Godot errors or
leaked-object warning. Minimal Ubuntu required `fonts-noto-cjk`; before installation the exact same artifact
failed explicitly on Japanese glyph U+59EB. After WSLg was enabled, the same artifact also opened windowed,
accepted normal title/menu input, displayed both opening movies, and reached SC0000 through the natural startup
path. Both movies produced audible output; the slight A/V desynchronization also reproduced on Windows and was
traced to skipped opening video preroll corrected on 2026-08-11. Manual confirmation of that correction
remains a cross-platform follow-up. This interactive acceptance establishes
WSLg window/input/movie/audio presentation, but not native-desktop compositor/driver behavior or case-sensitive
install/profile behavior.

The ext4 installation gate copies the complete 67-file pristine game installation and the three-part Linux export
into one combined directory. All source files SHA-256-match after copying, the destination reports ext4, and the
packaged headless selftest discovers `SYS4INI.BIN` from the executable directory without `--game-root`, reads the
installed archives, realizes portable Japanese text, and exits cleanly. This establishes exact-casing installed
content and automatic root discovery on a case-sensitive filesystem. The same combined directory was subsequently
accepted windowed by the user. Deliberately mixed-case synthetic roots are covered since 2026-11-24 ("Filesystem
semantics" above); fresh interactive profile/save writes remain a separate gate.

The Windows-x64 installed-corpus gate passed on 2026-07-22 with the pinned dependency: all 213 signature-selected
MPEG payloads opened and reached EOF under a 30-second per-item bound. It decoded all 15,788 frames across twelve
display sizes (120x120 through 800x600), independently matched sequence-header dimensions, found positive
duration and frame-rate metadata, verified tightly packed RGBA size and nondecreasing timestamps, observed
changing imagery in every asset, and closed every session. The set includes all 184 video-only and 29 audio-bearing
streams; at that video-only milestone audio presence was detected but PCM remained intentionally undelivered.
The later audio-delivery gate above supersedes that limitation. The 263-second `ED.AGF` was the
slowest decode at 4.4 seconds in the deliberately unpaced gate, so its prior 30-second failure was test-harness
whole-frame hashing overhead rather than a decoder incompatibility. The disposable machine report is
`build/movie-corpus-ffmpeg.json`; invocation and report semantics are canonical in `docs/tools-reference.md`.

## Launcher platform facts (measured 2026-11-15)

Milestone 0 of the launcher (`docs/superpowers/plans/2026-11-15-launcher.md` §3, which keeps the numbers and the
method) measured these facts about the platforms. Milestone 4's packaging is "The launcher in the release archives"
below.

- **An exclusive open** (`FileShare.None`, the run lock of the launcher spec §5.5). Windows refuses a second open
  with a sharing violation; while it is held the file cannot be read or copied, but its time can be read. On Linux,
  .NET emulates it with an advisory `flock` (ext4 and a WSL `/mnt` drive alike): every .NET open honours it, a plain
  read succeeds, and `DOTNET_SYSTEM_IO_DISABLEFILELOCKING=1` turns it off. On both, a killed holder releases it,
  and the last-write time can be set through the held handle (to the whole second on `/mnt`).
- **An exported engine's output.** The Windows release program, though windowed, gives a parent that redirects
  its standard output and error every line as it is printed. The Linux release program does not flush standard
  output after a print (Godot's `application/run/flush_stdout_on_print` defaults to false outside debug builds),
  so into a pipe its lines arrive when stdio's buffer fills or it exits normally, and a kill loses them. Godot's
  own `user://logs/godot.log` is not flushed on a kill either. Since launcher M1 (plan §4.12), `godot/project.godot`
  sets `flush_stdout_on_print=true`, and the Linux release smoke (`package_linux_x64.py smoke` with
  `--package-smoke --hold`) requires the engine's line to reach the pipe while the engine still runs
  (`tools-reference.md`, "Linux x64 export").
- **What an exported engine writes outside its `--data-root`:** Godot's `logs/` and `shader_cache/` under
  `user://` (`%APPDATA%\Godot\app_userdata\Open Maid Engine\`), nothing else.
- **Godot's own flags in a Windows shortcut:** a `.lnk` whose arguments put `--rendering-driver d3d12` before the
  `--` starts the engine on Direct3D 12 (it loads `D3D12.dll` and no `vulkan-1.dll`).
- **A Windows .NET program published on Linux** with SDK 10.0.404 carries its icon, version and manifest
  resources, as one published on Windows does; no `NETSDK1074`.
- **An Avalonia 12 program on Linux** needs glibc 2.27 (SkiaSharp and CoreCLR; the engine's floor is 2.28) and
  maps at run time the X11 client libraries with `libICE`/`libSM`, fontconfig and FreeType, GL, and ICU unless it
  runs with invariant globalization. Its command line runs with no display.
- **The repository on .NET 10:** since launcher plan §5.1 (2026-11-16), `global.json` pins SDK 10.0.404. .NET 8 left
  support on 2026-11-10, and the same day as the pin every net8.0 project moved to net10.0, which the launcher's
  program already targeted: the engine's (the launcher's core and stub engine among them), `godot/OME.csproj` and the
  movie corpus gate. They build with the warnings they had on net8.0, and .NET 10 holds the code pages itself, so
  `Ome.Engine` no longer references `System.Text.Encoding.CodePages`. The SDK brings the runtime the tests run on, so
  CI's `setup-dotnet` steps install `global.json`'s SDK alone. Godot 4.7 hosts a net10.0 game: the editor build ran
  the driver's effect, save and Lua scenarios on the installed 10.0.15 runtime, and a local Windows release export
  (`--export-release "Windows x86_64"`) bundled the 10.0.15 runtime pack self-contained, started Himegari on it, and
  played its logo and opening movies.
- **The launcher's program** (`launcher/Ome.Launcher`, launcher plan §5.12) bundles the .NET 10 runtime in its single
  file, as the engine's export bundles it beside `OME.exe`.
  - **Printing:** on Windows it attaches to its parent's console; elsewhere it prints on the handles it inherits.
  - **On Linux:** the packaged program has run there (launcher plan §9.5: `--check` with no display, and its window
    under WSLg).
  - **Its tests on Linux:** in a fresh WSL clone (Ubuntu 20.04), core passed with all 82 launcher and 2433 engine
    tests (launcher plan §9.7).
  - CI's first core run on Linux had failed 32 of them. Each one links with the repository's OMS modules, whose
    generated `globals.json` a checkout lacked until core wrote it (`globals_build.py --build-json`).

### The launcher in the release archives (launcher M4, 2026-11-16)

Each archive carries the launcher beside the engine (launcher spec §10; plan §9 keeps the tasks and the runs).
- **Its files.** `tools/publish_launcher.py` publishes the project's release form: a self-contained single file,
  `OME-Launcher` or `OME-Launcher.exe`.
  - Beside it are Avalonia's natives: `libSkiaSharp` and `libHarfBuzzSharp`, plus ANGLE's `av_libglesv2.dll` on
    Windows.
  - The shipped packages' licence files are in `OME-Launcher-notices/`, and `THIRD_PARTY_NOTICES.md` names every
    package the single file bundles. Both packagers check that against the publish's kept dependency list
    (`package_notices.verify_launcher_notices`).
  - Both packagers refuse a `.pdb` and the other target's launcher.
- **Its memory.** The publish is a step of its own, after Godot's export has exited, with the release build's
  low-memory flags, so the two peaks never overlap (the runner kills at about 1 GiB).
  - Locally, in WSL, its largest process peaked at 528-573 MiB over three builds.
  - On the GitHub runner (release workflow run 43944395279, 2026-11-16), its largest process peaked at 522 MiB in the
    Linux job and 536 MiB in the Windows job. The runner's cgroup reported no peak, so the publish printed no cgroup
    line.
- **The hand-over.** With no user argument, and no `SYS4INI.BIN` beside the program or in the folder it was started
  from, the engine starts `OME-Launcher` from beside itself and exits (`LauncherHandOver`).
- **Linux's smoke** (`package_linux_x64.py smoke`, required by `build-linux-x64.sh` and by the publisher) has four
  steps:
  - the engine's `--package-smoke`;
  - the launcher's `--check` on a synthetic home, with no display;
  - the mod tool's step (since modding from a release; next section);
  - the hand-over.

  The last three run on a copy outside the repository, as a player's would. The toolchain is the one the
  program embeds wherever it runs (modding from a release spec §5), and the synthetic install lists the scripts the
  game's ADV module runs, so the toolchain builds against it.
- **Windows's checks stay structural:**
  - the launcher's program is AMD64 PE with the GUI subsystem;
  - its natives are AMD64;
  - the publisher requires the launcher in both archives' checksum ledgers.

  On a Windows host (plan §9.5), the zip's `OME.exe` handed over to its own launcher, whose window drew, and the
  launcher's `--check` passed. CI does not run either program.

### The mod tool in the release archives (modding from a release M4, 2026-11-24)

Each archive carries the mod tool beside the engine and the launcher (modding from a release spec §6.4; plan §3.4
keeps the tasks and the runs).
- **Its files.** `OME-Tool` or `OME-Tool.exe` at the top, one NativeAOT program with no runtime beside it. The .NET
  runtime's license and notices are in `OME-Tool-notices/`. The data folder's 11 files are unchanged.
- **Its build.** `tools/publish_engine.py` publishes it after the engine's library, in the same engine jobs (NativeAOT
  compiles for its own system only), into `build/engine-publish/tool-<rid>/`. The build scripts copy it into the export
  (`--place-tool`). Neither the publish nor the packages ship its `.pdb`.
- **Its size,** in CI's archives at `003b1a97` (release builds run 45502509721, 2026-11-24): on Windows 19.4 MB
  (19,372,032 bytes) against the engine library's 44.8 MB (`OME.dll`, 44,777,984 bytes); on Linux 17.7 MB
  (17,692,936 bytes) against the library's 42.8 MB (`OME.so`, 42,834,296 bytes). The tool holds the mod layer, the
  compilers and the launcher's checks, but not Godot's bindings or the engine's front end.
- **Its checks.**
  - The notices check reads the tool's kept dependency list (`tool-<rid>.deps.json`): `LuaCSharp`,
    `LuaCSharp.Annotations`, `Microsoft.NETCore.App` and `Tomlyn`.
  - On Windows, a structural check (`verify_windows_native.verify_tool`): an AMD64 PE with the console subsystem
    that imports what the engine's library may (no Visual C++ redistributable, no .NET runtime). The report is
    `WINDOWS-VERIFICATION.json`'s `tool` section, which the publisher validates.
  - On Linux, `readelf` (`package_linux_x64.verify_tool`): an x86-64 ELF program that needs only glibc's libraries,
    and no glibc newer than 2.28. Linux's smoke then runs the tool (`tools-reference.md`, "Linux x64 release
    build"):
    - its version and its refusal;
    - a script compiled into a synthetic install, and a fragment on it linked with the shipped toolchain;
    - `start` with the engine linking the fragment (`--quit-after-link`), relaying an engine refusal, and stopped
      by a failed Link check;
    - Ctrl+C, to the tool alone and to the process group.

    It writes `TOOL OK: gates=2,5,7`. In the first CI run (45502509721), Ctrl+C to the tool alone ended the engine
    after the 10 s grace (exit 137: the smoke's engine has no control channel), and to the group ended it at once
    (exit 130).
  - The publisher requires the tool in both archives' checksum ledgers.

## Fewer files in a package (NativeAOT since 2026-11-18)

The backlog asked (2026-11-16) what a fatter layout than about 200 loose files costs. This section holds what was
measured and read, and the layout the user chose on 2026-11-18: the engine compiled with NativeAOT into one library,
which the release builds produce from `feature/native-aot` on.

**What v0.7.2 ships.** The engine's data folder (`data_OME_<platform>_x86_64/`) holds 212 files on Windows and 211 on
Linux:
- 172 .NET framework assemblies;
- 14 native .NET runtime files on Windows (15 on Linux);
- our 9 or 10 assemblies and `GodotSharp.dll`;
- Lua and Tomlyn;
- the FFmpeg shim and its 5 FFmpeg libraries;
- the notices, `OME.deps.json` and `OME.runtimeconfig.json`.

The top level holds `OME.exe` (109 MB), `OME.pck` (0.01 MB), the single-file launcher (94 MB, with its own runtime),
the launcher's three graphics natives, and the notices.

**How Godot 4.7 starts .NET in an exported game** (`modules/mono/mono_gd/gd_mono.cpp`, `GDMono::initialize`, tag
`4.7-stable`). It tries three routes in order:
1. `hostfxr` in the data folder (what the packages used until 2026-11-18);
2. `coreclr` alone;
3. a NativeAOT library, `OME.dll` or `OME.so`, that exports `godotsharp_game_main_init` (what they use since).

Godot requires the data folder in every route.

**The export switches** (read from Godot's source, not run):
- **`dotnet/embed_build_outputs`** (`GodotTools/Export/ExportPlugin.cs`, `modules/mono/godotsharp_dirs.cpp`). It packs
  every file of the publish into the PCK under `res://.godot/mono/publish/<arch>/`, with a SHA-512 manifest.
  - On desktop, the first start copies all of them to `OS::get_cache_path()/data_OME_<platform>_<arch>`. That is
    `%LOCALAPPDATA%` on Windows (the temp folder without it), and `$XDG_CACHE_HOME` or `~/.cache` on Linux.
  - It copies them again whenever the manifest differs. The folder's name carries no version, so two installed
    versions recopy it in turn.
  - The program thus gets a second copy outside the package, which a portable install does not cover.
- **`binary_format/embed_pck`** puts `OME.pck` inside the executable: one file fewer.
- **.NET's single-file publish does not apply.** Godot's executable is the host, and a single-file bundle needs .NET's
  own apphost.

**The NativeAOT probe** (a scratch worktree; nothing in the repository changed). The probe was
`dotnet publish godot/OME.csproj -c ExportRelease -r <rid> -p:PublishAot=true -p:NativeLib=Shared`. Windows used the
MSVC 2019 build tools, and Linux used WSL's gcc (`-p:CppCompilerAndLinker=gcc`). Each build took under a minute and
made one 39 MB library. That library replaced v0.7.2's runtime and assemblies in the data folder, and the package smoke
(`OME --headless -- --package-smoke`) passed on both platforms:

| Layout | Files (data folder) | Archive | Smoke, warm |
|---|---|---|---|
| Windows, v0.7.2 | 237 (212) | 131.3 MB zip | 0.24 s |
| Windows, NativeAOT | 36 (11) | 105.5 MB zip | 0.14 s |
| Linux, v0.7.2 | 232 (211) | 119 MB tar.gz | about 1.05 s |
| Linux, NativeAOT | 32 (11) | 94 MB tar.gz | 0.65 s |

The Linux times ran in WSL with the package on `/mnt/c`, so they compare only with each other. The AOT data folder
holds the library, the FFmpeg shim and its 5 libraries, and four notices. The FFmpeg libraries stay separate files,
because the license walk-through relies on dynamic linking. Both layouts write the same Godot user data. NativeAOT adds
nothing outside the package.

**The layout a release ships.** The data folder holds exactly 11 files: the engine's library (`OME.dll` or `OME.so`,
about 42 MB), the .NET runtime's license and notices, the FFmpeg shim and its 5 libraries, and FFmpeg's license and
source notice. Godot finds no `hostfxr` there, so it takes its third route. The packagers refuse any other file in
the folder (`DATA_FILES` in `tools/package_*_x64.py`), since a .NET runtime file there would send Godot down its
`hostfxr` route. The top level is unchanged.

**How a release builds it.**
- `tools/publish_engine.py --runtime <rid>` publishes `godot/OME.csproj` with `-p:PublishAot=true` into
  `build/engine-publish/<rid>/`. It keeps the build's dependency list beside it (`<rid>.deps.json`) for the notices
  check, and a stamp naming the commit (`<rid>.json`).
- `godot/OME.csproj` sets `NativeLib=Shared` and roots `GodotSharp` and `OME` in the trimmer. Without the roots,
  Godot's script lookup finds no `Main` (`csharp_script.cpp:2465`: `native_name == StringName()`) and the engine never
  quits; with them the library grows from 11.6 MB to about 40 MB.
- NativeAOT compiles for its own system only, so the release workflow builds each library on its system:
  - `windows-engine` runs on `windows-2025`, where NativeAOT finds the MSVC tools through `vswhere`. It checks the
    repository out with LF line endings, so the library embeds the bytes the Linux one does (the base mods among them).
  - `linux-engine` runs in the `manylinux_2_28` image the FFmpeg SDK is built in, and links with gcc, so the library
    needs glibc 2.28 at most. Linked on Ubuntu 20.04 it needed 2.29 (`exp`, `log`, `pow`), and on the runner's 24.04
    it would need more.
- The package jobs download their library into `build/engine-publish/`. `tools/build-*-x64.sh` take it only if its
  stamp names their own commit (`publish_engine.py --check`). They hand it to Godot's export through the publish
  proxy, which Godot accepts as `OME.dll` or `OME.<so-ext>` and copies without loading, then stage the data folder
  after the export.
- The packagers check the library itself:
  - on Windows (`verify_windows_native.verify_engine_library`), an AMD64 PE that exports `godotsharp_game_main_init`
    and imports neither a Visual C++ redistributable (it links the C runtime statically, except the Universal CRT
    that Windows 10 includes) nor a .NET runtime;
  - on Linux (`package_linux_x64.verify_engine_library`), an x86-64 ELF file that exports it, needs only glibc's own
    libraries, and needs no glibc newer than the FFmpeg bundle's floor, 2.28.
- The notices check reads the kept dependency list, since the library holds the packages: `GodotSharp`, `LuaCSharp`,
  `LuaCSharp.Annotations`, `Microsoft.NETCore.App` and `Tomlyn`. The publish leaves the runtime pack out of its file
  list, so `Directory.Build.targets` adds it back for its two notice files. Those two are all the JIT package's data
  folder carried too: the other packages ship no notice file of their own.

**The code it needed.** Every shipped project sets `IsAotCompatible`, and `godot/OME.csproj` turns on the trim and AOT
analyzers. `Directory.Build.targets` makes their warnings errors, so a reflection-bound call fails the build.
GodotSharp's own warnings at publish (IL2104, IL3053) remain, outside our code. The JIT probe's 86 warnings from 41
call sites were resolved this way:
- **JSON** goes through source-generated `System.Text.Json` contexts, with the runtime options passed to the context's
  constructor. The diagnostics logs that serialized anonymous types write their rows with `Utf8JsonWriter`
  (`DiagnosticJson.Row`), producing the same JSON. `JsonArray.Add` takes a `JsonNode`, since its generic overload uses
  reflection.
- **TOML** parses through Tomlyn's source-generated context (`engine/Ome.Mods/TomlDocument.cs`).
- **The FFmpeg lookup.** Under AOT, `AppContext.BaseDirectory` names the executable's folder, so `FfmpegMovieNative`
  also looks in the library's own folder. `OwnLibrary` finds it with `GetModuleHandleExW` on Windows and `dladdr` on
  Linux, and gives null under the JIT.

**How a release's code is tested.** The engine tests run under the JIT. A release's compiled code is checked three
ways:
- **The package smoke** (`--package-smoke`) reads the embedded manifests, the shell's strings and every shipped
  package, round-trips a session snapshot, and compiles Lua, besides the opcode table and the FFmpeg ABI. A release
  that breaks one of them fails in CI, where the Linux job runs it.
- **The library checks** above, in both package jobs.
- **Driven scenarios on a package.** `drive.py port start --package <folder>` runs a package's own engine under the
  driver, and its hello reports NativeAOT. On 2026-11-18 the Windows AOT package passed `himegari-save-load.steps`,
  `port/himegari-lua-random.steps`, and mod gate 4's save and load (`--mod oms/examples/mods/example.prologue`, with
  the package inside the repository's `build/`, which an exported build needed then to compile fragments; since
  modding from a release, spec §5, it carries the toolchain itself). The Linux
  library passed the package smoke in WSL.

**Risks.** Godot ships NativeAOT on iOS, where its C# path is exercised more than on desktop. GodotSharp warns that
parts of it are not trim-safe; nothing found in play so far depends on them. A Windows build host needs the MSVC build
tools.

**What it retired.** `tools/export-linux-x64.ps1`, the Windows-hosted Linux export: a Windows host cannot compile the
Linux library. A Linux package is built with `tools/build-linux-x64.sh` on Linux or WSL, after
`publish_engine.py --runtime linux-x64` there.

## Memory use (measured 2026-12-04 and 2026-12-05)

How much memory the port uses next to native AGE on the same route, and whether it grows. The method, the tools, the
suspects and each run's account are in the memory check notes
(`superpowers/specs/2026-12-04-memory-check-notes.md`); this section keeps the figures, one table per route. The
user's bound (notes §12): an unmodded game's peak private bytes under 2 GiB, and its steady private bytes well under ten
times native's. A modded game has no bound.

**天結いラビリンスマイスター, load a save and step one page** (`tools/drive/scenarios/memory/labyrinth-*.steps`,
`tools/memory_soak.py`). The setup ran, then 23 cycles, each followed by a reading; the figures below cover cycles 4 to 23.
Each port reading followed a full compacting collection; native has no collector. The machine was Windows 10 with an RTX
4080 SUPER. Native ran under the driver, so its figures include Frida's agent.

| | Native AGE | Release, Vulkan | Release, Direct3D 12 | Debug run, Vulkan |
|---|---|---|---|---|
| Private bytes, steady | 225 to 247 MB | 1,184 to 1,192 MB | 862 MB | 1,190 MB |
| Slope (median, per load) | -0.05 MB | +0.007 MB | — | -0.004 MB |
| Working set | 165 to 169 MB | 800 to 808 MB | 633 MB | 859 MB |
| Peak private bytes | 317 MB | 1,452 MB | 1,178 MB | 1,471 MB |
| Managed heap, live (large objects) | — | 235 MB (211 MB) | 235 MB | 227 MB (203 MB) |
| Handles; GDI objects | 811 to 819; 30 | 803 to 815; 37 | 666; 34 | 933 to 955; 40 |
| Times native's private bytes | 1 | 4.8 to 5.3 | 3.5 to 3.8 | 4.8 to 5.3 |

- The Direct3D 12 column ran four cycles, without warm-up, which is why it has no slope. A player selects that
  driver in the launcher: "Graphics driver" in Launcher settings for every profile, or on a profile's Advanced tab
  (`rendering_driver = "d3d12"`, `superpowers/plans/2026-11-15-launcher.md`, §11; until 2026-12-13 a switch,
  `graphics_api`), or with Godot's `--rendering-driver d3d12` before the `--`.
  Godot's default on Windows is Vulkan, and it stays the default: the user chose the player's pick over a new default
  (2026-12-04).
- An earlier native run of the same route, the notes' probe, held 177 MB. The cause of the difference is unknown.
- **Without a forced collection the GC keeps more,** as a player's run does. The release with the trace sink's fixes, the
  same setup and eight loads read without collecting: 1,420 to 1,637 MB private, 470 to 612 MB committed by the GC, and
  a peak of 1,757 MB. One collection at the end brought it back to 1,197 MB. With `DOTNET_GCConserveMemory=5` the same
  run read 1,307 to 1,544 MB, with a peak of 1,661 MB. `ConserveMemory=9` did more (below).
- **A Debug run is no heavier than a release once collected.** The probe's 1.4 to 1.8 GB (the notes' §2) was the GC
  not collecting, not the editor binary or the Debug build.
- **Which driver is in use matters most.** At the same point, Vulkan's path had thirteen 32 MB private blocks (416 MB)
  that Direct3D 12's had two of. A `VirtualQueryEx` walk read 1,153 MB of private commit on Vulkan, in 242
  allocations, and 826 MB on Direct3D 12, in 133. The blocks are the NVIDIA driver's memory, mapped write-combined into
  the process (below).
- **What the managed heap holds:** pixels. On the large-object heap, a heap dump of the Debug run found seven arrays of
  2000 x 2000 RGBA and seventeen of 1600 x 900 RGBA. Together they are the decoded image cache (122 MB, 23 images) and
  the surfaces and render targets the scripts made (64 MB, which op `0x24a` counts as texture memory). Native keeps the
  same pixels in Direct3D textures.
- **The integer bank is small, since 2026-12-23 in 珊海王 too.** A 珊海王 save holds two million integer cells that are
  not zero. As a dictionary they took 77 MB; the pages that replaced it (`Natives/IntegerBank.cs`) take 8 MB. The other
  games' saves hold 500 to 24,500 such cells, and either form takes at most 1.3 MB for them.

**Where the release's memory goes** (the same route, Vulkan, after a collection; traced with Frida and a walk of the
address space and Godot's heaps; what it means, and what would reduce it, is in the notes' §2.3). The traced run held
1,187 MB private; the walk accounted for 1,154 to 1,163 MB.

| Owner | MB | What it is |
|---|---|---|
| The GC heap | 237 to 246 | Pixels about 195: the decoded image cache 128, the surfaces the scripts made 67. Font files' bytes 18 (`YuGothR.ttc` 13, Noto 4.3). Every other managed object about 25 |
| Graphics memory mapped write-combined | 449 to 451 | 14 allocations, most of them 32 MB, made by the NVIDIA driver (`nvoglv64`). Some are mapped through `Lock2`, the rest by the kernel |
| Graphics memory mapped cached | about 62 | the same driver |
| Godot's heap (MinGW's msvcrt `malloc`) | about 165 | 151 MB in use, in 168,000 blocks. Font files about 57: `YuGothR.ttc` 13.0 twice, `meiryo.ttc` 9.1 twice, `msgothic.ttc` 8.6, Noto 4.4. One block of 19 MB. About 90 of Godot's own |
| The process heap | about 169 | One block of 51.2 MB, allocated during start-up from a DLL load in `user32` beside a file mapping, and never written: an injected overlay's hook most likely (RivaTuner's `RTSSHooks64.dll` was loaded). The rest, about 118, is drivers, system DLLs and the runtime |
| The rest | about 70 | The GC's bookkeeping (4 MB committed), a 32 MB block from `KERNELBASE` the trace did not name, thread stacks |

**One setting at a time** (the same route and release, one run each). Collected, 4 loads after the warm-up:

| Run | Private MB | Write-combined MB (allocations) |
|---|---|---|
| Vulkan, Forward+ (the default) | 1,170 to 1,182 | 451 (14) |
| Vulkan, Mobile | 1,139 to 1,152 | 403 (13) |
| Vulkan, staging buffer 32 MB | 1,164 to 1,178 | 450 (14) |
| Vulkan, worker pool of 4 threads | 1,167 to 1,179 | 449 (14) |
| Vulkan, the port's software renderer | 1,033 to 1,043 | 319 (10) |
| Direct3D 12, Forward+ | 851 to 863 | 293 (11) |
| Direct3D 12, Mobile | 859 to 871 | 292 (11) |
| Direct3D 12, worker pool of 4 threads | 838 to 855 | 295 (11) |
| OpenGL, Compatibility | 860 to 869 | 281 (24) |

- The worker pool's cap (`threading/worker_pool/max_threads`) and the staging buffer's size
  (`rendering_device/staging_buffer/max_size_mb`) were set in an `override.cfg` beside `OME.exe`; neither changed
  anything.
- The software renderer is the port's `--render-backend software`.

Without a forced collection, 8 loads in about 82 s, as a player's run:

| Run | Private MB | Peak MB | GC committed MB | Full collections |
|---|---|---|---|---|
| Vulkan | 1,409 to 1,614 | 1,711 | 464 to 610 | 6 |
| Vulkan, `DOTNET_GCConserveMemory=9` | 1,301 to 1,383 | 1,489 | 333 to 436 | 14 |
| Vulkan, `DOTNET_GCHeapHardLimit` 640 MB | 1,342 to 1,697 | 1,756 | 396 to 552 | 5 |
| Direct3D 12 | 1,067 to 1,432 | 1,551 | 436 to 705 | 5 |
| Direct3D 12, `DOTNET_GCConserveMemory=9` | 971 to 1,049 | 1,152 | 331 to 418 | 14 |

**After the reductions the user approved** (measured 2026-12-05; what each is, and what was dropped, in the notes'
§2.4). The same route and machine, Vulkan. Each column is a run from a fresh start, read two ways:
- collected: 10 loads, each read after `memory collect`, the first 2 left out;
- a player's run: 8 loads read without a forced collection.

Before is `ccfa9415`. After adds a surface copied at most once between hand-outs (`d56d115b`) and fonts held once
(`156b5de0`). Where a cell lists several figures, each is a run.

| | Release, before | Release, after | Debug run, before | Debug run, after |
|---|---|---|---|---|
| Collected: private MB | 1,177 | 1,154 | 1,194 | 1,173 |
| Collected: peak MB | 1,474 | 1,546 | 1,454 | 1,633 |
| Collected: managed live MB | 235 | 223 | 227 | 214 |
| Managed allocation per load MB | 161.5 | 110.3 | 161.7 | 110.4 |
| Godot's own heap MB (a Debug build's counter) | — | — | 131.3 | 122.9 |
| Player: private MB, median | 1,525; 1,536; 1,533 | 1,681; 1,842; 1,545 | 1,569 | 1,828 |
| Player: peak MB | 1,728; 1,799; 1,693 | 1,805; 2,139; 2,034 | 1,739 | 2,182 |
| Player: GC committed, highest MB | 603; 677; 627 | 725; 958; 568 | 645 | 952 |
| Player: full collections | 6; 6; 6 | 3; 2; 2 | 6 | 2 |
| Write-combined MB (allocations) | 449 to 451 (14) | 448 to 451 (14) | 447 to 451 (14) | 448 to 451 (14) |

- **Allocation fell by a third, and a player's peak rose.** With a third less garbage, the GC ran a full collection
  half as often and let its heap grow larger in between: up to 958 MB committed, and one run peaked at 2,139 MB, past
  the user's 2 GiB (the Debug run's at 2,182 MB). A collected run's peak, reached before its first collection, rose
  too. Collected, nothing grew, and the steady figure fell by 21 to 23 MB: the fonts (below).
- **With `DOTNET_GCConserveMemory=9` set** (the notes' reduction 2, not built), a player's run of the same release:

| | Release, before | Release, after |
|---|---|---|
| Private MB, median | 1,334 | 1,340; 1,343 |
| Peak MB | 1,475 | 1,444; 1,444 |
| GC committed, highest MB | 409 | 395; 400 |
| Full collections | 17 | 12; 13 |

  The same memory as before, with about a quarter fewer full collections. So on this route the copy at most once pays
  only beside that setting; alone it costs a player's peak. On a longer route with a battle it did not raise the peak
  (the stutter check below).
- **Textures made empty and filled by an update, dropped.** On the Debug run with the surface change, collected: 1,257
  MB private and a 1,741 MB peak, against 1,194 and 1,454 before. Write-combined memory rose from 451 MB in 14
  allocations to 513 MB in 15, and Godot's video memory from 201 to 221 MB. The 32 MB blocks stayed at 12, so they
  are not the transfer workers' buffers. The change was not kept.
- **The fonts.** On this route, which opens no dialog, they saved about 21 MB:
  - 8.4 MB of Godot's heap, the overlays' font, now loaded when an overlay shows;
  - 13 MB of the managed heap, the glyph rasterizer's copy of `YuGothR.ttc`.

  The dialogs' fonts save more once a dialog opens. In himegari's Debug run, opening the 終了 dialog over the title
  added 39.4 MB to Godot's heap before and 10.8 MB after, so the heap held 119.7 MB before and 82.4 MB after.
  - Ten `FontFile`s given one file's bytes as a Variant took 0.5 MB, against 136.8 MB as ten `byte[]` (`YuGothR.ttc`,
    13.7 MB; Godot's own counter, in a scratch project).
  - Text drew the same, pixel for pixel, before and after: himegari's menu bar, its 終了 dialog and the locator
    overlay, and tenmei's Direct2D text at the camp.

**`ConserveMemory=9` and stutter** (measured 2026-12-05; how it was read and what it means in the notes' §2.5). A 2×2:
the surface change (`d56d115b`) off or on, and `DOTNET_GCConserveMemory=9` off or on. Each cell ran three player's runs
(no forced collection) on the release, then three on the Debug run. A run is one process from a fresh start, seeded
with the labyrinth sweep's save:
- the soak's setup and 8 loads, saving in slot 2;
- stage 902 loaded from slot 1, then 4 cycles of a turn end, a fight (BTL, with its animation and movies) and a load.

That is about 32,800 frames a run. The window was on a 100 Hz display, so a frame is due every 10 ms. `--perf-log`
recorded each frame and each collection (`docs/tools-reference.md`, its GC and `turn_missed` columns). A frame's time
is the difference of `now_ms`, since Godot smooths `delta_ms`. A hitch a collection made is a frame over 20 ms of which
the pause covers at least half, or a frame turn the engine thread missed during a pause of 4 ms or more. Where a cell
lists several figures, each is a run.

The release:

| | Surface change off | Off, `ConserveMemory=9` | Surface change on | On, `ConserveMemory=9` |
|---|---|---|---|---|
| Peak private MB | 3,073; 3,079; 2,448 | 1,989; 2,013; 2,005 | 2,849; 3,148; 2,365 | 2,030; 2,001; 2,011 |
| GC committed, highest MB | 1,527; 1,534; 959 | 537; 553; 574 | 1,412; 1,523; 789 | 621; 519; 554 |
| gen0 and gen1 collections a run | 50 | 56 | 22 | 22 |
| gen2 collections in the background a run | 26 | 78 | 19 | 73 |
| gen2 collections that block and compact a run | 0 | 4.7 | 0 | 1.0 |
| Longest pause ms | 14.2 (gen1) | 41.7 (gen2) | 17.3 (gen1) | 27.5 (gen2) |
| Pauses a run, total ms | 196 | 312 | 178 | 203 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 42 | 54 | 46 | 48 |
| Frames over 33 ms a run | 35 | 41 | 36 | 36 |
| Worst frame ms (each a load) | 491; 514; 493 | 492; 524; 469 | 505; 492; 824 | 485; 525; 494 |
| Hitches a collection made, three runs | 1 | 6 | 2 | 4 |

The Debug run:

| | Surface change off | Off, `ConserveMemory=9` | Surface change on | On, `ConserveMemory=9` |
|---|---|---|---|---|
| Peak private MB | 3,356; 2,858; 2,955 | 2,024; 1,975; 2,047 | 3,022; 2,738; 3,036 | 2,035; 2,008; 2,001 |
| GC committed, highest MB | 1,441; 1,322; 1,372 | 520; 521; 538 | 1,301; 1,034; 1,300 | 532; 512; 504 |
| gen0 and gen1 collections a run | 51 | 49 | 23 | 22 |
| gen2 collections in the background a run | 21 | 73 | 16 | 70 |
| gen2 collections that block and compact a run | 0 | 4.3 | 0 | 1.7 |
| Longest pause ms | 14.9 (gen1) | 42.0 (gen2) | 13.7 (gen1) | 48.3 (gen2) |
| Pauses a run, total ms | 199 | 289 | 171 | 224 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 52 | 53 | 58 | 57 |
| Frames over 33 ms a run | 39 | 41 | 40 | 40 |
| Hitches a collection made, three runs | 1 | 6 | 0 | 3 |

The hitches, each with the collection behind it and the frames it made:
- Without the setting, 4 in twelve runs: a gen0 or gen1 of 9 to 13 ms, each one frame of 21, 21, 22 or 25 ms.
- `ConserveMemory=9` without the surface change: 12 in six runs. Ten were gen2 collections that blocked and compacted,
  of 17 to 42 ms: frames of 24 to 49 ms, or a missed turn and a frame of 20 to 33 ms. They fell in the field (47, 48
  ms), on the load screen (49 ms), on pages (24, 31, 35 ms) and in battle (34 and 33 ms; 20 and 23 ms with missed
  turns). Two were gen0 or gen1 collections that made missed turns.
- `ConserveMemory=9` with the surface change: 7 in six runs. Six were gen2 collections that blocked and compacted, of
  12 to 32 ms: frames of 22 to 37 ms. Three fell in the LOGO movie at the start, one on a page (29 ms) and two in
  battle (32 and 33 ms). One gen1 of 4.6 ms made a missed turn in battle.

What the tables say:
- **Loads freeze the picture for 0.5 to 0.8 s in every cell.** They make almost all the frames over 20 ms, and every
  frame over 100 ms. A collection inside a load is not seen, so p99 and those counts barely differ between the cells.
- **Without the setting, a player would hardly see the GC.** Its gen0 and gen1 collections block for up to 17 ms, but
  the main thread's work is 1 to 2 ms of each 10 ms frame. Most pauses end before the next frame is due. Three of
  the twelve runs had one or two frames of 21 to 25 ms: one repeated frame at 100 Hz, one late frame at 60 Hz. The
  background gen2s stopped the game for 7 ms at most and made no hitch.
- **With it, a player would see a short hitch every few minutes.** It makes gen2 collections that block and compact,
  of 6 to 48 ms. Of the 35 measured, 16 became a frame of 22 to 49 ms or a missed turn, two or three frames lost at 60
  Hz; 3 fell inside a load, and 16 ended before the next frame was due. The hitches fell in the field, during a
  battle's animation, on the load screen, on pages and in the LOGO movie.
- **The surface change cuts them.** It allocates less, so the heap fragments less: 1.0 and 1.7 of those collections a
  run against 4.7 and 4.3, and 7 hitches in six runs against 12. It halves the gen0 and gen1 collections too.
- **The peak.** Without the setting, this route peaked at 2.4 to 3.4 GB, with or without the surface change. The GC
  let its heap grow to 1.0 to 1.5 GB in the battle segment. With it, every run peaked at 2.0 GB, right at the user's
  2 GiB bound. On this longer route the surface change did not raise the peak: 2.79 against 2.87 GB on the release
  on average, the runs overlapping.
- **One start crashed.** A release run with the surface change and the setting died 6 s in, during the LOGO movie. It
  left nothing in Windows' application log and no error report, and its own log was overwritten by the next start.
  Its rerun and the other 24 runs finished. The cause was found on 2026-12-12 and fixed: Godot's wave loader
  read an options dictionary the collector had freed, in every package at about one start in sixty (the notes'
  §2.12).

**The collection at a load** (measured 2026-12-05; how it works and what it means in the notes' §2.6). The port runs
a full, compacting collection (`GCCollectionMode.Aggressive`) at the first wait after the engine thread has run 150 ms
or more without one, at most once in 5 s (`70563738`). The same route as the stutter check above, three player's runs a
cell, the cells of one build: the surface change alone (`--no-load-collection`), the collection at a load, the surface
change with `ConserveMemory=9`, and both. The last cell was added after the first runs. The memory figures are read
at each cycle's end and the process's peak; "outside a load" leaves out the frames a load already froze.

The release:

| | Surface change alone | The collection at a load | `ConserveMemory=9` | Both |
|---|---|---|---|---|
| Peak private MB | 2,778; 2,677; 2,446 | 2,369; 2,369; 2,369 | 1,929; 1,979; 2,008 | 1,922; 1,954; 1,946 |
| Peak in the soak MB | 1,923; 2,167; 1,729 | 1,407; 1,536; 1,497 | 1,479; 1,451; 1,487 | 1,387; 1,406; 1,390 |
| Private at a battle cycle's end, highest MB | 2,621; 2,507; 2,291 | 1,704; 1,702; 1,699 | 1,773; 1,823; 1,853 | 1,688; 1,691; 1,691 |
| Collections at a load a run | - | 14.7 | - | 15.0 |
| Their time, median / longest ms | - | 28 / 89 | - | 19 / 35 |
| The runtime's own gen2s that block and compact, a run | 0 | 0 | 2.7 | 3.3 |
| gen2s in the background a run | 20 | 12 | 72 | 65 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 40 | 43 | 40 | 50 |
| Frames over 33 ms a run | 35 | 36 | 35 | 38 |
| A soak load's freeze, mean ms | 560 | 565 | 558 | 559 |
| A field load's freeze, median ms | 493 | 471 | 498 | 489 |
| Hitches a collection made outside a load, three runs | 1 | 5 | 5 | 11 |

The Debug run:

| | Surface change alone | The collection at a load | `ConserveMemory=9` | Both |
|---|---|---|---|---|
| Peak private MB | 3,264; 2,441; 2,823 | 2,387; 2,337; 2,343 | 2,008; 2,029; 2,012 | 1,943; 1,946; 1,940 |
| Peak in the soak MB | 1,849; 1,687; 1,775 | 1,657; 1,741; 1,462 | 1,489; 1,437; 1,455 | 1,407; 1,407; 1,418 |
| Private at a battle cycle's end, highest MB | 3,024; 2,285; 2,667 | 1,715; 1,708; 1,705 | 1,851; 1,872; 1,855 | 1,704; 1,702; 1,701 |
| Collections at a load a run | - | 15.3 | - | 15.3 |
| Their time, median / longest ms | - | 26 / 73 | - | 22 / 40 |
| The runtime's own gen2s that block and compact, a run | 0 | 0 | 2.3 | 0 |
| gen2s in the background a run | 18 | 10 | 70 | 63 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 51 | 54 | 58 | 61 |
| Frames over 33 ms a run | 39 | 41 | 42 | 45 |
| A soak load's freeze, mean ms | 610 | 618 | 604 | 611 |
| A field load's freeze, median ms | 486 | 471 | 480 | 474 |
| Hitches a collection made outside a load, three runs | 2 | 7 | 3 | 5 |

What the tables say:
- **The collection costs a load nothing a player sees.** It took 19 to 89 ms on the engine thread, but a soak load
  froze only 1 to 8 ms longer than without it: 565 against 560 ms on the release, 618 against 610 ms on the Debug
  run. It runs while the main thread is still busy with the load.
- **It holds the soak, not the battles.** The soak peaked at 1.41 to 1.54 GB on the release, against 1.73 to 2.17 GB
  with the surface change alone and near `ConserveMemory=9`'s 1.45 to 1.49 GB. The battle segment peaked at 2.34 to
  2.39 GB in every run of both builds: the runtime ran no gen2 collection between two of its loads, and the battle's
  large arrays took the heap from 347 to 978 MB before the next load's collection.
- **With `ConserveMemory=9` too, the peak held at 1.92 to 1.96 GB,** the lowest of all. On the release the setting
  still made 7 frames of 22 to 29 ms in three runs, six in the battles and one on a page. On the Debug run, beside the collection, it ran none
  of its own compacting collections and made none; why the two builds differ was not looked into.
- **The collection's own frames outside a load** fell where nothing moves: at LOGO's first frames (23 to 39 ms), on
  the still save screen of a run's first save (25 to 50 ms), and once at the title on the Debug run (26 ms). It made
  none during play.

**The battle cycle's allocations and the battle state** (measured 2026-12-05; how each was read, and what it points
at, in the notes' §2.7). The same route as the stutter check above: the soak, then battle cycles. Nothing was built.
MB is MiB here, as in the tables above.

Who allocates a battle cycle's managed memory. The Debug run with the collection at a load, one run traced with
`dotnet-trace` (the GC's allocation ticks with stacks), the mean of cycles 2 to 4. The trace counted 633 MB a cycle
against 628 MB by `total_allocated`: 469 MB in 650 large arrays (85,000 bytes and over) and 164 MB in small objects.

| Owner (the call site) | MB a cycle | Share | In large arrays | Large arrays, bytes × count |
|---|---|---|---|---|
| Movie video frames (`FfmpegMovieSession.TryDecodeNextVideoFrame`) | 236.3 | 37.3% | 236.3 | 262,176 × 360; 921,632 × 110; 589,856 × 88 |
| A BGM file read whole (`ResourceAudioAssets.Read` under `Audio.StartBgm`) | 169.3 | 26.7% | 169.2 | 54,867,256 × 3; 12,811,472 × 1 |
| Live2D meshes lowered and uploaded (`GfxState.LowerLive2DCubism3Meshes` about 65, `GpuRetainedRenderer.BuildMesh` 8 to 10, `ResourceMap.ResolveLive2DFile` 5 to 6) | 82.3 | 13.0% | 0 | |
| The save's load (the file, its decode, the records) | 32.0 | 5.1% | 26.9 | 7,765,560; 6,216,240; 6,216,232; 3,882,800 and ten smaller |
| Surfaces created or blanked (`Graphics.CreateSurfacePixels`, `BlankSurfacePixels`) | 25.7 | 4.1% | 19.4 | 5,760,032 × 1; 921,632 × 5; 752,032 × 5; 589,856 × 5 and eight smaller |
| Movie audio chunks | 17.8 | 2.8% | 0 | |
| `--perf-log`'s own strings (the measurement; absent in play) | 16.7 | 2.6% | 0 | |
| The VM and the opcode handlers | 12.8 | 2.0% | 2.1 | |
| The frame snapshot and object state | 10.1 | 1.6% | 0 | |
| Other audio, read and decode | 9.3 | 1.5% | 5.8 | |
| Asset reads, other | 8.9 | 1.4% | 0 | |
| Surfaces copied after a hand-out (`Graphics.CopyOf`) | 7.2 | 1.1% | 7.2 | 921,632 × 5; 589,856 × 5 |
| Movie files read, text, other port code | 4.8 | 0.8% | 2.2 | |

- The fight's movies: MVE002 (256 × 256, looping about 12 s, 360 frames), MVB021 (640 × 360, five plays, 110
  frames), MVB107 and MVB204 (384 × 384, 88 frames), about 30 frames a second: 90.0 + 96.7 + 49.5 = 236.2 MB.
- The BGM: the field's track (52.3 MB) is read when the fight ends and twice at the load; the fight's (12.2 MB) once.
- The first battle cycle allocated 760 MB: the same, image decodes 68.5 MB (then cached) and the script memory's
  dictionaries growing 26.6 MB.
- A soak load allocated 117 MB: a 28.4 MB BGM file read twice 56.9, the save's load 22.7, surfaces created or
  blanked 17.4, other audio 7.6.
- The soak's setup allocated 1,449 MB in 45 s: movie frames 909 MB (LOGO at 1600 × 904, the opening at 800 × 450),
  and 200 MB of `LinkedListNode<int>` in `LzssEncoder.AddPositions` at the first save.

Where the battle state's memory is. The release (`windows-x64-loadgc`, Vulkan), one run with three stops; at each,
the heaps walked from inside and the address space from outside. Private commit by owner, MB (allocations):

| Owner | The ADV page (the soak's end) | The field (a battle cycle's end) | 6 s into the next fight | The field less the page |
|---|---|---|---|---|
| The GC's reservation | 271.4 | 416.0 | 626.5 | +144.6 |
| Graphics memory mapped write-combined | 450.5 (14) | 707.2 (22) | 707.2 (22) | +256.7 |
| Godot's heap (in use; free) | 198.7 (185.8; 9.7) | 229.9 (196.5; 44.9) | 195.1 (173.6; 15.6) | +31.2 |
| The process heap | 169.5 | 172.5 | 172.5 | +3.0 |
| 32 MB blocks that are not write-combined | 64.0 (2) | 64.0 (2) | 64.0 (2) | 0 |
| The rest | 49.9 | 52.0 | 53.8 | +2.1 |
| The walk's total | 1,204.0 | 1,641.5 | 1,819.0 | +437.5 |
| Private bytes by the `memory` step | 1,248 | 1,687 | 1,829 | +439 |
| Godot's texture memory; the renderer's GPU textures (entries) | 179; 142 (40) | 254; 213 (97) | 254; 213 (97) | +75; +71 (57) |
| Decoded images (entries); surfaces | 122 (23); 64 | 201 (70); 78 | 201 (70); 100 | |

- Not the GC's: 933 MB at the page, 1,226 MB in the field. Of the 293 MB between them, 256 MB is eight more 32 MB
  write-combined blocks.
- A second run sampled the address space every 0.25 s. All eight blocks appeared in one sample, 1.2 s after BTL
  started in the first fight (448 to 704 MB), and none later. The only other step was at the title: 318 to 446 MB,
  four blocks at once.
- The BGM in Godot's heap: one block of 16-bit PCM a start, 34.9 MB for the field's track and 19.0 MB for the
  page's. The field's stop held two of the field's, the page's stop three of the page's: one playing, the rest
  dead until their finalizers run.
- A battle cycle by the sampler (cycle 1), private commit = write-combined + the GC + the rest: the field 1,307 = 448 + 349
  + 510; 1.2 s into BTL 1,741 = 704 + 506 + 531; the fight's end, as the field's BGM starts, 2,167 = 704 + 848 +
  616 (the sampler's highest); the field's menu 2,053 = 704 + 857 + 492; after the load's collection 1,632 = 704 +
  414 + 514. The process's own peak was 2,367 MB, at the load.
- RivaTuner's `RTSSHooks64.dll` and `RTSSVkLayer64.dll` were loaded, as in the runs above.

Native AGE on the same route (one run under the driver, the same steps, the sweep's save; its figures include
Frida's agent), against the release:

| | Native AGE | The release |
|---|---|---|
| Private at the ADV page, after each soak load | 229 to 242 MB | 1,231 to 1,248 MB |
| Private in the field, after loading the battle's save | 194 MB | 1,354 MB |
| Private at a battle cycle's end (four cycles) | 204, 207, 211, 211 MB | 1,682 to 1,704 MB |
| Peak private in the soak | 322 MB | 1,407 to 1,536 MB |
| Peak private over the route | 353 MB | 2,367 to 2,369 MB |
| Times native: the page; a cycle's end; the peak | 1 | 5.1 to 5.4; 8.0 to 8.4; 6.7 |
| Handles at each battle cycle's end | 882, 927, 974, 1,027 | |

- An earlier native run of the soak alone read 225 to 227 MB at the page and a peak of 307 MB.
- The release's figures are this section's runs and the table of the collection at a load above.

**Godot's baseline per driver** (measured 2026-12-05; how it was read, and what it means, in the notes' §2.8). A
scratch Godot project in GDScript, with none of the port's code, on the Godot 4.7 mono binary the Debug run uses, in a
1600 x 900 window on the same machine. Private bytes in MiB, read from outside. A texture is 1600 x 900 RGBA, made from
data and shown as a sprite: 5.5 MiB of pixels. Every figure holds the 51 MiB block an injected overlay most likely
makes (above).

| Scene | Vulkan, Forward+ | Vulkan, Mobile | Direct3D 12, Forward+ | Direct3D 12, Mobile | OpenGL, Compatibility |
|---|---|---|---|---|---|
| Empty | 612 | 587 | 351 | 297 | 310 |
| 11 textures (60 MiB of pixels) | 725 | | 426 | | 398 |
| 22 textures (121 MiB) | 840 | 781 | 484 | | 414 |
| 44 textures (242 MiB) | 1,095 | 1,022 | 616 | | 546 |
| 84 textures (461 MiB) | 1,357 | | 870 | | 801 |
| 22 textures, a sub-viewport, `YuGothR.ttc` on a label | 868 | 793 | 520 | 495 | 468 |
| 36 textures, a sub-viewport, the font | 1,136 | 1,053 | 587 | | 555 |

- The port's memory outside the GC is 933 MB at the ADV page and 1,226 MB in the field after a fight (the battle
  state's table above). An empty Godot window on Vulkan is two thirds of the first, and the scene of 22 textures, a
  sub-viewport and the font nine tenths of it.
- **Vulkan charges texture memory in steps.** Write-combined memory on Forward+, by the number of full-screen textures:

| Textures | Godot's video memory MiB | Write-combined MiB (allocations) | Above the empty scene | Private MiB |
|---|---|---|---|---|
| none | 13 | 224 (7) | | 612 |
| 4 to 12 | to 102 | 320 (10) | +96 | 712 |
| 14 to 32 | 114 to 227 | 448 (14) | +224 | 840 |
| 34 to 70 | 239 to 464 | 704 (22) | +480 | 1,097 |
| 84 to 90 | 552 to 589 | 961 (30) | +736 | 1,356 |

  - Only the total decides the step: fifteen 2048 x 1024 textures, eighty-eight 800 x 450 ones and 352 small ones
    all read 448, and so did textures made twelve frames apart. Freeing all 44 gave back only the last step.
  - These are the 32 MB write-combined blocks of the tables above: the port's ADV page has 447 to 451 MB in 14
    allocations, and its field after the first fight 707 MB in 22.
- **Direct3D 12 charges 1.0 to 1.25 MiB for a MiB of pixels,** in 64 MiB heaps, and gave everything back when the
  textures were freed. **OpenGL charges about 1 MiB,** one allocation a texture, and gave little back.
- **No project setting lowered the empty Vulkan scene** (610 to 616 against 612): the root viewport's `disable_3d`, a
  frame queue of 1, a 64 KB staging block, smaller cluster and 2D batching buffers, rendering on its own thread,
  dummy physics servers, the dummy audio driver, a worker pool of 4, no implicit Vulkan layers. Smaller atlases read
  680 and the pipeline cache off 643. Mobile saves 25 MiB empty and 60 to 85 with textures.
- **The rendering method and the driver are Godot's defaults, never set:** `godot/project.godot` names neither, and
  its history never did. So a run is Forward+ on Vulkan, then Direct3D 12, then OpenGL 3, then ANGLE, as the start's
  `[renderer]` line reports. Every pixel check so far ran that way on this machine: `reference-diff` runs windowed
  and locally, and CI runs Godot headless, which draws nothing. Mobile, Direct3D 12 and OpenGL have these memory
  figures and start-up checks, and no pixel comparison.

**Godot's rendering methods and drivers on the port** (measured 2026-12-12; the backlog's experiment, "The memory
check"). A release put together from develop (`dca2a05a`) as the notes' §2.2 says, 天結いラビリンスマイスター, the same
machine and NVIDIA card, one run a cell, each pair picked with Godot's `--rendering-driver` and `--rendering-method`.
Private bytes in MB after `memory collect`.

| | Vulkan, Forward+ (the default) | Vulkan, Mobile | Direct3D 12, Forward+ | Direct3D 12, Mobile | OpenGL, Compatibility |
|---|---|---|---|---|---|
| The ADV page, after the soak's 8 loads | 1,201 | 1,123 | 870 | 836 | 801 to 804 |
| After `labyrinth-field-battle.steps` | 1,784 | 1,705 | 1,240 | 1,223 | 1,159 |
| The same, before the collection; the run's peak | 2,354; 2,496 | 2,887; 2,917 | 2,031; 2,156 | 2,248; 2,254 | 2,086; 2,174 |
| Frame time, median and 99th percentile, ms | 10; 13 to 14 | 10; 13 to 14 | 10; 13 | 10; 14 | 10; 13 to 14 |
| A soak load's longest frame, ms | 348 | 350 | 340 | 342 | 419 |

- **The driver decides, the method hardly does.** Mobile saves about 80 MB on Vulkan and 20 to 35 on Direct3D 12.
  Direct3D 12 holds 330 to 545 MB less than Vulkan, and OpenGL with Compatibility 400 to 625 MB less.
- **The figures before the collection follow the collector, not the renderer.** The battle scenario is a new game's
  286 pages and two stages with no load, so the collection at a load never runs, and each run's peak is where its
  collections happened to fall. The managed heap after the collection is 453 to 456 MB in every cell.
- **Nothing in `godot/` needs Forward+.** It draws canvas items into two sub-viewports with `canvas_item` shaders
  (`unshaded`, the mix, add, sub and disabled blends, `texelFetch` and `textureSize` in the mosaic). It has no 3D
  node, no environment, no compute shader and no `RenderingDevice` call.
- **The pixels are the same on all five.** `himegari-`, `kamidori-` and `arterial-reference-diff.steps` passed on
  each pair with no pixel over the tolerance (the largest difference 2 levels), and the frames that do not move are
  bit for bit the same between the pairs. The battle scenario's six shots and the soak's page differ between pairs
  only where something animates: the move rings' pulse and the units' idle frames. Checked on the Debug run for the
  scenarios and on the release for labyrinth's shots; no Live2D mask or 3D model frame was compared by
  `reference-diff` on a pair other than the default.
- **The project's method is Mobile since 2026-12-13** (the user's decision; `godot/project.godot`,
  `renderer/rendering_method`). The driver is still Godot's default, Vulkan on Windows. Text above that calls
  Forward+ the default was written before it. The launcher offers the method and the driver as two choices, for
  the machine and for a profile, and refuses a pair that does not go together
  (`superpowers/plans/2026-11-15-launcher.md`, §11).
- One machine and one NVIDIA card. No AMD, Intel or integrated GPU has run any pair. The runs' output is in
  `build/render-methods/`, which is disposable.

**The pixel array pool** (measured 2026-12-05; what it is, and what the figures mean, in the notes' §2.9). The
engine keeps the large pixel arrays it is done with and uses them again (merged 2026-12-12): a movie's
frames, a surface's created, blanked and copied images, a mask movie's frame and capture. The same route as the
collection at a load above, three player's runs a cell on the release, the cells taken in turn: `d27b3a73`'s package
against a copy of it with the branch's `OME.dll`. The Debug run was not measured this time.

| | Before (`d27b3a73`) | The pool |
|---|---|---|
| Peak private MB | 2,377; 2,381; 2,379 | 2,153; 2,137; 2,154 |
| Peak in the soak MB | 1,490; 1,560; 1,423 | 1,406; 1,488; 1,504 |
| Private at a battle cycle's end, highest MB | 1,695; 1,697; 1,687 | 1,708; 1,710; 1,707 |
| Managed allocation a battle cycle, cycles 2 to 4 MB | 627; 626; 626 | 378; 378; 379 |
| Managed allocation a soak load, loads 3 to 8 MB | 115; 115; 115 | 98; 98; 98 |
| Managed allocation over the run MB | 6,317; 6,315; 6,317 | 4,264; 4,264; 4,263 |
| Heap before a battle load's collection, mean (range) MB | 924 (905 to 979) | 684 (667 to 734) |
| Heap before a soak load's collection, mean (range) MB | 375 (374 to 377) | 362 (361 to 364) |
| Heap after a load's collection, median / highest MB | 260 / 414 | 263 / 425 |
| Collections at a load a run | 14.0 | 15.0 |
| Their time, median / longest ms | 25 / 79 | 24 / 64 |
| The runtime's own gen2s that block and compact, a run | 0 | 0 |
| gen2s in the background a run | 13.3 | 4.3 |
| Collections of every generation a run | 44 | 36 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 45 | 45 |
| Frames over 33 ms a run | 37 | 37 |
| A soak load's freeze, mean ms | 576 | 571 |
| A field load's freeze, median ms | 490 | 486 |
| Hitches a collection made outside a load, three runs | 3 | 9 |
| The pool over a run: rents / of them an array given back | - | 2,946 / 2,776 |
| The pool holds at the run's end MB | - | 12 |

What the table says:
- **A battle cycle allocates 378 MB, against 627,** and the heap before a battle load's collection is 667 to 734 MB,
  against 905 to 979. The movies' frames were 236 MB of a cycle (the attribution above).
- **The peak fell by about 235 MB, to 2,137 to 2,154 MB,** and is still past 2 GiB. A BGM file read whole at each
  start, 169 MB a cycle, is most of what still piles up between a battle's loads.
- **The gen2 collections in the background fell from 13.3 to 4.3 a run.** Frame times and the loads' freezes did not
  move.
- **It holds 13 to 20 MB more at a battle cycle's end,** 12 MB of it in the pool.
- **The hitches outside a load are not the pool's.** Three in each cell are the first save's (30 to 40 ms). With the
  pool the start's collection at LOGO's first frames ran in all three runs (38 to 47 ms) and in none without: its
  stretch read 159, 183 and 161 ms against a threshold of 150, and another agent's compile overlapped the start of
  the 183 ms run. Three more are frames of 21 to 22 ms at a 12 ms gen1
  collection in the field that runs once a battle cycle in both cells; without the pool none of its frames passed
  20 ms.

**The BGM fix** (measured 2026-12-05; what it is, and what the figures mean, in the notes' §2.10). The audio device
keeps a BGM track's decoded sound, two at most, and a start of a track whose sound is kept reads and decodes no
file. The same route and runner as the pixel array pool above, three player's runs on the release: a copy of the
pool's package with `OME.dll` published from `57388504`, which holds the pool and the fix. The first two columns
are the pool's table. The pool alone was run once more between these runs as a check on drift, and read as its
three earlier runs did: a peak of 2,154 MB, 379 MB a battle cycle, 98 MB a soak load, 1,707 MB at the last battle
cycle's end. The Debug run was not measured.

| | Before (`d27b3a73`) | The pool | The pool and the BGM fix |
|---|---|---|---|
| Peak private MB | 2,377; 2,381; 2,379 | 2,153; 2,137; 2,154 | 1,843; 1,800; 1,802 |
| Peak in the soak MB | 1,490; 1,560; 1,423 | 1,406; 1,488; 1,504 | 1,418; 1,387; 1,403 |
| Private at a battle cycle's end, highest MB | 1,695; 1,697; 1,687 | 1,708; 1,710; 1,707 | 1,578; 1,573; 1,575 |
| Private at the soak's end MB | 1,247; 1,232; 1,227 | 1,228; 1,247; 1,249 | 1,171; 1,162; 1,175 |
| Managed allocation a battle cycle, cycles 2 to 4 MB | 627; 626; 626 | 378; 378; 379 | 210; 210; 210 |
| Managed allocation a soak load, loads 3 to 8 MB | 115; 115; 115 | 98; 98; 98 | 41; 41; 41 |
| Managed allocation over the run MB | 6,317; 6,315; 6,317 | 4,264; 4,264; 4,263 | 3,097; 3,096; 3,095 |
| Heap before a battle load's collection, mean (range) MB | 924 (905 to 979) | 684 (667 to 734) | 427 (394 to 525) |
| Heap before a soak load's collection, mean (range) MB | 375 (374 to 377) | 362 (361 to 364) | 248 (247 to 250) |
| Heap after a load's collection, median / highest MB | 260 / 414 | 263 / 425 | 208 / 320 |
| Collections at a load a run | 14.0 | 15.0 | 14.7 |
| Their time, median / longest ms | 25 / 79 | 24 / 64 | 16 / 74 |
| gen2s in the background a run | 13.3 | 4.3 | 5.0 |
| Collections of every generation a run | 44 | 36 | 37 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 |
| Frames over 20 ms a run | 45 | 45 | 40 |
| Frames over 33 ms a run | 37 | 37 | 21 |
| A soak load's freeze, mean (range) ms | 576 (545 to 615) | 571 (536 to 647) | 291 (266 to 326) |
| The first load of the field, its freeze ms | 918 to 999 | 910 to 946 | 705 to 756 |
| A battle cycle's load, its frames over 50 ms, median ms | 486 | 485 | none in cycles 2 to 4; one of 52 to 78 in cycle 1 |
| A freeze in the field after a fight, median ms (how many in three runs) | 240 (14) | 239 (15) | 78 (5) |
| A freeze at a fight's start, median ms (how many in three runs) | 78 (13) | 74 (13) | 74 (5) |
| Hitches a collection made outside a load, three runs | 3 | 9 | 36, of which 28 are the soak's and the battle cycles' loads' own collections |
| The same by the corrected rule (the GPU texture cache's budget, below) | 0 | 3 | 3 |
| BGM starts a battle cycle / a soak load | | | 4 / 2 |
| BGM files read a battle cycle / a soak load | 4 / 2 (the attribution above) | | 0 / 0 |
| BGM files read over the run; of them, read before | | | 4; 0 |
| The sounds kept at a battle cycle's end: their files; decoded MB | | | 64.5; 47.1 |
| The sounds kept at the soak's end: their files; decoded MB | | | 38.5; 25.7 |

The BGM's blocks in Godot's heap, by the same three stops and walk as the battle state's table above. The release
before both changes is that table's run; the pool alone was walked once and the fix's package three times, which
agree to 0.6 MB (the first is shown):

| Stop | Before | The pool | The pool and the BGM fix |
|---|---|---|---|
| The ADV page, after three soak loads | the page's track 19.0 MB × 3 | the page's × 2 | the page's × 1, the track before it 6.7 MB × 1 |
| The field, a battle cycle's end | the field's track 34.9 MB × 2 | the field's × 2 | the field's × 1, the fight's 12.2 MB × 1 |
| 6 s into the next fight | the fight's × 1 | the fight's × 1 | the fight's × 1, the field's × 1 |
| Godot's and the process's heaps in use, at the three stops MB | 348.9; 360.9; 338.1 | 329.9; 360.9; 340.5 | 312.4; 336.7; 371.8 |

What the tables say:
- **The route's peak is 1,800 to 1,843 MB, against 2,137 to 2,154 with the pool alone and 2,377 to 2,381 before
  both.** It is under 2 GiB for the first time without `ConserveMemory=9`. It is still reached in the first battle
  cycle.
- **A battle cycle allocates 210 MB, against 378,** and a soak load 41 against 98: the 169 MB and the 57 MB the
  attribution gave the BGM files. No file is read in a battle cycle or a soak load; the run reads four, each once.
- **The heap before a battle load's collection is 394 to 525 MB, against 667 to 734,** and after a load's collection
  it is 208 MB at the median against 263. The second is not garbage: the audio native held the playing track's
  file bytes (52.3 MB in the field, 28.4 MB at the page) and now holds none.
- **A battle cycle's end holds 1,573 to 1,578 MB, against 1,707 to 1,710,** and the soak's end 1,162 to 1,175
  against 1,228 to 1,249. Against native's 204 to 211 MB at a battle cycle's end that is 7.5 to 7.7 times.
- **The dead blocks are gone, and a fight holds one more.** Each stop has one block a kept sound and none
  waiting for a finalizer. During a fight the field's track stays kept, 34.9 MB that was freed before: against
  the pool alone the heaps in use are 31 MB higher at that stop, and 18 and 24 MB lower at the other two.
- **The loads' freezes are shorter,** because the front end no longer converts the track on its own thread at a
  load or a start: a soak load 291 ms against 571, and a battle cycle's load no frame over 50 ms after the first
  cycle against 485 ms. A freeze is a run of frames over 50 ms. The engine thread's own work at a battle cycle's
  load, on the save screen, is 436 ms at the median against 480. The freezes of about 240 ms in the field after
  every fight and of 52 to 81 ms at every fight's start are gone; five of 59 to 100 ms and five of 58 to 142 ms
  are left there in three runs.
- **The hitches outside a load rose from 9 to 36 by the same rule, and 28 of the 36 are the collection at a load
  of the soak or of a battle cycle.** The rule calls a collection "at a load" when a frame over 100 ms or the save
  screen's missed turns are within two frames of it. A load's collection used to fall inside the frame that
  converted the BGM. Now it has a frame of its own, 4 to 10 ms after the load's last long frame at a soak load and
  right after the save screen at a battle cycle's load:
  - 16 at soak loads, frames of 21 to 38 ms at a collection of 10.6 to 28.3 ms (the other 8 soak loads' frames
    were 14 to 20 ms);
  - 12 at the battle cycles' loads: the first cycle's a frame of 52 to 78 ms at a collection of 45.3 to 73.5 ms,
    the others frames of 22 to 31 ms at 20.2 to 23.8 ms;
  - the other eight are the kinds the pool's runs had, and one more: 3 at the first save, as in every cell (frames
    of 26 to 34 ms); the start's collection at LOGO's first frames in two runs of three (frames of 37 and 71 ms; the
    pool's runs had it in three of three, its fourth run not); two frames of 23 ms at the field's 12 ms gen1
    collection, as with the pool; and, new, one frame of 25 ms at a gen1 collection of 16.4 ms in a fight.
  - By the corrected rule, which takes a load's own collection from the perf log's `load_collection` column, the
    three cells have 0, 3 and 3: the fix added none. The cells under both rules are in the next block.

**The GPU texture cache's budget** (measured 2026-12-05; what it is, and what the figures mean, in the notes'
§2.11). The GPU renderer keeps the textures a frame does not use up to a budget, 256 MiB until `d62f60ba` and
128 MiB since, and the Live2D masks' cache has 16 MiB of its own. The same route, runner and release as the BGM
fix above. Sizes here are MiB of 1,048,576 bytes, the unit the tables above call MB.

What one frame uses of the texture cache, and what the cache holds, from one run with the budget at 256 MiB (the
`memory` step's `engine.gpu_textures`). Nothing was trimmed in it:

| Where | The most one frame used, MiB | The cache holds, MiB (textures) |
|---|---|---|
| The title and the start screen | 72.8 | |
| A soak load, at the page | 64.8 | 141.6 (40) |
| The field | 44.6 | 155.8 (58) on arriving |
| The action menu | 55.2 | |
| A fight | 69.9 | 212.5 to 212.8 (97 to 98), from the first fight on |
| A battle cycle's load | 56.8 | |

Vulkan's step in that run, with the process's write-combined commit walked from outside every second: 450 MiB in
14 allocations up to the first fight's start, where Godot's video memory was 244.0 MiB and the cache 174.7; 706
MiB in 22 allocations 1.05 s later, with Godot's video memory at 270.8 and the cache at 200.7. Private bytes went
from 1,369 to 1,689 MiB between the two.

By budget. The control is the BGM fix's three runs. The four middle columns are one run each of a build that
reads the budget from an environment variable (a patch over `1319178b`, not committed), with the walk every
second. The last is three runs of the budget as committed, with one walk at each segment's end. The control's
package ran once more before those three: a peak of 1,818 MiB, 1,584 at a battle cycle's end, 451 MiB in 14
allocations at the soak's end and 707 in 22 at the battle's.

| | The control, 256 MiB | 256 | 160 | 128 | 96 | 128 as committed |
|---|---|---|---|---|---|---|
| Runs | 3 | 1 | 1 | 1 | 1 | 3 |
| Write-combined commit at the soak's end, MiB (allocations) | | 449 (14) | 451 (14) | 450 (14) | 451 (14) | 449 (14); 450 (14); 449 (14) |
| Write-combined commit at the battle's end | | 705 (22) | 707 (22) | 450 (14) | 451 (14) | 450 (14); 450 (14); 449 (14) |
| Peak private | 1,843; 1,800; 1,802 | 1,801 | 1,802 | 1,545 | 1,546 | 1,562; 1,572; 1,546 |
| Private at a battle cycle's end, highest | 1,578; 1,573; 1,575 | 1,576 | 1,578 | 1,318 | 1,320 | 1,319; 1,320; 1,322 |
| Private at the soak's end | 1,171; 1,162; 1,175 | 1,154 | 1,156 | 1,165 | 1,154 | 1,167; 1,155; 1,159 |
| Godot's video memory at the soak's end / a battle cycle's end | 208 / 283 | 208 / 283 | 208 / 224 | 189 / 200 | 167 / 169 | 189 / 200 to 201 |
| The cache there, MiB (textures) | 142 (40) / 213 (97) | 142 (40) / 213 (97) | 142 (40) / 159 (84) | 125 (37) / 126 (69) | 93 (29) / 96 (46) | 125 (37) / 126 (69 to 70) |
| The most the cache held, soak / battle | | 142 / 213 | 142 / 184 | 140 / 152 | 106 / 114 | 135 to 140 / 152 |
| The most one frame used, soak / battle | | 72.8 / 69.9 | 72.8 / 69.9 | 72.8 / 69.9 | 72.8 / 69.9 | 72.8 / 69.9 |
| Textures trimmed over the run (MiB) | | 0 | 13 (53) | 31 (94) | 206 (405) | 31; 31; 30 (94; 94; 88) |
| Trimmed a battle cycle, cycles 2 to 4 (MiB) | | 0 | 0 | 0 | 48 (86) | 0 |
| Textures made a battle cycle, cycles 2 to 4 (MiB) | | 23 (0.1) | 22 (0.1) | 21 (0.1) | 67 (86) | 21 to 23 (0.1 to 0.2) |
| Of them, a static asset's made a second time | | 0 | 0 | 0 | 26 | 0 |
| Textures updated in place a battle cycle (MiB) | | 619 (245) | 620 (245) | 617 (244) | 609 (239) | 619 to 620 (245) |
| Textures made a soak load, loads 3 to 8 | | 0 | 0 | 0 | 0 | 0 |
| Images decoded a battle cycle / a soak load | | 0 / 0 | 0 / 0 | 0 / 0 | 0 / 0 | 0 / 0 |
| Frame time p50 / p99 ms | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 14 | 10 / 13 | 10 / 13 to 14 |
| Frames over 20 ms / over 33 ms a run | 38; 44; 37 / 19; 23; 21 | 55 / 27 | 38 / 20 | 41 / 25 | 35 / 21 | 33; 29; 25 / 17; 17; 19 |
| Of them outside loads | 17; 23; 16 / 7; 11; 8 | 32 / 15 | 14 / 8 | 20 / 13 | 11 / 8 | 11; 7; 7 / 5; 4; 6 |
| Texture uploads over the run / their time ms | 3,096; 3,104; 3,101 / 246; 230; 230 | 3,098 / 224 | 3,099 / 233 | 3,089 / 217 | 3,208 / 249 | 3,104; 3,099; 3,098 / 220; 230; 219 |
| The frame that makes the first fight's 8 textures: its upload time ms | 28.9; 14.1; 14.8 | 9.1 | 15.3 | 5.0 | 5.3 | 3.0; 3.5; 5.2 |
| A soak load's freeze, median (range) ms | 295 (266 to 326) | 302 (295 to 306) | 276 (271 to 281) | 272 (270 to 298) | 277 (270 to 300) | 272 (267 to 277) |
| A freeze at a fight's start, median ms (how many) | 74 (5) | 79 (2) | 74 (1) | 83 (2) | 74 (1) | 68 (3) |
| Hitches a collection made outside a load, corrected rule | 3 (0; 2; 1) | 0 | 0 | 0 | 0 | 0 (0; 0; 0) |

The hitches under both rules, three runs a cell. The first rule knows a load by a frame over 100 ms within two
frames of the collection, or by the save screen's missed turns. The corrected rule also takes a load's own
collection from the perf log's `load_collection` column:

| | Before (`d27b3a73`) | The pool | The pool and the BGM fix | And 128 MiB |
|---|---|---|---|---|
| Hitches a collection made outside a load, first rule | 3 (1; 1; 1) | 9 (3; 4; 2) | 36 (11; 13; 12) | 31 (11; 12; 8) |
| The same, corrected rule | 0 | 3 (1; 2; 0) | 3 (0; 2; 1) | 0 |
| Frames over 20 ms outside loads | 21; 21; 24 | 22; 20; 19 | 17; 23; 16 | 11; 7; 7 |
| Frames over 33 ms outside loads | 13; 15; 15 | 16; 13; 11 | 7; 11; 8 | 5; 4; 6 |

What the tables say:
- **No frame of the route uses more than 73 MiB of textures, and a fight's frame 70.** The cache held 213 MiB in
  a fight because nothing had made it drop what the title, the pages and the field left.
- **With 128 MiB the first fight no longer takes Vulkan's 256 MiB block:** 449 to 450 MiB write-combined in 14
  allocations at the battle's end, in four runs of four, against 705 to 707 in 22. The route peaks at 1,546 to
  1,572 MiB against 1,800 to 1,843, and a battle cycle's end holds 1,319 to 1,322 against 1,573 to 1,578. Against
  native's 204 to 211 at a battle cycle's end that is 6.3 to 6.5 times. The soak's end did not move.
- **160 MiB crossed.** The cache passed its budget inside the fight's first frames, to 184 MiB, before the frame's
  trim. The block came, and stayed when the cache fell back to 159. So on this route the step lies between 175
  and 184 MiB of cache.
- **At 128 the trims are few and early:** 2 or 3 textures after the title, 4 on the way to the field, 24 in the
  first battle cycle, which also makes 2 static assets' textures a second time. From the second battle cycle on
  nothing is trimmed and no asset's texture is made again. The most the cache held was 152 MiB.
- **96 MiB stays under the step too and pays every cycle:** 48 textures trimmed and 67 made, 86 MiB, each battle
  cycle. That is 30 ms more upload time a run, and no frame showed it on this machine.
- **No image was decoded again at any budget.** The decoded image cache held 201 MiB of its 256 and trimmed
  nothing, so a texture made again cost an upload only. Managed allocation did not move either.
- **No cost shows at 128.** The frame times, the long frames, the uploads and the loads' freezes are the
  control's or under it. The frame that makes the first fight's textures uploads in 3 to 5 ms without the block's
  arrival, and took 9 to 29 ms with it.
- **By the corrected rule the hitches are 0, 3, 3 and 0.** The first rule's 3 before were the first save's
  collection. Its 9 with the pool were those, the start's collection at LOGO in each run, and three gen1
  collections of about 12 ms in the field, frames of 21 to 22 ms. Its 36 with the BGM fix were 33 loads' own and
  three more: two of 12 ms in the field, frames of 23 ms, and one of 16.4 ms in a fight, a frame of 25 ms.
- **One start died,** the first of the 128 MiB package, 6 s in: its log ends at the LOGO movie's stop, with no
  error, and Windows logged nothing. It is the second such start (the stutter check's above was the first).
  Fifteen more starts of that package reached the title, where the cache had held 37 to 56 MiB at most and
  trimmed nothing, so the budget had not acted. The cause is the wave loader's, found and fixed on 2026-12-12
  (the notes' §2.12).
- **The pictures:** 16 shots of the route on the Debug run with the budget match the pool's at 256 MiB, four of
  them pixel for pixel and the others as far as two runs of one build match (the notes' §2.11). Labyrinth has no
  gate that compares the GPU renderer with the reference renderer; Himegari's passes.
- **Not measured:** another game or route, the mask cache (empty on this route), another driver or GPU, the
  Debug run's memory and frame times.

**めいどいんばに～'s music** (AGE 0.87D, the Debug run, 2026-12-25) is its disc's audio tracks, 44.1 kHz stereo samples of 11 to
58 MB each, and a track is read whole. No route has been measured for this game. With the two longest kept at once, 54 and
58 MB, the process held 815 MB private after a collection, against 702 without music. The peak did not rise (1.07 to 1.1 GB in
both), and the longest frame was 25 ms against 23.

## Cross-platform validation gates

Before advertising a platform as supported:

1. Build and export the Godot C# project for that target without compiling an unusable native backend.
2. Run the platform-neutral engine tests, with Windows-only parity oracles explicitly classified.
3. Exercise SYS4/AAI/ALF loose override precedence on a case-sensitive filesystem.
4. Decode representative raw/compressed AGF variants and compare RGBA output with established fixtures.
5. Play SC0000 through texture, BGM, voice, SFX, and movie publication using only the original archives.
6. Verify Japanese font discovery/rendering and user-selected game-root handling outside the repository.
7. If movie audio is implemented, validate A/V synchronization, interruption, EOF, and teardown separately
   from video visibility.

## Update rule

Add an entry whenever authored runtime code gains an OS API, native library, platform-specific path,
filesystem assumption, conditional build rule, or platform-specific test oracle. Record whether it affects
the shipped runtime, only development tooling, or only native-engine research. Cross-link detailed subsystem
semantics to their canonical document instead of duplicating them here.
