# めいどいんばに～ data (rooms, items, maps, story, saved state)

Canonical home for how めいどいんばに～ (Maid in Bunny, 0.87D, the first SYS3 game) keeps its data. Names for the
cells that are understood live in [`vm-map/globals-maidinbunny.toml`](../vm-map/globals-maidinbunny.toml) (generated →
[`global-reference-maidinbunny.md`](global-reference-maidinbunny.md)). Addresses below are integer globals, in hex.

**How far this goes (2026-12-25).** The game has no data tables in the sense of the SYS4 games, so there is no list
of `*INIT` scripts to lay out. What stands in their place is here: the shape every room script writes, the room's
objects and their flags, what Elena carries, the maps and what is remembered of each room, the story flags, and what
a save holds. All 1,537 scripts were read for which cells they write and read; 1,736 of the 1,946 cells they use have
a name in the registry. "What is not decoded" at the end lists the rest.

## Where the data is

SYS4 games write their records once, at boot, with a script per table (`ITINIT`, `CHINIT`), and the rest of the game
looks them up by id. This game does not. **The data is in the script that uses it**:

- a room's picture, walls, exits, enemies and events are constants in that room's own script, written again every
  time Elena enters;
- an item's price, limit and text are in the script of its shop or chest;
- an enemy's hit points and attack are in the script of the room it stands in, and its behaviour is in a `MOVE_*`
  script;
- names (items, places) are pictures: the menu's item texts are `SO_007`, the save places `SO_012`.

There are no string globals at all, and the game has no append. `INIT2` (`INIT` for the developers' own test start)
writes the start of a new game, about 130 instructions: three carrots, the uniform and the duster, every boss waiting.

| Scripts | How many | What they are |
|---|---|---|
| `MAP_<row><column>…` | 499 | the world's rooms and their events |
| `DA<n>_<row><column>…`, `DAA_…`, `DA_K0n…` | 672 | the dungeons' rooms and their events, and the doors and locks they share (`DA__…`) |
| `S_nnn`, `H_nnn` | 101 | scenes |
| `CA_…` | 9 | events of the castle town's houses |
| `MOVE_nnn` | 142 | what an enemy or a boss does each frame |
| `SGET…`, `ITEM_…` | 24 | buying something, and finding something |
| the rest | 90 | the field's own scripts, the menus, the title and the ending |

## The start

`SYSTEM3` is the first script: it sets up the text boxes and goes to `TITLE`. The title shows the opening (`OP`) and
offers a new game (`INIT2`, which plays the prologue), a load (`LOAD`), the options (`OPTION`) and the extras
(`EUSHULLY`: the pictures, the scenes, the music, the staff). `FIELD` runs from then on, until `GAMEOVER` goes back to
the title.

## The scripts of the field

`FIELD` is the game's loop: it reads the keys, moves Elena, runs each object's script, tests the hits, draws, and
calls one of the scripts below when something ends the frame's ordinary course.

| Script | What it does |
|---|---|
| `FIELDS` | loads the room's pictures, draws its background and marks the room on the map |
| `FIELDNT` | draws the room darkened at night |
| `FIELDEVU`, `FIELDEVD`, `FIELDEVL`, `FIELDEVR` | go to the room above, below, left or right: clear the objects, call the neighbour's script and scroll |
| `FIELDEVS` | moves Elena to another room with a fade; the 273 scripts that run it set the room (`0x0`) and her place (`0x2d5`, `0x339`) first. A lever builds its own room again with it |
| `FIELDEVE`, `FIELDEVA`, `FIELDEVK`, `FIELDEVN` | run an event and build the room again after it: from a cell, on entering, after the last enemy, and after an object's death |
| `FIELDEVC` | left over: goes through an entrance cell of kind 6, which no room has |
| `CHECKEN` | leaves out the enemies beaten a moment ago |
| `RTN`, `RTNB` | put the field's pictures back after a scene |
| `ROOMIN`, `ROOMINU`, `AUTOMO…` | walk Elena without the player |
| `DRAWSUB`, `SHSTATE` | redraw the objects, and the status bar |

A room's own scripts are named after it with a letter behind: `I` and `N` an entrance and the way back, `C` a
trigger that starts a scene, `E` an event, `T` a door, a torch or a plate, `V` a lever, `W` a wall that a bomb opens,
`M` a switch she strikes, `L` a script that runs every frame, `S` a save point. `A`, `B`, `D`, `X` and `Z` are other
forms of the room itself (another floor, or the room after something changed). The letters are a habit, not a rule:
`MAP_E17S` is a switch.

The dungeons share the doors that take a key (`DA__DRL`, `DA__DRU`) and the walls that a bomb opens (`DA__BMD`,
`DA__BMU`…). `EN_DEL`, the death script of most enemies and pots that stay gone, marks its object as taken.

## A room

Each room script writes all of this (`room_*` in the registry):

| Cell | What |
|---|---|
| `0x0` | the room's own script id |
| `0x1`, `0x2` | the background picture, and the picture drawn over everything (0 for none) |
| `0x4`, 221 cells | the grid: 13 rows of 17 cells, 40 pixels each |
| `0xfe`, `0xff`, `0x100`, `0x101` | the rooms above, below, to the left and to the right, as script ids |
| `0x102`, 221 cells | the script of each entrance or event cell, at the same place as in the grid |
| `0x4ca` | how many objects the room has, Elena included |
| `0xd84` | the room's index on its map |

**The grid's values**: 0 free, 1 wall, 2 to 5 an exit (down, left, up, right), taken only while Elena faces that way;
7 an entrance, or an event that builds the room again; 8 an event run in place. Two cells are special. A 7 or an 8 in cell
(0, 0) runs its event as the room is entered. Cell (16, 0) is a timed room's alarm: its `L` script writes 0 there
when the time is up, and `FIELD` then runs the script at the same place of `0x102`.

**Entrances.** A cell of kind 7 runs its script through `FIELDEVE`, and 145 of the 146 scripts at such cells are entrances:
they set the room, Elena's place and the music, and run `FIELDEVS`. So the next room's script runs twice, in `FIELDEVS` and
again in `FIELDEVE`. A 6 would be an entrance of an older form, whose cell names the room itself and, in its high word, a
place in a table at `0x1fe` (`FIELDEVC`). No script writes a 6 or fills that table, and `FIELDEVC` would never come out
again: the loop that draws the objects does not count (`@0x1f3`).

An event that moves Elena into a room sets `0x9fd` while it does (`room_events_off`): 245 room scripts read it and
then leave their entrance cells free, so that arriving does not start the event again.

## File numbers

A script names a file, its own kind included, by its number in `Sys3ini.bin`: 0 to 3,149. How large a number may be matters
to mods, whose files go behind the game's (the profile's `highestFileNumber`). All 1,537 scripts were read for this on
2026-12-26:

