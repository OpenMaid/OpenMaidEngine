# A fixed floor (Kamidori)

A whole stage as data. This mod adds 忘れられた試掘坑 to ユイドラ鉱脈: a small floor of three rooms with a 拠点 to
take, a treasure and three enemies. It is one file of `kamidori-base`'s data kind, `kamidori.tables`, with no Lua and
no script: [`data/floor.toml`](data/floor.toml).

## What the file holds

| Part | Tables | What it is |
|---|---|---|
| The stage list's entry | `stage_catalog.40` | the name, the labyrinth and floor number, the recommended level, the story flag that opens it, the clear's reward |
| The stage's own cells | `stage.40.header.0` | backdrops, ground texture, BGM, what wins and loses the stage, the description |
| The texts | `stage.40.goal`, `stage.40.reward` | the objective panel's lines and the reward rows' labels |
| The map | `stage.40.map.0`, `stage.40.map_row` | the size in tiles, and the rows of the game's grid that are not all wall |
| The party | `stage.40.ally` | the tiles the party screen offers |
| The objects | `stage.40.object` | the party's 拠点, the 拠点 to take, a 財宝 |
| The enemies | `stage.40.enemy` | three slots, placed at the floor's start |

The file's comments say what each value does. Stage 40 and floor 40 of labyrinth 2 are free in the game and its
three appends; a mod of your own picks its own free numbers, and two mods that pick the same ones overwrite each
other (the link report shows the overlap).

## How it reaches the game

The game builds a stage from loaders that know its own stages only, and it runs them again wherever it needs a
stage's tables: for the stage list's preview, on the party screen, on the way into the floor, and when a save made
on the floor is loaded. `kamidori-base` applies the file after each run, the stage's tables at
`kamidori.stage.layered` and the map at `kamidori.map.layered`, so the stage is there at each of them
([the Kamidori guide](../../../../docs/modding/games/kamidori.md), "A stage a file adds").

## Running it

```
OME-Tool omp check --mod example.kamidori-fixed-floor --profile <profile>
```

Then enable it in a profile and open ユイドラ鉱脈's stage list once the mine is open.
[The driver scenario](../../../../tools/drive/scenarios/port/kamidori-fixed-floor.steps) drives it from a workshop
save through the stage list, the party screen, the field, a save on the floor and that save's load.

## Limits

- A save made on the floor needs the mod: loaded without it, the game finds no stage 40 and stops at its error box.
  A data file cannot mark its saves as needing it; a mod with Lua can
  ([the Lua guide](../../../../docs/modding/lua.md), "A save that needs your mod").
- The stage's id and floor number are picked by hand.
