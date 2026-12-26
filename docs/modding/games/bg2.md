# Modding Ikusa Megami 2

戦女神2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#ikusa-megami-2).

Everything the guides describe works for this game (modding level M3): script mods, new scripts and scenes, data files, Lua
mods and text packages. Its base mod, `bg2-base`, carries the events, the tables, two helpers and the script toolchain. The
generated page says which level it is at.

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

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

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
  `CHINIT` and `INIT` write them before the title. Change those at the point `bg2.start.written`.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 294 files with about 30,000 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "若い兵士"`). A
language package with the prologue's first lines and that name was checked and run in the engine (2026-12-26): its pages read
in English, and a long line breaks at the window's edge. Nothing larger has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `bg2-base` accepts
the kind `bg2.tables`. This one makes 治癒の水・小 cost less; the comment gives the game's own value:

```toml
# data/prices.toml; the manifest names it with [[data]] kind = "bg2.tables", file = "prices.toml"
[item.100]
buy_price = 50                          # 100
```

A fragment can read and write the same tables (`use bg2.globals`, `item[100].buy_price = 50`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-bg2.md), "Tables", and what they
hold is in [戦女神2's data tables](../../bg2-data-tables.md).

| In the file | Records | Written at |
|---|---|---|
| `item`, `skill`, `element` | items, equipment, magic and techniques in one id space; the skills' names; the elements and their affinities | `bg2.data.layered` |
| `enemy` | the enemies, and the creatures セリカ summons | `bg2.data.layered` |
| `place` | the world map's places: the name, and where each arrow key goes | `bg2.data.layered` |
| `field.<map>.chip`, `field.<map>.object` | a map's chip kinds and object kinds, by `map_id` (0 to 199) | `bg2.map.loaded` |
| `shop.<shop>.page`, `shop.<shop>.row` | what a shop sells: pages 0 to 2 with `items.0` to `items.7`, and the story flag each row of page 2 waits for | `bg2.shop.loaded` |
| `crystal.<item>.fusion` | what an item becomes with a crystal, by the crystal's item id (210 to 239) | `bg2.fusion.loaded` |

- **A shop's number** is 100 × its kind + its place. `shop.1` is the general store of place 1, `shop.101` its armory and
  `shop.201` its shop with fusion. The game has 16, listed in [the data tables](../../bg2-data-tables.md), "Places and towns".
  Every row of every shop is taken, so a new item replaces one.
- **The last three rows of the table** are written by the game each time it needs them. The edit is made again each time, after
  the game's own writes.
- **Not in a file:** what a save holds (`character`, `map`, and `place.state`), since a load would bring the old value back, and
  `battle_slot`, which the game builds for each battle. The link refuses them and names the line. Change them from Lua.

**What an old save keeps.** The tables are in no save, so an edit reaches old saves too. One thing is copied out of them: what
a character wears raises that character's attack, HP and the rest, and those sums are saved. After an edit of an item's bonuses
(`attack`, `max_hp`, `equip_condition` and the like), a character has the new values once a character page or a shop has shown
that character. A Lua mod can do it at once with `recalculate` (below). An enemy is built from the table for each battle.

## A new item

[example.bg2-new-item](../../../oms/examples/mods/example.bg2-new-item/) adds 治癒の水・極上, which heals 3,000 HP, with a
data file and one fragment.

1. **Take a free id.** The id says what the item is: below 3000 it can be carried, and its hundred gives its kind and its
   skill. Free among the things for use are 188 to 199, 203 to 209 and 248 to 259.
2. **Write its record**, `[item.188]`. Start from the values of an item like it; `class` picks the icon, and `user_mask` says who
   may use it.
3. **Bring it into the game:** into a shop, as a fusion's result, as an enemy's drop (`enemy.<id>.drop_items`), or with
   `give_item` from Lua.
4. **Describe it.** An item's two lines are code, in `ITMES.BIN`. A fragment at `bg2.item.before_description` adds yours:

   ```text
   before site bg2.item.before_description {
       if preview_item_id == 188 {
           "[MOD] 小さな瓶に入った、二つとない回復薬"
           "味方１人のＨＰを３０００前後回復させる　１回限り"
           exit
       }
   }
   ```

A save names the item by its number. Without the mod that number has an empty record: no name, and nothing it can be used for.

## Patch points and events

`bg2-base` declares eleven game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place
for a fragment. [The point reference](../../patch-point-reference-bg2.md) says what holds at each.

| Event | Fields | When | Point |
|---|---|---|---|
| `bg2.data.layered` | none | the tables are written, at each start of the game and each load | `bg2.boot.data_layered` |
| `bg2.start.written` | none | the values a first new game starts with are written, each time before the title shows | the same name |
| `bg2.game.started` | none | a play begins, before the prologue's first page | the same name |
| `bg2.map.loaded` | `map` | a map is written and not used yet | `bg2.map.after_loader` |
| `bg2.encounter.loaded` | `map` | how soon battles come on the map is written | `bg2.encounter.after_loader` |
| `bg2.encounter.drawn` | `map`, `set` (rw), `roll` | a battle on a map is drawn, and `set` is the set of enemies | the same name |
| `bg2.battle.enemies_chosen` | `map`, `set`, `count` (rw) | who is in the battle and where they stand is known, and nobody is built yet | the same name |
| `bg2.battle.loaded` | `map`, `set`, `enemies` | everyone in the battle has their values | `bg2.battle.after_setup` |
| `bg2.battle.award` | `ex` (rw), `money` (rw) | a battle is over, and nothing is given yet | `bg2.battle.before_award` |
| `bg2.shop.loaded` | `kind`, `place` | a shop's stock is written | `bg2.shop.after_loader` |
| `bg2.fusion.loaded` | `crystal` | what each item becomes with the chosen crystal is written | `bg2.fusion.after_loader` |

One point has no event: `bg2.item.before_description`, where an item's two lines are about to be shown ("A new item").

**Where to change the start of a game:**

- **A parameter, a worn item, the money, a key item of a first new game:** at `bg2.start.written`. The game works everything else
  out from them afterwards.
- **A gift, a story flag:** at `bg2.game.started`. It comes in a play after the ending too, for which the game clears the story and
  keeps levels, equipment, bags and money. So a gift given here is given again there.

**A battle of your own:** `battle_formation_enemies`, `battle_formation_x` and `battle_formation_y` hold the enemies' ids, columns
and rows at `bg2.battle.enemies_chosen`. Write them, and `count`. There is room for 13 enemies on 5 × 5 cells. Columns go from 1
at the left to 5, and rows from 1 to 5, next to the party. A 0 lets the game pick a free one.
[example.bg2-map-battle](../../../oms/examples/mods/example.bg2-map-battle/) puts a second enemy into the first map's battle.

**The helpers** change the game through its own scripts:

```lua
local game = require("bg2-base")
game.give_item(100, 3)     -- three 治癒の水・小; returns how many found room
game.recalculate(0)        -- セリカ's values, after a change to a parameter or to what is worn
```

- `give_item(item, count)` runs `ADDITEM`, which puts each in the bag of the first character with room, else in the common store,
  up to 99. Key items (300 to 398) go to the party's own bag, 32 at most.
- `recalculate(character)` runs `CALCBATP`, as the character pages do.

All eleven were raised in a run of the port (the [bg2-base-events](../../../tools/drive/scenarios/port/bg2-base-events.steps)
scenario, 2026-12-26), and the [bg2-map-battle](../../../tools/drive/scenarios/port/bg2-map-battle.steps) scenario changes a map
and a battle. `ModLuaLinkTests` checks that each has its place in both revisions of the scripts, the loose files' and the
archives'.

## A test start

The developers' own test starts are still in the title, behind entries that never run.
[example.bg2-test-start](../../../oms/examples/mods/example.bg2-test-start/) turns Quit into one: all 16 characters are with
the party, on the first map. So a mod can be tried without playing there. It works in the original too: exported, it starts the
same map there, with the same picture to the pixel (2026-12-26).

From the map, a right click opens the wheel of icons, whose bell at the upper right starts a battle. The driver's console can send
the game on to a scene, with a mod in the stack that requires `bg2-base`. This is the general store of place 1:

```lua
local g = maid.names.g
g.current_place_id, g.system_mode, g.current_scene_script_id, g.field_leave_request = 1, 1, 0x273, 1
```

The other two shops' scenes are `0x278` (arms) and `0x279` (fusion).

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
- [example.bg2-new-item](../../../oms/examples/mods/example.bg2-new-item/): a new item in a shop and as a fusion's result, by a
  data file, and its description by a fragment.
- [example.bg2-event-log](../../../oms/examples/mods/example.bg2-event-log/): a Lua mod that logs every event of `bg2-base` with
  its fields, and gives one 治癒の水・小 when a play begins.
- [example.bg2-map-battle](../../../oms/examples/mods/example.bg2-map-battle/): a data file's part for one map, in which its
  closed chests look open, and a second enemy in a battle there from Lua.
- [example.bg2-test-start](../../../oms/examples/mods/example.bg2-test-start/): the test start above.
