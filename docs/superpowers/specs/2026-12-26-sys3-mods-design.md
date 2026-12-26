# Mods for SYS3 games — design

**Status: accepted by the user 2026-12-26, and built the same day, milestones 0 to 5 (§14). The user asked for milestones 1 to 3
in one go, then for 4 and for 5.**
Written after the talk about the notes (`2026-12-26-sys3-mods-notes.md`), whose open points it settles; §2 has the user's
decisions. An agent checked the first draft against the code the same day, and its findings are folded in (§13).
Paths are relative to `age-reimpl/`, and the code named is `feature/bg2` at `e12ed1a9`, before milestone 0.

## 1. Purpose

Mods work for SYS4 games. Two SYS3 games run now: 戦女神2 (bg2, AGE 3.37C) and めいどいんばに～ (maidinbunny, AGE 0.87D).
This design says:

- how one toolchain serves both, and where it differs;
- how the code says what an engine version allows, so that no part of it asks for a generation or compares versions;
- what a modder is told where a game allows less;
- in what order it is built, with which gates.

What the notes found is not repeated. In short: for mods, 3.37C is SYS4 with other file marks. 0.87D is not: it has one
file list and no appends, its saves hold the banks alone, and its scenes draw their own text.

## 2. The user's decisions (2026-12-26)

1. **The engine version says what is allowed.** めいどいんばに～ gets no generation of its own, though its engine is "a
   proto-SYS3": the generation stays how files are read.
2. **bg2's first script runs the mods' startup scripts.** The place is declared with the game, not in the engine.
3. **めいどいんばに～'s first version** has changed files, new scripts, pictures and sounds, simple Lua hooks and the stamp
   beside a save. Tools for making rooms come later.
4. **New files in めいどいんばに～ continue the game's list.**
5. **Both games can be exported** to the original.
6. **bg2 first,** to full mod support, then めいどいんばに～.
7. **A modding level means everything the game and its engine allow,** with the limits listed beside it.

## 3. Where the toolchain splits

```
package → compile, patch, resolve names → place new files → link cache → run, or export
                                           ├─ append catalogs   (SYS4, bg2)
                                           └─ a longer list     (maidinbunny)
```

Only one step differs: **which number a new file gets, and which list file is written.**

- **Before it,** mods name files, and never number them. A compiled script or a plan holds `Resource` operands
  (`mod.id:NAME`), and `ResolveResources` fills in the numbers (mod loader spec §6.2). So packages, source, patches and
  their conflicts are the same for every game.
- **After it,** the engine opens a number through the catalog it was given, and does not know which files are a mod's.

**Rejected:**

- *A second toolchain, or a SYS3 mode in this one.* It would copy everything for one differing step.
- *Append catalogs for 0.87D in the port alone,* with a table from low numbers to append records. The port would then run
  something that the original cannot, and an export would need a second writer that nothing else tests.
- *Append numbers in めいどいんばに～, with patches where its scripts cut a number.* The upper half of an entrance's cell is
  where Elena arrives (notes §4.1), so the cells of every room would need another format.

## 4. What each part says

| Fact | Where it is said | Why there |
|---|---|---|
| How a catalog, an append and a script are marked | The generation (`SysGeneration`) | It is how files are read |
| How new files get in | The engine version (`EngineBuild`), new | 0.87D and 3.37C share a generation and differ |
| What a save holds; whether text is pixels in a surface | The engine version, already (`SaveRules.HoldsScene`, `TextRules.DrawsIntoSurfaces`) | |
| Which opcodes a script may use | The ABI, already | It lists what the game's scripts use, and what the engine was read to have beyond that can be added (§6) |
| The highest number the game's scripts can pass on | The game's profile, new | The scripts cut it, not the engine |
| The script's header length | The script (field F6 at `+0x20`), and for a new script the ABI's data | It is the script revision's |
| Where startup scripts are run from | The game's patch points | It is a place in a game's script |
| What a room is | The game's base mod | No tool needs to know |

### 4.1 The engine version

```csharp
/// <summary>How an engine build takes files that the game's own list does not have.</summary>
public enum NewFiles
{
    /// <summary>No way is known. A mod may change files only.</summary>
    None,
    /// <summary>It mounts append catalogs (*.AAI). A number is selector << 24 | record.</summary>
    AppendCatalogs,
    /// <summary>It has one list, of any length. A number is a position in it.</summary>
    LongerList,
}
```

