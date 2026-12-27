# Modding Genrin no Kishougun 2

幻燐の姫将軍2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#genrin-no-kishougun-2).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1), and a fragment can change its
data tables. Its base mod, `pg2-base`, carries the script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, fights, the world map, the shops and the first map. The rest of the story has not been played on both to the end.

## Install and options

The install this guide was written against holds AGE 3.09H, the catalog `SYS3INI.BIN`, six archives (`DATA1.ALF` to
`DATA6.ALF`), one append catalog (`APPEND.AAI` with `APPEND.ALF`, selector 1), the opening movie `OP.mpg`, an image of the
game's disc, 153 loose scripts and 18 loose pictures. AGE opens a loose file named for a record before it reads the record from
the archive, and so does the port, so a loose script is the one that runs. The game has 572 scripts, 21 of them the append's,
all of revision `SYS3309`.

| Install | Options |
|---|---|
| 幻燐の姫将軍2 | `--game pg2 --game-root DIR` |

- **From source:** the conventional install is `games/pg2/` beside the repository, so `--game-root ../games/pg2` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game pg2`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game pg2 port start --mod PATH`.
- The original does not ask for the game's disc, and neither does the engine. The image of it is not read.
- The driver's points for the game include `title.start` (Game Start), `start.game` (the game rather than its novel),
  `config.done`, `adv.next`, and the `menu.save` and `menu.load` of the wheel of icons a right click opens (its
  [幻燐の姫将軍2 points](../../../tools/drive/pg2.toml)).
- `use pg2.globals` names the cells by [the global reference](../../global-reference-pg2.md); a cell it does not name is
  written by its address (`G[0x23f]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC000.BIN`, the loose file in the game's folder |
| Page | The prologue's first page (`　　　 ～カルッシャ王国・ユーリエの街周辺～`). |
| Site | `0x2a96` |
| Fingerprint | `sha256:94e824db64d8cf8ba3879ad2072f4ad989c9ff51cb0d1d7e2fc48392d59b404a` |

A page of this game starts at the instruction that resets the text layout. That instruction is the site to insert a page
before:

```text
oms 1
patch "SC000.BIN" fingerprint "sha256:94e824db64d8cf8ba3879ad2072f4ad989c9ff51cb0d1d7e2fc48392d59b404a"
use pg2.adv

before site 0x2a96 {
    page()
    narration(0x39)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.pg2-prologue-line](../../../oms/examples/mods/example.pg2-prologue-line/). Its page is the
first on both targets (the original on the exported `SC000.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/pg2-prologue-line.steps) scenario, 2026-12-26).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

**The archives hold other revisions of the loose scripts.** An install without the loose `SC000.BIN` runs the archive's,
whose fingerprint begins `6fb0e38a`, and the link says that the fragment does not fit it. A fragment names one revision.

## Pages

A page is written in parts, since the game has no speaker table for its scenes: a name is text like any other line.

```text
page()
speaks_middle("リスティ", voice: 0x1a64)
"　はい、リウイ様っ。"
wait_page()

page()
narration(0x28)
"[MOD] Two lines that nobody speaks"
"begin at 0x28."
wait_page()
```

- `page()` empties the window. `speaks_middle(name, voice)` writes the name as the first line, starts the voice, and moves the
  mouth of the portrait in the middle with it. `speaks_left` and `speaks_right` do it for the other two places, and
  `speaks` for somebody who is not on the screen.
- `narration(top)` starts a page nobody speaks. `top` is where its first line goes, in pixels: the scenes use `0x39` for one
  line, `0x28` for two and `0x17` for three.
- **Each string is a line, with room for 24 full-width characters or 48 half-width ones.** The window breaks full-width text at
  its edge by itself, and the scenes leave long lines to it where nobody speaks. It never breaks before a half-width character:
  what runs past the edge is lost. So write English as strings of 48 characters at most.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.
- `wait_page()` waits for the player.

The module's other templates draw the scene: `background(picture)`, `full_picture(picture)`, `black_screen()` and
`white_screen()`, and the portraits (`portrait_left`, `portrait_middle`, `portrait_right`, and `clear_portrait_…`). Each shows
with the next `fade_scene(time)`. `window(0x1)` lets the message window come with it, and `window(0x0)` lets it go. The
[module's source](../../../mods/pg2-base/oms/adv.oms) says what each one does.

**Portraits move.** They blink, and the speaker's mouth moves. The game's own scripts know where the eyes and mouth of each of
its portraits are; a picture of yours stands still. A template that changes what the screen shows stops the movement and starts
it again. Around code of your own that does, write `stop_portraits()` before and `move_portraits()` after.

## A scene of its own

The game inserts scenes into others, and a mod can do the same. [example.pg2-new-scene](../../../oms/examples/mods/example.pg2-new-scene/)
adds two pages in a script of its own, which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x2a1f {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the right-click wheel, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's scenes can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the next right click would run a wrong piece of the scene that called it.
The original stops there with 続行不可能なエラー, and the engine does what the original does.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
runs none, not even its own append's, which has one that ends at once. When a mod of your stack has one, the link adds the call
to `SYSTEM3.BIN`, at the patch point `pg2.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN`
too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the nine table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[100].name`. The values a new game starts with come later: `INIT` and
  `CHINIT` write them before the title. Change those at `pg2.characters.written` and `pg2.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes the
  party's money sets it again at each load. [The data tables](../../pg2-data-tables.md), "What is saved", say what a save holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 208 files with about 41,000 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "イリーナ"`). A
language package with some of the prologue's lines and that name was checked and run in the engine (2026-12-26): its pages read
in English, and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this
game.

**A page that nobody speaks has little room.** Its text starts where the scene puts its first line, so a translation has the
rows from there down: two for a page of one line. A longer one is narrowed where that is enough, and cut where it is not ([language packages](../languages.md)).

## Data edits

A fragment can read and write the game's tables (`use pg2.globals`, `item[100].buy_price = 50`). Data files
([data files](../data-files.md)) are not there yet for this game. The tables and their fields are in
[the global reference](../../global-reference-pg2.md), and what they hold is in
[幻燐の姫将軍2's data tables](../../pg2-data-tables.md).

## Patch points

[The point reference](../../patch-point-reference-pg2.md) names thirteen places for a fragment, and says what holds at each: the
tables written, a new game's values, a map before its units are built, an enemy built, a round, a map won, a blow worked out and
done, a week passed, and a shop's stock.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), and `SAVE.DAT` for what every play shares. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page, the page a new game
  begins with and 設定 in the menu bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **No message is marked as read**, as in the original, so there is no skip of read messages alone.
- **The text view:** the Left and Right keys, the mouse wheel and the two arrows at the window's lower right page through the
  messages shown before.
- **What a save holds:** the integer globals below `0x2234e`, the string globals below `0x57c`, and the scripts that were
  running, by number. The tables lie above those, so a startup script's change holds after a load
  ([幻燐の姫将軍2's data tables](../../pg2-data-tables.md), "What is saved").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND02.AAI` and `APPEND02.ALF`, with the mark `S3AC309` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The game's own append is selector 1, so the first mod's is 2, and its scripts
read `$2$…` in the locator and the driver.

- **From source:** `tools/native_scratch.py --game pg2 --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game pg2 native start --exe build/games/pg2/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.pg2-prologue-line](../../../oms/examples/mods/example.pg2-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.pg2-new-scene](../../../oms/examples/mods/example.pg2-new-scene/): a scene of its own and a startup script that
  renames an item. The scene's second page shows the new name.
