# Modding Minna Daisuki Kozukuri Banchou

みんな大好き子づくりばんちょう-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#minna-daisuki-kozukuri-banchou).

The engine runs the game from its logo through the title into the prologue, but not yet all of it, and it does not save.
Nothing here can be modded yet.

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
