<!-- DO NOT EDIT -- generated from vm-map/patch-points-fuukan.toml by tools/patch_points_build.py --build -->
# Named patch points — fuukan (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `fuukan.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 (INIT2@0x2ce). Every layer has written its data: INIT2's constants (INIT2@0x0 to 0xc3), the 49 base *INIT scripts (INIT2@0xc8 to 0x158), INIT2's hook chains and lists (INIT2@0x15b to 0x2c8), then each append's AUTORUN, $1$AUTORUN to $4$AUTORUN, which runs its $n$*INIT layers, fills its slot of the chains and sets its bit of installed_appends_mask. INIT2 goes on to give each voice setting CVINIT's colour where the shared profile left none (INIT2@0x2ce to 0x332), to patch texture 0x10 with $1$AUTORUN's picture (INIT2@0x335 to 0x35b), and on a load to put back what the save needs: inside a scene its weather, its characters' pictures, its event pictures and polygons (INIT2@0x35e to 0x44e), the background voice, CALCFACT, SETCHLIST, SETASSETSORT and REGULATEBRING (INIT2@0x451 to 0x464), inside a labyrinth the floor (SETMAPDATA, which runs SETFLOOROBJ, and the floor's textures, INIT2@0x467 to 0x49b), and the BGM (INIT2@0x49e to 0x59a). It sets boot_done last (INIT2@0x59f). The boot tables lie above the saved prefix (G[0x1853a5], GS[0xbc0]), so a save holds none of them: SYSTEM4 runs INIT2 on every boot and again while a load restores (SYSTEM4@0x277, before the restore's op 0xae at SYSTEM4@0x2be), so control reaches here again then, with the save's cells back.

| Revision | Site |
|---|---|
| `sha256:68b9bfa9cef98e7725bf4d3b3d60377ea18e7927a930f1baab254c7a5c91c39f` | `0x2ce` |

## `fuukan.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit (INIT2@0x5a4). Every data table is built: the 49 base *INIT scripts, INIT2's constants, hook chains and lists, the appends' $1$AUTORUN to $4$AUTORUN and their layers (op 0x143), and INIT2's own work after them (fuukan.boot.data_layered): the colours, the texture, on a load the scene's pictures, the derived state, a labyrinth's floor and the BGM put back, and boot_done set. An edit made here comes after that work. SYSTEM4 runs INIT2 on every boot and again while a load restores, so control reaches here again then.

| Revision | Site |
|---|---|
| `sha256:68b9bfa9cef98e7725bf4d3b3d60377ea18e7927a930f1baab254c7a5c91c39f` | `0x5a4` |

## `fuukan.encounter.after_loader`

Script: `SETENC.BIN`

SETENC's exit (SETENC@0x68). It has cleared the encounter patterns (encounter_pattern; SETENC@0x0..0xa) and, for a group other than 0, walked the ENINIT chain (the base's, then $1$ENINIT to $4$ENINIT) for encounter_group_selector until a layer that has the group set chain_handled (SETENC@0xf..0x65): that layer has written the group's patterns, up to 15. With group 0 it walks nothing and comes here with the patterns cleared. FIELD runs it when an encounter starts (FIELD@0x498b), then draws a pattern by the weights and copies its five waves' formations and its pack into the battle's cells (FIELD@0x499d..0x4a82). None of the patterns is saved.

| Revision | Site |
|---|---|
| `sha256:00c469a65086cef15b98d10c7556bf0380fe8e58b5173a4bd675c3ac001a0194` | `0x68` |

## `fuukan.experience.before_add`

Script: `ADDEXP.BIN`

