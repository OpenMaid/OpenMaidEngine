# Modding Hyakusen no Jou ni Kawatareshi Toki

百千の定にかわたれし剋-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#hyakusen-no-jou-ni-kawatareshi-toki).

Script mods, new scripts and scenes, text packages, data files and Lua mods work for this game (modding level M3). Its base mod,
`hyakusen-base`, carries the script toolchain, twelve game events, three helpers and the data kind `hyakusen.tables`. The generated
page says which level it is at.

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the first pages,
the world map, a town, a labyrinth, a battle, the saves and the options. The story has not been played on both to the end.

## Install and options

The install this guide was written against holds AGE 5.02, the catalog `SYS5INI.BIN`, eight base archives (`DATA1.ALF` to
`DATA8.ALF`), three append catalogs (`APPEND01.AAI`, `APPEND02.AAI` and `APPEND12.AAI` with their `.ALF` archives), and 208 loose
game files, `GAMESTART.BIN` and `FIELD.BIN` among them. AGE opens a loose file named for a record before it reads the record from the
archive, and so does the port, so a fragment's fingerprint names the loose one. The game has 1,279 scripts (1,021 base, 258 append),
all of revision `SYS5502`.

It is the first game of its generation here. Its files hold text in UTF-16, where the earlier games' hold Shift-JIS, so a script, a
data file and a Lua mod may use any character.

| Install | Options |
|---|---|
| 百千の定にかわたれし剋 | `--game hyakusen --game-root DIR` |

- **From source:** the conventional install is `games/hyakusen/` beside the repository, so `--game-root ../games/hyakusen` from
  `age-reimpl/`. The port is `.\run-godot.cmd -Game hyakusen`, with `-Mod PATH` for a mod, and the driver
  `py -3.11 -X utf8 tools/drive.py --game hyakusen port start --mod PATH`.
- The driver's points for the game include `title.start` (Game Start), `title.load`, `title.quit`, `start.begin` (ゲームを開始する on
  the page of a new game's settings), `menu.save`, `menu.load` and `adv.next` ([the driver's file](../../../tools/drive/hyakusen.toml)).
- **A new game** opens GAMESTART, the settings. ゲームを開始する plays scene 0, which hands the prologue to the novel mode (NOVEL, game
  mode 2) for its narration, SN0000. The narration's end plays scene 1 in SC0000: the first ADV page.
- `use hyakusen.globals` names the cells the game keeps ([reference](../../global-reference-hyakusen.md)). A cell without a name is
  written by its address, as the decompiled scripts print it.

## First mod values

The values for [your first mod](../first-mod.md), on the first ADV page of a new game, after the narration:

