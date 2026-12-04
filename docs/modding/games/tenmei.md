# Modding Tenmei no Conquista

天冥のコンキスタ-specific facts for the generic guides. The identity block (game id, engine ABI, modules, tables,
patch points) is generated on [the games page](README.md#tenmei-no-conquista).

Script mods, text packages, data files and Lua mods work for this game, through its base mod, `tenmei-base`: it
names the game's cells, declares its events, gives a helper, accepts the data kind `tenmei.tables` and carries the
game's OMS toolchain. The generated page says which level the game is at.

## Install and options

The install this guide was written against mounts four append catalogs, `APPEND01.AAI`, `APPEND02.AAI`,
`APPEND03.AAI` and `APPEND11.AAI` (selectors 1, 2, 3 and 11), and its title screen shows `Version 1.07.0016` and the
badges of the first three; its scripts are 336 base and 269 append records. Its folder also holds 94 loose scripts and
18 loose pictures beside the catalogs, among them `INIT2.BIN` and `SC2000.BIN`. AGE opens a loose file named for a
record before it reads the record from the archive, and so does the port, so a loose script is the one that runs and
the one a fragment's fingerprint names. A profile made on it in the launcher needs nothing else, so the guides'
commands take `--profile <profile>` alone. Without a profile, they take the game's options:

| Install | Options |
|---|---|
| 天冥のコンキスタ | `--game tenmei --game-root DIR` |

- **From source:** the conventional install is `games/tenmei/` beside the repository, so `--game-root ../games/tenmei`
  from `age-reimpl/`. The port is `.\run-godot.cmd -Game tenmei`, with `-Mod PATH` for a mod. The driver is
  `py -3.11 -X utf8 tools/drive.py --game tenmei port start --mod PATH`. Its points for the game include `title.start`
  (GAME START on the title screen), `title.quit` (QUIT), `start.previous` and `start.next` (the scenario card's arrows
  on GAMESTART), `start.begin` (the card's name plate, which starts its scenario) and `adv.next` (the driver's
  [天冥のコンキスタ points](../../../tools/drive/tenmei.toml)).
- GAME START opens GAMESTART: the new game's settings on the left, the scenario cards on the right. A new profile shows
  the newest card, the third (天上決戦編); two clicks on its left arrow reach メインシナリオ, and its name plate starts
  the game in the camp. The camp plays the prologue, scene 0 in SC0000, which sends the game to the novel mode (NOVEL,
  game mode 2) for its narration, SN0000. The narration's end plays scene 1, which sends the game to the field for the
  first stage, and the field's start plays SC2000, 序説開始: the first ADV page.
- Native AGE shows Japanese dialogs, so `dialogs` and `answer` use Japanese labels.
- The menu bar, the fullscreen strip, the 終了 dialog and 設定 are the port's own.
- `use tenmei.globals` names the cells by [the global reference](../../global-reference-tenmei.md); a cell it does not
  name is written by its address (`G[0x3f37]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the first ADV page of a new game, after SN0000's narration:

| Step | Value |
|---|---|
| Page | The first stage's opening page (クラウス's `「来るべき時が来たか……」`), in `SC2000.BIN`. |
| Site | `0xf34` |
| Fingerprint | `sha256:9ce3661c5b260b32e45dab94dfd825dc4aa35ac7d4e9402f0b7ce4cf658756ba` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 2`, the novel mode), before it
resets the text layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC2000.BIN" fingerprint "sha256:9ce3661c5b260b32e45dab94dfd825dc4aa35ac7d4e9402f0b7ce4cf658756ba"
use tenmei.adv

before site 0xf34 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.tenmei-prologue-line](../../../oms/examples/mods/example.tenmei-prologue-line/). A
headless run of a new game reaches its line as SC2000's first page, past SN0000's narration (2026-11-30). In the
exported `SC2000.BIN` the line waits at `SC2000@0xf84` and the game's own first page at `SC2000@0xfc4`; the driver's
[prologue line](../../../tools/drive/scenarios/tenmei-prologue-line.steps) scenario plays it in the port, which draws
the line and the page after it at those positions, and so does native AGE with the exported script in its scratch
copy (2026-11-30).

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, at a
cursor each page sets, which the prelude's template does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, voice = none, form = 0x0)`:

```text
クラウス "「来るべき時が来たか……」"
ヘルミィナ "「それで、これからどうするつもり？」" (voice: 0x163)
セルージュ "「っ、な、なんで居場所がバレてるの！？」" (voice: 0x204, form: 0x1)
"男の言葉を受け、対面に座っていた睡魔が口を開く。"
```

