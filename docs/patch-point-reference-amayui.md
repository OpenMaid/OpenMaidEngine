<!-- DO NOT EDIT -- generated from vm-map/patch-points-amayui.toml by tools/patch_points_build.py --build -->
# Named patch points — amayui (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `amayui.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 (INIT2@0x24f). Every layer has written its data: INIT2's constants (INIT2@0x0 to 0x127), the 40 base *INIT scripts (INIT2@0x12c to 0x1a1), INIT2's hook chains and lists (INIT2@0x1a4 to 0x249), then each append's AUTORUN, $1$AUTORUN to $5$AUTORUN, which runs its $n$*INIT layers and fills its slot of the chains. INIT2 goes on to give each of CVINIT's 1,000 colours to the shared profile where it left none (INIT2@0x24f to 0x2b3); on a load inside a stage (G[0xb226]) to rebuild the stage with SETSTAGE, SETMAPTEX, SETHALLTEX, SETOBJ, DRAWMAP and RESETMAPAN, and on a load in the castle (G[0x9346a]) its textures with SETREIGNTEX and RESETREIGNAN (INIT2@0x2b6 to 0x2dc); on a load inside a scene to set the weather with SETWEATHER (INIT2@0x2df to 0x2ed); and to set G[0xf7ff1] (INIT2@0x2f0). The boot tables lie above the saved prefix (G[0xf7ff0], GS[0xd5d]), so a save holds none of them: SYSTEM4 runs INIT2 on every boot and again while a load restores (SYSTEM4@0x26a, before the restore's op 0xae at SYSTEM4@0x2b1), so control reaches here again then, with the save's cells back.

| Revision | Site |
|---|---|
| `sha256:a4e1670ec2898dd15e11ec1a79614a9849f9fc21c237b409470c0b97f7b5902c` | `0x24f` |

## `amayui.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit. Every data table is built: the 40 base *INIT scripts, INIT2's constants, hook chains and lists, the appends' $1$AUTORUN to $5$AUTORUN and their layers (op 0x143), and INIT2's own work after them (amayui.boot.data_layered): the colours, on a load the stage or the castle rebuilt and the weather set, and G[0xf7ff1]. An edit made here comes after that work. SYSTEM4 runs INIT2 on every boot and again while a load restores, so control reaches here again then.

| Revision | Site |
|---|---|
| `sha256:a4e1670ec2898dd15e11ec1a79614a9849f9fc21c237b409470c0b97f7b5902c` | `0x2f5` |

## `amayui.class_change.rules_run`

Script: `CALCCC.BIN`

Every slot of ccinit_chain_script_ids has run for current_character_id (CCINIT, then the appends' $1$CCINIT to $5$CCINIT; CALCCC@0x23 to 0x58), and CALCCC has applied nothing yet (CALCCC@0x5b): the class change block (class_change_title_level, class_change_title_out, class_change_party_cost_delta and the class_change_*_deltas rows, the skill slot replacements and the skill learn flags) holds the sum of the rules that fired in this call, each of which has set bit 0 of its column of character_class_change_state. A title level of 0 means none fired, and CALCCC exits; otherwise it keeps the character's old title, level, party cost, stats and skill flags, adds the deltas to the character and copies the title into character_titles.

| Revision | Site |
|---|---|
| `sha256:4cfc0f5cd8fc712840c5f3dfebdfe67101f993b250eec9f08f0a3a6b463608c2` | `0x5b` |

## `amayui.drill.after_loader`

Script: `SETDRILL.BIN`

SETDRILL's exit (SETDRILL@0x78): it has cleared DRINIT's integer arrays (SETDRILL@0x0..0x3b) and walked the DRINIT chain (SETDRILL@0x40..0x75), whose branch for the character in play, character_in_play (50 to 53, 55 or 56: the 結騎 and the 傀), has written that pupil's drills. REACH runs it for the training ground's screen (REACH@0x19ad) and CALCREVISE whenever it works out a battle unit's revisions for a unit whose character has drills (CALCREVISE@0x1dc..0x1fd), so it comes often.

| Revision | Site |
|---|---|
| `sha256:d003f3f91e5d7e7d618770e98c144656837a224f686c8b1497c7579c591b6f79` | `0x78` |

## `amayui.experience.after_calculation`

Script: `ADDEXP.BIN`

One experience award, after its bonus and before it is applied (ADDEXP@0xe9). The caller has set the amount, experience_award_amount: COMMITBTL after a fight (COMMITBTL@0x329) and FIELD (FIELD@0x71e9, @0x8302, @0x837a). ADDEXP has taken the battle slot's unit (current_battle_slot, current_unit_id) and its character (current_character_id: a dependant's owner for カトリト's forms 11 and 12, else unit_character_ids' character or the unit itself), and comes here only when the character is below its level cap (unit_level_caps) and the amount is above 0 (ADDEXP@0x6c..0x8f); the amount is half again when the slot has skill 50 (G[0x62d72][slot][50], ADDEXP@0xc9..0xe2). ADDEXP then adds the amount to character_exp, a level each 100 up to the cap, with the gauge's animation (ADDEXP@0x16d..).