| Step | Value |
|---|---|
| Page | The first page of scene 1 (マルク's first line), in `SC0000.BIN`. |
| Site | `0xc27` |
| Fingerprint | `sha256:f2fee3503adaa0d8074814bf16f73c0357af98ccb0ad5929b068b45e217db4ea` |

A page of this game starts at the instruction that tests the game mode (`G[0x0] == 2`, the novel mode), before it resets the text
layouts. That instruction is the site to insert a page before:

```text
oms 1
patch "SC0000.BIN" fingerprint "sha256:f2fee3503adaa0d8074814bf16f73c0357af98ccb0ad5929b068b45e217db4ea"
use hyakusen.adv

before site 0xc27 {
    "[MOD] Hello from my first mod."
}
```

The finished mod is [example.hyakusen-prologue-line](../../../oms/examples/mods/example.hyakusen-prologue-line/). In the exported
`SC0000.BIN` its line waits at `SC0000@0xc7a` and the game's own first page at `SC0000@0xced`. The driver's
[prologue line](../../../tools/drive/scenarios/hyakusen-prologue-line.steps) scenario plays both pages on the port and on native AGE,
and they are the same to the pixel (2026-12-29).

SN0000's pages are not a good place for a first line: the novel mode draws its text in batches of lines, which the prelude's template
does not do.

## Dialogue lines

The prelude's template is `line(text, speaker = none, face = none, voice = none, form = 0x0)`:

```text
マルク "「...」" (face: 0x5c)
ルイリ "「...」" (face: 0x94, voice: 0xd1)
"「...」" (speaker: 0x1c2)
"..."
```

- A **speaker** is a name of the prelude's `speaker` enum, or a number: the row of the table `speaker`. A line without one is
  narration. A speaker's number is the unit's, but not always: ヴィオレット speaks as 33 and fights as 23, and ルフィナ speaks as 35 and
  fights as 24.
- `form` picks one of the row's six names, 0 (the default) to 5: how others know the speaker. Form 0 shows the whole name instead
  while the options say so, which is how a new game starts.
- `face` is the speaker's face, a picture id. A page without one takes the last face away.
- `voice` is the voice clip, played at the volume of the speaker's voice setting and muted as the game mutes it.
- **Two speakers.** A page of this game can have two plates and two faces. The template makes a page of one; a page of two is written
  with the module's subs, as a decompiled scene shows it.
- **Letters.** The game draws in a fixed pitch. A letter outside ASCII, such as `é`, takes the width of a kanji there, on native
  AGE too. A language package that brings a proportional font avoids it.

## A scene of its own

The table `scene` gives each scene its script, and `scene_played_flags` has a flag for each one. SCINIT's numbers leave gaps, such as
7990. The flags from 8000 on keep other facts of the story, so take no number there.
[example.hyakusen-new-scene](../../../oms/examples/mods/example.hyakusen-new-scene/) adds scene 7990, which a new game shows before the
story's first one. It has three parts:

- **The scene**, `SCENE`, a new script in the form of SC0000: its header, the start of the screen, the pages, the end of the screen, and an
  `exit`. At its end it names the scene that follows (`current_scene_id = 0x0`).
- **The startup script**, `AUTO`, writes `scene[7990].script = asset "SCENE"` and names speaker 450. A data file cannot name a mod's
  script.
- **A fragment at GAMESTART's exit** names scene 7990 where the game names 0.

The game's own appends bring their scenes in another way: SCJUMP, which the game asks for the next scene at certain moments
([the data tables](../../hyakusen-data-tables.md), "The scenes"). A rule there tests `scjump_context_id` and its flags, and when
`scjump_priority` is above its own number it sets `system_mode = 0x1`, `current_scene_id` and `scjump_priority`. A mod's fragment can do
the same. No example does so yet.

**Catalogs.** The install's appends have the numbers 1, 2 and 12, so a first mod's catalog gets the lowest free one, 3: its scripts are
`$3$AUTO` and `$3$SCENE`. INIT2 runs its record 0 at every start and every load. An export writes `APPEND03.AAI` and `APPEND03.ALF` in
the game's own form, with UTF-16 names, and native AGE 5.02 mounts them.

Saving and loading work inside the scene on both targets, and the pages are the same but for the turning wait mark (the
[new scene](../../../tools/drive/scenarios/hyakusen-new-scene.steps) scenario, 2026-12-29). A load needs the mod: a save made in the
scene holds its place in `$3$SCENE`.

## Text and language packages

`omp text extract` writes a catalog for every script that draws text: 146 files with 53,747 entries for this install. The game's text uses
private-use characters (`U+E000` most, and `U+E001` and `U+E003`), which it draws with its own font. They do not show in most editors, so copy a
`source` from the extracted catalog instead of typing it; `omp text check` warns of an entry that matches nothing. The names on the
plates come from the table `speaker`, so an entry of `_global.toml` translates one wherever it is drawn.

A language package with the narration's first line, the first page of scene 1 and マルク's name was checked and run in the port
(2026-12-29): the pages read in English, and a long line breaks between words. Nothing larger has been tried on this game.

## Data edits

A data file ([data files](../data-files.md)) changes the game's record tables with no Lua and no script. `hyakusen-base` accepts the kind
`hyakusen.tables`. The boot tables are written at `hyakusen.data.layered`, after the base game and its appends. The game builds six kinds
of table when it needs them, and a file's part for one comes each time the game has written it. The comments give the game's own
values:

```toml
# data/shop.toml; the manifest names it with [[data]] kind = "hyakusen.tables", file = "shop.toml"
[item.104]
name = "[MOD] 治癒の水・小"             # 治癒の水・小

[town.1.site.2]
x = 480                                 # サンタリア商舗, at 398

[shop.1.ware.1]
price = 10                              # item 104, 100

[floor_stage.1.object.2]
params.0 = 104                          # what the chest holds, item 1701
params.1 = 3                            # and how many, 1
```

The tables, by what they hold (the generated page lists them with their fields, and [the data
tables](../../hyakusen-data-tables.md) describe them):

| Kind | Tables |
|---|---|
| Scenes and people | `scene`, `speaker`, `voice_setting`, `unit` |
| Items, skills and the battle | `item`, `skill`, `formation`, `condition`, `title`, `routine`, `target_logic`, `battle_effect` |
| The world and the field | `world_area`, `ornament`, `map`, `floor`, `land`, `object_kind`, `gathering_place` |
| Reference and goals | `mission`, `objective`, `tutorial`, `glossary_entry`, `profile`, `rule_book_entry`, `music_track` |

| Part | Is | Written each time |
|---|---|---|
| `floor_stage.<floor>.object.<n>` | what stands on a floor | the field comes up, or the small map's tip or the item page asks |
| `encounter.<group>.party.<n>` | the parties of an encounter group, with their weights | an encounter begins, or the small map's tip asks |
| `party_formation.<party>.slot.<n>` | a party's enemies, up to ten | a battle begins, or the small map's tip asks |
| `town.<town>.site.<n>` | the places of a town | the town or the world map shows it |
| `shop.<shop>.ware.<n>` | a shop's wares | the shop opens |
| `growth.<member>.level.<n>` | what a member gains at a level | the member is worked out again |

- **Nothing in these tables is saved.** A changed value is there on an old save too. What a play makes of them is saved: a member's
  level and what it learned, the stock, and what happened on each floor. A chest that was opened stays open, whatever a file says of it.
- **A flag in a table is its number + 1**, since 0 stands for none.
- **What a file does not edit:** a map's walls, ground and events, which each map's own script lays down, and SCJUMP's rules. A
  fragment changes those.
- **The shape.** `omp check` and `omp build` refuse a table, field or column the reference does not name, a number out of range and a value
  of the wrong kind, with the file's line. `omp lua-stubs --game hyakusen` writes a copy for an editor.

## Patch points and events

The named points ([reference](../../patch-point-reference-hyakusen.md)) sit where the appends' layers have run too. `hyakusen-base`
declares an event at each ([the Lua guide](../lua.md), "Game events"):

| Event | Comes | Fields |
|---|---|---|
| `hyakusen.data.layered` | at the boot and at a load, when every table is written | none |
| `hyakusen.data.ready` | when INIT2 is done | none |
| `hyakusen.play.started` | when a new game is ready, before its first scene | `difficulty`, `carried_over`, `switches`, `money` (may be written) |
| `hyakusen.map.loaded` | when a map is laid down | `map`, `drawing` (2 for the small map) |
| `hyakusen.floor.loaded` | when a floor's objects are read | `floor`, `objects` (may be written) |
| `hyakusen.encounter.loaded` | when an encounter group is read | `group` |
| `hyakusen.party.loaded` | when a party is read | `formation` |
| `hyakusen.town.loaded` | when a town's places are read | `town` |
| `hyakusen.shop.loaded` | when a shop's wares are read | `shop` |
| `hyakusen.growth.loaded` | when a member's growth is read, so often | `unit` |
| `hyakusen.battle.ready` | before a battle | `battle` (0 for an encounter); `formation`, `background`, `bgm` and `enemy_level` may be written |
| `hyakusen.battle.over` | after a battle | `battle`, `result` (0 won, 1 lost, 2 fled; may be written) |

- **The world map asks for every town it shows**, so `hyakusen.town.loaded` comes for each of them, and not only for the one the player
  enters.
- **A lost battle that must not be lost** offers to go on for money, and `hyakusen.battle.over` comes only once it is won.

Its helpers change the game through its own scripts and put back the cells they used. They run in a handler:

- `give_item(item, count)` adds to the stock, up to 99, or 1 for a key item. The game sells what goes past 99. It returns the stock.
- `teach_skill(member, skill, level)` keeps the higher of the level learned and `level`, and returns the level the member has.
- `recover_party()` fills HP and SP of everyone with the party, as a place to rest does.

In the port, three scenarios check every event: [the start of a game](../../../tools/drive/scenarios/port/hyakusen-base-events.steps),
[a town, its shop and a floor](../../../tools/drive/scenarios/port/hyakusen-base-events-play.steps), where the data file's four parts show,
and [a battle and an encounter](../../../tools/drive/scenarios/port/hyakusen-base-events-battle.steps) (2026-12-29).

## The debug menu

The title builds a menu for the developers (デバッグメニュー) that no run reaches.
[example.hyakusen-debug-menu](../../../oms/examples/mods/example.hyakusen-debug-menu/) opens it at Quit. It begins a labyrinth, the world
map or a battle with a party ready, which saves playing up to the place a mod changes.

## Examples

| Path | What it shows |
|---|---|
| [example.hyakusen-prologue-line](../../../oms/examples/mods/example.hyakusen-prologue-line/) | a line before scene 1's first page, with letters outside Shift-JIS |
| [example.hyakusen-new-scene](../../../oms/examples/mods/example.hyakusen-new-scene/) | a scene and a speaker of the mod's own, on native AGE too |
| [example.hyakusen-shop-edits](../../../oms/examples/mods/example.hyakusen-shop-edits/) | a data file with a boot part, a town's, a shop's and a floor's |
| [example.hyakusen-event-log](../../../oms/examples/mods/example.hyakusen-event-log/) | a Lua mod that logs every event and gives an item through a helper |
| [example.hyakusen-debug-menu](../../../oms/examples/mods/example.hyakusen-debug-menu/) | a fragment that takes one call out of the title |