- A **speaker** is a name of the prelude's `speaker` enum, the index into the names CNINIT writes: a row of six name
  forms for each character. The enum names the 62 speakers the scenes set. A name that is not an identifier carries
  its id, with the name in a comment: レジ―ニア is `speaker_0x4`, and her `レジ―ニア？` is `speaker_0x239`;
  オルガ＝ニザ＝カイト, ベルガ・プロア and ニル・デュナミス are the others. リリィ is the first append's, ラムエル
  to カミラ and the speakers after them the second's, マルティーナ to デムト the third's and くぷ子 the fourth's
  (`$11$`). A line without a speaker is narration.
- `form` picks the name form the name plate shows, 0 (the default) to 5: セルージュ's form 1 is `小柄な睡魔`. Form 0
  shows the character's full name instead while the options say so (bit 0 of `G[0xcd31]`). Any other value shows
  `？？？？`; the scenes' pages in form -1 stay core statements.
- `voice` is the voice clip, played on the first of the game's voice channels at the volume of the speaker's voice
  setting. The template mutes it as the game does: while skipping, for a voice setting the player turned off, and for
  a male speaker while the options mute male voices and the scene allows it. The hero, クラウス, has a voice in few
  lines: 13 of those the prelude lifts, all in the third append's `$3$SC0020`.

The scene library is 封緘のグラセスタ's with this game's cells, and the subs the two games share take that game's
names; it has no lookups of standing pictures or event CGs. The scene header is the game's own: a panel of nine
buttons beside the message window (hide, voice replay, skip, read skip, auto, history, menu, quick load and quick
save). Pages in the novel mode (game mode 2) draw on a text layout of their own; pages that carry furigana, span more
than one `show_text` call or belong to the novel mode's text batches stay core statements in a decompiled scene, as do
pages in form -1. The prelude lifts 26,707 of the scenes' 29,078 pages; 2,326 of the rest carry furigana.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text (191 files and about 33,000 entries for this
install). The game's text uses private-use characters (`U+E000` most, and `U+E001` to `U+E003`), which it draws with
its own font, `AGE Extend`, which the catalog ships: SC2000's first page ends `来たか`, `U+E000` twice and `」`, drawn
as `……`. They do not show in most editors, so copy a `source` from the extracted catalog instead of typing it;
`omp text check` warns of an entry that matches nothing. A translation leaves them out or keeps them as it likes. The
names on the name plates are strings the boot tables store: an entry of `_global.toml` translates one wherever it is
drawn (`source = "クラウス"`, `text = "Klaus"`).

The menus' text (unit names, numbers, help lines, GAMESTART's card descriptions) is drawn as Direct2D text layouts,
which take entries as the message window does. Of the 84 places that lay text out, 79 lay out a copy the script made in
a variable of its own, so an entry scoped to the script that stored the string, or to the instruction its `note` names
(`GSINIT@0xa`), does not reach it there: write a global entry, or scope it to the script and instruction that lay it
out, which `--text-log` writes (GAMESTART's card descriptions are laid out at `GAMESTART@0x22ab`). A `\n` in such a
source is the script's own line break, a backslash and an `n`, which the catalog writes `\\n`; in a translation either
that or a line feed breaks the line.

A language package with SN0000's first two lines (its first page), SC2000's first page and the name クラウス passes
`omp text check` with no warning, and in the port, with its language chosen in the options panel, both pages are drawn
in it, the name plate too (2026-11-30). In another, with a font table, GAMESTART's descriptions of チュートリアル's two
choices and 難易度's 通常 are drawn in English in the table's font, wrapped at their line breaks, and follow a switch of
language in the options panel; an untranslated description is logged at `GAMESTART@0x22ab` (2026-11-30). Nothing larger
has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `tenmei-base`
accepts the kind `tenmei.tables`. It applies each file's boot tables at `tenmei.data.layered`, after the base and the
four appends (`$1$`, `$2$`, `$3$` and `$11$`) have written them and before INIT2's last work reads them. Two kinds of
table are written when the game needs them, and a file's part for one comes each time the game has written it: a
map's size, grids and unit setup each time SETMAPDATA has run its loaders (`tenmei.map.loaded`: a stage's start, each
time the field is taken again without a scene to play first, and a load of a save made in a scene played over the
field), and a class's look each time SETCP has run its
loaders (`tenmei.class_look.loaded`: each unit placed in a battle slot, and each screen that draws a class's
pictures). This one renames an item and has the first stage's first enemy come three levels higher; the comments give
the game's own values:

```toml
# data/map.toml; the manifest names it with [[data]] kind = "tenmei.tables", file = "map.toml"
[item.101]
name = "[MOD] 治癒の水・小"               # 治癒の水・小

[map.1.units.11]
level_bonus = 3                         # none: プテテット (unit 851)
```

A fragment can read and write the same tables (`use tenmei.globals`). The tables a file edits, by what they hold (the
generated page lists them with their fields):

