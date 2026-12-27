<!-- DO NOT EDIT -- generated from vm-map/patch-points-pg2.toml by tools/patch_points_build.py --build -->
# Named patch points — pg2 (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `pg2.attack.after_setup`

Script: `SETBTL.BIN`

SETBTL's exit: what a blow would do is worked out for attacker and defender with the actions in attack_slots: battle_attack, battle_defense, battle_hit and battle_critical, each for the attacker and for the answer, and the supports. The dice are not thrown yet. FIELD runs it for a blow before it asks the player and shows it, the enemies' routine for each target it weighs, so control comes here often.

| Revision | Site |
|---|---|
| `sha256:79d9b717f857601688b77014889eaf6c003ae3e70e367fa954987f8b6d95f8f9` | `0x1540` |
| `sha256:f234a031b79c8accfe33ac0459b3c4f4422bd66d33d1b3a5b1563e91d505b233` | `0x1551` |

## `pg2.attack.done`

Script: `CALCEXP.BIN`

CALCEXP's first instruction: an action of one unit on another is over, a blow with its answer, a spell or an aid, and the HP are taken. The EX of the player's unit is not worked out yet. It is run once for all of it: attacker and defender are the two as it began, attacker the one who started it, and battle_damage is what the player's own unit did, the HP it took by its blow or its answer or gave with an aid. FIELD runs it too when a unit of the player has stolen something or used an action on the ground; battle_damage is then still the number of the action before. An item used out of the bag does not come here.

| Revision | Site |
|---|---|
| `sha256:58833ef9868912df3449fb51a518d0d6d3fd7f001eda76dd18df87d563398783` | `0x0` |
| `sha256:c43c20dddceea9a2466bb3539b5c5c60de7ba2d74612fedc2418dcab4f7f4141` | `0x0` |

## `pg2.boot.data_layered`

Script: `SYSTEM3.BIN`