`EngineBuild` gets it as a value of its own beside `Rules`, since no native reads it. The type lives in `Ome.Engine`. The
composition hands the value to the catalog's reader and to `ModLinkBase`, which both lie below `Ome.Engine.Vm`.

- 4.24J says `AppendCatalogs`, and the other SYS4 builds and 3.37C inherit it. That is what the port does for SYS4 today.
- 0.87D says `None` until milestone 4, then `LongerList`. Until then the link refuses new files there (§8).
- A build with no parent must state it, so an engine nobody has read claims nothing. pg2, kuutei and tayuuta get theirs
  when their engines are read.

**No version comparison.** "Below 1.0" would answer for engines nobody has read, and the layering spec (§7.6) allows no
build check below the composition.

### 4.2 The generation

`SysGeneration.Sys3.AppendMagic` becomes `S3AC`, which is true of the generation: pg2 ships such a file. Whether it is
mounted follows `NewFiles`:

- `Sys4AssetCatalog.Load` takes the value as a required argument and mounts the install's `*.AAI` only under
  `AppendCatalogs`. A default that followed the file's mark would mount appends for 0.87D. A caller that knows no engine
  version (recognising an install, the bare readers of `ResourceMap` and `Sys4ScriptProvider`, a tool) says which it wants.
- `InstallIntake` looks at installs without a profile, so it lists an `*.AAI` by its mark and says that mounting it is the
  engine version's question.
- `Sys4AppendCatalogWriter` accepts the append mark of any generation. The layout is one: pg2's catalog reads as it is
  once its mark is accepted (notes §2).

### 4.3 The game's profile

`highestFileNumber` in the manifest, optional: 65,535 for めいどいんばに～. Without it a longer list may use every number below
`0x1000000`. The evidence is in the notes, §4.1, and moves to `docs/maidinbunny-data-tables.md` when this is built. An unknown
top-level key of a manifest is ignored today, so a test holds めいどいんばに～'s to the value.

### 4.4 Script headers

`IrDecoder` takes the script marks of any generation, and the header's length from F6, as `Sys4Loader` does. `IrScript`
already keeps F6, so `IrEncoder` writes the length it says and leaves the third table out of a two-table script. For a new
script the length is data of the ABI's layer (`vm-map/opcodes.toml`): `0x14` for `SYS3087`, `0x1c` for the others. So no
code names a revision.

The other places that assume 60 bytes follow: `IrScript.HeaderSize`, `OmsCanonical.Field6`, `OmsRawDecompiler` (it would
write a layout sidecar for every 0.87D script), `OmsSourceRoundTrip`, and the patch applier, which records an inserted
local call (op `0x8f`) in the third table and must not where there is none. The game's own scripts use that op without one.

## 5. Placing new files

One plain result per link attempt holds the numbers. Everything that uses a selector today reads it instead:

```csharp
/// <summary>The numbers of one link attempt's new files, and what the profile must remember of them.</summary>
public sealed record NewFileNumbers
{
    /// <summary>The number the game's scripts use for a mod's new file.</summary>
    public uint Of(string modId, string name);
    /// <summary>The mod's selector, which names its archive and its records on every game.</summary>
    public int SelectorOf(string modId);
    /// <summary>What the profile remembers, saved only when the link succeeds.</summary>
    public NumberStore Store { get; }
    /// <summary>All of it as text, for both cache keys.</summary>
    public string KeyText { get; }
}
```

- **Who reads it:** the linker when it resolves a name, the Lua linker, `omp check` and `omp explain`, the language
  assets' names, both cache keys (`ComputeKey` and the one for skipped mods), `link.json`, and the save stamp from there.
  The numbers must be in the keys: a cached layer with old numbers under a store that says others would load the wrong
  room.
- **What is written** is one of two functions, chosen by `NewFiles`. The link cache and an export call the same one.
- **`NumberStore`** is `SelectorStore` grown to cover `selectors.toml` and `files.toml` (§5.2) with one load, merge, release
  and copy. The launcher's copying of saves, its list of held selectors, its library and `--forget-mod` then change once.
- **The formula** `selector << 24 | record` is written out five times in the tools today: `ModLinker`,
  `LinkedCatalog.PackedId`, `ModLuaLinker`, and the commands `oms-patch` and `oms-append`. The first three read the result. The
  two commands have no stack of packages, only `--selector`, so they refuse on a game with a longer list and name
  `omp build`. The engine's reading side keeps its own copy: there it is AGE's format.

