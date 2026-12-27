# Modding Meishoku no Reiki

冥色の隷姫-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#meishoku-no-reiki).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `reiki-base`, carries the script toolchain, nineteen game events, three helpers and the data kind `reiki.tables`.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, fourteen weeks on the map with battles, plots and building, the shop, the menu and the save page. The story has not
been played on both to the end.

## Install and options

The install this guide was written against is the game's first version: AGE 3.30D, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, the opening movie `OP.mpg`, an image of the append disc and 14 loose pictures.
AGE opens a loose file named for a record before it reads the record from the archive, and so does the port. The game has 461
scripts, all in the archives and all of revision `SYS3324`.

| Install | Options |
|---|---|
| 冥色の隷姫 | `--game reiki --game-root DIR` |

- **From source:** the conventional install is `games/reiki/` beside the repository, so `--game-root ../games/reiki` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game reiki`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game reiki port start --mod PATH`.
- The original does not ask for the game's disc, and neither does the engine. The image of the append disc is not read.
- The driver's points for the game include `title.start` (a new game), `start.game` (START GAME on the page of settings),
  `adv.next`, and `menu.save`, `menu.load` and `menu.back` of the pages a right click opens (its
  [冥色の隷姫 points](../../../tools/drive/reiki.toml)).
- `use reiki.globals` names the cells by [the global reference](../../global-reference-reiki.md); a cell it does not name is
  written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Ver 2.0 has other scripts.** The append disc carries it: 48 loose scripts that take the place of the archives', and an append
catalog with 30 more. The engine runs such an install too, and every script of it rebuilds from Open Maid Script. A fragment
names one revision by its fingerprint, so one written for the first version's `SC480` does not fit Ver 2.0's, whose
fingerprint begins `bdf5fc71`, and the link stops and says so. A mod with fragments is for one of the two; for both, make a
package for each. The named [patch points](#patch-points-and-events) have their place in both, so the fragments can be the same but for
the fingerprint. A mod of data files and Lua alone fits both. Ver 2.0 has more units and templates, so take a new id that is
free in both: [a new unit](#a-new-unit) names them.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game of the story starts with:

| Step | Value |
|---|---|
| Script | `SC480.BIN`, in the archives |
| Page | The prologue's first page (`～　ルア＝グレイスメイル　領　～`, `青珊瑚の森`). |
| Site | `0x3ae5` |
| Fingerprint | `sha256:307dba121fcf1a0fec4ed1249be45b705ff446c9297fa489773a9b0980521b4e` |

A page of this game starts at the instruction that empties its window. That instruction is the site to insert a page before.
The prologue's first page stands in the upper of the game's two windows, so this one does too:

```text
oms 1
patch "SC480.BIN" fingerprint "sha256:307dba121fcf1a0fec4ed1249be45b705ff446c9297fa489773a9b0980521b4e"
use reiki.adv

before site 0x3ae5 {
    upper_page()
    narration(one_line)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.reiki-prologue-line](../../../oms/examples/mods/example.reiki-prologue-line/). Its page is the
first on both targets (the original on the exported `SC480.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/reiki-prologue-line.steps) scenario, 2026-12-27).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The first line of a page with a speaker is the speaker's name, and `voice(…)` comes between the
name and the text. A page that nobody speaks says with `narration(…)` how many lines it has, so that they stand in the
window's middle:

```text
page()
"イグナート"
"「[MOD] The first line is the name.」"
wait_page()

page()
narration(two_lines)
"[MOD] Nobody speaks here, so the page says"
"how many lines it has."
wait_page()
```

- `page()` empties the lower window and `upper_page()` the upper one. `wait_page()` waits for the player.
- **A line has room for 24 full-width characters or 48 half-width ones.** The game breaks full-width text there by itself, so its
  scenes write a page as one string. It never breaks a line of half-width characters: a longer one is cut at the window's
  edge. So write English as strings of 48 characters at most, one for each line.
- **A page has three lines**, and one more for the name when there is a speaker. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.

**The two windows.** The game puts one speaker in the lower window and the other in the upper one:

- `window(lower_window)`, `window(upper_window)` or `window(both_windows)` says which of them come with the next
  `fade_scene(…)`, and `window(no_window)` lets them go.
- With both, `window_text(upper_window)` or `window_text(lower_window)` says in which the next page is. The text of the other
  window stays there.
