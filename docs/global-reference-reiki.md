<!-- DO NOT EDIT -- generated from vm-map/globals-reiki.toml by tools/globals_build.py --build -->
# Global Variable Reference — reiki (generated)

4860 globals (574 curated, 4286 auto shape-inferred). Source of truth: `vm-map/globals-reiki.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### unit[500]

Built by: `boot`.

EBINIT's units keyed by id: single heroes and troops, whose people_max is more than 1.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x1f78` | `string[500]` | |
| battle_name | unit_battle_names | `GS 0x2748` | `string[500]` | |
| texts | unit_texts | `GS 0x216c` | `string[500][3]` | |
| race | unit_races | `0x3f821` | `int[500]` | |
| commands | unit_commands | `0x3fa15` | `int[500]` | |
| people_max | unit_people | `0x3fff1` | `int[500]` | |
| speed | unit_speeds | `0x401e5` | `int[500]` | |
| hit | unit_hits | `0x403d9` | `int[500]` | |
| attack | unit_attacks | `0x405cd` | `int[500]` | |
| defense | unit_defenses | `0x407c1` | `int[500]` | |
| durability | unit_durabilities | `0x409b5` | `int[500]` | |
| price | unit_prices | `0x40ba9` | `int[500]` | |
| skills | unit_skills | `0x40d9d` | `int[500][300]` | |
| item_needed | unit_items_needed | `0x68e3d` | `int[500]` | `item` (0 names record 0) |
| changes | unit_changes | `0x3f245` | `int[500][3]` | `unit` (0 names record 0) |
| country_weights | unit_country_weights | `0x66921` | `int[500][18]` | |
| picture | unit_pictures | `0x68c49` | `int[500]` | |
| attack_animation | unit_attack_animations | `0x3fdfd` | `int[500]` | `animation` (0 names record 0) |
| order | unit_order | `0x69031` | `int[500]` | |
| present | unit_present | `0x3fc09` | `int[500]` | |

### item[100]

Built by: `boot`.

ITINIT's items keyed by id. 1 to 90 can be held (country_items); what a unit carries adds to its values.

| field | global | address | type |
|---|---|---|---|
| name | item_names | `GS 0x177c` | `string[100]` |
| texts | item_texts | `GS 0x17e0` | `string[100][3]` |
| kind | item_kinds | `0x31554` | `int[100]` |
| rank | item_ranks | `0x314f0` | `int[100]` |
| commands | item_commands | `0x31108` | `int[100]` |
| speed | item_speeds | `0x31234` | `int[100]` |
| hit | item_hits | `0x31298` | `int[100]` |
| attack | item_attacks | `0x312fc` | `int[100]` |
| defense | item_defenses | `0x31360` | `int[100]` |
| magic_attack | item_magic_attacks | `0x31428` | `int[100]` |
| price | item_prices | `0x3148c` | `int[100]` |
| skills | item_skills | `0x315b8` | `int[100][300]` |

### skill[300]

Built by: `boot`.

SPINIT's skills (技能) keyed by id. What a skill does beyond its numbers is written in CALCDMG and CALCBTL.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | skill_names | `GS 0x192b` | `string[300]` | |
| texts | skill_texts | `GS 0x1a57` | `string[300][3]` | |
| form | skill_forms | `0x38e8c` | `int[300]` | |
| moment | skill_moments | `0x38fb8` | `int[300]` | |
| kind | skill_kinds | `0x390e4` | `int[300]` | |
| animation | skill_animations | `0x39210` | `int[300]` | `animation` (0 names record 0) |
| hit | skill_hits | `0x39468` | `int[300]` | |
| attack | skill_attacks | `0x39594` | `int[300]` | |
| defense | skill_defenses | `0x396c0` | `int[300]` | |
| magic_attack | skill_magic_attacks | `0x39918` | `int[300]` | |
| range | skill_ranges | `0x397ec` | `int[300]` | |

### template[500]

Built by: `boot`.

LBINIT's legions keyed by id: what ORGANIZE makes a legion of. 1 to 398 are in use.

| field | global | address | type | refers to |
|---|---|---|---|---|
| units | template_units | `0x69612` | `int[500][4]` | |
| items | template_items | `0x6a5b2` | `int[500][4]` | `item` (0 names record 0) |
| item_chances | template_item_chances | `0x6ad82` | `int[500][4]` | |
| general | template_generals | `0x6b552` | `int[500]` | |
| flags | template_flags | `0x6b746` | `int[500]` | |
| strength | template_strengths | `0x6b93a` | `int[500]` | |
| march_routine | template_march_routines | `0x6922a` | `int[500]` | `march_routine` (0 names record 0) |
| battle_routine | template_battle_routines | `0x6941e` | `int[500]` | `battle_routine` (0 names record 0) |

### country_organization[18]

Built by: `boot`.

ORINIT: the legions each country can raise, a hundred lines for each.

| field | global | address | type | refers to |
|---|---|---|---|---|
| templates | country_templates | `0x6bb31` | `int[18][100]` | `template` (0 names record 0) |
| march_routines | country_march_routines | `0x6c239` | `int[18][100]` | `march_routine` (0 names record 0) |
| battle_routines | country_battle_routines | `0x6c941` | `int[18][100]` | `battle_routine` (0 names record 0) |

### plot[100]

Built by: `boot`.

PLINIT's plots (策略) keyed by id, 1 to 48. What a plot does is written in PLOT.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | plot_names | `GS 0x1ddb` | `string[100]` | |
| texts | plot_texts | `GS 0x1e3f` | `string[100][3]` | |
| kind | plot_kinds | `0x3bfd1` | `int[100]` | |
| frames | plot_frames | `0x3c035` | `int[100]` | |
| magic | plot_magic | `0x3c099` | `int[100]` | |
| money | plot_money | `0x3c0fd` | `int[100]` | |
| item | plot_items | `0x3c161` | `int[100]` | `item` (0 names record 0) |
| skill | plot_skills | `0x3c1c5` | `int[100]` | `skill` (0 names record 0) |
| hidden | plot_hidden | `0x3c229` | `int[100]` | |
| target | plot_targets | `0x3c28d` | `int[100]` | |
| questions | plot_questions | `0x39d68` | `int[100][8]` | |
| battle_chance | plot_battle_chances | `0x3c2f1` | `int[100]` | |
| battle_target | plot_battle_targets | `0x3c3b9` | `int[100]` | |
| message_parts | plot_message_parts | `0x3c41d` | `int[100][3]` | |
| country_weights | plot_countries | `0x3c549` | `int[100][18]` | |
| story_flags | plot_story_flags | `0x3cc51` | `int[100][18]` | |
| friendship_changes | plot_friendship_changes | `0x3d359` | `int[100][18]` | |
| population_changes | plot_population_changes | `0x3da61` | `int[100][18]` | |
| level_losses | plot_level_losses | `0x3e169` | `int[100][18]` | |
| people_losses | plot_people_losses | `0x3e871` | `int[100][18]` | |

### country_routine[100]

Built by: `boot`.

RTINIT: what a country does, twenty steps a row. A country's four rows are for the four difficulties: (country - 1) x 4 and the difficulty.

| field | global | address | type |
|---|---|---|---|
| actions | country_routine_actions | `0x71a23` | `int[100][20]` |
| chances | country_routine_chances | `0x721f3` | `int[100][20]` |
| values_a | country_routine_values_a | `0x729c3` | `int[100][20]` |
| values_b | country_routine_values_b | `0x73193` | `int[100][20]` |
| values_c | country_routine_values_c | `0x73963` | `int[100][20]` |
| values_d | country_routine_values_d | `0x74133` | `int[100][20]` |
| values_e | country_routine_values_e | `0x74903` | `int[100][20]` |
| conditions | country_routine_conditions | `0x750d3` | `int[100][20]` |

### march_routine[100]

Built by: `boot`.

RTINIT: how a legion moves, twenty steps a row.

| field | global | address | type |
|---|---|---|---|
| actions | march_routine_actions | `0x758a3` | `int[100][20]` |
| chances | march_routine_chances | `0x76073` | `int[100][20]` |
| values_a | march_routine_values_a | `0x76843` | `int[100][20]` |
| values_b | march_routine_values_b | `0x77013` | `int[100][20]` |
| values_c | march_routine_values_c | `0x777e3` | `int[100][20]` |
| values_d | march_routine_values_d | `0x77fb3` | `int[100][20]` |
| values_e | march_routine_values_e | `0x78783` | `int[100][20]` |
| conditions | march_routine_conditions | `0x78f53` | `int[100][20]` |

### battle_routine[100]

Built by: `boot`.

RTINIT: how a unit fights, twenty steps a row.

| field | global | address | type |
|---|---|---|---|
| actions | battle_routine_actions | `0x79723` | `int[100][20]` |
| chances | battle_routine_chances | `0x79ef3` | `int[100][20]` |
| values_a | battle_routine_values_a | `0x7a6c3` | `int[100][20]` |
| values_b | battle_routine_values_b | `0x7ae93` | `int[100][20]` |
| values_c | battle_routine_values_c | `0x7b663` | `int[100][20]` |
| values_d | battle_routine_values_d | `0x7be33` | `int[100][20]` |
| values_e | battle_routine_values_e | `0x7c603` | `int[100][20]` |
| conditions | battle_routine_conditions | `0x7cdd3` | `int[100][20]` |

### affair[1000]

Built by: `boot`.

AFINIT's affairs (weekly events) keyed by id. When one comes about is written in DECIDEAFFAIR, what it does in COMMITAFFAIR.

| field | global | address | type |
|---|---|---|---|
| title | affair_titles | `GS 0x7b8` | `string[1000]` |
| texts | affair_texts | `GS 0xba0` | `string[1000][3]` |
| group | affair_groups | `0x30152` | `int[1000]` |
| must_open | affair_must_open | `0x3053a` | `int[1000]` |
| stay_chance | affair_stay_chances | `0x30922` | `int[1000]` |
| weight | affair_weights | `0x30d0a` | `int[1000]` |

### map[70]

Built by: `boot`.

The places of the map, by AMINIT and MPINIT2: 1 to 28 are the bases, 31 to 65 the points in the field. What a base begins a new play with is in base.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | map_names | `GS 0x51a` | `string[70]` | |
| type | map_types | `0xdac` | `int[70]` | |
| x | map_x | `0x2c6e2` | `int[70]` | |
| y | map_y | `0x2c728` | `int[70]` | |
| neighbors | map_neighbors | `0x28ace` | `int[70][8]` | `map` (0 names record 0) |
| roads | map_roads | `0x28cfe` | `int[70][70]` | `road` (0 names record 0) |
| battle_picture | map_battle_pictures | `0x2c76e` | `int[70]` | |
| population_growth | map_population_growths | `0x2c7b4` | `int[70]` | |
| evasion_step | map_evasion_steps | `0x2c7fa` | `int[70]` | |
| defense_step | map_defense_steps | `0x2c840` | `int[70]` | |
| recovery_step | map_recovery_steps | `0x2c886` | `int[70]` | |
| income_step | map_income_steps | `0x2c8cc` | `int[70]` | |
| control_step | map_control_steps | `0x2c912` | `int[70]` | |

### road[80]

Built by: `boot`.

The roads between two places, by AMINIT and MPINIT2, which works out part_lengths, part_ends and point_count of the points.

| field | global | address | type |
|---|---|---|---|
| name | road_names | `GS 0x4ca` | `string[80]` |
| points_x | road_points_x | `0x2a022` | `int[80][30]` |
| points_y | road_points_y | `0x2a982` | `int[80][30]` |
| point_count | road_point_counts | `0x2b2e2` | `int[80]` |
| part_lengths | road_part_lengths | `0x2b332` | `int[80][30]` |
| part_ends | road_part_ends | `0x2bc92` | `int[80][30]` |
| kind | road_kinds | `0x2c5f2` | `int[80]` |
| type | road_types | `0x2c692` | `int[80]` |
| battle_picture | road_battle_pictures | `0x2c642` | `int[80]` |

### formation[7]

Built by: `boot`.

FOINIT's formations (布陣).

| field | global | address | type |
|---|---|---|---|
| texts | formation_texts | `GS 0x2995` | `string[7][5]` |
| columns | formation_columns | `0x70c63` | `int[7][8]` |
| rows | formation_rows | `0x70c9b` | `int[7][8]` |
| matches | formation_matches | `0x70cd3` | `int[7][7]` |
| hits | formation_hits | `0x70d04` | `int[7][7]` |
| attacks | formation_attacks | `0x70d35` | `int[7][7]` |
| magic | formation_magic | `0x70d66` | `int[7][7]` |
| reach | formation_reach | `0x70d97` | `int[7][28]` |

### gift[8]

Built by: `boot`.

ACINIT's lists of goods and gifts, 1 to 7, two hundred lines each.

| field | global | address | type | refers to |
|---|---|---|---|---|
| weight_sums | gift_weight_sums | `0x7d92c` | `int[8][200]` | |
| items | gift_items | `0x7df6c` | `int[8][200]` | `item` (0 names record 0) |
| units | gift_units | `0x7e5ac` | `int[8][200]` | `unit` (0 names record 0) |
| money | gift_money | `0x7ebec` | `int[8][200]` | |
| price_cuts | gift_price_cuts | `0x7f22c` | `int[8][200]` | |
| once | gift_once | `0x7f86c` | `int[8][200]` | |
| countries | gift_countries | `0x7feac` | `int[8][200]` | `country` (0 names record 0) |

### labyrinth[13]

Built by: `boot`.

PLINIT's labyrinths, 1 to 12.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | labyrinth_names | `GS 0x1f6b` | `string[13]` | |
| floors | labyrinth_floors | `0x3f064` | `int[13]` | |
| guards | labyrinth_guards | `0x3f071` | `int[13][10]` | `template` (0 names record 0) |
| treasures | labyrinth_treasures | `0x3f0f3` | `int[13][10]` | `item` (0 names record 0) |
| picture | labyrinth_pictures | `0x3f18f` | `int[13]` | |

### break_event[200]

Built by: `boot`.

BRINIT2's break events keyed by id.

| field | global | address | type |
|---|---|---|---|
| title | break_event_titles | `GS 0x560` | `string[200]` |
| text | break_event_texts | `GS 0x628` | `string[200]` |
| note | break_event_notes | `GS 0x6f0` | `string[200]` |
| present | break_event_present | `0x2c958` | `int[200]` |
| script | break_event_scripts | `0x2ca20` | `int[200]` |
| level | break_event_levels | `0x2cae8` | `int[200]` |
| goes_on | break_event_goes_on | `0x2cbb0` | `int[200]` |
| frames | break_event_frames | `0x2cc78` | `int[200]` |
| vitality_first | break_event_vitality_first | `0x2ce08` | `int[200]` |
| vitality_second | break_event_vitality_second | `0x2ced0` | `int[200]` |
| magic | break_event_magic | `0x2cf98` | `int[200]` |
| time_value | break_event_time_value | `0x2d060` | `int[200]` |
| value_minimums | break_event_value_minimums | `0x2d128` | `int[200][7]` |
| value_maximums | break_event_value_maximums | `0x2d6a0` | `int[200][7]` |
| value_changes | break_event_value_changes | `0x2dc18` | `int[200][7]` |
| flags_set | break_event_flags_set | `0x2e190` | `int[200][10]` |
| flags_needed | break_event_flags_needed | `0x2e960` | `int[200][3]` |
| flags_excluded | break_event_flags_excluded | `0x2ebb8` | `int[200][3]` |
| states | break_event_states | `0x2ee10` | `int[200][2]` |
| allowed_with | break_event_allowed_with | `0x2efa0` | `int[200][6]` |
| tally_adds_first | break_event_tally_adds_first | `0x2f450` | `int[200]` |
| tally_adds_second | break_event_tally_adds_second | `0x2f518` | `int[200]` |
| in_extra_3 | break_event_in_extra_3 | `0x2f5e0` | `int[200]` |
| gallery_pictures | break_event_gallery_pictures | `0x2f6a8` | `int[200][6]` |
| variants | break_event_variants | `0x2fb58` | `int[200][6]` |

### break_look[30]

Built by: `boot`.

COINIT2's looks of the screen BREAK.

| field | global | address | type |
|---|---|---|---|
| picture | break_look_pictures | `0x30008` | `int[30]` |
| parts | break_look_parts | `0x30026` | `int[30][2]` |
| kind | break_look_kinds | `0x30062` | `int[30]` |
| special | break_look_special | `0x30080` | `int[30]` |
| flags_needed | break_look_flags_needed | `0x3009e` | `int[30][3]` |
| flags_excluded | break_look_flags_excluded | `0x300f8` | `int[30][3]` |

### start_option[30]

Built by: `boot`.

EXINIT's options of a new play, bought with battle points.

| field | global | address | type |
|---|---|---|---|
| texts | start_option_texts | `GS 0x2a80` | `string[30][9]` |
| price | start_option_prices | `0x80501` | `int[30]` |
| kind | start_option_kinds | `0x8051f` | `int[30]` |

### character[100]

Built by: `boot`.

IFINIT's characters of the dictionary.

| field | global | address | type |
|---|---|---|---|
| name | character_names | `GS 0x29b8` | `string[100]` |
| pictures | character_pictures | `0x7d5a7` | `int[100][9]` |

### base[70]

Built by: `new_game`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

The bases, 1 to 28, by their place on the map (map). MPINIT writes what each is when a play begins, at a boot and again for each new game; the play changes the same cells, and a save keeps them.

| field | global | address | type | refers to |
|---|---|---|---|---|
| owner | map_owners | `0xdf2` | `int[70]` | `country` (0 names record 0) |
| level | map_levels | `0xe38` | `int[70]` | |
| population | map_populations | `0xe7e` | `int[70]` | |
| evasion | map_evasions | `0xec4` | `int[70]` | |
| defense | map_defenses | `0xf0a` | `int[70]` | |
| income_base | map_income_bases | `0xf96` | `int[70]` | |
| control | map_controls | `0xfdc` | `int[70]` | |

### country[18]

Built by: `boot`.

The countries, 1 to 12 on the map and 13 to 17 others, by CNINIT2, INIT2 and PLINIT. guards are the templates of a base's own guard, from weak to strong.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | country_names | `GS 0x1758` | `string[18]` | |
| leader_name | country_leader_names | `GS 0x176a` | `string[18]` | |
| capital | country_capital | `0x310f5` | `int[18]` | `map` (0 names record 0) |
| guards | country_guards | `0x3ef79` | `int[18][12]` | `template` (0 names record 0) |
| battle_picture | country_battle_pictures | `0x3f051` | `int[18]` | |

### country_relation[18]

Built by: `new_game`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

What each country is to each other one, both ways. CNINIT writes one half and INIT the other, at a boot and again for each new game; the play changes the same cells, and a save keeps them.

| field | global | address | type |
|---|---|---|---|
| relations | country_relations | `0x87ac` | `int[18][18]` |
| friendship | country_friendship | `0x8668` | `int[18][18]` |
| friendship_drift | country_friendship_drift | `0x88f0` | `int[18][18]` |

### country_start[18]

Built by: `new_game`.

A save holds its cells, and what builds it writes them whole at each run, so a data file may set them (`saved = "as_built"`).

CNINIT: what a country has when a play begins. GAMESTART puts it into the country's own cells (country_state, legion), by the difficulty.

| field | global | address | type | refers to |
|---|---|---|---|---|
| money | start_money | `0x1bc6e` | `int[18]` | |
| items | start_items | `0x1bc80` | `int[18][10]` | `item` (0 names record 0) |
| legions | start_legions | `0x1bd34` | `int[18][10]` | `template` (0 names record 0) |
| units | start_units | `0x1bde8` | `int[18][10]` | `unit` (0 names record 0) |
| unit_counts | start_unit_counts | `0x1be9c` | `int[18][10]` | |

### legion[300]

Built by: `play`.

The legions there are. GAMESTART and ORGANIZE make them of templates, and a save keeps them.

| field | global | address | type | refers to |
|---|---|---|---|---|
| country | legion_countries | `0x133d7` | `int[300]` | `country` (0 names record 0) |
| state | legion_states | `0x13053` | `int[300]` | |
| template | legion_templates | `0x1b393` | `int[300]` | `template` (0 names record 0) |
| general | legion_generals | `0x1074f` | `int[300]` | |
| unit_count | legion_unit_counts | `0x12dfb` | `int[300]` | |
| unit_slots | legion_unit_slots | `0x12f27` | `int[300]` | |
| units | legion_units | `0x1087b` | `int[300][4]` | `unit` (0 names record 0) |
| unit_people | legion_unit_people | `0x10d2b` | `int[300][4]` | |
| unit_items | legion_unit_items | `0x1168b` | `int[300][4]` | `item` (0 names record 0) |
| unit_morale | legion_unit_morale | `0x11b3b` | `int[300][4]` | |
| unit_hp | legion_unit_hp | `0x11feb` | `int[300][4]` | |
| unit_max_hp | legion_unit_max_hp | `0x1249b` | `int[300][4]` | |
| unit_plots | legion_unit_plots | `0x1294b` | `int[300][4]` | |
| x | legion_x | `0x1317f` | `int[300]` | |
| y | legion_y | `0x132ab` | `int[300]` | |
| place | legion_places | `0x1375b` | `int[300]` | `map` (0 names record 0) |
| next_place | legion_next_places | `0x1362f` | `int[300]` | |
| goal | legion_goals | `0x13887` | `int[300]` | |
| path | legion_paths | `0x139b3` | `int[300][100]` | |
| path_step | legion_path_steps | `0x1aee3` | `int[300]` | |
| frames_gone | legion_frames_gone | `0x13503` | `int[300]` | |
| frames_per_step | legion_frames_per_step | `0x1b267` | `int[300]` | |
| march_routine | legion_march_routines | `0x1b00f` | `int[300]` | `march_routine` (0 names record 0) |
| battle_routine | legion_battle_routines | `0x1b13b` | `int[300]` | `battle_routine` (0 names record 0) |
| wait | legion_wait | `0x1b717` | `int[300]` | |
| known | legion_known | `0x1b5eb` | `int[300]` | |

### unit_state[500]

Built by: `play`.

What DECIDESUMMON says of each unit for the week, and whether the player met it in any play.

| field | global | address | type |
|---|---|---|---|
| player_may_have | unit_player_may_have | `0x6d049` | `int[500]` |
| seen | unit_seen | `0xfd46` | `int[500]` |

### country_state[18]

Built by: `play`.

What a save keeps of the countries, beside relations and friendship (country_relation).

| field | global | address | type | refers to |
|---|---|---|---|---|
| frames_left | country_frames_left | `0x8644` | `int[18]` | |
| money | country_money | `0xd096` | `int[18]` | |
| control | country_control | `0xd0a8` | `int[18]` | |
| control_bonus | country_control_bonus | `0xd0ba` | `int[18]` | |
| population | country_population | `0xd0cc` | `int[18]` | |
| income | country_income | `0xd0de` | `int[18]` | |
| map_count | country_map_count | `0xd0f0` | `int[18]` | |
| legion_count | country_legion_count | `0xd102` | `int[18]` | |
| leader_unit | country_leader_unit | `0xd114` | `int[18]` | `unit` (0 names record 0) |
| magic | country_magic | `0xd126` | `int[18]` | |
| strength | country_strength | `0xf460` | `int[18]` | |
| units | country_units | `0x8a34` | `int[18][500]` | |
| unit_morale | country_unit_morale | `0xad5c` | `int[18][500]` | |
| unit_strength | country_unit_strength | `0xd138` | `int[18][500]` | |
| items | country_items | `0xf472` | `int[18][91]` | |
| plot_uses | country_plot_uses | `0x10003` | `int[18][100]` | |
| known | country_known | `0x10722` | `int[18]` | |

### animation[1000]

Built by: `boot`.

BTANINIT2's battle animations keyed by id. The moving pictures they are made of are written in BTANINIT's code.

