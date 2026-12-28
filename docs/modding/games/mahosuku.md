# Modding Mahou ga Sekai o Sukuimasu!

魔法が世界を救います！-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#mahou-ga-sekai-o-sukuimasu).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base
mod, `mahosuku-base`, carries the script toolchain, seventeen game events, four helpers and the data kind `mahosuku.tables`.
The generated page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the
opening, pages of most chapters, five battles, the training, and the item and status pages. The story has not been played on
both to the end.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32A, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, and three loose scripts, which are the update. AGE opens a loose file named for
a record before it reads the record from the archive, and so does the port. The game has 102 scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 魔法が世界を救います！ | `--game mahosuku --game-root DIR` |

- **From source:** the conventional install is `games/mahosuku/` beside the repository, so `--game-root ../games/mahosuku` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game mahosuku`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game mahosuku port start --mod PATH`.
- The driver's points for the game include `title.start` (a new game), `adv.next`, and `bar.save`, `bar.load`, `bar.status` and
  `bar.item` of the buttons under the message window (its
  [魔法が世界を救います！ points](../../../tools/drive/mahosuku.toml)).
- `use mahosuku.globals` names the cells by [the global reference](../../global-reference-mahosuku.md); a cell it does not name
  is written by its address (`G[0x4f7]`), as the decompiled scripts print it.

