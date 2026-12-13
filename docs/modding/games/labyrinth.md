# Modding Amayui Labyrinth Meister

天結いラビリンスマイスター-specific facts for the generic guides. The identity block (game id, engine ABI, modules,
tables, patch points) is generated on [the games page](README.md#amayui-labyrinth-meister).

Script mods, text packages, data files and Lua mods work for this game, through its base mod, `labyrinth-base`: it
names the game's cells, declares its events, gives a helper, accepts the data kind `labyrinth.tables` and carries the
game's OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts two append catalogs, `APPEND01.AAI` and `APPEND02.AAI` (selectors
1 and 2), and its title screen shows `Version 1.03.0010` and the badges of both; its scripts are 458 base and 151
append records. Its folder also holds 92 loose scripts beside the catalogs, among them `INIT2.BIN`, `SC0000.BIN` and
`FIELD.BIN`. AGE opens a loose file named for a record before it reads the record from the archive, and so does the
port, so a loose script is the one that runs and the one a fragment's fingerprint names. A profile made on it in the
launcher needs nothing else, so the guides' commands take `--profile <profile>` alone. Without a profile, they take
the game's options:

| Install | Options |
|---|---|
| 天結いラビリンスマイスター | `--game labyrinth --game-root DIR` |

- **From source:** the conventional install is `games/labyrinth/` beside the repository, so
  `--game-root ../games/labyrinth` from `age-reimpl/`. The port is `.\run-godot.cmd -Game labyrinth`, with `-Mod PATH`
  for a mod. The driver is `py -3.11 -X utf8 tools/drive.py --game labyrinth port start --mod PATH`. Its points for
  the game include `title.start` (Game Start on the title screen), `title.load` (Load Data), `title.quit` (Quit),
  `start.begin` (GAMESTART's 探索開始, which starts the game), `menu.save` and `menu.load` (a page's right-click menu)
  and `adv.next` (the driver's [天結いラビリンスマイスター points](../../../tools/drive/labyrinth.toml)).
- Game Start opens GAMESTART, the new game's settings, with 探索開始 below them. 探索開始 plays the prologue, scene 0
  in SC0000, which sends the game to the novel mode (NOVEL, game mode 2) for its narration, SN0000. The narration's end
  plays scene 1, 序章, in SC0000 again: the first ADV page.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use labyrinth.globals` names the cells by [the global reference](../../global-reference-labyrinth.md); a cell it
  does not name is written by its address (`G[0x3b1a9b]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the first ADV page of a new game, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The first page of scene 1, 序章 (フィア's first line), in `SC0000.BIN`. |
| Site | `0xfb2` |
| Fingerprint | `sha256:a24fa66fbdf025c4ce2a2b930fc7c9c40867ac01fdc202622f1cbe129a982e14` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 2`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:a24fa66fbdf025c4ce2a2b930fc7c9c40867ac01fdc202622f1cbe129a982e14"
use labyrinth.adv

before site 0xfb2 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.labyrinth-prologue-line](../../../oms/examples/mods/example.labyrinth-prologue-line/).
A headless run of a new game reaches its line as scene 1's first page, past SN0000's narration (2026-12-01). In the
exported `SC0000.BIN` the line waits at `SC0000@0x1005` and the game's own first page at `SC0000@0x1204`; the driver's
[prologue line](../../../tools/drive/scenarios/labyrinth-prologue-line.steps) scenario plays it, and both the port and
native AGE, on the exported `SC0000.BIN` in a scratch copy, draw the line and the page after it at those positions
(2026-12-01).

SC0000 holds both the prologue and scene 1, so a run enters it twice: scene 0's pages come first and send the game to
the novel mode. SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of
lines, at a cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, face = none, voice = none, form = 0x0)`:

```text
フィア "「...」" (face: 0xa7, voice: 0x199)
アヴァロ "「...」" (face: 0xce)
クーナ "「...」" (face: 0x19b, voice: 0x19c, form: 0x1)
"..."
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each speaker. The enum names the 49 speakers the scenes set. A name that is not an identifier carries its
  id, with the name in a comment: アン・プロア is `speaker_0x59`. ミクリ is the first append's; the rest are the base
  game's. A line without a speaker is narration.
- `face` is the speaker's face, a picture id, which the page loads into the face's texture slot (`0xd`) and logs in
  the text history. Without one the page releases the face, as the game's pages without a face do.
- `form` picks the name form the name plate shows, 0 (the default) to 5. Form 0 shows the speaker's full name instead
  while the options say so (bit 0 of `G[0xe8a6]`). Any other value shows `？？？？`; the scenes' pages in form -1 stay
  core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting, with the channel's effect (none, an echo or a reverb), which AGE 4.85Q adds. The template mutes it as the
  game does: while skipping, for a voice setting the player turned off, and for a male speaker while the options mute
  male voices and the scene allows it.

The scene header and most of the scene library are 天冥のコンキスタ's with this game's cells, and the subs the two
games share take that game's names; the library also has 封緘のグラセスタ's lookups of standing pictures and event CGs.
The header is a panel of nine buttons beside the message window (hide, voice replay, skip, read skip, auto, history,
menu, quick load and quick save). Pages in the novel mode (game mode 2) draw on a text layout of their own; pages that
carry ruby, span more than one `show_text` call or belong to the novel mode's text batches stay core statements in a
decompiled scene, as do pages in form -1. The prelude lifts 26,235 pages, of the 26,652 the scripts start.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (175 files and about 34,600 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`), which it draws with
its own font, `AGE Extend`, which the catalog ships. They do not show in most editors, so copy a `source` from the
extracted catalog instead of typing it; `omp text check` warns of an entry that matches nothing. A translation leaves
them out or keeps them as it likes. The names on the name plates are strings the boot tables store: an entry of
`_global.toml` translates one wherever it is drawn.

A language package with SN0000's first two lines (its first page) and SC0000's first page of scene 1 passes
`omp text check` with no warning, and in the port, with its language chosen in the options panel, both pages are drawn
in it (2026-12-01; SC0000's past the first mod's line). Nothing larger has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script.
`labyrinth-base` accepts the kind `labyrinth.tables`. It applies each file's boot tables at `labyrinth.data.layered`,
after the base and the two appends (`$1$` and `$2$`) have written them and before INIT2's last work reads them. Three
kinds of table are written when the game needs them, and a file's part for one comes each time the game has written
it: a stage's objects, enemies and deployment points each time SETSTAGE has run its loaders
(`labyrinth.stage.loaded`: each entry to one of its floors, a load of a save made on it, the stage select and the
party screen), the town's settings and sites each time TOWN has run its loaders (`labyrinth.town.loaded`: every pass
of the town), and the general store's offers each time its buy screen, MART, has run its loaders
(`labyrinth.shop.loaded`). This one renames an item, moves the town's 雑貨屋 and has the store offer the item from the
start; the comments give the game's own values:

```toml
# data/shop.toml; the manifest names it with [[data]] kind = "labyrinth.tables", file = "shop.toml"
[item.201]
name = "[MOD] 水色の木の実"            # 水色の木の実

[town.2.site.4]
x = 400                                 # the 雑貨屋, at 456

[shop.1.offer.2]
item = 201                              # 205 after a clear
price = 100                             # 720 after a clear
```

A fragment can read and write the same tables (`use labyrinth.globals`). The tables a file edits, by what they hold
(the generated page lists them with their fields):

| Kind | Tables |
|---|---|
| Scenes and extras | `scene`, `room_guide`, `cg_gallery_entry`, `replay`, `music`, `bgm_position`, `option_item`, `option_control`, `option_page`, `new_game_option`, `tutorial` |
| Reference | `objective`, `glossary_entry`, `character_profile`, `battle_info` |
| People | `unit`, `speaker`, `voice_setting`, `style`, `bond` |
| Items, skills and the battle | `item`, `item_category`, `skill`, `skill_category`, `condition`, `element`, `race`, `affinity_level`, `battle_animation`, `routine` |
| The world, the town and the workshop | `world_area`, `ornament`, `recipe`, `equipment_growth`, `fortune`; `setting` and `site` through the scope `town`, `offer` through the scope `shop` (below) |
| Labyrinths and stages | `labyrinth`, `stage_catalog`, `terrain`, `object_type`, `hall_art`, `dig_table`, `card`, `mission`, `genma_point`, `genma_panel`; `object`, `enemy` and `deploy_point` through the scope `stage` (below) |