ADDEXP is about to add script_argument, the amount, to the experience character_exp of current_character_id (ADDEXP@0x3f). It comes here only for a character whose level character_levels is below its cap (ADDEXP@0x1..0x38: the higher of unit_level_caps for the character and trade_fact_level_cap). After it, ADDEXP raises the level while the experience reaches (level² / 2 + 1) × 120, taking that much off each time, caps the experience at 999,999, reruns CALCCC and CALCREVISE when the level changed, and sets the experience to 0 at the cap (ADDEXP@0x3f..0x150). Its only caller is RESULT, which gives each character of character_list without bit 1 of character_retired the battle's pool × trade_fact_exp_rate × 10 / 100, at least 10 (RESULT@0xba1..0xc69).

| Revision | Site |
|---|---|
| `sha256:2af9ecf571cc46d38db72d5cd256c4d1fae43ecedaf3adda128bfbb482fb308c` | `0x3f` |

## `fuukan.floor.after_loader`

Script: `SETFLOOROBJ.BIN`

SETFLOOROBJ's exit (SETFLOOROBJ@0x61). It has cleared a place's object slots (floor_object, and floor_object_count; SETFLOOROBJ@0x0..0x16) and, for a place other than 0, walked the FLINIT chain (the base's, then $1$FLINIT to $4$FLINIT, every slot) for field_current_place, whose branch has written the place's slots. With place 0 it walks nothing and comes here with the slots cleared. FIELD runs it as it enters a place (FIELD@0x560) and again through SETMAPDATA (FIELD@0x5df, SETMAPDATA@0x7), which also runs as DUNGEON, the party screen, closes while field_active is set (DUNGEON@0x3f1e..0x3f2a) and from INIT2 on a load inside a labyrinth (INIT2@0x47d). FIELD then copies the slots into its own object cells (FIELD@0x708..), and a maze's SETMAZE adds six slots for its exits after them. None of these cells is saved.

| Revision | Site |
|---|---|
| `sha256:fb32c4e226bf94aeef7fa5e14fa92e1bd03bd5715081598f804f7408026df128` | `0x61` |

## `fuukan.party.after_loader`

Script: `SETPARTY.BIN`

SETPARTY's exit (SETPARTY@0x90). It has cleared the eleven arrays of an enemy formation's 16 slots (party_slot; SETPARTY@0x0..0x32) and, for a formation other than 0, walked the ESINIT chain (the base's, then $1$ESINIT to $4$ESINIT) for party_formation_in_play until a layer that has the formation set chain_handled (SETPARTY@0x45..0x8a): that layer has written slots 0 to 14. With formation 0 it walks nothing and comes here with the slots cleared. BTLMAIN runs it for each wave of a battle, from the wave's formation (BTLMAIN@0x146, @0x921), and ARENAMATCH for an arena match (ARENAMATCH@0x1a19); the battle then places the enemies from the slots. None of these cells is saved.

| Revision | Site |
|---|---|
| `sha256:6ad4e9ddea972248a55c2867c33b9387a89bd231d38426db7d1c8e476eb32c85` | `0x90` |

## `fuukan.shop.after_loader`

Script: `SETSALE.BIN`

SETSALE has walked the SHINIT chain (SETSALE@0x63..0x98; the base's, then $1$SHINIT to $4$SHINIT, every slot) for the studio's shop studio_shop_in_play, 1 or 2, after clearing the ten ware arrays (studio_ware; SETSALE@0x0..0x50): the layers have written the shop's wares. STUDIO runs SETSALE once a visit, after SETCLERK, with the clerk slot as the shop (STUDIO@0x25..0x2d). SETSALE goes on to restock: by the days passed since the shop's last visit (town_day_counter less studio_shop_last_days), each ware with a studio_ware_sold count above 0 gets back one sold for each of its restock_days at its restock_chance (SETSALE@0x9b..0x199), so an edit made here reaches that restock. A shop of 0 returns before the walk and does not come here. The ware arrays are not saved; the sold counts and the last visit's day are.

| Revision | Site |
|---|---|
| `sha256:da8cc83dc2af66d9a287bbf084f10ec9e7e7dbdbca2c78b85433bd9f8407e006` | `0x9b` |