### 5.1 Append catalogs

What the linker does now, for SYS4 and bg2: one selector per mod, one `APPENDnn.AAI`/`.ALF` pair, and record 0 is a script
that the game runs at boot, or a stub the linker makes.

### 5.2 A longer list

**The number.** Each new file gets the lowest free number after the game's last (3,149), up to `highestFileNumber`.
めいどいんばに～ has 62,386.

- The number is per file, not a block per mod: a mod may grow, and a block would have to guess by how much.
- The profile remembers it in `mods/files.toml`, beside `selectors.toml` and under its rules: a file keeps its number
  whatever the load order; a file or mod that goes away keeps it reserved; `--forget-mod` releases a mod's. Saves copied
  between profiles merge the two stores, and a clash refuses the copy. A profile duplicated without its saves gets neither.
- A mod still has a selector. There it only names things: the archive `APPENDnn.ALF` and the records' `$n$` prefix, which
  keeps two mods' files of one name apart. So the names are the same on every game.

**What is written.** One archive per mod, exactly as for an append, and one `SYS3INI.BIN`:

- the installed file's header, archive names, records, music list and settings, unchanged;
- each mod's archive name after the game's archives, and each new file's record at its number;
- at a reserved number with no file now, a record named `@` at offset `0xffffffff`, as bg2's list has. めいどいんばに～'s has
  none, so milestone 4 tries that too.

**In the port,** two places learn of it. The start loads the linked layer's list in place of the install's, while the game's
folder stays the install's. And the asset store opens the archives after the game's own from the layer's folder: today it
picks the folder by selector, and every record of a longer list has selector 0. Beyond that a mod's file is an entry of the
list.

**In the original,** 0.87D reads the same file. It sizes both tables from the counts in the file
(`catalog_parse_directory@0x41b540`), and opens a record's archive by the name in the list (`catalog_open_file@0x41b6c0`).
That is read and not tried, so milestone 4 starts by trying it.

**An export replaces the game's list.** An export for a SYS4 game adds files, and replaces one only where the install ships a
loose file of that name. This one always replaces the list, and two exports cannot be combined. So `omp export` says that it belongs into a copy of the game, as the guide already
advises. The port refuses to link onto a list that names an `APPENDnn.ALF`: that is an exported one, and its last number is
not the game's.

**The first script is a file like any other.** 0.87D has no op `0x143`, so no stub is made and nothing runs at boot. A mod
that needs a start patches a script or takes `ome.session.start`.

## 6. Startup scripts on bg2

On SYS4 each game's `INIT2` runs op `0x143`, which runs record 0 of every append. 3.37C has the op, and no script of bg2
uses it. The linker therefore adds the call:

- **The opcode.** bg2's ABI holds what its scripts use, so it lacks `0x143`, and the patch applier and the loader would both
  refuse it. The `SYS3288` layer gets it as a member of its own, with native's handler (`0x410cc0`) as the evidence.
- **The place** is a patch point of the game with a role: `role = "startup-scripts"` in `vm-map/patch-points-bg2.toml`,
  carried into the base mod's `layout/points.json`. It is the op `0xae` that follows the five table scripts. Control comes
  there at every boot and every load, as it does in SYS4's `INIT2`. bg2 has two revisions of `SYSTEM3`, so the point has two
  places: `0x1fb` in the loose one (`SYS3290`), which this install runs, and `0x1f8` in the archive's (`SYS3288`).
- **When:** the game has such a point, and a mod of the stack has a script listed first (not the generated stub).
  Otherwise `SYSTEM3` stays as it is.
- **How:** as a plan that comes before every mod's, so the call runs before what mods insert at the same place, and before
  the Lua hooks there. The plan belongs to the linker and carries a fixed label, not a mod's id.
- **An export has it too,** since it is a patched script like any other. This is why it is not in the base mod: base mods
  run only in the port (`target = "extended"`).
- **When it cannot be added,** the link stops, since a startup script that silently does not run would be worse:
  - a mod replaced `SYSTEM3`, or its patch replaces that place: the error names that mod alone, so `--skip-failed-mods` can
    drop it. An error that named only the linker's plan would make it try again for ever;
  - the install has a `SYSTEM3` the point does not know: the error gives its fingerprint and no mod.

SYS4 games have no such point, and nothing changes for them. `FINIT`, `CHINIT` and `INIT` write the start values later, before
the title, so a startup script does not see them (§9).

