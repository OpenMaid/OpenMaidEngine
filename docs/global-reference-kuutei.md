<!-- DO NOT EDIT -- generated from vm-map/globals-kuutei.toml by tools/globals_build.py --build -->
# Global Variable Reference — kuutei (generated)

4482 globals (534 curated, 3948 auto shape-inferred). Source of truth: `vm-map/globals-kuutei.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### card[1000]

Built by: `boot`.

CDINIT's records keyed by card id: 1 to 81 the crew, 101 to 122 monsters that serve as crew, 151 to 199 attacks only enemies have, 201 to 206 the ships' basic weapons, 301 to 428 battle cards, 451 to 480 the combination attacks, 501 to 616 event cards, 901 to 952 important cards. card_types says which fields count.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | card_names | `GS 0x36c` | `string[1000]` | |
| rank_names | card_rank_names | `GS 0x754` | `string[1000][6]` | |
| texts | card_texts | `GS 0x1ec4` | `string[1000][10]` | |
| number | card_numbers | `0x27cff` | `int[1000]` | |
| picture | card_pictures | `0x280e7` | `int[1000]` | |
| type | card_types | `0x284cf` | `int[1000]` | |
| tradable | card_tradable | `0x28c9f` | `int[1000]` | |
| rarity | card_rarities | `0x29087` | `int[1000]` | |
| abilities | crew_abilities | `0x2946f` | `int[1000][6]` | `ability` (0 names record 0) |
| ability_chances | crew_ability_chances | `0x2abdf` | `int[1000][6]` | |
| attack_percents | crew_attack_percents | `0x2c34f` | `int[1000][6]` | |
| hit_bonuses | crew_hit_bonuses | `0x2dabf` | `int[1000][6]` | |
| kind | card_kinds | `0x32cc7` | `int[1000]` | |
| act_again | card_act_again_flags | `0x330af` | `int[1000]` | |
| power | card_powers | `0x33497` | `int[1000]` | |
| shots | card_shots | `0x3387f` | `int[1000]` | |
| hit | card_hits | `0x33c67` | `int[1000]` | |
| critical | card_criticals | `0x3404f` | `int[1000]` | |
| speed | card_speeds | `0x34437` | `int[1000]` | |
| defense_up | card_defenses_up | `0x3481f` | `int[1000]` | |
| defense_level | card_defenses_level | `0x34c07` | `int[1000]` | |
| defense_down | card_defenses_down | `0x34fef` | `int[1000]` | |
| durability | card_durabilities | `0x353d7` | `int[1000]` | |
| repair | card_repairs | `0x357bf` | `int[1000]` | |
| duration | card_durations | `0x35ba7` | `int[1000]` | |
| battle_effect | card_battle_effects | `0x35f8f` | `int[1000]` | |
| battle_effect_kind | card_battle_effect_kinds | `0x36377` | `int[1000]` | |
| battle_effect_value | card_battle_effect_values | `0x3675f` | `int[1000]` | |
| sound | card_sounds | `0x36b47` | `int[1000]` | |
| price | card_prices | `0x36f2f` | `int[1000]` | |
| sell_price | card_sell_prices | `0x37317` | `int[1000]` | |

### ability[1000]

Built by: `boot`.

SPINIT's 34 abilities (特殊能力) keyed by id. A crew card names one for each rank (card.abilities); what it does is in CALCBTL, SETMAPSP and FIELD.

| field | global | address | type |
|---|---|---|---|
| name | ability_names | `GS 0x45d4` | `string[1000]` |
| kind | ability_kinds | `0x3773b` | `int[1000]` |

### combo[50]

Built by: `boot`.

SPINIT's 30 combination attacks (合体攻撃), 1 to 30.

| field | global | address | type | refers to |
|---|---|---|---|---|
| crew | combo_crew | `0x37b23` | `int[50][5]` | `card` (0 names record 0) |
| max_hp_percent | combo_max_hp_percents | `0x37c1d` | `int[50]` | |
| card | combo_cards | `0x37c4f` | `int[50]` | `card` (0 names record 0) |
| effect | combo_effects | `0x37c81` | `int[50]` | |
| pictures | combo_pictures | `0x37cb3` | `int[50][4]` | |
| name_picture | combo_name_pictures | `0x37d7b` | `int[50]` | |

### ship_type[500]

Built by: `boot`.

EBINIT's ships keyed by id (0 to 54), 0 to 3 the captains' own. SETENP makes a ship in play from one: each value is the sum of its steps up to the ship's level.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | ship_type_names | `GS 0x178` | `string[500]` | |
| picture | ship_type_pictures | `0xc81b` | `int[500]` | |
| battle_pictures | ship_type_battle_pictures | `0xca0f` | `int[500][2]` | |
| portraits | ship_type_portraits | `0xcdf7` | `int[500][3]` | |
| faction | ship_type_factions | `0xd3d3` | `int[500]` | |
| crew_slots | ship_type_crew_slots | `0xd5c7` | `int[500]` | |
| battle_slots | ship_type_battle_slots | `0xd7bb` | `int[500]` | |
| event_slots | ship_type_event_slots | `0xd9af` | `int[500]` | |
| ex | ship_type_ex | `0xdba3` | `int[500]` | |
| default_card | ship_type_default_cards | `0xdd97` | `int[500]` | `card` (0 names record 0) |
| repair_cost | ship_type_repair_costs | `0xdf8b` | `int[500]` | |
| hp | ship_type_hp_steps | `0xe17f` | `int[500][21]` | |
| attack_up | ship_type_attack_up_steps | `0x10a83` | `int[500][21]` | |
| attack_level | ship_type_attack_level_steps | `0x13387` | `int[500][21]` | |
| attack_down | ship_type_attack_down_steps | `0x15c8b` | `int[500][21]` | |
| evasion | ship_type_evasion_steps | `0x1858f` | `int[500][21]` | |
| thrust | ship_type_thrust_steps | `0x1ae93` | `int[500][21]` | |
| armor_up | ship_type_armor_up_steps | `0x1d797` | `int[500][21]` | |
| armor_level | ship_type_armor_level_steps | `0x2009b` | `int[500][21]` | |
| armor_down | ship_type_armor_down_steps | `0x2299f` | `int[500][21]` | |
| protection | ship_type_protection_steps | `0x252a3` | `int[500][21]` | |

### routine[200]

Built by: `boot`.

RTINIT's routines keyed by id: ten steps on the map and ten in a battle. A step is a kind of action (the number of its script, RTN_M... or RTN_B...), the chance that it is tried and three numbers for it.

| field | global | address | type |
|---|---|---|---|
| map_actions | routine_map_actions | `0x39395` | `int[200][10]` |
| map_chances | routine_map_chances | `0x39b65` | `int[200][10]` |
| map_values_a | routine_map_values_a | `0x3a335` | `int[200][10]` |
| map_values_b | routine_map_values_b | `0x3ab05` | `int[200][10]` |
| map_values_c | routine_map_values_c | `0x3b2d5` | `int[200][10]` |
| battle_actions | routine_battle_actions | `0x3baa5` | `int[200][10]` |
| battle_chances | routine_battle_chances | `0x3c275` | `int[200][10]` |
| battle_values_a | routine_battle_values_a | `0x3ca45` | `int[200][10]` |
| battle_values_b | routine_battle_values_b | `0x3d215` | `int[200][10]` |
| battle_values_c | routine_battle_values_c | `0x3d9e5` | `int[200][10]` |

### place[50]

Built by: `boot`.

AMINIT's places of the world map, 1 to 25. The states and what is offered there are the play's.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | place_names | `GS 0x146` | `string[50]` | |
| scene | place_scene_script_ids | `0xb5ef` | `int[50]` | |
| up | place_up_neighbors | `0xb621` | `int[50]` | `place` (0 names record 0) |
| down | place_down_neighbors | `0xb653` | `int[50]` | `place` (0 names record 0) |
| left | place_left_neighbors | `0xb685` | `int[50]` | `place` (0 names record 0) |
| right | place_right_neighbors | `0xb6b7` | `int[50]` | `place` (0 names record 0) |
| picture_x | place_picture_x | `0xb6e9` | `int[50]` | |
| picture_y | place_picture_y | `0xb71b` | `int[50]` | |
| x | place_x | `0xb74d` | `int[50]` | |
| y | place_y | `0xb77f` | `int[50]` | |
| width | place_width | `0xb7b1` | `int[50]` | |
| height | place_height | `0xb7e3` | `int[50]` | |
| outline_x | place_outline_x | `0xb815` | `int[50][40]` | |
| outline_y | place_outline_y | `0xbfe5` | `int[50][40]` | |
| outline_count | place_outline_counts | `0xc7b5` | `int[50]` | |

### effect[1000]

Built by: `boot`.

EFINIT's effects on the map keyed by id: most have the id of the card that plays them, the first ones are the map's own.

| field | global | address | type |
|---|---|---|---|
| picture | effect_pictures | `0x37dae` | `int[1000]` |
| motion | effect_motions | `0x38196` | `int[1000]` |
| strength | effect_strengths | `0x3857e` | `int[1000]` |
| frame_time | effect_frame_times | `0x38966` | `int[1000]` |
| sound | effect_sounds | `0x38d4e` | `int[1000]` |

### captain_start[4]

Built by: `boot`.

EBINIT's list of what each captain begins with. Only other_cards is read, by GAMESTART. The cards and the crew a new game has are CHINIT's own, in captain, so change those at kuutei.start.written.

| field | global | address | type | refers to |
|---|---|---|---|---|
| crew | start_crew | `0x27ba7` | `int[4][11]` | `card` (0 names record 0) |
| battle_cards | start_battle_cards | `0x27bd3` | `int[4][30]` | `card` (0 names record 0) |
| event_cards | start_event_cards | `0x27c4b` | `int[4][30]` | `card` (0 names record 0) |
| other_cards | start_other_cards | `0x27cc3` | `int[4][10]` | `card` (0 names record 0) |
| crew_order | start_crew_order | `0x27ceb` | `int[4][5]` | |

### captain[4]

Built by: `play`.

What a save keeps of the four captains. CHINIT writes their start; the maps, the dock, the shops and the storage change it.

| field | global | address | type | refers to |
|---|---|---|---|---|
| crew_slots | captain_crew_slots | `0x3c6b` | `int[4]` | |
| battle_slots | captain_battle_slots | `0x3c6f` | `int[4]` | |
| event_slots | captain_event_slots | `0x3c73` | `int[4]` | |
| level | captain_level | `0x3c77` | `int[4]` | |
| ex | captain_ex | `0x3c7b` | `int[4]` | |
| default_card | captain_default_card | `0x3c7f` | `int[4]` | `card` (0 names record 0) |
| hp | captain_hp | `0x3c83` | `int[4]` | |
| attack_up | captain_attack_up | `0x3c87` | `int[4]` | |
| attack_level | captain_attack_level | `0x3c8b` | `int[4]` | |
| attack_down | captain_attack_down | `0x3c8f` | `int[4]` | |
| evasion | captain_evasion | `0x3c93` | `int[4]` | |
| thrust | captain_thrust | `0x3c97` | `int[4]` | |
| armor_up | captain_armor_up | `0x3c9b` | `int[4]` | |
| armor_level | captain_armor_level | `0x3c9f` | `int[4]` | |
| armor_down | captain_armor_down | `0x3ca3` | `int[4]` | |
| protection | captain_protection | `0x3ca7` | `int[4]` | |
| upgrade_costs | captain_upgrade_costs | `0x3cab` | `int[4][11]` | |
| crew | captain_crew | `0x3cd7` | `int[4][31]` | `card` (0 names record 0) |
| crew_order | captain_crew_order | `0x4208` | `int[4][5]` | |
| crew_ranks | captain_crew_ranks | `0x421c` | `int[4][31]` | |
| crew_progress | captain_crew_progress | `0x4298` | `int[4][31]` | |
| battle_cards | captain_battle_cards | `0x3d53` | `int[4][100]` | `card` (0 names record 0) |
| battle_card_marks | captain_battle_card_marks | `0x4314` | `int[4][100]` | |
| event_cards | captain_event_cards | `0x3ee3` | `int[4][100]` | `card` (0 names record 0) |
| other_cards | captain_other_cards | `0x4073` | `int[4][100]` | `card` (0 names record 0) |
| money | captain_money | `0x4204` | `int[4]` | |
| dock_hp | captain_dock_hp | `0x44a8` | `int[4]` | |
| dock_attack_up | captain_dock_attack_up | `0x44ac` | `int[4]` | |
| dock_attack_level | captain_dock_attack_level | `0x44b0` | `int[4]` | |
| dock_attack_down | captain_dock_attack_down | `0x44b4` | `int[4]` | |
| dock_evasion | captain_dock_evasion | `0x44b8` | `int[4]` | |
| dock_thrust | captain_dock_thrust | `0x44bc` | `int[4]` | |
| dock_armor_up | captain_dock_armor_up | `0x44c0` | `int[4]` | |
| dock_armor_level | captain_dock_armor_level | `0x44c4` | `int[4]` | |
| dock_armor_down | captain_dock_armor_down | `0x44c8` | `int[4]` | |
| dock_protection | captain_dock_protection | `0x44cc` | `int[4]` | |
| storage | captain_storage | `0x44d0` | `int[4][1000]` | |
| cards_owned | captain_cards_owned | `0x5470` | `int[4][1000]` | |
| clears | captain_clears | `0x795` | `int[4]` | |

### map_ship[10]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

A ship as the map sets it down, by its number, which ship has too: 1 is the player, 2 to 9 the others. EPINIT writes these for the map's code and SETENP works out the rest. From then on they are the ship's own, and the play changes the money and the cards.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | ship_names | `GS 0xcf` | `string[10]` | |
| force | ship_forces | `0x67f8` | `int[10]` | |
| scene_portraits | ship_scene_portraits | `0x6802` | `int[10][2]` | |
| type | ship_types | `0x6816` | `int[10]` | `ship_type` (0 names record 0) |
| level | ship_levels | `0x6820` | `int[10]` | |
| comes_back | ship_comes_back | `0x682a` | `int[10]` | |
| main | ship_main_flags | `0x6834` | `int[10]` | |
| money | ship_money | `0x683e` | `int[10]` | |
| map_routine | ship_map_routines | `0x6848` | `int[10]` | `routine` (0 names record 0) |
| battle_routine | ship_battle_routines | `0x6852` | `int[10]` | `routine` (0 names record 0) |
| crew | ship_crew | `0x685c` | `int[10][5]` | `card` (0 names record 0) |
| crew_ranks | ship_crew_ranks | `0x688e` | `int[10][5]` | |
| battle_cards | ship_battle_cards | `0x68c0` | `int[10][100]` | `card` (0 names record 0) |
| event_cards | ship_event_cards | `0x6ca8` | `int[10][100]` | `card` (0 names record 0) |
| shopping | ship_shopping | `0x7090` | `int[10][3]` | |
| wanted_cards | ship_wanted_cards | `0x70ae` | `int[10][10]` | `card` (0 names record 0) |
| wanted_chances | ship_wanted_chances | `0x7112` | `int[10][10]` | |

### ship[10]

Built by: `setenp`.

The ships of the map in play, 1 the player's. map_ship has what the map sets of one; SETENP works these out of it and of the type, or of the captain's record.

| field | global | address | type | refers to |
|---|---|---|---|---|
| faction | ship_factions | `0x7176` | `int[10]` | |
| crew_slots | ship_crew_slots | `0x7180` | `int[10]` | |
| battle_slots | ship_battle_slots | `0x718a` | `int[10]` | |
| event_slots | ship_event_slots | `0x7194` | `int[10]` | |
| ex | ship_ex | `0x719e` | `int[10]` | |
| default_card | ship_default_cards | `0x71a8` | `int[10]` | `card` (0 names record 0) |
| max_hp | ship_max_hp | `0x71b2` | `int[10]` | |
| hp | ship_hp | `0x71bc` | `int[10]` | |
| attack_up | ship_attack_up | `0x71c6` | `int[10]` | |
| attack_level | ship_attack_level | `0x71d0` | `int[10]` | |
| attack_down | ship_attack_down | `0x71da` | `int[10]` | |
| evasion | ship_evasion | `0x71e4` | `int[10]` | |
| thrust | ship_thrust | `0x71ee` | `int[10]` | |
| armor_up | ship_armor_up | `0x71f8` | `int[10]` | |
| armor_level | ship_armor_level | `0x7202` | `int[10]` | |
| armor_down | ship_armor_down | `0x720c` | `int[10]` | |
| protection | ship_protection | `0x7216` | `int[10]` | |
| x | ship_x | `0x722b` | `int[10]` | |
| y | ship_y | `0x7235` | `int[10]` | |
| height | ship_heights | `0x723f` | `int[10]` | |
| direction | ship_directions | `0x7249` | `int[10]` | |
| turns_to_rest | ship_turns_to_rest | `0x7253` | `int[10]` | |
| effects | ship_effects | `0x725d` | `int[10][1000]` | |
| checkpoints | ship_checkpoints | `0x996d` | `int[10]` | |
| laps | ship_laps | `0x9977` | `int[10]` | |
| crew_out | ship_crew_out | `0x9a1e` | `int[10][5]` | |

### map_tile[200]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

The kinds of cell of the map in play, which its script writes and map_tiles names.

| field | global | address | type |
|---|---|---|---|
| kind | tile_kinds | `0x2ad9` | `int[200]` |
| value | tile_values | `0x2ba1` | `int[200]` |
| ship | tile_ships | `0x2c69` | `int[200]` |
| max_uses | tile_max_uses | `0x9a50` | `int[200]` |
| warp_x | tile_warp_x | `0x2d31` | `int[200]` |
| warp_y | tile_warp_y | `0x2df9` | `int[200]` |
| battle_picture | tile_battle_pictures | `0x2ec1` | `int[200]` |

### map_object[200]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

What lies on the map in play, which map_objects names. The map's script writes it.

| field | global | address | type |
|---|---|---|---|
| kind | map_object_kinds | `0x343a` | `int[200]` |
| difficulties | map_object_difficulties | `0x3502` | `int[200]` |
| money | map_object_money | `0x35ca` | `int[200][4]` |
| counts | map_object_counts | `0x38ea` | `int[200][4]` |

### map_event[100]

Built by: `field`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

The events of the map in play, keyed by the number its cells carry (map_cell_events). The map's script writes them.

| field | global | address | type |
|---|---|---|---|
| flags | map_event_flags | `0x3051` | `int[100]` |
| uses | map_event_uses | `0x30b5` | `int[100]` |
| only_ship_1 | map_event_only_ship_1 | `0x3119` | `int[100]` |
| only_ship_2 | map_event_only_ship_2 | `0x317d` | `int[100]` |
| only_ship_3 | map_event_only_ship_3 | `0x31e1` | `int[100]` |
| not_ship_1 | map_event_not_ship_1 | `0x3245` | `int[100]` |
| not_ship_2 | map_event_not_ship_2 | `0x32a9` | `int[100]` |
| not_ship_3 | map_event_not_ship_3 | `0x330d` | `int[100]` |
| round | map_event_rounds | `0x3371` | `int[100]` |
| lap | map_event_laps | `0x33d5` | `int[100]` |
| story_flag_1 | map_event_story_flag_1 | `0xa162` | `int[100]` |
| story_flag_2 | map_event_story_flag_2 | `0xa1c6` | `int[100]` |
| story_flag_3 | map_event_story_flag_3 | `0xa22a` | `int[100]` |

### Scope field

Ids 10 to 999. A data file reaches each table below as `field.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A map, by its code: ten times its number, and 1 to 4 more for the letters A to D (05 is 50, 09A 91, 19D 194). Its own script (MP...) and EPINIT write these tables when the map begins. A save made on the map holds them, so a load goes on with them as they were and does not run the scripts again.

