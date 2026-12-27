# Modding Kuutei Senki

空帝戦騎-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#kuutei-senki).

The engine runs the game from its logo through the title into the first scene, but not yet all of it, and it does not save.
Nothing here can be modded yet.

## Install and options

The install this guide was written against holds AGE 3.21F, the catalog `SYS3INI.BIN`, five archives (`DATA1.ALF` to
`DATA5.ALF`), no append catalog, the opening movie `OP.mpg`, an image of the game's disc, 58 loose scripts and 7 loose
pictures. AGE opens a loose file named for a record before it reads the record from the archive, and so does the port, so a
loose script is the one that runs. The game has 419 scripts, all of revision `SYS3321`.

| Install | Options |
|---|---|
| 空帝戦騎 | `--game kuutei --game-root DIR` |

- **From source:** the conventional install is `games/kuutei/` beside the repository, so `--game-root ../games/kuutei` from
  `age-reimpl/`.