After SYSTEM3 has run INIT2, which runs the nine table scripts (ITINIT, CHINIT2, EPINIT, AMINIT, LNINIT, SHRINIT, SPINIT, CNINIT, NINIT) and writes the names of the elements and the realms itself. The game has no script that runs an append catalog's scripts, its own append's included, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/pg2-data-tables.md, "The start" and "What is saved"). At a boot SYSTEM3 goes on to LOGO, then to INIT, which writes the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:0e8044bf9474b83b3489ded36c6c41d864c44bd843d14a51375243572a22cf38` | `0x1c7` |
| `sha256:d2850759721ca6c6c94c50dd2afb105d2782803e3c0e1446b111e41e5e5092bb` | `0x1c7` |

## `pg2.characters.written`

Script: `CHINIT.BIN`

CHINIT's exit. It has written the values the characters start with: parameters, growth, classes, equipment, actions, abilities and pictures. INIT runs it before each title. CONFIG runs it again for a play after the ending in which the player does not keep the characters (CONFIG@0x2406), once it has put what they wore into the store. So a character changed here starts so in either case. A load does not come here: it brings the save's values.

| Revision | Site |
|---|---|
| `sha256:f930da11fa30b43ae4c14ad0d680d4c1fa22a092d26eb2663f55a1a6eca43cca` | `0x376f` |
| `sha256:094c4b52fb0226d1fcb065961b564627abaa143991f0d2031fc23e6810bc7df6` | `0x3722` |

## `pg2.fusion.after_loader`

Script: `SHOPA.BIN`

After SHOPA has run CIINIT for the material the player chose (fusion_material_id): fusion_results holds the item each item becomes with it, 0 where they do not go together. SHOPA has not listed them yet. Control reaches here for each material chosen.

| Revision | Site |
|---|---|
| `sha256:9229887c285435b650eed4f53acfc8dab1dc8079a0450a89b99916f0124724bc` | `0x7cd` |

## `pg2.game.started`

Script: `SC000.BIN`

Where every play begins, in the prologue's scene, before its first picture. The player has chosen the difficulty in CONFIG, which has set back the weeks, the gauges, the places, who is with the party and the shops' rare finds, and SC000 has written who the player starts with, the first places and the known items. A first new game and a play after the ending both come here; for the second SC000 has offered to save first. A load of a save does not, except of that one.

| Revision | Site |
|---|---|
| `sha256:94e824db64d8cf8ba3879ad2072f4ad989c9ff51cb0d1d7e2fc48392d59b404a` | `0x294c` |
| `sha256:6fb0e38ae38c8223c2beb36bb2b9d834849529b32b0fec04336e5a4027fe87b8` | `0x2e0d` |

## `pg2.map.after_loader`

Script: `FIELD.BIN`

After FIELD has run the map's own script (map_script_id, MP...). It has written the map: map_id, the name, the pictures, the terrain, the objects, the events and their rounds, what lies on the ground, and where the enemies stand and which they are. FIELD has not used them yet: it builds each enemy from its record next (SETENP, @0x330). Control reaches here once for each time a map begins. A save made on the map holds all of it, so a load goes on without the script; only going back from the formation page starts the map again.

| Revision | Site |
|---|---|
| `sha256:b30e5d4016177e7ba244d5062a0415dd24cc56b6d6df2f6a75b2308ae066494c` | `0x32d` |
| `sha256:8451ed86327b2fc4751cf2422e5fc3ed191ef6706208c79e437b9013c8697021` | `0x32d` |

## `pg2.map.before_item_animation`

Script: `MAPANIME.BIN`

Where MAPANIME is about to choose the animation of what is used on the map, by its item id (map_animation_item). It has one for each of the game's own items and none for a new id, for which it would load picture 0. A fragment that sets map_animation_item to an item that works alike lends the new one its animation; nothing else reads the cell after.

| Revision | Site |
|---|---|
| `sha256:4cf9b34594e1f1c03f7de08eac379c93de5af8f329db1bcb4b376906b7268dce` | `0x9fb` |

## `pg2.map.won`

Script: `STAGECLEAR.BIN`

STAGECLEAR's first instruction: the map is won, and nothing is shown yet. The map's event script calls it, before or after what it gives for the victory; it then sets field_leave_request and what comes next. The developers' own maps and every map of the story come here.

| Revision | Site |
|---|---|
| `sha256:2549ebc05419d73a3e04280f25172d68ea6063d3d0032ab3aedcf53916775310` | `0x0` |

## `pg2.round.after_arrivals`

Script: `NEXTROUND.BIN`

NEXTROUND's exit: a new round has begun, its events have run, and the units that come with it stand on their cells, those out of gates and nests and the demon where one comes. FIELD runs it every 500 frames, and round has the number already. A map begins with round 0, which the game shows as Round 01, so round is 1 the first time.

| Revision | Site |
|---|---|
| `sha256:2e44122041a9f0a261b868df968c1f20511923ef2da4cc360c3422134872cff9` | `0x2e3` |
| `sha256:04a294a62ec0487c6bac57a1350b5b42fa8b34c2e0b4e1aec44b5d2a4dca18f2` | `0x2e3` |

## `pg2.shop.after_loader`

Script: `SHOP.BIN`

After SHOP has run SHINIT: shop_items holds what the shop in play (shop_kind) sells, five pages of sixteen item ids, and shop_item_story_flags the story flag each waits for. The shop has not counted or shown them yet. Control reaches here each time the player opens the shop to buy or to sell.

| Revision | Site |
|---|---|
| `sha256:65c101016bd006d18df038d8db8434e44ebae6e9fe6a96251172c537f1418bd4` | `0x1291` |
| `sha256:0ccba40c86d4c8ecdf43c533e94262c509b537c3b58f280ad949fe80c0e203a4` | `0x128c` |

## `pg2.start.written`

Script: `INIT.BIN`

INIT's exit: the values a first new game starts with are all written, those of CHINIT (pg2.characters.written) and the money. SYSTEM3 runs INIT before each TITLE, so control reaches here at a boot and each time the title comes back. A load does not come here. A play after the ending does not either: SC000 starts it from the last one, with the money and the store as they were.

| Revision | Site |
|---|---|
| `sha256:157321e3e24f57daadfc3d920f1f484b021fcd79d215644bf533ccb21f20b4f0` | `0x44` |

## `pg2.unit.after_build`

Script: `SETENPSUB.BIN`

SETENPSUB's exit: an enemy's unit has its values, worked out from its record, the party's level and the difficulty: the level, HP, MP, SP, the parameters, what it can do and what it wears. work_unit is the unit and attacker the enemy's id. It is run for every enemy of the map as it begins, and for each that comes later (ADDEN, ADDEN100). The unit is on a save with its values, so a load does not come here.

| Revision | Site |
|---|---|
| `sha256:a66c553d93c1820b94aabab58c5ec717f28e3be8d7ea058f18e9b448cceda2bd` | `0xc4f` |
| `sha256:dd95299e8ef0fa13e61d51f2ad004f166b3ccb50b97fc6bbd286bdb2aa9b3adc` | `0x9c9` |

## `pg2.week.passed`

Script: `NEXTWEEK.BIN`

NEXTWEEK's exit: a week has passed. week is the new one, the income of the places is in money (ADDMONEY), weeks_left is one less where a scene set a term, and the shops' rare finds are drawn. The world map comes next.

| Revision | Site |
|---|---|
| `sha256:ed86a952cb3869bb5de880864730d98e6157159cd4b79d8c5af7368c5c42722d` | `0x552` |
| `sha256:adeb8703361b765420d2599d95de5be765257d5302f9fe9d6036585a46f25510` | `0x4fe` |