```text
use labyrinth.globals

item[201].name = "[MOD] 水色の木の実"
```

- **Tables and fields** are those of [the global reference](../../global-reference-labyrinth.md), "Tables", by the
  names in its `field` column. Every table's layout, and what each of its fields holds, is in
  [天結いラビリンスマイスター's data tables](../../labyrinth-data-tables.md).
- **A stage's tables** are named through the stage: `stage.11.enemy.3.unit_id` is stage 11's enemy slot 3,
  `stage.11.object.1.tile_x` the column of its object 1 (stages 1 to 999; STINIT writes 11 to 907: labyrinth L's floor
  f is stage 20 × (L − 2) + 10 + f, and the event battles are 901 to 907). FIELD places the enemies and objects from
  them on a fresh entry to a floor, so a part reaches a floor in progress only when it is entered afresh.
- **The town's tables** are named through its world area: `town.2.site.4.x` is the x of site 4 of the town in area 2,
  メフィ・リウェロン, the only town, and `town.2.setting.0.bgm` its music (a table of one record, record 0). TOWN lays
  out and draws the sites after the part.
- **The shop's offers** are named through the shop: `shop.1.offer.2.item` is the general store's offer 2 (shop 1, the
  only one; offers 1 to 89 are the base's, 90 to 107 the second append's). SHINIT writes a gated offer only once its
  gate holds (a clear count or a story flag); MART lists the offers whose item and price are set.
- **Saved fields are refused:** `scene.played` and `.seen`, `objective.state`, `item.stock`, `.obtained` and `.known`,
  `skill.known`, `equipment_growth.level_reached`, `fortune.uses_left`, `dig_table.pending_rolls`, `mission.state`
  and `.progress`, `genma_point.taken` and `genma_panel.state`. They lie below the saved prefix, so a load would bring
  the saved value back over the edit. Change them from Lua.
- **Tables a file does not edit:** the class changes (`class_change`), the sum CALCCC builds from CCINIT's level
  rules on each call; the world map's area states (`world_area_setting`), which ALLMAP and AMINIT write on each walk;
  and the card lists (`card_list_entry`), which CDINIT builds for each card drawn. Their rules are the chains' code,
  which a fragment changes. A floor's map is not a table either: SETFIELD walks the MPINIT chain for it at each entry
  to a floor, and a fragment there changes it. The other hook chains (SCJUMP, READY, TUMES, EVINIT and CSINIT,
  STAGESTART, STAGERAID and SETSTAGEFLAG, BTANINIT and SETL2DMOC) hold rules or a scene's pictures, not records, and
  CLOSE and START are empty in every layer.
- **The shape.** `labyrinth-base` ships the kind's shape, `shapes/tables.schema.json` ([data files](../data-files.md),
  "Shapes"), so the link, `omp check` and `omp build` refuse a table, field or column the reference does not name, a
  saved field, an id or a column out of range and a value of the wrong kind, with the file's line. `omp lua-stubs
  --game labyrinth` writes a copy and prints the `#:schema` line for an editor.
- **Saves.** Past those fields, no table is in a save: INIT2 rebuilds every boot table at each start and each load, and
  SETSTAGE, TOWN and MART write theirs at each use, so a changed value is there on an old save too, where the game
  reads it from the table. What the game copies out of a table into saved state, so that a change does not reach it,
  is listed in [the data tables](../../labyrinth-data-tables.md) under each part's "What is saved": among it a
  character's starting level, resistances, equipment and skills when it joins, and a floor's live map and objects,
  which FIELD copies on a fresh entry.
