<!-- DO NOT EDIT -- generated from vm-map/patch-points-kozukuri.toml by tools/patch_points_build.py --build -->
# Named patch points — kozukuri (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `kozukuri.battle.done`

Script: `BTL.BIN`

The battle is decided: battle_result is 0 for a victory and 1 for a defeat. battle_points has what the falls and items gave, and battle_time the milliseconds left. JUDGE shows the result next, and RESULT counts the points after a victory. What a mod writes to battle_result is how it ends.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x8bc0` |

## `kozukuri.battle.field_read`

Script: `BTL.BIN`

The field's two scripts have run (map_scripts and floor_script): start_x, start_y, the objects, the grounds with their corners and kinds, the goal, and the places of the items are laid. BTL makes the units and the objects from them next.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x2d6` |

## `kozukuri.battle.fighters_chosen`

Script: `BTL.BIN`

SETORDER is through, or the battle needs none: party_fighters and party_partners have the pairs that fight, in party_order, and battle_map is the battle. Nothing of the field is loaded yet, so what a mod writes to battle_map is the battle that begins. A battle that is tried again starts later than this.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x22a` |

## `kozukuri.battle.laid_out`

Script: `BTL.BIN`

Every unit and object of the battle stands on the field: fighter_units, fighter_x, fighter_y and what each brings (fighter_guts, fighter_gains, fighter_brakes, fighter_speeds, fighter_weights, fighter_skills), by place: 0 the player's, 1 and up the enemies, 20 and up the objects. The pictures are loaded next, and nothing is drawn yet.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x9f7` |

## `kozukuri.battle.section_chosen`

Script: `BTL.BIN`

The battle is over, and story_section is the section that comes next: section_after_win or section_after_loss. What a mod writes to story_section is where the story goes on. A battle the player tries again does not come here.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x8cee` |

## `kozukuri.boot.data_layered`

Script: `SYSTEM3.BIN`

The instruction after op 0x143 in SYSTEM3. INIT2 has run the 23 table scripts, and each append's AUTORUN its copies of them; a mod's startup script runs in the same place, after the game's appends. So the tables are complete. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/kozukuri-data-tables.md, "The start" and "Where the data is"). At a boot SYSTEM3 goes on to LOGO and OP, then to INIT and TITLE.

| Revision | Site |
|---|---|
| `sha256:bbd9349df4e5449a60166283c6be2e966d497c10e460bf11eb6095edd8b7b968` | `0x154` |

## `kozukuri.fighter.fell`

Script: `BTL.BIN`

A unit has fallen and is off the field: L[0x5fab] is its place and fighter_units of it the unit. For an enemy unit_points are added to battle_points next; for the player's unit the next pair comes, if there is one. Bystanders come here too.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x45a6` |

## `kozukuri.fighter.made`

Script: `BTL.BIN`

A unit has its numbers: those of its table's row, for one of the player's the training and those of the child it goes with as well. battle_fighter is its place, and fighter_units the unit. What a mod writes to fighter_guts, fighter_gains, fighter_brakes, fighter_speeds, fighter_weights and fighter_skills holds for the battle. Control reaches here for each unit as a battle begins, and for the player's next pair when one has fallen.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x2e51` |

## `kozukuri.game.cleared`

Script: `GAMECLEAR.BIN`

A play is won: game_cleared and what a new play may take over are in the shared profile (carry_over_stored). The message window closes next, and the title comes back.

| Revision | Site |
|---|---|
| `sha256:eddbdfa0a005a6e445012cc0a1500a6aaf55335d94a840b13d3455f8c84ddbce` | `0x40e` |

## `kozukuri.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins. difficulty is chosen, and what the player took over from a won play is back: money, the units with bit 16 of unit_states, their training and what was spent on them. SYSTEM3 runs the town map next, whose search for a section (kozukuri.section.searched) finds the prologue, section 0.

| Revision | Site |
|---|---|
| `sha256:c198430c9873480f734ae708bd8aca2eaa28f9cff847e0ae4826bf47753e063b` | `0xb3c` |

## `kozukuri.home.affection_raised`

Script: `HOME.BIN`

Points are spent on home_unit: unit_money_spent is higher, and unit_affections is worked out from it, at most 100. What a mod writes to unit_affections is what counts. home_mode has bit 1 for the visit that leads to a child, whose battle depends on the affection, and bit 2 for a talk.

| Revision | Site |
|---|---|
| `sha256:08f4603d630ce3648dfa8a832c6b548349de96124198bbc268d4f25f8e9ca1f7` | `0x187d` |

## `kozukuri.home.trained`

