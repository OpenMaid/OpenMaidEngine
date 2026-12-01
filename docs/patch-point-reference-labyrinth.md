<!-- DO NOT EDIT -- generated from vm-map/patch-points-labyrinth.toml by tools/patch_points_build.py --build -->
# Named patch points — labyrinth (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `labyrinth.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 (INIT2@0x281). Every layer has written its data: INIT2's constants (INIT2@0x0 to 0x14f), the 40 base *INIT scripts (INIT2@0x154 to 0x1c9), INIT2's hook chains and lists (INIT2@0x1cc to 0x27b), then each append's AUTORUN, $1$AUTORUN and $2$AUTORUN, which runs its $n$*INIT layers, fills its slot of the chains and lists and sets its bit of installed_appends_mask. INIT2 goes on to give each voice setting CVINIT's values where the shared profile left none (INIT2@0x281 to 0x32c), and to put back what a save needs: in a scene the weather (INIT2@0x32f to 0x33d); in a scene or NOVEL the picture slots, through the CSINIT chain, the event picture, through the EVINIT chain, and the polygons (INIT2@0x340 to 0x41f); the voice (INIT2@0x422); in a stage the stage, its map, hall and objects (SETSTAGE, which walks STINIT, SETMAPTEX, SETHALLTEX, SETOBJ and RESETMAPAN, INIT2@0x42c to 0x43f); COUNTGEM (INIT2@0x442); and on a load (load_restore_pending) the BGM and its positions (INIT2@0x445 to 0x783). It sets boot_done last (INIT2@0x788). The boot tables lie above the saved prefix (G[0xecfc3], GS[0xcaa]), so a save holds none of them: SYSTEM4 runs INIT2 on every boot and again while a load restores (SYSTEM4@0x2cd, before the restore point at SYSTEM4@0x314), so control reaches here again then, with the save's cells back.

| Revision | Site |
|---|---|
| `sha256:55616d4b5ee2a963c96ee1472fe3f3c524af9155d7444d07cca7bae68451f406` | `0x281` |

## `labyrinth.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit. Every data table is built: the 40 base *INIT scripts, INIT2's constants, hook chains and lists, the appends' $1$AUTORUN and $2$AUTORUN and their layers (op 0x143), and INIT2's own work after them (labyrinth.boot.data_layered): the voice settings, on a load the scene's pictures, the stage and the BGM put back, and boot_done. An edit made here comes after that work. SYSTEM4 runs INIT2 on every boot and again while a load restores, so control reaches here again then.

| Revision | Site |
|---|---|
| `sha256:55616d4b5ee2a963c96ee1472fe3f3c524af9155d7444d07cca7bae68451f406` | `0x78d` |

## `labyrinth.experience.after_calculation`

Script: `ADDEXP.BIN`

One experience award to one member, after its bonus and before it is applied (ADDEXP@0x26a). The caller has set the two amounts, experience_award_amounts: COMMITBTL after a fight (COMMITBTL@0x374..0x38e) and FIELD after an attack on several targets or a skill used in the stage (FIELD@0x8cf9..0x8da6, @0x77f5..0x7843, @0x8dda..0x8e28). ADDEXP goes through the battle slot (current_battle_slot) and, when it is a union, its partner (slot_union_partners): local L[0x5] is the member, 0 or 1, L[0x10] its slot and experience_award_amounts[L[0x5]] its amount. It has taken the member's unit (current_unit_id) and character (current_character_id: unit_character_ids' character, or the unit itself), raised the amount by the bonus of the fortunes held and of skills 50, 努力家 (half again), and 89, エリート (a fifth), and kept it to 0..999 (ADDEXP@0x0..0x239); it comes here only when the character is below its unit's level cap (unit_level_caps) and the amount is above 0 (ADDEXP@0x239..0x263). ADDEXP then limits the amount to what the cap leaves (ADDEXP@0x26a..0x2cb) and, after both members, adds it to character_exp, a level each 100 up to the cap, with the gauge's animation (ADDEXP@0x2dd..).

| Revision | Site |
|---|---|
| `sha256:a5a6d54240f2628e31218eb23b024f5aaadd7a9f00f567fd920881f4ab69efdd` | `0x26a` |

## `labyrinth.shop.after_loader`

Script: `MART.BIN`

MART, the general store's buy screen, has walked the SHINIT chain for the shop in play, shop_in_play (MART@0xab0, the walk at MART@0xa78..0xaad): MART has cleared the offers (MART@0xa6e..0xa73), and SHINIT's branch for shop 1 and $2$SHINIT's have written them; $1$SHINIT is a bare exit. SHOP runs MART at each visit to its buy screen (SHOP@0x878), which DEAL starts for the 雑貨屋; MART then keeps each offer's price by item and lists the offers whose item and price are set (MART@0xab0..0xb37).

