# Modding Minefukaki Se ni Tayutau Uta

峰深き瀬にたゆたう唄-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minefukaki-se-ni-tayutau-uta).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1), and a fragment can change its
data tables. Its base mod, `tayuuta-base`, carries the script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, two floors, two battles, the town's shops and a save in the dungeon. The story has not been played on both to the end.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32I, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, and 39 loose scripts, which are the update. AGE opens a loose file named for a
record before it reads the record from the archive, and so does the port. The game has 2,314 scripts, all of revision
`SYS3324`.

| Install | Options |
|---|---|
| 峰深き瀬にたゆたう唄 | `--game tayuuta --game-root DIR` |

- **From source:** the conventional install is `games/tayuuta/` beside the repository, so `--game-root ../games/tayuuta` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game tayuuta`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game tayuuta port start --mod PATH`.
- The original does not ask for the game's disc, and neither does the engine.
- The driver's points for the game include `title.start` (a new game), `start.game` (ゲーム開始 on the page of settings),
  `adv.next`, and `menu.save`, `menu.load` and `menu.option` of the menu a right click opens (its
  [峰深き瀬にたゆたう唄 points](../../../tools/drive/tayuuta.toml)).
- `use tayuuta.globals` names the cells by [the global reference](../../global-reference-tayuuta.md); a cell it does not name is
  written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Update 1.01 has 31 other scripts.** The remaining eight of its 39 are the archives' own, byte for byte. The 31 are:

- the tables `EBINIT`, `ITINIT`, `CGINIT` and `TMINIT`;
- `FIELD`, `BTL`, `CALCDMG`, `CALCILL`, `SCJUMP`, `SHOP03`, `SHOP07` and `SHOPMES`;
- the scenes `SC0030`, `SC0140`, `SC0240`, `SC0310`, `SC0460`, `SC0510`, `SC0550`, `SC0610`, `SC0720`, `SC0750` and one more;
- eight scripts of the floors 117 and 159 to 161.

A fragment names one revision by its fingerprint, so one written for the update's `BTL` does not fit the first version's, and
the link stops and says so. The named [patch points](#patch-points) have their place in both. The first mod below
patches `SC0000`, which is the same in both.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC0000.BIN`, in the archives |
| Page | The prologue's first page (`果てしなく続く蒼き山脈と、その峰を縫う柔らかな川のせせらぎ。`). |
| Site | `0x5046` |
| Fingerprint | `sha256:5f79cd8ce0b66d7e8d4d6688a65f2707c8ec533313581e6be6f9184e06997c42` |

A page of this game starts at the instruction that empties the window. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:5f79cd8ce0b66d7e8d4d6688a65f2707c8ec533313581e6be6f9184e06997c42"
use tayuuta.adv

before site 0x5046 {
    page()
    narration(one_line)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.tayuuta-prologue-line](../../../oms/examples/mods/example.tayuuta-prologue-line/). Its page is the
first on both targets (the original on the exported `SC0000.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/tayuuta-prologue-line.steps) scenario, 2026-12-27).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The first line of a page with a speaker is the speaker's name, and `voice(…)` comes between the
name and the text. A page that nobody speaks says with `narration(…)` how many lines it has, so that they stand in the
window's middle:

```text
page()
"フィーノ"
"「[MOD] The first line is the name.」"
wait_page()

page()
narration(two_lines)
"[MOD] Nobody speaks here, so the page says"
"how many lines it has."
wait_page()
```

- `page()` empties the window, and `wait_page()` waits for the player. A page without a speaker that has a voice takes
  `voiced_narration(two_lines, voice)` in the place of `narration(two_lines)`.
- **A line has room for 24 full-width characters or 48 half-width ones.** The game breaks full-width text there by itself, so its
  scenes write a page as one string. It never breaks a line of half-width characters: a longer one runs on over the window's
  frame and is cut at the edge of the screen, after 55. So write English as strings of 48 characters at most, one for each line.
- **A page has three lines**, and one more for the name when there is a speaker. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.
  `furigana(text, word, reading)` writes a part that ends in a word with its reading over it.

