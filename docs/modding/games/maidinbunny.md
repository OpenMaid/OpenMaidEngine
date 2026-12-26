# Modding Maid in Bunny

めいどいんばに～-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#maid-in-bunny).

The engine runs the whole game: it has every instruction the scripts use, plays the music, and saves and loads. It is the
first game of SYS3, the generation of Eushully's engine before SYS4. The mod tools link and export mods for it, but it has no
base mod, no example and no walkthrough yet, so its modding level is still "none". "Mods so far" below has what is known.

## Install and options

The install this guide was written against holds the engine `MAIN.EXE`, the catalog `Sys3ini.bin`, one archive (`DA.ALF`),
an image of the game's disc, and five loose scripts dated June 2000, a month after the archive: `da6_g01.BIN`,
`da6_g01t.BIN`, `daa_001.BIN`, `map_c03ae.BIN` and `map_d07c.BIN`. AGE opens a loose file named for a record before it
reads the record from the archive, and so does the port, so a loose script is the one that runs. The game has 1,537
scripts and no append catalog.

| Install | Options |
|---|---|
| めいどいんばに～ | `--game maidinbunny --game-root DIR` |

- **From source:** the conventional install is `games/maidinbunny/` beside the repository, so
  `--game-root ../games/maidinbunny` from `age-reimpl/`.
- The catalog names 38 files that neither the archive nor the folder has, 14 scripts among them. `call-script` of one of
  those fails, as it does on native AGE.

## Music

The game's music is the audio tracks of its disc, 2 to 17, and no file of the install. The engine reads no drive, real or
virtual. It looks beside the game, in the folder with the catalog, for one of these:

1. **Files ripped from the disc**, in a folder `CD`: `CD/Track02.wav` to `CD/Track17.wav`, or `.ogg`. The number is the track's on
   the disc, whose track 1 is data. Rip each track with the pause that follows it, because the original plays that too
   before it repeats the track.
2. **An image of the disc**: a `.ccd` with its `.img`, or a `.cue` with one `.bin`. A `.cue` that names a file per track is not
   read.

A ripped file goes before the image's track, so one track can be replaced by a file of your own. Without either form the
game runs without music. The engine's log has a line `[audio]` that says what was found, or what is missing.

## Saves and settings

- **The saves are the original's files**, and either engine loads the other's: `SAVEA.DAT` to `SAVER.DAT` for the 18 places
  on the game's own page, and `SAVEX.DAT` for what every play shares (what has been seen, and the choices of the game's
  Option page). They sit in the profile's folder itself, not in a `SAVE` folder in it.
- **The original keeps its saves in the game's folder.** The launcher's Saves page copies them into a profile from there. To
  take a save the other way, copy the file by hand.
- **The settings are in the menu bar**, as in the original: the screen, the message speed, the music and the sound effects,
  under 設定. The game has no 設定 window. The original writes them to the Windows registry. The engine writes `SYS3REG.INI`
  in the profile's folder, and leaves the registry alone.
- **The engine's own options** (the window's size, the language, the overlays) are behind ﾊﾞｰｼﾞｮﾝ情報 in the ﾍﾙﾌﾟ menu.
- **The game is played with the keyboard:** the arrows, Z to confirm, X to go back, C to skip and V for the menu. Its Option
  page can change them.
- **It stops while another program is in front**, as the original does.

## Mods so far

- **It is a game with one file list** ([new scenes](../new-scenes.md), "Games with one file list"): AGE 0.87D reads
  `Sys3ini.bin` and no append catalogs. New scripts, pictures and sounds go after its 3,150 files, from number 3,150
  (`0xc4e`) on. The highest number is 65,535, because 15 of the
  game's scripts keep a script's number in 16 bits.
- **Nothing runs at boot.** A patch of one of the game's scripts has to run yours, such as one of `TITLE.BIN`'s entries.
- **An export** is a new `SYS3INI.BIN`, one `APPENDnn.ALF` per mod and the changed scripts. Put them into a copy of the game,
  beside `MAIN.EXE`, over its `Sys3ini.bin`. The original has loaded one with a changed title, two new scripts, a picture and
  a sound (2026-12-26).
- **Saves carry the mod list** as in other games: `SAVEA.mods.toml` beside `SAVEA.DAT`. `SAVEX.DAT`, which every play shares,
  has none.
- **What its engine leaves out:** a save holds the game's variables and no scene, so `maid.state` and the events around a
  save do not exist here. The scripts draw the text themselves, so no language package translates it. There are no data
  tables, so a mod has no data files to change them with.

## Where the game's data is

For whoever wants to read the game: [Maid in Bunny's data](../../maidinbunny-data-tables.md) says how a room, its objects,
the items, the maps and the story flags are kept, and [the global reference](../../global-reference-maidinbunny.md) names the
cells. The game keeps no data tables of its own. What a room holds is written in the room's script, and the names of items and
places are pictures.

## Differences from the original

The port differs from the original engine on purpose in a few places: the letters' edges, what a skip shows, the pace of some
effects, where the music comes from, where the settings are kept, how mods are loaded, and some of the menus.
[The engine's reverse engineering](../../engine-re.md), "Where the port differs from 0.87D on purpose", lists each with the
reason.
