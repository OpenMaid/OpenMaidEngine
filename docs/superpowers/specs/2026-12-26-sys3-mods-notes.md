# Mods for SYS3 games: notes

**Date:** 2026-12-26
**Status:** notes from a discussion with the user of that day. This is not a design: nothing here is accepted, and nothing
is built. The user proposed to log the thoughts here, bring up 戦女神2 (bg2) as the second SYS3 game, and come back to mods
once two games show what belongs to the generation and what to one game or engine revision. A design would start from these
notes and settle §6. bg2 has run since, and §5 has what it showed. The talk followed the same day, and the design is
`2026-12-26-sys3-mods-design.md`, which settles §6 and goes further than §6 proposed: めいどいんばに～ gets new files too.
**Checked against:** `feature/maidinbunny` at `16c2b184`, the five SYS3 installs in `games/` (§2), and the decompile of
0.87D (`docs/engine-re.md`, "ARCGameEngine 0.87D"). Of the other four only the files were read, not the engines. Paths are relative to `age-reimpl/`.
**The question:** what do the differences between SYS3 and SYS4 mean for the mod loader and the script toolchain
(`2026-11-03-mod-loader-design.md`, `2026-10-06-open-maid-script-design.md`)?

## 1. The short answer

- The script toolchain carries over: it only refuses 0.87D's shorter header.
- Three things need an answer of their own for めいどいんばに～: the ids of new files, the mod stamp and mod state of its
  saves, and data mods, since it has no record tables.
- These three are めいどいんばに～'s own, or 0.87D's. bg2 answers them as SYS4 does (§5). The files of the other three later
  SYS3 games look like SYS4 too (§2), and one of them ships an append catalog.

## 2. The five installs, measured

| | maidinbunny | pg2 (幻燐の姫将軍2) | kuutei (空帝戦騎) | tayuuta (峰深き瀬にたゆたう唄) | bg2 (戦女神2) |
|---|---|---|---|---|---|
| AGE | 0.87D | 3.09H | 3.21F | 3.32I | 3.37C |
| Catalog | `S3IC087` | `S3IC309` | `S3IC321` | `S3IC324` | `S3IC288` |
| Script header | 52 bytes, two tables | 60, three | 60, three | 60, three | 60, three |
| OMS round trips (§3) | 1,533 of 1,533 | 551 of 551, append 21 of 21 | 419 of 419 | 2,314 of 2,314 | 567 of 567 |
| Append catalog in the install | none | `APPEND.AAI` | none | none | none |
| `*INIT` scripts | none | yes | yes | yes | yes |
| Saved prefix in the catalog | none, whole banks | yes | yes | yes | yes |
| Script calls through a computed id | some cut the id to 16 bits (§4.1) | 10 of 9,478 | 7 of 18,289 | 502 of 5,821 | 5 of 7,371 |
| Opcodes without a handler today | 0 | 18 | 15 | 13 | 15 |

- **SYS3 has append catalogs.** pg2's `APPEND.AAI` has the magic `S3AC309 `. With that changed to `S4AC` in memory (and the
  base catalog's to `S4IC`), `Sys4AssetCatalog` reads and mounts it as it is: selector 1, 677 records, record 0
  `$1$AUTORUN.BIN`, and pg2's scripts name its files by ids with selector 1 (`0x10000d5` is `$1$SP756.BIN`). So the id
  scheme of SYS4's mods exists in the generation.
- The port does not mount it: `SysGeneration.Sys3.AppendMagic` is null, and the intake reports no appends for pg2.
  The magic is the generation's; whether an engine mounts appends is the build's, since 0.87D has no code for them.
- Op `0x143`, which runs each append's record 0 in SYS4, is in no script of the five. What starts pg2's `AUTORUN` is not known.
- The catalog's number does not follow AGE's: bg2's is the lowest of the four and its AGE the highest.
- The calls counted as computed in the four later games pass a cell whole. What fills those cells was not traced, so
  "no 16-bit ids" is not shown for them.

## 3. What carries over

- **Patches, replaced scripts, new scripts.** `IrDecoder` refuses the magic `SYS3` and assumes a 60-byte header;
  `IrEncoder`, `IrScript.HeaderSize` and `OmsCanonical.Field6` assume the same. In a trial outside the repository, 0.87D's
  scripts were given SYS4's header (its magic, F6 `0x1c`, an empty T3) and the later games' only SYS4's magic. Every packed
  script then came back byte for byte through the intermediate form and through core source (pg2's append through the
  intermediate form only), and 0.87D's through raw source too.
  The header's length is a fact of the script revision, not of the generation. The trial does not cover source written by
  hand, patches or the idiomatic level.
- **Replaced pictures and sounds, Lua hooks.** Nothing found speaks against them; neither was tried.
- **Export to the original.** `catalog_open_file@0x41b6c0` opens a loose file of the record's name before the archive, and
  the install ships five loose scripts. So patched scripts and replaced assets should work in the original as loose files.

## 4. What needs an answer for めいどいんばに～

### 4.1 Ids of new files

On SYS4 a mod's new files are an append catalog, and a file's id is `selector << 24 | record`. Here:

- 0.87D indexes one catalog by the id as it is (`id * 0x50`), without a selector and without a bounds check.
- The scripts cut ids to 16 bits: `FIELD@0x2558` and `FIELDEVE@0x2e` the script of an entrance cell (`0x102`),
  `FIELDEVC@0x87` the room itself, `FIELDEVK@0x1c` and `FIELDEVN@0x23` the scripts of a death. `FIELDEVC` reads a high
  word that is not 0 as the place to arrive at, and bit `0x10000` of a death script is a flag. So an id with a selector
  calls another script.
- The object slots (`0x4cb`) hold numbers of preloaded slots, not ids, and are no obstacle.

**Leaning:** plain ids after the catalog's last record (3,150 to 65,535), kept stable per mod as selectors are kept today.
The alternative, a base mod that patches every place that cuts an id, would put those patches under every mod.
An export of new files to the original would have to add records to `SYS3INI.BIN`. 0.87D allocates its tables from the counts
in that file (`docs/engine-re.md`, "ARCGameEngine 0.87D"), so a longer one should load; that is read and untested. All mods
would share the one file.

### 4.2 Saves

- They hold no script positions, so a patched script cannot break an older save that way.
- They hold the room's script id (cell `0x0`). So ids must stay stable, and a save made in a mod's room needs that mod.
- `SidecarNativeDatStore` writes the mod stamp and the mods' state for numbered saves only; its `SaveNamed` passes
  through. This game's saves are all named by its scripts (`SAVEA.DAT`, the shared `SAVEX.DAT`), so today they would carry
  neither.

### 4.3 Data

No record tables, so the `<game>.tables` kind has nothing to hold. Every room script writes one layout
(`docs/maidinbunny-data-tables.md`): the grid, the neighbours, the entrance scripts, the objects. A data kind of rooms,
applied right after a room's script ran, would be the counterpart.

### 4.4 Gameplay, scenes, text

- Nearly all gameplay is one loop in `FIELD`, at about 33 ms a frame. Named patch points there matter most, and a hook's
  cost per frame counts.
- A scene draws its text itself, one line cut by hand per run, so a new scene needs a source module of its own.
- Rooms start scenes by story flags; there is no scene registry to add to.
- Translation does not reach this text (`docs/backlog.md`, the game's item).

## 5. What bg2 answered

Collected on 2026-12-26 while bringing it up (`feature/bg2`). The questions are the ones these notes set before.

| Question | bg2 (AGE 3.37C) | Next to SYS4 |
|---|---|---|
| 1. Does it mount append catalogs, and what runs their record 0? | Yes: `*.AAI` beside the program, the magic `S3AC`, the selector in an id's high byte (`docs/engine-re.md`, "AGE 3.37C", "Append catalogs"; read, not run). Op `0x143` exists and would run every record 0, but no script of the game calls it | The mechanism is the same. The call is missing, so `SYSTEM3`, the first script, has to be patched to make it |
| 2. Do its scripts cut or pack ids? | No. Five of its script calls are computed: the scene (`SYSTEM3@0x2e1`), the map (`FIELD@0x30c`), the map's events (`FIELD@0x134b`), the effects of a battle's action (`BTL@0x3b7b`, a preload) and `HMODE@0x1120`. Their cells and tables hold whole ids. The 16-bit masks in seven scripts split other values: an enemy's number in a battle place, a position, flags | The same |
| 3. Are its saves numbered, and do they hold script positions? | Both (layout 2, `docs/sys4-format-notes.md`). The map in play is saved as a script id too | The same: stamps, mod state and the rule about patched scripts apply |
| 4. Do its `*INIT` scripts fit the record tables? | Yes: ten tables are declared in `vm-map/globals-bg2.toml`. But `SYSTEM3` calls the scripts one by one; there is no `INIT2` with its chain of hooks | The tables fit. A base mod's "data is ready" event needs a patch point in `SYSTEM3` |
| 5. Is its text SYS4's retained layer? | Yes: layouts, message records, groups and the backlog, drawn into surfaces | The same in kind. The ADV module and the text catalogs were not tried on it |
| 6. Do its facts hold for the other three? | Not known: the executables of pg2, kuutei and tayuuta are not read | |

**What this says about generation and revision.** On every point answered, 3.37C is SYS4 with another magic. What §4 lists is
めいどいんばに～'s own, or 0.87D's. Between the two engines the line is the revision, not the generation: 0.87D has no
appends, no numbered saves and no retained text, and 3.37C has all three. So a design would probably be:

- For bg2, SYS4's mods with the generation's magic, a patch of `SYSTEM3` that runs the appends' record 0, and a base mod whose
  events start there.
- For めいどいんばに～, the answers of §4, or patches and replaced files only.

What the port lacks for the first: `SysGeneration.Sys3.AppendMagic` is still null, the append writer takes `S4AC` only, and the
toolchain takes the script magic `SYS4` only (§3). Whether an engine mounts appends is the build's to say, since 0.87D
must not.

## 6. Open for the user

1. The id scheme for めいどいんばに～ (§4.1).
2. Whether export to the original matters for SYS3, and whether patches and replacements are enough. Proposed: enough.
3. The first version's scope. Proposed: the header, ids, saves, patch points in `FIELD` and a small base mod; the room
   data kind after one real mod has shown what it needs; scene modules and translation later.
