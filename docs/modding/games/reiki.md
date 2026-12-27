# Modding Meishoku no Reiki

冥色の隷姫-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#meishoku-no-reiki).

The engine runs the game from its logo through the title into the first scene, but not yet all of it, and it does not save.
Nothing here can be modded yet.

## Install and options

The install this guide was written against holds AGE 3.30D, the catalog `SYS3INI.BIN`, five archives (`DATA1.ALF` to
`DATA5.ALF`), no append catalog, the opening movie `OP.mpg` and 14 loose pictures. AGE opens a loose file named for a record
before it reads the record from the archive, and so does the port. No script is loose, so the archives' scripts run. The
game has 461 scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 冥色の隷姫 | `--game reiki --game-root DIR` |

- **From source:** the conventional install is `games/reiki/` beside the repository, so `--game-root ../games/reiki` from
  `age-reimpl/`.