| name | table |
|---|---|
| ship | map_ship |
| tile | map_tile |
| object | map_object |
| event | map_event |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xa71b` | choice_result | high | investigation | BUNKI's answer: the number of the entry, or -1. Set by BUNKI@0xc9; read by ALLMAP@0x99c, BASE@0x804, BEUSHULLY@0x1296, BTL@0x8f7 and 104 more scripts. |
| `0xa72a` | small_choice_result | high | investigation | SBUNKI's answer: the number of the entry, or -1. Set by SBUNKI@0x91; read by SAVE@0x969, SBUNKI@0xa7b, SELTARGET@0x1847, STORAGE@0x11d3. |
| `0xb5d7` | dweller_answer | high | investigation | What was chosen on the cell: 0 nothing, 1 a 闇住人 set or raised a level, 2 another's taken over, 3 tried in vain. Set by BEUSHULLY@0x6c6, BEUSHULLYEN@0x0, BEUSHULLYSUB1@0x3bb, BEUSHULLYSUB2@0x167; read by BEUSHULLY@0x73f, FIELD@0x1490. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x2d2` | save_page | high | investigation | The page of ten slots that SAVE shows, 0 to 9. Set by SAVE@0x23e; read by SAVE@0x838. |
| `0x2d9` | scene_portrait_center_x | high | investigation | Where the portrait on surface 6 stands: its left edge. It stands on the screen's bottom. Set by SC050@0x348eb, SC260@0x9e9; read by AROUNDMES@0x16c38, BADEV@0x1261, BASE@0xa61, BEUSHULLY@0x381e and 182 more scripts. |
| `0x2da` | scene_portrait_center_width | high | investigation | The width of the center portrait. Read by AROUNDMES@0x16c38, BADEV@0x1261, BASE@0xa61, BEUSHULLY@0x381e and 182 more scripts. |
| `0x2db` | scene_portrait_center_height | high | investigation | The height of the center portrait. Read by AROUNDMES@0x16c31, BADEV@0x125a, BASE@0xa5a, BEUSHULLY@0x3817 and 182 more scripts. |
| `0x2dc` | scene_portrait_left_x | high | investigation | Where the portrait on surface 7 stands: its left edge. It stands on the screen's bottom. Set by BASE@0x1e16, BEUSHULLY@0xa2f, MPSC06@0x24753, MPSC07@0x3e78e and 42 more scripts; read by AROUNDMES@0x16bcc, BADEV@0x11f5, BASE@0x9f5, BEUSHULLY@0x37b2 and 182 more scripts. |
| `0x2dd` | scene_portrait_left_width | high | investigation | The width of the left portrait. Read by AROUNDMES@0x16bcc, BADEV@0x11f5, BASE@0x9f5, BEUSHULLY@0xa26 and 182 more scripts. |
| `0x2de` | scene_portrait_left_height | high | investigation | The height of the left portrait. Read by AROUNDMES@0x16bc5, BADEV@0x11ee, BASE@0x9ee, BEUSHULLY@0xa26 and 182 more scripts. |
| `0x2df` | scene_portrait_right_x | high | investigation | Where the portrait on surface 8 stands: its left edge. It stands on the screen's bottom. Set by MPSC06@0x24778, MPSC07@0x3e7b3, MPSC08@0x2a8c4, MPSC11A@0x22f6a and 39 more scripts; read by AROUNDMES@0x16c02, BADEV@0x122b, BASE@0xa2b, BEUSHULLY@0x37e8 and 182 more scripts. |
| `0x2e0` | scene_portrait_right_width | high | investigation | The width of the right portrait. Read by AROUNDMES@0x16c02, BADEV@0x122b, BASE@0xa2b, BEUSHULLY@0x37e8 and 182 more scripts. |
| `0x2e1` | scene_portrait_right_height | high | investigation | The height of the right portrait. Read by AROUNDMES@0x16bfb, BADEV@0x1224, BASE@0xa24, BEUSHULLY@0x37e1 and 182 more scripts. |
| `0x2e2` | face_1_eyes_x | high | investigation | In the face at the message window's left, where the moving eyes begin: x. SETAM1 sets it for the picture. Set by SETAM1@0x1d; read by FANIME@0x84, FIELD@0x8440. |
| `0x2e3` | face_1_eyes_y | high | investigation | In the face at the message window's left, where the moving eyes begin: y. SETAM1 sets it for the picture. Set by SETAM1@0x22; read by FANIME@0x8b, FIELD@0x8447. |
| `0x2e4` | face_1_eyes_width | high | investigation | In the face at the message window's left, the width of the moving eyes. SETAM1 sets it for the picture. Set by SETAM1@0x13; read by FANIME@0x92, FIELD@0x844e. |
| `0x2e5` | face_1_eyes_height | high | investigation | In the face at the message window's left, the height of the moving eyes. SETAM1 sets it for the picture. Set by SETAM1@0x18; read by FANIME@0x7d, FIELD@0x8439. |
| `0x2e6` | face_1_mouth_x | high | investigation | In the face at the message window's left, where the moving mouth begin: x. SETAM1 sets it for the picture. Set by SETAM1@0x40; read by FANIME@0xd2, FIELD@0x84b8. |
| `0x2e7` | face_1_mouth_y | high | investigation | In the face at the message window's left, where the moving mouth begin: y. SETAM1 sets it for the picture. Set by SETAM1@0x45; read by FANIME@0xd9, FIELD@0x84bf. |
| `0x2e8` | face_1_mouth_width | high | investigation | In the face at the message window's left, the width of the moving mouth. SETAM1 sets it for the picture. Set by SETAM1@0x36; read by FANIME@0xe0, FIELD@0x84c6. |
| `0x2e9` | face_1_mouth_height | high | investigation | In the face at the message window's left, the height of the moving mouth. SETAM1 sets it for the picture. Set by SETAM1@0x3b; read by FANIME@0xcb, FIELD@0x84b1. |
| `0x2ea` | face_2_eyes_x | high | investigation | In the second face, at the window above, where the moving eyes begin: x. SETAM2 sets it for the picture. Set by SETAM2@0x1d; read by FANIME@0x2d6. |
| `0x2eb` | face_2_eyes_y | high | investigation | In the second face, at the window above, where the moving eyes begin: y. SETAM2 sets it for the picture. Set by SETAM2@0x22; read by FANIME@0x2dd. |
| `0x2ec` | face_2_eyes_width | high | investigation | In the second face, at the window above, the width of the moving eyes. SETAM2 sets it for the picture. Set by SETAM2@0x13; read by FANIME@0x2e4. |
| `0x2ed` | face_2_eyes_height | high | investigation | In the second face, at the window above, the height of the moving eyes. SETAM2 sets it for the picture. Set by SETAM2@0x18; read by FANIME@0x2cf. |
| `0x2ee` | face_2_mouth_x | high | investigation | In the second face, at the window above, where the moving mouth begin: x. SETAM2 sets it for the picture. Set by SETAM2@0x40; read by FANIME@0x324. |
| `0x2ef` | face_2_mouth_y | high | investigation | In the second face, at the window above, where the moving mouth begin: y. SETAM2 sets it for the picture. Set by SETAM2@0x45; read by FANIME@0x32b. |
| `0x2f0` | face_2_mouth_width | high | investigation | In the second face, at the window above, the width of the moving mouth. SETAM2 sets it for the picture. Set by SETAM2@0x36; read by FANIME@0x332. |
| `0x2f1` | face_2_mouth_height | high | investigation | In the second face, at the window above, the height of the moving mouth. SETAM2 sets it for the picture. Set by SETAM2@0x3b; read by FANIME@0x31d. |
| `0x2f9` | loop_i | med | investigation | A loop counter the scenes share. Set by ALLMAP@0x740; read by BASE@0x1e0d, BEUSHULLY@0xa26, MPSC06@0xe109, MPSC07@0x2d745 and 100 more scripts. |
| `0x2ff` | message_window_alpha | high | investigation | The message window's transparency, 0 to 16, as op get-message-window-alpha gives it; the text redraw query writes its third answer here too. Set by AROUNDMES@0x26c, BADEV@0x1343, BADEVMES@0x1e5, BASE@0x26c and 190 more scripts; read by AROUNDMES@0x619, BADEV@0x1346, BADEVMES@0x1fa, BASE@0x619 and 190 more scripts. |
| `0x303` | scratch_x | high | investigation | Scratch: the cursor's x, or the first answer of the text redraw query. Set by AROUNDMES@0x26c, BADEVMES@0x1e5, BASE@0x26c, BEUSHULLY@0x26c and 156 more scripts; read by AROUNDMES@0x273, BASE@0x273, BEUSHULLY@0x273, CHECKMES@0x273 and 129 more scripts. |
| `0x304` | scratch_y | high | investigation | Scratch: the cursor's y, or the second answer of the text redraw query. Set by AROUNDMES@0x26c, BADEVMES@0x1e5, BASE@0x26c, BEUSHULLY@0x26c and 156 more scripts; read by AROUNDMES@0x2f5, BASE@0x2f5, BEUSHULLY@0x2f5, CHECKMES@0x2f5 and 129 more scripts. |
| `0x75a` | face_1_blink_frames | high | investigation | How many frames a blink of this face has (5). SETAM1 sets it. Set by SETAM1@0x2c; read by FANIME@0x59, FIELD@0x8415. |
| `0x75b` | face_1_blink_frame | high | investigation | The frame the blink is at. Set by FANIME@0x60, FIELD@0x841c, SETAM1@0x27; read by FANIME@0x76, FIELD@0x8432. |
| `0x75c` | face_1_blink_wait | high | investigation | Counts down to the next blink, drawn from 0 to 99. Set by AROUNDMES@0xc86, BASE@0x1ee9, BEUSHULLY@0xb15, CHECKMES@0xc86 and 84 more scripts; read by FANIME@0x46, FIELD@0x8402. |
| `0x75d` | face_2_blink_frames | high | investigation | How many frames a blink of this face has (5). SETAM2 sets it. Set by SETAM2@0x2c; read by FANIME@0x2ab. |
| `0x75e` | face_2_blink_frame | high | investigation | The frame the blink is at. Set by FANIME@0x2b2, SETAM2@0x27; read by FANIME@0x2c8. |
| `0x75f` | face_2_blink_wait | high | investigation | Counts down to the next blink, drawn from 0 to 99. Set by FANIME@0x2ab, MPSC05@0xf94, MPSC06@0xd59, MPSC07@0x1779 and 24 more scripts; read by FANIME@0x298. |
| `0x760` | face_1_mouth_frames | high | investigation | How many pictures this face's mouth has (3). SETAM1 sets it. Set by SETAM1@0x4f; read by FANIME@0x106, FIELD@0x8501. |
| `0x761` | face_1_mouth_frame | high | investigation | The one shown. Set by FANIME@0x10e, FIELD@0x8509, SETAM1@0x4a; read by FANIME@0xcb, FIELD@0x84b1. |
| `0x762` | face_2_mouth_frames | high | investigation | How many pictures this face's mouth has (3). SETAM2 sets it. Set by SETAM2@0x4f; read by FANIME@0x358. |
| `0x763` | face_2_mouth_frame | high | investigation | The one shown. Set by FANIME@0x360, SETAM2@0x4a; read by FANIME@0x31d. |
| `0x78d` | portrait_animation_interval | med | investigation | The time between two steps of the portraits, in milliseconds (100). Set by AROUNDMES@0xa4d, BADEV@0x83, BEUSHULLY@0x7ea, CHECKMES@0xa4d and 71 more scripts; read by ALLMAP@0x988, AROUNDMES@0xb48, BADEV@0x17e, BASE@0x7ff and 178 more scripts. |
| `0x795` | captain_clears | high | investigation | How many plays were finished with each captain. The ending's scene adds one, SAVE keeps it with a slot, and more is open after the first. Set by SC210@0x54b22; read by END@0x10bd, FIELD@0xe8a, GAMESTART@0x57e, INFO@0x766 and 51 more scripts. |
| `0x799` | speaker_window_alphas | low | investigation | The transparency the two message windows' names were drawn at, plus one, and 0 for none. Set by AROUNDMES@0xcf7, BADEV@0x769, BADEVMES@0x1e0, BASE@0x91e and 156 more scripts; read by AROUNDMES@0x1741c, BADEV@0x1a45, BASE@0x2ca8, BEUSHULLY@0x4002 and 185 more scripts. |
| `0x79b` | speaker_name_lengths | high | investigation | How long the speaker's name in each message window is, in half characters; 0 without a name. Set by AROUNDMES@0xa3b, BADEV@0x71, BASE@0x2343, BEUSHULLY@0x7d8 and 166 more scripts; read by AROUNDMES@0x16d36, BADEV@0x135f, BADEVMES@0x1eea, BASE@0xb5f and 186 more scripts. |
| `0x79d` | stored_speaker_name_length | med | investigation | The first name's length as it was when the page was kept for the text view. Set by AROUNDMES@0x17842, BADEVMES@0x1eea, BASE@0x30ce, BEUSHULLY@0x4428 and 153 more scripts; read by CALLBACK_TEXT@0x81. |
| `0x7b6` | map_cloud_speed | high | investigation | How many dots a frame the clouds drift. Set by MP05@0x28, MP06@0x28, MP07@0x28, MP08@0x28 and 26 more scripts; read by DRAWEFFECT@0x2c, FIELD@0x80b4. |
| `0x3439` | map_event_count | high | investigation | One more than the highest event number. Set by MP05@0x7d5, MP06@0x7fd, MP07@0x866, MP08@0x861 and 26 more scripts; read by FIELD@0x2267. |
| `0x3c1d` | field_frame_time | high | investigation | ゲームスピード: milliseconds between two frames of the map, 50, 40, 33, 25, 20 or 1. A 0 becomes 40 at the start (SYSTEM3). An option of CONFIG, kept in the shared profile. Set by CONFIG@0x964, SYSTEM3@0x9e; read by CONFIG@0x969, FIELD@0xc8a, SYSTEM3@0x103. |
| `0x3c24` | map_round | high | investigation | The round, from 1. Set by FIELD@0x2a5, STAGECLEAR@0x894; read by FIELD@0x28e3, STAGECLEAR@0x43c, MPEV07@0x21c6, MPEV08@0xaa9 and 17 more scripts. |
| `0x3c6b` | captain_crew_slots | high | investigation | How many crew cards the ship holds (30). Set by CHINIT@0x0, BACKCHP@0x18, CARD@0x124a, CHOICECARD@0x13dd and 2 more scripts; read by CARD@0x301, CHECKCARDEVENT@0x97, CHOICECARD@0x72e, GAMESTART@0x660 and 5 more scripts. |
| `0x3c6f` | captain_battle_slots | high | investigation | How many battle cards. Set by CHINIT@0x5, BACKCHP@0x24, CARD@0x12f1, CHOICECARD@0x13e9 and 2 more scripts; read by CARD@0x139b, CHECKCARDEVENT@0xdd, CHOICECARD@0x7fd, GAMESTART@0x6f0 and 5 more scripts. |
| `0x3c73` | captain_event_slots | high | investigation | How many event cards. Set by CHINIT@0xa, BACKCHP@0x30, CARD@0x12fd, CHOICECARD@0x13f5 and 2 more scripts; read by CARD@0x13a7, CHECKCARDEVENT@0x123, CHOICECARD@0x89d, GAMESTART@0x780 and 5 more scripts. |
| `0x3c77` | captain_level | high | investigation | The ship's level, EX / 50 + 1, 20 at most (BACKCHP). Set by CHINIT@0xf, BACKCHP@0x10e, DOCKSUB1@0x204; read by BACKCHP@0x11c, DOCK@0xe51, GAMESTART@0x59a, SAVE@0x12f9 and 2 more scripts. |
| `0x3c7b` | captain_ex | high | investigation | EX, 999 at most: a map's points are added when it is won. Set by BACKCHP@0x48; read by BACKCHP@0xdf, DOCK@0xe67, SETENP@0x110. |
| `0x3c83` | captain_hp | high | investigation | The ship's HP. Set by CHINIT@0x19, BACKCHP@0x54, DOCK@0x6f1; read by BACKCHP@0xd3, DOCK@0x5ef, DOCKSUB1@0x2e7, SETENP@0x128. |
| `0x3c87` | captain_attack_up | high | investigation | Its attack on one that is higher. Set by CHINIT@0x1e, BACKCHP@0x60, DOCK@0x71e; read by DOCK@0x5fb, DOCKSUB1@0x343, SETENP@0x134. |
| `0x3c8b` | captain_attack_level | high | investigation | Its attack on one at the same height. Set by CHINIT@0x23, BACKCHP@0x6c, DOCK@0x74b; read by DOCK@0x607, DOCKSUB1@0x39f, SETENP@0x140. |
| `0x3c8f` | captain_attack_down | high | investigation | Its attack on one that is lower. Set by CHINIT@0x28, BACKCHP@0x78, DOCK@0x778; read by DOCK@0x613, DOCKSUB1@0x3fb, SETENP@0x14c. |
| `0x3c93` | captain_evasion | high | investigation | Its 旋回力. Set by CHINIT@0x2d, BACKCHP@0x84, DOCK@0x7a5; read by DOCK@0x61f, DOCKSUB1@0x457, SETENP@0x158. |
| `0x3c97` | captain_thrust | high | investigation | Its 推進力. Set by CHINIT@0x32, BACKCHP@0x90, DOCK@0x7d2; read by DOCK@0x62b, DOCKSUB1@0x4b3, SETENP@0x164. |
| `0x3c9b` | captain_armor_up | high | investigation | Its armor against blows from above. Set by CHINIT@0x37, BACKCHP@0x9c, DOCK@0x7ff; read by DOCK@0x637, DOCKSUB1@0x50f, SETENP@0x170. |
| `0x3c9f` | captain_armor_level | high | investigation | Its armor against blows from the same height. Set by CHINIT@0x3c, BACKCHP@0xa8, DOCK@0x82c; read by DOCK@0x643, DOCKSUB1@0x56b, SETENP@0x17c. |
| `0x3ca3` | captain_armor_down | high | investigation | Its armor against blows from below. Set by CHINIT@0x41, BACKCHP@0xb4, DOCK@0x859; read by DOCK@0x64f, DOCKSUB1@0x5c7, SETENP@0x188. |
| `0x3ca7` | captain_protection | high | investigation | Its 加護, the chance of a critical blow. Set by CHINIT@0x46, BACKCHP@0xc0, DOCK@0x886; read by DOCK@0x65b, DOCKSUB1@0x623, SETENP@0x194. |
| `0x4204` | captain_money | high | investigation | The money left at home, 99,999,999 at most. Set by ADDMONEY@0x468, BACKCHP@0x1b3, DISPOSE@0xb14, DOCK@0x937 and 2 more scripts; read by ADDMONEY@0x46f, BACKCHP@0x1ba, DISPOSE@0xb1b, DOCK@0x2e6 and 4 more scripts. |
| `0x44a4` | captain_hp_left | med | investigation | The HP; BACKCHP sets it to captain_hp and nothing reads it. Set by BACKCHP@0xcc. |
| `0x44a8` | captain_dock_hp | high | investigation | How far the dock has raised the ship's HP, up to the captain's level (船体改造). Set by DOCK@0x8bf, GAMESTART@0x593, SC_DEBUG@0x79d; read by DOCK@0x673, DOCKSUB1@0x2db, STATUS@0x15e2. |
| `0x44ac` | captain_dock_attack_up | high | investigation | How far the dock has raised the ship's attack upward, up to the captain's level (船体改造). Set by DOCK@0x8cb, GAMESTART@0x5a6, SC_DEBUG@0x7b0; read by DOCK@0x67f, DOCKSUB1@0x337, STATUS@0x12b2. |
| `0x44b0` | captain_dock_attack_level | high | investigation | How far the dock has raised the ship's attack at the same height, up to the captain's level (船体改造). Set by DOCK@0x8d7, GAMESTART@0x5b9, SC_DEBUG@0x7c3; read by DOCK@0x68b, DOCKSUB1@0x393, STATUS@0x13c2. |
| `0x44b4` | captain_dock_attack_down | high | investigation | How far the dock has raised the ship's attack downward, up to the captain's level (船体改造). Set by DOCK@0x8e3, GAMESTART@0x5cc, SC_DEBUG@0x7d6; read by DOCK@0x697, DOCKSUB1@0x3ef, STATUS@0x14d2. |
| `0x44b8` | captain_dock_evasion | high | investigation | How far the dock has raised the ship's 旋回力, up to the captain's level (船体改造). Set by DOCK@0x8ef, GAMESTART@0x5df, SC_DEBUG@0x7e9; read by DOCK@0x6a3, DOCKSUB1@0x44b, STATUS@0x111a. |
| `0x44bc` | captain_dock_thrust | high | investigation | How far the dock has raised the ship's 推進力, up to the captain's level (船体改造). Set by DOCK@0x8fb, GAMESTART@0x5f2, SC_DEBUG@0x7fc; read by DOCK@0x6af, DOCKSUB1@0x4a7, FIELD@0x5918, STATUS@0x11a2. |
| `0x44c0` | captain_dock_armor_up | high | investigation | How far the dock has raised the ship's armor against blows from above, up to the captain's level (船体改造). Set by DOCK@0x907, GAMESTART@0x605, SC_DEBUG@0x80f; read by DOCK@0x6bb, DOCKSUB1@0x503, STATUS@0x133a. |
| `0x44c4` | captain_dock_armor_level | high | investigation | How far the dock has raised the ship's armor at the same height, up to the captain's level (船体改造). Set by DOCK@0x913, GAMESTART@0x618, SC_DEBUG@0x822; read by DOCK@0x6c7, DOCKSUB1@0x55f, STATUS@0x144a. |
| `0x44c8` | captain_dock_armor_down | high | investigation | How far the dock has raised the ship's armor against blows from below, up to the captain's level (船体改造). Set by DOCK@0x91f, GAMESTART@0x62b, SC_DEBUG@0x835; read by DOCK@0x6d3, DOCKSUB1@0x5bb, STATUS@0x155a. |
| `0x44cc` | captain_dock_protection | high | investigation | How far the dock has raised the ship's 加護, up to the captain's level (船体改造). Set by DOCK@0x92b, GAMESTART@0x63e, SC_DEBUG@0x848; read by DOCK@0x6df, DOCKSUB1@0x617, STATUS@0x122a. |
| `0x6820` | ship_levels | high | investigation | Its level. Set by EPINIT@0xf, SETENP@0x10b; read by FIELD@0x2d18, SHOPSUB@0x15dc, STAGECLEAR@0x845, ADDMONEY@0x428 and 8 more scripts. |
| `0x683e` | ship_money | high | investigation | Its money on the map. An enemy holds up to its level x 5000. Set by EPINIT@0x1e, BTL@0x949, SETENP@0x2c6, SHOPSUB@0x1344 and 7 more scripts; read by BACKCHP@0x1c1, BEUSHULLYSUB1@0x3a9, BTL@0x81f, SHOP@0x6d7 and 15 more scripts. |
| `0x7180` | ship_crew_slots | high | investigation | How many crew cards it holds. Set by SETENP@0xa, CARD@0x1396, CHOICECARD@0x148e, SHOPSUB@0x86b and 1 more script; read by BACKCHP@0x1f, CARD@0x12ec, CHOICECARD@0x13e4, SHOPSUB@0x7c1 and 1 more script. |
| `0x718a` | ship_battle_slots | high | investigation | How many battle cards. Set by SETENP@0xf, CARD@0x13a2, CHOICECARD@0x149a, SHOPSUB@0x877 and 1 more script; read by BACKCHP@0x2b, BTL@0x10a0, CARD@0x12f8, CHOICECARD@0x13f0 and 18 more scripts. |
| `0x7194` | ship_event_slots | high | investigation | How many event cards. Set by SETENP@0x14, CARD@0x13ae, CHOICECARD@0x14a6, SHOPSUB@0x883 and 4 more scripts; read by BACKCHP@0x37, BTL@0x83c, CARD@0x1304, CHOICECARD@0x13fc and 41 more scripts. |
| `0x719e` | ship_ex | med | investigation | Its EX. Set by SETENP@0x19, STAGECLEAR@0x83e; read by BACKCHP@0x4f, STAGECLEAR@0x83e, STATUS@0xe9d. |
| `0x71b2` | ship_max_hp | high | investigation | Its HP when whole. Set by SETENP@0x1e, USECARD@0xaee and 1 more script; read by BACKCHP@0x5b, CALCBTL@0x1ab0, SETENP@0x1a0, BTL@0x171a and 30 more scripts. |
| `0x71bc` | ship_hp | high | investigation | Its HP. Set by SETENP@0x23, BTL@0x26ca, FIELD@0x29e1, FORT@0x28e and 4 more scripts; read by FIELD@0x318e, BTL@0x531, BTLRTN@0x337, CALCBTL@0xa7 and 21 more scripts. |
| `0x71c6` | ship_attack_up | high | investigation | Its attack on a ship that is higher. Set by SETENP@0x28, USECARD@0xb2d; read by BACKCHP@0x67, BTL@0x1d8f, CALCBTL@0x21ab, CHECKENABLE@0x4dd and 3 more scripts. |
| `0x71d0` | ship_attack_level | high | investigation | On one at the same height. Set by SETENP@0x2d, USECARD@0xb57; read by BACKCHP@0x73, BTL@0x1dfe, CALCBTL@0x21dd, CHECKENABLE@0x536 and 3 more scripts. |
| `0x71da` | ship_attack_down | high | investigation | On one that is lower. Set by SETENP@0x32, USECARD@0xb81; read by BACKCHP@0x7f, BTL@0x1db7, CALCBTL@0x21f3, CHECKENABLE@0x58f and 3 more scripts. |
| `0x71e4` | ship_evasion | high | investigation | Its 旋回力: taken from every chance to hit it, and the higher one's cards of one speed go first. Set by SETENP@0x37, BTL@0xd4d, CALCBTL@0x2db, USECARD@0xbd5; read by BACKCHP@0x8b, BTL@0xd54, CALCBTL@0x2d4, CHECKENABLE@0x641 and 5 more scripts. |
| `0x71ee` | ship_thrust | high | investigation | Its 推進力: added to every chance to hit. Set by SETENP@0x3c, USECARD@0xbab; read by BACKCHP@0x97, BTL@0xc41, CALCBTL@0x20ae, CHECKENABLE@0x5e8 and 3 more scripts. |
| `0x71f8` | ship_armor_up | high | investigation | Its armor against blows from above, in percent. Set by SETENP@0x41, USECARD@0xbff; read by BACKCHP@0xa3, BTL@0x1da3, CALCBTL@0x23c0, CHECKENABLE@0x69a and 3 more scripts. |
| `0x7202` | ship_armor_level | high | investigation | Against blows from the same height. Set by SETENP@0x46, USECARD@0xc29; read by BACKCHP@0xaf, BTL@0x1e12, CALCBTL@0x2405, CHECKENABLE@0x6f3 and 3 more scripts. |
| `0x720c` | ship_armor_down | high | investigation | Against blows from below. Set by SETENP@0x4b, CALCBTL@0x242e, USECARD@0xc53; read by BACKCHP@0xbb, BTL@0x1dcb, CHECKENABLE@0x74c, SETENP@0x54c and 2 more scripts. |
| `0x7216` | ship_protection | high | investigation | Its 加護: the chance of a critical blow. Set by SETENP@0x50, USECARD@0xc7d; read by BACKCHP@0xc7, BTL@0x1ef1, CALCBTL@0x230c, CHECKENABLE@0x7a5 and 3 more scripts. |
| `0x722a` | turn_order_count | high | investigation | How many ships are in play. Set by ADDUNIT@0x16, FIELD@0x29c3, SETENP@0x2f9, MPEV19A@0x15f and 3 more scripts; read by ADDUNIT@0xa, APFIELD@0x1c1, CDEFF001@0x106, CDEFF008@0xd4 and 40 more scripts. |
| `0x723f` | ship_heights | high | investigation | How high it flies, 1 to 3. Set by TITLE@0xaff, ADDUNIT@0x97, APFIELD@0x37e, BTL@0x104d and 7 more scripts; read by APFIELD@0x35e, BTL@0x1046, BTLRTN@0xe0, CALCBTL@0x218f and 66 more scripts. |
| `0x7253` | ship_turns_to_rest | high | investigation | How many turns it has to sit out. Set by FIELD@0x39a, USECARD@0x278a; read by FIELD@0x2310, RESTMES@0xdc7. |
| `0x9977` | ship_laps | high | investigation | How many laps it has made. Set by FIELD@0x3bc; read by FIELD@0x2afb, FORT@0x1cd. |
| `0x9982` | scene_picture_y | high | investigation | Where in an event picture the shown part begins. Set by HIDEWIN@0x124, MPSC06@0xe125, MPSC07@0x2d761, MPSC09C@0x2109b and 73 more scripts; read by AROUNDMES@0x16b50, BADEV@0x1179, BASE@0x979, BEUSHULLY@0x3736 and 183 more scripts. |
| `0x9984` | map_enemies_sunk | high | investigation | How many enemies the player sank on this map. Set by FIELD@0x3470, STAGECLEAR@0x89e; read by FIELD@0x3470, STAGECLEAR@0x449. |
| `0x9985` | map_times_sunk | high | investigation | How often the player was sunk. Set by FIELD@0x3466, STAGECLEAR@0x8a3; read by FIELD@0x3466, STAGECLEAR@0x456. |
| `0x9986` | map_points | high | investigation | The points gathered (戦績), which become EX. Set by FIELD@0x2da6, STAGECLEAR@0x70a; read by FIELD@0x2da6, STAGECLEAR@0x463. |
| `0x9987` | won_map_count | high | investigation | How many maps of this play were won; the next one's index in the arrays below. Set by GAMESTART@0x4f1, STAGECLEAR@0x7c4; read by STAGECLEAR@0x7bf. |
| `0xa14b` | map_part_x | med | investigation | Where such a part is drawn: x. Set by MP07@0x43d, MP09A@0x6d6, MP09B@0x6f9, MP10B@0x483 and 4 more scripts; read by FIELD@0x79da. |
| `0xa156` | map_part_y | med | investigation | Where it is drawn: y. Set by MP07@0x442, MP09A@0x6db, MP09B@0x6fe, MP10B@0x488 and 4 more scripts; read by FIELD@0x79e1. |
| `0xa161` | map_part_count | med | investigation | How many of them the map has. Set by MP05@0x3f2, MP06@0x3f2, MP07@0x4b0, MP08@0x45b and 26 more scripts; read by FIELD@0x6ff7. |
| `0xa314` | map_lap_income | high | investigation | The money the start pays for each lap made so far (FORT). Set by EIINIT@0x28; read by FORT@0x1d4. |
| `0xa315` | map_lap_income_max | high | investigation | The most it pays. Set by EIINIT@0x2d; read by FORT@0x1db. |
| `0xa329` | cards_after_map_count | high | investigation | How many. Set by SC_DEBUG@0x6194, MPEV19A@0x1399, MPEV19B@0x299, MPEV19C@0x414 and 22 more scripts; read by SC_DEBUG@0x612e, MPEV19A@0x138d, MPEV19B@0x28d, MPEV19C@0x408 and 22 more scripts. |
| `0xa32d` | arena_round | low | investigation | Which round of the arena is on, for the scenes of the arena's maps. Set by SC250@0x760; read by MPEV19A@0x33a, MPEV19B@0x26a, MPEV19C@0x3c9, MPEV19D@0xfa and 1 more script. |
| `0xa71a` | choice_count | high | investigation | How many entries of choice_texts are filled, for BUNKI and MES. Set by ALLMAP@0x633, BASE@0x725, BEUSHULLY@0x11f2, BTL@0x889 and 47 more scripts; read by ALLMAP@0x620, BASE@0x70d, BEUSHULLY@0x11da, BTL@0x871 and 48 more scripts. |
| `0xa727` | choice_x | high | investigation | Where the question stands when its flags say so: x. Set by ALLMAP@0x902; read by BUNKI@0x182, BUNKIMOVE@0xad. |
| `0xa728` | choice_y | high | investigation | Where it stands: y. Set by ALLMAP@0x91e; read by BUNKI@0x187, BUNKIMOVE@0xb2. |
| `0xa729` | small_choice_count | high | investigation | How many entries of small_choice_texts are filled, for SBUNKI. Set by SAVE@0x8f7, SBUNKI@0xabe, SELTARGET@0x180f, STORAGE@0x11b3; read by SAVE@0x8eb, SBUNKI@0x98, SBUNKIMOVE@0x0, SELTARGET@0x1803 and 1 more script. |
| `0xa73b` | portrait_move_time | med | investigation | The time of one step of a portrait's coming and going, in milliseconds (10). Set by AROUNDMES@0xccb, BASE@0x1f1f, BEUSHULLY@0xb4b, CHECKMES@0xccb and 81 more scripts; read by ECA101@0x65, ECA102@0x65, ECA103@0x65, ECA104@0x65 and 18 more scripts. |
| `0xad73` | new_height | high | investigation | The height a ship goes to, for the effect of rising and sinking (CDEFF001). Set by FIELD@0x3e3f, USECARD@0x26f; read by CDEFF001@0x3, FIELD@0x3e46, USECARD@0x280. |
| `0xad83` | scene_page_label | high | investigation | Where in a script of many scenes to begin: a map's scenes (MPSC...) begin at one of 0x3e9 and on, a chapter's script at its start for 0. The script that ran sets it back to 0. Set by ALLMAP@0x9ca, FIELD@0x93a3, MPSC05@0x27b6, MPSC06@0x2ce8 and 88 more scripts; read by MPSC05@0x6c3, MPSC06@0x6c3, MPSC07@0x6c3, MPSC08@0x6c3 and 47 more scripts. |
| `0xad88` | search_height | high | investigation | How high the ship flies for the search: cells that lie higher are closed to it. Set by FIELD@0x6b54, MAPRTN@0xe3, RTN_M006@0x93, RTN_M007@0x86 and 12 more scripts; read by CHECKENABLE@0x33d, MVSEEK@0xa, RTN_M001@0x3, RTN_M002@0x3 and 42 more scripts. |
| `0xad8f` | cards_given_count | high | investigation | How many. Set by FIELD@0x1b8f, GETCARD@0x15f, SC_DEBUG@0x60cd, STAGECLEAR@0x5d4 and 51 more scripts; read by CHOICECARD@0x2c61, FIELD@0x1ba4, GETCARD@0x0, GETCARDSUB@0xf and 54 more scripts. |
| `0xad93` | cards_lost_count | high | investigation | How many to take, 1 to 3. Set by BADEV@0x7df, FIELD@0x1b00, LOSTCARD@0x6, LOSTCARDSUB@0x110 and 2 more scripts; read by FIELD@0x2cb6, LOSTCARDSUB@0x0, LOSTCARDSUB2@0x0, PUTCARD@0x30 and 2 more scripts. |
| `0xad95` | steps_left | high | investigation | How many cells the ship still goes this turn. Set by FIELD@0x1134, GOODEV@0x91d, RTN_M031@0x339; read by FIELD@0xba4. |
| `0xad96` | steps_drawn | high | investigation | How many the roulette gave. Set by FIELD@0x5978, GOODEV@0x922, USECARD@0x11bf; read by FIELD@0x1627. |
| `0xad97` | moving_ship_screen_x | high | investigation | Where the moving ship is drawn: x. Set by FIELD@0x4a34; read by FIELD@0x4ae3. |
| `0xad98` | moving_ship_screen_y | high | investigation | Where it is drawn: y. Set by FIELD@0x4a46; read by FIELD@0x4aea. |
| `0xad9a` | moving_ship_frame | high | investigation | The frame of its way, ten to a cell. Set by FIELD@0x155e; read by FIELD@0x4a6b. |
| `0xad9b` | map_frame | high | investigation | Counts the frames of the map's animation. Set by FIELD@0x7f3; read by CDEFF001@0x71, CDEFF006@0x5b, CDEFF007@0x6a, CDEFF008@0x31 and 17 more scripts. |
| `0xb5b2` | card_target_count | high | investigation | How many. Set by CHECKENABLE@0xa; read by BADEV@0xafd, FIELD@0x4599, GOODEV@0xd46, RTN_M027@0x11e and 16 more scripts. |
| `0xb5d8` | map_open_cells | high | investigation | How many cells of the map can hold a 闇住人 (CALCCONTRACT). Set by CALCCONTRACT@0x0; read by CALCCONTRACT@0x80, CHECKENABLE@0xf3b. |
| `0xb5d9` | ship_dweller_cells | high | investigation | How many of them each ship holds. Set by CALCCONTRACT@0x5; read by CALCCONTRACT@0xa5, CHECKENABLE@0xf25. |
| `0xb5e3` | force_dweller_percents | high | investigation | 闇住人占拠: how many percent of them each force holds. It is added to its attack and to its critical chance, and to its income at the start. Set by CALCCONTRACT@0xa; read by CALCBTL@0x2163, CALCCONTRACT@0xc8, FIELD@0x90a5, FORT@0x1fa and 3 more scripts. |
| `0xb5ed` | map_won_rank | high | investigation | How the map was won, which its event script sets: 1 gold, 2 silver, 3 bronze. Set by STAGECLEAR@0x88f, MPEV05@0x2422, MPEV06@0xff7, MPEV07@0x21fe and 26 more scripts; read by STAGECLEAR@0x0. |
| `0xc7e7` | place_count | high | investigation | How many places there are, one more than the last id. Set by AMINIT@0x6ea; read by ALLMAP@0x117. |
| `0x39136` | effect_ship_count | high | investigation | On how many ships it plays. Set by CDEFF007@0x2b5, CDEFF009@0xc, CDEFF011@0x3e5, CDEFF013@0x3eb and 7 more scripts; read by CDEFF007@0x87, CDEFF013@0x87, CDEFF014@0x87, CDEFF593@0x3c8 and 8 more scripts. |
| `0x39140` | effect_hp_changes | high | investigation | How many HP each loses or gets by it. Set by FIELD@0x673b, GOODEV@0x11c5, MAPANIME@0x6c0, USECARD@0x2633; read by MAPANIME@0x182. |
| `0x39149` | effect_hp_before | high | investigation | Its HP before. Set by FIELD@0x6736, GOODEV@0x11c0, USECARD@0x2620; read by MAPANIME@0x503. |
| `0x39164` | effect_from_height | med | investigation | The height it was at. Set by CDEFF593@0x685, USECARD@0x1c2e; read by CDEFF593@0x468, USECARD@0x1cf5. |
| `0x39390` | effect_fade | med | investigation | How far a laid card has come up or gone, 0 to 23. Set by BADEV@0xd04, FIELD@0x2c8, USECARD@0x2991; read by DRAWITEM@0x3d9, DRAWTRAP@0x317, FIELD@0x835. |
| `0x39391` | effect_fade_step | med | investigation | What is added to it each frame. Set by BADEV@0xd09, FIELD@0x2cd, USECARD@0x2996; read by FIELD@0x82e. |
| `0x3e1bd` | battle_routine_hp | high | investigation | The HP the routine counts on: its repair cards are added as they are chosen. Set by BTLRTN@0x33e, RTN_B037@0xdf, RTN_B038@0x14e; read by RTN_B014@0x24, RTN_B015@0x24, RTN_B018@0x86, RTN_B019@0x86 and 7 more scripts. |
| `0x3e1cc` | battle_step_count | high | investigation | How many steps this round of the battle has, 10 at most (CALCBTL). Set by CALCBTL@0x5; read by BTL@0x23ca. |
| `0x3e2f9` | step_first_counts | high | investigation | How many crew of the first ship act in each step. Set by CALCBTL@0x2d; read by BTL@0x1307, CALCBTL@0x133c. |
| `0x3e303` | step_second_counts | high | investigation | How many crew of the second ship act in each step. Set by CALCBTL@0x32; read by BTL@0x1373, CALCBTL@0x1436. |
| `0x3e30d` | step_first_damage | high | investigation | What the first ship does to the second in the step; in a step of support cards the HP it gets back itself, as a negative number. Set by CALCBTL@0x37; read by BTL@0x23f9, CALCBTL@0xf92. |
| `0x3e317` | step_second_damage | high | investigation | What the second ship does to the first in the step; in a step of support cards the HP it gets back itself, as a negative number. Set by CALCBTL@0x3c; read by BTL@0x23e6, CALCBTL@0xfdf. |
| `0x3e335` | step_first_chain | high | investigation | How many crew struck one after another without a blow that did nothing. It raises the chance to hit. Set by CALCBTL@0x4b; read by BTL@0x6ef8. |
| `0x3e33f` | step_second_chain | high | investigation | How many crew struck one after another without a blow that did nothing. It raises the chance to hit. Set by CALCBTL@0x50; read by BTL@0x73a0. |
| `0x3e35d` | step_first_hits | high | investigation | How many shots of the step hit. Set by CALCBTL@0x1058; read by BTL@0x6e78. |
| `0x3e367` | step_second_hits | high | investigation | How many shots of the step hit. Set by CALCBTL@0x1191; read by BTL@0x7320. |
| `0x3e371` | step_first_shots | high | investigation | How many it had. Set by CALCBTL@0x1064; read by BTL@0x6ea1. |
| `0x3e37b` | step_second_shots | high | investigation | How many it had. Set by CALCBTL@0x119d; read by BTL@0x7349. |
| `0x3e411` | side_ability_counts | high | investigation | How many abilities of each side work for the whole round. Set by CALCBTL@0x1e; read by BTL@0x24c6, CALCBTL@0x585. |
| `0x3e413` | side_effect_counts | high | investigation | How many cells of side_effect_* each side fills. Set by CALCBTL@0x64; read by BTL@0x2d98, CALCBTL@0x13ec. |
| `0x3e433` | damage_total | high | investigation | What each side did in the whole battle, for JUDGE. Set by BTL@0x3c8, CALCBTL@0x110b; read by CALCBTL@0x110b, JUDGE@0x2a. |
| `0x3e435` | shots_fired | high | investigation | How many shots each fired. Set by BTL@0x3cd, CALCBTL@0x2275; read by JUDGE@0x44, CALCBTL@0x227c. |
| `0x3e437` | shots_hit | high | investigation | How many of them hit. Set by BTL@0x3d2, CALCBTL@0x22a4; read by JUDGE@0x4b, CALCBTL@0x22ab. |
| `0x3e445` | ships_sunk_count | med | investigation | How many. Set by FIELD@0x2af; read by FIELD@0x32bb. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x16` | save_captain_clears | high | investigation | captain_clears as it was when the slot was saved, by slot and captain. Set by SAVE@0xc7a; read by SAVE@0xc98. |
| `0x1a6` | save_captains | high | investigation | The captain of each slot's play. Set by SAVE@0xcb7; read by SAVE@0xcd1. |
| `0x20a` | save_difficulties | high | investigation | The difficulty of each slot's play, -1 for an arena play. Set by SAVE@0xce9; read by SAVE@0xd03. |
| `0x26e` | save_captain_levels | high | investigation | The captain's level in each slot. Set by SAVE@0xd1b; read by SAVE@0xd35. |
| `0x764` | face_1_blink_order | high | investigation | The eye picture of each frame of a blink (0, 3, 2, 1, 0). Set by SETAM1@0x31; read by FANIME@0x76, FIELD@0x8432. |
| `0x778` | face_2_blink_order | high | investigation | The same for the second face. Set by SETAM2@0x31; read by FANIME@0x2c8. |
| `0x7b8` | map_tiles | high | investigation | The kind of cell (tile table). Set by APFIELD@0x73, CHECKENABLE@0xf99, FIELD@0x461e, RTN_M009@0xc0 and 32 more scripts; read by BTL@0x145d, CALCCONTRACT@0x5b, CDEFF008@0x488, CDEFF011@0x185 and 12 more scripts. |
| `0x9c9` | map_tile_changes | high | investigation | A change to it that APFIELD makes: the new kind plus one, or a negative number for the map's own. Set by APFIELD@0x397, FIELD@0x2e8, MPEV09A@0x862, MPEV09B@0x863 and 17 more scripts; read by APFIELD@0x3d. |
| `0xbda` | map_tiles_first | high | investigation | The kind of cell as the map began. Set by FIELD@0x41c; read by APFIELD@0x88. |
| `0xdeb` | map_reinforcement_forces | high | investigation | On a cell where ships come (kind 5), whose they are. Set by FIELD@0x30c, MPEV23@0x4cb, MPEV11C@0x126e, MPEV11B@0x13fd and 11 more scripts; read by FIELD@0x2946, MPEV05@0x289a, MPEV14@0x2898, MPEV23@0x2a1. |
| `0xffc` | map_cell_effects | med | investigation | An effect that plays on the cell (effect table). Set by APFIELD@0xe7, MP05@0x37a, MP06@0x37a, MP07@0x3c0 and 27 more scripts; read by APFIELD@0x2ad, FIELD@0x79b1, MP07@0x8a5, MP09A@0xc83 and 9 more scripts. |
| `0x120d` | map_cell_effect_changes | med | investigation | A change to it that APFIELD makes. Set by APFIELD@0x3a3, FIELD@0x2f4, MPEV99@0x86, MP07@0x8c5 and 10 more scripts; read by APFIELD@0xa3. |
| `0x141e` | map_ways | high | investigation | Which way leads on from the cell: 1 up, 2 right, 3 down, 4 left, 5 a fork, 6 a crossing that is flown through, 7 both ways. Set by APFIELD@0x184, FIELD@0x4297, USECARD@0x465, MP05@0x307 and 29 more scripts; read by ADDUNIT@0x56, APFIELD@0x21a, CHECKENABLE@0x2fa, FIELD@0x42c and 14 more scripts. |
| `0x162f` | map_way_changes | high | investigation | A change to it that APFIELD makes. Set by APFIELD@0x3af, MPEV11B@0x13a1, MPEV17@0x38bb, MPEV11A@0x9e6 and 16 more scripts; read by APFIELD@0x14e. |
| `0x1840` | map_ways_first | high | investigation | The way as the map began. Set by FIELD@0x437; read by APFIELD@0x197. |
| `0x1a51` | map_floors | high | investigation | How high the cell lies, 1 to 3, and 0 where there is none. A ship below it cannot come there. Set by APFIELD@0x27d, CDEFF008@0x4ed, CDEFF597@0x202, CHECKENABLE@0x427 and 31 more scripts; read by ADDUNIT@0x8c, APFIELD@0x353, BADEV@0xc72, CALCCONTRACT@0x49 and 36 more scripts. |
| `0x1c62` | map_floor_changes | high | investigation | A change to it that APFIELD makes. Set by APFIELD@0x3bb, MP17@0x9ec, MPEV09A@0xe74, MPEV09B@0xe75 and 19 more scripts; read by APFIELD@0x247. |
| `0x1e73` | map_floors_first | high | investigation | The height as the map began. Set by FIELD@0x452; read by APFIELD@0x292. |
| `0x2084` | map_cell_events | high | investigation | The number of the event on the cell (map_event), 0 for none. Set by MP05@0x596, MP06@0x645, MP07@0x6d1, MP08@0x6e0 and 26 more scripts; read by FIELD@0x18fc. |
| `0x2295` | map_objects | high | investigation | What lies on the cell: an object of the map (map_object) below 200, from 200 on the card that was laid there. Set by BADEV@0xc84, CHECKENABLE@0xe4d, FIELD@0x54f, USECARD@0x1a79 and 54 more scripts; read by CDEFF577@0x18c, CHECKENABLE@0x1b8, DRAWITEM@0x7e, DRAWTRAP@0x65 and 3 more scripts. |
| `0x24a6` | map_card_layers | high | investigation | The ship that laid the card. Set by FIELD@0x330, BADEV@0xd73, USECARD@0x1a89, MPEV18B@0x1df9 and 27 more scripts; read by CDEFF577@0x19e, CHECKENABLE@0xe5f, FIELD@0x20fa, USECARD@0x1a59. |
| `0x26b7` | map_card_uses | high | investigation | How many times it still works. Set by FIELD@0x33c, BADEV@0xd83, USECARD@0x1592, MPEV18B@0x1dfe and 27 more scripts; read by FIELD@0x215b. |
| `0x2ad9` | tile_kinds | high | investigation | What a stop on it does. Set by CDEFF011@0x195, CDEFF013@0x1b0, CDEFF595@0x1c2, CDEFF597@0x1c2 and 30 more scripts; read by CALCCONTRACT@0x6b, CDEFF008@0x498, CHECKENABLE@0xfa9, FIELD@0x482 and 10 more scripts. Values: 0 Nothing; a 闇住人 can be set there, 1 A force's start, 2 Updraft, 3 Downdraft, 4 Eushully's shop, 5 Reinforcements, 6 Good luck, 7 Bad luck, 8 Cards, 9 Cards lost, 10 Warp, 11 Battle, 12 Checkpoint. |
| `0x2ba1` | tile_values | high | investigation | Its number: a start's force, how many heights a draft lifts or lowers, how many cards, a checkpoint's bit. Set by MP05@0x3c, MP06@0x3c, MP07@0x3c, MP08@0x3c and 26 more scripts; read by CDEFF008@0x4a6, CDEFF011@0x1a3, FIELD@0x48e, GOODEV@0x888 and 4 more scripts. |
| `0x2c69` | tile_ships | med | investigation | The ship that comes there (kind 5). Set by MP05@0x41, MP06@0x41, MP07@0x41, MP08@0x41 and 26 more scripts; read by FIELD@0x298a. |
| `0x2d31` | tile_warp_x | high | investigation | Where a warp leads: x. Set by MP05@0x4b, MP06@0x4b, MP07@0x4b, MP08@0x4b and 26 more scripts; read by FIELD@0x4217. |
| `0x2df9` | tile_warp_y | high | investigation | Where it leads: y. Set by MP05@0x50, MP06@0x50, MP07@0x50, MP08@0x50 and 26 more scripts; read by FIELD@0x4223. |
| `0x2ec1` | tile_battle_pictures | high | investigation | The background of a battle on it. Set by TITLE@0xafa, MP05@0x55, MP06@0x55, MP07@0x55 and 27 more scripts; read by BTL@0x146d. |
| `0x2f89` | map_flags | high | investigation | The map's own flags: 0 to 99 become 1 once the event of that number came as often as it may, 100 and on are the event script's own and those a routine sets when it used a card (RTN_M039). Set by FIELD@0x359, RTN_M039@0x1c0, MPEV07@0x3a45, MPEV23@0x11de and 25 more scripts; read by FIELD@0x6017, MPEV07@0x2da3, MPEV10A@0x5ab, MPEV22@0x7b1 and 23 more scripts. |
| `0x3051` | map_event_flags | high | investigation | When it comes, in bits: 0x1 only as often as map_event_uses says, 0x2 at a stop on its cell, 0x4 as a ship passes it, 0x8 when an object is taken, 0x10 before a battle, 0x20 after a victory, 0x40 after a defeat, 0x80 after a battle both survive, 0x100 when a ship is sunk, 0x200 at a round's start, 0x400 at a lap's start, 0x10000 only for the ships named, 0x20000 not for them, 0x40000, 0x80000 and 0x100000 not at height 3, 2 or 1, 0x200000 once the story flags named are set. Set by FIELD@0x35e, MP05@0x609, MP06@0x6b8, MP07@0x744 and 27 more scripts; read by FIELD@0x5baf. |
| `0x30b5` | map_event_uses | high | investigation | How many times it may still come. Set by FIELD@0x363, MP07@0x749, MP09B@0xa0a, MP09C@0x6ae and 27 more scripts; read by FIELD@0x5bc4. |
| `0x3119` | map_event_only_ship_1 | high | investigation | A ship it is only for (flag 0x10000). Set by FIELD@0x368, MP05@0x60e, MP06@0x6bd, MP08@0x758 and 26 more scripts; read by FIELD@0x5bf6. |
| `0x317d` | map_event_only_ship_2 | high | investigation | A ship it is only for (flag 0x10000). Set by FIELD@0x36d, MP15@0x7e4, MP07@0x7da, MP05@0x72b and 3 more scripts; read by FIELD@0x5c04. |
| `0x31e1` | map_event_only_ship_3 | high | investigation | A ship it is only for (flag 0x10000). Set by FIELD@0x372, MP15@0x7e9, MP05@0x730, MP11B@0x875; read by FIELD@0x5c19. |
| `0x3245` | map_event_not_ship_1 | high | investigation | A ship it is not for (flag 0x20000). Set by FIELD@0x377, MP19C@0x596, MP14@0x79e, MP05@0x780 and 1 more script; read by FIELD@0x5c4b. |
| `0x32a9` | map_event_not_ship_2 | high | investigation | A ship it is not for (flag 0x20000). Set by FIELD@0x37c; read by FIELD@0x5c59. |
| `0x330d` | map_event_not_ship_3 | high | investigation | A ship it is not for (flag 0x20000). Set by FIELD@0x381; read by FIELD@0x5c6e. |
| `0x3371` | map_event_rounds | high | investigation | The round it comes at (flag 0x200). Set by FIELD@0x386, MP07@0x74e, MP09C@0x6b3, MP10A@0x7df and 27 more scripts; read by FIELD@0x5f63. |
| `0x33d5` | map_event_laps | high | investigation | The lap it comes at (flag 0x400). Set by FIELD@0x38b, MP19C@0x58c, MP09C@0x799, MP10B@0x852 and 11 more scripts; read by FIELD@0x5fb1. |
| `0x343a` | map_object_kinds | high | investigation | What it is. Set by MP05@0x46f, MP06@0x46f, MP07@0x52d, MP08@0x4d8 and 22 more scripts; read by DRAWITEM@0xb3, FIELD@0x1c47. Values: 0 Money, 1 Cards, 2 Something the story needs, 4 A battle with a ship. |
| `0x3502` | map_object_difficulties | high | investigation | On which difficulties it is there, one bit each. Set by MP05@0x474, MP06@0x474, MP07@0x532, MP08@0x4dd and 22 more scripts; read by FIELD@0x533. |
| `0x35ca` | map_object_money | high | investigation | How much money it is, by difficulty. Set by MP05@0x479, MP06@0x479, MP07@0x537, MP08@0x4e2 and 22 more scripts; read by DRAWITEM@0x10a, FIELD@0x1cad. |
| `0x38ea` | map_object_counts | high | investigation | How many cards it gives, or the ship it fights with, by difficulty. Set by MP05@0x47e, MP06@0x47e, MP07@0x53c, MP08@0x4e7 and 22 more scripts; read by DRAWITEM@0x131, FIELD@0x1db0. |
| `0x3c2e` | place_states | high | investigation | What the world map shows of a place, by place id, in bits: 0x1 it may be entered (CHECKCARDEVENT sets it for a place whose map piece, important card 903 + place, is held), 0x2 it is marked, 0x4 its map can be fought, 0x8 the story goes on there. Set by GAMESTART@0x4a7, CHECKCARDEVENT@0x50, SC_DEBUG@0xab1; read by ALLMAP@0x6e5. |
| `0x3cab` | captain_upgrade_costs | high | investigation | What the dock asks for: cell 0 for every step, and cell 1 to 10 more for each of the ten values in the order of captain_dock_hp and on, times the level it is raised to. Set by CHINIT@0x4b; read by DOCKSUB1@0x66e. |
| `0x3cd7` | captain_crew | high | investigation | The crew cards on board, by slot from 1. Set by CHINIT@0x50, CARD@0xee8, CHOICECARD@0x73a, PUTCARD@0x37e and 2 more scripts; read by CARD@0xd02, CHECKCARDEVENT@0xac, CHOICECARD@0xa66, GAMESTART@0x675 and 5 more scripts. |
| `0x3d53` | captain_battle_cards | high | investigation | The battle cards on board, 0 for an empty slot. Set by CHINIT@0x6e, BACKCHP@0x165, CARD@0xefb, CHOICECARD@0x80b and 3 more scripts; read by CARD@0xd15, CHECKCARDEVENT@0xf2, CHOICECARD@0xa79, GAMESTART@0x705 and 5 more scripts. |
| `0x3ee3` | captain_event_cards | high | investigation | The event cards on board. Set by CHINIT@0xd7, BACKCHP@0x1a0, CARD@0xb51, CHOICECARD@0x8ab and 3 more scripts; read by CARD@0x87a, CHECKCARDEVENT@0x138, CHOICECARD@0xa8c, GAMESTART@0x795 and 5 more scripts. |
| `0x4073` | captain_other_cards | high | investigation | The basic weapon and the important cards the captain has. Set by CHINIT@0xff, CARD@0xf21, CHOICECARD@0x911, DOCKSUB2@0x2db and 4 more scripts; read by CARD@0xd3b, CHECKCARDEVENT@0x177, CHOICECARD@0xa9f, GAMESTART@0x3bd and 3 more scripts. |
| `0x4208` | captain_crew_order | high | investigation | Which slot of captain_crew stands at each of the five posts, first to last, 0 for none. The five go into battle. Set by CHINIT@0x5a, CARD@0x914, CHOICECARD@0x1856, SHOPSUB@0x187a and 1 more script; read by CARD@0x19f, CHOICECARD@0x1c0, FIELD@0x31ed, SETENP@0x1c2 and 2 more scripts. |
| `0x421c` | captain_crew_ranks | high | investigation | The rank of each crew card, 0 to 5. Set by CHINIT@0x55, CARD@0x16c5, CHOICECARD@0x783, FIELD@0x3271 and 3 more scripts; read by CARD@0x1401, CHOICECARD@0xcb7, DOCKSUB2@0xbcc, FIELD@0x31fd and 3 more scripts. |
| `0x4298` | captain_crew_progress | high | investigation | 熟練度: how far each is to the next rank, 100 raises it. Set by CARD@0x159b, CHOICECARD@0x7a1, FIELD@0x323b, SHOPSUB@0x1409 and 1 more script; read by CARD@0x220e, CHOICECARD@0xf92, FIELD@0x3230, SHOPSUB@0x23c0 and 1 more script. |
| `0x4314` | captain_battle_card_marks | med | investigation | 1 for a battle card the player marked, so that it is not lost or sold by mistake. Set by CARD@0xab7, CHOICECARD@0x854, SHOPSUB@0x14d5, STORAGE@0xdef; read by BTL@0x10c5, CALCBTL@0x263d, CARD@0xaa5, CHOICECARD@0x1096 and 2 more scripts. |
| `0x44d0` | captain_storage | high | investigation | How many of each card lie in the storage (カード保管所), by card id. Set by DISPOSE@0x830, STORAGE@0x12d6; read by CHECKCARDEVENT@0x199, DISPOSE@0xbab, STORAGE@0xb09. |
| `0x5470` | captain_cards_owned | high | investigation | 1 once the captain had the card: a shop then sells it. Set by BTL@0x362, DISPOSE@0x8f8, GAMESTART@0x697, GETCARD@0x76 and 4 more scripts; read by SHOPSUB@0xa1d, STORAGE@0xaf7, USECARD@0x1eb3, MPEV09A@0x47e and 10 more scripts. |
| `0x6410` | card_seen | high | investigation | 1 once any play had the card; kept in the shared profile, it opens the card in the registry (CDMODE). Set by BTL@0x372, CDMODE@0x769, GAMESTART@0x6a7, PUTCARD@0x2dd and 3 more scripts; read by BTL@0x37e, CDMODE@0x12a5, GAMESTART@0x6b3, PUTCARD@0x2e9 and 3 more scripts. |
| `0x6802` | ship_scene_portraits | med | investigation | The pictures BTL shows for it where EPINIT names some. Set by EPINIT@0x5, SETENP@0x6d; read by BTL@0x13e1. |
| `0x685c` | ship_crew | high | investigation | The crew cards at its five posts. Set by EPINIT@0x2d, CARD@0x13e6, CHOICECARD@0x14de, GETCARDSUB@0x80 and 7 more scripts; read by BTL@0x444, BTLRTN@0x360, CALCBTL@0x44e, GETCARDSUB@0x67 and 10 more scripts. |
| `0x688e` | ship_crew_ranks | high | investigation | Their ranks. Set by EPINIT@0x32, BTL@0xe15, CALCBTL@0xe1b, CARD@0x140c and 8 more scripts; read by BTL@0xeb0, CALCBTL@0x45e, RTN_B002@0x5e, RTN_B003@0x5e and 37 more scripts. |
| `0x68c0` | ship_battle_cards | high | investigation | Its battle cards, 0 for an empty slot. Set by EPINIT@0x37, BTL@0x117c, CALCBTL@0x2660, CARD@0x1447 and 17 more scripts; read by BACKCHP@0x15a, BTL@0x10ae, BTLRTN@0x19d, CALCBTL@0x261d and 12 more scripts. |
| `0x6ca8` | ship_event_cards | high | investigation | Its event cards. Set by EPINIT@0x3c, TITLE@0xb04, BTL@0x91f, CARD@0x1482 and 17 more scripts; read by BACKCHP@0x195, BTL@0x84a, CARD@0x1361, CARDEN@0x62 and 37 more scripts. |
| `0x7090` | ship_shopping | high | investigation | How it buys at a shop (SHOPEN): how many percent of its money, the most money, the most cards. Set by EPINIT@0x41; read by SHOPEN@0x3b0. |
| `0x70ae` | ship_wanted_cards | high | investigation | The cards it wants there, first to last. It does not sell them, and a cell that gives cards gives an enemy one of these. Set by EPINIT@0x46, USECARD@0x1f09; read by GETCARD@0xbe, SHOPEN@0xc8. |
| `0x7112` | ship_wanted_chances | high | investigation | The chance in percent that it buys each. Set by EPINIT@0x4b; read by SHOPEN@0x519. |
| `0x725d` | ship_effects | high | investigation | How many turns an event card's effect still lasts on the ship, by card id, 0 for none. Set by FIELD@0x3a6, STAGECLEAR@0x8b4, BTL@0x7dfa, CALCBTL@0x12a and 4 more scripts; read by BTL@0x11d4, BTLRTN@0x297, CALCBTL@0x14c, CARD@0x263 and 35 more scripts. |
| `0x9988` | won_map_ranks | high | investigation | How it was won: 1 gold, 2 silver, 3 bronze. Set by GAMESTART@0x4d8, INFO@0x3aa, STAGECLEAR@0x7d7; read by INFO@0x953. |
| `0x99a6` | won_map_rounds | high | investigation | In how many rounds. Set by GAMESTART@0x4dd, STAGECLEAR@0x7e3; read by INFO@0x997. |
| `0x99c4` | won_map_enemies_sunk | high | investigation | How many enemies were sunk. Set by GAMESTART@0x4e2, STAGECLEAR@0x7ef; read by INFO@0x9b9. |
| `0x99e2` | won_map_times_sunk | high | investigation | How often the player was. Set by GAMESTART@0x4e7, STAGECLEAR@0x7fb; read by INFO@0x9db. |
| `0x9a00` | won_map_points | high | investigation | How many points it gave (戦績). Set by GAMESTART@0x4ec, STAGECLEAR@0x807; read by INFO@0x9fd. |
| `0x9a1e` | ship_crew_out | high | investigation | 1 for a post whose crew sits out the next battle. Set by FIELD@0x3b2, STAGECLEAR@0x8c0, BTL@0xf82, USECARD@0x1b7e; read by BTL@0x44b, BTLRTN@0x372, CARD@0xdc2, RTN_B035@0xa9 and 2 more scripts. |
| `0x9a50` | tile_max_uses | high | investigation | How many times it works before it is a plain cell, 0 without an end. Set by MP05@0x46, MP06@0x46, MP07@0x46, MP08@0x46 and 26 more scripts; read by FIELD@0x45e9. |
| `0x9b18` | map_cell_uses | high | investigation | How often the cell's kind has worked, against tile_max_uses. Set by FIELD@0x354; read by FIELD@0x1998. |
| `0x9d29` | map_dweller_levels | high | investigation | The level of the 闇住人 on the cell, 1 to 8, 0 for none. Set by FIELD@0x324, USECARD@0x1e58, RTN_M041@0x2b8, RTN_M042@0x92; read by BEUSHULLY@0x6f1, BEUSHULLYEN@0x1d, BEUSHULLYSUB1@0x3ff, BEUSHULLYSUB2@0x193 and 5 more scripts. |
| `0x9f3a` | map_dweller_owners | high | investigation | Whose it is: the ship's number. Set by FIELD@0x318, USECARD@0x1e4c; read by BEUSHULLY@0x701, BEUSHULLYEN@0x2d, BEUSHULLYSUB1@0x3ef, CALCCONTRACT@0x87 and 7 more scripts. |
| `0xa162` | map_event_story_flag_1 | high | investigation | A story flag it needs (flag 0x200000), 0 for none. Set by MP08@0x767, MP10B@0x73f, MP18B@0x816, MP99@0x52d and 10 more scripts; read by FIELD@0x5d21. |
| `0xa1c6` | map_event_story_flag_2 | high | investigation | A story flag it needs (flag 0x200000), 0 for none. Read by FIELD@0x5d53. |
| `0xa22a` | map_event_story_flag_3 | high | investigation | A story flag it needs (flag 0x200000), 0 for none. Read by FIELD@0x5d85. |
| `0xa28e` | turn_abilities | high | investigation | How many crew of the ship in turn have each map ability at work this turn (SETMAPSP draws the chances). Set by FIELD@0x3419, SETMAPSP@0x1bc; read by FIELD@0x201d, MAPRTN@0x1d0, SHOPEN@0xa, SHOPSUB@0x970 and 2 more scripts. |
| `0xa316` | map_rewards | high | investigation | What winning the map gives, by gold, silver and bronze: points, money and up to three cards. Set by EIINIT@0x23, MPEV09A@0x497, MPEV09B@0x1f03, MPEV11C@0x1489 and 2 more scripts; read by STAGECLEAR@0x1e5. |
| `0xa71c` | choice_values | med | investigation | What an entry stands for, which the caller looks up by the answer. Set by ALLMAP@0x944, BASE@0x719, BEUSHULLY@0x11e6, BTL@0x87d and 40 more scripts; read by BUNKI@0x778. |
| `0xa73d` | map_search_seen | med | investigation | Scratch of MVSEEK and MVSEEK2: the cells already looked at. Set by MVSEEK@0x38, MVSEEK2@0x18; read by MVSEEK@0xce, MVSEEK2@0x7b. |
| `0xa94e` | map_steps_to | high | investigation | MVSEEK's answer: how many steps, plus one, lead from each cell to the one asked for, 0 for no way. A ship may take the neighbor with a smaller number. Set by MVSEEK@0x44, RTN_M006@0xba, RTN_M041@0x13b, RTN_M001@0x9c and 9 more scripts; read by FIELD@0x4c54, MVSEEK@0x263, RTN_M001@0x85, RTN_M002@0x11c and 23 more scripts. |
| `0xab5f` | map_steps_from | high | investigation | MVSEEK2's answer: how many steps, plus one, lead from the ship to each cell. Set by MVSEEK2@0x24, FIELD@0x6bb4; read by FIELD@0x6b2a, MVSEEK2@0x1e7, RTN_M014@0x110, RTN_M015@0x16f and 9 more scripts. |
| `0xad9c` | map_cell_screen_x | high | investigation | Where the cell stands on the screen: x. Set by FIELD@0x87; read by CDEFF001@0xa3, CDEFF006@0xb2, CDEFF007@0xea, CDEFF008@0x71 and 17 more scripts. |
| `0xafad` | map_cell_screen_y | high | investigation | Where it stands: y. A height is 15 dots. Set by FIELD@0xfa, WARPD@0x4a0, WARPU@0x512; read by CDEFF001@0xb3, CDEFF006@0xc4, CDEFF007@0xfc, CDEFF008@0x81 and 17 more scripts. |
| `0xb1c1` | usable_cards | high | investigation | CHECKENABLE's answer for all of a ship's cards (card_in_use -1): 1 for each it can use now. Set by CHECKENABLE@0x0; read by RTN_M026@0xc8. |
| `0xb5b3` | dweller_tolls | high | investigation | What an enemy's 闇住人 takes from a ship that stops there, by its level 1 to 8. Set by FIELD@0x16d; read by BEUSHULLYSUB1@0x481, FIELD@0x3cc8. |
| `0xb5bc` | dweller_upgrade_costs | high | investigation | What raising a 闇住人 to a level costs. Set by FIELD@0x172; read by BEUSHULLYSUB1@0x4d6, FIELD@0xe3f, RTN_M040@0x11f. |
| `0xb5c5` | dweller_costs | high | investigation | What trying to take over another's of a level costs, whether it works or not. Set by FIELD@0x177; read by BEUSHULLYSUB1@0x4fd, FIELD@0xe4e, RTN_M040@0x12e. |
| `0xb5ce` | dweller_capture_chances | high | investigation | On how many of the roulette's ten fields one of a level changes its side. Set by FIELD@0x17c; read by BEUSHULLYEN@0x66, BEUSHULLYSUB2@0x1bd. |
| `0xb5ef` | place_scene_script_ids | high | investigation | The script of the place's scene, which ALLMAP runs when the player goes there. Set by AMINIT@0x5; read by ALLMAP@0x6eb. |
| `0xb621` | place_up_neighbors | high | investigation | The place the up key goes to, 0 for none. Set by AMINIT@0x8c; read by ALLMAP@0x77c. |
| `0xb653` | place_down_neighbors | high | investigation | The place the down key goes to, 0 for none. Set by AMINIT@0xa; read by ALLMAP@0x7c5. |
| `0xb685` | place_left_neighbors | high | investigation | The place the left key goes to, 0 for none. Set by AMINIT@0x50; read by ALLMAP@0x80e. |
| `0xb6b7` | place_right_neighbors | high | investigation | The place the right key goes to, 0 for none. Set by AMINIT@0xf; read by ALLMAP@0x857. |
| `0xb6e9` | place_picture_x | high | investigation | Where in the map's pictures its part lies: x. Set by AMINIT@0x14; read by ALLMAP@0x4f0. |
| `0xb71b` | place_picture_y | high | investigation | Where it lies: y. Set by AMINIT@0x19; read by ALLMAP@0x4f7. |
| `0xb74d` | place_x | high | investigation | Where on the screen it is drawn: x. Set by AMINIT@0x1e; read by ALLMAP@0x50c. |
| `0xb77f` | place_y | high | investigation | Where it is drawn: y. Set by AMINIT@0x23; read by ALLMAP@0x513. |
| `0xb7b1` | place_width | high | investigation | How wide it is. Set by AMINIT@0x28; read by ALLMAP@0x4fe. |
| `0xb7e3` | place_height | high | investigation | How high. Set by AMINIT@0x2d; read by ALLMAP@0x505. |
| `0xb815` | place_outline_x | high | investigation | The corners of its outline, in which the cursor finds it: x. Set by AMINIT@0x32; read by ALLMAP@0x13a. |
| `0xbfe5` | place_outline_y | high | investigation | The corners' y. Set by AMINIT@0x37; read by ALLMAP@0x14a. |
| `0xc7b5` | place_outline_counts | high | investigation | How many corners it has. Set by AMINIT@0x3c; read by ALLMAP@0x125. |
| `0xc7e8` | place_has_event | high | investigation | 1 when the place's script has something to offer: ALLMAP clears the array and asks each script (place_entry_asking). Set by ALLMAP@0x6f4, SC_DEBUG@0xc66, SC020@0x77d, SC030@0x77d and 29 more scripts; read by ALLMAP@0x567. |
| `0xc81b` | ship_type_pictures | high | investigation | Its picture on the map. Set by EBINIT@0x5; read by MMODE@0xa, FIELD@0x6ea, TITLE@0xbe1. |
| `0xca0f` | ship_type_battle_pictures | med | investigation | Its pictures in a battle. Set by EBINIT@0x19; read by FIELD@0x713, TITLE@0xc0a. |
| `0xcdf7` | ship_type_portraits | med | investigation | Its pictures in the windows. Set by EBINIT@0xa; read by DOCK@0x9c7, FIELD@0x74e, TITLE@0xc45. |
| `0xd3d3` | ship_type_factions | med | investigation | Whose ship it is, which picks the crew's voices. Set by EBINIT@0x23, BACKCHP@0xc; read by SETENP@0xd4. |
| `0xd5c7` | ship_type_crew_slots | high | investigation | How many crew cards it holds. Set by EBINIT@0x28; read by SETENP@0x3a9. |
| `0xd7bb` | ship_type_battle_slots | high | investigation | How many battle cards. Set by EBINIT@0x2d; read by SETENP@0x3bc. |
| `0xd9af` | ship_type_event_slots | high | investigation | How many event cards. Set by EBINIT@0x32; read by SETENP@0x3cf. |
| `0xdba3` | ship_type_ex | med | investigation | Its EX, which STATUS shows. The captains' own begins at 0 and rises with the points of each map. Read by SETENP@0x3e2. |
| `0xdd97` | ship_type_default_cards | high | investigation | Its basic weapon, which a crew without a card uses. Set by EBINIT@0x37; read by SETENP@0x3f5. |
| `0xdf8b` | ship_type_repair_costs | high | investigation | What coming back after it was sunk costs for each of its levels (回復費用). FIELD looks it up by the ship's number on the map, not by its type. Set by EBINIT@0x3c; read by FIELD@0x36b9. |
| `0xe17f` | ship_type_hp_steps | high | investigation | Its HP: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x41; read by DOCKSUB1@0x315, SETENP@0x43a. |
| `0x10a83` | ship_type_attack_up_steps | high | investigation | Its attack on one that is higher: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x46; read by DOCKSUB1@0x371, SETENP@0x45a. |
| `0x13387` | ship_type_attack_level_steps | high | investigation | Its attack on one at the same height: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x4b; read by DOCKSUB1@0x3cd, SETENP@0x47a. |
| `0x15c8b` | ship_type_attack_down_steps | high | investigation | Its attack on one that is lower: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x50; read by DOCKSUB1@0x429, SETENP@0x49a. |
| `0x1858f` | ship_type_evasion_steps | high | investigation | Its 旋回力, which makes it harder to hit and lets it act first: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x55; read by DOCKSUB1@0x485, SETENP@0x4ba. |
| `0x1ae93` | ship_type_thrust_steps | high | investigation | Its 推進力, which adds to every chance to hit: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x5a; read by DOCKSUB1@0x4e1, SETENP@0x4da. |
| `0x1d797` | ship_type_armor_up_steps | high | investigation | Its armor against blows from above: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x5f; read by DOCKSUB1@0x53d, SETENP@0x4fa. |
| `0x2009b` | ship_type_armor_level_steps | high | investigation | Its armor against blows from the same height: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x64; read by DOCKSUB1@0x599, SETENP@0x51a. |
| `0x2299f` | ship_type_armor_down_steps | high | investigation | Its armor against blows from below: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x69; read by DOCKSUB1@0x5f5, SETENP@0x53a. |
| `0x252a3` | ship_type_protection_steps | high | investigation | Its 加護, the chance of a critical blow: cell 0 the start, cell 1 to 20 what each level adds. A level above 20 adds cell 20 again. Set by EBINIT@0x6e; read by DOCKSUB1@0x651, SETENP@0x55a. |
| `0x27ba7` | start_crew | high | investigation | The crew a captain begins with, by slot from 1. Set by EBINIT@0x73. No script reads it: CHINIT writes captain_crew itself. |
| `0x27bd3` | start_battle_cards | high | investigation | The battle cards a captain begins with. Set by EBINIT@0x87. No script reads it: CHINIT writes captain_battle_cards itself. |
| `0x27c4b` | start_event_cards | high | investigation | The event cards a captain begins with. Set by EBINIT@0xf0. No script reads it: CHINIT writes captain_event_cards itself. |
| `0x27cc3` | start_other_cards | high | investigation | The basic weapon and the important cards a captain begins with. Set by EBINIT@0x118; GAMESTART@0x368 puts them first when it writes captain_other_cards for a new play, and leaves out the important cards of the play before. |
| `0x27ceb` | start_crew_order | high | investigation | Which slot of the crew stands at each of the five posts at the start. Set by EBINIT@0x78. No script reads it: CHINIT writes captain_crew_order itself. |
| `0x27cff` | card_numbers | high | investigation | Its number in the registry of cards, within its kind; 0 for one the registry leaves out. Set by CDINIT@0xf, CHOICECARD@0x1cd1, STATUS@0x9a, STORAGE@0xa79; read by BTL@0x20d3, CARD@0x1bf5, CDMODE@0x77a, CHOICECARD@0x1cf7 and 6 more scripts. |
| `0x280e7` | card_pictures | high | investigation | Its picture. Set by CDINIT@0x5; read by BTL@0x201e, CARD@0x3b6b, CDMODE@0x14a2, CHOICECARD@0x3ec5 and 5 more scripts. |
| `0x284cf` | card_types | high | investigation | What kind of card it is. Set by CDINIT@0xa, CDMODE@0x7a7, CHOICECARD@0x2c94, DISPOSE@0x77b and 5 more scripts; read by BTL@0x348, CARD@0x1f4, CDMODE@0x126c, CHECKENABLE@0x46 and 17 more scripts. Values: 1 Crew, 2 Battle, 3 Event, 4 Important, 5 Monster crew, 6 Ship's basic weapon, 7 Attack only enemies have, 8 Enemy's basic attack. |
| `0x288b7` | crew_genders | med | investigation | For a crew card with a person on it. No script reads it. Set by CDINIT@0x14. Values: 1 A man, 2 A woman. |
| `0x28c9f` | card_tradable | high | investigation | 1 when a shop buys and sells it and it can be disposed of. Set by CDINIT@0x9dc; read by CARD@0x3b1a, CHOICECARD@0x3e74, DISPOSE@0x790, SHOPEN@0x18b and 2 more scripts. |
| `0x29087` | card_rarities | high | investigation | Its rank, 0 to 5: who may use a battle card (a crew's rank has to be as high), what is seized first, and for a crew card the rank it starts at. Set by CDINIT@0x23c, RTN_B003@0x69, RTN_B004@0x69, RTN_B005@0x69 and 20 more scripts; read by CHINIT@0x55, EPINIT@0x1a3a, BTL@0x12b5, CARD@0x1804 and 30 more scripts. |
| `0x2946f` | crew_abilities | high | investigation | For a crew card, the ability it has at each rank (ability table), 0 for none. Set by CDINIT@0x1e; read by CALCBTL@0x46e, CARD@0x2f45, CDMODE@0x1668, CHOICECARD@0x420c and 13 more scripts. |
| `0x2abdf` | crew_ability_chances | high | investigation | How often that ability sets in, in percent, at each rank. Set by CDINIT@0x23, CALCBTL@0x498; read by RTN_B031@0x88, RTN_B032@0x78, RTN_B033@0x78, RTN_B034@0x78 and 1 more script. |
| `0x2c34f` | crew_attack_percents | high | investigation | What a crew makes of an attack's strength at each rank, in percent. Set by CDINIT@0x28; read by CALCBTL@0x2178, CARD@0x3e09, CDMODE@0x168f, CHOICECARD@0x422c and 3 more scripts. |
| `0x2dabf` | crew_hit_bonuses | high | investigation | What a crew adds to an attack's chance to hit at each rank. Set by CDINIT@0x2d; read by CALCBTL@0x210a, CARD@0x3e33, CDMODE@0x16b5, CHOICECARD@0x424b and 3 more scripts. |
| `0x2f22f` | faction_voices | med | investigation | What a ship's crew says in a battle, by the ship's faction: cells 0 to 11 as it strikes or is struck, 12 to 14 at a blow that ends it. Set by CDINIT@0xac; read by CALCBTL@0x1710. |
| `0x32cc7` | card_kinds | high | investigation | For a battle card its reach: 1 対空, 2 水平, 3 対地, 4 全方位, 5 support. For an event card what it is used on: 0 any ship, 7 one enemy, 8 oneself, 9 a cell it is laid on, 10 every ship, 11 one's own force, 12 all enemies, 13 nothing, it works while it is held. Set by CDINIT@0x471a, BTLRTN@0x1b4, CALCBTL@0x671, RTN_B002@0x34 and 5 more scripts; read by BTL@0x10de, BTLRTN@0x1c2, CALCBTL@0x115, CARD@0x238 and 45 more scripts. |
| `0x330af` | card_act_again_flags | high | investigation | 使用後行動選択: 1 when the ship may still act after it used the card on the map. Set by CDINIT@0x9c9e; read by CARD@0xbe1, FIELD@0x283e, MAPRTN@0x1ec. |
| `0x33497` | card_powers | high | investigation | A battle card's strength; an event card's effect in percent where it has one. Set by CDINIT@0x471f; read by FIELD@0x2215, CALCBTL@0x221f, BTL@0x19d1, CARD@0x40be and 12 more scripts. |
| `0x3387f` | card_shots | high | investigation | How many times it strikes. Set by CDINIT@0x4724; read by BTL@0x19e5, CALCBTL@0x2259, CARD@0x40d2, CDMODE@0x1938 and 7 more scripts. |
| `0x33c67` | card_hits | high | investigation | Its chance to hit, in percent, before the ships' and the crew's own part. Set by CDINIT@0x4729; read by BTL@0x1b1a, CALCBTL@0x1a9, CARD@0x4207, CDMODE@0x1a6d and 5 more scripts. |
| `0x3404f` | card_criticals | high | investigation | What it adds to the chance of a critical blow. Set by CDINIT@0x472e, STORAGE@0x28e3; read by BTL@0x1b2e, CALCBTL@0x1b7, CARD@0x421b, CDMODE@0x1a81 and 4 more scripts. |
| `0x34437` | card_speeds | high | investigation | Its speed, -12 to 21: the higher one acts first in a battle. Set by CDINIT@0x4774, STORAGE@0x27e0; read by BTL@0x1a2b, CALCBTL@0x19b, CARD@0x4118, CDMODE@0x197e and 13 more scripts. |
| `0x3481f` | card_defenses_up | high | investigation | What a support card adds to the armor against blows from above. Set by CDINIT@0x920d; read by CALCBTL@0x1d3. |
| `0x34c07` | card_defenses_level | high | investigation | The same against blows from the same height. Set by CDINIT@0x9212; read by CALCBTL@0x1e1. |
| `0x34fef` | card_defenses_down | high | investigation | The same against blows from below. Set by CDINIT@0x9217, CALCBTL@0x1ef. |
| `0x353d7` | card_durabilities | high | investigation | 耐久率: the chance in percent that the card is kept after it was used, and that an effect with it goes on. Set by CDINIT@0x4733, STATUS@0x87e; read by BTL@0x90a, CALCBTL@0x25e4, FIELD@0x1c4, USECARD@0x2892. |
| `0x357bf` | card_repairs | high | investigation | How much HP it gives back: a support card's in points, an event card's in percent. Set by CDINIT@0x8cb3; read by FIELD@0x1ff4, CALCBTL@0x2573, RTN_B037@0x42, RTN_B038@0xb1 and 3 more scripts. |
| `0x35ba7` | card_durations | high | investigation | How many turns its effect lasts. Set by CDINIT@0x9032; read by CALCBTL@0x135, FIELD@0x1b6, USECARD@0x272e. |
| `0x35f8f` | card_battle_effects | med | investigation | What BTL plays for it: the picture of its effect. Set by CDINIT@0x4738; read by CALCBTL@0x13b2. |
| `0x36377` | card_battle_effect_kinds | low | investigation | How that effect moves. Set by CDINIT@0x473d; read by CALCBTL@0x13c9. |
| `0x3675f` | card_battle_effect_values | low | investigation | A number that goes with it. Read by CALCBTL@0x13e0. |
| `0x36b47` | card_sounds | high | investigation | The sound of its effect. Set by CDINIT@0x4742; read by CALCBTL@0x1586. |
| `0x36f2f` | card_prices | high | investigation | What a shop asks for it. Set by CDINIT@0xa83, SHOPSUB@0xa9e; read by DOCKSUB2@0x2a7, RTN_B009@0x7e, RTN_B010@0x7e, SHOPEN@0x63. |
| `0x37317` | card_sell_prices | high | investigation | What a shop pays for it. Set by CDINIT@0xa88, DISPOSE@0x857; read by SHOPEN@0x7f, SHOPSUB@0xba8. |
| `0x37709` | map_ship_battle_pictures | med | investigation | Its pictures in a battle. Set by FIELD@0x71e, TITLE@0xc15; read by BTL@0x1401. |
| `0x3771d` | map_ship_portraits | med | investigation | Its pictures in the windows. Set by FIELD@0x759, TITLE@0xc50; read by BTL@0x13c1, STATUS@0xbc7. |
| `0x3773b` | ability_kinds | high | investigation | Where it works. Set by SPINIT@0xa; read by CALCBTL@0x47e, SETMAPSP@0x232. Values: 0 None, 1 In a battle, 2 On the map. |
| `0x37b23` | combo_crew | high | investigation | Which crew cards have to act in one battle for the combination attack (合体攻撃). Set by SPINIT@0x15e; read by CALCBTL@0x1b1b. |
| `0x37c1d` | combo_max_hp_percents | high | investigation | At or below how many percent of its HP the ship has to be. Set by SPINIT@0x168; read by CALCBTL@0x1ae9. |
| `0x37c4f` | combo_cards | high | investigation | The card the combination attack is, 451 to 480. Set by SPINIT@0x159, CALCBTL@0x1085; read by CALCBTL@0x156f. |
| `0x37c81` | combo_effects | med | investigation | How BTL plays it. Set by SPINIT@0x16d, BTL@0x33cd. |
| `0x37cb3` | combo_pictures | med | investigation | The pictures it shows of the crew, cells 1 to 3. Set by SPINIT@0x172, BTL@0x3382; read by BTL@0x3335. |
| `0x37d7b` | combo_name_pictures | low | investigation | The picture of its name. Set by SPINIT@0x181; read by BTL@0x3ba2. |
| `0x37dae` | effect_pictures | high | investigation | The picture of the effect a card or an event has on the map, by the same id as the card. Set by EFINIT@0x0, CDEFF577@0x15; read by CDEFF001@0x1c, CDEFF006@0x15, CDEFF007@0x15, CDEFF011@0x15 and 8 more scripts. |
| `0x38196` | effect_motions | med | investigation | How its frames lie in the picture and follow each other. Set by EFINIT@0x5; read by CDEFF001@0x2a, CDEFF006@0x23, CDEFF007@0x23, CDEFF011@0x23 and 8 more scripts. |
| `0x3857e` | effect_strengths | med | investigation | How strongly it is laid over the map, 0 to 16. Set by EFINIT@0xa; read by CDEFF001@0x5d3, CDEFF006@0x3e8, CDEFF007@0x245, CDEFF011@0x344 and 8 more scripts. |
| `0x38966` | effect_frame_times | med | investigation | How many milliseconds a frame stays. Set by EFINIT@0xf; read by CDEFF001@0x4c9, CDEFF006@0x293, CDEFF007@0x1ae, CDEFF011@0x226 and 8 more scripts. |
| `0x38d4e` | effect_sounds | high | investigation | Its sound. Set by EFINIT@0x14; read by CDEFF001@0x46, CDEFF006@0x27a, CDEFF007@0x3f, CDEFF008@0x583 and 13 more scripts. |
| `0x3917f` | map_card_shown | med | investigation | The laid card as it is drawn. Set by BADEV@0xcff, FIELD@0x348, USECARD@0x297c, MPEV18B@0x1e03 and 27 more scripts; read by DRAWITEM@0x3c7, DRAWTRAP@0x305, FIELD@0x7f30. |
| `0x39395` | routine_map_actions | high | investigation | What each step on the map does: the number of its script, RTN_M001 to RTN_M045, 0 for the end of the list. Set by RTINIT@0x0; read by MAPRTN@0x165. |
| `0x39b65` | routine_map_chances | high | investigation | The chance in percent that the step is tried. Set by RTINIT@0x5; read by MAPRTN@0x14c. |
| `0x3a335` | routine_map_values_a | high | investigation | Its first number: a ship, a force, a cell, a card or a share of HP, as the step's script reads it. Set by RTINIT@0xa, RTN_M004@0x1b, RTN_M005@0x1b; read by RTN_M002@0x1b, RTN_M003@0x1b, RTN_M006@0x1b, RTN_M007@0x1b and 29 more scripts. |
| `0x3ab05` | routine_map_values_b | high | investigation | Its second number: a ship, a force, a cell, a card or a share of HP, as the step's script reads it. Set by RTINIT@0x78; read by RTN_M011@0x2b, RTN_M012@0x2b, RTN_M013@0x2b, RTN_M023@0xa1 and 12 more scripts. |
| `0x3b2d5` | routine_map_values_c | high | investigation | Its third number: a ship, a force, a cell, a card or a share of HP, as the step's script reads it. Set by RTINIT@0x7d; read by RTN_M013@0x3b, RTN_M034@0xaf, RTN_M035@0xaf, RTN_M038@0xaf and 3 more scripts. |
| `0x3baa5` | routine_battle_actions | high | investigation | What each step in a battle does: the number of its script, RTN_B001 to RTN_B040, 0 for the end of the list. Set by RTINIT@0x3949; read by BTLRTN@0x3ed. |
| `0x3c275` | routine_battle_chances | high | investigation | The chance in percent that it is tried. Set by RTINIT@0x3944; read by BTLRTN@0x3d4. |
| `0x3ca45` | routine_battle_values_a | high | investigation | Its first number: a card, an ability or a share of HP. Set by RTINIT@0x3980; read by RTN_B013@0x4, RTN_B014@0x4, RTN_B015@0x4, RTN_B016@0x4 and 20 more scripts. |
| `0x3d215` | routine_battle_values_b | high | investigation | Its second number: a card, an ability or a share of HP. Set by RTINIT@0x3985; read by RTN_B014@0x14, RTN_B015@0x14, RTN_B016@0x14, RTN_B017@0x14 and 13 more scripts. |
| `0x3d9e5` | routine_battle_values_c | high | investigation | Its third number: a card, an ability or a share of HP. Read by RTN_B018@0x24, RTN_B019@0x24, RTN_B020@0x24, RTN_B021@0x24 and 1 more script. |
| `0x3e1cd` | step_first_crew | high | investigation | The crew of the first ship that act in each step. Set by CALCBTL@0xa; read by BTL@0x3d51, CALCBTL@0x1b55. |
| `0x3e1ff` | step_second_crew | high | investigation | The crew of the second ship that act in each step. Set by CALCBTL@0xf; read by BTL@0x3e16, CALCBTL@0x2054. |
| `0x3e231` | step_first_effects | med | investigation | Which of its side_effect_* cells each of their cards plays. Set by CALCBTL@0x14; read by BTL@0x40d3. |
| `0x3e263` | step_second_effects | med | investigation | Which of its side_effect_* cells each of their cards plays. Set by CALCBTL@0x19; read by BTL@0x4220. |
| `0x3e295` | step_first_abilities | high | investigation | The abilities at work for the first ship in each step. Set by CALCBTL@0x23; read by BTL@0x2e9c, CALCBTL@0x56c. |
| `0x3e2c7` | step_second_abilities | high | investigation | The abilities at work for the second ship in each step. Set by CALCBTL@0x28; read by BTL@0x2f38, CALCBTL@0x5fd. |
| `0x3e399` | step_sounds | med | investigation | The sounds and voices of the step. Set by CALCBTL@0x5f; read by BTL@0x7c39, CALCBTL@0x15d7. |
| `0x3e449` | gallery_pictures | med | investigation | The gallery's pictures by page and variant (CGLIST). Set by CGLIST@0x0, CGMODE@0x42; read by TITLE@0xd3b and 1 more script. |
| `0x3f097` | gallery_scenes | med | investigation | The gallery's scenes (HLIST). Set by HLIST@0x0, HMODE@0x30; read by HMODE@0x1b. |
| `0x3f100` | save_pictures | high | investigation | MOINIT's table: a scene's picture and the small one SAVE shows for it. Set by MOINIT@0x0; read by SAVE@0x1076. |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM3 runs next, once a pass of its loop. EUSHULLY and HMODE set 10 for the scenes they show again. Set by ALLMAP@0x9cf, FIELD@0x9394, MPSC05@0x27a7, MPSC06@0x2cd9 and 90 more scripts; read by AROUNDMES@0x3b, BADEV@0x1148, BASE@0x3b, BEUSHULLY@0x3b and 187 more scripts. Values: 1 Scene, 2 World map, 3 Map, 4 Battle on its own, 10 Recollection. |
| `0xc` | pad_buttons | med | investigation | The joystick button of each of the six input actions, which SYSTEM3 maps with op 0x107. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xad; read by CONFIG@0x19e6, SYSTEM3@0x134. |
| `0x2d4` | current_scene_script_id | high | investigation | The script id of the scene SYSTEM3 runs in mode 1. A scene that ends sets the next one, and so does the world map for the place entered. Set by ALLMAP@0x9db, FIELD@0x9399, TITLE@0x85e, SC070@0x6ec47 and 8 more scripts; read by SYSTEM3@0x428, TITLE@0xace. |
| `0x2d5` | scene_window_picture | high | investigation | ADV背景壁紙, the picture of a scene's frame: A (0x7d4) or B (0x4b9e). An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0x88, CONFIG@0x9ab, SYSTEM3@0xa7 and 1 more script; read by AROUNDMES@0xc38, BADEV@0x26e, BEUSHULLY@0x9d5, CALLBACK_LOAD@0xf3 and 115 more scripts. |
| `0x2d6` | message_window_picture | high | investigation | The message window's picture, which SYSTEM3 loads into surface 0x11 (0x7d5). Set by CALLBACK_LOAD@0x8b, SYSTEM3@0xaa and 1 more script; read by CALLBACK_LOAD@0xf8, SYSTEM3@0x113 and 1 more script. |
| `0x2f6` | scene_screen_kind | high | investigation | What surface 4 holds behind a scene: 0 the frame picture with a background on it, 1 an event picture (shown from scene_picture_y down), 2 another picture of the whole screen. Set by AROUNDMES@0x16a79, BASE@0x22b4, BEUSHULLY@0x365f, CHECKMES@0x16a86 and 147 more scripts; read by AROUNDMES@0x16b3b, BADEV@0x1164, BASE@0x964, BEUSHULLY@0x3721 and 183 more scripts. |
| `0x2fa` | message_window_shown | high | investigation | Which message windows are on the screen, so that a redraw draws them too: 0 none, 1 the lower one, 2 the upper one as well. Set by AROUNDMES@0x643, BADEV@0x76, BASE@0x643, BEUSHULLY@0x643 and 155 more scripts; read by AROUNDMES@0x324, BADEV@0x133c, BASE@0x324, BEUSHULLY@0x324 and 186 more scripts. |
| `0x2fb` | message_window_shown_before | med | investigation | message_window_shown as it was before the window was hidden. Set by AROUNDMES@0x63e, BASE@0x63e, BEUSHULLY@0x63e, CHECKMES@0x63e and 129 more scripts; read by AROUNDMES@0x671, BASE@0x671, BEUSHULLY@0x671, CHECKMES@0x671 and 129 more scripts. |
| `0x78e` | portrait_center_layer | med | investigation | How the center portrait is drawn: 1 dimmed, behind the half-black sheet, 2 in front of it, 0 not at all. Set by AROUNDMES@0x16a93, BASE@0x92b, BEUSHULLY@0xa39, CHECKMES@0x16aa0 and 147 more scripts; read by AROUNDMES@0x16c1c, BADEV@0x1245, BASE@0xa45, BEUSHULLY@0x3802 and 182 more scripts. |
| `0x78f` | portrait_left_layer | med | investigation | The same for the left one. Set by AROUNDMES@0x16aa0, BASE@0x926, BEUSHULLY@0xa1c, CHECKMES@0x16aad and 147 more scripts; read by AROUNDMES@0x16bb0, BADEV@0x11d9, BASE@0x9d9, BEUSHULLY@0x3796 and 182 more scripts. |
| `0x790` | portrait_right_layer | med | investigation | The same for the right one. Set by AROUNDMES@0x16aad, BASE@0x930, BEUSHULLY@0xa3e, CHECKMES@0x16aba and 147 more scripts; read by AROUNDMES@0x16be6, BADEV@0x120f, BASE@0xa0f, BEUSHULLY@0x37cc and 182 more scripts. |
| `0x79e` | message_surface | med | investigation | The surface the message is written on. Set by AROUNDMES@0xa45, BADEV@0x7b, BADEVMES@0x1ca, BASE@0x1f35 and 158 more scripts; read by AROUNDMES@0x614, BADEV@0x1500, BADEVMES@0x1bc, BASE@0x614 and 189 more scripts. |
| `0x7a1` | map_script_self | high | investigation | The map script's own id, which it writes first; nobody reads it. Set by MP05@0x0, MP06@0x0, MP07@0x0, MP08@0x0 and 26 more scripts. |
| `0x7a2` | map_script_id | high | investigation | The script of the map to play (MP...), which the scene before it sets and FIELD calls to build the map. Set by SC_DEBUG@0x92a4, TITLE@0x9f6, SC020@0x18499, SC030@0x1f63a and 23 more scripts; read by FIELD@0x3c6, TITLE@0x9f9 and 1 more script. |
| `0x7a3` | map_ground_picture | med | investigation | The picture under the cells (surface 0x2b). Set by MP05@0xf, MP06@0xf, MP07@0xf, MP08@0xf and 33 more scripts; read by FIELD@0x6f23, MP24@0x93b, MPEV08@0xb3e, MPEV10B@0x134d and 5 more scripts. |
| `0x7a4` | map_upper_picture | low | investigation | A second picture over it (surface 0x2d), 0 for none. Set by MP05@0x14, MP06@0x14, MP07@0x14, MP08@0x14 and 33 more scripts; read by FIELD@0x6f3c, MP24@0x956, MPEV08@0xb59, MPEV10B@0x1368 and 5 more scripts. |
| `0x7a5` | map_chip_picture | med | investigation | The picture the cells are cut from (surface 0x2e). Set by MP05@0x19, MP06@0x19, MP07@0x19, MP08@0x19 and 33 more scripts; read by CDEFF001@0x2d5, CDEFF008@0x2a3, CDEFF538@0x2b2, CDEFF577@0xf1 and 12 more scripts. |
| `0x7a6` | map_cloud_picture | high | investigation | The clouds that drift over the map (surface 0x2f), 0 for none. Set by MP05@0x1e, MP06@0x1e, MP07@0x1e, MP08@0x1e and 33 more scripts; read by DRAWEFFECT@0xb, FIELD@0x6f5c, MP24@0x98c, MPEV08@0xb8f and 6 more scripts. |
| `0x7a7` | map_guide_picture | low | investigation | Another picture of the map (surface 0x2c). Set by MP05@0x23, MP06@0x23, MP07@0x23, MP08@0x23 and 33 more scripts; read by FIELD@0x6f28, MP24@0x9a7, MPEV08@0xbaa, MPEV10B@0x13b9 and 5 more scripts. |
| `0x7aa` | map_event_script_id | high | investigation | The script FIELD calls for the map's events (MPEV...). Set by MP05@0x32, MP06@0x32, MP07@0x32, MP08@0x32 and 26 more scripts; read by FIELD@0x606e. |
| `0x7ab` | map_part_pictures | med | investigation | The pictures of parts of the map that come and go. Set by MP05@0x3ed, MP06@0x3ed, MP07@0x433, MP08@0x456 and 26 more scripts; read by FIELD@0x7005. |
| `0x7b7` | map_cloud_direction | high | investigation | Which of four ways they drift, 1 to 4. Set by MP05@0x2d, MP06@0x2d, MP07@0x2d, MP08@0x2d and 26 more scripts; read by DRAWEFFECT@0x27, FIELD@0x80af. |
| `0x3c0a` | map_draw_flags | low | investigation | What of the map is drawn this frame, one bit each. Set by CARD@0xbfb, FIELD@0x29b, GOODEV@0x931; read by FIELD@0xa0c. |
| `0x3c0b` | map_input_flags | low | investigation | What the ship in turn may do and what a card or a cell asked of FIELD, one bit each: 0x1 the field's menu is open, 0x2 one of its pages, 0x4 the ship moves, 0x8 the heights are offered, 0x20 the save card opens SAVE, 0x100 another ship is moved first, 0x200 the storage opens, 0x400 the shop, 0x800 a battle, 0x10000 and 0x20000 the map information; the highest bit is on for a ship the scripts move. Set by CARD@0xbf6, FIELD@0x296, GOODEV@0x927, USECARD@0x21f; read by CHECKENABLE@0x313, FIELD@0x8c5, SELTARGET@0x17ee. |
| `0x3c0c` | text_font | med | investigation | Which of the scripts' fonts is set, so that each sets it only when it differs: 0 the message text, 8 the map's windows. Set by ADDMONEY@0x32c, ALLMAP@0x8c7, AROUNDMES@0xa7c, BADEV@0xb2 and 123 more scripts; read by ADDMONEY@0x30d, ALLMAP@0x8a2, AROUNDMES@0xa57, BADEV@0x8d and 123 more scripts. |
| `0x3c19` | checkpoint_mask | high | investigation | The bits of every checkpoint of the map: a ship that has them all and comes to its start has made a lap. Set by FIELD@0x2a0; read by FIELD@0x1968, GOODEV@0x826, RTN_M045@0x22, USECARD@0xed0. |
| `0x3c1a` | map_state | med | investigation | Where FIELD stands with the map: 0 to be built, 1 in play, 2 given back by a load. Set by FIELD@0x6a7, MPSC05@0x27ac, MPSC06@0x2cde, MPSC07@0x26f5 and 49 more scripts; read by FIELD@0x223. |
| `0x3c25` | map_bgm | high | investigation | The track the map plays, which comes back after a battle or a scene. Set by FIELD@0x220; read by FIELD@0x2e37, JUDGE@0x5a5, MPSC05@0x27bb, MPSC06@0x2ced and 25 more scripts. |
| `0x3c26` | menu_order | med | investigation | Which buttons MENU's ring has and in what order; the caller writes it, and 0 ends it. Set by ALLMAP@0xf, BASE@0x6ca, CALLBACK_LOAD@0x1d, FIELD@0x216 and 60 more scripts; read by MENU@0x780, MENUMOVE@0x87. |
| `0x3c6a` | current_place_id | high | investigation | The place on the world map the player is at or the world map asks for. Set by ALLMAP@0x73b; read by ALLMAP@0x6ef, SC_DEBUG@0xc66, SC020@0x77d, SC030@0x77d and 29 more scripts. |
| `0x3c7f` | captain_default_card | high | investigation | The ship's basic weapon. Set by CHINIT@0x14, BACKCHP@0x3c, DOCK@0x8b3; read by DOCK@0x667, DOCKSUB2@0x283, SETENP@0x11c. |
| `0x4203` | chosen_captain | high | investigation | Whose play it is: 0 ガウェン, 1 パティ, 2 ベンベスター, 3 マシスト. The first index of every captain_* cell, and the ship of the same id. Set by GAMESTART@0x53f, SC_DEBUG@0x798, TITLE@0xaf5 and 1 more script; read by ADDMONEY@0x468, BACKCHP@0x0, BTL@0x271, CALCBTL@0x263d and 100 more scripts. |
| `0x67f8` | ship_forces | high | investigation | Its force, 1 to 4, and 0 for no ship: ships of one force do not fight each other. Set by EPINIT@0x0, SETENP@0x55, ADDUNIT@0x35, FIELD@0x29d5 and 1 more script; read by BTL@0x1cb5, CALCBTL@0x215c, CALCCONTRACT@0xb3, CDEFF008@0x4ad and 22 more scripts. |
| `0x6816` | ship_types | high | investigation | Its type (ship_type table). The player's is the captain. Set by EPINIT@0xa, SETENP@0x5a; read by AROUNDMES@0x6cd, CHECKMES@0x6cd, FIELD@0x6d7, GAMEOVERMES@0x6cd and 14 more scripts. |
| `0x6848` | ship_map_routines | high | investigation | The routine that moves it on the map (routine table). Set by EPINIT@0x23; read by MAPRTN@0x109. |
| `0x6852` | ship_battle_routines | high | investigation | The routine that picks its cards in a battle. Set by EPINIT@0x28; read by BTLRTN@0x324. |
| `0x7176` | ship_factions | med | investigation | Its faction, whose voices its crew has. Set by SETENP@0x5; read by BACKCHP@0x13, BTL@0x1fc, CALCBTL@0x1709. |
| `0x71a8` | ship_default_cards | high | investigation | Its basic weapon. Set by SETENP@0x123 and 1 more script; read by BACKCHP@0x43, BTL@0xd37, BTLRTN@0x16d, RTN_B007@0x57 and 3 more scripts. |
| `0x7220` | turn_order | high | investigation | The ships in the order of their turns. Set by FIELD@0x4912, SETENP@0x0, ADDUNIT@0xa, RTN_M007@0x52 and 1 more script; read by APFIELD@0x1cf, CDEFF001@0x7f, CDEFF008@0x3f, CDEFF538@0x4e and 26 more scripts. |
| `0x722b` | ship_x | high | investigation | The cell it is on: x. Set by FIELD@0x390, ADDUNIT@0x1d, GOODEV@0x8ab, USECARD@0x3fd and 1 more script; read by APFIELD@0x1db, BEUSHULLY@0x6d9, BEUSHULLYEN@0x5, BEUSHULLYSUB1@0x3d7 and 63 more scripts. |
| `0x7235` | ship_y | high | investigation | The cell it is on: y. Set by FIELD@0x395, ADDUNIT@0x29, CDEFF597@0x302, GOODEV@0x8b7 and 4 more scripts; read by APFIELD@0x1e9, BEUSHULLY@0x6e5, BEUSHULLYEN@0x11, BEUSHULLYSUB1@0x3e3 and 63 more scripts. |
| `0x7249` | ship_directions | high | investigation | Where it looks and goes: 1 up, 2 right, 3 down, 4 left. Set by ADDUNIT@0x71, APFIELD@0x235, CDEFF593@0x3f0, CDEFF597@0x31c and 18 more scripts; read by CDEFF001@0x255, CDEFF006@0x88, CDEFF007@0xc0, CDEFF008@0x223 and 15 more scripts. |
| `0x996d` | ship_checkpoints | high | investigation | The checkpoints it passed on this lap, one bit each. Set by FIELD@0x3b7, GOODEV@0x81f, USECARD@0xee3; read by FIELD@0x1961, RTN_M045@0x1b, USECARD@0xec9. |
| `0x9981` | difficulty | high | investigation | How strong the enemies are, 0 to 3: their levels are 0, 1, 2 and 4 higher, and money lying on a map is taken from the column of this number. Set by GAMESTART@0x50c; read by BTL@0x301, DRAWITEM@0x10a, FIELD@0x3d2, INFO@0x6f3 and 2 more scripts. |
| `0xa2f2` | turn_ability_posts | med | investigation | The ability at work at each of the five posts, for the names shown at a turn's start. Set by FIELD@0x341e, SETMAPSP@0x1c1; read by FIELD@0x90fb, SETMAPSP@0x45. |
| `0xa2f8` | portrait_effect | high | investigation | ADVエフェクト 顔: how a scene's portraits come and go. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xb4f, SYSTEM3@0xc8; read by CONFIG@0xb54, ECA101@0x0, ECA102@0x0, ECA103@0x0 and 20 more scripts. Values: 0 豪華, 1 標準, 2 無し. |
| `0xa325` | save_picture | med | investigation | The picture of the scene in play, by which SAVE finds the small one of the slot (save_pictures). Set by MPSC06@0xe07d, MPSC07@0x2d6b9, MPSC09C@0x20ff3, MPSC10A@0x11945 and 71 more scripts; read by SAVE@0x1070. |
| `0xa326` | cards_after_map | high | investigation | Cards a map's end keeps for the next scene to give. Set by SC_DEBUG@0x613a, SC000@0x22ec6, SC020@0x174f3, SC030@0x5834b and 22 more scripts. |
| `0xa32e` | target_use | med | investigation | What SELTARGET's choice is for, which picks its words. Set by CARD@0xb08, FIELD@0x1336, GOODEV@0x148e; read by SELTARGET@0x5d3. |
| `0xa719` | face_picture | high | investigation | The picture of the face to load, which its caller sets for SETAM1 and SETAM2. Set by AROUNDMES@0xc81, BASE@0x1ee4, BEUSHULLY@0xb10, CHECKMES@0xc81 and 83 more scripts; read by DOCK@0x1c, FIELD@0x1488, SETAM1@0x0, SETAM2@0x0. |
| `0xa726` | choice_flags | low | investigation | How BUNKI shows the question, in bits: 0x4 with it one entry is a way out by the right button, 0x10 at choice_x and choice_y. Set by ALLMAP@0x8cc, BASE@0x708, BTL@0x8db, BUNKI@0x2f and 6 more scripts; read by BUNKI@0x2f, BUNKIMOVE@0x63, SAVE@0x10e7. |
| `0xa735` | small_choice_flags | low | investigation | How SBUNKI shows the question. Set by SAVE@0x8d8, SBUNKI@0xadb, SELTARGET@0x183f, STORAGE@0x11a2; read by SBUNKI@0x100, SBUNKIMOVE@0x63. |
| `0xa738` | arg_card | high | investigation | What a caller hands over: a card to show or to give, or an amount of money. Set by AROUNDMES@0xc42, BADEV@0x5a6, BASE@0x1dab, BEUSHULLY@0xac2 and 161 more scripts; read by ADDMONEY@0x0, ADDMONEYEN@0x0, ADDUNIT@0x0, AROUNDMES@0xc55 and 145 more scripts. |
| `0xad71` | arg_x | med | investigation | The cell an effect plays on: x. Set by FIELD@0x4774, USECARD@0x1190, MPEV07@0x829, MPEV08@0xe44 and 15 more scripts; read by ADDUNIT@0x24, CDEFF014@0x161, CDEFF538@0x49f, CDEFF615@0x161. |
| `0xad72` | arg_y | med | investigation | The cell it plays on: y. Set by FIELD@0x4779, USECARD@0x1195, MPEV07@0x82e, MPEV08@0xe49 and 15 more scripts; read by ADDUNIT@0x30, CDEFF014@0x166, CDEFF538@0x464, CDEFF615@0x166. |
| `0xad75` | map_event_in_play | high | investigation | The event FIELD asks the map's event script for. Set by FIELD@0x1907; read by FIELD@0x2260, MPEV05@0x0, MPEV06@0x0, MPEV07@0x0 and 27 more scripts. |
| `0xad86` | search_x | high | investigation | The cell MVSEEK and MVSEEK2 begin at: x. Set by FIELD@0x13c5, RTN_M001@0x22, RTN_M002@0xdf, RTN_M003@0xc6 and 27 more scripts; read by MVSEEK@0x0, MVSEEK2@0x0, RTN_M015@0x199, RTN_M016@0x23a and 4 more scripts. |
| `0xad87` | search_y | high | investigation | The cell they begin at: y. Set by FIELD@0x13d1, RTN_M001@0x2e, RTN_M002@0xe4, RTN_M003@0xcb and 27 more scripts; read by MVSEEK@0x5, MVSEEK2@0x5, RTN_M015@0x199, RTN_M016@0x23a and 4 more scripts. |
| `0xad89` | routine_done | high | investigation | What the steps have settled this turn, in bits: 0x1 where to go, 0x2 rise, 0x4 sink, 0x8 a card used, 0x10 a 闇住人. Set by BTLRTN@0x0, FIELD@0x274c, MAPRTN@0xd7, RTN_M001@0xb4 and 42 more scripts; read by CHECKENABLE@0xf50, FIELD@0x273b, MAPRTN@0x1b4, RTN_M014@0x0 and 27 more scripts. |
| `0xad8b` | card_page_kind | med | investigation | What the page of cards is open for: at a shop 0 buys and 1 sells, at home the storage. Set by SHOP@0x1019, STORAGE@0x51b; read by BASE@0x87b, CARD@0x1bb, CHOICECARD@0x1dc, SHOPSUB@0x63 and 1 more script. |
| `0xad8c` | cards_given | high | investigation | The cards PUTCARD puts away: into the ship's slots on a map, to the captain at home. Set by FIELD@0x1b9f, GETCARD@0x164, SC_DEBUG@0x613a, STAGECLEAR@0x61e and 52 more scripts; read by CHOICECARD@0x2c6f, GETCARDSUB@0x37, PUTCARD@0x2c1. |
| `0xad90` | cards_lost | high | investigation | The cards LOSTCARD took from a ship. Set by FIELD@0x1b20, LOSTCARD@0xb, USECARD@0xd89, LOSTCARDSUB@0x16e and 2 more scripts; read by FIELD@0x1b16. |
| `0xad99` | moving_ship_direction | high | investigation | The way it looks as it is drawn. Set by FIELD@0x4a54; read by FIELD@0x7838. |
| `0xb5a9` | card_targets | high | investigation | CHECKENABLE's answer for one card: the ships it can be used on. Set by CHECKENABLE@0x5; read by BADEV@0xe28, FIELD@0x6177, GOODEV@0x14d1, RTN_M028@0x150 and 15 more scripts. |
| `0xb5ee` | menu_direct_page | med | investigation | The page of the menu a key asked for, 1 to 7: MENU opens it at once and clears this. Set by ALLMAP@0x3bf, AROUNDMES@0x574, BASE@0x574, BEUSHULLY@0x574 and 134 more scripts; read by MENU@0x73. |
| `0x376ff` | map_ship_pictures | high | investigation | The picture on the map of each ship in play, from its type. Set by FIELD@0x6e3, TITLE@0xbda; read by FIELD@0x6f98. |
| `0x37dad` | effect_in_play | high | investigation | The effect MAPANIME and the CDEFF scripts play. Set by FIELD@0x19db, GOODEV@0x812, USECARD@0x20d; read by CDEFF001@0xe, CDEFF006@0x7, CDEFF007@0x7, CDEFF008@0x7 and 13 more scripts. |
| `0x39137` | effect_ships | high | investigation | The ships. Set by CDEFF007@0x2ba, CDEFF009@0x7, CDEFF011@0x3ea, CDEFF013@0x3f0 and 7 more scripts; read by CDEFF007@0x95, CDEFF011@0x7d, CDEFF013@0x95, CDEFF014@0x95 and 7 more scripts. |
| `0x39152` | effect_from_x | med | investigation | The cell each was on before: x (the whirlwinds that change the ships' places). Set by CDEFF593@0x67b, USECARD@0x1be0; read by CDEFF593@0x421, USECARD@0x1c92. |
| `0x3915b` | effect_from_y | med | investigation | Its y. Set by CDEFF593@0x680, USECARD@0x1bfa; read by CDEFF593@0x42d, USECARD@0x1cb3. |
| `0x3916d` | effect_from_direction | med | investigation | The way it looked. Set by CDEFF593@0x68a, USECARD@0x1c14; read by USECARD@0x1cd4. |
| `0x39392` | routine_id | high | investigation | The routine at work. Set by BTLRTN@0x2fb, MAPRTN@0x101; read by BTLRTN@0x333, MAPRTN@0x115, RTN_B013@0x4, RTN_B014@0x4 and 57 more scripts. |
| `0x39393` | routine_step | high | investigation | Its step. Set by BTLRTN@0x420, MAPRTN@0x1a5; read by RTN_B013@0x4, RTN_B014@0x4, RTN_B015@0x4, RTN_B016@0x4 and 55 more scripts. |
| `0x39394` | routine_card | high | investigation | The card a battle step chose, 0 for none. Set by BTLRTN@0x5, RTN_B001@0x30, RTN_B002@0xcc, RTN_B003@0xce and 37 more scripts; read by BTLRTN@0x42f, RTN_B037@0xd1, RTN_B038@0x140. |
| `0x3e1b5` | battle_side | high | investigation | Whose cards are chosen: 0 the first ship's, 1 the second's. Set by BTL@0x3dc; read by BTLRTN@0x38b, RTN_B035@0x4, RTN_B036@0x4. |
| `0x3e1b6` | battle_post | high | investigation | For which of the five posts. Set by BTLRTN@0x343; read by BTLRTN@0x34b, RTN_B002@0x5e, RTN_B003@0x5e, RTN_B004@0x5e and 36 more scripts. |
| `0x3e1b7` | battle_hand | high | investigation | What the routine may still choose from: the basic weapon in cell 0, which stays, and five battle cards drawn from the ship's own that reach the other ship. Set by BTLRTN@0x168, RTN_B002@0xd8, RTN_B003@0xda, RTN_B004@0xda and 36 more scripts; read by RTN_B001@0x4, BTLRTN@0x273, RTN_B002@0x21, RTN_B003@0x21 and 37 more scripts. |
| `0x3e1be` | battle_attacker | high | investigation | The ship that began it; on the map the ship whose turn it is. Set by BADEV@0xbb6, FIELD@0x775, GOODEV@0xa79, STAGECLEAR@0x517 and 2 more scripts; read by ADDMONEY@0x413, ADDMONEYEN@0x1c, AROUNDMES@0x6cd, BADEV@0x7da and 116 more scripts. |
| `0x3e1bf` | battle_defender | high | investigation | The ship it fights. Set by BADEV@0xbc3, FIELD@0x2b4, TITLE@0xb77, USECARD@0xca2; read by BTL@0x1e7, BTLRTN@0xe0, CALCBTL@0x82, FIELD@0x2b79 and 31 more scripts. |
| `0x3e1c0` | card_user | med | investigation | The ship it is used on, and the ship whose page or cards a script works with. Set by BADEV@0x7da, BTL@0x3e1, FIELD@0x1afb, GOODEV@0x817 and 60 more scripts; read by BADEV@0xbb6, BTLRTN@0xd2, CARD@0xb13, CARDEN@0x9 and 95 more scripts. |
| `0x3e1c1` | card_in_use | high | investigation | The event card being used, 0 for none. Set by BADEV@0xaf5, CARD@0x1c, FIELD@0x11ef, GOODEV@0xa19 and 35 more scripts; read by BTL@0x90a, CARD@0xb27, CARDEN@0x3, CHECKENABLE@0x1b and 7 more scripts. |
| `0x3e1c2` | battle_cards | high | investigation | The card each side set at each post, 0 for none. Set by BTL@0x3d7, BTLRTN@0x43d, CALCBTL@0x352, RTN_B035@0x3f9 and 1 more script; read by BTLRTN@0x38b, CALCBTL@0xfe, RTN_B035@0x4, RTN_B036@0x4. |
| `0x3e385` | step_combos | high | investigation | The combination attack of the step (combo table), 0 for none. Only the player has them. Set by CALCBTL@0x78; read by BTL@0x25f0, CALCBTL@0x1070. |
| `0x3e38f` | step_kinds | high | investigation | What the step is. Set by CALCBTL@0x7d; read by BTL@0x23d8, CALCBTL@0x16cc. Values: 0 Blows, 1 Support cards, 2 Crew that do not fight (abilities 24 and 25). |
| `0x3e415` | side_effect_pictures | med | investigation | The pictures of the effects each side's cards play, each card once (card_battle_effects). Set by CALCBTL@0x69; read by BTL@0x2da6. |
| `0x3e41f` | side_effect_kinds | low | investigation | How each moves. Set by CALCBTL@0x6e; read by BTL@0x4106. |
| `0x3e429` | side_effect_values | low | investigation | The number that goes with it. Set by CALCBTL@0x73; read by BTL@0x40e3. |
| `0x3e439` | battle_winner | high | investigation | The ship that won, 0 when neither did better (JUDGE, where both live). Set by FIELD@0x2b66, JUDGE@0x12e; read by FIELD@0x2b98, JUDGE@0x4d7. |
| `0x3e43a` | battle_loser | high | investigation | The one that lost. Set by FIELD@0x2dfe, JUDGE@0x133; read by FIELD@0x2ba4. |
| `0x3e43b` | ships_sunk | med | investigation | The ships sunk this turn, whose events FIELD still has to run. Set by FIELD@0x2d2; read by FIELD@0x3316. |
| `0x3e446` | turn_index | high | investigation | The place in turn_order of the ship whose turn it is. Set by FIELD@0x796; read by CDEFF001@0x7f, CDEFF008@0x3f, CDEFF538@0x4e, CDEFF577@0x6a and 3 more scripts. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x30b` | story_flags | high | investigation | The story's flags, one cell each. A scene has those from its number on: SC020 sets 20 as it begins and 21 as it ends. 500 is set by the four islands' scenes, 501 to 504 say which captain is played, 505 to 610 are what happened on the maps, and an important card's id (901 to 952) that it was had (PUTCARD). GAMESTART clears them for a new play. Set by GAMESTART@0x341, SHOP@0xbb8, BEUSHULLY@0xabd, MPSC07@0x2cf52 and 65 more scripts; read by CDMODE@0x16e, GAMESTART@0x332, SPEND01@0x1966, GAMEOVER@0x220 and 59 more scripts. |
| `0x6f3` | scene_flags | high | investigation | Flags of the scene in play alone. A chapter's script clears all 100 as it starts. Set by SC_DEBUG@0x6d8, SC000@0x6d8, SC020@0x6d8, SC030@0x6d8 and 30 more scripts; read by SC250@0x7d8, SC330@0x760, SC335@0x760, SC340@0x760 and 1 more script. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | Each slot's first line: the chapter or the map. Set by SAVE@0xbf9; read by SAVE@0xc13. |
| `GS 0x64` | save_places | high | investigation | Each slot's second line: the place. Set by SAVE@0xc2b; read by SAVE@0xc45. |
| `GS 0xc8` | chapter_name | high | investigation | The chapter's name, which SAVE writes to the slot and INFO shows. Set by SC_DEBUG@0x752, SC000@0x76f, SC020@0x793, SC030@0x793 and 13 more scripts; read by INFO@0x69b, SAVE@0x117a. |
| `GS 0xc9` | place_name | high | investigation | The place's name, SAVE's second line of a slot. Set by ALLMAP@0x76a, SC_DEBUG@0x757, SPEND01@0x44e6, SPEND03@0x988e and 35 more scripts; read by SAVE@0x11dc. |
| `GS 0xca` | speaker_names | high | investigation | Who speaks in each of the two message windows. Set by AROUNDMES@0xc61, BASE@0x1eb5, BEUSHULLY@0xae1, CALLBACK_TEXT@0xa7 and 130 more scripts; read by AROUNDMES@0x16d79, BADEV@0x13a2, BADEVMES@0x1ef6, BASE@0xba2 and 186 more scripts. |
| `GS 0xcc` | stored_speaker_name | med | investigation | The first speaker's name as it was when the page was kept for the text view. Set by AROUNDMES@0x1784e, BADEVMES@0x1ef6, BASE@0x30da, BEUSHULLY@0x4434 and 153 more scripts; read by CALLBACK_TEXT@0x88. |
| `GS 0xcd` | map_name | high | investigation | The map's name. Set by ALLMAP@0x765, STAGECLEAR@0x88a, MP05@0x5, MP06@0x5 and 28 more scripts; read by SAVE@0x119e, STAGECLEAR@0x7d2. |
| `GS 0xce` | map_code | high | investigation | The map's number and letter in its scripts' names: 05, 09A, 19D. EPINIT and EIINIT know the map by it. Set by TITLE@0xb88, MP05@0xa, MP06@0xa, MP07@0xa and 27 more scripts; read by BADEV@0x4e2, BADEVMES@0x165, BTL@0x1eb, EIINIT@0x32 and 9 more scripts. |
| `GS 0xcf` | ship_names | high | investigation | The ship's name. EPINIT writes one where it is not the type's. Set by SETENP@0xcf, EPINIT@0x72; read by BACKCHP@0x7, BEUSHULLYSUB1@0x494, BTL@0x14fd, FORT@0x305 and 4 more scripts. |
| `GS 0xd9` | won_map_names | high | investigation | The map's name. Set by GAMESTART@0x4c9, STAGECLEAR@0x7cb; read by INFO@0x943. |
| `GS 0xf7` | next_goal_text | med | investigation | Where the story goes on, in words, for INFO. Set by MPSC06@0x7de71, MPSC08@0x2da24, SC_DEBUG@0x75c, SC000@0xb05 and 9 more scripts; read by INFO@0x6c2. |
| `GS 0xf8` | map_goal_texts | high | investigation | The goal of the map in words, two lines. EIINIT writes the seven for the map's code, MAPINFO shows them. Set by EIINIT@0x0, MPEV10A@0xe78, MPEV25@0x8dc; read by MAPINFO@0x1b9. |
| `GS 0xfa` | map_gold_condition_text | high | investigation | What it takes to win it with gold. Set by EIINIT@0xa; read by MAPINFO@0x21d. |
| `GS 0xfb` | map_silver_condition_text | high | investigation | With silver. Set by EIINIT@0xf; read by MAPINFO@0x226. |
| `GS 0xfc` | map_bronze_condition_text | high | investigation | With bronze. Set by EIINIT@0x14; read by MAPINFO@0x22f. |
| `GS 0xfd` | map_defeat_texts | high | investigation | How the map is lost. Set by EIINIT@0x19, MPEV25@0x8e1; read by MAPINFO@0x1cb. |
| `GS 0xff` | map_object_names | high | investigation | The object's name, for the hint at the cursor. Set by MP05@0x46a, MP06@0x46a, MP07@0x528, MP08@0x4d3 and 22 more scripts; read by FIELD@0x6a44. |
| `GS 0x132` | choice_texts | high | investigation | The entries of BUNKI's question, and the lines of MES's page. Set by ALLMAP@0x620, BASE@0x70d, BEUSHULLY@0x11da, BTL@0x871 and 45 more scripts; read by BUNKI@0xda, BUNKIMOVE@0x5, MES@0x43. |
| `GS 0x13c` | small_choice_texts | high | investigation | The entries of SBUNKI's question, on the pages of SAVE, STORAGE and SELTARGET. Set by SAVE@0x8eb, SELTARGET@0x1803, STORAGE@0x11a7; read by SBUNKI@0xa2, SBUNKIMOVE@0x5. |
| `GS 0x146` | place_names | high | investigation | The place's name. Set by AMINIT@0x0; read by ALLMAP@0x627. |
| `GS 0x178` | ship_type_names | high | investigation | The ship's name. Those of 0 to 3 are the captains' own. Set by EBINIT@0x0, BACKCHP@0x0; read by EPINIT@0x3d7, DOCK@0xea1, SETENP@0xc8. |
| `GS 0x36c` | card_names | high | investigation | The card's name. Set by CDINIT@0x0, SELTARGET@0x5dd, STATUS@0x872; read by BADEVMES@0x15e7, GOODEVMES@0x1891, BTL@0x863, RTN_M031@0x32f and 37 more scripts. |
| `GS 0x754` | card_rank_names | high | investigation | What the card is called at each rank: a crew card's six ranks. For the others the first alone is its kind in words (移動, 休み, 地図の欠片 …), by which effects of one kind find each other. Set by CDINIT@0x19, STATUS@0x91e; read by BTL@0xee5, CARD@0x3d05, CDMODE@0x15fb, CHOICECARD@0x41b4 and 5 more scripts. |
| `GS 0x1ec4` | card_texts | high | investigation | Its lines of text. Set by CDINIT@0xf7; read by BTL@0x1b6d, CARD@0x3fba, CDMODE@0x1820, CHOICECARD@0x4385 and 4 more scripts. |
| `GS 0x45d4` | ability_names | high | investigation | The ability's name (特殊能力), 1 to 34. Set by SPINIT@0x0; read by CARD@0x2f63, CDMODE@0x1678, CHOICECARD@0x421c, DISPOSE@0x18a9 and 11 more scripts. |
| `GS 0xd0` | — | med | auto-shape | string-table (written by SETENP) |
| `GS 0xd1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xd8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0xf9` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0xfe` | — | med | auto-shape | string-table (written by EIINIT) |
| `GS 0x100` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x101` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x102` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x103` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x104` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x105` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x106` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x107` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x108` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x109` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x10a` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x10b` | — | med | auto-shape | string-table (written by MP05) |
| `GS 0x10c` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x10d` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x10e` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x10f` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x110` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x111` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x112` | — | med | auto-shape | string-table (written by MP06) |
| `GS 0x113` | — | med | auto-shape | string-table (written by MP08) |
| `GS 0x114` | — | med | auto-shape | string-table (written by MP08) |
| `GS 0x115` | — | med | auto-shape | string-table (written by MP10A) |
| `GS 0x116` | — | med | auto-shape | string-table (written by MP18A) |
| `GS 0x117` | — | med | auto-shape | string-table (written by MP18A) |
| `GS 0x118` | — | med | auto-shape | string-table (written by MP18B) |
| `GS 0x147` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x148` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x149` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x14f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x150` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x151` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x152` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x153` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x154` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x155` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x156` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x157` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x158` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x159` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x15f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x179` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x182` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x183` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x184` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x185` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x186` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x187` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x188` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x189` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x190` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x191` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x192` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x193` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x194` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x195` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x196` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x197` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x198` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x199` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x19f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x36f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x370` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x371` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x372` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x373` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x374` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x375` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x376` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x377` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x378` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x379` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x37a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x37b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x37c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x37d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x37e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x37f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x380` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x381` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x382` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x383` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x384` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x385` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x386` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x387` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x388` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x389` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x38a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x38b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x38c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x38d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x38e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x38f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x390` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x391` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x39f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x403` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x404` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x405` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x406` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x407` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x408` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x409` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x40a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x40b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x40c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x40d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x417` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x418` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x419` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x41a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x420` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x421` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x422` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x423` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x424` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x425` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x426` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x427` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x428` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x429` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x430` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x431` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x432` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x433` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x435` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x436` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x437` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x438` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x439` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x499` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x49a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x49b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x49c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x49d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x49e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x49f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x500` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x501` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x502` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x503` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x504` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x505` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x507` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x509` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x50a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x50b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x50c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x50e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x50f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x510` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x511` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x512` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x513` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x514` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x515` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x516` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x517` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x518` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x52f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x530` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x531` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x532` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x533` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x534` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x535` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x536` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x537` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x538` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x539` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x53f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x540` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x541` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x542` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x543` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x544` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x545` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x546` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x547` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x548` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x549` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x54a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x54b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x54c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x561` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x562` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x563` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x564` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x565` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x566` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x567` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x568` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x569` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x56a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x56b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x56c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x56d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x56e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x56f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x570` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x571` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x572` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x573` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x574` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x575` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x576` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x577` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x578` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x579` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x57f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x580` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x581` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x582` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x583` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x584` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x585` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x586` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x587` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x588` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x589` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x58f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x590` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x591` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x592` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x593` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x594` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x595` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x596` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x597` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x598` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x599` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x59f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x6f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x6f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x6f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x6f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x6ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x700` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x701` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x702` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x703` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x704` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x705` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x706` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x707` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x708` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x709` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x70f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x710` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x711` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x712` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x713` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x714` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x715` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x716` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x717` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x718` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x719` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x71f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x720` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x721` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x722` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x723` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x724` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x765` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x767` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x768` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x769` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x76f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x770` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x771` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x772` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x773` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x774` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x775` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x776` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x777` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x779` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x77f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x780` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x781` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x782` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x783` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x785` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x786` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x787` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x788` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x789` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x78a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x78b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x796` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x797` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x798` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x79a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x79c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x79f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7af` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x7b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x7ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x800` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x801` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x802` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x803` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x804` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x805` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x806` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x807` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x808` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x809` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x80f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x810` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x811` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x812` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x813` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x815` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x816` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x817` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x818` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x819` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x81c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x81d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x81e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x81f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x822` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x823` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x824` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x825` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x828` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x829` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x82a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x82b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x82c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x82d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x82e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x82f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x830` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x831` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x833` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x834` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x835` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x836` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x837` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x886` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x887` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x888` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x889` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x88f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x890` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x891` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x892` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x893` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x894` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x895` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x896` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x897` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x898` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x899` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x89a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x89b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x89c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x89d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x89e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x89f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x8b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x8cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x8e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x8fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x8ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x900` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x901` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x902` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x903` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x904` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x905` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x906` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x907` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x908` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x909` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x90e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x90f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x914` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x915` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x91a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x91b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x920` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x921` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x926` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x927` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x92c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x92d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x92e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x92f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x930` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x931` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x932` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x933` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x934` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x935` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x936` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x937` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x938` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x939` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x93a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x93b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x93c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x93d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x93e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x93f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x9b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x9ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x9ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x9ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x9ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa02` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xa03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa04` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xa05` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xa06` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa08` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa17` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xa1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xa35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xade` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xae4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xaea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xaf0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xaf6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xafc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xb02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb08` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xb0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb56` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xb5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xb74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xb9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xba4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbaa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbbc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbc2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbc8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbe0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbe6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbf2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbf8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xbfe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xc28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xe80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xe8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xe92` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xe98` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xe9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xea4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xeaa` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xeb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xeb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xebc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xec2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xec8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xece` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xed4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xeda` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xee0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xee6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xeec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xef2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xef8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xefe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf04` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf22` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xf28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xf94` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xf9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfa0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfa6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0xfac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfb2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfb8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfbe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfc4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfd0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfdc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfe2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfe8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xfee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xff4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0xffa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1000` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1006` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x100c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1012` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1018` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x101e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1024` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x102a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1030` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1036` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x103c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1042` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1048` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x104e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1054` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x105a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1060` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1066` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x106c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1072` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1078` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x107e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1084` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x108a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1090` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1096` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x109c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x10b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x10fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1102` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1108` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x110e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1114` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x111a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1120` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1126` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x112c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1132` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1138` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x113e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1144` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x114a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1150` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1156` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x115c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x11e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x11ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x11f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x11f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x11fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1204` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x120a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1210` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1216` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x121c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1222` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1228` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x122e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1234` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x123a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1240` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1246` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x124c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1252` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1258` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x125e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1264` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x126a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1270` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1276` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x127c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1282` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1288` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x128e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1294` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1312` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1318` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x131e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1324` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x132a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1330` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1336` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x133c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1342` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1348` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x134e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1354` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x135a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1360` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1366` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x136c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1372` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1378` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x137e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1384` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x138a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1390` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1396` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x139c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x13fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1402` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1408` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x140e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1414` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x141a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1420` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1426` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x142c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1432` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1438` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x143e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1444` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x144a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1450` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1456` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x145c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1462` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1468` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x146e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1474` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x147a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1480` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1486` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x148c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1492` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1498` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x149e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x14fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1504` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x150a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1510` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1516` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x151c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1522` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1528` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x152e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1534` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x153a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1540` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1546` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x154c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1552` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1558` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x155e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1564` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x156a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1570` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1576` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x157c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1582` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1588` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x158e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1594` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x159a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x15c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1c96` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1c9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ca2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ca8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cae` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1cb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cc6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ccc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cd2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cd8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1cde` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1ce4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cf0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1cf6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1cfc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d08` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d20` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d26` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d32` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d56` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d68` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d74` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d80` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1d98` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x1d9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1da4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ece` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ecf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ed0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ed1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ed2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ed8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ed9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1eda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1edb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1edc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ee2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ee3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ee4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ee5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1eec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1eed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1eee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1eef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ef0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ef6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ef7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ef8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ef9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1efa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f04` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f1e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f20` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f21` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f2a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f32` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f3c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1f9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fa0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fa1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fa2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fa3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fa4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1faa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fb5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fbe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fc1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fc8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fcb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fd2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fd3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fd5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fdc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fdd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fe6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fe7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fe8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fe9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1fea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ff0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ff1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ff2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ff3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ff4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ffa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ffb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ffc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ffd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x1ffe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2004` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2005` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2006` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2007` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2008` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x200e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x200f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2010` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2011` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2012` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2018` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2019` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x201a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x201b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2022` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2023` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2024` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2025` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2026` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x202c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x202d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x202e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x202f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2030` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2033` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2036` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2037` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2038` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2039` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x203a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x20e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x20f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x20ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2100` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2101` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2102` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2108` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2109` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x210a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2112` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2113` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2114` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2115` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x211c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x211d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x211e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2126` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2127` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2128` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2129` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2130` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2131` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2132` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x213a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x213b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x213c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2144` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2145` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2146` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x214e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x214f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2150` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2158` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2159` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x215a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2162` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2163` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2164` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2165` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x216c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x216d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x216e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2176` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2177` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2178` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2180` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2181` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2182` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2183` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x218a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x218b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x218c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x218d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2194` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2195` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2196` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2197` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2198` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x219e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x219f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x21c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x21dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x21f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x22fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x22ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2300` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2306` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2307` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2308` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2309` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x230a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2310` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2311` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2312` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2313` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2314` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x231a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x231b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x231c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x231d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x231e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2324` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2325` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2326` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2327` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2328` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x232e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x232f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2330` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2331` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2338` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2339` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x233a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x233b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x233c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2342` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2343` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2344` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2345` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2346` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x234c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x234d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x234e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x234f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2350` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2356` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2357` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2358` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2359` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2360` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2361` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2362` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2363` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x236a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x236b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x236c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x236d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2374` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2375` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2376` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2377` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x237e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x237f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2380` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2381` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2382` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2388` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2389` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x238a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x238b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x24e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x24ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x24f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2501` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x250b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2515` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2579` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2583` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x258d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2597` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x25ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x25b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x25d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x25fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2605` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x260f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2619` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2623` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x262d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2637` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2641` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x264b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2655` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x265f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2669` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2673` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x267d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2687` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2691` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x269e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x269f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x26d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2a86` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2a87` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2a88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2a9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aa9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aaa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aaf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ab9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2abb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2abc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2abd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2abe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ac8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2acb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2acc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2acd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ace` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2acf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ad8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2adb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2adc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ade` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2adf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ae0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ae1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ae2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ae3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ae4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ae5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ae6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ae8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ae9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aeb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aec` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2aed` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2aee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2af7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2af8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2af9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2afa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2afc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2afd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2afe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2aff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b00` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b01` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b04` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b06` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b08` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b14` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b15` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b1e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b21` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b24` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b26` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b28` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b30` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b31` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b32` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b3b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b3c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b40` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b42` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b43` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b46` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b47` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b50` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b51` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b52` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b53` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2b54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b63` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b94` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2b9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ba9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2baa` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bab` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bad` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bb5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bb8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bbb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bbc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bbd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bbe` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bc8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bcb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bcc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bcf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bd0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bd1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bd2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bd3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bd5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bd8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bd9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bdb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bdc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bdd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bdf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2be7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2be8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2be9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bf1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2bf2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bf9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bfa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bfd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2bfe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c04` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c05` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c06` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c07` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c08` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c18` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c19` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c1e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c20` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c21` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c24` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c26` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c30` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c32` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c3c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c68` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c72` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c73` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c74` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c75` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c90` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c94` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2c9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2c9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ca5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ca6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ca8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2caa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cae` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2caf` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cb8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cb9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cbb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cbc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cbe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cc3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cc4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ccb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ccc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ccd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cce` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ccf` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cd5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2cd8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cd9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cdc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cdd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cdf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ce0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ce1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ce2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ce3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ce4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ce6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ce7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ce8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ce9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ceb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ced` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cf8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cfa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cfb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cfc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cfd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cfe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2cff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d04` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d05` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d06` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d08` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d20` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d24` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d26` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d2a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d30` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d58` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d59` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d62` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d63` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d64` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d65` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d76` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d77` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d80` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d81` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d94` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d97` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d98` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2d9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2d9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2da8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2dab` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2dac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2daf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2db9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dbb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dbc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dbd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dcc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dcd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dcf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dd9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ddb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ddd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2de8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2deb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ded` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2def` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2df8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2dfa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dfb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dfc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dfe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2dff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e02` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e03` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e04` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e05` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e06` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e08` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e16` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e17` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e1e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e20` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e21` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e24` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e26` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e28` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e2a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e30` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e31` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e32` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e34` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e35` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e3b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e3c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e48` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e52` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e60` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e62` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e63` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e66` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e67` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e70` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e71` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e72` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e73` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2e74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e94` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2e9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ea9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eaa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ead` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eaf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eb9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ebc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ebd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ebe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ebf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec0` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ec2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ec9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eca` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ecb` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ecc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ecd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ece` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ed5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ed6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ed8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2edb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2edc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2edd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ede` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2edf` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ee0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ee8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ee9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eeb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ef0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ef1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ef2` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ef3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ef5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2ef6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ef8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2ef9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2efa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2efb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2efc` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2efd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2eff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f00` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f02` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f04` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f05` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f06` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f10` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f11` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f14` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f1c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f1e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f20` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f21` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f22` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f24` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f25` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f26` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f27` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f28` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f2a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f2c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f2e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f30` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f31` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f32` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f34` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f38` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f39` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f3b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x2f3c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f63` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x2f85` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3069` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3073` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x307d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3087` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3091` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x309b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30af` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x30b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x30c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x30cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x30d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x30ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3109` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3113` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x311d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3127` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3131` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x313b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3145` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x314f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3159` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3163` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x316d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3177` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3181` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x318b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3256` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3257` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3258` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x325d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x325e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3260` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3261` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3267` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3268` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x326a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x326b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x326c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x326d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3271` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3272` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3274` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3275` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3276` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x327b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x327c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x327e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x327f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3280` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3285` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3286` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3288` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3289` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x328a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x328f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3290` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3292` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3293` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3294` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3299` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x329a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x329c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x329d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x329e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x32fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3300` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3301` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3302` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3303` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3304` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3307` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3308` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x330a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x330b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x330c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3311` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3312` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3314` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3315` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3316` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3317` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x331b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x331c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x331e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x331f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3320` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3321` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3325` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3326` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3328` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3329` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x332a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x332b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x332f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3330` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3332` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3333` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3334` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3335` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3339` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x333a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x333c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x333d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x333e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x333f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3343` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3344` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3346` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3347` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3348` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3349` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x334d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x334e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3350` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3351` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3352` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3353` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3357` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3358` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x335a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x335b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x335c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x335d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3361` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3362` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3364` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3365` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3366` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3367` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x336b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x336c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x336e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x336f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3370` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3375` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3376` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3378` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3379` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x337a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x337b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x337f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3380` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3382` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3383` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3384` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3385` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3386` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3387` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3389` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x338a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x338c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x338d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x338e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x338f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3393` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3394` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3396` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3397` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3398` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3399` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x339d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x339e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x33f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x33ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3401` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3402` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3404` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3405` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3406` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3407` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3408` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3409` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x340b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x340c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x340e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x340f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3410` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3411` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3412` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3413` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3415` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3416` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3418` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3419` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x341a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x341b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x341c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x341d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x341f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3420` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3422` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3423` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3424` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3425` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3426` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3427` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3429` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x342a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x342c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x342d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x342e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x342f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3430` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3431` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3433` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3434` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3436` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3437` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3438` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x343b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x343d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x343e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3440` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3441` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3442` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3443` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3444` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3445` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3447` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3448` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344e` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x344f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3451` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3452` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3454` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3455` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3456` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3457` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3458` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3459` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x345b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x345c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x345e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x345f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3460` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3461` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3462` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3463` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3465` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3466` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3468` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3469` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x346a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x346b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x346c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x346d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x346f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3470` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3472` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3473` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3474` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3475` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3479` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x347a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x347c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x347d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x347e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x347f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3483` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3484` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3486` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3487` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3488` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3489` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x348d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x348e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3490` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3491` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3492` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3493` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3494` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3497` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3498` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x349a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x349b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x349c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x349d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x349e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x34ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3500` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3501` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3505` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3506` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3508` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3509` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x350a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x350b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x350c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x350d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x350f` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3510` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3512` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3513` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3514` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3515` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3516` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3519` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x351a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x351c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x351d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x351e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x351f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3520` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3521` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3522` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3523` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3524` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3526` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3527` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3528` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3529` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x352a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x352d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x352e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3530` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3531` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3532` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3533` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3534` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3537` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3538` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x353f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3541` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3542` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3544` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3545` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3546` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3547` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x354b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x354c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x354e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x354f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3550` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3555` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3556` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3558` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3559` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x355a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x355b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x355c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x355d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x355f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3560` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3562` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3563` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3564` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3565` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3566` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3567` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3569` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x356a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x356c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x356d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x356e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x356f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3570` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3573` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3574` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3576` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3577` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3578` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3579` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x357a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x357b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x357d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x357e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3580` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3581` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3582` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3583` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3584` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3587` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3588` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x358f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3591` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3592` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3594` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3595` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3596` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3597` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3598` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3599` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x359b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x359c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x359e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x359f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x35fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x35ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3600` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3602` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3603` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3604` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3605` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3606` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3609` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x360a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x360c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x360d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x360e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x360f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3610` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3611` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3613` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3614` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3616` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3617` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3618` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x361d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x361e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3620` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3621` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x3622` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3623` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3624` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3627` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3628` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x362a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x362b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x362c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x362d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x362e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3631` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3632` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3634` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3635` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3636` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3637` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3638` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3639` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x363b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x363c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x363e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x363f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3640` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3641` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3642` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3643` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3645` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3646` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3648` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3649` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x364f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3650` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3652` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3653` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3654` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3655` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3656` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3657` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3659` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x365a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x365c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x365d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x365e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x365f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3663` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3664` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3666` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3667` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3668` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3669` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x366a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x366b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x366d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x366e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3670` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3671` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3672` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3673` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3674` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3675` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3677` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3678` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x367f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3680` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3681` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3682` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3684` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3685` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3686` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3687` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x368b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x368c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x368e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x368f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3690` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3691` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3695` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3696` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3698` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x3699` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x369a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x369b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x369f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x36dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x41f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4200` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4201` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4202` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x420a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x420b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x420c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4214` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4215` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4216` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4217` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4218` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x4219` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x421e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x421f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4220` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4221` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4222` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4223` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4228` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4229` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x422a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x422b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x422c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4232` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4233` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4234` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4235` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4236` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4237` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x423c` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x423d` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x423e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4246` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4247` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4248` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4250` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4251` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4252` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4253` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x425a` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x425b` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x425c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4264` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4265` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4266` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x426e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x426f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4270` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4278` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4279` | — | med | auto-shape | string-table (written by CDINIT) |
| `0x427a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4282` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4283` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4284` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x428c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x428d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x428e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4296` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4297` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42c9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42ca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x42fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4304` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4305` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4306` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x430e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x430f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4310` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4318` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4319` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x431a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x431b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4322` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4323` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4324` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4325` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x432c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x432d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x432e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x432f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4336` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4337` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4338` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4339` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4340` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4341` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4342` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4343` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x434a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x434b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x434c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x434d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x434e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4354` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4355` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4356` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4357` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4358` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x435e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x435f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4360` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4361` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4362` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4368` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4369` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x436a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4372` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4373` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4374` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x437c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x437d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x437e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4386` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4387` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4388` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4390` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4391` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x4392` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x439a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x439b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x439c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x43f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x45d5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45d6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45d7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45d8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45d9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45da` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45db` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45dc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45dd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45de` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45df` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45e9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45ea` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45eb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45ec` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45ed` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45ee` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45ef` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x45f6` | — | med | auto-shape | string-table (written by SPINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x2` | window_closing | high | investigation | 0 while a menu or a question slides in, 1 while it slides out: the caller sets it for MENUMOVE, BUNKIMOVE and SBUNKIMOVE. Set by BUNKI@0x5d1, MENU@0x405, MES@0x425, SBUNKI@0x504; read by BUNKIMOVE@0x15e, MENUMOVE@0xa9, SBUNKIMOVE@0xc9. |
| `0x3` | options_initialized | high | investigation | 1 once the options were stored in the shared profile: SYSTEM3 writes their defaults on the first run and reads them back on every other. Set by CALLBACK_LOAD@0x7e, SYSTEM3@0x8b and 1 more script; read by CALLBACK_LOAD@0x81, SYSTEM3@0x8e and 1 more script. |
| `0x2d3` | save_questions_shown | high | investigation | セーブロードの確認: 1 makes SAVE ask before it saves over, loads or deletes. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x1006, SYSTEM3@0x9b; read by CONFIG@0x100b, SAVE@0x7ad, SYSTEM3@0x100. |
| `0x2f2` | scene_portrait_center_shown | high | investigation | 1 while a portrait stands in the center. Set by AROUNDMES@0x16a8e, BASE@0x22c9, BEUSHULLY@0x3674, CHECKMES@0x16a9b and 145 more scripts; read by AROUNDMES@0x16c15, BADEV@0x123e, BASE@0xa3e, BEUSHULLY@0x37fb and 182 more scripts. |
| `0x2f3` | scene_portrait_left_shown | high | investigation | 1 while a portrait stands at the left. Set by AROUNDMES@0x16a9b, BASE@0x1dfe, BEUSHULLY@0xa17, CHECKMES@0x16aa8 and 147 more scripts; read by AROUNDMES@0x16ba9, BADEV@0x11d2, BASE@0x9d2, BEUSHULLY@0x378f and 182 more scripts. |
| `0x2f4` | scene_portrait_right_shown | high | investigation | 1 while a portrait stands at the right. Set by AROUNDMES@0x16aa8, BASE@0x22e3, BEUSHULLY@0x368e, CHECKMES@0x16ab5 and 147 more scripts; read by AROUNDMES@0x16bdf, BADEV@0x1208, BASE@0xa08, BEUSHULLY@0x37c5 and 182 more scripts. |
| `0x2f5` | scene_background_shown | med | investigation | Not 0 while a background picture stands on surface 5 over the frame picture. Set by AROUNDMES@0x16a81, BASE@0x22bc, BEUSHULLY@0x3667, CHECKMES@0x16a8e and 147 more scripts; read by AROUNDMES@0x16b8f, BADEV@0x11b8, BASE@0x9b8, BEUSHULLY@0x3775 and 182 more scripts. |
| `0x2f7` | face_1_shown | med | investigation | 1 while the face at the message window's left is shown. Set by AROUNDMES@0x9e8, BADEV@0x1e, BASE@0x1ed0, BEUSHULLY@0x785 and 165 more scripts; read by AROUNDMES@0x17084, BADEV@0x16ad, BASE@0xead, BEUSHULLY@0x3c6a and 184 more scripts. |
| `0x2f8` | face_2_shown | med | investigation | 1 while the second face is shown. Set by AROUNDMES@0x9fa, BADEV@0x30, BASE@0x2302, BEUSHULLY@0x797 and 163 more scripts; read by AROUNDMES@0x171a8, BADEV@0x17d1, BASE@0xfd1, BEUSHULLY@0x3d8e and 183 more scripts. |
| `0x2fc` | window_side_buttons_shown | high | investigation | メッセージウィンドウの装飾: 1 shows the wheel and the buttons at the message window's sides and lets them be pressed. An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0x8e, CONFIG@0x9f6, SYSTEM3@0x95 and 1 more script; read by AROUNDMES@0x69, BADEV@0x18fc, BASE@0x69, BEUSHULLY@0x69 and 183 more scripts. |
| `0x2fd` | window_frame_shown | high | investigation | 1 draws the message window's frame. CONFIG sets it with window_side_buttons_shown. Set by CALLBACK_LOAD@0x91, CONFIG@0x9fb, SYSTEM3@0x98; read by AROUNDMES@0x16d82, BADEV@0x13ab, BASE@0x8c8, BEUSHULLY@0x3968 and 184 more scripts. |
| `0x2fe` | effects_skipped | high | investigation | 画面切り替えフェード: 1 (OFF) shows pictures and menus at once instead of fading or sliding them. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xea8, SYSTEM3@0xa1; read by ADDMONEY@0x45, AROUNDMES@0xb1d, BADEV@0x153, BASE@0x1c0d and 170 more scripts. |
| `0x301` | message_skip_on | high | investigation | Whether messages are being skipped, as op get-message-skip-enabled gives it to the menu. Set by SYSTEM3@0x34a, MPEV05@0x229, MPEV06@0x1f2, MPEV07@0x1b9 and 29 more scripts; read by MENU@0x8e7. |
| `0x302` | cursor_nudge | high | investigation | 0 and 1 in turn: a window button moves the cursor one dot up or down with it, so that the engine sees the pointer move. Set by AROUNDMES@0x31b, BASE@0x31b, BEUSHULLY@0x31b, CHECKMES@0x31b and 162 more scripts; read by AROUNDMES@0x2fa, BASE@0x2fa, BEUSHULLY@0x2fa, CHECKMES@0x2fa and 129 more scripts. |
| `0x305` | window_wheel_lit | med | investigation | 1 while the cursor is on the wheel at the message window's left, which opens the menu. Set by AROUNDMES@0x2a1, BASE@0x2a1, BEUSHULLY@0x2a1, CHECKMES@0x2a1 and 162 more scripts; read by AROUNDMES@0x173a7, BADEV@0x19d0, BASE@0x11d0, BEUSHULLY@0x3f8d and 182 more scripts. |
| `0x306` | window_right_button_lit | med | investigation | 1 while the cursor is on the middle button at its right. Set by AROUNDMES@0x368, BASE@0x368, BEUSHULLY@0x368, CHECKMES@0x368 and 162 more scripts; read by AROUNDMES@0x17377, BADEV@0x19a0, BASE@0x11a0, BEUSHULLY@0x3f5d and 182 more scripts. |
| `0x307` | window_upper_arrow_lit | med | investigation | 1 while the cursor is on the arrow that goes one message back. Set by AROUNDMES@0x3ff, BASE@0x3ff, BEUSHULLY@0x3ff, CHECKMES@0x3ff and 162 more scripts; read by AROUNDMES@0x17319, BADEV@0x1942, BASE@0x1142, BEUSHULLY@0x3eff and 182 more scripts. |
| `0x308` | window_lower_arrow_lit | med | investigation | 1 while the cursor is on the arrow that goes one message on. Set by AROUNDMES@0x4c0, BASE@0x4c0, BEUSHULLY@0x4c0, CHECKMES@0x4c0 and 162 more scripts; read by AROUNDMES@0x17336, BADEV@0x195f, BASE@0x115f, BEUSHULLY@0x3f1c and 182 more scripts. |
| `0x757` | place_chooser_on | med | investigation | 1 while a place goes on offering its choices, 0 when its scene goes on to the world map or a map. Set by ALLMAP@0x9e0, FIELD@0x939e, MPSC05@0x27b1, MPSC06@0x2ce3 and 91 more scripts; read by SC_DEBUG@0x6ee, SC000@0x6ee, SC020@0x6ee, SC030@0x6ee and 30 more scripts. |
| `0x758` | place_entry_asking | high | investigation | 1 while the world map calls a place's script only to learn whether something is offered there: the script then sets its place's cell of place_has_event and returns. 0 when it runs. Set by ALLMAP@0x6f9; read by SC_DEBUG@0x6c6, SC000@0x6c6, SC020@0x6c6, SC030@0x6c6 and 30 more scripts. |
| `0x759` | scene_keep_voice | med | investigation | 1 keeps the voice playing when the next page comes; a page that finds 0 stops it. Set by AROUNDMES@0xda5, BADEV@0x551, BADEVMES@0x28e, BASE@0x1bf2 and 156 more scripts; read by AROUNDMES@0xd96, BADEV@0x542, BADEVMES@0x27f, BASE@0x1be3 and 156 more scripts. |
| `0x78c` | portrait_animation_on | high | investigation | 1 while the interval interrupt that moves the portraits is on: every portrait_animation_interval it runs FANIME, which SYSTEM3 keeps in script slot 0x1f. Set by AROUNDMES@0xa52, BADEV@0x88, BASE@0x234d, BEUSHULLY@0x7ef and 74 more scripts; read by ALLMAP@0x976, AROUNDMES@0xb41, BADEV@0x177, BASE@0x700 and 169 more scripts. |
| `0x791` | face_1_eyes_move | high | investigation | 1 lets the first face blink. Set by AROUNDMES@0x9ed, BADEV@0x23, BASE@0x1c31, BEUSHULLY@0x78a and 190 more scripts; read by DOCK@0x12, FANIME@0x25. |
| `0x792` | face_2_eyes_move | high | investigation | 1 lets the second face blink. Set by AROUNDMES@0x9ff, BADEV@0x35, BASE@0x1c36, BEUSHULLY@0x79c and 189 more scripts; read by FANIME@0x277. |
| `0x793` | face_1_mouth_moves | high | investigation | 1 moves the first face's mouth while the voice plays; it is cleared at the voice's end. Set by AROUNDMES@0xdad, BASE@0x2001, BEUSHULLY@0xc2d, CHECKMES@0xdad and 133 more scripts; read by FANIME@0xbd, FIELD@0x84a3. |
| `0x794` | face_2_mouth_moves | high | investigation | The same for the second face. Set by AROUNDMES@0xdb2, BASE@0x2006, BEUSHULLY@0xc32, CHECKMES@0xdb2 and 132 more scripts; read by FANIME@0x30f. |
| `0x3c1c` | map_in_play | high | investigation | 1 while a map is played, so that a card goes to the ship on the map and not to the captain at home. Set by SC_DEBUG@0x92b8, STAGECLEAR@0x53a, TITLE@0xaa1, MPEV05@0x242d and 54 more scripts; read by ADDMONEY@0x2a4, BADEV@0x9e0, CARD@0x1c2, CDMODE@0xa86 and 46 more scripts. |
| `0x3c1e` | field_frames_dropped | high | investigation | 描画モード: 1 (齣落ち) lets the map leave out frames, 0 (通常) draws each. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xf70, SYSTEM3@0xa4; read by CONFIG@0xf75, FIELD@0x7c0. |
| `0x3c1f` | player_battle_animations_shown | high | investigation | 戦闘アニメ 主人公vsCPU: 1 plays the battle's own screen for the player's battles. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x1038, SYSTEM3@0xbf; read by BTL@0x2e7, CONFIG@0x103d, SYSTEM3@0x150. |
| `0x3c20` | cpu_battle_animations_shown | high | investigation | 戦闘アニメ CPUvsCPU: the same for the battles of the others. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x106a, SYSTEM3@0xc2; read by BTL@0x3af, CONFIG@0x106f, SYSTEM3@0x153. |
| `0x3c21` | confirm_questions_shown | high | investigation | 確認メッセージ: 1 asks before a card is used and before the title is left for. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xfd4, SYSTEM3@0xdd; read by CONFIG@0xfd9, GAMESTART@0x1f7, SELTARGET@0x17fc, SYSTEM3@0x172. |
| `0x3c22` | guide_messages_shown | high | investigation | ナビメッセージ: 1 shows the guide's talk on the map and in the dock. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xfa2, SYSTEM3@0xe0; read by CONFIG@0xfa7, DOCK@0x359, DOCKSUB1@0x4d, DOCKSUB2@0xc0 and 2 more scripts. |
| `0x3c23` | scene_over_map | low | investigation | 1 while a scene plays over the map or over a menu's page. Set by AROUNDMES@0xa9d, BADEV@0xd3, BEUSHULLY@0x83a, CHECKMES@0xa9d and 68 more scripts; read by CALLBACK_LOAD@0xe5, CONFIG@0x1a6e, MPSC06@0xee78, MPSC07@0x3751b and 79 more scripts. |
| `0x682a` | ship_comes_back | high | investigation | 1 when it comes back to its start after it was sunk, 0 when it is gone. Set by FIELD@0x3c1, EPINIT@0x14, MPEV05@0x3e4, MPEV06@0x15e and 18 more scripts; read by FIELD@0x3482. |
| `0x6834` | ship_main_flags | med | investigation | 1 for an enemy that counts for more: 5 points instead of 1 for each victory over it. Set by EPINIT@0x19; read by FIELD@0x2d26. |
| `0x9983` | window_hidden | med | investigation | 1 while the message window is hidden to show the picture. Set by AROUNDMES@0x16a86, BASE@0x22c1, BEUSHULLY@0x366c, CHECKMES@0x16a93 and 141 more scripts; read by AROUNDMES@0x665, BASE@0x665, BEUSHULLY@0x665, CHECKMES@0x665 and 129 more scripts. |
| `0xa2f7` | read_messages_skipped_only | high | investigation | 既読のみスキップ: 1 lets the menu's skip run over messages already read alone. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xb1d, SYSTEM3@0xc5; read by CONFIG@0xb22, MENU@0x8d9, SYSTEM3@0x16f. |
| `0xa2f9` | name_plate_fixed | high | investigation | ADVエフェクト 名前: 0 (ON) slides the speaker's name in, 1 (OFF) shows it at once. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xb9a, SYSTEM3@0xcb; read by CONFIG@0xb9f, NAMEMOVE@0x111, SYSTEM3@0x17b. |
| `0xa2fa` | map_effects_skipped | high | investigation | マップの演出 エフェクト: 1 (OFF) leaves out the map's effects. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xf3e, SYSTEM3@0xd4; read by CDEFF001@0x7, CDEFF006@0x0, CDEFF007@0x0, CDEFF008@0x0 and 16 more scripts. |
| `0xa2fb` | hands_free | high | investigation | ハンズフリー: 1 turns the pages by themselves: cell 0 in a map's events (イベント), cell 1 in the talk that comes again and again (汎用) and on the pages that wait for a click. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xcec, SYSTEM3@0xd7; read by CONFIG@0xcf1, ADDMONEY@0xd7, FORT@0xc5, GAMEOVER@0x11d and 76 more scripts. |
| `0xa2fd` | ship_extra_income | high | investigation | 1 while a crew's ability 17 works this turn: every sum of money it takes is half as much again. Set by FIELD@0x2d7, SETMAPSP@0x1c6; read by FIELD@0x170a, FORT@0x216, GOODEV@0xa45, STATUS@0x7cc and 1 more script. |
| `0xa307` | ship_avoids_battles | high | investigation | 1 while a crew's ability 29 works this turn: the ship begins no battle and none is begun with it, as with the effect of card 573. Set by FIELD@0x2dc, SETMAPSP@0x1d2; read by FIELD@0x3914, STATUS@0x7e2. |
| `0xa312` | map_talk_skipped | high | investigation | マップの演出 汎用会話: 1 (OFF) leaves out the talk that comes again and again on the map. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xeda, SYSTEM3@0xce; read by AROUNDMES@0x6c6, BADEV@0x8, CHECKMES@0x6c6, CONFIG@0xedf and 13 more scripts. |
| `0xa313` | enemy_roulette_skipped | high | investigation | マップの演出 敵ルーレット: 1 (OFF) stops the roulette of the others at once. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xf0c, SYSTEM3@0xd1; read by CONFIG@0xf11, FIELD@0x865b. |
| `0xa32c` | arena_mode | med | investigation | 1 in a play of the arena alone, the fifth entry of GAMESTART: enemies have half their values and the money taken into a map may be five times as much. Set by GAMESTART@0x346; read by FIELD@0x1c7a, INFO@0x6f8, MAPINFO@0x18, SAVE@0x128c and 1 more script. |
| `0xa715` | save_page_saves | high | investigation | 1 when the save page was opened to save, 0 to load. Set by FIELD@0x11c5, MENU@0x866, TITLE@0x87e, SC000@0xa9b; read by SAVE@0x7bb. |
| `0xa737` | recollection_on | med | investigation | 1 while a gallery shows a scene again. Set by EUSHULLY@0x6c3, HMODE@0x0; read by AROUNDMES@0xac, BASE@0xac, BEUSHULLY@0xac, CHECKMES@0xac and 163 more scripts. |
| `0xa73c` | map_scene_over_scene | med | investigation | 1 while a map's scene (MPSC...) has the whole screen, so that a redraw draws its pictures and not the map. Set by MPSC05@0x27ca, MPSC06@0x2cfc, MPSC07@0x2713, MPSC08@0x3f25 and 25 more scripts; read by AROUNDMES@0x172f6, BADEV@0x191f, BASE@0x111f, BEUSHULLY@0x3edc and 182 more scripts. |
| `0xad77` | map_over | high | investigation | 1 when the map ends and FIELD goes back to a scene. Set by FIELD@0x93ee, MPEV05@0x2446, MPEV06@0x101b, MPEV07@0x2222 and 27 more scripts; read by FIELD@0x7cf, MENU@0xed3. |
| `0xad7c` | map_event_passed_over | high | investigation | 1 when the event script did nothing, so that the event does not count. Set by FIELD@0x6110, MPEV06@0x580, MPEV07@0xbb5, MPEV08@0x2b5 and 20 more scripts; read by FIELD@0x609a. |
| `0xad80` | map_changed | high | investigation | 1 after a script changed one of the map's change arrays: FIELD then runs APFIELD. Set by ADDUNIT@0xa3, APFIELD@0x3c0, MP07@0x8db, MP09A@0xcb9 and 29 more scripts; read by FIELD@0x6118. |
| `0xad84` | map_redraw | high | investigation | 1 asks FIELD to draw the whole map again. A page that covered it sets it. Set by ADDMONEY@0x460, ADDMONEYEN@0x69, AROUNDMES@0x16b18, BADEV@0x1141 and 28 more scripts; read by FIELD@0x7b1. |
| `0xad85` | search_found | high | investigation | 1 when MVSEEK found cells from which the one asked for can be reached, 0 when it lies too high or alone. Set by MVSEEK@0x2c; read by RTN_M001@0x36, RTN_M002@0xec, RTN_M003@0xf2, RTN_M006@0xe1 and 11 more scripts. |
| `0xb5e9` | map_event_talking | med | investigation | 1 while a map's event talks, 0 for the talk that comes again and again: which cell of hands_free holds (1 less this). Set by FIELD@0x6069; read by AROUNDMES@0xb4d, BADEV@0x183, BEUSHULLY@0x8ea, CHECKMES@0xb4d and 58 more scripts. |
| `0xb5ea` | menu_by_key | med | investigation | 1 when a key opened the menu for one of its pages. Set by ALLMAP@0x3ba, AROUNDMES@0x56f, BASE@0x56f, BEUSHULLY@0x56f and 134 more scripts; read by BEUSHULLY@0x6cb, FIELD@0x1448, MENU@0x3e. |
| `0xb5ec` | map_event_repeat | low | investigation | 1 when an event moved a ship and FIELD has to look at its cell again. Set by FIELD@0x6143, MPEV09A@0xd05, MPEV09B@0xd06, MPEV09C@0x21c3 and 3 more scripts; read by FIELD@0x613c. |
| `0xc81a` | world_map_from_scene | low | investigation | 1 once when the world map opens straight from another page and need not be built up again. Set by ALLMAP@0x6a; read by ALLMAP@0x5c. |
| `0x39176` | effect_heals | high | investigation | 1 when the HP are given and not taken. Set by FIELD@0x677a, GOODEV@0x11ca, MAPANIME@0x6c5, USECARD@0x26d7; read by MAPANIME@0x189. |
| `0x3e321` | step_first_critical | high | investigation | 1 when the blow was a critical one, which no armor lessens. Set by CALCBTL@0x41; read by BTL@0x6b1a. |
| `0x3e32b` | step_second_critical | high | investigation | 1 when the blow was a critical one, which no armor lessens. Set by CALCBTL@0x46; read by BTL@0x6fc2. |
| `0x3e349` | step_first_finished | high | investigation | 1 when the ship had no card left as the step began. Set by CALCBTL@0x55; read by BTL@0x2e4b. |
| `0x3e353` | step_second_finished | high | investigation | 1 when the ship had no card left as the step began. Set by CALCBTL@0x5a; read by BTL@0x2e65. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x28c8` | — | med | auto-shape | record-table[stride 23] |
| `0xad82` | — | med | auto-shape | current-entity-index? |
