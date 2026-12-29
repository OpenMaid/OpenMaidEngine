# Modding Soukai no Valkyria

蒼海のヴァルキュリア-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#soukai-no-valkyria).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `soukaiv-base`, carries the script toolchain, five game events, two helpers and the data kind `soukaiv.tables`. The
generated page says which level it is at.

The game is a novel with choices. Its story has one order, and the choices change what happens inside the scenes. It has no items, units
or money, so its tables are few: scenes, speakers, the information pages and the gallery. [The data
tables](../../soukaiv-data-tables.md) describe all of it.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers about seventy pages of
the first script, the opening movie, the screens, the saves and the options. The story has not been played on both to the end.

## Install and options

The install this guide was written against holds AGE 4.24J, the build Himegari has, the catalog `SYS4INI.BIN` and five archives
(`DATA1.ALF` to `DATA5.ALF`). It has no append catalogs. The game has 86 scripts, of revision `SYS4424`.

| Install | Options |
|---|---|
| 蒼海のヴァルキュリア | `--game soukaiv --game-root DIR` |

- **From source:** the conventional install is `games/soukaiv/` beside the repository, so `--game-root ../games/soukaiv` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game soukaiv`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game soukaiv port start --mod PATH`.
- The driver's points for the game include `title.start` (a new game), `prologue.skip`, `adv.next`, and the rows of the menu a right click
  opens, such as `menu.save` ([the driver's file](../../../tools/drive/soukaiv.toml)).
- **A new game begins with a movie.** A click opens the question that skips it, and the first page comes about half a minute of
  pictures later.
- **`adv.next` is on a line of a choice**, so a stray `advance` there answers it. `adv.aside` turns a page and is on no line.
- `use soukaiv.globals` names the cells the game keeps ([reference](../../global-reference-soukaiv.md)). A cell without a name is
  written by its address, as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the story's first scene:

| Step | Value |
|---|---|
| Script | `SC0000.BIN` |
| Page | The story's first page, ルツィア's. |
| Site | `0xec2` |
| Fingerprint | `sha256:18136e241ddf5749e03ede48f95668951510c0a319c82ae4058552a796328533` |

A page of this game starts at the instruction that resets the text's layout, `reset_adv_text_layout`. That instruction is the site to
insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:18136e241ddf5749e03ede48f95668951510c0a319c82ae4058552a796328533"
use soukaiv.adv

before site 0xec2 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.soukaiv-prologue-line](../../../oms/examples/mods/example.soukaiv-prologue-line/). Its page is the first on
both targets (the original on the exported `SC0000.BIN`, and the engine with `--mod`), and the game's own first page follows it (the
driver's [prologue line](../../../tools/drive/scenarios/soukaiv-prologue-line.steps) scenario, 2026-12-28).

## Pages

A string alone is a page, with nobody's name over it. A speaker goes in parentheses after it, by name or by number:

```text
"[MOD] Nobody speaks here."
"「[MOD] The window has マリノ's name.」" (マリノ)
"「[MOD] Speaker 250 is one a mod has named.」" (speaker: 0xfa)
```

- **The speakers** are the ids of the table `speaker`. 1 to 13 are the characters, 101 to 113 the same people while the player does not know
  their names, and 201 to 215 people without a name of their own. Every name is text from that table, so a new one needs no picture.
- **A page has two rows.** What comes after them is not shown.
- **The original breaks a line inside a word.** About 59 Latin letters fit in a row, so a longer English page reads badly there.
  Exported pages do best as short sentences. A language package in the engine breaks between words.

The module's other names draw the scene, as the game's own scenes do. What `change_picture` changes shows with the next page, or with
`present_window_transition()`:

- **A picture** is `change_picture(layer, picture, kind, milliseconds)`: layer 0 the background, 1 an event picture, 2 to 7 the
  portraits. Kind 0 fades. Call `begin_window_transition()` before it.
- **The window** comes with `show_window()` and goes with `hide_window()`.
- **Black over the screen** comes with `fade_to_black()` and goes, with the window coming back, with `fade_from_black()`.
- **A shake** is `shake_y_70()` and its like, by the axis and the size, and **a flash** `flash_white_50()` and its like, by the colour and the
  milliseconds.

The [module's source](../../../mods/soukaiv-base/oms/adv.oms) says what each does.

## A scene of its own

Scenes have numbers, and flag n of `story_flags` says that scene n was begun. The table `scene` gives each number its script, place, date
and time. The story's numbers end at 609, and `SC0900` has parts from 900 on that the story does not use, so 610 to 899 are free.
[example.soukaiv-new-scene](../../../oms/examples/mods/example.soukaiv-new-scene/) adds scene 700, which a new game shows before the story's
first one. It has three parts:

- **The scene**, `SCENE`, a new script with the header the game's scenes have, its pages and an `exit`. It sets its own flag first, so that
  the search does not find it again.
- **The startup script**, `AUTO`, writes `scene[700].script = asset "SCENE"` with the place, date and time, and names speaker 250. A data
  file cannot name a mod's script.
- **A fragment at `soukaiv.story.searched`**, SCJUMP's exit. SCJUMP looks for the story's next scene, and its order is in its code. The
  fragment puts scene 700 in the place of the one it found.

When the scene ends, `SYSTEM4` has SCJUMP look again, and scene 0 follows. Saving and loading work inside the scene, on both targets
(the [new scene](../../../tools/drive/scenarios/soukaiv-new-scene.steps) scenario, 2026-12-28).

In place of the last fragment, a mod for the engine alone can use the event:

```lua
local game = require("soukaiv-base")
function on_searched(event)                 -- a hook on soukaiv.story.searched
  if event.scene == 0 and event.script ~= 0 and game.table("story_flags")[700] == 0 then
    game.play_scene(700)
  end
end
```

**A scene script often goes straight on into its next part**, so SCJUMP is asked only when a script ends, not between any two scenes.
`SC0000` holds scenes 0 and 1, for example.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). The game has no
append catalogs and runs none by itself. When a mod of your stack has one, the link adds the call to `INIT2.BIN`, at the
patch point `soukaiv.boot.data_layered`, and the report says so. An export has the changed `INIT2.BIN` too.

- **When it runs:** at every start of the game, when a play ends, and at every load, after the seven table scripts `INIT2` runs,
  and before anything a mod inserts at the same point.
- **What it can change:** the tables, such as `scene[1].place` or `speaker[1].name`. They are complete by then, and nothing has used them.
- **Write no saved cell there.** At a load the save's values are back before it runs, so one that writes `mission_over_crew` sets it again
  at each load. [The data tables](../../soukaiv-data-tables.md), "Saved state", say what a save holds.
- **What stands in its way:** a mod that replaces `INIT2.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Fragments and old saves

A save holds the position in each script that was running. `SYSTEM4` runs under every scene. **A fragment that adds instructions to it moves
what comes after it**, and a save made without the mod can then go on at the wrong place. For the start use INIT2, which is never on a
save's stack. At the point in `SYSTEM4`, prefer a Lua hook, which changes no script.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 50 files with 17,591 entries for this install. A language package
with the first two pages of the story and ルツィア's name was checked and run in the engine (2026-12-28): the pages read in English, and
the lines break between words. Nothing larger has been tried on this game.

- **A page has room for two rows of text.** A longer translation is cut ([language packages](../languages.md)).
- **The names over the text** come from the table `speaker`, so the catalogs have them. The title and the buttons are pictures, which a
  language package replaces as [assets](../languages.md).

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `soukaiv-base` accepts the kind
`soukaiv.tables`. The comments give the game's own values:

```toml
# data/names.toml; the manifest names it with [[data]] kind = "soukaiv.tables", file = "names.toml"
[speaker.1]
name = "[MOD] ルツィア"                  # ルツィア

[scene.1]
place = "[MOD] Somewhere"               # 哨区３３
```

| In the file | Records |
|---|---|
| `scene` | the scenes, 0 to 1999: script, place, date and time |
| `speaker` | the names over the text and in the history, the full name and the rank, whose voice group a speaker has, and the picture in the history |
| `voice_group` | the groups of voices the options switch, 0 to 14, with the colour of their lines |
| `character_info` | the entries of the information page about people, 1 to 14 |
| `term_info` | the entries of the page about terms, 1 to 135, and the scenes that bring them |
| `gallery_picture` | the pictures of the gallery with their places, 1 to 516 |

The fields are in [the global reference](../../global-reference-soukaiv.md), "Tables". The boot builds every table, so all are written at
`soukaiv.data.layered`, and no save holds any of them: an edit reaches old saves too. A fragment can read and write the same tables
(`use soukaiv.globals`).

**What a file cannot edit** is in code: the order of the scenes (`SCJUMP`), what a choice does (the scene), and the long texts of the
information pages (`CIMES`, `VIMES`).

## Patch points and events

`soukaiv-base` declares five game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place for a
fragment, with the same name but for `soukaiv.data.layered`, which is at `soukaiv.boot.data_layered`. [The point
reference](../../patch-point-reference-soukaiv.md) says what holds at each.

| Event | Fields | When |
|---|---|---|
| `soukaiv.data.layered` | none | the tables are written, at each start of the game and each load |
| `soukaiv.game.started` | `scene` | a play begins, before its first scene |
| `soukaiv.story.searched` | `scene`, `script` | the game has looked for the story's next scene; `script` is 0 when it found none |
| `soukaiv.scene.entered` | `scene` | a scene's script is about to begin |
| `soukaiv.choice.answered` | `result` (rw) | a choice was answered |

**What to mind:**

- **`soukaiv.scene.entered` comes once for a script**, not for each part it goes on into.
- **`result`** is the value of the line chosen, from 0 for the first, or -1 when the time ran out. `scene_id` does not tell which part of a
  script asks; the flags in `story_flags` do.
- **A load** raises `soukaiv.data.layered` alone. The save's own values are back by then.

**The helpers** change the game as it does itself:

```lua
local game = require("soukaiv-base")
game.play_scene(700)                 -- in story.searched, scene.entered or game.started: this scene comes next
game.lean_to_mission(-1)             -- towards the crew; returns what the weight is now
```

- `lean_to_mission` changes `mission_over_crew`, which nine of the story's choices change and which decides how scene 523 goes.
- Neither runs a script of the game, so they work in the driver's console too.

All five were raised in a run of the port (the [soukaiv-base-events](../../../tools/drive/scenarios/port/soukaiv-base-events.steps)
scenario, 2026-12-28), with a data file, a save and its load, and a choice. `ModLuaLinkTests` checks that each has its place in the installed
scripts, and what the helpers do.

## The developers' test scenes

The game ships two test scenes that nothing starts, `DEBUGADV` and `DEBUGADV2`. The second has a page for each effect of the engine a
scene can use, such as wipes and slides. [example.soukaiv-effect-tests](../../../oms/examples/mods/example.soukaiv-effect-tests/) plays it
from the title's Quit, in place of ending the game.

## Saves and settings

- **The saves are the original's files**: `SAVE01.DAT` and on, each with its picture (`.STH`), `SAVE.DAT` for what every play shares, and
  `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps them in
  `%LOCALAPPDATA%\Anastasia\蒼海のヴァルキュリア\SAVE`.
- **The settings** are the original's `SYS4REG.INI`, in the profile's folder (the original has it beside its `SAVE` folder). 設定, the menu
  bar and the 終了 dialog are the engine's own. Config, on the title and in the menu, is the game's page.
- **Three effects differ from the original on purpose** in rare cases ([the engine notes](../../engine-re.md), "Where the port differs from
  4.24J on purpose").
- **What a save holds:** the integer globals below `0x1c96`, the string globals below `0xdd`, and the scripts that were running with their
  positions ([the data tables](../../soukaiv-data-tables.md), "Saved state").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own. Put them into a
copy of the game. The install has no append catalogs, so the first mod's is `APPEND01.AAI` with `APPEND01.ALF`, which AGE 4.24J mounts, and its
scripts read `$1$…` in the locator and the driver.

- **From source:** `tools/native_scratch.py --game soukaiv --name NAME --overlay FILE …` makes such a copy, and the driver starts it with
  `py -3.11 -X utf8 tools/drive.py --game soukaiv native start --exe build/games/soukaiv/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.soukaiv-prologue-line](../../../oms/examples/mods/example.soukaiv-prologue-line/): the first mod, a page before the story's first.
- [example.soukaiv-new-scene](../../../oms/examples/mods/example.soukaiv-new-scene/): a scene of its own, a startup script and a new speaker.
- [example.soukaiv-names](../../../oms/examples/mods/example.soukaiv-names/): a speaker and a scene's place renamed, by a data file alone.
- [example.soukaiv-event-log](../../../oms/examples/mods/example.soukaiv-event-log/): a Lua mod that logs the events of `soukaiv-base` with their
  fields, and leans ルツィア to the mission when a play begins.
- [example.soukaiv-effect-tests](../../../oms/examples/mods/example.soukaiv-effect-tests/): the developers' test scene above.
