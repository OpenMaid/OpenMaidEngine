<!-- DO NOT EDIT -- generated from vm-map/patch-points-soukaiv.toml by tools/patch_points_build.py --build -->
# Named patch points — soukaiv (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `soukaiv.boot.data_layered`

Script: `INIT2.BIN`

INIT2's exit: the seven table scripts have written the scenes, the speakers and their voices, the information pages and the gallery, and INIT2 itself the layers' objects. Nothing has used them yet. SYSTEM4 runs INIT2 at every start of the game, when a play ends and the title comes back, and at every load, before the op that takes the load back into its scene. The tables lie above the saved prefix (0x1c96), so a save holds none of them. The game has no append catalogs and does not run op 0x143, so the link puts the call that runs the mods' startup scripts here: no save has INIT2 on its stack.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:d2fe90ab051314b2d2c142711538186e504185a22927d965365bcb189c12441e` | `0x56` |

## `soukaiv.choice.answered`

Script: `BUNKI.BIN`

BUNKI's exit: a choice was answered, and choice_result is the value of the line chosen, or -1 when the time ran out. The scene branches on it next. The lines are cleared already.

| Revision | Site |
|---|---|
| `sha256:10de94ac0ff9976ba019e1924766539ee31a74ae961f3272a4c13837db1b7734` | `0x10cb` |

## `soukaiv.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins. SCJUMP has found its first scene, 0, so scene_script_id is set and system_mode is 1. TITLE leaves next, and SYSTEM4 runs the scene, or what a mod has put in its place.

| Revision | Site |
|---|---|
| `sha256:cf3d95cadaee2c71f79a501d58c3e69991077a01832db72aae5532b14b4a21e5` | `0x8` |

## `soukaiv.scene.entered`

Script: `SYSTEM4.BIN`

SYSTEM4 is about to run a scene: scene_id is its number and scene_script_id its script, which SYSTEM4 takes from here on. A load goes on inside the scene and does not come here. The gallery runs its scenes by itself and does not come here either.

| Revision | Site |
|---|---|
| `sha256:c755a99acc1d6dced6bb8c3dccc3ff82e7fe34a92749321dd6cc505565df1c1b` | `0x2a7` |

## `soukaiv.story.searched`

Script: `SCJUMP.BIN`

SCJUMP's exit: it has looked for the next scene of the story, the first in its order whose story_flags are not 1. When it found one, scene_id is that scene, scene_script_id its script and system_mode 1. When it found none, all three are as they were, and SYSTEM4 comes here with scene_script_id 0, which ends the game with a note for its makers. The order is in SCJUMP's code.

| Revision | Site |
|---|---|
| `sha256:bc3aa363b4d78b62cad47035053b46897eced5b4a2eed39035bae8527376f040` | `0x1106` |