- **A script's number is cut to 16 bits wherever a flag shares its cell.** The high word of a cell's script (`0x102`) is for
  the entrances of kind 6, which no room has; that of a death script (`0x84f`, `0x8b3`) is the flag `0x10000`. So 15
  scripts keep the low word of such a cell and run it: `FIELD`, `FIELDEVA`, `FIELDEVC`, `FIELDEVD`, `FIELDEVE`, `FIELDEVK`, `FIELDEVL`, `FIELDEVN`,
  `FIELDEVR`, `FIELDEVS`, `FIELDEVU`, `DA1_G05E`, `S_002`, `S_003` and `TOUKA`. `FIELDEVC` cuts the room itself (`0x0`) in
  the same way. **65,535 is therefore the highest number that works everywhere.**
- **A picture's number is never cut.** `load_picture` takes a cell at 311 of its 7,073 places, always whole: `0x1`, `0x2`,
  `0xa06` to `0xa0a`, `0xda4`, `0xe09`, `0xe0a`, `0x1714` and `0x1715`. The scripts write constants there, up to 3,149, or a
  copy (`MAP_C03N` keeps `0xe09` in `0x1ccd` for a while).
- **A sound's number is always a constant**, at each of the 510 places that load one, and so is that of a script loaded into a
  slot, at 1,521 places. The slots' own numbers (`0x4cb`) are not file numbers.
- **A save holds such numbers:** the room (`0x0`), its entrances and the death scripts are in the bank.

## The room's objects