- `portrait_lower(picture)` puts a portrait at the left behind the lower window, and `portrait_upper(picture)` one at the right
  behind the upper one. Each shows only while its window does. `clear_portrait_lower()` and `clear_portrait_upper()` take
  them away.

The module's other templates draw the scene: `background(picture)`, `full_picture(picture)`, `frame_picture()`,
`black_screen()` and `white_screen()`. Each shows with the next `fade_scene(time)`. `shake_scene(count)` shakes it, and
`play_animation(animation, x, y)` plays one of the battle animations over it. A question is `choice("…")` for each answer and
then `ask()`; `G[0x26aea]` is the answer's number from 0. The [module's source](../../../mods/reiki-base/oms/adv.oms) says what
each one does.

## A scene of its own

The game's scenes run other scripts, and a mod can add one. [example.reiki-new-scene](../../../oms/examples/mods/example.reiki-new-scene/)
adds two pages in a script of its own, which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x3973 {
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
runs none by itself. When a mod of your stack has one, the link adds the call to `INIT2.BIN`, at the patch point
`reiki.boot.data_layered`, and the report says so. An export has the changed `INIT2.BIN` too.

- **When it runs:** at every start of the game and at every load, after the 21 table scripts `INIT2` runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[1].name`. The values a new game starts with come later: `CHINIT`, `MPINIT` and
  `CNINIT` write them before the title. Change those at `reiki.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes a
  country's money sets it again at each load. [The data tables](../../reiki-data-tables.md), "Where the data is", say what a
  save holds.
- **What stands in its way:** a mod that replaces `INIT2.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 205 files with about 39,100 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "イグナート"`). A
language package with the prologue's first lines and a name was checked and run in the engine (2026-12-27): its pages read in
English, and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this game.

**A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `reiki-base` accepts
the kind `reiki.tables`. This one changes a unit, and what the player's country starts with; the comments give the game's own
values:

```toml
# data/start.toml; the manifest names it with [[data]] kind = "reiki.tables", file = "start.toml"
[unit.11]                               # ゴブリン部隊
attack = 6                              # 4

[country_start.1]                       # ザルフ＝グレイス, the player's
money = 30000                           # 18000
```