## 7. Saves

`SidecarNativeDatStore` keeps the stamp and the mods' state beside numbered saves, and passes saves with a name through.

**The stamp** goes beside named saves as well: `SAVEA.mods.toml` beside `SAVEA.DAT`.

- The store's files are keyed by the save file's name instead of by the slot. Numbered saves keep the names they have.
- The stamp gets the numbers of the stack's new files, and the comparison reports one that changed. As now, it warns and
  never blocks.
- **When it is compared.** Op `0xab` reads a save for more than a load: both save pages read every save there is, to show
  what it holds (`LOAD@0x1cc`, `SAVE@0x26f`), and `SAVEX.DAT` is read with it too. So reading only remembers the stamp, and
  the comparison comes at op `0xad`, which takes over the loaded play time. The game runs it once, right after a real load
  (`LOAD@0xe0a`).
- The game's shared save (the profile's `sharedSave`, `SAVEX.DAT`) gets no stamp, as `SAVE.DAT` does not: it holds options
  and what is kept across games.
- The launcher copies saves by the pattern `SAVEnn.*` and by a save's own mark. It must take a named save's stamp along, and
  must not leave an old one beside a replaced save.

**`maid.state` is not kept in version 1** on a build whose saves hold no scene. A SYS4 load ends the scripts and builds a
new Lua session from the save. Here op `0xab` replaces the banks in the middle of a running script, and most of its uses
are not loads at all, so when a session's state should change needs a design of its own. Until then using `maid.state` is an
error that says so, the first time a handler touches it. The two events that go with it, `ome.save.writing` and
`ome.session.resumed`, would never be raised, so the link refuses a hook on them. Silence is the one wrong answer.

**What stays open:** a save made in a room that a mod adds by hand needs that mod. The stamp warns, and then the room's
number opens nothing. The dialog for that case (mod stages design) is kept in the mods' state, so it comes with it.

## 8. What a modder is told

The link refuses what cannot work, before the game starts, and names the engine version:

| A package has | Where it cannot work | What happens |
|---|---|---|
| New scripts or files | `NewFiles.None` | The link stops: "adds new files, which this game's engine (AGE …) cannot load" |
| A hook on `ome.save.writing` or `ome.session.resumed` | Saves hold no scene | The link stops (§7) |
| `text/` catalogs, for this game | Text is pixels in a surface | The link stops: "translates text that this game's scripts draw themselves" |
| Data files | The base mod accepts no such kind | The link stops, as it does today |
| Lua using `maid.state` | Saves hold no scene | An error at first use (§7) |

A language package for every game (one without `[game]`) stays allowed: its shell text works everywhere.

A package cannot say that its first script is meant to run at boot, so on a longer list the guide says that nothing does,
and the report does not repeat it for every mod. The texts that speak of an append catalog, of record 0 at `INIT2` or of a
moved selector follow the placement (`ModCatalogBuilder`, `ModLinkCache`, `ModSaveStamp`, `omp explain`, `locate`).

**Limits in the manifest.** The games page is built by a Python tool that reads manifests, and the engine version is C#.
So the manifest repeats the result, as it repeats the ABI, and a test compares the two:

```json
"support": { "play": "P3", "modding": "M3", "limits": ["data-files", "mod-state", "startup-scripts", "translation"] }
```

`mod-state` and `translation` are worked out from the engine version's rules, `startup-scripts` and `new-files` from
`NewFiles`, and `data-files` from the base mod. A missing opcode says nothing, since an ABI holds what scripts use. The
games page shows the limits in words beside the level, and the launcher may later.

**Levels.** M1 to M3 mean everything the game and its engine allow, so めいどいんばに～ can be "supported" (P3 and M3) with the
limits above. `docs/adding-a-game.md` §1 says so.

## 9. The two base mods

**`bg2-base`** follows `docs/adding-a-game.md`, step 10, as a SYS4 game's does: the layout, the ten record tables as
`bg2.tables`, the ADV module, a helper. Three events are clear already, each with a place in both revisions of its script:

- the tables are layered: the startup point (§6), after the startup scripts;
- the start values are written: before `TITLE`;
- a new game begins: in `SC2990`, once it has cleared the bags and flags (`0xc49`). What a mod gives the player belongs
  here; at the event before the title the new game would wipe it.

The tables that are loaded later (`EEINIT`, `ELSEL`, `SHINIT` and their kin) get theirs from the survey.

