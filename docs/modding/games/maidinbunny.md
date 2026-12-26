# Modding Maid in Bunny

めいどいんばに～-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#maid-in-bunny).

Script mods, new scripts and scenes, new pictures and sounds, and Lua mods all work for this game (modding level M3). Four
things in the guides do not, because its engine or its data has no place for them: "What this game leaves out" below lists
them. Its base mod, `maidinbunny-base`, carries the events, three helpers and the script toolchain. The generated page says which
level it is at.

The engine runs the whole game: it has every instruction the scripts use, plays the music, and saves and loads. It is the
first game of SYS3, the generation of Eushully's engine before SYS4. Its rooms and most of its scenes have been
compared with the original one by one, but it has not been played on both from the first page to the ending.

## Install and options

The install this guide was written against holds the engine `MAIN.EXE`, the catalog `Sys3ini.bin`, one archive (`DA.ALF`),
an image of the game's disc, and five loose scripts dated June 2000, a month after the archive: `da6_g01.BIN`,
`da6_g01t.BIN`, `daa_001.BIN`, `map_c03ae.BIN` and `map_d07c.BIN`. AGE opens a loose file named for a record before it
reads the record from the archive, and so does the port, so a loose script is the one that runs. The game has 1,537
scripts and no append catalog.

| Install | Options |
|---|---|
| めいどいんばに～ | `--game maidinbunny --game-root DIR` |

- **From source:** the conventional install is `games/maidinbunny/` beside the repository, so
  `--game-root ../games/maidinbunny` from `age-reimpl/`. The port is `.\run-godot.cmd -Game maidinbunny`, with `-Mod PATH` for a
  mod, and the driver `py -3.11 -X utf8 tools/drive.py --game maidinbunny port start --mod PATH`.
- `use maidinbunny.globals` names the cells by [the global reference](../../global-reference-maidinbunny.md); a cell it does
  not name is written by its address (`G[0xd99]`), as the decompiled scripts print it.
- The catalog names 38 files that neither the archive nor the folder has, 14 scripts among them. `call-script` of one of
  those fails, as it does on native AGE.

## Music

The game's music is the audio tracks of its disc, 2 to 17, and no file of the install. The engine reads no drive, real or
virtual. It looks beside the game, in the folder with the catalog, for one of these:

1. **Files ripped from the disc**, in a folder `CD`: `CD/Track02.wav` to `CD/Track17.wav`, or `.ogg`. The number is the track's on
   the disc, whose track 1 is data. Rip each track with the pause that follows it, because the original plays that too
   before it repeats the track.
2. **An image of the disc**: a `.ccd` with its `.img`, or a `.cue` with one `.bin`. A `.cue` that names a file per track is not
   read.

A ripped file goes before the image's track, so one track can be replaced by a file of your own. Without either form the
game runs without music. The engine's log has a line `[audio]` that says what was found, or what is missing.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVEA.DAT` to `SAVER.DAT` for the 18 places
  on the game's own page, and `SAVEX.DAT` for what every play shares (what has been seen, and the choices of the game's
  Option page). They sit in the profile's folder itself, not in a `SAVE` folder in it.
- **The original keeps its saves in the game's folder.** The launcher's Saves page copies them into a profile from there. To
  take a save the other way, copy the file by hand.
- **Saves carry the mod list** as in other games: `SAVEA.mods.toml` beside `SAVEA.DAT`. `SAVEX.DAT`, which every play shares,
  has none.
- **A save made in a room a mod added** needs the mod: without it the room's number opens nothing, and an error box follows.
- **The settings are in the menu bar**, as in the original: the screen, the message speed, the music and the sound effects,
  under 設定. The game has no 設定 window. The original writes them to the Windows registry. The engine writes `SYS3REG.INI`
  in the profile's folder, and leaves the registry alone.
- **The engine's own options** (the window's size, the language, the overlays) are behind ﾊﾞｰｼﾞｮﾝ情報 in the ﾍﾙﾌﾟ menu.
- **The game is played with the keyboard:** the arrows, Z to confirm, X to go back, C to skip and V for the menu. Its Option
  page can change them.