- A fragment's write to a table is not saved, and it lasts until the game builds the tables again, at its next start
  at the latest. A data file's edit is made again at each boot and each stage, town and shop written, while its mod is
  enabled.
- **Run headless:** [example.labyrinth-shop-edits](../../../oms/examples/mods/example.labyrinth-shop-edits/), all three
  of its parts, and a stage's part, by `ModLuaLinkTests`, on the install's INIT2, SETSTAGE, TOWN and MART. In the
  port, the boot part is checked at the title (below); no stage, town or shop part has been seen in play yet, and none
  on native AGE (data files are port-only).

## Patch points and events

The named points ([the patch point reference](../../patch-point-reference-labyrinth.md) gives each one's description
and fingerprint) sit after the loaders and handlers the appends' layers run as well, so a fragment or a Lua hook there
sees every layer's work:

| Point | Script | Where |
|---|---|---|
| `labyrinth.boot.data_layered` | `INIT2.BIN` | after the base tables and the appends' (`$1$AUTORUN` and `$2$AUTORUN`) |
| `labyrinth.boot.data_ready` | `INIT2.BIN` | INIT2's exit, after its own work on the tables |
| `labyrinth.stage.after_loader` | `SETSTAGE.BIN` | after the STINIT chain, for the stage in play |
| `labyrinth.stage.after_ready_handlers` | `FIELD.BIN` | after the STAGEREADY chain, at a fresh entry to a floor |
| `labyrinth.stage.after_round_handlers` | `FIELD.BIN` | after the STAGEROUND chain, at the player's phase of each turn after the first |
| `labyrinth.stage.after_close_handlers` | `FIELD.BIN` | after the STAGECLOSE chain, when a floor ends with a result |
| `labyrinth.town.after_loader` | `TOWN.BIN` | after the SIINIT chain, on every pass of the town |
| `labyrinth.shop.after_loader` | `MART.BIN` | after the SHINIT chain, as the general store's buy screen opens |
| `labyrinth.experience.after_calculation` | `ADDEXP.BIN` | before ADDEXP applies an award to a member, below the level cap |

`labyrinth-base` declares nine game events ([the Lua guide](../lua.md), "Game events"):

| Event | Fields |
|---|---|
| `labyrinth.data.layered`, `labyrinth.data.ready` | none |
| `labyrinth.stage.loaded`, `labyrinth.stage.ready` | `stage` (`current_stage_id`) |
| `labyrinth.stage.round` | `stage`, `turn` (`field_turn_number`) |
| `labyrinth.stage.close` | `stage`, `result` (`stage_result`: 1 a clear, 2 a defeat), `turn` |
| `labyrinth.town.loaded` | `area` (`world_area_in_play`, 2) |
| `labyrinth.shop.loaded` | `shop` (`shop_in_play`, 1) |
| `labyrinth.experience.award` | `amount` (`experience_award_amounts[member]`, read and write: the experience ADDEXP adds), `member` (0 the battle slot, 1 its union partner), `slot` (the member's battle slot), `unit` (`current_unit_id`), `character` (`current_character_id`), `level` and `experience` (the character's, before the award) and `mode` (`system_mode`: 5 a fight, 4 an action in the stage) |

- A fresh boot has no stage, so it does not raise `labyrinth.stage.loaded`; a load of a save made on a floor raises it
  between the two boot events, as INIT2 runs SETSTAGE (`maid.session.restoring` is true). The stage select and the
  party screen raise it too, for the stage they show.
- `labyrinth.stage.ready` comes once per fresh entry to a floor; a floor resumed from a save or from the town does not
  raise it. `labyrinth.stage.close` comes once per floor ended with a result; a floor left for a scene does not raise
  it.