| Kind | Tables |
|---|---|
| Scenes and extras | `scene`, `cg_gallery_entry`, `replay`, `music`, `bgm_position`, `room_guide`, `option_item`, `option_control`, `new_game_setting`, `tutorial` |
| Reference | `glossary_entry`, `profile`, `rules_entry` |
| People | `unit`, `speaker`, `voice_setting`, `class`, `class_change`, `awakening_goal`; `look` through the scope `look_class` (below) |
| Items, skills and the battle | `item`, `item_growth`, `skill`, `battle_animation`, `routine_step` |
| Stages and maps | `stage`, `stage_briefing`, `mission`, `land_kind`, `object_kind`; `setting`, `row` and `units` through the scope `map` (below) |

```text
use tenmei.globals

item[101].name = "[MOD] 治癒の水・小"
```

- **Tables and fields** are those of [the global reference](../../global-reference-tenmei.md), "Tables", by the names
  in its `field` column. Every table's layout, and what each of its fields holds, is in
  [天冥のコンキスタ's data tables](../../tenmei-data-tables.md).
- **A map's tables** are named through the map: `map.1.units.11.level_bonus` is the level bonus of map 1's unit setup
  slot 11, `map.1.setting.0.width` the map's width (a table of one record, record 0) and `map.1.row.2.land` the land
  kinds of its row 2 (maps 1 to 503). The part applies to each setup variant of the map (maps 26 and 32 have two);
  `tenmei.map.loaded`'s `variant` tells them apart in Lua. SETMAPDATA places the setup's slots after the part, and
  SETUN adds a slot's level bonus to the stage's enemy level.
- **A class's look** is named through the class: `look_class.11.look.0.scale` is class 11's scale (classes 11 to 973).
  CPINIT writes a unit's own look over its class's where a branch tests the unit, and the part comes after it, so it
  changes the look of every unit of the class. SETUN copies the look into the battle slot's cells.
- **Saved fields are refused:** `scene.played` and `.seen`, and `awakening_goal.state`. They lie below the saved
  prefix, so a load would bring the saved value back over the edit. Change them from Lua.
- **Tables a file does not edit:** BTANINIT's battle effects (`battle_effect_part`), which FIELD fills for each part
  of the animation in play and the kind has no event for, and the roster (`roster`), which ADDUNIT writes into the
  save. A fragment or a Lua hook at the loader's script reaches them. The other hook chains (SCJUMP, TUMES, the
  CHECKSS and SETSS chains, SKACT) hold rules, not records.
- **The shape.** `tenmei-base` ships the kind's shape, `shapes/tables.schema.json` ([data files](../data-files.md),
  "Shapes"), so the link, `omp check` and `omp build` refuse a table, field or column the reference does not name, a
  saved field, an id or a column out of range and a value of the wrong kind, with the file's line. `omp lua-stubs
  --game tenmei` writes a copy and prints the `#:schema` line for an editor.
- **Saves.** Past those fields, no table is in a save: boot rebuilds every boot table at each start and each load, and
  SETMAPDATA and SETCP write theirs at each use, so a changed value is there on an old save too, where the game reads
  it from the table. What the game copies out of a table into saved state, so that a change does not reach it, is
  listed in [the data tables](../../tenmei-data-tables.md) under each part's "What is saved": among it a unit's growth,
  base values and skills when ADDUNIT adds it to the roster, and a map's size and grids and the units placed from its
  setup, which FIELD copies into the saved field cells at a stage's start, so a map part reaches a stage in progress
  only when it starts again.
- A fragment's write to a table is not saved, and it lasts until the game builds the tables again, at its next start
  at the latest. A data file's edit is made again at each boot and each map and class look written, while its mod is
  enabled.
- **Run headless:** [example.tenmei-map-edits](../../../oms/examples/mods/example.tenmei-map-edits/), all three of its
  parts, and a map's and a class look's part, by `ModLuaLinkTests`, on the install's INIT2, SETMAPDATA and SETCP. In
  the port, the boot part is checked at the title, and the map part and the class look part in the first stage, where
  クラウス is drawn with ヘルミィナ's sheets through the stage (below); none on native AGE (data files are port-only).

## Patch points and events

The named points ([the patch point reference](../../patch-point-reference-tenmei.md) gives each one's description and
fingerprint) sit after the loaders and handlers the appends' layers run as well, so a fragment or a Lua hook there
sees every layer's work:

| Point | Script | Where |
|---|---|---|
| `tenmei.boot.data_layered` | `INIT2.BIN` | after the base tables and the appends' (`$1$AUTORUN`, `$2$AUTORUN`, `$3$AUTORUN` and `$11$AUTORUN`) |
| `tenmei.boot.data_ready` | `INIT2.BIN` | INIT2's exit, after its own work on the tables |
| `tenmei.map.after_loader` | `SETMAPDATA.BIN` | after the MPINIT and USINIT chains, before the setup's slots are placed |
| `tenmei.class_look.after_loader` | `SETCP.BIN` | SETCP's exit, after the CPINIT chain, for the class in work |
| `tenmei.stage.after_victory` | `FIELD.BIN` | after FIELD has marked a won stage cleared and counted the victory |
| `tenmei.experience.before_add` | `ADDEXP.BIN` | before ADDEXP adds an award, below the class's level cap |

