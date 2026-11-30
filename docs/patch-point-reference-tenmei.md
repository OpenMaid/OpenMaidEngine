<!-- DO NOT EDIT -- generated from vm-map/patch-points-tenmei.toml by tools/patch_points_build.py --build -->
# Named patch points — tenmei (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `tenmei.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 (INIT2@0x281). Every layer has written its data: INIT2's constants (INIT2@0x0 to 0xbe), the 30 base *INIT scripts (INIT2@0xc3 to 0x11a), INIT2's hook chains and lists (INIT2@0x11d to 0x27b), then each append's AUTORUN, $1$AUTORUN, $2$AUTORUN, $3$AUTORUN and $11$AUTORUN, which runs its $n$*INIT layers, fills its slot of the chains and sets its bit of installed_appends_mask. INIT2 goes on to give each voice setting CVINIT's colour where the shared profile left none (INIT2@0x281 to 0x2e5), to add the appends' bonuses to every class's level and stat caps (INIT2@0x2e8 to 0x394), and to put back what a save needs: on a load (load_restore_pending) the units (ADDUNIT, INIT2@0x397 to 0x484); CALCFACT, SETCCTABLE and SETLINK (INIT2@0x487 to 0x48d); with field_active set, the sortie's CALCSPEC, and with scene_over_screen set too, the map (SETMAPDATA, which walks MPINIT and USINIT, then SETMAPTEX and SETCUBE); the weather and the polygons of the mode in play (INIT2@0x490 to 0x5b2); the background voice (INIT2@0x5b5); and on a load the BGM (INIT2@0x5bf to 0x6bb). It sets boot_done last (INIT2@0x6c0). The boot tables lie above the saved prefix (G[0xd89c4], GS[0x3f2]), so a save holds none of them: SYSTEM4 runs INIT2 on every boot and again while a load restores (SYSTEM4@0x28c, before the restore point at SYSTEM4@0x2d3), so control reaches here again then, with the save's cells back.

| Revision | Site |
|---|---|
| `sha256:6188395977476c7cab266b2b0a7ac405c7d4c8a3cae211ae0d2364b7c52f2a47` | `0x281` |

## `tenmei.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit. Every data table is built: the 30 base *INIT scripts, INIT2's constants, hook chains and lists, the appends' $1$AUTORUN, $2$AUTORUN, $3$AUTORUN and $11$AUTORUN and their layers (op 0x143), and INIT2's own work after them (tenmei.boot.data_layered): the colours, the class caps, on a load the units and the field rebuilt and the BGM restored, and boot_done. An edit made here comes after that work. SYSTEM4 runs INIT2 on every boot and again while a load restores, so control reaches here again then.

| Revision | Site |
|---|---|
| `sha256:6188395977476c7cab266b2b0a7ac405c7d4c8a3cae211ae0d2364b7c52f2a47` | `0x6c5` |

## `tenmei.class_look.after_loader`

Script: `SETCP.BIN`

SETCP's exit (SETCP@0x51). It has set class_look_scale to 100 and cleared the eight class_look_pictures (SETCP@0x0 to 0x14), then run every slot of cpinit_chain_script_ids (SETCP@0x1e to 0x4e): CPINIT's layers, the base's and those of $1$, $2$, $3$ and $11$, each branch for current_class_id and, in a branch that tests one, current_unit_id; a later layer's branch writes over an earlier one's. SETUN runs it when a unit takes a battle slot (SETUN@0x127) and copies the look into the slot's cells; DRAWRESUME, DRAWUNITLIST, LABO, LABOSTUDY, PRECC, PRISON, SELCC, SHOWPOP, SHOWPOP2 and SHOWRECRUIT run it to draw a class's pictures. None of these cells is saved.

| Revision | Site |
|---|---|
| `sha256:02a4d873f59185377fa171b6eea83f1d5f2340f166dccc0228bdde3f4aee0586` | `0x51` |

## `tenmei.experience.before_add`

