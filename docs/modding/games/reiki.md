# Modding Meishoku no Reiki

冥色の隷姫-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#meishoku-no-reiki).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the prologue: the map, the battles and the rest of the story have not been played on both. Nothing here can be modded yet.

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

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own options page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, but for a page that Auto turns. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar skips
  the marked ones alone. Chosen on a page that waits, it starts with the next page.
- **A click ends a skip.**
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons at the window's lower right page through the
  messages shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game reiki port start`. Its points for the game are in
  [the driver's 冥色の隷姫 file](../../../tools/drive/reiki.toml).