- **It stops while another program is in front**, as the original does.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which a new game starts with:

| Step | Value |
|---|---|
| Script | `S_001.BIN` |
| Page | The prologue's first page (エレナ: `　よし・・・・・と`, `　お掃除終わり`). |
| Site | `0xf59` |
| Fingerprint | `sha256:63b0846f73e171e7c6fa0504f238dc6f441af9f55453b8abca2470aa2daba0a9` |

A page of this game starts at the instruction that resets the text box. That instruction is the site to insert a page
before:

```text
oms 1
patch "S_001.BIN" fingerprint "sha256:63b0846f73e171e7c6fa0504f238dc6f441af9f55453b8abca2470aa2daba0a9"
use maidinbunny.adv

before site 0xf59 {
    page_lower_right()
    lower_right "エレナ"
    last_line(lower_right, "　[MOD] Hello from my mod.")
}
```

The finished mod is [example.maidinbunny-prologue-line](../../../oms/examples/mods/example.maidinbunny-prologue-line/). Its page
is the first on both targets (the original on the exported `S_001.BIN`, and the engine with `--mod`), and the game's own
first page follows it. The two targets' pages are the same in every pixel (the driver's
[prologue line](../../../tools/drive/scenarios/maidinbunny-prologue-line.steps) scenario, 2026-12-26).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A line stands in one of five boxes, and the word before a line names its box. Who speaks is text like any other line, so the
game has no list of speakers.

```text
page_lower_right()                          // empties the box
lower_right "エレナ"                         // the name, on the page's first line
lower_right "　さ、次はカル王子に"
last_line(lower_right, "　お茶をお持ちしなきゃ")   // the last line waits for the player

page_upper_wide()
upper_wide "　"                              // a page nobody speaks has an empty first line
last_line(upper_wide, "　　　　　　　南　『ハンスさんの家』")
```

| Box | Where | A line holds |
|---|---|---|
| `upper_left`, `lower_left` | the picture of who speaks is at its right | 17 full-width characters |
| `lower_right` | the picture is at its left | 17 |
| `upper_wide`, `lower_wide` | the whole width, with no picture | 24 |

- **A page has two to four lines**, the name's included. The game breaks no line by itself, and a line that is too long runs out
  of its box.
- **`page_<box>()` empties a box that is there.** To make one appear, draw it, then the picture of who speaks, and show it. "A
  scene of its own" has an example. The [module's source](../../../mods/maidinbunny-base/oms/adv.oms) says what each part does.
- **In S_001 the first box is there already** at the site above, with Elena beside it. At other places look at the lines before
  the page you insert at.

**Mind half-width letters if the mod is to run in the original.** That engine takes a text two bytes at a time, and one half-width
letter is one byte. Two rules keep a line right there:

1. An even number of half-width characters comes before each full-width one. Else the full-width one is torn in two.
2. The length in bytes is no three more than a multiple of four. Else a piece of an earlier text shows at the line's end.

A half-width space more puts either right. You need not count: `omp export` names each text of your mod that would go wrong. The
engine draws them all right.

## A scene of its own

[example.maidinbunny-signpost](../../../oms/examples/mods/example.maidinbunny-signpost/) puts a signpost into the first room, with a
picture and a scene of its own. It has two parts, and works the same in the original.

**The room's script gets a new end.** A room's script writes everything the room has each time Elena comes, so a mod's part goes
before its last `exit`. It adds an object, and names the scene in the cell in front of it:

```text
before site 0x16f {
    load_picture(asset "SIGN.AGF", 0xa)
    object[object_count].x = 9 * 40
    …
    object_count += 1
    room_cell[6 * 17 + 9].kind = 1                   // a wall: she cannot walk through the post
    room_cell[7 * 17 + 9].kind = 8                   // an event run in place
    room_cell[7 * 17 + 9].script = asset "SIGN"
}
```