Script: `ADDEXP.BIN`

ADDEXP is about to give experience_award to field_unit_in_work (ADDEXP@0xba). It has taken the unit's roster slot, class and unit into current_roster_slot, current_class_id and current_unit_id (ADDEXP@0x0 to 0x1f), found the slot's roster_levels below its class's level cap (ADDEXP@0x24 to 0x39; a unit at the cap gets nothing and never comes here), and in the field (system_mode 4) raised the award by half for each of the unit's five skills that is 302 or 307 (ADDEXP@0x40 to 0xb3). What follows runs CALCSPEC, draws the level panel (DRAWGROW) with the award, and adds the award to roster_exp one point at a time over the panel's frames: at 100 the level rises and the experience goes to 0, with the unit's and class's growth added to HP, SP and the stats and the class's skills of the new level learned (ADDSKILL), until the award is spent or the cap reached; it keeps class_best_levels and clears experience_award at its end (ADDEXP@0xa28). Its callers are FIELD, after an action (FIELD@0x6907, 0x8655), and TRAININVEST (TRAININVEST@0xe73).

| Revision | Site |
|---|---|
| `sha256:bd953c3be9da9b4e8e8cefea907e5cc2b50b77d843ffdd0e71a098117e627730` | `0xba` |

## `tenmei.map.after_loader`

Script: `SETMAPDATA.BIN`

The instruction after SETMAPDATA's walk of the chains (SETMAPDATA@0xed). It has cleared map_tile_pictures, map_land_grid and the unit setup (SETMAPDATA@0x0 to 0x98) and run, for each of the 32 slots, the slot's MPINIT layer and then its USINIT layer (mpinit_chain_script_ids, usinit_chain_script_ids; SETMAPDATA@0x9d to 0xea): the base's and those of $1$, $2$, $3$ and $11$, each branch for current_map_id and, in USINIT, current_unit_setup_variant. What follows places each setup slot with a start kind on the first cell whose object kind and marker are the slot's (unit_setup columns and rows, SETMAPDATA@0xed to 0x1cb). FIELD runs SETMAPDATA each time it takes the field without a scene to play first, unless G[0x57c0] is set (FIELD@0x8a to 0x10e), with the map and variant of current_stage_id; at a stage's start (field_phase 0) it then copies the map's size and grids into the saved field cells (FIELD@0x111 to 0x193) and places the units from the setup. INIT2 runs it on a load of a save made in a scene played over the field (scene_over_screen G[0x57c0] and field_active both set, INIT2@0x540 to 0x54e), between tenmei.boot.data_layered and tenmei.boot.data_ready, where the saved grids keep the map the stage started with. None of the tables is saved.

| Revision | Site |
|---|---|
| `sha256:9e2cf56bce2c0f47bc62904616d4ce43b17e38bd469255a08626b54ce1b434d1` | `0xed` |

## `tenmei.stage.after_victory`

Script: `FIELD.BIN`

FIELD has won the stage current_stage_id (FIELD@0x11b0b). battle_result was 1, RESULT has run (FIELD@0x11ae1) and left it 1 (RESULT clears it when the player takes its option that needs G[0x9185b]; FIELD then does not mark the stage, FIELD@0x11ae4 to 0x11af5), and FIELD has set stage_cleared_flags for the stage (FIELD@0x11af8 to 0x11aff) and counted field_victories (FIELD@0x11b04). FIELD comes here only when its SCJUMP walk has chosen no scene (system_mode is not 1, FIELD@0x11ab2). What follows adds one to G[0x7eda + scene] and G[0xa5ea + scene] for each played scene and to G[0xb27eb] (FIELD@0x11b0b to 0x11b55), and FIELD leaves the stage. These cells are saved.

| Revision | Site |
|---|---|
| `sha256:7fbeffebb9a2f0ffaa0fb6790b8147157267f509fd7ed5a7ed3a8b72c20cccb5` | `0x11b0b` |
