<!-- DO NOT EDIT -- generated from vm-map/patch-points-bg2.toml by tools/patch_points_build.py --build -->
# Named patch points — bg2 (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `bg2.battle.after_setup`

Script: `BTL.BIN`

After BTL has run SETENPOS and SETCHPOS (@0x49a, 0x49d): battle_slot holds everyone in the battle, the party in 0 to 4 and the enemies from 7 on, with their values worked out for their level, and battle_ex_won and battle_money_won are 0. BTL has not drawn them or worked out who acts first yet.

| Revision | Site |
|---|---|
| `sha256:5e47745443f2fdf33d957eda94299d73aa0d0b6087568b9b7fa73c5a889b6f56` | `0x4a0` |
| `sha256:f172f66fac5ed68fb963693f436a4e58ee901da69e31385ac03cde5b3a825890` | `0x4a0` |

## `bg2.battle.before_award`

Script: `BTLRES.BIN`

BTLRES's first instruction. BTL runs it after a battle won or escaped from (BTL@0xcff5), not after one lost. battle_ex_won holds the EX each character with the party is to get, a fifth of what the enemies gave (BTL@0xcfee), battle_character_ex_won what each earned alone, and battle_money_won the money; after an escape the first and the last are 0. Nothing is given yet: BTLRES works the EX out for each character (with condition 34 more), shows the result, and adds the EX, the money, the skills' experience and what the enemies dropped.

| Revision | Site |
|---|---|
| `sha256:e450f1ade3fb233a3979f93901ef92089f99c9eac7d3558a29f079027bbac684` | `0x0` |

## `bg2.battle.enemies_chosen`

Script: `BTL.BIN`

After BTL has run ELSEL (@0x497): battle_enemy_count, battle_formation_enemies, battle_formation_x and battle_formation_y hold the enemies of the set in play (battle_set_id on map_id) and where they stand: a column and a row from 1 to 5, or 0 for one the game picks. SETENPOS, which BTL runs next (@0x49a), places them and turns each into a battle slot: 7 and on. The arrays have 13 places. ELSEL writes only the sets it knows, so for a set it has none for they hold what they held.

| Revision | Site |
|---|---|
| `sha256:5e47745443f2fdf33d957eda94299d73aa0d0b6087568b9b7fa73c5a889b6f56` | `0x49a` |
| `sha256:f172f66fac5ed68fb963693f436a4e58ee901da69e31385ac03cde5b3a825890` | `0x49a` |

## `bg2.boot.data_layered`

Script: `SYSTEM3.BIN`

