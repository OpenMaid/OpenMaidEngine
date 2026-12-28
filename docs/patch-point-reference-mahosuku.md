<!-- DO NOT EDIT -- generated from vm-map/patch-points-mahosuku.toml by tools/patch_points_build.py --build -->
# Named patch points — mahosuku (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `mahosuku.animation.filled`

Script: `BTANINIT.BIN`

BTANINIT's exit: clip holds what battle_animation is made of, a clip for each of its three layers, by battle_animation_clips, or nothing in a layer that has none. BTL plays the clips next. It runs BTANINIT for each attack, item and special action that is shown.

| Revision | Site |
|---|---|
| `sha256:af8126c98b647f208d279d32deb675faf273ca05e3f3a21d67be24762e73e134` | `0xc421` |

## `mahosuku.attack.reckoned`

Script: `BTL.BIN`

A roulette has stopped: battle_damage is how many stars the attack takes, 0 for a miss to 5, and acting_side attacks other_side. What a mod writes to battle_damage, 0 to 5, is what the attack takes, and picks the animation. The stars go next, or the attacker's where a mirror stands (battle_shields 7). A special attack does not come here.

| Revision | Site |
|---|---|
| `sha256:f0ed69ca91b8733b840594f8d86eca78b9521a93b65f5be65d79668f8ba4e3d2` | `0x1065` |

## `mahosuku.battle.chosen`

Script: `SETENP.BIN`

SETENP's first instruction: a battle begins, and battle_enemy is the combatant フローラ meets. What a mod writes there is whom she meets instead: her stars, pictures, routine and time limit come from battle_enemy, after this. battle_result_sections has the sections that follow. A battle that begins again comes here again.

| Revision | Site |
|---|---|
| `sha256:752fd092d98df0dc18907c8ccceeee108b55b7bfbdd2adf20f2060a94e5a7ec2` | `0x0` |

## `mahosuku.battle.done`

Script: `BTL.BIN`

The battle is over and the screen is black: battle_result is 0 for a victory, 1 for a defeat and 2 when the time ran out, and enemies_beaten[battle_enemy] is 1 unless it was a defeat. battle_result_sections[battle_result] is the section that comes next, 0 for the same battle once more. What a mod writes there is where the story goes on.

| Revision | Site |
|---|---|
| `sha256:f0ed69ca91b8733b840594f8d86eca78b9521a93b65f5be65d79668f8ba4e3d2` | `0x3c4e` |

## `mahosuku.battle.item_used`

Script: `BTL.BIN`

acting_side uses the item in item_chosen: 1 to 8 in the game, and ITEM has taken it out of the bag. The effect comes next, for the numbers BTL knows. An item of a mod shows its animation and does nothing else by itself, so its effect is the mod's to write: battle_damage, 1 to 5, makes it an attack that takes so many stars, and battle_stars gives some back. The enemy's items come here too, and the one that saves フローラ from a defeat.

| Revision | Site |
|---|---|
| `sha256:f0ed69ca91b8733b840594f8d86eca78b9521a93b65f5be65d79668f8ba4e3d2` | `0xb7d` |

## `mahosuku.battle.laid_out`

Script: `SETENP.BIN`

SETENP's exit: a battle begins, and what each side brings is set: battle_combatants (1 フローラ, and battle_enemy), battle_stars and battle_max_stars, battle_affinities and battle_attack_seconds, by side: 0 the player, 1 the enemy. The roulettes are made and the pictures loaded next, and nothing is drawn yet.

| Revision | Site |
|---|---|
| `sha256:752fd092d98df0dc18907c8ccceeee108b55b7bfbdd2adf20f2060a94e5a7ec2` | `0x17f` |

## `mahosuku.battle.pictures_loaded`

Script: `BTL.BIN`

A battle's pictures are loaded, and nothing is drawn yet: surface 0x31 has the background, 0x32 to 0x34 フローラ and 0x35 to 0x37 the enemy (waiting, acting, hit), and 0x38 and 0x39 their balloons. 0x30 is one sheet with the faces the battle opens and ends with, 400 by 300 each and four in a row, by combatant id from 1. The cells of 22 to 24 are plain green there: an enemy of a mod draws its face into its own here.

| Revision | Site |
|---|---|
| `sha256:f0ed69ca91b8733b840594f8d86eca78b9521a93b65f5be65d79668f8ba4e3d2` | `0x1b85` |

## `mahosuku.boot.data_layered`

Script: `SYSTEM3.BIN`