Script: `HOME.BIN`

The points for training are spent: unit_gain_levels, unit_brake_levels, unit_speed_levels and unit_weight_levels of home_unit have their new steps, and money is lower. Control reaches here once for all the steps the player had set.

| Revision | Site |
|---|---|
| `sha256:08f4603d630ce3648dfa8a832c6b548349de96124198bbc268d4f25f8e9ca1f7` | `0x1adc` |

## `kozukuri.item.taken`

Script: `BTL.BIN`

A unit has run over an item: battle_item_near is the item, and battle_fighter the place of the unit. item_targets says whether it works on the one who took it or on others, and the effect comes next. What a mod writes to battle_item_near is the item that works.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x6279` |

## `kozukuri.place.chosen`

Script: `ALLMAP.BIN`

The player has chosen a place where something happens: place_chosen. What a mod writes there is the place that counts. Place 1 leads home; any other sets place_level to 1 and brings its section. In the ending (ending_map) the places lead to the sections of kind 7.

| Revision | Site |
|---|---|
| `sha256:27926946ac5eda6f7fda1ede1f24952e8d2566c895e515ab465882975b6f4e51` | `0xa6c` |
| `sha256:cc664cf23771548518b10fe2f4ed2e2eae7aec6cb0eb4747e183adffbe89fe76` | `0xa49` |

## `kozukuri.points.counted`

Script: `RESULT.BIN`

RESULT has counted what a victory gives: L[0xc] is the sum, 0 at least: battle_points, the battle's own (map_rewards), 3 for each child and the seconds left, less unit_points of each fighter that was taken along. The page shows the sum next and adds it to money, up to 999. What a mod writes to L[0xc] is what the player gets.

| Revision | Site |
|---|---|
| `sha256:b4caf5cdc7b3a6c0a37b700fb4de5e55e0dd18ee81080ea6af908c7d274dad0f` | `0x92` |

## `kozukuri.section.checked`

Script: `CHECKSCCOND.BIN`

CHECKSCCOND's exit: scene_allowed is 1 when every condition of the section in scene_candidate holds, and 0 when one does not. What a mod writes there is the answer. ALLMAP asks for each section of kind 6 or 7 in turn, and HOME for each talk of the chosen unit, and the first that is allowed comes.

| Revision | Site |
|---|---|
| `sha256:3b5aa8dcb8c5198d73edb10581101a8d3969c50af74baf39a5d0788f348efe94` | `0x26d` |

## `kozukuri.section.entered`

Script: `SYSTEM3.BIN`

SYSTEM3 is about to show story_section: it sets the section's flag, marks it in sections_seen and runs section_scripts of it, from here on. What a mod writes to story_section is the section that comes instead. Several sections share a script, which looks at story_section itself. A load goes on inside the scene and does not come here.

| Revision | Site |
|---|---|
| `sha256:bbd9349df4e5449a60166283c6be2e966d497c10e460bf11eb6095edd8b7b968` | `0x444` |

## `kozukuri.section.searched`

Script: `SCJUMP.BIN`

SCJUMP's exit: it has looked for a section of kind 1 (scene_search_kind, before the town map) or 2 (on going home). When it found one, system_mode is 1, story_section the section and scene_entry_label 0; when it found none, system_mode is still 2. A mod that has a section of its own for this moment writes those three here. SCJUMP's conditions are in its code, so section_kinds alone does not bring such a section.

| Revision | Site |
|---|---|
| `sha256:b68fcbbb1aafc8c9a3a5791277056edf5ecc5b692c26640f44e2401da91b0645` | `0x59fc` |

## `kozukuri.skill.used`

Script: `BTL.BIN`

A unit uses its skill: battle_fighter is its place and skill_running the skill. SKILL shows the cut-in and runs the skill's script next, from skill_scripts. The skill of a child works by itself while the gauge is full, and does not come here.

| Revision | Site |
|---|---|
| `sha256:65fdd2a23f9d411343451ae5137f8f33c4bf6babead0a4270da5829e1846ce92` | `0x65ae` |

## `kozukuri.unit.state_set`

Script: `SETCHSTATE.BIN`

SETCHSTATE's exit: call_arguments has a unit, a bit and 1 to set it or 0 to clear it, and unit_states has the change. Bit 0 means that its name is known, bit 1 that it has joined, bit 2 that it is away. After bit 1, allies and children are counted again. The scenes make a unit join this way, and the children too.

| Revision | Site |
|---|---|
| `sha256:1cca8f616f2425bfb7c68720425953932b86f199615899563ade111f51ee73eb` | `0x133` |
