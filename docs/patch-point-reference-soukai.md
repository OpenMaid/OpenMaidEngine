<!-- DO NOT EDIT -- generated from vm-map/patch-points-soukai.toml by tools/patch_points_build.py --build -->
# Named patch points — soukai (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `soukai.battle.branch_chosen`

Script: `BTJUMP.BIN`

BTJUMP's exit. BTL runs it up to four times in a step, with battle_step 10 (is the battle over), 11 (the turn), 12 (the enemy) and then the command, 0 to 8. When a branch fitted, system_mode is 1, scene_id and scene_script_id are the scene it shows, and the effect_ cells what it changes, which SYSTEM4 applies right before that scene. When none did, system_mode is still 4. BBUNKI runs it too, ten times with command_windows_asked 1, and then it only fills command_windows.

| Revision | Site |
|---|---|
| `sha256:2b2df80c973eeca9c3255ea4386a6930527b0e1e378a4acd6d8d7282c0b42139` | `0x5e2ad` |

## `soukai.battle.command_given`

Script: `BBUNKI.BIN`

BBUNKI's exit: the player was asked for a command. command_chosen is 1 to 8, or 0 when none was given, and command_elapsed how many milliseconds went by, by which BTJUMP picks the branch.

| Revision | Site |
|---|---|
| `sha256:258f821d554a1f6dc76e5b78097cf0ac9e436e68accd4b92f91ab81f6a1a8728` | `0x64c` |

## `soukai.battle.effects_applied`

Script: `SYSTEM4.BIN`

The effects of a battle's branch are applied: battle_turn, battle_success, battle_alert, ship_depth, enemy_range, ship_damage, battle_situation, the flags and the affections have their new values, which the display and the next step use. The effect_ cells are cleared next, and the battle's scene follows. A battle that BTJUMP ends goes through here as well.

| Revision | Site |
|---|---|
| `sha256:d4c7354a3b72e064868319cb224f61220e9d19a353a48b20cf33aa926bfaa685` | `0x7c2` |

## `soukai.battle.step_begun`

Script: `BTL.BIN`

BTL's first instruction: a step of a battle begins, after the scene that began it or after a scene of the battle. battle is the battle, battle_step_bits what was judged already, and command_chosen the command, if bit 16 of battle_step_bits says that one was asked for. battle_turn, battle_success, battle_alert, ship_depth, enemy_range and ship_damage hold the state BTJUMP's branches ask for.

| Revision | Site |
|---|---|
| `sha256:edffd05964ae9694da8513e1148acdde47c43f63063703a56813e6f09aca8dfe` | `0x0` |

## `soukai.boot.data_layered`

Script: `INIT2.BIN`

INIT2's exit: the four table scripts have written the scenes, the speakers and the gallery, and INIT2 itself the layers' objects and the voice groups. Nothing has used them yet. SYSTEM4 runs INIT2 at every start of the game, when a play ends and the title comes back, and at every load, before the op that takes the load back into its scene. The tables lie above the saved prefix (0x18ac), so a save holds none of them. The game has no append catalogs and does not run op 0x143, so the link puts the call that runs the mods' startup scripts here: no save has INIT2 on its stack.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:b1d4ccac263e6ada04b2afb0dd8dbd06bc0ba6880452b948cac270d8410ed775` | `0x75` |

## `soukai.choice.answered`

Script: `BUNKI.BIN`

BUNKI's exit: a choice was answered, and choice_result is the value of the line chosen, or -1 when the time ran out. The scene branches on it next. The lines are cleared already.

| Revision | Site |
|---|---|
| `sha256:3e7b054b39c58522cc1d8384593971025f652bd8a82ee1d4e8bde552d9b4d7e8` | `0x10a5` |

## `soukai.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins. SCJUMP has found its first scene, 100, so scene_id and scene_script_id are set and system_mode is 1. TITLE leaves next, and SYSTEM4 runs the scene, or what a mod has put in its place.

| Revision | Site |
|---|---|
| `sha256:cf07a96d38dc6693b530ec979225c1c77729f307d00bf1e89007ea68827c502e` | `0x8` |

## `soukai.patrol.begun`

Script: `PATROL.BIN`

PATROL's first instruction: a scene has begun a patrol. patrol_kind is 1 on board or 2 in the quarters, patrol_rounds how many places may be seen (0 for no limit), and patrol_rounds_done 0. The map comes next.

| Revision | Site |
|---|---|
| `sha256:8e7a6d8cbb35e50f8a0a0a2d9e677b990ba7684872cdf51e35c460219ea16c53` | `0x0` |

## `soukai.patrol.ended`

Script: `PATROL.BIN`

PATROL's exit: patrol_over is set, and patrol_rounds_done says how many places were seen, the one that ends the patrol counted too. The chapter's title, place, date and time are back, and the scene that began the patrol goes on.

| Revision | Site |
|---|---|
| `sha256:8e7a6d8cbb35e50f8a0a0a2d9e677b990ba7684872cdf51e35c460219ea16c53` | `0x2a0` |

## `soukai.scene.entered`

Script: `SYSTEM4.BIN`

SYSTEM4 is about to run a scene of the story or of a battle: scene_id is its number and scene_script_id its script, which SYSTEM4 takes from here on. For a battle's scene the effects of the branch (effect_changes and the others) are not applied yet. A load goes on inside the scene and does not come here.

| Revision | Site |
|---|---|
| `sha256:d4c7354a3b72e064868319cb224f61220e9d19a353a48b20cf33aa926bfaa685` | `0x2b5` |

## `soukai.scene.entered_on_patrol`

Script: `PATROL.BIN`

PATROL is about to run the scene of a place, as SYSTEM4 does the others (soukai.scene.entered): scene_id is its number and scene_script_id its script. A load goes on inside the scene and does not come here.

| Revision | Site |
|---|---|
| `sha256:8e7a6d8cbb35e50f8a0a0a2d9e677b990ba7684872cdf51e35c460219ea16c53` | `0x5d` |

## `soukai.story.searched`

Script: `SCJUMP.BIN`

SCJUMP's exit: it has looked for a scene. story_search_kind says which: 1 the next scene of the story, 2 and 3 the scene of patrol_place on board and in the quarters. When it found one, scene_id is that scene, scene_script_id its script and system_mode 1. When it found none, all three are as they were: SYSTEM4 and GAMESTART come here with scene_script_id 0, MAP with scene_id 0 for each place. The conditions are in SCJUMP's code. A story search that finds nothing ends the game with an error message.

| Revision | Site |
|---|---|
| `sha256:164df2ef2acc570ed10ff066c2eb6ae02124903de0547a6fceaa9f172403d36d` | `0x44bf` |