**`maidinbunny-base`** has the layout, the events and a helper, and accepts no data kind. The events that matter are in
`FIELD`: a room's script has run and nothing is drawn yet, and an entrance is about to be taken. `FIELD` runs about 30
times a second, so a hook inside its loop is measured before it is offered. Its source module holds how a scene draws a
line and waits; how far that goes is settled with the first example.

Nothing about rooms goes into the engine or the tools. A room data kind waits for a real mod that needs it.

## 10. Milestones

Work goes on on `feature/bg2` and, for めいどいんばに～, on a branch from it. Nothing is merged into `develop`.

| | What | Done when |
|---|---|---|
| 0 | `NewFileNumbers` and `NumberStore` (§5), append catalogs only | The mod, selector and link cache tests pass, and an example stack links to the same files, byte for byte |
| 1 | `NewFiles`, the generation's append mark, SYS3 appends in the reader and the writer, script headers (§4), and every refusal of §8 | bg2 mounts an append catalog that the writer made. `oms-roundtrip` returns every script of both games. A mod with new files is refused for めいどいんばに～. No SYS4 result changes |
| 2 | bg2 to M1: the opcode and the startup call (§6), and step 10's script part, which begins `bg2-base` (layout, points, ADV module) | M1's gates pass. The example mod runs in the port and, exported, in 3.37C: AGE loads the append, a script reaches its record, and its startup script runs |
| 3 | bg2 to M3: the rest of `bg2-base` | M3's gates pass, and the manifest says M3 |
| 4 | A longer list, `highestFileNumber`, the stamp beside named saves, the limits (§5.2, §7, §8) | First, a longer `SYS3INI.BIN` with an unused record loads in 0.87D, and a script reaches a new picture and a new script; if it does not, the plan stops here and goes back to the user. Then the port runs the same files an export writes, and a save made with a mod warns once, at its load, without it |
| 5 | めいどいんばに～ to M3: `maidinbunny-base`, its guide and an example mod | The levels' gates pass with the limits listed, and the example runs in the port and in the original |

Readers that refuse a key they do not know change with the milestone that adds it: `patch_points_build.py` and
`OmsPatchPoint` (`role`, milestone 2), and the manifest's `support` entry (`limits`, milestone 4).

Each milestone brings its references up to date: `docs/modding/` (which says "append catalog" and "record 0 runs at boot" as
if of every game), the two games' guides, `docs/adding-a-game.md` §7, and a row in `docs/engine-re.md`, "Where the port
differs from … on purpose", for anything that departs from native.

## 11. Not in this design