| Revision | Site |
|---|---|
| `sha256:a856cfc9a01fda0e4715a7ff88b160fc3706a4ba6182d4a19653356660a7e183` | `0xab0` |

## `labyrinth.stage.after_close_handlers`

Script: `FIELD.BIN`

The floor has ended with a result and FIELD, leaving it for another mode than a scene (FIELD@0x11920), has walked row 1 of the stage chains, STAGECLOSE then each append's (stageclose_chain_script_ids, FIELD@0x11a81..0x11a86). The result is stage_result: 1 a clear (勝利条件達成, the turn limit reached on a stage it wins, or 探索を終了 from the menu), 2 a defeat (全滅, 拠点陥落, 敗北条件達成, or the turn limit on a stage it loses). On a clear FIELD has first updated the floor's objects' owners and drawn the result (FIELD@0x1192e..0x11a7e). FIELD goes on to store the stage's occupation (stage_occupation, unless it is already 100) and, on a clear, the fewest turns a clear has taken (G[0xecbd7]) and the clear count (G[0x10034]) of the stage (FIELD@0x11a89..0x11afc).

| Revision | Site |
|---|---|
| `sha256:c5756c223e41da4b31a48580a0ce7e3de0d49279819ae8b288fc4ea985ab5314` | `0x11a89` |

## `labyrinth.stage.after_loader`

Script: `SETSTAGE.BIN`

SETSTAGE's walk of the STINIT chain has ended (SETSTAGE@0x185): SETSTAGE has cleared STINIT's arrays (SETSTAGE@0x0..0x150) and every layer's STINIT (the base's, then $1$STINIT and $2$STINIT) has written the settings, objects, enemies and deployment points of the stage current_stage_id. SETSTAGE goes on to set G[0x3b1efa] to 90 and, for a stage played as cleared (stage_cleared_flags or stage_treat_as_cleared_flags) whose stage_cleared_conditions_kept is 0, to copy a fixed list into stage_victory_capture_object_slots (SETSTAGE@0x185..0x1c7). Four scripts run SETSTAGE: FIELD at every entry to a floor (FIELD@0x549), INIT2 on a load inside a stage (INIT2@0x42c), SELSTAGE for the stage under its cursor (SELSTAGE@0x9ca) and ORGANIZE, the party screen, for the stage it sets out to (ORGANIZE@0x7b). None of these tables is saved; on a fresh entry (floor_resume_state 0) FIELD places the stage's enemies and objects from them.

| Revision | Site |
|---|---|
| `sha256:442ffd33ec7ec526c50092f9a5d6d0fab9f0f3c71e8f161d5a03937a58bf6559` | `0x185` |

## `labyrinth.stage.after_ready_handlers`

Script: `FIELD.BIN`

A fresh entry to a floor (floor_resume_state 0, FIELD@0x6c2): FIELD has copied the floor's map, placed the stage's enemies (its slots 1 to 49, FIELD@0x985..0xce3) and walked row 0 of the stage chains, STAGEREADY then each append's (stageready_chain_script_ids, FIELD@0xceb..0xcf0). SETROOM comes next (FIELD@0xcf3), which finds the floor's rooms and places its hall art. A floor resumed from a save or from the town does not come here.

| Revision | Site |
|---|---|
| `sha256:c5756c223e41da4b31a48580a0ce7e3de0d49279819ae8b288fc4ea985ab5314` | `0xcf3` |

## `labyrinth.stage.after_round_handlers`

Script: `FIELD.BIN`

Side 1, the player's, begins its phase in a turn after the first (field_turn_number above 1 and the phase G[0x51783] 1, FIELD@0xc81f..0xc834): FIELD has walked row 2 of the stage chains, STAGEROUND then each append's (stageround_chain_script_ids, FIELD@0xc83b..0xc840). The walk of SETSTAGEFLAG's row comes next (FIELD@0xc843).

| Revision | Site |
|---|---|
| `sha256:c5756c223e41da4b31a48580a0ce7e3de0d49279819ae8b288fc4ea985ab5314` | `0xc843` |

## `labyrinth.town.after_loader`

Script: `TOWN.BIN`

TOWN has walked the SIINIT chain for the area in play, world_area_in_play (TOWN@0x2a5, the walk at TOWN@0x26d..0x2a2): TOWN has cleared the town's integer cells (TOWN@0x210..0x268) and SIINIT's branch for area 2, メフィ・リウェロン, has written the town's music and background and its sites; the appends' SIINIT fragments are bare exits. TOWN does this on every pass, each time the game mode is 6, the town; it then plays the town's music and lays out its sites (TOWN@0x2a5..). SELSTAGE walks the same chain for a world area of kind 2, to test whether it has a background (SELSTAGE@0xcb4..0xd01), and does not come here.

| Revision | Site |
|---|---|
| `sha256:329c70c7e7f094bb63d256058db1992da84c8540dc1e1f90121385b7172c9d50` | `0x2a5` |