Object 0 is Elena; the others are enemies, things to pick up or push, doors, and scenery. The object table is a set
of parallel arrays of 100 (`object` in the registry), which the room's script fills and `FIELD` and the objects'
own scripts change:

| Array | What |
|---|---|
| `0x2d5`, `0x339` | x and y, in pixels |
| `0x39d`, `0x401`, `0x465` | the frame's x and y in its picture, and the surface it is drawn from (0 draws nothing) |
| `0x4cb` | script slots: the low word is called each frame or on contact, the high word instead of it while flag 0x8 is set |
| `0x52f`, `0x593` | the frame's width and height |
| `0x5f7`, four an object | the part that touches others: left, right, top, bottom |
| `0x787`, `0x7eb` | attack and hit points |
| `0x84f` | the script run at its death; with bit 0x10000, through `FIELDEVN` |
| `0x8b4` | flags, below |
| `0x918`, `0x1393`, `0x13f7` | frame counters of its own script |
| `0xa47` | the blinking after a hit; the high word keeps the surface to put back |
| `0xda5`, `0xe0c` | the drawing order, and how far below its y the object stands |

`0x8b3` is the script run once every enemy of the room is beaten (with bit 0x10000, through `FIELDEVK`).

### The flags

| Bits | What |
|---|---|
| 0x1 | cannot be hit, or beaten |
| 0x2 | is not knocked back |
| 0x3 | reacts to the weapon: a hit calls its script |
| 0x4 | held or pushed |
| 0x5 | picked up by touching it |
| 0x8 | runs the second script slot (what a beaten enemy leaves behind) |
| 0xf0 | what it is immune to; 0x40 leaves only the bomb |
| 0x100 | the overlay picture is not drawn over it again |
| 0x400 | part of a mechanism; a lever hides or shows every object with it |
| 0x800 | is hit without a sound |
| 0x1000 | a bomb hurts it |
| 0x4000 | Elena jumps; on the alarm of a timed room, the time is up |
| 0x8000 | Elena pushes |
| 0x10000 to 0x80000 | the way it moves: down, left, up, right |
| 0x200000 | its script runs each frame, not on contact |
| 0x800000, 0x1000000 | an item is in motion; an item is in use |
| 0x2000000 to 0x10000000 | knocked back: down, left, up, right |
| 0x20000000 | Elena attacks |
| 0x40000000 | cannot be hurt while it blinks |

## What Elena has

Hit points count half carrots: the status bar draws one carrot for two. She starts with 6 of 6. `0xd8d` is the most
she can have, and each big carrot she finds (`ITEM_017`) and one prize of the casino add 1 to it. An enemy's attack is
divided by her defence (`0xe0b`).

| Weapon (`0xd8b`) | Attack | | Clothes (`0xd92`) | Defence |
|---|---|---|---|---|
| 0 はたき (duster) | 1 | | 0 メイド服 (maid uniform) | 1 |
| 1 ほうき (broom) | 2 | | 1 ウェディングドレス (wedding dress) | 2 |
| 2 デッキブラシ (deck brush) | 4 | | 2 月のメイド服 (moon maid uniform) | 4 |
| 3 伝説のほうき (legendary broom) | 8 | | 3 エウシュリテルパ | 8 |
| 4 ピコピコハンマー (squeaky hammer) | 4 | | 4 古代の制服 (ancient uniform) | 6 |

### Items

`0xa0b` holds one cell for each of 30 items (`item_levels`); the last is written and never read for itself. Its order
is the order of the menu's texts, whose rows 31 to 41 are the higher levels.

