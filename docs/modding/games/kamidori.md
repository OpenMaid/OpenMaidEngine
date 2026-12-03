# Modding Kamidori

Kamidori-specific facts for the generic guides. The identity block (game id, engine ABI, modules, tables,
patch points) is generated on [the games page](README.md#kamidori-alchemy-meister).

## Install and options

The game is the install with its official updates applied. The English fan translation is a separate install, with
its overlay in `patch/`. Make a profile for each install you mod: on the translated one, the launcher offers `patch/`
as an overlay and switches on its BMP pictures (`allow_bmp_as_agf`), since they are BMP files under AGF names. With a
profile, the guides' commands take `--profile <profile>` alone. Without one, they take the game's options:

| Install | Options |
|---|---|
| untranslated | `--game kamidori --game-root DIR` |
| translated | `--game kamidori --game-root DIR --overlay-root patch` |

**From source:** the conventional installs are `games/kamidori/` and `games/kamidori-translated/` beside the
repository, so `--game-root ../games/kamidori` (or `../games/kamidori-translated`) from `age-reimpl/`. The port is
`.\run-godot.cmd -Kamidori`, or `.\run-godot.cmd -Kamidori -TranslationPatch` for the translated install, with
`-Mod PATH` for a mod. The driver, translated:

```text
py -3.11 -X utf8 tools/drive.py --game kamidori --game-root ../games/kamidori-translated port start --mod PATH --port-arg=--overlay-root --port-arg=<absolute path to games\kamidori-translated\patch> --port-arg=--allow-bmp-as-agf
```

The driver's points for the game include `title.start` (Game Start on the title screen) and `newgame.begin` (Begin
Game on the next screen); define others with `point NAME X Y`. The game's dialogs and options, as the driver sees
them:

- Native AGE on the untranslated install shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels:
  the close dialog is 終了, with `プログラムを終了する(&E)`, `タイトルに戻る(&T)`, `OK` and `ｷｬﾝｾﾙ`.
- The menu bar, the fullscreen strip and the 終了 dialog are the port's own, so both installs have them. The driver
  reads and answers 終了 by its Japanese texts on the port, whatever language it shows. On native AGE, the translated
  install's `agerc.dll` shows 終了 in English: Quit, with `Exit(&E)`, `'Return to title(&T)'`, `OK` and `Cancel`.
- 設定, ﾊﾞｰｼﾞｮﾝ情報 and 動作環境 are the port's own options panel, so both installs have them, although the untranslated
  install's `AGERC.DLL` is packed. While CONFIG runs (op `0x142`'s gate is 0) its ﾒｯｾｰｼﾞ, ｻｳﾝﾄﾞ and その他 sections are
  read-only, as native's 設定 cannot open then. The port's shell is Japanese unless `OME.INI`'s `ui:Language` or
  `--language en` picks English; native AGE on the translated install shows its `agerc.dll`'s English. The driver's
  `option` and `options` steps set and list them on both targets without labels, and the
  [kamidori-shell](../../../tools/drive/scenarios/kamidori-shell.steps) scenario checks 終了 and three options on the
  clean install.

## The translation is a different base

The translation replaces scripts such as `SC0000.bin` with translated ones, which have different bytes and
offsets. A fragment matches one of them only. Print fingerprints and decompile with the same options you play
with, and ship two fragments if the mod should work on both.

| `SC0000.BIN` | Fingerprint |
|---|---|
| translated | `sha256:54d6bc4d8cf85e32903808979d16ff851f10e62f06dcb8ab87bc8076a31c1e30` |
| untranslated | `sha256:e8db06e1287c557533e93380084358dbc28beb684b3344f3890852514ad97f58` |

Both installs hold loose `$n$*.BIN` append records in their root. AGE loads a root-loose `$n$` file in place of the
append catalog's record of that name, and so does the port, with or without `--overlay-root patch`. The untranslated
install has 17 of them, its official data updates (ITINIT, SKINIT, SCJUMP and others); fingerprint and decompile those
records from the root file. The translated install replaces 11 of the 17 and adds 75 more, so append content shows in
English there with or without the overlay ([the asset resolution notes](../../asset-resolution-re.md)). The translated
records' strings are partly damaged, so do not copy code from them.

## The translation as a language package

One command turns the translated install into a package that shows the untranslated install in English in the port
([language packages](../languages.md), "From a translation made in place"). The profile is one made on the
untranslated install, and `--from` names the translated one:

```text
OME-Tool omp text import-scripts --profile <profile> --from <the translated install> --from-overlay-root patch --from-allow-bmp-as-agf --output import-en --package --verify
```

- The package holds 48,586 entries in 217 catalog files and 232 images: 207 from `patch/`, and the 25 `$n$`
  append images from the translated root. All of them are BMPs under AGF names, written as PNG.
- The manifest's `glyph_delay_scale` comes out at 0.48.
- Play it with `OME-Tool start --profile <profile> --mod import-en -- --language en`, or add it on the profile's
  Mods page and choose English on its Settings page or in the options panel's OME section.
- Keep it on your own machine. It is the translators' work, for playing there only.
- Kamidori's text font is the player's choice in its config screen (`CONFIG2`: メイリオ, ＭＳ ゴシック or
  ＭＳ 明朝), kept in `SAVE.DAT`. The clean install starts with メイリオ, a proportional face (ＭＳ 明朝 where it is
  missing). The translated install's `INITCONFIG` and `CHECKCONFIG` settle on ＭＳ ゴシック instead. Those are face
  names, not text, so the importer reports them and carries none: to play in the translated install's face, choose
  ＭＳ ゴシック in the config screen.
- `SYSTEM4` selects aspect mode at boot, so the port lays English out on the cells native AGE gives the same characters
  ([language packages](../languages.md), "Fonts"). On the pages localization gate 12 compares, every name plate and
  every run of text starts within a pixel of native AGE on the translated install ([the localization import
  test](../../localization-import-test.md)). Stat boxes and item tables are not compared yet ([the
  backlog](../../backlog.md)).

## First mod values

The values for [your first mod](../first-mod.md), on the translated opening scene, with a profile made on the
translated install:

| Step | Value |
|---|---|
| Page | The prologue's first page. |
| Site | `0xd0a` |
| Fingerprint | the translated one above |

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:54d6bc4d8cf85e32903808979d16ff851f10e62f06dcb8ab87bc8076a31c1e30"
use kamidori.globals
use kamidori.adv

