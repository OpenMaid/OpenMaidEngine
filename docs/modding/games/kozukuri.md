# Modding Minna Daisuki Kozukuri Banchou

みんな大好き子づくりばんちょう-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minna-daisuki-kozukuri-banchou).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `kozukuri-base`, carries the script toolchain, twenty game events, six helpers and the data kind `kozukuri.tables`. The
generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening and the prologue's first pages, the options, the saves, seventeen battles with every rule by which one is won, the town map,
the home and the status page. The story has not been played on both to the end.

## Install and options

The install this guide was written against is at update 1.01 with three append catalogs, `APPEND01.AAI` to `APPEND03.AAI`, each with
its `.ALF` archive. It holds AGE 3.35E, the catalog `SYS3INI.BIN`, five base archives (`DATA1.ALF` to `DATA5.ALF`), and five loose
files (`ALLMAP.BIN`, `MP023H.AGF`, `SAVE.BIN`, `SC0000.BIN`, `SC0070.BIN`), which are the update. AGE opens a loose file named for a
record before it reads the record from the archive, and so does the port. The game has 474 scripts (361 base, 113 append), all of
revision `SYS3335`.

| Install | Options |
|---|---|
| みんな大好き子づくりばんちょう | `--game kozukuri --game-root DIR` |

- **From source:** the conventional install is `games/kozukuri/` beside the repository, so `--game-root ../games/kozukuri` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game kozukuri`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game kozukuri port start --mod PATH`.
- The driver's points for the game include `title.start` (a new game), `start.begin` (the options' ゲームスタート), `adv.next`, and
  `adv.save`, `adv.load`, `adv.history` and the others of the bar under the text (its
  [みんな大好き子づくりばんちょう points](../../../tools/drive/kozukuri.toml)).
- `use kozukuri.globals` names the cells by [the global reference](../../global-reference-kozukuri.md); a cell it does not name
  is written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Update 1.01 changed four scripts:** `ALLMAP`, `SAVE`, `SC0000` and `SC0070`. A fragment names one revision by its fingerprint, so
