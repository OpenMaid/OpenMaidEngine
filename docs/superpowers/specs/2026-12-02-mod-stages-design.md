# Stages a mod adds — design

**Status: accepted 2026-12-02**, under the user's goal of that day, which asked for one short design of three gaps
that `example.kamidori-random-dungeon` found, a review by a fresh agent, and the build. The review's findings are
folded in (§9). The choices that were the user's to make are listed for them in §8, each taken as the smaller change.

The three gaps were backlog items of 2026-12-01 ("Mod loader and modding"):

1. no `kamidori-base` event covers every run of a stage's loaders;
2. a new stage cannot be written as data;
3. a save made on a mod's stage loads into the game's error box without the mod.

Ids and story flags of a mod's own (named records, `2026-11-28-named-records-notes.md`) are out of scope: the
examples keep the ids they picked by hand.

## 1. What the game does

The facts are in `docs/kamidori-data-tables.md` ("Who runs the loaders", "The template", "Winning, losing and
withdrawing"). What the design rests on:

- A floor's map comes from the map loaders (`mpinit_layer_script_ids`: MPINIT, then each append's) and a stage's
  tables from the stage loaders (`stage_loader_script_ids`: STINIT, then each append's). Where a script runs both, one
  loop runs them layer by layer: layer 0's map loader, layer 0's stage loader, layer 1's map loader, and so on
  (FIELD@`0x4df`..`0x524`, ORGANIZE@`0xa4e`..`0xa93`). So "every layer's map loader has run" and "every layer's stage
  loader has run" first hold at the same instruction, the one after the loop.
- Six scripts run the stage loaders, at seven sites, and two of them run the map loaders too:

  | Where | Runs | The instruction after the loaders |
  |---|---|---|
  | FIELD, entering a floor, unless `field_map_continue_mode` is 1 | map and stage | FIELD@`0x527` |
  | ORGANIZE, the party screen | map and stage | ORGANIZE@`0xa96` |
  | SELSTAGE, the stage list's preview of the stage under its cursor | stage | SELSTAGE@`0x1408` |
  | INFO3, for each stage its 獲得地点 view searches | stage | INFO3@`0xc18` |
  | INFO3, the floor's own again when the party is on one | stage | INFO3@`0xd20` |
  | ARENA | stage | ARENA@`0x14f5` |
  | INIT2, at the load of a save made on a floor (`party_on_field`) | stage | INIT2@`0x2b3` |

- A save keeps the map (the template, its size and the live grid lie in the saved prefix) and none of the stage's
  tables. So at a load on a floor INIT2 runs the stage loaders and then builds the floor's textures and objects from
  the tables they wrote (SETMAPTEX, SETHALLTEX, SETOBJ).
- FIELD's own save command saves `field_map_continue_mode` as 2 (FIELD@`0x28cb`), so after such a load the restored
  FIELD runs both chains again and reaches FIELD@`0x527`. The map loaders have then zeroed the template and the size
  (MPINIT@`0x0`) and written the floor they know. The live grid stays the save's (FIELD@`0x69e` copies the template
  only when the mode is 0), and the template is read again later (RESETLAND).
- The stage list is SELSTAGE: it is entered each time the list opens, and runs its first preview at SELSTAGE@`0x4d`.
  A restored frame runs from its script's entry, so a load of a save made on a floor the list led to enters it again.

## 2. Stage events (gap 1)

### 2.1 Points