| field | global | address | type |
|---|---|---|---|
| steps | animation_steps | `0x6de0c` | `int[1000]` |
| parts | animation_parts | `0x6e1f4` | `int[1000][4]` |
| part_starts | animation_part_starts | `0x6f194` | `int[1000][4]` |
| hit_effect | animation_hit_effects | `0x70134` | `int[1000]` |
| hit_sound | animation_hit_sounds | `0x7051c` | `int[1000]` |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x26aea` | choice_answer | high | investigation | The answer: the value of the line picked. Set by AFSC@0x31ae, BREAK@0x168, BUNKI@0x124, EBUNKI@0x13a and 246 more scripts; read by AFSC@0x3200, BREAK@0x4db, BTL@0x13f2, BUNKI@0xb2c and 255 more scripts. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x4d9` | scene_background_width | high | investigation | The width of the background picture on surface 5, which stands in the middle of the screen. Read by AFSC@0x20a, BREAK@0x225b, BUNKI@0xcb6, CALLBACK_LOAD@0x274 and 255 more scripts. |
| `0x4da` | scene_background_height | high | investigation | Its height. A picture lower than the screen (0x258) is not drawn. Read by AFSC@0x1fc, BREAK@0x224d, BUNKI@0xca8, CALLBACK_LOAD@0x266 and 255 more scripts. |
| `0x4db` | portrait_lower_width | high | investigation | The width of the portrait beside the lower message window (surface 0x3e). Read by AFFAIR@0x1180, AFSC@0x3ff, BREAK@0x2450, BUNKI@0xeab and 256 more scripts. |
| `0x4dc` | portrait_lower_height | high | investigation | Its height: it stands on the window's lower edge. Read by AFFAIR@0x1180, AFSC@0x40d, BREAK@0x245e, BUNKI@0xeb9 and 256 more scripts. |
| `0x4dd` | portrait_upper_width | high | investigation | The width of the portrait beside the upper message window (surface 0x3f). Read by AFSC@0x46f, BREAK@0x24c0, BUNKI@0xf1b, CALLBACK_LOAD@0x4d9 and 255 more scripts. |
| `0x4de` | portrait_upper_height | high | investigation | Its height. Read by AFSC@0x47d, BREAK@0x24ce, BUNKI@0xf29, CALLBACK_LOAD@0x4e7 and 255 more scripts. |
| `0x4f1` | scene_picture_layers | high | investigation | Which layers SETEVLAYER put over the event picture: bit 0 surface 6, bit 1 surface 7. Set by AFFAIR@0x9ac, AFSC@0x7f34, ALLMAP@0x701, EXSC001@0x3370 and 169 more scripts; read by AFSC@0x187, BREAK@0x21d8, BUNKI@0xc33, CALLBACK_LOAD@0x1f1 and 255 more scripts. |
| `0x4f6` | scene_scratch | med | investigation | A cell the scenes put an answer into that they need no more: a picture's third value, the LABEL a developer jumps to. Read by AFFAIR@0x1180, AFSC@0x3e6a, EXSC001@0x35d4, EXSC002@0x35d4 and 182 more scripts. |
| `0x4fc` | message_window_alpha | high | investigation | The message window's transparency, 0 to 16, as op get-message-window-alpha gives it. Set by AFSC@0x3aa, BREAK@0x23fb, BUNKI@0xe56, CALLBACK_LOAD@0x414 and 256 more scripts; read by AFSC@0x3b4, BREAK@0x2405, BUNKI@0xe60, CALLBACK_LOAD@0x41e and 256 more scripts. |
| `0x4fe` | window_button_state | low | investigation | Cells the message window's buttons are drawn with. A scene clears them as it begins. Set by AFFAIR@0x958, ALLMAP@0x6ad, EXSC001@0x331c, EXSC002@0x331c and 250 more scripts; read by AFSC@0x18fd, EXSC001@0x18fd, EXSC002@0x18fd, EXSC003@0x18fd and 243 more scripts. |
| `0x509` | scene_picture_y | high | investigation | How far an event picture taller than the screen is scrolled down. Set by AFSC@0x27cac, EXSC003@0x37c6, EXSC004@0x396a, EXSC005@0x3986 and 177 more scripts; read by AFSC@0x174, BREAK@0x21c5, BUNKI@0xc20, CALLBACK_LOAD@0x1de and 256 more scripts. |
| `0x990` | plays_cleared | high | investigation | How many plays were cleared, which opens the extra entries of GAMESTART. Kept in the shared profile (GAMECLEAR). Set by GAMECLEAR@0x340b, GAMESTART@0x36; read by GAMECLEAR@0x340e, GAMESTART@0x46c. |
| `0x991` | window_text_counts | high | investigation | While both windows are shown: how many texts were retained when the other window took over, plus one, for the lower and the upper window. A redraw draws the older window's text up to there. 0 for none. Set by AFFAIR@0xb3b, AFSC@0x3332, ALLMAP@0x890, EXSC001@0x34ff and 188 more scripts; read by AFSC@0x4d8, BREAK@0x2529, BUNKI@0xf84, CALLBACK_LOAD@0x542 and 261 more scripts. |
| `0xd89` | scene_queue_count | high | investigation | How many there are. Set by CHECKADV@0xbb, EXSC002@0x408d, EXSC012@0x4cfe, EXSC013@0x4058 and 4 more scripts; read by ALLMAP@0x1049, CHECKADV@0x5e, PLOTMES@0x4329, SCJUMP@0x94 and 1 more script. |
| `0xd95` | break_queue_count | high | investigation | How many there are. Set by BREAK@0x606, CHECKADV@0x39, EXSC002@0x409c, EXSC012@0x4d0d and 3 more scripts; read by BREAK@0x5fa, CHECKADV@0x0, ENTRY@0x110, SETEVLAYER@0x5. |
| `0xd98` | map_view_x | high | investigation | The left edge of what is seen of the map. Set by ALLMAP@0xb42, ALLMAPMV@0x8f, GAMESTART@0xe76, MILITARY@0x2f52 and 2 more scripts; read by ALLMAP@0x48b, ALLMAPMV@0x0, DRAWMAP@0x10b, MILITARY@0x2fc3 and 2 more scripts. |
| `0xd99` | map_view_y | high | investigation | Its upper edge. Set by ALLMAP@0xb7b, ALLMAPMV@0x94, GAMESTART@0xe84, MILITARY@0x2f60 and 2 more scripts; read by ALLMAP@0x495, ALLMAPMV@0x5, DRAWMAP@0x10b, MILITARY@0x2fd8 and 2 more scripts. |
| `0xd9a` | map_draw_flags | med | investigation | Bits of what DRAWMAP and ALLMAP draw. Set by ALLMAP@0x216, BREAK@0x216b, MILITARY@0x77e, PLOTSELECT@0x1077 and 1 more script; read by ALLMAP@0x4b5. |
| `0xd9b` | map_command_flags | med | investigation | Bits of what is going on over the map: while one of the first four is set, the time stands. Set by AFFAIR@0x173, ALLMAP@0x14d4, BREAK@0x2170, GAMESTART@0xe5e and 2 more scripts; read by ALLMAP@0x47a, MILITARY@0x68. |
| `0xda2` | map_frame_time | high | investigation | フレームの進行速度: milliseconds of a tick of the map, 50, or 1 at the fastest step. map_ticks_waited makes the slower steps. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x561, SYSTEM3@0xae; read by ALLMAP@0x4e5, CONFIG@0x566, SYSTEM3@0x10d. |
| `0xda8` | week | high | investigation | The week, from 0; the pages show one more. Set by AFFAIR@0x1e41, GAMESTART@0xe54; read by AFFAIR@0x3c4, ALLMAP@0x3fd0, BTL@0x3397, BUILD@0x8fe and 13 more scripts. |
| `0xda9` | frame | high | investigation | The frame of the week: 100 make one, then AFFAIR begins the next. Set by AFFAIR@0x1e3c, ALLMAP@0x1030, GAMESTART@0xe59; read by AFFAIR@0x3da, ALLMAP@0x72, BTL@0x33ab, BUILD@0x2ae and 7 more scripts. |
| `0xdaa` | map_marks_shown | med | investigation | Bits 0 to 2: which of the three kinds of marks the map draws over its places; its buttons turn them on and off. Kept in the shared profile. Set by ALLMAP@0x1773, SYSTEM3@0xe7; read by ALLMAP@0x15dc, SYSTEM3@0x178. |
| `0x10af` | heroine_vitality | high | investigation | The vitality of the two heroines, 0 to 100. A break event spends it and a week gives it back. Set by CHINIT@0x0, COMMITAFFAIR@0x3c, EDITOR@0x5fb, PLOT@0x1265 and 6 more scripts; read by AFFAIR@0x4ac, BREAK@0x90d, COMMITAFFAIR@0x3c, EDITOR@0x509 and 13 more scripts. |
| `0x10b5` | leader_values | high | investigation | Row 1: the seven values of the leader's character, 0 to 100, which the break events and scenes move, and which BREAK, SCJUMP and the plots ask for. Row 0 is not read. Set by CHINIT@0xa, BREAK@0x14fb, COMMITAFFAIR@0x126, EDITOR@0x5e8 and 5 more scripts; read by COMMITAFFAIR@0x30b5, DECIDEREL@0x5dc, PLOT@0x312, SCJUMP@0xaa35 and 75 more scripts. |
| `0x10c5` | break_event_tally_first | med | investigation | What break_event_tally_adds_first adds up to. With break_event_tally_second it is a chance in percent, rolled at the end of each week: when it comes up, story flags of its own are set and both begin at 0 again (AFFAIR). Set by AFFAIR@0xec6, ENTRY@0x83, GAMESTART@0x7ca, SETBREAKFLAG@0x95; read by AFFAIR@0xea7, BREAK@0x75e, ENTRY@0x7c. |
| `0x10c6` | break_event_tally_second | med | investigation | The same for break_event_tally_adds_second. Set by AFFAIR@0xecb, ENTRY@0x70, GAMESTART@0x7cf, SETBREAKFLAG@0x9a; read by AFFAIR@0xea7, ENTRY@0x69. |
| `0x10c7` | break_count | med | investigation | How often the chance of the two break_event_tally cells came up in this play. Set by AFFAIR@0xed0, GAMESTART@0x7d4, SETBREAKFLAG@0x9f; read by AFFAIR@0xed0, AFSC@0x27026, BREAK@0x7a9, SETBREAKFLAG@0x9f. |
| `0x8642` | week_income_percent | high | investigation | What an affair makes of this week's income, in percent. Set by COMMITAFFAIR@0x2181, SETTLEMENT@0x15a; read by COMMITAFFAIR@0x3f99, SETTLEMENT@0x7a. |
| `0x1070b` | plot_result_values | med | investigation | Numbers PLOT leaves for its messages: how much changed and in what. Set by PLOT@0x5e1, SC020@0x1fdef; read by PLOTMES@0xea0, PLOTMESEN@0x505, PLOTMESEX@0xeb3, PLOT@0x351c and 2 more scripts. |
| `0x10734` | labyrinth_depths | high | investigation | How deep the player has been. Set by GAMESTART@0x7b6, PLOT@0x1c5a; read by BTL@0x2376, LABYRINTH@0x29b, PLOT@0x1c31. |
| `0x10741` | labyrinth_states | med | investigation | Bits. Set by GAMESTART@0x7bb, COMMITAFFAIR@0x2313, PLOT@0x1bd6; read by GAMECLEAR@0x3575, GETPLOTTARGET@0x38f, LABYRINTH@0x74. Values: 1 found, 2 begun (攻略中), 4 done (制圧完了). |
| `0x1074e` | expeditions_sent | med | investigation | How often plot 25 (探索隊派遣) was carried out; three affairs ask for 3, 10 and 20. Set by GAMESTART@0x7c0, PLOT@0x1898; read by PLOT@0x1898. |
| `0x1bb63` | battle_count | high | investigation | How many there are. Set by ALLMAP@0x2aec, GAMESTART@0x917; read by ALLMAP@0x80. |
| `0x1bc31` | battle_points | high | investigation | The points a play earned, which GAMESTART buys options with. Set by BTL@0x1fa7, GAMECLEAR@0x3427, GAMESTART@0x3c, PLOT@0x393d; read by BTL@0x1fa0, GAMECLEAR@0x3427, GAMESTART@0x683, PLOT@0x3936. |
| `0x25cdc` | map_ticks_waited | high | investigation | Ticks that ALLMAP lets pass between two frames of the game: 0, 1, 3 or 7, so with map_frame_time 50 a frame lasts 50, 100, 200 or 400 ms. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x569, SYSTEM3@0xb1; read by ALLMAP@0xed5, CONFIG@0x56e. |
| `0x264af` | enemies_destroyed | med | investigation | How many units of others fell in the player's battles and by the player's plots, for the rank of GAMECLEAR. Set by BTL@0x1fd2, GAMESTART@0x7c5, PLOT@0x3953; read by BTL@0x1fd2, GAMECLEAR@0x35aa, PLOT@0x3953. |
| `0x264b4` | scene_inset_x | high | investigation | The picture a scene sets into the middle of the screen (surface 0x42): its left edge. Set by EXSC003@0x515e, EXSC004@0x3d92, EXSC005@0x4393, EXSC006@0x3d0d and 4 more scripts; read by AFSC@0x240, BREAK@0x2291, BUNKI@0xcec, CALLBACK_LOAD@0x2aa and 255 more scripts. |
| `0x264b5` | scene_inset_y | high | investigation | The picture a scene sets into the middle of the screen (surface 0x42): its upper edge. Set by EXSC003@0x5163, EXSC004@0x3d97, EXSC005@0x4398, EXSC006@0x3d12 and 4 more scripts; read by AFSC@0x29a, BREAK@0x22eb, BUNKI@0xd46, CALLBACK_LOAD@0x304 and 255 more scripts. |
| `0x264b6` | scene_inset_width | high | investigation | The picture a scene sets into the middle of the screen (surface 0x42): its width. Read by AFSC@0x25f, BREAK@0x22b0, BUNKI@0xd0b, CALLBACK_LOAD@0x2c9 and 255 more scripts. |
| `0x264b7` | scene_inset_height | high | investigation | The picture a scene sets into the middle of the screen (surface 0x42): its height. Read by AFSC@0x2b9, BREAK@0x230a, BUNKI@0xd65, CALLBACK_LOAD@0x323 and 255 more scripts. |
| `0x264b8` | scene_inset_shade_color | high | investigation | The color the rest of the screen is blended with around the inset picture. Set by EXSC003@0x5168, EXSC004@0x3d9c, EXSC005@0x439d, EXSC006@0x3d17 and 4 more scripts; read by AFSC@0x24e, BREAK@0x229f, BUNKI@0xcfa, CALLBACK_LOAD@0x2b8 and 255 more scripts. |
| `0x264b9` | scene_inset_shade_alpha | high | investigation | How strongly. Set by EXSC003@0x516d, EXSC004@0x3da1, EXSC005@0x43a2, EXSC006@0x3d1c and 4 more scripts; read by AFSC@0x24e, BREAK@0x229f, BUNKI@0xcfa, CALLBACK_LOAD@0x2b8 and 255 more scripts. |
| `0x264bb` | scene_panel_x | high | investigation | The left edge of each of the six pictures a scene lays over the others (surfaces 0x43 to 0x48). Set by EXSC003@0x5095, EXSC004@0x3d1f, EXSC005@0x4320, EXSC006@0x3cc5 and 4 more scripts; read by AFSC@0x30e, BREAK@0x235f, BUNKI@0xdba, CALLBACK_LOAD@0x378 and 255 more scripts. |
| `0x264c1` | scene_panel_y | high | investigation | The upper edge of each of the six pictures a scene lays over the others (surfaces 0x43 to 0x48). Set by EXSC003@0x509a, EXSC004@0x3d24, EXSC005@0x4325, EXSC006@0x3cca and 4 more scripts; read by AFSC@0x30e, BREAK@0x235f, BUNKI@0xdba, CALLBACK_LOAD@0x378 and 255 more scripts. |
| `0x264c7` | scene_panel_width | high | investigation | The width of each of the six pictures a scene lays over the others (surfaces 0x43 to 0x48). Read by AFSC@0x30e, BREAK@0x235f, BUNKI@0xdba, CALLBACK_LOAD@0x378 and 255 more scripts. |
| `0x264cd` | scene_panel_height | high | investigation | The height of each of the six pictures a scene lays over the others (surfaces 0x43 to 0x48). Read by AFSC@0x30e, BREAK@0x235f, BUNKI@0xdba, CALLBACK_LOAD@0x378 and 255 more scripts. |
| `0x264d9` | scene_animation_x | high | investigation | The three moving pictures of a scene (surfaces 0x49 to 0x4b), which ANIME draws: where it is drawn: x. Set by EXSC006@0x4ebe; read by ANIME@0xa7. |
| `0x264dc` | scene_animation_y | high | investigation | The three moving pictures of a scene (surfaces 0x49 to 0x4b), which ANIME draws: where it is drawn: y. Set by EXSC006@0x4ec3; read by ANIME@0xae. |
| `0x264df` | scene_animation_width | high | investigation | The three moving pictures of a scene (surfaces 0x49 to 0x4b), which ANIME draws: the width of one step. Set by EXSC006@0x4e9b; read by EXSC006@0x4e92, ANIME@0x68. |
| `0x264e2` | scene_animation_height | high | investigation | The three moving pictures of a scene (surfaces 0x49 to 0x4b), which ANIME draws: the height of one step. Set by EXSC006@0x4eb7; read by EXSC006@0x4e92, ANIME@0x8b. |
| `0x264eb` | scene_animation_steps | high | investigation | How many steps its picture holds. Set by EXSC006@0x4ecd; read by ANIME@0xdd. |
| `0x264ee` | scene_animation_columns | high | investigation | How many of them stand side by side. Set by EXSC006@0x4ec8; read by ANIME@0x5a. |
| `0x264f2` | scene_animation_step | high | investigation | The step shown now. Set by AFSC@0x33da, BUNKI@0x65, EXSC001@0x37cc, EXSC002@0x37cc and 191 more scripts; read by ANIME@0x53. |
| `0x26ae3` | last_saved_cell | med | investigation | The last integer cell a numbered save keeps. No script of this version writes or reads it. |
| `0x26ae7` | text_view_record (formerly redraw_text_count) | high | investigation | The first record of that message, from the same op. Set by AFFAIR@0x976, AFSC@0xf9, ALLMAP@0x6cb, EXSC001@0xf9 and 250 more scripts; read by AFFAIR@0xb55, AFSC@0x3241, ALLMAP@0x8aa, EXSC001@0x3241 and 250 more scripts. |
| `0x26ae9` | choice_count | high | investigation | How many answers the next question offers (BUNKI, EBUNKI, MES). The script that asks adds them one by one. Set by AFSC@0x31d2, ALLMAP@0x46ca, BREAK@0x4aa, BTL@0x5a3 and 259 more scripts; read by AFSC@0x31ba, ALLMAP@0x46be, BREAK@0x492, BTL@0x597 and 260 more scripts. |
| `0x26b52` | small_choice_count | med | investigation | The same count for the small question at the message window (SBUNKI). Set by SAVE@0x33e, SBUNKI@0xa4f; read by SAVE@0x332, SBUNKI@0xa3, SBUNKIMOVE@0x0. |
| `0x26b65` | call_arg3 | high | investigation | The third. ADDUNIT: how many. It answers with what it gave in all three. Set by ADDUNIT@0x38d, AFSC@0xc1a6, COMMITAFFAIR@0x2cf2, GAMESTART@0xdaf and 2 more scripts; read by ADDUNIT@0x233, COMMITAFFAIR@0x2d0d. |
| `0x28aaa` | map_goal_x | high | investigation | Where ALLMAPMV moves the map to when no place and no legion is given: x. Set by ALLMAP@0x116b; read by ALLMAPMV@0x5b. |
| `0x28aab` | map_goal_y | high | investigation | The same: y. Set by ALLMAP@0x1170; read by ALLMAPMV@0x60. |
| `0x28ac1` | path_length | high | investigation | How many places it leads through. Set by SEARCHMINPATH@0x5; read by ALLMAP@0x3234, RTN_M012@0xd9, RTN_M013@0xd9, RTN_M014@0xb1 and 9 more scripts. |
| `0x28ac2` | routine_done | med | investigation | Bits of what the country did in this pass, so that it does each kind once: 0 it stopped, 1 a base was built, 2 a plot was carried out, 3 a legion was raised. Set by ALLMAP@0x1277, BTRTN@0x123, CNRTN@0xa3, MVRTN@0x78 and 79 more scripts; read by ALLMAP@0x1282, BTRTN@0x29a, CNRTN@0x238, MVRTN@0x1f5 and 32 more scripts. |
| `0x39aab` | plot_list_count | high | investigation | How many there are. Set by GETPLOTLIST@0x5; read by GETPLOTLIST@0x20, PLOTSELECT@0x68b. |
| `0x3bfc9` | plot_choice_counts | high | investigation | How many there are. Set by GETPLOTTARGET@0x12, BUILD@0x5ab; read by GETPLOTTARGET@0x2f4, PLOTSELECT@0x905, RTN_C031@0x147, RTN_C032@0xaf and 13 more scripts. |
| `0x3f064` | labyrinth_floors | high | investigation | PLINIT: how many floors each has. Set by PLINIT@0x9f6; read by LABYRINTH@0x2a2, PLOT@0x1c76. |
| `0x6d945` | battle_round | high | investigation | The round, 1 to 3. Set by BTL@0xbc6; read by BTL@0x114f, CALCBTL@0x79, RTN_B032@0x30. |
| `0x6db4e` | battle_unit_count | high | investigation | How many units each side has. Set by BTL@0x1a5c; read by BTL@0x11a7, CALCBTL@0x28e, SELECTFORM@0x2f5, BTRTN@0xc8 and 21 more scripts. |
| `0x6db6a` | battle_damage_dealt | high | investigation | The damage each did in the battle. Set by BTL@0xa6c, CALCBTL@0x992; read by BTL@0x7c1a, CALCBTL@0x987. |
| `0x6db7a` | action_count | high | investigation | CALCBTL: how many actions the round has. The arrays that follow have a line for each of the 8. Set by BTL@0xf88, CALCBTL@0xf5; read by ALLMAP@0x2e8c, BTL@0x102a, CALCBTL@0xbf. |
| `0x6dba3` | action_target_counts | high | investigation | How many units it meets. Set by BTL@0xf8d, CALCBTL@0x96d; read by BTL@0x1096. |
| `0x7090c` | moving_picture_columns | high | investigation | How many steps stand side by side in its picture. Set by BTANINIT@0xa; read by BTL@0x4e08, MAPANIME@0xbb. |
| `0x70910` | moving_picture_rows | high | investigation | How many rows of them. Set by BTANINIT@0xf; read by BTL@0x4e1b, MAPANIME@0xd5. |
| `0x70914` | moving_picture_x | high | investigation | Where it is drawn, from the target: x. Set by BTANINIT@0x14; read by BTL@0x4e62, MAPANIME@0x3a5. |
| `0x70918` | moving_picture_y | high | investigation | The same: y. Set by BTANINIT@0x19, BTL@0x4e75; read by MAPANIME@0x3b3. |
| `0x70920` | moving_picture_steps | high | investigation | How many steps it runs. Set by BTANINIT@0x1e; read by BTL@0x4e9f, MAPANIME@0x181. |
| `0x70c4c` | moving_picture_sound_steps | high | investigation | The steps they begin at. Set by BTANINIT@0x32, MAPANIME@0x268; read by BTL@0x4f0c. |
| `0x70c54` | moving_picture_flashes | med | investigation | A flash of the screen it brings. Set by BTANINIT@0x37, BTL@0x4f78; read by BTL@0x4f42. |
| `0x70e5b` | damage_result | high | investigation | CALCDMG's answer: the damage, below 0 for healing. Set by CALCDMG@0x0, PLOT@0x36a1; read by CALCBTL@0xd9e, CALCDMG@0x288f, PLOT@0x37b1, PLOTMES@0x7a80 and 2 more scripts. |
| `0x70e5c` | damage_hit_chance | high | investigation | The chance it reckoned with. Set by CALCBTL@0xd99, CALCDMG@0x5; read by CALCBTL@0xd8b, PLOT@0x37a3. |
| `0x71a1e` | routine_answer | med | investigation | What the small script that a routine ran last answered. SEARCHLEG: how many legions it found. CHECKZOC: -1 when an enemy's legion has nearly reached the place. BUILDEN, ORGANIZE: below 0 when it could not be done. Set by BUILDEN@0xa, CHECKZOC@0x0, ORGANIZE@0x59, SEARCHLEG@0x0; read by ALLMAP@0x140d, CHECKZOC@0xc1, MILITARY@0x946, RTN_C003@0x3c and 16 more scripts. |
| `0x71a1f` | routine_frames | high | investigation | How many frames the country's actions took. Set by ALLMAP@0x125e, BUILDEN@0x1ea, CNRTN@0xaf, MVRTN@0x73 and 19 more scripts; read by ALLMAP@0x1290, BUILDEN@0x1ea, ORGANIZE@0xba5, RTN_C002@0x24 and 30 more scripts. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x17` | save_countries | high | investigation | SAVE: the player's country, for each slot. Kept in the shared profile. Set by AFFAIR@0x38f, SAVE@0x7ee; read by AFFAIR@0x39b, SAVE@0x7fa. |
| `0x85` | save_weeks | high | investigation | SAVE: the week; -1 for one in the opening scenes, for each slot. Kept in the shared profile. Set by AFFAIR@0x3ac, SAVE@0x80b; read by AFFAIR@0x3c9, SAVE@0x828. |
| `0xf3` | save_frames | high | investigation | SAVE: the frame of the week, for each slot. Kept in the shared profile. Set by AFFAIR@0x3d3, SAVE@0x832; read by AFFAIR@0x3df, SAVE@0x83e. |
| `0x161` | save_incomes | high | investigation | SAVE: country_income, for each slot. Kept in the shared profile. Set by AFFAIR@0x3e9, SAVE@0x848; read by AFFAIR@0x3fc, SAVE@0x85b. |
| `0x1cf` | save_controls | high | investigation | SAVE: country_control, for each slot. Kept in the shared profile. Set by AFFAIR@0x406, SAVE@0x865; read by AFFAIR@0x419, SAVE@0x878. |
| `0x23d` | save_map_counts | high | investigation | SAVE: country_map_count, for each slot. Kept in the shared profile. Set by AFFAIR@0x423, SAVE@0x882; read by AFFAIR@0x436, SAVE@0x895. |
| `0x2ab` | save_populations | high | investigation | SAVE: country_population, for each slot. Kept in the shared profile. Set by AFFAIR@0x440, SAVE@0x89f; read by AFFAIR@0x453, SAVE@0x8b2. |
| `0x319` | save_strengths | high | investigation | SAVE: country_strength, for each slot. Kept in the shared profile. Set by AFFAIR@0x45d, SAVE@0x8bc; read by AFFAIR@0x470, SAVE@0x8cf. |
| `0x387` | save_magics | high | investigation | SAVE: country_magic, for each slot. Kept in the shared profile. Set by AFFAIR@0x47a, SAVE@0x8d9; read by AFFAIR@0x48d, SAVE@0x8ec. |
| `0x3f5` | save_vitalities | high | investigation | SAVE: the first heroine's vitality; -1 when it is not shown, for each slot. Kept in the shared profile. Set by AFFAIR@0x4a5, SAVE@0x904; read by AFFAIR@0x4c2, SAVE@0x921. |
| `0x463` | save_icons | high | investigation | SAVE: the icon chosen for it, for each slot. Kept in the shared profile. Set by SAVE@0x96d; read by SAVE@0x979. |
| `0x9a1` | scene_queue | high | investigation | The scene sections SCJUMP picked, in the order they will be shown. CHECKADV takes the next one. Set by CHECKADV@0xc0, EXSC002@0x4092, EXSC012@0x4d03, EXSC013@0x405d and 4 more scripts; read by CHECKADV@0x9d. |
| `0xdac` | map_types | high | investigation | AMINIT: the kind of each place. 1 to 28 are bases, 31 to 65 points in the field where a legion can stand; 0 is none. Set by AMINIT@0x5, ADDPOP@0x2bf, RTN_C011@0xa0, RTN_C015@0x166; read by ADDPOP@0x2f5, ALLMAP@0x319a, BTL@0x1d2, BUILD@0x831 and 13 more scripts. Values: 1 本拠, 2 街, 3 砦, 4 空, 5 海, 6 草原, 7 森, 8 山岳, 9 荒野. |
| `0xdf2` | map_owners | high | investigation | The country that holds each base. MPINIT sets it, and the levels and the rest of a base, for a new play. Set by MPINIT@0x0, ALLMAP@0x2fe7, BTL@0x9aa, BUILD@0x311 and 1 more script; read by ALLMAP@0x3098, CALCMAPDATA@0x279, ADDMAPLV@0x84, ADDPOP@0xdd and 37 more scripts. |
| `0xe38` | map_levels | high | investigation | The base's level, 1 to 9. Set by MPINIT@0x5, ADDMAPLV@0x338, BUILDEN@0x1c6, BUILDSUB@0x4ea; read by ADDMAPLV@0x1f4, ALLMAP@0x4215, BTL@0x29b, BUILD@0xcdb and 17 more scripts. |
| `0xe7e` | map_populations | high | investigation | The people who live there. Set by MPINIT@0xa, ADDPOP@0x579; read by ADDPOP@0x31b, ALLMAP@0x4232, BUILD@0xc65, BUILDSUB@0x802 and 3 more scripts. |
| `0xec4` | map_evasions | high | investigation | What a base adds to its defenders' chance not to be hit, times ten. Set by MPINIT@0xf, ADDMAPLV@0x25f, BUILDEN@0xed, BUILDSUB@0x512; read by ADDMAPLV@0x266, ALLMAP@0x428a, BUILD@0xcef, BUILDEN@0xf4 and 3 more scripts. |
| `0xf0a` | map_defenses | high | investigation | What it adds to their defence, times ten. Set by MPINIT@0x14, ADDMAPLV@0x290, BUILDEN@0x11e, BUILDSUB@0x53a; read by ADDMAPLV@0x297, ALLMAP@0x4266, BUILD@0xd0a, BUILDEN@0x125 and 3 more scripts. |
| `0xf50` | map_recoveries | low | investigation | A value that grows with the level (map_recovery_steps), times ten. Only the building of a base reads it: nothing in the rules does. Set by ADDMAPLV@0x2c1, BUILDEN@0x14f, BUILDSUB@0x562; read by ADDMAPLV@0x2c8, BUILDEN@0x156, BUILDSUB@0x42e. |
| `0xf96` | map_income_bases | high | investigation | The income a base gives without its people. Set by MPINIT@0x19, ADDMAPLV@0x2f2, BUILDEN@0x180, BUILDSUB@0x58a; read by ADDMAPLV@0x2f9, BUILDEN@0x187, BUILDSUB@0x43a, CALCMAPDATA@0xde. |
| `0xfdc` | map_controls | high | investigation | What it adds to its country's control, times ten. Set by MPINIT@0x1e, ADDMAPLV@0x323, BUILDEN@0x1b1, BUILDSUB@0x5b2; read by ADDMAPLV@0x32a, BUILD@0xcac, BUILDEN@0x1b8, BUILDSUB@0x446 and 1 more script. |
| `0x1068` | map_incomes | high | investigation | What it brings in a week, which CALCMAPDATA works out: map_income_bases + people / 100, at most 9999. A control of 100 before the bonus doubles it; below that the division leaves nothing of the control. Set by CALCMAPDATA@0x101; read by ALLMAP@0x42ae, BUILD@0xc94, BUILDSUB@0x40a, CALCMAPDATA@0x10f and 1 more script. |
| `0x10c9` | break_event_variant_shown | high | investigation | For each break event, which of its six variants were shown in any play. Kept in the shared profile. Set by BREAK@0x5c, CHECKADV@0x241, ENTRY@0xf2 and 1 more script; read by BREAK@0xe7d, CHECKADV@0x261, ENTRY@0x102 and 1 more script. |
| `0x1579` | break_event_shown | med | investigation | 1 for each break event shown in any play. Kept in the shared profile. Set by BREAK@0x35, CHECKADV@0x1dc, ENTRY@0x8f and 1 more script; read by BREAK@0xe4a, CHECKADV@0x1e6, ENTRY@0x9b and 1 more script. |
| `0x1899` | affair_ever | high | investigation | 1 for each affair that came about in this play. Set by GAMESTART@0x76f, AFFAIR@0xf08; read by DECIDEAFFAIR@0x2be, GETPLOTTARGET@0xc83, BTRTN@0x21a, CNRTN@0x1b5 and 2 more scripts. |
| `0x1c81` | affair_forced | high | investigation | 1 for each affair a plot or the countries' relations asked for: it comes about whatever its chance. Set by AFFAIR@0x142, GAMESTART@0x774, PLOT@0x196e, COMMITAFFAIR@0x2e2d and 1 more script; read by DECIDEAFFAIR@0x2b7, PLOT@0x1946, CHECKPLOT@0x2ee, BTRTN@0x24c and 2 more scripts. |
| `0x2069` | affairs_now | high | investigation | The affairs of this week. DECIDEAFFAIR sets them and LIMITAFFAIR leaves one of each group. Set by AFFAIR@0x1d36, DECIDEAFFAIR@0x0, GAMESTART@0x779, LIMITAFFAIR@0x1ce; read by COMMITAFFAIR@0x22, AFSC@0x86f8, AFFAIR@0x537, LIMITAFFAIR@0x1d. Values: 0 It did not come, 1 It came, 2 Its page has to be opened before the week can end, 3 Its page was opened. |
| `0x2451` | affair_countries | med | investigation | For an affair between countries, 1 for each it is about. Set by AFFAIR@0x1d44, GAMESTART@0x78a, DECIDEREL@0x72b; read by AFSC@0x4282c. |
| `0x6aa1` | affair_seen | med | investigation | 1 for each affair met in any play. Kept in the shared profile. Set by AFFAIR@0x214; read by AFFAIR@0x92d. |
| `0x6e89` | affair_money | high | investigation | The money it gave or took, which AFFAIR writes under its text. Set by COMMITAFFAIR@0x0; read by AFFAIR@0x18f7. |
| `0x7271` | affair_items | high | investigation | The item it gave, and how many. Set by COMMITAFFAIR@0xc; read by AFFAIR@0x191d. |
| `0x7a41` | affair_units | high | investigation | The unit it gave, and how many. Set by COMMITAFFAIR@0x18; read by AFFAIR@0x196b. |
| `0x8211` | affairs_last_week | high | investigation | affairs_now of the week before. Set by AFFAIR@0x1d36, GAMESTART@0x77e; read by LIMITAFFAIR@0xc6. |
| `0x85fa` | country_population_last_week | high | investigation | country_population of the week before, for the review of the week. Set by AFFAIR@0x53; read by AFFAIR@0x1449. |
| `0x860c` | country_income_last_week | high | investigation | country_income of the week before. Set by AFFAIR@0x5a; read by AFFAIR@0x14b1, COMMITAFFAIR@0x3f8d, SETTLEMENT@0x6e. |
| `0x861e` | country_control_last_week | high | investigation | country_control of the week before. Set by AFFAIR@0x61; read by AFFAIR@0x1379. |
| `0x8630` | country_money_last_week | high | investigation | country_money of the week before. Set by AFFAIR@0x68; read by AFFAIR@0x1519. |
| `0x8644` | country_frames_left | high | investigation | How many frames a country has to wait until it can act again: ALLMAP takes one off in each frame, and a command adds what it takes. 9999 for a country that never acts. Set by ALLMAP@0x1c35, GAMESTART@0x7d9, BREAK@0x2164, COMMITAFFAIR@0x3180 and 6 more scripts; read by BREAK@0x2164, COMMITAFFAIR@0x3180, AFFAIR@0x1a1, ALLMAP@0x101f and 7 more scripts. |
| `0x8656` | country_order | med | investigation | The order in which the countries act within a frame. Set by ALLMAP@0x1c35, GAMESTART@0x7de; read by ALLMAP@0x10ca. |
| `0x8668` | country_friendship | high | investigation | What a country thinks of another, 0 to 100. Set by GAMESTART@0x7f4, CNINIT@0x0, COMMITAFFAIR@0x402d, AFSC@0x3f649 and 19 more scripts; read by COMMITAFFAIR@0x402d, EDITOR@0x6b4, AFSC@0x3f63e, BUILD@0xe0e and 23 more scripts. |
| `0x87ac` | country_relations | high | investigation | What the second country is to the first: 2 says that it is the first's subject, 6 that it is the one the first is subject to. Set by GAMESTART@0x800, CNINIT@0x46, ADDCN@0x1b, ADDUNIT@0x35 and 20 more scripts; read by AFSC@0x45903, SCJUMP@0x9aac, DECIDEREL@0x57b, GETPLOTTARGET@0xb30 and 56 more scripts. Values: 0 滅亡, 1 自国, 2 隷属, 3 同盟, 4 中立, 5 敵対, 6 本国. |
| `0x88f0` | country_friendship_drift | high | investigation | How country_friendship drifts in a week (DECIDEREL): by this much, one less from 70 on, one more below 30. -2 stands for 4 less from 70 on and nothing below. Set by GAMESTART@0x80c, CNINIT@0x8c, INIT@0xd2; read by DECIDEREL@0x48, INIT@0xc7. |
| `0x8a34` | country_units | high | investigation | How many of each unit a country holds in reserve. Set by GAMESTART@0x81d, ADDUNIT@0x28c, CLASSCHANGE@0x4a5, MILITARY@0x1b4d and 3 more scripts; read by ADDMORALE@0x11c, ADDUNIT@0x25c, CALCCNPO@0xe4, CLASSCHANGE@0x409 and 7 more scripts. |
| `0xad5c` | country_unit_morale | high | investigation | Their morale. Set by GAMESTART@0x829, ADDMORALE@0x139, ADDUNIT@0x27c, CALCCNPO@0x12f and 4 more scripts; read by ADDMORALE@0x12e, ADDUNIT@0x2d6, CLASSCHANGE@0x440, GAMECLEAR@0x3bc6 and 5 more scripts. |
| `0xd084` | country_done | high | investigation | Bit 0: the country does nothing more this week (RTN_C001). Set by GAMESTART@0x7e3, AFFAIR@0x195, ALLMAP@0x123a, RTN_C001@0x19; read by ALLMAP@0x1101. |
| `0xd096` | country_money | high | investigation | Its money, at most 9,999,999. Set by AFFAIR@0x68, GAMESTART@0x811, COMMITAFFAIR@0x3fec, AFSC@0x2499a and 10 more scripts; read by COMMITAFFAIR@0x3fec, DECIDEAFFAIR@0x814, AFFAIR@0x1b6d, AFSC@0x244fe and 29 more scripts. |
| `0xd0a8` | country_control | high | investigation | Its control, 0 to 100: a tenth of each of its bases' map_controls, country_control_bonus, and in the story a tenth of the sum of the leader's values 2 to 6 for the player's. Set by AFFAIR@0x61, CALCMAPDATA@0x0, EDITOR@0x628; read by CALCMAPDATA@0x1a0, DECIDEAFFAIR@0x117, ADDUNIT@0x2f3, AFFAIR@0x40d and 15 more scripts. |
| `0xd0ba` | country_control_bonus | high | investigation | What plots added to its control. Set by GAMESTART@0x7e8, EDITOR@0x613, PLOT@0x12d1; read by CALCMAPDATA@0x1d2, EDITOR@0x61a, PLOT@0x12d8. |
| `0xd0cc` | country_population | high | investigation | The people of its bases. Set by AFFAIR@0x53, CALCMAPDATA@0x5; read by AFFAIR@0x447, BUILD@0xd8b, BUILDSUB@0x8a4, CALCMAPDATA@0x73 and 8 more scripts. |
| `0xd0de` | country_income | high | investigation | What its bases bring in a week. Set by AFFAIR@0x5a, CALCMAPDATA@0xa; read by AFFAIR@0x3f0, BUILD@0xdba, BUILDSUB@0xd05, CALCMAPDATA@0x137 and 4 more scripts. |
| `0xd0f0` | country_map_count | high | investigation | How many bases it holds. Set by CALCMAPDATA@0xf; read by DECIDEAFFAIR@0x175, SCJUMP@0xcbc8, AFFAIR@0x42a, BUILD@0xdfa and 4 more scripts. |
| `0xd102` | country_legion_count | high | investigation | How many legions it has. Set by CALCMAPDATA@0x14; read by BUILD@0xde6, BUILDSUB@0x8d3, CALCMAPDATA@0x268, MENU1@0xbb2. |
| `0xd114` | country_leader_unit | med | investigation | The unit that stands for the country. The country falls with it. Set by CLASSCHANGE@0x530, CNINIT@0x22b, GAMESTART@0xab6; read by CALCCNPO@0x1d8, MILITARY@0x2b4e, SHOP@0xb33, BTL@0x2477 and 2 more scripts. |
| `0xd126` | country_magic | high | investigation | Its magic, 0 to 100, which plots cost. A week gives back half its control. Set by AFFAIR@0x6f, GAMESTART@0x82e, BREAK@0x15bf, COMMITAFFAIR@0x7d and 8 more scripts; read by BREAK@0x95c, COMMITAFFAIR@0x7d, EDITOR@0x50e, PLOT@0x1250 and 16 more scripts. |
| `0xd138` | country_unit_strength | med | investigation | The 戦力 a country has in one unit: the hit points of those in its legions, and those in reserve times unit_durabilities (CALCCNPO). Set by CALCCNPO@0x7; read by CALCCNPO@0x16a, ADDUNIT@0x1fe. |
| `0xf460` | country_strength | med | investigation | Its whole 戦力, the sum of country_unit_strength. Set by CALCCNPO@0xc; read by DECIDEREL@0x5c9, GETPLOTTARGET@0xb45, AFFAIR@0x464, CALCCNPO@0x151 and 5 more scripts. |
| `0xf472` | country_items | high | investigation | How many of each item it holds, those its units carry left out. Set by GAMESTART@0x83a, COMMITAFFAIR@0x229d, AFSC@0x203cd, BTL@0x25ac and 12 more scripts; read by COMMITAFFAIR@0x229d, AFSC@0x203cd, BTL@0x25a1, CHECKPLOT@0xb7 and 17 more scripts. |
| `0xfad8` | item_had | high | investigation | 1 for each item the player held once in this play. Set by GAMESTART@0x844, PLOT@0x24f8, COMMITAFFAIR@0x22db, AFSC@0x2040b and 7 more scripts; read by DECIDESUMMON@0xc, GAMECLEAR@0x3c0c. |
| `0xfb33` | key_item_had | high | investigation | 1 for each of the 30 important things the player has (ITINIT's list). Set by COMMITAFFAIR@0x2324, AFSC@0x248b5, SC480@0x23d06, SC340@0x141b1 and 7 more scripts; read by COMMITAFFAIR@0x2329, AFSC@0x248ba, IMMES@0x1f, MENU9@0x474 and 9 more scripts. |
| `0xfb52` | unit_had | high | investigation | 1 for each unit the player had in this play, or could have (DECIDESUMMON). Set by GAMESTART@0x83f, DECIDESUMMON@0x34, ADDUNIT@0x35e, CLASSCHANGE@0x305 and 3 more scripts; read by DECIDESUMMON@0x56, GAMECLEAR@0x3bd4. |
| `0xfd46` | unit_seen | high | investigation | 1 for each unit the player had or could have in any play. Kept in the shared profile. Set by DECIDESUMMON@0x39, ADDUNIT@0x36a, BTL@0xbaa, CLASSCHANGE@0x311 and 3 more scripts; read by DECIDESUMMON@0x3e, ADDUNIT@0x376, BTL@0xbb6, CLASSCHANGE@0x31d and 2 more scripts. |
| `0xff3a` | break_event_known | med | investigation | 1 for each break event that could be chosen once in any play, so that MENU10 lists it. Kept in the shared profile. Set by BREAK@0x19f7, MENU10@0x1d; read by MENU10@0xa26. |
| `0x10003` | country_plot_uses | high | investigation | How often a country used each plot. Set by GAMESTART@0x796, PLOT@0x2b; read by LIST@0x96, PLOT@0x20. |
| `0x10710` | player_proposal | med | investigation | What the player proposed to a country, which DECIDEREL answers when the week ends; 0 for nothing. Set by AFFAIR@0x153, GAMESTART@0x79b, PLOT@0xe1e; read by DECIDEREL@0x28e, GETPLOTTARGET@0x9dc. |
| `0x10722` | country_known | high | investigation | 1 once the player can look into the country. Set by AFFAIR@0x158, GAMESTART@0x7a0, PLOT@0x23a; read by GETPLOTTARGET@0x505, MENU1@0xae8, MENU2@0x97a, MILITARY@0x270a and 1 more script. |
| `0x1074f` | legion_generals | high | investigation | Which slot holds the legion's general (大将). A country's ten legions are (country - 1) x 10 + 1 and the nine after it; 171 to 290 guard the labyrinths. Set by GAMESTART@0x849, CALCBTL@0x12d, MILITARY@0x1d31, ORGANIZE@0xc07 and 1 more script; read by PLOT@0x1255, PLOTMES@0x69e9, PLOTMESEX@0x6397, PLOTSELECT@0x2280 and 14 more scripts. |
| `0x1087b` | legion_units | high | investigation | The unit in each of the four slots, 0 for none. Set by GAMESTART@0x8b6, BTL@0x44f2, CALCBTL@0x156, CLASSCHANGE@0x390 and 4 more scripts; read by ADDMORALE@0x75, ALLMAP@0x1c1, BTL@0x96, CALCBTL@0xa71 and 47 more scripts. |
| `0x10d2b` | legion_unit_people | high | investigation | The people of each unit left: what its HP comes to, by its durability. Set by GAMESTART@0x8c2, BTL@0xa6, CALCBTL@0x176, CLASSCHANGE@0x4e0 and 6 more scripts; read by ALLMAP@0x1d8, BTL@0xbd, CLASSCHANGE@0x3d0, GAMECLEAR@0x39e7 and 9 more scripts. |
| `0x1168b` | legion_unit_items | high | investigation | The item each unit carries. Set by GAMESTART@0x8ce, MILITARY@0x1226, ORGANIZE@0xe10, REMOVEUNIT@0x197 and 5 more scripts; read by BTL@0xc94, CALCBTL@0x1a8, CALCDMG@0xa8, CHECKPLOT@0x1ba and 35 more scripts. |
| `0x11b3b` | legion_unit_morale | high | investigation | Its morale, 0 to 100, which adds to its hits and attacks. Set by GAMESTART@0x8da, ADDMORALE@0x92, BTL@0x222a, CALCBTL@0x58b and 7 more scripts; read by ADDMORALE@0x87, BTL@0xb36, CALCBTL@0x572, CALCDMG@0x1e08 and 13 more scripts. |
| `0x11feb` | legion_unit_hp | high | investigation | Its hit points: people x durability when it is whole. Set by GAMESTART@0x8e6, ALLMAP@0x1e3, BTL@0xec, CALCBTL@0xa51 and 24 more scripts; read by BTL@0xaf4, CALCBTL@0x1c3, CALCCNPO@0x87, GAMECLEAR@0x3a11 and 19 more scripts. |
| `0x1249b` | legion_unit_max_hp | high | investigation | Its hit points when it is whole. Set by GAMESTART@0x8f2, BTL@0xc8, CALCBTL@0x1de, CLASSCHANGE@0x3b0 and 4 more scripts; read by BTL@0xe1, GAMECLEAR@0x3a1f, MENU2@0xa97, MILITARY@0x2151 and 23 more scripts. |
| `0x1294b` | legion_unit_plots | high | investigation | The plot the unit carries out, 100 added once it is done; 0 for none. Set by AFFAIR@0x14e, GAMESTART@0x8fe, BTL@0x1a0a, PLOT@0x1a4 and 1 more script; read by ALLMAP@0x2ce4, BTL@0x196c, CHECKPLOT@0x18a, GETPLOTTARGET@0x147 and 3 more scripts. |
| `0x12dfb` | legion_unit_counts | high | investigation | How many units the legion has. Set by GAMESTART@0x84e, BTL@0x4d, MILITARY@0x1cef, ORGANIZE@0xc1a and 2 more scripts; read by GAMECLEAR@0x3af8, MENU2@0xada, MILITARY@0x1d97, REMOVEUNIT@0x1ee and 4 more scripts. |
| `0x12f27` | legion_unit_slots | high | investigation | How many units the legion can have: one, and what its general and the general's item can lead (unit_commands, item_commands), at most 4. Set by GAMESTART@0x853, BTL@0x48, CLASSCHANGE@0x361, MILITARY@0x1294 and 3 more scripts; read by CLASSCHANGE@0x36f, GAMECLEAR@0x3b02, MENU2@0xb13, MILITARY@0x12a2 and 7 more scripts. |
| `0x13053` | legion_states | high | investigation | Bits; 0 for a legion that is not there. Plots 8, 9 and 30 move or take a legion (4), and 30 makes one of another country fight for the player (8). One on guard (16, RTN_M001) stays until the week ends. Set by GAMESTART@0x858, ADDCN@0x192, AFFAIR@0x1e2, ALLMAP@0x1a62 and 28 more scripts; read by GETPLOTTARGET@0x912, ADDCN@0x126, ADDMORALE@0x27, ALLMAP@0xba and 55 more scripts. Values: 1 It is there, waiting (待機中), 2 On the move (移動中), 4 On a plot (任務中), for a frame, 8 It fights for the player (強制軍), 16 On guard. |
| `0x1317f` | legion_x | high | investigation | Where it stands on the map: x. Set by GAMESTART@0x85d, ADDCN@0x1d7, ALLMAP@0x1f8d, GAMECLEAR@0x3ab0 and 4 more scripts; read by ALLMAP@0xcda, ALLMAPMV@0x11, DRAWMAP@0x281, GAMECLEAR@0x3b0c and 2 more scripts. |
| `0x132ab` | legion_y | high | investigation | The same: y. Set by GAMESTART@0x862, ADDCN@0x1f1, ALLMAP@0x1fa0, GAMECLEAR@0x3aca and 4 more scripts; read by ALLMAP@0xd19, ALLMAPMV@0x1f, DRAWMAP@0x296, GAMECLEAR@0x3b16 and 2 more scripts. |
| `0x133d7` | legion_countries | high | investigation | Its country. Set by GAMESTART@0x867, BTL@0x3e, MILITARY@0x1c6a, ORGANIZE@0xbfb and 3 more scripts; read by ADDCN@0x134, ADDMORALE@0x3c, ALLMAP@0x103, BTL@0x119 and 39 more scripts. |
| `0x13503` | legion_frames_gone | high | investigation | How many frames ago it left legion_places; 0 while it stands. It arrives once this reaches legion_frames_per_step. Set by GAMESTART@0x86c, ADDCN@0x186, ALLMAP@0xf85, GAMECLEAR@0x3a5f and 2 more scripts; read by ALLMAP@0xcf, CHECKZOC@0x7a, GAMECLEAR@0x3b2a, SEARCHMINPATH@0x4fc. |
| `0x1362f` | legion_next_places | high | investigation | The next place on its way; the same as legion_places while it stands. Set by GAMESTART@0x871, ADDCN@0x19e, ALLMAP@0x1a29, GAMECLEAR@0x3a77 and 9 more scripts; read by ALLMAP@0x65b, BUILD@0x39a, BUILDSUB@0x2ff, CHECKMV@0x11 and 12 more scripts. |
| `0x1375b` | legion_places | high | investigation | The place it is at, or left last. Set by GAMESTART@0x876, ADDCN@0x1b1, ALLMAP@0x23a7, GAMECLEAR@0x3a8a and 13 more scripts; read by ALLMAP@0xeb, GAMECLEAR@0x3b3e, MILITARY@0x47ee, PLOT@0x2db5 and 22 more scripts. |
| `0x13887` | legion_goals | high | investigation | The place its march goes to. Set by GAMESTART@0x87b, ADDCN@0x1c4, ALLMAP@0x1fbf, CHECKMV@0xcb and 6 more scripts; read by GAMECLEAR@0x3b48, MILITARY@0x47b9, SETORDER@0x892. |
| `0x139b3` | legion_paths | high | investigation | Its way, place by place. Set by GAMESTART@0x8aa, CHECKMV@0xe5, SEARCHMINPATH@0x4c6; read by ADDCN@0x165, ALLMAP@0x1a35, CHECKMV@0x62, GAMECLEAR@0x3a3e and 4 more scripts. |
| `0x1aee3` | legion_path_steps | high | investigation | How far it is along its way. Set by GAMESTART@0x880, ADDCN@0x17a, ALLMAP@0x1a4a, GAMECLEAR@0x3a53 and 2 more scripts; read by ALLMAP@0x2374, CHECKMV@0x48, GAMECLEAR@0x3b52. |
| `0x1b00f` | legion_march_routines | high | investigation | The routine it moves by, for a legion the player does not lead. Set by GAMESTART@0x885, ORGANIZE@0xf33, REMOVELEG@0xc2, RTN_C051@0x1f2 and 3 more scripts; read by GAMECLEAR@0x3b5c, MVRTN@0x7d, ORGANIZE@0xf1e. |
| `0x1b13b` | legion_battle_routines | high | investigation | The routine it fights by. Set by GAMESTART@0x88a, ORGANIZE@0xf5b, REMOVELEG@0xce, RTN_C051@0x21b and 3 more scripts; read by BTRTN@0xad, GAMECLEAR@0x3b66, ORGANIZE@0xf46. |
| `0x1b267` | legion_frames_per_step | high | investigation | How many frames it takes from one place to the next: 100 less the speed of its slowest unit, 50 to 100. Set by GAMESTART@0x88f, MILITARY@0x2ee2, ORGANIZE@0xf12, REMOVELEG@0xda and 1 more script; read by ALLMAP@0x1f43, CHECKZOC@0x88, GAMECLEAR@0x3b70, SEARCHMINPATH@0x5ad. |
| `0x1b393` | legion_templates | high | investigation | The template it was made of. Set by GAMESTART@0x894, ORGANIZE@0xbef, REMOVELEG@0xe6; read by GAMECLEAR@0x3b7a, GETPLOTTARGET@0x88c, ORGANIZE@0x6f. |
| `0x1b4bf` | legion_beaten | med | investigation | 1 for a legion that lost a battle in this frame: its other battles of the frame are dropped. Set by ALLMAP@0x174, GAMESTART@0x899, REMOVELEG@0xf2; read by ALLMAP@0x2bf6. |
| `0x1b5eb` | legion_known | high | investigation | 1 once the player can look into it. Set by GAMESTART@0x89e, BTL@0x237, PLOT@0x1f72, PLOTSELECTSUB1@0x600 and 1 more script; read by MENU2@0x981, MILITARY@0x2711, PLOTSELECTSUB1@0xd80. |
| `0x1b717` | legion_wait | high | investigation | How many frames its routine stands still. Set by ALLMAP@0xf6d, RTN_M002@0x20, RTN_M003@0x3f, RTN_M017@0x1ca; read by ALLMAP@0xf74. |
| `0x1bb69` | character_seen | high | investigation | 1 for each character of the dictionary met in a scene, in any play. Set by AFSC@0x45cf3, MENU6@0x1d, SC480@0x23df2, SC040@0x2913a and 23 more scripts; read by AFSC@0x45cf6, CHMES@0x1f, MENU6@0x4b6, SC480@0x23df5 and 24 more scripts. |
| `0x1bbcd` | term_seen | high | investigation | 1 for each term of the dictionary met in a scene, in any play. Set by AFSC@0x45d0f, MENU12@0x1d, SC480@0x23e0e, SC040@0x29156 and 23 more scripts; read by AFSC@0x45d12, MENU12@0x475, TERMMES@0x1f, SC480@0x23e11 and 24 more scripts. |
| `0x1bc32` | start_option_bought | med | investigation | Whether the option of GAMESTART was bought. Kept in the shared profile. Set by GAMESTART@0x688; read by GAMESTART@0x75c. |
| `0x1bc51` | start_option_on | med | investigation | Whether each option is on in this play (its cell is the option's number less one). The fifth makes the wind stronger. Read by ALLMAP@0x1186, BTL@0x3eb, GAMESTART@0xe48, CALCDMG@0x202d. |
| `0x1bc6e` | start_money | high | investigation | CNINIT: its money at the start. The others get a half of it, all, four times or a hundred times as much by the difficulty (GAMESTART). Set by CNINIT@0xd2; read by GAMESTART@0xead. |
| `0x1bc80` | start_items | high | investigation | Its items at the start. Set by CNINIT@0xd7; read by GAMESTART@0xf76. |
| `0x1bd34` | start_legions | high | investigation | Its legions at the start, as templates. Set by CNINIT@0x12c; read by ADDCN@0x243, GAMESTART@0x104f. |
| `0x1bde8` | start_units | high | investigation | Its units in reserve at the start; the others get the first 1, 5, 8 or 10 by the difficulty (GAMESTART). Set by CNINIT@0x181; read by GAMESTART@0x10c0. |
| `0x1be9c` | start_unit_counts | high | investigation | How many of each. Set by CNINIT@0x186; read by GAMESTART@0x10e7. |
| `0x1bf52` | battles | high | investigation | The battles of this frame: the legion that attacks and the one that defends. Set by ALLMAP@0x2d91, GAMESTART@0x928, PLOT@0x2e38, TUTORIAL@0x165a and 1 more script; read by ALLMAP@0x28b3, BTL@0x102, PLOT@0x2ee0, RTN_B017@0x7a. |
| `0x20d72` | battle_kinds | med | investigation | What kind each is. Set by ALLMAP@0x2d9b, GAMESTART@0x932, PLOT@0x2e47, TUTORIAL@0x1664 and 2 more scripts; read by ALLMAP@0x2b27, BTL@0x19d. Values: 0 on a road, 1 an attack on a base, 2 enemies who meet at a base, 3 a plot's unit that was found out, 4 a labyrinth's guard, 5 a plot that is an attack. |
| `0x23482` | battle_places | high | investigation | Where it is fought: a place, or a road's number and 100. Set by ALLMAP@0x2d96, GAMESTART@0x92d, PLOT@0x2e42, TUTORIAL@0x1669 and 1 more script; read by ALLMAP@0x2b59, BTL@0x1a9, CALCBTL@0x22ce. |
| `0x25b92` | map_guard_fights | med | investigation | 1 for a base whose own guard already has a battle in this frame. Set by ALLMAP@0x16f, GAMESTART@0x7a5; read by ALLMAP@0x2407. |
| `0x25bd8` | country_magic_last_week | high | investigation | country_magic of the week before. Set by AFFAIR@0x6f; read by AFFAIR@0x13e1. |
| `0x25bfe` | save_difficulties | high | investigation | SAVE: the difficulty of the play, for each slot. Kept in the shared profile. Set by AFFAIR@0x4cc, SAVE@0x92b; read by AFFAIR@0x4d8, SAVE@0x937. |
| `0x25c6c` | save_winds | high | investigation | SAVE: the wind of the week, for each slot. Kept in the shared profile. Set by AFFAIR@0x4e2, SAVE@0x941; read by AFFAIR@0x4ee, SAVE@0x94d. |
| `0x25cdf` | affair_places | high | investigation | The place it is about, which AFFAIR names. Set by COMMITAFFAIR@0x1d; read by AFFAIR@0x19b9. |
| `0x260c7` | affair_effects | high | investigation | How strong its effect is, which AFFAIR writes. Set by COMMITAFFAIR@0x319a; read by AFFAIR@0x19df. |
| `0x264f5` | unit_joined_or_left | med | investigation | For each unit, 1 when it joined with this week's affairs, -1 when it left (DECIDESUMMON). Set by AFFAIR@0x99; read by AFSC@0x89fd6. |
| `0x266e9` | item_seen | high | investigation | 1 for each item held in any play. Kept in the shared profile. Set by PLOT@0x24fd, COMMITAFFAIR@0x22e0, AFSC@0x20410, ALLMAP@0x46de and 7 more scripts; read by PLOT@0x2502, COMMITAFFAIR@0x22e5, AFSC@0x20415, ALLMAP@0x46a4 and 5 more scripts. |
| `0x26751` | plot_choices_before | med | investigation | The player's last choices for each plot, at which PLOTSELECT begins. Set by GAMESTART@0x7b1, PLOTSELECT@0xf16; read by PLOTSELECT@0x8e4. |
| `0x26a73` | save_start_kinds | high | investigation | SAVE: the start_kind of the play, for each slot. Kept in the shared profile. Set by AFFAIR@0x4f8, SAVE@0x957; read by AFFAIR@0x504, SAVE@0x963. |
| `0x26aeb` | choice_values | med | investigation | The value each line answers with. Set by AFSC@0x31c6, BREAK@0x49e, BTL@0x13d1, EXSC001@0x31c6 and 254 more scripts; read by BUNKI@0x7ad. |
| `0x28ace` | map_neighbors | high | investigation | MPINIT2: the places a road leads to; 0 ends the list. Set by MPINIT2@0x0, SEARCHMINPATH@0x239; read by SEARCHLEG@0xdc, SEARCHMINPATH@0x1bd. |
| `0x28cfe` | map_roads | high | investigation | The road from one place to another, 0 for none, below 0 when it is walked against the order of its points. Set by MPINIT2@0x13b; read by ALLMAP@0x1fea, MPINIT2@0x1a09, PLOT@0x376f, SEARCHMINPATH@0x1e6. |
| `0x2a022` | road_points_x | high | investigation | The points each road runs through: x. Set by MPINIT2@0x593; read by ALLMAP@0x2076, MPINIT2@0x1b17. |
| `0x2a982` | road_points_y | high | investigation | The same: y. Set by MPINIT2@0x5a3; read by ALLMAP@0x2086, MPINIT2@0x1b42. |
| `0x2b2e2` | road_point_counts | high | investigation | How many points the road has. MPINIT2 counts them. Set by MPINIT2@0x58c; read by MPINIT2@0x58c, ALLMAP@0x1fff. |
| `0x2b332` | road_part_lengths | high | investigation | The length of each part between two points, which MPINIT2 works out. Set by MPINIT2@0x1b87; read by ALLMAP@0x210c. |
| `0x2bc92` | road_part_ends | high | investigation | How far along the road each part ends. Set by MPINIT2@0x1b97; read by ALLMAP@0x2020. |
| `0x2c5f2` | road_kinds | high | investigation | Who can take the road: 0 any legion, 1 only one whose units all fly (SEARCHMINPATH). Set by MPINIT2@0x4bf; read by SEARCHMINPATH@0x20b. |
| `0x2c642` | road_battle_pictures | high | investigation | The picture behind a battle on the road. Set by AMINIT@0x677; read by BTL@0x2974. |
| `0x2c692` | road_types | high | investigation | AMINIT: its kind of ground, counted as map_types counts it. Set by AMINIT@0x672; read by BTL@0x1b7, CALCDMG@0x249, RTN_B017@0xb5. |
| `0x2c6e2` | map_x | high | investigation | MPINIT2: where the place lies on the map: x. Set by ALLMAP@0xc8b, MPINIT2@0x50a; read by ADDCN@0x1e5, ALLMAP@0x1f94, ALLMAPMV@0x37, DRAWMAP@0x141 and 6 more scripts. |
| `0x2c728` | map_y | high | investigation | Where it lies: y. Set by ALLMAP@0xc8b, MPINIT2@0x50f; read by ADDCN@0x1ff, ALLMAP@0x1fa7, ALLMAPMV@0x45, DRAWMAP@0x156 and 6 more scripts. |
| `0x2c76e` | map_battle_pictures | high | investigation | The picture behind a battle there. Set by AMINIT@0x23; read by BTL@0x2983. |
| `0x2c7b4` | map_population_growths | high | investigation | AMINIT: how many people a level adds each week, for each base. Set by AMINIT@0xa; read by SETTLEMENT@0x1d. |
| `0x2c7fa` | map_evasion_steps | high | investigation | AMINIT: what a level adds to map_evasions, for each base. Set by AMINIT@0xf; read by ADDMAPLV@0x251, BUILDEN@0xdf, BUILDSUB@0x4fd. |
| `0x2c840` | map_defense_steps | high | investigation | AMINIT: what a level adds to map_defenses, for each base. Set by AMINIT@0x14; read by ADDMAPLV@0x282, BUILDEN@0x110, BUILDSUB@0x525. |
| `0x2c886` | map_recovery_steps | high | investigation | AMINIT: what a level adds to map_recoveries, for each base. Read by ADDMAPLV@0x2b3, BUILDEN@0x141, BUILDSUB@0x54d. |
| `0x2c8cc` | map_income_steps | high | investigation | AMINIT: what a level adds to map_income_bases, for each base. Set by AMINIT@0x19; read by ADDMAPLV@0x2e4, BUILDEN@0x172, BUILDSUB@0x575. |
| `0x2c912` | map_control_steps | high | investigation | AMINIT: what a level adds to map_controls, for each base. Set by AMINIT@0x1e; read by ADDMAPLV@0x315, BUILDEN@0x1a3, BUILDSUB@0x59d. |
| `0x2c958` | break_event_present | high | investigation | BRINIT2's break events: 1 for an entry in use. Set by BRINIT2@0x0, BREAK@0x20; read by BREAK@0x1678, ENTRY@0x24, MENU10@0x551 and 1 more script. |
| `0x2ca20` | break_event_scripts | high | investigation | The id of the script with its scene. Set by BRINIT2@0x5; read by CHECKADV@0x1b6, ENTRY@0x32 and 1 more script. |
| `0x2cae8` | break_event_levels | high | investigation | Its level. Set by BRINIT2@0x14; read by BREAK@0xfe7, MENU10@0xad5 and 1 more script. |
| `0x2cbb0` | break_event_goes_on | high | investigation | 1 lets another event be chosen after it in the same break. Set by BRINIT2@0xad; read by BREAK@0x1027, MENU10@0xae9. |
| `0x2cc78` | break_event_frames | high | investigation | How many frames of the week it takes. Set by BRINIT2@0x19; read by BREAK@0x10b9, MENU10@0xb3d. |
| `0x2ce08` | break_event_vitality_first | high | investigation | What it adds to the first heroine's vitality, below 0 for a cost. The event is offered only while the sum stays at 0 or more. Set by BRINIT2@0x1e; read by BREAK@0x1167, MENU10@0xbc0. |
| `0x2ced0` | break_event_vitality_second | high | investigation | The same for the second heroine. Set by BRINIT2@0x25; read by BREAK@0x10cd, MENU10@0xb51. |
| `0x2cf98` | break_event_magic | high | investigation | The same for the country's magic. Set by BRINIT2@0x2c; read by BREAK@0x11a1, MENU10@0xc2f. |
| `0x2d060` | break_event_time_value | med | investigation | Which of the seven values, counted from 1, changes the frames it takes and what it gives; 0 for none. Set by BRINIT2@0xbe, BREAK@0x1ba7; read by BREAK@0x1b76. |
| `0x2d128` | break_event_value_minimums | high | investigation | The least each of the seven values has to be. Set by BRINIT2@0x3f; read by BREAK@0x174f. |
| `0x2d6a0` | break_event_value_maximums | high | investigation | The most each may be; 0 for no limit. Set by BRINIT2@0x44, BREAK@0x178d; read by BREAK@0x1774. |
| `0x2dc18` | break_event_value_changes | high | investigation | What it adds to each. Set by BRINIT2@0x31, BREAK@0x12ee; read by MENU10@0xc9e. |
| `0x2e190` | break_event_flags_set | high | investigation | The flags it sets: below 1000 a story flag, from 1000 on a break flag (its number and 1000). A 0 ends the list. Set by BRINIT2@0x7b, BREAK@0x1da5; read by BREAK@0x1d6a, SETBREAKFLAG@0x22. |
| `0x2e960` | break_event_flags_needed | high | investigation | Flags that have to be set for it, counted the same way; 0 for none. Set by BRINIT2@0x35d; read by BREAK@0x17d2. |
| `0x2ebb8` | break_event_flags_excluded | high | investigation | Flags that rule it out. Set by BRINIT2@0x4e; read by BREAK@0x183c. |
| `0x2ee10` | break_event_states | high | investigation | What it asks of the story flags 900 and 901. Set by BRINIT2@0x58; read by BREAK@0x1979. Values: 0 nothing, 1 the flag has to be set, 2 it must not be. |
| `0x2efa0` | break_event_allowed_with | high | investigation | Whether it may be chosen while the break flags 90 to 95 are set, one cell for each: 0 rules it out. Set by BRINIT2@0x5d; read by BREAK@0x191a. |
| `0x2f450` | break_event_tally_adds_first | high | investigation | What it adds to break_event_tally_first (ENTRY). Set by BRINIT2@0x8a; read by ENTRY@0x75. |
| `0x2f518` | break_event_tally_adds_second | high | investigation | What it adds to break_event_tally_second (ENTRY). Set by BRINIT2@0x1665; read by ENTRY@0x62. |
| `0x2f5e0` | break_event_in_extra_3 | high | investigation | 1 for an event the third extra play offers too. Set by BRINIT2@0x8f; read by BREAK@0x16ae. |
| `0x2f6a8` | break_event_gallery_pictures | med | investigation | The picture of each variant in the gallery. Set by BRINIT2@0x6c; read by HMODE@0xe79. |
| `0x2fb58` | break_event_variants | high | investigation | 1 for each variant its scene has. Set by BRINIT2@0x4d8 and 1 more script; read by BREAK@0xe6b, CHECKADV@0x24f and 1 more script. |
| `0x30008` | break_look_pictures | high | investigation | COINIT2's looks of the screen BREAK: the main picture. The first look whose conditions hold is shown. Set by COINIT2@0x0; read by BREAK@0x2097. |
| `0x30026` | break_look_parts | high | investigation | Two pictures laid over it. Set by COINIT2@0x41, BREAK@0x20c1; read by BREAK@0x20aa. |
| `0x30062` | break_look_kinds | high | investigation | Which of the five states of the screen the look is for, 0 to 4; -1 for none. Set by COINIT2@0x5; read by BREAK@0x1e8b. |
| `0x30080` | break_look_special | med | investigation | 1 for a look that needs one more state. Read by BREAK@0x1f74. |
| `0x3009e` | break_look_flags_needed | high | investigation | Flags it needs, counted as break_event_flags_set counts them. Set by COINIT2@0xa; read by BREAK@0x1fb9. |
| `0x300f8` | break_look_flags_excluded | high | investigation | Flags that rule it out. Set by COINIT2@0x82; read by BREAK@0x2023. |
| `0x30152` | affair_groups | high | investigation | AFINIT: of the affairs of one group only one comes about in a week; 0 for an affair on its own. Set by AFINIT@0x5, LIMITAFFAIR@0x66; read by LIMITAFFAIR@0x24. |
| `0x3053a` | affair_must_open | med | investigation | Whether the affair's page has to be opened before the week can end. Set by AFINIT@0x23a; read by LIMITAFFAIR@0x281. Values: 0 no, 1 each time, 2 only the first time in a play. |
| `0x30922` | affair_stay_chances | med | investigation | The chance that it goes on when it was there the week before. Set by AFINIT@0xa; read by LIMITAFFAIR@0xdb. |
| `0x30d0a` | affair_weights | high | investigation | How it weighs in the draw among its group. Set by AFINIT@0xf, LIMITAFFAIR@0x10a. |
| `0x310f5` | country_capital | high | investigation | CNINIT2: its 本拠. A country falls when this is taken. Set by INIT2@0x1c0, RTN_C015@0xc5, RTN_C016@0xc5, RTN_C017@0xc5 and 3 more scripts; read by ADDCN@0x1a5, ALLMAP@0x266c, BTL@0x2469, BUILD@0x298 and 14 more scripts. |
| `0x31108` | item_commands | high | investigation | ITINIT: how many more units its bearer can lead (配属). Set by ITINIT@0x24a; read by CLASSCHANGE@0x353, MENU3@0xb55, MILITARY@0x1025, ORGANIZE@0x62e and 3 more scripts. |
| `0x31234` | item_speeds | high | investigation | What it adds to the unit's speed. Set by ITINIT@0x5; read by CALCBTL@0x305, MENU3@0xd80, MILITARY@0x2ea4, ORGANIZE@0xed4 and 4 more scripts. |
| `0x31298` | item_hits | high | investigation | To its hit value. Set by ITINIT@0xa; read by BTL@0x318b, CALCDMG@0x1dd2, MENU3@0xd11, MILITARY@0x3bd8 and 3 more scripts. |
| `0x312fc` | item_attacks | high | investigation | To its attack. Set by ITINIT@0x5f; read by BTL@0x2fad, CALCDMG@0x1ec4, MENU3@0xbc4, MILITARY@0x3a16 and 3 more scripts. |
| `0x31360` | item_defenses | high | investigation | To its defence. Set by ITINIT@0xaf; read by BTL@0x309c, CALCDMG@0x242d, MENU3@0xca2, MILITARY@0x3af7 and 3 more scripts. |
| `0x31428` | item_magic_attacks | high | investigation | To the attack of its magic skills. Set by ITINIT@0x10e; read by CALCDMG@0x1eb3, MENU3@0xc33, MILITARY@0x59a9, PLOTSELECTSUB2@0xc88 and 1 more script. |
| `0x3148c` | item_prices | high | investigation | Its price. Set by ITINIT@0xf; read by MENU3@0xb41, MILITARY@0x5a21, PLOTSELECTSUB2@0xd00, SHOP@0x903. |
| `0x314f0` | item_ranks | high | investigation | Its rank, a line of item_rank_names. Set by ITINIT@0x14; read by MENU3@0xb1c, MILITARY@0x5a35, PLOT@0xc9f, PLOTSELECTSUB2@0xd14 and 1 more script. |
| `0x31554` | item_kinds | high | investigation | Its kind, a line of item_kind_names. Set by ITINIT@0x19; read by MENU3@0xaba, MILITARY@0x5a0a, PLOTSELECTSUB2@0xce9, SHOP@0x2380. Values: 1 武具, 2 財宝, 3 宝珠, 4 紋章, 5 喚石. |
| `0x315b8` | item_skills | high | investigation | 1 for each skill it gives its bearer. Set by ITINIT@0x46, CALCBTL@0x33f, RTN_C062@0x6c; read by BTL@0xcaf, CALCBTL@0x363, CALCDMG@0x391, CHECKPLOT@0x1d5 and 33 more scripts. |
| `0x38e6c` | key_item_story_flags | high | investigation | ITINIT: the story flag of each important thing (story_flags), which a scene sets with key_item_had. Flag 968 is 1 once the player has them all. Set by ITINIT@0x106d; read by AFSC, COMMITAFFAIR and 11 story scripts (SC000 to SC500). |
| `0x38e8c` | skill_forms | high | investigation | SPINIT: what an attack with it counts as. Set by SPINIT@0x767; read by BTL@0x1e3d, CALCDMG@0x16, MENU5@0xafb, PLOTSELECT@0x233c and 16 more scripts. Values: 0 no attack of its own, 1 物理, 2 魔法. |
| `0x38fb8` | skill_moments | med | investigation | When it works: 1, 4, 7 for both sides, 2, 5, 8 only for the attacker, 3, 6, 9 only for the defender. From 4 on it needs a condition in CALCDMG, from 7 on it comes about by chance. Set by SPINIT@0x27b; read by CALCDMG@0xe87. |
| `0x390e4` | skill_kinds | med | investigation | Its kind, as MENU5 lists them. Set by SPINIT@0x5; read by BTL@0x1db0, CALCBTL@0x727, CALCDMG@0x2cb, MENU5@0xaa7 and 23 more scripts. Values: 1 配属, 2 常時, 3 常時, the general alone, 4 発動, 5 発動, the general alone, 6 必殺, 7 回復. |
| `0x39210` | skill_animations | high | investigation | Its battle animation. Set by SPINIT@0x778; read by CALCBTL@0x955, PLOT@0x3611. |
| `0x39468` | skill_hits | high | investigation | What it adds to the hit value. Set by SPINIT@0xe1; read by CALCDMG@0x1d76, MENU5@0xc97. |
| `0x39594` | skill_attacks | high | investigation | To the attack. Set by SPINIT@0xe6; read by CALCDMG@0x1d98, MENU5@0xb4f. |
| `0x396c0` | skill_defenses | high | investigation | To the defence. Set by SPINIT@0xeb; read by CALCDMG@0x24ea, MENU5@0xc28. |
| `0x397ec` | skill_ranges | med | investigation | Whom it reaches. Set by SPINIT@0xab3, BTL@0x3bda; read by BTL@0x1e4b, CALCBTL@0x716, CALCDMG@0xa, MENU5@0xd06 and 21 more scripts. Values: 0 one unit, 1 all units of the other legion, 4 all. |
| `0x39918` | skill_magic_attacks | high | investigation | The attack of a 魔法 skill or of one that reaches more than one unit, which takes the place of the unit's own. Set by SPINIT@0xab8; read by CALCDMG@0x1d89, MENU5@0xbbe, PLOTSELECT@0x2327. |
| `0x39a47` | plot_list | high | investigation | GETPLOTLIST: the plots the menu lists. Set by GETPLOTLIST@0x70, PLOTSELECT@0x348; read by PLOTSELECT@0x36d. |
| `0x39aac` | plot_available | high | investigation | CHECKPLOT: 1 when the plot can be carried out. Set by GETPLOTLIST@0x0, CHECKPLOT@0x30, RTN_C031@0x52; read by PLOTSELECT@0x34f, RTN_C032@0x51, RTN_C033@0x51, RTN_C034@0x51 and 8 more scripts. |
| `0x39b10` | plot_obstacles | high | investigation | What stands against it: magic, money, item, skill, a condition of its own, no target. Set by CHECKPLOT@0x1d, GETPLOTTARGET@0x65; read by CHECKPLOT@0x442, PLOTSELECT@0x17a0. |
| `0x39d68` | plot_questions | high | investigation | PLINIT2: what has to be settled before it goes on, one cell for each kind of plot_choices. Set by PLINIT2@0x0; read by GETPLOTTARGET@0x34, PLOTSELECT@0x734, RTN_C031@0x12e, RTN_C032@0x96 and 10 more scripts. Values: 0 not asked, 1 follows from the other answers, 2 asked. |
| `0x3a089` | plot_choices | high | investigation | What can be chosen, for each kind. A unit is its legion x 10 and its slot. Set by GETPLOTTARGET@0xd, BUILD@0x5c0, PLOTSELECTSUB1@0x737, RTN_C033@0x1f3 and 7 more scripts; read by PLOTSELECT@0x8df, BUILD@0x4f4, PLOTSELECTSUB1@0x79e, PLOTSELECTSUB2@0x497 and 12 more scripts. |
| `0x3bfd1` | plot_kinds | high | investigation | PLINIT: the plot's kind, a line of plot_kind_names. Set by PLINIT@0x5; read by MENU4@0xb7d. Values: 0 その他, 1 外交系, 2 拠点系, 3 回復系, 4 攻撃系. |
| `0x3c035` | plot_frames | high | investigation | How many frames it takes. Set by PLINIT@0xa; read by ALLMAP@0x1861, BUILD@0xe8a, MENU4@0xbdf, PLOTSELECT@0x173e and 14 more scripts. |
| `0x3c099` | plot_magic | high | investigation | The magic it costs. Set by PLINIT@0x122; read by CHECKPLOT@0x43, MENU4@0xc01, PLOT@0x4b, PLOTSELECT@0x17e2. |
| `0x3c0fd` | plot_money | high | investigation | The money it costs. Set by PLINIT@0xf; read by CHECKPLOT@0x76, MENU4@0xc23, PLOT@0x67, PLOTSELECT@0x183e. |
| `0x3c161` | plot_items | high | investigation | The item it uses up, 0 for none. Set by PLINIT@0x127; read by CHECKPLOT@0xa2, MENU4@0xc37, PLOT@0x75, PLOTSELECT@0x1858. |
| `0x3c1c5` | plot_skills | high | investigation | The skill the unit has to have that carries it out, 0 for none. Set by PLINIT@0x14; read by CHECKPLOT@0xe0, GETPLOTTARGET@0x1ad, MENU4@0xc99, PLOTSELECT@0x18bb. |
| `0x3c229` | plot_hidden | high | investigation | 1 for a plot the player's lists leave out. Set by PLINIT@0x762; read by GETPLOTLIST@0x4e, MENU4@0x5e5, PLOT@0xf. |
| `0x3c28d` | plot_targets | high | investigation | What it is aimed at. Set by PLINIT@0x19; read by GETPLOTTARGET@0x49f, MENU4@0xcfb. Values: 0 nothing, 1 国, 2 自国拠点, 3 敵拠点, 4 前線拠点, 5 自国軍団, 6 敵軍団, 7 迷宮, 8 イグナート. |
| `0x3c2f1` | plot_battle_chances | high | investigation | The chance that it comes to a battle, in percent. Set by PLINIT@0x1e; read by MENU4@0xd4f, PLOT@0x1b9. |
| `0x3c355` | plot_battles | med | investigation | 1 for a plot that can come to a battle. No script reads it. Set by PLINIT@0x23. |
| `0x3c3b9` | plot_battle_targets | med | investigation | Who of the target takes part in the plot's battle: 2 its general alone, otherwise all who are not away on a plot. Set by PLINIT@0x28; read by BTL@0x19ca. |
| `0x3c41d` | plot_message_parts | med | investigation | Which part of its messages is told after its battle: when it is won and the target's legion is gone, when it is won and the legion still stands, when it is lost. Set by PLINIT@0x2d; read by PLOT@0x2e77. |
| `0x3c549` | plot_countries | high | investigation | How likely each country picks it: 0 for one that cannot use it, -1 for one that can but whose routine does not pick it. Set by PLINIT@0x32, RTN_C031@0x6c; read by GETPLOTLIST@0x35, MENU4@0xb0f, RTN_C031@0x36, RTN_C032@0x29 and 10 more scripts. |
| `0x3cc51` | plot_story_flags | high | investigation | The story flag a success sets, for each target country. Set by PLINIT@0xb54; read by PLOT@0x155f. |
| `0x3d359` | plot_friendship_changes | med | investigation | What it adds to a base owner's friendship with the acting country, by the owner; for plot 12, with every country but the player's. Set by PLINIT@0xb7c; read by PLOT@0x313c. |
| `0x3da61` | plot_population_changes | med | investigation | What it does to a base's people: in percent, by the base's owner (plots 10 to 12); for plot 29 a number, by the acting country. Set by PLINIT@0xb81; read by PLOT@0x1e5c. |
| `0x3e169` | plot_level_losses | med | investigation | The levels a base loses, times 100. Set by PLINIT@0xb86; read by PLOT@0x3497. |
| `0x3e871` | plot_people_losses | med | investigation | What it does to a legion's people, in percent. Set by PLINIT@0xb8b; read by PLOT@0x2fd5. |
| `0x3ef79` | country_guards | med | investigation | PLINIT: the templates of a base's own guard, by the country, from the weakest to the strongest. A chance and the base's level pick one (BTL). It fights every enemy legion that attacks the base. Set by PLINIT@0x96f; read by BTL@0x3a7. |
| `0x3f051` | country_battle_pictures | med | investigation | The picture a plot's battle begins with, for the target country; cell 0 for those without one. Set by PLINIT@0x96a; read by BTL@0x2931. |
| `0x3f071` | labyrinth_guards | high | investigation | The legion that guards each floor, as a template. GAMESTART makes legions 171 to 290 of them. Set by PLINIT@0x9fb; read by GAMESTART@0xe09. |
| `0x3f0f3` | labyrinth_treasures | high | investigation | The item the winner finds on each floor, 0 for none. Set by PLINIT@0xa00; read by BTL@0x237d. |
| `0x3f19c` | race_joins_race | med | investigation | 1 when units of the two races can stand in one legion. Set by EBINIT@0x0; read by MILITARY@0x2c79, ORGANIZE@0x36f. |
| `0x3f245` | unit_changes | high | investigation | EBINIT: the units it can be changed into (CLASSCHANGE); 0 for none. Set by EBINIT@0x46; read by BTL@0x2e52, CLASSCHANGE@0x6d, MENU8@0x11b4, MILITARY@0xf55 and 2 more scripts. |
| `0x3f821` | unit_races | high | investigation | Its race. Set by EBINIT@0x4b; read by BTL@0x2f59, CALCDMG@0x6c8, CLASSCHANGE@0xa52, MENU8@0xb39 and 5 more scripts. |
| `0x3fa15` | unit_commands | high | investigation | 配属: how many units besides itself it can lead as a general, 0 to 3. Set by EBINIT@0x50; read by CLASSCHANGE@0x34c, MENU8@0xb9b, MILITARY@0x101e, ORGANIZE@0x627 and 2 more scripts. |
| `0x3fc09` | unit_present | high | investigation | 1 for an entry in use. No script reads it. Set by EBINIT@0x55. |
| `0x3fdfd` | unit_attack_animations | high | investigation | The battle animation of its plain attack. Set by EBINIT@0x82; read by CALCBTL@0x931. |
| `0x3fff1` | unit_people | high | investigation | 人数: the most people it can have. 1 is a single hero. Set by EBINIT@0x5f, CALCBTL@0x1b46, SHOP@0x5b7; read by ADDUNIT@0x22c, BTL@0xb1, CALCBTL@0xe18, CLASSCHANGE@0x3c2 and 14 more scripts. |
| `0x401e5` | unit_speeds | high | investigation | Its speed, which settles the march and the order in a battle. Set by EBINIT@0x64, CALCBTL@0x62d; read by CALCBTL@0x2fe, CLASSCHANGE@0x9a5, MENU8@0xc45, MILITARY@0x2e9d and 4 more scripts. |
| `0x403d9` | unit_hits | high | investigation | Its hit value. Set by EBINIT@0x69; read by BTL@0x3184, CALCDMG@0x1dc4, CLASSCHANGE@0x983, MENU8@0xc23 and 3 more scripts. |
| `0x405cd` | unit_attacks | high | investigation | Its attack. Set by EBINIT@0x6e; read by BTL@0x2fa6, CALCDMG@0x1ea0, CLASSCHANGE@0x93f, MENU8@0xbdf and 3 more scripts. |
| `0x407c1` | unit_defenses | high | investigation | Its defence. Set by EBINIT@0x73; read by BTL@0x3095, CALCDMG@0x241f, CLASSCHANGE@0x961, MENU8@0xc01 and 3 more scripts. |
| `0x409b5` | unit_durabilities | high | investigation | 耐久: the hit points of one of its people. Set by EBINIT@0x78, CALCBTL@0x19c; read by ALLMAP@0x1ee, BTL@0xd3, CALCCNPO@0x101, CLASSCHANGE@0x3bb and 11 more scripts. |
| `0x40ba9` | unit_prices | high | investigation | Its price. Set by EBINIT@0x2eb, SHOP@0xafd; read by CLASSCHANGE@0xacb, MENU8@0xc89, MILITARY@0x5495, ORGANIZE@0xa5d and 3 more scripts. |
| `0x40d9d` | unit_skills | high | investigation | 1 for each skill it has. Set by EBINIT@0x9b, BTL@0x1b3a, CALCBTL@0x334, RTN_B036@0x69 and 3 more scripts; read by BTL@0xca4, CALCBTL@0x351, CALCDMG@0x386, CHECKPLOT@0x1ca and 30 more scripts. |
| `0x66921` | unit_country_weights | high | investigation | How likely ORGANIZE and ADDUNIT give the unit to each country; below 0 it can have the unit but does not draw it, 0 it cannot. Set by EBINIT@0xb9, ADDUNIT@0xde, ORGANIZE@0x275; read by ADDUNIT@0x1c9, MILITARY@0x2b06, ORGANIZE@0x582, SHOP@0xad2. |
| `0x68c49` | unit_pictures | high | investigation | Its picture. Set by EBINIT@0x5a; read by BTL@0x2a82, CLASSCHANGE@0x852, MENU8@0xfef, MILITARY@0x4f5c and 2 more scripts. |
| `0x68e3d` | unit_items_needed | high | investigation | The item each of its people needs, which buying it uses up; 0 for none. Set by EBINIT@0x9525, ORGANIZE@0xaaf; read by CLASSCHANGE@0xafa, MENU8@0xc9d, MILITARY@0x5506, ORGANIZE@0xe86 and 3 more scripts. |
| `0x69031` | unit_order | high | investigation | Where the lists put it. Set by MENU8@0x642, MILITARY@0x2ad4, SHOP@0xaa0, EBINIT@0x41. |
| `0x6922a` | template_march_routines | high | investigation | LBINIT: the march routine of a legion made of it. Set by LBINIT@0xf; read by ORGANIZE@0xf3a. |
| `0x6941e` | template_battle_routines | high | investigation | Its battle routine. Set by LBINIT@0x14; read by ORGANIZE@0xf62. |
| `0x69612` | template_units | high | investigation | The unit in each slot; -1 for the one the country has most of in reserve, or else one drawn by unit_country_weights from those whose race may join. Set by LBINIT@0x0; read by ORGANIZE@0x161. |
| `0x6a5b2` | template_items | high | investigation | The item in each slot. Set by LBINIT@0xb4; read by ORGANIZE@0x191. |
| `0x6ad82` | template_item_chances | high | investigation | The chance that the unit has it. Set by LBINIT@0xb9, ORGANIZE@0x1cd. |
| `0x6b552` | template_generals | high | investigation | The general's slot. Set by LBINIT@0xa; read by ORGANIZE@0x23c. |
| `0x6b746` | template_flags | med | investigation | Bit 0: plot 30 (強制支配) cannot be aimed at the legion. Set by LBINIT@0x19; read by GETPLOTTARGET@0x893. |
| `0x6b93a` | template_strengths | high | investigation | 0 to 100. It was to say how full its units begin, but ORGANIZE divides before it multiplies, so they always begin full. Set by LBINIT@0x1e, ORGANIZE@0x8cb; read by ORGANIZE@0x8d9. |
| `0x6bb31` | country_templates | high | investigation | ORINIT: the legions a country can raise, as templates. Set by ORINIT@0x0; read by RTN_C051@0x1a3, RTN_C052@0x168, RTN_C054@0x1d4, RTN_C055@0x199. |
| `0x6c239` | country_march_routines | high | investigation | The march routine each gets in place of the template's; 0 for the template's own. Set by ORINIT@0x5; read by RTN_C051@0x1d5, RTN_C052@0x19a, RTN_C054@0x206, RTN_C055@0x1cb. |
| `0x6c941` | country_battle_routines | high | investigation | The same for the battle routine. Set by ORINIT@0xa; read by RTN_C051@0x1fe, RTN_C052@0x1c3, RTN_C054@0x22f, RTN_C055@0x1f4. |
| `0x6d049` | unit_player_may_have | high | investigation | Whether a unit can come to the player this week (DECIDESUMMON). Set by AFFAIR@0x8c, DECIDESUMMON@0x0; read by ADDUNIT@0x10a, AFFAIR@0xc9, MILITARY@0x566, SETNUM@0x5a8 and 1 more script. Values: -1 A single hero, given only while the country has none, 0 No, 1 Yes, 2 Yes, one the player had before. |
| `0x6d23d` | country_templates_allowed | high | investigation | 1 for each the country may raise this week (DECIDEORGANIZE). Set by DECIDEORGANIZE@0x7, RTN_C051@0x15c, RTN_C054@0x18d; read by RTN_C052@0x14f, RTN_C055@0x180. |
| `0x6d946` | unit_took_part | high | investigation | Bits of the last battle or plot: 0 the unit was in it, 1 it is still there after it, 2 its side won. Set by ALLMAP@0x2c83, BTL@0x3f5, PLOT@0x1b; read by SCJUMP@0x9b30, BTL@0x247e, PLOT@0x39d8. |
| `0x6dbab` | action_target_slots | high | investigation | Their slots. Set by CALCBTL@0x20, BTL@0x1056; read by BTL@0x10a4. |
| `0x6dbcb` | action_results | med | investigation | What came of it for each: hit or missed. Set by CALCBTL@0x38; read by BTL@0x42a4. |
| `0x6dbeb` | action_damages | med | investigation | The damage, below 0 for what it heals. Set by CALCBTL@0x2c; read by BTL@0x42b4. |
| `0x6dc0b` | action_own_losses | med | investigation | The hit points the one who acts loses itself, by 自爆 or a blow thrown back; below 0 when it heals itself. Set by BTL@0x4450, CALCBTL@0x1905; read by BTL@0x42c4. |
| `0x6dc2b` | action_attacker_morale | high | investigation | The attacker's morale after the action. Set by CALCBTL@0x68; read by BTL@0x49d3. |
| `0x6dc4b` | action_target_morale | high | investigation | The target's morale after it. Set by CALCBTL@0x74; read by BTL@0x4966. |
| `0x6dc6b` | action_attacker_skills | high | investigation | The skills that worked for the attacker, to be named on the screen. Set by CALCBTL@0x44; read by BTL@0x6a0e. |
| `0x6dd0b` | action_target_skills | high | investigation | Those that worked for the target. Set by CALCBTL@0x50; read by BTL@0x6c65. |
| `0x6ddab` | action_target_states | med | investigation | What became of the blow at each target. Set by CALCBTL@0x5c, BTL@0x4784. Values: 0 it struck, 1 thrown back (反射), 2 killed outright (即死), 3 it went through the defence (貫通). |
| `0x6ddcb` | side_losses | med | investigation | What each side has lost in hit points after each action. After the last round the side with less has won, and a base loses people by it. Set by CALCBTL@0x8e; read by ALLMAP@0x2e9a, BTL@0x48b2, CALCBTL@0xcd. |
| `0x6de0c` | animation_steps | high | investigation | BTANINIT2: how many steps a battle animation has. Set by BTANINIT2@0x0; read by BTL@0x4346. |
| `0x6e1f4` | animation_parts | high | investigation | The four moving pictures it is made of, as BTANINIT numbers them; 0 for none. Set by BTANINIT2@0x5; read by BTANINIT@0x20ded. |
| `0x6f194` | animation_part_starts | high | investigation | The step at which each of them begins. Set by BTANINIT2@0xa, BTL@0x4e81; read by MAPANIME@0x176. |
| `0x70134` | animation_hit_effects | med | investigation | How the target is shaken when it is hit. Set by BTANINIT2@0x23; read by BTL@0x4bf5. |
| `0x7051c` | animation_hit_sounds | high | investigation | The sound of the hit. Set by BTANINIT2@0x28; read by BTL@0x4bb9. |
| `0x70924` | moving_picture_frames | high | investigation | The picture of each step, counted from 1. Set by BTANINIT@0x23; read by BTANINIT@0xc4, BTL@0x4ebe, MAPANIME@0x329. |
| `0x70ab4` | moving_picture_alphas | high | investigation | How opaque it is in each step, 0 to 16. Set by BTANINIT@0x28; read by BTANINIT@0xd9, BTL@0x4ee5, MAPANIME@0x3c8. |
| `0x70c63` | formation_columns | med | investigation | FOINIT: the column each of the eight stands in: the four units of side 0, then the four of side 1. Set by FOINIT@0x0; read by BTL@0x1860, MENU11@0xce3, SELECTFORM@0x540. |
| `0x70c9b` | formation_rows | med | investigation | The row, the same way. Set by FOINIT@0x5; read by BTL@0x187e, MENU11@0xd01, SELECTFORM@0x55e. |
| `0x70cd3` | formation_matches | high | investigation | How well a formation does against another, as SELECTFORM and MENU11 show it, 0 to 4. Set by FOINIT@0x46; read by BTL@0x3631, MENU11@0xdce, SELECTFORM@0x79b. |
| `0x70d04` | formation_hits | high | investigation | What it adds to the hit value against another. Set by FOINIT@0x4b; read by CALCDMG@0x1e5e, MENU11@0xffd. |
| `0x70d35` | formation_attacks | high | investigation | What it adds to the attack. Set by FOINIT@0x50; read by CALCDMG@0x1f7f, MENU11@0xe04. |
| `0x70d66` | formation_magic | high | investigation | What it adds to magic. Set by FOINIT@0x55; read by CALCDMG@0x1f65, MENU11@0x11f6. |
| `0x70d97` | formation_reach | high | investigation | Bits of the four places each place reaches, against each of the seven formations. Set by FOINIT@0x5a; read by BTL@0x1b12, CALCBTL@0xafe, MENU11@0x14cc. |
| `0x70e64` | damage_skills_working | high | investigation | The skills that work in this attack, for each side. Set by CALCDMG@0x28c, CALCBTL@0x170e; read by CALCDMG@0xe74, CALCBTL@0x147c. |
| `0x710bc` | battle_skill_uses | high | investigation | How often each of the eight units used each skill in this battle. Set by BTL@0xa60, CALCBTL@0x84e; read by BTL@0x1d8c, CALCBTL@0x835, RTN_B001@0x82, RTN_B002@0xe7 and 22 more scripts. |
| `0x71a23` | country_routine_actions | high | investigation | RTINIT: the action of each of a routine's twenty steps, the number of its script (RTN_C...). The row is (country - 1) x 4 + the difficulty. Set by RTINIT@0x0; read by CNRTN@0xe6. |
| `0x721f3` | country_routine_chances | high | investigation | The chance that the step is tried, in percent. Set by RTINIT@0x5; read by CNRTN@0x20d. |
| `0x729c3` | country_routine_values_a | high | investigation | The first number the action works with. Set by RTINIT@0xa; read by RTN_C002@0x19, RTN_C003@0x19, RTN_C004@0x19, RTN_C011@0x19 and 25 more scripts. |
| `0x73193` | country_routine_values_b | high | investigation | The second number the action works with. Set by RTINIT@0x1e; read by RTN_C003@0x29, RTN_C004@0x29, RTN_C011@0x29, RTN_C013@0x29 and 16 more scripts. |
| `0x73963` | country_routine_values_c | high | investigation | The third number the action works with. Set by RTINIT@0x23; read by RTN_C004@0x39, RTN_C014@0x39, RTN_C039@0x39, RTN_C040@0x39 and 7 more scripts. |
| `0x74133` | country_routine_values_d | high | investigation | The fourth number the action works with. Set by RTINIT@0x41; read by RTN_C004@0x49, RTN_C041@0x49, RTN_C053@0x53, RTN_C054@0x53 and 1 more script. |
| `0x74903` | country_routine_values_e | high | investigation | The fifth number the action works with. Set by RTINIT@0x2d0; read by RTN_C053@0x63, RTN_C055@0x63. |
| `0x750d3` | country_routine_conditions | high | investigation | What the step waits for, 0 for nothing: 1000 and a story flag, 2000 and a break flag, 3000 and an affair that came about, 4000 and an affair asked for. Set by RTINIT@0x20e9; read by CNRTN@0x11e. |
| `0x758a3` | march_routine_actions | high | investigation | RTINIT: the action of each of a routine's twenty steps, the number of its script (RTN_M...). The row is legion_march_routines. Set by RTINIT@0x405b; read by MVRTN@0xa6. |
| `0x76073` | march_routine_chances | high | investigation | The chance that the step is tried, in percent. Set by RTINIT@0x4060; read by MVRTN@0x1cd. |
| `0x76843` | march_routine_values_a | high | investigation | The first number the action works with. Set by RTINIT@0x4079; read by RTN_M002@0x15, RTN_M015@0x0, RTN_M016@0x0, RTN_M017@0x0 and 8 more scripts. |
| `0x77013` | march_routine_values_b | high | investigation | The second number the action works with. Set by RTINIT@0x4a29; read by RTN_M017@0x10, RTN_M019@0x10, RTN_M021@0x10, RTN_M022@0x10. |
| `0x777e3` | march_routine_values_c | high | investigation | The third number the action works with. Set by RTINIT@0x4a2e; read by RTN_M017@0x20. |
| `0x77fb3` | march_routine_values_d | high | investigation | The fourth number the action works with. No script of this version writes or reads it. |
| `0x78783` | march_routine_values_e | high | investigation | The fifth number the action works with. Set by RTINIT@0x41f0, RTN_M014@0x0; read by RTN_M011@0x0, RTN_M012@0x0, RTN_M013@0x0, RTN_M015@0x10 and 15 more scripts. |
| `0x78f53` | march_routine_conditions | high | investigation | What the step waits for, 0 for nothing: 1000 and a story flag, 2000 and a break flag, 3000 and an affair that came about, 4000 and an affair asked for. Read by MVRTN@0xde. |
| `0x79723` | battle_routine_actions | high | investigation | RTINIT: the action of each of a routine's twenty steps, the number of its script (RTN_B...). The row is legion_battle_routines. Set by RTINIT@0x5c62; read by BTRTN@0x145. |
| `0x79ef3` | battle_routine_chances | high | investigation | The chance that the step is tried, in percent. Set by RTINIT@0x5c67; read by BTRTN@0x272. |
| `0x7a6c3` | battle_routine_values_a | high | investigation | The first number the action works with. Set by RTINIT@0x5c6c; read by RTN_B002@0x0, RTN_B003@0x0, RTN_B004@0x0, RTN_B005@0x0 and 19 more scripts. |
| `0x7ae93` | battle_routine_values_b | high | investigation | The second number the action works with. Set by RTINIT@0x5c71; read by RTN_B002@0x10, RTN_B003@0x10, RTN_B004@0x10, RTN_B005@0x10 and 16 more scripts. |
| `0x7b663` | battle_routine_values_c | high | investigation | The third number the action works with. Set by RTINIT@0x5c76; read by RTN_B003@0x22, RTN_B004@0x22, RTN_B005@0x22, RTN_B006@0x22 and 14 more scripts. |
| `0x7be33` | battle_routine_values_d | high | investigation | The fourth number the action works with. Set by RTINIT@0x5d34; read by RTN_B004@0x32, RTN_B005@0x32, RTN_B006@0x32, RTN_B007@0x32 and 7 more scripts. |
| `0x7c603` | battle_routine_values_e | high | investigation | The fifth number the action works with. Read by RTN_B010@0x42, RTN_B011@0x42. |
| `0x7cdd3` | battle_routine_conditions | high | investigation | What the step waits for, 0 for nothing: 1000 and a story flag, 2000 and a break flag, 3000 and an affair that came about, 4000 and an affair asked for. Read by BTRTN@0x183. |
| `0x7d5a7` | character_pictures | high | investigation | IFINIT: up to nine pictures of each character of the dictionary, for MENU6. Set by IFINIT@0x5, MENU6@0x4ed; read by MENU6@0x77b. |
| `0x7d92c` | gift_weight_sums | high | investigation | ACINIT: the weights of the list's entries, each added to the ones before it. A draw takes the entries whose sum lies from 1 to 100. It reaches further for the shop (lists 1 and 3) and list 2 by the country's control, for list 4 by 20 with each use of plot 18 after the first, for 5 to 7 by one of the leader's values. Set by ACINIT@0x0; read by LIST@0x140. |
| `0x7df6c` | gift_items | high | investigation | The item it gives, 0 for none. Set by ACINIT@0x5, SHOP@0x8ec; read by COMMITAFFAIR@0x2ee9, SHOP@0x8d3. |
| `0x7e5ac` | gift_units | high | investigation | The unit it gives. Set by ACINIT@0x19, SHOP@0x9a4; read by COMMITAFFAIR@0x2fc8, SHOP@0x98b. |
| `0x7ebec` | gift_money | high | investigation | The money it gives. Set by ACINIT@0x591; read by COMMITAFFAIR@0x301c. |
| `0x7f22c` | gift_price_cuts | high | investigation | In the shop's lists, 1 and 3: how many percent come off the price. Set by ACINIT@0x1e; read by SHOP@0x8bc. |
| `0x7f86c` | gift_once | high | investigation | 1 for an entry that is not drawn again while it is among the first three of gifts_drawn. Set by ACINIT@0xb9f; read by LIST@0x1d2. |
| `0x7feac` | gift_countries | high | investigation | The country the entry is kept for, 0 for any. Set by ACINIT@0x23, LIST@0x221; read by LIST@0x20f. |
| `0x80501` | start_option_prices | high | investigation | EXINIT's options of a new play: what each costs in battle points. Set by EXINIT@0x5; read by GAMESTART@0x3ba. |
| `0x8051f` | start_option_kinds | med | investigation | Which kind of option it is. Set by EXINIT@0x0; read by GAMESTART@0x55b. |
| `GS 0xe2` | — | low | auto-shape | array |
| `0x560` | — | low | auto-shape | array |
| `0x628` | — | low | auto-shape | array |
| `0x6f0` | — | low | auto-shape | array |
| `0x7b8` | — | low | auto-shape | array |
| `0x25bea` | — | low | auto-shape | array |
| `0x27eee` | — | low | auto-shape | array |
| `0x282d6` | — | low | auto-shape | array |
| `0x286be` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM3 runs next, once a pass of its loop, after CHECKADV. Set by AFFAIR@0x1d49, ALLMAP@0x5b8, BREAK@0x2158, CHECKADV@0x15 and 50 more scripts; read by AFSC@0x3b, ALLMAP@0x1925, BREAK@0x2186, BUNKI@0x3d and 260 more scripts. Values: 1 Scene, 2 The map, 4 Battle on its own, 5 The break menu of a week, 6 A week's affairs. |
| `0xc` | pad_buttons | med | investigation | The joystick button of each of the six input actions, which SYSTEM3 maps. An option of CONFIG, kept in the shared profile. Set by SYSTEM3@0xc0; read by SYSTEM3@0x141. |
| `0x4d1` | save_icon | high | investigation | The icon chosen last for a save (SAVESUB). Kept in the shared profile. Set by SAVE@0x4d, SAVESUB@0x354; read by SAVE@0x974, SAVESUB@0x3d1. |
| `0x4d2` | autosave_index | med | investigation | The autosave a week's beginning writes next: AFFAIR counts it on, and SAVE lists the autosaves on a page of their own. Set by AFFAIR@0x34b, SAVE@0x13b6; read by AFFAIR@0x34e, SAVE@0x140e. |
| `0x4d4` | current_scene_script_id | high | investigation | The script id of the scene SYSTEM3 runs in mode 1. CHECKADV sets SCSELECT here, which goes on to the script of scene_section, or a break event's scene. Set by AFFAIR@0x1de4, ALLMAP@0x5ae, CHECKADV@0x1bd, EXSC002@0x40b0 and 6 more scripts; read by SYSTEM3@0x557. |
| `0x4d5` | scene_frame_picture | high | investigation | The picture behind a scene without an event picture, drawn on surface 4. The scenes load it again after an event picture. Set by CALLBACK_LOAD@0x97, SYSTEM3@0xb7; read by AFFAIR@0x9d4, AFSC@0x7f2f, ALLMAP@0x729, BTL@0x28de and 59 more scripts. |
| `0x4d6` | message_window_picture | high | investigation | The message window's picture, which SYSTEM3 loads into surface 0x11 (0x5d1). Set by CALLBACK_LOAD@0x9a, SYSTEM3@0xba; read by CALLBACK_LOAD@0x14a, SYSTEM3@0x11d. |
| `0x4d8` | scene_script_id | med | investigation | The scene script's own id, which it writes as it ends. Set by EXSC001@0x3764, EXSC002@0x3764, EXSC003@0x3764, EXSC004@0x3764 and 41 more scripts. |
| `0x4f0` | scene_screen_kind | high | investigation | What surface 4 holds behind a scene. Set by AFFAIR@0x9a2, AFSC@0x7f01, ALLMAP@0x6f7, EXSC001@0x3366 and 188 more scripts; read by AFSC@0x15f, BREAK@0x21b0, BUNKI@0xc0b, CALLBACK_LOAD@0xaa and 256 more scripts. Values: 0 the frame picture, or the map (map_kept_drawn), 1 an event picture, shown from scene_picture_y down, 2 another picture of the whole screen. |
| `0x4f7` | message_windows_shown | high | investigation | Which message windows are on the screen. Set by AFFAIR@0xaf5, AFSC@0x326b, ALLMAP@0x84a, BREAK@0xf15 and 256 more scripts; read by AFFAIR@0xb1f, AFSC@0x10d, ALLMAP@0x874, BREAK@0x23f4 and 263 more scripts. Values: 0 none, 1 the lower one, 2 the upper one, 3 both. |
| `0x4f8` | message_windows_shown_before | high | investigation | message_windows_shown as it was before the window was hidden. Set by AFSC@0x3266, EXSC001@0x3266, EXSC002@0x3266, EXSC003@0x3266 and 243 more scripts; read by AFSC@0x3299, EXSC001@0x3299, EXSC002@0x3299, EXSC003@0x3299 and 243 more scripts. |
| `0x508` | difficulty | high | investigation | The difficulty of the play, chosen in GAMESTART. It adds to the others' hits and attacks (CALCDMG) and picks the routine a country acts by. Set by GAMESTART@0x314; read by AFFAIR@0x4d3, CALCDMG@0x1e36, CNRTN@0xc2, GAMECLEAR@0x3526 and 3 more scripts. Values: 0 普通, 1 難しい, 2 達人, 3 保証外. |
| `0x996` | message_window | high | investigation | The window the text goes to: 1 the lower, 2 the upper. It is the text target of the engine's text ops too. Set by AFFAIR@0xb17, AFSC@0x330e, ALLMAP@0x86c, EXSC001@0x34db and 193 more scripts; read by AFSC@0x323c, CALLBACK_LOAD@0xc, CHMES@0x11, EXSC001@0x323c and 253 more scripts. |
| `0x998` | scene_event_picture | high | investigation | The id of the event picture on surface 4, by which SETEVLAYER finds its layers. Set by AFSC@0x27c5f, EXSC003@0x3779, EXSC004@0x391d, EXSC005@0x3939 and 174 more scripts; read by SAVE@0x72c, SETEVLAYER@0x49. |
| `0xd8a` | scene_queue_next | high | investigation | The next one to show. Set by CHECKADV@0xa9, EXSC002@0x4088, EXSC012@0x4cf9, EXSC013@0x4053 and 4 more scripts; read by CHECKADV@0x8a. |
| `0xd8b` | break_queue | high | investigation | The break events chosen in BREAK, in the order their scenes will be shown. Set by CHECKADV@0x3e, EXSC002@0x40a1, EXSC012@0x4d12, EXSC013@0x406c and 3 more scripts; read by CHECKADV@0x1aa, SETBREAKFLAG@0x11. |
| `0xd96` | break_queue_next | high | investigation | The next one to show. Set by CHECKADV@0x34, EXSC002@0x4097, EXSC012@0x4d08, EXSC013@0x4062 and 2 more scripts; read by CHECKADV@0x7, SETBREAKFLAG@0xa, SETMUSIC@0xb6. |
| `0xd9c` | text_style | high | investigation | Which of the text styles is set (font, size, colors), so that a scene sets it only when it differs. 0 is a scene's own. Set by AFFAIR@0xc09, ALLMAP@0x95e, BREAK@0x9ca, BTL@0x2ca2 and 91 more scripts; read by AFFAIR@0xbdd, ALLMAP@0x932, BREAK@0x9ab, BTL@0x2c83 and 91 more scripts. |
| `0xda3` | player_battle_display | high | investigation | How the player's battles are shown. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x7c3, SYSTEM3@0xd2; read by BTL@0x9f4, CONFIG@0x7c8, SYSTEM3@0x15d, CALCBTL@0x9d0. Values: 0 In full, 1 Without the animations, 2 The result of each round. |
| `0xda4` | other_battle_display | high | investigation | The same for the battles between other countries. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x80e, SYSTEM3@0xd5; read by BTL@0x9fc, CONFIG@0x813, SYSTEM3@0x160. Values: 0 In full, 1 Without the animations, 2 The result of each round, 3 Who won, and no more. |
| `0xda5` | break_scenes_shown | high | investigation | Which scenes of break events are shown. An option of CONFIG, kept in the shared profile. Set by BREAK@0x4fe, CONFIG@0x778, SYSTEM3@0xea; read by BREAK@0x505, CHECKADV@0x1c9, CONFIG@0x77d. Values: 0 All, 1 None, 2 Those not seen before. |
| `0xda6` | map_surface | high | investigation | The surface the map's drawing goes to. Set by ALLMAP@0x4bf, ALLMAPMV@0x99, BTL@0x57c, BUILD@0x111f and 12 more scripts; read by ALLMAP@0x4cc, DRAWMAP@0xb9, MILITARY@0x2fe6, PLOTSELECTSUB1@0x9e6. |
| `0xda7` | map_bgm | high | investigation | The map's music, which SETMUSIC picks and a scene over the map comes back to. Set by SETMUSIC@0x4c and 1 more script; read by ALLMAP@0x5e2, PLOT@0x2ba6, SC020@0x142c5, SC040@0x1e1ba and 16 more scripts. |
| `0xdab` | map_highlighted | high | investigation | The place the map marks. Set by ALLMAP@0x475, ALLMAPMV@0x53, GAMESTART@0xe6a; read by ALLMAP@0x3573, DRAWMAP@0x11e, GAMESTART@0xe6f. |
| `0x10c8` | last_scene_script | med | investigation | The scene script that ran last, by which ENTRY finds its break event. Set by AFSC@0xb729, SYSTEM3@0x6c1, SC000@0x2c81d, SC040@0x1cc3c and 14 more scripts; read by ENTRY@0x39. |
| `0x85f9` | wind_last_week | high | investigation | The wind of the week before. Set by AFFAIR@0x76; read by AFFAIR@0x1325. |
| `0x10002` | player_country | high | investigation | The player's country: 1 in the story and in the third extra play, the chosen one of the twelve in the first two. Set by GAMESTART@0x938; read by ADDCN@0x13b, ADDMAPLV@0x8b, ADDPOP@0xe4, ADDUNIT@0x35 and 59 more scripts. |
| `0x1bb64` | battle_now | high | investigation | The one being fought. Set by ALLMAP@0x2d6c, BTL@0x19, GAMESTART@0x91c, PLOT@0x2e4c; read by ALLMAP@0x2af4, BTL@0x1e, CALCBTL@0x22ce, RTN_B017@0x7a. |
| `0x1bb65` | battle_winner_side | high | investigation | The side that won, 0 the attacker. Set by ALLMAP@0x2c6d, BTL@0x4d4; read by ALLMAP@0x2dcd, BTL@0x55b, PLOT@0x2e54. |
| `0x1bb66` | battle_wind | med | investigation | The week's wind, a line of wind_names: 0 none, 1 to 5 a wind that helps one kind of ground or skill, 6 to 10 the same as a blessing. Set by COMMITAFFAIR@0x29; read by AFFAIR@0x76, BTL@0x92e, CALCDMG@0x52a, MENU@0x622 and 4 more scripts. |
| `0x1bb67` | default_target_choice | high | investigation | The target rule a player's unit begins a battle with, as battle_target_choice counts them. An option of CONFIG, kept in the shared profile. Set by BTL@0x13f2, SYSTEM3@0xd8; read by BTL@0x1374, BTRTN@0x11b. |
| `0x1bc50` | extra_mode | high | investigation | The extra play this is; the options switched on follow in start_option_on. Set by GAMESTART@0x68f; read by AFFAIR@0x1b, AFSC@0x1de37, ALLMAP@0x550, BREAK@0x16a7 and 9 more scripts. Values: 0 The story, 1 Extra 1, 2 Extra 2, 3 Extra 3, with エウシュリーちゃん. |
| `0x25cde` | last_saved_slot | med | investigation | The slot last saved to, moved to or exchanged, which SAVE marks; -1 for none. Kept in the shared profile. Set by SAVE@0x4a, SYSTEM3@0x17b; read by SAVE@0x7d5, SYSTEM3@0x182. |
| `0x264b0` | music_kind | med | investigation | What SETMUSIC picked last. Set by SETMUSIC@0xc4 and 1 more script; read by SP700@0x32f5, SP701@0x32f5, SP702@0x32f5, SP703@0x32f5 and 81 more scripts. |
| `0x264b1` | message_plot | high | investigation | The plot whose messages PLOTMES, PLOTMESEX (the player's) and PLOTMESEN (the others') show. Set by PLOT@0x2899; read by PLOTMES@0x1b, PLOTMESEN@0x1b, PLOTMESEX@0x1b. |
| `0x264b2` | message_plot_part | med | investigation | Which of the plot's messages is told. Set by PLOT@0xa; read by PLOT@0x22c, PLOTMES@0x22, PLOTMESEN@0x22, PLOTMESEX@0x22. Values: 0 it worked, 1 it did not, 2 it did not, and the unit is lost. |
| `0x264b3` | scene_loop_sound | high | investigation | The sound that loops on channel 9, 0 for none. Set by AFFAIR@0xd74, AFSC@0x28176, ALLMAP@0xb03, CALLBACK_LOAD@0x182 and 171 more scripts; read by CALLBACK_LOAD@0x17b, CONFIG@0xae1. |
| `0x26745` | defence_order | med | investigation | The order the player set (SETORDER, 戦闘優先順設定) for those who defend a base: 1 to 10 the player's legions, 11 a 強制軍, 12 the base's own guard. Kept in the shared profile. Set by GAMESTART@0xbcd, INIT2@0x2b3, SETORDER@0x3c4, ALLMAP@0x1ca2; read by GAMESTART@0xbbf, INIT2@0x2a5, ALLMAP@0x1d14, GAMECLEAR@0x3c36 and 2 more scripts. |
| `0x26a72` | start_kind | high | investigation | The entry chosen in GAMESTART. Set by GAMESTART@0x32c; read by AFFAIR@0x4ff, EXSC001@0x4347, GAMESTART@0x338, SAVE@0x95e. Values: 0 The third extra play, 1 A new play, 2 A new play with the legions and units of the cleared one, 3 The first extra play, 4 The second extra play. |
| `0x26ae1` | battle_winner_country | high | investigation | The country that won the battle just fought; 0 when there was none. Scenes and SCJUMP ask for it. Set by ALLMAP@0x131f, BTL@0x256e, GAMESTART@0x903; read by ALLMAP@0x30b4, BTL@0x2573, SCJUMP@0xc8bf. |
| `0x26ae2` | battle_loser_country | high | investigation | The country that lost it. Set by ALLMAP@0x1324, BTL@0x2552, GAMESTART@0x908; read by ALLMAP@0x30ba, BTL@0x8165, SCJUMP@0xc8cd. |
| `0x26ae6` | text_view_window (formerly redraw_window) | med | investigation | The text box of the message the text view shows, from the same op. Set by AFFAIR@0x971, AFSC@0xf9, ALLMAP@0x6c6, EXSC001@0xf9 and 250 more scripts. |
| `0x26ae8` | last_portrait_picture | high | investigation | The picture of the portrait loaded last. Set by AFSC@0x3e73, EXSC001@0x39b3, EXSC002@0x39b3, EXSC003@0x39b9 and 55 more scripts. |
| `0x26b4f` | choice_style | med | investigation | How the question is drawn. Set by AFSC@0x31f8, BREAK@0x4d0, BTL@0x13e7, BUNKI@0x36 and 256 more scripts; read by BUNKI@0x36, BUNKIMOVE@0x63, SAVE@0x777. |
| `0x26b60` | recollection_running | high | investigation | Not 0 while the gallery shows a scene again: the menu key then ends the scene. Set by AFSC@0x320e, EXSC001@0x320e, EXSC002@0x320e, EXSC003@0x320e and 245 more scripts; read by AFSC@0x31a7, EXSC001@0x31a7, EXSC002@0x31a7, EXSC003@0x31a7 and 245 more scripts. |
| `0x26b63` | call_arg1 | high | investigation | The first argument of the small scripts that change one thing. ADDPOP and ADDMAPLV: which bases (the values here; 10 more make the second a percentage). ADDUNIT and ADDMORALE: the country. BUILDEN: the level. ADDCN: the country. Set by ADDUNIT@0x383, AFSC@0x9e33, ALLMAP@0x975, BUILD@0x69 and 18 more scripts; read by ADDCN@0xa, ADDMAPLV@0x0, ADDMORALE@0x0, ADDPOP@0x14 and 5 more scripts. Values: 1 all, 2 the player's, 3 one of all by chance, 4 one of the player's by chance, 5 one of the others' by chance, 6 the chosen base, 7 the target country's. |
| `0x26b64` | call_arg2 | high | investigation | The second. ADDPOP, ADDMAPLV and ADDMORALE: how much. ADDUNIT: the unit, 0 for one drawn by unit_country_weights. BUILDEN: the base. Set by ADDUNIT@0x388, AFSC@0xc1a1, ALLMAP@0x2ede, COMMITAFFAIR@0x219e and 14 more scripts; read by ADDMAPLV@0x5, ADDMORALE@0x5, ADDPOP@0x19, ADDUNIT@0x5 and 2 more scripts. |
| `0x28aa7` | scjump_moment | high | investigation | When SCJUMP is asked for scenes. Set by AFFAIR@0x1d66, ALLMAP@0x12cb, CHECKADV@0x56, GAMESTART@0x17d6 and 1 more script; read by SCJUMP@0x5. Values: 1 A new game's start and the end of a week's affairs, 2 The end of a break, 3 Before a battle the player is in, 4 After a plot, or after a battle the player was in, 5 After a map was taken, 6 When the player is back on the map. |
| `0x28aba` | scene_section | high | investigation | The section to show: SCSELECT runs the script of its number divided by 20 (0 to 19 SC000, 20 to 39 SC020 ...), and that script goes on to the section. Set by AFFAIR@0x1d53, ALLMAP@0x20a, CHECKADV@0x7d, EXSC001@0x4600 and 37 more scripts; read by CHECKADV@0x6f, EXSC005@0x376f, EXSC007@0x376f, SCSELECT@0x9b and 31 more scripts. |
| `0x28abf` | path_from | high | investigation | SEARCHMINPATH's start; 0 for where the legion of legion_arg is, or for its next place when that is the goal. Set by ALLMAP@0x1a71, GETPLOTTARGET@0x6f8, RTN_C015@0xcc, RTN_C016@0xcc and 22 more scripts; read by SEARCHMINPATH@0x8c. |
| `0x28ac0` | path_to | high | investigation | Its goal. Set by ALLMAP@0x16da, GETPLOTTARGET@0x6fd, RTN_C015@0xd1, RTN_C016@0xd1 and 21 more scripts; read by ALLMAP@0x19ff, MILITARY@0x8e, RTN_M025@0x11c, SEARCHMINPATH@0x26. |
| `0x28aca` | tutorial_part | med | investigation | Which part of TUTORIAL to show. Set by GAMESTART@0x17ce, TUTORIAL@0xcbb; read by BREAK@0x47d, CHECKADV@0x17c, EXSC004@0x51b6, EXSC005@0x57ef and 7 more scripts. |
| `0x28acc` | search_place | high | investigation | The place SEARCHLEG and CHECKZOC look for legions at. Set by ALLMAP@0x1405, MILITARY@0x93e, RTN_C003@0x24, RTN_C004@0x24 and 3 more scripts; read by CHECKZOC@0x73, SEARCHLEG@0x73. |
| `0x28acd` | chosen_map | high | investigation | The place a menu, a plot or a scene is about. Set by ADDMAPLV@0xb1, ADDPOP@0x148, ALLMAP@0x1166, BUILD@0x329 and 15 more scripts; read by ADDMAPLV@0x18f, ADDPOP@0x226, ALLMAP@0x2b88, ALLMAPMV@0x30 and 11 more scripts. |
| `0x310f3` | acting_country | high | investigation | The country a routine, a plot or a small script works for. Set by ADDCN@0x280, ALLMAP@0x108f, BTL@0x291, GAMESTART@0xac5 and 27 more scripts; read by ADDCN@0x5, ALLMAP@0x10fa, BTL@0x279, BUILD@0x1111 and 60 more scripts. |
| `0x310f4` | target_country | high | investigation | The country a plot is aimed at. Set by ALLMAP@0x1272, BTL@0x2735, BUILD@0x324, PLOT@0x1847 and 18 more scripts; read by ADDMAPLV@0x1c5, ADDPOP@0x25c, ALLMAP@0x12fd, BTL@0x2914 and 18 more scripts. |
| `0x31107` | chosen_item | high | investigation | The item chosen for a plot. Set by PLOTSELECT@0x8a8, PLOTSELECTSUB2@0x29c, RTN_C031@0x110, RTN_C032@0x78 and 11 more scripts; read by PLOT@0xb4d, PLOTMESEN@0x107c, PLOTSELECT@0xe27, SETNUMS@0x4b5. |
| `0x38e8b` | damage_skill | high | investigation | With which skill, 0 for a plain attack. Set by CALCBTL@0x22a7, PLOT@0x371d; read by CALCDMG@0xa. |
| `0x39a44` | plot_arg | high | investigation | The plot a menu, a routine or PLOT works on. Set by ALLMAP@0x1268, GETPLOTLIST@0xa, PLOTSELECT@0xc2, RTN_C031@0x19 and 11 more scripts; read by ALLMAP@0x12b1, BTL@0x19b4, BUILD@0xe8a, CHECKPLOT@0x1d and 17 more scripts. |
| `0x39a45` | plot_option | high | investigation | The answer to the last question, for a plot with several ways. Set by PLOTSELECT@0x4f1, RTN_C031@0x129, RTN_C032@0x91, RTN_C033@0xe9 and 9 more scripts; read by ALLMAP@0x1880, PLOT@0xe25, PLOTSELECT@0x4db. |
| `0x39a46` | plot_screen_step | low | investigation | Where the plot's menu stands. Set by PLOTSELECT@0x41a; read by BUILD@0x37, PLOTSELECTSUB1@0x441. |
| `0x3a088` | plot_choice_kind | high | investigation | The kind of choice GETPLOTTARGET works out: 0 a legion, 1 a unit of a legion that is not its general, 2 an item, 3 a labyrinth, 4 a country, 5 a base, 6 the legion it is aimed at, 7 an option. Set by GETPLOTTARGET@0x17, PLOTSELECT@0x3cd; read by BUILD@0x4df, GETPLOTTARGET@0x1f, PLOTSELECT@0x407, PLOTSELECTSUB1@0x722 and 1 more script. |
| `0x3f063` | labyrinth_now | high | investigation | The labyrinth a plot searches. Set by LABYRINTH@0x2bb, PLOTSELECT@0x8ad, RTN_C031@0x115, RTN_C032@0x7d and 10 more scripts; read by BTL@0xfe6, PLOT@0x1bd6, PLOTSELECT@0xe45. |
| `0x3f18f` | labyrinth_pictures | med | investigation | The picture of its name before a battle. Set by PLINIT@0x9f1; read by BTL@0x293e. |
| `0x69225` | legion_arg | high | investigation | The legion a routine or a small script works on. Set by ADDCN@0x213, ALLMAP@0x5f1, BTL@0x285, GAMECLEAR@0x3910 and 40 more scripts; read by ADDCN@0x0, ALLMAP@0x5f9, BTL@0x274, CHECKMV@0x5 and 54 more scripts. |
| `0x69226` | target_legion | high | investigation | The legion a plot is aimed at. Set by ALLMAP@0x1161, PLOT@0x209, PLOTSELECT@0x8bc, PLOTSELECTSUB1@0x497 and 12 more scripts; read by ALLMAP@0x18e9, ALLMAPMV@0xa, PLOT@0xfbc, PLOTMESEN@0x39ff and 5 more scripts. |
| `0x69227` | slot_arg | high | investigation | The slot of legion_arg it works on. Set by BTL@0x540, GAMECLEAR@0x393b, GAMESTART@0x113f, MILITARY@0x6cf and 16 more scripts; read by BTL@0x4e6, CLASSCHANGE@0x3b, GAMECLEAR@0x3943, GAMESTART@0x1147 and 7 more scripts. |
| `0x69229` | template_arg | high | investigation | The template ORGANIZE makes a legion of. Set by ADDCN@0x27b, BTL@0x3b2, GAMESTART@0xac0, PLOT@0x1629 and 18 more scripts; read by BTL@0x3d2, ORGANIZE@0x60. |
| `0x6bb2e` | organize_mode | med | investigation | What becomes of the units: REMOVEUNIT (and REMOVELEG, which calls it) gives them back to the country's reserve when it is not 0, and drops them when it is 0. For ORGANIZE 1 means that the country pays: its reserve, items, money and frames, and a legion that is there is filled up; 0 makes one out of nothing, and -1 does it without the sums after it. Set by ADDCN@0x20e, BTL@0x3d6, GAMECLEAR@0x3971, GAMESTART@0xacf and 23 more scripts; read by ORGANIZE@0x4b, REMOVEUNIT@0x1a. |
| `0x6bb2f` | organize_place | med | investigation | Where ORGANIZE sets the new legion down. Set by ADDCN@0x285, GAMESTART@0xaca, ORGANIZE@0x1046, PLOT@0x1633 and 18 more scripts; read by ORGANIZE@0xf96. |
| `0x6db3c` | side_formations | high | investigation | The formation of each side. Side 1 is the player's whenever the player or a friend is in the battle, side 0 the other; without them side 0 attacks. Set by SELECTFORM@0x2c2, BTL@0x156d, CALCBTL@0xaa4 and 1 more script; read by BTL@0x1ab7, SELECTFORM@0x66c, CALCBTL@0xa98, CALCDMG@0x1da7. |
| `0x6db3e` | battle_target_choice | med | investigation | Whom each unit goes for. Set by BTRTN@0x7f, RTN_B001@0x134, RTN_B002@0x292, RTN_B003@0x2be and 15 more scripts; read by CALCBTL@0xba9. |
| `0x6db46` | battle_order | high | investigation | The slots of the legion in the order they stand in the formation. Set by BTL@0x18cc, CALCBTL@0x2c7; read by SELECTFORM@0x2e1, BTL@0x43b, BTRTN@0xdd, CALCBTL@0x233 and 19 more scripts. |
| `0x6db50` | battle_legions | high | investigation | The two legions, by side. Set by BTL@0x14b, CALCBTL@0x11a; read by ALLMAP@0x2e7e, BTL@0xa3b, CALCBTL@0x9ae, SELECTFORM@0x2d5 and 19 more scripts. |
| `0x6db52` | battle_skill_choice | high | investigation | The skill each unit uses in this round, 0 for a plain attack; below 0 it retreats. Set by BTL@0xd70, RTN_B001@0x124, RTN_B002@0x282, RTN_B003@0x2ae and 21 more scripts; read by CALCBTL@0x51e. |
| `0x6db5a` | battle_target_sides | high | investigation | The side of the one each unit goes for. Set by BTL@0xd7c; read by CALCBTL@0x762. |
| `0x6db62` | battle_target_slots | high | investigation | Its slot. Set by BTL@0xd88; read by CALCBTL@0x772. |
| `0x6db7b` | action_skills | med | investigation | The skill of the action, from the first on. Set by CALCBTL@0x0; read by BTL@0x42d4. |
| `0x6db82` | battle_retreat | high | investigation | Below 0 once a side tries to retreat. Set by CALCBTL@0x6a4; read by BTL@0x10f7, CALCBTL@0x8b2. Values: -2 It did not, -1 It got away, and the battle ends. |
| `0x6db83` | action_sides | high | investigation | The side that acts. Set by CALCBTL@0x5, BTL@0x1038; read by BTL@0x1078. |
| `0x6db8b` | action_slots | high | investigation | The slot that acts. Set by CALCBTL@0xa; read by BTL@0x104a. |
| `0x6db93` | action_animations | high | investigation | The animation. Set by CALCBTL@0xf; read by BTL@0x4264. |
| `0x6db9b` | action_target_sides | high | investigation | The side it meets. Set by CALCBTL@0x14, BTL@0x6684; read by BTL@0x1061. |
| `0x6de0b` | battle_animation | high | investigation | The animation BTANINIT or MAPANIME plays. Set by AFSC@0x27fae, ALLMAP@0x2c7b, BTL@0x4230, CALCBTL@0x722 and 85 more scripts; read by BTANINIT@0x20ded, BTL@0x425a, CALCBTL@0x8f6, MAPANIME@0x176. |
| `0x70904` | moving_pictures | high | investigation | The four moving pictures BTANINIT set up for battle_animation: the picture of each. Set by BTANINIT@0x0, BTL@0x4dde; read by BTL@0x4388, MAPANIME@0x8a. |
| `0x70908` | moving_picture_blends | med | investigation | How each is drawn over the screen. Set by BTANINIT@0x5, BTL@0x4eb2; read by MAPANIME@0x3eb. |
| `0x70c44` | moving_picture_sounds | high | investigation | Two sounds it plays. Set by BTANINIT@0x2d, BTL@0x4ffd, MAPANIME@0x11e; read by BTL@0x4feb, MAPANIME@0x10c. |
| `0x70e5f` | damage_attacker_legion | high | investigation | Who attacks: the legion. Set by CALCBTL@0x22b3; read by CALCDMG@0x5c. |
| `0x70e60` | damage_attacker_slot | high | investigation | Who attacks: the slot. Set by CALCBTL@0x22b8; read by CALCDMG@0xec. |
| `0x70e61` | damage_place | high | investigation | Where. Set by CALCBTL@0x22d5, PLOT@0x374f; read by CALCDMG@0x234, PLOT@0x377f, RTN_B017@0xa6. |
| `0x70e62` | damage_target_legion | high | investigation | Whom: the legion. Set by CALCBTL@0x22c4, PLOT@0x3722; read by CALCDMG@0x76. |
| `0x70e63` | damage_target_slot | high | investigation | Whom: the slot. Set by CALCBTL@0x22c9, PLOT@0x3727; read by CALCDMG@0x98. |
| `0x71a1c` | routine_row | high | investigation | The routine that runs. Set by BTRTN@0xb4, CNRTN@0xc2, MVRTN@0x84; read by BTRTN@0x145, CNRTN@0xe6, MVRTN@0xa6, RTN_B002@0x0 and 72 more scripts. |
| `0x71a1d` | routine_step | high | investigation | Its step. Set by BTRTN@0x28b, CNRTN@0x226, MVRTN@0x1e6; read by RTN_B002@0x0, RTN_B003@0x0, RTN_B004@0x0, RTN_B005@0x0 and 69 more scripts. |
| `0x71a20` | battle_side | high | investigation | For a battle routine: the side, Set by BTRTN@0x84; read by BTRTN@0x8c, RTN_B001@0x74, RTN_B002@0xd9, RTN_B003@0x7a and 21 more scripts. |
| `0x71a21` | battle_side_legion | high | investigation | its legion, Set by BTRTN@0xa8; read by BTRTN@0xad, RTN_B001@0x0, RTN_B002@0x78, RTN_B003@0xa4 and 21 more scripts. |
| `0x71a22` | battle_side_slot | high | investigation | and the slot of the unit that decides. Set by BTRTN@0xe8; read by BTRTN@0x110, RTN_B001@0x0, RTN_B002@0x78, RTN_B003@0xa4 and 21 more scripts. |
| `0x7d5a6` | dictionary_entry | high | investigation | The character, term or thing whose text CHMES, TERMMES or IMMES shows. Set by MENU12@0xc4b, MENU6@0xec9, MENU9@0xc45; read by CHMES@0x18, IMMES@0x18, MENU12@0xc50, MENU6@0xece and 1 more script. |
| `0x7d92b` | gift_list | high | investigation | The list LIST draws from: 1 and 3 are the shop's offers, 2 and 4 to 7 what plots and affairs give. Set by AFSC@0x1fe97, ALLMAP@0x188e, COMMITAFFAIR@0x2ebe; read by COMMITAFFAIR@0x2ee9, LIST@0x2e, SHOP@0x8bc. |
| `0x804ec` | gift_drawn | high | investigation | The entry drawn. Set by LIST@0x5; read by COMMITAFFAIR@0x2ee9. |
| `0x804ed` | gifts_drawn | high | investigation | The twelve entries drawn for the shop. Set by LIST@0x0; read by LIST@0x1e4, SHOP@0x8a7. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x50b` | story_flags | high | investigation | The story's flags. Flag n below 900 is set by the scene section Gn as it begins, so it says that the section was shown; 900 and up are states the plots and scenes keep. Set by BREAK@0x154d, GAMESTART@0x76a, COMMITAFFAIR@0x3867, AFSC@0xc197 and 66 more scripts; read by SCJUMP@0x702, SS8100@0x3c1c, SS7220@0x4c3c, DECIDEAFFAIR@0x7dc and 103 more scripts. |
| `0x8f3` | break_flags | high | investigation | The break events' own flags, 0 to 99. SETBREAKFLAG sets them from break_event_flags_set. Set by BREAK@0x5ae, CHECKADV@0x43, EXSC001@0x3300, EXSC002@0x3300 and 45 more scripts; read by SS8001@0x3672, SS8010@0x3c67, SS8021@0x41e0, SS8201@0x49d2 and 65 more scripts. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | SAVE: scene_title as it was, for each slot. Kept in the shared profile. Set by AFFAIR@0x379, SAVE@0x7d8; read by AFFAIR@0x385, SAVE@0x7e4. |
| `GS 0x6f` | scene_title | high | investigation | The title of the scene shown, which SAVE writes beside a slot. Set by AFFAIR@0x0, AFSC@0x269cd, ALLMAP@0x4, EXSC001@0x376f and 130 more scripts; read by AFFAIR@0x380, SAVE@0x7df. |
| `GS 0x74` | choice_texts | med | investigation | The lines of the next question (choice_count). Set by AFSC@0x31ba, ALLMAP@0x46be, BREAK@0x492, BTL@0x597 and 256 more scripts; read by BUNKI@0x135, BUNKIMOVE@0x5, MES@0x73. |
| `GS 0xd8` | small_choice_texts | med | investigation | The lines of the small question. Set by SAVE@0x332; read by SBUNKI@0xad, SBUNKIMOVE@0x5. |
| `GS 0x4ca` | road_names | high | investigation | The roads' names. A place of a battle above 100 is a road's number and 100. Set by AMINIT@0x66d; read by BTL@0xfc0. |
| `GS 0x51a` | map_names | high | investigation | The places' names. Set by AMINIT@0x0; read by AFFAIR@0x19ce, ALLMAP@0x41e5, BTL@0xfcf, BUILD@0xc2e and 9 more scripts. |
| `GS 0x560` | break_event_titles | high | investigation | The titles of the break events. Set by BRINIT2@0xa; read by BREAK@0xbb3, MENU10@0xa3b and 1 more script. |
| `GS 0x628` | break_event_texts | med | investigation | Their lines. Set by BRINIT2@0xf; read by BREAK@0xec2, MENU10@0xa81 and 1 more script. |
| `GS 0x6f0` | break_event_notes | med | investigation | Their second lines. Set by BRINIT2@0x85; read by BREAK@0x106f, MENU10@0x1204. |
| `GS 0x7b8` | affair_titles | high | investigation | The affairs' titles. Set by AFINIT@0x0; read by AFFAIR@0x170b. |
| `GS 0xba0` | affair_texts | high | investigation | Their lines. Set by AFINIT@0x14; read by AFFAIR@0x189a. |
| `GS 0x1758` | country_names | high | investigation | The countries' names. Set by CNINIT2@0x0, PLOTMES@0x8ad4, PLOTMESEN@0x2175, PLOTMESEX@0x8445 and 1 more script; read by AFSC@0x8a51e, AFFAIR@0x1a3e, ALLMAP@0x3087, BTL@0x2802 and 16 more scripts. |
| `GS 0x176a` | country_leader_names | high | investigation | The names of who stands for each. Set by CNINIT2@0x5a, GAMESTART@0xab1; read by BUILD@0xd7b, BUILDSUB@0x894, PLOTMESEN@0x3305. |
| `GS 0x177c` | item_names | high | investigation | The items' names. Set by ITINIT@0x0; read by AFFAIR@0x193a, BTL@0x2f70, CLASSCHANGE@0xb0f, MENU3@0xa74 and 9 more scripts. |
| `GS 0x17e0` | item_texts | high | investigation | Their lines. Set by ITINIT@0x1e; read by MENU3@0x971, MILITARY@0x5b05, PLOTSELECTSUB2@0xdd6, SHOP@0x247f. |
| `GS 0x190c` | key_item_names | high | investigation | ITINIT: the names of the important things (key_item_had). Set by ITINIT@0x1068; read by AFFAIR@0x1a56, MENU9@0x5c8. |
| `GS 0x192b` | skill_names | high | investigation | The skills' names. Set by SPINIT@0x0, MENU8@0x127b; read by BTL@0x3c41, CLASSCHANGE@0xb96, MENU3@0xe31, MENU4@0xcae and 6 more scripts. |
| `GS 0x1a57` | skill_texts | high | investigation | Their lines. Set by SPINIT@0xa; read by MENU5@0x96f. |
| `GS 0x1ddb` | plot_names | high | investigation | The plots' names. Set by PLINIT@0x0; read by LABYRINTH@0x0, BUILD@0x1093, MENU4@0x5d7, PLOTMESEN@0x3a47 and 3 more scripts. |
| `GS 0x1e3f` | plot_texts | high | investigation | Their lines. Set by PLINIT@0x37; read by MENU4@0xa0c, PLOTSELECT@0x19de. |
| `GS 0x1f6b` | labyrinth_names | high | investigation | Their names. Set by PLINIT@0x9ec; read by BTL@0xfe6, LABYRINTH@0x3af, PLOT@0x1bea, PLOTSELECT@0xe45. |
| `GS 0x1f78` | unit_names | high | investigation | The units' names. Set by EBINIT@0x3c; read by AFFAIR@0x1988, AFSC@0x8a025, BTL@0x2d18, CLASSCHANGE@0x78b and 9 more scripts. |
| `GS 0x216c` | unit_texts | high | investigation | Their lines in the book. Set by EBINIT@0xc0; read by MENU8@0x1388. |
| `GS 0x2748` | unit_battle_names | med | investigation | The name a battle shows in place of unit_names, for a few. Set by EBINIT@0x7d; read by BTL@0x3bb8. |
| `GS 0x2940` | race_names | high | investigation | The races' names, 1 魔人 to 12 英雄. Set by INIT2@0x53; read by BTL@0x2f60, CLASSCHANGE@0xa59, MENU8@0xb40, MILITARY@0x395a and 2 more scripts. |
| `GS 0x294d` | item_kind_names | high | investigation | The names of item_kinds. Set by INIT2@0x94; read by MENU3@0xac1, MILITARY@0x5a11, PLOTSELECTSUB2@0xcf0, SHOP@0x2387. |
| `GS 0x2953` | skill_form_names | high | investigation | The names of skill_forms. Set by INIT2@0xad; read by MENU5@0xb02, PLOTSELECT@0x2343. |
| `GS 0x2956` | plot_kind_names | high | investigation | The names of plot_kinds. Set by INIT2@0xb7; read by MENU4@0xb84. |
| `GS 0x295b` | map_type_names | high | investigation | The names of map_types. Set by INIT2@0xd0, BUILD@0x3dd, BUILDSUB@0x342; read by ALLMAP@0x41fc, BTL@0x3415, BUILD@0x40d, BUILDSUB@0x372 and 1 more script. |
| `GS 0x2965` | relation_names | high | investigation | The names of country_relations. Set by INIT2@0xfd; read by ALLMAP@0x42f6, BUILD@0x445, BUILDSUB@0x3aa, MENU1@0xc19. |
| `GS 0x296c` | wind_names | high | investigation | The winds' names. Set by INIT2@0x157; read by AFFAIR@0x1325, MENU@0x622, SAVE@0x1da1. |
| `GS 0x2977` | difficulty_names | med | investigation | The names of the difficulties and of what follows them in the menus. Set by INIT2@0x18e; read by MENU@0x5ea, SAVE@0x1d8a. |
| `GS 0x2984` | item_rank_names | high | investigation | The names of item_ranks. Set by INIT2@0x1a2; read by MENU3@0xb23, MILITARY@0x5a3c, PLOTSELECTSUB2@0xd1b, SHOP@0x23b6. |
| `GS 0x298a` | legion_ordinal_names | high | investigation | INIT2: 第一軍 to 第十軍, by a legion's number modulo ten. Set by INIT2@0x120; read by MILITARY@0x4706, BTL@0xd4d, MENU2@0x96a, PLOTMES@0x8ab3 and 6 more scripts. |
| `GS 0x2995` | formation_texts | high | investigation | What MENU11 says of it. Set by FOINIT@0x6e; read by MENU11@0x1cee. |
| `GS 0x29b8` | character_names | high | investigation | The characters' names. Set by IFINIT@0x0; read by MENU6@0x665. |
| `GS 0x2a1c` | term_names | high | investigation | The terms' names. Set by IFINIT@0x3f7; read by MENU12@0x5ce. |
| `GS 0x2a80` | start_option_texts | high | investigation | Its lines. Set by EXINIT@0xa; read by GAMESTART@0x16f8. |
| `GS 0xe3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xe9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xea` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xeb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xec` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xed` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xee` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xef` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xf9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xfa` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xfb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xfc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xfd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xfe` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0xff` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x100` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x101` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x102` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x103` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x104` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x105` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x106` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x107` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x108` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x109` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x10f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x110` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x111` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x112` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x113` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x114` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x115` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x116` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x117` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x118` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x119` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x11f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x120` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x121` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x122` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x123` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x124` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x125` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x126` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x127` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x128` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x129` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x12f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x130` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x131` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x132` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x133` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x134` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x135` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x136` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x137` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x138` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x139` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x13f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x140` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x141` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x142` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x143` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x144` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x145` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x146` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x147` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x148` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x149` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x14f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x150` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x151` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x152` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x153` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x154` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x155` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x156` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x157` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x158` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x159` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x15f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x160` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x162` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x163` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x164` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x165` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x166` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x167` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x168` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x169` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x16f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x170` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x171` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x172` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x173` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x174` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x175` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x176` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x177` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x178` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x179` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x17f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x180` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x181` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x182` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x183` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x184` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x185` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x186` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x187` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x188` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x189` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x18f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x190` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x191` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x192` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x193` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x194` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x195` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x196` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x197` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x198` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x199` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x19f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1a9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1aa` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ab` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ac` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ad` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ae` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1af` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1b9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ba` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1bb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1bc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1bd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1be` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1bf` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1c9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ca` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1cb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1cc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1cd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ce` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1d9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1da` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1db` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1dc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1dd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1de` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1df` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1e9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ea` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1eb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ec` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ed` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ee` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ef` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1f9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1fa` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1fb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1fc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1fd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1fe` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x1ff` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x200` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x201` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x202` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x203` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x204` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x205` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x206` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x207` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x208` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x209` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x20f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x210` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x211` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x212` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x213` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x214` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x215` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x216` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x217` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x218` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x219` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x21f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x220` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x221` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x222` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x223` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x224` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x225` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x226` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x227` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x228` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x229` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x22f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x230` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x231` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x232` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x233` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x234` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x235` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x236` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x237` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x238` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x239` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x23a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x23b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x23c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x23e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x23f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x240` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x241` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x242` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x243` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x244` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x245` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x246` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x247` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x248` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x249` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x24f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x250` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x251` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x252` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x253` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x254` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x255` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x256` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x257` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x258` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x259` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x25f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x260` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x261` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x262` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x263` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x264` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x265` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x266` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x267` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x268` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x269` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x26f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x270` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x271` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x272` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x273` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x274` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x275` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x276` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x277` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x278` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x279` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x27f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x280` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x281` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x282` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x283` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x284` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x285` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x286` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x287` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x288` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x289` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x28f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x290` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x291` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x292` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x293` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x294` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x295` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x296` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x297` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x298` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x299` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29a` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29b` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29c` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29d` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29e` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x29f` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2a9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2aa` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ac` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ad` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ae` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2af` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2b9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ba` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2bb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2bc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2bd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2be` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2bf` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2c9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ca` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2cb` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2cc` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2cd` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2ce` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2cf` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d0` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d1` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d2` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d3` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d4` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d5` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d6` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d7` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d8` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2d9` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2da` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x2db` | — | med | auto-shape | string-table (written by CGINIT) |
| `GS 0x4cb` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4cc` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4cd` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4ce` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4cf` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4d0` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x4d7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4df` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e1` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e2` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e3` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e4` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e6` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4e9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4ea` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4eb` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4ec` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4ed` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4ee` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x4fd` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x4ff` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x500` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x501` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x503` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x504` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x505` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x507` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x50c` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x50d` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x50e` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x50f` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x510` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x511` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x512` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x513` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x514` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x515` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x51b` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x51c` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x51d` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x51e` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x51f` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x520` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x521` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x522` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x523` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x524` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x525` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x526` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x527` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x528` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x529` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52a` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52b` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52c` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52d` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52e` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x52f` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x530` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x531` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x532` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x533` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x534` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x535` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x536` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x539` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53a` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53b` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53c` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53d` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53e` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x53f` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x540` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x541` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x542` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x543` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x544` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x545` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x546` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x547` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x548` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x549` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54a` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54b` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54c` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54d` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54e` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x54f` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x550` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x551` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x552` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x553` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x554` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x555` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x556` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x557` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x558` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x559` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x55a` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x55b` | — | med | auto-shape | string-table (written by AMINIT) |
| `0x561` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x562` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x563` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x564` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x565` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x566` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x567` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x568` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x569` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x56a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x56b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x56c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x56d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x56e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x56f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x570` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x571` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x572` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x573` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x574` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x575` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x576` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x577` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x578` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x579` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x57f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x580` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x581` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x582` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x583` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x584` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x585` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x586` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x587` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x588` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x589` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x58f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x590` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x591` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x592` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x593` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x594` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x595` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x596` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x597` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x598` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x599` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x59f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5a0` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a1` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a2` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a3` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a4` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a5` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a6` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a7` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a8` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5a9` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5aa` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5ab` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5ac` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5ad` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5ae` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5af` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b0` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b1` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b2` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b3` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b4` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b5` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5b6` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5b7` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5b8` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5b9` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5ba` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5bb` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5bc` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5bd` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5be` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5bf` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c0` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c1` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c2` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c3` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c4` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5c5` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5c6` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5c7` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5c8` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5c9` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5ca` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5cb` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5cc` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5cd` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5ce` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5cf` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5d0` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5d1` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5d2` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d3` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d4` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d5` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d6` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d7` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d8` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5d9` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5da` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5db` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5dc` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5dd` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5de` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x5df` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x5e0` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x629` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x62f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x630` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x631` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x632` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x633` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x634` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x635` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x636` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x637` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x638` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x639` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x63a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x63b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x63c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x63d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x63e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x63f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x640` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x641` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x642` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x643` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x644` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x645` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x646` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x647` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x648` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x649` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x64a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x64b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x64c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x64d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x64e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x64f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x650` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x651` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x652` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x653` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x654` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x655` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x656` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x657` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x658` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x659` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x65a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x65b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x65c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x65d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x65e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x65f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x660` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x661` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x662` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x663` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x664` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x665` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x666` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x667` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x668` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x669` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x66f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x670` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x671` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x672` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x673` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x674` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x675` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x676` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x677` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x678` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x679` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x67a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x67b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x67c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x67d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x67e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x695` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f1` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f2` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f3` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f4` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f5` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f6` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f7` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f8` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6f9` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6fa` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6fb` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6fc` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6fd` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6fe` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x6ff` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x700` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x701` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x702` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x703` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x704` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x705` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x706` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x707` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x708` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x709` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x70f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x710` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x711` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x712` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x713` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x714` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x715` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x716` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x717` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x718` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x719` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x71f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x720` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x721` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x722` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x723` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x724` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x725` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x726` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x727` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x728` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x729` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x72f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x730` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x731` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x732` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x733` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x734` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x735` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x736` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x737` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x738` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x739` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73a` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73b` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73c` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73d` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73e` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x73f` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x740` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x741` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x742` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x743` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x744` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x745` | — | med | auto-shape | string-table (written by BRINIT2) |
| `GS 0x746` | — | med | auto-shape | string-table (written by BRINIT2) |
| `0x7b9` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7ba` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7bb` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7bc` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7bd` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7be` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7bf` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7c0` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7c1` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7c2` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7c3` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7c5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7c6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7c7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7c8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7c9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7ca` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7cb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7cd` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x7ce` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7cf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7d9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7da` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7db` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7dc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7dd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7de` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7df` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7e9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7ef` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7f9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7fa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7fb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7fd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7fe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x7ff` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x800` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x801` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x803` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x804` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x808` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x809` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x80c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x80d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x80e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x80f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x810` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x811` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x813` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x814` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x816` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x817` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x818` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x81b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x81c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x81d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x81e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x81f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x820` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x821` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x822` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x823` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x824` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x825` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x826` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x827` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x828` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x829` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x82f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x830` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x831` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x832` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x833` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x835` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x836` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x837` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x838` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x839` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x83f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x840` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x841` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x842` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x843` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x844` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x845` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x846` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x847` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x848` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x849` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x84f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x850` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x851` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x852` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x853` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x854` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x855` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x856` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x857` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x859` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x85a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x85b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x85c` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x85d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x85e` | — | med | auto-shape | string-table (written by AFINIT) |
| `0x85f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x860` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x861` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x862` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x863` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x86c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x86d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x86e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x86f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x870` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x880` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xba9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbaa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbab` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbac` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbad` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbae` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbaf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbb9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbba` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbbb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbbc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbbd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbbe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbbf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbc9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbca` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbcb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbcc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbcd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbce` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbcf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbd9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbda` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbdb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbdf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbe9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbea` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbeb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbec` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbed` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbee` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbef` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbf9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbfa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbfb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbfc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbfd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbfe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xbff` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc00` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc01` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc02` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc03` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc04` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc05` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc06` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc07` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc08` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc09` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc0f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc10` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc11` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc12` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc13` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc14` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc15` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc16` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc17` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc18` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc19` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc1f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc20` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc21` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc22` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc23` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc24` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc25` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc26` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc27` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc28` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc29` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc2f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc30` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc31` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc32` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc33` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc34` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc35` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc45` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc46` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc47` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc48` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc49` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc4f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc51` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc52` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc54` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc55` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc57` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc58` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc5a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc5b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc63` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc64` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc65` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc66` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc67` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc68` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc69` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc6a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc6b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc6f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc70` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc71` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc72` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc73` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc74` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc75` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc76` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc77` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc78` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc79` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc7a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc7b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc7c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc7d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc81` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc82` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc83` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc84` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc85` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc86` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc90` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc91` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc92` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc93` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc94` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc95` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc9c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc9d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc9e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xc9f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xca9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcaa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcab` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcac` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcad` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcb6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcba` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcbb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcbc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcbd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcbe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcbf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcc0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcc1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcc2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcc9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcca` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xccc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xccd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xccf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcd9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcdb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcdc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcde` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcdf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xce8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcea` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xceb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xced` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcee` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcf9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcfa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcfc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcfd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xcff` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd00` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd02` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd03` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd05` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd06` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd08` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd09` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd0b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd0c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd0e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd0f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd11` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd12` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd17` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd18` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd1a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd1b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd1d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd1e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd20` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd21` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd23` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd24` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd26` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd27` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd29` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd2a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd2c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd2d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd2f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd30` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd32` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd33` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd35` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd36` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd38` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd39` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd3b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd3c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd3e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd3f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd41` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd42` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd44` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd45` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd47` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd48` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd4a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd4b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd4d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd4e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd50` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd51` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd53` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd54` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd56` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd57` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd59` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd5a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd5c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd5d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd5f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd60` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd62` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd63` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd65` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd66` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd68` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd69` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd6b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd6c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd6e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd6f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd71` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd72` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd74` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd75` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd77` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd78` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd7a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd7b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd7d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd7e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd83` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd84` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd86` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd87` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd8c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd8d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd8f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd90` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd92` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd93` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xd9e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xd9f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xda1` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdbc` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdbd` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdbe` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdbf` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc0` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc1` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc2` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc3` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc4` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc5` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc6` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc7` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdc8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xdc9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xdca` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdf8` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdf9` | — | med | auto-shape | string-table (written by AFINIT) |
| `0xdfa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1759` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175a` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175b` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175c` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175d` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175e` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x175f` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1760` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1761` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1762` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1763` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1764` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1765` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1766` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1767` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1768` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1769` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x176b` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x176c` | — | med | auto-shape | string-table (written by CNINIT2) |
| `0x176d` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x176e` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x176f` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1770` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1771` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1772` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1773` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1774` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1775` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1776` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1777` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1778` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x1779` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x177a` | — | med | auto-shape | string-table (written by CNINIT2) |
| `GS 0x177b` | — | med | auto-shape | string-table (written by CNINIT2) |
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
| `GS 0x17e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1801` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1802` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1804` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1808` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x180e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1810` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1811` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1813` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1814` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1816` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1817` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1819` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1820` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1822` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1823` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1825` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1826` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1828` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1829` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x182b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x182c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x182e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x182f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1831` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1832` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1834` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1835` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1837` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1838` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1840` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1843` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1844` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1846` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x184f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1856` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1858` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1859` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x185f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1861` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1862` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1864` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1865` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1867` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1868` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1870` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1871` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1873` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1874` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1876` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1877` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x187f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1880` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1882` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1883` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1885` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1886` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1888` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1894` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1895` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1897` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1898` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1912` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1915` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1920` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1924` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1925` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1926` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1927` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1928` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1929` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x192d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x192e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x192f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1930` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1931` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1932` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1933` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1934` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1935` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1936` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x193b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x193c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x193d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x193e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x193f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1940` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1941` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1942` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1943` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1944` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1945` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1946` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1947` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x194f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1950` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1951` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1952` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1953` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1954` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1955` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1956` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1957` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1958` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1959` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x195f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1960` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1961` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1962` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1963` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1964` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1965` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1966` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1967` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1968` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1969` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x196f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1976` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1977` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1978` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1979` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x197f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1980` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1981` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1982` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1983` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1985` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1986` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1987` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1988` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x198f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1990` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1991` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1992` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1993` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x199c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x199d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x199e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x199f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19a9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19aa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19af` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19b7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19b8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19b9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19bb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19bc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19bd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19be` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19bf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19c9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ca` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19cb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19cc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19cd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19cf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19d9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19da` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19db` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19dc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19dd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19e0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19e1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19e9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ea` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19eb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ec` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ed` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19ee` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19f6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19f7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19f8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19f9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19fa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19fb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19fc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x19fd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a07` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a08` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a09` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a0a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a0b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a0c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a26` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a27` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a28` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a29` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a2a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a2b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a2c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a2d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a5a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a5b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a5d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a5e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a60` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a61` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a63` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a64` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a66` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a67` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a69` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a6a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a6c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a6d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a6f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a70` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a72` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a73` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a75` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a76` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a78` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a79` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a87` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a88` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a8a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a8b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a8d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a8e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a90` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a91` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a93` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a94` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a95` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a96` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a97` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a98` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a99` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a9a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a9c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a9d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1a9f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aa9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ab4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ab7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1abb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1abd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ac0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ac3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ac6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ac9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1acc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1acd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1acf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ad8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1adb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ade` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ae1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ae4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ae7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aea` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aed` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1af0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1af3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1af6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1af9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1afc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1afd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1aff` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b02` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b05` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b08` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b0b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b0c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b0e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b0f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b11` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b14` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b17` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b1a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b1d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b1e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b20` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b23` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b38` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b3b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b3e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b41` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b44` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b47` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b4a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b4d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b50` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b53` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b56` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b59` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b5c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b5d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b5f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b60` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b65` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b66` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b68` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b6b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b6e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b83` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b86` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b89` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b8c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b8d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b8f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1b90` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1baa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1baf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bb9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bbc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bbd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bbe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bbf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bc9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bcb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bcc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bcf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bd9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bda` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bdb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bdd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bde` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1be0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1be1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1be3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1be4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1be5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bfb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bfc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bfe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1bff` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c01` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c02` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c04` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c05` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c07` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c08` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c0a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c0b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c0d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c0e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c0f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c10` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c11` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c12` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c13` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c14` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c15` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c16` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c17` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c19` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c1f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c20` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c21` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c22` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c23` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c24` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c25` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c26` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c28` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c29` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c2b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c2c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c2e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c2f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c30` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c31` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c32` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c34` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c35` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c36` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c37` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c3a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c3d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c40` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c43` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c46` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c49` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c4a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c4c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c4d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c4f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c50` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c52` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c53` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c55` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c56` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c5b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c5c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c5d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c5e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c5f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c61` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c64` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c67` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c6f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c76` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c77` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c78` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c79` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c7a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c7b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c91` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c92` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c94` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c95` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c97` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c98` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c99` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c9a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c9b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c9d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1c9e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ca0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ca1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ca2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cb8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cb9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cbb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cbc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cbd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cbe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cbf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cc8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cca` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ccb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ccc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ccd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ccf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ceb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cec` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ced` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cee` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cef` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cf8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cfa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cfb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1cfc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d48` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d49` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d4f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d50` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d51` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d52` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d53` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d54` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d55` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d56` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d57` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d58` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d59` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1d5f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x1ddc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ddd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dde` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ddf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1de9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dea` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1deb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dec` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ded` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dee` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1def` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1df9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dfa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dfb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dfc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dfd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dfe` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1dff` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e00` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e01` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e02` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e03` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e04` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e05` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e06` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e07` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e08` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e09` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e0a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e0b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e42` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e43` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e44` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e45` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e46` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e47` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e48` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e49` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e4f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e50` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e51` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e52` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e53` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e54` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e55` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e56` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e57` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e58` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e59` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e5f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e60` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e61` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e62` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e63` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e64` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e65` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e66` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e67` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e68` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e69` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e6f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e70` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e71` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e72` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e73` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e74` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e75` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e76` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e77` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e78` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e79` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e7f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e80` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e81` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e82` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e83` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e84` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e85` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e86` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e87` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e88` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e89` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e8f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e90` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e91` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e92` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e93` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e94` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e95` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e96` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e97` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e98` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e99` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1e9f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ea9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eaa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eab` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eac` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ead` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eae` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eaf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eb9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eba` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ebb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ebc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ebd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ebe` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ebf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ec9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1eca` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ecb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ecc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ecd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ece` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ecf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ed0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1ed1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f70` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f71` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f73` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f7f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f80` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f81` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f82` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f84` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f85` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f87` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f88` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f89` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f91` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f92` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f93` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f94` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f95` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f96` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f98` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f99` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1f9f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fa9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1faa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1faf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fb9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fbb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fbc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fbd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fbe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fbf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fc9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fcb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fcc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fcd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fcf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fdb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fdc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fdd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fde` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fdf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fe9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1feb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ff0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ff1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ff2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ff3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ffa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ffb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ffc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ffd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1ffe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1fff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2000` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2001` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2002` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2003` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2004` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2005` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2006` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2007` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2008` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2009` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x200a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x200b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x200f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2010` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2011` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2012` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2013` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2014` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2015` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x201f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2020` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2021` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2022` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2023` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2024` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2025` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2026` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2027` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2028` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2029` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x202f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2030` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2031` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2032` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2033` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2034` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2035` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2036` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2037` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2038` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2039` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x203f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2040` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2041` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2042` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2043` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2044` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2045` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2046` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2047` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2048` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2049` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x204f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2050` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2051` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2052` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2053` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2054` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2055` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2056` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2057` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2058` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2059` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x205f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2060` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2061` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2062` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2063` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2064` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2065` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2066` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2067` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2068` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x206a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x206c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x206d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x206e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x206f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2070` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2071` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2072` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2073` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2074` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2075` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2076` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2077` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2078` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2079` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x207a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x207b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x207c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x208d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x208e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x208f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2090` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2091` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2092` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2093` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2094` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2095` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2096` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2097` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2098` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x209f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x216f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2170` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2171` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2172` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2173` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2174` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2175` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2176` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2177` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2178` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2179` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x217f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2180` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2181` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2182` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2183` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2184` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2185` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2186` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2187` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2188` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2189` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x218f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2190` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2191` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2192` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2193` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2194` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2195` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2196` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2197` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2198` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2199` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x219a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x219c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x219d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x219e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x219f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x21ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2200` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2201` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2202` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2203` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2204` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2205` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2206` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2207` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2208` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2209` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x220f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2210` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2211` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2212` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2213` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2214` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2215` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2216` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2217` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2218` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2219` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x221f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2220` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2221` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2222` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2223` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2224` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2225` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2226` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2227` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2228` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2229` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x222f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2230` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2231` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2232` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2233` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2234` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2235` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2236` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2237` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2238` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2239` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x223f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2240` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2241` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2242` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2243` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2244` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2245` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2246` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2247` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2248` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x224f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2250` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2251` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2252` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2253` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2254` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2255` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2256` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2257` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2258` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2259` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x225f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2260` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2261` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2262` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2263` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2264` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2265` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2266` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2267` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2268` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2269` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x226f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2270` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2271` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2272` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2273` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2274` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2275` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2276` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2277` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2278` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2279` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x227f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2280` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2281` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2282` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2283` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2284` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2285` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2286` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2287` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2288` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2289` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x228f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2290` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2291` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2292` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2293` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2294` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2295` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2296` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2297` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2298` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2299` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x229f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x22ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2300` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2301` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2302` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2303` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2304` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2305` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2306` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2307` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2308` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2309` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x230f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2310` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2311` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2312` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2313` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2314` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2315` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2316` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2317` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2318` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2319` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x231f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2320` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2321` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2322` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2323` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2324` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2325` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2326` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2327` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2331` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2332` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2333` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2334` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2335` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2336` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2337` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2338` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2339` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x233f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2340` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2341` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2342` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2343` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2344` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2345` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2352` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2353` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2354` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2355` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2356` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2357` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2358` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2359` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x235f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2360` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2361` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2362` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2363` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2364` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2365` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2366` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2367` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2368` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2369` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x236f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2370` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2371` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2372` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2373` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2374` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2375` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2376` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2377` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2378` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2379` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x237f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2380` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2381` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2382` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2383` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2384` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2385` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2386` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2387` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2388` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2389` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x238f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2390` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2391` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2392` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2393` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2394` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2395` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2396` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2397` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2398` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2399` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x239f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x23ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2400` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2401` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2402` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2403` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2404` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2406` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2407` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2408` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2409` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x240f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2410` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2411` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2412` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2413` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2414` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2415` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2416` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2417` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2418` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2419` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x241f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2420` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2421` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2422` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2423` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2424` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2425` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2426` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2427` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2428` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2429` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x242f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2430` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2431` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2432` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2433` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2434` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2435` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2436` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2437` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2438` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2439` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x243f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2440` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2441` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2442` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2443` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2444` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2448` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2449` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x244f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2450` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2452` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2453` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2454` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2455` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2456` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2457` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2458` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2459` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x245f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2460` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2461` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2462` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2463` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2464` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2465` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2466` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2467` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2468` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2469` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x246f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2470` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2471` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2472` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2473` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2474` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2475` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2476` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2477` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2478` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2479` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x247a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x24e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2749` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x274f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2750` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2751` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2752` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2753` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2754` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2755` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2756` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2757` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2758` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2759` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x275f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2760` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2761` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2762` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2763` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2764` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2765` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2766` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2767` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2768` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2769` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x276f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2770` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2771` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2772` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2773` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2774` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2775` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2776` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2777` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2778` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2779` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x277f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2780` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2781` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2782` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2783` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2784` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2785` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2786` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2787` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2788` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2789` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x278f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2790` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2791` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2792` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2793` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2794` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2795` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2796` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2797` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2798` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2799` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x279f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x27ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2800` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2801` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2802` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2803` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2804` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2805` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2806` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2807` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2808` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2809` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x280f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2810` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2811` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2812` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2813` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2814` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2815` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2816` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2817` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2818` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2819` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x281f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2820` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2821` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2822` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2823` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2824` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2825` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2826` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2827` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2828` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2829` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x282f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2830` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2831` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2832` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2833` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2834` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2835` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2836` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2837` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2838` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2839` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x283a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x283c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x283d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x283e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x283f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2840` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2841` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2842` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2843` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2844` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2845` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2846` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2847` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2848` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2849` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x284a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x284b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x284c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x285d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x285e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x285f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2860` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2861` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2862` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2863` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2864` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2865` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2866` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2867` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x2868` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x286f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x293c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x293d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x293e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x293f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2941` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2942` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2943` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2944` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2945` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2946` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2947` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2948` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2949` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x294a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x294b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x294c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x294e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x294f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2950` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2951` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2952` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2954` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2955` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2957` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2958` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2959` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x295a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x295c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x295d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x295e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x295f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2960` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2961` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2962` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2963` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2964` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2966` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2967` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2968` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2969` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x296a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x296b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x296d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x296e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x296f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2970` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2971` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2972` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2973` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2974` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2975` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2976` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2978` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2979` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x297a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2985` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2986` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2987` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2988` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2989` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x298b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x298c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x298d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x298e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x298f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2990` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2991` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2992` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2993` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2994` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x2996` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x2997` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x2998` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x2999` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299e` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x299f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a0` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a1` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a2` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a3` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a4` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a5` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a6` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a7` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a8` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29a9` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29aa` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29ab` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29ac` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29ad` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29ae` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29af` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b0` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b1` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b2` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b3` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b4` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b5` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b6` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b7` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x29b9` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29ba` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29bb` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29bc` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29bd` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29be` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29bf` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c0` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c1` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c2` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c3` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c4` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c5` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c6` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c7` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c8` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29c9` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29ca` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29cb` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29cc` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29cd` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29ce` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29cf` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d0` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d1` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d2` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d3` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d4` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d5` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d6` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d7` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d8` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29d9` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29da` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29db` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29dc` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29dd` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29de` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29df` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e0` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e1` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e2` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e3` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e4` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e5` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e6` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e7` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e8` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x29e9` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a1d` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a1e` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a1f` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a20` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a21` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a22` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a23` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a24` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a25` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a26` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a27` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a28` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a29` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2a` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2b` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2c` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2d` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2e` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a2f` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a30` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a31` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a32` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a33` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a34` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a35` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a36` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a37` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a38` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a39` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3a` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3b` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3c` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3d` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3e` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a3f` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a40` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a41` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a42` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a43` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a44` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a45` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a46` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a47` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a48` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a49` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4a` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4b` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4c` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4d` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4e` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a4f` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a50` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a51` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a52` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a53` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a54` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a55` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a56` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a57` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a58` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a59` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5a` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5b` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5c` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5d` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5e` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a5f` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a60` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a61` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a62` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a63` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a64` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a65` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a66` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a67` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a68` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a69` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a6a` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a6b` | — | med | auto-shape | string-table (written by IFINIT) |
| `GS 0x2a89` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a8f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a92` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a93` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a94` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a95` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a96` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a97` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a98` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a9b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a9c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a9d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a9e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2a9f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa4` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa5` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aa9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aaa` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aad` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aae` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aaf` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab3` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ab9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aba` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2abb` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2abc` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2abd` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2abe` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2abf` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac3` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac4` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac5` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ac9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aca` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2acb` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2acc` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2acd` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ace` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2acf` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad3` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad4` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad5` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ad9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ada` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2adb` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2adc` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2add` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ade` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2adf` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae3` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae4` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae5` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2ae9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aea` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aeb` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aec` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aed` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aee` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aef` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af0` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af1` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af2` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af3` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af4` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af5` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af6` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af7` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af8` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2af9` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2afa` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2afb` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2afc` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2afd` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2afe` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2aff` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b00` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b01` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b02` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b03` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b04` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b05` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b06` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b07` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b08` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b09` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b0f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b10` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b11` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b12` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b13` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b14` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b15` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b16` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b17` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b18` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b19` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b1f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b20` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b21` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b22` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b23` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b24` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b25` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b26` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b27` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b28` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b29` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b2b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b2c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b2d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b2e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b2f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b30` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b31` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b32` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b33` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b34` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b35` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b36` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b37` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b38` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b39` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b3f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b40` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b41` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b42` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b43` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b44` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b45` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b46` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b47` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b48` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b49` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b4a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b4b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b4c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b4d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b4f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b50` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b51` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b52` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b53` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b54` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b55` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b56` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b57` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b58` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b59` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b5f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b61` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b62` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b63` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b64` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b65` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b66` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b67` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b68` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b69` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b6f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b70` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b71` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b72` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b73` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b74` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b75` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b76` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b77` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b78` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b79` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7c` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7d` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7e` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b7f` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b80` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b81` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b82` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b83` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b84` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b85` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b86` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b87` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b88` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b89` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b8a` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b8b` | — | med | auto-shape | string-table (written by EXINIT) |
| `GS 0x2b8c` | — | med | auto-shape | string-table (written by EXINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3` | options_initialized | high | investigation | 1 once the options were stored in the shared profile: SYSTEM3 writes their defaults on the first run and reads them back on every other. Set by CALLBACK_LOAD@0x8d, SYSTEM3@0x9b; read by CALLBACK_LOAD@0x90, SYSTEM3@0x9e. |
| `0x16` | read_messages_skipped_only | high | investigation | 1 lets the skip run over messages already read alone. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x980, SYSTEM3@0xdb; read by AFSC@0xce4, CONFIG@0x985, EXSC001@0xce4, EXSC002@0xce4 and 245 more scripts. |
| `0x4d3` | save_questions_shown | high | investigation | 1 makes SAVE ask before it saves over, loads or deletes. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x746, SYSTEM3@0xab; read by CONFIG@0x74b, SAVE@0x324, SYSTEM3@0x10a. |
| `0x4ef` | scene_background_shown | high | investigation | 1 while a background picture stands on surface 5 over the frame picture. Set by AFFAIR@0x9d9, AFSC@0x7efc, ALLMAP@0x72e, EXSC001@0x339d and 188 more scripts; read by AFSC@0x1f5, BREAK@0x2246, BUNKI@0xca1, CALLBACK_LOAD@0x25f and 255 more scripts. |
| `0x4f2` | portrait_lower_shown | high | investigation | 1 while a portrait stands beside the lower message window. Set by AFFAIR@0x9e6, AFSC@0x3e5b, ALLMAP@0x73b, EXSC001@0x33aa and 192 more scripts; read by AFSC@0x3f8, BREAK@0x2449, BUNKI@0xea4, CALLBACK_LOAD@0x462 and 255 more scripts. |
| `0x4f3` | portrait_upper_shown | high | investigation | 1 while a portrait stands beside the upper message window. Set by AFFAIR@0x9f3, AFSC@0x83d1, ALLMAP@0x748, EXSC001@0x33b7 and 192 more scripts; read by AFSC@0x468, BREAK@0x24b9, BUNKI@0xf14, CALLBACK_LOAD@0x4d2 and 255 more scripts. |
| `0x4f4` | portrait_lower_drawn | high | investigation | 0 from the load of a new portrait until the fade that shows it. No script reads it. Set by AFFAIR@0x9eb, AFSC@0x342e, ALLMAP@0x740, CALLBACK_LOAD@0x165 and 195 more scripts. |
| `0x4f5` | portrait_upper_drawn | high | investigation | The same for the upper window. Set by AFFAIR@0x9f8, AFSC@0x3433, ALLMAP@0x74d, CALLBACK_LOAD@0x16a and 195 more scripts. |
| `0x4f9` | window_buttons_shown | high | investigation | 1 shows the four buttons at the message window's lower right and lets them be pressed. Both choices of メッセージウィンドウの装飾 set 1. An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0x9d, CONFIG@0x872, SYSTEM3@0xa5 and 1 more script; read by AFSC@0x5b, BREAK@0x256f, BUNKI@0xfca, CALLBACK_LOAD@0x588 and 257 more scripts. |
| `0x4fa` | window_frame_shown | high | investigation | メッセージウィンドウの装飾: 1 draws the message window's frame. An option of CONFIG, kept in the shared profile. Set by CALLBACK_LOAD@0xa0, CONFIG@0x877, SYSTEM3@0xa8; read by AFFAIR@0x11cd, AFSC@0x3cd, BREAK@0x241e, BUNKI@0xe79 and 260 more scripts. |
| `0x4fb` | effects_skipped | high | investigation | 画面切り替えフェード: 1 (OFF) shows pictures and menus at once instead of fading them. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x6e2, SYSTEM3@0xb4; read by AFFAIR@0x5a5, AFSC@0x340a, BUILD@0x30, CONFIG@0x6e7 and 197 more scripts. |
| `0x502` | window_button_pointed | high | investigation | 1 while the pointer is on one of the window's four buttons, which then shows its name. Set by AFFAIR@0x97b, AFSC@0x108, ALLMAP@0x6d0, EXSC001@0x108 and 251 more scripts; read by AFSC@0x554, BREAK@0x25a5, BUNKI@0x1000, CALLBACK_LOAD@0x5be and 255 more scripts. |
| `0x506` | menu_key_down | med | investigation | 1 while the key of the menu is held: the hotspot outside the screen that key 7 is bound to. Set by AFFAIR@0x98f, AFSC@0x3177, ALLMAP@0x6e4, EXSC001@0x3177 and 251 more scripts. |
| `0x50a` | scene_picture_scrolls | high | investigation | 1 when the event picture is taller than the screen, so that hiding the window lets it be scrolled (HIDEWIN). Set by AFFAIR@0x9a7, AFSC@0x7f06, ALLMAP@0x6fc, EXSC001@0x336b and 189 more scripts; read by AFSC@0x328d, EXSC001@0x328d, EXSC002@0x328d, EXSC003@0x328d and 243 more scripts. |
| `0x958` | scene_label_jump_off | low | investigation | 0 lets a scene begin at a LABEL the developers named; the scenes of a play set 1. Read by EXSC001@0x32ee, EXSC002@0x32ee, EXSC003@0x32ee, EXSC004@0x32ee and 41 more scripts. |
| `0x959` | voice_carried_over | high | investigation | 1 lets a voice go on over the next page instead of stopping it. Set by AFSC@0x33ef, EXSC001@0x37e1, EXSC002@0x37e1, EXSC003@0x37e7 and 196 more scripts; read by AFSC@0x33e0, EXSC001@0x37d2, EXSC002@0x37d2, EXSC003@0x37d8 and 196 more scripts. |
| `0x997` | map_kept_drawn | high | investigation | 1 while a scene runs over the map: the map's picture (surface 0xa) then stands in for the frame picture. Set by AFSC@0xb957, ALLMAP@0x34da, CALLBACK_LOAD@0x10d, CHECKADV@0xf5 and 9 more scripts; read by AFFAIR@0x9b7, AFSC@0x7f12, ALLMAP@0x70c, CALLBACK_LOAD@0xf9 and 53 more scripts. |
| `0xd97` | battle_goes_on | med | investigation | Where ALLMAP goes on with a battle once the scenes it asked for were shown: 3 before the battle, 4 after it, 0 at the beginning. Set by ALLMAP@0x2d45; read by ALLMAP@0x2bd3. |
| `0x8643` | unit_by_percent | med | investigation | 1 makes ADDUNIT take call_arg3 as a percentage of the most people the unit has. Set by ADDUNIT@0x392, COMMITAFFAIR@0x2ce3; read by ADDUNIT@0x21e. |
| `0x1bb68` | routes_outdated | med | investigation | 1 once the countries' relations changed: ALLMAP checks every legion's way with CHECKMV, sends one that stands in a base now neutral or hostile back, and the march routines look for their ways again. Set by ADDCN@0x7d, ALLMAP@0xb08, DECIDEREL@0xc0d, GAMESTART@0x912 and 12 more scripts; read by ALLMAP@0x5e5, RTN_M011@0xb, RTN_M012@0xb, RTN_M013@0xb and 17 more scripts. |
| `0x1bf51` | cleared_play_exists | med | investigation | 1 once a cleared play's legions and units were kept for a next one. Set by GAMECLEAR@0x3c43, GAMESTART@0x39; read by GAMECLEAR@0x3c48, GAMESTART@0x521. |
| `0x25cda` | map_effects_skipped | high | investigation | 戦略マップ上での演出: 1 (OFF) leaves out the map's own effects, the slide to another place among them. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x6b0, SYSTEM3@0xe1; read by ALLMAPMV@0x7a, CONFIG@0x6b5, MAPANIME@0x2e. |
| `0x25cdb` | confirm_questions_shown | high | investigation | 確認の選択肢: 1 makes the menus ask before they go on. An option of CONFIG, kept in the shared profile. Set by CONFIG@0x714, SYSTEM3@0xde; read by AFSC@0x31b3, BREAK@0x476, CONFIG@0x719, EXSC001@0x31b3 and 248 more scripts. |
| `0x264ba` | scene_inset_shown | high | investigation | 1 while the inset picture is shown. Set by AFFAIR@0xa00, ALLMAP@0x755, EXSC001@0x33c4, EXSC002@0x33c4 and 50 more scripts; read by AFSC@0x239, BREAK@0x228a, BUNKI@0xce5, CALLBACK_LOAD@0x2a3 and 255 more scripts. |
| `0x264d3` | scene_panel_shown | high | investigation | 1 while it is shown, for each of the six pictures a scene lays over the others (surfaces 0x43 to 0x48). Set by AFFAIR@0xa08, ALLMAP@0x75d, EXSC001@0x33cc, EXSC002@0x33cc and 50 more scripts; read by AFSC@0x307, BREAK@0x2358, BUNKI@0xdb3, CALLBACK_LOAD@0x371 and 255 more scripts. |
| `0x264e5` | scene_animation_on | high | investigation | 1 while the moving picture runs. Set by AFFAIR@0xa62, ALLMAP@0x7b7, EXSC001@0x3426, EXSC002@0x3426 and 50 more scripts; read by AFFAIR@0xa76, ALLMAP@0x7cb, EXSC001@0x343a, EXSC002@0x343a and 51 more scripts. |
| `0x264e8` | scene_animation_ready | med | investigation | 1 once the picture was shown with the rest of the screen. Set by AFFAIR@0xa67, AFSC@0x3438, ALLMAP@0x7bc, CALLBACK_LOAD@0x16f and 194 more scripts; read by ANIME@0x37. |
| `0x264f1` | scene_animations_any | high | investigation | 1 while any of the three runs: the interval interrupt is on then. Set by AFFAIR@0xa7d, ALLMAP@0x7d2, EXSC001@0x3441, EXSC002@0x3441 and 50 more scripts; read by AFFAIR@0xa84, AFSC@0x33d3, ALLMAP@0x7d9, BUNKI@0x5e and 196 more scripts. |
| `0x26a71` | map_place_kept | high | investigation | 0 moves the map back to where it was after another country's plot, 1 leaves it. An option of CONFIG, kept in the shared profile. Set by CONFIG@0xdf6, SYSTEM3@0xe4; read by ALLMAP@0x1137, CONFIG@0xdfb. |
| `0x26ae5` | text_view_direction (formerly redraw_running) | high | investigation | Which way the player last moved through the text shown before, -1 or 1, as op query-current-text-redraw gives it; 0 while the page's own text is shown. Set by AFFAIR@0x96c, AFSC@0xf9, ALLMAP@0x6c1, EXSC001@0xf9 and 250 more scripts; read by AFSC@0x100, EXSC001@0x100, EXSC002@0x100, EXSC003@0x100 and 243 more scripts. |
| `0x26b61` | text_over_whole_window | low | investigation | Not 0 while a script draws a message window of its own over the map. Set by AFSC@0xd0b, CALLBACK_TEXT@0x5cc, EXSC001@0xd0b, EXSC002@0xd0b and 244 more scripts; read by AFSC@0x3ad, BREAK@0x23fe, BUNKI@0xe59, CALLBACK_LOAD@0x417 and 255 more scripts. |
| `0x28aa8` | scjump_picked | high | investigation | 1 when SCJUMP put a scene into scene_queue. Set by ALLMAP@0x1317, SCJUMP@0xac; read by SCJUMP@0xcb. |
| `0x28aae` | map_left | med | investigation | 1 lets ALLMAP end, so that the scenes run. Set by ALLMAP@0x211, SCJUMP@0xa7; read by ALLMAP@0x51a. |
| `0x28abc` | path_found | high | investigation | 1 when there is a way. Set by CHECKMV@0x0, SEARCHMINPATH@0x0; read by ALLMAP@0x626, GETPLOTTARGET@0x714, RTN_C015@0xde, RTN_C016@0xde and 22 more scripts. |
| `0x28abd` | path_only_asked | high | investigation | 1 lets it answer without giving the legion the way. Set by ALLMAP@0x3220, RTN_M011@0x7f, RTN_M012@0xca, RTN_M013@0xca and 8 more scripts; read by SEARCHMINPATH@0x476. |
| `0x28abe` | path_through_all | high | investigation | 1 lets the way lead through the bases of any country. Set by RTN_M014@0x9b, RTN_M025@0x76, SEARCHMINPATH@0x5d; read by SEARCHMINPATH@0x325. |
| `0x28acb` | map_stays_drawn | med | investigation | 1 when the scenes that follow stand over the map (map_kept_drawn). Set by AFFAIR@0x1dee, ALLMAP@0x4ad, CALLBACK_LOAD@0x108, CHECKADV@0xf0 and 3 more scripts; read by ALLMAP@0x49f, CHECKADV@0x102. |
| `0x6db3a` | side_sees_formation | med | investigation | 1 when the side sees the other's formation, by skill 33 (敵陣偵察) of a unit or an item; 0 for both when both have it. Set by BTL@0xc19; read by BTL@0xcda, SELECTFORM@0x657. |
| `0x6db72` | battle_frenzied | med | investigation | 1 for a unit in the frenzy of skill 104 (熱狂): half its defence is gone, and the skill comes each time instead of one time in five. Set by CALCBTL@0x9a, CALCDMG@0xb0f; read by CALCDMG@0x930. |
| `0x7091c` | moving_picture_on_attacker | low | investigation | Not 0 for one that is drawn elsewhere than on the target. Set by BTANINIT@0x187; read by BTL@0x4f9a. |
| `0x70e5d` | damage_by_magic | high | investigation | 1 when the attack is 魔法. Set by CALCDMG@0x2b; read by CALCDMG@0x686. |
| `0x70e5e` | damage_by_plot | high | investigation | 1 for a plot's attack, which leaves out what a battle adds. Set by CALCBTL@0x22a2, PLOT@0x36ad; read by CALCDMG@0x8c. |
| `0x804f9` | scene_label_asked | med | investigation | The developers' switch: a scene asks for the LABEL to begin at. Nothing sets it. Set by EXSC001@0x35f0, EXSC002@0x35f0, EXSC003@0x35f0, EXSC004@0x35f0 and 41 more scripts; read by EXSC001@0x3305, EXSC002@0x3305, EXSC003@0x3305, EXSC004@0x3305 and 41 more scripts. |
| `0x804fa` | everything_open | med | investigation | The developers' switch: every entry of GAMESTART is open. Nothing sets it. Read by GAMESTART@0x3f, MENU8@0x1d. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1641` | — | med | auto-shape | record-table[stride 20] |
| `0x1070f` | — | med | auto-shape | current-entity-index? |
| `0x26b66` | — | med | auto-shape | record-table[stride 5] |
| `0x310f2` | — | low | auto-shape | index/counter? |
| `0x6db51` | — | med | auto-shape | current-entity-index? |
