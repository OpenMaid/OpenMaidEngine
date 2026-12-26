<!-- DO NOT EDIT -- generated from vm-map/globals-bg2.toml by tools/globals_build.py --build -->
# Global Variable Reference — bg2 (generated)

3113 globals (439 curated, 2674 auto shape-inferred). Source of truth: `vm-map/globals-bg2.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### item[6000]

Built by: `boot`.

ITINIT's records keyed by item id (1,016 written, 100 to 5184): consumables 100 to 187, materials 200 to 247, key items 300 to 331, weapons 1000 to 1999, armor, shields and accessories 2000 to 2999, magic 3000 to 3999, techniques 4000 to 4105, and the enemies' own attacks 5000 to 5184. The counts and the found flags cover the ids below 3000 alone and are no field here.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x3dd` | `string[6000]` | |
| effect_text | item_effect_texts | `GS 0x265f` | `string[6000]` | |
| rank | item_ranks | `0x2cb11` | `int[6000]` | |
| mp_cost | item_mp_costs | `0x2e281` | `int[6000]` | |
| tp_cost | item_tp_costs | `0x2f9f1` | `int[6000]` | |
| element | item_elements | `0x31161` | `int[6000]` | `element` |
| target | item_targets | `0x328d1` | `int[6000]` | |
| area_width | item_area_widths | `0x34041` | `int[6000]` | |
| area_height | item_area_heights | `0x357b1` | `int[6000]` | |
| charge_time | item_charge_times | `0x36f21` | `int[6000]` | |
| min_charge_time | item_min_charge_times | `0x38691` | `int[6000]` | |
| recovery_time | item_recovery_times | `0x39e01` | `int[6000]` | |
| min_recovery_time | item_min_recovery_times | `0x3b571` | `int[6000]` | |
| condition | item_conditions | `0x3cce1` | `int[6000]` | |
| condition_level | item_condition_levels | `0x3e451` | `int[6000]` | |
| class | item_classes | `0x3fbc1` | `int[6000]` | |
| equip_slot | item_equip_slots | `0x41331` | `int[6000]` | |
| reach | item_reach | `0x42aa1` | `int[6000]` | |
| experience_parameter | item_experience_parameters | `0x44211` | `int[6000]` | |
| use_flags | item_use_flags | `0x45981` | `int[6000]` | |
| user_mask | item_user_masks | `0x470f1` | `int[6000]` | |
| hit | item_hit | `0x48861` | `int[6000]` | |
| evasion | item_evasion | `0x49fd1` | `int[6000]` | |
| critical | item_critical | `0x4b741` | `int[6000]` | |
| power | item_powers | `0x4ceb1` | `int[6000]` | |
| power_rate | item_power_rates | `0x4e621` | `int[6000]` | |
| heal_hp | item_heal_hp | `0x4fd91` | `int[6000]` | |
| heal_mp | item_heal_mp | `0x51501` | `int[6000]` | |
| heal_tp | item_heal_tp | `0x52c71` | `int[6000]` | |
| consumed_flag | item_consumed_flags | `0x543e1` | `int[6000]` | |
| condition_turns | item_condition_turns | `0x55b51` | `int[6000]` | |
| random_amount | item_random_amounts | `0x572c1` | `int[6000]` | |
| cursed | item_cursed_flags | `0x58a31` | `int[6000]` | |
| max_hp | item_max_hp_bonuses | `0x5a1a1` | `int[6000]` | |
| max_mp | item_max_mp_bonuses | `0x5b911` | `int[6000]` | |
| max_tp | item_max_tp_bonuses | `0x5d081` | `int[6000]` | |
| attack | item_attack_bonuses | `0x5e7f1` | `int[6000]` | |
| defense | item_defense_bonuses | `0x5ff61` | `int[6000]` | |
| magic_attack | item_magic_attack_bonuses | `0x616d1` | `int[6000]` | |
| magic_defense | item_magic_defense_bonuses | `0x62e41` | `int[6000]` | |
| attack_count | item_attack_count_bonuses | `0x645b1` | `int[6000]` | |
| defense_count | item_defense_count_bonuses | `0x65d21` | `int[6000]` | |
| physical_resistance | item_physical_resistance_bonuses | `0x67491` | `int[6000]` | |
| mental_resistance | item_mental_resistance_bonuses | `0x68c01` | `int[6000]` | |
| physical_speed | item_physical_speed_bonuses | `0x6a371` | `int[6000]` | |
| mental_speed | item_mental_speed_bonuses | `0x6bae1` | `int[6000]` | |
| luck | item_luck_bonuses | `0x6d251` | `int[6000]` | |
| max_hp_rate | item_max_hp_rates | `0x6e9c1` | `int[6000]` | |
| buy_price | item_buy_prices | `0x70131` | `int[6000]` | |
| sell_price | item_sell_prices | `0x718a1` | `int[6000]` | |
| equip_condition | item_equip_conditions | `0x87f42` | `int[6000]` | |
| equip_condition_level | item_equip_condition_levels | `0x896b2` | `int[6000]` | |
| required_item | item_required_items | `0x8ae63` | `int[6000]` | `item` (0 names record 0) |

### skill[600]

Built by: `boot`.

The skills, keyed by skill id: the hundred of a piece of equipment x 10 (1000 to 1099 is skill 100), and the id / 10 of a magic or a technique (3000 to 3009 is skill 300). ITINIT writes the names and, in skill_descriptions, two lines of text.

| field | global | address | type |
|---|---|---|---|
| name | skill_names | `GS 0x1b4d` | `string[600]` |

### element[20]

Built by: `boot`.

The elements 1 to 19. INIT2 writes the names, ITINIT the affinities, whose row is the attack's element.

| field | global | address | type |
|---|---|---|---|
| name | element_names | `GS 0x2255` | `string[20]` |
| affinity_percents | affinity_percents | `0x73011` | `int[20][20]` |

### enemy[1000]

Built by: `boot`.

EPINIT's records keyed by enemy id (353 written, 21 to 467), the creatures セリカ summons (50 to 61) among them. SETENPOS turns one into a battle slot: the level is the higher of the base level and the average of everyone with the party, up to the highest, and every value is the base + the growth x the levels above it.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | enemy_names | `GS 0x226d` | `string[1000]` | |
| action_picture | enemy_action_pictures | `0x733cd` | `int[1000]` | pictures |
| battle_picture | enemy_battle_pictures | `0x737b5` | `int[1000]` | pictures |
| base_level | enemy_base_levels | `0x73b9d` | `int[1000]` | |
| max_level | enemy_max_levels | `0x73f85` | `int[1000]` | |
| rank | enemy_ranks | `0x74755` | `int[1000]` | |
| element | enemy_elements | `0x74b3d` | `int[1000]` | `element` |
| size | enemy_sizes | `0x74f25` | `int[1000]` | |
| hp | enemy_hp | `0x7530d` | `int[1000]` | |
| max_hp | enemy_max_hp | `0x756f5` | `int[1000]` | |
| hp_growth | enemy_hp_growth | `0x75add` | `int[1000]` | |
| mp | enemy_mp | `0x75ec5` | `int[1000]` | |
| max_mp | enemy_max_mp | `0x762ad` | `int[1000]` | |
| mp_growth | enemy_mp_growth | `0x76695` | `int[1000]` | |
| tp | enemy_tp | `0x76a7d` | `int[1000]` | |
| max_tp | enemy_max_tp | `0x76e65` | `int[1000]` | |
| tp_growth | enemy_tp_growth | `0x7724d` | `int[1000]` | |
| attack | enemy_attacks | `0x77635` | `int[1000]` | |
| attack_growth | enemy_attack_growth | `0x77a1d` | `int[1000]` | |
| defense | enemy_defenses | `0x77e05` | `int[1000]` | |
| defense_growth | enemy_defense_growth | `0x781ed` | `int[1000]` | |
| magic_attack | enemy_magic_attacks | `0x785d5` | `int[1000]` | |
| magic_attack_growth | enemy_magic_attack_growth | `0x789bd` | `int[1000]` | |
| magic_defense | enemy_magic_defenses | `0x78da5` | `int[1000]` | |
| magic_defense_growth | enemy_magic_defense_growth | `0x7918d` | `int[1000]` | |
| attack_count | enemy_attack_counts | `0x79575` | `int[1000]` | |
| attack_count_growth | enemy_attack_count_growth | `0x7995d` | `int[1000]` | |
| defense_count | enemy_defense_counts | `0x79d45` | `int[1000]` | |
| defense_count_growth | enemy_defense_count_growth | `0x7a12d` | `int[1000]` | |
| physical_resistance | enemy_physical_resistances | `0x7a515` | `int[1000]` | |
| physical_resistance_growth | enemy_physical_resistance_growth | `0x7a8fd` | `int[1000]` | |
| mental_resistance | enemy_mental_resistances | `0x7ace5` | `int[1000]` | |
| mental_resistance_growth | enemy_mental_resistance_growth | `0x7b0cd` | `int[1000]` | |
| physical_speed | enemy_physical_speeds | `0x7b4b5` | `int[1000]` | |
| physical_speed_growth | enemy_physical_speed_growth | `0x7b89d` | `int[1000]` | |
| mental_speed | enemy_mental_speeds | `0x7bc85` | `int[1000]` | |
| mental_speed_growth | enemy_mental_speed_growth | `0x7c06d` | `int[1000]` | |
| luck | enemy_luck | `0x7c455` | `int[1000]` | |
| luck_growth | enemy_luck_growth | `0x7c83d` | `int[1000]` | |
| action_chances | enemy_action_chances | `0x7cc25` | `int[1000][10]` | |
| action_targets | enemy_action_targets | `0x7f335` | `int[1000][10]` | |
| action_items | enemy_action_items | `0x81a45` | `int[1000][10]` | `item` |
| ex | enemy_ex | `0x84155` | `int[1000]` | |
| money | enemy_money | `0x8453d` | `int[1000]` | |
| drop_chances | enemy_drop_chances | `0x84925` | `int[1000][3]` | |
| drop_items | enemy_drop_items | `0x854dd` | `int[1000][3]` | `item` |

### place[40]

Built by: `boot`.

The places of the world map, 1 to 39. AMINIT writes the names and what the arrow keys go to; the states are the save's.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | place_names | `GS 0x3a1` | `string[40]` | |
| up | place_up_neighbors | `0x2ca08` | `int[40]` | `place` (0 names record 0) |
| down | place_down_neighbors | `0x2ca30` | `int[40]` | `place` (0 names record 0) |
| left | place_left_neighbors | `0x2ca58` | `int[40]` | `place` (0 names record 0) |
| right | place_right_neighbors | `0x2ca80` | `int[40]` | `place` (0 names record 0) |
| state | place_states | `0x1f4df` | `int[40]` | |

### character[20]

Built by: `play`.

What a save keeps of the 16 characters, keyed by character id. CHINIT and INIT write its start before the title, scenes and the player change it, and CALCBATP works out the values that follow from the parameters and the equipment. The arrays whose first index is not the character (character_parameters, character_parameter_costs) are no field here.

| field | global | address | type | refers to |
|---|---|---|---|---|
| short_name | character_short_names | `GS 0x3c9` | `string[20]` | |
| flags | character_flags | `0x1f531` | `int[20]` | |
| level | character_levels | `0x1f5f9` | `int[20]` | |
| hp | character_hp | `0x1f60d` | `int[20]` | |
| max_hp | character_max_hp | `0x1f621` | `int[20]` | |
| mp | character_mp | `0x1f635` | `int[20]` | |
| max_mp | character_max_mp | `0x1f649` | `int[20]` | |
| tp | character_tp | `0x1f65d` | `int[20]` | |
| max_tp | character_max_tp | `0x1f671` | `int[20]` | |
| physical_speed | character_physical_speeds | `0x1f685` | `int[20]` | |
| mental_speed | character_mental_speeds | `0x1f699` | `int[20]` | |
| attack | character_attacks | `0x1f6ad` | `int[20]` | |
| defense | character_defenses | `0x1f6c1` | `int[20]` | |
| attack_count | character_attack_counts | `0x1f6d5` | `int[20]` | |
| defense_count | character_defense_counts | `0x1f6e9` | `int[20]` | |
| magic_attack | character_magic_attacks | `0x1f6fd` | `int[20]` | |
| magic_defense | character_magic_defenses | `0x1f711` | `int[20]` | |
| physical_resistance | character_physical_resistances | `0x1f725` | `int[20]` | |
| mental_resistance | character_mental_resistances | `0x1f739` | `int[20]` | |
| luck | character_luck | `0x1f74d` | `int[20]` | |
| ex | character_ex | `0x1f761` | `int[20]` | |
| hp_rate | character_hp_rates | `0x1f775` | `int[20]` | |
| accessory | character_accessories | `0x1f789` | `int[20]` | `item` |
| body | character_bodies | `0x1f79d` | `int[20]` | `item` |
| right_hand | character_right_hands | `0x1f7b1` | `int[20]` | `item` |
| left_hand | character_left_hands | `0x1f7c5` | `int[20]` | `item` |
| attacking_hand | character_attacking_hands | `0x1f7d9` | `int[20]` | |
| bags | character_bags | `0x1f7ed` | `int[20][32]` | |
| bag_count | character_bag_counts | `0x1fa6d` | `int[20]` | |
| skill_ranks | character_skill_ranks | `0x1fa81` | `int[20][600]` | |
| skill_experience | character_skill_experience | `0x22961` | `int[20][600]` | |
| strength_limit_level_divisor | character_strength_limit_level_divisors | `0x25841` | `int[20]` | |
| strength_limit_sum_divisor | character_strength_limit_sum_divisors | `0x25855` | `int[20]` | |
| strength_limit_base | character_strength_limit_bases | `0x25869` | `int[20]` | |
| vitality_limit_level_divisor | character_vitality_limit_level_divisors | `0x2587d` | `int[20]` | |
| vitality_limit_sum_divisor | character_vitality_limit_sum_divisors | `0x25891` | `int[20]` | |
| vitality_limit_base | character_vitality_limit_bases | `0x258a5` | `int[20]` | |
| agility_limit_level_divisor | character_agility_limit_level_divisors | `0x258b9` | `int[20]` | |
| agility_limit_sum_divisor | character_agility_limit_sum_divisors | `0x258cd` | `int[20]` | |
| agility_limit_base | character_agility_limit_bases | `0x258e1` | `int[20]` | |
| dexterity_limit_level_divisor | character_dexterity_limit_level_divisors | `0x258f5` | `int[20]` | |
| dexterity_limit_sum_divisor | character_dexterity_limit_sum_divisors | `0x25909` | `int[20]` | |
| dexterity_limit_base | character_dexterity_limit_bases | `0x2591d` | `int[20]` | |
| intelligence_limit_level_divisor | character_intelligence_limit_level_divisors | `0x25931` | `int[20]` | |
| intelligence_limit_sum_divisor | character_intelligence_limit_sum_divisors | `0x25945` | `int[20]` | |
| intelligence_limit_base | character_intelligence_limit_bases | `0x25959` | `int[20]` | |
| spirit_limit_level_divisor | character_spirit_limit_level_divisors | `0x2596d` | `int[20]` | |
| spirit_limit_sum_divisor | character_spirit_limit_sum_divisors | `0x25981` | `int[20]` | |
| spirit_limit_base | character_spirit_limit_bases | `0x25995` | `int[20]` | |
| charm_limit_level_divisor | character_charm_limit_level_divisors | `0x259a9` | `int[20]` | |
| charm_limit_sum_divisor | character_charm_limit_sum_divisors | `0x259bd` | `int[20]` | |
| charm_limit_base | character_charm_limit_bases | `0x259d1` | `int[20]` | |
| affection | character_affection | `0x25a71` | `int[20]` | |
| rite_flags | character_rite_flags | `0x25a86` | `int[20][5]` | |
| condition_levels | character_condition_levels | `0x268d8` | `int[20][40]` | |
| condition_turns | character_condition_turns | `0x26c10` | `int[20][40]` | |
| condition_from_equipment | character_condition_from_equipment | `0x26f39` | `int[20][40]` | |

### map[200]

Built by: `play`.

What a save keeps of each map, keyed by map_id.

| field | global | address | type |
|---|---|---|---|
| event_done_flags | map_event_done_flags | `0x6966` | `int[200][100]` |
| explored_bits | map_explored_bits | `0xec6` | `int[200][116]` |
| change_cells | map_change_cells | `0xb786` | `int[200][200]` |
| change_values | map_change_values | `0x153c6` | `int[200][200]` |
| change_count | map_change_counts | `0x1f006` | `int[200]` |
| warp_circle_name | warp_circle_names | `GS 0x2be` | `string[200]` |
| warp_circle_flag | warp_circle_flags | `0x1f0ce` | `int[200]` |
| warp_circle_x | warp_circle_x | `0x1f196` | `int[200]` |
| warp_circle_y | warp_circle_y | `0x1f25e` | `int[200]` |
| warp_circle_facing | warp_circle_facing | `0x1f326` | `int[200]` |
| warp_circle_map_script | warp_circle_map_scripts | `0x1f3ee` | `int[200]` |

### chip[200]

Built by: `field`.

The chip kinds of the map in play: its script writes them each time the map is entered.

| field | global | address | type |
|---|---|---|---|
| source_x | chip_source_x | `0x2bfeb` | `int[200]` |
| source_y | chip_source_y | `0x2c0b3` | `int[200]` |
| minimap_x | chip_minimap_x | `0x2c17b` | `int[200]` |
| minimap_y | chip_minimap_y | `0x2c243` | `int[200]` |
| flags | chip_flags | `0x2c30b` | `int[200]` |
| width | chip_widths | `0x2c3d3` | `int[200]` |
| height | chip_heights | `0x2c49b` | `int[200]` |
| offset | chip_offsets | `0x2c563` | `int[200]` |
| battle_background | chip_battle_backgrounds | `0x860e9` | `int[200]` |

### map_object[100]

Built by: `field`.

The object kinds of the map in play, which its script writes too.

| field | global | address | type |
|---|---|---|---|
| width | map_object_widths | `0x2c63e` | `int[100]` |
| height | map_object_heights | `0x2c6a2` | `int[100]` |
| source_x | map_object_source_x | `0x2c706` | `int[100]` |
| source_y | map_object_source_y | `0x2c76a` | `int[100]` |
| offset | map_object_offsets | `0x2c7ce` | `int[100]` |
| flags | map_object_flags | `0x2c832` | `int[100]` |
| next_kind | map_object_next_kinds | `0x2c896` | `int[100]` |
| frame_time | map_object_frame_times | `0x2c8fa` | `int[100]` |

### shop_page[3]

Built by: `shop`.

The three pages of the shop in play, 0 to 2, each of eight item ids, 0 for an empty row. SHINIT writes them each time a shop opens, by shop_kind and current_place_id.

| field | global | address | type | refers to |
|---|---|---|---|---|
| items | shop_items | `0x86381` | `int[3][8]` | `item` (0 names record 0) |

### shop_row[8]

Built by: `shop`.

The eight rows of the shop in play's third page, 0 to 7: the number of the story flag that must be 1 for the row's item to be on sale, or 0 for a row that always is. The first two pages need no flag.