The op 0xae after the five table scripts SYSTEM3 runs itself: ITINIT, AMINIT, EPINIT, CHINIT2 and INIT2. The game has no script that runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/bg2-data-tables.md, "The start" and "What is saved"). At a boot SYSTEM3 goes on to LOGO, then to FINIT, CHINIT and INIT, which write the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:584c4b2952e1f02b7225dc1b19f741da1129a0f57e249e38a728d3eae47cd757` | `0x1fb` |
| `sha256:785032e43ee1f4796cb25ea2f9a46934bac5c76878d6d1bb95b2af67b058a08f` | `0x1f8` |

## `bg2.encounter.after_loader`

Script: `EEINIT.BIN`

EEINIT's exit. It has cleared encounter_step_limits and encounter_chances and filled them for the map in play (map_id), written the four demons' battles, and set battle_set_id to the set of enemies that battle_roll and control name on that map, or to -1 where the map has none. FIELD runs it each time it starts (@0x6be), for the limits and the chances; SETENPTY runs it for the set each time a battle is drawn (@0x26).

| Revision | Site |
|---|---|
| `sha256:8abbc5d52157a59eb7bf6ed0f12fc4062041c8679ffa6c327ad497f17208f3cc` | `0x11cdf` |

## `bg2.encounter.drawn`

Script: `SETENPTY.BIN`

A battle on a map is drawn: SETENPTY has rolled battle_roll and run EEINIT until it gave a set that can be met, and battle_set_id holds it. FIELD runs SETENPTY when a step meets enemies (@0x110f) and when the player starts a battle with the button for it (@0x20fd), MENU for the command of its own (@0x5d0). Set 0 is a meeting with one of the four demons, which the caller asks about first (MAJINSUB); SETENPTY draws again while it gets 0 and demons_beaten is 4. What follows shows a message when the set is -1 (@0x45 to 0xc0), and the caller then goes to BTL. A battle an event or a scene starts sets battle_set_id itself and does not come here.

| Revision | Site |
|---|---|
| `sha256:ae731fbf2a917866c681906d09a58ff574c55830a5780f146ef3de855f102874` | `0x45` |

## `bg2.fusion.after_loader`

Script: `CIINIT.BIN`

CIINIT's exit. It has cleared fusion_results and written, for the crystal the player chose (fusion_crystal_id, 210 to 239), the item each item turns into. SHOPI runs it once the crystal is chosen (SHOPI@0x1080) and then offers the items that have a result.

| Revision | Site |
|---|---|
| `sha256:d877e36b0b8ddc2578b31a0801ca82b66c9a92b0d54831f9584a863c80646926` | `0x1720` |
| `sha256:baedccba35ddd58f29581951ccce2f0ccd47b4ec4c251ea8b2a73494d9038d0e` | `0x1720` |

## `bg2.game.started`

Script: `SC2990.BIN`

Where every play begins, in the prologue's scene, before its first page. A first new game comes straight here from SC2990@0x857, with the values INIT wrote before the title (bg2.start.written). A play after the ending comes here once SC2990 has asked its two questions, cleared the story flags, what the maps remember, the places, the party's key items and the character flags (@0xbcf to 0xc85), run CALCBATP and offered to save (@0xd07); the levels, the equipment, the bags, the store and the money are those of the play before. A load of the save made there goes on from the save and so comes here too; a load of any later save does not.

| Revision | Site |
|---|---|
| `sha256:78a04e8b44509901788693a7f7dfcccf8160168050d4ee6e885985980995f345` | `0xd66` |
| `sha256:725f9cbc399574e5ca172e4c566e7902dee16c567757a2c153398310ee034ef6` | `0xc45` |

## `bg2.item.before_description`

Script: `ITMES.BIN`

ITMES's first instruction. ITMES shows the two lines that describe one item, the one in preview_item_id, in the box its caller set up: `show_text(0, "...")` and `end_text_line(0)` for each line, then it goes to its exit. It is a chain of tests on the id, so for an id it does not know it shows nothing. A `before site` that shows a new item's lines tests preview_item_id first.

| Revision | Site |
|---|---|
| `sha256:e9644c02a55a0cf50f5c4507b85775bb686816742e76f7282efffe73772d60ed` | `0x0` |
| `sha256:f6dc1ed2a10cdf9cb7c0af5f2809dbec00c1b2b592eaadc53eec86f4a6cb3a25` | `0x0` |

## `bg2.map.after_loader`

Script: `FIELD.BIN`

After FIELD has run the map's own script (map_script_id, MP...; FIELD@0x30c). It has written the map: map_id, the chips, the objects and the events of its cells, the chip kinds (chip) and the object kinds (map_object), the pictures and the name. FIELD has not used them yet: it goes on to find a free cell (@0x30f to 0x3d2), and APFIELD then puts back what the save remembers of the map (@0x3d5). Control reaches here each time FIELD starts (SYSTEM3 starts it for system_mode 3), each time the party goes on to another map, and on a load of a save made on a map: the load restores FIELD up to op 0xae, its second instruction, so FIELD runs the map's script again.

| Revision | Site |
|---|---|
| `sha256:5d335983818a3456955c59aca6072a31534850cc99e75ae99429e0454da7e4ec` | `0x30f` |
| `sha256:3f09208901dd0242190349a3f95932a0d63859d7c8c2e13e50558ddc8495224f` | `0x30f` |

## `bg2.shop.after_loader`

Script: `SHINIT.BIN`

SHINIT's exit. It has cleared shop_items and shop_item_story_flags and filled them for the shop in play: shop_kind is the shop and current_place_id the place. SHOP, which a town's scene runs, runs it each time it opens (SHOP@0x285) and has not shown them yet.

| Revision | Site |
|---|---|
| `sha256:bf7439c1a7a2183bcebe6cf124fdeade7d35a3515f026a89382a11cd77f8a281` | `0xb47` |

## `bg2.start.written`

Script: `INIT.BIN`

INIT, once the values a game starts with are all written: FINIT and CHINIT ran before it, and INIT has written the formation, the common store (empty), the money, the party's key items and the affection. What follows works from them: INIT puts what each of the 16 characters wears into its bag (@0x1a0 to 0x251), then runs CALCBATP for each and fills their HP, MP and TP (@0x254 to 0x2af), so a value changed here is worked out with the rest. SYSTEM3 runs INIT before each TITLE (@0x244), so control reaches here at a boot and each time the title comes back. A load does not come here: it brings the save's values. SC2990 clears some of these cells again for a play after the ending (bg2.game.started).

| Revision | Site |
|---|---|
| `sha256:69a3f06722e799f2b84d68d24782853aaa6a6730b3d55f877c5cf9f4ae9a61d1` | `0x1a0` |
