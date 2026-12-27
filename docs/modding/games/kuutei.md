# Modding Kuutei Senki

空帝戦騎-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#kuutei-senki).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `kuutei-base`, carries the script toolchain, thirteen game events, two helpers and the data kind `kuutei.tables`.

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

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `kuutei-base` accepts
the kind `kuutei.tables`. This one makes 鉄球砲 cost less; the comments give the game's own values:

```toml
# data/prices.toml; the manifest names it with [[data]] kind = "kuutei.tables", file = "prices.toml"
[card.301]
price = 200                             # 320
texts.5 = "購入額：　　　２００"        # 購入額：　　　３２０
```

A card's page shows its prices out of its own text, so change both. A fragment can read and write the same tables
(`use kuutei.globals`, `card[301].price = 200`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-kuutei.md), "Tables", and what they
hold is in [空帝戦騎's data tables](../../kuutei-data-tables.md).

| In the file | Records | Written at |
|---|---|---|
| `card`, `ability`, `combo` | the crew, battle, event and important cards in one id space; the crew's abilities; the combination attacks | `kuutei.data.layered` |
| `ship_type`, `routine` | the ships with their values for each level; what the others' ships do on a map and in a battle | `kuutei.data.layered` |
| `place`, `effect` | the world map's places; the effects shown on a map | `kuutei.data.layered` |
| `captain_start` | the important cards of a captain who has finished a play (`other_cards`). The game reads none of its other fields | `kuutei.data.layered` |
| `field.<map>.ship`, `field.<map>.tile`, `field.<map>.object`, `field.<map>.event` | a map's ships, its kinds of cell, what lies on it and when its events come | `kuutei.map.loaded` |

- **`<map>` is a number made of the map's code:** ten times its number, and 1 to 4 more for the letters A to D. `05` is 50, `09A`
  is 91 and `19D` is 194. [The data tables](../../kuutei-data-tables.md), "A map", list the maps with their names.
- **A ship's level:** the difficulty adds its own to what you write (1 for NORMAL), and the highest is 20.
- **Ship 1 is the player's.** The game writes its name, type and cards from the captain after your file, so a part for it does not
  hold. Change the captain instead, from Lua.
- **A map's part reaches maps begun after it.** A save made on a map holds the whole map, so a load goes on with it as it
  was, with the mod or without it.
- **Not in a file:** what a save holds (`captain`, `ship`), since a load would bring the old value back. The link refuses them
  and names the line. Change them from Lua.

**What an old save keeps.** The boot's tables are in no save, so an edit reaches old saves too. The captain's own values and cards
are in the save, and so is a map that has begun.

## A new card

[example.kuutei-new-card](../../../oms/examples/mods/example.kuutei-new-card/) adds 試作鉄球砲, a battle card that is never used
up, with a data file and one Lua handler.

1. **Take a free id.** Free among the battle cards are 429 to 450.
2. **Write its record**, `[card.429]`. Start from the values of a card like it. `type` 2 is a battle card, and `kind` says whom it
   reaches. `texts.0` to `texts.6` are the lines of its page, up to 15 full-width characters each; the last two show the prices.
3. **Give it a number in the card book** (`number`) that no other card of its type has. The game's battle cards go up to 128.
   Without a number neither the shops nor the storage list the card.
4. **Choose its picture.** The game's card pictures have the card's name and text drawn in them, so a borrowed one shows the other
   card's name. The number on it is drawn by the game.
5. **Bring it into the game:** among the cards a captain starts with (`captain_battle_cards` at `kuutei.start.written`), on an
   enemy's ship (`field.<map>.ship.<ship>.battle_cards.<slot>`), or with the helpers below. With `tradable = 1` the shops sell each
   card the captain has ever had.

A save names the card by its number. Without the mod that number has an empty record: no name, no picture and no strength.

**An event card is more work.** What one does is in the game's script `USECARD`, which chooses it by the card's id. A new one does
nothing there until a fragment of yours says what. Nothing of the kind has been tried.

## Patch points and events

`kuutei-base` declares thirteen game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place
for a fragment. [The point reference](../../patch-point-reference-kuutei.md) says what holds at each.

| Event | Fields | When | Point |
|---|---|---|---|
| `kuutei.data.layered` | none | the tables are written, at each start of the game and each load | `kuutei.boot.data_layered` |
| `kuutei.start.written` | none | the values the captains start with are written, each time before the title shows | the same name |
| `kuutei.game.started` | `captain`, `difficulty`, `arena` | a play begins, before the prologue's first picture | the same name |
| `kuutei.map.loaded` | `map` | a map is written, and its ships' values are not worked out yet | `kuutei.map.after_loader` |
| `kuutei.ships.built` | `map` | every ship of the map has its values | `kuutei.ships.after_build` |
| `kuutei.round.started` | `map`, `round` | a round begins, from round 1 on, and who comes with it is there | `kuutei.round.began` |
| `kuutei.turn.started` | `round`, `ship` | a ship's turn begins, before the roulette. A ship that rests raises it too | `kuutei.turn.began` |
| `kuutei.card.used` | `card`, `ship`, `target` | an event card is used on the map, and has done nothing yet | the same name |
| `kuutei.battle.prepared` | `attacker`, `defender` | both sides have set their cards, once for each of a battle's rounds | `kuutei.battle.before_calc` |
| `kuutei.battle.done` | `attacker`, `defender` | a battle is over, and a ship without HP is not sunk yet | the same name |
| `kuutei.map.won` | `map`, `rank` (rw) | a map is won, before its points, money and cards | the same name |
| `kuutei.world_map.entered` | none | the world map comes up | the same name |
| `kuutei.shop.opened` | none | the player enters the shop, and its list is not made yet | the same name |

**What the numbers mean:** `map` is the code as a text (`"05"`, `"09A"`). `ship`, `attacker`, `defender` and `target` are
ships of the map: 1 is the player's, 2 to 9 the others. `rank` is 1 for gold, 2 for silver and 3 for bronze. `captain` counts from 0.

**A load of a save made on a map starts the saved round over.** It raises `kuutei.data.layered`, and then `kuutei.round.started`
and `kuutei.turn.started` again, with the same `round`. So a gift given at a round's start is given twice. Give it at
`kuutei.ships.built`, which comes once a map and not at a load.

**Where the player's cards are.** `captain[<captain>]` holds the player's ship, cards and money between the maps. While a map
is played, the cards and the money are those of ship 1 (`ship_battle_cards[1]`, `ship_event_cards[1]`, `ship_money[1]`). The
game copies them to the captain while the player shops or looks through the cards, and at the map's end. So change ship 1 on a
map, and the captain elsewhere.

**Where to change the start of a game:**

- **A captain's ship, crew, cards or money:** at `kuutei.start.written`. The cards a captain has then count as had, so the
  shops sell them.
- **A gift, a story flag:** at `kuutei.game.started`. It comes in a play after an ending too, which keeps the ship, the cards
  and the storage. So a gift given here is given again there.

**The helpers** change the game as it does itself:

```lua
local game = require("kuutei-base")
game.store_card(301, 3)       -- three 鉄球砲 for the captain's storage; returns how many found room
game.give_ship_card(1, 512)   -- a ９マス推進 on board the player's ship on a map; false when it has no free slot
```

- `store_card(card, count)` puts crew, battle and event cards into the storage, 99 of a kind at most. The player takes them out at
  the base.
- `give_ship_card(ship, card)` runs `GETCARDSUB`, as a map's events do. The other ships take crew cards too.

All thirteen were raised in a run of the port (the [kuutei-base-events](../../../tools/drive/scenarios/port/kuutei-base-events.steps)
scenario, 2026-12-27), and the [kuutei-map-ships](../../../tools/drive/scenarios/port/kuutei-map-ships.steps) scenario changes a
map's ships. `ModLuaLinkTests` checks that each has its place in both revisions of the scripts, the loose files' and the archives'.

## A test start

The developers' own test menu is still in the title, behind an exit request that ends the game first.
[example.kuutei-test-start](../../../oms/examples/mods/example.kuutei-test-start/) turns Quit into one entry of it: the first map,
ハインズ島 (`05`), with the captain and the difficulty you pick. So a mod can be tried without the prologue. It works in the
original too: exported, it starts the same map there (2026-12-27).

For another map, write its script's id into `map_script_id` in a fragment of your own. The game sets the story up as it is before
that map. The ids of the `MP…` scripts are in the module `kuutei.scripts`.

The driver's console can send the game on from the map, with a mod in the stack that requires `kuutei-base`. This is the world
map, which knows one place at that point of the story:

```lua
local g = maid.names.g
g.system_mode, g.map_over = 2, 1
```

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
- [example.kuutei-new-card](../../../oms/examples/mods/example.kuutei-new-card/): a new battle card by a data file, and one of it
  among the cards ガウェン starts with, from Lua.
- [example.kuutei-event-log](../../../oms/examples/mods/example.kuutei-event-log/): a Lua mod that logs every event of
  `kuutei-base` with its fields, and puts one 鉄球砲 into the storage when a play begins.
- [example.kuutei-map-ships](../../../oms/examples/mods/example.kuutei-map-ships/): a data file's part for one map, in which a
  ship has another name, a higher level and more money, and from Lua half the HP for the enemies there and a card for the player.
- [example.kuutei-test-start](../../../oms/examples/mods/example.kuutei-test-start/): the test start above.