| Item | Cell | What the cell holds |
|---|---|---|
| 0 to 4 | `0xa0b`–`0xa0f` | the weapons, in the order above |
| 5 to 9 | `0xa10`–`0xa14` | the clothes, in the order above |
| 10 爆弾 (bombs) | `0xa15` | a count, −1 before she has any; at most 4, 8 or 16 by item 17 |
| 11 ぞうきん (rags) | `0xa16` | a count, −1 before she has a bucket (`SGET15` makes it 0); at most 10, 20 or 50 by item 15 |
| 12 まぼろしの笛 (phantom flute) | `0xa17` | 1 |
| 13 マジックハンド (magic hand) | `0xa18` | 1 |
| 14 キャロットケーキ (carrot cake) | `0xa19` | 1 |
| 15 バケツ (bucket) | `0xa1a` | 1 小さい (small), 2 大きな (large), 3 魔法の (magic) |
| 16 緑の鍵 (green key) | `0xa1b` | 1 |
| 17 bag | `0xa1c` | 1 ポシェット (pouch), 2 リュックサック (rucksack) |
| 18 ココル | `0xa1d` | 1 |
| 19 魔法の手袋 (magic gloves) | `0xa1e` | 1 |
| 20 カメの甲羅 (turtle shell) | `0xa1f` | 1 |
| 21 うさぎの靴 (rabbit shoes) | `0xa20` | 1; she can jump |
| 22 ガラスのビン (glass bottle) | `0xa21` | 1 empty, 2 飲み薬 (medicine), 3 壊れた (broken) |
| 23 farm's errand | `0xa22` | 1 野菜 (vegetables), 2 花の種 (seeds), 3 聖水 (holy water), 4 きれいな花 (flower) |
| 24 通行証 (pass) | `0xa23` | 1 |
| 25 リベンジカード (revenge card) | `0xa24` | 1 |
| 26 blacksmith's errand | `0xa25` | 1 砥石 (whetstone), 2 ハトのメダル (dove medal), 3 城の鍵 (castle key) |
| 27 表彰状 (certificate) | `0xa26` | 1 |
| 28 Ｈ券 | `0xa27` | 1, 2 打止め (none left) |

Items 10 to 14 are the ones the second button uses; `0xd8c` is the one chosen, counted from item 10. ルドラ (money)
is `0xd89`, at most 999, and keys are `0xd8a`, at most 9.

**Jewels**: `0xe70`, five kinds by seven colours, 1 for each found. The fifth jewel of a colour also sets that colour
in `0x1d69`.

**ミーナ**: between `S_030` and `S_035` the player plays ミーナ (`0x1307`). `S_030` puts Elena's items, weapon and
pictures aside (`0x1308`–`0x1325`, `0x1344`–`0x1348`) and `S_035` gives them back.

## The maps

| Map | Rooms | Visited | Taken |
|---|---|---|---|
| the world | 9 rows (A to I) of 17 | `0x1abc` | `0xf79` |
| nine dungeons, `DA1` to `DA9` | 9 rows (A to I) of 9 each | `0xaab` + 81 a dungeon | `0x1012` + 81 a dungeon |
| `DAA`, 古代の迷宮 | 21 floors of one room | `0x15a8` | `0x15f9` |

**Visited** is 1 for a room Elena was in; the menu's map draws those, once the dungeon's map is found (`0x135f` + the
dungeon). **Taken** is a word a room: bit n is object n, set when it is picked up or broken for good, and the room's
script leaves that object out the next time.

A room's index is `row × width + column − 1`, and one index serves the map, the visited flag and the taken word. A
check of all 620 room scripts finds it true with these exceptions:

- `DA1_G05A` keeps its taken word at index 85 where its index is 58. An 81-room dungeon has no room 85: the word is
  the one of the next dungeon's fifth room, `DA2_A05`. It looks like a slip of the game's, and it does no harm: `DA2_A05` never
  reads its word.
- `DA1_C05` and `DA1_F05` name no taken word.
- Rooms that stand in for another one use that one's index: `MAP_D05X`, `MAP_D15Z`, `DA8_BOSS`, `DA8_BOSS2`, and `DA_K01`
  to `DA_K04`, the turtle's shell that エドモンド has her polish, all at his place in the world, room A13.

**The dungeons**, by their names on the save screen: `DA1` にょんにょんの巣, `DA2` 森の迷宮, `DA3` 遺跡の迷宮, `DA4`
フェイスの館, `DA5` 竜の山, `DA6` 火山の迷宮, `DA7` 城への抜け道, `DA8` the castle, `DA9` 遺跡地下.

**Beaten enemies** come back, but not at once: `CHECKEN` remembers the last two rooms (`0xf76`) and which of their
objects were beaten (`0xeae`, two lists of 100).

**Night** is `0x1380`. Outdoors the pictures are darkened; indoors `0x1d68` keeps it for the way out.