- A room data kind, rooms as a mod's content, and scene modules beyond the first example.
- Translation of text that scripts draw themselves (`docs/backlog.md`, めいどいんばに～'s item).
- `maid.state` in saves that hold no scene (§7).
- pg2, kuutei and tayuuta. pg2's own append raises a question for §6: what starts its `AUTORUN`, so that a call the linker
  adds would not run it twice.

## 12. Not verified

- 3.37C's append mounting and its op `0x143` are read from the decompile and never seen running (milestone 2).
- 0.87D with a longer list (milestone 4).
- Whether めいどいんばに～'s scripts cut the numbers of pictures or sounds. The cuts known are of script numbers. Milestone 4
  scans for them.
- The dialogue tools and text catalogs on bg2, and Lua hooks on either game.
- Whether a language's replacement pictures (`assets/<language>/`) reach the picture surfaces both games draw with.

## 13. The review

An agent that had not seen the talk checked the first draft against the code, the disassembly and the decompile on
2026-12-26. All twenty findings are folded in. Those that changed the design:

- bg2's opcode table lacks op `0x143`, so the startup call would have been refused (§6).
- めいどいんばに～'s save pages read every save with the op that loads one, so the stamp would have warned up to 18 times each
  time a page opens (§7).
- The new numbers were in neither cache key, nor in `link.json`, nor in the stamp (§5).
- bg2 has two revisions of `SYSTEM3`, and the first draft's place fitted one (§6).
- Refusing new files for めいどいんばに～ came three milestones after what refuses them today went away (§10).
- "The new game's data is ready" was the wrong name for the event before the title: a new game clears the bags after it
  (§9).

It also proposed the plain result object in place of a class per way (§5), and the header's length as the ABI's data (§4.4).

## 14. What the build adds and departs from

**Milestone 0 (2026-12-26): the numbers in one place.** `NewFileNumbers` and `NumberStore`, in `engine/Ome.Mods/Linking/`,
replace `SelectorStore` and the five copies of the formula. No package, command, message or file changes.

- **`NewFileNumbers` as built** differs from §5's sketch in its names. `Allocate` makes it, once per link attempt. `Of` takes
  the whole reference (`mod.id:NAME`), as a compiled script and a plan hold it, so its errors can quote it. `Selectors` gives
  every mod's selector in place of `SelectorOf`. `FilesOf` lists a mod's files in the order of its records.
- **A linked record carries its number** (`LinkedRecord.Number`), so the Lua linker and `omp check` and `explain` read it and
  compute nothing.
- **Both cache keys take text** (`NewFileNumbers.KeyText`; `NumberStore.KeyText` for a link that skipped mods, whose key is
  made before there are numbers).
- **`NumberStore` is given the `mods/` folder,** never a file in it, and lists its files' names (`FileNames`). So
  `files.toml` will change no caller: not the launcher's copying of saves, its duplicating of a profile, its library or
  `--forget-mod`.
- **`ModCatalogBuilder.Write`** is the one function that writes the new files, for the link cache and an export. Milestone 4
  chooses there.
- **`oms-patch` and `oms-append`** call the same formula (`NewFileNumbers.InAppend`). They are still to refuse on a longer list
  (milestone 4).

*Checked:* the same stacks were linked with the build before and after, on the installed 姫狩り, Kamidori and Arterial: example
mods, and two made for this that name each other's files, with an own picture in a language and a Lua call into an own
script. Each was launched six times (new, from the cache, in another order after `--forget-mod`, with mods that fail, and
twice skipping those), then checked, explained and exported. All 167 files are the same, byte for byte: scripts, catalogs,
cache keys, `link.json`, reports, stamps and `selectors.toml`. The toolchain's stamp was held fixed for this, since it
names the build. `oms-patch` and `oms-append` with `--selector` write the same files too.

**Milestone 1 (2026-12-26): SYS3's appends and scripts, and the refusals.**

- **`NewFiles` has two values so far,** `None` and `AppendCatalogs`. `LongerList` comes with milestone 4, with the code that reads it.
- **`EngineModding`** (`engine/Ome.Engine/Modding/`) is what the composition hands to `ModLinkBase`: the engine's version for
  messages, its ABI, `NewFiles`, whether saves hold a scene and whether the port draws the text. `EngineBuild.Modding` makes it
  from the build's rules, so the linker asks one record and never a build.
- **The header's length** is `script_header_length` of an ABI layer in `vm-map/opcodes.toml`, and `ScriptHeaderLayout`
  (`engine/Ome.Engine/Sys4/`) is the one place that knows where a header's tables lie. A sidecar's `field6` is written only
  for a script whose length is not its ABI's. The layer also has `spare_local_count`, which the design did not foresee:
  めいどいんばに～'s compiler counted one more slot for every local bank than the later ones did.
- **The refusals** are in `ModLinker` (new files), `ModLuaLinker` (the two save events) and `ModTextLinker` (text). The link goes
  on to report a package's other problems, and `--skip-failed-mods` drops the package alone.
- **`maid.state`** raises its error at the first read or write. The session writes no state file there.
- **A script that a catalog names and the install has no file for** is no script to the linker (`IAssetStore.Holds`), and
  `oms-roundtrip` counts it as `absent`: 14 of めいどいんばに～'s 1,551.

*Checked:* `oms-roundtrip` returns every script of both games at gate 1, raw, core and core `--fixed-point`: bg2's 567, and
めいどいんばに～'s 1,537. An export of a package with two new scripts is an `S3AC288` catalog that mounts beside bg2's real one, and
the scripts in it find each other. The same package is refused for めいどいんばに～. The comparison of milestone 0 was run again on 姫狩り,
Kamidori and Arterial, and its 167 files differ only in the id of the build that is part of the cache's keys.

**Milestone 2 (2026-12-26): 戦女神2 at M1.**

- **The startup call** is `ModLinker.AddStartupCall`. The plan is a `PatchUse` with no mod, first in the script's list, under the
  label `ModLinker.StartupCallLabel`. `ModLinkBase.StartupCall` makes it from the ABI's op, so the linker reads no ABI. The link's
  report has a note of it, `omp explain` names it among the plans of `SYSTEM3.BIN`, and it is part of the link cache's key.
- **The role is on the point,** not beside it: `OmsPatchPoint.Role`, one of a list of one so far, and at most one point of a game
  has it. `patch_points_build.py` checks both.
- **Op `0x143`** is in the layer `SYS3288`. The port's handler is the one every other build has.
- **`bg2-base`** has the layout, the point and `bg2.adv`. The game's scenes name no speaker by number, so a page is written in
  parts and the module has no speaker enum. Its templates lift 64 of every 100 instructions of the scenes.
- **Not foreseen: the hotspot table.** The example's scene ran in the port, and native AGE stopped at the next right click. A
  script's records stay in the engine's one table when it ends, which the port did not model: it kept a table per script. The
  port now has native's one table, and the example's scene empties it before it ends (`engine-re.md`, "What a script leaves in
  the table").
- **Not foreseen: the oldest scenes.** Five scenes number the compiler's temporaries under their own locals (SC0450, SC0470,
  SC0550, SC2590 and SC2990). The decompiler folds none of them, so their sidecars pin each lifted statement. The source compiles
  back to the same bytes.

*Checked:* `oms-roundtrip` at both levels returns all 567 scripts, with `--fixed-point` too; `oms-rebuild` runs the 144 scenes it can
alike at both levels; the patch probe gives every script back. `omp check` links both examples. Both were played on native AGE
3.37C, exported, and in the port: the same positions, and shots that differ only in the turning mark, with a save made inside
the mod's scene and its load. The scene's page shows the name the startup script wrote, so native mounts the exported catalog
and `SYSTEM3` runs its script. An English package drew the prologue's first pages in the port.

**Milestone 3 (2026-12-26): 戦女神2 at M3.**

- **A correction of §9.** `SC2990` clears the bags and flags only for a play after the ending. A first new game jumps over all of
  it (`SC2990@0x857`), so a mod's code at `0xc49` would not run there. The event for a play's start, `bg2.game.started`, is
  where both meet (`SC2990@0xd66`). The event before the title, `bg2.start.written`, is not wiped for a first new game: its
  values come from there. It lies in `INIT` before the game works anything out from them (`INIT@0x1a0`).
- **Eleven events** at eleven of twelve points: three for the boot and a play's start, three for a map and its encounters, three
  for a battle, and one each for a shop and the fusion. The twelfth point, `bg2.item.before_description`, is for a new item's two
  lines, which the game keeps as code.
- **`bg2.tables`** takes seven of the ten tables, `place.state` aside, and three new ones (`shop_page`, `shop_row`, `fusion`). It has
  three scopes: `field` by map, `shop` by 100 × kind + place, `crystal` by the crystal's item id. A scope is one number, so
  a shop, which is a kind at a place, needed the sum. The other tables are saved (`character`, `map`) or built for each battle
  (`battle_slot`).
- **Two helpers,** `give_item` and `recalculate`. The second is there because the game works a character's values out on its
  pages and in its shops only, and saves them.
- **Not foreseen: the developers' test start.** The title still has it behind entries that never run. An example mod opens it, in
  the original too, so a battle and the shops can be reached without playing to them.

*Checked:* `ModLuaLinkTests` binds all eleven events on the installed scripts, the loose files' revisions and the archives', and
runs the boot, a map, a shop and the fusion with a data file's parts, both helpers, and the examples. The
scenario `bg2-base-events.steps` runs three examples in the port through a new game, a battle won, a save on the map and its
load, a purchase and a fusion, and `bg2-map-battle.steps` a fourth, with a map's part and a battle whose enemies it chose. A play after the ending was started in the port from the console, with the save it offers
and that save's load. The test start was exported and ran in the original: the same map, the same picture to the pixel.
No difference from the original was added.

**Milestone 4 (2026-12-26): one longer list, and named saves.**

- **The original loads a longer list.** This was tried first, as §10 asks: a `SYS3INI.BIN` of 3,154 records with a second
  archive and an unused record started 0.87D, and a changed title ran a new script there, which drew a new picture
  (`engine-re.md`, "ARCGameEngine 0.87D"). The compressed body may be literals only.
- **§12's scan is done.** No picture's or sound's number is ever cut. A script's is, in 15 scripts, not the five that the notes
  named, and always to 16 bits, so 65,535 stands (`maidinbunny-data-tables.md`, "File numbers").
- **`Sys4LongerListWriter`** makes the list from the installed file's bytes, and shares the fields of a record and an archive
  with the append writer (`Sys4CatalogFields`). The linker gets the installed list as `ModLinkBase.FileList`: its name, bytes,
  archives, length and highest number. It is there only for a build with `NewFiles.LongerList`, and what asks for it asks that.
- **The port checks the layer's list** before it takes the install's place: it has to begin with everything the install's
  has. A cached layer of another install would otherwise shift every file.
- **`ModSaveStamp` has `[numbers."<mod>"]`** beside the selectors. On a longer list it compares the numbers and leaves the
  selectors out, because no save holds one there. A file that is new or gone is not reported: the mod's version says that.
- **When a named save is compared:** the save native remembers the name that op `0xab` loaded last, and op `0xad` hands it to
  the store (`INativeDatStore.NamedTaken`), once.
- **`oms-append` and `oms-patch --selector` refuse** on a longer list. Both write an append catalog's file for a selector the
  caller picks, which nothing there could mount.
- **Two departures from §8.** The limits a build causes are in the manifest already, though the game's modding level is still
  `none`, so that the test holds them from the start; the games page shows them only beside a level. `data-files` waits for
  the base mod, since it is that one's.

*Checked:* a test mod with two scripts, a picture, a sound and a change to the title was linked, launched and exported. The
port's linked list, archive and script are the export's, byte for byte. The export ran in the original, in a copy of the game: the same
script positions as the port, and the new picture equal in every pixel. Its second script opened the game's own save page, and a
save was made on both. In the port `SAVEA.mods.toml` lies beside `SAVEA.DAT`, and `SAVEX.DAT` has none. Loaded with the mod the save says
nothing. Loaded without it, the engine warns once, at the load, and not when the page lists the saves. The 78 example mods of the
other games were exported with the build before and after: the same files and the same reports.

**Milestone 5 (2026-12-26): めいどいんばに～ at M3.**

- **`maidinbunny-base`** has the layout, six events, three helpers (`give_item`, `heal`, `redraw`) and `maidinbunny.adv`. It accepts no
  data kind, so the manifest's `limits` got `data-files` beside the three of milestone 4.
- **The module's "speakers" are boxes.** A scene draws a line into one of five text boxes and writes the name as text, so
  `enum speaker` holds the boxes. It lifts lines in all scripts that draw text, and the frame of a scene in the field
  (`field_scene`, `end_field_scene`) is that of the game's own signposts.
- **§9's entrance event lies in `FIELDEVS`,** which 145 of the 146 entrances run. The first try was `FIELDEVC`, which reads like the
  entrances' script. No room has a cell that runs it, which showed only when the event did not come in play.
- **The loop's hook was measured before it was offered,** as §9 asks: a handler that counts took 0.012 ms at the median, 0.046 ms
  at the 99th percentile and 1.19 ms at most over 938 frames, of the 33 ms a frame has. So `maidinbunny.field.frame` is an event.
- **Not foreseen: half-width letters.** 0.87D draws a text two bytes at a time, so an English line can show a piece of an earlier
  text, or tear a full-width letter in two. The port draws such a line whole, on purpose (`engine-re.md`, "Where the port
  differs from 0.87D on purpose"), and `omp export` names each one (`PairedText`, `EngineModding.DrawsTextInPairs`).
- **The gates knew SYS4 alone in two places.** `oms-rebuild` takes this game's `S_nnn` and `H_nnn` for scenes, and the patch probe has
  another idle instruction (`G[0] = G[0]`) for an engine without the note's op `0x1a7`. The reference bundle asked every base mod for a
  shape, and now asks only one that accepts a data kind.
- **The native driver** names the scripts of an exported longer list (`$1$SIGN`), as it does an append's.
- **Two examples of script mods and one of Lua:** `example.maidinbunny-prologue-line`, `example.maidinbunny-signpost` (an object, a picture and a
  scene in the first room) and `example.maidinbunny-event-log`.

*Checked:* `oms-roundtrip` returns all 1,537 scripts at every level. `oms-rebuild` runs the 101 scenes it can alike, and the patch
probe gives every script back. Both script examples ran exported in the original and in the port: the prologue line's two pages
are the same in every pixel, and the signpost's differ only in what moves by the clock. `ModLuaLinkTests` binds all six events
on the installed scripts. The scenario `maidinbunny-base-events.steps` raises them in one run from a new game: the start with
the helper's bombs, an enemy beaten, a save, an entrance, a game over and the load.