before site 0xd0a {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.kamidori-prologue-line](../../../oms/examples/mods/example.kamidori-prologue-line/).

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = form_name)`:

```text
"[MOD] A narration line."
水那 "「…………」" (voice: 0x1be, form: form_descriptor)
```

`form` picks what the nameplate shows:

- `form_name`, the default (leave it out);
- `form_alternate`;
- `form_descriptor`, a description shown before the character is introduced;
- `form_unknown`, `？？？？`.

Speakers come from `unit_speaker_names` (`enum speaker` in [`kamidori.adv`](../../../mods/kamidori-base/oms/adv.oms)).

## Data edits

A data file ([data files](../data-files.md)) changes the unit, item and skill tables, the quests, recipes,
conditions, stage list, dig tables, character profiles, objectives and glossary, and each stage's own tables: its
rules and texts, its objects and enemies, the party's tiles and the floor's map. So a file edits a stage of the game
or adds a whole one ("A stage a file adds", below), with no Lua and no script. `kamidori-base` accepts the kind
`kamidori.tables`. It applies each file's boot tables at `kamidori.data.layered`, after every layer has written them
and before INIT2's own work reads them; a stage's part at `kamidori.stage.layered`, each time the stage's loaders
have run: on the way into the floor, on the party screen, for the stage list's preview, for INFO's 獲得地点 view, in
the arena and at the load of a save made on the floor; and a stage's map at `kamidori.map.layered`, each time the
map's loaders have run: on the party screen, on the way in, and when the field is entered again after such a load.
This one changes the enemy unit 761 (緑プテテット), which appears in the first stage; the comments give the game's
own values:

```toml
# data/slimes.toml; the manifest names it with [[data]] kind = "kamidori.tables", file = "slimes.toml"
[unit.761]
stats.max_hp = 150         # 12
experience_reward = 999    # 10
drop_chance.drop_1 = 100   # 30
```

- **Tables and fields** are those of [the global reference](../../global-reference-kamidori.md), "Tables", by the names
  in its `field` column. Each table has room for the records below, by id, and the game writes some of them:

  | Table | What it holds | Records | The game writes |
  |---|---|---|---|
  | `unit` | units: characters and enemies | 0 to 999 | 445 |
  | `item` | items | 0 to 1999 | 1,318 |
  | `skill` | skills | 0 to 999 | 452 |
  | `quest` | the quest board (QUINIT) | 0 to 1999 | 187, 20 of them `仮` placeholders |
  | `recipe` | alchemy recipes (ALINIT) | 0 to 1999 | 492 |
  | `condition` | conditions such as poison, five levels each (ILINIT) | 0 to 29 | 28 |
  | `stage_catalog` | the stage list: names, gates, rewards (STINIT2) | 0 to 999 | 209 |
  | `dig_table` | what a dig point yields (DIINIT) | 0 to 199 | 93 |
  | `world_area` | the world map's areas: labyrinths, towns and facilities (AMINIT2) | 0 to 99 | 33 |
  | `character_profile` | the character profiles (CIINIT) | 0 to 199 | 43 |
  | `objective` | the chapter objectives (FAINIT) | 0 to 1999 | 126 |
  | `glossary_entry` | the glossary (VIINIT) | 0 to 999 | 163 |
  | `element` | the elements' names (INIT2) | 0 to 7 | 8 |
  | `terrain` | the ground of a floor's tiles (LAINIT) | 0 to 39 | 31 |
  | `object_type` | the map objects a floor places (OBINIT) | 0 to 99 | 50 |
  | `card` | the cards a floor's card points deal (CDINIT2) | 0 to 99 | 85 |

  The stage list's table is `stage_catalog`, since `stage` names a stage's own tables, which a file reaches through
  the stage's id (`stage.51.enemy.3`; stage ids 1 to 999, of which STINIT writes 1 to 968 and the appends up to 977):

  | Under `stage.<id>` | What it holds | Records | Applied at |
  |---|---|---|---|
  | `header` | the stage's rules and settings: backdrops, BGM, turn limit, what wins and loses it, the description | `0` alone | `kamidori.stage.layered` |
  | `goal` | the objective panel's texts | 0 (before the stage is cleared) and 1 (after) | `kamidori.stage.layered` |
  | `reward` | the clear's reward rows: their texts and gates | 0 to 3 | `kamidori.stage.layered` |
  | `object` | the map objects | 0 to 49, of which the game reads 1 to 49 | `kamidori.stage.layered` |
  | `enemy` | the enemy slots | 0 to 29, of which the game reads 1 to 29 | `kamidori.stage.layered` |
  | `ally` | the party's tiles and forced units | 0 to 9, of which the game reads 1 to 9 | `kamidori.stage.layered` |
  | `map` | the floor's size in tiles | `0` alone | `kamidori.map.layered` |
  | `map_row` | the floor's map, one record for each row of its grid | 0 to 52 | `kamidori.map.layered` |

  A field with a row takes its columns by the names the reference gives (`stats.max_hp`, `level_names.level_1`), and by
  number only where a column has no name. The reference's `class_change` table, the block the title-change rules
  fill, is not one a file writes: `kamidori.tables` does not edit it, and the shape refuses it.
- **The field's tables are not saved.** `element`, `terrain`, `object_type` and `card` lie past the saved prefix, and no
  script copies their values into a save: an edit holds while the mod is on and is gone when it is removed. One field
  decides what a save keeps: a map object type whose `state_mode` is 1 has FIELD seed the saved
  `stage_object_persistent_state` of each such object from its `primary_param` on the floor's first visit (below). A map
  object's `battle_stat_deltas` has the columns of a skill's `combat_stat_deltas` up to `agility`; a card's
  `visual_asset_id` is a movie, the animation FIELD plays when the card is dealt.
- **Saved fields are refused:** `item.inventory_count`, `item.growth_exp`, `item.growth_level`,
  `item.costume_enhancement_grid` and `item.costume_gem_sockets`. They lie below the saved prefix, so a load would
  bring the saved value back over the edit. A stage's `map` and `map_row` lie below it too and are not refused: the
  map's loaders write the whole map each time they run, and the file's map is applied after each run ("A stage's
  map", below).
- **The shape.** `kamidori-base` ships the kind's shape, `shapes/tables.schema.json`, generated from the same record
  map as the tables above ([data files](../data-files.md), "Shapes"). So the link, `omp check` and `omp build`
  refuse a table, field or column the reference does not name, a saved field, an id or a column out of range and a
  value of the wrong kind, with the file's line, before the game starts. `omp lua-stubs --game kamidori` writes a
  copy, `kamidori.tables.schema.json`, and prints the `#:schema` line that points an editor at it. Text that code page
  932 cannot encode passes the shape; `kamidori-base` refuses it at the file's first delivery.