A fragment can read and write the same tables (`use reiki.globals`, `unit[11].attack = 6`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-reiki.md), "Tables", and what they
hold is in [冥色の隷姫's data tables](../../reiki-data-tables.md).

| In the file | Records | Written at |
|---|---|---|
| `unit`, `item`, `skill`, `template` | the units, what they carry, the skills of both, and the legions a country can raise | `reiki.data.layered` |
| `plot`, `affair`, `labyrinth` | the plots (策略), the week's events, the labyrinths | `reiki.data.layered` |
| `country`, `country_organization`, `country_routine`, `march_routine`, `battle_routine` | the countries, which legions each raises, and what the game's side does on the map, on a march and in a battle | `reiki.data.layered` |
| `map`, `road`, `formation`, `gift` | the places and the roads, the formations of a battle, the lists the shop's goods and the gifts are drawn from | `reiki.data.layered` |
| `start_option`, `break_event`, `break_look`, `character`, `animation` | what battle points buy, the week's other page, the dictionary's characters, the battle animations | `reiki.data.layered` |
| `base`, `country_relation`, `country_start` | the bases, what the countries are to each other, and what each has when a play begins | `reiki.start.written` |

- **Two rows say what two countries are to each other:** `country_relation.1` has the player's to the others, and
  `country_relation.<n>.relations.1` the other way round. Change both.
- **How strong a unit is** comes from its hit points: `durability` for each of its people, of whom it has `people_max`.
- **Not in a file:** what a save holds (`legion`, `country_state`, `unit_state`, and `map.<id>.type`), since a load would bring
  the old value back. The link refuses them and names the line. Change them from Lua.
- **What an old save keeps.** The tables written at `reiki.data.layered` are in no save, so an edit reaches old saves too. A
  legion that has more people than its unit's new `people_max` loses the rest at the load. What is written at
  `reiki.start.written` is the start of a new play only.
- **What a plot, an affair or a skill does** beyond its numbers is in the game's scripts (`PLOT`, `COMMITAFFAIR`, `CALCDMG`). So a new
  record of those does nothing until a fragment or a Lua mod says what.

## A new unit

[example.reiki-new-unit](../../../oms/examples/mods/example.reiki-new-unit/) adds 重装ゴブリン隊, a troop the player can raise,
with a data file and one Lua file.

1. **Take a free id below 290.** 124 to 129 are free in both versions, and the game's sheet of small pictures (`SO025.AGF`)
   has an empty frame for each. The pages that list units show the ids 0 to 289 only.
2. **Write its record**, `[unit.124]`. Start from the values of a unit like it. `people_max` above 1 makes it a troop, `texts.0`
   to `texts.2` are lines of 23 full-width characters, `order` is its place in the lists, and `skills.<skill> = 1` gives it a
   skill. `present = 1` says that the record is in use.
3. **Say who can have it:** `country_weights.<country>`, above 0 for a country that also draws it by chance, below 0 for one
   that can only be given it. A country with 0 takes none, not even from the helpers below.
4. **Let the player raise it.** The game works out which units the player can get in a chain of tests of its own
   (`DECIDESUMMON`), which knows nothing of yours. Set the cell at `reiki.units.decided`:
   `game.table("unit_player_may_have")[124] = 1`.
5. **Bring it into the game**, as you like:
   - **a legion:** a template (`[template.450]`; 426 to 499 are free) with the unit in it, which `raise_legion` makes a legion of.
     `country_organization` has the templates that the other countries raise;
   - **the shop:** a line of `gift.1` or `gift.3`, the shop's two lists. A line is drawn by the step from the one before in
     `weight_sums`, so a line without one is never drawn. The example writes its line into `gifts_drawn` at `reiki.shop.stocked`
     instead, which puts it among the goods each time. `price_cuts` is how many percent come off its price.

The dictionary's page of units lists it once the player has had one. A save names the unit by its number. Without the mod that
number has an empty record: the game goes on, but the load leaves nobody in the legions' troops of it, and what is in reserve has
no name and no strength.

**A new item** has less room: a country holds items 1 to 90, and the game's own fill them all. So change one of those.

## Patch points and events

`reiki-base` declares nineteen game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same place
for a fragment, in both versions' scripts. [The point reference](../../patch-point-reference-reiki.md) says what holds at each.
All have the point's name but the first, whose point is `reiki.boot.data_layered`.

| Event | Fields | When |
|---|---|---|
| `reiki.data.layered` | none | the tables are written, at each start of the game and each load |
| `reiki.start.written` | none | the values a play starts with are written: before each title, and again when a play begins |
| `reiki.game.started` | `start_kind`, `extra`, `difficulty` | a play begins, before its first scene |
| `reiki.week.began` | `week` | a new week begins. The first week of a play does not come here |
| `reiki.frame.passed` | `week`, `frame` | one of a week's hundred frames has passed on the map |
| `reiki.country.acts` | `country` | the turn of a country that the player does not lead begins |
| `reiki.legion.organized` | `legion`, `country`, `template` | a legion is made of its template, or filled up |
| `reiki.plot.begins` | `plot`, `country`, `legion`, `slot`, `target_country`, `place`, `target_legion`, `option` | a plot is carried out, and has cost nothing yet |
| `reiki.plot.done` | `plot`, `country` | a plot has had its effect, and its page comes next |
| `reiki.battle.began` | `attacker`, `defender`, `place`, `kind` | a battle begins |
| `reiki.battle.skills_chosen` | `round` | every unit has chosen its skill and its target, and the round is not worked out yet |
| `reiki.damage.calculated` | `attacker`, `attacker_slot`, `target`, `target_slot`, `skill`, `by_plot`, `damage` (rw), `hit_chance` (rw) | one attack is reckoned |
| `reiki.battle.done` | `winner`, `loser`, `winner_side`, `place` | a battle is over |
| `reiki.base.taken` | `place`, `country`, `loser` | a base changes hands |
| `reiki.country.fallen` | `country`, `by` | a country has lost its capital |
| `reiki.units.decided` | none | the game has worked out which units the player can get |
| `reiki.week.affairs_decided` | `week` | the week is over, its events are chosen and have not come about |
| `reiki.week.settled` | `week` | the week's accounts are made. The autosave and the pages that review the week come next |
| `reiki.shop.stocked` | `list` | the shop's twelve goods are drawn, and not shown yet |

**What the numbers mean:** a `country` is 1 for the player's and 2 to 12 for the others. `attacker`, `defender`, `target` and
`legion` are legions: a country's ten are (`country` − 1) × 10 + 1 and the nine after it, 171 to 290 guard the labyrinths, and 291
is a base's own guard. A `slot` counts a legion's units from 0. `place` is a place of the map (1 to 28 the bases), or a road's number
and 100. `week` counts from 0, and the pages show one more.

- **Some come very often.** A new play raises `reiki.legion.organized` 159 times, a week has a hundred `reiki.frame.passed`, and the
  game reckons more attacks (`reiki.damage.calculated`) than it carries out, to compare a unit's targets. So look at the fields first,
  and count nothing in the last.
- **The order when a capital falls:** `reiki.battle.done`, `reiki.country.fallen`, then `reiki.base.taken`.
- **Ver 2.0 raises `reiki.data.layered` once more** when a play begins, since its `GAMESTART` writes the tables again.
- **A load** raises `reiki.data.layered` alone. An autosave is made after `reiki.week.settled`, so its load does not raise that
  one again, and what you gave there is in it.
- **What you give the player at the start** belongs to `reiki.game.started`: `reiki.start.written` comes before each title too.

**The helpers** change the game as it does itself. `give_item` and `give_unit` mean the player's country unless you name another:

```lua
local game = require("reiki-base")
game.give_item(1, 3)            -- three 進撃の戦笛; returns how many the country has now. Takes them away with a number below 0
game.give_unit(11, 50)          -- fifty ゴブリン部隊 in reserve; returns how many came
game.raise_legion(1, 450)       -- a legion of template 450 at the capital, for nothing; returns its number or nil
```

- `give_unit` runs `ADDUNIT` and `raise_legion` `ORGANIZE`, as the story does. A country has ten legions at most.
- `raise_legion` takes a base as its third argument. A template's units that the country cannot have are left out, and
  without the general there is no legion.

All nineteen were raised in a run of the port (the [reiki-base-events](../../../tools/drive/scenarios/port/reiki-base-events.steps)
scenario, 2026-12-27), with the helpers, two data files, and a save and its load. `ModLuaLinkTests` checks that each has its
place in the first version's scripts, and `omp check` found all nineteen in Ver 2.0's too. That version's extra play decides the
units in a script of its own, so `reiki.units.decided` does not come there.

## A test start

[example.reiki-test-start](../../../oms/examples/mods/example.reiki-test-start/) turns the title's Quit into a start of the story on
the map, without the prologue. The page of settings comes up as ever, with the difficulty. The example sets the story up as it is
after the prologue. It works in the original too: exported, it opens the same map there (the
[reiki-test-start](../../../tools/drive/scenarios/reiki-test-start.steps) scenario, 2026-12-27).

The driver's console can send the game on from there, with a mod in the stack that requires `reiki-base`. With `frame` near 100
the week ends a moment after 待機 is clicked:

```lua
maid.names.g.frame = 98
```

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them. The ten autosaves are numbers 100 to 109.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own options page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original: when a click ends the page, not when Auto does.
- **The text view:** the mouse wheel and the two arrows at the window's lower right page through the messages shown before.
- **What a save holds:** the integer globals below `0x26ae4`, the string globals below `0x74`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([冥色の隷姫's data tables](../../reiki-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC324` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver. In an install with Ver 2.0 the game's own append is selector 1, so the first mod's is 2.

- **From source:** `tools/native_scratch.py --game reiki --name NAME --overlay FILE …` makes such a copy, and the driver starts
  it with `py -3.11 -X utf8 tools/drive.py --game reiki native start --exe build/games/reiki/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.reiki-prologue-line](../../../oms/examples/mods/example.reiki-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.reiki-new-scene](../../../oms/examples/mods/example.reiki-new-scene/): a scene of its own and a startup script that
  renames an item. The scene's second page shows the new name.
- [example.reiki-new-unit](../../../oms/examples/mods/example.reiki-new-unit/): a new troop by a data file, and from Lua a legion of
  it at the start, its place on the troop page and in the shop.
- [example.reiki-new-start](../../../oms/examples/mods/example.reiki-new-start/): a data file that changes what a play starts with: more
  money, items and troops, a stronger base and an ally.
- [example.reiki-event-log](../../../oms/examples/mods/example.reiki-event-log/): a Lua mod that logs the events of `reiki-base` with
  their fields, and gives the player three items and fifty of a troop when a play begins.
- [example.reiki-test-start](../../../oms/examples/mods/example.reiki-test-start/): the test start above.