**The scene** keeps the room behind its boxes and puts it back:

```text
script "SIGN"
use maidinbunny.adv

    field_scene()
    draw_upper_box()
    show_upper_box()
    page_upper_wide()
    upper_wide "　"
    last_line(upper_wide, "　　　　　　[OMS] This post is a mod's work.")
    page_upper_wide()
    end_field_scene()
    exit
```

- `field_scene()` lets the scene run once, and again only when she has moved. `end_field_scene()` takes the box away and loads her
  pictures again. Both are the frame of the game's own signposts (`MAP_F07E`).
- **Somebody speaks:** `take_box_away()`, then `load_picture(0xb, 0x6)` (Elena), `draw_lower_box()`, `large_picture_left(0x6)`,
  `show_lower_box()` and `page_lower_right()`. The example's second page is that.

### What a room is made of

[The game's data](../../maidinbunny-data-tables.md) has the whole of it. In short:

- **The grid** has 13 rows of 17 cells, 40 pixels each: cell = row × 17 + column. `room_cell[cell].kind` is 0 for free ground and
  1 for a wall. `.script` is the script of an event.
- **Kind 8 is an event in place.** The room stays as it is. **Kind 7 is an entrance:** its script sets the room to go to
  (`room_script_id`), Elena's place in it (`object[0].x`, `object[0].y`) and runs `FIELDEVS`. The room is built again after it.
- **Objects** are numbers 1 to `object_count - 1`, at most 99. Object 0 is Elena. Their pictures are in surfaces 9 to 13; look at which
  ones the room's script loads, and take a free one.
- **The exits at the edges** go to the rooms in `room_up`, `room_down`, `room_left` and `room_right`.

A patch changes one room. A mod for all rooms uses the point `maidinbunny.room.ready`.

### An event that opens the save page

The save page takes the keys for itself. An event of kind 8 that runs it (`run SAVE`) sets `G[0xead] = 1` after it, as the
game's save spots do (`DA1_I05S`). Then the field takes the keys back. Without the line the engine stops with the
error *"Depth が不正です"*.

## New files

- **It is a game with one file list** ([new scenes](../new-scenes.md), "Games with one file list"): AGE 0.87D reads
  `Sys3ini.bin` and no append catalogs. New scripts, pictures and sounds go after its 3,150 files, from number 3,150
  (`0xc4e`) on. The highest number is 65,535, because 15 of the game's scripts keep a script's number in 16 bits.
- **Nothing runs at boot.** A patch of one of the game's scripts has to run yours, such as one of `TITLE.BIN`'s entries.

## Patch points and events

`maidinbunny-base` declares six game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point of the same name
for a fragment. [The point reference](../../patch-point-reference-maidinbunny.md) says what holds at each.

| Event | Fields | When |
|---|---|---|
| `maidinbunny.game.started` | `room` (rw) | a new game's values are written and the prologue is over; the first room comes next |
| `maidinbunny.game.loaded` | `room` | a save's values are back; its room comes next |
| `maidinbunny.room.ready` | `room`, `index`, `objects` (rw) | a room is written, and nothing of it is drawn |
| `maidinbunny.entrance.taken` | `room`, `x`, `y` (all rw) | Elena is about to be moved: by an entrance, a scene or a lever |
| `maidinbunny.object.beaten` | `object`, `room` | an enemy is beaten or a pot broken, and what it leaves behind comes next |
| `maidinbunny.field.frame` | `room` | a frame of the field, about 30 times a second |

- **What a mod gives Elena at the start** belongs at `maidinbunny.game.started`.
- **A change to a room** belongs at `maidinbunny.room.ready`. An entrance builds its room twice, and the event comes each time. The room's
  script writes everything afresh before it, so make the same change each time, and count nothing there.
- **The exits at a room's edges** raise no `entrance.taken`. Change `room_up` and its like at `room.ready` instead.
- **A handler of `field.frame` runs all the time.** One that adds to a counter took 0.012 ms at the median and under 0.05 ms
  in 99 of 100 frames; a frame has 33 ms (2026-12-26). When something starts at a change, a watch on the cell costs nothing
  meanwhile ([the Lua guide](../lua.md), "Watches").

**The helpers** change the game as its own scripts do:

```lua
local game = require("maidinbunny-base")
game.give_item(10, 3)      -- three bombs; returns how many she has now
game.give_item(3)          -- the legendary broom
game.heal(2)               -- one carrot of the status bar
game.redraw()              -- the status bar and the room, after a change to the weapon or the chosen item
```

- `give_item(item, amount)` takes the item's number in the menu's order, 0 to 28
  ([the game's data](../../maidinbunny-data-tables.md), "Items"). Bombs and rags stop at what her bag and her bucket hold, and
  she has no rags without a bucket. Of any other item `amount` is its level.
- **Never set Elena's hit points to 0** (`object_hit_points[0]`). The game takes any object at 0 for beaten and clears it away,
  Elena too, and then stops at an error box. Only an enemy's own script starts the game over. Leave her 1.

All six were raised in a run of the port (the
[maidinbunny-base-events](../../../tools/drive/scenarios/port/maidinbunny-base-events.steps) scenario, 2026-12-26), and
`ModLuaLinkTests` checks that each has its place in the installed scripts.

## What this game leaves out

- **Data files.** The game keeps no data tables: an enemy's hit points are in the script of its room, and a price in the script of
  its shop. A patch changes either. What a room's script writes can be changed from Lua too, at `maidinbunny.room.ready`.
- **Startup scripts.** The engine calls nothing of a mod at the start.
- **`maid.state` and the events around a save.** A save holds the game's variables and no scene, so there is no moment that the
  engine could keep a mod's state for. `maidinbunny.game.loaded` tells of a load. Elena's items, her
  money and the story's flags are cells of the game, so what a mod changes there is in the save.
- **Translation by a language package.** The scripts draw the text into pictures themselves. An in-place edit of a scene's lines
  works, as any patch does.

## Exporting to the original

`OME-Tool omp export` writes the changed scripts and, for a mod with new files, a longer `SYS3INI.BIN` and one
`APPENDnn.ALF` per mod. Put them into a copy of the game, beside `MAIN.EXE`, over its `Sys3ini.bin`. Lua mods run in the port only.
Both script examples below have run in the original so.

- **From source:** `tools/native_scratch.py --game maidinbunny --name NAME --overlay FILE …` makes such a copy, and the driver
  starts it with `py -3.11 -X utf8 tools/drive.py --game maidinbunny native start --exe
  build/games/maidinbunny/native-scratch-NAME/MAIN.EXE`. The original needs the game's disc in a drive.

## Examples

- [example.maidinbunny-prologue-line](../../../oms/examples/mods/example.maidinbunny-prologue-line/): the first mod, a page before
  the prologue's first.
- [example.maidinbunny-signpost](../../../oms/examples/mods/example.maidinbunny-signpost/): a new object in the first room, with a
  picture and a scene of its own.
- [example.maidinbunny-event-log](../../../oms/examples/mods/example.maidinbunny-event-log/): a Lua mod that logs every event of
  `maidinbunny-base` with its fields, and gives Elena three bombs at the start of a game.

## Where the game's data is

For whoever wants to read the game: [Maid in Bunny's data](../../maidinbunny-data-tables.md) says how a room, its objects,
the items, the maps and the story flags are kept, and [the global reference](../../global-reference-maidinbunny.md) names the
cells. The game keeps no data tables of its own. What a room holds is written in the room's script, and the names of items and
places are pictures.

## Differences from the original

The port differs from the original engine on purpose in a few places: the letters' edges, what a skip shows, the pace of some
effects, half-width letters in a text, where the music comes from, where the settings are kept, how mods are loaded, and
some of the menus.
[The engine's reverse engineering](../../engine-re.md), "Where the port differs from 0.87D on purpose", lists each with the
reason.
