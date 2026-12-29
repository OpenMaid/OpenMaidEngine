# Modding Hyakusen no Jou ni Kawatareshi Toki

百千の定にかわたれし剋-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#hyakusen-no-jou-ni-kawatareshi-toki).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original covers the first pages, the
world map, a town, a labyrinth, a battle, the saves and the options. The story has not been played on both to the end. The game has no base
mod yet, so nothing here can be modded.

## Install and options

The install this guide was written against holds AGE 5.02, the catalog `SYS5INI.BIN`, eight base archives (`DATA1.ALF` to
`DATA8.ALF`), three append catalogs (`APPEND01.AAI`, `APPEND02.AAI` and `APPEND12.AAI` with their `.ALF` archives), and 208 loose
game files. The port opens a loose file named for a record before it reads the record from the archive. The game has 1,279 scripts (1,021 base, 258 append), all of revision `SYS5502`.

It is the first game of its generation here. Its files hold text in UTF-16, where the earlier games' hold Shift-JIS, so a script
may use any character.

| Install | Options |
|---|---|
| 百千の定にかわたれし剋 | `--game hyakusen --game-root DIR` |

- **From source:** the conventional install is `games/hyakusen/` beside the repository, so `--game-root ../games/hyakusen` from
  `age-reimpl/`.
