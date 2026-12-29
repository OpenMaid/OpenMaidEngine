<!-- DO NOT EDIT -- generated from vm-map/patch-points-hyakusen.toml by tools/patch_points_build.py --build -->
# Named patch points — hyakusen (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `hyakusen.battle.over`

Script: `BTL.BIN`

A battle is over and its page is closed: battle_result is 0 won, 1 lost or 2 fled. After a victory RESULT has given what it brought, and the BTLEND chain has run. A defeat comes here only in a battle that may be lost; any other ended in GAMEOVER. The scene that follows is chosen next, from battle_result_scenes or by SCJUMP.

| Revision | Site |
|---|---|
| `sha256:5b46c80d2436301d2f93b6e7a39f4a63320f7cd8ee5bd4e9a58a6e94c348f956` | `0x2c5` |

## `hyakusen.battle.ready`

Script: `BTL.BIN`

A battle is about to begin. fixed_battle_id is its number and DUINIT has set it up, or it is 0 for an encounter and the field has: fixed_battle_formation, battle_background, battle_bgm, the levels and enemy_base_level are in place. CHECKSALLY lines the party up next, and BTLMAIN brings the enemies.

| Revision | Site |
|---|---|
| `sha256:5b46c80d2436301d2f93b6e7a39f4a63320f7cd8ee5bd4e9a58a6e94c348f956` | `0x17a` |

## `hyakusen.boot.data_layered`

Script: `INIT2.BIN`

The instruction after op 0x143 in INIT2. The base game's table scripts have run, then each append's AUTORUN with its copies of them; a mod's startup script runs in the same place, after the game's appends. So the tables are complete, and INIT2's last work is still to come: the pad, the pictures it keeps and the scripts it preloads. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/hyakusen-data-tables.md, "The start" and "Where the data is").

| Revision | Site |
|---|---|
| `sha256:b127fdbb542aac56358b42fc1bf10d4ccde32ab89ab5b6c27333ee091399fdf7` | `0x316` |

## `hyakusen.boot.data_ready`

Script: `INIT2.BIN`

INIT2's exit: its last work is done. On a load made on the field, the map's script has run again too (SETMAPDATA) and the leader is drawn. SYSTEM5 goes on to LOGO, INIT and TITLE at a boot.

| Revision | Site |
|---|---|
| `sha256:b127fdbb542aac56358b42fc1bf10d4ccde32ab89ab5b6c27333ee091399fdf7` | `0x840` |

## `hyakusen.encounter.loaded`

Script: `SETENC.BIN`

SETENC's exit: the first script of the ENINIT chain that knows encounter_group has written its parties with their weights, levels and flags. FIELD draws one of them next. The small map's tip asks for a map's groups the same way, to name the enemies.

| Revision | Site |
|---|---|
| `sha256:dfd21746905f06789b97a81fba8a8d8898c69232cd75a8cfbe983cbb7d007001` | `0x72` |

## `hyakusen.floor.loaded`

Script: `SETFLOOROBJ.BIN`

SETFLOOROBJ's exit: every slot of the FLINIT chain has been asked for the objects of field_current_floor, and floor_object_kinds, floor_object_actions and floor_object_params hold them. The small map's tip and the item page (DRAWLABTIP, INFOIT) ask for other floors the same way, so this comes for a floor the leader is not on too; both put the floor in play back after.

| Revision | Site |
|---|---|
| `sha256:1e9a6b9c9676885d1220249aa62b9851642739afc9390f40897f6a549537302a` | `0x61` |

## `hyakusen.growth.loaded`

Script: `SETABI.BIN`

SETABI's exit: every slot of the ABINIT chain has been asked for the values, skills and arts growth_unit_id gains by level. CALCREVISE adds up those of its levels next, every time a member is worked out again, so this comes often.

| Revision | Site |
|---|---|
| `sha256:4a90955dae192e277642cfc828c9e5014887037e64461b39f9dd4e324bccbe20` | `0x61` |

## `hyakusen.map.loaded`

Script: `SETMAPDATA.BIN`

SETMAPDATA's exit: field_current_map's script has laid down its sprites, walls, ground, objects, events and enemy symbols (the map_ tables of docs/hyakusen-data-tables.md, "The maps"). FIELD comes here on entering a map, INIT2 on a load made on one, and DRAWMINIMAP as it draws the small map (map_script_request is 2 then). What a mod writes there holds until the map is laid down again.

| Revision | Site |
|---|---|
| `sha256:8370bb3000ca64e2464cbbd6d0e9c1dae26d7e265d551433c2f95612a6c0868b` | `0xcc` |

## `hyakusen.party.loaded`

Script: `SETPARTY.BIN`

SETPARTY's exit: the first script of the ESINIT chain that knows enemy_formation has written up to ten enemies, with their places and what is added to their levels. BTLMAIN sets them up next. The small map's tip asks the same way.

| Revision | Site |
|---|---|
| `sha256:029b7ee6796a1c5756b6fd523b175587276b12e682c780c3dcc9b30941815b8d` | `0x90` |

## `hyakusen.play.started`

Script: `GAMESTART.BIN`

A new game is ready and the first scene has not begun. What is taken over from a finished play is back (GAMESTART@0xac1), INITGAME has let members 1 and 3 join with what they bring, and SETFATE has worked out the objectives. What a mod gives here stays. The title's debug start runs INITGAME by itself and does not come here, and neither does a load.

| Revision | Site |
|---|---|
| `sha256:1ffdf6d7fc94cab2b91dca62b34deefa8cd7fb102c19ed9ba741dd65caf16123` | `0x18d2` |

## `hyakusen.shop.loaded`

Script: `SETSALE.BIN`

SETSALE's exit: every slot of the SHINIT chain has been asked for the wares of shop_in_play. SHOP makes its list of them next.

| Revision | Site |
|---|---|
| `sha256:cfb0bc79567b665bd8d8a53821d44820f5144c66281ba89367e061a2eabac8f7` | `0x106` |

## `hyakusen.town.loaded`

Script: `SETSITE.BIN`

SETSITE's exit: every slot of the SIINIT chain has been asked for the places of town_in_play. TOWN comes here on entering, and the world map as it shows a town.

| Revision | Site |
|---|---|
| `sha256:63cd2df04c60ae3af2ec1f0619d8cfcd104db443bc48af406084cdc98ea549c3` | `0xc9` |
