# Modding Kuutei Senki

空帝戦騎-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#kuutei-senki).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the first scene: the maps, the battles and the rest of the story have not been played on both. Nothing here can be modded
yet.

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
- The original does not ask for the game's disc, and neither does the engine. The image of it is not read.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar skips those alone. Chosen on a page
  that waits, it starts with the next page.
- **A click ends a skip.**
- **The text view:** the Left and Right keys, the mouse wheel and the two arrows at the window's lower right page through the
  messages shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game kuutei port start`. Its points for the game are in
  [the driver's 空帝戦騎 file](../../../tools/drive/kuutei.toml).
