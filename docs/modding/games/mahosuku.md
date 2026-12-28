# Modding Mahou ga Sekai o Sukuimasu!

魔法が世界を救います！-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#mahou-ga-sekai-o-sukuimasu).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1), and a fragment can change its
data tables. Its base mod, `mahosuku-base`, carries the script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, pages of most chapters, five battles, the training, and the item and status pages. The story has not been played on
both to the end.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32A, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, and three loose scripts, which are the update. AGE opens a loose file named for
a record before it reads the record from the archive, and so does the port. The game has 102 scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 魔法が世界を救います！ | `--game mahosuku --game-root DIR` |

- **From source:** the conventional install is `games/mahosuku/` beside the repository, so `--game-root ../games/mahosuku` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game mahosuku`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game mahosuku port start --mod PATH`.
- The driver's points for the game include `title.start` (a new game), `adv.next`, and `bar.save`, `bar.load`, `bar.status` and
  `bar.item` of the buttons under the message window (its
  [魔法が世界を救います！ points](../../../tools/drive/mahosuku.toml)).
- `use mahosuku.globals` names the cells by [the global reference](../../global-reference-mahosuku.md); a cell it does not name
  is written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Update 1.01 changed three scripts:** `SC240`, `SP254` and `SP263`. A fragment names one revision by its fingerprint, so one
written for the update's `SC240` does not fit the first version's, and the link stops and says so. No
[patch point](#patch-points) lies in the three, and neither does the first mod below.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC000.BIN`, in the archives |
| Page | The prologue's first page (`昔々、あるところに悪い竜がいました。`). |
| Site | `0x3625` |
| Fingerprint | `sha256:3ce90a6e6b3ac9406be7d1247f1c4e942bfb1cd699a1dc8bbcdd6177a996d350` |

A page of this game starts at the instruction that empties the window. That instruction is the site to insert a page before:

```text
oms 1
patch "SC000.BIN" fingerprint "sha256:3ce90a6e6b3ac9406be7d1247f1c4e942bfb1cd699a1dc8bbcdd6177a996d350"
use mahosuku.adv

before site 0x3625 {
    page()
    narration(one_line)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.mahosuku-prologue-line](../../../oms/examples/mods/example.mahosuku-prologue-line/). Its page is
the first on both targets (the original on the exported `SC000.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/mahosuku-prologue-line.steps) scenario, 2026-12-28).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The first line of a page with a speaker is the speaker's name, and `voice(…)` comes between the
name and the text. A page that nobody speaks says with `narration(…)` how many lines it has, so that they stand in the
window's middle:

```text
page()
"フローラ"
"「[MOD] The first line is the name.」"
wait_page()

page()
narration(two_lines)
"[MOD] Nobody speaks here, so the page says"
"how many lines it has."
wait_page()
```

- `page()` empties the window, and `wait_page()` waits for the player.
- **A line has room for 24 full-width characters or 48 half-width ones.** The game breaks full-width text there by itself, so
  its scenes write a page as one string. It never breaks a line of half-width characters: 50 still stand inside the window's
  frame, a longer line runs on over it, and what comes after 57 is cut. So write English as strings of 48 characters at most, one
  for each line.
- **A page has three lines**, and one more for the name when there is a speaker. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.

The module's other templates draw the scene. Each picture shows with the next `fade_scene(time)`:

- **The window** comes with `show_window()` and goes with `hide_window()`.
- **The figures** are `portrait(picture)` in the middle, `portrait_left(picture)` and `portrait_right(picture)`, and
  `inset(picture)` for an item over them. `clear_portrait()` and the like take one away, and `clear_portraits()` all three.
- **What is behind them** is `place_picture(picture)`, where the figures stay, or `event_picture(picture)`, which takes them
  away, as `black_screen()` and `white_screen()` do.
- **Movement and sound** are `shake_scene(count)`, `sound(…)`, `stop_sounds()` and `music_volume(percent, time)`.