- **A floor's enemies** are the `stage_enemy` table, which a file names through the stage: `stage.51.enemy.3` is
  stage 51's enemy slot 3 (slots 0 to 29, of which FIELD reads 1 to 29). Its fields are the reference's: `unit_id`
  (0 for an empty slot), `min_level`,
  `max_level`, `auto_level_scale_divisor`, the spawn (`spawn_tile_x` and `spawn_tile_y`, or `spawn_object_slot`),
  `faction_id`, `difficulty_mask`, `first_visit_only`, `random_selection_weight`, and four rows whose columns have no
  names and are given by number: `movement_routine_set_ids` and `battle_routine_set_ids` (columns 0 to 2),
  `required_story_flags` (0 to 6) and `forbidden_story_flags` (0 to 4). None of them is saved.
- **Which slots the floor places.** At a floor's start FIELD goes through slots 1 to 29 (`FIELD@0xaa5`) and skips a
  slot whose gates fail: an empty `unit_id`, a `difficulty_mask` without the current difficulty, `first_visit_only` 2
  on a cleared floor, a required story flag not set or a forbidden one set (`FIELD@0x49a6`). A slot whose
  `random_selection_weight` is 0 is placed there and then. One whose weight is not 0 joins the pool of the spawner
  its `spawn_object_slot` names; spawners place from their pools at the floor's start (`FIELD@0xc8a`) and send
  reinforcements from them later (`FIELD@0xa040`). So an edit shows at the start only on a slot placed then: at
  ◆開けた涼風西湖畔◆ (stage 51), when シセティカ湖 has just opened (before the first visit to 蒼月の南湖畔), only
  slot 1, ハルピュア, whose spawner places it. This file puts 緑プテテット there:

  ```toml
  # data/stages.toml
  [stage.51.enemy.1]
  unit_id = 761              # 331, ハルピュア; 761 is 緑プテテット
  ```

- **The stage part holds through the floor.** FIELD runs the floor's loaders at its start, before it places the
  units, and again each time it is entered again during the floor; INFO's third tab, アイテム情報, runs them again
  too when its 獲得地点 view is opened on the floor (below, "FIELD runs the layers more than once a floor"). The part
  is applied after each run, so the edit changes what the floor places, and the reinforcements a spawner sends later
  follow it. A save made on the floor keeps the units placed (`battle_unit_unit_ids`): loaded without the mod, the
  table is the floor's own again, and a unit the edit placed is still on the field.
- **The stage list's preview shows the edit.** The stage list (SELSTAGE) runs the loaders of the stage under its
  cursor for its preview, which lists the enemies whose gates pass, and `stage.previewed` is raised after them, so
  the preview shows a file's edit. That stage is not being played: nothing is placed, and the list runs them again
  each time the cursor moves onto another stage. On an install whose SELSTAGE the point does not name, neither
  `stage.previewed` nor `stage.layered` is raised, and a file with a stage part is refused whole ("Each of the two is
  raised at all its runs or not at all", below).
- **INFO's 獲得地点 view reads a file's objects.** To find the floors whose dig points yield an item, it runs every
  stage's loaders in turn and reads the stage's objects; `stage.layered` is raised after each stage's, so the search
  finds a 採取 or 発掘 point a file adds or moves. It reads no enemy. On a floor it then runs the floor's own loaders
  again; off a floor (INFO opened from the town or the workshop) it leaves `current_stage_id` at 1000.
- **A floor's map objects** are the `stage_object` table, named through the stage as its enemies are:
  `stage.51.object.4` is stage 51's object slot 4 (slots 0 to 49, of which SETOBJ and SELSTAGE read 1 to 49). Its
  fields are the reference's: `type_id` (an OBINIT object type, 0 for an empty slot), `tile_x` and `tile_y`,
  `primary_param`, `secondary_param`, `base_value`, `reinforcement_interval_turns`, `reinforcement_spawn_limit`,
  `difficulty_mask`, and three rows given by number: `required_story_flags` (columns 0 to 6),
  `forbidden_story_flags` (0 to 4) and `use_story_flags_by_faction` (0 to 4). A 採取 point (type 32) or 発掘 point
  (type 33) gathers from dig table (type - 32) × 100 + `primary_param`, rolling `secondary_param` materials a use
  (FIELD@`0x897e`, `0x899f`). The part is applied with the stage's enemies, each time its loaders run, and none of the
  table is saved; what a save keeps of an object is apart from it, its uses (`stage_object_use_counts`) and its state
  (`stage_object_persistent_state`, which FIELD@`0x83e` seeds from `primary_param` on a floor's first visit).
- **A stage's objective texts** are the `stage_reward` table, named through the stage as its enemies are:
  `stage.51.reward.2.condition_text` names the condition of stage 51's objective reward 2, in the order of
  `stage_catalog`'s `objective_money_rewards` and the other reward rows (records 0 to 3). STINIT writes records 1 to
  3 for each stage and leaves record 0 empty: AIM@`0x5b4` and STAGECLEAR@`0x8be` draw a fixed 占有率１００％ in its
  place, so a text for record 0 shows nowhere. `required_story_flags` (columns 0 and 1) are story flags a row needs
  set before it counts as achieved (`FIELD@0xc9b3`). The part is applied with the stage's enemies, each time its
  loaders run, and none of it is saved.
- **A stage's header** is the one-record table `stage_header`: `stage.51.header.0`. Its fields are the reference's:
  the backdrops (`background_texture_asset_ids`, columns 0 and 1), `map_tint_color`, `bgm_id`, the turn limit
  (`turn_limit` and `turn_limit_outcome`, columns 0 and 1), `keep_conditions_on_revisit`, what wins the stage
  (`victory_capture_object_slots`, columns 0 to 2: object slots to take; `victory_defeat_unit`; `victory_story_flag`)
  and what loses it (`defeat_base_loss_mode`, `defeat_story_flag`), `faction_alliance` (columns 0 to 4),
  `first_visit_party_restriction`, the ground textures (`map_texture_asset_overrides`, columns 0 to 19; a value below
  zero is the game's own texture for the slot) and `description_lines` (columns 0 to 3, the stage list's text).
- **The objective panel's texts** are `stage_goal`: `stage.51.goal.0.texts` before the stage is cleared and
  `stage.51.goal.1.texts` after, each with columns 0 to 2 for the ways to win and 3 to 5 for the ways to lose.
- **The party's tiles** are `stage_ally`: `stage.51.ally.1` is the first slot the party screen offers (slots 1 to 9; a
  slot with no tile is not offered). `start_tile_x` and `start_tile_y` are the tile, `forced_unit_id` and
  `forced_first_visit_only` put a character there, and `slot_required_story_flags` and
  `slot_forbidden_story_flags` (columns 0 to 4) gate the slot.
- **A stage's map** is two tables. `stage.51.map.0` gives `width` and `height` in tiles, and `stage.51.map_row.<y>`
  is row `y` of the game's own grid, whose `cells` names the columns it sets. The grid is doubled: tile (x, y), each
  from 1, is cell `[2y][2x]`, and the cell between two tiles is the edge they share, which holds 0 for a wall, 1 for
  a door, or the tiles' terrain (a `terrain` id) to leave them open to each other. So a floor of 6 by 5 tiles has
  its tiles on the even rows 2 to 10 and the even columns 2 to 12, as the game's own maps do (they fill rows 1 to
  twice the height and columns 1 to twice the width); row 0 and column 0 stay 0. The map's loaders zero the whole
  grid before they write a floor, and write nothing for a floor they do not know, so a file that adds a stage names
  only the cells that are not walls:

  ```toml
  [stage.40.map.0]
  width = 6
  height = 5

  [stage.40.map_row.2]                     # the first row of tiles: three of terrain 2, a door, three of terrain 13
  cells = { 2 = 2, 3 = 2, 4 = 2, 5 = 2, 6 = 2, 7 = 1, 8 = 13, 9 = 13, 10 = 13, 11 = 13, 12 = 13 }
  ```

  The map is named by the stage, as the rest is, although the game's loaders find a map by its labyrinth and floor
  number. A file that edits a cell of one of the game's maps names that cell alone, and the rest stays the loader's.
