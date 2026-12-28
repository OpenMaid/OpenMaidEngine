# Modding Mahou ga Sekai o Sukuimasu!

魔法が世界を救います！-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#mahou-ga-sekai-o-sukuimasu).

The engine runs the game from its logo through the title into the first chapter, but not yet all of it, and it does not save.
Nothing here can be modded yet.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32A, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, and three loose scripts, which are the update. AGE opens a loose file named for
a record before it reads the record from the archive, and so does the port. The game has 102 scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 魔法が世界を救います！ | `--game mahosuku --game-root DIR` |

- **From source:** the conventional install is `games/mahosuku/` beside the repository, so `--game-root ../games/mahosuku` from
  `age-reimpl/`.
