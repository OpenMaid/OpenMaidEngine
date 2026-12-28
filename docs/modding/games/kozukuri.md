# Modding Minna Daisuki Kozukuri Banchou

みんな大好き子づくりばんちょう-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minna-daisuki-kozukuri-banchou).

The engine has every instruction the game's scripts use, and saves and loads. Its comparison with the original stands at the
prologue: the battles and the rest of the story have not been played on both. Nothing here can be modded yet.

## Install and options

The install this guide was written against is at update 1.01 with all three official appends. It holds AGE 3.35E, the catalog
`SYS3INI.BIN`, five base archives (`DATA1.ALF` to `DATA5.ALF`), three append catalogs (`APPEND01.AAI` to `APPEND03.AAI` with
their `.ALF` archives), and five loose files (`ALLMAP.BIN`, `MP023H.AGF`, `SAVE.BIN`, `SC0000.BIN`, `SC0070.BIN`), which are
the update. AGE opens a loose file named for a record before it reads the record from the archive, and so does the port. The
game has 474 scripts (361 base, 113 append), all of revision `SYS3335`.

| Install | Options |
|---|---|
| みんな大好き子づくりばんちょう | `--game kozukuri --game-root DIR` |

- **From source:** the conventional install is `games/kozukuri/` beside the repository, so `--game-root ../games/kozukuri` from
  `age-reimpl/`.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVE01.DAT` and on, each with its picture (`.STH`),
  `SAVE.DAT` for what every play shares, and `RT.DAT`. They sit in the profile's `SAVE` folder. The original keeps them in
  `%LOCALAPPDATA%\Anastasia\みんな大好き子づくりばんちょう\SAVE`.
- **The settings** are the original's `SYS3REG.INI`, in the profile's folder (the original has it beside its `SAVE` folder). The game's own
  options page and 設定 in the menu bar both set the volumes, the message speed, the window and Auto's times. 設定, ﾊﾞｰｼﾞｮﾝ情報, the menu
  bar and the 終了 dialog are the engine's own.
- **Messages are marked as read**, as in the original. 既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ in the menu bar and the second button under the text skip the
  marked ones alone.
- **The bar under the text** comes up when the pointer is at the lower edge. A right click hides the window until the next click.
- **From source:** the driver is `py -3.11 -X utf8 tools/drive.py --game kozukuri port start`. Its points for the game are in
  [the driver's みんな大好き子づくりばんちょう file](../../../tools/drive/kozukuri.toml).
