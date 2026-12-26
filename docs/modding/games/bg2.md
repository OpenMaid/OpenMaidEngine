# Modding Ikusa Megami 2

戦女神2-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#ikusa-megami-2).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at
the prologue: the map, the battles and the rest of the story have not been played on both. Nothing here can be modded: the
mod tools do not write the files of SYS3, the generation of Eushully's engine before SYS4, so far.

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
- The original asks for the game's disc only when an archive is missing from the install. The engine never does. The
  image `MEGAMI2.ISO` is not read.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE00.DAT` and so on, each with its
  picture (`.STH`), and `SAVE.DAT` and `RT.DAT` for what every play shares. They sit in the profile's `SAVE` folder. The
  original keeps them in `SAVE` in the game's folder, where the launcher's Saves page finds them.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder. The game's own Option page and 設定 in the menu
  bar change the same values. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu bar and the 終了 dialog are the engine's own.
- **The mouse wheel does nothing**, as in the original. The Left and Right keys, and the two arrows at the window's lower right,
  page through the messages shown before.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game bg2 port start`. Its points for the game are in
  [the driver's 戦女神2 file](../../../tools/drive/bg2.toml).
