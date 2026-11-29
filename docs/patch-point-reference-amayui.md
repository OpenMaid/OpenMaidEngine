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
