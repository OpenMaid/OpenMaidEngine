# Modding Maid in Bunny

めいどいんばに～-specific facts for the generic guides. The identity block (game id, engine ABI) is generated on
[the games page](README.md#maid-in-bunny).

The game is being added, and nothing here can be modded yet. The engine runs the opening, the title and the first pages of a
new game, with music. Saving to a slot and the options page come later. It is the first game of SYS3, the generation
of Eushully's engine before SYS4.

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

## Differences from the original

The port differs from the original engine on purpose in a few places: the letters' edges, what a skip shows, the pace of some
effects, and where the music comes from. [The engine's reverse engineering](../../engine-re.md), "Where the port differs from
0.87D on purpose", lists each with the reason.