- **What a save keeps of them.** None of `header`, `goal`, `ally`, `object`, `enemy` and `reward` is saved: the
  game runs the stage's loaders again at a load, and the part is applied after them. A save does hold the map and
  its size, as the last run of the map's loaders and the file left them, and two copies FIELD makes on the way in:
  the live map the party plays on (the map copied whole at a floor's start, `FIELD@0x69e`; digging changes it
  after) and each placed character's tile. So an edit of `ally` reaches the next time the party sets out, and an
  edit of the map changes a floor in play only where the game restores a cell from the map (RESETLAND).
- **A cleared stage's conditions.** When a cleared stage is entered again and its `keep_conditions_on_revisit` is 0,
  FIELD and INFO replace `header`'s seven condition cells (`victory_capture_object_slots` to `defeat_story_flag`)
  with the game's own revisit rule (`FIELD@0x556`, `INFO3@0xd43`), after the part is applied. A stage that keeps its
  own conditions sets it to 1.
- **A character keeps a copy of its definition.** When a unit joins, UNITECH copies part of its definition into the
  character's saved state ([Kamidori's data tables](../../kamidori-data-tables.md), "Runtime character state"), which
  the game uses from then on. An edit to these fields reaches a character who joins after it, not one who has joined,
  and what was copied while the mod was on stays in the save when the mod is removed. UNITECH takes the character
  through `unit.canonical_character_id`, refuses one of 100 or more (`UNITECH@0x6d`), and makes the first join's copies
  when the character's `character_levels` is 0 (`UNITECH@0x13a`). `example.kamidori-unit-stats` raises ウィル's maximum HP:
  the [kamidori-unit-stats](../../../tools/drive/scenarios/port/kamidori-unit-stats.steps) scenario loads a save made
  after he joined with it (below, "Examples"), where his definition holds the edit and his saved stats the save's own.

  | Field | Saved value | When |
  |---|---|---|
  | `unit.default_costume_item_id` | `character_costume_item_id`, and the costume itself | each join of a character with no costume yet or at level 0 (`UNITECH@0xf7`); the costume, through ADDITEM, when the inventory has none (`UNITECH@0x129`) |
  | `unit.initial_party_capacity` | `party_cost_capacity` | character 1's first join (`UNITECH@0x156`) |
  | `unit.party_cost` | `character_party_cost` | the first join (`UNITECH@0x169`) |
  | `unit.initial_affinity_tenths` | `character_affinity`, times 10 | the first join (`UNITECH@0x17c`) |
  | `unit.starting_level` | `character_levels` | the first join (`UNITECH@0x191`) |
  | `unit.initial_weapon_level` | `character_weapon_level` | the first join (`UNITECH@0x1b0`) |
  | `unit.stats` | `character_stats`, all 14 columns | the first join (`UNITECH@0x1e1`) |
  | `unit.initial_stat_caps` | `character_stat_caps` | the first join (`UNITECH@0x208`) |
  | `unit.element_resistance` | `character_resistances` | the first join (`UNITECH@0x22f`) |
  | `unit.skill` | `character_skill_list`, with `character_learned_skill_flags` set for each, and the first four in the roster slot's `roster_equipped_skill_ids` | the first join (`UNITECH@0x256`, `0x2a7`); the roster's copy at the character's first place in the roster (`UNITECH@0x4fe`) |
  | `unit.initial_class_title` | `character_class_titles` | the first join (`UNITECH@0x3ac`) |
  | `unit.initial_equipment` | the roster slot's `roster_equipment_item_ids` | the character's first place in the roster (`character_join_flags` bit 0 clear, `UNITECH@0x417`; the copy at `0x4ac`), and a new game's first party (`GAMESTART@0xb0d`) |
  | `unit.stat_growth` | `character_stats` and `character_stat_growth_fractions` | the first join, for each level it adds past the starting level (`UNITECH@0x325`), and each level up (`ADDEXP@0x2a5`). The rate is read each time, so an edit changes later levels' growth, and the growth already added stays |

- **The battle units are copies too.** When FIELD places a unit, SETEN (an enemy) or SETCH (a character) writes its
  battle slot (the `battle_unit_*` arrays) from the tables: an enemy's level from its slot's `min_level`,
  `max_level` and `auto_level_scale_divisor` and the unit's `starting_level`, `level_cap` and
  `auto_level_scale_divisor`, and its `stats`, `element_resistance`, `skill`, `initial_equipment`, `party_cost`,
  `graphic` and `initial_class_title`, with the slot's `movement_routine_set_ids` and `battle_routine_set_ids`; a
  character's from its saved state above, with `unit.graphic` and its costume's `item.costume_graphic_asset_ids`.
  CALCREVISE works out the effective values from the equipment and skills (`item.stat_modifiers`, `min_range`,
  `max_range`, `critical_rate_bonus`, `affinity_level_deltas`, `costume_battle_variant` and `granted_skill_id`, the
  skills' ranges, `unit.cutin_element`), and EQUIP the condition floors (`item.equipped_condition_levels`, into
  `unit_condition_baseline_levels`). The battle units are saved, so a save made on a floor keeps them as they were
  placed and worked out, with the mod or without it.
