# Modding Genrin no Kishougun 2

幻燐の姫将軍2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#genrin-no-kishougun-2).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the first scene: the map, the battles and the rest of the story have not been played on both. Nothing here can be modded
yet.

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
- The original does not ask for the game's disc, and neither does the engine. The image of it is not read.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), and `SAVE.DAT` for what every play shares. They sit in the profile's `SAVE` folder. The original keeps
  them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page, the page a new game
  begins with and 設定 in the menu bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **No message is marked as read**, as in the original, so there is no skip of read messages alone.
- **The text view:** the Left and Right keys, the mouse wheel and the two arrows at the window's lower right page through the
  messages shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game pg2 port start`. Its points for the game are in
  [the driver's 幻燐の姫将軍2 file](../../../tools/drive/pg2.toml).
