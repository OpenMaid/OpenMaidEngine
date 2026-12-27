# Modding Genrin no Kishougun 2

幻燐の姫将軍2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#genrin-no-kishougun-2).

The engine runs the game from its logo through the title into the first scene, but not yet all of it, and it does not save.
Nothing here can be modded yet.

## Install and options

The install this guide was written against holds AGE 3.09H, the catalog `SYS3INI.BIN`, six archives (`DATA1.ALF` to
`DATA6.ALF`), one append catalog (`APPEND.AAI` with `APPEND.ALF`, selector 1), an image of the game's disc, loose scripts and
18 loose pictures. AGE opens a loose file named for a record before it reads the record from the archive, and so does the
port, so a loose script is the one that runs. The game has 572 scripts, 21 of them the append's, all of revision `SYS3309`.

| Install | Options |
|---|---|
| 幻燐の姫将軍2 | `--game pg2 --game-root DIR` |

- **From source:** the conventional install is `games/pg2/` beside the repository, so `--game-root ../games/pg2` from
  `age-reimpl/`.