- `labyrinth.town.loaded` comes on every pass of the town, each time the game comes back to it.
- `labyrinth.experience.award` comes once for each member of an award, to a character below its level cap: COMMITBTL's
  after a fight, FIELD's after an attack on several targets or a skill. Its bonuses are already in `amount`: the
  fortunes held, half again for skill 50 (努力家) and a fifth for skill 89 (エリート), kept to 999. A handler that
  changes `amount` changes what is added, which ADDEXP then keeps to what the level cap leaves: each 100 of experience
  raises the level, up to the cap, where the rest is lost.

Its helper changes the game through its own script and puts back the cells it used:

- `give_item(item, count)` (item 1 to 4999; count 1 to 99, 1 when left out) runs `ADDITEM`. For an item of a category
  (ADDITEM gives nothing of category 0, 基本, such as item 3001, 素手) it adds the count to the item's stock, from 0 to
  99 (1 for a key item, category 1, 重要), and sells what goes past that at the item's selling price into the money. It
  sets the item's obtained flag and, unless `G[0x13ac91]` or the debug world's cell is set, marks the item, its skill
  and that skill's bundled skills known in the save and in the shared profile; for a key item it sets cell 9000 + item
  of `scene_played_flags` to whether the player holds one. It returns the item's stock. It raises no event.

No helper gives experience: ADDEXP waits for its gauge's frames, so a script call from Lua cannot run it.

Every event binds on the install, and `ModLuaLinkTests` raises the boot events, the stage, town and shop loaded events
and the helper headless, on the install's INIT2, SETSTAGE, TOWN, MART and ADDITEM. In the port, the
[labyrinth-base-events](../../../tools/drive/scenarios/port/labyrinth-base-events.steps) scenario checks the boot's
events, the item's new name and the helper's gift at the title (2026-12-01). After the shared
[labyrinth-field-battle](../../../tools/drive/scenarios/labyrinth-field-battle.steps) run, from a new game through
event battle 901 won and a fight in 902, the
[labyrinth-base-events-play](../../../tools/drive/scenarios/port/labyrinth-base-events-play.steps) scenario checks the
events in play: `labyrinth.stage.loaded` and `labyrinth.stage.ready` for stages 901 and 902, `labyrinth.stage.round`
at each round's start from the second, `labyrinth.stage.close` with result 1 when stage 901 is won on turn 14, and
`labyrinth.experience.award` when the fight gives character 1 his 1 experience in COMMITBTL (2026-12-04). Stage 902
is won only with every room occupied, a whole stage of play before the town, so no run has raised
`labyrinth.town.loaded` or `labyrinth.shop.loaded` in the port yet.

## Live2D

The game's engine build, AGE 4.85Q, reads PNG records ([packages](../packages.md), "PNG records"). A Live2D model is
three kinds of record: the model (`.MOC3`), its motions (`.MOTION3.JSON`) and its textures (`.PNG`, 244 of them with
the appends'), and a package overrides each by name in `assets/`. SETL2DMOC loads only the game's own models, so a
new model needs a script of yours that loads it.

- **Untested.** No package that overrides or adds a PNG record has been run on this game, on either target; the same
  package form is checked on 天結いキャッスルマイスター.

## Catalogs, scenes and saves

- **Selectors.** The install's append catalogs have the selectors 1 and 2, so a first mod's catalog normally gets
  selector 3, the lowest free one, and its record 0 runs at boot after the second append's `AUTORUN`.
- **Untested.** No 天結いラビリンスマイスター mod that adds a scene or a script has been tested, on either target.
  Start from one of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.labyrinth-prologue-line](../../../oms/examples/mods/example.labyrinth-prologue-line/) | a line inserted before scene 1's first page |
| [example.labyrinth-shop-edits](../../../oms/examples/mods/example.labyrinth-shop-edits/) | a data file with a boot part (an item's name), a town's part (a site's place) and a shop's part (an offer) |
| [example.labyrinth-event-log](../../../oms/examples/mods/example.labyrinth-event-log/) | a Lua mod that logs every event of `labyrinth-base` and gives an item through its helper |
