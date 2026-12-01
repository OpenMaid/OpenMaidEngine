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