A question is `choice("…")` for each answer and then `ask()`; `choice_result` of `mahosuku.globals` (`G[0xcba]`) is the
answer's number from 0. `give_item(item, count)` puts an item into the bag.

**What comes next** is what a section of a chapter writes before it returns: `next_section(section)`,
`next_battle(enemy, won, lost)` with the sections that follow a victory and a defeat (0: the battle again), or
`next_training(section)`. [The data tables](../../mahosuku-data-tables.md), "The chapters", say how the sections are numbered. The
[module's source](../../../mods/mahosuku-base/oms/adv.oms) says what each template does.

## A scene of its own

The game's chapters run other scripts, and a mod can add one.
[example.mahosuku-new-scene](../../../oms/examples/mods/example.mahosuku-new-scene/) adds two pages in a script of its own,
which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x35c2 {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the window's buttons, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's chapters can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the pointer on the next button would run a wrong piece of the scene that
called it.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
runs none by itself. When a mod of your stack has one, the link adds the call to `SYSTEM3.BIN`, at the patch point
`mahosuku.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the seven table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[1].name` or `combatant[2].levels[0]`. The values a new game starts with
  come later: `INIT` writes them before the title. Change those at `mahosuku.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes the
  levels sets them again at each load. [The data tables](../../mahosuku-data-tables.md), "Where the data is", say what a save
  holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 40 files with about 19,100 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "フローラ"`). A
language package with the prologue's first lines was checked and run in the engine (2026-12-28): its pages read in English,
and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this game.

- **A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).
- **A page without a speaker stands for its original's number of lines.** One that had one line begins in the window's middle, so
  a translation of three rows runs to the window's lower edge. Keep such a page to two rows.
- The game's own narration begins with a full-width space (`source = "　昔々、…"`). It belongs to the entry's `source`.

## Data edits

A fragment can read and write the game's tables (`use mahosuku.globals`, `combatant[2].levels[0] = 1`). Data files
([data files](../data-files.md)) are not there yet for this game. The tables and their fields are in
[the global reference](../../global-reference-mahosuku.md), and what they hold is in
[魔法が世界を救います！'s data tables](../../mahosuku-data-tables.md).

## Patch points

[The point reference](../../patch-point-reference-mahosuku.md) names 17 places for a fragment, and says what holds at each: the
tables written, a new game's values, a play begun and a play won, the next section chosen, フローラ's stars counted, an item
added; an enemy chosen for a battle, the battle laid out, an enemy's move decided, an attack reckoned, an item used in a battle
and a battle over; a training begun, a level gained in it and its end; and a battle animation's clips filled.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE01.DAT` to `SAVE40.DAT`, each with its
  picture (`.STH`), `SAVE00.DAT` for the quick save, `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the
  profile's `SAVE` folder. The original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's disc brings such a file with its own
  volumes and message speed, and a new profile starts from the one in the game's folder. The game has no options page; 設定 in the
  menu bar has them all. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, those that Auto turns among them. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and the
  second button on the text window skip the marked ones alone.
- **A click ends a skip**, as the button goes down.
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons on the text window page through the messages
  shown before.
- **What a save holds:** the integer globals below `0xcb0`, the string globals below `0x66`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([魔法が世界を救います！'s data tables](../../mahosuku-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC324` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver. An exported script that update 1.01 changed takes the place of the update's loose file.

- **From source:** `tools/native_scratch.py --game mahosuku --name NAME --overlay FILE …` makes such a copy, and the driver
  starts it with
  `py -3.11 -X utf8 tools/drive.py --game mahosuku native start --exe build/games/mahosuku/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.mahosuku-prologue-line](../../../oms/examples/mods/example.mahosuku-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.mahosuku-new-scene](../../../oms/examples/mods/example.mahosuku-new-scene/): a scene of its own and a startup script
  that renames an item. The scene's second page shows the new name.
