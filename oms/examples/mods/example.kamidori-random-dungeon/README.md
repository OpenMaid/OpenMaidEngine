# Shifting tunnels (Kamidori)

Five floors in ユイドラ鉱脈, 変幻の坑道, whose rooms, doors, enemies and treasure are drawn anew each time the party
sets out. Each floor is for a range of levels: 浅層 1 to 20, 中層 21 to 40, 深層 41 to 60, 最深層 61 to 80 and 奈落 81
to 99. They are listed as soon as the mine is. The floor is won by taking the 拠点 in its last room and lost with the
party's own.

It is an example of a mod that needs more than one kind of file. It targets `extended`, so it runs in the port only.

## What each file does

| File | What it is |
|---|---|
| `data/stages.toml` | A data file of `kamidori.tables`: the five floors in the game's own record tables. It holds the stage list's entries (name, labyrinth and floor number, level, the flag that opens them, the clear's reward) and what every layout of a stage shares: its rules, its backdrops, its description and the objective panel's texts. The texts are in Japanese, as the game's are. `kamidori-base` applies it. |
| `text/en/tunnels.toml` | A text catalog: the English for the names and texts `data/stages.toml` adds ("The floors in another language", below). |
| `data/floors.toml` | A data file of the mod's own kind, `example.random-dungeon.floors`: what each floor is drawn from. Its header explains each key. |
| `shapes/floors.schema.json` | The kind's shape. The link refuses a file that does not match it, so a misspelt key is an error in `omp check`, not a floor that quietly lacks something. |
| `lua/floors.lua` | Reads the files of the kind into Lua tables, and skips a unit or an item the installed game does not have. |
| `lua/generator.lua` | Draws a layout: the rooms and doors, then what stands in them. It names no game cell. |
| `lua/dungeon.lua` | The handlers: they write a layout into the game's tables (the map, the objects, the enemies, the party's tiles, and the music and ground textures that go with them) and decide when a floor gets another. |

There is no script patch and no OMS. Nothing the mod does needs the game's bytecode changed: the game already has a
stage list, a party screen and a field, and they read tables.

## How a floor reaches the game

