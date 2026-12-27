# Modding Minefukaki Se ni Tayutau Uta

峰深き瀬にたゆたう唄-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minefukaki-se-ni-tayutau-uta).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the prologue: the maps, the battles and the rest of the story have not been played on both. Nothing here can be modded yet.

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

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), `SAVE.DAT` for what every play shares, the saves' comments among it, and `RT.DAT`. They sit in the profile's
  `SAVE` folder. The original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's disc brings such a file with its own
  volumes and message speed, and a new profile starts from the one in the game's folder. The game's own options page and 設定 in
  the menu bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, those that Auto turns among them. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and on
  the text window skips the marked ones alone.
- **A click ends a skip**, when the button is let go.
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons on the text window page through the messages
  shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game tayuuta port start`. Its points for the game are in
  [the driver's 峰深き瀬にたゆたう唄 file](../../../tools/drive/tayuuta.toml).
