# Modding Mahou ga Sekai o Sukuimasu!

魔法が世界を救います！-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#mahou-ga-sekai-o-sukuimasu).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at the
first chapter's opening: the battles, the training and the rest of the story have not been played on both. Nothing here can be
modded yet.

## Install and options

The install this guide was written against is at update 1.01. It holds AGE 3.32A, the catalog `SYS3INI.BIN`, five archives
(`DATA1.ALF` to `DATA5.ALF`), no append catalog, and three loose scripts, which are the update. AGE opens a loose file named for
a record before it reads the record from the archive, and so does the port. The game has 102 scripts, all of revision `SYS3324`.

| Install | Options |
|---|---|
| 魔法が世界を救います！ | `--game mahosuku --game-root DIR` |

- **From source:** the conventional install is `games/mahosuku/` beside the repository, so `--game-root ../games/mahosuku` from
  `age-reimpl/`.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE01.DAT` to `SAVE40.DAT`, each with its
  picture (`.STH`), `SAVE00.DAT` for the quick save, `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the
  profile's `SAVE` folder. The original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's disc brings such a file with its own
  volumes and message speed, and a new profile starts from the one in the game's folder. The game has no options page; 設定 in the
  menu bar has them all. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original, those that Auto turns among them. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and the
  second button on the text window skip the marked ones alone.
- **A click ends a skip**, as the button goes down.
- **The text view:** the Left and Right keys, the mouse wheel and two of the buttons on the text window page through the messages
  shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game mahosuku port start`. Its points for the game are in
  [the driver's 魔法が世界を救います！ file](../../../tools/drive/mahosuku.toml).
