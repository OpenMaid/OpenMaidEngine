# Modding Ikusa Megami 2

戦女神2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#ikusa-megami-2).

The engine runs the game from its logos through the title into the prologue, but not yet all of it, and it does not save.
Nothing here can be modded: the mod tools do not write the files of SYS3, the generation of Eushully's engine before
SYS4, so far.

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
  `age-reimpl/`.