`tenmei-base` declares six game events ([the Lua guide](../lua.md), "Game events"):

| Event | Fields |
|---|---|
| `tenmei.data.layered`, `tenmei.data.ready` | none |
| `tenmei.map.loaded` | `map` (`current_map_id`), `variant` (`current_unit_setup_variant`), `stage` (`current_stage_id`) |
| `tenmei.stage.won` | `stage` (`current_stage_id`), `turn` (`field_turn`, the turn it ended on) |
| `tenmei.class_look.loaded` | `class` (`current_class_id`), `unit` (`current_unit_id`, where the caller set one) |
| `tenmei.experience.award` | `amount` (`experience_award`, read and write: the experience ADDEXP adds), `slot` (`field_unit_in_work`, the battle slot), `roster` (`current_roster_slot`), `unit`, `class`, and `level` and `experience` (the roster slot's, before the award) |

- A fresh boot has no map, so it does not raise `tenmei.map.loaded`; a load of a save made in a scene played over the
  field raises it between the two boot events, as INIT2 runs SETMAPDATA (`maid.session.restoring` is true).
- `tenmei.class_look.loaded` comes often: once for each unit SETUN places, and for each class picture a list or a
  screen draws (DRAWUNITLIST, SELCC, the laboratory, the prison and others).
- `tenmei.stage.won` comes once for each stage won. When the player takes RESULT's option that clears the result,
  FIELD does not mark the stage and the event does not come.
- `tenmei.experience.award` comes once for each award, to a unit below its class's level cap: FIELD's after an action,
  TRAININVEST's after a training. In the field ADDEXP has already raised the award by half for each of the unit's
  skills that is 302 or 307. A handler that changes `amount` changes what is added. Each 100 of experience raises the
  level, up to the cap.

Its helper changes the game through its own script, as a mission's reward does, and puts back the cells it used:

- `give_item(item, count)` (item 1 to 3999, which ITINIT must write; count -999 to 999 and not 0) runs `ADDITEM`. It
  adds the count to the party's items, from 0 to 999 (1 for an item of class 1 and kind 1), sets the item's obtained
  flag, marks it and the skill it gives known in the save and in the shared profile, and inside a stage counts it
  toward the stage's missions to get that item. It returns how many the party has. It raises no event.

No helper gives experience: ADDEXP waits for its level panel's frames, so a script call from Lua cannot run it.

Every event binds on the install, and `ModLuaLinkTests` raises the boot events, the map and class look events and the
helper headless, on the install's INIT2, SETMAPDATA, SETCP and ADDITEM. In the port, the
[tenmei-base-events](../../../tools/drive/scenarios/port/tenmei-base-events.steps) scenario checks the boot's events,
the item's new name and the helper's gift at the title, then plays a new game into the first stage: there
`tenmei.map.loaded` comes for map 1 with the map part applied, and `tenmei.class_look.loaded` for each unit placed
(2026-11-30). After the shared [tenmei-field-battle](../../../tools/drive/scenarios/tenmei-field-battle.steps) run,
from a new game through the first stage won in five turns to the camp, the
[tenmei-base-events-play](../../../tools/drive/scenarios/port/tenmei-base-events-play.steps) scenario checks the
events in play: `tenmei.experience.award` for each of the stage's seven awards, `tenmei.stage.won` for stage 1 on turn
5, and クラウス's battle slot holding the class look part's sheets (2026-12-04).

## Catalogs, scenes and saves

- **Selectors.** The install's append catalogs have the selectors 1, 2, 3 and 11, so a first mod's catalog normally
  gets selector 4, the lowest free one, and its record 0 runs at boot after the third append's `AUTORUN` and before
  the fourth's.
- **Untested.** No 天冥のコンキスタ mod that adds a scene or a script has been tested, on either target. Start from
  one of the game's own append scenes, and test saving on native AGE as well as in the port.

## Examples

| Path | What it shows |
|---|---|
| [example.tenmei-prologue-line](../../../oms/examples/mods/example.tenmei-prologue-line/) | a line inserted before the first stage's opening page |
| [example.tenmei-map-edits](../../../oms/examples/mods/example.tenmei-map-edits/) | a data file with a boot part (an item's name), a map's part (an enemy's level bonus) and a class look part (クラウス drawn with ヘルミィナ's sprite sheets) |
| [example.tenmei-event-log](../../../oms/examples/mods/example.tenmei-event-log/) | a Lua mod that logs every event of `tenmei-base` and gives an item through its helper |