| field | global | address | type |
|---|---|---|---|
| story_flag | shop_item_story_flags | `0x86399` | `int[8]` |

### fusion[3000]

Built by: `fusion`.

What an item becomes with the crystal in play, keyed by item id: CIINIT writes it each time the player has chosen a crystal in SHOPI.

| field | global | address | type | refers to |
|---|---|---|---|---|
| result | fusion_results | `0x866df` | `int[3000]` | `item` (0 names record 0) |

### battle_slot[20]

Built by: `battle`.

The units of the battle in play: slots 0 to 4 the party, 5 and 6 what it summoned, 7 to 19 the enemies. SETCHPOS and SETENPOS fill them.

| field | global | address | type |
|---|---|---|---|
| unit_id | battle_unit_ids | `0x731c5` | `int[20]` |
| x | battle_x | `0x731d9` | `int[20]` |
| y | battle_y | `0x731ed` | `int[20]` |
| hp | battle_hp | `0x73224` | `int[20]` |
| max_hp | battle_max_hp | `0x73238` | `int[20]` |
| mp | battle_mp | `0x7324c` | `int[20]` |
| max_mp | battle_max_mp | `0x73260` | `int[20]` |
| tp | battle_tp | `0x73274` | `int[20]` |
| max_tp | battle_max_tp | `0x73288` | `int[20]` |
| attack | battle_attacks | `0x7329c` | `int[20]` |
| defense | battle_defenses | `0x732b0` | `int[20]` |
| magic_attack | battle_magic_attacks | `0x732c4` | `int[20]` |
| magic_defense | battle_magic_defenses | `0x732d8` | `int[20]` |
| attack_count | battle_attack_counts | `0x732ec` | `int[20]` |
| defense_count | battle_defense_counts | `0x73300` | `int[20]` |
| physical_resistance | battle_physical_resistances | `0x73314` | `int[20]` |
| mental_resistance | battle_mental_resistances | `0x73328` | `int[20]` |
| physical_speed | battle_physical_speeds | `0x7333c` | `int[20]` |
| mental_speed | battle_mental_speeds | `0x73350` | `int[20]` |
| luck | battle_luck | `0x73364` | `int[20]` |
| element | battle_elements | `0x73378` | `int[20]` |
| ex | battle_ex | `0x7338c` | `int[20]` |
| action_item | battle_action_items | `0x86097` | `int[20]` |
| wait | battle_waits | `0x860ab` | `int[20]` |
| wait_start | battle_wait_starts | `0x860bf` | `int[20]` |
| target_mask | battle_target_masks | `0x860d3` | `int[20]` |
| aim_x | battle_aim_x | `0x8ae23` | `int[20]` |
| aim_y | battle_aim_y | `0x8ae37` | `int[20]` |
| level | battle_levels | `0x8ae4b` | `int[20]` |
| size | battle_sizes | `0x872a1` | `int[20]` |
| condition_turns | battle_condition_turns | `0x872b5` | `int[20][40]` |
| condition_levels | battle_condition_levels | `0x875d5` | `int[20][40]` |
| condition_sources | battle_condition_sources | `0x87902` | `int[20][40]` |
| condition_from_equipment | battle_condition_from_equipment | `0x87c22` | `int[20][40]` |
| condition_recoveries | battle_condition_recoveries | `0x8c5d4` | `int[20][40]` |
| condition_ticks | battle_condition_ticks | `0x8c8f4` | `int[20][40]` |
| condition_strengths | battle_condition_strengths | `0x8cc14` | `int[20][40]` |

### Scope field

Ids 0 to 199. A data file reaches each table below as `field.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A map, by map_id. Its own script (MP...) writes these tables each time FIELD opens it, on a load of a save made on it too.

| name | table |
|---|---|
| chip | chip |
| object | map_object |

### Scope shop

Ids 1 to 239. A data file reaches each table below as `shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A shop, by 100 x shop_kind + current_place_id: 1 to 39 are the general stores by place, 101 to 139 the armories, 201 to 239 the shops with fusion. SHINIT clears these tables and fills them for the shop each time it opens; the game has 16.

| name | table |
|---|---|
| page | shop_page |
| row | shop_row |

### Scope crystal

