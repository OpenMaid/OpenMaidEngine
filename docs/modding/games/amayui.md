# Modding Amayui Castle Meister

天結いキャッスルマイスター-specific facts for the generic guides. The identity block (game id, engine ABI, modules,
tables, patch points) is generated on [the games page](README.md#amayui-castle-meister).

Script mods, text packages, data files and Lua mods work for this game, through its base mod, `amayui-base`: it
names the game's cells, declares its events, gives a helper, accepts the data kind `amayui.tables` and carries the
game's OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts five append catalogs, `APPEND01.AAI` to `APPEND05.AAI` (selectors
1 to 5), and its title screen shows `Version 1.07.0019` and the five appends' badges; its scripts are 565 base and 376
append records. Its folder also holds 104 loose scripts and eight loose pictures beside the catalogs, among them
`SC0000.BIN`. AGE opens a loose file named for a record before it reads the record from the archive, and so does the
port, so a loose script is the one that runs and the one a fragment's fingerprint names. A profile made on it in the
launcher needs nothing else, so the guides' commands take `--profile <profile>` alone. Without a profile, they take
the game's options:

| Install | Options |
|---|---|
| 天結いキャッスルマイスター | `--game amayui --game-root DIR` |

- **From source:** the conventional install is `games/amayui/` beside the repository, so `--game-root ../games/amayui`
  from `age-reimpl/`. The port is `.\run-godot.cmd -Game amayui`, with `-Mod PATH` for a mod. The driver is
  `py -3.11 -X utf8 tools/drive.py --game amayui port start --mod PATH`. Its points for the game include `title.start`
  (Game Start on the title screen), `title.quit` (Quit), `start.begin` (ゲーム開始 on GAMESTART's settings),
  `adv.next`, and `menu.save` and `menu.load`, the セーブ and ロード buttons of the column a page's right click opens
  (the driver's [天結いキャッスルマイスター points](../../../tools/drive/amayui.toml)).
- Game Start opens GAMESTART, the new game's settings (基本設定, 引継ぎ設定, 周回プレイ設定). ゲーム開始 starts the
  game at SC0000: its first step plays the prologue's narration, SN0000, in the novel mode (NOVEL, game mode 6), and
  its second the prologue's first ADV page.
- The title and GAMESTART draw the heroine's Live2D model.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels. コメント編集 on a saved slot keeps
  a comment to 324 pixels at 18 for a full-width character and 9 for a half-width one: at most 18 full-width
  characters, as its prompt says.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use amayui.globals` names the cells by [the global reference](../../global-reference-amayui.md); a cell it does not
  name is written by its address (`G[0x3f37]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue's first ADV page, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The prologue's first page (アヴァロ's `「凄いな、年代物の遺跡だ。修理の依頼を受けて正解だった」`), in `SC0000.BIN`. |
| Site | `0x1a81` |
| Fingerprint | `sha256:6a3907c8265f3f19d92434c0d355006f970b52b7da487196b6b5d36a4405130f` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 6`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:6a3907c8265f3f19d92434c0d355006f970b52b7da487196b6b5d36a4405130f"
use amayui.adv

before site 0x1a81 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.amayui-prologue-line](../../../oms/examples/mods/example.amayui-prologue-line/). A
headless run of a new game reaches its line as SC0000's first page, past SN0000's narration (2026-11-29). In the
exported `SC0000.BIN` the line waits at `SC0000@0x1ad1` and the game's own first page at `SC0000@0x1b11`; the
driver's [prologue line](../../../tools/drive/scenarios/amayui-prologue-line.steps) scenario plays it on both
targets, and both draw the line and the page after it at those positions (2026-11-29).

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, at a
cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = 0x0)`:

```text
アヴァロ "「凄いな、年代物の遺跡だ。修理の依頼を受けて正解だった」"
年老いた技師 "「お、戻って来たなハーフエルフのあんちゃん。迷子になっちまったかと思ったぜ」" (voice: 0x89)
キスニル "「ふふ、機会があればお願いしよう」" (voice: 0x85, form: 0x1)
"遺跡に散乱している判別の難しい金属の塊や機械仕掛けのような遺物を見ると、自然と口がにやけてしまう。"
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each character. The enum names the 70 speakers the scenes set. A name that is not an identifier, or that
  two ids share, carries its id, with the name in a comment: カトリト has three ids (`speaker_0xa` to `speaker_0xc`)
  and フィア two (`speaker_0x2` and `speaker_0x170`). まおーさま (`0x81`) is the first append's. A line without a
  speaker is narration.
- `form` picks the name form the name plate shows, 0 (the default) to 5: キスニル's form 1 is `異国風の女騎士`. Form 0
  shows the character's full name instead while the options say so (bit 0 of `G[0xa9e2]`). Any other value shows
  `？？？？`; the scenes' pages in form -1 stay core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting. The template mutes it as the game does: while skipping, for a voice setting the player turned off, and for
  a male speaker while the options mute male voices and the scene allows it. The hero, アヴァロ, has no voice.

The scene library is 珊海王の円環's, and the subs the two games share take that game's names. The scene header has
this game's own button bar at the right of the screen (the charm): nine slots for commands, which CHARMEDIT edits, and
a pin, with no hide button. Pages in the novel mode (game mode 6) draw on a text layout of their own; pages that carry
furigana, span more than one `show_text` call or belong to the novel mode's text batches stay core statements in a
decompiled scene, as do pages in form -1. The prelude lifts 25,260 of the scenes' 30,079 pages; 4,741 of the rest
carry furigana.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (343 files and about 38,100 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`; a name has a
`U+E010`), which it draws with its own font, `AGE Extend`, which the catalog ships: SN0000's second line starts
`世界にて`, `U+E001` and `U+E003`, `かつて、世界の命運を分ける『三神戦争』と`. They do not show in most editors, so
copy a `source` from the extracted catalog instead of typing it; `omp text check` warns of an entry that matches
nothing. A translation leaves them out or keeps them as it likes. The names on the name plates are strings the boot
tables store: an entry of `_global.toml` translates one wherever it is drawn (`source = "フィア"`, `text = "Fia"`).

A language package with SN0000's first three lines (its first page) and the name フィア passes `omp text check` with
no warning, and in the port, with its language chosen in the options panel, SN0000's first page is drawn in it
(2026-11-29). Nothing larger has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `amayui-base`
accepts the kind `amayui.tables`. It applies each file's boot tables at `amayui.data.layered`, after the base and the
five appends have written them and before INIT2's last work reads them. Three kinds of table are written when the
game needs them, and a file's part for one comes each time the game has written it: a stage's objects, enemies and
deployment points each time SETSTAGE has run its loaders (`amayui.stage.loaded`: a floor's entry, a load inside the
stage, the stage select and the party screen), a shop's settings and offers at each visit (`amayui.shop.loaded`),
and a training ground pupil's drills each time SETDRILL writes them (`amayui.drill.loaded`). This one renames an item
and has shop 1 offer it from the start; the comments give the game's own values:

```toml
# data/shop.toml; the manifest names it with [[data]] kind = "amayui.tables", file = "shop.toml"
[item.205]
name = "[MOD] 治癒の水・大"              # 治癒の水・大

[shop.1.offer.2]
item = 205                              # 0 below the 女神's degree 6
```

A fragment can read and write the same tables (`use amayui.globals`). The tables a file edits, by what they hold (the
generated page lists them with their fields):

| Kind | Tables |
|---|---|
| Scenes and extras | `scene`, `room_guide`, `cg_gallery_entry`, `replay`, `music`, `option_item`, `option_control`, `option_page`, `new_game_option` |
| Reference | `glossary_entry`, `character_profile`, `battle_info`, `objective` |
| People | `unit`, `speaker`, `voice_setting`, `degree`, `trainee`; `drill` through the scope `drill_trainee` (below) |
| Items and skills | `item`, `item_category`, `skill`, `skill_category`, `condition`, `element`, `race`, `affinity_level`, `outfit_link`, `formation_link`, `equipment_growth`, `recipe` |
| Battle | `battle_animation`, `routine` |
| The castle | `castle_cell`, `castle_region`, `facility`, `ornament`; `setting` and `offer` through the scope `shop` (below) |
| Stages and the field | `stage_catalog`, `labyrinth`, `terrain`, `object_type`, `hall_art`, `world_area`, `dig_table`, `card`, `mission`; `object`, `enemy` and `deploy_point` through the scope `stage` (below) |

```text
use amayui.globals

item[205].name = "[MOD] 治癒の水・大"
```

- **Tables and fields** are those of [the global reference](../../global-reference-amayui.md), "Tables", by the names
  in its `field` column. Every table's layout, and what each of its fields holds, is in
  [天結いキャッスルマイスター's data tables](../../amayui-data-tables.md). A field with a row takes its columns by the
  names the reference gives, and by number only where a column has no name. A stat row's thirteen columns have names:
  `item[205].stats.max_hp`, `unit[1].base_stats.physical_attack`, from `accuracy` to `max_fs` (the reference lists
  them); an element row's eight and a recovery row's three take numbers.
- **Ids.** Items are one id space, 1 to 3999. An item of category 0 is never given; one of category 1 (重要) is held
  once. Units are 1 to 999 (EBINIT's run 1 to 998). The training ground's pupils are characters 50 to 53, 55 and 56.
- **A stage's tables** are named through the stage: `stage.1.object.1.tile_x` is the column of stage 1's object slot 1
  (stages 1 to 999; `enemy` holds the enemy slots, of which FIELD places 1 to 29, and `deploy_point` the deployment
  points). The game holds the tables of the stage in play only. On a fresh entry to a floor FIELD places the enemies
  and objects from them; a floor resumed from a save keeps what the save holds.
- **A shop's tables** are named through the shop: `shop.1.offer.2.item` is shop 1's offer 2 (shops 1 and 2;
  `setting.0` is the shop's settings, a table of one record). SHINIT writes the offers by the 女神's degree and the
  story flags, and the shop lists the items of the offers above 0.
- **A pupil's drills** are named through the pupil: `drill_trainee.50.drill.1.skill` is the skill of drill 1 of
  character 50. SETDRILL writes them often, for the training ground and each time the game works a battle unit of
  the pupil out, and the part is written again each time.
- **Saved fields are refused:** `scene.played` and `.seen`, `objective.read` and `.state`, `item.obtained` and
  `.stock`, `skill.learned`, `recipe.made` and `.unlocked`, `equipment_growth.level_reached`, `facility.owned`,
  `.placed`, `.production_progress` and `.seen`, `castle_region.open`, `dig_table.pending_rolls`, `mission.progress`
  and `.state`. They lie below the saved prefix, so a load would bring the saved value back over the edit. Change them
  from Lua.
- **Tables a file does not edit:** the ones the game fills for one screen when it needs them: CDINIT's card lists
  (`card_list_entry`, walked by FIELD for a card object), CCINIT's class change rules (`class_change`, walked by
  CALCCC) and AMINIT's world area states (`world_area_setting`, walked by ALLMAP). The kind has no event at those
  loaders; a fragment or a Lua hook at the loader's script reaches them, and `amayui.class_change.rules_run` sits
  after CALCCC's walk.
- **The shape.** `amayui-base` ships the kind's shape, `shapes/tables.schema.json` ([data files](../data-files.md),
  "Shapes"), so the link, `omp check` and `omp build` refuse a table, field or column the reference does not name, a
  saved field, an id or a column out of range and a value of the wrong kind, with the file's line. `omp lua-stubs
  --game amayui` writes a copy and prints the `#:schema` line for an editor.
- **Saves.** Past those fields, no table is in a save: boot rebuilds every boot table at each start and each load, and
  SETSTAGE, SHOP and SETDRILL write theirs at each use, so a changed value is there on an old save too, where the game
  reads it from the table. What the game copies out of a table into saved state, so that a change does not reach it,
  is listed in [the data tables](../../amayui-data-tables.md) under each part's "What is saved": among it a
  character's starting level, stats, skills and title when it first joins, and, on a floor saved in progress, its
  live map, its objects' owners and its condition texts.
- A fragment's write to a table is not saved, and it lasts until the game builds the tables again, at its next start
  at the latest. A data file's edit is made again at each boot, each stage, shop and pupil written, while its mod is
  enabled.
- **Run headless:** [example.amayui-shop-edits](../../../oms/examples/mods/example.amayui-shop-edits/), both its parts,
  and a stage's, a shop's and a pupil's part, by `ModLuaLinkTests`, on the install's INIT2, SETSTAGE, SHOP and
  SETDRILL. No edit has been run in the port or on native AGE yet (data files are port-only).

## Patch points and events

The named points ([the patch point reference](../../patch-point-reference-amayui.md) gives each one's description and
fingerprint) sit after the loaders and handlers the appends' layers run as well, so a fragment or a Lua hook there
sees every layer's work:

| Point | Script | Where |
|---|---|---|
| `amayui.boot.data_layered` | `INIT2.BIN` | after the base tables and the appends' (op `0x143` runs `$1$AUTORUN` to `$5$AUTORUN`) |
| `amayui.boot.data_ready` | `INIT2.BIN` | INIT2's exit, after its own work on the tables |
| `amayui.stage.after_loader` | `SETSTAGE.BIN` | after the STINIT chain, for the stage in play: FIELD's floor entry, INIT2's load inside a stage, the stage select and the party screen |
| `amayui.stage.after_ready_handlers` | `FIELD.BIN` | after the STAGEREADY chain, at a fresh entry to a floor |
| `amayui.stage.after_round_handlers` | `FIELD.BIN` | after the STAGEROUND chain, as the player's phase of each turn after the first begins |
| `amayui.stage.after_close_handlers` | `FIELD.BIN` | after the STAGECLOSE chain, once the floor has ended with a result |
| `amayui.shop.after_loader` | `SHOP.BIN` | after the SHINIT chain, at a shop's visit |
| `amayui.drill.after_loader` | `SETDRILL.BIN` | SETDRILL's exit, after the DRINIT chain |
| `amayui.experience.after_calculation` | `ADDEXP.BIN` | before ADDEXP adds an award, after its bonus |
| `amayui.class_change.rules_run` | `CALCCC.BIN` | after CCINIT's rules for one character, before CALCCC applies what they add |

`amayui-base` declares nine game events ([the Lua guide](../lua.md), "Game events"):

| Event | Fields |
|---|---|
| `amayui.data.layered`, `amayui.data.ready` | none |
| `amayui.stage.loaded`, `amayui.stage.ready` | `stage` (`current_stage_id`) |
| `amayui.stage.round` | `stage`, `turn` (`current_turn`) |
| `amayui.stage.close` | `stage`, `result` (`stage_result`: 1 a clear, or 探索を終了 from the menu; 2 a defeat, or 試合を放棄 from the menu), `turn` |
| `amayui.shop.loaded` | `shop` (`shop_in_play`, 1 or 2) |
| `amayui.drill.loaded` | `character` (`character_in_play`, the pupil) |
| `amayui.experience.award` | `amount` (`experience_award_amount`, read and write: the experience the award adds, after its bonus), `slot` (`current_battle_slot`), `unit` (`current_unit_id`), `character` (`current_character_id`), `level` and `experience` (the character's, before the award), `mode` (`system_mode`: 5 after a fight, 4 for a skill used in the stage itself), `skill` (`slot_action_skill_ids[current_battle_slot]`, the skill the slot acted with: in a stage the skill used; after a fight 0 for its weapon, 1 for 防御) |

- A fresh boot has no stage, so it does not raise `amayui.stage.loaded`; a load of a save made inside a stage raises
  it between the two boot events, as INIT2 runs SETSTAGE (`maid.session.restoring` is true).
- `amayui.stage.ready` comes at a fresh entry to a floor only, not when a floor is resumed from a save or the castle.
  `amayui.stage.close` does not come when a floor is left for a scene, to come back to.
- `amayui.experience.award` comes once for each award, to a battle slot of side 1, and only for a character below its
  level cap and an amount above 0. `amount` is already worked out when it comes:
  - After a fight (`mode` 5) it is the other unit's `unit_exp_rewards` × a percentage of the level gap, the other
    slot's level (at most its unit's `unit_exp_level_limits`) less the slot's: from 250% (3 or more) to 20% (−3 or
    less) when the other went down, from 40% to 10% when neither did, rounded down and at least 1. The slot gets it
    whether it attacked or was attacked, and gets none when it went down.
  - In the stage itself (`mode` 4) it is either an area attack's sum, half each target's fight award rounded up (a
    `skill` of `skill_categories` 9 or 10), or the `skill_exp_rewards` of the skill used, 5 for fifteen support
    skills.
  - It has the half again of skill 50, 努力家, already in it.

  A handler that changes `amount` changes what is added. Each 100 of experience makes a level, up to the cap, where
  the rest is lost. The window that shows it counts the character's experience up a point at a time, so a number seen
  on screen mid-count is not the amount. The rule and its sources are in
  [the data tables](../../amayui-data-tables.md#experience-commitbtl-field-and-addexp), "Experience".
- `amayui.drill.loaded` comes often: CALCREVISE runs SETDRILL each time it works out a battle unit of a pupil. A
  handler there should be cheap.

Its helper changes the game through its own script, as the game's own gifts do, and puts back the cells it used:

- `give_item(item, count)` (item 1 to 3999; count 1 to 99, 1 by default) runs `ADDITEM`. It adds the count to the
  item's stock, kept within 0 and 99, or 1 for an item of category 1 (重要), and sells what goes past that at the
  item's second price into the money; an item of category 0 gives nothing. It marks the item known (in the save and
  in the shared profile) and its skills learned, sets cell 9000 + item of `scene_played_flags` for an item of category
  1, and on a floor counts the item for the stage's missions (CHECKMISSION). It returns the item's new stock.

Every event binds on the install, and `ModLuaLinkTests` raises the boot events, the stage, shop and drill events and the
helper headless, on the install's INIT2, SETSTAGE, SHOP, SETDRILL and ADDITEM. In the port, the
[amayui-base-events](../../../tools/drive/scenarios/port/amayui-base-events.steps) scenario checks the boot's events,
the item's new name and the helper's gift at the title, and
[amayui-base-events-play](../../../tools/drive/scenarios/port/amayui-base-events-play.steps) goes from the debug menu's
castle to a floor (2026-11-29): `amayui.stage.loaded` as the stage select shows the floor and again as FIELD builds it,
`amayui.stage.ready`, `amayui.drill.loaded` and, after the first ターン終了, `amayui.stage.round` with turn 2. Played from a
new game (2026-11-29), the first floor's clear raises `amayui.stage.close` with `stage=1 result=1 turn=19` (the second
floor's, `stage=2 result=1`), and each fight アヴァロ came through `amayui.experience.award`: 15 or 20 for these kills, 3
for a fight both lived; no committed scenario takes that route yet. `amayui.shop.loaded` has not been raised in a run:
it needs the castle's shop. A defeat that plays a scene (a story unit beaten) leaves FIELD without the close chains, and
COMMITBTL awards experience only in game mode 5, which the debug battle does not run. `amayui.stage.ready` comes on a
fresh entry to a floor only: FIELD runs the floor's entry scene first (ENTERMAP), so a save made in that scene loads
into a floor that raises no `amayui.stage.ready`.

## The debug menu

The title builds the developers' デバッグメニュー right after its Quit calls QUIT, which ends the game
(`TITLE@0x548`), so no retail run reaches it. `example.amayui-debug-menu` deletes that call, so Quit opens the menu.
It targets `native`: `omp export` gives a `TITLE.BIN` that opens the same menu on native AGE.

The menu is a column of ten buttons at x 640, the first at y 55 and each 70 below the one before (the driver's
`click 640 Y hold=600`; a shorter click can be lost). What the runs of 2026-11-29 saw:

| Entry | y | What it runs |
|---|---|---|
| 城砦マップ | 335 | DEBUGREIGN, then the castle (REIGN) with its facilities and the stage select (`amayui-base-events-play`) |
| 迷宮マップ１ | 405 | DEBUGFIELD, then stage 913 (天の棺橋) on FIELD after SC4220's talk, with four units at levels 10 to 28 |
| 戦闘 | 545 | DEBUGBTL, then one BTL exchange of two units at level 99, with their Live2D models (`amayui-debug-battle`) |
| キャンセル | 685 | back to the title |

通常ＡＤＶ, ＭＡＰ会話, ＡＤＶデバッグ１ and ２, 迷宮マップ２ and 戦闘エフェクト have not been tried. While the debug flags
are set the game marks nothing seen (`docs/amayui-data-tables.md`, `debug_battle_active` and `debug_reign_active`).

## Live2D

The game's engine build, AGE 4.60B, reads PNG records ([packages](../packages.md), "PNG records"). A Live2D model is
three kinds of record: the model (`.MOC`), its motions (`.MTN`) and its textures (`.PNG`, 437 of them with the
appends'), and a package overrides each by name in `assets/`.

- The title's model is `TITLE.MOC` with `TITLE.MTN` and the textures `TITLE00.PNG` to `TITLE02.PNG`, each 2048 by
  2048. A package with `assets/title00.png` to `assets/title02.png` changes what the title draws, in the port and,
  exported, on native AGE (checked 2026-12-13 with recoloured copies).
- A unit's model is named for its picture, `BM001A.MOC` with `BM001A.MTN` and `BM001A01.PNG`. SETL2DMOC loads only
  the game's own models, so a new model needs a script of yours that loads it.
- A new texture is a `NAME.PNG` in `[assets].names`, which a fragment loads with
  `op_0x345(asset "NAME.PNG", SLOT, NUMBER)` once the slot holds its model: in TITLE, `before site label_849`, after
  the title's model and textures are loaded (slot 0). Checked 2026-12-13 in the port and, exported, on native AGE.

## Catalogs, scenes and saves

- **Selectors.** The install ships five append catalogs (`APPEND01.AAI` to `APPEND05.AAI`, selectors 1 to 5), so a
  first mod's catalog normally gets selector 6.
- **Untested.** No 天結いキャッスルマイスター mod that adds a scene or a script has been tested, on either target. Start
  from one of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.amayui-prologue-line](../../../oms/examples/mods/example.amayui-prologue-line/) | a line inserted before the prologue's first page |
| [example.amayui-shop-edits](../../../oms/examples/mods/example.amayui-shop-edits/) | a data file with a boot part (an item's name) and a shop's part (an offer) |
| [example.amayui-event-log](../../../oms/examples/mods/example.amayui-event-log/) | a Lua mod that logs every event of `amayui-base` and gives an item through its helper |
