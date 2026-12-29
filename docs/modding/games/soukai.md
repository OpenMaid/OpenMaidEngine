# Modding Soukai no Oujo-tachi

蒼海の皇女たち-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#soukai-no-oujo-tachi).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `soukai-base`, carries the script toolchain, eleven game events, three helpers and the data kind `soukai.tables`. The
generated page says which level it is at.

The game is a novel with patrols and battles between its scenes. It has no items, units or money, so its tables are few: scenes,
speakers and the gallery. What a battle does is code, in one script. [The data tables](../../soukai-data-tables.md) describe all of it.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers about fifty
pages of the first script, its screens, the saves and the options, the map of a patrol, and the first pages of battle 110. The story
has not been played on both to the end.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 4.14A, the catalog `SYS4INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`) and one loose script, `CALLBACK_LOAD.BIN`. It has no append catalogs. The game has 174 scripts, of
revision `SYS4413` but for one.

| Install | Options |
|---|---|
| 蒼海の皇女たち | `--game soukai --game-root DIR` |

- **From source:** the conventional install is `games/soukai/` beside the repository, so `--game-root ../games/soukai` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game soukai`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game soukai port start --mod PATH`.
- The driver's points for the game include `title.start` (a new game), `adv.next`, and the buttons under the text, such as
  `strip.save`, which slide in when the pointer comes to the lower edge ([the driver's file](../../../tools/drive/soukai.toml)).
- **The middle of the title is on GameStart**, so a stray `advance` there starts a game.
- `use soukai.globals` names the cells the game keeps ([reference](../../global-reference-soukai.md)). A cell without a name is
  written by its address, as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the story's first scene:

| Step | Value |
|---|---|
| Script | `SC0100.BIN` |
| Page | The story's first page, サフィーヌ's. |
| Site | `0xd4d` |
| Fingerprint | `sha256:945d246062ce2e0428a37b0e8df760c11f2b6746b5b7f227f50854881594c65f` |

A page of this game starts at the instruction that resets the text's layout, `reset_adv_text_layout`. That instruction is the site to
insert a page before:

```text
oms 1
patch "SC0100.BIN" fingerprint "sha256:945d246062ce2e0428a37b0e8df760c11f2b6746b5b7f227f50854881594c65f"
use soukai.adv

before site 0xd4d {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.soukai-prologue-line](../../../oms/examples/mods/example.soukai-prologue-line/). Its page is the first on
both targets (the original on the exported `SC0100.BIN`, and the engine with `--mod`), and the game's own first page follows it (the
driver's [prologue line](../../../tools/drive/scenarios/soukai-prologue-line.steps) scenario, 2026-12-28).

## Pages

A string alone is a page, with nobody's name over it. A speaker goes in parentheses after it, by name or by number:

```text
"[MOD] Nobody speaks here."
"「[MOD] The window has リノ's name.」" (リノ)
"「[MOD] Speaker 200 is one a mod has named.」" (speaker: 0xc8)
```

- **The speakers** are the ids of the table `speaker`. 1 to 24 are the characters, and 52 to 73 the same people while the player does not know
  their names. Every name is text from that table, so a new one needs no picture. The game's ids end at 121.
- **A page has three rows.** What comes after them is not shown.
- **The original breaks a line inside a word.** About 47 Latin letters fit in a row, so a longer English page reads badly there.
  Exported pages do best as short sentences. A language package in the engine breaks between words.

The module's other templates draw the scene. What they change shows with the next page, or with `present_page()`:

- **The window** comes with `show_window()` and goes with `hide_window()`, and the sign with the place, date and time with
  `show_place()` and `hide_place()`.
- **A picture** is `change_picture(layer, picture, kind, milliseconds)`: layer 0 and 1 the background or an event picture, 11 to 16 the
  portraits. Kind 0 fades.
- **Black over the screen** comes with `cover_screen(milliseconds)` and goes with `uncover_screen(milliseconds)`.

The [module's source](../../../mods/soukai-base/oms/adv.oms) says what each does.

## A scene of its own

Scenes have numbers, and flag n of `story_flags` says that scene n was shown. The table `scene` gives each number its script, place, date
and time. The story's numbers end at 813 and those of the battles begin at 1040, so 814 to 999 are free.
[example.soukai-new-scene](../../../oms/examples/mods/example.soukai-new-scene/) adds scene 900, which a new game shows before the story's
first one. It has three parts:

- **The scene**, `SCENE`, a new script with the header the game's scenes have, its pages and an `exit`. It sets its own flag first, so that
  the search does not find it again.
- **The startup script**, `AUTO`, writes `scene[900].script = asset "SCENE"` with the place, date and time, and names speaker 200. A data
  file cannot name a mod's script.
- **A fragment at `soukai.story.searched`**, SCJUMP's exit. SCJUMP looks for the story's next scene, and its conditions are in its code.
  The fragment puts scene 900 in the place of the one it found.

When the scene ends, `SYSTEM4` has SCJUMP look again, and scene 100 follows. Saving and loading work inside the scene, on both targets
(the [new scene](../../../tools/drive/scenarios/soukai-new-scene.steps) scenario, 2026-12-28).

In place of the last fragment, a mod for the engine alone can use the event:

```lua
local game = require("soukai-base")
function on_searched(event)                 -- a hook on soukai.story.searched
  if event.kind == 1 and event.scene == 100 and game.table("story_flags")[900] == 0 then
    game.play_scene(900)
  end
end
```

**A battle's scenes do not come through SCJUMP.** `BTJUMP` chooses them. To show another one there, call `play_scene` at
`soukai.battle.branch_chosen`.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). The game has no
append catalogs and runs none by itself. When a mod of your stack has one, the link adds the call to `INIT2.BIN`, at the
patch point `soukai.boot.data_layered`, and the report says so. An export has the changed `INIT2.BIN` too.

- **When it runs:** at every start of the game, when a play ends, and at every load, after the four table scripts `INIT2` runs,
  and before anything a mod inserts at the same point.
- **What it can change:** the tables, such as `scene[101].place` or `speaker[6].name`. They are complete by then, and nothing has used them.
- **Write no saved cell there.** At a load the save's values are back before it runs, so one that writes `affection_stia` sets it again
  at each load. [The data tables](../../soukai-data-tables.md), "Saved state", say what a save holds.
- **What stands in its way:** a mod that replaces `INIT2.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Fragments and old saves

A save holds the position in each script that was running. `SYSTEM4` runs under every scene, and `PATROL` under every patrol. **A
fragment that adds instructions to one of them moves what comes after it**, and a save made without the mod can then go on at the wrong
place. For the start use INIT2, which is never on a save's stack. At the points in `SYSTEM4` and `PATROL`, prefer a Lua hook, which changes no
script.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 129 files with 19,611 entries for this install. A language package
with the first two pages of the story and サフィーヌ's name was checked and run in the engine (2026-12-28): the pages read in English, and
the lines break between words. Nothing larger has been tried on this game.

- **A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).
- **The names over the text** come from the table `speaker`, so the catalogs have them. The signs, the title and the commands of a battle are
  pictures, which a language package replaces as [assets](../languages.md).

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `soukai-base` accepts the kind
`soukai.tables`. The comments give the game's own values:

```toml
# data/names.toml; the manifest names it with [[data]] kind = "soukai.tables", file = "names.toml"
[speaker.6]
name = "[MOD] サフィーヌ"                # サフィーヌ

[scene.101]
place = "[MOD] Somewhere"               # 艦長室
```

| In the file | Records |
|---|---|
| `scene` | the scenes, 100 to 1999: script, place, date and time, and whom the map of a patrol shows there |
| `speaker` | the names over the text and in the history, whose voice group a speaker has, and the picture in the history |
| `gallery_picture` | the pictures of the gallery with their places, 1 to 472 |

The fields are in [the global reference](../../global-reference-soukai.md), "Tables". The boot builds every table, so all are written at
`soukai.data.layered`, and no save holds any of them: an edit reaches old saves too. A fragment can read and write the same tables
(`use soukai.globals`).

**What a file cannot edit** is in code: when a scene comes (`SCJUMP`), the battles (`BTJUMP`) and what a choice gives (the scene).

## Patch points and events

`soukai-base` declares eleven game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place for a
fragment, with the same name but for `soukai.data.layered`, which is at `soukai.boot.data_layered`. `soukai.scene.entered` has a second one for a
patrol's scenes, `soukai.scene.entered_on_patrol`. [The point reference](../../patch-point-reference-soukai.md) says what holds at each.

| Event | Fields | When |
|---|---|---|
| `soukai.data.layered` | none | the tables are written, at each start of the game and each load |
| `soukai.game.started` | `scene` | a play begins, before its first scene |
| `soukai.story.searched` | `kind`, `place`, `scene` (rw) | the game has looked for the story's next scene, or for the scene of a place on the map |
| `soukai.scene.entered` | `scene`, `battle_running` | a scene is about to begin |
| `soukai.patrol.begun` | `kind`, `rounds` (rw) | a patrol begins |
| `soukai.patrol.ended` | `kind`, `rounds_done` | a patrol is over |
| `soukai.choice.answered` | `result` (rw) | a choice was answered |
| `soukai.battle.step_begun` | `battle`, `turn`, `success`, `alert`, `depth`, `range`, `damage`, `command` (all but `battle` rw) | the game is about to judge a step of a battle |
| `soukai.battle.branch_chosen` | `battle`, `step`, `mode`, `scene`, `windows` | it has judged one of the step's questions |
| `soukai.battle.effects_applied` | `battle`, `scene`, `turn`, `success`, `alert`, `depth`, `range`, `damage` (the six numbers rw) | the branch's changes are in place, and its scene comes next |
| `soukai.battle.command_given` | `battle`, `command` (rw), `elapsed` (rw) | the player was asked for a command |

**What the numbers mean:**

- The `kind` of a search is 1 the story, 2 a place on board and 3 one in the quarters. The `kind` of a patrol is 1 on board and 2 in the quarters.
- A `depth` is 50 metres and a `range` 500. At a `damage` of 5 the battle is lost, but for battle 410.
- A `command` is 1 surface, 2 dive, 3 lie still, 4 move, 5 back, 6 torpedo, 7 gun, 8 radio, and 0 none. `elapsed` is in milliseconds.
- The `step` of a branch is 10 whether the battle is over, 11 the turn, 12 the enemy, and 0 to 8 the command. `mode` is 1 when a branch
  fitted.

**What to mind:**

- **Two events come very often.** The map searches for every place each time it opens, and before every command the game asks ten times which
  commands have a branch, with `windows` 1. Leave the handler early for those.
- **A load** raises `soukai.data.layered` alone. The save's own values are back by then.
- **To make a battle easier,** write `damage` in `soukai.battle.effects_applied`, or `elapsed` in `soukai.battle.command_given`.

**The helpers** change the game as it does itself:

```lua
local game = require("soukai-base")
game.play_scene(900)                 -- in story.searched, scene.entered, branch_chosen or game.started: this scene comes next
game.begin_battle(110)               -- in game.started: this battle comes in place of the first scene
game.raise_affection("stia", 2)      -- 0 to 99; returns what it is now
```

- `raise_affection` takes `"stia"` (スティア), `"rino"` (リノ), `"safine"` (サフィーヌ), `"merika"` (メリーカ), `"rani"` (ラーニ) and
  `"ulrike"` (ウルリケ).
- None of the three runs a script of the game, so they work in the driver's console too.

All eleven were raised in a run of the port (the [soukai-base-events](../../../tools/drive/scenarios/port/soukai-base-events.steps) scenario,
2026-12-28), with a data file, a save and its load, a patrol and a battle. `ModLuaLinkTests` checks that each has its place in the installed
scripts, and what the helpers do.

## The debug menu

The title builds a debug menu of the developers' right after its Quit has ended the game, so no run of the game reaches it.
[example.soukai-debug-menu](../../../oms/examples/mods/example.soukai-debug-menu/) takes that one instruction out, and Quit opens the menu. It
targets `native`: exported, it opens the same menu in the original (the [debug menu](../../../tools/drive/scenarios/soukai-debug-menu.steps)
scenario, 2026-12-28).

- **見回り／艦内** and **見回り／官舎** begin a patrol on board and in the quarters.
- **戦闘** begins battle 110. For another one, call `begin_battle` at `soukai.game.started`.
- **ＡＤＶデバッグ** and **ＡＤＶデバッグ（ＰＧ用）** play the developers' two test scenes, and **ベンチマーク** measures the drawing speed. None
  of the three was tried.
- **ＡＤＶパート** and **ＡＤＶパート（回想登録）** ask for a scene in a window that only the developers' own build has.

A patrol begun here has no flags of the story, so most places are empty.

## Saves and settings

- **The saves are the original's files**: `SAVE01.DAT` and on, each with its picture (`.STH`), `SAVE.DAT` for what every play shares, and
  `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps them in `%LOCALAPPDATA%\Anastasia\蒼海の皇女たち\SAVE`.
- **The settings** are the original's `SYS4REG.INI`, in the profile's folder (the original has it beside its `SAVE` folder). 設定, the menu bar and the
  終了 dialog are the engine's own. 環境設定 under the text is the game's page.
- **There is no saving in a battle**: the strip's button is off.
- **履歴 is spaced differently from the original on purpose** where a line has ruby ([the engine
  notes](../../engine-re.md), "Where the port differs from 4.14A on purpose").
- **What a save holds:** the integer globals below `0x18ac`, the string globals below `0xd3`, and the scripts that were running with their
  positions ([the data tables](../../soukai-data-tables.md), "Saved state").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own. Put them into a
copy of the game. The install has no append catalogs, so the first mod's is `APPEND01.AAI` with `APPEND01.ALF`, which AGE 4.14A mounts, and its
scripts read `$1$…` in the locator and the driver.

- **From source:** `tools/native_scratch.py --game soukai --name NAME --overlay FILE …` makes such a copy, and the driver starts it with
  `py -3.11 -X utf8 tools/drive.py --game soukai native start --exe build/games/soukai/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.soukai-prologue-line](../../../oms/examples/mods/example.soukai-prologue-line/): the first mod, a page before the story's first.
- [example.soukai-new-scene](../../../oms/examples/mods/example.soukai-new-scene/): a scene of its own, a startup script and a new speaker.
- [example.soukai-speaker-names](../../../oms/examples/mods/example.soukai-speaker-names/): a speaker and a scene's place renamed, by a data file
  alone.
- [example.soukai-event-log](../../../oms/examples/mods/example.soukai-event-log/): a Lua mod that logs the events of `soukai-base` with their
  fields, and brings スティア closer when a play begins.
- [example.soukai-debug-menu](../../../oms/examples/mods/example.soukai-debug-menu/): the debug menu above.