The game builds a floor from two scripts. MPINIT writes the floor's map for a labyrinth and floor number. STINIT
writes the stage's tables for a stage id: its rules and texts, its objects, its enemies and the party's tiles. A save
keeps the map and none of the stage's tables, so the game runs the scripts again wherever it needs them: the stage
list's preview and INFO's 獲得地点 view run STINIT, the party screen and the field run both, and the load of a save
made on a floor runs STINIT
([Kamidori's data tables](../../../../docs/kamidori-data-tables.md), "Who runs the loaders").

Neither script knows these floors, so both leave their tables empty. The mod fills them in after each has run, at two
of `kamidori-base`'s events: `kamidori.map.layered`, raised after every run of the map's loaders, and
`kamidori.stage.layered`, raised after every run of the stage's.

A stage is filled in from two places, split by one question: is it the same in every layout?

- **What every layout shares is data.** The stage's backdrops, its rules (what wins and loses it, that a cleared
  floor keeps them), its description and the objective panel's texts are records under `[stage.<id>]` in
  `data/stages.toml`. `kamidori-base` applies them at `kamidori.stage.layered`, as it does for any mod's data file,
  and no Lua of this mod touches them. Another mod changes them with a data file of its own ("Adding to a floor
  from another mod", below).
- **What a layout draws is Lua.** The map, the objects, the enemies and the party's tiles come from the layout, and
  so do two settings a data file could hold for a fixed floor: the music, drawn for each layout, and the ground
  textures, asked for by the terrains the layout has. The handlers write each cell by its name, through
  `kamidori-base`, and the manifest's `writes` lists them.

The two meet in one place. The stage's rules name the object slot of the 拠点 to take
(`victory_capture_object_slots`), and the objects are the layout's. So the generator puts the goal in slot 2 of every
layout, and the file names slot 2.

Both run at the same event and write no cell in common, so their order does not matter; the link report
(`omp check`) lists it for each place the event is raised: the file's part first, then the handler. It counts each
such place as an `interaction`, which states an order and is not a fault. The mod asks for
no capability: it names events and no script, so the report shows where it runs and it comes after the game's
appends, which write at the same places.

The map is written at `kamidori.map.layered` and not at `kamidori.stage.layered`, because INFO's view runs the
stage's loaders for other stages while the party stands on a floor. A map written there would replace the floor
under the party.

## Why the layout is kept, and when it changes

The loaders run many times for one visit, and every run must write the same floor. So the mod does not draw in the
handlers. It draws a layout once, keeps it in `maid.state.floors[stage]`, and the handlers write what is kept. `maid.state`
is saved beside each save, so a save made on a floor holds that floor: loading it puts the party back on the layout
they were on, whatever the mod has drawn since.

The mod keeps the layout itself and not a seed for it. A seed would make the save depend on the generator: change one
line of `generator.lua` and an old save's floor no longer matches the map the save holds.

A layout is spent when the party sets out on it (`kamidori.stage.ready`). The next time the stage list opens
(`kamidori.stage.list_opened`), each spent floor gets another. So the list's preview, the party screen and the field all
show one floor, and it changes between visits, not under the player.

## A save made on a floor

A save made on a floor holds the floor's map and none of the stage's tables, which only this mod writes. Loaded
without the mod, the game would build the floor from empty tables and stop at its error box. So the mod marks such a
save as needing it: its `ome.save.writing` handler (`on_save`) calls `maid.save.needs_mod` when the party is on one of
its floors. The mark is kept beside the save, in the file that holds the mod's state, and the save file itself is as
the game writes it. The port then asks before it loads the save without the mod, naming the mod and the reason it
gave, and returns to the title if the player declines
([A save that needs your mod](../../../../docs/modding/lua.md#a-save-that-needs-your-mod)).

The mod decides at each save. A save made in the workshop, or anywhere else off its floors, is not marked and loads
without the mod.

## What the game remembers of a floor

The game's save keeps, by stage id, the tiles the party has seen and held, the share of the floor it holds, the times
each object was used and whose each 拠点 is. On a new layout those would be the last layout's: fog lifted over rock,
a treasure already taken where none was. So when a floor gets another layout the mod sets them as a first visit finds
them (`forget` in `dungeon.lua`), as the game does itself on the way into a stage that was never cleared.

It leaves the clear and the reward. The game offers 撤退 only on a stage that was once cleared, and it counts a
withdrawal as a win. A reward that came back with each layout would be paid for walking in and out, so the clear's
reward pays once, as any stage's does. What a visit keeps giving is what the floor holds: its treasure, its
gathering points and the experience.

## The floors in another language

`data/stages.toml` holds the floors' names, descriptions and objective in Japanese, and `text/en/tunnels.toml` gives
them in English ([language packages](../../../../docs/modding/languages.md)). The port translates a string as it
draws it, so the tables and a save hold the Japanese whatever language the player reads.

**The file holds text, not keys.** A catalog entry is found by the text the game would draw, its `source`. This mod
has no `ja` catalog, so what the file holds is what a Japanese reader sees, and what a reader sees in any language
the mod has no catalog for. A key such as `tunnels.floor1.name` there would be on screen for both. (A package may
ship a `ja` catalog that rewrites Japanese text; the file's Japanese stays the source that every catalog matches.)
Text has a second use: three of the file's texts are the game's own wording (ステージクリア, 自軍拠点の制圧 and
味方ユニットの全滅). The catalog has no entry for them, and a language package for the game translates them on these
floors too, where its entries for them are global.

**The manifest declares the language by its tag alone** (`[[language]]` with `tag = "en"`). A package with
`text/en/` and no such table adds to a language another package defines, and the link stops when none does: the mod
would need an English package for the game beside it. With the table it links alone. The table sets no key, so it
changes nothing of a language package in the stack, whichever of the two loads first.

**The entries have no scope.** The port also looks a stored string up at the instruction that stored it, and a data
file's strings are stored by no script. A global entry reaches them wherever they are drawn: the stage list, the
objectives' panel and the clear's screen.

**A translation has to fit the room the game gives the original.** The stage list draws a name in a panel 24
half-width characters wide, and cuts the rest. So the English names give the layer as a number: 浅層 is
`Shifting Tunnels B1`, 奈落 is `Shifting Tunnels B5`. `fit = "shrink"` on an entry is the other way: it narrows the
letters, which fits a long name into the list's panel and leaves it narrow in the objectives' plate too, where it
had room.

Without a language package for the game, a player who chooses English reads these floors in English and the rest of
the game in Japanese. With one, the game's text is in that language too.

Another language is another catalog with the same sources, `text/<tag>/` in a package of its own: the language's
package for the game, or one that requires this mod.

Two texts are not translated, because the engine shows them as the mod wrote them: the reason `on_save` gives for a
save that needs the mod, and the manifest's `name` and `description`.

## Adding to a floor from another mod

The floors' definitions are a data kind, so another mod can add to them without touching this one. It requires this
mod and ships a file of the kind:

```toml
# manifest.toml
[[requires]]
id = "example.kamidori-random-dungeon"
version = ">=0.1, <1"

[[data]]
kind = "example.random-dungeon.floors"
file = "more.toml"
```

```toml
# data/more.toml: one more monster on the first floor, and a longer floor
[floor.46]
height = [10, 12]
enemy = [{ unit = 761, move = 3, battle = 1, weight = 2 }]
```

A later file's ranges replace an earlier one's, and its lists are added to it.

A floor's name, description, rules and backdrops are not of this kind: they are records of the game's own tables
(`data/stages.toml`). Another mod changes one with a `kamidori.tables` file of its own, as it would for any stage of
the game:

```toml
# data/names.toml, with kind = "kamidori.tables" in the manifest
[stage_catalog.46]
name = "変幻の坑道・入口"

[stage.46.header.0]
description_lines.2 = "入口の近くにも、時おり強い魔物が迷い込む。"
```

## Changing how floors are drawn

The numbers at the top of `generator.lua` set the rooms' sizes, how often a room is split again, how many extra doors
a floor gets and how often a dead end is filled with rock. `M.picture(plan)` draws a layout as text, which the mod
logs for each layout it draws (`diagnostics/lua.log`) and `describe(46)` returns to the console.

## Running and checking it

```
OME-Tool omp check --mod example.kamidori-random-dungeon --profile <profile>
OME-Tool omp text check --mod example.kamidori-random-dungeon --profile <profile>
```

The second reads the catalog. It warns that its 17 entries match nothing in the installed scripts, which is true of
any text a mod adds: the check knows the game's scripts and not a mod's data file
([the backlog](../../../../docs/backlog.md)).

**From source:** `tools/drive/scenarios/port/kamidori-random-dungeon.steps` drives one floor through the stage list,
the party screen, the field, a save, a clear, a second layout, a withdrawal and the load of the first layout's save.
The second visit runs in English, switched to in the town.
`kamidori-random-dungeon-load-without.steps`, beside it, then runs without the mod: it loads the save made on the
floor, reads the port's question and declines. Each header gives its commands.

## Limits

- The floors use stage ids and floor numbers 46 to 50 of labyrinth 2, which the game and its three appends leave
  free. Nothing reserves them: another mod that picks the same ones collides with this one.
- A save made on one of these floors needs the mod. The port asks before it loads one without it, and a player who
  loads it anyway reaches the game's error box for a picture it cannot read (the stage's background, which is none).
  Native AGE reads no mark and goes straight to that box. Leave the floor before removing the mod; a save made
  anywhere else loads without it.
- The clear's reward is paid once. A reward for each layout would need a story flag of the mod's own on the reward's
  row, and a mod has no way to get one yet ([the backlog](../../../../docs/backlog.md)).