## Story

The game has no scene table. A scene is due when its flag is set: `0x97d` + n is scene `S_004` + n, up to `S_072`
(`scene_due`). The scene before sets it, a trigger in a room tests it and calls the scene, and the scene clears it.
The scenes with a letter behind have flags of their own among `0x9c2`–`0x9cd`.

| Cells | What |
|---|---|
| `0x9d0`–`0x9e1` | walls blown up (`0x9d5` is `DA1_G05E`'s, no wall) |
| `0x9e3`–`0x9f0` | doors, switches and levers of the first dungeons |
| `0x9f4`–`0x9fc` | the bosses still to beat: 1 at the start, but for the fifth, which `S_039` sets |
| `0xd93`–`0xd96` | the four dungeons' orbs (`S_013`, `S_019B`, `S_035A`, `S_045A`) |
| `0x12fa`–`0x12fd` | the warps those scenes open |

Later rooms keep their cells wherever the next free address was, so the flags of the second half of the game lie
scattered between `0x1351` and `0x1d7b`. The registry names each after the script that sets it (`da2_e07v_done`).

**Timed rooms.** Ten rooms have a block puzzle with a clock: a cell for "solved", nine for where the blocks stand, and
the frames left, 2,700 at the start (90 seconds). Three rooms of the turtle's shell have "solved" and a clock of 450
frames alone.

## What is saved

A save holds each bank whole, so everything above is in it, the room's objects included. Loading puts the bank back
and `FIELD` rebuilds the room from its script id. `0x1305` names the save place: a row of the picture `SO_012`, which
the save point's script sets.

| Row | Place | Row | Place |
|---|---|---|---|
| 0 | 西の森付近 | 12 | 城への抜け道 |
| 1 | 東の森付近 | 13 | 古代の迷宮 |
| 2 | 城下町の民家 | 14 | 森の迷宮/宝玉の部屋 |
| 3 | 山岳入り口付近 | 15 | 遺跡の迷宮/宝玉の部屋 |
| 4 | 公爵の館付近 | 16 | フェイスの館/大広間 |
| 5 | メイド達の部屋 | 17 | フェイスの館/宝玉の部屋 |
| 6 | にょんにょんの巣 | 18 | 竜の山/8合目 |
| 7 | 森の迷宮 | 19 | 火山の迷宮/宝玉の間 |
| 8 | 遺跡の迷宮 | 20 | 城への抜け道/出口 |
| 9 | フェイスの館 | 21 | 謁見の間 |
| 10 | 竜の山 | 22 | 遺跡地下 |
| 11 | 火山の迷宮 | 23 | メイド長の部屋 |

**`SAVEX.DAT`** holds what is kept across saves. It is a save file of its own: the scripts swap the bank for a second
one, load the file, copy what they want and swap back (the ops are in [`engine-re.md`](engine-re.md), "ARCGameEngine
0.87D"). It keeps the last slot used (`0x22b`), the keys (`0x159f`–`0x15a6`), the frame interval (`0x15a7`, 33 ms),
the joystick buttons (`0x1cd3`–`0x1cd6`), the event pictures seen (`0x1d04` on) and whether the opening was shown
(`0x1d82`).

`0x134d` is a test switch nothing sets: at 1, each room change would write `SAVER.DAT`.

## Tooling

From `age-reimpl/`, with `--game maidinbunny` ([`tools-reference.md`](tools-reference.md)):

- every script's disassembly: `extract_phase2.py`, in `build/games/maidinbunny/disasm/`;
- the names: `globals_build.py --game maidinbunny --build`;
- which script uses what: [`script-index-maidinbunny.json`](script-index-maidinbunny.json) (`Ome.Cli script-index`).

`init_image.py`, `init_layout.py` and `extract_init.py` do not apply: there are no table scripts to run.

## What is not decoded

- The actor records of the cutscene walks (`0x230`–`0x2ce`) are read for the first actor only.
- About 100 cells of single rooms and puzzles, most from `0x1351` on: the cells `DA5_B02` and `DA6_G07` write, the
  casino's rooms of `MAP_C03`, and the farm of `MAP_C08`.
- The `MOVE_*` scripts were sampled, not read one by one.