**Update 1.01 changed three scripts:** `SC240`, `SP254` and `SP263`. A fragment names one revision by its fingerprint, so one
written for the update's `SC240` does not fit the first version's, and the link stops and says so. No
[patch point](#patch-points-and-events) lies in the three, and neither does the first mod below.

## First mod values

The values for [your first mod](../first-mod.md), on the prologue, which every new game starts with:

| Step | Value |
|---|---|
| Script | `SC000.BIN`, in the archives |
| Page | The prologue's first page (`昔々、あるところに悪い竜がいました。`). |
| Site | `0x3625` |
| Fingerprint | `sha256:3ce90a6e6b3ac9406be7d1247f1c4e942bfb1cd699a1dc8bbcdd6177a996d350` |

A page of this game starts at the instruction that empties the window. That instruction is the site to insert a page before:

```text
oms 1
patch "SC000.BIN" fingerprint "sha256:3ce90a6e6b3ac9406be7d1247f1c4e942bfb1cd699a1dc8bbcdd6177a996d350"
use mahosuku.adv

before site 0x3625 {
    page()
    narration(one_line)
    "[MOD] Hello from my first mod."
    wait_page()
}
```

The finished mod is [example.mahosuku-prologue-line](../../../oms/examples/mods/example.mahosuku-prologue-line/). Its page is
the first on both targets (the original on the exported `SC000.BIN`, and the engine with `--mod`), and the game's own first
page follows it. The two targets' pages differ only in the turning mark at the window's lower right (the driver's
[prologue line](../../../tools/drive/scenarios/mahosuku-prologue-line.steps) scenario, 2026-12-28).

**The locator counts every page under `SYSTEM3`**, since the title and all scenes run inside that script. Copy it with F3, and
give the tool that name: `OME-Tool locate SYSTEM3 2 --profile <profile>`. The answer names the script the page is in.

## Pages

A page is written in parts. The first line of a page with a speaker is the speaker's name, and `voice(…)` comes between the
name and the text. A page that nobody speaks says with `narration(…)` how many lines it has, so that they stand in the
window's middle:

```text
page()
"フローラ"
"「[MOD] The first line is the name.」"
wait_page()

page()
narration(two_lines)
"[MOD] Nobody speaks here, so the page says"
"how many lines it has."
wait_page()
```

- `page()` empties the window, and `wait_page()` waits for the player.
- **A line has room for 24 full-width characters or 48 half-width ones.** The game breaks full-width text there by itself, so
  its scenes write a page as one string. It never breaks a line of half-width characters: 50 still stand inside the window's
  frame, a longer line runs on over it, and what comes after 57 is cut. So write English as strings of 48 characters at most, one
  for each line.
- **A page has three lines**, and one more for the name when there is a speaker. What comes after is not shown.
- `show_text(0x0, …)` writes a part of a line and `end_text_line(0x0)` ends it, for a line made of several strings.

The module's other templates draw the scene. Each picture shows with the next `fade_scene(time)`:

- **The window** comes with `show_window()` and goes with `hide_window()`.
- **The figures** are `portrait(picture)` in the middle, `portrait_left(picture)` and `portrait_right(picture)`, and
  `inset(picture)` for an item over them. `clear_portrait()` and the like take one away, and `clear_portraits()` all three.
- **What is behind them** is `place_picture(picture)`, where the figures stay, or `event_picture(picture)`, which takes them
  away, as `black_screen()` and `white_screen()` do.
- **Movement and sound** are `shake_scene(count)`, `sound(…)`, `stop_sounds()` and `music_volume(percent, time)`.

A question is `choice("…")` for each answer and then `ask()`; `choice_result` of `mahosuku.globals` (`G[0xcba]`) is the
answer's number from 0. `give_item(item, count)` puts an item into the bag.

**What comes next** is what a section of a chapter writes before it returns: `next_section(section)`,
`next_battle(enemy, won, lost)` with the sections that follow a victory and a defeat (0: the battle again), or
`next_training(section)`. [The data tables](../../mahosuku-data-tables.md), "The chapters", say how the sections are numbered. The
[module's source](../../../mods/mahosuku-base/oms/adv.oms) says what each template does.

## A scene of its own

The game's chapters run other scripts, and a mod can add one.
[example.mahosuku-new-scene](../../../oms/examples/mods/example.mahosuku-new-scene/) adds two pages in a script of its own,
which the prologue runs before its first page. Two parts make it work:

- **The scene that runs another** gives its buttons up first and takes them back after:

  ```text
  before site 0x35c2 {
      cancel_hotspot_wait()
      run asset "SCENE"
      resume_scene()
  }
  ```

- **The scene itself** begins with `scene_header()`, a jump to the next label and, there,
  `continue_save_load_stack_restore()`. So the window's buttons, saving and loading work inside it. A save made in it loads
  on both targets.

**End your scene with `cancel_hotspot_wait()` before `exit`.** The engine keeps one list of buttons and keys for all
scripts, and a script that ends leaves its own in it. The game's chapters can do without the line, because their handlers lie
at the same place in every one. Yours do not, and the pointer on the next button would run a wrong piece of the scene that
called it.

## Startup scripts

The first name in `[scripts].names` is a startup script ([new scripts](../new-scenes.md), "Data edits at boot"). This game
runs none by itself. When a mod of your stack has one, the link adds the call to `SYSTEM3.BIN`, at the patch point
`mahosuku.boot.data_layered`, and the report says so. An export has the changed `SYSTEM3.BIN` too.

- **When it runs:** at every start of the game and at every load, after `INIT2` and the seven table scripts it runs, and before
  anything a mod inserts at the same point.
- **What it can change:** the tables, such as `item[1].name` or `combatant[2].levels[0]`. The values a new game starts with
  come later: `INIT` writes them before the title. Change those at `mahosuku.start.written`.
- **Write no saved cell there.** At a load the save's values are back before the startup scripts run, so one that writes the
  levels sets them again at each load. [The data tables](../../mahosuku-data-tables.md), "Where the data is", say what a save
  holds.
- **What stands in its way:** a mod that replaces `SYSTEM3.BIN` whole, or the instruction at that point. The link stops and
  names that mod, since your startup script would not run. Insert before or after the instruction instead.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 40 files with about 19,100 entries for this install.
A name is a line of its page, so an entry of `_global.toml` translates one wherever it is drawn (`source = "フローラ"`). A
language package with the prologue's first lines was checked and run in the engine (2026-12-28): its pages read in English,
and a long line breaks between words, which the original's window cannot do. Nothing larger has been tried on this game.

- **A page has room for three rows of text.** A longer translation is cut ([language packages](../languages.md)).
- **A page without a speaker stands for its original's number of lines.** One that had one line begins in the window's middle, so
  a translation of three rows runs to the window's lower edge. Keep such a page to two rows.
- The game's own narration begins with a full-width space (`source = "　昔々、…"`). It belongs to the entry's `source`.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `mahosuku-base`
accepts the kind `mahosuku.tables`. This one changes an enemy, what フローラ begins with, and an item; the comments give the
game's own values:

```toml
# data/change.toml; the manifest names it with [[data]] kind = "mahosuku.tables", file = "change.toml"
[combatant.3]                           # 猛悪なる牙, the first enemy of the second chapter
levels = { 0 = 5, 1 = 5, 2 = 9 }        # 3, 3 and 7: its stars in red, green and blue
attack_seconds = 4                      # 6

[combatant.1]                           # フローラ, as a new game starts
levels.0 = 5                            # 3
items.4 = 6                             # a fifth item to begin with: 輪命の聖杯

[item.17]                               # 魔力増幅の杖
level_bonuses.0 = 3                     # 2: how much higher red is with it
```

A fragment can read and write the same tables (`use mahosuku.globals`, `combatant[3].levels[0] = 5`).

**What a file can edit.** The fields are in [the global reference](../../global-reference-mahosuku.md), "Tables", and what they
hold is in [魔法が世界を救います！'s data tables](../../mahosuku-data-tables.md). A value that has a place for each colour counts 0
red, 1 green and 2 blue.

| In the file | Records | Written at |
|---|---|---|
| `combatant`, `routine` | フローラ as she begins and her enemies, and the steps an enemy goes by | `mahosuku.data.layered` |
| `item` | the items: names, texts, kinds, what an accessory adds, and the animations | `mahosuku.data.layered` |
| `roulette` | the ten cells of each roulette of a battle | `mahosuku.data.layered` |
| `battle_line` | what the two sides say in a battle, and when | `mahosuku.data.layered` |
| `animation`, `gallery_picture` | the battle animations, and the pictures of the gallery | `mahosuku.data.layered` |
| `animation_shown.<animation>.clip` | the three layers of an animation, by its id | `mahosuku.animation.filled` |

- **What an old save keeps.** The tables are in no save, so an edit reaches old saves too. フローラ's own record is the start of
  a new play only: a save has her levels and her items.
- **What an item does** beyond an accessory's `level_bonuses` is in the game's scripts (`BTL`, `TRAIN`), by its id. So a new
  item does nothing until a Lua mod or a fragment says what.
- **A `battle_line` counts by its place:** the first line that fits is said, so one added after another that fits as well is
  never heard. The words are on the picture of the balloon, not in the table.

## A new enemy

[example.mahosuku-new-enemy](../../../oms/examples/mods/example.mahosuku-new-enemy/) adds 月影の牙, an enemy with a routine and an
item of its own, by a data file, a small fragment and a few lines of Lua.

1. **Take a free id.** 22 to 29 have no record, and 22 to 24 have a place for a face, too (step 5).
2. **Write its record**, `[combatant.22]`. Start from the values of an enemy like it. `levels` are its stars, 1 to 20 for each
   colour. `affinities` say how well it bears a colour (-1 badly, 1 well), `colour_weights` how often it attacks in one, and
   `attack_seconds` how long its gauge takes to fill.
3. **Give it pictures.** `pictures` has three: waiting, acting and hit. The upper 32 rows of such a picture are the plate with
   the name, 208 wide, and the figure stands below. The game shows `name` nowhere. The example borrows 猛悪なる牙's pictures, so
   that name stands on its plate.
4. **Say how it acts.** `routine` names one of the game's, or your own as `[routine.21]` (21 to 29 are free). It has up to twenty
   steps. The first whose chance and condition fit is taken, and the first attack ends the turn. [The data
   tables](../../mahosuku-data-tables.md), "The routines", list the actions. `items` are what it can use, up to ten.
5. **Give it a face.** A battle opens and ends with both faces, which it cuts out of one sheet by the combatant's id. The places
   of 22 to 24 are plain green there. The example's fragment, at the point `mahosuku.battle.pictures_loaded`, copies another
   face into its place:

   ```text
   before site mahosuku.battle.pictures_loaded {
       copy_picture_rect(0x30, 0x30, 2 * 400, 0, 400, 300, 1 * 400, 5 * 300, 0x1)
   }
   ```

   The faces are 400 by 300, four in a row from id 1. For a picture of your own, load it into a surface that is free
   (`load_picture(picture, surface)`) and copy from that one.
6. **Have フローラ meet it.** A scene names its enemy with `next_battle(22, won, lost)`. To put it in the place of one of the
   game's, change the enemy as the battle begins:

   ```lua
   function on_battle(event)                    -- a hook on mahosuku.battle.chosen
     if event.enemy == 3 then event.enemy = 22 end
   end
   ```

`enemies_beaten` remembers a victory by the enemy's id, so one over 月影の牙 does not count as one over 猛悪なる牙.

## A new item

The same example adds 月の雫, which 月影の牙 uses when it is down to nine stars.

1. **Take a free id:** 25 to 99 have no record.
2. **Write its record.** `kind` is 1 for a battle, 2 for the training and 3 for an accessory. `animations` are two, for a use by
   フローラ and by her enemy.
3. **Say what it does,** at `mahosuku.battle.item_used`:

   ```lua
   local game = require("mahosuku-base")
   function on_item(event)
     if event.item == 25 then game.restore_stars(event.side, 0, 2) end   -- two red stars back
   end
   ```

**The player cannot use a new item yet.** The item page has places for the game's 24 alone, and `ADDITEM`, which the scenes give
items with, keeps none of a higher number. So a new item is one for enemies, or for your own scripts, which can read
`item_counts[25]`. For the player, change one of the 24.

## Patch points and events

`mahosuku-base` declares seventeen game events ([the Lua guide](../lua.md), "Game events"). Each has a patch point at the same
place for a fragment. [The point reference](../../patch-point-reference-mahosuku.md) says what holds at each. All have the point's
name but two: `mahosuku.data.layered` is at `mahosuku.boot.data_layered`, and `mahosuku.battle.began` at
`mahosuku.battle.laid_out`. An eighteenth point, `mahosuku.battle.pictures_loaded`, has no event.

| Event | Fields | When |
|---|---|---|
| `mahosuku.data.layered` | none | the tables are written, at each start of the game and each load |
| `mahosuku.start.written` | none | the values for a new game are written, before each title |
| `mahosuku.game.started` | `carried_over` | a play begins, before the prologue |
| `mahosuku.game.cleared` | `stored` | a play is won, and the title comes next |
| `mahosuku.section.chosen` | `section` (rw) | the next section of the story is about to begin |
| `mahosuku.item.added` | `item`, `count`, `held` (rw) | an item went into the bag or out of it |
| `mahosuku.stars.counted` | none | a page has worked out フローラ's stars to show them |
| `mahosuku.battle.chosen` | `enemy` (rw) | a battle begins, and nothing is laid out yet |
| `mahosuku.battle.began` | `enemy` | both sides are laid out, and nothing is drawn yet |
| `mahosuku.enemy.decided` | `enemy`, `routine`, `special` (rw), `item` (rw), `attack` (rw) | the enemy has chosen what to do |
| `mahosuku.attack.reckoned` | `attacker`, `damage` (rw) | a roulette has stopped |
| `mahosuku.battle.item_used` | `side`, `item`, `damage` (rw) | a side uses an item |
| `mahosuku.battle.done` | `enemy`, `result`, `next` (rw) | a battle is over |
| `mahosuku.animation.filled` | `animation` | a battle animation is about to play |
| `mahosuku.training.began` | `days` (rw) | the training begins |
| `mahosuku.training.level_gained` | `colour`, `level` (rw) | a round of it went well |
| `mahosuku.training.done` | `section` (rw) | it is over, and the story goes on with `section` |

**What the numbers mean:** a `section` is the chapter × 20 and its place in the chapter, the prologue being chapter 0. A `side` or
an `attacker` is 0 for フローラ and 1 for her enemy. `result` is 0 won, 1 lost, and 2 when the time ran out. `damage` is in stars,
0 for a miss to 5.

- **A load** raises `mahosuku.data.layered` alone. The save's own values are back by then, so a handler that writes a level there
  takes the save's away.
- **To change what an enemy does,** write `attack` in `mahosuku.enemy.decided`: the stars it stakes, 1 to 3, and 65536 × (colour +
  1) more to name the colour. `special` and `item` come before the attack, 0 for none.
- **To send the story elsewhere,** write `section` in `mahosuku.section.chosen`. A section that no chapter has leaves the game with
  an empty screen.
- **What you give at the start** belongs into `mahosuku.game.started`. What `mahosuku.start.written` gives is gone again when the
  player takes over an earlier play's values.

**The helpers** change the game as it does itself:

```lua
local game = require("mahosuku-base")
game.give_item(6, 1)            -- an 輪命の聖杯 into the bag; returns how many went in. Takes some away with a number below 0
game.raise_level(2, 1)          -- フローラ's level in blue goes up by one for good; returns the level, 1 to 20
game.raise_affection(4, 5)      -- クロイツ and マリア come closer; a choice of the game gives 5
game.restore_stars(1, 0, 2)     -- in a battle: her enemy gets two red stars back, as far as it has lost some
```

- `give_item` keeps the game's limits: 9 of an item, and 1 of ガブキチ召喚 and of each accessory. It does not raise
  `mahosuku.item.added`.
- None of the four runs a script of the game, so they work in the driver's console too.

All seventeen were raised in a run of the port (the
[mahosuku-base-events](../../../tools/drive/scenarios/port/mahosuku-base-events.steps) scenario, 2026-12-28), with a data file, a
save and its load, a battle, a round of the training, the end of the game and a second play. `ModLuaLinkTests` checks that each
has its place in the installed scripts.

## A test start

[example.mahosuku-test-start](../../../oms/examples/mods/example.mahosuku-test-start/) turns the title's Quit into a start in the
second chapter, with the battle against 猛悪なる牙. フローラ has level 7 in each colour and one of each item for a battle. It works
in the original too: exported, it opens the same battle there (the
[mahosuku-test-start](../../../tools/drive/scenarios/mahosuku-test-start.steps) scenario, 2026-12-28).

The driver's console can send the game on from there, with a mod in the stack that requires `mahosuku-base`. This one picks the
section after the battle and leaves the enemy one star:

```lua
local t = maid.names.table
t("battle_result_sections")[0] = 40
t("battle_stars")[1][0], t("battle_stars")[1][1], t("battle_stars")[1][2] = 0, 1, 0
```

`story_flags[1] = 1` is a switch the chapters themselves ask for: a section begins at its end then, without its scene.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE01.DAT` to `SAVE40.DAT`, each with its
  picture (`.STH`), `SAVE00.DAT` for the quick save, `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the
  profile's `SAVE` folder. The original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's disc brings such a file with its own
  volumes and message speed, and a new profile starts from the one in the game's folder. The game has no options page; 設定 in the
  menu bar has them all. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, those that Auto turns among them. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and the
  second button on the text window skip the marked ones alone.
- **A click ends a skip**, as the button goes down.
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons on the text window page through the messages
  shown before.
- **What a save holds:** the integer globals below `0xcb0`, the string globals below `0x66`, and the scripts that were
  running, by number. The tables of the boot lie above those, so a startup script's change holds after a load
  ([魔法が世界を救います！'s data tables](../../mahosuku-data-tables.md), "Where the data is").

## Exporting to the original

`OME-Tool omp export` writes what the original takes: the changed scripts, and for a mod with new files a catalog of its own
(`APPEND01.AAI` and `APPEND01.ALF`, with the mark `S3AC324` of this game's engine). Put them into a copy of the game. The
original mounts the catalog beside its own files. The first mod's catalog is selector 1, and its scripts read `$1$…` in the
locator and the driver. An exported script that update 1.01 changed takes the place of the update's loose file.

- **From source:** `tools/native_scratch.py --game mahosuku --name NAME --overlay FILE …` makes such a copy, and the driver
  starts it with
  `py -3.11 -X utf8 tools/drive.py --game mahosuku native start --exe build/games/mahosuku/native-scratch-NAME/AGE.EXE`.

## Examples

- [example.mahosuku-prologue-line](../../../oms/examples/mods/example.mahosuku-prologue-line/): the first mod, a page before the
  prologue's first.
- [example.mahosuku-new-scene](../../../oms/examples/mods/example.mahosuku-new-scene/): a scene of its own and a startup script
  that renames an item. The scene's second page shows the new name.
- [example.mahosuku-new-enemy](../../../oms/examples/mods/example.mahosuku-new-enemy/): a new enemy with a routine and an item, by a
  data file, its face by a fragment, and from Lua where フローラ meets it and what the item does.
- [example.mahosuku-event-log](../../../oms/examples/mods/example.mahosuku-event-log/): a Lua mod that logs the events of
  `mahosuku-base` with their fields, and gives フローラ something when a play begins.
- [example.mahosuku-test-start](../../../oms/examples/mods/example.mahosuku-test-start/): the test start above.