After SYSTEM3 has run INIT2, which runs the seven table scripts. The game has no append and no script that runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/mahosuku-data-tables.md, "The start" and "Saved state"). At a boot SYSTEM3 goes on to LOGO and OP, then to INIT, which writes the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:497fdf48bd284ea91d819342542627c4c860f6070a0ca830efa064fbcd753709` | `0xf9` |

## `mahosuku.enemy.decided`

Script: `RTN.BIN`

RTN's exit: the enemy has gone through its routine and decided: current_routine is the routine, and current_routine_step the last step that was tried. routine_special is its special action, item_chosen the item it uses and routine_attack its attack, 0 for each it does not do. What a mod writes there is what the enemy does, in that order. Control reaches here each time the enemy's gauge is full, which takes battle_attack_seconds[1] seconds.

| Revision | Site |
|---|---|
| `sha256:e708d970b5582787b791a39ce7075259afcf45a1649ea185c0455341710088dc` | `0x1e5` |

## `mahosuku.game.cleared`

Script: `GAMECLEAR.BIN`

A play is won: game_cleared and enemies_beaten are in the shared profile, and the player has answered whether the next play may take over from this one (carry_over_stored). The message window closes next, and the title comes back.

| Revision | Site |
|---|---|
| `sha256:03ceb4584516de3ed256c8b88085dde92346ca3629dd644129ba020d9f72058f` | `0x2b8` |

## `mahosuku.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins, at section 0 (story_section), the start of the prologue. carry_over_used is 1 when the player took over a finished play's levels, items and accessory, and levels, item_counts and accessory are those then. TITLE runs GAMESTART, and SYSTEM3 looks for the chapter's script next.

| Revision | Site |
|---|---|
| `sha256:528ac314cd4c7c76b1c385b0b9714a3981ccfeaefdda977ef35aae05e34babd4` | `0x2da` |

## `mahosuku.item.added`

Script: `ADDITEM.BIN`

ADDITEM's exit: item_chosen went into the bag, item_amount of it, below 0 for a loss: item_counts and item_seen are written, and the count is held to what the bag takes. INIT and the scenes give items this way. A use does not come here: ITEM takes one off by itself.

| Revision | Site |
|---|---|
| `sha256:e2f4870af5d037e2cf394b27a546d7b2463181cf21bbc2c6f311e4cf6f4ca2d6` | `0x79` |

## `mahosuku.section.chosen`

Script: `SCSELECT.BIN`

story_section is the section that comes next, and SCSELECT finds the chapter's script for it from here on (chapter_script_id, by story_section / 20). What a mod writes to story_section is where the story goes on, in another chapter too. SYSTEM3 runs SCSELECT before every section, after a battle and after the training too, but not when a save is loaded: the engine goes on within the chapter's script then.

| Revision | Site |
|---|---|
| `sha256:b0628caabff0a825d4d2ad1102f33c194fb3ae4264b9d9692f93651003592d94` | `0x4b` |

## `mahosuku.stars.counted`

Script: `SETSTAR.BIN`

SETSTAR's exit: stars holds フローラ's stars, by colour and by what they come from: levels, level_changes and what the accessory adds. STATUS, ITEM, SAVE, TRAIN and COUNTSTAR, which asks for a scene, take them from there. A battle counts its own (mahosuku.battle.laid_out).

| Revision | Site |
|---|---|
| `sha256:deccf2f6d3d93170338fdb08ab06a28569762610df1580d1ca9a9cc8edb1eff4` | `0x1dd` |

## `mahosuku.start.written`

Script: `INIT.BIN`

INIT's exit: the values a new play starts with are written: levels, from combatant 1, and the items it holds, in item_counts. SYSTEM3 runs INIT before each TITLE, so control reaches here at a boot and each time the title comes back. A load does not come here: it brings the save's values.

| Revision | Site |
|---|---|
| `sha256:7b8ad60f05cdc42219d8f4b7a4a53c15ce2ff37e8dde310d63312b76584ea04d` | `0x5e` |

## `mahosuku.training.began`

Script: `TRAIN.BIN`

The training begins: training_length is how many days it has, 30 or what the scene asked for. What a mod writes there is how long it lasts. It ends when the days are used up, or when the player ends it.

| Revision | Site |
|---|---|
| `sha256:618fb62ca94db598a39a2fbcccde8b34b6b2826e6cff6070955e0d75542f55f6` | `0x13` |

## `mahosuku.training.done`

Script: `TRAIN.BIN`

TRAIN's exit: the training is over, and system_mode is 1: the story goes on with story_section, which the scene set before the training.

| Revision | Site |
|---|---|
| `sha256:618fb62ca94db598a39a2fbcccde8b34b6b2826e6cff6070955e0d75542f55f6` | `0x190a` |

## `mahosuku.training.level_gained`

Script: `TRAIN.BIN`

A round of the training went well: levels[training_colour] is raised already, by 1, or by 2 to 4 with an incense. SETSTAR counts the stars next, and the page shows what came in, so that what a mod adds to that level is shown too. A round that fails does not come here.

| Revision | Site |
|---|---|
| `sha256:618fb62ca94db598a39a2fbcccde8b34b6b2826e6cff6070955e0d75542f55f6` | `0xce7` |
