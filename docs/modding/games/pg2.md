# Modding Genrin no Kishougun 2

幻燐の姫将軍2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#genrin-no-kishougun-2).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base mod,
`pg2-base`, carries the script toolchain, the events, the helpers and the data kind. The generated page says which level it is at.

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

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `pg2-base` accepts
the kind `pg2.tables`. This one makes 治癒の水・小 cost less; the comment gives the game's own value:

```toml
# data/prices.toml; the manifest names it with [[data]] kind = "pg2.tables", file = "prices.toml"
[item.100]
buy_price = 50                          # 100
```

A fragment can read and write the same tables (`use pg2.globals`, `item[100].buy_price = 50`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-pg2.md), "Tables", and what they
hold is in [幻燐の姫将軍2's data tables](../../pg2-data-tables.md).

| In the file | Records | Written at |
|---|---|---|
| `item`, `ability`, `element` | items, equipment, magic and techniques in one id space; the abilities with their five levels; the elements | `pg2.data.layered` |
| `enemy` | the enemies | `pg2.data.layered` |
| `terrain`, `place`, `rare_find_shop` | the kinds of ground; the world map's places; the two shops' rare finds | `pg2.data.layered` |
| `field.<map>.unit`, `field.<map>.event`, `field.<map>.terrain` | who stands on a map and what each does, what starts the map's events, and the battle pictures of its ground, by `map_id` (0 to 69) | `pg2.map.loaded` |
| `shop.<shop>.page` | what a shop sells: pages 0 to 4 with `items.0` to `items.15`, and the story flag each row waits for. Shop 0 is ラギールの店 and 1 is 秘密の店 | `pg2.shop.loaded` |
| `material.<item>.fusion` | what an item becomes with a fusion material, by the material's item id (164 to 195) | `pg2.fusion.loaded` |

- **The last three rows of the table** are written by the game each time it needs them. The edit is made again each time, after
  the game's own writes.
- **A map's part reaches maps begun after it.** A save made on a map holds the whole map, so a load goes on with the units as they
  were built, with the mod or without it.
- **Not in a file:** what a save holds (`character`, `unit`), since a load would bring the old value back. The link refuses
  them and names the line. Change them from Lua.

**What an old save keeps.** The boot's tables are in no save, so an edit reaches old saves too. A character's own values are in the
save, and so are those of the units of a map that has begun.

## A new item

[example.pg2-new-item](../../../oms/examples/mods/example.pg2-new-item/) adds 治癒の水・極上, which heals 80 HP, with a data
file and one fragment.

1. **Take a free id.** The id says what the item is. Free among the things a unit carries and uses are 196 to 199; among weapons and
   armor 296 to 299 and 364 to 399, and among accessories 496 to 499.
2. **Write its record**, `[item.196]`. Start from the values of an item like it. `icon` is its picture in the lists, and `text.0` to
   `text.3` are the four lines that describe it, up to 11 full-width characters each.
3. **Bring it into the game:** into a shop, as a fusion's result, into an enemy's bag (`field.<map>.unit.<unit>.bags.0`), as
   something to steal (`enemy.<id>.steal_items`), or with `give_item` from Lua. A fusion costs half of what its result costs in
   a shop, and 500 at least.
4. **Give it an animation**, if it is used on the map. `MAPANIME` plays one by the item's id and has none for yours. A fragment at
   `pg2.map.before_item_animation` lends it that of an item that works alike:

   ```text
   before site pg2.map.before_item_animation {
       if map_animation_item == 196 {
           map_animation_item = 102
       }
   }
   ```

A save names the item by its number. Without the mod that number has an empty record: no name, and nothing it can be used for.
The Room's list of items (`ITMODE`) ends at 195, so it does not show the new one.

## Patch points and events

`pg2-base` declares thirteen game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place
for a fragment. [The point reference](../../patch-point-reference-pg2.md) says what holds at each.

| Event | Fields | When | Point |
|---|---|---|---|
| `pg2.data.layered` | none | the tables are written, at each start of the game and each load | `pg2.boot.data_layered` |
| `pg2.characters.written` | none | the values the characters start with are written | the same name |
| `pg2.start.written` | none | the values a first new game starts with are written, each time before the title shows | the same name |
| `pg2.game.started` | none | a play begins, before the prologue's first picture | the same name |
| `pg2.map.loaded` | `map` | a map is written, and its units are not built yet | `pg2.map.after_loader` |
| `pg2.unit.built` | `unit`, `enemy` | an enemy's unit has its values | `pg2.unit.after_build` |
| `pg2.round.started` | `map`, `round` | a round after the first begins, and who comes with it is there | `pg2.round.after_arrivals` |
| `pg2.attack.prepared` | `attacker`, `defender`, `hit`, `answer_hit`, `critical`, `answer_critical` (the four rw) | what a blow would do is worked out, and nothing is rolled | `pg2.attack.after_setup` |
| `pg2.attack.done` | `attacker`, `defender`, `dealt` | a blow with its answer, or an aid, is over. Nothing comes for an item used out of the bag | the same name |
| `pg2.map.won` | `map`, `round` | a map is won, and nothing is shown yet | the same name |
| `pg2.week.passed` | `week`, `money` (rw) | a week has passed on the world map | the same name |
| `pg2.shop.loaded` | `shop` | a shop's stock is written | `pg2.shop.after_loader` |
| `pg2.fusion.loaded` | `material` | what each item becomes with the chosen material is written | `pg2.fusion.after_loader` |

One point has no event: `pg2.map.before_item_animation`, where the animation of a thing used on the map is about to be chosen
("A new item").

**`pg2.attack.prepared` comes often:** for each blow the player looks at, for each target the enemies weigh, and again as the blow is
struck. A handler that changes a chance makes the same change each time, so the forecast is right. Count and give things at
`pg2.attack.done`.

**What the numbers mean:** `round` counts from 0, and the game shows one more ("Round 01"). A chance of -1 at
`pg2.attack.prepared` is a part that does not happen, such as the answer of one who cannot reach.

**A load** raises `pg2.data.layered` alone, since a map and its units come out of the save. The game offers a save between two rounds,
and the round after it begins again at the load, with its event.

**Where to change the start of a game:**

- **A character's parameters, equipment or abilities:** at `pg2.characters.written`. The game works a unit out of them when a
  map begins.
- **The money of a first new game:** at `pg2.start.written`.
- **A gift, a story flag:** at `pg2.game.started`. It comes in a play after the ending too, which keeps the money and the common
  store. So a gift given here is given again there.

**The helpers** change the game through its own scripts:

```lua
local game = require("pg2-base")
game.give_item(100, 3)     -- three 治癒の水・小 for the common store; returns how many found room
game.raise_ability(0, 2)   -- リウイ's second ability, by one level; false when it is empty or at its highest
```

- `give_item(item, count)` runs `ADDITEM`, which puts each in the common store, up to 99 of a kind, and marks the item as found.
- `raise_ability(character, slot)` runs `ADDSP`, as some talks on a map do. An ability the character does not have yet (level -1)
  is learned by it.

All thirteen were raised in a run of the port (the [pg2-base-events](../../../tools/drive/scenarios/port/pg2-base-events.steps)
scenario, 2026-12-27), and the [pg2-map-units](../../../tools/drive/scenarios/port/pg2-map-units.steps) scenario changes a map's
enemies. `ModLuaLinkTests` checks that each has its place in both revisions of the scripts, the loose files' and the archives'.

## A test start

The developers' own test starts are still in the title, behind an exit request that ends the game first.
[example.pg2-test-start](../../../oms/examples/mods/example.pg2-test-start/) turns Quit into one of them: map 0, リウイの根城跡
最下層, with リウイ and リスティ, the two characters the story has there, and ten of every item. So a mod can be tried without playing
there. 戦闘開始 begins the fight. It works in the original too: exported, it starts the same map there, with the same picture but
for the blinking frame round the unit whose turn it is (2026-12-27).

For more characters, set `character[<id>].flags |= 0x3` in a fragment of your own. The enemies' levels are the average of the
levels of those who are with the party, so strong characters bring strong enemies.

The driver's console can send the game on from the map, with a mod in the stack that requires `pg2-base`. This is the world map,
where a right click opens the wheel of icons:

```lua
local g = maid.names.g
g.system_mode, g.field_leave_request = 2, 1
```

And this is ラギールの店, whose third entry is the fusion:

```lua
local g = maid.names.g
maid.names.table("story_flags")[120] = 1        -- the shop is known, so nobody introduces it
g.system_mode, g.current_scene_script_id, g.field_leave_request = 1, 0xc7, 1
```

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
- [example.pg2-new-item](../../../oms/examples/mods/example.pg2-new-item/): a new item in a shop and as a fusion's result, by a
  data file, and its animation on the map by a fragment.
- [example.pg2-event-log](../../../oms/examples/mods/example.pg2-event-log/): a Lua mod that logs every event of `pg2-base` with
  its fields, and gives one 治癒の水・小 when a play begins.
- [example.pg2-map-units](../../../oms/examples/mods/example.pg2-map-units/): a data file's part for one map, in which another
  enemy stands at a place and carries a potion, and half the HP for every enemy there from Lua.
- [example.pg2-test-start](../../../oms/examples/mods/example.pg2-test-start/): the test start above.