| Revision | Site |
|---|---|
| `sha256:d422e36c6cc3955f68acf42c20590a81046d3d92e7d4ed7c7984efb95503a51e` | `0xe9` |

## `amayui.shop.after_loader`

Script: `SHOP.BIN`

SHOP has walked the SHINIT chain for the shop in play, shop_in_play (SHOP@0x1d9, the walk at SHOP@0xbb0..0xbe8): SHINIT has cleared the shop's settings and offers and its branch for the shop has written them; the appends' SHINIT fragments are bare exits. SHOP does this at each visit, which DEAL starts (DEAL@0xcb); it then builds its lists from the offers (SHOP@0x1dc..).

| Revision | Site |
|---|---|
| `sha256:d71f74769f5c8267d84f01c797d6d48f4dc089f750b8f5bfbcca9b2b6b060c57` | `0x1dc` |

## `amayui.stage.after_close_handlers`

Script: `FIELD.BIN`

The floor has ended with a result and FIELD, leaving it for another mode than a scene (FIELD@0x1092c), has walked row 1 of the stage chains, STAGECLOSE then each append's (stageclose_chain_script_ids, FIELD@0x10ab7..0x10abc). The result is stage_result: 1 a clear (the victory conditions met, the turn limit reached on a stage it wins, or 探索を終了 from the menu), which FIELD counts in stage_clear_counts next (FIELD@0x10ae5..0x10b01), 2 a defeat (全滅, 拠点陥落, the turn limit on a stage it loses, or 試合を放棄 from the menu). On a clear FIELD has first updated the floor's objects' owners (FIELD@0x10948..0x10aab). FIELD goes on to store the stage's occupation (stage_occupation) and its other records of the floor.

| Revision | Site |
|---|---|
| `sha256:13ec8c0438c120c9eb3fdd7fe5d2a754f304c2853fac1bb8f9e879dc28199a1b` | `0x10abf` |

## `amayui.stage.after_loader`

Script: `SETSTAGE.BIN`

SETSTAGE's walk of the STINIT chain has ended (SETSTAGE@0x184): SETSTAGE has cleared STINIT's arrays (SETSTAGE@0x0..0x147) and every layer's STINIT (the base's, then $1$STINIT to $5$STINIT) has written the settings, objects, enemies and deployment points of the stage current_stage_id. SETSTAGE goes on to set G[0x510911] from STINIT2's stage_second_point_group_flags and, for a stage played as cleared (stage_cleared_flags or stage_treat_as_cleared_flags) whose G[0x14d71a] is 0, to copy a fixed list into stage_victory_capture_object_slots (SETSTAGE@0x184..0x1d7). Four scripts run SETSTAGE: FIELD at every entry to a floor (FIELD@0x581), INIT2 on a load inside a stage (INIT2@0x2bd), SELSTAGE for the stage under its cursor (SELSTAGE@0x97e, before CHECKMISSION) and ORGANIZE, the party screen, for the stage it sets out to (ORGANIZE@0xb17). None of these tables is saved; on a fresh entry (floor_resume_state 0) FIELD places the stage's enemies and objects from them.

| Revision | Site |
|---|---|
| `sha256:17393b303df252349ffd8c7bfcda090211093b09a9f43b3ec588b55c587dd1d6` | `0x184` |

## `amayui.stage.after_ready_handlers`

Script: `FIELD.BIN`

A fresh entry to a floor (floor_resume_state 0, FIELD@0x6a7): FIELD has copied the floor's map, placed the stage's enemies (its slots 1 to 29, FIELD@0xaf1..0xdf1) and walked row 0 of the stage chains, STAGEREADY then each append's (stageready_chain_script_ids, FIELD@0xdf9..0xdfe). SETROOM comes next (FIELD@0xe01), which finds the floor's rooms and places its hall art. A floor resumed from a save or from the castle does not come here.

| Revision | Site |
|---|---|
| `sha256:13ec8c0438c120c9eb3fdd7fe5d2a754f304c2853fac1bb8f9e879dc28199a1b` | `0xe01` |

## `amayui.stage.after_round_handlers`

Script: `FIELD.BIN`

Side 1, the player's, begins its phase in a turn after the first (current_turn above 1 and the phase G[0x56d69] 1, FIELD@0xb752..0xb767): FIELD has walked row 2 of the stage chains, STAGEROUND then each append's (stageround_chain_script_ids, FIELD@0xb76e..0xb773). The walk of SETSTAGEFLAG's row comes next (FIELD@0xb776).

| Revision | Site |
|---|---|
| `sha256:13ec8c0438c120c9eb3fdd7fe5d2a754f304c2853fac1bb8f9e879dc28199a1b` | `0xb776` |