one written for the update's `SC0000` does not fit the first version's, and the link stops and says so. The one
[patch point](#patch-points-and-events) in the four, `kozukuri.place.chosen` in `ALLMAP`, has its place in both revisions.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC0000.BIN`, the update's loose file |
| Page | The prologue's first page (`「お兄ちゃん、おはよう！」`). |
| Site | `0x9ebe` |
| Fingerprint | `sha256:7b2652c280f01a2542c6afb6a8b154c01986811ed5c4fb564fc735bd79e9ab6f` |

A page of this game starts at the instruction that empties the window. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:7b2652c280f01a2542c6afb6a8b154c01986811ed5c4fb564fc735bd79e9ab6f"
use kozukuri.adv

before site 0x9ebe {
    page()
    narration()
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.kozukuri-prologue-line](../../../oms/examples/mods/example.kozukuri-prologue-line/). Its page is
the first on both targets (the original on the exported `SC0000.BIN`, and the engine with `--mod`), and the game's own first
page follows it (the driver's [prologue line](../../../tools/drive/scenarios/kozukuri-prologue-line.steps) scenario, 2026-12-28).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The speaker is a unit, by its number, and the window shows its name as a picture. A page nobody
speaks says `narration()`:

```text
page()
speaker(0x1)
"「[MOD] The window has the hero's name.」"
wait_page()

page()
narration()
"[MOD] Nobody speaks here,"
"and the window has no name."
wait_page()
```

- `page()` empties the window, and `wait_page()` waits for the player.
- **The speakers** are the units 1 to 99 of [the global reference](../../global-reference-kozukuri.md)'s table `unit`; `unit_at_home`'s
  `window_name` is the picture. A few show a description in place of the name until `unit_state(unit, 0x0, 0x1)` has made the name
  known.
- `voice(unit, file)` comes after `speaker(…)`. The portraits of that unit move their mouths while it plays.
- **A line has room for 20 full-width characters or about 40 Latin letters**, whose widths differ, and the window breaks a longer
  string by itself, in the middle of a word too. So write English as strings of at most 38 characters, one for each line.
- **A page has three lines**, with a speaker and without. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.

The module's other templates draw the scene. Each picture shows with the next `fade_scene(time)`:

- **The window** comes with `show_window()` and goes with `hide_window()`.
- **The portraits** have four places, 0 to 3: `portrait(place, picture)`, `portrait_at(place, x, y)` for where it stands, and
  `clear_portrait(place)` or `clear_portraits()`. `portrait_to(place, x, y)` and then `slide_portraits(time)` move them,
  `portrait_effect(place, effect, step)` shakes or lifts one, and `balloon(place, picture)` puts a speech balloon on it.
- **What is behind them** is `place(picture)`, `event_picture(picture)`, `black_screen()` or `white_screen()`. `inset(place, picture,
  x)` puts one of three pictures between, and `clear_figures()` takes away everything but the place.
- **The rest** are `place_sign(picture)`, the sign with a place's name, and `sound(file)`.

A question is `choice("…")` for each answer and then `ask()`; `choice_result` of `kozukuri.globals` (`G[0x236d]`) is the
answer's number from 0. `unit_state(unit, bit, value)` makes somebody join (bit 1) or go away (bit 2).

**What comes next** is what a scene of the story writes before it ends: `then_town_map()`, or the battle it leads to. [The data
tables](../../kozukuri-data-tables.md), "The story", say how the sections are numbered and what leads to each. The
[module's source](../../../mods/kozukuri-base/oms/adv.oms) says what each template does.

## A scene of its own

The game's scenes run other scripts, and a mod can add one.
[example.kozukuri-new-scene](../../../oms/examples/mods/example.kozukuri-new-scene/) adds two pages in a script of its own,
which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x9e32 {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the window's buttons, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's scenes can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the pointer on the next button would run a wrong piece of the scene that
called it.

**A section of the story of your own** is a row of the table `section` with your script, and something that leads to it. A talk at
home (kind 5) and a talk about a child after the town map (kind 6) are found by their rows alone; the sections from 1150 on are
free. A data file cannot name your script, so a startup script writes that field: `section[1200].script = asset "SCENE"`. The kinds
before the town map (1) and on the way home (2) have their conditions in the game's script `SCJUMP`. For those, use the
event:

```lua
local game = require("kozukuri-base")
function on_searched(event)                 -- a hook on kozukuri.section.searched
  if event.kind == 1 and event.mode == 2 and game.table("story_flags")[1200] == 0 then
    game.play_section(1200)                 -- the game found nothing: show section 1200, once
  end
end
```

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). `SYSTEM3` runs the
first script of every append catalog by itself, the game's three and then the mods', at every start of the game and at every load.
So nothing of the game changes for it.

- **What it can change:** the tables, such as `item[1].name` or `unit[101].guts`. They are complete by then, and nothing has used
  them.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes `money`
  sets it again at each load. [The data tables](../../kozukuri-data-tables.md), "Saved state", say what a save holds.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 109 files with about 13,200 entries for this install, the
appends' scripts among them. A language package with the prologue's first two lines was checked and run in the engine (2026-12-28): the pages read in English, and a long line breaks between words, which the original's
window does not do. Nothing larger has been tried on this game.

- **A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).
- **The names in the message window are pictures**, one for each speaker (`unit_at_home[…].window_name`), and so are most signs and
  buttons. A language package replaces those as [assets](../languages.md).
- **What the pages of battles and home say** stands in the tables, such as `skill[…].texts` and `unit[…].name`, and the catalogs
  have those strings too.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `kozukuri-base`
accepts the kind `kozukuri.tables`. This one changes a companion, a skill, an item and the first battle; the comments give the
game's own values:

```toml
# data/change.toml; the manifest names it with [[data]] kind = "kozukuri.tables", file = "change.toml"
[unit.3]                                # 金城　椿
speed = 60                              # 48
skill = 6                               # 2: 任海　静樹's, a ram, in place of the sweep

[unit_at_home.3]
speed_limit = 8                         # 5 steps of training
speed_prices = { 5 = 30, 6 = 35, 7 = 40 } # what the new steps cost

[item.5]                                # 根性ＵＰ！
guts = 80                               # 50 per cent of the gauge

[battle.11]                             # the first battle, on the roof
seconds = 90                            # 60
reward = 40                             # 20 points
```

A fragment can read and write the same tables (`use kozukuri.globals`, `unit[3].speed = 60`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-kozukuri.md), "Tables", and what they
hold is in [みんな大好き子づくりばんちょう's data tables](../../kozukuri-data-tables.md). A value for each difficulty counts 0 簡単, 1 通常
and 2 難しい. The boot builds every table, so all are written at `kozukuri.data.layered`.

| In the file | Records |
|---|---|
| `unit`, `unit_at_home` | the companions, the children and the enemies: names, pictures, the five values, the skill, the routines; and the training |
| `skill`, `item` | the skills with their scripts, and the items of a battle |
| `place` | the places of the town map: where they stand, what opens them, the section they lead to |
| `battle`, `enemy_set`, `item_set` | a battle with its field, its rules, time and reward, and who and what is in it |
| `ground`, `object` | the kinds of ground and the things that stand on a field |
| `section` | the sections of the story, and when those of kinds 5 to 7 come |
| `portrait`, `balloon`, `voice`, `gallery_picture` | the moving portraits, the balloons, and the pages of voices and pictures |
| `animation`, `clip` | the skills' animations |

- **What an old save keeps.** The tables are in no save, so an edit reaches old saves too. A unit's training is saved as a number of
  steps, so a lower limit does not take steps back.
- **The field of a battle** is in two scripts and in no table: `battle[…].script` names the first. To move somebody, change
  `start_x` and `start_y` at `kozukuri.battle.field_read`.
- **What a skill does** is in its two scripts, by `skill[…].scripts`. A new skill can use those of another or a mod's own. The skills
  of the children (51 to 66) are in the battle's own script, by their numbers.

## A new enemy and a new item

[example.kozukuri-new-enemy](../../../oms/examples/mods/example.kozukuri-new-enemy/) adds 月影の番長 to the first battle, and 月の雫！ to
the items that appear there, by a data file alone.

1. **Take a free id.** Units from 295 on have no record, and items from 49 on.
2. **Write the unit's record**, `[unit.300]`. Start from the values of an enemy like it. `guts` is the size of its gauge and `gain`
   what a collision adds, so guts / gain is how many collisions fill it. `radius` is the circle the others run against, and
   `offset_x` and `offset_y` its middle within the picture. `points` is what its fall gives.
3. **Say how it acts.** `routines` has a number for each difficulty: 1 runs at the player. [The data
   tables](../../kozukuri-data-tables.md), "The units", say what is known of the others. `skill_routines` is 0 for one that never uses
   its skill.
4. **Put it into a battle.** `battle[…].enemy_set` names the set. Place 0 of `units` is the player's, and `counts` says for each
   difficulty how many of the rest take part. The field's script has a starting place for as many as 難しい uses; one more needs a
   place written at `kozukuri.battle.field_read`.
5. **Write the item's record**, `[item.49]`. It works by its row, so it needs no script: `target` 1 for who takes it, `seconds` how
   long, and the five values in per cent. `sheet_x` and `sheet_y` are its picture on the items' sheet.
6. **Let it appear.** `item_set[…].items` lists what can come, and `weights` how often each does against the others.

## Patch points and events

`kozukuri-base` declares twenty game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same
place for a fragment. [The point reference](../../patch-point-reference-kozukuri.md) says what holds at each. All have the point's
name but two: `kozukuri.data.layered` is at `kozukuri.boot.data_layered`, and `kozukuri.battle.began` at
`kozukuri.battle.laid_out`.

| Event | Fields | When |
|---|---|---|
| `kozukuri.data.layered` | none | the tables are written, at each start of the game and each load |
| `kozukuri.game.started` | `carried_over`, `difficulty`, `money` (rw) | a play begins, before the prologue |
| `kozukuri.game.cleared` | `stored` | a play is won, and the title comes next |
| `kozukuri.section.entered` | `section` (rw) | a section of the story is about to begin |
| `kozukuri.section.searched` | `kind`, `mode` (rw), `section` (rw), `label` (rw) | the game has looked for a section before the town map or on the way home |
| `kozukuri.section.checked` | `section`, `allowed` (rw) | the game has asked whether a section may come |
| `kozukuri.place.chosen` | `place` (rw) | the player has chosen a place on the town map |
| `kozukuri.unit.state_set` | `unit`, `bit`, `value` | a scene has made somebody known, join or go away |
| `kozukuri.home.trained` | `unit`, `money` (rw) | points were spent on training |
| `kozukuri.home.affection_raised` | `unit`, `affection` (rw) | points were spent on getting closer |
| `kozukuri.battle.fighters_chosen` | `battle` (rw) | the pairs are chosen, and nothing is loaded yet |
| `kozukuri.battle.field_read` | `battle` | the field is laid, and nobody stands on it yet |
| `kozukuri.battle.began` | `battle` | everybody stands on the field, and nothing is drawn yet |
| `kozukuri.fighter.made` | `place`, `unit`, `guts`, `gain`, `brake`, `speed`, `weight`, `skill` (all six rw) | a unit has its values for the battle |
| `kozukuri.item.taken` | `place`, `unit`, `item` (rw) | a unit has run over an item |
| `kozukuri.skill.used` | `place`, `unit`, `skill` | a unit uses its skill |
| `kozukuri.fighter.fell` | `place`, `unit` | a unit has fallen |
| `kozukuri.battle.done` | `battle`, `result` (rw), `points` (rw), `time` | a battle is decided |
| `kozukuri.points.counted` | `points` (rw) | the page after a victory has the sum |
| `kozukuri.battle.section_chosen` | `battle`, `section` (rw) | the story is about to go on after a battle |

**What the numbers mean:** a `place` of the town map counts from 1, the hero's home, and a `battle` is that place × 5 + 1 to 5. The
`place` of a fighter is 0 for the player's unit and 1 and up for the enemies. `result` is 0 won and 1 lost. `mode` is 1 when a section
was found and 2 when none was.

- **A load** raises `kozukuri.data.layered` alone. The save's own values are back by then, so a handler that writes `money` there takes
  the save's away.
- **To make a fighter stronger,** write its values in `kozukuri.fighter.made`. They hold for that battle only.
- **To send the story elsewhere,** write `section` in `kozukuri.section.entered` or `kozukuri.battle.section_chosen`.

**The helpers** change the game as it does itself:

```lua
local game = require("kozukuri-base")
game.give_points(50)                -- 番長ポイント, 0 to 999; returns what the player has
game.set_joined(3)                  -- 金城　椿 joins; set_joined(3, false) makes them leave
game.raise_affection(3, 46)         -- as 46 points spent at home would, without the points; returns 0 to 100
game.train(1, "gain", 2)            -- two steps of training, up to the unit's limit; returns the steps
game.play_section(1200)             -- in kozukuri.section.searched: this section comes next
game.fill_gauge(0)                  -- in a battle: the player's gauge is full, 1 and up an enemy's
```

- `train` takes `"gain"` (気合), `"brake"` (制動), `"speed"` (速度) and `"weight"` (重量).
- None of the six runs a script of the game, so they work in the driver's console too.

All twenty were raised in a run of the port (the
[kozukuri-base-events](../../../tools/drive/scenarios/port/kozukuri-base-events.steps) scenario, 2026-12-28), with a data file, a
save and its load, a battle, the home, the town map, the end of the game and a second play. `ModLuaLinkTests` checks that each has
its place in the installed scripts.

## A test start

[example.kozukuri-test-start](../../../oms/examples/mods/example.kozukuri-test-start/) turns the title's Quit into a start with the
first battle, on the roof of 私立刀隠学園, with 馬浪　貴劉, 金城　椿 and 女神っこ there. The page that asks for the pairs comes first. It works
in the original too: exported, it opens the same page and the same battle there (the
[kozukuri-test-start](../../../tools/drive/scenarios/kozukuri-test-start.steps) scenario, 2026-12-28).

For another battle, change `place_chosen`, `place_level` and `battle_map` in the fragment. A `place_level` of 1 asks for the pairs;
with a higher one the battle takes `party_fighters` and `party_partners` as they are, so write those too, with `party_size`.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE01.DAT` and on, each with its picture (`.STH`),
  `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps them in
  `%LOCALAPPDATA%\Anastasia\みんな大好き子づくりばんちょう\SAVE`.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder (the original has it beside its `SAVE` folder). The
  game's own options page and 設定 in the menu bar both set the volumes, the message speed, the window and Auto's times. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu
  bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and the second button under the text skip the
  marked ones alone.
- **The bar under the text** comes up when the pointer is at the lower edge. A right click hides the window until the next click.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game kozukuri port start`. Its points for the game are in
  [the driver's みんな大好き子づくりばんちょう file](../../../tools/drive/kozukuri.toml).
- **What a save holds:** the integer globals below `0x2355`, the string globals below `0x67`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([みんな大好き子づくりばんちょう's data tables](../../kozukuri-data-tables.md), "Saved state").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own. Put
them into a copy of the game. The original mounts the catalog beside its own. The install has three, so the first mod's catalog is
`APPEND04.AAI` with `APPEND04.ALF`, and its scripts read `$4$…` in the locator and the driver. An exported script that update 1.01
changed takes the place of the update's loose file.

- **From source:** `tools/native_scratch.py --game kozukuri --name NAME --overlay FILE …` makes such a copy, and the driver
  starts it with
  `py -3.11 -X utf8 tools/drive.py --game kozukuri native start --exe build/games/kozukuri/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.kozukuri-prologue-line](../../../oms/examples/mods/example.kozukuri-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.kozukuri-new-scene](../../../oms/examples/mods/example.kozukuri-new-scene/): a scene of its own and a startup script
  that renames an item. The scene's second page shows the new name.
- [example.kozukuri-new-enemy](../../../oms/examples/mods/example.kozukuri-new-enemy/): a new enemy and a new item in the first
  battle, by
  a data file alone.
- [example.kozukuri-event-log](../../../oms/examples/mods/example.kozukuri-event-log/): a Lua mod that logs the events of
  `kozukuri-base` with their fields, and gives the player something when a play begins.
- [example.kozukuri-test-start](../../../oms/examples/mods/example.kozukuri-test-start/): the test start above.