`vm-map/patch-points-kamidori.toml` gains five points, each with the fingerprints of both installs (the translated
install has its own ARENA, FIELD, INIT2 and SELSTAGE, and the archive's ORGANIZE and INFO3):

| Point | Site | What holds there |
|---|---|---|
| `kamidori.stage.after_party_screen_loader` | ORGANIZE@`0xa96` | every layer's map and stage loader has run for the stage the party screen shows; it has placed no tile yet |
| `kamidori.stage.after_info_search_loader` | INFO3@`0xc18` | every layer's stage loader has run for one stage of the 獲得地点 search; `current_stage_id` is that stage, not the floor's |
| `kamidori.stage.after_arena_loader` | ARENA@`0x14f5` | every layer's stage loader has run for the arena battle's stage |
| `kamidori.stage.after_restore_loader` | INIT2@`0x2b3` | at a load on a floor, every layer's stage loader has run and INIT2 has built nothing from the tables yet |
| `kamidori.stage.list_opening` | SELSTAGE@`0x0` | the stage list is entered; it has read nothing of the stages yet |

The three points that exist stay as they are: `kamidori.stage.after_loader` (FIELD@`0x527`),
`kamidori.stage.after_list_preview` (SELSTAGE@`0x1408`) and `kamidori.stage.after_info_reload` (INFO3@`0xd20`).

### 2.2 Events

`mods/kamidori-base/events/stage.toml` gains three events.

| Event | Points | Fields |
|---|---|---|
| `kamidori.map.layered` | `after_loader`, `after_party_screen_loader` | `stage` (`current_stage_id`), `labyrinth` (`current_labyrinth_id`), `floor` (`current_floor_no`) |
| `kamidori.stage.layered` | `after_loader`, `after_party_screen_loader`, `after_list_preview`, `after_info_search_loader`, `after_info_reload`, `after_arena_loader`, `after_restore_loader` | `stage` |
| `kamidori.stage.list_opened` | `list_opening` | none |

- **`kamidori.map.layered`**: every layer's map loader has run for the floor. The template, the width and the height
  hold the floor as authored, or nothing for a floor no layer knows. A handler that writes a floor's map writes it
  here. It is raised only where the game runs the map loaders, FIELD's run and the party screen's, and so not for a
  preview, INFO, the arena or INIT2's rebuild, where the map is the one the party stands on. FIELD's run includes the
  one that follows a load of a save made with the floor's own SAVE (§1): the loaders have cleared the template again,
  and the handler writes the same map again (`maid.session.restoring` is true).
- **`kamidori.stage.layered`**: every layer's stage loader has run for `stage`, wherever the game runs them. A
  handler that writes what the loaders write (a stage's rules, texts, textures, objects, enemies, the party's tiles)
  subscribes here and makes the same change each time. It may run for a stage that is not being played (a preview, a
  search) and during a load (`maid.session.restoring`), so it writes tables and keeps no count.
- **`kamidori.stage.list_opened`**: the stage list opens. A handler that prepares what the list shows runs here,
  before the list reads the stages' state. It is raised too when a load restores a save made on a floor the list led
  to (`maid.session.restoring` is true and `party_on_field` is set), which a handler that prepares a new visit
  skips.

The names follow `kamidori.data.layered`, which is the boot's tables after every layer.

**The events that exist do not change**: `kamidori.stage.loaded` (the played stage: FIELD and INFO's reload),
`kamidori.stage.previewed`, `ready`, `round` and `close` keep their points, fields and meaning. No exported name
changes. Where an old event and a new one share an instruction, all their subscribers are in that instruction's one
list, by `priority` and then load order, as the Lua guide gives the order of an instruction's hooks.

### 2.3 Data files

`kamidori-base` applies a data file's stage part at `kamidori.stage.layered`, and no longer at
`kamidori.stage.loaded` and `kamidori.stage.previewed`: the new event is raised at both of their instructions, in the
same list and so at the same place in the load order, and at the party screen, the search, the arena and a load
besides. The map part (§3) is applied at `kamidori.map.layered`. The applier's `events` map names the two, so a file
with a part whose event this install does not raise is still refused whole.

Kamidori's `tables.lua` thereby has a third label and a third handler, and is no longer the same text as Himegari's.
The test that held the two files to one text (data patches gate 11) now holds what they still share: one applier
built the same way, and the boot and stage handlers.

An event with a list of points is raised only when every point binds. A third install whose ORGANIZE, ARENA, INFO3,
INIT2, SELSTAGE or FIELD is another revision therefore raises neither event, and stage parts are refused there with
the reason, where today the part would still be applied in the field. That trade is deliberate: a stage that the
field shows one way and the party screen another is worse than a clear refusal. It holds for Lua too: a hook on an
event that is not raised is a link error, so the dungeon example does not link on such an install, where its script
hooks would have.

### 2.4 The example and the backlog

`example.kamidori-random-dungeon` moves to the events: `on_map` at `kamidori.map.layered`, `on_stage_tables` at
`kamidori.stage.layered`, `on_stage_list` at `kamidori.stage.list_opened`. It drops its three script hooks and the
`vm` capability, and takes the stage from the event in place of matching the catalog. It then requires
`kamidori-base` 1.4.

The backlog item above the three ("a floor save loaded by another route misses `kamidori.stage.loaded`") is resolved
for data files and for any handler on `kamidori.stage.layered`, which INIT2's rebuild now raises.
`kamidori.stage.loaded` is still not raised there, by its meaning; the game guide says so.

### 2.5 The other games

Only Kamidori's base mod changes. What each other game would need is one backlog item: a look at where its scripts
run its stage and map loaders, and events at the runs its base mod's events miss.

## 3. A stage as data (gap 2)

### 3.1 Tables

`vm-map/globals-kamidori.toml` gains five tables under the `stage` scope and one field, all over globals the registry
already names. A document reaches them as `stage.<id>.<short name>.<record>.<field>`.

| Short name | Table | Records | Built by | Fields |
|---|---|---|---|---|
| `header` | `stage_header` | 1 | stage | `background_texture_asset_ids` [2], `map_tint_color`, `bgm_id`, `turn_limit_outcome` [2], `turn_limit` [2], `keep_conditions_on_revisit`, `victory_capture_object_slots` [3], `victory_defeat_unit`, `victory_story_flag`, `defeat_base_loss_mode`, `defeat_story_flag`, `faction_alliance` [5], `first_visit_party_restriction`, `map_texture_asset_overrides` [20], `description_lines` [4] |
| `goal` | `stage_goal` | 2 | stage | `texts` [6]: row 0 before the stage is cleared, row 1 after; three ways to win, then three to lose |
| `ally` | `stage_ally` | 10 | stage | `start_tile_x`, `start_tile_y`, `forced_unit_id`, `forced_first_visit_only`, `slot_required_story_flags` [5], `slot_forbidden_story_flags` [5] |
| `map` | `stage_map` | 1 | map | `width`, `height` |
| `map_row` | `stage_map_row` | 53 | map | `cells` [53]: one record for each row of the doubled grid |
| `reward` (exists) | `stage_reward` | 4 | stage | gains `required_story_flags` [2] |

A one-record table's record is `0`, as the format has it: `[stage.60.header.0]`. Two short names avoid a
boot table's name: the rows' table is `map_row` and not `terrain` (the terrain types), and the objective texts'
is `goal` and not `objective` (the 2,000 objectives), as Himegari's `stage_goal` is.

### 3.2 The map's form

The map is two tables, with no new syntax. `map.0` gives the size in tiles. `map_row.<y>` is row `y` of the game's
own grid (tile `(tx, ty)` is cell `[2ty][2tx]`, and the cells between tiles are their edges), and `cells` names the
columns it sets:

```toml
[stage.60.map.0]
width = 6
height = 5

[stage.60.map_row.2]                     # the first row of tiles
cells = { 2 = 2, 3 = 2, 4 = 2, 5 = 1, 6 = 13 }
```

The map loaders zero the whole grid at each run, so a file names only the cells that are not walls. An array for a
row or for the grid was considered and left out: the format refuses a row as an array on purpose (two files' edits
are compared cell by cell, and a position is easy to get wrong by one), and the grid's row 0 and column 0 are a frame
that an array would have to spell out.

The map is keyed by the stage, not by the labyrinth and floor number the map loader selects on. No two of the game's
209 stages share a floor, both runs of the map loaders have `current_stage_id` set, and a modder who adds a stage
then writes all of it under one id.

### 3.3 Saved cells that a loader builds

The template and the floor's size lie in the saved prefix. `base_mod_build.py` marks a field whose cells a save holds
as state, and the format refuses a file that sets one, because a load would bring the saved value back over a boot
table's edit. That reasoning does not hold for the map: its loader writes it whole each time the party sets out, the
file's part is applied after each run, and a save made on the floor holds the map as that run left it.

A `[[table]]` therefore may say `saved = "as_built"`: its cells lie in the saved prefix, and the part of the game that
builds it writes them whole at each run. Such a table's fields are not state. `stage_map` and `stage_map_row` say so;
no other table of any game changes. The key is read by `base_mod_build.py` and documented in the tools reference.
The registry lint refuses any other value, and the build refuses the key on a table with a field a save does not
hold. Whether the game really writes the table whole at each run is the registry's statement, which no tool checks.

At a load the statement is what makes the map work at all: the restored FIELD runs the map loaders again (§1), which
clear the template, so a floor no loader knows has no map until the file's part is applied after them.

### 3.4 What a file must set

STINIT clears most of a stage's cells before it writes a stage, and leaves seven fields as the last stage wrote
them: `bgm_id`, `map_tint_color`, `keep_conditions_on_revisit`, `first_visit_party_restriction`, the description
lines, the objective texts and the reward rows' texts. The game's own stages set each of them. A file that adds a stage
sets them too, or the stage shows another stage's. The game guide lists them; the format does not enforce it,
because a file that edits one of the game's stages rightly leaves them alone.

### 3.5 The example

`example.kamidori-fixed-floor`: one data file of `kamidori.tables`, no Lua and no OMS. It adds stage 40 of
ユイドラ鉱脈 (floor 40 of labyrinth 2; both are free in the game and its appends): its catalog entry, header,
objective and reward texts, a small map of three rooms, the party's tiles, a 拠点 for each side, a treasure and a few
enemies. `tools/drive/scenarios/port/kamidori-fixed-floor.steps` shows it in the stage list (the preview's enemies),
on the party screen (the party's tiles on its map), on the field, and after the load of a save made on it, and checks
the game's cells against the file at each, the template and the size after the load included.

### 3.6 What the registry needs first

Five of the globals are typed in the `RxC` form, which the table lint does not read: `floor_terrain_template`
(`int[53x53]`), `stage_objective_texts` (`string[2x6]`), `stage_reward_row_required_story_flags` (`int[4x2]`),
`stage_ally_slot_required_story_flags` and `stage_ally_slot_forbidden_story_flags` (both `int[10x5]`). They are
retyped `[R][C]`, as commit `816fd9f7` did for the boot tables' arrays; the layout does not change.

The form has precedents in other base mods: Tenmei's `map_setting` (one record with a width and a height) and
`map_row` (one record for each row of a grid), and Himegari's `stage_goal` (one record under the stage scope).

## 4. A save that needs a mod (gap 3)

### 4.1 What happens today

A save made on one of the dungeon's floors holds the floor's map and none of its stage tables. Loaded without the
mod, INIT2 runs the stage loaders, which write nothing for the stage, and then builds the floor's textures from
tables that are empty: the load stops at AGE's error box, 画像ファイル … の読み込みに失敗しました. The save stamp
names the mod, but its comparison is written to the log and to `diagnostics/mod-save-stamps.txt` only, and it lists
every difference of the mod stack, most of which do no harm.

### 4.2 The mark

A mod marks a save from Lua, while the save is written:

```lua
function on_save(event)                       -- a handler of ome.save.writing
    if on_one_of_my_floors() then
        maid.save.needs_mod("the party is on a floor of 変幻の坑道")
    end
end
```

- `maid.save.needs_mod(reason)` marks the save being written as needing the calling mod. It is valid only while one
  of the mod's `ome.save.writing` handlers runs, and raises a Lua error anywhere else. `reason` is one line of 1 to
  200 characters, in the mod's words; the player reads it. Every mod has the function: it needs no capability.
- The mod decides at each save. A save whose handler does not call it is not marked, so a save made after the party
  left the floor is free of the mod again. The engine knows a mod's id, its name and the text, and nothing of why.
- The mark is kept in the mod's block of `SAVEnn.modstate.json`, the file that already holds the mod's state beside
  the save: `"needs": { "name": "<the mod's name>", "reason": "<reason>" }` next to `version` and `state`. The file's
  format number stays 1: a reader ignores a key it does not know, and an entry without `needs` is not marked. The
  native save file is not touched, so native AGE and a port without the mark read the save as before.
- A block of a mod that is not in the session is carried unchanged into the next save, as it is today, and its mark
  with it: with the mod away, nobody can say that the save no longer needs it.

**What carries it.** The runtime's record of a mod (`ModRuntimeMod`) and the link cache's entry gain the manifest's
name; an entry cached before has none, and the mark then names the mod by its id. A state block (`ModStateBlock`)
gains the mark, and the state file's reader and writer take it both ways, so a carried block keeps it. A `needs`
that is not an object with a text for a reason is ignored: it does not make the file unreadable, which would empty
every mod's state. A port build older than this one reads the file, ignores the key and writes the block without it,
so a save made over a loaded marked save by an older build loses the mark.

**The mark's life.** The save handlers run as `before` hooks of the save instruction, and the state file is written
later, inside the save op. So:

- the marks the handlers have made are dropped when a save instruction's `ome.save.writing` handlers start, so a save
  that was skipped or that failed marks nothing later;
- the save's record takes them: a mod that is in the session gets exactly the mark its handler made for this save,
  or none, whatever its last block held, also where its state did not serialize and its last good block is kept;
- a handler that fails after it called the function has still marked the save: the warning it leads to is harmless;
- a mod that is in the stack and switched off for the session (its handlers failed) has its block carried with its
  mark. The check below goes by the stack, and the load that follows builds a new session in which the mod runs
  again, so such a mark does not warn.

### 4.3 The check

`SavesAndSettings.LoadNumbered` reads the save and the files beside it and decodes all of it before anything changes.
The check sits between the two, for both load ops (`0x19f` and `0x1a1`). The save native holds no wait, so the
interpreter's `TryLoadNumberedState`, the one caller, gives it the question as a callback that calls the input and
waits native (`_waits.ConfirmSaveNeeds`); the order is read and decode, the marks, the question, then the records:

1. The scripting native reads the marks from the state file. A file that cannot be read, or that does not belong to
   its save (the time and play time differ), gives none. A mark counts when its mod is not in the running stack.
2. With no such mark the load goes on as today.
3. Otherwise the engine asks the player, in a dialog of the port's own, in the shell's language. It names each mod
   (its name, id and version) with its reason, says that the mod is not enabled and that the game may not be able to
   go on without it, and has two answers: **読み込む** and **読み込まない**, the second being the default.
4. 読み込む: the load goes on as today. The stamp's rule holds: the port warns and does not block.
5. 読み込まない: nothing is read into the game (`NumberedLoad.Declined`), the save and its files are as they were,
   and the engine returns to the title as the 終了 dialog's タイトルに戻る does (`RequestRootReload`: the op writes
   status 1 and falls through, and the reload happens at the next instruction boundary). A stop or a return to the
   title asked for while the dialog is open answers the same.

The two ops could not wait before and now may: their `waits` fact in `vm-map/opcodes.toml` becomes `may`, written by
`opcode_flow.py --apply`; `leaves` does not change.

Why a declined load returns to the title: the op's own answer for a load that does not happen is status 1, after
which the script goes on. No game's load screen is written for that when the slot holds a save. Driven on 2026-12-02
with a truncated copy of a save: Kamidori's SAVE has by then closed its ロードしますか？ prompt without unwinding it,
and its next instruction raises AGE's error box (Depth が不正です SAVE.BIN != SBUNKI.BIN at SAVE@`0x289`). The title
is the one place every game can go on from, and the player who answered ロードしますか？ with はい had already left
the session behind. The dialog says that declining returns to the title.

A front end with no dialogs declines: the shell-services native answers 読み込まない itself when it has no dialogs
device, and a stand-in's waits (the interface's default) decline too. Both write one English line naming the mods to
the diagnostics, composed in the engine, since the shell's string tables belong to the front end.

Op `0x19f` is in no script of the thirteen games, so its declined path is tested in the engine's tests alone. Op
`0x1a1` is also in scene scripts of nine other games, so a declined load that one of those scenes asked for returns
to the title as well.

The pieces follow the engine's layers. The mark's reader and the outcome are the scripting and save natives'. The
dialog is opened by the shell-services native and shown by the front end through `IShellDialogs`, as AGE's boxes are;
the wait is the input and waits native's. Its text is engine-owned text in the shell's string tables (`save-needs.*`
in `ja.json` and `en.json`), which a language package may translate. The driver's `dialogs` step lists it in Japanese
and `answer` presses its buttons.

### 4.4 The example

`example.kamidori-random-dungeon` subscribes to `ome.save.writing` and marks the save when the party is on one of
its floors (`party_on_field`, and `current_stage_id` is one of the floors it holds). Its README's limit ("a save made
on one of these floors cannot be loaded without the mod") becomes what the player now sees.

`tools/drive/scenarios/port/kamidori-random-dungeon-load-without.steps` runs without the mod on the sandbox the
dungeon's own scenario leaves: it loads the save made on the floor, reads the dialog (the mod's id and its reason),
answers 読み込まない and finds the title; then loads a save made in the workshop, which no dialog interrupts.

### 4.5 What it leaves out

- **A data-only stage's saves.** A package with no Lua cannot mark a save, so a save made on
  `example.kamidori-fixed-floor`'s stage still loads into the game's error box without it. `kamidori-base` could mark
  for the package whose file gave the played stage its header, which needs a rule for "gave the stage" and a way for a
  base mod to mark on another package's behalf. A backlog item.
- **Native AGE**, which reads no state file: it loads the save into its own error box, as before.
- **A mod that is on but older than the one that marked**: `maid.mod.state_version` is the mod's own to check.

## 5. Versions, generated files and guides

- `kamidori-base` 1.3.0 → 1.4.0: events, points, tables and fields are added and no exported name changes, so the
  major version stays. The examples that use the additions require `>=1.4, <2`.
- `ome-records` does not change: a second label under one scope and a column-keyed row are what it already reads.
- The maid API stays version 1: `maid.save.needs_mod` is an addition, as `maid.text_fits` was.
- Rebuilt: the patch point reference and `layout/points.json`, the global reference, the base mod's layout, record
  map, shape, `oms/globals.json` and `exports.txt`, the games page, `docs/script-index-kamidori.json`, and the opcode
  registry's control facts with the opcode reference and the generated opcode tools.
- Guides and references: `docs/modding/games/kamidori.md` (the events, what a file sets for a new stage, the map's
  form, what the game copies of the new fields into saved state), the data files guide (the exception to "a field the
  save holds is refused"), the Lua guide (`maid.save.needs_mod`, the state file's `needs`) and the editor stubs, the
  command guide (the state file, the save stamps), the troubleshooting guide (the dialog),
  `docs/kamidori-data-tables.md` ("Who runs the loaders": the events at each run), `vm-map/scripts-kamidori.toml`
  (who runs STINIT), `mods/kamidori-base/README.md`, the examples' README, the tools reference
  (`saved = "as_built"`, the driver's dialogs), and the data patches plan's record of what changed since (where
  Kamidori's stage part is applied; a saved table a file may set).

## 6. Checks

- **Engine tests.** The link raises the three events on both installs and binds each point; the base mod's
  `[[accepts.at]]` list; a stage and a map part applied at the new events and refused where one is not raised; the
  map tables' fields are not state and the shape and the applier agree; the mark is written, carried, cleared and
  read; a load of a marked save asks, and each answer does what §4.3 says; the function outside its handler is an
  error.
- **Driven runs** (port): the dungeon's own scenario after its move to events; the fixed floor's scenario (§3.5);
  the load without the mod (§4.4).
- Core validation, and the full levels for Kamidori and Himegari.

## 7. What each other game would need

Logged as backlog items, with nothing built:

- **Stage events.** For each game whose base mod applies a data file at a stage or map event: where its scripts run
  the loaders, against the points its events name.
- **A stage as data.** For each game: which cells its loaders leave to a new stage, and whether its map lies in the
  saved prefix (`saved = "as_built"` is there for it).
- **Marking a save** needs nothing per game: it is the engine's, and a mod of any game may call it.

## 8. Open questions for the user

Each was taken as the smaller change. None blocks the build.

1. **"Warns", with two answers.** The goal says the load "warns … in place of the game's error box" and that a
   scenario "shows the refusal". Built as a warning the player may go past (読み込む) or decline (読み込まない, the
   default), which keeps the stamp's rule that the port never blocks a load. A plain refusal would be the same
   dialog with one button.
2. **A declined load returns to the title** (§4.3). The alternative needs each game's load screen to cope with a
   load that returns, which is the game's script and not the engine's.
3. **A carried mark.** A save made without the mod from a marked save stays marked (§4.2), so a player who loaded
   anyway keeps being asked until the mod has written a save. Dropping the mark at such a save was the alternative.
4. **The dialog names the mod by the name in the save**, since the engine cannot read the manifest of a mod that is
   not there.
5. **The map is keyed by stage** (§3.2), not by labyrinth and floor. A mod that wanted one map under two stages
   would write it twice.
6. **The map's form** is rows keyed by column (§3.2). A compact form (a text picture of the floor) would be new
   syntax in `ome-records`, for every game.
7. **`saved = "as_built"`** (§3.3) is a statement in the registry that the tool does not check against the game.
8. **All or nothing** (§2.3): on an install where one of the seven sites does not bind, stage parts are refused
   whole, where today the field would still apply them. This replaces the lenient case decided on 2026-11-19 (the
   data patches plan, §12.6): there a stage part was still applied in the field where only the stage list's preview
   was not known.
9. **Data-only stages do not mark saves** (§4.5).
10. **The old events stay** beside the new ones. `kamidori.stage.loaded` and `kamidori.stage.previewed` could be
    retired at the base mod's next major version.

## 9. Review

A fresh agent read the design against the code on 2026-12-02 (the disassembly of one install, the engine, the tools
and the base mods; it built and ran nothing) and found no blocker. What it found, and what was done:

- **A load on a floor runs the map loaders too**, where the saved `field_map_continue_mode` is 2, so
  `kamidori.map.layered` is raised during a load. §1 and §2.2 said it was not. Fixed there, in the event's
  description and in the example; the driven stage-enemies runs show the event at FIELD@`0x527` after each load.
- **The check's sequence and the load ops' control facts** were not stated. §4.3 now names `TryLoadNumberedState`,
  the callback, the decline's path and the `waits` fact.
- **The mark had no carrier**: the runtime had no mod name and the state file's reader and writer dropped unknown
  keys of a block. §4.2, "What carries it".
- **The mark's life** was not stated. §4.2, "The mark's life".
- **A front end with no dialogs** would have waited for ever. §4.3 gives it its own answer and says where its text
  comes from.
- **Five globals need the retype**, not three (§3.6), and **two short names repeated a boot table's** (§3.1:
  `map_row`, `goal`).
- **References and pinned tests** §5 did not list; they are in §5 now.
- Smaller: the counts in §1 and §3.4, the snippet's size in §3.2 (the game's smallest map is 4 by 5), the Lua side of
  the all-or-nothing trade (§2.3), `kamidori.stage.list_opened` during a restore (§2.2), the other games' scenes
  that load (§4.3).

It confirmed the seven loader sites and that no other script runs the chains, that each point's instruction is
reached before anything reads the tables, that `ome-records` needs no change, that the tables reach every cell the
four stage loaders write, STINIT's and MPINIT's clears, the free ids of the example, and that §4 fits the engine's
layers. It did not check the translated install's scripts, which the patch points' second fingerprints and the engine
tests cover, nor a map smaller than 4 by 5, which the design no longer uses.

## 10. What the build adds and departs from

Gap 3, built on 2026-12-02 after the review:

- **Who writes the diagnostics line** (§4.3). The interpreter writes one warning for every asked load that did not
  happen and one for every asked load the player went through with, whatever asked; it names the mods by id and
  version. The shell-services native logs each mod with its name and reason when it opens the question, and that it
  answered itself where it has no dialogs device. The split is by channel: the warning channel is a console's and
  does not carry Japanese in the port's log (the backlog, "Host warnings reach the port's log in the console's code
  page"), and the reasons are the mods' own text.
- **The marks are dropped twice**: when a save instruction's `ome.save.writing` handlers start (§4.2), and once the
  save's record has taken them.
- **A name in the state file** is held to the reason's rule (one line, 1 to 200 characters); anything else names the
  mod by its id.
- **The dialog** is laid out as the port lays out AGE's message boxes, with a text column of 380 px and buttons as
  wide as their labels. It carries the information icon: the port draws that one and the error icon, and no warning
  icon. While it is open the window behind it is disabled as a message box disables it (the menu bar, the options
  panel, a close request and the screenshot key wait).
- **The driver's `dialogs` step takes `text=TEXT`** and fails unless an open dialog's title or text holds it. The
  scenario of §4.4 needed it to fail where the question does not name the mod; before, a scenario could only list the
  dialogs. The scenario also loads the declined save a second time, which shows that the first answer left it and
  its mark as they were.
- **`example.kamidori-random-dungeon` is 0.3.0**, and its reason is in English with the floors' Japanese name.
- **Every game's script index changed.** The index counts each script's instructions that may wait, so the new
  `waits` fact of the two load ops (§4.3) adds a line to every script that holds one: `SAVE.BIN` alone in Himegari,
  Kamidori, Verita and 戦女神ZERO, and some hundreds of scripts in each of the nine other games, whose scenes carry
  a load instruction. The thirteen committed indexes are rebuilt from the installs.

The dungeon on all three, the same day (the user: "update the randomized dungeon mod to take advantage of these new
features we added to ensure they fit our needs"). After the three gaps it used the events and the save's mark, and its
Lua still wrote each stage's rules, backdrops and texts by hand. `example.kamidori-random-dungeon` 0.4.0 moves those
into its `kamidori.tables` file (`header`, `goal` and `reward` under `stage.46` to `stage.50`), so one stage is filled
in by a file and by the mod's Lua at the same event:

- **It fits.** The file's part and the handler write different cells, the link takes them with no error and lists
  their order at each of the seven places (the file first: a mod's files come before its hooks), and the scenario's
  `verify()` finds both parts in the stage list, on the party screen, on the field, on a second layout and after
  the load of a save made on the floor.
- **A header may be partial.** `bgm_id` and `map_texture_asset_overrides` follow from the layout (the music is drawn
  for each, the textures are those of its terrains), so the file leaves them out and the handler writes them.
- **Where the two meet** is one cell: the rules name the object slot to take, and the objects are the layout's. The
  generator puts the goal in slot 2 of every layout and the file names slot 2.
- **The mod's own kind lost its `description`** (a floor's texts are the game's records now), and its `writes` list
  lost eleven names.
- **What it found**: the file says the same `goal` and `reward` records and the same rules five times, once for each
  stage (the backlog, "A `<game>.tables` file says a shared record once for each id").
