# Modding Minefukaki Se ni Tayutau Uta

峰深き瀬にたゆたう唄-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minefukaki-se-ni-tayutau-uta).

The engine runs the game from its logo through the title into the first scene, but not yet all of it, and it does not save.
Nothing here can be modded yet.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32I, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`) and no append catalog. AGE opens a loose file named for a record before it reads the record from
the archive, and so does the port: the update is 39 loose scripts, and they run instead of the archives'. The game has 2,314
scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 峰深き瀬にたゆたう唄 | `--game tayuuta --game-root DIR` |

- **From source:** the conventional install is `games/tayuuta/` beside the repository, so `--game-root ../games/tayuuta` from
  `age-reimpl/`.
