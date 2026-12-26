# Modding Ikusa Megami 2

戦女神2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#ikusa-megami-2).

Script mods, new scripts and scenes, and text packages work for this game (modding level M1). Its base mod, `bg2-base`,
carries its script toolchain. The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the prologue: the map, the battles and the rest of the story have not been played on both to the end.

## Install and options

The install this guide was written against holds AGE 3.37C, the catalog `SYS3INI.BIN`, four archives (`DATA1.ALF` to
`DATA4.ALF`), an image of the game's disc (`MEGAMI2.ISO`), 85 loose scripts and five loose pictures. AGE opens a loose
file named for a record before it reads the record from the archive, and so does the port, so a loose script is the one
that runs. 38 of them say revision `SYS3290`; every other script says `SYS3288`. The game has 567 scripts and no append
catalog.

| Install | Options |
|---|---|
| 戦女神2 | `--game bg2 --game-root DIR` |

- **From source:** the conventional install is `games/bg2/` beside the repository, so `--game-root ../games/bg2` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game bg2`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game bg2 port start --mod PATH`.
- The original asks for the game's disc only when an archive is missing from the install. The engine never does. The
  image `MEGAMI2.ISO` is not read.

- The driver's points for the game include `title.start` (Game Start), `adv.next`, and the `menu.save` and `menu.load`
  of the wheel of icons a right click opens (its [戦女神2 points](../../../tools/drive/bg2.toml)).
- `use bg2.globals` names the cells by [the global reference](../../global-reference-bg2.md); a cell it does not name is
  written by its address (`G[0x224]`), as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC2990.BIN`, the loose file in the game's folder |
| Page | The prologue's first page (若い兵士: `　気温、湿度、変化なし…と。これで…いいんですか、`). |
| Site | `0xfa7` |
| Fingerprint | `sha256:78a04e8b44509901788693a7f7dfcccf8160168050d4ee6e885985980995f345` |

A page of this game starts at the instruction that resets the text layout. That instruction is the site to insert a page
before:

```text
oms 1
patch "SC2990.BIN" fingerprint "sha256:78a04e8b44509901788693a7f7dfcccf8160168050d4ee6e885985980995f345"
use bg2.adv

before site 0xfa7 {
    page()
    narration(0x39)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.bg2-prologue-line](../../../oms/examples/mods/example.bg2-prologue-line/). Its page is the
first on both targets (the original on the exported `SC2990.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/bg2-prologue-line.steps) scenario, 2026-12-26).

**The archives hold other revisions of the loose scripts.** An install without the loose `SC2990.BIN` runs the archive's,
whose fingerprint begins `725f9cbc`, and the link says that the fragment does not fit it. A fragment names one revision.

## Pages

A page is written in parts, since the game has no speaker table for its scenes: a name is text like any other line.

```text
page()
speaks("マリーニャ", voice: 0xe72)
"　さあ、着いたっ、着いたわよ～！　へ～、結構いい"
"　感じじゃないの。"
wait_page()

page()
narration(0x28)
"[MOD] Two lines that nobody speaks"
"begin at 0x28."
wait_page()
```

- `page()` empties the window. `speaks(name, voice)` writes the name as the first line and starts the voice.
- `narration(top)` starts a page nobody speaks. `top` is where its first line goes, in pixels: the scenes use `0x39` for one
  line, `0x28` for two and `0x17` for three.
- Each string is a line of the window. A line has room for 24 full-width characters, or 48 half-width ones, and the game
  breaks no line by itself.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.
- `wait_page()` waits for the player.

The module's other templates draw the scene: `background(picture)`, `full_picture(picture)`, `black_screen()` and
`white_screen()`, the characters (`character_left`, `character_middle`, `character_right`, and `clear_character_…`), and
`overlay(picture)`. Each shows with the next `fade_scene(time)`. `window(0x1)` lets the message window come with it, and
`window(0x0)` lets it go. The [module's source](../../../mods/bg2-base/oms/adv.oms) says what each one does.

## A scene of its own

The game inserts scenes into others, and a mod can do the same. [example.bg2-new-scene](../../../oms/examples/mods/example.bg2-new-scene/)
adds two pages in a script of its own, which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0xf50 {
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
at the same place in every one. Yours do not, and the next right click would run a wrong piece of the scene that called
it: the original stops there with 続行不可能なエラー. The engine does what the original does.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
has none of its own, so nothing in it runs one. When a mod of your stack has one, the link adds the call to `SYSTEM3.BIN`,
at the patch point `bg2.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after the scripts that fill the data tables (`ITINIT`,
  `AMINIT`, `EPINIT`, `CHINIT2` and `INIT2`) and before anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[0x12c].name`. The values a new game starts with come later: `FINIT`,
  `CHINIT` and `INIT` write them before the title.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 294 files with about 30,000 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "若い兵士"`). A
language package with the prologue's first lines and that name was checked and run in the engine (2026-12-26): its pages read
in English, and a long line breaks at the window's edge. Nothing larger has been tried on this game.

## Patch points

`bg2.boot.data_layered` is the one point so far, in `SYSTEM3.BIN`, with a place in both of its revisions
([reference](../../patch-point-reference-bg2.md)).

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), and `SAVE.DAT` and `RT.DAT` for what every play shares. They sit in the profile's `SAVE` folder. The
  original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **The mouse wheel does nothing**, as in the original. The Left and Right keys, and the two arrows at the window's lower right,
  page through the messages shown before.
- **What a save holds:** the integer globals below `0x27e2a`, the string globals below `0x387`, and the scripts that were
  running, by number. A table lies above those, so a startup script's change holds after a load
  ([戦女神2's data tables](../../bg2-data-tables.md), "What is saved").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC288` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. This install has no append catalog, so the first mod's is selector 1.

- **From source:** `tools/native_scratch.py --game bg2 --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game bg2 native start --exe build/games/bg2/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.bg2-prologue-line](../../../oms/examples/mods/example.bg2-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.bg2-new-scene](../../../oms/examples/mods/example.bg2-new-scene/): a scene of its own and a startup script that
  renames an item. The scene's second page shows the new name.
