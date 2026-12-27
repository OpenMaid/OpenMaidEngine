# Modding Kuutei Senki

空帝戦騎-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#kuutei-senki).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1), and a fragment can change its
data tables. Its base mod, `kuutei-base`, carries the script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, three turns of a map with a battle, a battle of the developers' test menu, the shop, the base and the world map. The
rest of the story has not been played on both to the end.

## Install and options

The install this guide was written against holds AGE 3.21F, the catalog `SYS3INI.BIN`, five archives (`DATA1.ALF` to
`DATA5.ALF`), no append catalog, the opening movie `OP.mpg`, an image of the game's disc, 58 loose scripts and 7 loose
pictures. AGE opens a loose file named for a record before it reads the record from the archive, and so does the port, so a
loose script is the one that runs. The game has 419 scripts, all of revision `SYS3321`.

| Install | Options |
|---|---|
| 空帝戦騎 | `--game kuutei --game-root DIR` |

- **From source:** the conventional install is `games/kuutei/` beside the repository, so `--game-root ../games/kuutei` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game kuutei`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game kuutei port start --mod PATH`.
- The original does not ask for the game's disc, and neither does the engine. The image of it is not read.
- The driver's points for the game include `title.start` (Game Start), `start.hero` and `start.normal` (GAMESTART's first
  captain and the difficulty NORMAL), `adv.next`, and `menu.left`, `menu.right` and `menu.front` of the ring a right click
  opens (its [空帝戦騎 points](../../../tools/drive/kuutei.toml)).
- `use kuutei.globals` names the cells by [the global reference](../../global-reference-kuutei.md); a cell it does not name is
  written by its address (`G[0x23f]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC000.BIN`, the loose file in the game's folder |
| Page | The prologue's first page (`さあ、冒険譚を始めよう。`). |
| Site | `0x112b` |
| Fingerprint | `sha256:2fa3bf72f8a21c0f93af4ad46c8cf1b223e4158f817a8d4858da7fbce8c89214` |

A page of this game starts at the test whether the text goes to the lower window (`G[0x79e]`, `message_surface`). That
instruction is the site to insert a page before:

```text
oms 1
patch "SC000.BIN" fingerprint "sha256:2fa3bf72f8a21c0f93af4ad46c8cf1b223e4158f817a8d4858da7fbce8c89214"
use kuutei.adv

before site 0x112b {
    page()
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.kuutei-prologue-line](../../../oms/examples/mods/example.kuutei-prologue-line/). Its page is the
first on both targets (the original on the exported `SC000.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/kuutei-prologue-line.steps) scenario, 2026-12-27).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

**The archives hold other revisions of the loose scripts.** An install without the loose `SC000.BIN` runs the archive's,
whose fingerprint begins `dd6241d6`, and the link says that the fragment does not fit it. A fragment names one revision.

## Pages

A page is written in parts. The speaker's name stands on a plate over the window, and stays until it is taken away:

```text
clear_message_text()
face(0x291d)                      // the face at the window's left
face_motion(motion_enter)
speaker_name("記憶を失った男")
page()
voice(0x291f)
"「記憶が……ない？　これが、記憶を失うということなのか？」"
wait_page()

clear_speaker_name()
face_motion(motion_leave)
page()
"[MOD] Nobody speaks here, so no name"
"stands over the window."
wait_page()
```

- `page()` empties the window for a page of two lines. `page_one_line()` does it for one line in the middle.
- **Take the name away before you set another**, as the game's scenes do. A longer name's end shows behind a shorter one
  otherwise, on the original too. A half-width name of an odd length wants a space behind it, since the plate is as wide as
  the name in full-width characters. The game's longest name has 13 characters; a plate for 20 comes apart.
- `voice(id)` comes between `page()` and the text. The mouth of the face at the window's left moves with it.
- **The window shows two lines of 20 full-width characters or 40 half-width ones.** The engine breaks full-width text there by
  itself, so the game's scenes write a page as one string of up to 40. It never breaks before a half-width character: a
  longer line runs over the window's frame. So write English as two strings of 40 characters at most. A third line lies on
  the frame's lower edge.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.
- `wait_page()` waits for the player.

The module's other templates draw the scene: `background(picture)`, `full_picture(picture)` and `black_screen()`, and the
portraits (`portrait_left`, `portrait_middle`, `portrait_right`, `clear_portraits`), which show only once
`light_portraits(left, middle, right)` says who stands in the light. Each shows with the next `fade_scene(time)`.
`window(0x1)` lets the message window come with it, and `window(0x0)` lets it go. A question is `choice("…")` for each answer
and then `ask()`; `choice_result` is the answer's number from 0. The
[module's source](../../../mods/kuutei-base/oms/adv.oms) says what each one does.

**Faces move.** They blink, and the speaker's mouth moves. The game's own scripts know where the eyes and mouth of each of its
faces are; a picture of yours stands still. A template that changes what the screen shows stops the movement and starts
it again. Around code of your own that does, write `stop_faces()` before and `move_faces()` after.

## A scene of its own

The game's scenes run other scripts, and a mod can add one. [example.kuutei-new-scene](../../../oms/examples/mods/example.kuutei-new-scene/)
adds two pages in a script of its own, which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x10a6 {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the right-click ring, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's scenes can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the next right click would run a wrong piece of the scene that called it.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
runs none by itself, since it has no append. When a mod of your stack has one, the link adds the call to `SYSTEM3.BIN`, at the
patch point `kuutei.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the seven table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `card[301].name`. The values a new game starts with come later: `INIT` and
  `CHINIT` write them before the title. Change those at `kuutei.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes the
  captain's money sets it again at each load. [The data tables](../../kuutei-data-tables.md), "Where the data is", say what a
  save holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 158 files with about 38,700 entries for this install.
An entry of `_global.toml` translates a speaker's name wherever it is drawn (`source = "シェイド"`), and the plate grows with the
translated name. A language package with some of the prologue's lines and a name was checked and run in the engine
(2026-12-27): its pages read in English, and a long line breaks between words, which the original's window cannot do. Nothing
larger has been tried on this game.

**A page has room for two rows.** A longer translation is narrowed where that is enough, and cut where it is not
([language packages](../languages.md)).

## Data edits

A fragment can read and write the game's tables (`use kuutei.globals`, `card[301].price = 50`). Data files
([data files](../data-files.md)) are not there yet for this game. The tables and their fields are in
[the global reference](../../global-reference-kuutei.md), and what they hold is in
[空帝戦騎's data tables](../../kuutei-data-tables.md).

## Patch points

[The point reference](../../patch-point-reference-kuutei.md) names thirteen places for a fragment, and says what holds at each:
the tables written, a new game's values, a play begun, a map before its ships are built and after, a round, a turn, a card
used, a battle worked out and over, a map won, the world map, and the shop.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar skips those alone. Chosen on a page
  that waits, it starts with the next page.
- **A click ends a skip.**
- **The text view:** the Left and Right keys, the mouse wheel and the two arrows at the window's lower right page through the
  messages shown before.
- **What a save holds:** the integer globals below `0xa715`, the string globals below `0x132`, and the scripts that were
  running, by number. The tables lie above those, so a startup script's change holds after a load
  ([空帝戦騎's data tables](../../kuutei-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC321` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver.

- **From source:** `tools/native_scratch.py --game kuutei --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game kuutei native start --exe build/games/kuutei/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.kuutei-prologue-line](../../../oms/examples/mods/example.kuutei-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.kuutei-new-scene](../../../oms/examples/mods/example.kuutei-new-scene/): a scene of its own and a startup script that
  renames a card. The scene's second page shows the new name.
