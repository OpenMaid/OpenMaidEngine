# Modding Minefukaki Se ni Tayutau Uta

峰深き瀬にたゆたう唄-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minefukaki-se-ni-tayutau-uta).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `tayuuta-base`, carries the script toolchain, twenty game events, five helpers and the data kind `tayuuta.tables`.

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
the link stops and says so. The named [patch points](#patch-points-and-events) have their place in both. The first mod below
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

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `tayuuta-base` accepts
the kind `tayuuta.tables`. This one changes an enemy, an item, a member's start and what the first floor holds; the comments
give the game's own values:

```toml
# data/change.toml; the manifest names it with [[data]] kind = "tayuuta.tables", file = "change.toml"
[unit.121]                              # 鉱泉ねずみ・１匹
experience = 5                          # 2

[item.1]                                # 治癒の水: a value for each rank
price.1 = 10                            # 15

[member.1]                              # フィーノ, as a new game starts
max_hp = 760                            # 380: 38 HP, since it counts in tenths

[encounter_table.1.group.10]            # a group the first floor's list leaves empty
weights.0 = 30
units.0 = 121
counts.0 = 3
```

A fragment can read and write the same tables (`use tayuuta.globals`, `unit[121].experience = 5`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-tayuuta.md), "Tables", and what they
hold is in [峰深き瀬にたゆたう唄's data tables](../../tayuuta-data-tables.md).

| In the file | Records | Written at |
|---|---|---|
| `item`, `skill`, `ailment` | the items, with a value for each rank, the skills and the ailments | `tayuuta.data.layered` |
| `unit`, `routine` | the members' and the enemies' units, and the steps an enemy goes by | `tayuuta.data.layered` |
| `floor`, `terrain_type`, `object_type`, `animation` | the floors, what they are made of, and the battle animations | `tayuuta.data.layered` |
| `character_book`, `treasure`, `term`, `gallery`, `option` | the books, the gallery and the help lines of the options | `tayuuta.data.layered` |
| `member` | the five members as a new game starts with them | `tayuuta.start.written` |
| `encounter_table.<list>.group` | the twelve groups of enemies in a floor's list | `tayuuta.encounters.filled` |
| `loot_list.<list>.entry` | the twelve lines of a list of found things | `tayuuta.loot.filled` |
| `animation_shown.<animation>.clip` | the five layers of an animation, by its id × 6 + the rank | `tayuuta.animation.filled` |

- **Which list a floor uses** is in its record: `floor.1` has `encounter_table` 1 and `loot_table` 1. A list with all its lines
  in use takes a new one only in the place of another.
- **Values in tenths.** A member's and a unit's values, and what they grow by, are ten times what the pages show.
- **Not in a file:** the enemies of a floor (`combatant`), which are made as it is entered. Change them from Lua, at
  `tayuuta.enemy.made`.
- **What an old save keeps.** What is written at `tayuuta.data.layered` and the lists are in no save, so an edit reaches old saves
  too. `member` is the start of a new play only. A floor saved in the middle keeps the enemies it had.
- **What a skill, an ailment or a class does** beyond its numbers is in the game's scripts (`CALCDMG`, `CALCILL`, `BTL`,
  `CCINIT`). So a new skill or ailment does nothing until a fragment or a Lua mod says what.

## A new enemy

[example.tayuuta-new-enemy](../../../oms/examples/mods/example.tayuuta-new-enemy/) adds 苔むした鉱泉ねずみ to the first floor with a
data file.

1. **Take a free id.** 113 to 120 and 137 to 140 have no record.
2. **Write its record**, `[unit.137]`. Start from the values of a unit like it. `picture` and `sprite_form` are its figure,
   `animations.0` the animation of its attack and `items.0` what it attacks with, an item too. A value is `…_base`, and
   `…_growth` more for each level. The floor sets the level (`floor[…].level`), within `lowest_level` and `highest_level`.
3. **Say how it acts:** `routines.0` to `routines.5`, a routine for each difficulty from VeryEasy to Expert. Name routines of the game,
   or write your own as `[routine.<id>]`. `skills.<place>` are the skills those routines may use.
4. **Say what it leaves:** `items.3` to `items.7` with `item_chances`, the chance in percent that it carries the thing. What it
   carries it always leaves. The floor draws the rank (`floor[…].item_rank_weights`).
5. **Put it on a floor:** a group of the floor's list, `[encounter_table.1.group.11]`. `weights.0` is how often the group is
   drawn against the others, `units` and `counts` who is in it, sixteen at most in all. `formation` is where they stand: 0
   anywhere, 1 not next to the party, 2 at least four steps away, 3 and 4 the same two, but close together.

`book_order` gives it a place in the book of enemies, which shows it once the party has met it.

## A new item

The same example adds 苔の薬水, which the new enemy leaves.

1. **Take a free id:** 24, 25, 40 and 112 to 199 have no record.
2. **Write a value for each rank from 1 to 5** (`price = { 1 = 40, 2 = 80, … }`). A rank without an `icon` does not exist: the
   helpers give none of it. `texts` has three lines for each rank, at rank × 3, + 1 and + 2.
3. **Bring it into the game**, as you like: something an enemy carries, as above; a line of a floor's found things
   (`[loot_list.1.entry.5]` with `kind = 1` and the item as `value`); a shop, from Lua, since the game works out its goods in a
   script each time the page opens:

   ```lua
   local game = require("tayuuta-base")
   function on_shop(event)                      -- a hook on tayuuta.shop.stocked
     if event.shop == 4 then game.sell_item(40, 1) end
   end
   ```

The shops are 1 weapons, 2 armor and 3 accessories, all in the workshop, and 4 アークパリス教会堂. A save names items and enemies
by number. Without the mod those numbers have an empty record: no name and no effect.

## Patch points and events

`tayuuta-base` declares twenty game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place
for a fragment, in both revisions of the scripts that update 1.01 changed. [The point
reference](../../patch-point-reference-tayuuta.md) says what holds at each. All have the point's name but the first, whose point is
`tayuuta.boot.data_layered`.

| Event | Fields | When |
|---|---|---|
| `tayuuta.data.layered` | none | the tables are written, at each start of the game and each load |
| `tayuuta.start.written` | none | the members' values for a new game are written, before each title |
| `tayuuta.game.started` | `difficulty`, `section` | a play begins, before its first scene |
| `tayuuta.scene.chosen` | `moment`, `place`, `section` (rw), `mode` (rw), `leaves` (rw) | the game has looked for the scene that comes next |
| `tayuuta.encounters.filled` | `floor`, `table` | a floor's list of enemy groups is there |
| `tayuuta.loot.filled` | `list` | a list of found things is there |
| `tayuuta.floor.entered` | `floor`, `screen_x`, `screen_y` | a floor is there, with its map, objects and enemies |
| `tayuuta.enemy.made` | `combatant`, `unit`, `level` | an enemy is made of its unit |
| `tayuuta.screen.entered` | `floor`, `screen_x`, `screen_y`, `since` | the party has come to another screen, and whether enemies wait there is settled |
| `tayuuta.battle.began` | `floor`, `member`, `enemies` | a battle begins |
| `tayuuta.battle.round_done` | `member`, `countdown` | a round of a battle is over, and the battle goes on |
| `tayuuta.enemy.decided` | `combatant`, `routine`, `action` (rw), `value` (rw), `skill_slot` (rw) | an enemy has chosen what to do in the round |
| `tayuuta.damage.calculated` | `attacker`, `target`, `skill_slot`, `damage` (rw), `result` (rw) | one attack on one target is reckoned |
| `tayuuta.enemy.defeated` | `combatant`, `unit`, `level` | an enemy falls |
| `tayuuta.battle.done` | `result`, `floor` | a battle is over, and the page with the experience comes next |
| `tayuuta.animation.filled` | `animation` | an animation is about to play |
| `tayuuta.item.added` | `item`, `rank`, `count`, `place` | items went into the bag or out of it |
| `tayuuta.time.passed` | `minute`, `in_dungeon` | time has passed |
| `tayuuta.day.passed` | `money` (rw) | a new day begins, and the lodging is paid |
| `tayuuta.shop.stocked` | `shop`, `count` | a shop's goods are settled, and its page opens |

**What the numbers mean:** a `member` is 1 フィーノ to 5 フォーチェラ. A `combatant` is 1 for the member who fights, 2 to 99 for a
fixed floor's enemies, 100 to 419 for one that joins a battle and 420 to 499 for a group met on the way; `attacker` 0 is a trap,
a chest or an item. A `skill_slot` is 1 to 5, or 0 for the weapon. `result` of a battle is 1 won, 2 fled, 3 lost or flown home,
and 4 when its rounds ran out.

- **A load** raises `tayuuta.data.layered`. A save made in the dungeon raises `encounters.filled`, `loot.filled` and
  `floor.entered` at its load too, with the enemies as they were saved, so a change that adds to a value would add again there.
  `enemy.made` comes once for each enemy, so change them in that one.
- **Some come very often:** `scene.chosen` on each screen without enemies, and twelve times in a row with `moment` 0 when the town
  asks what waits at each of its places; `enemy.made` for every enemy of a fixed floor as it is entered; `enemy.decided`,
  `damage.calculated` and `animation.filled` many times in a battle; `time.passed` with each new screen. So look at the fields
  first.
- **To start a scene** where the game has none, write `section`, `mode` 1 and `leaves` 1 in `tayuuta.scene.chosen`.
- **To change what an enemy does,** write `action` in `tayuuta.enemy.decided`: 5 attacks the cell in `value`, 9 uses the thing at
  the place `value` of what it carries, and 0 does neither, so that it only walks. A cell is the screen's, column × 65536 + row, and
  nobody asks again whether it is in reach.
- **What you give at the start** belongs into the store: at `tayuuta.game.started` nobody has joined yet, so the party can carry
  nothing.

**The helpers** change the game as it does itself:

```lua
local game = require("tayuuta-base")
game.give_item(1, 1, 3)         -- three 治癒の水 of rank 1 into the bag; returns how many went in. Takes them away with a number below 0
game.store_item(47, 1, 1)       -- one of item 47 into the store at home; returns how many went in
game.sell_item(40, 1)           -- in a handler of tayuuta.shop.stocked: the shop has item 40 at rank 1, too
game.raise_value(1, 1, 50)      -- フィーノ's HP go up by 50 for good; 2 MP, 3 SP, 4 to 19 the values of the attacks
game.learn_skill(3)             -- the member it belongs to learns skill 3
```

- `give_item` puts in only what fits: the bag has 100 places, and the party carries a certain weight. The game asks the player what
  to leave behind instead. It takes away nothing that a member wears, and it does not raise `tayuuta.item.added`.
- The store has 500 places and no weight.
- `raise_value` runs `ADDPARA` and `learn_skill` `OPENSKILL`, as the story does.

All twenty were raised in a run of the port (the
[tayuuta-base-events](../../../tools/drive/scenarios/port/tayuuta-base-events.steps) scenario, 2026-12-27), with a data file, a
battle, a save in the dungeon and its load, a purchase and a night. `ModLuaLinkTests` checks that each has its place in the
installed scripts and in the archives' own.

## A test start

[example.tayuuta-test-start](../../../oms/examples/mods/example.tayuuta-test-start/) turns the title's Quit into a start on the first
floor, without the prologue. The page of settings comes up as ever, with the difficulty. The party has all five members, 10,000
ブロール and some medicine. It works in the original too: exported, it opens the same floor there (the
[tayuuta-test-start](../../../tools/drive/scenarios/tayuuta-test-start.steps) scenario, 2026-12-27).

The driver's console can send the game on from there, with a mod in the stack that requires `tayuuta-base`. This one takes the
party home, to the town's map:

```lua
local g = maid.names.g
g.system_mode, g.in_dungeon, g.page_left = 2, 0, 1
```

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
- [example.tayuuta-new-enemy](../../../oms/examples/mods/example.tayuuta-new-enemy/): a new enemy on the first floor and the
  medicine it leaves, by a data file, and from Lua the medicine in a shop.
- [example.tayuuta-event-log](../../../oms/examples/mods/example.tayuuta-event-log/): a Lua mod that logs the events of
  `tayuuta-base` with their fields, and puts four things into the store when a play begins.
- [example.tayuuta-test-start](../../../oms/examples/mods/example.tayuuta-test-start/): the test start above.
