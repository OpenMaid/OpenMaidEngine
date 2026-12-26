<!-- DO NOT EDIT -- generated from vm-map/patch-points-maidinbunny.toml by tools/patch_points_build.py --build -->
# Named patch points — maidinbunny (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `maidinbunny.entrance.taken`

Script: `FIELDEVS.BIN`

FIELDEVS's first instruction, where Elena is moved to another room: 273 scripts run it. They are the entrances and the ways back (the scripts of the cells of kind 7), the scenes that take her somewhere, and the levers that build the same room again. room_script_id is already the room she goes to, and object_x[0] and object_y[0] her place in it. The room she leaves is still on the screen, with its cells and its objects. FIELDEVS then fades out, clears the objects, calls the room's script and draws it. The exits at a room's edges (FIELDEVU, D, L, R) do not come here, and neither do the few scenes that draw the next room themselves (S_002, S_003, TOUKA).

| Revision | Site |
|---|---|
| `sha256:f630c65ed24490e4815762bd12736429a5b876952ccaf7ac205557b7e7e65509` | `0x0` |

## `maidinbunny.field.frame`

Script: `FIELD.BIN`

FIELD's loop, once in every frame it draws, about 30 times a second: the objects' scripts have run, the keys are read and Elena has moved. The status and the objects are not drawn yet, so a change made here shows in the same frame. A frame that a scene, a menu or another room ends early starts again and comes here once. Nothing comes here while such a script runs.

| Revision | Site |
|---|---|
| `sha256:7c4bb2e6bdef0410d4b2a30b14ad7fd4dd2fe60f0b5aa726fc7529565b932750` | `0x4e7` |

## `maidinbunny.game.loaded`

Script: `TITLE.BIN`

TITLE, once LOAD has come back with a save chosen: the save's cells are all in place, the load page is still on the screen, and FIELD has not started. FIELD then runs the script of the room the save was made in (room_script_id), so the room itself is written again after this. The title is the only place the game loads a save from.

| Revision | Site |
|---|---|
| `sha256:6ac96d0d8678f9afebae2033f26803216cfccf12fd00261bb623022b121fdfac` | `0x495` |

## `maidinbunny.game.started`

Script: `INIT2.BIN`

INIT2's last instruction, where every new game comes: INIT2 has written what Elena starts with (three carrots, the uniform, the duster, every boss waiting), the prologue has played or was left out, and room_script_id names the first room. Its script MAP_E07B has run once already, but TITLE goes on to FIELD, which runs room_script_id again before it draws anything. So a change made here holds from the first picture of the first room on. A load does not come here.

| Revision | Site |
|---|---|
| `sha256:ac728fcaab662cdabca2a64d28586a64e012127e02af8958a9eb52da54447d12` | `0x2c1` |

## `maidinbunny.object.beaten`

Script: `FIELD.BIN`

FIELD, where an object that can be beaten has no hit points left: current_object is its number. Its place, its picture and its flags are still what they were. FIELD then sets its hit points to 0, clears the part that touches others, calls its script once more, takes its picture away and runs its death script (object_death_script), if it has one.

| Revision | Site |
|---|---|
| `sha256:7c4bb2e6bdef0410d4b2a30b14ad7fd4dd2fe60f0b5aa726fc7529565b932750` | `0x85f` |

## `maidinbunny.room.ready`

Script: `CHECKEN.BIN`

CHECKEN's last call, where every way into a room comes after the room's own script: FIELD's start (a new game, a load), the four scrolls (FIELDEVU, D, L, R), an entrance or another move (FIELDEVS), and what builds a room again (FIELDEVE, A, K, N, RTNB, TOUKA, DA1_G05E). The room's cells and objects are all written, and the enemies beaten a moment ago are left out. The room's two pictures are not loaded yet, and nothing of it is drawn. The pictures of its objects are loaded, and the call that follows (FIELDNT) darkens them at night. Two scenes, S_002 and S_003, draw a room themselves without coming here.

| Revision | Site |
|---|---|
| `sha256:f80d1430714cf7eb1e6b2ae15028cec54d894045405af2a66c641d6da0701ec6` | `0x126` |
