<!-- DO NOT EDIT -- generated from vm-map/patch-points-tenmei.toml by tools/patch_points_build.py --build -->
# Named patch points — tenmei (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `tenmei.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 (INIT2@0x281). Every layer has written its data: INIT2's constants (INIT2@0x0 to 0xbe), the 30 base *INIT scripts (INIT2@0xc3 to 0x11a), INIT2's hook chains and lists (INIT2@0x11d to 0x27b), then each append's AUTORUN, $1$AUTORUN, $2$AUTORUN, $3$AUTORUN and $11$AUTORUN, which runs its $n$*INIT layers, fills its slot of the chains and sets its bit of installed_appends_mask. INIT2 goes on to give each voice setting CVINIT's colour where the shared profile left none (INIT2@0x281 to 0x2e5), to add the appends' bonuses to every class's level and stat caps (INIT2@0x2e8 to 0x394), and to put back what a save needs: on a load (load_restore_pending) the units (ADDUNIT, INIT2@0x397 to 0x484); CALCFACT, SETCCTABLE and SETLINK (INIT2@0x487 to 0x48d); with field_active set, the sortie's CALCSPEC and the map (SETMAPDATA, which walks MPINIT and USINIT, then SETMAPTEX and SETCUBE); the weather and the polygons of the mode in play (INIT2@0x490 to 0x5b2); the background voice (INIT2@0x5b5); and on a load the BGM (INIT2@0x5bf to 0x6bb). It sets boot_done last (INIT2@0x6c0). The boot tables lie above the saved prefix (G[0xd89c4], GS[0x3f2]), so a save holds none of them: SYSTEM4 runs INIT2 on every boot and again while a load restores (SYSTEM4@0x28c, before the restore point at SYSTEM4@0x2d3), so control reaches here again then, with the save's cells back.

| Revision | Site |
|---|---|
| `sha256:6188395977476c7cab266b2b0a7ac405c7d4c8a3cae211ae0d2364b7c52f2a47` | `0x281` |

## `tenmei.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit. Every data table is built: the 30 base *INIT scripts, INIT2's constants, hook chains and lists, the appends' $1$AUTORUN, $2$AUTORUN, $3$AUTORUN and $11$AUTORUN and their layers (op 0x143), and INIT2's own work after them (tenmei.boot.data_layered): the colours, the class caps, on a load the units and the field rebuilt and the BGM restored, and boot_done. An edit made here comes after that work. SYSTEM4 runs INIT2 on every boot and again while a load restores, so control reaches here again then.

| Revision | Site |
|---|---|
| `sha256:6188395977476c7cab266b2b0a7ac405c7d4c8a3cae211ae0d2364b7c52f2a47` | `0x6c5` |
