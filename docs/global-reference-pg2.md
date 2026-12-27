<!-- DO NOT EDIT -- generated from vm-map/globals-pg2.toml by tools/globals_build.py --build -->
# Global Variable Reference — pg2 (generated)

4649 globals (586 curated, 4063 auto shape-inferred). Source of truth: `vm-map/globals-pg2.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### item[1000]

Built by: `boot`.

ITINIT's records keyed by item id (564 named, 1 to 945): 1 to 16 the actions every unit has, 100 to 156 things used up, sold or given, 157 to 163 what changes a class, 164 to 195 the materials of fusion, 200 to 499 weapons, armor and accessories, 500 to 599 magic, 600 to 699 magic on the map, 700 to 799 techniques, 800 to 899 techniques on the map, 900 to 945 the enemies' own attacks. The counts and the found flags are the player's and no field here.

| field | global | address | type |
|---|---|---|---|
| name | item_names | `GS 0x6ff` | `string[1000]` |
| text | item_texts | `GS 0xecf` | `string[1000][4]` |
| kind | item_kinds | `0x244ad` | `int[1000]` |
| hp_cost | item_hp_costs | `0x24895` | `int[1000]` |
| mp_cost | item_mp_costs | `0x24c7d` | `int[1000]` |
| sp_cost | item_sp_costs | `0x25065` | `int[1000]` |
| target | item_targets | `0x2544d` | `int[1000]` |
| after_move | item_after_move_flags | `0x25835` | `int[1000]` |
| min_range | item_min_ranges | `0x25c1d` | `int[1000]` |
| max_range | item_max_ranges | `0x26005` | `int[1000]` |
| radius | item_radii | `0x263ed` | `int[1000]` |
| area_shape | item_area_shapes | `0x267d5` | `int[1000]` |
| action_cost | item_action_costs | `0x26bbd` | `int[1000]` |
| icon | item_icons | `0x26fa5` | `int[1000]` |
| hit | item_hit | `0x27775` | `int[1000]` |
| evasion | item_evasion | `0x27b5d` | `int[1000]` |
| heal_hp | item_heal_hp | `0x27f45` | `int[1000]` |
| heal_mp | item_heal_mp | `0x2832d` | `int[1000]` |
| heal_sp | item_heal_sp | `0x28715` | `int[1000]` |
| duration | item_durations | `0x28ee5` | `int[1000]` |
| condition | item_conditions | `0x292cd` | `int[1000]` |
| attack | item_attack | `0x2a26d` | `int[1000]` |
| defense | item_defense | `0x2a655` | `int[1000]` |
| magic_attack | item_magic_attack | `0x2aa3d` | `int[1000]` |
| magic_defense | item_magic_defense | `0x2ae25` | `int[1000]` |
| agility | item_agility | `0x2b20d` | `int[1000]` |
| luck | item_luck | `0x2b5f5` | `int[1000]` |
| move | item_move | `0x2b9dd` | `int[1000]` |
| buy_price | item_buy_prices | `0x2c1ad` | `int[1000]` |
| sell_price | item_sell_prices | `0x2c595` | `int[1000]` |

### ability[100]

Built by: `boot`.

SPINIT's records keyed by ability id (54 written, 1 to 80), each with a value for its five levels: 1 to 40 support the character with that id less one, 41 to 80 are the others.

| field | global | address | type |
|---|---|---|---|
| names | ability_names | `GS 0x1e6f` | `string[100][5]` |
| texts | ability_texts | `GS 0x2063` | `string[100][5]` |
| icons | ability_icons | `0x2c97e` | `int[100][5]` |
| battle | ability_battle_flags | `0x2cb72` | `int[100]` |
| values | ability_values | `0x2cbd6` | `int[100][5]` |
| chances | ability_chances | `0x2cdca` | `int[100][5]` |

### terrain[200]

Built by: `boot`.

LNINIT's records keyed by the kind of terrain (81 written, 1 to 81); INIT2 copies 1 to 10 to 101 to 110 for the player's side and to 111 to 120 for the enemies'. The two arrays whose first index is not the terrain (terrain_move_costs, terrain_bonuses) are no field here.

| field | global | address | type |
|---|---|---|---|
| name | terrain_names | `GS 0x590` | `string[200]` |
| water | terrain_water_flags | `0x3e71` | `int[200]` |

### element[7]

Built by: `boot`.

The six elements 1 to 6, whose names INIT2 writes.

| field | global | address | type |
|---|---|---|---|
| name | element_names | `GS 0x2a8b` | `string[7]` |

### enemy[500]

Built by: `boot`.

EPINIT's records keyed by enemy id (203 written, 80 to 291, the first ones and the captured among them characters who fight against the party). SETENP and SETENPSUB turn one into a unit: every value is its own and its growth for each level above enemy_levels.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | enemy_names | `GS 0x24af` | `string[500]` | |
| title | enemy_titles | `GS 0x26a3` | `string[500]` | |
| class_name | enemy_classes | `GS 0x2897` | `string[500]` | |
| map_picture | enemy_map_pictures | `0x2d24f` | `int[500]` | |
| portrait | enemy_portraits | `0x2d443` | `int[500]` | |
| battle_picture | enemy_battle_pictures | `0x2dffb` | `int[500]` | |
| element | enemy_elements | `0x2d637` | `int[500]` | `element` (0 names record 0) |
| mover | enemy_movers | `0x2d82b` | `int[500]` | |
| step_kind | enemy_step_kinds | `0x2da1f` | `int[500]` | |
| moves | enemy_moves | `0x2dc13` | `int[500]` | |
| bag_size | enemy_bag_sizes | `0x2de07` | `int[500]` | |
| level | enemy_levels | `0x308ff` | `int[500]` | |
| boss | enemy_boss_flags | `0x30edb` | `int[500]` | |
| max_hp | enemy_max_hp | `0x312c3` | `int[500]` | |
| max_mp | enemy_max_mp | `0x3189f` | `int[500]` | |
| max_sp | enemy_max_sp | `0x31e7b` | `int[500]` | |
| attack | enemy_attack | `0x32263` | `int[500]` | |
| defense | enemy_defense | `0x32457` | `int[500]` | |
| magic_attack | enemy_magic_attack | `0x3264b` | `int[500]` | |
| magic_defense | enemy_magic_defense | `0x3283f` | `int[500]` | |
| agility | enemy_agility | `0x32a33` | `int[500]` | |
| luck | enemy_luck | `0x32c27` | `int[500]` | |
| hp_growth | enemy_hp_growth | `0x38bdb` | `int[500]` | |
| mp_growth | enemy_mp_growth | `0x38dcf` | `int[500]` | |
| sp_growth | enemy_sp_growth | `0x38fc3` | `int[500]` | |
| attack_growth | enemy_attack_growth | `0x391b7` | `int[500]` | |
| defense_growth | enemy_defense_growth | `0x393ab` | `int[500]` | |
| magic_attack_growth | enemy_magic_attack_growth | `0x3959f` | `int[500]` | |
| magic_defense_growth | enemy_magic_defense_growth | `0x39793` | `int[500]` | |
| agility_growth | enemy_agility_growth | `0x39987` | `int[500]` | |
| luck_growth | enemy_luck_growth | `0x39b7b` | `int[500]` | |
| experience | enemy_experience | `0x368b3` | `int[500]` | |
| attacks | enemy_attacks | `0x2e1ef` | `int[500][5]` | `item` (0 names record 0) |
| attack_animations | enemy_attack_animations | `0x2ebb3` | `int[500][5]` | |
| attack_miss_animations | enemy_attack_miss_animations | `0x2f577` | `int[500][5]` | |
| attack_critical_animations | enemy_attack_critical_animations | `0x2ff3b` | `int[500][5]` | |
| abilities | enemy_abilities | `0x37853` | `int[500][5]` | `ability` (0 names record 0) |
| ability_levels | enemy_ability_levels | `0x38217` | `int[500][5]` | |
| steal_chances | enemy_steal_chances | `0x36c9b` | `int[500][3]` | |
| steal_items | enemy_steal_items | `0x37277` | `int[500][3]` | `item` (0 names record 0) |

### place[60]

Built by: `boot`.

The places of the world map, 1 to 54. AMINIT writes the names, the incomes and what the arrow keys go to; the states and the visitors are the play's.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | place_names | `GS 0x65f` | `string[60]` | |
| income | place_incomes | `0x2387b` | `int[60]` | |
| up | place_up_neighbors | `0x22bd2` | `int[60]` | `place` (0 names record 0) |
| down | place_down_neighbors | `0x22c0e` | `int[60]` | `place` (0 names record 0) |
| left | place_left_neighbors | `0x22c4a` | `int[60]` | `place` (0 names record 0) |
| right | place_right_neighbors | `0x22c86` | `int[60]` | `place` (0 names record 0) |
| state | place_states | `0x1e981` | `int[60]` | |
| visitors | place_visitors | `0x22cc3` | `int[60][50]` | |

### rare_find_shop[2]

Built by: `boot`.

What a shop's rare finds are drawn from (SHRINIT), by shop_kind, each a row of up to a hundred. NEXTWEEK rolls and takes every entry whose rolls hold the number.

| field | global | address | type | refers to |
|---|---|---|---|---|
| items | rare_find_items | `0x23ac9` | `int[2][100]` | `item` (0 names record 0) |
| min_rolls | rare_find_min_rolls | `0x23b91` | `int[2][100]` | |
| max_rolls | rare_find_max_rolls | `0x23c59` | `int[2][100]` | |
| min_weeks | rare_find_min_weeks | `0x23d21` | `int[2][100]` | |
| max_weeks | rare_find_max_weeks | `0x23de9` | `int[2][100]` | |
| stock | rare_find_stock | `0x4b60` | `int[2][10]` | |

### character[100]

Built by: `play`.

What a save keeps of the player's 47 characters, keyed by character id (0 to 46 and 79, and 50 of a scene). CHINIT, CHINIT2 and INIT write its start before the title and scenes, battles and the player change it; the class names and the levels they ask for are CNINIT's, six to a character.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | character_names | `GS 0x69b` | `string[100]` | |
| title | character_titles | `GS 0x2be` | `string[100]` | |
| class_name | character_classes | `GS 0x322` | `string[100]` | |
| class_names | class_names | `GS 0x2257` | `string[100][6]` | |
| class_levels | class_levels | `0x2cfbe` | `int[100][6]` | |
| flags | character_flags | `0x1e9fb` | `int[100]` | |
| sortie_flags | character_sortie_flags | `0x4458` | `int[100]` | |
| level | character_levels | `0x1ea87` | `int[100]` | |
| ex | character_ex | `0x1f063` | `int[100]` | |
| hp | character_hp | `0x1eb4f` | `int[100]` | |
| max_hp | character_max_hp | `0x1ebb3` | `int[100]` | |
| mp | character_mp | `0x1ec17` | `int[100]` | |
| max_mp | character_max_mp | `0x1ec7b` | `int[100]` | |
| sp | character_sp | `0x1ecdf` | `int[100]` | |
| max_sp | character_max_sp | `0x1ed43` | `int[100]` | |
| attack | character_attack | `0x1eda7` | `int[100]` | |
| defense | character_defense | `0x1ee0b` | `int[100]` | |
| magic_attack | character_magic_attack | `0x1ee6f` | `int[100]` | |
| magic_defense | character_magic_defense | `0x1eed3` | `int[100]` | |
| agility | character_agility | `0x1ef37` | `int[100]` | |
| luck | character_luck | `0x1ef9b` | `int[100]` | |
| hp_growth | character_hp_growth | `0x172dd` | `int[100]` | |
| mp_growth | character_mp_growth | `0x17341` | `int[100]` | |
| sp_growth | character_sp_growth | `0x173a5` | `int[100]` | |
| attack_growth | character_attack_growth | `0x17409` | `int[100]` | |
| defense_growth | character_defense_growth | `0x1746d` | `int[100]` | |
| magic_attack_growth | character_magic_attack_growth | `0x174d1` | `int[100]` | |
| magic_defense_growth | character_magic_defense_growth | `0x17535` | `int[100]` | |
| agility_growth | character_agility_growth | `0x17599` | `int[100]` | |
| luck_growth | character_luck_growth | `0x175fd` | `int[100]` | |
| element | character_elements | `0x1f63f` | `int[100]` | `element` (0 names record 0) |
| mover | character_movers | `0x1f6a3` | `int[100]` | |
| step_kind | character_step_kinds | `0x1f707` | `int[100]` | |
| moves | character_moves | `0x1f76b` | `int[100]` | |
| accessory | character_accessories | `0x1f0c7` | `int[100]` | `item` (0 names record 0) |
| armor | character_armors | `0x1f12b` | `int[100]` | `item` (0 names record 0) |
| weapon | character_weapons | `0x1f18f` | `int[100]` | `item` (0 names record 0) |
| bags | character_bags | `0x1f1f3` | `int[100][10]` | `item` (0 names record 0) |
| bag_size | character_bag_sizes | `0x1f5db` | `int[100]` | |
| weapon_kind | character_weapon_kinds | `0x4584` | `int[100]` | |
| armor_kind | character_armor_kinds | `0x45e8` | `int[100]` | |
| attacks | character_attacks | `0x1f833` | `int[100][5]` | `item` (0 names record 0) |
| attack_animations | character_attack_animations | `0x1fa27` | `int[100][5]` | |
| attack_miss_animations | character_attack_miss_animations | `0x1fc1b` | `int[100][5]` | |
| attack_critical_animations | character_attack_critical_animations | `0x1fe0f` | `int[100][5]` | |
| abilities | character_abilities | `0x18377` | `int[100][5]` | `ability` (0 names record 0) |
| ability_levels | character_ability_levels | `0x1856b` | `int[100][5]` | |
| map_picture | character_map_pictures | `0x22282` | `int[100]` | |
| portrait | character_portraits | `0x222e6` | `int[100]` | |
| list_picture | character_list_pictures | `0x238f7` | `int[100]` | |
| battle_picture | character_battle_pictures | `0x1f7cf` | `int[100]` | |
| capture_count | character_capture_counts | `0x4b80` | `int[100]` | |

### unit[100]

Built by: `setunit`.

The units of the map in play: from 1 the player's own, from 30 on the map's. map_unit has what the map's script sets of one; SETCHP, SETENP and SETENPSUB work these values out of it and of the character's or the enemy's record.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x386` | `string[100]` | |
| class_name | unit_classes | `GS 0x3ea` | `string[100]` | |
| level | unit_levels | `0x464c` | `int[100]` | |
| ex | unit_ex | `0x214ef` | `int[100]` | |
| wait | unit_wait | `0x205b3` | `int[100]` | |
| turns | unit_turns | `0x1cb59` | `int[100]` | |
| moves | unit_moves | `0x206df` | `int[100]` | |
| mover | unit_movers | `0x20743` | `int[100]` | |
| step_kind | unit_step_kinds | `0x1c9c7` | `int[100]` | |
| hp | unit_hp | `0x207a7` | `int[100]` | |
| max_hp | unit_max_hp | `0x2080b` | `int[100]` | |
| mp | unit_mp | `0x2086f` | `int[100]` | |
| max_mp | unit_max_mp | `0x208d3` | `int[100]` | |
| sp | unit_sp | `0x20937` | `int[100]` | |
| max_sp | unit_max_sp | `0x2099b` | `int[100]` | |
| attack | unit_attack | `0x209ff` | `int[100]` | |
| defense | unit_defense | `0x20a63` | `int[100]` | |
| magic_attack | unit_magic_attack | `0x20ac7` | `int[100]` | |
| magic_defense | unit_magic_defense | `0x20b2b` | `int[100]` | |
| agility | unit_agility | `0x20b8f` | `int[100]` | |
| luck | unit_luck | `0x20bf3` | `int[100]` | |
| element | unit_elements | `0x4bee` | `int[100]` | `element` (0 names record 0) |
| weapon_kind | unit_weapon_kinds | `0x17215` | `int[100]` | |
| armor_kind | unit_armor_kinds | `0x17279` | `int[100]` | |
| attacks | unit_attacks | `0x20d1f` | `int[100][5]` | `item` (0 names record 0) |
| attack_animations | unit_attack_animations | `0x20f13` | `int[100][5]` | |
| attack_miss_animations | unit_attack_miss_animations | `0x21107` | `int[100][5]` | |
| attack_critical_animations | unit_attack_critical_animations | `0x212fb` | `int[100][5]` | |
| abilities | unit_abilities | `0x1875f` | `int[100][5]` | `ability` (0 names record 0) |
| ability_levels | unit_ability_levels | `0x18953` | `int[100][5]` | |
| conditions | unit_conditions | `0x18b47` | `int[100][150]` | |
| guard | unit_guard | `0x1ca2d` | `int[100]` | |
| map_picture | unit_map_pictures | `0x2054f` | `int[100]` | |
| portrait | unit_portraits | `0x4c52` | `int[100]` | |
| battle_picture | unit_battle_pictures | `0x20cbb` | `int[100]` | |
| steal_chance | unit_steal_chances | `0x1ca91` | `int[100]` | |
| steal_item | unit_steal_items | `0x1caf5` | `int[100]` | `item` (0 names record 0) |

### map_unit[100]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

A unit as the map's own script sets it down, by the unit's number, which unit has too: from 30 on. record is the enemy (0 for none), x and y its cell, first_round and last_round when it comes, extra_level what its level has on top, needed_flag the story flag it asks for, and ai_* its routine, up to a hundred lines tried from the first. FIELD clears these cells and runs the script when a map begins; SETENP then works the unit out of them. A save made on the map holds them.

| field | global | address | type | refers to |
|---|---|---|---|---|
| record | unit_records | `0x204eb` | `int[100]` | `enemy` (0 names record 0) |
| title | unit_titles | `GS 0x44e` | `string[100]` | |
| x | unit_x | `0x20617` | `int[100]` | |
| y | unit_y | `0x2067b` | `int[100]` | |
| first_round | unit_first_rounds | `0x13716` | `int[100]` | |
| last_round | unit_last_rounds | `0x1377a` | `int[100]` | |
| extra_level | unit_extra_levels | `0x137de` | `int[100]` | |
| needed_flag | unit_needed_flags | `0x13842` | `int[100]` | |
| fall_event | unit_fall_events | `0x43ec` | `int[100]` | |
| accessory | unit_accessories | `0x21553` | `int[100]` | `item` (0 names record 0) |
| armor | unit_armors | `0x215b7` | `int[100]` | `item` (0 names record 0) |
| weapon | unit_weapons | `0x2161b` | `int[100]` | `item` (0 names record 0) |
| bag_size | unit_bag_sizes | `0x21a67` | `int[100]` | |
| bags | unit_bags | `0x2167f` | `int[100][10]` | `item` (0 names record 0) |
| ai_conditions | unit_ai_conditions | `0x4cb6` | `int[100][100]` | |
| ai_chances | unit_ai_chances | `0x73c6` | `int[100][100]` | |
| ai_actions | unit_ai_actions | `0x9ad6` | `int[100][100]` | |
| ai_values_a | unit_ai_values_a | `0xc1e6` | `int[100][100]` | |
| ai_values_b | unit_ai_values_b | `0xe8f6` | `int[100][100]` | |
| ai_values_c | unit_ai_values_c | `0x11006` | `int[100][100]` | |

### map_event[100]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

The events of the map in play, keyed by the number its cells carry (map_cell_events). The map's script writes them.

| field | global | address | type |
|---|---|---|---|
| flags | map_event_flags | `0x4321` | `int[100]` |
| round | map_event_rounds | `0x4385` | `int[100]` |

### field_terrain[200]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

The battle background of each kind of terrain on the map in play, keyed as the terrain table. The map's script writes it.

| field | global | address | type |
|---|---|---|---|
| battle_picture | terrain_battle_pictures | `0x4191` | `int[200]` |

### shop_page[5]

Built by: `shop`.

The five pages of the shop in play, each of sixteen item ids, 0 for an empty row, and the story flag each row needs, 0 for none. SHINIT writes them each time a shop opens.

| field | global | address | type | refers to |
|---|---|---|---|---|
| items | shop_items | `0x23a29` | `int[5][16]` | `item` (0 names record 0) |
| story_flags | shop_item_story_flags | `0x23a79` | `int[5][16]` | |

### fusion[500]

Built by: `fusion`.

What an item becomes with the material in play, keyed by item id: CIINIT writes it each time the player has chosen a material in SHOPA.

| field | global | address | type | refers to |
|---|---|---|---|---|
| result | fusion_results | `0x23eb1` | `int[500]` | `item` (0 names record 0) |

### Scope field

Ids 0 to 69. A data file reaches each table below as `field.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A map, by map_id. Its own script (MP...) writes these tables when the map begins. A save made on the map holds them, so a load goes on with them as they were and does not run the script again.

| name | table |
|---|---|
| unit | map_unit |
| event | map_event |
| terrain | field_terrain |

### Scope shop

Ids 0 to 1. A data file reaches each table below as `shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A shop, by shop_kind. SHINIT clears these tables and fills them each time the shop opens.

| name | table |
|---|---|
| page | shop_page |

### Scope material