The module's other templates draw the scene. Each picture shows with the next `fade_scene(time)`:

- **The window** comes with `show_window()` and goes with `hide_window()`. `face(picture)` puts a small face at its left.
- **The figures** are `portrait(picture)` in the middle, `portrait_left(picture)` and `portrait_right(picture)`, and
  `inset(picture, x, y)` for an item or a letter over them. `clear_portrait()` and the like take one away, and
  `clear_figures()` all of them.
- **What is behind them** is `full_picture(picture)`, or `town_picture(picture)` for a place that has pictures for the times of
  the day and for snow. `black_screen()` and `white_screen()` take the figures away too. `show_bars(0xa, 0x28)` draws the black
  bars of the prologue over a full picture.
- **Movement and sound** are `shake_scene(count)`, `sound(…)`, `loop_sound(…)`, `stop_sounds()` and `music_volume(percent, time)`.

A question is `choice("…")` for each answer and then `ask()`; `choice` of `tayuuta.globals` (`G[0x7b2c5]`) is the answer's
number from 0. Four more change the play as the story does: `give_item(item, rank, count)`, `raise_value(member, value, by)`,
`pass_minutes(minutes)` and `new_day()`. The [module's source](../../../mods/tayuuta-base/oms/adv.oms) says what each one does.

## A scene of its own

The game's scenes run other scripts, and a mod can add one.
[example.tayuuta-new-scene](../../../oms/examples/mods/example.tayuuta-new-scene/) adds two pages in a script of its own, which
the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x4f9f {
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
`tayuuta.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the 16 table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[1].name[1]`. An item has a name, a price and values for each of its ranks,
  so those are rows. The values a new game starts with come later: `CHINIT` writes the members' before the title. Change those at
  `tayuuta.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes the
  money sets it again at each load. [The data tables](../../tayuuta-data-tables.md), "Where the data is", say what a save holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 174 files with about 60,300 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "フィーノ"`). A
language package with the prologue's first lines was checked and run in the engine (2026-12-27): its pages read in English,
and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this game.

**A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).

## Data edits

A fragment can read and write the game's tables (`use tayuuta.globals`, `unit[31].experience = 100`). Data files
([data files](../data-files.md)) are not there yet for this game. The tables and their fields are in
[the global reference](../../global-reference-tayuuta.md), and what they hold is in
[峰深き瀬にたゆたう唄's data tables](../../tayuuta-data-tables.md).

## Patch points

[The point reference](../../patch-point-reference-tayuuta.md) names 18 places for a fragment, and says what holds at each: the
tables written, a new game's values, a play begun, the next scene chosen; a floor loaded and entered, an enemy made, a group
of enemies drawn; a battle begun, a round done, an enemy's move decided, an attack reckoned, an enemy defeated, a battle over; an
item added, time passed, a day passed, and a shop's goods drawn. A point in a script that update 1.01 changed has its place in
both revisions.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, the saves' comments among it, and `RT.DAT`. They sit in the profile's
  `SAVE` folder. The original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's disc brings such a file with its own
  volumes and message speed, and a new profile starts from the one in the game's folder. The game's own options page and 設定 in
  the menu bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, those that Auto turns among them. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and on
  the text window skips the marked ones alone.
- **A click ends a skip**, when the button is let go.
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons on the text window page through the messages
  shown before.
- **What a save holds:** the integer globals below `0x7b2be`, the string globals below `0x76f`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([峰深き瀬にたゆたう唄's data tables](../../tayuuta-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC324` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver. An exported script that update 1.01 changed takes the place of the update's loose file.

- **From source:** `tools/native_scratch.py --game tayuuta --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game tayuuta native start --exe build/games/tayuuta/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.tayuuta-prologue-line](../../../oms/examples/mods/example.tayuuta-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.tayuuta-new-scene](../../../oms/examples/mods/example.tayuuta-new-scene/): a scene of its own and a startup script
  that renames an item. The scene's second page shows the new name.
