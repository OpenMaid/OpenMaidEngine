# Modding Meishoku no Reiki

冥色の隷姫-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#meishoku-no-reiki).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1), and a fragment can change its
data tables. Its base mod, `reiki-base`, carries the script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, fourteen weeks on the map with battles, plots and building, the shop, the menu and the save page. The story has not
been played on both to the end.

## Install and options

The install this guide was written against is the game's first version: AGE 3.30D, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, the opening movie `OP.mpg`, an image of the append disc and 14 loose pictures.
AGE opens a loose file named for a record before it reads the record from the archive, and so does the port. The game has 461
scripts, all in the archives and all of revision `SYS3324`.

| Install | Options |
|---|---|
| 冥色の隷姫 | `--game reiki --game-root DIR` |

- **From source:** the conventional install is `games/reiki/` beside the repository, so `--game-root ../games/reiki` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game reiki`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game reiki port start --mod PATH`.
- The original does not ask for the game's disc, and neither does the engine. The image of the append disc is not read.
- The driver's points for the game include `title.start` (a new game), `start.game` (START GAME on the page of settings),
  `adv.next`, and `menu.save`, `menu.load` and `menu.back` of the pages a right click opens (its
  [冥色の隷姫 points](../../../tools/drive/reiki.toml)).
- `use reiki.globals` names the cells by [the global reference](../../global-reference-reiki.md); a cell it does not name is
  written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Ver 2.0 has other scripts.** The append disc carries it: 48 loose scripts that take the place of the archives', and an append
catalog with 30 more. The engine runs such an install too, and every script of it rebuilds from Open Maid Script. A fragment
names one revision by its fingerprint, so one written for the first version's `SC480` does not fit Ver 2.0's, whose
fingerprint begins `bdf5fc71`, and the link stops and says so. A mod with fragments is for one of the two; for both, make a
package for each. The named [patch points](#patch-points) have their place in both, so the fragments can be the same but for
the fingerprint.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game of the story starts with:

| Step | Value |
|---|---|
| Script | `SC480.BIN`, in the archives |
| Page | The prologue's first page (`～　ルア＝グレイスメイル　領　～`, `青珊瑚の森`). |
| Site | `0x3ae5` |
| Fingerprint | `sha256:307dba121fcf1a0fec4ed1249be45b705ff446c9297fa489773a9b0980521b4e` |

A page of this game starts at the instruction that empties its window. That instruction is the site to insert a page before.
The prologue's first page stands in the upper of the game's two windows, so this one does too:

```text
oms 1
patch "SC480.BIN" fingerprint "sha256:307dba121fcf1a0fec4ed1249be45b705ff446c9297fa489773a9b0980521b4e"
use reiki.adv

before site 0x3ae5 {
    upper_page()
    narration(one_line)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.reiki-prologue-line](../../../oms/examples/mods/example.reiki-prologue-line/). Its page is the
first on both targets (the original on the exported `SC480.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/reiki-prologue-line.steps) scenario, 2026-12-27).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The first line of a page with a speaker is the speaker's name, and `voice(…)` comes between the
name and the text. A page that nobody speaks says with `narration(…)` how many lines it has, so that they stand in the
window's middle:

```text
page()
"イグナート"
"「[MOD] The first line is the name.」"
wait_page()

page()
narration(two_lines)
"[MOD] Nobody speaks here, so the page says"
"how many lines it has."
wait_page()
```

- `page()` empties the lower window and `upper_page()` the upper one. `wait_page()` waits for the player.
- **A line has room for 24 full-width characters or 48 half-width ones.** The game breaks full-width text there by itself, so its
  scenes write a page as one string. It never breaks a line of half-width characters: a longer one is cut at the window's
  edge. So write English as strings of 48 characters at most, one for each line.
- **A page has three lines**, and one more for the name when there is a speaker. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.

**The two windows.** The game puts one speaker in the lower window and the other in the upper one:

- `window(lower_window)`, `window(upper_window)` or `window(both_windows)` says which of them come with the next
  `fade_scene(…)`, and `window(no_window)` lets them go.
- With both, `window_text(upper_window)` or `window_text(lower_window)` says in which the next page is. The text of the other
  window stays there.
- `portrait_lower(picture)` puts a portrait at the left behind the lower window, and `portrait_upper(picture)` one at the right
  behind the upper one. Each shows only while its window does. `clear_portrait_lower()` and `clear_portrait_upper()` take
  them away.

The module's other templates draw the scene: `background(picture)`, `full_picture(picture)`, `frame_picture()`,
`black_screen()` and `white_screen()`. Each shows with the next `fade_scene(time)`. `shake_scene(count)` shakes it, and
`play_animation(animation, x, y)` plays one of the battle animations over it. A question is `choice("…")` for each answer and
then `ask()`; `G[0x26aea]` is the answer's number from 0. The [module's source](../../../mods/reiki-base/oms/adv.oms) says what
each one does.

## A scene of its own

The game's scenes run other scripts, and a mod can add one. [example.reiki-new-scene](../../../oms/examples/mods/example.reiki-new-scene/)
adds two pages in a script of its own, which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x3973 {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the right-click menu, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's scenes can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the next right click would run a wrong piece of the scene that called it.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
runs none by itself. When a mod of your stack has one, the link adds the call to `SYSTEM3.BIN`, at the patch point
`reiki.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the 21 table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[1].name`. The values a new game starts with come later: `CHINIT`, `MPINIT` and
  `CNINIT` write them before the title. Change those at `reiki.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes a
  country's money sets it again at each load. [The data tables](../../reiki-data-tables.md), "Where the data is", say what a
  save holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 205 files with about 39,100 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "イグナート"`). A
language package with the prologue's first lines and a name was checked and run in the engine (2026-12-27): its pages read in
English, and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this game.

**A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).

## Data edits

A fragment can read and write the game's tables (`use reiki.globals`, `item[1].price = 50`). Data files
([data files](../data-files.md)) are not there yet for this game. The tables and their fields are in
[the global reference](../../global-reference-reiki.md), and what they hold is in
[冥色の隷姫's data tables](../../reiki-data-tables.md).

## Patch points

[The point reference](../../patch-point-reference-reiki.md) names 18 places for a fragment, in both versions' scripts, and says
what holds at each: the tables written, a new game's values, a play begun; a frame passed, the affairs of a week decided, its
accounts made, a new week; a country's turn, a legion made, a plot begun and done; a battle begun, its skills chosen, an attack
reckoned, a battle over; a base taken, a country fallen, and the shop's goods drawn.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them. The ten autosaves are numbers 100 to 109.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own options page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original: when a click ends the page, not when Auto does.
- **The text view:** the mouse wheel and the two arrows at the window's lower right page through the messages shown before.
- **What a save holds:** the integer globals below `0x26ae4`, the string globals below `0x74`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([冥色の隷姫's data tables](../../reiki-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC324` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver. In an install with Ver 2.0 the game's own append is selector 1, so the first mod's is 2.

- **From source:** `tools/native_scratch.py --game reiki --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game reiki native start --exe build/games/reiki/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.reiki-prologue-line](../../../oms/examples/mods/example.reiki-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.reiki-new-scene](../../../oms/examples/mods/example.reiki-new-scene/): a scene of its own and a startup script that
  renames an item. The scene's second page shows the new name.