- **A new partner.** A mod can add a character at a unit id the game leaves empty below 100: 35, 37, 38, 53 to 59,
  63 and 65 to 69 (UNITECH refuses 100 and above). Its record 0 writes the unit's rows each boot (the names, `graphic`
  and `voice` with its own pictures and voices by `asset "NAME"`, race, sex, resistances, weapon and equipment,
  skills, party cost, levels, stats, growth and caps), since the tables are not saved. A join is the game's own:
  `joining_unit_ids[0]` the id, `joining_unit_modes[0]` 0, `joining_unit_levels[0]` 0, `joining_unit_count` 1, then
  `run UNITECH`, which shows nothing, so a rule of `scjump_handler_chain` can run it. The first join copies the rows
  above into the character's saved state, and the roster keeps the id: a save made after the join needs the mod,
  whose boot writes the rows the game draws the character from. The same boot can give the character a voice
  setting past slot 32 (設定's キャラ個別設定 lists every named slot of 1000), a character profile at a free id with a
  biography script of the mod's own, and class-change rules in `class_change_rule_script_ids` at the mod's selector.
  A profile lists, and a voice setting shows the name, once `unit_story_speaker_seen_flags[id]` is set, which a scene
  does when it names a speaker; a mod that joins a character without a scene sets it and stores it with
  `store_shared_profile_int`. [Kamidori's data tables](../../kamidori-data-tables.md), "A partner a mod adds", lists
  what was seen in play.
- **Play keeps its results,** as it does without a mod: while the mod is on, an edit changes what an action gives or
  costs, and the result is saved. `item.price` is paid from `player_money` when an item is bought (SHOP), and its
  `sell` column is added to it when one is sold (SALE, `CHANGEARM@0x103`, `USEITEM@0x20d`) and for the part of a
  stock past 999 when an item is added (`ADDITEM@0x8d`); `unit.bestiary_knowledge_gain` is added to
  `bestiary_knowledge_percent` for each unit beaten (`COMMITBTL@0x50e`); `item.rank` is added to a saved tally in
  the shop's settlement (`G[0x63c89]`, unnamed, `CALCSETTLE@0x4ac`), and the settlement's sales, which CALCSETTLE
  works out from each item sold's `price.retail_base` (`CALCSETTLE@0x4de`), to a saved cell (`G[0x3698]`, unnamed,
  `SHOWSETTLE@0x2b`); `unit.experience_reward` sets the experience a battle awards (`COMMITBTL@0x3f9`, which
  ADDEXP adds through `shared_scratch_value`), and the levels and stats that follow are saved; and
  `item.growth_mastery_reward_items` names the item added to the inventory when an item's growth is mastered
  (`CHECKIMPROVE@0x139`, through ADDITEM).
- **The quest, recipe, condition, stage list, world area and dig tables** are read where the game uses them, with
  these copies into saved state:
  - `condition.duration_turns` gives a condition's turns when it is applied (`unit_condition_remaining_turns`,
    `ADDILLSUB@0x193` and `0x1b1`), so a save made on a floor keeps the turns it gave. `condition.stat_deltas` and
    `critical_rate_delta` are worked into the battle units' stats too, but CALCREVISE rebuilds those from scratch
    each time, so an edit holds from the next recompute.
  - `stage_catalog.labyrinth_id` and `floor_number` become `current_labyrinth_id` and `current_floor_no` when a
    floor is entered (`FIELD@0x7`, `ORGANIZE@0xa2e`), and the labyrinth becomes `current_world_area_id` when an
    expedition starts (`FIELD@0x265`).
  - `stage_catalog.name` becomes the location title (`GS[0x278]`, `FIELD@0x52e`), which a save copies into its
    slot's label (`SAVE@0xd53`): the save list shows the name the stage had when the save was made.
  - `world_area.name` becomes the location title too, when a town is entered (`TOWN@0xc`).
  - `world_area.travel_days` is added to `expedition_elapsed_days` on entering an area (`SELSTAGE@0xc00`,
    `TOWN@0x7b`, and `FIELD@0x271` on a fresh labyrinth entry), which a save keeps and the settlement consumes.

  Play keeps its results here as well:
  - A quest's appear, clear and failure flags, prerequisite and deadline set its state bits (CHECKCONTRACT), and its
    `failure_result_flag` a story flag. Its rewards are paid once, when it is settled (RECEIPT): reputation into
    `player_evaluation_points`, `reward_money` into `player_money`, and its items into the inventory.
  - A recipe's unlock fields decide when it is learned (`CHECKRECIPE@0x1da`). The learned flags are never cleared,
    and `alchemy_recipe_ever_learned_flags` is written to the shared profile too, which outlives every save, so a
    recipe an edit made learnable stays learned without the mod. Crafting takes the ingredients and their
    quantities and adds the output and mutation items (`ALCHEMY@0xaad`), with synthesis experience and the
    `evaluation_reward` (`ALCHEMY@0xba6`).
  - A condition's susceptibility group, immunity skill and `can_affect_bosses` decide whether it takes hold, and its
    `resource_deltas` change HP, SP and FS each turn (`FIELD@0x9775`).
  - A stage's flags, prerequisite and labyrinth decide when it is open (`stage_availability_flags`,
    `CHECKSTAGE@0x1d`, whose bit 0, once set, is never cleared), and its objective rewards are paid at the clear
    (`STAGECLEAR@0xcf9`).
  - A dig table decides what a dig point yields, added to the inventory after the floor (`REWARD@0x944`).

  The character profiles, objectives and glossary are only shown: nothing of them is copied.
- **Every other field** is read where the game uses it, so an edit reaches a save made before it. These lists come
  from a scan of the installed scripts that follows each field's value through a script's locals and block copies
  into a cell the save keeps, and into a global it leaves for a script it calls or takes back from one, and from
  reading each cell it found. The scan does not follow a value left in a global for a script that runs later without
  being called there (another screen), so a copy made that way can be missing.
- **Old names.** No table or field has been renamed yet. When one is, the old name keeps working until
  `kamidori-base`'s next major version, and `diagnostics/lua.log` names each old name a file uses.

A boot script does the same with OMS ([the kamidori-gate6 example's
OMSAUTO.oms](../../../oms/examples/kamidori-gate6/OMSAUTO.oms)), and writes the same three cells:

```text
with unit[761] {
    .stats.max_hp = 150
    .experience_reward = 999
    .drop_chance.drop_1 = 100
}
```