Ids 164 to 195. A data file reaches each table below as `material.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

What an item is fused with, by its item id (fusion_material_id). CIINIT clears this table and fills it each time the player has chosen one in SHOPA.

| name | table |
|---|---|
| fusion | fusion |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x22354` | choice_result | high | investigation | The row the player chose, from 0; also what a called script answers with (ADDEN's 1 for a unit placed). Set by ADDEN@0x370, ALLMAPMV@0x74d, BTL@0x2db, BTL2@0x145 and 103 more scripts; read by ALLMAP@0x21b7, BTL@0x58b, BTL2@0x2f2, BUNKI@0xa5a and 194 more scripts. |
| `0x22363` | save_choice_result | high | investigation | The row chosen in SBUNKI. Set by SBUNKI@0x60; read by SAVE@0x8e8, SBUNKI@0x960. |
| `0x22bd1` | menu_result | med | investigation | What the player chose in the menu for the caller to do. Set by MENU@0x1; read by ALLMAP@0xcfa, FIELD@0x2c9d, MENU@0xe57. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x16` | saved_window_x | low | investigation | An option SYSTEM3 keeps in the shared profile and gives back; nothing else uses it. Set by SYSTEM3@0x92; read by SYSTEM3@0xea. |
| `0x17` | saved_window_y | low | investigation | An option SYSTEM3 keeps in the shared profile and gives back; nothing else uses it. Set by SYSTEM3@0x95; read by SYSTEM3@0xed. |
| `0x20c` | save_page | high | investigation | The page of ten slots that SAVE shows, 0 to 9; kept in the shared profile. Set by SAVE@0x212; read by SAVE@0x788. |
| `0x213` | scene_portrait_center_x | high | investigation | Where the portrait in the center (surface 6) stands: its left edge. It stands on the screen's bottom. Set by DEVILMES@0xbd6, FITEMMES@0xbe6, FROOMMES@0xdd1, GOODBYMES@0xc5f and 70 more scripts; read by BUNKI@0xba9, CALLBACK_LOAD@0x3fd, CALLBACK_TEXT@0x153, CONFIG@0x369e and 192 more scripts. |
| `0x214` | scene_portrait_center_width | high | investigation | The width of the center portrait. Read by BUNKI@0xba9, CALLBACK_LOAD@0x3fd, CALLBACK_TEXT@0x153, CONFIG@0x369e and 191 more scripts. |
| `0x215` | scene_portrait_center_height | high | investigation | The height of the center portrait. Read by BUNKI@0xba2, CALLBACK_LOAD@0x3f6, CALLBACK_TEXT@0x14c, CONFIG@0x3697 and 192 more scripts. |
| `0x216` | scene_portrait_left_x | high | investigation | Where the portrait in the left (surface 7) stands: its left edge. It stands on the screen's bottom. Set by MAPTALKMES@0x2fb9, SC000@0x5595, SC050@0x60a5, SC100@0x9ee3 and 48 more scripts; read by BUNKI@0xb67, CALLBACK_LOAD@0x3bb, CALLBACK_TEXT@0x111, CONFIG@0x365c and 192 more scripts. |
| `0x217` | scene_portrait_left_width | high | investigation | The width of the left portrait. Read by BUNKI@0xb67, CALLBACK_LOAD@0x3bb, CALLBACK_TEXT@0x111, CONFIG@0x365c and 191 more scripts. |
| `0x218` | scene_portrait_left_height | high | investigation | The height of the left portrait. Read by BUNKI@0xb60, CALLBACK_LOAD@0x3b4, CALLBACK_TEXT@0x10a, CONFIG@0x3655 and 192 more scripts. |
| `0x219` | scene_portrait_right_x | high | investigation | Where the portrait in the right (surface 8) stands: its left edge. It stands on the screen's bottom. Set by ITMODE@0xf71, MAPTALKMES@0x300c, SHOP@0x18ba, SHOPA@0x9c6 and 51 more scripts; read by BUNKI@0xb88, CALLBACK_LOAD@0x3dc, CALLBACK_TEXT@0x132, CONFIG@0x367d and 192 more scripts. |
| `0x21a` | scene_portrait_right_width | high | investigation | The width of the right portrait. Read by BUNKI@0xb88, CALLBACK_LOAD@0x3dc, CALLBACK_TEXT@0x132, CONFIG@0x367d and 195 more scripts. |
| `0x21b` | scene_portrait_right_height | high | investigation | The height of the right portrait. Read by BUNKI@0xb81, CALLBACK_LOAD@0x3d5, CALLBACK_TEXT@0x12b, CONFIG@0x3676 and 196 more scripts. |
| `0x21c` | scene_top_picture_x | med | investigation | The left edge of the picture on surface 10. Read by BUNKI@0xbc3, CALLBACK_LOAD@0x417, CALLBACK_TEXT@0x16d, CONFIG@0x36b8 and 191 more scripts. |
| `0x21d` | scene_top_picture_width | med | investigation | The width of the picture on surface 10. Read by BUNKI@0xbc3, CALLBACK_LOAD@0x417, CALLBACK_TEXT@0x16d, CONFIG@0x36b8 and 191 more scripts. |
| `0x21e` | scene_top_picture_height | med | investigation | The height of the picture on surface 10. Read by BUNKI@0xbc3, CALLBACK_LOAD@0x417, CALLBACK_TEXT@0x16d, CONFIG@0x36b8 and 191 more scripts. |
| `0x223` | portrait_center_eyes_x | med | investigation | Where in the center portrait the moving eyes begin: x. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x1d; read by FANIME@0x72. |
| `0x224` | portrait_center_eyes_y | med | investigation | Where in the center portrait the moving eyes begin: y. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x22; read by FANIME@0x79. |
| `0x225` | portrait_center_eyes_width | med | investigation | The width of the center portrait's moving eyes. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x13; read by FANIME@0x87. |
| `0x226` | portrait_center_eyes_height | med | investigation | The height of the center portrait's moving eyes. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x18; read by FANIME@0x6b. |
| `0x227` | portrait_center_mouth_x | med | investigation | Where in the center portrait the moving mouth begins: x. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x40; read by FANIME@0xc7. |
| `0x228` | portrait_center_mouth_y | med | investigation | Where in the center portrait the moving mouth begins: y. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x45; read by FANIME@0xce. |
| `0x229` | portrait_center_mouth_width | med | investigation | The width of the center portrait's moving mouth. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x36; read by FANIME@0xdc. |
| `0x22a` | portrait_center_mouth_height | med | investigation | The height of the center portrait's moving mouth. SETAMC sets it for the picture, FANIME draws by it. Set by SETAMC@0x3b; read by FANIME@0xc0. |
| `0x22b` | portrait_left_eyes_x | med | investigation | Where in the left portrait the moving eyes begin: x. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x1d; read by FANIME@0x1a2. |
| `0x22c` | portrait_left_eyes_y | med | investigation | Where in the left portrait the moving eyes begin: y. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x22; read by FANIME@0x1a9. |
| `0x22d` | portrait_left_eyes_width | med | investigation | The width of the left portrait's moving eyes. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x13; read by FANIME@0x1b7. |
| `0x22e` | portrait_left_eyes_height | med | investigation | The height of the left portrait's moving eyes. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x18; read by FANIME@0x19b. |
| `0x22f` | portrait_left_mouth_x | med | investigation | Where in the left portrait the moving mouth begins: x. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x40; read by FANIME@0x1f7. |
| `0x230` | portrait_left_mouth_y | med | investigation | Where in the left portrait the moving mouth begins: y. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x45; read by FANIME@0x1fe. |
| `0x231` | portrait_left_mouth_width | med | investigation | The width of the left portrait's moving mouth. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x36; read by FANIME@0x20c. |
| `0x232` | portrait_left_mouth_height | med | investigation | The height of the left portrait's moving mouth. SETAML sets it for the picture, FANIME draws by it. Set by SETAML@0x3b; read by FANIME@0x1f0. |
| `0x233` | portrait_right_eyes_x | med | investigation | Where in the right portrait the moving eyes begin: x. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x1d; read by FANIME@0x2d2. |
| `0x234` | portrait_right_eyes_y | med | investigation | Where in the right portrait the moving eyes begin: y. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x22; read by FANIME@0x2d9. |
| `0x235` | portrait_right_eyes_width | med | investigation | The width of the right portrait's moving eyes. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x13; read by FANIME@0x2e7. |
| `0x236` | portrait_right_eyes_height | med | investigation | The height of the right portrait's moving eyes. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x18; read by FANIME@0x2cb. |
| `0x237` | portrait_right_mouth_x | med | investigation | Where in the right portrait the moving mouth begins: x. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x40; read by FANIME@0x327. |
| `0x238` | portrait_right_mouth_y | med | investigation | Where in the right portrait the moving mouth begins: y. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x45; read by FANIME@0x32e. |
| `0x239` | portrait_right_mouth_width | med | investigation | The width of the right portrait's moving mouth. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x36; read by FANIME@0x33c. |
| `0x23a` | portrait_right_mouth_height | med | investigation | The height of the right portrait's moving mouth. SETAMR sets it for the picture, FANIME draws by it. Set by SETAMR@0x3b; read by FANIME@0x320. |
| `0x241` | loop_i | high | investigation | A loop counter many scripts share. Set by ADDCH@0x110, ADDEN@0xfb, ADDEN100@0x4ae, ADVNOVELSYS@0x9b and 81 more scripts; read by ADDCH@0x115, ADDEN@0x100, ADDEN100@0x4b3, DEVILMES@0xbc6 and 195 more scripts. |
| `0x245` | message_window_y | high | investigation | Where the message window stands: 0x1b2 at the bottom, 10 at the top. An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0x263, CONFIG@0xee8, DEVILMES@0x64c, EUSHULLY@0x10 and 184 more scripts; read by ADVNOVELSYS@0x3e2, BUNKI@0xbe0, CALLBACK_LOAD@0x26c, CALLBACK_TEXT@0x18a and 199 more scripts. |
| `0x247` | message_window_alpha | med | investigation | The message window's transparency, 0 to 16, as op get-message-window-alpha gives it; the text redraw query writes its third answer here too. Set by BUNKI@0x69, CALLBACK_LOAD@0x431, CALLBACK_TEXT@0x187, CONFIG@0xc45 and 218 more scripts; read by BUNKI@0x75, CALLBACK_LOAD@0x43b, CALLBACK_TEXT@0x191, CONFIG@0xc4a and 218 more scripts. |
| `0x248` | loop_j | med | investigation | A second loop counter, of four scenes. Set by SC170@0x5a0a, SC200@0x83c4, SC260@0x6624, SC340@0x48f4; read by SC170@0x5a27, SC200@0x83e1, SC260@0x6641, SC340@0x4911. |
| `0x24b` | scratch_x | med | investigation | Scratch: the cursor's x, or the first answer of the text redraw query. Set by BUNKI@0x69, DEVILMES@0x167, EXPUP@0x6c, FITEMMES@0x167 and 187 more scripts; read by DEVILMES@0x16e, FITEMMES@0x16e, FROOMMES@0x16e, GOODBYMES@0x16e and 161 more scripts. |
| `0x24c` | scratch_y | med | investigation | Scratch: the cursor's y, or the second answer of the text redraw query. Set by BUNKI@0x69, DEVILMES@0x167, EXPUP@0x6c, FITEMMES@0x167 and 187 more scripts; read by DEVILMES@0x21a, FITEMMES@0x21a, FROOMMES@0x21a, GOODBYMES@0x21a and 161 more scripts. |
| `0x706` | portrait_center_blink_frames | med | investigation | How many frames a blink of the center portrait has (5). SETAMC sets it. Set by SETAMC@0x2c; read by FANIME@0x47. |
| `0x707` | portrait_center_blink_frame | med | investigation | The frame the blink is at. Set by FANIME@0x4e, SETAMC@0x27; read by FANIME@0x64. |
| `0x708` | portrait_center_blink_wait | med | investigation | Counts down to the next blink, drawn from 0 to 99. Set by DEVILMES@0xbe2, FANIME@0x47, FITEMMES@0xbf2, FROOMMES@0xddd and 71 more scripts; read by FANIME@0x34. |
| `0x709` | portrait_left_blink_frames | med | investigation | How many frames a blink of the left portrait has (5). SETAML sets it. Set by SETAML@0x2c; read by FANIME@0x177. |
| `0x70a` | portrait_left_blink_frame | med | investigation | The frame the blink is at. Set by FANIME@0x17e, SETAML@0x27; read by FANIME@0x194. |
| `0x70b` | portrait_left_blink_wait | med | investigation | Counts down to the next blink, drawn from 0 to 99. Set by FANIME@0x177, MAPTALKMES@0x2fc5, SC000@0x55a1, SC050@0x60b1 and 49 more scripts; read by FANIME@0x164. |
| `0x70c` | portrait_right_blink_frames | med | investigation | How many frames a blink of the right portrait has (5). SETAMR sets it. Set by SETAMR@0x2c; read by FANIME@0x2a7. |
| `0x70d` | portrait_right_blink_frame | med | investigation | The frame the blink is at. Set by FANIME@0x2ae, SETAMR@0x27; read by FANIME@0x2c4. |
| `0x70e` | portrait_right_blink_wait | med | investigation | Counts down to the next blink, drawn from 0 to 99. Set by FANIME@0x2a7, MAPTALKMES@0x3018, SC000@0x55f4, SC050@0x6104 and 48 more scripts; read by FANIME@0x294. |
| `0x70f` | portrait_center_mouth_frames | med | investigation | How many pictures the center portrait's mouth has (3). SETAMC sets it. Set by SETAMC@0x4f; read by FANIME@0x102. |
| `0x710` | portrait_center_mouth_frame | med | investigation | The one shown. Set by FANIME@0x10a, SETAMC@0x4a; read by FANIME@0xc0. |
| `0x711` | portrait_left_mouth_frames | med | investigation | How many pictures the left portrait's mouth has (3). SETAML sets it. Set by SETAML@0x4f; read by FANIME@0x232. |
| `0x712` | portrait_left_mouth_frame | med | investigation | The one shown. Set by FANIME@0x23a, SETAML@0x4a; read by FANIME@0x1f0. |
| `0x713` | portrait_right_mouth_frames | med | investigation | How many pictures the right portrait's mouth has (3). SETAMR sets it. Set by SETAMR@0x4f; read by FANIME@0x362. |
| `0x714` | portrait_right_mouth_frame | med | investigation | The one shown. Set by FANIME@0x36a, SETAMR@0x4a; read by FANIME@0x320. |
| `0x752` | portrait_animation_interval | med | investigation | The time between two steps of the portraits, in milliseconds, as op 0xd8 takes it (100). Set by DEVILMES@0xb07, FITEMMES@0xb17, FROOMMES@0xd02, GOODBYMES@0xb90 and 27 more scripts; read by ALLMAP@0x21b2, DEVILMES@0x731, EUSHULLY@0x4da, EXPUP@0x83d and 183 more scripts. |
| `0x759` | law | high | investigation | The ruler's Law, 0 to 999, the left gauge of the state page (INFO1). Scenes raise it and ask for a range of it. Set by CONFIG@0x2454, MAPTALKMES@0x1d73f, SC000@0x11efa, SC050@0xec2 and 42 more scripts; read by INFO1@0x2c5, MAPTALKMES@0x871, SC000@0x1233, SC001@0x9a7 and 44 more scripts. |
| `0x75a` | chaos | high | investigation | The ruler's Chaos, 0 to 999, the right gauge of the state page (INFO1). Scenes raise it and ask for a range of it, and the item ＳＧ－７ adds 50 (CHANGECLASS@0xc9c). Inside MAPTALKMES both hold scratch values. Set by CHANGECLASS@0x7bf, CONFIG@0x2459, MAPTALKMES@0x88c, SC000@0x11f01 and 36 more scripts; read by CHANGECLASS@0x7bf, INFO1@0x311, MAPTALKMES@0x876, SC000@0x124f and 40 more scripts. |
| `0x75b` | conquest_level | med | investigation | 制圧レベル, as the save page titles it: 0 at the start of a play, one more with each realm that is taken or falls (SC190 to SC540, whose scenes say 制圧レベルＵＰ). Each step also sets the story flag 0x3d4 + the level. Enemies and the shops' rare finds grow with it. Set by CONFIG@0x245e, SC000@0x117a0d, SC190@0xb6c, SC220@0xcc4 and 8 more scripts; read by FIELD@0x3fb2, INFO1@0x591, NEXTWEEK@0x15c, RTC056@0x9 and 14 more scripts. |
| `0x75c` | plays_finished | med | investigation | How many plays were finished: SC550 adds one at an ending and goes back to SC000, which then offers to save and has CONFIG let the player take more along. NEXTWEEK (up to 4) and MPEV39 (up to 5) roll once more and higher for each, and SAVE keeps it in the slot's first save_line_values. Set by SC550@0x1fca7; read by CONFIG@0x2080, NEXTWEEK@0x539, SAVE@0x142b, MPEV39@0x8c and 2 more scripts. |
| `0x75d` | map_view_x | high | investigation | The column the view begins at. It shows 21 columns and 14 rows. Set by FIELD@0x33d, FIELDMV@0x53, RTA052@0x85; read by CHANGEIT@0x4be, DRAWMAP@0x8d, FIELD@0x347, FIELDMV@0x7c and 6 more scripts. |
| `0x75e` | map_view_y | high | investigation | The row the view begins at. Set by FIELD@0x342, FIELDMV@0x58, RTA052@0x8a; read by CHANGEIT@0x4e8, DRAWMAP@0x9b, FIELD@0x35a, FIELDMV@0x81 and 6 more scripts. |
| `0x3c15` | map_view_max_x | high | investigation | The rightmost column the view can begin at. Set by MP00@0x13e1, MP01@0x2ece, MP02@0x2585, MP03@0x2d61 and 66 more scripts; read by ATSEEK@0x198, ATSEEK2@0x449, CHANGEIT@0x19b, DRAWMAP@0xdc7 and 13 more scripts. |
| `0x3c16` | map_view_max_y | high | investigation | The lowest row the view can begin at. Set by MP00@0x13eb, MP01@0x2ed8, MP02@0x258f, MP03@0x2d6b and 66 more scripts; read by ATSEEK@0x1ad, ATSEEK2@0x463, CHANGEIT@0x215, DRAWMAP@0xddc and 13 more scripts. |
| `0x3c17` | map_view_min_x | high | investigation | The leftmost column the view can begin at. Set by MP00@0x13dc, MP01@0x2ec9, MP02@0x2580, MP03@0x2d5c and 66 more scripts; read by ATSEEK@0x183, ATSEEK2@0x444, CHANGEIT@0x28f, DRAWMAP@0xdb9 and 13 more scripts. |
| `0x3c18` | map_view_min_y | high | investigation | The highest row the view can begin at. Set by MP00@0x13e6, MP01@0x2ed3, MP02@0x258a, MP03@0x2d66 and 66 more scripts; read by ATSEEK@0x18a, ATSEEK2@0x45e, CHANGEIT@0x128, DRAWMAP@0xdc0 and 13 more scripts. |
| `0x4451` | own_unit_count | high | investigation | How many units the player's side has on the field. Set by FIELD@0x2f0, SETCHPSUB@0x52c; read by APFIELD@0x2ff, FIELD@0x965, RTA055@0x4b, SETCHPSUB@0x52c. |
| `0x4452` | enemy_unit_count | high | investigation | How many units the enemies have on the field; at 0 the events with flag 0x40 run. Set by APFIELD@0x1f1, FIELD@0x2f5, RTA055@0x44, SETENPSUB@0xc27; read by APFIELD@0x1f1, FIELD@0x712, RTA055@0x44, SETENPSUB@0xc27. |
| `0x4453` | command_window_x | high | investigation | Where the commands' window stands: x. Set by FIELD@0x1fb; read by FIELD@0xd5a. |
| `0x4454` | command_window_y | high | investigation | Where the commands' window stands: y. Set by FIELD@0x200; read by FIELD@0xd68. |
| `0x4455` | week | high | investigation | The weeks since the game began: four to a month, twelve months to a year (INFO1). NEXTWEEK adds one. Set by CONFIG@0x2463, NEXTWEEK@0x0, NSYSTEM3@0x5d; read by ALLMAP@0x10f0, INFO1@0x4e6, NEXTWEEK@0x0, SAVE@0x1168. |
| `0x4456` | weeks_left | med | investigation | Weeks until something falls due: the scenes set it, NEXTWEEK counts it down and the world map stops the player at 0. Set by CONFIG@0x2468, NEXTWEEK@0x15, SC000@0x2518, SC140@0x6c51 and 14 more scripts; read by ALLMAP@0x11e, NEXTWEEK@0x7. |
| `0x4457` | shop_money_spent | high | investigation | All the money spent in the shops: 50,000, 100,000 and 200,000 set a story flag each that brings something new (SHOP, SHOPA). Set by CONFIG@0x2472, SHOP@0x1610, SHOPA@0x8f4; read by SHOP@0x1610, SHOPA@0x8f4. |
| `0x4be4` | weeks_since_flags | med | investigation | The weeks since story flags 0x3ce, 0x3cd and 0x252 were set: at 12 NEXTWEEK sets the flag that lets their next scene come (0x3ca, 0x3cb, 0x3c7). Set by CONFIG@0x251c, NEXTWEEK@0x26; read by NEXTWEEK@0x26. |
| `0x1e96f` | own_unit_end | high | investigation | One past the last unit of the player's side. They are 1 to 29. Set by FIELD@0x96c, SETCHP@0x16d, MP00@0x10dd, MP01@0x2bd9 and 71 more scripts; read by FIELD@0x404, SETCHP@0xa7, STANDBY2@0x29ba, STANDBY3@0xe05 and 4 more scripts. |
| `0x1e970` | enemy_unit_end | high | investigation | One past the last unit of the enemies. They are 30 to 99. Set by ADDEN100@0x6bc, FIELD@0x6c9, MP00@0x10e2, MP01@0x2bde and 68 more scripts; read by ADDEN@0xfb, ADDEN100@0x4ae, FIELD@0x3fd, NEXTROUND@0x596 and 1 more script. |
| `0x1e971` | map_event_count | high | investigation | One more than the number of the field's events. Set by MP00@0x13d7, MP01@0x2ec4, MP02@0x257b, MP03@0x2d57 and 66 more scripts; read by FIELD@0x4549. |
| `0x1e972` | field_frame_time | med | investigation | Milliseconds between two frames of the field: 50, 40, 33 or 25 (CONFIG@0x1bb8 and on). A 0 becomes 40 at the start (SYSTEM3). Set by CONFIG@0xc3d, SYSTEM3@0x9b; read by CONFIG@0xc42, FIELD@0x2dd6, RTA052@0xaf, SYSTEM3@0xf3. |
| `0x1e974` | round | high | investigation | The round, from 0; the game shows one more. A round is 500 frames; the reinforcements of the gates come at its start (NEXTROUND). Set by FIELD@0x2d7; read by DRAWMAP@0x60e, FIELD@0x453d, NEXTROUND@0xbb, SAVE@0x106d and 3 more scripts. |
| `0x1e975` | round_frame | high | investigation | The frame of the round, 0 to 499. A unit's turn comes when its unit_wait is over. Set by FIELD@0x2dc; read by DRAWMAP@0x615, FIELD@0x2f20, RTC056@0x33, MPEV05@0x3dc. |
| `0x1e9fa` | money | high | investigation | 軍資金, up to 9,999,999. A new game starts with 3000 (INIT@0x3). Set by ADDMONEY@0x61, INIT@0x3, RITE@0x19f3, SHOP@0x1609 and 5 more scripts; read by ADDMONEY@0x61, INFO1@0x5ac, RITE@0x19f3, SHOP@0x15f7 and 8 more scripts. |
| `0x20486` | unit_count | high | investigation | How many units are on the field. Set by APFIELD@0x2ff, FIELD@0x2e1, RTA055@0x4b, SETCHPSUB@0x525 and 1 more script; read by DRAWMAP@0xf7b, FIELD@0x258e, ORDERWINMV@0x4a1, RTA052@0x114 and 2 more scripts. |
| `0x21cd7` | novel_chapter_count | high | investigation | How many chapters the list has; kept in the shared profile. Set by NSTART@0x0, NSYSTEM3@0xdb, SC0000@0x6267, SC0001@0x1d704 and 6 more scripts; read by NSTART@0xd, NSYSTEM3@0xde, SC0000@0x626a, SC0001@0x1d707 and 6 more scripts. |
| `0x21d3e` | own_units_returned | med | investigation | How many of the player's units went home (帰還) and take no place on the field. Set by FIELD@0x2bc; read by FIELD@0x4c6e, STANDBY3@0xe0c. |
| `0x21d3f` | summoner_returned | low | investigation | The same for character 15, who may go home and come again. Set by FIELD@0x7eba; read by FIELD@0x4c75, STANDBY3@0xe0c. |
| `0x21d50` | party_level | med | investigation | The average level of the characters that count, as FIELD and NEXTWEEK take it; two maps take one character's (SETENPSUB@0x3e4). Set by FIELD@0x7157, NEXTWEEK@0x47e, SETENPSUB@0x3db; read by FIELD@0x71fa, NEXTWEEK@0x14e, SETENPSUB@0x429, MPEV39@0xca. |
| `0x21db6` | rare_enemy_step | low | investigation | Which of the units of ADDEN100's list comes next. Set by ADDEN100@0x18, NEXTWEEK@0xe2, MPEV52@0x10b, MPEV53@0x10b and 5 more scripts; read by ADDEN100@0x81, MPEV52@0x10b, MPEV53@0x10b, MPEV54@0x10b and 4 more scripts. |
| `0x21db8` | field_talk_count | high | investigation | How many of the talks between two units standing side by side this field had; two is the most (MAPTALKMES). Set by FIELD@0x2eb, MAPTALKMES@0x2ecd; read by MAPTALKMES@0x87b. |
| `0x2234b` | scene_picture_offset_y | high | investigation | How far down in the picture the screen begins, for one taller than the screen. HIDEWIN moves it by 5. Set by EUSHULLY@0x45a, HIDEWIN@0x124, INFOMES@0x185d, SCROLL@0x25 and 131 more scripts; read by BUNKI@0xadf, CALLBACK_LOAD@0x333, CALLBACK_TEXT@0x89, CONFIG@0x35d4 and 192 more scripts. |
| `0x22353` | choice_count | high | investigation | How many rows the next question has. The caller adds the rows, BUNKI and MES read it and set it back to 0. Set by ALLMAP@0x1c80, BUNKI@0xaa3, CHANGEIT@0x18ff, CHECKOCC@0xf4 and 71 more scripts; read by ALLMAP@0x1c6d, BUNKI@0x9f, BUNKIMOVE@0x0, CHANGEIT@0x18f3 and 72 more scripts. |
| `0x22360` | choice_offset_x | med | investigation | Added to where BUNKI puts its rows: x. The world map, SHOPF and RITE set it. Set by ALLMAP@0x20cb, RITE@0xafb, SHOPF@0x8a0; read by BUNKI@0x151, BUNKIMOVE@0xad. |
| `0x22361` | choice_offset_y | med | investigation | Added to where BUNKI puts its rows: y. Set by ALLMAP@0x20e0, RITE@0xb02, SHOPF@0x8a7; read by BUNKI@0x156, BUNKIMOVE@0xb2. |
| `0x22362` | save_choice_count | high | investigation | How many rows SBUNKI's question has. Set by SAVE@0x853, SBUNKI@0x9ab; read by SAVE@0x847, SBUNKI@0x67, SBUNKIMOVE@0x0. |
| `0x22371` | forecast_window_x | med | investigation | Where FIELD has DRAWBTLS draw the forecast of a battle: x. Set by FIELD@0x65d2; read by DRAWBTLS@0x5ab. |
| `0x22372` | forecast_window_y | med | investigation | Where FIELD has DRAWBTLS draw it: y. Set by FIELD@0x65d7; read by DRAWBTLS@0x5b0. |
| `0x22373` | move_target_x | high | investigation | The column a unit is to go to. Set by FIELD@0x608e, RTA002@0x25d, RTA004@0xda, RTA012@0x38c and 30 more scripts; read by FIELD@0x47ac, MVROUTE@0x55, RTA028@0x1b0, RTA029@0x1a2 and 23 more scripts. |
| `0x22374` | move_target_y | high | investigation | The row a unit is to go to. Set by FIELD@0x6093, RTA002@0x262, RTA004@0xdf, RTA012@0x391 and 30 more scripts; read by FIELD@0x47dd, MVROUTE@0x5a, RTA028@0x1b6, RTA029@0x1a8 and 23 more scripts. |
| `0x22378` | map_event_x | high | investigation | The column of the event's cell, -1 for one without a cell. Set by CHANGEIT@0x1a2e, FIELD@0x459b; read by CHANGEIT@0x27bf, FOUNDIT@0x5, MPEV39@0x6d. |
| `0x22379` | map_event_y | high | investigation | The row of the event's cell, -1 for one without a cell. Set by CHANGEIT@0x1a33, FIELD@0x45a2; read by CHANGEIT@0x27cd, FOUNDIT@0xa, MPEV39@0x6d. |
| `0x22382` | x | high | investigation | A column handed to a called script, or a loop's. Set by CHANGEIT@0x2b4e, FIELD@0x6c84, FOUNDIT@0x5, FROOMMES@0x96c and 86 more scripts; read by FROOMMES@0x971, RTA052@0x5, SETGRIT@0x0, MP02@0x259e and 84 more scripts. |
| `0x22383` | y | high | investigation | A row handed to a called script, or a loop's. Set by CHANGEIT@0x2b53, FIELD@0x6c89, FOUNDIT@0xa, FROOMMES@0x97f and 86 more scripts; read by FROOMMES@0x984, RTA052@0x18, SETGRIT@0x5, MP02@0x25b1 and 84 more scripts. |
| `0x22386` | seek_found_count | med | investigation | How many cells the search found. Set by MVSEEK@0x8d, MVSEEK2@0x9e, MVSEEK3@0xa6, MVSEEK4@0x13 and 5 more scripts; read by ADDCH@0x43, ADDEN@0x43, NEXTROUND@0x453, RTA002@0x79 and 26 more scripts. |
| `0x22387` | seek_enemy_in_range | med | investigation | How many units of the other side the action reaches, as ATSEEK and ATSEEK2 count them for the enemies' routine. Set by ATSEEK@0x1a, ATSEEK2@0xfc, MVSEEK2@0x83, MVSEEK3@0x83; read by ATSEEK2@0x767, RTA015@0x75, RTA016@0x61, RTC001@0x1ca and 10 more scripts. |
| `0x22388` | seek_ally_in_range | med | investigation | The same of the unit's own side. Set by ATSEEK@0x358, ATSEEK2@0x101, MVSEEK5@0x83, MVSEEK7@0x83; read by ATSEEK2@0x734, RTA014@0x71, RTA015@0x7c, RTC010@0xe4 and 6 more scripts. |
| `0x22389` | add_x | high | investigation | The column ADDEN, ADDEN100 or ADDCH is to place a unit at; the nearest free cell when it is taken. Set by ADDCH@0xf1, ADDEN@0xf1, ADDEN100@0x0, APFIELD@0x256 and 6 more scripts; read by ADDCH@0x0, ADDEN@0x0, ADDEN100@0x4de, NEXTROUND@0x417. |
| `0x2238a` | add_y | high | investigation | The row it is to be placed at. Set by ADDCH@0xf6, ADDEN@0xf6, ADDEN100@0x5, APFIELD@0x25b and 6 more scripts; read by ADDCH@0x0, ADDEN@0x0, ADDEN100@0x4e4, NEXTROUND@0x417. |
| `0x2238b` | seek_x | high | investigation | Where the search of the MVSEEK and ATSEEK scripts begins: x. Set by ADDCH@0x2a, ADDEN@0x2a, FIELD@0x5008, NEXTROUND@0x441 and 37 more scripts; read by ATSEEK@0x6, FIELD@0x5019, MVSEEK@0x0, MVSEEK2@0x0 and 8 more scripts. |
| `0x2238c` | seek_y | high | investigation | Where the search begins: y. Set by ADDCH@0x2f, ADDEN@0x2f, FIELD@0x5014, NEXTROUND@0x446 and 37 more scripts; read by ATSEEK@0xb, FIELD@0x504a, MVSEEK@0x5, MVSEEK2@0x5 and 8 more scripts. |
| `0x22394` | map_view_target_x | high | investigation | Where FIELDMV is to move the view: x. Set by FIELD@0x2942, FIELDMV@0xe, NEXTROUND@0x7e5, WARP@0x3b and 12 more scripts; read by FIELDMV@0x0. |
| `0x22395` | map_view_target_y | high | investigation | Where FIELDMV is to move the view: y. Set by FIELD@0x2950, FIELDMV@0x21, NEXTROUND@0x7ec, WARP@0x42 and 12 more scripts; read by FIELDMV@0x13. |
| `0x22396` | turn_list_first | med | investigation | The first row of the order of the units on the screen. Set by DRAWMAP@0x10be, FIELD@0x24e1, ORDERWINMV@0x4d1; read by DRAWMAP@0x10a9, FIELD@0xebe, ORDERWINMV@0x99. |
| `0x22397` | field_cursor_cell | high | investigation | The cell of the view under the cursor: 21 x row + column. Set by FIELD@0xb911; read by DRAWMAP@0xb61. |
| `0x22862` | action_target_x | high | investigation | The column of the cell the action is aimed at. Set by FIELD@0x726b, RTA014@0x64, RTA015@0x68, RTA016@0x54 and 4 more scripts; read by ATSEEK2@0x119, FIELD@0x628d, RTA015@0x152, RTA049@0x18. |
| `0x22863` | action_target_y | high | investigation | The row of the cell the action is aimed at. Set by FIELD@0x7270, RTA014@0x69, RTA015@0x6d, RTA016@0x59 and 4 more scripts; read by ATSEEK2@0x119, FIELD@0x62a9, RTA049@0x18. |
| `0x22864` | look_marker_x | med | investigation | Where on the map the cross of the looking mode stands, in dots: x. Set by FIELD@0x6070; read by FIELD@0x9774. |
| `0x22865` | look_marker_y | med | investigation | The same: y. Set by FIELD@0x6077; read by FIELD@0x9732. |
| `0x238f5` | world_map_view_x | high | investigation | Where the world map's view begins: x. Set by ALLMAP@0xcc9; read by ALLMAP@0x3a6. |
| `0x238f6` | world_map_view_y | high | investigation | Where the world map's view begins: y. Set by ALLMAP@0xcce; read by ALLMAP@0x3b5. |
| `0x23a24` | status_window_x | high | investigation | Where the window stands: x. Set by CHSTATUS@0x1b, FIELD@0x9a8, SHOPF@0x2f, STANDBY2@0x8a and 1 more script; read by DRAWCHS@0x1249, FIELD@0xccf. |
| `0x23a25` | status_window_y | high | investigation | Where the window stands: y. Set by CHSTATUS@0x20, FIELD@0x9ad, SHOPF@0x34, STANDBY2@0x8f and 1 more script; read by DRAWCHS@0x1249, FIELD@0xcdd. |
| `0x240c4` | gain_popup_count | high | investigation | How many rows EXPUP has to show. Set by EXPUP@0x830, MAPTALKMES@0x32e5, SCTMP@0xab4, SC000@0x791a2 and 34 more scripts; read by EXPUP@0xe, MAPTALKMES@0x32a2, SCTMP@0xa71, SC000@0x7915f and 34 more scripts. |
| `0x2d217` | class_change_max_hp | high | investigation | What the class adds to HP, or what a rebirth sets it to. Set by CCINIT@0xda; read by CHANGECLASS@0x484. |
| `0x2d218` | class_change_max_mp | high | investigation | What the class adds to MP, or what a rebirth sets it to. Set by CCINIT@0xdf; read by CHANGECLASS@0x490. |
| `0x2d219` | class_change_max_sp | high | investigation | What the class adds to SP, or what a rebirth sets it to. Set by CCINIT@0xe4; read by CHANGECLASS@0x49c. |
| `0x2d21a` | class_change_attack | high | investigation | What the class adds to 物理攻撃, or what a rebirth sets it to. Set by CCINIT@0xe9; read by CHANGECLASS@0x4e1. |
| `0x2d21b` | class_change_defense | high | investigation | What the class adds to 物理防御, or what a rebirth sets it to. Set by CCINIT@0xee; read by CHANGECLASS@0x4ef. |
| `0x2d21c` | class_change_magic_attack | high | investigation | What the class adds to 魔法攻撃, or what a rebirth sets it to. Set by CCINIT@0xf3; read by CHANGECLASS@0x4fd. |
| `0x2d21d` | class_change_magic_defense | high | investigation | What the class adds to 魔法防御, or what a rebirth sets it to. Set by CCINIT@0xf8; read by CHANGECLASS@0x50b. |
| `0x2d21e` | class_change_agility | high | investigation | What the class adds to 敏捷性, or what a rebirth sets it to. Set by CCINIT@0xfd; read by CHANGECLASS@0x519. |
| `0x2d21f` | class_change_luck | high | investigation | What the class adds to 運, or what a rebirth sets it to. Set by CCINIT@0x102; read by CHANGECLASS@0x527. |
| `0x2d223` | class_change_moves | high | investigation | How far it then moves. Set by CCINIT@0x35; read by CHANGECLASS@0x559. |
| `0x2d23e` | class_change_ability_levels | med | investigation | The level of each. Set by CCINIT@0xad; read by CHANGECLASS@0x673. |
| `0x2d243` | class_change_bag_size | high | investigation | The character_bag_sizes the class gives. Set by CCINIT@0x3a; read by CHANGECLASS@0x571. |
| `0x2d244` | class_change_hp_growth | high | investigation | The character_hp_growth the class gives. Set by CCINIT@0x107; read by CHANGECLASS@0x57d. |
| `0x2d245` | class_change_mp_growth | high | investigation | The character_mp_growth the class gives. Set by CCINIT@0x10c; read by CHANGECLASS@0x589. |
| `0x2d246` | class_change_sp_growth | high | investigation | The character_sp_growth the class gives. Set by CCINIT@0x111; read by CHANGECLASS@0x595. |
| `0x2d247` | class_change_attack_growth | high | investigation | The character_attack_growth the class gives. Set by CCINIT@0x116; read by CHANGECLASS@0x5a1. |
| `0x2d248` | class_change_defense_growth | high | investigation | The character_defense_growth the class gives. Set by CCINIT@0x11b; read by CHANGECLASS@0x5ad. |
| `0x2d249` | class_change_magic_attack_growth | high | investigation | The character_magic_attack_growth the class gives. Set by CCINIT@0x120; read by CHANGECLASS@0x5b9. |
| `0x2d24a` | class_change_magic_defense_growth | high | investigation | The character_magic_defense_growth the class gives. Set by CCINIT@0x125; read by CHANGECLASS@0x5c5. |
| `0x2d24b` | class_change_agility_growth | high | investigation | The character_agility_growth the class gives. Set by CCINIT@0x12a; read by CHANGECLASS@0x5d1. |
| `0x2d24c` | class_change_luck_growth | high | investigation | The character_luck_growth the class gives. Set by CCINIT@0x12f; read by CHANGECLASS@0x5dd. |
| `0x39d71` | battle_damage | high | investigation | What the blow takes from HP, at least 1. Set by BTL@0x519, BTL2@0x280, BTL3@0x48f, CALCASSIST@0xa and 4 more scripts; read by BTL@0x38a, BTL2@0x11c, BTL3@0x12, CALCEXP@0x181 and 4 more scripts. |
| `0x39d76` | battle_attack | high | investigation | Each side's power as CALCSP and SETBTL find it. Set by BTL@0xd56, BTL2@0x7e3, CALCSP@0x462, SETBTL@0x8e; read by BTL@0x221, BTL2@0x77, CALCBTL@0x13, CALCSP@0x45d and 7 more scripts. |
| `0x39d78` | battle_defense | high | investigation | What each side takes off a blow. Set by BTL@0xd5b, BTL2@0x7e8, CALCSP@0x471, SETBTL@0x95; read by BTL@0x226, BTL2@0x7c, CALCBTL@0x2f, CALCSP@0x46c and 9 more scripts. |
| `0x39d7a` | battle_critical | high | investigation | Each side's chance of a critical hit in percent: the difference in luck, 0 to 99. It doubles the damage. Set by BTL@0xd60, BTL2@0x7ed, CALCSP@0x480, SETBTL@0x9c and 1 more script; read by BTL@0x22b, BTL2@0x81, CALCBTL@0x1d, CALCSP@0x47b and 2 more scripts. |
| `0x39d7c` | battle_hit | high | investigation | Each side's chance to hit in percent, 1 to 99. Set by BTL@0xd51, BTL2@0x7de, CALCSP@0x453, SETBTL@0x87 and 1 more script; read by BTL@0x21c, BTL2@0x72, CALCBTL@0xe, CALCSP@0x44e and 2 more scripts. |
| `0x39e46` | unit_turn_item_cost | med | investigation | What the turn's item changes add to the wait: 5 each, up to 50. Set by CHANGEIT@0x2292, FIELD@0x46bb, RTA005@0x20a, RTA054@0x4; read by CHANGEIT@0x2292, FIELD@0x4708, RTA054@0x167. |
| `0x39e5b` | ai_row | high | investigation | The row of the routine ENRTN is at. Set by ENRTN@0x2a3; read by RTA011@0x0, RTA012@0xe, RTA014@0x0, RTA015@0x0 and 42 more scripts. |
| `0x39e5e` | battle_animation_lengths | med | investigation | BTANINIT's answer: how many frames each of the three animations has. Set by BTANINIT@0x0; read by BTL@0x1140. |
| `0x3bb18` | battle_effect_frame | low | investigation | The frame of an effect with frames that lie in rows (battle_effect_rows). Set by BTL@0x271a; read by BTL@0x271f. |
| `0x3bb20` | battle_frame | med | investigation | The frame the battle's animation is at, -1 before it. Set by BTL@0x108; read by BTL@0x1169. |
| `0x3bb21` | battle_layer | med | investigation | The layer of the animation being drawn. Read by BTL@0x1754. |
| `0x3bb24` | map_animation_x | high | investigation | Where on the screen it plays: x. Set by CHANGEIT@0x290d, FIELD@0x3fe3, RTA005@0x94, RTA052@0x22d and 3 more scripts; read by CHANGEIT@0x4da8, MAPANIME@0x9, RTA005@0xfe, WARPD@0x0 and 3 more scripts. |
| `0x3bb25` | map_animation_y | high | investigation | Where on the screen it plays: y. Set by CHANGEIT@0x2929, FIELD@0x3fe8, RTA005@0xb7, RTA052@0x232 and 3 more scripts; read by CHANGEIT@0x4dbd, MAPANIME@0xf, RTA005@0x113, WARPD@0x5 and 3 more scripts. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x18` | save_line_values | med | investigation | The number that goes with each of save_lines. Kept in the shared profile. Set by SAVE@0xc1e; read by SAVE@0xc3c. |
| `0x715` | portrait_center_blink_order | med | investigation | The eye picture of each frame of a blink (0, 3, 2, 1, 0). Set by SETAMC@0x31; read by FANIME@0x64. |
| `0x729` | portrait_right_blink_order | med | investigation | The eye picture of each frame of a blink (0, 3, 2, 1, 0). Set by SETAMR@0x31; read by FANIME@0x2c4. |
| `0x73d` | portrait_left_blink_order | med | investigation | The eye picture of each frame of a blink (0, 3, 2, 1, 0). Set by SETAML@0x31; read by FANIME@0x194. |
| `0x772` | map_terrain | high | investigation | The kind of terrain of every cell, by row and column: 1 to 81, and 100 or 110 more for one of kinds 1 to 10 that the player's side or the enemies hold. The map's script writes it; APFIELD changes it. Set by TITLE@0xf0c, APFIELD@0x64, FIELD@0x2ee6, MVSEEK@0x7c8 and 84 more scripts; read by ATSEEK@0x239, BTL@0x1980, CHANGEIT@0x188c, CHECKOCC@0x7a and 49 more scripts. |
| `0xc3b` | map_terrain_changes | high | investigation | The terrain a cell is to get when APFIELD runs next: a kind, or -1 for the map's first one. APFIELD clears it. Set by APFIELD@0x2dd, FIELD@0x245, FROOMMES@0x939, RTA052@0x3b9 and 97 more scripts; read by APFIELD@0x2e. |
| `0x1104` | map_terrain_at_start | high | investigation | The map's terrain as its script wrote it. Set by FIELD@0x451; read by APFIELD@0x77. |
| `0x15cd` | map_cell_events | high | investigation | The event of the cell, 0 for none: its number in map_event_flags. Set by MP00@0x10e7, MP01@0x2be3, MP02@0x2245, MP03@0x2a26 and 67 more scripts; read by CHANGEIT@0x1860, FIELD@0x5222, MVSEEK@0x385, MVSEEK2@0x383 and 4 more scripts. |
| `0x1a96` | map_units | high | investigation | The unit on the cell (an index of the unit_ arrays), 0 for none. Set by FIELD@0x333, ADDCH@0x158, ADDEN@0x167, ADDEN100@0x522 and 80 more scripts; read by ADDCH@0x0, ADDEN@0x0, APFIELD@0x18f, ATSEEK@0x326 and 54 more scripts. |
| `0x1f5f` | map_units_at_start | high | investigation | The unit the map's script put on the cell. Kept so that an event or a gate can bring it out later. Set by FIELD@0x338; read by NEXTROUND@0x160, APFIELD@0x1fb, RTA051@0x9a. |
| `0x2428` | map_unit_changes | high | investigation | What APFIELD is to do with the cell's unit: -1 brings out the one of map_units_at_start, -2 takes the one standing there away. APFIELD clears it. Set by APFIELD@0x2f5, MP25@0x61f8, MPEV25@0x12e, MPEV34@0x3e8 and 68 more scripts; read by APFIELD@0x13d. |
| `0x28f1` | map_objects | med | investigation | What is drawn on the cell: 1 to 10 a large picture of map_object_pictures, 11 and more a chip of map_chip_picture. Bit 0x10000 leaves a large picture out, bit 0x20000 hides whatever is on the cell. Set by APFIELD@0xd6, MP00@0x11ac, MP01@0x2c9e, MP02@0x2319 and 67 more scripts; read by RTC052@0x5, APFIELD@0x263, CHANGEIT@0x48d9, DRAWMAP@0xdb and 1 more script. |
| `0x2dba` | map_object_changes | high | investigation | What map_objects is to get when APFIELD runs next, -1 for nothing. APFIELD clears it. Set by APFIELD@0x2e9, FIELD@0x251, FROOMMES@0x8d5, RTA051@0x15 and 61 more scripts; read by APFIELD@0x92. |
| `0x3283` | map_reach | high | investigation | How much of the move is left when the unit reaches the cell, as the MVSEEK scripts find it: 0 out of reach. Set by MVSEEK@0x97, MVSEEK2@0xa3, MVSEEK3@0xab, MVSEEK4@0x18 and 8 more scripts; read by ADDCH@0x94, ADDEN@0x94, DRAWMAP@0x550, FIELD@0x16cf and 23 more scripts. |
| `0x374c` | map_reach_work | med | investigation | The search's own copy of map_reach. Set by MVSEEK@0x92, MVSEEK2@0xa8, MVSEEK3@0xb0, MVSEEK4@0x1d and 8 more scripts; read by FIELD@0x16bd, MVROUTE@0x5f, MVSEEK@0x141, MVSEEK2@0x13f and 10 more scripts. |
| `0x3c19` | terrain_move_costs | high | investigation | What a cell of the terrain takes from the move: on foot, in water, flying; 9999 cannot be entered. Set by LNINIT@0x5, ATSEEK@0x249, INIT2@0x5a, MVSEEK@0x22 and 7 more scripts; read by ATSEEK@0x25b, FIELD@0x7b84, INIT2@0x4f, MVSEEK@0x34 and 8 more scripts. |
| `0x3e71` | terrain_water_flags | med | investigation | 1 for water: the battle shows its splash. Set by LNINIT@0x28a; read by BTL@0x19dd. |
| `0x3f39` | terrain_bonuses | high | investigation | What the terrain adds for the unit on it: row 0 回避, 1 物防, 2 魔防; 9999 where nobody stands. Set by LNINIT@0x14, INIT2@0xab; read by DRAWCHS@0xc9c, DRAWMAP@0xbb9, FIELD@0xb7fa, INIT2@0xa0 and 23 more scripts. |
| `0x4191` | terrain_battle_pictures | high | investigation | The battle background of each kind of terrain on this field, by terrain kind. The map's script writes it; FIELD copies kinds 1 to 10 to 101 to 110 and 111 to 120. Set by TITLE@0xf16, FIELD@0x496, MP02@0x1e, MP03@0x1e and 68 more scripts; read by BTL@0x19bc, FIELD@0x49d. |
| `0x4259` | map_event_done | high | investigation | 1 once the event ran, by its number: an event with flag 0x1 then runs no more. The events' scripts also keep their own state in the cells past theirs. FIELD clears it for each field. Set by FIELD@0x22f, RTC050@0x132, RTA051@0xf4, RTA054@0x18f and 15 more scripts; read by FIELD@0x409d, NEXTROUND@0x152, RTC057@0x5, CHANGEIT@0x280f and 17 more scripts. |
| `0x4321` | map_event_flags | med | investigation | When FIELD calls the event script with the event's number: 0x1 once only; 0x2 a unit of the player's ends its move on the cell; 0x8 it walks onto it, or ends there; 0x10 the cell is searched; 0x20 the round of map_event_rounds begins; 0x40 the last enemy falls; 0x80 the cell is a door that a key opens; 0x100 the unit stands on it as it begins to act; 0x200 a unit of the enemies ends its move on it. 0x10000 is set by the maps and read by nothing. Set by FIELD@0x6104, MP00@0x13be, MP01@0x2eb0, MP02@0x253f and 78 more scripts; read by CHANGEIT@0x1870, FIELD@0x4557, MVSEEK@0x39c, MVSEEK2@0x39a and 3 more scripts. |
| `0x4385` | map_event_rounds | high | investigation | The round an event with flag 0x20 runs in, -1 for every one. Set by FIELD@0x234, MP02@0x2544, MP11@0x202d, MP45@0x622a and 7 more scripts; read by FIELD@0x456c. |
| `0x43ec` | unit_fall_events | high | investigation | The event FIELD runs when the unit falls, or minus the story flag to set. Set by FIELD@0x239, ADDEN@0x1e9, ADDEN100@0x57a, NEXTROUND@0x664 and 38 more scripts; read by ADDEN@0x1f0, FIELD@0x6238. |
| `0x4458` | character_sortie_flags | med | investigation | Bits by character: 0x1 goes out, 0x10000 is there on this field whatever the player says (EIINIT). Set by EIINIT@0x23, ADDCH@0xfb, FIELD@0x7ea, SETCHP@0x83 and 4 more scripts; read by STANDBY@0x491, STANDBY1@0x565, STANDBY3@0xce6, ADDCH@0x102 and 5 more scripts. |
| `0x44bc` | known_character_flags | high | investigation | 1 once the story has introduced the person: INFO3's list has only those. Set by INFO3@0x23, SC000@0x2898, SC050@0xed1, SC100@0x2776 and 26 more scripts. |
| `0x4520` | known_place_flags | med | investigation | The same for INFO4's list. Set by INFO4@0x1e, SN881@0x54e, SC340@0x97b, SC000@0x28de and 8 more scripts. |
| `0x4584` | character_weapon_kinds | med | investigation | The kinds of weapon it can use: a bit for each item kind, 1 << (kind - 1). Set by CHINIT@0x2d, BACKCHPSUB@0x255, DRAWCHS@0x46c, SC160@0xe3dd; read by DRAWCHS@0x1b3, SETCHPSUB@0x1ee, SHOP@0x2228, SHOPA@0x1260 and 1 more script. |
| `0x45e8` | character_armor_kinds | med | investigation | The kinds of armor it can use, by the same bits. Set by CHINIT@0x32, BACKCHPSUB@0x268, DRAWCHS@0x47f, SC160@0xe3e2; read by DRAWCHS@0x1bf, SETCHPSUB@0x201, SHOP@0x2236, SHOPA@0x126e and 1 more script. |
| `0x464c` | unit_levels | high | investigation | The unit's level. Set by LVUP@0x513, SETCHPSUB@0x4c, SETENPSUB@0x40; read by BACKCHPSUB@0xae, BTL@0x1cc1, CALCEXP@0x5a, DRAWBTLS@0x85d and 7 more scripts. |
| `0x46b0` | item_known_flags | high | investigation | 1 once the party has had the item in this game. Set by ADDITEM@0x12, CHANGEIT@0x222b, CONFIG@0x2622, FIELD@0x75d7 and 28 more scripts; read by CHANGEIT@0x145e, SHOP@0x597, SHOPA@0xb64, STANDBY2@0x12e0. |
| `0x4a98` | known_character_read_flags | high | investigation | 1 once the player looked at the entry. Set by INFO3@0x4ad; read by INFO3@0x8ac. |
| `0x4afc` | known_place_read_flags | med | investigation | 1 once the player looked at that entry. Set by INFO4@0x4a8; read by INFO4@0x831. |
| `0x4b60` | rare_find_stock | high | investigation | The rare finds each shop has now: 1000 x the weeks they stay + the item. NEXTWEEK counts them down and draws new ones. Set by CONFIG@0x2517, NEXTWEEK@0x43d, SHOP@0x1392; read by NEXTWEEK@0x102, SHOP@0x1359. |
| `0x4b80` | character_capture_counts | high | investigation | How often a character that is caught when it falls was: SHOPF asks 250 x its level x (this + 1) to free it. Set by FIELD@0x6a0a; read by FIELD@0x6a11, SHOPF@0x76. |
| `0x4bee` | unit_elements | high | investigation | The unit's element (element_names). Set by SETCHPSUB@0x258, SETENPSUB@0x156; read by BACKCHPSUB@0x1ea, BTL@0x1a93, BTL2@0xbc7, BTL3@0x1c5 and 4 more scripts. |
| `0x4c52` | unit_portraits | high | investigation | The unit's portrait. Set by SETCHPSUB@0x26b, SETENPSUB@0x169; read by BACKCHPSUB@0x18b, BTL@0x1a3d, BTL2@0xb47, BTL3@0x185 and 1 more script. |
| `0x4cb6` | unit_ai_conditions | high | investigation | The enemies' routine, a hundred rows a unit, read from the first by ENRTN: the condition of the row, a script RTC001 to RTC057; 0 ends the list. Set by FIELD@0x267, ADDEN@0x21a, ADDEN100@0x599, NEXTROUND@0x6c1 and 70 more scripts; read by ADDEN@0x20f, ENRTN@0x25c. |
| `0x73c6` | unit_ai_chances | high | investigation | The chance that the row is taken, in percent. Set by FIELD@0x273, ADDEN@0x235, ADDEN100@0x5b0, NEXTROUND@0x6d8 and 70 more scripts; read by ADDEN@0x22a, ENRTN@0x2b9. |
| `0x9ad6` | unit_ai_actions | high | investigation | What the row does, a script RTA001 to RTA055. Set by FIELD@0x27f, ADDEN@0x250, ADDEN100@0x5c7, NEXTROUND@0x6ef and 70 more scripts; read by ADDEN@0x245, ENRTN@0x2dc. |
| `0xc1e6` | unit_ai_values_a | high | investigation | The first number the row's scripts read. Set by FIELD@0x28b, ADDEN@0x26b, ADDEN100@0x5de, NEXTROUND@0x706 and 70 more scripts; read by ADDEN@0x260, RTA012@0xe, RTA047@0x0, RTA048@0x0 and 35 more scripts. |
| `0xe8f6` | unit_ai_values_b | high | investigation | The second. Set by FIELD@0x297, ADDEN@0x286, ADDEN100@0x5f5, NEXTROUND@0x71d and 70 more scripts; read by ADDEN@0x27b, RTA011@0x0, RTA012@0x28, RTA014@0x0 and 18 more scripts. |
| `0x11006` | unit_ai_values_c | high | investigation | The third. Set by FIELD@0x2a3, ADDEN@0x2a1, ADDEN100@0x60c, NEXTROUND@0x734 and 70 more scripts; read by ADDEN@0x296, RTA014@0x10, RTA015@0x10, RTA051@0xdd and 12 more scripts. |
| `0x13716` | unit_first_rounds | high | investigation | The first round in which a gate brings the unit out, 0 for no limit. Set by FIELD@0x2a8, MP00@0x1c2, MP01@0x1b3, MP02@0x1e5 and 67 more scripts; read by NEXTROUND@0x9f. |
| `0x1377a` | unit_last_rounds | high | investigation | The last round in which it does, 0 for no limit. Set by FIELD@0x2ad, MP00@0x1c7, MP01@0x1b8, MP02@0x1ea and 67 more scripts; read by NEXTROUND@0xce. |
| `0x137de` | unit_extra_levels | high | investigation | Added to the party's average level for the enemy's (SETENPSUB). Set by FIELD@0x2b2, ADDEN@0x139, ADDEN100@0x4f4, NEXTROUND@0x5dc and 70 more scripts; read by ADDEN@0x140, SETENPSUB@0x422. |
| `0x13842` | unit_needed_flags | high | investigation | The story flag that must be set for the unit to come, 0 for none. Set by FIELD@0x2b7, MP00@0x1d1, MP01@0x1c2, MP02@0x1f4 and 67 more scripts; read by APFIELD@0x224, FIELD@0x647. |
| `0x138a6` | map_target_range | high | investigation | Not 0 for a cell the action reaches (ATSEEK) or the search covers (SCSEEK). Set by ATSEEK@0x15, FIELD@0x5bd4, SCSEEK@0x25, RTA049@0x18; read by ATSEEK@0x2ef, ATSEEK2@0x119, DRAWMAP@0x4ac, FIELD@0x17cf and 7 more scripts. |
| `0x13d6f` | map_target_reach | med | investigation | Not 0 for a cell that could be attacked after a move (the MVSEEK scripts). Set by MVSEEK@0x402, MVSEEK2@0x400, MVSEEK3@0x273, MVSEEK5@0x400 and 3 more scripts; read by DRAWMAP@0x5a5, FIELD@0xa12c, MVSEEK@0x4c3, MVSEEK2@0x4e2 and 4 more scripts. |
| `0x14238` | map_ground_items | high | investigation | The items lying on the cell, ten to a cell: by row, then 10 x column + place. SETGRIT puts one down, the search picks them up. Set by CHANGEIT@0x212b, RTA054@0x157, SETGRIT@0x9d, MP00@0x119d and 73 more scripts; read by CHANGEIT@0x1ea7, DRAWMAP@0x343, FIELD@0x9e44, RTA054@0x47 and 1 more script. |
| `0x17215` | unit_weapon_kinds | med | investigation | The kinds of weapon the unit can use, as character_weapon_kinds. Set by SETCHPSUB@0x1e7; read by BACKCHPSUB@0x25c, CHANGEIT@0x1ef4, DRAWCHS@0x473. |
| `0x17279` | unit_armor_kinds | med | investigation | The kinds of armor the unit can use, as character_armor_kinds. Set by SETCHPSUB@0x1fa; read by BACKCHPSUB@0x26f, CHANGEIT@0x1f7b, DRAWCHS@0x486. |
| `0x172dd` | character_hp_growth | high | investigation | What a level adds to HP, in hundredths. Set by CHINIT@0xcc, CHANGECLASS@0x576; read by LVUP@0x1a. |
| `0x17341` | character_mp_growth | high | investigation | What a level adds to MP, in hundredths. Set by CHINIT@0xd1, CHANGECLASS@0x582; read by LVUP@0x36. |
| `0x173a5` | character_sp_growth | high | investigation | What a level adds to SP, in hundredths. Set by CHINIT@0xd6, CHANGECLASS@0x58e; read by LVUP@0x52. |
| `0x17409` | character_attack_growth | high | investigation | What a level adds to 物理攻撃, in hundredths. Set by CHINIT@0xdb, CHANGECLASS@0x59a; read by LVUP@0x6e. |
| `0x1746d` | character_defense_growth | high | investigation | What a level adds to 物理防御, in hundredths. Set by CHINIT@0xe0, CHANGECLASS@0x5a6; read by LVUP@0x8a. |
| `0x174d1` | character_magic_attack_growth | high | investigation | What a level adds to 魔法攻撃, in hundredths. Set by CHINIT@0xe5, CHANGECLASS@0x5b2; read by LVUP@0xa6. |
| `0x17535` | character_magic_defense_growth | high | investigation | What a level adds to 魔法防御, in hundredths. Set by CHINIT@0xea, CHANGECLASS@0x5be; read by LVUP@0xc2. |
| `0x17599` | character_agility_growth | high | investigation | What a level adds to 敏捷性, in hundredths. Set by CHINIT@0xef, CHANGECLASS@0x5ca; read by LVUP@0xde. |
| `0x175fd` | character_luck_growth | high | investigation | What a level adds to 運, in hundredths. Set by CHINIT@0xf4, CHANGECLASS@0x5d6; read by LVUP@0xfa. |
| `0x17661` | character_hp_growth_rest | med | investigation | The hundredths of HP a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0xc; read by LVUP@0x13. |
| `0x176c5` | character_mp_growth_rest | med | investigation | The hundredths of MP a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0x28; read by LVUP@0x2f. |
| `0x17729` | character_sp_growth_rest | med | investigation | The hundredths of SP a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0x44; read by LVUP@0x4b. |
| `0x1778d` | character_attack_growth_rest | med | investigation | The hundredths of 物理攻撃 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0x60; read by LVUP@0x67. |
| `0x177f1` | character_defense_growth_rest | med | investigation | The hundredths of 物理防御 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0x7c; read by LVUP@0x83. |
| `0x17855` | character_magic_attack_growth_rest | med | investigation | The hundredths of 魔法攻撃 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0x98; read by LVUP@0x9f. |
| `0x178b9` | character_magic_defense_growth_rest | med | investigation | The hundredths of 魔法防御 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0xb4; read by LVUP@0xbb. |
| `0x1791d` | character_agility_growth_rest | med | investigation | The hundredths of 敏捷性 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0xd0; read by LVUP@0xd7. |
| `0x17981` | character_luck_growth_rest | med | investigation | The hundredths of 運 a level left over: LVUP adds the growth, gives the whole ones and may give one more for the rest by chance. Set by LVUP@0xec; read by LVUP@0xf3. |
| `0x179e5` | map_treasure_flags | med | investigation | Bit 0 draws a treasure box while the cell has items, or an open one once it has none; bit 1 asks for a lock to be opened (map_treasure_values). Set by MP00@0x1260, MP01@0x2d52, MP02@0x23e1, MP03@0x2bc7 and 66 more scripts; read by CHANGEIT@0x1959, DRAWMAP@0x398, FIELD@0x77b0. |
| `0x17eae` | map_treasure_values | med | investigation | Which box is drawn, or the key a locked door asks for: an item id, and a lower one does not open it. Set by MP00@0x130f, MP01@0x2e01, MP02@0x2490, MP03@0x2c76 and 66 more scripts; read by CHANGEIT@0x1972, DRAWMAP@0x3cd, FIELD@0x77c9. |
| `0x18377` | character_abilities | med | investigation | Its abilities (ability_names); the first is the support it gives others. Set by CHINIT@0x55, BACKCHPSUB@0x363, CHANGECLASS@0x651, DRAWCHS@0x516; read by DRAWCHS@0x235, SETCHPSUB@0x336. |
| `0x1856b` | character_ability_levels | high | investigation | The level of each, 0 to 4; -1 for one it does not have yet. Set by CHINIT@0x5a, ADDSP@0x19, BACKCHPSUB@0x37e, CHANGECLASS@0x668 and 1 more script; read by ADDSP@0x7, CHANGECLASS@0xa79, DRAWCHS@0x24c, SETCHPSUB@0x351. |
| `0x1875f` | unit_abilities | high | investigation | The unit's abilities (ability_names). Set by SETCHPSUB@0x341, SETENPSUB@0x26d; read by ADDSP@0x114, BACKCHPSUB@0x358, CALCEXP@0x2ec, CALCSP@0xb4 and 4 more scripts. |
| `0x18953` | unit_ability_levels | high | investigation | The level of each, 0 to 4; -1 for one it does not have yet. Set by ADDSP@0xc4, SETCHPSUB@0x35c, SETENPSUB@0x288; read by ADDSP@0xb2, BACKCHPSUB@0x373, CALCEXP@0x305, CALCSP@0xc4 and 4 more scripts. |
| `0x18b47` | unit_conditions | high | investigation | What lasts on the unit, by condition: a level, an interval or how long it goes on, 0 for none; a gain is kept as 1000 x its size + how long. Set by FIELD@0x22a, ADDSP@0x173, CALCASSIST@0x44c, CALCBTL@0x3cc and 4 more scripts; read by CALCASSIST@0x246, CALCBTL@0x14e, DRAWCHS@0x8d5, DRAWMAP@0x8af and 6 more scripts. |
| `0x1c5df` | item_found_flags | high | investigation | 1 once it was had in any game: kept in the shared profile, for the title's list (ITMODE). Set by ADDITEM@0x1e, CHANGEIT@0x2237, CONFIG@0x262e, FIELD@0x75e3 and 29 more scripts; read by ADDITEM@0x2a, CHANGEIT@0x2243, CONFIG@0x263a, FIELD@0x75ef and 29 more scripts. |
| `0x1c9c7` | unit_step_kinds | med | investigation | How the unit walks on the map: 0 four pictures there and back, 1 three in turn. Set by SETCHPSUB@0x11d, SETENPSUB@0x143; read by FIELD@0x92dc. |
| `0x1ca2d` | unit_guard | high | investigation | Not 0 while the unit guards (防御): the wait it goes on with once the player calls it back. unit_wait is 999 meanwhile. Set by FIELD@0x25b; read by DRAWCHS@0x8b9, DRAWMAP@0xa85, FIELD@0x2e09, ORDERWINMV@0x607 and 1 more script. |
| `0x1ca91` | unit_steal_chances | med | investigation | What is taken from the chance to steal from the unit. Set by SETENPSUB@0x1c4; read by FIELD@0x74ef. |
| `0x1caf5` | unit_steal_items | high | investigation | The item that can be stolen from the unit, 0 for none or once it was. Set by FIELD@0x7609, SETENPSUB@0x1ad; read by ATSEEK2@0x6b7, FIELD@0x6743. |
| `0x1cb59` | unit_turns | high | investigation | Turns the unit has had; the accessories that restore something every so many turns count by it. Set by CHANGEIT@0x20a6, FIELD@0x3f70; read by FIELD@0x33ee. |
| `0x1e981` | place_states | med | investigation | Bits by place: 0x1 it is on the map and its income counts, 0x2 it can be travelled to, 0x4 it gives no income now, 0x8 it is marked as important. Set by CONFIG@0x2526, TITLE@0x507, SC000@0x2527, SC050@0x1a5ea and 30 more scripts; read by ADDMONEY@0x13, ALLMAP@0x703, ALLMAPMV@0x104, INFO1@0x1ec and 1 more script. |
| `0x1e9fb` | character_flags | med | investigation | Bits by character: 0x1 with the party, 0x2 has joined, 0x4 a changed look, 0x8 and 0x10 how it leaves when it falls, 0x20. Set by CONFIG@0x23cf, MAPTALKMES@0x86c, INIT@0x26, FIELD@0x6bf7 and 43 more scripts; read by MAPTALKMES@0xcf1, RITE@0x28, CONFIG@0x247c, STANDBY3@0xcd8 and 77 more scripts. |
| `0x1ea87` | character_levels | high | investigation | The level, 1 to 99. Set by CHINIT@0x8b, TITLE@0x6d1, BACKCHPSUB@0xa7, CHANGECLASS@0x44b and 2 more scripts; read by SETENPSUB@0x3cd, MAPTALKMES@0x1303, CHANGECLASS@0x24d, DRAWCHS@0x93 and 14 more scripts. |
| `0x1eaeb` | character_rite | med | investigation | What the rite has given the character, 0 to 100; more of it opens more and brings better growth (LVUP). Set by CLINIT@0x0, CHINIT@0x217, MAPTALKMES@0xdf36, CONFIG@0x2423 and 39 more scripts; read by MAPTALKMES@0xdf36, CONFIG@0x221f, DRAWCHS@0x179f, LVUP@0x542 and 39 more scripts. |
| `0x1eb4f` | character_hp | high | investigation | HP now. Set by CHINIT@0x90, BACKCHPSUB@0x2e, CHANGECLASS@0x4a1, DRAWCHS@0x2be and 2 more scripts; read by DRAWCHS@0xab, FIELD@0x41c5. |
| `0x1ebb3` | character_max_hp | high | investigation | Most HP. Set by CHINIT@0x95, BACKCHPSUB@0xcd, CHANGECLASS@0x47d, DRAWCHS@0x2d1; read by CHANGECLASS@0x4a8, DRAWCHS@0xb7, DRAWLVUP@0x1f0, FIELD@0x41cc and 3 more scripts. |
| `0x1ec17` | character_mp | high | investigation | MP now. Set by CHINIT@0x9a, BACKCHPSUB@0x41, CHANGECLASS@0x4b4, DRAWCHS@0x2e4 and 2 more scripts; read by DRAWCHS@0xc3, FIELD@0x41f6. |
| `0x1ec7b` | character_max_mp | high | investigation | Most MP. Set by CHINIT@0x9f, BACKCHPSUB@0xe0, CHANGECLASS@0x489, DRAWCHS@0x2f7; read by CHANGECLASS@0x4bb, DRAWCHS@0xcf, DRAWLVUP@0x205, FIELD@0x41fd and 3 more scripts. |
| `0x1ecdf` | character_sp | high | investigation | SP now. Set by CHINIT@0xa4, BACKCHPSUB@0x54, CHANGECLASS@0x4c7, DRAWCHS@0x30a and 2 more scripts; read by DRAWCHS@0xdb, FIELD@0x4227. |
| `0x1ed43` | character_max_sp | high | investigation | Most SP. Set by CHINIT@0xa9, BACKCHPSUB@0xf3, CHANGECLASS@0x495, DRAWCHS@0x31d; read by CHANGECLASS@0x4ce, DRAWCHS@0xe7, DRAWLVUP@0x21a, FIELD@0x422e and 3 more scripts. |
| `0x1eda7` | character_attack | high | investigation | 物理攻撃, in hundredths. Set by CHINIT@0xae, BACKCHPSUB@0x106, CHANGECLASS@0x4da, DRAWCHS@0x330; read by CHANGECLASS@0x8a3, DRAWCHS@0xf3, DRAWLVUP@0x22f, SETCHPSUB@0x137 and 1 more script. |
| `0x1ee0b` | character_defense | high | investigation | 物理防御, in hundredths. Set by CHINIT@0xb3, BACKCHPSUB@0x11b, CHANGECLASS@0x4e8, DRAWCHS@0x345; read by CHANGECLASS@0x8bf, DRAWCHS@0xff, DRAWLVUP@0x24b, SETCHPSUB@0x14c and 1 more script. |
| `0x1ee6f` | character_magic_attack | high | investigation | 魔法攻撃, in hundredths. Set by CHINIT@0xb8, BACKCHPSUB@0x130, CHANGECLASS@0x4f6, DRAWCHS@0x35a; read by CHANGECLASS@0x8db, DRAWCHS@0x10b, DRAWLVUP@0x283, SETCHPSUB@0x161 and 1 more script. |
| `0x1eed3` | character_magic_defense | high | investigation | 魔法防御, in hundredths. Set by CHINIT@0xbd, BACKCHPSUB@0x145, CHANGECLASS@0x504, DRAWCHS@0x36f; read by CHANGECLASS@0x8f7, DRAWCHS@0x117, DRAWLVUP@0x29f, SETCHPSUB@0x176 and 1 more script. |
| `0x1ef37` | character_agility | high | investigation | 敏捷性, in hundredths. Set by CHINIT@0xc2, BACKCHPSUB@0x15a, CHANGECLASS@0x512, DRAWCHS@0x384; read by CHANGECLASS@0x913, DRAWCHS@0x123, DRAWLVUP@0x267, SETCHPSUB@0x18b and 1 more script. |
| `0x1ef9b` | character_luck | high | investigation | 運, in hundredths. Set by CHINIT@0xc7, BACKCHPSUB@0x16f, CHANGECLASS@0x520, DRAWCHS@0x399; read by CHANGECLASS@0x92f, DRAWCHS@0x12f, DRAWLVUP@0x2bb, SETCHPSUB@0x1a0 and 1 more script. |
| `0x1f063` | character_ex | high | investigation | Experience; 100 is a level. Set by CONFIG@0x23e8, BACKCHPSUB@0xba, CHANGECLASS@0x457, DRAWCHS@0x28e; read by DRAWCHS@0x9f, SETCHPSUB@0x66. |
| `0x1f0c7` | character_accessories | high | investigation | The accessory worn, an item id. Set by CONFIG@0x23de, CHINIT@0x326f, BACKCHPSUB@0x242, CHANGECLASS@0x353 and 4 more scripts; read by CONFIG@0x2614, CHANGECLASS@0x2ff, DRAWCHS@0x1a7, SETCHPSUB@0x1db and 26 more scripts. |
| `0x1f12b` | character_armors | high | investigation | The armor worn. Set by CHINIT@0xfe, CONFIG@0x23d9, BACKCHPSUB@0x22f, CHANGECLASS@0x3b3 and 4 more scripts; read by CONFIG@0x2644, CHANGECLASS@0x35f, DRAWCHS@0x19b, SETCHPSUB@0x1c8 and 26 more scripts. |
| `0x1f18f` | character_weapons | high | investigation | The weapon held. Set by CHINIT@0xf9, CONFIG@0x23d4, BACKCHPSUB@0x21c, CHANGECLASS@0x2f3 and 4 more scripts; read by CONFIG@0x2674, CHANGECLASS@0x29f, DRAWCHS@0x18f, SETCHPSUB@0x1b5 and 26 more scripts. |
| `0x1f1f3` | character_bags | high | investigation | The items carried. Set by CHINIT@0x103, CONFIG@0x23e3, BACKCHPSUB@0x2ac, CHANGECLASS@0x421 and 8 more scripts; read by CHANGECLASS@0x3d9, CHECKITEMEVENT@0x7c, CONFIG@0x2373, DRAWCHS@0x1ea and 30 more scripts. |
| `0x1f5db` | character_bag_sizes | high | investigation | How many items the character can carry. Set by CHINIT@0x28, BACKCHPSUB@0x27b, CHANGECLASS@0x56a, DRAWCHS@0x492; read by CONFIG@0x26a9, CHANGECLASS@0x3c4, CHECKITEMEVENT@0x67, DRAWCHS@0x1cb and 30 more scripts. |
| `0x1f63f` | character_elements | high | investigation | The element (element_names). Set by CHINIT@0x19, BACKCHPSUB@0x1e3, CHANGECLASS@0x52e, DRAWCHS@0x3fa; read by CHANGECLASS@0xd5, DRAWCHS@0x16b, SETCHPSUB@0x25f, STANDBY2@0x144c. |
| `0x1f6a3` | character_movers | high | investigation | How the character moves: 0 on foot, 1 in water, 2 flying. Set by CHINIT@0x1e, BACKCHPSUB@0x209, CHANGECLASS@0x53a, DRAWCHS@0x420; read by ADDCH@0x34, DRAWCHS@0x183, SETCHPSUB@0x111. |
| `0x1f707` | character_step_kinds | med | investigation | How it walks on the map, as unit_step_kinds. Set by CONFIG@0x23ed, CHINIT@0x249, CHANGECLASS@0x546; read by SETCHPSUB@0x124. |
| `0x1f76b` | character_moves | high | investigation | How far it moves (移動力). Set by CHINIT@0x23, BACKCHPSUB@0x1f6, CHANGECLASS@0x552, DRAWCHS@0x40d and 1 more script; read by CHANGECLASS@0x828, DRAWCHS@0x177, DRAWLVUP@0x2d7, SETCHPSUB@0xfe. |
| `0x1f7cf` | character_battle_pictures | high | investigation | Its picture set in a battle. Set by CHINIT@0x37, BACKCHPSUB@0x2c6, CHANGECLASS@0x55e; read by SETCHPSUB@0x2ab. |
| `0x1f833` | character_attacks | high | investigation | Its actions, item ids. Set by CHINIT@0x3c, CONFIG@0x23f2, BACKCHPSUB@0x2f7, CHANGECLASS@0x5f5 and 1 more script; read by DRAWCHS@0x21e, SETCHPSUB@0x2ca. |
| `0x1fa27` | character_attack_animations | med | investigation | The battle animation of each, for a hit. Set by CHINIT@0x41, CONFIG@0x23f7, NEXTWEEK@0xcf, BACKCHPSUB@0x312 and 1 more script; read by SETCHPSUB@0x2e5. |
| `0x1fc1b` | character_attack_miss_animations | low | investigation | The one for a miss. Set by CHINIT@0x46, CONFIG@0x23fc, BACKCHPSUB@0x32d, CHANGECLASS@0x623; read by SETCHPSUB@0x300. |
| `0x1fe0f` | character_attack_critical_animations | low | investigation | The one for a critical hit. Set by CHINIT@0x4b, CONFIG@0x2401, BACKCHPSUB@0x348, CHANGECLASS@0x63a; read by SETCHPSUB@0x31b. |
| `0x2009e` | store_counts | high | investigation | How many of the item the store holds, up to 99. Set by STANDBY2@0x27d9, ADDITEM@0x49, CHANGECLASS@0x2d7, CHANGEIT@0x2407 and 8 more scripts; read by STANDBY2@0x27d9, ADDITEM@0x34, CHANGECLASS@0x2b4, CHANGEIT@0x1473 and 8 more scripts. |
| `0x20487` | turn_order | high | investigation | The units in the order they act, sorted by unit_wait: the first one is acting. Set by ADDCH@0x1da, ADDEN@0x378, FIELD@0x20a, NEXTROUND@0x7d8 and 1 more script; read by DRAWMAP@0x62d, ENRTN@0x244, FIELD@0x2cfe, ORDERWINMV@0x20 and 1 more script. |
| `0x204eb` | unit_records | high | investigation | Which record the unit is: a character's id below 79, an enemy's from there. Set by FIELD@0x20f, ADDEN@0x177, ADDEN100@0x532, FITEMMES@0x807 and 77 more scripts; read by ADDEN@0x12d, ADDSP@0x91, BACKCHP@0x28, BTL@0x65 and 34 more scripts. |
| `0x2054f` | unit_map_pictures | high | investigation | The picture of the unit on the map, 0 for a unit that does not exist. Set by FIELD@0x205, SETCHPSUB@0xe4, SETENPSUB@0x10a; read by ADDCH@0x168, ADDEN@0x306, ADDEN100@0x64f, BACKCHPSUB@0x19e and 2 more scripts. |
| `0x205b3` | unit_wait | high | investigation | Frames until the unit acts: the sum of unit_turn_actions, and 10, 20, 40, 80 or 160 more with condition 135 to 139. 999 while it guards, 9999 for one that is gone. Set by ADDCH@0x1da, ADDEN@0x378, FIELD@0x9b62, NEXTROUND@0x7d8 and 6 more scripts; read by DRAWMAP@0x1187, FIELD@0x2d03, ORDERWINMV@0x62f, SETCHPSUB@0x504 and 1 more script. |
| `0x20617` | unit_x | high | investigation | The column the unit stands on, -1 for one that is gone. Set by FIELD@0x214, TITLE@0xee4, ADDCH@0x140, ADDEN@0x14f and 76 more scripts; read by FIELD@0x33d, ATSEEK2@0x1d0, BTL@0x1968, CHANGEIT@0xd4 and 85 more scripts. |
| `0x2067b` | unit_y | high | investigation | The row the unit stands on, -1 for one that is gone. Set by FIELD@0x219, TITLE@0xee9, ADDCH@0x14c, ADDEN@0x15b and 80 more scripts; read by FIELD@0x342, ATSEEK2@0x30a, BTL@0x1974, CHANGEIT@0x4da and 84 more scripts. |
| `0x206df` | unit_moves | high | investigation | How far the unit moves (移動力). Set by CALCASSIST@0x1214, RTA050@0x46, SETCHPSUB@0xf7, SETENPSUB@0x11d; read by BACKCHPSUB@0x1fd, CALCASSIST@0x121b, CHANGEIT@0x28ba, DRAWCHS@0x414 and 12 more scripts. |
| `0x20743` | unit_movers | high | investigation | How the unit moves: 0 on foot, 1 in water, 2 flying. Set by RTA027@0x78, SETCHPSUB@0x10a, SETENPSUB@0x130; read by ADDEN@0x34, BACKCHPSUB@0x210, DRAWCHS@0x427, FIELD@0x509a and 34 more scripts. |
| `0x207a7` | unit_hp | high | investigation | HP of the unit, 0 for one that is gone. Set by FIELD@0x21e, RTA002@0x17e, APFIELD@0x1ad, BTL@0x51e and 11 more scripts; read by ADDCH@0x123, ADDEN@0x10e, ADDEN100@0x4c1, ADDSP@0x7c and 82 more scripts. |
| `0x2080b` | unit_max_hp | high | investigation | Most HP of the unit. Set by CALCASSIST@0xff8, LVUP@0x116, SETCHPSUB@0x72, SETENPSUB@0x53 and 1 more script; read by BACKCHPSUB@0x75, BTL@0x69c, BTL2@0x372, BTL3@0x30f and 28 more scripts. |
| `0x2086f` | unit_mp | high | investigation | MP of the unit. Set by CALCASSIST@0x35f, FIELD@0x3e92, SETCHPSUB@0xab, SETENPSUB@0xb68; read by BACKCHPSUB@0x48, BTL@0x1e7c, BTL2@0x1313, BTL3@0x3ca and 26 more scripts. |
| `0x208d3` | unit_max_mp | high | investigation | Most MP of the unit. Set by CALCASSIST@0x1070, LVUP@0x139, SETCHPSUB@0x98, SETENPSUB@0x66; read by BACKCHPSUB@0x88, CALCASSIST@0x37b, CALCEXP@0x4ec, CHANGEIT@0x285a and 10 more scripts. |
| `0x20937` | unit_sp | high | investigation | SP of the unit. Set by CALCASSIST@0x3bd, FIELD@0x3f01, SETCHPSUB@0xd1, SETENPSUB@0xb7b; read by BACKCHPSUB@0x5b, BTL@0x1e90, BTL2@0x1335, BTL3@0x3ec and 26 more scripts. |
| `0x2099b` | unit_max_sp | high | investigation | Most SP of the unit. Set by CALCASSIST@0x1034, LVUP@0x15c, SETCHPSUB@0xbe, SETENPSUB@0x79; read by BACKCHPSUB@0x9b, CALCASSIST@0x3d9, CALCEXP@0x4f8, CHANGEIT@0x2866 and 13 more scripts. |
| `0x209ff` | unit_attack | high | investigation | 物理攻撃 of the unit. Set by CALCASSIST@0x10ac, LVUP@0x17f, SETCHPSUB@0x130, SETENPSUB@0x8c; read by BACKCHPSUB@0x10d, CALCASSIST@0x10b3, CALCEXP@0x504, CHANGEIT@0x2872 and 5 more scripts. |
| `0x20a63` | unit_defense | high | investigation | 物理防御 of the unit. Set by CALCASSIST@0x10e8, LVUP@0x1a2, SETCHPSUB@0x145, SETENPSUB@0xa1; read by BACKCHPSUB@0x122, CALCASSIST@0x10ef, CALCEXP@0x510, CHANGEIT@0x287e and 5 more scripts. |
| `0x20ac7` | unit_magic_attack | high | investigation | 魔法攻撃 of the unit. Set by CALCASSIST@0x1160, LVUP@0x1c5, SETCHPSUB@0x15a, SETENPSUB@0xb6; read by BACKCHPSUB@0x137, CALCASSIST@0x233, CALCEXP@0x528, CHANGEIT@0x2896 and 5 more scripts. |
| `0x20b2b` | unit_magic_defense | high | investigation | 魔法防御 of the unit. Set by CALCASSIST@0x119c, LVUP@0x1e8, SETCHPSUB@0x16f, SETENPSUB@0xcb; read by BACKCHPSUB@0x14c, CALCASSIST@0x11a3, CALCEXP@0x534, CHANGEIT@0x28a2 and 5 more scripts. |
| `0x20b8f` | unit_agility | high | investigation | 敏捷性 of the unit. Set by CALCASSIST@0x1124, LVUP@0x20b, SETCHPSUB@0x184, SETENPSUB@0xe0; read by BACKCHPSUB@0x161, CALCASSIST@0x112b, CALCBTL@0x103, CALCEXP@0x51c and 8 more scripts. |
| `0x20bf3` | unit_luck | high | investigation | 運 of the unit. Set by CALCASSIST@0x11d8, LVUP@0x22e, SETCHPSUB@0x199, SETENPSUB@0xf5; read by BACKCHPSUB@0x176, CALCASSIST@0x11df, CALCBTL@0x1e3, CALCEXP@0x540 and 7 more scripts. |
| `0x20cbb` | unit_battle_pictures | high | investigation | The unit's picture set in a battle. Set by SETCHPSUB@0x2a4, SETENPSUB@0x18f; read by BACKCHPSUB@0x2cd, BTL@0x3b8. |
| `0x20d1f` | unit_attacks | high | investigation | The actions of the unit, item ids. Set by FIELD@0x4b2a, SETCHPSUB@0x2d5, SETENPSUB@0x201, TITLE@0x112d; read by BACKCHPSUB@0x2ec, BTL@0x311, BTL2@0x9f, CALCEXP@0x93 and 37 more scripts. |
| `0x20f13` | unit_attack_animations | med | investigation | The battle animation of each of unit_attacks, for a hit. Set by BTL@0x3d0, SETCHPSUB@0x2f0, SETENPSUB@0x21c; read by BACKCHPSUB@0x307, BTL@0x5ab. |
| `0x21107` | unit_attack_miss_animations | low | investigation | The one for a miss. Set by SETCHPSUB@0x30b, SETENPSUB@0x237; read by BACKCHPSUB@0x322, BTL@0x62f. |
| `0x212fb` | unit_attack_critical_animations | low | investigation | The one for a critical hit. Set by SETCHPSUB@0x326, SETENPSUB@0x252; read by BACKCHPSUB@0x33d, BTL@0x653. |
| `0x214ef` | unit_ex | high | investigation | The unit's experience; 100 is a level. Set by CALCEXP@0x578, SETCHPSUB@0x5f; read by BACKCHPSUB@0xc1, CALCEXP@0x43a, DRAWCHS@0x2b2. |
| `0x21553` | unit_accessories | high | investigation | The accessory the unit wears, an item id. Set by ADDEN@0x18a, ADDEN100@0x54a, CHANGEIT@0x209a, FIELD@0x33d4 and 72 more scripts; read by ADDEN@0x191, BACKCHPSUB@0x249, CALCASSIST@0x21e, CALCBTL@0x139 and 35 more scripts. |
| `0x215b7` | unit_armors | high | investigation | The armor the unit wears. Set by ADDEN@0x19d, ADDEN100@0x562, CHANGEIT@0x20ed, NEXTROUND@0x62b and 71 more scripts; read by ADDEN@0x1a4, BACKCHPSUB@0x236, CALCASSIST@0x209, CALCBTL@0x124 and 35 more scripts. |
| `0x2161b` | unit_weapons | high | investigation | The weapon the unit holds. Set by ADDEN@0x1b0, ADDEN100@0x56e, BTL2@0x10d, CHANGEIT@0x205a and 73 more scripts; read by ADDEN@0x1b7, ATSEEK2@0x21, BACKCHPSUB@0x223, BTL@0x33d and 43 more scripts. |
| `0x2167f` | unit_bags | high | investigation | The items the unit carries. Set by FIELD@0x2c6, ADDEN@0x2d9, CHANGEIT@0x210a, RTA005@0xe and 51 more scripts; read by ADDEN@0x2ce, BACKCHPSUB@0x2a1, CHANGEIT@0x1e71, DRAWCHS@0x4b8 and 9 more scripts. |
| `0x21a67` | unit_bag_sizes | high | investigation | How many items the unit can carry. An enemy's is the one of its record (enemy_bag_sizes): SETENPSUB writes it over what the map's script set. Set by FIELD@0x2c1, ADDEN@0x1c3, ADDEN100@0x556, CHANGEIT@0x44 and 73 more scripts; read by ADDEN@0x1ca, BACKCHPSUB@0x282, CHANGEIT@0x1bab, DRAWCHS@0x499 and 9 more scripts. |
| `0x21acc` | novel_text_x | high | investigation | Where the text begins in each of the ten layouts of a novel page: x. Set by NINIT@0xa; read by ADVNOVELSYS@0x21f, NSYSTEM3@0x3e5, SN881@0x56c, SN881_0@0x54e and 20 more scripts. |
| `0x21ad6` | novel_text_y | high | investigation | Where the text begins in each layout: y. Set by NINIT@0xf; read by ADVNOVELSYS@0x21f, NSYSTEM3@0x3e5, SN881@0x56c, SN881_0@0x54e and 20 more scripts. |
| `0x21ae0` | novel_picture_x | high | investigation | Where each of the twelve picture places of a novel page is: x. Place n is drawn from surface 0x29 + n. Set by NINIT@0x0; read by NCALLBACK_LOAD@0x172, NCALLBACK_TEXT@0x79, SN881@0x156, SN881_0@0x156 and 19 more scripts. |
| `0x21aed` | novel_picture_y | high | investigation | Where each of the twelve picture places is: y. Set by NINIT@0x5; read by NCALLBACK_LOAD@0x179, NCALLBACK_TEXT@0x80, SN881@0x15d, SN881_0@0x15d and 19 more scripts. |
| `0x21afa` | novel_picture_widths | high | investigation | The width of the picture in each place. Read by NCALLBACK_LOAD@0x164, NCALLBACK_TEXT@0x6b, SN881@0x148, SN881_0@0x148 and 19 more scripts. |
| `0x21b07` | novel_picture_heights | high | investigation | The height of the picture in each place. Read by NCALLBACK_LOAD@0x16b, NCALLBACK_TEXT@0x72, SN881@0x14f, SN881_0@0x14f and 19 more scripts. |
| `0x21c0f` | novel_chapter_scripts | high | investigation | The scene of each chapter in the novel's list; kept in the shared profile. Set by NSTART@0x22, NSYSTEM3@0x128, SC0000@0x62b4, SC0001@0x1d751 and 6 more scripts; read by NSTART@0x12f, NSYSTEM3@0x14c, SC0000@0x62d8, SC0001@0x1d775 and 6 more scripts. |
| `0x21c73` | novel_chapter_order | high | investigation | What the list is sorted by: 0 the prologue, 100 chapter one, and so on; kept in the shared profile. Set by NSTART@0x88, NSYSTEM3@0xec, SC0000@0x6278, SC0001@0x1d715 and 6 more scripts; read by NSTART@0x40, NSYSTEM3@0xf6, SC0000@0x6282, SC0001@0x1d71f and 6 more scripts. |
| `0x21cda` | save_weeks | med | investigation | The week each slot was saved in, and 1000 more for one saved outside the world map; kept in the shared profile. Set by SAVE@0xb9f; read by SAVE@0xbb9. |
| `0x21d52` | scene_list_flags | med | investigation | 1 for a scene of the title's list that was seen: each scene sets its own cell and stores it in the shared profile. Set by CONFIG@0x271d, SHOPF@0xb15, SC000@0x266e, SC190@0x13fb9 and 22 more scripts; read by CONFIG@0x2722, SC000@0x2673, SC190@0x13fbe, SC050@0x5f46 and 21 more scripts. |
| `0x21db9` | map_cell_battle_pictures | med | investigation | A battle background for this cell alone, 0 to take the terrain's. Set by FIELD@0x2d2, MP20@0x3909, MP12@0x5a44, MP07@0x3ae0 and 10 more scripts; read by BTL@0x1997. |
| `0x22282` | character_map_pictures | high | investigation | Its picture on the map. Set by CALLBACK_LOAD@0x13, CCINIT@0x1c, CHINIT@0xf, BACKCHPSUB@0x197 and 1 more script; read by CALLBACK_LOAD@0x5, SETCHPSUB@0xeb, WARPD@0x29, WARPU@0x29. |
| `0x222e6` | character_portraits | high | investigation | Its portrait. Set by CALLBACK_LOAD@0x18, CCINIT@0x21, CHINIT@0x14, BACKCHPSUB@0x184 and 1 more script; read by DRAWCHS@0x13b, SETCHPSUB@0x272. |
| `0x22355` | choice_values | med | investigation | A number a caller keeps for each row of its question. Set by ALLMAP@0x211b, CHANGEIT@0x2538, DEVILMES@0x5eec, EUSHULLY@0x5f4 and 66 more scripts; read by BUNKI@0x6db. |
| `0x22399` | map_effect_area | high | investigation | Not 0 for a cell the action's area covers round the chosen cell (ATSEEK2). Set by ATSEEK2@0x106, FIELD@0x5ca6, MAPANIME@0x14d6; read by ATSEEK2@0x188, FIELD@0x28d0, MAPANIME@0xf4b. |
| `0x22bd2` | place_up_neighbors | high | investigation | The place the up key goes to on the world map, 0 for none. Set by AMINIT@0x5; read by ALLMAP@0x1f88. |
| `0x22c0e` | place_down_neighbors | high | investigation | The place the down key goes to, 0 for none. Set by AMINIT@0xa; read by ALLMAP@0x1fce. |
| `0x22c4a` | place_left_neighbors | high | investigation | The place the left key goes to, 0 for none. Set by AMINIT@0xf; read by ALLMAP@0x2014. |
| `0x22c86` | place_right_neighbors | high | investigation | The place the right key goes to, 0 for none. Set by AMINIT@0x73; read by ALLMAP@0x205a. |
| `0x22cc3` | place_visitors | med | investigation | Who waits at the place this week: the world map has every place's script fill its row, and shows them. Set by ALLMAP@0x1ea9, SC000@0x7710d, SC050@0xe8a, SC100@0xa81 and 51 more scripts; read by ALLMAP@0x131e. |
| `0x2387b` | place_incomes | high | investigation | 収入 a week, in ディル. Set by AMINIT@0x14; read by ADDMONEY@0x2f, ALLMAP@0x1386, INFO1@0x208. |
| `0x238f7` | character_list_pictures | high | investigation | Its picture in the people's list (INFO3) and on the formation page; 0 where there is none. Set by CHINIT2@0x5, RITE@0x21, INFO3@0x1e, STANDBY2@0x1; read by SHOPF@0xf24, INFO3@0x7f2, STANDBY2@0x388a. |
| `0x2395b` | rite_offered_flags | med | investigation | Which of a character's two rites are offered now: SC650 clears and sets them, RITE reads them. Set by SC650@0xaf9; read by RITE@0xa89. |
| `0x23a29` | shop_items | high | investigation | The items on sale, sixteen to a page of the shop. SHINIT fills them. Set by SHINIT@0x0, SHOP@0x12fa; read by SHOP@0x12cc. |
| `0x23a79` | shop_item_story_flags | high | investigation | For each of shop_items the story flag that must be set for it to be on sale. Set by SHINIT@0x5; read by SHOP@0x12bc. |
| `0x23ac9` | rare_find_items | high | investigation | What a shop's rare find can be (SHRINIT). Set by SHRINIT@0x0; read by NEXTWEEK@0x217. |
| `0x23b91` | rare_find_min_rolls | high | investigation | The lowest roll that gives it: 0 to 99 and what the party's level, conquest_level and plays_finished add. Set by SHRINIT@0x5; read by NEXTWEEK@0x1de. |
| `0x23c59` | rare_find_max_rolls | high | investigation | One past the highest roll that gives it. Set by SHRINIT@0xa, NEXTWEEK@0x1f7; read by NEXTWEEK@0x229. |
| `0x23d21` | rare_find_min_weeks | high | investigation | The fewest weeks it stays. Set by SHRINIT@0xf, NEXTWEEK@0x32d; read by NEXTWEEK@0x2fa. |
| `0x23de9` | rare_find_max_weeks | high | investigation | The most. Set by SHRINIT@0x14; read by NEXTWEEK@0x2ef. |
| `0x23eb1` | fusion_results | high | investigation | What an item becomes when it is fused with the material, by the item; 0 for none. Set by CIINIT@0x0; read by SHOPA@0x7d9. |
| `0x240a6` | gain_popups | med | investigation | What EXPUP shows rising: the row's name picture, the kind's picture and the number. Set by EXPUP@0x843, MAPTALKMES@0x32a2, SCTMP@0xa71, SC000@0x7915f and 34 more scripts; read by EXPUP@0x151. |
| `0x244ad` | item_kinds | high | investigation | What the item is: 1 gloves and claws, 2 daggers, 3 swords, 4 whip swords, 5 axes, 6 spears, 7 bows, 8 light armor and clothes, 9 medium armor, 10 heavy armor, 11 magic armor, 13 accessories, 14 magic, 15 techniques, 16 staffs, 0 anything else. Set by ITINIT@0x366; read by CALCASSIST@0x1c5, CALCSP@0x23a, CHANGEIT@0x1eed, DRAWCHS@0x1c45 and 4 more scripts. |
| `0x24895` | item_hp_costs | high | investigation | HP the action takes; what is worn adds its own. Set by ITINIT@0x24e5; read by DRAWCHS@0x2d41, FIELD@0x4d42, RTC001@0x96, RTC002@0x92 and 20 more scripts. |
| `0x24c7d` | item_mp_costs | high | investigation | MP the action takes. Set by ITINIT@0xfa; read by DRAWCHS@0x2da4, FIELD@0x4d81, RTC001@0xdc, RTC002@0xd8 and 20 more scripts. |
| `0x25065` | item_sp_costs | high | investigation | SP the action takes. Set by ITINIT@0xff, FIELD@0x6fe9; read by DRAWCHS@0x2e07, FIELD@0x4dc7, RTC001@0x122, RTC002@0x11e and 20 more scripts. |
| `0x2544d` | item_targets | high | investigation | Whom it is used on: 1 an enemy, 2 the unit's own side, 4 the map (a door), 5 a character whose parameter it raises, 6 one whose class it changes. Set by ITINIT@0xa; read by ATSEEK2@0x28, BTL@0x344, BTL2@0xf8, CALCASSIST@0xf and 7 more scripts. |
| `0x25835` | item_after_move_flags | med | investigation | 1 for an action the unit can still do after it has moved, 0 for one it can only do before. Set by ITINIT@0xf; read by FIELD@0x4e2a, MVSEEK@0x536, MVSEEK2@0x5a5, MVSEEK3@0x418 and 21 more scripts. |
| `0x25c1d` | item_min_ranges | high | investigation | The nearest cell it reaches. Set by ITINIT@0x14, MVSEEK@0x5ca, MVSEEK2@0x60f, MVSEEK3@0x482 and 3 more scripts; read by ATSEEK@0xa0, BTL@0x365, DRAWCHS@0x2aed, FIELD@0x8acc and 16 more scripts. |
| `0x26005` | item_max_ranges | high | investigation | The farthest cell it reaches. Set by ITINIT@0x19; read by ATSEEK@0xbc, DRAWCHS@0x2b0a, FIELD@0x8ada, MVSEEK@0x594 and 19 more scripts. |
| `0x263ed` | item_radii | high | investigation | How far its area goes round the chosen cell; 0 is one cell. Set by ITINIT@0x70d9; read by ATSEEK@0x78, ATSEEK2@0x10b, BTL2@0x14d, CALCEXP@0x3d5 and 7 more scripts. |
| `0x267d5` | item_area_shapes | high | investigation | The shape of the area: the letter of 有効範囲 in the item's text (none, A, D, L). Set by ITINIT@0x1e; read by ATSEEK@0x1f, ATSEEK2@0x132, MAPANIME@0x1082, RTC014@0x77 and 4 more scripts. |
| `0x26bbd` | item_action_costs | high | investigation | 行動力: the frames it adds to the wait after it (unit_turn_actions). Set by ITINIT@0x23; read by FIELD@0xc81b, CHANGEIT@0x4d55, DRAWCHS@0x2aa3, RTA005@0x203. |
| `0x26fa5` | item_icons | high | investigation | The item's icon. Set by ITINIT@0x5; read by CHANGEIT@0x389b, DRAWCHS@0x1a14, FIELD@0xc5aa, ITMODE@0x11db and 3 more scripts. |
| `0x27775` | item_hit | high | investigation | Added to the hits, in percent. Set by ITINIT@0x1c16; read by DRAWCHS@0x2b6e, SETBTL@0x3b2. |
| `0x27b5d` | item_evasion | high | investigation | Taken from the hits of whoever attacks the wearer. Set by ITINIT@0x1cde; read by SETBTL@0x5ee. |
| `0x27f45` | item_heal_hp | high | investigation | HP it gives back. Set by ITINIT@0x37f; read by CALCASSIST@0x1ab, DRAWCHS@0x2cc3, RTC005@0x54, RTC010@0x65 and 1 more script. |
| `0x2832d` | item_heal_mp | high | investigation | MP it gives back. Set by ITINIT@0x5cd; read by CALCASSIST@0x345, RTC007@0x44. |
| `0x28715` | item_heal_sp | high | investigation | SP it gives back. Set by ITINIT@0x6ae; read by CALCASSIST@0x3a3, RTC008@0x44. |
| `0x28ee5` | item_durations | high | investigation | How long what it causes lasts. Set by ITINIT@0x82a; read by CALCASSIST@0x457, CALCBTL@0x792. |
| `0x292cd` | item_conditions | high | investigation | The condition it causes or cures (unit_conditions' second index). Set by ITINIT@0x78f; read by BTL@0x76e, BTL2@0x3e7, CALCASSIST@0x401, CALCBTL@0xd4 and 4 more scripts. |
| `0x2a26d` | item_attack | high | investigation | 物理攻撃 it adds, or the action's power. Set by ITINIT@0x820; read by CALCASSIST@0x429, DRAWCHS@0x79f, MAPANIME@0xab9, SETBTL@0x70c. |
| `0x2a655` | item_defense | high | investigation | 物理防御 it adds. Set by ITINIT@0xac8; read by CALCASSIST@0x465, DRAWCHS@0x7c2, MAPANIME@0xaeb, SETBTL@0x904. |
| `0x2aa3d` | item_magic_attack | high | investigation | 魔法攻撃 it adds, or the magic's power. Set by ITINIT@0x91f; read by CALCASSIST@0x1fb, DRAWCHS@0x7e5, MAPANIME@0xac7, SETBTL@0xa85. |
| `0x2ae25` | item_magic_defense | high | investigation | 魔法防御 it adds. Set by ITINIT@0xb72; read by CALCASSIST@0x519, DRAWCHS@0x808, MAPANIME@0xaf9, SETBTL@0xc4d. |
| `0x2b20d` | item_agility | high | investigation | 敏捷性 it adds. Set by ITINIT@0xa1e, FIELD@0x462f; read by CALCASSIST@0x4a1, CALCBTL@0x116, DRAWCHS@0x82b, FIELD@0x463d and 3 more scripts. |
| `0x2b5f5` | item_luck | high | investigation | 運 it adds. Set by ITINIT@0xcd0; read by CALCASSIST@0x555, CALCBTL@0x1f6, DRAWCHS@0x84e, SETBTL@0x2d9. |
| `0x2b9dd` | item_move | high | investigation | 移動力 it adds. Set by ITINIT@0x391b; read by DRAWCHS@0x871, FIELD@0x7b3a, MVROUTE@0x2b, MVSEEK@0xc7 and 4 more scripts. |
| `0x2c1ad` | item_buy_prices | high | investigation | What it costs in a shop. Set by ITINIT@0x389; read by ITMODE@0x1362, SHOP@0x1010, SHOPA@0xd7c. |
| `0x2c595` | item_sell_prices | high | investigation | What a shop gives for it. Set by ITINIT@0x38e, SHOP@0x102f; read by SHOP@0x1c83. |
| `0x2c97e` | ability_icons | high | investigation | The icon of each level. Set by SPINIT@0x5; read by DRAWCHS@0x3138. |
| `0x2cb72` | ability_battle_flags | high | investigation | 1 for an ability that may set in during a battle, which is then drawn by ability_chances. Set by SPINIT@0x0, BTL@0x45c, BTL2@0x1db; read by BTL2@0x1163, CALCSP@0xf0. |
| `0x2cbd6` | ability_values | high | investigation | How much it does at each level. Set by SPINIT@0xf; read by SETBTL@0x12d4. |
| `0x2cdca` | ability_chances | high | investigation | The chance in percent that it sets in, or for a support how far away the friend may stand. Set by SPINIT@0x14; read by CALCSP@0x2c3, SETBTL@0x12c4. |
| `0x2cfbe` | class_levels | high | investigation | The level from which the character can take its class 1 to 5. Set by CNINIT@0x5; read by CHANGECLASS@0x1e1, DRAWCHS@0x16cb. |
| `0x2d24f` | enemy_map_pictures | high | investigation | Its picture on the map. Set by EPINIT@0xf; read by SETENPSUB@0x111. |
| `0x2d443` | enemy_portraits | high | investigation | Its portrait. Set by EPINIT@0x14; read by SETENPSUB@0x170. |
| `0x2d637` | enemy_elements | high | investigation | Its element (element_names). Set by EPINIT@0x1e; read by SETENPSUB@0x15d. |
| `0x2d82b` | enemy_movers | high | investigation | How it moves: 0 on foot, 1 in water, 2 flying. Set by EPINIT@0x23; read by SETENPSUB@0x137. |
| `0x2da1f` | enemy_step_kinds | med | investigation | How it walks on the map, as unit_step_kinds. Set by EPINIT@0x25fd; read by SETENPSUB@0x14a. |
| `0x2dc13` | enemy_moves | high | investigation | How far it moves. Set by EPINIT@0x28; read by SETENPSUB@0x124. |
| `0x2de07` | enemy_bag_sizes | high | investigation | How many items it can carry. Set by EPINIT@0x2d; read by SETENPSUB@0x1d7. |
| `0x2dffb` | enemy_battle_pictures | high | investigation | Its picture set in a battle. Set by EPINIT@0x37; read by SETENPSUB@0x196. |
| `0x2e1ef` | enemy_attacks | high | investigation | Its actions, item ids. Set by EPINIT@0x3c; read by SETENPSUB@0x1f6. |
| `0x2ebb3` | enemy_attack_animations | med | investigation | The battle animation of each, for a hit. Set by EPINIT@0x41; read by SETENPSUB@0x211. |
| `0x2f577` | enemy_attack_miss_animations | low | investigation | The one for a miss. Set by EPINIT@0x46; read by SETENPSUB@0x22c. |
| `0x2ff3b` | enemy_attack_critical_animations | low | investigation | The one for a critical hit. Set by EPINIT@0x4b; read by SETENPSUB@0x247. |
| `0x308ff` | enemy_levels | high | investigation | The level its values are written for; SETENPSUB raises it to the party's. Set by EPINIT@0xb4; read by SETENPSUB@0x47. |
| `0x30edb` | enemy_boss_flags | high | investigation | 1 for a boss: 1.3 times the experience, and abilities that kill at once or steal do not work. Set by EPINIT@0x19; read by BTL@0x6c, CALCEXP@0x290, CALCSP@0x2a9, RTA047@0x648 and 1 more script. |
| `0x312c3` | enemy_max_hp | high | investigation | Most HP. Set by EPINIT@0xbe; read by SETENPSUB@0x5a. |
| `0x3189f` | enemy_max_mp | high | investigation | Most MP. Set by EPINIT@0xc8; read by SETENPSUB@0x6d. |
| `0x31e7b` | enemy_max_sp | high | investigation | Most SP. Set by EPINIT@0xd2; read by SETENPSUB@0x80. |
| `0x32263` | enemy_attack | high | investigation | 物理攻撃, in hundredths. Set by EPINIT@0xd7; read by SETENPSUB@0x93. |
| `0x32457` | enemy_defense | high | investigation | 物理防御, in hundredths. Set by EPINIT@0xdc; read by SETENPSUB@0xa8. |
| `0x3264b` | enemy_magic_attack | high | investigation | 魔法攻撃, in hundredths. Set by EPINIT@0xe1; read by SETENPSUB@0xbd. |
| `0x3283f` | enemy_magic_defense | high | investigation | 魔法防御, in hundredths. Set by EPINIT@0xe6; read by SETENPSUB@0xd2. |
| `0x32a33` | enemy_agility | high | investigation | 敏捷性, in hundredths. Set by EPINIT@0xeb; read by SETENPSUB@0xe7. |
| `0x32c27` | enemy_luck | high | investigation | 運, in hundredths. Set by EPINIT@0xf0; read by SETENPSUB@0xfc. |
| `0x368b3` | enemy_experience | high | investigation | The experience it gives. Set by EPINIT@0x32; read by CALCEXP@0x1c2, DRAWCHS@0x29c. |
| `0x36c9b` | enemy_steal_chances | med | investigation | What is taken from the chance to steal from it; only the first of the three is read. Set by EPINIT@0xb3b; read by SETENPSUB@0x1b9. |
| `0x37277` | enemy_steal_items | med | investigation | The item to steal; only the first of the three is read. Set by EPINIT@0x122; read by SETENPSUB@0x1a2. |
| `0x37853` | enemy_abilities | high | investigation | Its abilities (ability_names). Set by EPINIT@0x82; read by SETENPSUB@0x262. |
| `0x38217` | enemy_ability_levels | high | investigation | The level of each, 0 to 4. Set by EPINIT@0x87; read by SETENPSUB@0x27d. |
| `0x38bdb` | enemy_hp_growth | high | investigation | What each level above its own adds to HP, in hundredths. Set by EPINIT@0xf5; read by SETENPSUB@0x4f6. |
| `0x38dcf` | enemy_mp_growth | high | investigation | What each level above its own adds to MP, in hundredths. Set by EPINIT@0xfa; read by SETENPSUB@0x509. |
| `0x38fc3` | enemy_sp_growth | high | investigation | What each level above its own adds to SP, in hundredths. Set by EPINIT@0xff; read by SETENPSUB@0x51c. |
| `0x391b7` | enemy_attack_growth | high | investigation | What each level above its own adds to 物理攻撃, in hundredths. Set by EPINIT@0x104; read by SETENPSUB@0x52f. |
| `0x393ab` | enemy_defense_growth | high | investigation | What each level above its own adds to 物理防御, in hundredths. Set by EPINIT@0x109; read by SETENPSUB@0x542. |
| `0x3959f` | enemy_magic_attack_growth | high | investigation | What each level above its own adds to 魔法攻撃, in hundredths. Set by EPINIT@0x10e; read by SETENPSUB@0x555. |
| `0x39793` | enemy_magic_defense_growth | high | investigation | What each level above its own adds to 魔法防御, in hundredths. Set by EPINIT@0x113; read by SETENPSUB@0x568. |
| `0x39987` | enemy_agility_growth | high | investigation | What each level above its own adds to 敏捷性, in hundredths. Set by EPINIT@0x118; read by SETENPSUB@0x57b. |
| `0x39b7b` | enemy_luck_growth | high | investigation | What each level above its own adds to 運, in hundredths. Set by EPINIT@0x11d; read by SETENPSUB@0x58e. |
| `0x39d7e` | battle_abilities | med | investigation | The level + 1 of every ability that has set in for the side, by ability; the first cell of each row the one BTL shows. Set by CALCSP@0x50, SETBTL@0x5, BTL@0x844, BTL2@0x498; read by BTL@0x59c, CALCSP@0x11, BTL2@0x567, SETBTL@0x68f. |
| `0x39e47` | unit_turn_actions | high | investigation | What the unit did this turn: the action (command_names; the first row is 基本) and the frames it adds to unit_wait. The commands' window lists them. Set by FIELD@0x461e; read by FIELD@0x468b, DRAWMAP@0x13fa. |
| `0x39e6c` | battle_layer_frames | med | investigation | BTANINIT's answer: the picture's part for each frame of a layer. Set by BTANINIT@0xa, BTL@0x180f; read by BTANINIT@0x34fae, BTL@0x1797. |
| `0x3a63c` | battle_layer_x | med | investigation | Where a layer is on each frame: x. Set by BTANINIT@0xf, BTL@0x181f; read by BTANINIT@0x34fc3, BTL@0x17be. |
| `0x3ac7c` | battle_layer_y | med | investigation | Where a layer is on each frame: y. Set by BTANINIT@0x14, BTL@0x182f; read by BTANINIT@0x34fd8, BTL@0x17e5. |
| `0x3b2f7` | battle_effect_rows | low | investigation | The part of an effect's picture for each of its frames. Set by BTANINIT@0x3c; read by BTANINIT@0x34fed, BTL@0x273b. |
| `0x3bb26` | cg_list | med | investigation | The pictures of CGMODE's pages, written by CGLIST. Set by CGLIST@0x0, CGMODE@0x42; read by CGMODE@0x29. |
| `0x517` | — | low | auto-shape | array |
| `0x586` | — | low | auto-shape | array |
| `0x590` | — | low | auto-shape | array |
| `0x3b2bc` | — | low | auto-shape | array |
| `0x3b2c7` | — | low | auto-shape | array |
| `0x3b2cf` | — | low | auto-shape | array |
| `0x3b2d7` | — | low | auto-shape | array |
| `0x3b2df` | — | low | auto-shape | array |
| `0x3b2e7` | — | low | auto-shape | array |
| `0x3b2ef` | — | low | auto-shape | array |
| `0x3bac7` | — | low | auto-shape | array |
| `0x3bad2` | — | low | auto-shape | array |
| `0x3badc` | — | low | auto-shape | array |
| `0x3bae4` | — | low | auto-shape | array |
| `0x3baec` | — | low | auto-shape | array |
| `0x3baf4` | — | low | auto-shape | array |
| `0x3bafc` | — | low | auto-shape | array |
| `0x3bb07` | — | low | auto-shape | array |
| `0x3c774` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM3 runs next, once a pass of its loop. Set by ADVNOVELSYS@0xa8, ALLMAP@0xd16, DEVILMES@0x802, EUSHULLY@0x3fb and 145 more scripts; read by BUNKI@0x54, CALLBACK_LOAD@0x1e9, CALLBACK_TEXT@0x5, CONFIG@0xe4a and 219 more scripts. Values: 1 Scene, 2 World map, 3 Field, 4 Battle on its own, 10 Novel. |
| `0xc` | pad_buttons | med | investigation | The joystick button of each of the six input actions, which SYSTEM3 maps with op 0x107. Options of CONFIG, kept in the shared profile. Set by CONFIG@0x1445, SYSTEM3@0xad; read by CONFIG@0x1a86, SYSTEM3@0x12f. |
| `0x20e` | current_scene_script_id | high | investigation | The script id of the scene SYSTEM3 runs in mode 1, and NSYSTEM3 in the novel. A scene that ends sets the next one. Set by ALLMAP@0xd1b, INIT@0xd, INROAD@0xa6a, NSTART@0x2d4 and 67 more scripts; read by NSYSTEM3@0x3fd, SYSTEM3@0x303, TITLE@0x7cc. |
| `0x20f` | scene_window_picture | high | investigation | The picture of a scene's frame (0x19; 0x2e86 in the novel). Set by CALLBACK_LOAD@0x25d, EUSHULLY@0xa, NSYSTEM3@0x58, SYSTEM3@0xa1; read by ADVNOVELSYS@0xc2, CALLBACK_LOAD@0x2c4, CONFIG@0x1b1d, ITMODE@0xefd and 84 more scripts. |
| `0x210` | message_window_picture | high | investigation | The message window's picture, which SYSTEM3 loads into surface 0x11 (0x1a). Set by CALLBACK_LOAD@0x260, EUSHULLY@0xd, SYSTEM3@0xa4; read by CALLBACK_LOAD@0x2c9, SYSTEM3@0x108. |
| `0x211` | stored_window_picture | low | investigation | A third window picture that SYSTEM3 stores and reads back; no other script reads it. Set by SYSTEM3@0xa7; read by SYSTEM3@0x10b. |
| `0x23f` | scene_screen_kind | high | investigation | What surface 4 holds behind a scene: 0 the frame picture with a background on it, 1 a picture of the whole screen, 2 black, 3 white (CALLBACK_LOAD fills it again so after a load). Set by EUSHULLY@0x405, INFOMES@0x1474, SCTMP@0x8f4, SN881@0x436 and 164 more scripts; read by BUNKI@0xaca, CALLBACK_LOAD@0x27a, CALLBACK_TEXT@0x74, CONFIG@0x1b0f and 192 more scripts. |
| `0x75f` | map_script_self | med | investigation | The map script's own id, which it writes first; nobody reads it. Set by MP00@0x0, MP01@0x0, MP02@0x0, MP03@0x0 and 66 more scripts. |
| `0x760` | map_script_id | high | investigation | The script of the field to play (MP...), which the scene before it sets and FIELD calls to build the map. Set by TITLE@0x4d4, SC000@0x8a3f1, SC050@0x1c411, SC100@0x29f1 and 46 more scripts; read by FIELD@0x32a, TITLE@0x77a and 1 more script. |
| `0x761` | map_picture | high | investigation | The whole map's picture (surface 0x2c), 40 dots a cell. Set by MP00@0xf, MP01@0xf, MP02@0xf, MP03@0xf and 66 more scripts; read by FIELD@0x3a7. |
| `0x762` | map_chip_picture | high | investigation | The picture the chips drawn over the map are cut from (surface 0x2d): bases with an owner, objects and treasure. Set by MP00@0x14, MP01@0x14, MP02@0x14, MP03@0x14 and 66 more scripts; read by FIELD@0x3ac. |
| `0x765` | map_event_script_id | high | investigation | The script FIELD calls for the field's events (MPEV...). Set by MP00@0x19, MP01@0x19, MP02@0x19, MP03@0x19 and 66 more scripts; read by FIELD@0x49dd. |
| `0x766` | map_id | high | investigation | The field's number, the one in its script's name for the ones numbered so; the rules that hold on one field only ask for it. Set by MP00@0xa, MP01@0xa, MP02@0xa, MP03@0xa and 66 more scripts; read by BTL@0x0, CHANGEIT@0x27b8, CHECKOCC@0x0, EIINIT@0x28 and 9 more scripts. |
| `0x767` | map_object_pictures | high | investigation | The pictures of the field's large objects 1 to 10, loaded into surfaces 0x41 to 0x4a; map_objects names them. Set by MP00@0x125b, MP01@0x2d4d, MP02@0x23c8, MP03@0x2bb8 and 66 more scripts; read by FIELD@0x3c4. |
| `0x43e9` | field_panels | med | investigation | Bits of what FIELD draws and lets be clicked: 0x1 the terrain's values, 0x2 the round's bar, 0x8 the order of the units, 0x10 the commands' window, 0x20 its lines, 0x40 the unit's page, 0x80 the target's. Set by FIELD@0x1f6; read by DRAWMAP@0x705, FIELD@0x396. |
| `0x43ea` | field_input_mode | med | investigation | Bits of what the player is choosing: 0x1 a command, 0x2 where to move, 0x8 a target, 0x10 a search, 0x20 the unit's page, 0x40 who is attacked, 0x80 a map magic's target. Set by FIELD@0x950, WARP@0x0; read by DRAWMAP@0x46a, FIELD@0x976. |
| `0x43eb` | text_font | med | investigation | Which of the scripts' fonts is set, so that each sets it only when it differs: 0 the message text, 1 the small text of lists, 2 the novel, 3 the save page. Set by ADVNOVELSYS@0x58, ALLMAP@0xcf5, BTL@0x1b7f, BTL2@0xae0 and 62 more scripts; read by ADVNOVELSYS@0x39, ALLMAP@0xcdc, BTL@0x1b66, BTL2@0xac7 and 62 more scripts. |
| `0x4450` | field_state | med | investigation | Where a field is, so that a load goes on in the right place. Set by FIELD@0x833, SCTMP@0x245e, SC000@0x8a400, SC050@0x1c420 and 47 more scripts; read by FIELD@0x184. Values: 0 To be built, 1 In play, 2 A unit's turn begins. |
| `0x1e973` | map_draw_surface | med | investigation | The surface DRAWMAP draws on; 0 becomes the screen (3), and DRAWMAP goes back to it. Set by DEVILMES@0xb1a, DRAWMAP@0x77, FIELD@0x8105, FITEMMES@0xb2a and 33 more scripts; read by DRAWMAP@0x69. |
| `0x1e976` | field_music_track | med | investigation | The CD track that played when FIELD started, to start it again after a battle. Set by FIELD@0x181, SC370@0x281c; read by FIELD@0x6698, SCTMP@0x246d, SC050@0x24114, SC140@0xb55b and 18 more scripts. |
| `0x1e980` | field_window_picture | med | investigation | The picture of the field's windows (0x1c). Set by SYSTEM3@0xaa; read by SYSTEM3@0x10e. |
| `0x1e9bd` | current_place_id | high | investigation | The place the world map stands at. Set by ALLMAP@0xa10, TITLE@0x4af, SC000@0x253b, SC470@0x4ecb; read by ALLMAP@0x389, ALLMAPMV@0x1b0, INROAD@0x26d, SCTMP@0x88c and 54 more scripts. |
| `0x2007c` | work_character | high | investigation | The character a called script works on. Set by BACKCHP@0x2f, CONFIG@0x2491, DRAWCHS@0x7f, FIELD@0x6b63 and 10 more scripts; read by ADDCH@0x34, BACKCHPSUB@0x7, CCINIT@0x0, CHANGECLASS@0xd5 and 18 more scripts. |
| `0x21acb` | invasion_scene_script_id | med | investigation | The scene of the place that is being invaded, 0 for none: the world map runs INROAD, which starts it. Set by CONFIG@0x246d, INROAD@0xa79, SC000@0x251d, SC050@0x1a5e5 and 27 more scripts; read by ALLMAP@0x125, INROAD@0x244. |
| `0x21b2e` | novel_redraw_direction | low | investigation | Which way the text view moved last, as op query-current-text-redraw gives it, in the novel and in the text view of a scene's page. Set by NCALLBACK_LOAD@0x1d2, NCALLBACK_TEXT@0xd9, SN881@0x1b6, SN881_0@0x1b6 and 19 more scripts. |
| `0x21b2f` | novel_redraw_slot | med | investigation | The text layout of the message the text view shows, from the same op. Set by NCALLBACK_LOAD@0x1d2, NCALLBACK_TEXT@0xd9, SN881@0x1b6, SN881_0@0x1b6 and 19 more scripts; read by NCALLBACK_LOAD@0x1d9, NCALLBACK_TEXT@0xe0, SN881@0x1bd, SN881_0@0x1bd and 19 more scripts. |
| `0x21b30` | novel_redraw_record | med | investigation | The message of that layout. Set by NCALLBACK_LOAD@0x1d2, NCALLBACK_TEXT@0xd9, SN881@0x1b6, SN881_0@0x1b6 and 19 more scripts; read by NCALLBACK_LOAD@0x1d9, NCALLBACK_TEXT@0xe0, SN881@0x1bd, SN881_0@0x1bd and 19 more scripts. |
| `0x21b31` | novel_layout | high | investigation | The layout of the page in play, 1 to 9. Set by ADVNOVELSYS@0x8f, NCALLBACK_LOAD@0x111, NSYSTEM3@0x9c, SN881@0x57a and 20 more scripts; read by ADVNOVELSYS@0x65, NCALLBACK_LOAD@0xe7, NSYSTEM3@0x64, SN881@0x60b and 20 more scripts. |
| `0x21cd9` | novel_page_script | low | investigation | The script ADVNOVELSYS runs after a page. Set by SC000@0x108761; read by ADVNOVELSYS@0x237. |
| `0x21d40` | shop_pictures | low | investigation | The pictures of the shop and of who keeps it. Set by CONFIG@0x2756, SC120@0x89f, SC600@0x89f; read by INFO3@0x1e, RITE@0xf9, SHOP@0x188e, SHOPA@0x99a and 3 more scripts. |
| `0x21d4e` | difficulty | high | investigation | The difficulty of the play, chosen in CONFIG. Set by CONFIG@0x2825; read by CONFIG@0x2183, FIELD@0x1c4, INFO1@0x5ef. Values: -2 ヘタレ, -1 易しい, 0 普通, 1 難しい, 2 達人, 4 超人, 10 姫神. |
| `0x21d4f` | field_difficulty | high | investigation | The difficulty of the field in play, which the formation page can change: an enemy's level is (5 + conquest_level) x this above the party's average. Set by FIELD@0x1c4, STANDBY@0x7b0; read by FIELD@0x84a, SETENPSUB@0x41b, STANDBY@0x6c7. |
| `0x2234e` | save_page_mode | med | investigation | What SAVE is opened for. Set by FIELD@0x432e, MENU@0xc83, TITLE@0x2b9, SC000@0x247d; read by SAVE@0x712. Values: 0 Save, 1 Load. |
| `0x22352` | portrait_picture_arg | high | investigation | The portrait's picture id, which the caller sets before SETAMC, SETAML or SETAMR: they set the places of the eyes and the mouth by it. Set by DEVILMES@0xbdd, FITEMMES@0xbed, FROOMMES@0xdd8, GOODBYMES@0xc66 and 75 more scripts; read by SETAMC@0x0, SETAML@0x0, SETAMR@0x0. |
| `0x2235f` | choice_window_kind | low | investigation | Which window BUNKI draws the question in and where; the caller sets it. Set by ALLMAP@0x20b8, BUNKI@0x5, CHANGEIT@0x26b9, DEVILMES@0x5edb and 19 more scripts; read by BUNKI@0x5, BUNKIMOVE@0x63, SAVE@0xf74. |
| `0x2236e` | save_choice_kind | med | investigation | How SBUNKI asks, in bits: 0x1 with no text view of the scene behind it, 0x2 in the middle of the screen, 0x4 a right click means the last answer, 0x8 at the top right. Set by SAVE@0x834, SBUNKI@0x9bd; read by SBUNKI@0xcf, SBUNKIMOVE@0x63. |
| `0x22375` | map_event_id | high | investigation | The event FIELD calls the event script for. Set by CHANGEIT@0x1a29, FIELD@0x4596; read by FIELD@0x499b, FROOMMES@0x870, MP02EV@0x0, MPEV00@0x0 and 68 more scripts. |
| `0x2237d` | field_enter_kind | high | investigation | How the field appears: 0 from black, 1 from white, another value at once. Set by FIELD@0x762, FLASHFADE@0xa3, SYSTEM3@0x2fe; read by FIELD@0x733. |
| `0x2237f` | item_arg_id | high | investigation | The item ADDITEM puts into the store. The caller sets it before the call. Set by RITE@0x1a69, SC050@0x27a6c, SC160@0x10335, SC170@0x80b5 and 5 more scripts; read by ADDITEM@0x0. |
| `0x22384` | next_scene_script_id | med | investigation | The script id of the scene that follows: a map's events and the world map set it, and the scene's own closing code goes on with it. Set by ALLMAP@0xd25, INROAD@0xa74, SCTMP@0x846, TITLE@0x4aa and 126 more scripts; read by SCTMP@0x8a2, SC000@0x893, SC050@0x893, SC100@0x896 and 46 more scripts. |
| `0x2238d` | seek_mover | high | investigation | How the unit moves in the search (terrain_move_costs' first index). Set by ADDCH@0x3b, ADDEN@0x3b, FIELD@0x50a1, NEXTROUND@0x44b and 28 more scripts; read by MVSEEK@0xa, MVSEEK2@0xa, MVSEEK3@0xa, MVSEEK4@0xa and 4 more scripts. |
| `0x2238e` | unit_turn_flags | med | investigation | Bits of the turn: 0x1 the unit has moved, 0x4 it picked something up. Set by FIELD@0x478c; read by FIELD@0x26cf, RTC001@0x48, RTC002@0x5, RTC003@0x5 and 30 more scripts. |
| `0x2238f` | required_character | high | investigation | The character who has to go on this map, whom SETCHP puts on the field before the choice; -1 for none. The map's script sets it. Set by FIELD@0x2fa, SETCHP@0x166, MP10@0x516a, MP11@0x20a4 and 1 more script; read by SETCHP@0x2d, STANDBY2@0x29c8, STANDBY3@0xe1a. |
| `0x22391` | ability_gain_character | high | investigation | The character ADDSP raises an ability of. Set by MAPTALKMES@0x2d54; read by ADDSP@0x7. |
| `0x22392` | ability_gain_slot | high | investigation | Which of its five abilities, from 1. Set by MAPTALKMES@0x2d59; read by ADDSP@0x0. |
| `0x22cc2` | travel_target_place_id | med | investigation | The place the marker walks to on the world map (ALLMAPMV). Set by ALLMAPMV@0x1a2, FIELDMV@0x72, INROAD@0x223; read by ALLMAPMV@0x1c7, INROAD@0x30a. |
| `0x23a23` | status_page | high | investigation | The page of a character's window DRAWCHS draws, 0 to 2. Set by CHSTATUS@0x268, FIELD@0x70fb, SHOPF@0x807, STANDBY2@0x187c and 1 more script; read by CHSTATUS@0x25a, DRAWCHS@0x12c9, FIELD@0x70c9, SHOPF@0x475 and 2 more scripts. |
| `0x23a27` | shop_kind | high | investigation | Which shop SHINIT fills: 0 ラギールの店 (SC120), 1 秘密の店 (SC600). Set by SC120@0x7220, SC600@0x1978; read by SHINIT@0xa, SHOP@0x12, SHOPA@0x12. |
| `0x23a28` | shop_mode | high | investigation | What SHOP is opened for. Set by TITLE@0x661, SC120@0x72ea, SC600@0x1a42; read by SHOP@0xb, SHOPA@0xb. Values: 0 Buy, 1 Sell. |
| `0x240a5` | fusion_material_id | high | investigation | The material (item 164 to 195) that SHOPA fuses another item with; CIINIT fills fusion_results for it. Set by SHOPA@0x5fe; read by CIINIT@0x5, SHOPA@0x5e9. |
| `0x2c97d` | work_item | high | investigation | The item a called script works on, or that is being used. Set by ATSEEK2@0x3d, BTL@0x31c, BTL2@0xaa, CHANGEIT@0x273f and 73 more scripts; read by ATSEEK@0x10, ATSEEK2@0x0, BTL@0x321, BTL2@0xd5 and 28 more scripts. |
| `0x2d216` | class_change_step | high | investigation | The class CCINIT is to give the numbers of; 0 the first one, for a rebirth. Set by CHANGECLASS@0xa; read by CCINIT@0x7, CHANGECLASS@0x1e1. |
| `0x2d220` | class_change_element | high | investigation | The element the class gives. Set by CCINIT@0x26; read by CHANGECLASS@0x535. |
| `0x2d221` | class_change_mover | high | investigation | How the character then moves. Set by CCINIT@0x2b; read by CHANGECLASS@0x541. |
| `0x2d222` | class_change_step_kind | med | investigation | How it then walks on the map. Set by CCINIT@0x30; read by CHANGECLASS@0x54d. |
| `0x2d224` | class_change_battle_picture | high | investigation | Its picture set in a battle. Set by CCINIT@0x3f; read by CHANGECLASS@0x565. |
| `0x2d225` | class_change_attacks | med | investigation | The actions of the class. Set by CCINIT@0x44; read by CHANGECLASS@0x600. |
| `0x2d22a` | class_change_attack_animations | med | investigation | Their animations. Set by CCINIT@0x49; read by CHANGECLASS@0x617. |
| `0x2d22f` | class_change_attack_miss_animations | low | investigation | Those for a miss. Set by CCINIT@0x4e; read by CHANGECLASS@0x62e. |
| `0x2d234` | class_change_attack_critical_animations | low | investigation | Those for a critical hit. Set by CCINIT@0x53; read by CHANGECLASS@0x645. |
| `0x2d239` | class_change_abilities | med | investigation | The abilities of the class. Set by CCINIT@0xa8; read by CHANGECLASS@0x65c. |
| `0x39d6f` | attacker | high | investigation | The unit that acts; SETENPSUB and ADDEN take an enemy's id or a unit's in it. Set by ADDEN@0x134, ADDEN100@0x88, APFIELD@0x21f, BTL@0xcf2 and 11 more scripts; read by ADDEN@0x34, ADDEN100@0x8d, APFIELD@0x0, ATSEEK@0x318 and 117 more scripts. |
| `0x39d70` | defender | high | investigation | The unit it acts on. Set by BTL@0xcf7, BTL2@0x789, CALCSP@0x444, FIELD@0x6233 and 29 more scripts; read by BTL@0x7a, BTL2@0x35, CALCBTL@0x0, CALCEXP@0x27 and 23 more scripts. |
| `0x39d73` | work_unit | high | investigation | The unit a called script works on. Set by ADDCH@0x138, ADDEN@0x123, ADDEN100@0x4d6, BACKCHP@0x34 and 19 more scripts; read by ADDCH@0x140, ADDEN@0x139, ADDEN100@0x4ea, BACKCHPSUB@0x35 and 15 more scripts. |
| `0x39d74` | attack_slots | high | investigation | Which of the unit's actions each side uses: cell 0 the attacker, 1 the defender's answer; -1 for none. Set by BTL@0xcfc, BTL2@0x78e, CALCSP@0x48a, ENRTN@0x4e3 and 70 more scripts; read by BTL@0x212, BTL2@0x68, CALCEXP@0x1d, CALCSP@0x22 and 12 more scripts. |
| `0x39e5c` | ai_last_action | med | investigation | The action the routine took last. Set by ENRTN@0x4ca; read by ENRTN@0x2ec. |
| `0x39e5d` | ai_last_unit | med | investigation | The unit that took it. Set by ENRTN@0x4cf; read by ENRTN@0x2ce. |
| `0x39e61` | battle_layer_pictures | med | investigation | BTANINIT's answer: the picture of each of the eleven layers. Set by BTANINIT@0x5, BTL@0xde5; read by BTL@0xf81. |
| `0x3bb12` | battle_animation_blend | low | investigation | BTANINIT's answer for a layer of its own kind. Set by BTANINIT@0x69; read by BTL@0x2e24. |
| `0x3bb13` | battle_side | high | investigation | Whose blow it is. Set by BTL@0xe2, BTL2@0x29d, CALCSP@0x433, FIELD@0x6585 and 1 more script; read by BTL@0xa3, BTL2@0x24, CALCSP@0x42c, DRAWBTLS@0x5b5 and 2 more scripts. Values: 0 The player's side, 1 The enemies. |
| `0x3bb14` | battle_left_animation | med | investigation | The animation of the side that strikes, a number BTANINIT knows; so the next three. Set by BTL@0xe7; read by BTANINIT@0x6e, BTL@0xb75. |
| `0x3bb15` | battle_right_animation | med | investigation | The one of the side that is struck. Set by BTL@0xec; read by BTANINIT@0x7b, BTL@0xb70. |
| `0x3bb16` | battle_left_effect | low | investigation | The effect over the striking side: its attack or an ability that set in. Set by BTL@0xf1; read by BTANINIT@0x88, BTL@0x286. |
| `0x3bb17` | battle_right_effect | low | investigation | The effect over the struck side. Set by BTL@0xf6; read by BTL@0xb69. |
| `0x3bb19` | battle_counter_kind | low | investigation | 1 when the defender answers by itself (SETCOUNTER), 0 for an answer from its action list. Set by BTL@0x37a, SETCOUNTER@0xa2; read by BTL@0x2777, CALCSP@0x1af, FIELD@0x6724. |
| `0x3bb1a` | battle_ground_picture | med | investigation | The battle's background: map_cell_pictures of the cell, or the one of the terrain (battle_backgrounds). Set by BTL@0x19b4; read by BTL@0x19c8. |
| `0x3bb1b` | battle_test_animations | med | investigation | What battle_test_mode plays. Read by BTL@0xe7. |
| `0x3bb1f` | battle_test_mode | med | investigation | Not 0 runs BTL as the developers' animation test. The player cannot reach it. Set by BTL@0x1771; read by BTL@0xdb, SYSTEM3@0x20e. |
| `0x3bb23` | map_animation_item | high | investigation | The item MAPANIME plays on the map, which its caller sets. Set by CHANGEIT@0x28f3, FIELD@0x3fde, RTA005@0x6c, RTA052@0x228 and 2 more scripts; read by MAPANIME@0x3. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x253` | story_flags | high | investigation | The story's flags, one cell each. CONFIG clears them for a new game; a scene sets its own once and the hubs read them to offer the next one. Set by TITLE@0xe12, MAPTALKMES@0x2800, SCTMP@0x8d2, CONFIG@0x25dc and 68 more scripts; read by MAPTALKMES@0xb78, SETEI@0x11, INFO1@0x717, CHANGECLASS@0xca5 and 74 more scripts. |
| `0x63b` | scene_flags | med | investigation | Flags of the scene in play alone. A place's script clears all 100 as it starts. Set by SCTMP@0x811, SC000@0x811, SC001@0x811, SC050@0x811 and 53 more scripts; read by SC550@0x364ba, SC000@0x22da, SC120@0xa0a, SC130@0xa02 and 6 more scripts. |
| `0x21b32` | novel_scene_read_flags | high | investigation | 1 once the chapter's scene (SC0000 to SC0007) was read to its end; kept in the shared profile. Set by NSTART@0x55, SC0000@0x625a, SC0001@0x1d6f7, SC0002@0x16cd9 and 5 more scripts; read by SC0000@0x625f, SC0001@0x1d6fc, SC0002@0x16cde, SC0003@0x124d2 and 4 more scripts. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | Each slot's title, kept in the shared profile. Set by SAVE@0xb3b; read by SAVE@0xb55. |
| `GS 0x64` | save_dates | med | investigation | When each slot was saved, kept in the shared profile. Set by SAVE@0xb6d; read by SAVE@0xb87. |
| `GS 0xc8` | save_lines | med | investigation | The five lines SAVE shows of a slot, kept in the shared profile. Set by SAVE@0xbe4; read by SAVE@0xc02. |
| `GS 0x2bc` | scene_title | med | investigation | The scene's title, which SAVE writes to the slot. Set by ALLMAP@0x1f03, SC000@0x22fc, SC0000@0x42c, SC0001@0x42c and 61 more scripts; read by SAVE@0xff8. |
| `GS 0x2bd` | field_title | med | investigation | The map's name while a field is open; SAVE writes it to the slot. Set by ALLMAP@0x1efe, FIELD@0xa83, SCTMP@0x893, MP00@0x5 and 69 more scripts; read by SAVE@0x114b. |
| `GS 0x2be` | character_titles | high | investigation | The character's title. Set by CHINIT@0x5, CHINIT2@0x1c7, BACKCHPSUB@0x1bd, DRAWCHS@0x3d4; read by DRAWCHS@0x153, SETCHPSUB@0x298. |
| `GS 0x322` | character_classes | high | investigation | The class it has. Set by CHINIT@0xa, BACKCHPSUB@0x1d0, CHANGECLASS@0x46e, DRAWCHS@0x3e7; read by CONFIG@0x25a5, NEXTWEEK@0x98, CHANGECLASS@0x1c5, DRAWCHS@0x15f and 2 more scripts. |
| `GS 0x386` | unit_names | high | investigation | The unit's name. Set by SETCHPSUB@0x39, SETENPSUB@0x2d; read by BACKCHPSUB@0x1b1, BTL@0x1c4c, BTL2@0xc6b, BTL3@0x217 and 8 more scripts. |
| `GS 0x3ea` | unit_classes | high | investigation | The unit's class or kind. Set by SETCHPSUB@0x27e, SETENPSUB@0x17c; read by BACKCHPSUB@0x1d7, BTL@0x1c82, CALCSP@0x4e0, DRAWCHS@0x3ee. |
| `GS 0x44e` | unit_titles | high | investigation | The unit's title. Set by ADDEN@0x1d6, ADDEN100@0x53e, NEXTROUND@0x643, SETCHPSUB@0x291 and 70 more scripts; read by ADDEN@0x1dd, BACKCHPSUB@0x1c4, DRAWCHS@0x3db. |
| `GS 0x4b2` | last_line_text | high | investigation | The last text a scene showed, which SAVE writes beside the slot. Set by SN881@0x5ea, SN881_0@0x5cc, SC0000@0x6c3, SC0001@0x6c3 and 17 more scripts; read by SAVE@0x1249, SN881@0x656, SN881_0@0x644, SC0000@0x72f and 18 more scripts. |
| `GS 0x517` | novel_chapter_names | high | investigation | The chapter's name in the list; kept in the shared profile. Set by NSTART@0x36, NSYSTEM3@0x140, SC0000@0x62cc, SC0001@0x1d769 and 6 more scripts; read by NSTART@0x142, NSYSTEM3@0x160, SC0000@0x62ec, SC0001@0x1d789 and 6 more scripts. |
| `GS 0x57c` | choice_texts | high | investigation | The rows of the next question. Set by ALLMAP@0x1c6d, CHANGEIT@0x18f3, CHECKOCC@0xe8, DEVILMES@0x5ee0 and 69 more scripts; read by BUNKI@0xa9, BUNKIMOVE@0x5, MES@0xa. |
| `GS 0x586` | save_choice_texts | high | investigation | The rows of SBUNKI's question, on the save page. Set by SAVE@0x847; read by SBUNKI@0x71, SBUNKIMOVE@0x5. |
| `GS 0x590` | terrain_names | high | investigation | The name of the kind of terrain. Set by LNINIT@0x0, INIT2@0x3c; read by DRAWBTLS@0x572, DRAWBTLS2@0x36, DRAWMAP@0xba9, FIELD@0xb7ea and 1 more script. |
| `GS 0x658` | map_goal_texts | high | investigation | The map's 勝利条件 in words. EIINIT writes them and the next two for map_id; STANDBY1 shows them. Set by EIINIT@0x0, SETEI@0x18; read by STANDBY1@0x7d7, SETEI@0x32. |
| `GS 0x65a` | map_defeat_texts | high | investigation | The map's 敗北条件 in words. Set by EIINIT@0xa, SETEI@0x37; read by STANDBY1@0x7e9, SETEI@0x37. |
| `GS 0x65c` | map_note_texts | high | investigation | What else there is to know: who has to go, and the like. Set by EIINIT@0x14; read by STANDBY1@0x7fb. |
| `GS 0x65f` | place_names | high | investigation | The place's name on the world map. Set by AMINIT@0x0; read by ALLMAP@0x1c74, SCTMP@0x88c. |
| `GS 0x69b` | character_names | high | investigation | The character's name. Set by CHINIT@0x0, CHINIT2@0x0, BACKCHPSUB@0x1aa, DRAWCHS@0x3c1; read by ALLMAP@0x1e61, DRAWCHS@0x147, MAPTALKMES@0x928, RITE@0xa9e and 20 more scripts. |
| `GS 0x6ff` | item_names | high | investigation | The item's name. Set by ITINIT@0x0; read by BTL@0x1c16, CHANGEIT@0x307, DRAWBTLS@0x95b, DRAWBTLS2@0x3e1 and 8 more scripts. |
| `GS 0xecf` | item_texts | high | investigation | Its four lines of text. Set by ITINIT@0x28; read by CHANGEIT@0x3907, FIELD@0xc616, ITMODE@0x10bc, SHOP@0x1c04 and 2 more scripts. |
| `GS 0x1e6f` | ability_names | high | investigation | The ability's name at each of its five levels. Abilities 1 to 40 support the character with that id less one; 41 and on are the others. Set by SPINIT@0xa; read by DRAWCHS@0x3192. |
| `GS 0x2063` | ability_texts | high | investigation | What the ability does at each level. Set by SPINIT@0x19; read by DRAWCHS@0x31c3. |
| `GS 0x2257` | class_names | high | investigation | The names of the character's classes. Set by CNINIT@0x0; read by CONFIG@0x25a5, NEXTWEEK@0x98, CALCSP@0x4e7, CHANGECLASS@0x1ba and 1 more script. |
| `GS 0x24af` | enemy_names | high | investigation | The enemy's name. Set by EPINIT@0x0; read by SETENPSUB@0x34. |
| `GS 0x26a3` | enemy_titles | med | investigation | Its title, for one that NEXTROUND brings. Set by EPINIT@0x5; read by NEXTROUND@0x64a. |
| `GS 0x2897` | enemy_classes | high | investigation | Its class or kind. Set by EPINIT@0xa; read by SETENPSUB@0x183. |
| `GS 0x2a8b` | element_names | high | investigation | The six elements by id: 1 闇, 2 光, 3 地, 4 水, 5 火, 6 風. Set by INIT2@0x1b0; read by DRAWBTLS@0x61c, DRAWBTLS2@0xab, DRAWCHS@0x157a. |
| `GS 0x2a92` | command_names | high | investigation | The field commands' names, by the command's id: 1 基本, 2 移動, 3 防御, 4 物品, 5 探索, 6 帰還, 7 終了, 8 攻撃. Set by FIELD@0x0; read by FIELD@0xc8e9, DRAWMAP@0x1493. |
| `GS 0x2a9c` | nation_names | med | investigation | The names of the realms a slot's line can hold. Set by INIT2@0x1ce; read by SAVE@0x13c0. |
| `0x2bf` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c8` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2c9` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2ca` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2cb` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2cc` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2cd` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2ce` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2cf` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2d0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2d1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2d2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2d3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2d4` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2d5` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2d6` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2d7` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2d8` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2d9` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2da` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2db` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2dc` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2dd` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2de` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2df` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e0` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e1` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e2` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e3` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e4` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e5` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e6` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2e8` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2e9` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2ea` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2f0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x2f1` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x2f9` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x302` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x30d` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x323` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x324` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x325` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x326` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x327` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x328` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x329` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32a` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32b` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32c` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32d` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32e` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x32f` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x330` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x331` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x332` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x333` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x334` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x335` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x336` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x337` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x338` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x339` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33a` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33b` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33c` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33d` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33e` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x33f` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x340` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x341` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x342` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x343` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x344` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x345` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x346` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x347` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x348` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x349` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x34a` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x34b` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x34c` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x34d` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x34e` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x354` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x366` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x371` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x46c` | — | med | auto-shape | string-table (written by MP00) |
| `GS 0x46d` | — | med | auto-shape | string-table (written by MP00) |
| `GS 0x46e` | — | med | auto-shape | string-table (written by MP00) |
| `0x46f` | — | med | auto-shape | string-table (written by MP00) |
| `0x470` | — | med | auto-shape | string-table (written by MP00) |
| `0x471` | — | med | auto-shape | string-table (written by MP00) |
| `0x472` | — | med | auto-shape | string-table (written by MP00) |
| `0x473` | — | med | auto-shape | string-table (written by MP01) |
| `GS 0x474` | — | med | auto-shape | string-table (written by MP01) |
| `GS 0x475` | — | med | auto-shape | string-table (written by MP01) |
| `GS 0x476` | — | med | auto-shape | string-table (written by MP01) |
| `GS 0x477` | — | med | auto-shape | string-table (written by MP01) |
| `GS 0x478` | — | med | auto-shape | string-table (written by MP01) |
| `0x479` | — | med | auto-shape | string-table (written by MP01) |
| `0x47a` | — | med | auto-shape | string-table (written by MP01) |
| `0x47b` | — | med | auto-shape | string-table (written by MP01) |
| `0x47c` | — | med | auto-shape | string-table (written by MP01) |
| `0x47d` | — | med | auto-shape | string-table (written by MP01) |
| `0x47e` | — | med | auto-shape | string-table (written by MP01) |
| `0x47f` | — | med | auto-shape | string-table (written by MP01) |
| `0x480` | — | med | auto-shape | string-table (written by MP04) |
| `0x481` | — | med | auto-shape | string-table (written by MP04) |
| `0x482` | — | med | auto-shape | string-table (written by MP04) |
| `0x483` | — | med | auto-shape | string-table (written by MP04) |
| `0x484` | — | med | auto-shape | string-table (written by MP06) |
| `0x485` | — | med | auto-shape | string-table (written by MP06) |
| `0x486` | — | med | auto-shape | string-table (written by MP06) |
| `0x487` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x488` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x489` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x48a` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x48b` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x48c` | — | med | auto-shape | string-table (written by MP06) |
| `0x48d` | — | med | auto-shape | string-table (written by MP10) |
| `0x48e` | — | med | auto-shape | string-table (written by MP10) |
| `0x48f` | — | med | auto-shape | string-table (written by MP10) |
| `GS 0x490` | — | med | auto-shape | string-table (written by MP10) |
| `GS 0x491` | — | med | auto-shape | string-table (written by MP10) |
| `GS 0x492` | — | med | auto-shape | string-table (written by MP12) |
| `GS 0x493` | — | med | auto-shape | string-table (written by MP12) |
| `GS 0x494` | — | med | auto-shape | string-table (written by MP12) |
| `GS 0x495` | — | med | auto-shape | string-table (written by MP61) |
| `GS 0x496` | — | med | auto-shape | string-table (written by MP61) |
| `0x497` | — | med | auto-shape | string-table (written by MP61) |
| `0x498` | — | med | auto-shape | string-table (written by MP61) |
| `GS 0x591` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x592` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x593` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x594` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x595` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x596` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x597` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x598` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x599` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59a` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59b` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59c` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59d` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59e` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x59f` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a0` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a1` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a2` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a3` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a4` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a5` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a6` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a7` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a8` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5a9` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5aa` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ab` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ac` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ad` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ae` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5af` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b0` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b1` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b2` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b3` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b4` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b5` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b6` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b7` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b8` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5b9` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ba` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5bb` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5bc` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5bd` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5be` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5bf` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c0` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c1` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c2` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c3` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c4` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c5` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c6` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c7` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c8` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5c9` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ca` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5cb` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5cc` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5cd` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5ce` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5cf` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d0` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d1` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d2` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d3` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d4` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d5` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d6` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5d7` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x5d8` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5d9` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5da` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5db` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5dc` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5dd` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5de` | — | med | auto-shape | string-table (written by LNINIT) |
| `0x5df` | — | med | auto-shape | string-table (written by LNINIT) |
| `GS 0x659` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0x65b` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0x65d` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0x65e` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0x660` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x661` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x662` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x663` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x664` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x665` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x666` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x667` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x668` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x669` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x66f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x670` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x671` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x672` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x673` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x674` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x675` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x676` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x677` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x678` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x679` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x67f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x680` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x681` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x682` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x683` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x684` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x685` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x686` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x687` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x688` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x689` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x68f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x690` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x691` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x692` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x693` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x694` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x695` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x69c` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x69d` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x69e` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a8` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6a9` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6aa` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ab` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ac` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ad` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ae` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6af` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b8` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6b9` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ba` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6bb` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6bc` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6bd` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6be` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6bf` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6c7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6cd` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ce` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6cf` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d1` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d8` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6d9` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6da` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6db` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6dc` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6dd` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6de` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6df` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6e0` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x6ea` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x700` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x701` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x703` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x704` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x763` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x764` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x768` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x769` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x770` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x771` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x773` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x774` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x775` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x776` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x777` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x778` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x779` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x77f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x780` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x781` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x782` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x783` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x784` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x785` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x786` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x787` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x788` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x789` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x78f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x790` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x791` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x792` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x793` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x794` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x795` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x796` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x797` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x798` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x799` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x79f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x7b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7da` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x7db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x7fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x800` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x801` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x802` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x803` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x804` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x806` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x808` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x809` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x80a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x80b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x80c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x80d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x80e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x80f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x810` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x811` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x812` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x813` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x814` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x815` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x816` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x817` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x818` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x819` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x81f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x820` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x821` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x822` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x823` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x824` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x825` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x826` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x830` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x831` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x832` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x833` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x834` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x835` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x836` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x837` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x838` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x839` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x83f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x840` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x842` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x843` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x844` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x845` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x846` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x848` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x84f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x854` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x856` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x857` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x858` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x859` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x85f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x860` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x861` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x862` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x863` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x864` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x865` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x866` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x867` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x868` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x86a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x88f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x890` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x891` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x892` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x893` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x894` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x895` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x896` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x897` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x898` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x899` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x89a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x89b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x89c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x900` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x901` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x902` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x903` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x904` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x905` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x906` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x907` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x908` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x909` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x910` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x911` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x912` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x914` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x915` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x916` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x91c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x920` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x922` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x923` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x924` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x925` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x926` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x927` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x957` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x958` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x959` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x95c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x960` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x961` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x962` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x963` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x964` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x965` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x966` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x967` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x968` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x969` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x96c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x970` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9da` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x9e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa24` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xa25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xa2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa84` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xa85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xa90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa96` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xa97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xaa5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xaa7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xaa9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xaaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xed3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xed4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xed5` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xed6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xed7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xed8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xed9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeda` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xedf` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee0` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee1` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee2` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee3` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee5` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xee8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xee9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeea` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeec` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xeee` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeef` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xef0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef1` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xef2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef3` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xef4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xef5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xef9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xefa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xefb` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xefc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xefd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xefe` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xeff` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf00` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf01` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf02` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf04` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf05` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf06` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf07` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf08` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf09` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf10` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf11` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xf12` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x105f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1060` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1061` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1062` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1064` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1065` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1066` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1067` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1068` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1069` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x106a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x106b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x106c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x106d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1070` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1071` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1072` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1073` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1074` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1075` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1076` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1077` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1078` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1079` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x107a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x107b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x107c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x107d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x107e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x107f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1080` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1081` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1082` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1083` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1084` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1085` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1086` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1087` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1088` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1089` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x108f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1090` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1091` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1092` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1093` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1094` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1095` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1096` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1097` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1098` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x10f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1100` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1125` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1126` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1127` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1128` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1129` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1130` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1131` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1132` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1133` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1134` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1135` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1136` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1137` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1138` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1139` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1140` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1141` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1142` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1143` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1144` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1145` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1146` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1147` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1148` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1149` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1150` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1151` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1152` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1153` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1154` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1155` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1156` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1157` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1158` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1159` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1160` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1161` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1162` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1163` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1164` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1165` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1166` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1167` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1168` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1169` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1170` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1171` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1172` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1173` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1175` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1176` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1178` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1179` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1181` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1182` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1184` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1185` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1186` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1187` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1188` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1189` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1190` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1191` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1192` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1194` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1195` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1196` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1197` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1198` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1199` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1200` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1202` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1203` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1204` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1205` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1206` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1207` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1208` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1209` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1210` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1211` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1212` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1213` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1214` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1215` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1216` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1217` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1218` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1220` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1222` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1223` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1226` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1227` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1228` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1229` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1230` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1231` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1241` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1242` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1243` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1245` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1246` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1247` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1248` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1250` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1251` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1252` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1253` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1255` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1256` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1257` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1258` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1259` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1261` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1262` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1263` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1264` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1275` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1278` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1279` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1280` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1281` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1282` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1283` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1284` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1285` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1286` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1287` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1288` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1289` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1290` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1294` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1300` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1301` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1302` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1310` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1311` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1312` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1313` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1315` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1316` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1317` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1318` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1319` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x131f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1320` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1321` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1322` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1323` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1324` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1325` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1326` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1327` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1328` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1329` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1330` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1331` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1332` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1333` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1334` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1335` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1336` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1338` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1339` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1340` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1341` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1342` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1343` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1344` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1345` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1346` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1347` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1348` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1349` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x134f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1350` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1351` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1352` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1353` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1354` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1355` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1358` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1367` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x137f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1382` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1383` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1384` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1385` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1386` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1387` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1388` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1394` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1397` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1398` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1400` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1401` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1402` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1403` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1404` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1405` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1406` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1407` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1408` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1409` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1410` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1411` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1412` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1413` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1414` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1415` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1416` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1417` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1418` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1419` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1420` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1421` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1422` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1423` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1424` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1427` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1428` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1430` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1431` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1432` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1435` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1436` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1437` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1438` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1439` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1440` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1441` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1442` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1443` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1444` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1445` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1446` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1447` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1448` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1449` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1450` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1451` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1452` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1453` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1454` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1455` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1456` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1458` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1460` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1462` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1464` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1465` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1466` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1468` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1469` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1470` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1471` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1472` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1473` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1475` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1476` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1477` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1478` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1479` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1510` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1511` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1512` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1513` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1514` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1515` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1516` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1517` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1518` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1519` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x151f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1520` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1521` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1522` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1523` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1524` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1525` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1526` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1527` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1528` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1529` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x152f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1530` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1531` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1532` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1533` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1534` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1535` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1536` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1537` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1538` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1539` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x153f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1540` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1541` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1542` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1543` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1544` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1545` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1546` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1547` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1548` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1549` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1550` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1553` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1554` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1555` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1556` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1557` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1558` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1559` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x155f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1560` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1561` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1562` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1563` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1564` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1565` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1566` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1567` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1568` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1569` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x156f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1570` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1571` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1572` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1573` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1574` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1575` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1576` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1577` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1578` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1579` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1580` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1581` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1582` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1583` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1584` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1585` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1586` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1587` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1588` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1589` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x158a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x158b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x158c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x158d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x158e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x169f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x16c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x16e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1700` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1701` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1702` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1703` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1704` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1705` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1706` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1707` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1708` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1709` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1710` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1711` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1712` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1713` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1714` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1715` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1716` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1717` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1718` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1719` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x171f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1720` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1721` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1722` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1723` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1724` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1725` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1726` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1727` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1728` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1729` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x172a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x172b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x172c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x172d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x172e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x172f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1730` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1731` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1732` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1733` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1734` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1735` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1736` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1737` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1738` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1739` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x173f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1747` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1748` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1749` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x174a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x174b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x174c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x174d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x174e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x174f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1750` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1751` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1752` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1753` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1754` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1756` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1757` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1758` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1759` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x175f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1760` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1761` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1762` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1763` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1764` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1765` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1766` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1767` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1768` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1769` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x176f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1770` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1771` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1772` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x182f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1830` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1831` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1832` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1833` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1834` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1835` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1836` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1837` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1838` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1839` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1840` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1842` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1843` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1844` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1845` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1846` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1848` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1854` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1856` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1857` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1858` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1859` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1860` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1861` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1862` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1863` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1864` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1865` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1866` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1867` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1868` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1870` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1871` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1873` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1874` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1875` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1876` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1877` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1880` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1881` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1882` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1883` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1885` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1886` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1887` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1888` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1889` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1890` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1893` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1894` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1895` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1896` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x19c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x19e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a09` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1a0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1a2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1a50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a72` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1a73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b67` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1b68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b79` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1b7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1b8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1ce9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ced` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cfa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cfc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cfd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cfe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d35` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d37` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d49` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d51` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d67` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d74` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x1d75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e74` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e75` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e76` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e77` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e78` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e79` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e7f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e80` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e81` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e82` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e83` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e84` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e85` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e86` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e87` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e88` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e8d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e92` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e97` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e9c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e9d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e9e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1e9f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ea9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eaa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eb9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ebb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ebc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ebd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ebe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ebf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ec9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ece` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ed3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ed8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ed9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eda` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1edb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1edc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1edd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ede` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1edf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ee7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1eec` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ef1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ef6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1efb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f00` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f01` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f02` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f03` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f04` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f05` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f06` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f07` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f08` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f09` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f0f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f10` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f11` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f12` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f13` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f14` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f15` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f16` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f17` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f18` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f19` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f1e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f23` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f28` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f2d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f32` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f33` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f34` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f35` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f36` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f37` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f38` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f39` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f3f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f40` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f41` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f42` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f43` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f44` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f45` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f46` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f47` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f48` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f49` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f4f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f50` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f51` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f52` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f53` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f54` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f55` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f56` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f57` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f58` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f59` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f5f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f60` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f61` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f62` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f63` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f64` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f65` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f66` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f67` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f68` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f69` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f6f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f70` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f71` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f72` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f73` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f74` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f75` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f76` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f77` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f78` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f79` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f7a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f7b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f7c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f82` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f83` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f84` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f85` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1f86` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fa9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1faa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1faf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fb9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fbb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fbc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fbd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fbe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fbf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fc9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fca` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fcb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fcc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fcd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fcf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fd9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fda` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fdb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fdc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fe1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fe6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1feb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ff0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ff5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ffa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ffb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ffc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ffd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ffe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1fff` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2000` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2001` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2002` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2003` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2068` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2069` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x206f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2070` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2071` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2072` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2073` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2074` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2075` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2076` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2077` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2078` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2079` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x207a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x207b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x207c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2081` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2086` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x208b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2090` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2091` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2092` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2093` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2094` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2095` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2096` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2097` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2098` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2099` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x209f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20a9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20aa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20af` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20b8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20bd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20c2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20c7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20cc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20cd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20cf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20d9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20da` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20db` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20e0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20e5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ea` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ef` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20f9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20fa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20fb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20fc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20fd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20fe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x20ff` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2100` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2101` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2102` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2103` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2104` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2105` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2106` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2107` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2108` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2109` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x210a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x210b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x210c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x210d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2112` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2117` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x211c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2121` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2126` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2127` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2128` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2129` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x212f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2130` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2131` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2132` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2133` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2134` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2135` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2136` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2137` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2138` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2139` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x213f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2140` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2141` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2142` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2143` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2144` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2145` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2146` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2147` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2148` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2149` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x214f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2150` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2151` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2152` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2153` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2154` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2155` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2156` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2157` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2158` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2159` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x215f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2160` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2161` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2162` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2163` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2164` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2165` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2166` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2167` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2168` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2169` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x216f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2170` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2176` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2177` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2178` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2179` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x217a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2194` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2195` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2196` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2197` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2198` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2199` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x219f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21a9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21aa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21af` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21b9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21bb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21bc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21bd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21be` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21bf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21c9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ca` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21cb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21cc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21cd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21cf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ee` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21ef` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x21f7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2258` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2259` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x225a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x225b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x225d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x225e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x225f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2263` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2264` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2265` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2266` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2269` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x226a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x226b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x226c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x226f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2270` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2271` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2272` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2273` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2275` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2276` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2277` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2278` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2279` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x227b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x227c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x227d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x227e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x227f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2281` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2282` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2283` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2284` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2285` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2287` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2288` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2289` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x228a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x228b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x228d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x228e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x228f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2290` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2293` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2294` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2295` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2296` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2299` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x229a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x229b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x229f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22a8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ac` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ae` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22b9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22bd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22be` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22bf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22c3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22c4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22c5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22c9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22cf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22d8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22db` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22dc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22de` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22e9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ed` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ee` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22f3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22f4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22f9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22fa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x22ff` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2300` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2301` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2302` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2305` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2306` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2307` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x230b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x230c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x230d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2311` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2312` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2313` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2317` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2318` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2319` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x231d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x231e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x231f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2323` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2324` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2325` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2329` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x232a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x232b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x232f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2330` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2335` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2336` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x233b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x233c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x233d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2341` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2342` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2343` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2347` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2348` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x234d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x234e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2353` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2354` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2359` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x235a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x235f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x2360` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x24ff` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2500` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2501` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2502` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2503` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2504` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2505` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2506` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2507` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2508` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2509` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2513` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2514` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2515` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2516` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2517` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2518` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2519` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x251f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2520` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2521` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2522` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2523` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2524` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2525` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2526` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2527` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2528` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2529` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x252f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2530` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2531` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2532` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2533` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2534` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2535` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2536` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2537` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2538` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2539` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x253a` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x253b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x253c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x253d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x253e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x253f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2540` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2541` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2542` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2543` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2544` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2545` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2546` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2547` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2548` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2549` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x254f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2550` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2551` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2552` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2553` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2554` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2555` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2556` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2557` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2558` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2559` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x255a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x255b` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x255c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x255d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x255e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x255f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2560` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2561` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2562` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2563` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2564` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2565` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2566` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2567` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2568` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2569` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x256a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x256b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x256c` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x256d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x256e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x256f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2570` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2571` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2572` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2573` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2574` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2575` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2576` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2577` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2578` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2579` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x257a` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x257b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x257c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x257d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x257e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x257f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2580` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2581` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2582` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2583` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2584` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2585` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2586` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2587` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2588` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2589` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x258f` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2590` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2591` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2592` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2593` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2594` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2595` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2596` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2597` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2598` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2599` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x259a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x259b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x259c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x259d` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x259e` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x259f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a3` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x25a4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25a9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25aa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25ab` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x25ac` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25ad` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25ae` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25af` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b5` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x25b6` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x25b7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25b9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25ba` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25bb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25bc` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x25bd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25be` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x25bf` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26f9` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x26fa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26fb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26fc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26fd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2707` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2708` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2709` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x270f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2710` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2711` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2712` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2713` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2714` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2715` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2716` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2717` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2718` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2719` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x271f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2720` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2721` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2722` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2723` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2724` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2725` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2726` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2727` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2728` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2729` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x272f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2730` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2731` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2732` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2733` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2734` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2735` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2736` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2737` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2738` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2739` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x273f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2740` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2741` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2742` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2743` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2744` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2745` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2746` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2747` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2748` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2749` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x274f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2750` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2751` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2752` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2753` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2754` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2755` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2756` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2757` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2758` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2759` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x275f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2760` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2761` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2762` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2763` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2764` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2765` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2766` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2767` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2768` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2769` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x276f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2770` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2771` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2772` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2773` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2774` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2775` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2776` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2777` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2778` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2779` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x277a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x277b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x277c` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x277d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x277e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x277f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2780` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2781` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2782` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2783` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2784` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2785` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2786` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2787` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2788` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2789` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x278f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2790` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2791` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2792` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2793` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2794` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2795` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2796` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2797` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2798` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2799` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x279f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27a9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27aa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27ab` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27ac` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27ad` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27ae` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27af` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27b0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27b1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27b2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x27b3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28e7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28e8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28e9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ea` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28eb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ec` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ed` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ee` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ef` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28f0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28fb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28fc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28fd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28fe` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x28ff` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2900` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2901` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2902` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2903` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2904` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2905` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2906` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2907` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2908` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2909` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x290f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2910` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2911` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2912` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2913` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2914` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2915` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2916` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2917` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2918` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2919` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x291f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2920` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2921` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2922` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2923` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2924` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2925` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2926` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2927` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2928` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2929` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x292f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2930` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2931` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2932` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2933` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2934` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2935` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2936` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x2937` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2938` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2939` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x293f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2940` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2941` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2942` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2943` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2944` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2945` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2946` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2947` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2948` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2949` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x294f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2950` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2951` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2952` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2953` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2954` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2955` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2956` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2957` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2958` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2959` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x295a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x295b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x295c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x295d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x295e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x295f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2960` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2961` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2962` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2963` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2964` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2965` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2966` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2967` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2968` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2969` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x296f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2970` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2971` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2972` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2973` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2974` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2975` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2976` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2977` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2978` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2979` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x297a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x297b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x297c` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x297d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x297e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x297f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2980` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2981` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2982` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2983` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2984` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2985` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2986` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2987` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2988` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2989` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x298f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2990` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2991` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2992` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2993` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2994` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2995` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2996` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2997` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2998` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2999` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x299f` | — | med | auto-shape | string-table (written by EPINIT) |
| `0x29a0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x29a7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2a8c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a8d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a8e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a8f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a90` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a91` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a93` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a94` | — | med | auto-shape | string-table (written by FIELD) |
| `0x2a95` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a96` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a97` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a98` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a99` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a9a` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x2a9d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a9e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2a9f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa0` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa1` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa2` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa3` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa4` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa5` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2aa6` | — | med | auto-shape | string-table (written by INIT2) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x2` | window_closing | high | investigation | 0 while a menu or a question slides in, 1 while it slides out: the caller sets it for MENUMOVE, BUNKIMOVE and SBUNKIMOVE. Set by BUNKI@0x5a0, MENU@0x46, MES@0x3ec, SBUNKI@0x4d3; read by BUNKIMOVE@0x15e, MENUMOVE@0x32, SBUNKIMOVE@0xc9. |
| `0x3` | options_initialized | high | investigation | 1 once the options were stored in the shared profile: SYSTEM3 writes their defaults on the first run and reads them back on every other. Set by CALLBACK_LOAD@0x253, EUSHULLY@0x0, SYSTEM3@0x7f; read by CALLBACK_LOAD@0x256, EUSHULLY@0x3, SYSTEM3@0x82. |
| `0x20d` | save_questions_shown | med | investigation | 1 makes SAVE ask before it saves over, loads or deletes. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xe18, SYSTEM3@0x98; read by CONFIG@0xe1d, SAVE@0x704, SYSTEM3@0xf0. |
| `0x23b` | scene_portrait_center_shown | high | investigation | Not 0 while a portrait stands in the center. Set by DEVILMES@0xbb7, EUSHULLY@0x412, FITEMMES@0xbc7, FROOMMES@0xdb2 and 164 more scripts; read by BUNKI@0xb9b, CALLBACK_LOAD@0x3ef, CALLBACK_TEXT@0x145, CONFIG@0x3690 and 192 more scripts. |
| `0x23c` | scene_portrait_left_shown | high | investigation | Not 0 while a portrait stands at the left. Set by DEVILMES@0x600e, EUSHULLY@0x41f, FITEMMES@0x7689, FROOMMES@0x7874 and 163 more scripts; read by BUNKI@0xb59, CALLBACK_LOAD@0x3ad, CALLBACK_TEXT@0x103, CONFIG@0x364e and 192 more scripts. |
| `0x23d` | scene_portrait_right_shown | high | investigation | Not 0 while a portrait stands at the right. Set by DEVILMES@0x601b, EUSHULLY@0x42c, FITEMMES@0x7696, FROOMMES@0x7881 and 168 more scripts; read by BUNKI@0xb7a, CALLBACK_LOAD@0x3ce, CALLBACK_TEXT@0x124, CONFIG@0x366f and 192 more scripts. |
| `0x23e` | scene_background_shown | med | investigation | 1 while a background picture stands on surface 5 over the frame picture. Set by ADVNOVELSYS@0x112, DEVILMES@0x5ff4, EUSHULLY@0x400, FITEMMES@0x766f and 178 more scripts; read by BUNKI@0xb1e, CALLBACK_LOAD@0x372, CALLBACK_TEXT@0xc8, CONFIG@0x3613 and 191 more scripts. |
| `0x240` | scene_top_picture_shown | med | investigation | Not 0 while a picture stands on surface 10. Set by DEVILMES@0x6028, EUSHULLY@0x439, FITEMMES@0x76a3, FROOMMES@0x788e and 163 more scripts; read by BUNKI@0xbbc, CALLBACK_LOAD@0x410, CALLBACK_TEXT@0x166, CONFIG@0x36b1 and 191 more scripts. |
| `0x242` | message_window_shown | high | investigation | 1 while the message window is on the screen: a redraw draws it too. Set by BUNKI@0xaa8, DEVILMES@0x77c, EUSHULLY@0x45f, FIELD@0x4a6b and 208 more scripts; read by BUNKI@0x46, CALLBACK_LOAD@0x42a, CALLBACK_TEXT@0x42, CONFIG@0x36cb and 217 more scripts. |
| `0x243` | window_side_buttons_shown | high | investigation | 1 shows the buttons at the message window's sides and lets them be pressed. An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0x266, CONFIG@0xe63, SYSTEM3@0x89; read by BUNKI@0xc20, CALLBACK_LOAD@0x474, CALLBACK_TEXT@0x1ca, CONFIG@0xe6d and 213 more scripts. |
| `0x244` | window_frame_shown | high | investigation | 1 draws the message window's frame. CONFIG sets it with window_side_buttons_shown. Set by CALLBACK_LOAD@0x269, CONFIG@0xe68, SYSTEM3@0x8c; read by BUNKI@0xbff, CALLBACK_LOAD@0x453, CALLBACK_TEXT@0x1a9, CONFIG@0xe70 and 192 more scripts. |
| `0x246` | effects_skipped | high | investigation | 1 shows pictures and menus at once instead of fading or sliding them. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xc84, SYSTEM3@0x9e; read by CONFIG@0xc89, DEVILMES@0xc33, EUSHULLY@0x4a0, FIELDMV@0x4c and 214 more scripts. |
| `0x249` | message_skip_on | high | investigation | Whether messages are being skipped, as op get-message-skip-enabled gives it to the window's button. Set by ADVNOVELSYS@0xec, DEVILMES@0x302, FITEMMES@0x302, FROOMMES@0x302 and 166 more scripts; read by DEVILMES@0x2f8, FITEMMES@0x2f8, FROOMMES@0x2f8, GOODBYMES@0x2f8 and 161 more scripts. |
| `0x24a` | cursor_nudge | med | investigation | 0 and 1 in turn: a window button moves the cursor one dot up or down with it, so that the engine sees the pointer move. Set by ADVNOVELSYS@0xf1, DEVILMES@0x240, FITEMMES@0x240, FROOMMES@0x240 and 166 more scripts; read by DEVILMES@0x21f, FITEMMES@0x21f, FROOMMES@0x21f, GOODBYMES@0x21f and 161 more scripts. |
| `0x24d` | window_left_button_lit | high | investigation | 1 while the cursor is on the button at the message window's left side. Set by ADVNOVELSYS@0xf6, DEVILMES@0x1b1, FITEMMES@0x1b1, FROOMMES@0x1b1 and 166 more scripts; read by BUNKI@0xc35, CALLBACK_LOAD@0x489, CALLBACK_TEXT@0x1df, CONFIG@0x372a and 191 more scripts. |
| `0x24e` | window_right_button_lit | high | investigation | 1 while the cursor is on the button at its right side, which turns the skipping of messages on and off. Set by ADVNOVELSYS@0xfb, DEVILMES@0x293, FITEMMES@0x293, FROOMMES@0x293 and 166 more scripts; read by BUNKI@0xc5d, CALLBACK_LOAD@0x4b1, CALLBACK_TEXT@0x207, CONFIG@0x3752 and 191 more scripts. |
| `0x24f` | window_lower_button_1_lit | med | investigation | 1 while the cursor is on the first of the two small buttons under the right one, which goes one message back. Set by ADVNOVELSYS@0x100, DEVILMES@0x379, FITEMMES@0x379, FROOMMES@0x379 and 166 more scripts; read by BUNKI@0xcb4, CALLBACK_LOAD@0x508, CALLBACK_TEXT@0x25e, CONFIG@0x37a9 and 191 more scripts. |
| `0x250` | window_lower_button_2_lit | med | investigation | 1 while the cursor is on the second of them, which goes one message on. Set by ADVNOVELSYS@0x105, DEVILMES@0x437, FITEMMES@0x437, FROOMMES@0x437 and 166 more scripts; read by BUNKI@0xcd5, CALLBACK_LOAD@0x529, CALLBACK_TEXT@0x27f, CONFIG@0x37ca and 191 more scripts. |
| `0x251` | hover_text_view | low | investigation | 1 while the cursor is on a scene's button; nothing reads it. Set by ADVNOVELSYS@0x10a, DEVILMES@0x55f, FITEMMES@0x55f, FROOMMES@0x55f and 166 more scripts. |
| `0x252` | hover_menu | low | investigation | 1 while the cursor is on a scene's other button; nothing reads it. Set by DEVILMES@0x6e7, FITEMMES@0x6e7, FROOMMES@0x6e7, GOODBYMES@0x6e7 and 182 more scripts. |
| `0x69f` | place_chooser_on | med | investigation | 1 while a place goes on offering its choices. SYSTEM3 sets it as it starts a scene; the scene's loop then asks each entry whether it is offered and lets the player choose. Set by ALLMAP@0xd20, INROAD@0xa6f, SCTMP@0x841, SYSTEM3@0x2e9 and 58 more scripts; read by SCTMP@0x827, SC000@0x827, SC001@0x827, SC050@0x827 and 53 more scripts. |
| `0x6d2` | place_entry_asking | med | investigation | 1 while the world map calls a place's script only to learn whether something is offered there: the entry then says so and returns. 0 when it runs. Set by ALLMAP@0x1eae; read by SCTMP@0x7ff, SC000@0x7ff, SC001@0x7ff, SC050@0x7ff and 53 more scripts. |
| `0x705` | scene_keep_voice | med | investigation | 1 keeps the voice playing when the next page comes; a page that finds 0 stops it. Set by CONFIG@0x2d82, DEVILMES@0xba9, EUSHULLY@0x485, FITEMMES@0xbb9 and 184 more scripts; read by CONFIG@0x2d73, DEVILMES@0xb9a, EUSHULLY@0x476, FITEMMES@0xbaa and 184 more scripts. |
| `0x751` | portrait_animation_on | med | investigation | 1 while the interval interrupt that moves the portraits is on: every portrait_animation_interval it runs FANIME, which SYSTEM3 keeps in script slot 0x1f (@0x1bf). A script that changes the screen or asks a question stops it (op 0xd9) and starts it again after. Set by DEVILMES@0xb0c, FITEMMES@0xb1c, FROOMMES@0xd07, GOODBYMES@0xb95 and 27 more scripts; read by ALLMAP@0x21a0, DEVILMES@0x716, EUSHULLY@0x46e, EXPUP@0x1 and 182 more scripts. |
| `0x753` | portrait_center_eyes_move | med | investigation | 1 lets the center portrait blink: a scene sets it once the picture has eyes to move. Set by CALLBACK_LOAD@0x2e4, DEVILMES@0xbbc, EUSHULLY@0x417, FITEMMES@0xbcc and 170 more scripts; read by FANIME@0x26. |
| `0x754` | portrait_left_eyes_move | med | investigation | 1 lets the left portrait blink: a scene sets it once the picture has eyes to move. Set by CALLBACK_LOAD@0x2e9, DEVILMES@0xc5c, EUSHULLY@0x424, FITEMMES@0xc6c and 170 more scripts; read by FANIME@0x156. |
| `0x755` | portrait_right_eyes_move | med | investigation | 1 lets the right portrait blink: a scene sets it once the picture has eyes to move. Set by CALLBACK_LOAD@0x2ee, DEVILMES@0xc61, EUSHULLY@0x431, FITEMMES@0xc71 and 174 more scripts; read by FANIME@0x286. |
| `0x756` | portrait_center_mouth_moves | med | investigation | 1 moves the center portrait's mouth while the voice plays; FANIME clears it at the voice's end. Set by DEVILMES@0xf01, FANIME@0x112, FITEMMES@0xf16, FROOMMES@0x1101 and 71 more scripts; read by FANIME@0xb2. |
| `0x757` | portrait_left_mouth_moves | med | investigation | 1 moves the left portrait's mouth while the voice plays; FANIME clears it at the voice's end. Set by DEVILMES@0xf06, FANIME@0x242, FITEMMES@0xf1b, FROOMMES@0x1106 and 71 more scripts; read by FANIME@0x1e2. |
| `0x758` | portrait_right_mouth_moves | med | investigation | 1 moves the right portrait's mouth while the voice plays; FANIME clears it at the voice's end. Set by DEVILMES@0xf0b, FANIME@0x372, FITEMMES@0xf20, FROOMMES@0x110b and 71 more scripts; read by FANIME@0x312. |
| `0x17213` | battle_animations_shown | med | investigation | 1 plays the battle's own screen: cell 0 when the player's side attacks, 1 when the enemies do (battle_side). At 0 the blow is shown on the map. DRAWBTLS turns them over and CONFIG sets them; kept in the shared profile. Set by CONFIG@0xcb6, DRAWBTLS@0x6, SYSTEM3@0xbf; read by CONFIG@0xcbb, DRAWBTLS@0x520, SYSTEM3@0x14b, FIELD@0x6637. |
| `0x1ca2b` | field_restart_kept | high | investigation | 1 while slot 200 holds the field as it was before the sortie: FIELD writes that save as it opens, the formation page offers to go back to it, and STAGECLEAR deletes it. Set by FIELD@0x1c9, STAGECLEAR@0x232, STANDBY@0x7a; read by FIELD@0x1b6, STANDBY@0x7f, STANDBY1@0x8, STANDBY2@0x14 and 1 more script. |
| `0x1ca2c` | in_field | med | investigation | 1 while a field is in play: scripts the scenes use too ask for it. Set by TITLE@0x765, MP02EV@0x28d, MPEV00@0x4a, MPEV01@0x3c and 116 more scripts; read by ADDSP@0x62, ADVNOVELSYS@0xad, BACKCHPSUB@0x0, FIELD@0x8fa6 and 23 more scripts. |
| `0x1cbbd` | play_extra_flags | med | investigation | What the player took along for this play: cell 0 doubles one value of every enemy drawn by chance (SETENPSUB@0x884), cell 1 brings character 79 along. CONFIG sets them for a new game after the ending. Set by CONFIG@0x25ef, TITLE@0x94e, SC000@0xcc274, SC160@0xe4fd and 2 more scripts; read by SETENPSUB@0x87b, GOODBYMES@0x8dc, CONFIG@0x0, SC000@0xcc500 and 3 more scripts. |
| `0x1e977` | menu_entries_enabled | high | investigation | Which entries of the menu (MENU) can be used now; each mode copies its own set. Set by ADVNOVELSYS@0xb4, ALLMAP@0x140, DEVILMES@0x837, FIELD@0x11f and 15 more scripts; read by MENU@0x5e3, DEVILMES@0x821, FITEMMES@0x862, FROOMMES@0x82d and 9 more scripts. |
| `0x21b14` | novel_picture_shown | high | investigation | 1 while the place shows its picture. Set by ADVNOVELSYS@0x128, NCALLBACK_LOAD@0xab, NSYSTEM3@0x2ee, SC0000@0x45a and 18 more scripts; read by SN881@0x5ae, SN881_0@0x590, NCALLBACK_LOAD@0x148, NCALLBACK_TEXT@0x4f and 19 more scripts. |
| `0x21b22` | novel_picture_shown_kept | med | investigation | The twelve places' novel_picture_shown as a scene left them, which NCALLBACK_LOAD puts back after a load. Set by SN881@0x5ae, SN881_0@0x590, SC0000@0x687, SC0001@0x687 and 17 more scripts; read by NCALLBACK_LOAD@0xab. |
| `0x21cd8` | novel_page_ran | low | investigation | 1 once NSYSTEM3 has run a page, so that the next one starts from a clean screen. Set by NSYSTEM3@0xd1; read by NSYSTEM3@0x197. |
| `0x21d43` | nation_shown_flags | low | investigation | Which of the nations SAVE names in a slot's line (nation_names). Set by CONFIG@0x2521, SC000@0x2522, SC190@0xb67, SC220@0xcde and 7 more scripts; read by SAVE@0x139d. |
| `0x21d51` | rite_scenes_short | med | investigation | 1 when the player turned the long form of the rite's scenes off in RITE. Set by RITE@0xdb7; read by RITE@0xdb7, SC650@0x1169. |
| `0x21db7` | demon_came | med | investigation | 1 once the demon of this field came, so that it comes only once. Set by FIELD@0x2e6, NEXTROUND@0x328; read by NEXTROUND@0x2ec. |
| `0x2234a` | in_formation_page | med | investigation | 1 while the formation page (STANDBY) is open, so that a load opens it again. Set by FIELD@0x845; read by FIELD@0x7ad. |
| `0x2234c` | scene_picture_scrolled | med | investigation | 1 once SCROLL has moved a picture taller than the screen: from then on hiding the message window runs HIDEWIN, where the player looks up and down the picture. Set by DEVILMES@0x5ff9, EUSHULLY@0x455, FITEMMES@0x7674, FROOMMES@0x785f and 165 more scripts; read by DEVILMES@0x79e, FITEMMES@0x79e, FROOMMES@0x79e, GOODBYMES@0x79e and 161 more scripts. |
| `0x22370` | scene_keys_off | low | investigation | Not 0 leaves out the hotspot and its key that a scene registers for the menu. Set by INFOMES@0x0, TITLE@0xb8b and 1 more script; read by DEVILMES@0xd9, FITEMMES@0xd9, FROOMMES@0xd9, GOODBYMES@0xd9 and 161 more scripts. |
| `0x22377` | field_leave_request | high | investigation | 1 makes FIELD end, for the scene or the world map in system_mode. Set by FIELD@0xa7e, MP02EV@0x155, MPEV00@0x64, MPEV01@0x56 and 67 more scripts; read by FIELD@0xa3b, MENU@0xe49. |
| `0x2237c` | map_event_refused | high | investigation | An event sets it to say that nothing happened: FIELD then does not mark it as done and the unit goes on. Set by FIELD@0x4a70, MPEV05@0x3e6, MPEV16@0x474, MPEV18@0x50 and 4 more scripts; read by FIELD@0x4a1f. |
| `0x22380` | menu_opening | low | investigation | 1 while MENU's wheel opens. Set by MENU@0x41; read by MENU@0xe42. |
| `0x22381` | map_changes_pending | high | investigation | 1 once a script wrote map_terrain_changes, map_object_changes or map_unit_changes, so that FIELD runs APFIELD. Set by APFIELD@0x2fa, FIELD@0x90ae, FROOMMES@0x88a, RTA051@0x10 and 103 more scripts; read by FIELD@0x4a75. |
| `0x22385` | field_callbacks_lost | high | investigation | 1 after a script that took the mouse and the pad for itself: FIELD registers its own again. Set by BTL3@0x842, BUNKI@0xaad, DEVILMES@0x603b, FIELD@0xa01 and 13 more scripts; read by FIELD@0x9fa. |
| `0x22390` | enemy_turn_cut | low | investigation | 1 ends the turn of the unit in turn_order's first cell unplayed: map 16's event brings units while the enemies move. Set by FIELD@0x547a, MP16SUB@0x11c, MPEV16@0x46c; read by FIELD@0x53eb. |
| `0x22393` | unit_lost | med | investigation | 1 once a unit left the field in what just happened, so that FIELD goes on with the next turn. Set by FIELD@0x68be, MP02EV@0x292, MPEV00@0x4f, MPEV01@0x41 and 67 more scripts; read by FIELD@0x9179. |
| `0x22398` | enemies_unwounded | low | investigation | 1 while FIELD builds the enemies again for another difficulty. Set by FIELD@0x87c; read by SETENPSUB@0xb40. |
| `0x238f3` | travel_unseen | low | investigation | 1 makes ALLMAPMV go there without showing the way. Set by SC000@0x11e9a, SC001@0x893; read by ALLMAPMV@0x746. |
| `0x238f4` | world_map_view_kept | med | investigation | 1 makes ALLMAP open where it was left (world_map_view_x and world_map_view_y). Set by ALLMAP@0x3a1, RITE@0x1d8f; read by ALLMAP@0x393. |
| `0x23a26` | status_of_unit | med | investigation | 1 draws the unit on the field (work_unit), 0 the character (work_character). Set by CHSTATUS@0x25, FIELD@0x70da, SHOPF@0x39, STANDBY2@0x94 and 1 more script; read by DRAWCHS@0x1830. |
| `0x3bb22` | scene_started | low | investigation | 0 has a scene start at the label of scene_start_label; the scene's own first page sets it. Set by SCTMP@0x87e, TITLE@0x4a5, SC000@0x87e, SC001@0x87e and 54 more scripts; read by SCTMP@0x816, SC000@0x816, SC001@0x816, SC050@0x816 and 53 more scripts. |