Ids 210 to 239. A data file reaches each table below as `crystal.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A crystal of the fusion, by its item id (fusion_crystal_id). CIINIT clears this table and fills it for the crystal each time the player has chosen one in SHOPI.

| name | table |
|---|---|
| fusion | fusion |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xe52` | place_entry_shown | high | investigation | Which of a town's 50 places are offered now: the town clears them and calls each place's code with place_entry_asking on, which sets its own. SELMOVE offers those that are 1; when the first (0) is, it asks nothing and gives 0, which is how a scene plays by itself. Set by SC0000@0x8aa, SC1370@0x8aa, SC1050@0x8aa, SC1000@0x8aa and 60 more scripts; read by SELMOVE@0x0. |
| `0x27e2b` | choice_count | high | investigation | How many rows the next question or place chooser has. The caller adds the rows, SELMOVE and BUNKI read it, and BUNKI sets it back to 0. Set by MPEV054@0x41b, EUSHULLY@0x9b2, MPEV511@0x18e8, BTLRES@0x953 and 58 more scripts; read by MPEV054@0x40f, EUSHULLY@0x9a6, SC0470@0x9d5, MPEV511@0x18dc and 61 more scripts. |
| `0x27e2c` | choice_result | high | investigation | The row the player chose, from 0. Set by MPEV030@0x9ee, RITE@0x7c2, MPEV130@0x640, MPEV040@0xf1 and 58 more scripts; read by SC0110@0x8e7, MPEV030@0xa71, SC0730@0x8e7, SC0550@0x8e7 and 201 more scripts. |
| `0x27e2d` | choice_values | high | investigation | A number a caller keeps for each row of its question, read back with choice_result: in a dungeon's entrance -1 enters it, -2 goes to the formation page, -3 leaves, and a number above 0 is the teleport circle to start from (SC0350@0xa32..0xb00). Indexed by SC0810@0x9ec, SC0550@0xb58, SC0650@0xa78, SC0720@0x9d0 and 24 more scripts. |
| `0x2c63c` | battle_outcome | med | investigation | What an event is told of a battle: BTL writes it, the scenes and map events that started the battle read it to go on. Set by ALLMAP@0x16a1, SC0550@0xd94, MPEV710@0x3d1, SC0450@0xbc9 and 157 more scripts; read by SC0550@0x892, SC0450@0x892, SC0730@0x892, SC0350@0x892 and 60 more scripts. |
| `0x8cf37` | save_question_count | high | investigation | How many rows SBUNKI's question has. Set by SAVE@0x827, SBUNKI@0x971; read by SAVE@0x81b, SBUNKI@0x67, SBUNKIMOVE@0x0. |
| `0x8cf38` | save_question_result | high | investigation | The row chosen in SBUNKI, from 0; -1 while none is. Set by SBUNKI@0x60; read by SAVE@0x8ba, SBUNKI@0x926. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x18` | save_party_levels | high | investigation | The levels that go with save_party_names. Indexed by SAVE@0xb94. |
| `0x210` | scene_portrait_1_x | high | investigation | Where portrait 1 (surface 6) stands: its left edge. It stands on the screen's bottom. Set by SC0000@0x2741, SC0110@0x396e, SC1050@0x2860, SC1370@0x199b and 59 more scripts; read by BTL@0xd41d, BUNKI@0xa5b, CALLBACK_LOAD@0x27d, CALLBACK_MESWINA@0x15a and 298 more scripts. |
| `0x211` | scene_portrait_1_width | high | investigation | The width of portrait 1. Read by SC0000@0x2731, SC0110@0x395e, SC1050@0x2850, SC1370@0x198b and 298 more scripts. |
| `0x212` | scene_portrait_2_x | high | investigation | Where portrait 2 (surface 7) stands: its left edge. It stands on the screen's bottom. Set by SC0000@0x213b, SC1650@0x1122, SC1050@0x3212, SC0120@0x46b5 and 56 more scripts; read by BTL@0xd3db, BUNKI@0xa19, CALLBACK_LOAD@0x23b, CALLBACK_MESWINA@0x118 and 298 more scripts. |
| `0x213` | scene_portrait_2_width | high | investigation | The width of portrait 2. Read by SC0000@0x212b, SC1650@0x1112, SC1050@0x3202, SC0120@0x46a5 and 298 more scripts. |
| `0x214` | scene_portrait_3_x | high | investigation | Where portrait 3 (surface 8) stands: its left edge. It stands on the screen's bottom. Set by SC0000@0x215c, SC1050@0x3233, SC1650@0x1143, SC0120@0x46d6 and 56 more scripts; read by BTL@0xd3fc, BUNKI@0xa3a, CALLBACK_LOAD@0x25c, CALLBACK_MESWINA@0x139 and 298 more scripts. |
| `0x215` | scene_portrait_3_width | high | investigation | The width of portrait 3. Read by SC0000@0x214c, SC1050@0x3223, SC1650@0x1133, SC0120@0x46c6 and 298 more scripts. |
| `0x216` | scene_top_picture_x | high | investigation | The left edge of the picture on surface 10. Set by SC0000@0x25f9, SC1050@0x5b3f, SC0110@0x1b71, SC1000@0x5aaa and 51 more scripts; read by BTL@0xd437, BUNKI@0xa75, CALLBACK_LOAD@0x297, CALLBACK_MESWINA@0x174 and 298 more scripts. |
| `0x217` | scene_top_picture_width | high | investigation | The width of the picture on surface 10. Read by SC0000@0x25f0, SC1050@0x5b36, SC0110@0x1b68, SC1000@0x5aa1 and 298 more scripts. |
| `0x218` | scene_top_picture_height | high | investigation | The height of the picture on surface 10. Read by SC0000@0x25f0, SC1050@0x5b36, SC0110@0x1b68, SC1000@0x5aa1 and 298 more scripts. |
| `0x229` | message_window_alpha | high | investigation | The message window's transparency, 0 to 16, as op get-message-window-alpha gives it. Set by CONFIG@0xa50, BTL@0xbba, BUNKI@0x15f, SBUNKI@0x158 and 302 more scripts; read by SC0000@0x13c, SC0060@0x13c, SC0110@0x13c, SC0120@0x13c and 302 more scripts. |
| `0xeb7` | field_x | high | investigation | The party's column on the map. Set by FIELD@0x3fd, SC0450@0xb99, SC0550@0xd64, SC0570@0xaab and 26 more scripts; read by FIELD@0x3d8, DRAWMAP@0x153, DRAWMAP2@0x148, DRAWMAP3@0x200 and 8 more scripts. |
| `0xeb8` | field_y | high | investigation | The party's row on the map. Set by FIELD@0x402, SC0450@0xbac, SC0550@0xd77, SC0570@0xabe and 26 more scripts; read by FIELD@0x3d8, DRAWMAP@0x168, DRAWMAP2@0x15d, DRAWMAP3@0x215 and 8 more scripts. |
| `0xec4` | map_backdrop_frames | med | investigation | How many frames the backdrop has (0 to 9 and more). Set by MP000@0x1824, MP001@0x1829, MP002@0x181f, MP003@0x1824 and 155 more scripts; read by FIELD@0x433, DRAWMAP@0x33f, DRAWMAP2@0x334, DRAWMAP3@0x3ec. |
| `0x1f006` | map_change_counts | high | investigation | How many changes each map has. Set by SC2990@0xc09; indexed by REGFIELD@0x5f, APFIELD@0x0. |
| `0x1f182` | enemy_strength_level | high | investigation | How much stronger every enemy is in the play after the ending: SETENPOS multiplies all their values by this + 1 (0 normal, 1 to 4 for 2 to 5 times). It lies inside warp_circle_flags, at map 180, which does not exist. Set by SC2990@0xbc5; read by SETENPOS@0x993. |
| `0x1f196` | warp_circle_x | high | investigation | The column the map's circle brings the party to. Indexed by MPEV003@0xd00, MPEV005@0xf37, MPEV052@0x31ca, MPEV054@0x8391 and 57 more scripts. |
| `0x1f25e` | warp_circle_y | high | investigation | The row the map's circle brings the party to. Indexed by MPEV003@0xd0c, MPEV005@0xf43, MPEV052@0x31d6, MPEV054@0x839d and 57 more scripts. |
| `0x1f4d3` | field_frame_time | high | investigation | Milliseconds between two frames of the field: 50, 40, 33, 25, 20 or 1. A 0 becomes 40 at the start (SYSTEM3@0x19a). Set by CONFIG@0xa48, FIELD@0x602, SYSTEM3@0x8f; read by CONFIG@0xa4d, SYSTEM3@0xfc. |
| `0x1f530` | money | high | investigation | The party's money, up to 999999. A new game starts with 3000. Set by BTLRES@0xd66, MPEV633@0x9b4, SHOPT@0x1217, DETOXIFY@0x1369 and 3 more scripts; read by SHOPI@0x907, BTLRES@0x208, MPEV633@0x8ab, DETOXIFY@0xf58 and 6 more scripts. |
| `0x1f761` | character_ex | high | investigation | EX, what a battle gives and what raising a parameter costs; up to 999999. Set by SC0110@0x1345, SC0650@0xc388, MPEV318@0x6bf, SC1800@0x8449 and 12 more scripts; indexed by SC0110@0x1345, SC0650@0xc388, CHMODE1@0x318, BTLRES@0x13d and 21 more scripts. |
| `0x1fa6d` | character_bag_counts | high | investigation | How many cells of character_bags are used. Indexed by CHMODE2@0x446, MPEV030@0xa20, CHMODE5@0x475, SHOPI@0x4a8 and 7 more scripts. |
| `0x22961` | character_skill_experience | high | investigation | The experience toward the skill's next rank. Indexed by CHMODE4@0xe82, BTLRES@0x8ec, CHMODE3@0x2ed, BTL@0x2b2e. |
| `0x25b0b` | team_item_count | high | investigation | How many cells of team_items are used. Set by SC0550@0x4d38, ADDITEM@0x71, CALLBACK_LOAD@0x196, INIT@0x15a and 5 more scripts; read by MPEV130@0x64a, CHMODE2@0x5061, SC0550@0x4cdc, MPEV040@0xfb and 36 more scripts. |
| `0x25b0c` | item_counts | high | investigation | How many of the item the common store holds, up to 99; -1 while the party never had one. INIT sets all 3000 to -1. Set by CALLBACK_LOAD@0x100, SYSTEM3@0x22a, SC2590@0x7569; indexed by SC1050@0x90fb, SC0370@0x5c0e, CHMODE5@0x983, INIT@0x18 and 12 more scripts. |
| `0x266c9` | formation_front_size | high | investigation | How many of the five places are in front: 3 (three in front, two behind) or 2. FORM sets it. Set by FORM@0x10a5, INIT@0x5, SC2990@0xc5d; read by FORM@0x19f, DRAWFORM@0x6f, DRAWMAP3@0xba9, FIELD@0x3269 and 3 more scripts. |
| `0x26841` | demon_formation_counts | high | investigation | How many of demon_formation_enemies each battle has. Set by EEINIT@0x34; indexed by ELSEL@0x35de. |
| `0x26846` | demons_beaten | high | investigation | How many of the four demons that roam the maps were beaten; BTL adds one for enemies 281 to 284 (BTL@0xcfaf), and at 4 no more come. Set by BTL@0xcfe7, SC2990@0xc4e; read by ELSEL@0x35de, SETENPTY@0xc, BTL@0xcfe7. |
| `0x26849` | tower_floor | high | investigation | The floor of the hundred-floor tower (maps 630 to 634); its battles are the sets tower_floor + 100. Set by SC0810@0xb9f, MPEV631@0xc5, MPEV632@0xb7, MPEV633@0xb7 and 3 more scripts; read by MPEV631@0xc5, MPEV633@0xb7, MP633@0x13e9, MP631@0x1001 and 6 more scripts. |
| `0x268d7` | ex_gain_count | high | investigation | How many of ex_gain_rows are filled. EXPUP sets it back to 0. Set by SC0110@0x133e, SC0000@0x2570f, SC1200@0x2953, SC1050@0x1b84a and 25 more scripts; read by SC0110@0x130e, SC0000@0x256df, SC1200@0x2923, SC1050@0x1b81a and 25 more scripts. |
| `0x26c10` | character_condition_turns | high | investigation | How many steps each condition still lasts. Indexed by CHMODE4@0x19a5, FIELD@0xa3e, CHMODE2@0x28e2, MPEV115@0x12c and 92 more scripts. |
| `0x27263` | scene_portrait_1_height | high | investigation | The height of portrait 1. Read by SC0000@0x2731, SC0110@0x395e, SC1050@0x2850, SC1370@0x198b and 298 more scripts. |
| `0x27264` | scene_portrait_2_height | high | investigation | The height of portrait 2. Read by SC0000@0x212b, SC1650@0x1112, SC1050@0x3202, SC0120@0x46a5 and 298 more scripts. |
| `0x27265` | scene_portrait_3_height | high | investigation | The height of portrait 3. Read by SC0000@0x214c, SC1050@0x3223, SC1650@0x1133, SC0120@0x46c6 and 298 more scripts. |
| `0x27e25` | control | high | investigation | 支配力, -30 to 30: how far セリカ rules the body. Each fifty steps in the field raise it by one; it shifts the damage and the hits and, above 0, the encounter rolls. 支配の杖 lowers it by 10, and a dungeon's entrance sets it to 0. Set by CHMODE4@0x173c, CHMODE2@0x35a8, SC0450@0xbce, SC0550@0xd99 and 28 more scripts; read by BTL@0x683, CHMODE4@0x173c, CHMODE2@0x2db3, FIELD@0x1035 and 5 more scripts. |
| `0x27e26` | control_steps | high | investigation | Steps since control last rose. Set by FIELD@0x101b; read by FIELD@0x101b. |
| `0x2c62e` | map_event_x | high | investigation | The column of the event's cell. Set by FIELD@0x9e8, MOVECH@0x349; read by MOVECH@0x0, MPEV113@0x4c0, MPEV205@0x22a, MPEV412@0x25f and 19 more scripts. |
| `0x2c62f` | map_event_y | high | investigation | The row of the event's cell. Set by FIELD@0x9ed, MOVECH@0x334; read by MOVECH@0x0, MPEV113@0x4c0, MPEV205@0x22a, MPEV412@0x25f and 19 more scripts. |
| `0x2c635` | next_field_x | high | investigation | The column the party starts at on the next map; -1 as before. Set by MPEV603@0x22d, MPEV011@0xdd, MPEV500@0x555, MPEV323@0x15b and 152 more scripts; read by FIELD@0x15bc. |
| `0x2c636` | next_field_y | high | investigation | The row the party starts at on the next map; -1 as before. Set by MPEV603@0x232, MPEV011@0xe2, MPEV500@0x55a, MPEV323@0x160 and 152 more scripts; read by FIELD@0x15cf. |
| `0x2c63a` | change_arg_x | high | investigation | The column REGFIELD changes. Set by MPEV052@0x261, MPEV054@0x691, MP512@0x1a22, MPEV512@0x3f7 and 161 more scripts; read by REGFIELD@0x51. |
| `0x2c63b` | change_arg_y | high | investigation | The row REGFIELD changes. Set by MPEV052@0x266, MPEV054@0x696, MP512@0x1a27, MPEV512@0x3fc and 161 more scripts; read by REGFIELD@0x58. |
| `0x2c95e` | map_moving_object_widths | med | investigation | The width of its picture. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x56; indexed by DRAWMAP@0x679, DRAWMAP2@0x4c1, DRAWMAP3@0x726, FIELD@0x2b6a. |
| `0x2c968` | map_moving_object_heights | med | investigation | The height of its picture. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x62; indexed by DRAWMAP@0x680, DRAWMAP2@0x4c8, DRAWMAP3@0x72d, FIELD@0x2b71. |
| `0x2c972` | map_moving_object_offset_x | med | investigation | How far to the right of its cell it is drawn. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x2b5; indexed by DRAWMAP@0x687, DRAWMAP2@0x4cf, DRAWMAP3@0x734, FIELD@0x2b78. |
| `0x2c97c` | map_moving_object_offset_y | med | investigation | How far below its cell it is drawn, as it moves. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x2c3; indexed by DRAWMAP@0x6aa, DRAWMAP2@0x4f2, DRAWMAP3@0x757, FIELD@0x2b9b. |
| `0x2c986` | map_moving_object_source_x | med | investigation | Where it is in map_object_picture: x. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x3e; indexed by DRAWMAP@0x66b, DRAWMAP2@0x4b3, DRAWMAP3@0x718, FIELD@0x2b5c. |
| `0x2c990` | map_moving_object_source_y | med | investigation | Where it is in map_object_picture: y. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x4a; indexed by DRAWMAP@0x672, DRAWMAP2@0x4ba, DRAWMAP3@0x71f, FIELD@0x2b63. |
| `0x2c99a` | map_moving_object_offsets | med | investigation | How far above its cell it stands. A cell of map_objects that holds -n stands for moving object n, which MOVECH pushes a cell on. Set by MOVECH@0x6e; indexed by DRAWMAP@0x695, DRAWMAP2@0x4dd, DRAWMAP3@0x742, FIELD@0x2b86. |
| `0x733a0` | battle_ex_won | high | investigation | EX won by all; shared out at the end. Set by BTL@0x8480, BTLRES@0x178, SETENPOS@0x9c0; read by BTLRES@0x16a, BTL@0x8479. |
| `0x733a1` | battle_money_won | high | investigation | Money won. Set by BTL@0x84b4, BTLRES@0x21b, SETENPOS@0x9c5; read by BTLRES@0x20d, BTL@0x84ad. |
| `0x733c9` | battle_enemy_count | high | investigation | How many enemies stand. Set by ELSEL@0x2b, BTL@0x7511; read by BTL@0x586, BTLRTN@0x15d, SETENPOS@0x78. |
| `0x733ca` | battle_party_count | high | investigation | How many of the party stand. Set by BTL@0x743c, SETCHPOS@0x4a5, SETENPOS@0x98e; read by BTL@0x586, BTLRTN@0x31. |
| `0x733cb` | battle_roll | high | investigation | The number from 0 to 99 the encounter was drawn with; EEINIT picks the set by it. Set by SETENPTY@0x0, FIELD@0x106b; read by EEINIT@0xcd, FIELD@0x1070, SETENPTY@0xb5. |
| `0x860ab` | battle_waits | high | investigation | How long until the slot acts. Set by BTL@0x816; indexed by BTL@0x8ad. |
| `0x861b3` | scene_background_offset_y | high | investigation | How far down in the background's picture the screen begins, for one taller than the screen. Set by SC0110@0xc01, SC0120@0x1157, SC0730@0x9f65, SC0550@0x10a7a and 118 more scripts; read by CGMODE@0x1840, HIDEWIN@0x10c, SCROLL@0x3, BTL@0xd374 and 299 more scripts. |
| `0x86379` | effect_frame_times | med | investigation | How long each frame of the effect stays. Set by DTINIT@0x2a; indexed by DTINIT@0x53d5, BTL@0x9623. |
| `0x866dc` | battle_cursor_x | high | investigation | The column of the cell being chosen, or that the action is carried out on. Set by BTL@0xd1b; read by BTL@0x1b0e, DT002@0x162, DT014@0x162, DT001@0x188 and 3 more scripts. |
| `0x866dd` | battle_cursor_y | high | investigation | The row of that cell. Set by BTL@0xd20; read by BTL@0x1b49, DT016@0x15f, DT001@0x196, DT003@0x157 and 6 more scripts. |
| `0x872a0` | battle_early_end_time | med | investigation | After how many turns of the clock an event's battle ends by itself; 0 never. Set by BTL@0x114c, SC0430@0xb0cc, SC0450@0x14617, SC0550@0x23921; read by BTL@0x1130. |
| `0x8ae61` | battle_enemy_count_at_start | high | investigation | How many enemies the battle started with: the rules that call one back compare with it. Set by BTL@0x9a5; read by BTLRTN@0xa87, BTL@0xcb4e. |
| `0x8ae62` | battle_party_count_at_start | high | investigation | How many of the party the battle started with. Set by BTL@0x9aa; read by BTLRTN@0x100c, BTL@0xcb47. |
| `0x8cf35` | control_step_limit | med | investigation | Steps it takes for control to rise by one (50). EEINIT writes it. Set by EEINIT@0x83; read by FIELD@0x1022. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xec6` | map_explored_bits | high | investigation | Which cells of each map were seen, a bit a cell: two words of 32 a row. Set by SC2990@0xbe0; indexed by FIELD@0x2c10, DRAWMAP@0x71f, DRAWMAP2@0x567, DRAWMAP3@0x7cc. |
| `0xb786` | map_change_cells | high | investigation | The changes that stay on each map: the cell of each, as column << 16 \| row, or the new flags for a change of an object kind. REGFIELD adds one, APFIELD carries them out. Set by SC2990@0xbf8; indexed by APFIELD@0x15, REGFIELD@0x74. |
| `0x153c6` | map_change_values | high | investigation | What each change puts there, with its kind in the top three bits: 0x80000000 an object, 0x40000000 an event, 0x20000000 the flags of an object kind, none a chip (0x1fffffff puts back the one the map was loaded with). Set by SC2990@0xc04; indexed by APFIELD@0x39, REGFIELD@0x8d. |
| `0x1f4b6` | field_sprite | med | investigation | Where the party's picture is drawn and which part of it: x, y, width, height and the corner of the frame. FINIT writes the start. Set by FINIT@0x11; indexed by FIELD@0x2898, DRAWMAP@0x4b9, DRAWMAP3@0x566, WARPD@0x32 and 2 more scripts. |
| `0x1f4be` | encounter_step_limits | high | investigation | Cells 1 to 6: steps since the last battle. The first cell not under the steps walked gives the chance to use. EEINIT writes them by map. Set by EEINIT@0x1b; indexed by FIELD@0x1094. |
| `0x1f4c8` | encounter_chances | high | investigation | Cells 1 to 6: the chance out of 100 that a step meets enemies, beside encounter_step_limits. Set by EEINIT@0x20; indexed by FIELD@0x10a9. |
| `0x1f531` | character_flags | high | investigation | Whether the character is with the party. A scene that lets one join or leave writes 3, 1 or 0; セリカ starts with 15. Bits: 0x1 has joined once, 0x2 with the party now, 0x8 cannot be left out of the formation. Set by MPEV706@0x1898, SC1370@0x146ed, SC0450@0xbfd5, SC1050@0x2806c and 35 more scripts; indexed by SC0000@0x95d, SC1200@0x976, SC1370@0x96fe, SC1320@0x94c and 174 more scripts. |
| `0x1f545` | team_character_flags | high | investigation | character_flags as each of the two teams has them, while the party is split in two (DIVPART, MPEV700 to MPEV706). Set by SC0470@0x39cc, DIVPART@0x9e8, SC2990@0xc35; indexed by MPEV706@0x15aa, SC1370@0xc861, SC0730@0xcb1, SC0470@0x5528 and 16 more scripts. |
| `0x1f56d` | character_parameters | high | investigation | The seven parameters the player raises: the first index is the parameter (0 筋力 strength, 1 体力 vitality, 2 敏捷性 agility, 3 器用度 dexterity, 4 知性 intelligence, 5 精神力 spirit, 6 魅力 charm), the second the character. CHINIT writes their start. Set by CHINIT@0x5; indexed by CALCBATP@0x0, CALCBATP2@0x18, CHMODE2@0x2c3a, CHMODE1@0x6b8 and 4 more scripts. |
| `0x1f5f9` | character_levels | high | investigation | The level: the sum of the seven parameters / 20 + 1 (CALCBATP@0x85). It is worked out, never set. Indexed by CALCBATP@0x7e, RITE@0x187, CHMODE@0x21b0, CHMODE2@0x8684 and 11 more scripts. |
| `0x1f60d` | character_hp | high | investigation | HP now. Indexed by CHMODE2@0x29a4, FIELD@0xc17, CHMODE4@0x17ff, BTL@0x2453 and 96 more scripts. |
| `0x1f621` | character_max_hp | high | investigation | Max HP. CALCBATP works it out from the level and the parameters, then adds the equipment. Indexed by CALCBATP@0x101, CHMODE2@0x29ab, CHMODE4@0x1829, CHMODE@0x21f9 and 97 more scripts. |
| `0x1f635` | character_mp | high | investigation | MP now. Indexed by CHMODE4@0x811, CHMODE2@0x29e1, CHMODE@0x225b, BTL@0x184c and 96 more scripts. |
| `0x1f649` | character_max_mp | high | investigation | Max MP, worked out by CALCBATP. It stays 0 for the characters who have none. Indexed by CALCBATP@0x17d, CHMODE2@0x29e8, CHMODE@0x2278, CHMODE4@0x18b9 and 97 more scripts. |
| `0x1f65d` | character_tp | high | investigation | TP now. Indexed by CHMODE4@0x82d, CHMODE2@0x2a1e, CHMODE@0x22f0, BTL@0x18e4 and 96 more scripts. |
| `0x1f671` | character_max_tp | high | investigation | Max TP, worked out by CALCBATP. It stays 0 for the characters who have none. Indexed by CALCBATP@0x1f9, CHMODE2@0x2a25, CHMODE@0x230d, CHMODE4@0x1949 and 97 more scripts. |
| `0x1f685` | character_physical_speeds | high | investigation | In hundredths: the speed of the body (肉体速度). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x4d8, CHMODE2@0x25de, CHMODE@0x246f, BTL@0x258a and 3 more scripts. |
| `0x1f699` | character_mental_speeds | high | investigation | In hundredths: the speed of the mind (精神速度). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x53f, CHMODE2@0x25ea, CHMODE@0x248a, BTL@0x259f and 3 more scripts. |
| `0x1f6ad` | character_attacks | high | investigation | In hundredths: the attack (物理攻撃力). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x240, CHMODE2@0x257e, CHMODE1@0x225, CHMODE@0x2385 and 5 more scripts. |
| `0x1f6c1` | character_defenses | high | investigation | In hundredths: the defense (物理防御力). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x2a7, CHMODE2@0x258a, CHMODE1@0x240, CHMODE@0x23c4 and 5 more scripts. |
| `0x1f6d5` | character_attack_counts | high | investigation | In hundredths: the number of attacks (攻撃回数). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x39c, CHMODE2@0x25ae, CHMODE1@0x2c7, CHMODE@0x23a9 and 5 more scripts. |
| `0x1f6e9` | character_defense_counts | high | investigation | In hundredths: the number of blocks (防御回数). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x3e3, CHMODE2@0x25ba, CHMODE1@0x2e2, CHMODE@0x23e8 and 4 more scripts. |
| `0x1f6fd` | character_magic_attacks | high | investigation | In hundredths: the magic attack (魔法攻撃力). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x2ee, CHMODE2@0x2596, CHMODE1@0x25b, CHMODE@0x2439 and 4 more scripts. |
| `0x1f711` | character_magic_defenses | high | investigation | In hundredths: the magic defense (魔法防御力). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x355, CHMODE2@0x25a2, CHMODE1@0x2fd, CHMODE@0x2454 and 5 more scripts. |
| `0x1f725` | character_physical_resistances | high | investigation | In hundredths: the resistance of the body (肉体抵抗). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x42a, CHMODE2@0x25c6, CHMODE1@0x276, CHMODE@0x2403 and 4 more scripts. |
| `0x1f739` | character_mental_resistances | high | investigation | In hundredths: the resistance of the mind (精神抵抗). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x471, CHMODE2@0x25d2, CHMODE1@0x291, CHMODE@0x241e and 4 more scripts. |
| `0x1f74d` | character_luck | high | investigation | In hundredths: the luck (運). CALCBATP works it out from the parameters and adds the equipment. Indexed by CALCBATP@0x586, CHMODE2@0x25f6, CHMODE1@0x2ac, CHMODE@0x24a5 and 4 more scripts. |
| `0x1f775` | character_hp_rates | high | investigation | What the worked-out max HP is multiplied by, in tenths: 10 for most, 12 for two and 20 for one. CHINIT writes it. Set by CHINIT@0xb4; indexed by CALCBATP@0xf3, CALCBATP2@0xc5. |
| `0x1f789` | character_accessories | high | investigation | The item worn as 装飾. Set by CHINIT@0xc8; indexed by CHMODE2@0x797, SC1050@0x91b8, INIT@0x22d, SC0370@0x5ccb and 20 more scripts. |
| `0x1f79d` | character_bodies | high | investigation | The item worn as 胴体. Set by CHINIT@0xc3, SC2590@0x6706; indexed by CHMODE2@0x831, SC1050@0x9175, BTL@0x25c2, CHMODE@0x2521 and 21 more scripts. |
| `0x1f7b1` | character_right_hands | high | investigation | The item in the right hand. Set by CHINIT@0xbe; indexed by CHMODE2@0x8cb, SHOPI@0x1bca, BTL@0xf27, DETOXIFY@0x317 and 20 more scripts. |
| `0x1f7c5` | character_left_hands | high | investigation | The item in the left hand; the same id as in the right for one that takes both. Set by CHINIT@0x2b2; indexed by CHMODE2@0x923, SHOPI@0x1be6, BTL@0xf11, DETOXIFY@0x336 and 20 more scripts. |
| `0x1f7d9` | character_attacking_hands | high | investigation | The hand the character attacks with. Set by CHINIT@0xb9; indexed by BTL@0xef5, CHMODE2@0xe7a, SHOPI@0x1c13, DETOXIFY@0x1486 and 5 more scripts. Values: 1 Right, 2 Left. |
| `0x1f7ed` | character_bags | high | investigation | The items each character carries, filled from the front. Indexed by MPEV030@0xa35, CHMODE2@0x720, SC2590@0x65e4, SHOPI@0x4bd and 7 more scripts. |
| `0x1fa81` | character_skill_ranks | high | investigation | The rank in each skill, 1 to 6 for E, D, C, B, A, S; 0 for a skill the character does not have. CHINIT writes the start. Set by CHINIT@0xcd, SC0650@0xf1df, SC1370@0x16c85, SC0110@0xf684 and 4 more scripts; indexed by CHMODE3@0x274, CHMODE4@0x7a6, BTLRES@0x8d3, CHMODE2@0xa79 and 4 more scripts. |
| `0x25841` | character_strength_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise strength (CHMODE1@0x1336). CHINIT writes it. Set by CHINIT@0x28; indexed by CHMODE1@0x1344, CHMODE2@0x8ee9. |
| `0x25855` | character_strength_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise strength (CHMODE1@0x1336). CHINIT writes it. Set by CHINIT@0x2d; indexed by CHMODE1@0x1359, CHMODE2@0x8efe. |
| `0x25869` | character_strength_limit_bases | high | investigation | What is added at the end to how high the player can raise strength (CHMODE1@0x1336). CHINIT writes it. Set by CHINIT@0x32; indexed by CHMODE1@0x1375, CHMODE2@0x8f1a. |
| `0x2587d` | character_vitality_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise vitality (CHMODE1@0x137c). CHINIT writes it. Set by CHINIT@0x37; indexed by CHMODE1@0x138a, CHMODE2@0x8f2f. |
| `0x25891` | character_vitality_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise vitality (CHMODE1@0x137c). CHINIT writes it. Set by CHINIT@0x3c; indexed by CHMODE1@0x139f, CHMODE2@0x8f44. |
| `0x258a5` | character_vitality_limit_bases | high | investigation | What is added at the end to how high the player can raise vitality (CHMODE1@0x137c). CHINIT writes it. Set by CHINIT@0x41; indexed by CHMODE1@0x13bb, CHMODE2@0x8f60. |
| `0x258b9` | character_agility_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise agility (CHMODE1@0x13c2). CHINIT writes it. Set by CHINIT@0x46; indexed by CHMODE1@0x13d0, CHMODE2@0x8f75. |
| `0x258cd` | character_agility_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise agility (CHMODE1@0x13c2). CHINIT writes it. Set by CHINIT@0x4b; indexed by CHMODE1@0x13e5, CHMODE2@0x8f8a. |
| `0x258e1` | character_agility_limit_bases | high | investigation | What is added at the end to how high the player can raise agility (CHMODE1@0x13c2). CHINIT writes it. Set by CHINIT@0x50; indexed by CHMODE1@0x1401, CHMODE2@0x8fa6. |
| `0x258f5` | character_dexterity_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise dexterity (CHMODE1@0x1408). CHINIT writes it. Set by CHINIT@0x55; indexed by CHMODE1@0x1416, CHMODE2@0x8fbb. |
| `0x25909` | character_dexterity_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise dexterity (CHMODE1@0x1408). CHINIT writes it. Set by CHINIT@0x5a; indexed by CHMODE1@0x142b, CHMODE2@0x8fd0. |
| `0x2591d` | character_dexterity_limit_bases | high | investigation | What is added at the end to how high the player can raise dexterity (CHMODE1@0x1408). CHINIT writes it. Set by CHINIT@0x5f; indexed by CHMODE1@0x1447, CHMODE2@0x8fec. |
| `0x25931` | character_intelligence_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise intelligence (CHMODE1@0x144e). CHINIT writes it. Set by CHINIT@0x64; indexed by CHMODE1@0x145c, CHMODE2@0x9001. |
| `0x25945` | character_intelligence_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise intelligence (CHMODE1@0x144e). CHINIT writes it. Set by CHINIT@0x69; indexed by CHMODE1@0x1471, CHMODE2@0x9016. |
| `0x25959` | character_intelligence_limit_bases | high | investigation | What is added at the end to how high the player can raise intelligence (CHMODE1@0x144e). CHINIT writes it. Set by CHINIT@0x6e; indexed by CHMODE1@0x148d, CHMODE2@0x9032. |
| `0x2596d` | character_spirit_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise spirit (CHMODE1@0x1494). CHINIT writes it. Set by CHINIT@0x73; indexed by CHMODE1@0x14a2, CHMODE2@0x9047. |
| `0x25981` | character_spirit_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise spirit (CHMODE1@0x1494). CHINIT writes it. Set by CHINIT@0x78; indexed by CHMODE1@0x14b7, CHMODE2@0x905c. |
| `0x25995` | character_spirit_limit_bases | high | investigation | What is added at the end to how high the player can raise spirit (CHMODE1@0x1494). CHINIT writes it. Set by CHINIT@0x7d; indexed by CHMODE1@0x14d3, CHMODE2@0x9078. |
| `0x259a9` | character_charm_limit_level_divisors | high | investigation | The level divided by this is one part of how high the player can raise charm (CHMODE1@0x14da). CHINIT writes it. Set by CHINIT@0x82; indexed by CHMODE1@0x14e8, CHMODE2@0x908d. |
| `0x259bd` | character_charm_limit_sum_divisors | high | investigation | The parameters' sum divided by this is one part of how high the player can raise charm (CHMODE1@0x14da). CHINIT writes it. Set by CHINIT@0x87; indexed by CHMODE1@0x14fd, CHMODE2@0x90a2. |
| `0x259d1` | character_charm_limit_bases | high | investigation | What is added at the end to how high the player can raise charm (CHMODE1@0x14da). CHINIT writes it. Set by CHINIT@0x8c; indexed by CHMODE1@0x1519, CHMODE2@0x90be. |
| `0x259e5` | character_parameter_costs | med | investigation | How dear it is to raise each parameter: a factor of its price in EX, by parameter and character. CHINIT writes it. Set by CHINIT@0x91; indexed by CHMODE1@0xaa3. |
| `0x25a71` | character_affection | high | investigation | 愛情度, without the part the level adds: the pages show this + 10 x level. INIT writes the start (180, 130, 150, 120 and 20 for characters 1 to 5), scenes add to it, and RITE reads it. Set by SC0000@0x4c8b4, SC1200@0xea86, SC1050@0x1bf13, SC1650@0xf223 and 15 more scripts; indexed by SC0000@0x4c8b4, SC1200@0xea86, SC1050@0x1bf13, SC1650@0xf223 and 19 more scripts. |
| `0x25aeb` | team_items | high | investigation | The party's own bag, with the key items 300 to 398. A new game starts with 300, 301, 321 and 322. Set by SC2990@0xc13, INIT@0x146; indexed by MPEV130@0x658, MPEV040@0x109, MPEV602@0x684, SC0550@0x4cea and 36 more scripts. |
| `0x266c4` | formation | high | investigation | The characters in the five places of the formation, -1 for an empty one, the front row first. MPEV700 to MPEV706 swap it with the other team's. Set by FORM@0x108c, SC0450@0xed9c, MPEV706@0x171d, SC0130@0xe65a and 22 more scripts; indexed by MPEV706@0x15e9, FORM@0x1d9, SETCHPOS@0x9a, SC0450@0x1ace and 33 more scripts. |
| `0x266ca` | demon_formation_enemies | high | investigation | The enemies of the four demons' battles (281 to 284 魔神), which come one after another: the first index is demons_beaten. EEINIT writes them. Set by EEINIT@0x25; indexed by ELSEL@0x35f3. |
| `0x26747` | demon_formation_x | high | investigation | The columns of demon_formation_enemies, as battle_formation_x has them. Set by EEINIT@0x2a; indexed by ELSEL@0x360a. |
| `0x267c4` | demon_formation_y | high | investigation | The rows of demon_formation_enemies, as battle_formation_y has them. Set by EEINIT@0x2f; indexed by ELSEL@0x3621. |
| `0x268b9` | ex_gain_rows | med | investigation | What EXPUP is to tell: up to ten gains, each a row (kind, character or item, amount) read down the columns. Indexed by SC0110@0x130e, SC0000@0x256df, SC1200@0x2923, SC1050@0x1b81a and 25 more scripts. |
| `0x268d8` | character_condition_levels | high | investigation | The level of each of the 39 conditions; the second index is the condition. Indexed by FIELD@0xa86, CHMODE4@0x19ce, MPEV115@0x13c, MPEV620@0x1c0 and 91 more scripts. |
| `0x26bfc` | battle_attack_item_overrides | med | investigation | The item each character would attack with while battle_attack_override_on is set, stepped by 1, 10 and 100 in BTLMENU. It looks like the developers' own aid. Indexed by BTLMENU@0x892, BTL@0xee6. |
| `0x26f30` | team_x | high | investigation | Where each team stands: the column on its map. Set by SC0730@0xefa; indexed by MPEV706@0x1567, MP700@0x141d, MP701@0x14a4, MP702@0x15df and 11 more scripts. |
| `0x26f32` | team_y | high | investigation | Where each team stands: the row on its map. Set by SC0730@0xeff; indexed by MPEV706@0x1573, MP700@0x1437, MP701@0x14be, MP702@0x15f9 and 11 more scripts. |
| `0x26f34` | team_facing | high | investigation | The way each team faces. Set by SC0730@0xf04; indexed by MPEV706@0x157f, MPEV700@0x25b7, MPEV701@0x1bf9, MPEV702@0x1240 and 3 more scripts. |
| `0x26f39` | character_condition_from_equipment | high | investigation | Not 0 where the condition comes from something the character wears, so that it stays. Indexed by MPEV115@0x113, MPEV620@0x197, SC0120@0xf10, MPEV003@0xd9a and 89 more scripts. |
| `0x27259` | team_formations | high | investigation | formation of each of the two teams while the party is split. Set by SC0470@0x39ef; indexed by MPEV706@0x15de, SC1370@0xc895, SC0520@0x9317, SC0450@0xeac6 and 14 more scripts. |
| `0x27e37` | map_chips | high | investigation | The chip kind of every cell, row by row. Set by MP000@0x15e0, MP001@0x15e5, MP002@0x15db, MP003@0x15e0 and 155 more scripts; indexed by FIELD@0x338, DRAWMAP@0x383, DRAWMAP3@0x430, APFIELD@0xe0 and 2 more scripts. |
| `0x28b5b` | map_chips_as_loaded | med | investigation | map_chips as the map's script wrote them, before the saved changes. Indexed by APFIELD@0x106, FIELD@0x343. |
| `0x2987f` | map_upper_chips | med | investigation | The chip kind drawn over the cell, 0 for none. Set by MP000@0x1702, MP001@0x1707, MP002@0x16fd, MP003@0x1702 and 155 more scripts; indexed by DRAWMAP@0x1cd, DRAWMAP2@0x1c2, DRAWMAP3@0x27a, FIELD@0x2590. |
| `0x2a5a3` | map_events | high | investigation | The event number of every cell, 0 for none. Set by MP000@0x1a68, MP001@0x19cd, MP002@0x1a13, MP003@0x1ec8 and 155 more scripts; indexed by FIELD@0x9d8, APFIELD@0xa7, DRAWMAP@0x5d3, DRAWMAP2@0x41b and 1 more script. |
| `0x2b2c7` | map_objects | high | investigation | The object kind that stands on every cell, 0 for none. Set by MP000@0x1829, MP001@0x182e, MP002@0x1824, MP003@0x1829 and 155 more scripts; indexed by MOVECH@0x0, FIELD@0x353, MPEV113@0x4c0, MPEV205@0x22a and 24 more scripts. |
| `0x2bfeb` | chip_source_x | high | investigation | Where the chip's picture is in map_chip_picture: x. Set by MP314@0x2d, MP022@0x2d, MP023@0x2d, MP130@0x2d and 155 more scripts; indexed by DRAWMAP@0x3a8, DRAWMAP2@0x39d, DRAWMAP3@0x455, FIELD@0x276b. |
| `0x2c0b3` | chip_source_y | high | investigation | Where the chip's picture is in map_chip_picture: y. Set by MP314@0x32, MP022@0x32, MP023@0x32, MP130@0x32 and 155 more scripts; indexed by DRAWMAP@0x3af, DRAWMAP2@0x3a4, DRAWMAP3@0x45c, FIELD@0x2772. |
| `0x2c17b` | chip_minimap_x | high | investigation | Where its little picture for the minimap is: x. Set by MP314@0x4b, MP022@0x4b, MP023@0x4b, MP130@0x4b and 155 more scripts; indexed by FIELD@0x2c7b, DRAWMAP@0x78a, DRAWMAP2@0x5d2, DRAWMAP3@0x837. |
| `0x2c243` | chip_minimap_y | high | investigation | Where its little picture for the minimap is: y. Set by MP314@0x50, MP022@0x50, MP023@0x50, MP130@0x50 and 155 more scripts; indexed by FIELD@0x2c82, DRAWMAP@0x791, DRAWMAP2@0x5d9, DRAWMAP3@0x83e. |
| `0x2c30b` | chip_flags | high | investigation | What is special about the chip kind. Bits: 0x1 the party cannot stand on it (FIELD@0x1954), 0x2 the walking party is not drawn over it, 0x4 not drawn. Set by MP314@0x37, MP022@0x37, MP023@0x37, MP130@0x37 and 156 more scripts; indexed by FIELD@0x39b, DRAWMAP@0x393, DRAWMAP3@0x440, DRAWMAP2@0x388 and 1 more script. |
| `0x2c3d3` | chip_widths | high | investigation | The picture's width. Set by MP314@0x3c, MP022@0x3c, MP023@0x3c, MP130@0x3c and 155 more scripts; indexed by DRAWMAP@0x3b6, DRAWMAP2@0x3ab, DRAWMAP3@0x463, FIELD@0x2779. |
| `0x2c49b` | chip_heights | high | investigation | The picture's height. Set by MP314@0x41, MP022@0x41, MP023@0x41, MP130@0x41 and 155 more scripts; indexed by DRAWMAP@0x3bd, DRAWMAP2@0x3b2, DRAWMAP3@0x46a, FIELD@0x2780. |
| `0x2c563` | chip_offsets | med | investigation | How far above its cell the picture stands. Set by MP314@0x46, MP022@0x46, MP023@0x46, MP130@0x46 and 155 more scripts; indexed by DRAWMAP@0x3c4, DRAWMAP2@0x3b9, DRAWMAP3@0x471, FIELD@0x2787. |
| `0x2c63e` | map_object_widths | high | investigation | The object picture's width. Set by MP612@0xb7c, MP611@0xb4f, MP613@0xb7c, MP054@0x1941 and 155 more scripts; indexed by DRAWMAP@0x608, DRAWMAP2@0x450, DRAWMAP3@0x6b5, FIELD@0x2af9 and 1 more script. |
| `0x2c6a2` | map_object_heights | high | investigation | The object picture's height. Set by MP612@0xb81, MP611@0xb54, MP613@0xb81, MP054@0x1946 and 155 more scripts; indexed by MOVECH@0x5b, DRAWMAP@0x60f, DRAWMAP2@0x457, DRAWMAP3@0x6bc and 1 more script. |
| `0x2c706` | map_object_source_x | high | investigation | Where it is in map_object_picture: x. Set by MP612@0xb72, MP611@0xb45, MP613@0xb72, MP054@0x1937 and 155 more scripts; indexed by MOVECH@0x37, DRAWMAP@0x5fa, DRAWMAP2@0x442, DRAWMAP3@0x6a7 and 1 more script. |
| `0x2c76a` | map_object_source_y | high | investigation | Where it is in map_object_picture: y. Set by MP612@0xb77, MP611@0xb4a, MP613@0xb77, MP054@0x193c and 155 more scripts; indexed by MOVECH@0x43, DRAWMAP@0x601, DRAWMAP2@0x449, DRAWMAP3@0x6ae and 1 more script. |
| `0x2c7ce` | map_object_offsets | med | investigation | How far above its cell it stands. Set by MP612@0xb86, MP611@0xb59, MP613@0xb86, MP054@0x194b and 155 more scripts; indexed by MOVECH@0x67, DRAWMAP@0x632, DRAWMAP2@0x47a, DRAWMAP3@0x6df and 1 more script. |
| `0x2c832` | map_object_flags | high | investigation | What is special about the object kind. Bits: 0x1 gone once its event is done, 0x2 has frames. Set by MP612@0xb8b, MP611@0xb5e, MP613@0xb8b, MP054@0x1950 and 155 more scripts; indexed by APFIELD@0xd1, FIELD@0x363, DRAWMAP@0x5be, DRAWMAP2@0x406 and 1 more script. |
| `0x2c896` | map_object_next_kinds | med | investigation | The object kind that is its next frame. Set by MP612@0xb90, MP611@0xb63, MP613@0xb90, MP054@0x1955 and 155 more scripts; indexed by MPEV113@0x4d0, MPEV205@0x23a, MPEV412@0x26f, MPEV710@0xb6 and 19 more scripts. |
| `0x2c8fa` | map_object_frame_times | med | investigation | How long the frame stays. Set by MP612@0xb95, MP611@0xb68, MP613@0xb95, MP054@0x195a and 155 more scripts; indexed by FIELD@0x2f93. |
| `0x2c9a4` | map_event_flags | high | investigation | What starts each event of the map. Bits: 0x1 marked as done once it ran, 0x2 by stepping on its cell, 0x4 by the talk key on its cell, 0x8 by walking against its cell, 0x10 by the talk key in front of its cell, 0x10000 it blocks the way until it is done, 0x20000 it blocks the way for good. Set by MP514@0x1a0e, MP603@0xd0c, MP030@0x1e28, MP113@0x1d0b and 155 more scripts; indexed by FIELD@0x9f9. |
| `0x2cabc` | character_battle_portraits | med | investigation | The face shown in the battle's corner (resource id). Set by CHINIT2@0x5; indexed by BTL@0x8e4. |
| `0x2cad0` | character_battle_pictures | med | investigation | The picture shown as the character acts: the first index is 0 for an attack, 1 for magic, 2 for a technique, the second the character. Set by CHINIT2@0xa; indexed by BTL@0x14fa. |
| `0x2cb0c` | skill_rank_thresholds | high | investigation | The experience it takes to reach rank D, C, B, A and S in skill_arg_id for character_arg_id. MLINIT writes them (0x7fffffff where that rank is out of reach). Set by MLINIT@0x0; indexed by CHMODE3@0x381, CHMODE4@0xe76, BTLRES@0x8f7. |
| `0x2cb11` | item_ranks | high | investigation | The skill rank needed to use it, 1 to 6 for E, D, C, B, A, S; 0 for none. Set by ITINIT@0x25ad; indexed by CHMODE2@0xa84, CHMODE4@0x7cd, SHOP@0x872, CHMODE5@0x77a and 1 more script. |
| `0x2e281` | item_mp_costs | high | investigation | MP it takes to use. Set by ITINIT@0xb6e3; indexed by BTL@0x299a, CHMODE4@0x80a. |
| `0x2f9f1` | item_tp_costs | high | investigation | TP it takes to use. Set by ITINIT@0x11196; indexed by BTL@0x2a30, CHMODE4@0x826. |
| `0x31161` | item_elements | high | investigation | The element of its attack, a row of affinity_percents. Set by ITINIT@0x1531; indexed by CHMODE@0x24dc, BTL@0x25de, CHMODE2@0x2839, CHMODE4@0xb8d and 2 more scripts. |
| `0x328d1` | item_targets | high | investigation | Whom it is used on. Set by ITINIT@0x14, BTL@0x17b4; indexed by BTL@0x1b34, CHMODE4@0xbb9, SHOP@0x970, SHOPI@0x22c4. Values: 1 Enemies, 2 Allies, 3 The user. |
| `0x34041` | item_area_widths | high | investigation | How many columns of the 5 x 7 battle grid it reaches. On allies 1 means one of them, more all of them. Set by ITINIT@0x19, BTL@0x17aa; indexed by BTLRTN@0x9e, BTL@0xf63, CHMODE2@0x3476, CHMODE4@0xbf3 and 2 more scripts. |
| `0x357b1` | item_area_heights | high | investigation | How many rows of the battle grid it reaches. Set by ITINIT@0x1e, BTL@0x17af; indexed by BTLRTN@0xaa, BTL@0xf76, CHMODE2@0x81cf, CHMODE4@0xc91 and 2 more scripts. |
| `0x36f21` | item_charge_times | high | investigation | The wait before the action takes place; the user's speed is taken off. Set by ITINIT@0x23; indexed by BTL@0xf3a, CHMODE4@0xcba. |
| `0x38691` | item_min_charge_times | high | investigation | The least the wait before the action can be. Set by ITINIT@0x28; indexed by BTL@0xf4d. |
| `0x39e01` | item_recovery_times | high | investigation | The wait after the action; the user's speed is taken off. Set by ITINIT@0x2d; indexed by BTL@0x3292, CHMODE4@0xcfa. |
| `0x3b571` | item_min_recovery_times | high | investigation | The least the wait after the action can be. Set by ITINIT@0x32; indexed by BTL@0x32a5. |
| `0x3cce1` | item_conditions | high | investigation | The condition it gives (1 to 39), or 100 to 107 for one of the cures of a group. Set by ITINIT@0x389; indexed by BTL@0x19f6, CHMODE4@0x1971, CHMODE2@0x8392. |
| `0x3e451` | item_condition_levels | high | investigation | The level of that condition; 0 cures it. Set by ITINIT@0x38e; indexed by CHMODE4@0x1cd8, CHMODE2@0x83bd, BTL@0x646e. |
| `0x3fbc1` | item_classes | high | investigation | The item's class, 1 to 74, for its icon and the item book's order. Set by ITINIT@0x5; indexed by CHMODE2@0x730, SHOP@0x40a, CHMODE@0x2eb8, CHMODE5@0x49a and 5 more scripts. |
| `0x41331` | item_equip_slots | high | investigation | Which hand a piece of equipment takes. Set by ITINIT@0x2594; indexed by CHMODE2@0xe30, SHOP@0x1c98. Values: 0 Body, 1 Attacking hand, 2 Both hands, 3 Other hand. |
| `0x42aa1` | item_reach | high | investigation | 1 for a close attack, which loses strength with each row between, 2 for one that does not. Set by ITINIT@0x2599; indexed by BTL@0x54ce. |
| `0x44211` | item_experience_parameters | med | investigation | Which parameter (1 to 7) is added to the skill experience when it is used. Set by ITINIT@0x259e; indexed by BTL@0x2b45, CHMODE4@0x16c6. |
| `0x45981` | item_use_flags | high | investigation | Where the item can be used. Bits: 0x1 in the field, 0x2 in battle, 0x4 equipped. Set by ITINIT@0xa; indexed by CHMODE2@0xa41, CHMODE5@0x737, ITMODE@0xc42, SHOP@0x299e and 2 more scripts. |
| `0x470f1` | item_user_masks | high | investigation | A bit for each character who can use it (bit 0 for character 0). Set by ITINIT@0xf; indexed by CHMODE2@0xa56, SHOP@0x828, CHMODE5@0x74c, SHOPI@0x2237 and 1 more script. |
| `0x48861` | item_hit | high | investigation | Added to the chance to hit. Set by ITINIT@0x25df; indexed by BTL@0x5342. |
| `0x49fd1` | item_evasion | high | investigation | Added to the chance to dodge. Set by ITINIT@0x8d58; indexed by BTL@0x5373. |
| `0x4b741` | item_critical | high | investigation | Added to the chance of a critical hit. Set by ITINIT@0x2657; indexed by BTL@0x541d. |
| `0x4ceb1` | item_powers | high | investigation | The attack strength of a magic or a technique. Set by ITINIT@0x1559; indexed by BTL@0x5fcb. |
| `0x4e621` | item_power_rates | high | investigation | What the difference of magic attack and magic defense is multiplied by. Set by ITINIT@0xb6de; indexed by BTL@0x6137. |
| `0x4fd91` | item_heal_hp | high | investigation | HP it gives back. Set by ITINIT@0x37; indexed by CHMODE2@0x81ac, BTL@0x6368, CHMODE4@0x17c1. |
| `0x51501` | item_heal_mp | high | investigation | MP it gives back. Set by ITINIT@0x48d; indexed by BTL@0x63b1, CHMODE2@0x82c4, CHMODE4@0x1851. |
| `0x52c71` | item_heal_tp | high | investigation | TP it gives back. Set by ITINIT@0x587; indexed by BTL@0x63fa, CHMODE2@0x832b, CHMODE4@0x18e1. |
| `0x543e1` | item_consumed_flags | med | investigation | 1 on every consumable; no script reads it. Set by ITINIT@0x3c. |
| `0x55b51` | item_condition_turns | high | investigation | How long the condition lasts: battle frames in a battle, steps in the field. Set by ITINIT@0x384; indexed by BTL@0x6a81, CHMODE4@0x1cff, CHMODE2@0x85fd. |
| `0x572c1` | item_random_amounts | high | investigation | How much chance adds to the attack, from 0 up to this. Set by ITINIT@0x41; indexed by BTL@0x55f9, CHMODE4@0x17d6, CHMODE2@0x8183. |
| `0x58a31` | item_cursed_flags | high | investigation | 1 when the item is cursed: DETOXIFY takes the curse off. Set by ITINIT@0x2beb; indexed by CHMODE2@0x7ba, DETOXIFY@0x2e5, SHOPT@0xca2. |
| `0x5a1a1` | item_max_hp_bonuses | high | investigation | Added to max HP while equipped. Set by ITINIT@0xa911; indexed by CALCBATP@0x6b0, CALCBATP2@0x65b. |
| `0x5b911` | item_max_mp_bonuses | high | investigation | Added to max MP while equipped. Set by ITINIT@0xa943; indexed by CALCBATP@0x6cc, CALCBATP2@0x669. |
| `0x5d081` | item_max_tp_bonuses | high | investigation | Added to max TP while equipped. Set by ITINIT@0xa970; indexed by CALCBATP@0x6e8, CALCBATP2@0x677. |
| `0x5e7f1` | item_attack_bonuses | high | investigation | Added to the attack while equipped. Set by ITINIT@0x8d9; indexed by BTL@0x52cb, CALCBATP@0x6f6, CALCBATP2@0x685. |
| `0x5ff61` | item_defense_bonuses | high | investigation | Added to the defense while equipped. Set by ITINIT@0xbd1; indexed by BTL@0x6afd, CALCBATP@0x719, CALCBATP2@0x69a. |
| `0x616d1` | item_magic_attack_bonuses | high | investigation | Added to the magic attack while equipped. Set by ITINIT@0xa55; indexed by BTL@0x6b97, CALCBATP@0x73c, CALCBATP2@0x6af. |
| `0x62e41` | item_magic_defense_bonuses | high | investigation | Added to the magic defense while equipped. Set by ITINIT@0xc8f; indexed by BTL@0x6c31, CALCBATP@0x75f, CALCBATP2@0x6c4. |
| `0x645b1` | item_attack_count_bonuses | high | investigation | Added to the number of attacks while equipped. Set by ITINIT@0xe6a; indexed by BTL@0x5c30, CALCBATP@0x782, CALCBATP2@0x6d9. |
| `0x65d21` | item_defense_count_bonuses | high | investigation | Added to the number of blocks while equipped. Set by ITINIT@0xfe6; indexed by BTL@0x6d65, CALCBATP@0x7a5, CALCBATP2@0x6ee. |
| `0x67491` | item_physical_resistance_bonuses | high | investigation | Added to the resistance of the body (肉体抵抗) while equipped. Set by ITINIT@0x1162; indexed by BTL@0x6dff, CALCBATP@0x7c8, CALCBATP2@0x703. |
| `0x68c01` | item_mental_resistance_bonuses | high | investigation | Added to the resistance of the mind (精神抵抗) while equipped. Set by ITINIT@0x1220; indexed by BTL@0x6e99, CALCBATP@0x7eb, CALCBATP2@0x718. |
| `0x6a371` | item_physical_speed_bonuses | high | investigation | Added to the speed of the body (肉体速度) while equipped. Set by ITINIT@0x12de; indexed by BTL@0x6f33, CALCBATP@0x80e, CALCBATP2@0x72d. |
| `0x6bae1` | item_mental_speed_bonuses | high | investigation | Added to the speed of the mind (精神速度) while equipped. Set by ITINIT@0x139c; indexed by BTL@0x6fcd, CALCBATP@0x831, CALCBATP2@0x742. |
| `0x6d251` | item_luck_bonuses | high | investigation | Added to the luck while equipped. Set by ITINIT@0x8d78; indexed by CALCBATP@0x854, CALCBATP2@0x757. |
| `0x6e9c1` | item_max_hp_rates | high | investigation | What max HP is multiplied by while equipped, in tenths. Set by ITINIT@0xaace; indexed by CALCBATP@0x877, CALCBATP2@0x76c. |
| `0x70131` | item_buy_prices | high | investigation | The price in a shop. Set by ITINIT@0x46; indexed by SHOP@0x7e5, SHOPI@0x14c6. |
| `0x718a1` | item_sell_prices | high | investigation | What a shop pays for it. Set by ITINIT@0x4b; indexed by SHOPT@0xbe5, CHMODE2@0x167b. |
| `0x73011` | affinity_percents | high | investigation | How much of an attack's strength gets through, in percent: the row is the attack's element, the column the target's. In rows 11 to 13 it is how well the target resists conditions of that kind. Set by ITINIT@0x16775; indexed by BTL@0x4c7e. |
| `0x731a2` | battle_unit_grid | high | investigation | The 7 rows of 5 cells, with the unit that stands in each. Set by SETCHPOS@0xa8, SETENPOS@0xb; indexed by BTL@0x240d, SETENPOS@0x17c, SETCHPOS@0x21. |
| `0x731c5` | battle_unit_ids | high | investigation | Who is in the slot: a character id with bit 0x20000 set, or an enemy id. Set by BTL@0x8016, SETENPOS@0x1c; indexed by BTL@0xded, BTLRTN@0xc, BTLMENU@0x5b, SETCHPOS@0x5e and 1 more script. |
| `0x731d9` | battle_x | high | investigation | The column of the slot's unit in the 5 x 7 grid. Set by SETENPOS@0x21; indexed by BTLRTN@0xe4, BTL@0x1bca, SETCHPOS@0x6a, DT001@0xe and 19 more scripts. |
| `0x731ed` | battle_y | high | investigation | Its row; 0 to 4 are the enemies', 5 and 6 the party's front and back. Set by SETENPOS@0x26; indexed by BTL@0x1bd6, BTLRTN@0x10c, SETCHPOS@0x76, DT001@0x1a and 19 more scripts. |
| `0x73201` | battle_slot_grid | high | investigation | The same grid with the slot + 1. Set by SETENPOS@0x17; indexed by BTL@0x4c6, SETCHPOS@0x31, SETENPOS@0xa67. |
| `0x73224` | battle_hp | high | investigation | HP now. Set by BTL@0x8011; indexed by BTL@0xdfb, BTLRTN@0x49, SETENPOS@0xb05, SETCHPOS@0x20a. |
| `0x73238` | battle_max_hp | high | investigation | Max HP. Indexed by BTL@0x245f, BTLRTN@0x2e2, SETENPOS@0xb28, SETCHPOS@0x21d. |
| `0x7324c` | battle_mp | high | investigation | MP now. Indexed by BTL@0x1853, SETENPOS@0xb52, SETCHPOS@0x230. |
| `0x73260` | battle_max_mp | high | investigation | Max MP. Indexed by BTL@0x2485, SETENPOS@0xb7c, SETCHPOS@0x243. |
| `0x73274` | battle_tp | high | investigation | TP now. Indexed by BTL@0x18eb, SETENPOS@0xba6, SETCHPOS@0x256. |
| `0x73288` | battle_max_tp | high | investigation | Max TP. Indexed by BTL@0x24ab, SETENPOS@0xbd0, SETCHPOS@0x269. |
| `0x7329c` | battle_attacks | high | investigation | The attack. Indexed by BTL@0x24db, CHMODE2@0x26d2, SETENPOS@0xc01, SETCHPOS@0x2a3. |
| `0x732b0` | battle_defenses | high | investigation | The defense. Indexed by BTL@0x24f0, SETENPOS@0xc2b, CHMODE2@0x26ee, SETCHPOS@0x2b8. |
| `0x732c4` | battle_magic_attacks | high | investigation | The magic attack. Indexed by BTL@0x2505, SETENPOS@0xc55, CHMODE2@0x270a, SETCHPOS@0x2cd. |
| `0x732d8` | battle_magic_defenses | high | investigation | The magic defense. Indexed by BTL@0x251a, SETENPOS@0xc7f, CHMODE2@0x2726, SETCHPOS@0x2e2. |
| `0x732ec` | battle_attack_counts | high | investigation | The number of attacks. Indexed by BTL@0x252f, SETENPOS@0xca9, CHMODE2@0x2742, SETCHPOS@0x2f7. |
| `0x73300` | battle_defense_counts | high | investigation | The number of blocks. Indexed by BTL@0x2544, SETENPOS@0xcd3, CHMODE2@0x275e, SETCHPOS@0x30c. |
| `0x73314` | battle_physical_resistances | high | investigation | The resistance of the body. Indexed by BTL@0x2559, SETENPOS@0xcfd, CHMODE2@0x277a, SETCHPOS@0x321. |
| `0x73328` | battle_mental_resistances | high | investigation | The resistance of the mind. Indexed by BTL@0x256e, SETENPOS@0xd27, CHMODE2@0x2796, SETCHPOS@0x336. |
| `0x7333c` | battle_physical_speeds | high | investigation | The speed of the body. Indexed by BTL@0x613, SETENPOS@0xd51, CHMODE2@0x27b2, SETCHPOS@0x34b. |
| `0x73350` | battle_mental_speeds | high | investigation | The speed of the mind. Indexed by BTL@0x61a, SETENPOS@0xd7b, CHMODE2@0x27ce, SETCHPOS@0x360. |
| `0x73364` | battle_luck | high | investigation | The luck. Indexed by BTL@0x650, SETENPOS@0xda5, CHMODE2@0x27ea, SETCHPOS@0x375. |
| `0x73378` | battle_elements | high | investigation | The element it defends with. Indexed by BTL@0x25d0, CHMODE2@0x282b, SETCHPOS@0x3a4, SETENPOS@0xf2b. |
| `0x7338c` | battle_ex | high | investigation | EX it gives when beaten. Indexed by BTL@0x5760, SETENPOS@0xf3e. |
| `0x733a2` | battle_formation_enemies | high | investigation | The enemies of the set. Set by ELSEL@0x1c; indexed by ELSEL@0x35fe, SETENPOS@0x86, BTL@0xcfaf. |
| `0x733af` | battle_formation_x | high | investigation | Their columns: 1 to 5 from the left; 0 any free one; 6 one of the two left ones and 7 one of the three right ones, which SETENPOS knows with a row of 1 to 5 and no set uses. Of a large enemy it is the leftmost. Set by ELSEL@0x21; indexed by ELSEL@0x3615, SETENPOS@0xd2. |
| `0x733bc` | battle_formation_y | high | investigation | Their rows: 1 to 5, of which 5 is the nearest to the party; 0 any free one. Of a large enemy it is the farthest. Set by ELSEL@0x26; indexed by ELSEL@0x362c, SETENPOS@0xde. |
| `0x733cd` | enemy_action_pictures | med | investigation | The picture shown as it acts (BTL@0xbfd7), a resource id. Set by EPINIT@0xeb; indexed by BTL@0xbfc2. |
| `0x737b5` | enemy_battle_pictures | high | investigation | Its picture in the battle (resource id). Set by EPINIT@0xf0; indexed by BTL@0x340a. |
| `0x73b9d` | enemy_base_levels | high | investigation | Its lowest level. Set by EPINIT@0x5; indexed by BTL@0x7728, SETENPOS@0xa7e. |
| `0x73f85` | enemy_max_levels | high | investigation | Its highest level. Set by EPINIT@0xa; indexed by BTL@0x775c, SETENPOS@0xaab. |
| `0x7436d` | enemy_unread_flags | high | investigation | 1 on every enemy; no script reads it. Set by EPINIT@0xf. |
| `0x74755` | enemy_ranks | med | investigation | 0 to 5; 4 and 5 are bosses. Set by EPINIT@0x14; indexed by BTL@0x72b9. |
| `0x74b3d` | enemy_elements | high | investigation | The element it defends with, a column of affinity_percents. Set by EPINIT@0x19; indexed by BTL@0x7990, SETENPOS@0xf32. |
| `0x74f25` | enemy_sizes | med | investigation | How much of the battle grid it takes up: 1, 2, 3 or 5. Set by EPINIT@0x1e; indexed by SETENPOS@0x92, BTL@0x797d. |
| `0x7530d` | enemy_hp | high | investigation | HP at the base level. Set by EPINIT@0x23; indexed by SETENPOS@0xb0c. |
| `0x756f5` | enemy_max_hp | high | investigation | Max HP at the base level; the same number as enemy_hp. Set by EPINIT@0x28; indexed by SETENPOS@0xb2f. |
| `0x75add` | enemy_hp_growth | high | investigation | HP each level adds. Set by EPINIT@0x2d; indexed by SETENPOS@0xaf7. |
| `0x75ec5` | enemy_mp | high | investigation | MP at the base level. Set by EPINIT@0x32; indexed by SETENPOS@0xb59. |
| `0x762ad` | enemy_max_mp | high | investigation | Max MP at the base level. Set by EPINIT@0x37; indexed by SETENPOS@0xb83. |
| `0x76695` | enemy_mp_growth | high | investigation | MP each level adds, in tenths. Set by EPINIT@0x3c; indexed by SETENPOS@0xb3d. |
| `0x76a7d` | enemy_tp | high | investigation | TP at the base level. Set by EPINIT@0x41; indexed by SETENPOS@0xbad. |
| `0x76e65` | enemy_max_tp | high | investigation | Max TP at the base level. Set by EPINIT@0x46; indexed by SETENPOS@0xbd7. |
| `0x7724d` | enemy_tp_growth | high | investigation | TP each level adds, in tenths. Set by EPINIT@0x4b; indexed by SETENPOS@0xb91. |
| `0x77635` | enemy_attacks | high | investigation | Its attack at the base level, in hundredths. Set by EPINIT@0x50; indexed by BTL@0x77b6, SETENPOS@0xbf3. |
| `0x77a1d` | enemy_attack_growth | high | investigation | What each level adds to its attack, in hundredths. Set by EPINIT@0x55; indexed by BTL@0x77a8, SETENPOS@0xbe5. |
| `0x77e05` | enemy_defenses | high | investigation | Its defense at the base level, in hundredths. Set by EPINIT@0x5a; indexed by BTL@0x77e0, SETENPOS@0xc1d. |
| `0x781ed` | enemy_defense_growth | high | investigation | What each level adds to its defense, in hundredths. Set by EPINIT@0x5f; indexed by BTL@0x77d2, SETENPOS@0xc0f. |
| `0x785d5` | enemy_magic_attacks | high | investigation | Its magic attack at the base level, in hundredths. Set by EPINIT@0x988; indexed by BTL@0x780a, SETENPOS@0xc47. |
| `0x789bd` | enemy_magic_attack_growth | high | investigation | What each level adds to its magic attack, in hundredths. Set by EPINIT@0xa4f; indexed by BTL@0x77fc, SETENPOS@0xc39. |
| `0x78da5` | enemy_magic_defenses | high | investigation | Its magic defense at the base level, in hundredths. Set by EPINIT@0x64; indexed by BTL@0x7834, SETENPOS@0xc71. |
| `0x7918d` | enemy_magic_defense_growth | high | investigation | What each level adds to its magic defense, in hundredths. Set by EPINIT@0x69; indexed by BTL@0x7826, SETENPOS@0xc63. |
| `0x79575` | enemy_attack_counts | high | investigation | Its number of attacks at the base level, in hundredths. Set by EPINIT@0x6e; indexed by BTL@0x785e, SETENPOS@0xc9b. |
| `0x7995d` | enemy_attack_count_growth | high | investigation | What each level adds to its number of attacks, in hundredths. Set by EPINIT@0x73; indexed by BTL@0x7850, SETENPOS@0xc8d. |
| `0x79d45` | enemy_defense_counts | high | investigation | Its number of blocks at the base level, in hundredths. Set by EPINIT@0x78; indexed by BTL@0x7888, SETENPOS@0xcc5. |
| `0x7a12d` | enemy_defense_count_growth | high | investigation | What each level adds to its number of blocks, in hundredths. Set by EPINIT@0x7d; indexed by BTL@0x787a, SETENPOS@0xcb7. |
| `0x7a515` | enemy_physical_resistances | high | investigation | Its resistance of the body at the base level, in hundredths. Set by EPINIT@0x82; indexed by BTL@0x78b2, SETENPOS@0xcef. |
| `0x7a8fd` | enemy_physical_resistance_growth | high | investigation | What each level adds to its resistance of the body, in hundredths. Set by EPINIT@0x220a; indexed by BTL@0x78a4, SETENPOS@0xce1. |
| `0x7ace5` | enemy_mental_resistances | high | investigation | Its resistance of the mind at the base level, in hundredths. Set by EPINIT@0x87; indexed by BTL@0x78dc, SETENPOS@0xd19. |
| `0x7b0cd` | enemy_mental_resistance_growth | high | investigation | What each level adds to its resistance of the mind, in hundredths. Set by EPINIT@0x2214; indexed by BTL@0x78ce, SETENPOS@0xd0b. |
| `0x7b4b5` | enemy_physical_speeds | high | investigation | Its speed of the body at the base level, in hundredths. Set by EPINIT@0x8c; indexed by BTL@0x7906, SETENPOS@0xd43. |
| `0x7b89d` | enemy_physical_speed_growth | high | investigation | What each level adds to its speed of the body, in hundredths. Set by EPINIT@0x91; indexed by BTL@0x78f8, SETENPOS@0xd35. |
| `0x7bc85` | enemy_mental_speeds | high | investigation | Its speed of the mind at the base level, in hundredths. Set by EPINIT@0x96; indexed by BTL@0x7930, SETENPOS@0xd6d. |
| `0x7c06d` | enemy_mental_speed_growth | high | investigation | What each level adds to its speed of the mind, in hundredths. Set by EPINIT@0x9b; indexed by BTL@0x7922, SETENPOS@0xd5f. |
| `0x7c455` | enemy_luck | high | investigation | Its luck at the base level, in hundredths. Set by EPINIT@0xa0; indexed by BTL@0x795a, SETENPOS@0xd97. |
| `0x7c83d` | enemy_luck_growth | high | investigation | What each level adds to its luck, in hundredths. Set by EPINIT@0xa5; indexed by BTL@0x794c, SETENPOS@0xd89. |
| `0x7cc25` | enemy_action_chances | high | investigation | Columns 1 to 9: how likely each of its actions is, out of 100, added up from column to column. Set by EPINIT@0xaa; indexed by BTL@0x43e6. |
| `0x7f335` | enemy_action_targets | high | investigation | The target rule of the action in the same column, which BTLRTN carries out: 1 one of the party, 2 one of its own side, and 15 rules more. Set by EPINIT@0xaf; indexed by BTLRTN@0x13. |
| `0x81a45` | enemy_action_items | high | investigation | The item id of the action in the same column: a magic, a technique, a summons or an attack of the enemies (5000 and up). Set by EPINIT@0xb4; indexed by BTL@0x440b. |
| `0x84155` | enemy_ex | high | investigation | EX it gives. Set by EPINIT@0xd7; indexed by BTL@0x8472, SETENPOS@0xf45. |
| `0x8453d` | enemy_money | high | investigation | Money it gives. Set by EPINIT@0xdc; indexed by BTL@0x84a6. |
| `0x84925` | enemy_drop_chances | high | investigation | The chance, out of 100, that it leaves the item of the same column. Set by EPINIT@0xe1; indexed by BTL@0x84e7. |
| `0x854dd` | enemy_drop_items | high | investigation | The items it may leave. Set by EPINIT@0xe6; indexed by BTL@0x8500. |
| `0x86097` | battle_action_items | high | investigation | The item id of the action each slot is about to carry out; -1 none, -3 defending. Indexed by BTL@0x82e, BTLRTN@0x92, CHMODE2@0x1412, CHMODE4@0x14ce and 1 more script. |
| `0x860bf` | battle_wait_starts | med | investigation | What the wait started from, for its bar. Indexed by BTL@0x8b9. |
| `0x860d3` | battle_target_masks | high | investigation | A bit for each slot the action reaches. Set by BTL@0x811; indexed by BTL@0x220f, BTLRTN@0x0. |
| `0x860e9` | chip_battle_backgrounds | high | investigation | The battle's background when a fight starts on this chip. Set by MP206@0x55, MP040@0x55, MP516@0x55, MP512@0x55 and 156 more scripts; indexed by FIELD@0x1103. |
| `0x861b6` | battle_character_ex_won | high | investigation | EX each character earned alone by acting. Set by BTL@0x1a5; indexed by BTL@0x5775, BTLRES@0x149. |
| `0x861e7` | effect_frames | med | investigation | The frames each effect goes through. Set by DTINIT@0xc; indexed by DTINIT@0x53f2, BTL@0x927e. |
| `0x86381` | shop_items | high | investigation | What the shop in play sells: three pages of eight item ids. SHINIT writes them by shop_kind and current_place_id. Set by SHINIT@0x0; indexed by SHOP@0x3a2. |
| `0x866df` | fusion_results | high | investigation | For the chosen crystal, the item each item id turns into; 0 where they do not go together. CIINIT writes it. Set by CIINIT@0x0; indexed by SHOPI@0x10ad. |
| `0x872a1` | battle_sizes | med | investigation | enemy_sizes of the slot; 1 for a character. Indexed by BTL@0x4f4, DT001@0x11f, DT003@0xd9, DT005@0xdd and 2 more scripts. |
| `0x872b5` | battle_condition_turns | high | investigation | How long each condition still lasts. The second index is the condition. Set by SETENPOS@0x32; indexed by BTL@0x2617, BTLRTN@0xc38, CHMODE2@0x28a9, BTLMENU@0xa9 and 1 more script. |
| `0x875d5` | battle_condition_levels | high | investigation | The level of each condition. The second index is the condition. Set by SETENPOS@0x3e; indexed by BTL@0x2632, CHMODE2@0x28b9, SETCHPOS@0x406. |
| `0x87902` | battle_condition_sources | high | investigation | The item each condition came from. The second index is the condition. Indexed by BTL@0x6a45. |
| `0x87c22` | battle_condition_from_equipment | high | investigation | Not 0 where the condition comes from equipment. The second index is the condition. Set by SETENPOS@0x6e; indexed by BTL@0x6688, CHMODE2@0x2867, SETCHPOS@0x454. |
| `0x87f42` | item_equip_conditions | high | investigation | The condition the wearer has as long as it is equipped. Set by ITINIT@0x2be1; indexed by DETOXIFY@0x13e3, CALCBATP@0x8a8, CALCBATP2@0x78f. |
| `0x896b2` | item_equip_condition_levels | high | investigation | The level of that condition. Set by ITINIT@0x2be6; indexed by CALCBATP@0x8df, CALCBATP2@0x7b7. |
| `0x8ae23` | battle_aim_x | high | investigation | The column the action is aimed at. Indexed by BTLRTN@0x134, BTL@0x1026. |
| `0x8ae37` | battle_aim_y | high | investigation | The row the action is aimed at. Indexed by BTLRTN@0x140, BTL@0x1032. |
| `0x8ae4b` | battle_levels | high | investigation | The unit's level. Indexed by BTL@0x268a, SETENPOS@0xad5, SETCHPOS@0x46e. |
| `0x8ae63` | item_required_items | high | investigation | An item that must be equipped to use this one: the first id of its hundred, and any of that hundred will do. 0 for none. Set by ITINIT@0x83e9; indexed by CHMODE4@0x89b. |
| `0x8c5d4` | battle_condition_recoveries | med | investigation | How far a condition that fades step by step has come, 0 to 10. The second index is the condition. Set by SETENPOS@0x4a; indexed by BTL@0x27f5. |
| `0x8c8f4` | battle_condition_ticks | med | investigation | Frames until such a condition is looked at again. The second index is the condition. Set by SETENPOS@0x56; indexed by BTL@0x2810. |
| `0x8cc14` | battle_condition_strengths | med | investigation | The strength behind each condition: the giver's resistance or speed, which the later rolls to shake it off use. The second index is the condition. Set by SETENPOS@0x62; indexed by BTL@0x2669, CHMODE2@0x292d, SETCHPOS@0x43d. |
| `0x8cf44` | preview_stats | high | investigation | What the character's values would be with the change being looked at; CALCBATP2 works them out as CALCBATP does. Set by CALCBATP2@0xd3; indexed by CHMODE2@0x7625, CALCBATP2@0x9a6, CHMODE1@0x891, SHOP@0x1daa. |
| `0x8cf52` | preview_parameter_steps | high | investigation | How much each parameter is being raised on the page. Set by CHMODE1@0x422, CHMODE2@0x75d1, SHOP@0x1d78; indexed by CALCBATP2@0x2a, CHMODE1@0x6c3. |
| `0x8cf59` | preview_equipment | med | investigation | The four pieces of equipment CALCBATP2 counts. Set by CHMODE2@0xd59, SHOP@0x1c59, CHMODE1@0x679; indexed by CALCBATP2@0x5f7, CHMODE2@0xe62, SHOP@0x1cca. |
| `0x2be` | — | low | auto-shape | array |
| `0x3a1` | — | low | auto-shape | array |
| `0x861e1` | — | low | auto-shape | array |
| `0x861e3` | — | low | auto-shape | array |
| `0x861e5` | — | low | auto-shape | array |
| `0x8637b` | — | low | auto-shape | array |
| `0x8637d` | — | low | auto-shape | array |
| `0x8637f` | — | low | auto-shape | array |
| `0x863a3` | — | low | auto-shape | array |
| `0x863a5` | — | low | auto-shape | array |
| `0x863a7` | — | low | auto-shape | array |
| `0x863a9` | — | low | auto-shape | array |
| `0x8653b` | — | low | auto-shape | array |
| `0x8653d` | — | low | auto-shape | array |
| `0x86607` | — | low | auto-shape | array |
| `0x86609` | — | low | auto-shape | array |
| `0x8660d` | — | low | auto-shape | array |
| `0x8660f` | — | low | auto-shape | array |
| `0x8729d` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM3 runs next, once a pass of its loop. Set by ALLMAP@0x16b4, SC0550@0xd3e, MPEV710@0x3cc, MPEV054@0x54f and 183 more scripts; read by CHMODE2@0x24d, CHMODE4@0x1e2, SYSTEM3@0x251, BUNKI@0x546 and 305 more scripts. Values: 1 Scene, 2 World map, 3 Field, 4 Battle. |
| `0x1` | mode_after_battle | high | investigation | The mode BTL puts back in system_mode when a battle ends (3 after a field encounter). Set by MPEV054@0x554, MPEV111@0x83c, SC0550@0x6ad4, MPEV318@0x129 and 72 more scripts; read by BTL@0xd058. |
| `0xc` | pad_button_action_0 | med | investigation | The joystick button of input action 0, which SYSTEM3 maps with op 0x107. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xc2, CONFIG@0x12b7; read by CONFIG@0x19e3, SYSTEM3@0x186. |
| `0xd` | pad_button_action_1 | med | investigation | The joystick button of input action 1. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xc5, CONFIG@0x1341; read by CONFIG@0x1a01, SYSTEM3@0x189. |
| `0xe` | pad_button_action_2 | med | investigation | The joystick button of input action 2. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xc8, CONFIG@0x1313; read by CONFIG@0x19f7, SYSTEM3@0x18c. |
| `0xf` | pad_button_action_3 | med | investigation | The joystick button of input action 3. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xcb, CONFIG@0x12e5; read by CONFIG@0x19ed, SYSTEM3@0x18f. |
| `0x17` | config_window_style | high | investigation | The window colours chosen in CONFIG, 0 to 2. CONFIG sets the six window pictures below with it. Set by CONFIG@0xa8f, SYSTEM3@0x86; read by CONFIG@0xa94, SYSTEM3@0xf6. |
| `0x20c` | current_scene_script_id | high | investigation | The script id of the scene SYSTEM3 runs in mode 1. A scene that ends sets the next one. Set by ALLMAP@0x16b9, SC0000@0x1f7d, SC1370@0x111bb, SC0210@0x3e15 and 63 more scripts; read by TITLE@0x311, SYSTEM3@0x2e1. |
| `0x20d` | scene_window_picture | high | investigation | The picture of a scene's windows, by config_window_style (0x1b, 0x41 or 0x46). Set by CONFIG@0xa97, SYSTEM3@0x95, CALLBACK_LOAD@0x79, EUSHULLY@0xa; read by SC0110@0x1a32, SC1050@0x1466, SC1370@0x1358, SC0120@0x1923 and 71 more scripts. |
| `0x20e` | message_window_picture | high | investigation | The message window's picture, which SYSTEM3 loads into surface 0x11 (0x1e, 0x42 or 0x47). Set by CONFIG@0xa9c, SYSTEM3@0x98, CALLBACK_LOAD@0x7c, EUSHULLY@0xd; read by CONFIG@0xab8, SYSTEM3@0x120, CALLBACK_LOAD@0xdf. |
| `0x227` | message_window_y | high | investigation | Where the message window stands: 0x1b2 at the bottom, 10 at the top. Set by MPEV054@0x1ba, MPEV053@0x21a, MPEV030@0x455, MPEV130@0x4c2 and 290 more scripts; read by SC0110@0x28, SC0000@0x28, SC1050@0x28, SC0120@0x28 and 305 more scripts. |
| `0xe85` | place_entry_labels | high | investigation | A town's 50 places, each the code of the town's script that says whether the place is offered and, once chosen, runs it; one that returns at once stands for a place the town does not have. Set by SC1370@0x92c, SC1850@0x92c, SC1050@0x92c, SC2180@0x92c and 60 more scripts; indexed by SC0000@0x869, SC0060@0x869, SC0110@0x869, SC0120@0x869 and 60 more scripts. |
| `0xeb9` | map_script_self | med | investigation | The map script's own id, which it writes first; nobody reads it. Set by MP000@0x0, MP001@0x0, MP002@0x0, MP003@0x0 and 155 more scripts. |
| `0xeba` | map_script_id | high | investigation | The script of the map in play (MP...). FIELD calls it to build the map; an event sets the next one. Set by MPEV603@0x223, MPEV011@0xd3, MPEV631@0xda, MPEV500@0x54b and 181 more scripts; read by MP700@0x1464, MP701@0x14eb, MP702@0x1626, MP703@0x18d3 and 44 more scripts. |
| `0xebb` | map_chip_picture | high | investigation | The picture its chips are cut from (surface 44). Set by MP000@0xf, MP001@0xf, MP002@0xf, MP003@0xf and 155 more scripts; read by FIELD@0x407. |
| `0xebc` | map_backdrop_picture | med | investigation | A picture behind the map, 0 for none. Set by MP000@0x14, MP001@0x14, MP002@0x14, MP003@0x14 and 155 more scripts; read by FIELD@0x427. |
| `0xebd` | map_party_picture | med | investigation | The picture loaded into surface 46; the same on nearly every map. Set by MP000@0x19, MP001@0x19, MP002@0x19, MP003@0x19 and 155 more scripts; read by FIELD@0x40f. |
| `0xebe` | map_minimap_picture | med | investigation | The picture loaded into surface 52, one a map: the minimap's. Set by MP000@0x23, MP001@0x23, MP002@0x23, MP003@0x23 and 155 more scripts; read by FIELD@0x417. |
| `0xebf` | map_object_picture | high | investigation | The picture its objects are cut from (surface 49). Set by MP000@0x1e, MP001@0x1e, MP002@0x1e, MP003@0x1e and 155 more scripts; read by FIELD@0x41f. |
| `0xec0` | field_window_picture | high | investigation | The picture of the field's windows (0x3f, 0x44 or 0x49). Set by CONFIG@0xaa1, SYSTEM3@0x9e; read by CONFIG@0xabe, FIELD@0xa0, SYSTEM3@0x126. |
| `0xec2` | map_event_script_id | high | investigation | The script FIELD calls for the map's events (MPEV...). Set by MP000@0x28, MP001@0x28, MP002@0x28, MP003@0x28 and 155 more scripts; read by FIELD@0x134b. |
| `0xec3` | map_id | high | investigation | The map's number, 0 to 199: the first index of everything a save keeps by map, and what EEINIT and ELSEL pick the enemies by. Set by SC0730@0xdd0, MPEV633@0x3f4, MP000@0xa, MP001@0xa and 160 more scripts; read by EEINIT@0x75, ELSEL@0x0, MPEV514@0x74c, MPEV710@0x381 and 154 more scripts. |
| `0x1f326` | warp_circle_facing | high | investigation | The way the party faces there. Indexed by MPEV003@0xd18, MPEV005@0xf4f, MPEV052@0x31e2, MPEV054@0x83a9 and 57 more scripts. |
| `0x1f3ee` | warp_circle_map_scripts | high | investigation | The script of the map, for the travel by circles. Indexed by MPEV003@0xd24, MPEV005@0xf5b, MPEV052@0x31ee, MPEV054@0x83b5 and 57 more scripts. |
| `0x1f4bc` | field_facing | high | investigation | The way the party faces, and goes: 0 y + 1 (right and down), 1 x - 1 (left and down), 2 y - 1 (left and up), 3 x + 1 (right and up). Set by FIELD@0x15b7, SC0450@0xbbf, SC0550@0xd8a, SC0570@0xad1 and 27 more scripts; read by MPEV514@0x765, MPEV053@0x1ff, FIELD@0x11cc, MPEV052@0x14b and 32 more scripts. Values: 0 Down (y + 1), 1 Left (x - 1), 2 Up (y - 1), 3 Right (x + 1). |
| `0x1f4d4` | map_draw_surface | high | investigation | The surface DRAWMAP, DRAWMAP2 and DRAWMAP3 draw on. Set by MPEV054@0x1ad, MPEV701@0x3a9, MPEV053@0x20d, MPEV511@0x27f and 140 more scripts; read by DRAWMAP@0x0, DRAWMAP3@0x0, DRAWMAP2@0x0. |
| `0x1f4de` | world_map_window_picture | high | investigation | The picture of the world map's windows (0x56, 0x58 or 0x59). Set by CONFIG@0xaa6, SYSTEM3@0xa1, ALLMAP@0xf, ALLMAPMV@0x4; read by CONFIG@0xac1, ALLMAP@0x183, ALLMAPMV@0xc0, SYSTEM3@0x129. |
| `0x1f507` | current_place_id | high | investigation | The place the party is at: its shops sell by it and the world map starts from it. Set by SC0570@0xa608, SC1800@0xb3e, SC0550@0x952b, ALLMAP@0x43e and 19 more scripts; read by SC0000@0x927, SC0110@0x927, ALLMAP@0x1df, SC0210@0x92c and 8 more scripts. |
| `0x25aea` | character_arg_id | high | investigation | The character the shared scripts work on: CALCBATP, CALCBATP2, DRAWCHPA, MLINIT and the character pages. The caller sets it. Set by BTL@0xfb3, CHMODE2@0x1312, CHMODE4@0x13eb, SHOPI@0x2a1 and 13 more scripts; read by CHMODE2@0x446, CALCBATP@0x0, CHMODE@0x1949, CHMODE1@0x117 and 14 more scripts. |
| `0x26848` | save_page | high | investigation | The page of ten slots that SAVE shows, 0 to 9; kept in the shared profile. Set by SAVE@0x1fc; read by SAVE@0x75c. |
| `0x26bf8` | battle_window_picture | high | investigation | The picture of the battle's and the formation page's windows (0x8ce, 0x8dc or 0x8de). Set by CONFIG@0xaab, SYSTEM3@0xa4; read by CONFIG@0xac4, BTL@0x40c, DIVPART@0xee, DRAWFORM@0x18 and 2 more scripts. |
| `0x26bf9` | field_minimap_window_picture | med | investigation | The picture of the field's minimap window (0x8cf, 0x8dd or 0x8df). Set by CONFIG@0xab0, SYSTEM3@0xa7; read by CONFIG@0xac7, FIELD@0xd2, SYSTEM3@0x12f. |
| `0x26f36` | team_map_scripts | high | investigation | The script of the map each team is on. Set by SC0730@0xf09; indexed by SC0730@0xdc2, MPEV706@0x158b, MP700@0x1451, MP701@0x14d8 and 10 more scripts. |
| `0x26f38` | team_in_play | high | investigation | Which of the two teams the player leads. Set by MPEV706@0x1606, MPEV700@0x263e, MPEV701@0x1c80, MPEV702@0x12c7 and 4 more scripts; read by MPEV706@0x1567, MPEV700@0x259f, MPEV701@0x1be1, MPEV702@0x1228 and 10 more scripts. |
| `0x27266` | field_music_track | med | investigation | The CD track that played when FIELD started, to start it again after a battle. Set by SC0550@0x3845, SC0450@0x368e, SC0730@0xbdbc, SC0350@0x3e4b and 19 more scripts; read by SC0550@0x383e, SC0450@0x3687, SC0730@0xbdb5, SC0350@0x3e44 and 17 more scripts. |
| `0x2c62b` | map_event_id | high | investigation | The event FIELD calls the map's event script for. Set by FIELD@0x9e3; read by MPEV514@0x0, MPEV603@0x0, MPEV030@0x0, MPEV113@0x0 and 156 more scripts. |
| `0x2c630` | change_arg_value | high | investigation | What REGFIELD is to put there. Set by MPEV052@0x25c, MPEV054@0x68c, MP512@0x1a1d, MPEV512@0x3f0 and 163 more scripts; read by REGFIELD@0x102. |
| `0x2c631` | change_arg_kind | high | investigation | What REGFIELD is to change. Set by MPEV052@0x257, MPEV054@0x687, MP512@0x1a18, MPEV512@0x3eb and 163 more scripts; read by REGFIELD@0x0. Values: 0 A chip, 1 An object, 2 An event, 3 The flags of an object kind. |
| `0x2c633` | field_enter_kind | high | investigation | How the next map appears. Set by MPEV603@0x23c, MPEV011@0xf4, MPEV500@0x56c, MPEV513@0x912 and 182 more scripts; read by FIELD@0x2f1. Values: 0 From black, 1 As it is, 2 Fading over, 3 At once, 4 Out of a teleport circle. |
| `0x2c634` | next_field_facing | high | investigation | The way the party faces on the next map; -1 as before. Set by MPEV603@0x228, MPEV053@0x148, MPEV011@0xd8, MPEV052@0xd8 and 152 more scripts; read by MOVECH@0x73, FIELD@0x15a9. |
| `0x2c637` | item_arg_id | high | investigation | The item ADDITEM puts away. The caller sets it before the call. Set by MPEV030@0x4e5, SC1050@0x90f6, MPEV412@0x1e0, MPEV130@0x197 and 141 more scripts; read by SC1050@0x90fb, SC0370@0x5c0e, INIT@0x41, SC0000@0x19171 and 13 more scripts. |
| `0x2ca08` | place_up_neighbors | high | investigation | The place the up key goes to on the world map, 0 for none. AMINIT writes it. Set by AMINIT@0x5; indexed by ALLMAP@0x158b. |
| `0x2ca30` | place_down_neighbors | high | investigation | The place the down key goes to on the world map, 0 for none. AMINIT writes it. Set by AMINIT@0xa; indexed by ALLMAP@0x15d1. |
| `0x2ca58` | place_left_neighbors | high | investigation | The place the left key goes to on the world map, 0 for none. AMINIT writes it. Set by AMINIT@0x1e; indexed by ALLMAP@0x1617. |
| `0x2ca80` | place_right_neighbors | high | investigation | The place the right key goes to on the world map, 0 for none. AMINIT writes it. Set by AMINIT@0xf; indexed by ALLMAP@0x165d. |
| `0x731a1` | preview_item_id | med | investigation | The item whose text the lists of the character pages, the shops and the battle menu show. Set by CHMODE2@0xde5, SHOPI@0x8ef, CHMODE5@0x141a, CHMODE4@0x1087 and 3 more scripts; read by ITMES@0x0, CHMODE2@0xe1a, SHOP@0x7e5, SHOPI@0xd61 and 1 more script. |
| `0x733cc` | battle_set_id | high | investigation | The set of enemies of the encounter: EEINIT picks it by map_id and battle_roll, an event sets it itself, and ELSEL turns it into enemies. 0 is a meeting with one of the four demons. Set by EEINIT@0xe2, MPEV054@0x559, MPEV111@0x841, MPEV318@0x12e and 71 more scripts; read by ELSEL@0xe, SETENPOS@0x19d, FIELD@0x1112, SETENPTY@0x29 and 1 more script. |
| `0x86095` | battle_actor_slot | high | investigation | The slot whose turn it is. Set by BTL@0x4e3; read by BTL@0x4ed, BTLRTN@0x0, CHMODE2@0x1412, DT001@0xe and 21 more scripts. |
| `0x86096` | battle_action_column | high | investigation | The column of the enemy's action in enemy_action_items; -1 when the target rule finds nobody. Set by BTLRTN@0x3c3, BTL@0x43ff; read by BTLRTN@0x13, BTL@0x4508. |
| `0x861b1` | battle_background_picture | high | investigation | The picture behind the battle; the field sets it from the chip under the party. Set by SC0550@0x92c, FIELD@0x110a, SC0450@0x92c, SC0730@0x92c and 29 more scripts; read by BTL@0x411, DRAWFORM@0x27, FORM@0xe6. |
| `0x861b2` | travel_target_place_id | high | investigation | The place a scene sends the party to; ALLMAPMV walks there on the world map. Set by SC0000@0x62fc, SC1050@0x1789d, SC2180@0x1547, SC1370@0x229f and 14 more scripts; read by ALLMAPMV@0x12e. |
| `0x861df` | effect_pictures | med | investigation | The first picture of each of the action's two effects. The cells up to 0x86611 hold the rest of what DTINIT says of them and are not read one by one here. Set by DTINIT@0x48; indexed by DTINIT@0x53bd, BTL@0x3540. |
| `0x86399` | shop_item_story_flags | high | investigation | For each row of the third page the number of the story flag (story_flags) that must be 1 for it to be on sale; 0 for a row that always is (SHOP@0x3f3). Set by SHINIT@0x5; indexed by SHOP@0x3bb. |
| `0x863a1` | shop_kind | high | investigation | Which shop SHINIT fills. Set by SC0140@0x927, SC0210@0x927, SC0280@0x927; read by SHINIT@0xa. Values: 0 General store (SC0140), 1 Armory with the lifting of curses (SC0210), 2 Shop with fusion (SC0280). |
| `0x8660b` | effect_scripts | med | investigation | A DT script that plays the effect in place of the frames. Set by DTINIT@0xed; indexed by DTINIT@0x11d0a, BTL@0x3b74. |
| `0x866de` | battle_target_slot | high | investigation | The slot being hit. Set by BTL@0x2265, CHMODE2@0x8179; read by BTL@0x226a, CHMODE2@0x8272, DT001@0x8a, DT003@0x6f and 17 more scripts. |
| `0x87297` | fusion_crystal_id | high | investigation | The crystal (210 to 239) that SHOPI fuses with an item. Set by SHOPI@0xdea; read by CIINIT@0x5, SHOPI@0x1b8f. |
| `0x8729f` | battle_early_end_scene | med | investigation | Where an event's battle is to end before the last enemy falls: put into battle_outcome once battle_early_end_time has passed. Set by SC0430@0xb0c7, SC0450@0x14610, SC0550@0x2391a; read by BTL@0x1151. |
| `0x878f5` | skill_arg_id | high | investigation | The skill MLINIT gives the thresholds of. Set by CHMODE3@0x28d, CHMODE4@0xe06, BTLRES@0x8cb; read by MLINIT@0x27. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x235` | story_flags | high | investigation | The story's flags, one cell each. SC2990 clears all of them for a play after the ending (@0xbcf); a scene sets its own once and the hubs read them to offer the next one. Set by SC0000@0x20fc, SC0110@0xf84, SC1370@0x134c, SC0550@0xa27f and 70 more scripts; indexed by SC0000@0x964, SC1370@0x9e8, SC2180@0x11577, SC0120@0x9ac and 16 more scripts. |
| `0xded` | scene_flags | med | investigation | Flags of the scene in play alone. A town's script clears all 100 as it starts. Set by SC0000@0x886, SC1050@0x886, SC1370@0x886, SC1200@0x886 and 61 more scripts; indexed by SC1000@0xab2, SC1200@0xb14, SC1150@0x1121, SC1050@0xced and 47 more scripts. |
| `0x6966` | map_event_done_flags | high | investigation | 1 once the event ran: the map by map_id, then the event. An event with flag 0x1 sets it. Set by MPEV706@0x17ce, MPEV633@0x976, MPEV000@0x2e0, SC2990@0xbec; indexed by MPEV514@0x74c, MPEV710@0x381, MPEV701@0x661, MPEV053@0x1e6 and 135 more scripts. |
| `0x1f0ce` | warp_circle_flags | high | investigation | 1 once the teleport circle of the map was stepped on, by map_id. Set by SC2990@0x9bb; indexed by MPEV633@0x432, SC0350@0xa53, SC0790@0x9c7, MPEV003@0xce8 and 33 more scripts. |
| `0x1f4df` | place_states | high | investigation | Whether a place can be travelled to: 0 not on the map yet, 1 or 2 open. The scenes open and close them. Set by SC1370@0x110c4, SC2180@0x7614, SC0000@0x107af, SC1050@0x281e1 and 21 more scripts; indexed by ALLMAP@0x3aa, ALLMAPMV@0x443. |
| `0x25a86` | character_rite_flags | high | investigation | Which of a character's five rites were done (RITE@0x127f). Set by RITE@0x12b5, SC2990@0xc1f; indexed by RITE@0x1fc. |
| `0x26847` | warp_circles_explained | med | investigation | 1 once the first teleport circle has explained what it is for. Set by MPEV003@0xace, MPEV005@0xd05, MPEV052@0x2f98, MPEV054@0x815f and 29 more scripts; read by MPEV003@0xab2, MPEV005@0xce9, MPEV052@0x2f7c, MPEV054@0x8143 and 29 more scripts. |
| `0x2684a` | tower_first_shop_flags | med | investigation | 1 once the first of the two things a merchant on floors 20, 40, 60 and 80 sells was bought (the floor / 20); it costs 500 x the floor. Set by SC2990@0xc3f; indexed by MP633@0x13fe, MPEV633@0x95c. |
| `0x2684f` | tower_second_shop_flags | med | investigation | The same for the second, at 1000 x the floor. Set by SC2990@0xc44; indexed by MP633@0x1436, MPEV633@0xda3. |
| `0x26854` | tower_floor_beaten_flags | high | investigation | 1 once the floor's enemies were beaten. Set by SC2990@0xc49; indexed by MP631@0x100f, MPEV631@0x279. |
| `0x27269` | item_found_flags | high | investigation | 1 once the item was had. ADDITEM and the shops store it in the shared profile, so it outlives a new game. Indexed by SC1050@0x911c, ITMODE@0x5a, SC0370@0x5c2f, INIT@0x62 and 13 more scripts. |
| `0x27e24` | ending_reached | med | investigation | 1 once the ending was seen; five hub scripts read it. Set by SC0730@0xa184; read by SC1370@0x1117b, SC0000@0x10843, SC2180@0x115ad, SC0120@0x8d11 and 1 more script. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_chapter_titles | high | investigation | chapter_title of each of the 100 save slots. Indexed by SAVE@0xae3. |
| `GS 0x64` | save_place_titles | high | investigation | place_title of each save slot. Indexed by SAVE@0xb15. |
| `GS 0xc8` | save_party_names | high | investigation | The names of the up to five characters in the formation of each save slot. Indexed by SAVE@0xb5a. |
| `GS 0x2bc` | chapter_title | high | investigation | The chapter's name, shown with a save (序章　ふたたび). Set by SC1370@0x627b, SC1000@0x1342, SC2990@0x85e, SC0130@0xfcf9 and 6 more scripts; read by SAVE@0xf3f. |
| `GS 0x2bd` | place_title | high | investigation | The name of the place in play, in the field's corner and with a save. A map script and each scene set it. Set by SC1050@0x927, SC0550@0x927, SC0730@0x927, SC1370@0x927 and 222 more scripts; read by FIELD@0x560, MP630@0xeba, MP631@0xffa, MP632@0x119e and 37 more scripts. |
| `GS 0x2be` | warp_circle_names | high | investigation | The name of each map's teleport circle, as the dungeons' entrances and the circles list it. Indexed by SC0350@0xa6d, SC0790@0x9e1, MPEV003@0xcf4, MPEV005@0xf2b and 33 more scripts. |
| `GS 0x387` | character_display_names | high | investigation | The name the status and the save pages show. INIT2 writes it. It is the first string past the saved prefix. Set by INIT2@0x0; indexed by SAVE@0xffb. |
| `GS 0x397` | choice_texts | high | investigation | The text of each row of the question that BUNKI shows. Indexed by MPEV054@0x40f, EUSHULLY@0x9a6, MPEV511@0x18dc, BTLRES@0x947 and 59 more scripts. |
| `GS 0x3a1` | place_names | high | investigation | The places of the world map, 1 to 39. AMINIT writes them. Set by AMINIT@0x0; indexed by SC0000@0x927, SC0060@0x927, SC0110@0x927, SC0120@0x927 and 4 more scripts. |
| `GS 0x3c9` | character_short_names | high | investigation | The name the lists use. CHINIT2 writes it. Set by CHINIT@0x0, CHINIT2@0x0; indexed by BTLRES@0x939, CHMODE4@0x1ea4, RITE@0x901, BTL@0x1338. |
| `GS 0x3dd` | item_names | high | investigation | The item's name. INIT2 sets item 0 to なし. Set by ITINIT@0x0, INIT2@0xbe; indexed by CHMODE2@0x818, SHOP@0x47f, CHMODE5@0xe3, CHMODE@0x255e and 9 more scripts. |
| `GS 0x1b4d` | skill_names | high | investigation | The skill's name. Set by ITINIT@0x1640f; indexed by BTLRES@0x95a, CHMODE4@0x1ec5, CHMODE3@0x2dd, SHOP@0xb7f and 1 more script. |
| `GS 0x1da5` | skill_descriptions | high | investigation | The skill's text, line by line: the first index is the line, the second the skill. Set by ITINIT@0x16414; indexed by CHMODE3@0xc31. |
| `GS 0x2255` | element_names | high | investigation | The elements, 1 to 19 (物理, 万能1, …). INIT2 writes them. Set by INIT2@0x50; indexed by BTL@0x57ab, CHMODE@0x2505, CHMODE4@0xb94, CHMODE2@0x8d5b and 1 more script. |
| `GS 0x2269` | target_names | high | investigation | The words for item_targets: 敵, 味方, 自分. INIT2 writes them. Set by INIT2@0xaf; indexed by CHMODE4@0xbc0. |
| `GS 0x226d` | enemy_names | high | investigation | The enemy's name. Set by EPINIT@0x0; indexed by BTL@0xa58a. |
| `GS 0x2655` | save_question_texts | high | investigation | The text of each row of the question that SBUNKI shows on the save pages. Indexed by SAVE@0x81b, SBUNKI@0x71, SBUNKIMOVE@0x5. |
| `GS 0x265f` | item_effect_texts | high | investigation | One line that says what the item does (ＨＰを回復), shown in the lists of the battle and the character pages. Set by ITINIT@0x50; indexed by CHMODE4@0xd23. |
| `GS 0x388` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x389` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x38f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x390` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x391` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x392` | — | med | auto-shape | string-table (written by INIT2) |
| `0x393` | — | med | auto-shape | string-table (written by INIT2) |
| `0x394` | — | med | auto-shape | string-table (written by INIT2) |
| `0x395` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x396` | — | med | auto-shape | string-table (written by INIT2) |
| `0x3a2` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a3` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a4` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x3a6` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a7` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a8` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3a9` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3aa` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3ab` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3ac` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3ad` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3ae` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3af` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b0` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b1` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b2` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b3` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b4` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b5` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3b6` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x3b7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x3b8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x3b9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x3ba` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3bb` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3bc` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3bd` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3be` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3bf` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c0` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c1` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c2` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c3` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c4` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x3c9` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3ca` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3cb` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3cc` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3cd` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3ce` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3cf` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3d0` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3d1` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x3d2` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d3` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d4` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d5` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d6` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d7` | — | med | auto-shape | string-table (written by CHINIT) |
| `GS 0x3d8` | — | med | auto-shape | string-table (written by CHINIT) |
| `0x441` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x442` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x443` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x444` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x445` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x446` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x447` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x448` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x449` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x450` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x451` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x452` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x453` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x454` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x455` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x456` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x458` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x460` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x464` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x465` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x466` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x467` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x468` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x469` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x46f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x470` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x472` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x475` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x476` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x477` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x478` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x479` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x47a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x47b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x47c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x47d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x47e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x480` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x481` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x482` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x483` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x484` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x485` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x486` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x487` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x488` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x489` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x48d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x48e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x490` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x492` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x493` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x495` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x496` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x497` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x498` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4be` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x4d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x509` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x50f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x510` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x511` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x512` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x513` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x514` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x515` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x516` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x517` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x518` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x519` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x51f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x520` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x521` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x522` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x523` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x524` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x525` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x526` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x527` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x528` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7c6` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x7db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x829` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x82a` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x844` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x845` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x846` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x88d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x88e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x88f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x890` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x891` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x892` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x893` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x894` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x895` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x896` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x897` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x898` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x899` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x89d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x89f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x8f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x8ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x900` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x901` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x902` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x903` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x904` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x905` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x906` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x907` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x908` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x909` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x90a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x90b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x90c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x90d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x90e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x90f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x910` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x911` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x914` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x915` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x916` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x91f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x920` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x955` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x956` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x957` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x958` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x959` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x95b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x95c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x95f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x960` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x961` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x962` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x963` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x964` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x965` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x966` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x967` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x968` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x969` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x96e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x96f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x970` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbc0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xbc4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc16` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xc17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc20` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xc21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xc86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xcde` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xcdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xce0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xce1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xce2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xce3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xce4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xd44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xda6` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xda7` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xda8` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe05` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe06` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe07` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe08` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe09` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe10` | — | med | auto-shape | string-table (written by ITINIT) |
| `0xe11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xe48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xf9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfa9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfcb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfcc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfd6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfe9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xfef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xffa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xffb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xffc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xffd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xffe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1004` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1005` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1006` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1007` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1008` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x100d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x100e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x100f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1010` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1011` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1012` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x105d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x105e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x105f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1062` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1067` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1068` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1069` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1100` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110c` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x11df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x137d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x137e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x137f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1382` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1387` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1388` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1394` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e6` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x1771` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1772` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1773` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1774` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1775` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1776` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1777` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1778` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1779` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x177f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1780` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1781` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1782` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1783` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1784` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1785` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1786` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1787` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1788` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1789` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x178f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1790` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1791` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1792` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1793` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1794` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1795` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1796` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1797` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1798` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1799` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x179f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1800` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1801` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1802` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1803` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1804` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1806` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1808` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1809` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1810` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1811` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1812` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1813` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1814` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1815` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1816` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1817` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1818` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1819` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cde` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x1d41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1daf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1db1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1db5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1db8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1db9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ea9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ed9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1eda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1edb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1edc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1edd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ee5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ee6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1eef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ef6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1f99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1fad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1fc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1fd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2007` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2009` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x200d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2010` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2011` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x201b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x206b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2075` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x207f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2089` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2093` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x20f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2129` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x212f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2130` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2131` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2132` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2133` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2134` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2135` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x213d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x213e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2147` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2148` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2149` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x214a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x214b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x214c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x214d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x214e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x218d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x218e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x218f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2190` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2191` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2192` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2194` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2195` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2196` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2197` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2198` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x21f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2205` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x222d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2256` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2257` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2258` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2259` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x225f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2260` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2261` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2262` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2263` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2264` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2265` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2266` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2267` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2268` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x226a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x226b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x226c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2282` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x229f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22a9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22aa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ab` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22b8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22bd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22be` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22bf` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22c9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ca` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22cc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22cd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ce` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22cf` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22d9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22da` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22db` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22e5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22e6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22e7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22e8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22e9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ea` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22eb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ec` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ed` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ee` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ef` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22f9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22fa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22fb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22fc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22fd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22fe` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x22ff` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2300` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2301` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2302` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2303` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x230c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x230d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x230e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x230f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2310` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2311` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2312` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2313` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2314` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2315` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2316` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2317` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2318` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2319` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x231a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x231b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x231c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x231d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2321` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2322` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2323` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2324` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2325` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2326` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2327` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2328` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2335` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2336` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2337` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2338` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2339` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x233f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2340` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2341` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2342` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2343` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2344` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2345` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2346` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2348` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2349` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x234f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2350` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2351` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2352` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2353` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2354` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2355` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2356` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2357` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2358` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2359` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x235a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x235b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x235d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x235e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x235f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2360` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2361` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2367` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2368` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2369` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x236a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x236b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x236c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2371` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2372` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2373` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2374` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2375` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2376` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2377` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2378` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2379` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x237b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x237c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x237d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x237e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x237f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2380` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2381` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2385` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2386` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2387` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2388` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2389` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x238f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2390` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2391` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2392` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2393` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2394` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2395` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2396` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2397` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2398` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2399` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x239f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23a9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23aa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ab` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ac` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ae` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23af` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23b9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ba` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23bb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23bc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23bd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23be` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23bf` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23c9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ca` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23cb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23cc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23cd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ce` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23cf` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23d9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23da` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23db` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23dc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23dd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23de` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23df` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23e8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ea` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23eb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ec` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ed` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ee` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ef` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f0` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f1` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f2` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f3` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f4` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f5` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f6` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f7` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f8` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23f9` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23fa` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23fb` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23fc` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23fd` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23fe` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x23ff` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2400` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2401` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2402` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2403` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2404` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2405` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2406` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2407` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2408` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2409` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x240f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2410` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2411` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2412` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2413` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2414` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2415` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2416` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2417` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2418` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2419` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x241f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2420` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2421` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2422` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2423` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2424` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2425` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2426` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2427` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2428` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2429` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x242f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2430` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2431` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2432` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2433` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2434` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2435` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2436` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2437` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2438` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2439` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243a` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243b` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243c` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243d` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243e` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x243f` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x2440` | — | med | auto-shape | string-table (written by EPINIT) |
| `GS 0x26c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x26ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2700` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2701` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2702` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2703` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2704` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2705` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2706` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2707` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2708` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2709` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x270f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2710` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2711` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2712` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2713` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2714` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2715` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2716` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2717` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2718` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2719` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x271a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2727` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2728` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2729` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2731` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2732` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2733` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2734` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2735` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2736` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2737` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2738` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2739` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x273f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2747` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2748` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2749` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x274f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2750` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2751` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2752` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2753` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2754` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2756` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x278b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x278c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x278d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x278e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x278f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2790` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2791` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2792` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2793` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2794` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2795` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2796` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2797` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2798` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2799` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x279f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x27aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2a60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ab9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2abb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2abc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2abd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2abe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2abf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ac9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2aca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2acb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2acc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2acd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ace` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2acf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ad9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ada` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2b9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ba0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ba1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ba2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ba3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bd8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2be9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2beb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2bf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2c46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2e9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ea9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2eaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ef7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ef8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2ef9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2efa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2efb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2efc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2efd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2efe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2eff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2f66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x2fc6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3023` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3024` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3025` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3026` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3027` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3028` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3029` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x302a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3087` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3088` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3089` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x308f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3090` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3091` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3092` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3093` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3094` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3095` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3096` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3097` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3098` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x309f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x30ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3217` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3218` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x321a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x321b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x321c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3222` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3223` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3226` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x322b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x322c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x322d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x322e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x322f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3230` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x323a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x323f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3241` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3242` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3243` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x324a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x324b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x324c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x324d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x324e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3253` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3255` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3256` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3257` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3258` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x325d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x325e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x325f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3261` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3262` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x326a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x326b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x326c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3275` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x327b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x327c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x327d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x327e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x327f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3280` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3285` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3286` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3287` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3288` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3289` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x328a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x328f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3290` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3294` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x32ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3343` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3344` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3345` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3346` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3347` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3348` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x334d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x334e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x334f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3350` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3351` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3352` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3358` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x335a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x335b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x335c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x336b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x336c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x336d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x336e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x336f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3370` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3376` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3377` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3379` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x337a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x337f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3382` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3383` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3384` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x338a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x338b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x338c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x338d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x338e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x340b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x340c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x340d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x340e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x340f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3410` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3411` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3412` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3413` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3414` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3415` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3416` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3417` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3418` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3419` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x341f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3420` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3421` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3422` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3423` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3424` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3427` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3428` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x342f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3430` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3431` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3432` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3435` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3436` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3437` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3438` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3439` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x343f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3440` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3441` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3442` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3443` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3444` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3445` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3446` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3447` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3448` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3449` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x344f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3450` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3451` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3452` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3453` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3454` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3455` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3456` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3458` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x345f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3460` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3462` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3464` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3465` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3466` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x35ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3600` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3601` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3602` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3603` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3604` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3609` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x360a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x360b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x360c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x360d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x360e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3613` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3614` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3615` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3616` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3617` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3618` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x361d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x361e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x361f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3620` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3621` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3622` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3628` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3629` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x362a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x362b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x362c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3631` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3632` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3634` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3635` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3636` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x363b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x363c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x363d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x363e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x363f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3640` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3645` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3646` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3647` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3648` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3649` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x364a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x364f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3650` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3651` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3652` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3653` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3654` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3659` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x365a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x365b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x365c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x365d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x365e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3663` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3664` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3665` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3666` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3667` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3668` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x39ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x3a9f` | — | med | auto-shape | string-table (written by ITINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3` | options_initialized | high | investigation | 1 once the options were stored in the shared profile: SYSTEM3 writes their defaults on the first run (SYSTEM3@0xd1) and reads them back on every other (SYSTEM3@0x7a). Set by SYSTEM3@0x70, CALLBACK_LOAD@0x6f, EUSHULLY@0x0; read by SYSTEM3@0x73, CALLBACK_LOAD@0x72, EUSHULLY@0x3. |
| `0x16` | minimap_shows_chips | med | investigation | 1 draws the minimap with each chip kind's own picture, 0 with one plain tile (FIELD@0x2c74). Stored in the shared profile at 0; no page of CONFIG sets it. Set by SYSTEM3@0x83; read by FIELD@0x2c74, DRAWMAP@0x783, DRAWMAP2@0x5cb, DRAWMAP3@0x830 and 1 more script. |
| `0x21d` | scene_portrait_1_shown | med | investigation | Not 0 while a portrait stands on surface 6. Set by SC0000@0x2727, SC0110@0xbc8, SC0550@0x12d9, SC1050@0x18ab and 144 more scripts; read by BTL@0xd40f, BUNKI@0xa4d, CALLBACK_LOAD@0x26f, CALLBACK_MESWINA@0x14c and 298 more scripts. |
| `0x21e` | scene_portrait_2_shown | med | investigation | Not 0 while a portrait stands on surface 7. Set by SC0000@0x2121, SC0550@0x1038, SC0730@0x132d, SC0120@0xe2e and 143 more scripts; read by BTL@0xd3cd, BUNKI@0xa0b, CALLBACK_LOAD@0x22d, CALLBACK_MESWINA@0x10a and 298 more scripts. |
| `0x21f` | scene_portrait_3_shown | med | investigation | Not 0 while a portrait stands on surface 8. Set by SC0000@0x2142, SC0550@0x1059, SC0730@0x134e, SC1050@0x18bb and 143 more scripts; read by BTL@0xd3ee, BUNKI@0xa2c, CALLBACK_LOAD@0x24e, CALLBACK_MESWINA@0x12b and 298 more scripts. |
| `0x220` | scene_background_shown | high | investigation | 1 while a background picture stands on surface 5, drawn 800 by 400 at 100 from the top over the frame picture (scene_window_picture); SYSTEM3 clears it around each scene. Set by SC0110@0xbb6, SC0550@0xe21, SC0730@0xf87, SC0120@0xe0c and 144 more scripts; read by BTL@0xd3b3, BUNKI@0x9f1, CALLBACK_LOAD@0x213, CALLBACK_MESWINA@0xf0 and 298 more scripts. |
| `0x221` | scene_screen_kind | high | investigation | What surface 4 holds behind a scene: 0 the frame picture with a background on it, 1 a picture of the whole screen, 2 black, 3 white (CALLBACK_LOAD@0x79 fills it again so after a load). Set by 147 scripts; read by BTL, BUNKI, CALLBACK_LOAD, HIDEWIN, MENU, SCROLL and every scene's drawing routine. |
| `0x222` | scene_top_picture_shown | med | investigation | Not 0 while a picture stands on surface 10, drawn from the top of the screen. Set by SC0110@0xbe0, SC0550@0x1584, SC0000@0x25e6, SC1050@0x18c3 and 142 more scripts; read by BTL@0xd430, BUNKI@0xa6e, CALLBACK_LOAD@0x290, CALLBACK_MESWINA@0x16d and 298 more scripts. |
| `0x224` | message_window_shown | high | investigation | 1 while the message window is on the screen: a redraw draws it too. Set by SC0110@0x792, SC0000@0x792, SC1370@0x792, SC0120@0x792 and 290 more scripts; read by SAVE@0x1c1, BUNKI@0x46, CALLBACK_MESWINA@0x5, CALLBACK_TEXT@0x14 and 300 more scripts. |
| `0x225` | window_side_buttons_shown | high | investigation | 1 shows the buttons at the message window's sides and lets them be pressed. Set by CONFIG@0xd16, SYSTEM3@0x7a; read by CONFIG@0xd20, SC0000@0x39, SC0060@0x39, SC0110@0x39 and 300 more scripts. |
| `0x226` | window_frame_shown | high | investigation | 1 draws the message window's frame. CONFIG sets it with window_side_buttons_shown: frame and buttons, frame alone, or neither. Set by CONFIG@0xd1b, SYSTEM3@0x7d; read by CONFIG@0xd23, BTL@0xd473, BUNKI@0xab1, CALLBACK_LOAD@0x2d3 and 301 more scripts. |
| `0x228` | effects_skipped | high | investigation | 1 shows a scene's pictures at once instead of fading them. Set by CONFIG@0xb82, SYSTEM3@0x92; read by SC0000@0x218d, SC0110@0xc30, SC1050@0x14a9, SC0550@0xe5a and 159 more scripts. |
| `0x22b` | message_skip_on | med | investigation | Whether messages are being skipped, as op get-message-skip-enabled gives it to the window's button. Set by SC0000@0x2cd, SC0060@0x2cd, SC0110@0x2cd, SC0120@0x2cd and 143 more scripts; read by SC0000@0x2d0, SC0060@0x2d0, SC0110@0x2d0, SC0120@0x2d0 and 141 more scripts. |
| `0x22f` | window_left_button_lit | med | investigation | 1 while the cursor is on the button at the message window's left side. Set by SC0000@0x186, SC0060@0x186, SC0110@0x186, SC0120@0x186 and 143 more scripts; read by BTL@0xd4a9, BUNKI@0xae7, CALLBACK_LOAD@0x309, CALLBACK_MESWINA@0x1e6 and 299 more scripts. |
| `0x230` | window_right_button_lit | med | investigation | 1 while the cursor is on the button at its right side, which turns the skipping of messages on and off. Set by SC0000@0x268, SC0060@0x268, SC0110@0x268, SC0120@0x268 and 143 more scripts; read by BTL@0xd4d1, BUNKI@0xb0f, CALLBACK_LOAD@0x331, CALLBACK_MESWINA@0x20e and 299 more scripts. |
| `0x231` | window_lower_button_1_lit | med | investigation | 1 while the cursor is on the first of the two small buttons under the right one. Set by SC0000@0x34e, SC0060@0x34e, SC0110@0x34e, SC0120@0x34e and 143 more scripts; read by BTL@0xd528, BUNKI@0xb66, CALLBACK_LOAD@0x388, CALLBACK_MESWINA@0x265 and 298 more scripts. |
| `0x232` | window_lower_button_2_lit | med | investigation | 1 while the cursor is on the second of them. Set by SC0000@0x40c, SC0060@0x40c, SC0110@0x40c, SC0120@0x40c and 143 more scripts; read by BTL@0xd549, BUNKI@0xb87, CALLBACK_LOAD@0x3a9, CALLBACK_MESWINA@0x286 and 298 more scripts. |
| `0xe51` | place_chooser_on | high | investigation | 1 while a town goes on offering its places. SYSTEM3 sets it as it starts a scene; the town's loop then asks each place whether it is offered, runs SELMOVE and runs the chosen place's code, until that code clears it to leave the town (with system_mode and current_scene_script_id for what comes next). Set by ALLMAP@0x16be, SC0550@0xd8f, SC0450@0xbc4, SC0730@0xc38 and 64 more scripts; read by SC0000@0x8a3, SC0060@0x8a3, SC0110@0x8a3, SC0120@0x8a3 and 60 more scripts. |
| `0xe84` | place_entry_asking | high | investigation | 1 while a town calls its places' code only to learn which are offered: the code then sets its place_entry_shown and returns. 0 when it runs the chosen place. Set and read by the 64 town scripts, e.g. SC0000@0x8af. |
| `0x1f4d5` | menu_entries_enabled | med | investigation | Which entries of the menu (MENU) can be used now; each mode copies its own set. Set by ALLMAP@0xa, FIELD@0x2a5, HMODE@0x1049, MP000@0x1bcb and 40 more scripts; indexed by MENU@0x216, FIELD@0x20cb. |
| `0x26bfa` | save_questions_shown | high | investigation | 1 makes SAVE ask before it saves, loads, deletes, moves or copies. Set by CONFIG@0xce4, SYSTEM3@0x89; read by CONFIG@0xce9, SAVE@0x6d8, SYSTEM3@0xf9. |
| `0x26bfb` | battle_effects_skipped | high | investigation | 1 leaves out the pictures of a unit about to act (BTL@0x3725) and the ring menu's opening and closing (BTLMENU@0x27, @0xde8). Set by CONFIG@0xbb4, SYSTEM3@0x8c; read by BTL@0x3710, CONFIG@0xbb9, BTLMENU@0x20. |
| `0x27267` | encounters_off | high | investigation | 1 when the player chose, after the ending, to meet no enemies on the maps in the next play (SC2990@0xa93); FIELD then rolls none (FIELD@0x104f). Set by SC2990@0xaa4; read by FIELD@0x104f. |
| `0x27e22` | scene_keep_voice | med | investigation | 1 keeps the voice playing when the next page comes; a page that finds 0 stops it. Set by SC0000@0x2172, SC0110@0xc15, SC1050@0x148e, SC0120@0xe5e and 285 more scripts; read by SC0000@0x2163, SC0110@0xc06, SC1050@0x147f, SC0120@0xe4f and 285 more scripts. |
| `0x27e2a` | save_page_mode | high | investigation | What SAVE does with a clicked slot. It is the first cell past the saved prefix. Set by MENU@0xc4d, TITLE@0x266; read by SAVE@0x6e6. Values: 0 Save, 1 Load. |
| `0x2c62c` | map_reload_request | high | investigation | An event sets it to have the map built again: 1 to go to map_script_id, 2 to start FIELD from its beginning. Set by MPEV603@0x237, MPEV011@0xef, MPEV500@0x567, MPEV513@0x90d and 152 more scripts; read by FIELD@0x6c9. |
| `0x2c62d` | field_leave_request | high | investigation | 1 makes FIELD end, for a battle, a scene or the world map in system_mode. Set by MPEV710@0x3d6, MPEV054@0x563, MPEV111@0x84b, MPEV318@0x138 and 110 more scripts; read by FIELD@0x6e1, MENU@0xe65. |
| `0x2c632` | map_event_stay_undone | high | investigation | An event sets it so that it is not marked as done this time. Set by MPEV514@0x78d, MPEV700@0x63d, MPEV030@0xb1b, MPEV053@0x2a9 and 56 more scripts; read by FIELD@0x1399. |
| `0x2c638` | field_talk_request | high | investigation | 1 when the talk key (or 話す・調べる in the menu) was pressed: FIELD then looks for an event under the party and in front of it. Set by MENU@0x34, FIELD@0x20be; read by FIELD@0x22f6, MENU@0xe5e. |
| `0x2c639` | map_changed | high | investigation | 1 after REGFIELD, so that FIELD runs APFIELD. Set by FIELD@0x2d8, REGFIELD@0x11e; read by FIELD@0x13b6. |
| `0x860e8` | developer_start | med | investigation | 1 when the title's test entry started the scene. The player cannot reach that entry. Set by SC0000@0x919, SC0060@0x919, SC0110@0x919, SC0120@0x919 and 61 more scripts; read by SC0000@0x88b, SC0060@0x88b, SC0110@0x88b, SC0120@0x88b and 60 more scripts. |
| `0x861b4` | scene_picture_scrolled | high | investigation | 1 once SCROLL has moved a picture taller than the screen: from then on hiding the message window runs HIDEWIN, where the player looks up and down the picture. A scene clears it with each new picture that fits. Set by SCROLL and 147 more scripts; read by the window's hide handler of every scene. |
| `0x861b5` | battle_start_kind | med | investigation | How the battle opens and what follows it: 2 from the field or an event of a map, 1 from a scene. Set by MPEV054@0x55e, MPEV111@0x846, MPEV318@0x133, MPEV112@0x455 and 73 more scripts; read by BTL@0x1b9, FIELD@0x7dc. |
| `0x8ae22` | store_open | high | investigation | 1 while CHMODE5 is the store of セリカ's house (YAKATA) and not the bags of a character page. Set by YAKATA@0x43; read by CHMODE5@0x89. |
| `0x8ae5f` | battle_attack_override_on | med | investigation | 1 makes the attack use battle_attack_item_overrides in place of the weapon in the attacking hand. Set by BTLMENU@0xdf2; read by BTL@0xed8. |
| `0x8ae60` | scene_replay | high | investigation | 1 while a scene runs from the gallery instead of the story: it then has no menu, and ends back in the gallery. Set by HMODE@0x0; read by SC0000@0xae, SC0060@0xae, SC0110@0xae, SC0120@0xae and 141 more scripts. |
| `0x8cf34` | game_cleared | high | investigation | 1 when SC2990 runs after the ending (SC0730@0xa189): it offers to save, and asks the two questions below for the next play. Set by SC0730@0xa189, SC2990@0xd0a; read by SC2990@0x857. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x223` | — | low | auto-shape | index/counter? |
| `0x22a` | — | low | auto-shape | index/counter? |
| `0x862af` | — | med | auto-shape | record-table[stride 100] |
| `0x863ab` | — | med | auto-shape | record-table[stride 100] |
| `0x86473` | — | med | auto-shape | record-table[stride 100] |
| `0x8653f` | — | med | auto-shape | record-table[stride 100] |
| `0x86611` | — | med | auto-shape | record-table[stride 100] |
| `0x878f7` | — | low | auto-shape | index/counter? |