The unit tables sit above the saved range, so boot rebuilds them with the edit on every start, and the edit holds after
loading a save. Saves made before the edit pick it up too. [Kamidori's data tables](../../kamidori-data-tables.md)
explains how the init scripts fill each table.

## Patch points

`kamidori.experience.after_calculation` (`ADDEXP.BIN`) is reached once per experience award, after the costume
bonus. `L[0x1]` holds the amount the character receives: the amount the caller passes, times 100 plus 25 for each
experience gem (`0x118`) in the character's costume sockets, over 100. The point lists both installs' ADDEXP, which
differ only in two strings:

| `ADDEXP.BIN` | Fingerprint |
|---|---|
| untranslated | `sha256:606b83e952a3ce45ee406a2383710734f1ea707288f5751b5614be50e3edd7b6` |
| translated | `sha256:23bb6ac1e1aa83ef248bbacba4cadd71801fa07188aed3938c4768034f52b40b` |

```text
oms 1
patch "ADDEXP.BIN" fingerprint "sha256:606b83e952a3ce45ee406a2383710734f1ea707288f5751b5614be50e3edd7b6"
use kamidori.globals

local int exp @ 0x1

before site kamidori.experience.after_calculation {
    exp = exp * 2
}
```

A fragment names one fingerprint, so this one patches the untranslated install; put the translated fingerprint in a
second fragment for the other. A Lua hook or event subscriber names no fingerprint and links on both.

In Lua ([the Lua guide](../lua.md), "Game names"), `kamidori-base` gives the game's tables by name.
`require("kamidori-base").table("unit_condition_levels")[unit].charm` reads a battle unit's charm level. The table
has 50 rows, which end where `unit_condition_remaining_turns` starts. The names are those of
[the global reference](../../global-reference-kamidori.md). Levels and experience belong to the character, not the unit:
`character_levels` and `character_experience` are indexed by `current_character_id`, the unit's canonical
character.

`kamidori-base` declares seven game events ([the Lua guide](../lua.md), "Game events"). The experience award is raised
at the experience point:

| Event | Field | Type | Access | Cell |
|---|---|---|---|---|
| `kamidori.experience.award` | `amount` | int | rw | `L[0x1]`, the experience the character receives |
| | `unit` | int | r | `current_unit_id` |
| | `character` | int | r | `current_character_id` |
| | `level` | int | r | `character_levels[current_character_id]` |

A subscriber needs no `vm`.
[example.kamidori-double-exp-event](../../../oms/examples/mods/example.kamidori-double-exp-event/) doubles every award
with `event.amount = event.amount * 2`, and leaves the same state as the patch above. An amount of 0 or less, or a
character at the level cap, gains no experience. Weapon experience is awarded after the point and does not read the
amount.

The other ten follow the boot, each floor and the stage list. Each but `kamidori.stage.list_opened` is raised where
INIT2, FIELD, ORGANIZE, INFO3, ARENA or SELSTAGE has walked the chains the appends register their handlers in
([Kamidori's data tables](../../kamidori-data-tables.md), "Hook chains"), so a handler runs after the base game's and
every append's. Each point lists both installs' scripts, which put it at the same site. Their fields are read-only:

| Event | Raised | Fields |
|---|---|---|
| `kamidori.data.layered` | `kamidori.boot.data_layered` (INIT2, after op `0x143`): every layer has written its tables, the appends' included, and the boot has not used them yet | none |
| `kamidori.data.ready` | `kamidori.boot.data_ready` (INIT2's exit): every data table is built, and INIT2's own work on them is done | none |
| `kamidori.stage.loaded` | `kamidori.stage.after_loader` (FIELD): every layer's MPINIT and STINIT have run; `kamidori.stage.after_info_reload` (INFO3): INFO's third tab, アイテム情報, has run every layer's STINIT again for its 獲得地点 view on the floor | `stage` (`current_stage_id`) |
| `kamidori.stage.previewed` | `kamidori.stage.after_list_preview` (SELSTAGE): the stage list has run every layer's STINIT for its preview of the stage under its cursor, which is not being played | `stage` |
| `kamidori.stage.layered` | every run of the stage's loaders (every layer's STINIT): `kamidori.stage.after_loader` (FIELD), `kamidori.stage.after_party_screen_loader` (ORGANIZE), `kamidori.stage.after_list_preview` (SELSTAGE), `kamidori.stage.after_info_search_loader` and `kamidori.stage.after_info_reload` (INFO3), `kamidori.stage.after_arena_loader` (ARENA) and `kamidori.stage.after_restore_loader` (INIT2, at the load of a save made on a floor). A data file's stage part is applied there | `stage` |
| `kamidori.map.layered` | every run of the map's loaders (every layer's MPINIT), which the stage's follow: `kamidori.stage.after_loader` (FIELD) and `kamidori.stage.after_party_screen_loader` (ORGANIZE) | `stage`, `labyrinth` (`current_labyrinth_id`), `floor` (`current_floor_no`) |
| `kamidori.stage.list_opened` | `kamidori.stage.list_opening` (SELSTAGE's entry): the stage list opens, before it reads which stages are open | none |
| `kamidori.stage.ready` | `kamidori.stage.after_ready_handlers`: once per floor, at its start, with the units placed | `stage` |
| `kamidori.stage.round` | `kamidori.stage.after_round_handlers`: each player turn after the first | `stage`, `turn` (`current_stage_turn`) |
| `kamidori.stage.close` | `kamidori.stage.after_close_handlers`: the floor ends | `stage`, `result` (`stage_result`: 1 won, 2 lost), `turn` |

- **Edit the boot's tables at `data.layered`.** An edit there lands where an append's edit lands. INIT2's own work
  after it writes no record table and reads the edited fields: at the load of a save made on a floor it rebuilds the
  field, and SETMAPTEX and READICON read `unit_canonical_character_id`, `unit_graphic_asset_ids` and
  `item_costume_graphic_asset_ids`. An edit at `data.ready` comes after that rebuild.
- **Data files are applied at `data.layered`,** among its handlers in load order. A handler at `data.ready` runs
  after every data file, whatever the load order; one that should take its place among them by load order
  subscribes to `data.layered`.
- **A load builds the data tables again** and raises `data.layered` and `data.ready` again while it restores
  (`maid.session.restoring` is true), so a handler that edits them makes its edit again.
- **FIELD runs the layers more than once a floor.** At a floor's start (`field_map_continue_mode` 0) it runs them,
  places the units and walks the ready chain. When FIELD is entered again during the floor (at the load of a save made
  on it, for one) it runs them again and raises `stage.loaded` again, but places nothing and raises no `stage.ready`.
  INFO's third tab, アイテム情報 (FIELD's menu, then INFO), runs every stage's loaders when its 獲得地点 view is
  opened for an item, to find the floors whose dig points yield it, then the floor's again, and `stage.loaded` is
  raised after that second run (`kamidori.stage.after_info_reload`, `INFO3@0xd20`). A handler that rewrites the
  layers' tables makes the same change each time.
- **The stage list raises `stage.previewed`, not `stage.loaded`.** For its preview it runs the loaders of the stage
  under its cursor (`SELSTAGE@0x13d0` to `0x1405`), when it opens, each time the pointer moves onto another stage's
  panel or a key moves the cursor, and when the party screen comes back to it without setting out; `stage.previewed`
  is raised after each run (`kamidori.stage.after_list_preview`, `SELSTAGE@0x1408`), and `stage` is the stage under
  the cursor. That stage is not being played, so a handler on `stage.loaded` does not run there. A handler that
  rewrites the stage's enemy slots and should change the preview too subscribes to `stage.layered`, as
  `kamidori-base` does for data files. Work that belongs once to a played floor goes to `stage.ready`.
- **`result`.** Withdrawing from a free floor (撤退, 探索を終了しますか？) closes it with 1, as winning does, and the
  floor's clear screen follows; forfeiting an arena match (試合を放棄しますか？) closes it with 2.
- **`stage.layered` and `map.layered` follow every run of the loaders.** A save keeps a floor's map and none of the
  stage's tables, so the game runs the loaders again wherever it needs them
  ([Kamidori's data tables](../../kamidori-data-tables.md), "Who runs the loaders"). FIELD and the party screen run
  the map's and then the stage's, and raise `map.layered` and `stage.layered` at one instruction, in that order. The
  stage list's preview, INFO's 獲得地点 view, the arena and INIT2 at the load of a save made on a floor run the
  stage's only and raise `stage.layered`: the map there is the one the party stands on, and a handler leaves it.
  After the load of a save made with the floor's own SAVE, FIELD is entered again and runs both once more
  (`field_map_continue_mode` was saved as 2), so both events follow INIT2's: the map's loaders have cleared the
  floor's template by then, and a handler writes its map again. A handler that writes what the loaders write (a floor's map; a stage's rules, texts, textures,
  objects and enemy slots; the party's tiles) subscribes to these two and needs no `vm`. It writes the same thing at
  every run and counts nothing: the stage may be one a preview or a search asked for, and the events are raised
  while a load restores too. At INFO's search `stage` is each stage in turn, and the floor's own again at the end.
- **Each of the two is raised at all its runs or not at all.** On an install where one of the scripts is a revision
  the base mod does not know, the event is not raised anywhere, the link report says so, a mod that subscribes
  does not link, and a data file with a stage part is refused whole with the reason. A stage that the field showed
  one way and the party screen another would be worse.
- **`stage.list_opened`** is raised at the entry of the stage list's script, each time the list opens from the
  town or the world map. The game enters that script again when a load restores a save made on a floor the list
  led to (`maid.session.restoring` is true and `party_on_field` is set): a handler that prepares a new visit skips
  that. The [random dungeon example](../../../oms/examples/mods/example.kamidori-random-dungeon/) uses all three.
- **A stage a file adds.** A data file holds a whole stage. `stage_catalog` takes its entry at a free stage id, with
  a free floor number of its labyrinth, and the stage list shows it once the game finds it open (its
  `required_story_flags`, for one). The game's loaders write nothing for the stage, so the file sets all of it under
  `stage.<id>`: `header`, `goal`, `reward`, `object`, `enemy`, `ally`, `map` and `map_row` ("Data edits", above). The
  [fixed floor example](../../../oms/examples/mods/example.kamidori-fixed-floor/) is one such file and nothing else.
- **What a new stage must set.** STINIT clears a stage's slots and most of its header before it writes a stage, and
  leaves seven things as the last stage wrote them: `header`'s `bgm_id`, `map_tint_color`,
  `keep_conditions_on_revisit`, `first_visit_party_restriction` and `description_lines`, `goal`'s `texts` and
  `reward`'s `condition_text`. A file sets each of them, the empty lines too (`""`), or the stage shows another
  stage's. It also needs its backdrops (`background_texture_asset_ids`; the game stops at its error box when it
  cannot read one), a way to win (`victory_capture_object_slots`, for one), a `difficulty_mask` on each object and
  enemy (7 for every difficulty), and at least one `ally` tile inside the map. A 拠点 (object type 1) is the party's
  when its `primary_param` is 1, and its `base_value` is what `defeat_base_loss_mode` 2 and 3 count.
- **A stage's texts have fixed room.** The stage list draws a stage's `name` in a panel 24 half-width characters
  wide (12 full-width ones) and cuts the rest, and it cuts a description line at its box's edge, after about 58. A
  translation of a stage's name has the same 24 ([language packages](../languages.md), "A mod with text of its
  own"; the random dungeon example's catalog keeps to both).
- **A stage from Lua.** A handler writes the same tables where a file cannot say what they hold: a layout drawn at
  random, for one, as the [random dungeon example](../../../oms/examples/mods/example.kamidori-random-dungeon/)
  does at `map.layered` and `stage.layered`.
- **A stage from a file and Lua together.** One mod may do both for one stage, and that example does: its file
  holds what every layout shares (`stage_catalog`, and `header`, `goal` and `reward` under `stage.<id>`), and its
  handlers write what a layout draws (the map, `object`, `enemy`, `ally`, and `header`'s `bgm_id` and
  `map_texture_asset_overrides`, which follow from the layout). At `stage.layered` a mod's files come before its
  hooks ([the data files guide](../data-files.md), "Delivery"), and the link report lists the order for each place the
  event is raised; keep the two to different cells and the order does not matter. Where they meet, fix the meeting
  point: the file's `victory_capture_object_slots` names an object slot, so the handler puts the 拠点 to take in
  that slot of every layout.
- **A save on a stage a mod adds.** The save keeps what the party did on a stage by its id
  ([Kamidori's data tables](../../kamidori-data-tables.md), "Per-stage persistence" and "Winning, losing and
  withdrawing"), and a save made on such a floor cannot go on without the mod: the game stops at its error box
  for the stage's missing background. A mod with Lua marks such a save as needing it, and the port then asks
  before it loads the save without the mod ([the Lua guide](../lua.md), "A save that needs your mod"): the random
  dungeon example marks a save when `party_on_field` is 1 and `current_stage_id` is one of its floors. A package
  with no Lua, such as the fixed floor example, cannot mark its saves.

`kamidori-base`'s helpers ([the Lua guide](../lua.md), "Game names"):

| Helper | Calls | What it does |
|---|---|---|
| `give_item(item, count)` | `ADDITEM.BIN` | adds `count` (-999 to 999, 1 when nil) of item `item` (1 to 1999) as the game does: the count stays at 0 or more, a count past 999 is paid out as money at the item's price, the item is marked obtained, the skills it grants are learned, and a key item (`item_category` 1 or 2) sets its story flag. It puts back `current_item_id`, `current_item_count_change`, and the `shared_loop_index` and `shared_scratch_value` ADDITEM uses, and returns `item_inventory_counts[item]`. |

## Catalogs, scenes and saves

- **Selectors.** The install ships three append catalogs (`APPEND01`–`03`), so a first mod's catalog normally gets
  selector 4.
- **Scene registry.** SCJUMP decision 0 already maps to SC0000. Writing a mod scene into
  `scjump_scene_script_resource_ids[0x0]` replaces the opening instead of preceding it. Pick the decision your
  scene belongs to.
- **A scene of your own.** Tested on the port and on native AGE (2026-12-02) with MEET, the join scene of
  [example.kamidori-crossover](../../../oms/examples/crossover/example.kamidori-crossover/): it plays, a save made in
  it loads back into it, and it does not play again. Kamidori's dispatch has both a registry and a chain, and a scene
  uses both ([Kamidori's data tables](../../kamidori-data-tables.md), "Scene dispatch"):
  - **Its decision.** Take a decision no script uses (the example takes `0x2500`) and write the scene into its row at
    boot: `scjump_scene_script_resource_ids[<decision>] = asset "SCENE"`. SYSTEM4 enters the scene when
    `scjump_decision_out` holds the decision, and marks `viewed_scene_flags[<decision>]` for a decision below 10000.
  - **A rule that asks for it.** Add a rule script to `scjump_handler_chain`, as the example's `AUTO` does. A rule
    asks for a scene as SCJUMP's own rules do: `G[0x2] = G[0x0]`, `G[0x0] = 0x1`, `scjump_chain_pending = 0x0`,
    `scjump_decision_out = <decision>` and `G[0x3208] = 0x0`. The town walks the chain with `scjump_context_id` 10 and
    `G[0x3677]` at 1; the stage list walks it with context 10 too, but `G[0x3677]` at 0.
  - **The skeleton.** Copy everything but the content from one of the append scenes (the example copies `$3$SC2800`)
    and change only `G[0x4f7]`, the scene's own id, to `asset "SCENE"`.
  - **The content.** Start it with `story_event_flags[<decision>] = 0x1`, as the game's scenes mark themselves, and
    make the rule test that flag. End it with the skeleton scene's return block, which goes back to the field, the
    arena, a labyrinth, the town or the world map. A speaker is a unit id (`const シルフィーヌ = 0x35`), and a
    picture is `asset "NAME"` in the ADV layer slot 2.
  - **Cells to write as `G[…]`.** The decompiler prints the ADV layer cells (`0xfd435` and up) and other cells up to
    about `0x148b08` as elements of `unit_skill_possessed_flags`, a registry error ([the backlog](../../backlog.md)).
    Write such a cell by its address.
- **Free cells.** The examples use the string cells `GS[0x9000]` and `GS[0x9001]` ([the kamidori-gate6
  example](../../../oms/examples/kamidori-gate6/)).

## Examples

| Path | What it shows |
|---|---|
| [example.kamidori-prologue-line](../../../oms/examples/mods/example.kamidori-prologue-line/) | a patch against the translated opening |
| [the kamidori-gate6 example](../../../oms/examples/kamidori-gate6/) | a boot-time data edit and a script called by packed id |
| [example.kamidori-double-exp-event](../../../oms/examples/mods/example.kamidori-double-exp-event/) | a Lua subscriber of `kamidori.experience.award`, without `vm` |
| [example.kamidori-stage-enemies](../../../oms/examples/mods/example.kamidori-stage-enemies/) | a data file that edits two floors' enemy slots, applied at `kamidori.stage.layered`; `example.kamidori-stage-enemies-mistake` is its twin with a mistake no shape can say (a unit name code page 932 cannot encode), which the link takes and the boot reports; the driver's [port scenarios](../../../tools/drive/scenarios/port/) `kamidori-stage-enemies*` drive both through the stage list's preview, INFO's 獲得地点 view, a floor save and its load with the mod and without |
| [example.kamidori-unit-stats](../../../oms/examples/mods/example.kamidori-unit-stats/) | a data file that raises ウィル's maximum HP, which reaches only a character who joins after it; the [kamidori-unit-stats](../../../tools/drive/scenarios/port/kamidori-unit-stats.steps) scenario loads a save with it |
| [example.kamidori-fixed-floor](../../../oms/examples/mods/example.kamidori-fixed-floor/) | a data file alone that adds a whole stage, 忘れられた試掘坑 in ユイドラ鉱脈: its stage list entry, header, texts, map of three rooms, party tiles, objects and enemies; the [kamidori-fixed-floor](../../../tools/drive/scenarios/port/kamidori-fixed-floor.steps) scenario shows it in the stage list, on the party screen, on the field and after the load of a save made on it |
| [example.kamidori-random-dungeon](../../../oms/examples/mods/example.kamidori-random-dungeon/) | a larger mod: five new floors in ユイドラ鉱脈 whose layout is drawn anew each time the party sets out. A data file holds the stage list's entries and what every layout of a stage shares (its rules, backdrops and texts), a data kind of the mod's own holds what each floor is drawn from, and Lua draws a layout, keeps it in `maid.state` so a save holds its floor, and writes it at `kamidori.map.layered` and `kamidori.stage.layered`, with no `vm`. It marks a save made on a floor as needing it. Its README explains each part; the [kamidori-random-dungeon](../../../tools/drive/scenarios/port/kamidori-random-dungeon.steps) scenario drives a floor through the list, the party screen, the field, a save, a clear, a second layout and the save's load. Its data file's texts are Japanese and a text catalog gives their English, for a language the mod declares by its tag alone; the scenario's second visit runs in English |

[example.kamidori-crossover](../../../oms/examples/crossover/example.kamidori-crossover/) adds two partners this way:
姫狩りダンジョンマイスター's シルフィーヌ and コレット as units 53 and 54, who join in a scene of their own the first
time the party enters town, with voice settings, profiles and class changes of their own. Their pictures and voices
are Himegari's, which no package may share, so its `recipe.toml` makes them from an installed Himegari; its README
says how.

The Kamidori scenarios start from saves in the clean install's story: one in ウィルの工房 (the workshop) when
シセティカ湖 has just opened, before the first visit to 蒼月の南湖畔, and two on 蒼月の南湖畔 (turns 1 and 5). Each
scenario's header names the save slots it loads. The repository does not ship them: make saves at those places, or
change the slots in the scenario.
