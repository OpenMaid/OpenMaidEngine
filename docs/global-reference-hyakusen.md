<!-- DO NOT EDIT -- generated from vm-map/globals-hyakusen.toml by tools/globals_build.py --build -->
# Global Variable Reference — hyakusen (generated)

7727 globals (944 curated, 6783 auto shape-inferred). Source of truth: `vm-map/globals-hyakusen.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### unit[1000]

Built by: `boot`.

EBINIT's units keyed by id: 1 to 99 those who can join, the others enemies and the people who only speak. Not saved, INIT2 rebuilds it on every start. What a member gains later is in the member cells, which are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x3f387` | `string[1000]` | |
| sort_key | unit_sort_keys | `0x673f59` | `int[1000]` | |
| sex | unit_sexes | `0x1ca284` | `int[1000]` | |
| voice_character | unit_voice_characters | `0x1ca66c` | `int[1000]` | |
| listed | unit_listed_bits | `0x674341` | `int[1000]` | |
| battle_bgm | unit_battle_bgm | `0x674729` | `int[1000]` | |
| routine | unit_routines | `0x674b11` | `int[1000]` | `routine` |
| race | unit_races | `0x674ef9` | `int[1000]` | |
| second_race | unit_second_races | `0x6752e1` | `int[1000]` | |
| body_type | unit_body_types | `0x6756c9` | `int[1000]` | |
| defence_element | unit_defence_elements | `0x675e99` | `int[1000]` | |
| default_weapons | unit_default_weapons | `0x676281` | `int[1000][2]` | `item` |
| initial_equipment | unit_initial_equipment | `0x676a51` | `int[1000][5]` | `item` |
| weapon_categories | unit_weapon_categories | `0x677dd9` | `int[1000][2]` | |
| equippable | unit_equippable_bits | `0x6785a9` | `int[1000]` | |
| footprint_columns | unit_footprint_columns | `0x678991` | `int[1000]` | |
| footprint_rows | unit_footprint_rows | `0x678d79` | `int[1000]` | |
| face_pictures | unit_face_pictures | `0x679161` | `int[1000][4]` | |
| animation_pictures | unit_animation_pictures | `0x67a101` | `int[1000][14]` | |
| battle_pictures | unit_battle_pictures | `0x67d7b1` | `int[1000][4]` | |
| popup_pictures | unit_popup_pictures | `0x67e751` | `int[1000][2]` | |
| screen_picture | unit_screen_pictures | `0x67ef21` | `int[1000]` | |
| organize_pictures | unit_organize_pictures | `0x67f309` | `int[1000][2]` | |
| book_picture | unit_book_pictures | `0x67fad9` | `int[1000]` | |
| animation_columns | unit_animation_columns | `0x67fec1` | `int[1000][14]` | |
| animation_frames | unit_animation_frames | `0x683571` | `int[1000][14]` | |
| animation_times | unit_animation_times | `0x686c21` | `int[1000][14]` | |
| battle_x | unit_battle_x | `0x68a2d1` | `int[1000]` | |
| battle_y | unit_battle_y | `0x68a6b9` | `int[1000]` | |
| start_level | unit_start_levels | `0x68b271` | `int[1000]` | |
| stats | unit_base_stats | `0x68b659` | `int[1000][12]` | |
| growth | unit_growth | `0x68e539` | `int[1000][12]` | |
| skills | unit_skills | `0x691419` | `int[1000][6]` | `skill` |
| skill_levels | unit_skill_levels | `0x692b89` | `int[1000][6]` | |
| moves | unit_moves | `0x6942f9` | `int[1000][5]` | `item` |
| exp | unit_exp_rewards | `0x6956e5` | `int[1000]` | |
| money | unit_money_rewards | `0x695acd` | `int[1000]` | |
| drop_items | unit_drop_items | `0x695eb5` | `int[1000][5]` | `item` |
| drop_chances | unit_drop_chances | `0x69723d` | `int[1000][5]` | |
| drop_required_flags | unit_drop_required_flags | `0x6985c5` | `int[1000][10]` | |
| voices | unit_battle_voices | `0x69c05d` | `int[1000][23]` | |

### item[5000]

Built by: `boot`.

ITINIT's items keyed by id: 1 to 1999 what can be held, 2001 and up arts, 3001 and up spells, 4001 and up what enemies do. Not saved. An item above 1999 can't be held: the stock has 2,000 cells.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x4006b` | `string[5000]` | |
| lines | item_lines | `GS 0x413f3` | `string[5000][2]` | |
| sort_key | item_sort_keys | `0x6d4fed` | `int[5000]` | |
| listed | item_listed_flags | `0x6d6375` | `int[5000]` | |
| not_carried | item_not_carried_flags | `0x6d76fd` | `int[5000]` | |
| kind | item_kinds | `0x6d8a85` | `int[5000]` | |
| category | item_categories | `0x6d9e0d` | `int[5000]` | |
| needed_weapon | item_needed_weapons | `0x6db195` | `int[5000]` | |
| slayer_races | item_slayer_races | `0x6dc51d` | `int[5000][2]` | |
| slayer_body_type | item_slayer_body_types | `0x6dec2d` | `int[5000]` | |
| element | item_elements | `0x6dffb5` | `int[5000]` | |
| usable | item_usable_bits | `0x6e26c5` | `int[5000]` | |
| target_side | item_target_sides | `0x6e3a4d` | `int[5000]` | |
| range | item_ranges | `0x6e4dd5` | `int[5000]` | |
| area_width | item_area_widths | `0x6e615d` | `int[5000]` | |
| area_depth | item_area_depths | `0x6e74e5` | `int[5000]` | |
| ground_only | item_ground_only_flags | `0x6ec305` | `int[5000]` | |
| magical | item_magical_flags | `0x6ed68d` | `int[5000]` | |
| stats | item_stats | `0x6efd9d` | `int[5000][12]` | |
| wait | item_waits | `0x6fe7fd` | `int[5000]` | |
| wait_floor | item_wait_floors | `0x6ffb85` | `int[5000]` | |
| sp_cost | item_sp_costs | `0x700f0d` | `int[5000]` | |
| power | item_powers | `0x702295` | `int[5000]` | |
| recoveries | item_recoveries | `0x70361d` | `int[5000][2]` | |
| attack_motion | item_attack_motions | `0x705d2d` | `int[5000]` | |
| effect | item_effects | `0x7070b5` | `int[5000]` | `battle_effect` |
| price | item_prices | `0x7097c5` | `int[5000]` | |
| skill | item_skills | `0x70ab4d` | `int[5000]` | `skill` |
| skill_level | item_skill_levels | `0x70bed5` | `int[5000]` | |
| only_unit | item_only_units | `0x70d25d` | `int[5000]` | `unit` |
| wearer_sex | item_wearer_sexes | `0x70e5e5` | `int[5000]` | |
| conditions | item_conditions_given | `0x70f96d` | `int[5000][40]` | |
| worn_conditions | item_worn_conditions | `0x7406ad` | `int[5000][40]` | |
| use_sound | item_use_sounds | `0x7713ed` | `int[5000]` | |
| use_picture | item_use_pictures | `0x772775` | `int[5000]` | |
| icon | item_icon_pictures | `0x773afd` | `int[5000]` | |

### skill[1000]

Built by: `boot`.

SKINIT's skills keyed by id. Ten columns a level where a level counts, the first for level 0. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| names | skill_names | `GS 0x43b03` | `string[1000][10]` | |
| lines | skill_lines | `GS 0x46213` | `string[1000][20]` | |
| sort_key | skill_sort_keys | `0x774e87` | `int[1000]` | |
| listed | skill_listed_flags | `0x77526f` | `int[1000]` | |
| group | skill_groups | `0x775a3f` | `int[1000]` | |
| innate | skill_innate_flags | `0x77620f` | `int[1000]` | |
| races | skill_races | `0x776dc7` | `int[1000][2]` | |
| body_type | skill_body_types | `0x777597` | `int[1000]` | |
| chances | skill_chances | `0x77797f` | `int[1000][10]` | |
| values | skill_values | `0x77a08f` | `int[1000][10]` | |
| stats | skill_stats | `0x77c79f` | `int[1000][120]` | |
| pictures | skill_pictures | `0x799c5f` | `int[1000][10]` | |
| flag | skill_flags | `0x79c36f` | `int[1000]` | |
| effect | skill_effects | `0x79c757` | `int[1000]` | `battle_effect` |
| effect_side | skill_effect_sides | `0x79cb3f` | `int[1000]` | |
| effect_order | skill_effect_orders | `0x79cf27` | `int[1000]` | |

### formation[50]

Built by: `boot`.

FOINIT's formations keyed by id, 1 to 15. Not saved; formation_levels, which says what the party knows, is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| names | formation_names | `GS 0x3ff3f` | `string[50][3]` | |
| lines | formation_lines | `GS 0x3ffd5` | `string[50][3]` | |
| sort_key | formation_sort_keys | `0x6c4ac5` | `int[50]` | |
| item | formation_items | `0x6c4af7` | `int[50]` | `item` |
| level_flags | formation_level_flags | `0x6c4b29` | `int[50][3]` | |
| core_boosts | formation_core_boosts | `0x6c4bbf` | `int[50][36]` | |
| other_boosts | formation_other_boosts | `0x6c52c7` | `int[50][36]` | |
| places | formation_places | `0x6c59cf` | `int[50][10]` | |
| skills | formation_skills | `0x6c5bc3` | `int[50][3]` | `skill` |
| skill_levels | formation_skill_levels | `0x6c5c59` | `int[50][3]` | |

### condition[40]

Built by: `boot`.

ILINIT's conditions keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| names | condition_names | `GS 0x4b033` | `string[40][5]` |
| lines | condition_lines | `GS 0x4b0fb` | `string[40][10]` |
| resist_group | condition_resist_groups | `0x79d6f9` | `int[40]` |
| side | condition_sides | `0x79d721` | `int[40]` |
| boss_immune | condition_boss_immunity_flags | `0x79d749` | `int[40]` |
| cure | condition_cure_bits | `0x79d771` | `int[40]` |
| icon | condition_icons | `0x79d799` | `int[40]` |
| turns | condition_turns | `0x79d7c1` | `int[40][5]` |
| stats | condition_stats | `0x79d889` | `int[40][60]` |
| values | condition_first_values | `0x79e1e9` | `int[40][10]` |
| second_values | condition_second_values | `0x79e379` | `int[40][5]` |

### title[2000]

Built by: `boot`.

CLINIT's titles keyed by 20 x unit + number. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | title_names | `GS 0x3f76f` | `string[2000]` |
| sort_key | title_sort_keys | `0x6a2013` | `int[2000]` |
| required_flags | title_required_flags | `0x6a27e3` | `int[2000][3]` |
| barring_flags | title_barring_flags | `0x6b1243` | `int[2000][3]` |
| required_level | title_required_levels | `0x6bfca3` | `int[2000]` |

### speaker[1000]

Built by: `boot`.

CNINIT's names of who speaks, keyed by speaker. The voice belongs to the unit with the same number. Not saved.

| field | global | address | type |
|---|---|---|---|
| full_name | speaker_full_names | `GS 0xa5a3` | `string[1000]` |
| name_forms | speaker_name_forms | `GS 0xa98b` | `string[1000][6]` |
| history_pictures | speaker_history_pictures | `0x1c96cc` | `int[1000][2]` |
| name_picture | speaker_name_pictures | `0x1c9e9c` | `int[1000]` |

### voice_setting[1000]

Built by: `boot`.

CVINIT's voices of the option page, keyed by setting. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| labels | voice_setting_labels | `GS 0xc0fb` | `string[1000][3]` | |
| description | voice_setting_descriptions | `GS 0xccb3` | `string[1000]` | |
| name_color | voice_setting_name_colors | `0x1cae3c` | `int[1000]` | |
| default_volume | voice_setting_default_volumes | `0x1cb224` | `int[1000]` | |
| speaker | voice_setting_speakers | `0x1cb60f` | `int[1000]` | `speaker` |
| sort_key | voice_setting_sort_keys | `0x1cb9f7` | `int[1000]` | |
| sample | voice_setting_sample_voices | `0x1cbddf` | `int[1000]` | |
| pictures | voice_setting_pictures | `0x1cc1c7` | `int[1000][2]` | |

### scene[10000]

Built by: `boot`.

SCINIT's scenes keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| script | scene_script_ids | `0x17eb43` | `int[10000]` |
| over_screen | scene_over_screen_flags | `0x186073` | `int[10000]` |

### map[1000]

Built by: `boot`.

MPINIT's maps keyed by id. What lies on a map is in its script. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | map_names | `GS 0xd4e9` | `string[1000]` | |
| floor | map_floors | `0x295147` | `int[1000]` | `floor` |
| script | map_scripts | `0x29552f` | `int[1000]` | |
| event_script | map_event_scripts | `0x295917` | `int[1000]` | |
| background | map_backgrounds | `0x295cff` | `int[1000]` | |
| bgm | map_bgm | `0x2960e7` | `int[1000][2]` | |
| battle_bgm | map_battle_bgm | `0x2968b7` | `int[1000]` | |
| battle_background | map_battle_backgrounds | `0x296c9f` | `int[1000]` | |
| overlay | map_overlays | `0x297857` | `int[1000]` | |
| overlay_scale | map_overlay_scales | `0x297c3f` | `int[1000]` | |
| encounter_group | map_encounter_groups | `0x29840f` | `int[1000]` | |
| encounter_least_level | map_encounter_least_levels | `0x2987f7` | `int[1000]` | |
| encounter_most_level | map_encounter_most_levels | `0x298bdf` | `int[1000]` | |
| encounter_column | map_encounter_columns | `0x298fc7` | `int[1000]` | |
| weather | map_weather | `0x2993af` | `int[1000]` | |
| weather_amount | map_weather_amounts | `0x299797` | `int[1000]` | |
| weather_pictures | map_weather_pictures | `0x299b7f` | `int[1000][2]` | |
| origin_x | map_origin_x | `0x29a34f` | `int[1000]` | |
| origin_y | map_origin_y | `0x29a737` | `int[1000]` | |
| width | map_widths | `0x29ab1f` | `int[1000]` | |
| height | map_heights | `0x29af07` | `int[1000]` | |
| step_sound | map_step_sounds | `0x29b6d7` | `int[1000]` | |
| tile_pictures | map_tile_pictures | `0x29babf` | `int[1000][100]` | |
| tile_upper_pictures | map_tile_upper_pictures | `0x2b415f` | `int[1000][100]` | |
| tile_x | map_tile_x | `0x2cc7ff` | `int[1000][100]` | |
| tile_y | map_tile_y | `0x2e4e9f` | `int[1000][100]` | |

### floor[1000]

Built by: `boot`.

The floors MPINIT and ATINIT describe, keyed by map_floors: a name, an area and the parts of the small map. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | floor_names | `GS 0xd101` | `string[1000]` | |
| area | floor_areas | `0x280732` | `int[1000]` | `world_area` |
| minimap_pictures | floor_minimap_pictures | `0x290132` | `int[1000][20]` | |
| minimap_hidden | floor_minimap_hidden_at_start | `0x2816d2` | `int[1000][20]` | |

### land[50]

Built by: `boot`.

LAINIT's kinds of ground keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| step_sounds | land_step_sounds | `0x219726` | `int[50][4]` |
| sprite_set | land_sprite_sets | `0x2197ee` | `int[50]` |
| speed_percent | land_speed_percents | `0x21997e` | `int[50]` |
| drift_x | land_drift_x | `0x219a46` | `int[50]` |
| drift_y | land_drift_y | `0x219b0e` | `int[50]` |

### object_kind[1000]

Built by: `boot`.

OBINIT2's kinds of object keyed by id. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | object_pictures | `0x21c926` | `int[1000]` | |
| width | object_widths | `0x21a5fe` | `int[1000]` | |
| height | object_heights | `0x21a9e6` | `int[1000]` | |
| draw_order_offset | object_draw_order_offsets | `0x21e096` | `int[1000]` | |
| fade_time | object_fade_times | `0x21bd6e` | `int[1000]` | |
| next_kind | object_next_kinds | `0x21c156` | `int[1000]` | `object_kind` |
| use_sound | object_use_sounds | `0x21c53e` | `int[1000]` | |
| wall_point_count | object_wall_point_counts | `0x21e47e` | `int[1000]` | |
| wall_x | object_wall_x | `0x21e866` | `int[1000][100]` | |
| wall_y | object_wall_y | `0x236f06` | `int[1000][100]` | |
| event_point_count | object_event_point_counts | `0x24f5a6` | `int[1000]` | |
| event_x | object_event_x | `0x24f98e` | `int[1000][100]` | |
| event_y | object_event_y | `0x26802e` | `int[1000][100]` | |

### gathering_place[400]

Built by: `boot`.

DIINIT's places to gather, keyed by the row an object of floor_object_actions 5 names, 200 more for one to dig. Six finds each. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| chances | gathering_chances | `0x1ccb02` | `int[400][6]` | |
| items | gathering_items | `0x1cd462` | `int[400][6]` | `item` |
| required_flags | gathering_required_flags | `0x1cddc2` | `int[400][6]` | |
| barring_flags | gathering_barring_flags | `0x1ce722` | `int[400][6]` | |

### world_area[100]

Built by: `boot`.

AMINIT's areas of the world map keyed by id: 1 to 21 towns, the others dungeons. Not saved; world_area_states is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | world_area_names | `GS 0xda1b` | `string[100]` | |
| lines | world_area_lines | `GS 0xda7f` | `string[100][3]` | |
| background | world_area_backgrounds | `0x2fdf7d` | `int[100]` | |
| banner | world_area_banners | `0x2fdfe1` | `int[100]` | |
| sort_key | world_area_sort_keys | `0x2fe045` | `int[100]` | |
| town | world_area_towns | `0x2fe0a9` | `int[100]` | |
| map | world_area_maps | `0x2fe10d` | `int[100]` | `map` |
| entry_x | world_area_entry_x | `0x2fe171` | `int[100]` | |
| entry_y | world_area_entry_y | `0x2fe1d5` | `int[100]` | |
| entry_facing | world_area_entry_facings | `0x2fe239` | `int[100]` | |
| icon_x | world_area_icon_x | `0x2fe29d` | `int[100]` | |
| icon_y | world_area_icon_y | `0x2fe3c9` | `int[100]` | |
| neighbours | world_area_neighbours | `0x2fe4f5` | `int[100][4]` | `world_area` |
| required_flags | world_area_required_flags | `0x2fe9a5` | `int[100][2]` | |
| forbidding_flags | world_area_forbidding_flags | `0x2fea6d` | `int[100][2]` | |
| closing_flags | world_area_closing_flags | `0x2feb35` | `int[100][2]` | |

### ornament[100]

Built by: `boot`.

WDINIT's moving pictures of the world map keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| picture | ornament_pictures | `0x2febfd` | `int[100]` |
| width | ornament_widths | `0x2fec61` | `int[100]` |
| height | ornament_heights | `0x2fecc5` | `int[100]` |
| frame_columns | ornament_frame_columns | `0x2fed29` | `int[100]` |
| frame_count | ornament_frame_counts | `0x2fedf1` | `int[100]` |
| animation_length | ornament_animation_lengths | `0x2fee55` | `int[100]` |
| scale | ornament_scales | `0x2feeb9` | `int[100]` |
| order | ornament_orders | `0x2fef1d` | `int[100]` |
| layer | ornament_layer_flags | `0x2fef81` | `int[100]` |
| draw_mode | ornament_draw_modes | `0x2fefe5` | `int[100]` |
| x | ornament_x | `0x2ff049` | `int[100]` |
| y | ornament_y | `0x2ff0ad` | `int[100]` |
| move_x | ornament_move_x | `0x2ff111` | `int[100]` |
| move_y | ornament_move_y | `0x2ff175` | `int[100]` |
| move_length | ornament_move_lengths | `0x2ff1d9` | `int[100]` |
| pauses | ornament_pauses | `0x2ff23d` | `int[100][2]` |
| required_flags | ornament_required_flags | `0x2ff305` | `int[100][5]` |
| barring_flags | ornament_barring_flags | `0x2ff4f9` | `int[100][5]` |

### mission[100]

Built by: `boot`.

MIINIT's missions keyed by id. Not saved; mission_states and mission_counts are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| page | mission_pages | `0x2fd553` | `int[100]` | |
| slot | mission_slots | `0x2fd5b7` | `int[100]` | |
| previous | mission_previous | `0x2fd61b` | `int[100]` | `mission` |
| second_previous | mission_second_previous | `0x2fd67f` | `int[100]` | `mission` |
| required_flags | mission_required_flags | `0x2fd6e3` | `int[100][3]` | |
| barring_flags | mission_barring_flags | `0x2fd80f` | `int[100][3]` | |
| kind | mission_kinds | `0x2fd93b` | `int[100]` | |
| first_param | mission_first_params | `0x2fd99f` | `int[100]` | |
| second_param | mission_second_params | `0x2fda03` | `int[100]` | |
| goal | mission_goals | `0x2fda67` | `int[100]` | |
| done_flags | mission_done_flags | `0x2fdacb` | `int[100][3]` | |
| lines | mission_lines | `GS 0xd8ef` | `string[100][3]` | |
| reward_item | mission_reward_items | `0x2fdbf7` | `int[100]` | `item` |
| reward_count | mission_reward_counts | `0x2fdc5b` | `int[100]` | |

### routine[1000]

Built by: `boot`.

RTINIT's routines keyed by unit_routines: up to a hundred steps each, tried in order. Not saved.

| field | global | address | type |
|---|---|---|---|
| kinds | routine_step_kinds | `0x302bde` | `int[1000][100]` |
| chances | routine_step_chances | `0x31b27e` | `int[1000][100]` |
| moves | routine_step_moves | `0x33391e` | `int[1000][100]` |
| first_params | routine_step_first_params | `0x34bfbe` | `int[1000][100]` |
| second_params | routine_step_second_params | `0x36465e` | `int[1000][100]` |
| use_limits | routine_step_use_limits | `0x39539e` | `int[1000][100]` |
| turn_limits | routine_step_turn_limits | `0x3ada3e` | `int[1000][100]` |
| intervals | routine_step_intervals | `0x3c60de` | `int[1000][100]` |
| first_turns | routine_step_first_turns | `0x3de77e` | `int[1000][100]` |
| cycle_turns | routine_step_cycle_turns | `0x3f6e1e` | `int[1000][100]` |
| hard_only | routine_step_hard_only_flags | `0x40f4be` | `int[1000][100]` |
| groups | routine_step_groups | `0x427b5e` | `int[1000][100]` |
| required_flags | routine_step_required_flags | `0x4401fe` | `int[1000][100]` |
| barring_flags | routine_step_barring_flags | `0x45889e` | `int[1000][100]` |

### target_logic[1000]

Built by: `boot`.

GAINIT's rules keyed by id: whom a member fighting by itself chooses. Not saved; character_logic_ids is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | target_logic_names | `GS 0xde68` | `string[1000]` | |
| sort_key | target_logic_sort_keys | `0x470f40` | `int[1000]` | |
| kind | target_logic_kinds | `0x471328` | `int[1000]` | |
| params | target_logic_params | `0x471710` | `int[1000][3]` | |
| item_classes | target_logic_item_classes | `0x4722c8` | `int[1000]` | |
| member | target_logic_members | `0x4726b0` | `int[1000]` | `unit` |

### battle_effect[2000]

Built by: `boot`.

BTEFINIT2's effects of a battle keyed by id. Each part is a branch of BTEFINIT. Not saved.

| field | global | address | type |
|---|---|---|---|
| parts | battle_effect_parts | `0x79e772` | `int[2000][9]` |
| part_starts | battle_effect_part_starts | `0x7a2dc2` | `int[2000][9]` |
| length | battle_effect_lengths | `0x7a7412` | `int[2000]` |

### objective[1000]

Built by: `boot`.

FAINIT's objectives keyed by id. Not saved; objective_states is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | objective_names | `GS 0x7263` | `string[1000]` | |
| sort_key | objective_sort_keys | `0x1b4e30` | `int[1000]` | |
| area | objective_areas | `0x1b5218` | `int[1000]` | `world_area` |
| map | objective_maps | `0x1b5600` | `int[1000]` | `map` |
| town | objective_towns | `0x1b59e8` | `int[1000]` | |
| town_site | objective_town_sites | `0x1b5dd0` | `int[1000]` | |
| required_flags | objective_required_flags | `0x1b61b8` | `int[1000][3]` | |
| forbidding_flags | objective_forbidding_flags | `0x1b6d70` | `int[1000][3]` | |
| done_required_flags | objective_done_required_flags | `0x1b7928` | `int[1000][3]` | |
| done_forbidding_flags | objective_done_forbidding_flags | `0x1b84e0` | `int[1000][3]` | |
| closed_required_flags | objective_closed_required_flags | `0x1b9098` | `int[1000][3]` | |
| closed_forbidding_flags | objective_closed_forbidding_flags | `0x1b9c50` | `int[1000][3]` | |

### tutorial[1000]

Built by: `boot`.

TUINIT's tutorials keyed by id. The pages are in TUMES. Not saved.

| field | global | address | type |
|---|---|---|---|
| window_x | tutorial_window_x | `0x1c63da` | `int[1000]` |
| window_y | tutorial_window_y | `0x1c67c2` | `int[1000]` |
| page_count | tutorial_page_counts | `0x1c6baa` | `int[1000]` |
| places | tutorial_places | `0x1c7762` | `int[1000][2]` |
| required_flags | tutorial_required_flags | `0x1c7f32` | `int[1000][3]` |
| barring_flags | tutorial_barring_flags | `0x1c8aea` | `int[1000][3]` |

### glossary_entry[1000]

Built by: `boot`.

VIINIT's entries of the glossary keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| title | glossary_titles | `GS 0x37cb` | `string[1000]` |
| lines | glossary_lines | `GS 0x3bb3` | `string[1000][4]` |
| sort_key | glossary_sort_keys | `0x1a0225` | `int[1000]` |
| flags | glossary_flags | `0x1a060d` | `int[1000][60]` |
| category | glossary_categories | `0x1af06d` | `int[1000]` |

### profile[1000]

Built by: `boot`.

CIINIT's entries of the character book keyed by id. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | profile_names | `GS 0x4b53` | `string[1000]` | |
| lines | profile_lines | `GS 0x4f3b` | `string[1000][4]` | |
| sort_key | profile_sort_keys | `0x1af456` | `int[1000]` | |
| met_speakers | profile_met_speakers | `0x1af83e` | `int[1000][4]` | `speaker` |
| flags | profile_flags | `0x1b07de` | `int[1000][12]` | |
| picture | profile_pictures | `0x1b3e8e` | `int[1000]` | |

### rule_book_entry[1000]

Built by: `boot`.

BIINIT's entries of the rules book keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| title | rule_book_titles | `GS 0x5edb` | `string[1000]` |
| lines | rule_book_lines | `GS 0x62c3` | `string[1000][4]` |
| sort_key | rule_book_sort_keys | `0x1b4277` | `int[1000]` |
| category | rule_book_categories | `0x1b465f` | `int[1000]` |
| picture | rule_book_pictures | `0x1b4a47` | `int[1000]` |

### music_track[100]

Built by: `boot`.

MUINIT's list of music keyed by id. Not saved.

| field | global | address | type |
|---|---|---|---|
| title | music_titles | `GS 0x361d` | `string[100]` |
| unlock_resource | music_unlock_resources | `0x19f7a4` | `int[100]` |
| bgm | music_bgm_numbers | `0x19f808` | `int[100]` |
| page | music_pages | `0x19f86c` | `int[100]` |
| slot | music_slots | `0x19f8d0` | `int[100]` |

### floor_object[100]

Built by: `setfloorobj`.

FLINIT's objects of the floor in play, keyed by slot. SETFLOOROBJ clears them and asks every slot of the chain. Not saved; FIELD copies the kinds into floor_object_state_kinds.

| field | global | address | type | refers to |
|---|---|---|---|---|
| kind | floor_object_kinds | `0x294f52` | `int[100]` | `object_kind` |
| action | floor_object_actions | `0x294fb6` | `int[100]` | |
| params | floor_object_params | `0x29501a` | `int[100][3]` | |

### encounter_party[100]

Built by: `setenc`.

ENINIT's parties of the group in play, keyed by slot. SETENC clears them and asks the chain until one answers. Not saved.

| field | global | address | type |
|---|---|---|---|
| weight | encounter_weights | `0x302574` | `int[100]` |
| formation | encounter_formations | `0x3025d8` | `int[100]` |
| least_level | encounter_least_levels | `0x30263c` | `int[100]` |
| required_flag | encounter_required_flags | `0x3026a0` | `int[100]` |

### party_slot[10]

Built by: `setparty`.

ESINIT's enemies of the formation in play, keyed by slot. SETPARTY clears them and asks the chain until one answers. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| unit | party_slot_units | `0x302783` | `int[10]` | `unit` |
| row | party_slot_rows | `0x30278d` | `int[10]` | |
| column | party_slot_columns | `0x302797` | `int[10]` | |
| chance | party_slot_chances | `0x3027a1` | `int[10]` | |
| required_flag | party_slot_required_flags | `0x3027ab` | `int[10]` | |
| barring_flag | party_slot_barring_flags | `0x3027b5` | `int[10]` | |
| hard_only | party_slot_hard_only_flags | `0x3027bf` | `int[10]` | |
| least_level | party_slot_least_levels | `0x3027c9` | `int[10]` | |
| level_offset | party_slot_level_offsets | `0x3027d3` | `int[10]` | |
| partner | party_slot_partners | `0x3027dd` | `int[10]` | |
| talk | party_slot_talks | `0x3027e7` | `int[10]` | |

### town_site[30]

Built by: `setsite`.

SIINIT's places of the town in play, keyed by slot. SETSITE clears them and asks every slot of the chain. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | town_site_names | `GS 0xdbab` | `string[30]` | |
| picture | town_site_pictures | `0x2ff72e` | `int[30]` | |
| x | town_site_x | `0x2ff74c` | `int[30]` | |
| y | town_site_y | `0x2ff76a` | `int[30]` | |
| map | town_site_maps | `0x2ff788` | `int[30]` | `map` |
| map_x | town_site_map_x | `0x2ff7a6` | `int[30]` | |
| map_y | town_site_map_y | `0x2ff7c4` | `int[30]` | |
| map_facing | town_site_map_facings | `0x2ff7e2` | `int[30]` | |
| kind | town_site_kinds | `0x2ff800` | `int[30]` | |
| minigame_kind | town_site_minigame_kinds | `0x2ff81e` | `int[30]` | |
| minigame_id | town_site_minigame_ids | `0x2ff83c` | `int[30]` | |
| script | town_site_scripts | `0x2ff85a` | `int[30]` | |
| shop | town_site_shops | `0x2ff878` | `int[30]` | |
| keeper | town_site_keepers | `0x2ff8f0` | `int[30]` | |
| voices | town_site_voices | `0x2ff90e` | `int[30][7]` | |
| required_flags | town_site_required_flags | `0x2ff9e0` | `int[30][2]` | |
| barring_flags | town_site_barring_flags | `0x2ffa1c` | `int[30][2]` | |
| neighbours | town_site_neighbours | `0x2ffa58` | `int[30][4]` | |

### shop_ware[200]

Built by: `setsale`.

SHINIT's wares of the shop in play, keyed by slot. SETSALE clears them and asks every slot of the chain. Not saved; shop_sold_counts and shop_delivered_counts are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| item | shop_wares | `0x2ffbcd` | `int[200]` | `item` |
| price | shop_ware_prices | `0x2ffc95` | `int[200]` | |
| stock | shop_ware_stocks | `0x2ffe25` | `int[200]` | |
| buyable_required_flags | shop_ware_buyable_required_flags | `0x2ffeed` | `int[200][3]` | |
| buyable_barring_flags | shop_ware_buyable_barring_flags | `0x300145` | `int[200][3]` | |
| listed_required_flags | shop_ware_listed_required_flags | `0x30039d` | `int[200][3]` | |
| listed_barring_flags | shop_ware_listed_barring_flags | `0x3005f5` | `int[200][3]` | |
| least_trust | shop_ware_least_trust | `0x30084d` | `int[200]` | |
| member | shop_ware_members | `0x300915` | `int[200]` | `unit` |
| member_trust | shop_ware_member_trust | `0x3009dd` | `int[200]` | |
| member_level | shop_ware_member_levels | `0x300aa5` | `int[200]` | |
| delivered_items | shop_ware_delivered_items | `0x300b6d` | `int[200][5]` | `item` |
| delivered_counts | shop_ware_delivered_counts | `0x300f55` | `int[200][5]` | |

### growth_level[100]

Built by: `setabi`.

ABINIT's growth of the unit asked for, keyed by level. SETABI clears it and asks every slot of the chain. Not saved; CALCREVISE copies a member's row into its values.

| field | global | address | type | refers to |
|---|---|---|---|---|
| stats | growth_stats | `0x6a1a36` | `int[100][12]` | |
| skill | growth_skills | `0x6a1ee6` | `int[100]` | `skill` |
| skill_level | growth_skill_levels | `0x6a1f4a` | `int[100]` | |
| move | growth_moves | `0x6a1fae` | `int[100]` | `item` |

### Scope floor_stage

Ids 1 to 999. A data file reaches each table below as `floor_stage.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A floor, by field_current_floor. SETFLOOROBJ asks FLINIT for its objects as the field comes up.

| name | table |
|---|---|
| object | floor_object |

### Scope encounter

Ids 1 to 999. A data file reaches each table below as `encounter.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

An encounter group, by encounter_group. SETENC asks ENINIT for its parties.

| name | table |
|---|---|
| party | encounter_party |

### Scope party_formation

Ids 1 to 9999. A data file reaches each table below as `party_formation.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A party of enemies, by enemy_formation. SETPARTY asks ESINIT for its units.

| name | table |
|---|---|
| slot | party_slot |

### Scope town

Ids 1 to 99. A data file reaches each table below as `town.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A town, by town_in_play. SETSITE asks SIINIT for its places.

| name | table |
|---|---|
| site | town_site |

### Scope shop

Ids 1 to 99. A data file reaches each table below as `shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A shop, by shop_in_play. SETSALE asks SHINIT for its wares.

| name | table |
|---|---|
| ware | shop_ware |

### Scope growth

Ids 1 to 99. A data file reaches each table below as `growth.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A member, by growth_unit_id. SETABI asks ABINIT for its growth.

| name | table |
|---|---|
| level | growth_level |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x9e20` | scene_queue_count | high | investigation | How many scenes scene_queue holds, 0 for none. Set by BTL@0x383, GAMESTART@0x18ef, SCJUMP@0x7cee, SETADVFLAG@0x5 and 2 more scripts; read by DEAL@0x309, SCJUMP@0x7cf3, SYSTEM5@0x325. |
| `0x9e21` | scene_queue_index | high | investigation | The next one to play. Set by SYSTEM5@0x353; read by SYSTEM5@0x32c. |
| `0x1136b` | game_clear_count | high | investigation | How many times it was cleared. Set by GAMECLEAR@0x5b9, GAMESTART@0xbc5; read by ALLMAP@0x42d0, GAMECLEAR@0x5b9, SAVE@0x1252. |
| `0x11c08` | field_distance | high | investigation | How far the leader walked since the last encounter. Set by BTL@0x1a8, FIELD@0x124; read by FIELD@0x1ff2. |
| `0x78e26` | map_symbol_count | high | investigation | How many symbols the map has. Set by FIELD@0x399; read by DRAWFIELD@0x51d, FIELD@0x4ba. |
| `0xa9b67` | field_mob_count | high | investigation | How many people field_mob_rows lists. Set by FIELD@0x797; read by DRAWFIELD@0x106, FIELD@0x816, SETMAPTEX@0x398. |
| `0x10b6e2` | boost_gauge | high | investigation | The BOOST gauge, 0 to 100. The members' attacks fill it, and BOOST解放 takes all of it for one stronger action. Set by ALLMAP@0x240, BTLMAIN@0x5ada, CALCDAMAGE@0x425d, TOWN@0x21f; read by BTLMAIN@0x5282, CALCDAMAGE@0xd3d, SELACT@0x1318. |
| `0x1101b4` | money | high | investigation | The party's money, 99,999,999 at most. Set by ADDITEM@0x1ee, GAMESTART@0xd5c, INIT@0x5, MISSION@0x1883 and 10 more scripts; read by ADDITEM@0x1ee, ALLMAP@0x29f5, DRAWFRAME@0x630, GAMECLEAR@0x7ea and 23 more scripts. |
| `0x17deb8` | party_level | high | investigation | CALCBASELV: the highest level of a member with the party. Encounters are chosen by it. Set by CALCBASELV@0x99; read by DRAWLABTIP@0xd37, FIELD@0x3440. |
| `0x17debb` | enemy_base_level | high | investigation | The level the enemies of the battle start from, party_level as it began. Set by CALCBASELV@0x91, FIELD@0x3440; read by BTLMAIN@0x3a75, SETEN@0x1d7. |
| `0x17debc` | enemy_least_level | high | investigation | The least it can be, 0 for none. Set by BTL@0x12e, DUINIT@0x1d, FIELD@0x344c, $1$DUINIT@0x1d and 1 more script; read by SETEN@0x1dc. |
| `0x17debd` | enemy_most_level | high | investigation | The most. Set by BTL@0x133, DUINIT@0x22, FIELD@0x3458, $1$DUINIT@0x22 and 1 more script; read by SETEN@0x212. |
| `0x17e731` | loop_index | med | investigation | The counter of a loop over a hook chain or a list, shared by many scripts. Set by ALLMAP@0x581, BUNKI@0x1023, CALLBACK_LOAD@0x5b8, CALLBACK_SETTING@0x355 and 230 more scripts; read by ALLMAP@0x66d, BUNKI@0x102b, CALLBACK_LOAD@0x5c0, CALLBACK_SETTING@0x35d and 229 more scripts. |
| `0x17e7a7` | scjump_chain_index | high | investigation | The slot of scjump_chain_script_ids being asked. Set by ALLMAP@0x291, BTL@0x6b, DEAL@0x2d1, FIELD@0x31b and 2 more scripts; read by ALLMAP@0x299, BTL@0x73, DEAL@0x2d9, FIELD@0x323 and 2 more scripts. |
| `0x17e7af` | scjump_priority | high | investigation | The order of the scene found so far, 1000 for none. A rule takes the turn only with a lower number. Set by SCJUMP@0x7d, SETADVFLAG@0x0, $1$SCJUMP@0x9c, $2$SCJUMP@0xaa; read by SCJUMP@0x65, $1$SCJUMP@0x84, $2$SCJUMP@0x92. |
| `0x19e964` | cg_seen_percent | high | investigation | How many of the gallery's pictures were seen, of a hundred. Set by SETMEMOIR@0x22; read by CGMODE@0x1517, ROOM@0x8b3. |
| `0x19e965` | cg_seen_count | high | investigation | How many were seen. Set by SETMEMOIR@0x18; read by CGMODE@0x1526, ROOM@0x8b8, SETMEMOIR@0x203. |
| `0x19e966` | cg_entry_count | high | investigation | How many there are. Set by SETMEMOIR@0x1d; read by CGMODE@0x1535, ROOM@0x8bd, SETMEMOIR@0x227. |
| `0x19f611` | replay_seen_percent | high | investigation | How much of the replay list is open, of a hundred. Set by SETMEMOIR@0x265; read by ROOM@0x8c2 and 1 more script. |
| `0x19f612` | replay_seen_count | high | investigation | How many entries are open. Set by SETMEMOIR@0x25b; read by ROOM@0x8c7, SETMEMOIR@0x316 and 1 more script. |
| `0x19f613` | replay_entry_count | high | investigation | How many there are. Set by SETMEMOIR@0x260; read by ROOM@0x8cc, SETMEMOIR@0x31d and 1 more script. |
| `0x19f95c` | music_unlocked_percent | high | investigation | How much of the music list is open, of a hundred. Set by SETMEMOIR@0x34b; read by MMODE@0xe8e, ROOM@0x8d1. |
| `0x19f95d` | music_unlocked_count | high | investigation | How many tracks are open. Set by SETMEMOIR@0x350; read by MMODE@0xe9d, ROOM@0x8d6, SETMEMOIR@0x3e4. |
| `0x19f95e` | music_track_count | high | investigation | How many there are. Set by SETMEMOIR@0x355; read by MMODE@0xeac, ROOM@0x8db, SETMEMOIR@0x400. |
| `0x1a0217` | glossary_unlocked_count | high | investigation | How many entries of the glossary are open. Set by SETINFO@0x120; read by SETINFO@0x120. |
| `0x1a0218` | profile_unlocked_count | high | investigation | How many of the character book are. Set by SETINFO@0x260; read by SETINFO@0x260. |
| `0x1a021e` | glossary_entry_count | high | investigation | How many the glossary has. Set by SETINFO@0x127; read by SETINFO@0x127. |
| `0x1a021f` | profile_entry_count | high | investigation | How many the character book has. Set by SETINFO@0x267; read by SETINFO@0x267. |
| `0x1cc9ac` | tutorial_page | high | investigation | Its page, from 0. Set by TUTORIAL@0x9d; read by TUMES@0xe, TUTORIAL@0x46d. |
| `0x1cca14` | character_list_count | high | investigation | How many it lists. Set by SETCHLIST@0x0; read by DRAWCHLIST@0x293, DRAWEQU@0x25, ORGANIZEART@0x20, ORGANIZEEQU@0x23 and 6 more scripts. |
| `0x219720` | map_sprite_count | high | investigation | How many sprites the map has. Set by SETMAPDATA@0x91, MP011@0x370, MP012@0x282, MP013@0x690 and 284 more scripts; read by DRAWFIELD@0x6a, SETMAPTEX@0x250. |
| `0x219721` | map_wall_count | high | investigation | How many walls. Set by SETMAPDATA@0x96, MP011@0x447, MP012@0x340, MP013@0x6d1 and 284 more scripts; read by FIELD@0x3be. |
| `0x219722` | map_land_count | high | investigation | How many stretches of ground. Set by SETMAPDATA@0x9b, MP011@0x488, MP012@0x395, MP013@0x6fe and 284 more scripts; read by FIELD@0x1de7. |
| `0x219723` | map_object_count | high | investigation | How many objects. Set by SETMAPDATA@0xa0, MP011@0x49c, MP012@0x3c7, MP013@0x730 and 284 more scripts; read by DRAWFIELD@0xab, DRAWMINIMAP@0x134, FIELD@0x1b15, OBJACT@0x175 and 28 more scripts. |
| `0x219724` | map_event_count | high | investigation | How many events. Set by SETMAPDATA@0xa5, MP011@0x528, MP012@0x476, MP013@0x7cb and 284 more scripts; read by FIELD@0x1818. |
| `0x219725` | map_mob_count | high | investigation | How many enemy symbols. Set by SETMAPDATA@0xaa, MP011@0x52d, MP012@0x47b, MP013@0x7d0 and 284 more scripts; read by FIELD@0x4b3. |
| `0x295146` | floor_object_count | high | investigation | How many objects the floor has. Set by FLINIT@0x9f, SETFLOOROBJ@0x16, $1$FLINIT@0x11b, $2$FLINIT@0x111; read by FIELD@0x40f, $1$FLINIT@0x10d, $2$FLINIT@0x103. |
| `0x2fdf18` | ornament_list_count | high | investigation | How many there are. Set by SETORN@0xa; read by DRAWORN@0xf, ERASEORN@0x2b, SETORN@0x8a, SHOWALLMAP@0x7e9. |
| `0x30236a` | battle_drop_count | high | investigation | How many kinds they left. Set by BTLMAIN@0xff; read by BTLMAIN@0x8b48, RESULT@0xba. |
| `0x673b70` | enemy_level_offset | high | investigation | What SETEN adds to an enemy's level, party_slot_level_offsets of its place. Set by BTLMAIN@0x3ad0; read by SETEN@0x233. |
| `0x6c4ac4` | formation_level_in_work | high | investigation | Its level, from 0. Set by ORGANIZEFORM@0x1d95; read by ORGANIZEFORM@0x1da4. |
| `0x6d4fec` | item_count_in_work | high | investigation | How many of it. Set by FISH@0xd89, HARVEST@0xbf, HUNT@0x1415, MINE@0xc01 and 38 more scripts; read by ADDITEM@0x24, HARVEST@0xc4, MOWGAME@0x4312. |
| `0x774e86` | skill_level_in_work | high | investigation | Its level. Set by GLANCEUNIT@0x2ea8, INFOSK@0x1329, ORGANIZESKILL@0x2a13, SC0020@0x189da and 22 more scripts; read by ADDSKILL@0xc, DRAWSKTIP@0x7d, INFOSK@0x14a5, ORGANIZESKILL@0x2df0 and 1 more script. |
| `0x79d6f8` | condition_level_in_work | high | investigation | How many levels of it. Set by BTLMAIN@0x56b7, GLANCEUNIT@0x2ef3, OBJACT@0x2376, ORGANIZESKILL@0x2de4 and 5 more scripts; read by ADDILL@0x64, BTLMAIN@0x56df, CALCILL@0x181, DRAWILLTIP@0x57. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x7710` | scene_queue | high | investigation | Scenes to play one after another. Set by SCJUMP@0x7d01; read by SYSTEM5@0x33f. |
| `0x9e22` | scenes_since_played | high | investigation | How many scenes of the world map, an area or a town came since scene s was played: ADDPROG adds 1 for each flag that is set. SCJUMP's rules ask for a least number. Set by ADDPROG@0x37; read by SCJUMP@0x3385, ADDPROG@0x3e, $1$SCJUMP@0x155. |
| `0xec45` | cg_seen_bits | high | investigation | The parts of an event's variant seen in any play, a bit each, kept in the shared profile. Set by CGVIEWER@0xdd1, SETMEMOIR@0x172, SETPOLYGON@0x113, SC0000@0x3036f and 76 more scripts; read by SETMEMOIR@0x187, SETPOLYGON@0x146, SC0000@0x303a2, SC0010@0x70ae8 and 75 more scripts. |
| `0x113d4` | pad_button_map | high | investigation | The action each of the pad's twelve buttons stands for. Kept by pad_layout. Set by INITCONFIG6@0xe, CONFIGJOY@0xf69, LOADCONFIG@0xd2; read by FIELD@0x3eac, SYSTEM5@0x235, DRAWFRAME@0xe74, SELACT@0x1d86 and 41 more scripts. |
| `0x11410` | voice_volumes | high | investigation | Option: a voice setting's volume in hundredths of a percent, -1 for a number without one. Set by CONFIGCV@0x633, HISTORY@0xde3, INIT2@0x3a4, INITCONFIG4@0x3a and 4 more scripts; read by ANIME@0x474, BTLMAIN@0x8c3, CONFIG1@0x4062, CONFIG2@0x10b2 and 120 more scripts. |
| `0x117f8` | voice_name_colors | high | investigation | Option: a voice setting's text colour, -1 for a number without one. Set by CONFIGCV@0x620, INIT2@0x35d, INITCONFIG4@0x76, LOADCONFIG@0xa8; read by CHECKCONFIG@0xcd, CONFIG@0xa95, CONFIG1@0x4091, CONFIG2@0x1f96 and 136 more scripts. |
| `0x11be3` | gathering_draws | high | investigation | Numbers of 0 to 99 drawn ahead for what a place to gather gives. Read by FIELD@0x15c, OBJACT@0x1951. |
| `0x11c1c` | map_event_run_counts | high | investigation | How many times each event of a map ran, by map and event: map_event_run_limits stops at so many. Set by FIELD@0x1a1c, MP056@0x9e2, MP136@0x340, MP141@0xd2c and 31 more scripts; read by BTLEND@0x13, FIELD@0x1929, MP011@0x634, MP012@0x4c9 and 96 more scripts. |
| `0x4295c` | map_sprite_flags | high | investigation | The state of each sprite of a map: bit 0 hidden, bit 1 stopped on its last picture, bit 2 at its second place. Set by MOVESKIN@0x8f, MP011@0x59a, MP012@0x4b9, MP013@0x7eb and 395 more scripts; read by DRAWFIELD@0x1aa, MOVESKIN@0x366, MP128@0xd6d, MPEV013@0x3c4 and 32 more scripts. |
| `0x5affc` | map_wall_states | high | investigation | The state of each wall of a map. A map script opens or shuts one here. Set by FIELD@0x3da, MP012@0x4a4, MP026@0x1588, MP033@0x1d47 and 153 more scripts; read by FIELD@0x1aa4. |
| `0x73ae8` | field_mob_rows | high | investigation | The people now on the field: the row of each, as mob_present has it. Set by FIELD@0x816; read by DRAWFIELD@0x114, FIELD@0x35ae, SETMAPTEX@0x42b. |
| `0x73b4c` | field_mob_columns | high | investigation | Its column there. Set by FIELD@0x822; read by DRAWFIELD@0x120, FIELD@0x35ba, SETMAPTEX@0x437. |
| `0x73bb0` | minimap_started_flags | high | investigation | 1 once a floor's small map was set up. Set by FIELD@0x29f; read by DRAWLABTIP@0x22, FIELD@0x263. |
| `0x73f98` | minimap_parts_hidden | high | investigation | 1 for a part of a floor's small map the party has not been to. Set by MP026@0x159d, MP027@0x22c, MP046@0x142f, MP051@0x6de and 176 more scripts; read by DRAWMINIMAP@0x4b, FIELD@0x288. |
| `0x78db8` | map_symbol_hints | med | investigation | For the enemy symbols on the screen, ten at most: what is shown over it. Set by FIELD@0x5cc, MP192@0x717, MPEV051@0x2cd, MPEV052@0xd92 and 9 more scripts; read by FIELD@0x2e35. |
| `0x78dc2` | map_symbol_flags | high | investigation | Its state in bits. Set by FIELD@0x394, MP051@0x772, MP052@0x1471, MP053@0x964 and 23 more scripts; read by DRAWFIELD@0xf7b, FIELD@0x561, SETMAPTEX@0x58. |
| `0x78dcc` | map_symbol_kinds | high | investigation | Its kind, a row of field_symbol. Set by FIELD@0x1f45; read by DRAWFIELD@0xf90, FIELD@0x585, SETMAPTEX@0x43, MPEV051@0x2d7 and 10 more scripts. |
| `0x78dd6` | map_symbol_routes | med | investigation | How it moves. Set by FIELD@0x1f38; read by FIELD@0x5e4. |
| `0x78de0` | map_symbol_facings | high | investigation | Where it looks. Set by FIELD@0x5c0, MP192@0x712, MPEV051@0x2c8, MPEV052@0xd8d and 9 more scripts; read by DRAWFIELD@0x1016, FIELD@0x2e69. |
| `0x78dea` | map_symbol_target_x | high | investigation | The x it goes to. Set by FIELD@0x2f11; read by FIELD@0x2e75. |
| `0x78df4` | map_symbol_target_y | high | investigation | The y. Set by FIELD@0x2f1d; read by FIELD@0x2e81. |
| `0x78dfe` | map_symbol_waits | high | investigation | How long it stands yet. Set by FIELD@0x2f29; read by FIELD@0x2e8d. |
| `0x78e08` | map_symbol_mobs | med | investigation | Which of the field's people it is, 0 for a symbol of its own. Set by FIELD@0x1f52; read by FIELD@0x243e. |
| `0x78e12` | map_symbol_start_x | high | investigation | The x it started from. Set by FIELD@0x1f5f; read by FIELD@0x5a1, MP192@0x708, MPEV051@0x2be, MPEV052@0xd83 and 9 more scripts. |
| `0x78e1c` | map_symbol_start_y | high | investigation | The y. Set by FIELD@0x1f6c; read by FIELD@0x5b4, MP192@0x70d, MPEV051@0x2c3, MPEV052@0xd88 and 9 more scripts. |
| `0x78e27` | mob_present | high | investigation | CHECKMOB: 1 for one of the people who stand about, by its group and number, whose flags let it be there. Set by CHECKMOB@0x7, MP231@0xf52, MP232@0x109a, MP291@0xbaf and 3 more scripts; read by FIELD@0x7dd. |
| `0x914c7` | mob_dismissed | high | investigation | 1 for one a script sent away. Set by MP231@0xf4d, MP232@0x1095, MP291@0xbaa, MPEV292@0x359 and 2 more scripts; read by CHECKMOB@0x14e, DRAWFIELD@0x12c, FIELD@0x35d2. |
| `0xa9b6b` | floor_object_flags | high | investigation | The state of each object of a floor: bit 0 used, bit 1 without its wall, bit 2 without its event, bit 16 there, bit 17 taken until the party comes back. Set by FIELD@0x1be, OBJACT@0xb8, MP087@0x18c1, MPEV032@0x821 and 28 more scripts; read by DRAWFIELD@0xcc5, DRAWMINIMAP@0x14e, FIELD@0x1a5, MP316@0x7d5 and 9 more scripts. |
| `0xc220b` | floor_object_state_kinds | high | investigation | The kind each object of a floor has now, a row of object_kind. Set by FIELD@0x44b, OBJACT@0x69, MP087@0x18b1, MPEV032@0x7d2 and 28 more scripts; read by DRAWFIELD@0x24d, DRAWMINIMAP@0x1ff, FIELD@0x1b4f, OBJACT@0x44 and 29 more scripts. |
| `0xda8ab` | floor_object_offset_x | high | investigation | How far an object was moved from its place, across. Set by MP012@0x589, MP017@0xafd, MP023@0xa5b, MP024@0x8eb and 90 more scripts; read by DRAWFIELD@0xd66, DRAWMINIMAP@0x17c, FIELD@0x1bd2, OBJACT@0x29b. |
| `0xf2f4b` | floor_object_offset_y | high | investigation | Down. Set by MP012@0x599, MP017@0xb0d, MP023@0xa6b, MP024@0x8fb and 90 more scripts; read by DRAWFIELD@0x272, DRAWMINIMAP@0x1aa, FIELD@0x1c08, OBJACT@0x2c2. |
| `0x10b5ef` | world_area_states | high | investigation | What is known of each area, in bits: whether it can be gone to, and whether the player looked at it. Set by ALLMAP@0x1e59; read by ALLMAP@0x1667, INFOFA@0xbfb, MARKLAB@0x115. |
| `0x10b655` | town_trust | high | investigation | How much a town trusts the party: some wares need it. Set by SC1000@0xc364, SC1340@0x16cac, SC1360@0x75c29, SC4050@0xd10b and 33 more scripts; read by ALLMAP@0x3058, SETTOWNTEX@0x54, SHOP@0x129f, SC1000@0xc364 and 36 more scripts. |
| `0x10b6ba` | town_site_states | high | investigation | What is known of each place of the town, in bits: 16 for a minigame. Set by TOWN@0x157b; read by MARKSITE@0x102, TOWN@0x16f0. |
| `0x10b6dd` | battle_result_scenes | high | investigation | The scene that follows, by battle_result. Set by FIELD@0x3489, OBJACT@0x1e9c, MPEV011@0x322, MPEV021@0x482 and 92 more scripts; read by BTL@0x351. |
| `0x10bacd` | scene_seen_flags | high | investigation | 1 once the scene was played in any play, kept in the shared profile. The glossary and the character book open by it. Set by NOVEL@0x3e7, SETINFO@0x2c, SYSTEM5@0x749, SC1000@0x48b81 and 99 more scripts; read by INFOCH@0x1510, NOVEL@0x3f3, SETINFO@0xee, SYSTEM5@0x755 and 100 more scripts. |
| `0x10f94d` | skill_known_levels | high | investigation | The highest level seen of a skill, kept in the shared profile: the book of skills shows as much. Set by ADDITEM@0x174, ADDSKILL@0x4b, BTLMAIN@0x38b0, CALCREVISE@0x482 and 3 more scripts; read by ADDITEM@0x17e, ADDSKILL@0x55, BTLMAIN@0x38ba, CALCREVISE@0x48c and 4 more scripts. |
| `0x11011e` | mission_counts | high | investigation | How much of a mission that counts is done, 999 at most. Set by COUNTMISRECORD@0x99; read by COUNTMISRECORD@0xa0, GETMISRECORD@0x1c3. |
| `0x110182` | formation_levels | high | investigation | The level of each formation the party knows, 0 for none. Set by CHECKFORM@0x83, GAMESTART@0xd7c; read by GAMECLEAR@0x7f3, BTLMAIN@0x9427, CALCREVISE@0x747, CALCREVISE2@0x24e and 4 more scripts. |
| `0x1101b5` | roster_unit_ids | high | investigation | The members in their order. The first five fight: the place in the list is the place on the field. Set by INITGAME@0xdc, ORGANIZEFORM@0x9bc, GAMESTART@0xdba, ORGANIZE@0x9bc and 3 more scripts; read by GAMECLEAR@0x7f8, ORGANIZEFORM@0xa45, ADDILL2@0x2b, ALLMAP@0x4349 and 12 more scripts. |
| `0x11021b` | character_stats | high | investigation | A member's twelve values, all counted. CALCREVISE writes them. Set by CALCREVISE@0x17e, CALCREVISE2@0x1b2; read by BTLMAIN@0x90ba, CALCILL@0x43b, CALCREVISE@0x18e, CALCREVISE2@0x11b and 4 more scripts. |
| `0x1106cb` | character_stats_bare | high | investigation | The same without what is worn. Set by CALCREVISE@0x220; read by CALCREVISE2@0x10b, SELCH@0xadf, USEITEM@0x375. |
| `0x110d6f` | character_skill_levels | high | investigation | The level of each skill in force: its own, learned and worn ones. CALCREVISE writes them. Set by BTLMAIN@0x91e5, CALCREVISE@0x451, ORGANIZESKILL@0x117f, SELACTITEM@0x1770; read by ADDILL2@0x98, BTLMAIN@0x5b65, CALCREVISE@0x3d2, DRAWITTIP@0x2111 and 12 more scripts. |
| `0x12940f` | character_moves_known | high | investigation | The arts and spells it can use, in a row. CALCREVISE writes them. Set by CALCREVISE@0x287, ORGANIZEART@0x11a7, ORGANIZEHEAL@0x1009, SELCARD@0x812; read by CALCREVISE@0x233, ORGANIZEHEAL@0xff7, SELCARD@0x824, SETCHPARAM@0xc2. |
| `0x12bb1f` | character_defence_elements | high | investigation | The element of its body, with what is worn. Set by CALCREVISE@0x125; read by DRAWFRAME@0x1456, ORGANIZEART@0x1cbe, ORGANIZEFORM@0x33ea, ORGANIZERTN@0x14f3 and 2 more scripts. |
| `0x12bb83` | character_hp | high | investigation | A member's HP now. Set by BTLMAIN@0xf0a6, CALCREVISE@0xd6b, CALCREVISE2@0x7c1, FIELD@0x2132 and 4 more scripts; read by ADDILL2@0x66, BTLMAIN@0x442c, CALCREVISE@0xd94, CALCREVISE2@0x7ea and 15 more scripts. |
| `0x12bbe7` | character_max_hp | high | investigation | The most. Set by CALCREVISE@0xd2c, CALCREVISE2@0x782; read by CALCREVISE@0xd72, CALCREVISE2@0x7c8, DRAWFRAME@0x149f, FIELD@0x211d and 9 more scripts. |
| `0x12bc4b` | character_mp | high | investigation | Its SP now. Set by BTLMAIN@0xf0b9, CALCREVISE@0xd7e, CALCREVISE2@0x7d4, FIELD@0x2160 and 2 more scripts; read by CALCREVISE@0xdc3, CALCREVISE2@0x819, DRAWFRAME@0x1598, FIELD@0x2167 and 9 more scripts. |
| `0x12bcaf` | character_max_mp | high | investigation | The most. Set by CALCREVISE@0xd43, CALCREVISE2@0x799; read by CALCREVISE@0xd85, CALCREVISE2@0x7db, DRAWFRAME@0x1583, FIELD@0x2294 and 8 more scripts. |
| `0x12bd13` | character_attack_rows | med | investigation | The attacks its two hands give, counted with the skills. Set by CALCREVISE@0xc8f, CALCREVISE2@0x6e5; read by BTLMAIN@0x90e1, CALCILL@0x462, CALCREVISE@0xce4, CALCREVISE2@0x73a and 6 more scripts. |
| `0x12be3f` | character_last_choices | med | investigation | What it did last in a battle, where the cursor starts next time. Set by SELACT@0x2d8, SELACTITEM@0xd2d; read by SELACT@0x24a, SELACTITEM@0xd0c. |
| `0x12bfcf` | character_condition_levels | high | investigation | The level of each condition on it, kept between battles. Set by ADDILL@0x59, CALCREVISE@0x8ec, CALCREVISE2@0x342, DRAWFRAME@0x195d and 10 more scripts; read by ADDILL@0x4e, BTLMAIN@0x905c, CALCILL@0x3dd, CALCREVISE@0x8d6 and 9 more scripts. |
| `0x12cf6f` | character_worn_conditions | high | investigation | The conditions what it wears gives. Set by CALCREVISE@0x8fe, CALCREVISE2@0x354; read by ADDILL@0x76, CALCREVISE@0x8e1, CALCREVISE2@0x337, FIELD@0x21d4 and 4 more scripts. |
| `0x12df0f` | character_condition_turns | high | investigation | How many turns each lasts yet. Set by ADDILL@0xef, BTLMAIN@0xf2e1, CALCREVISE@0xa67, CALCREVISE2@0x4bd and 2 more scripts; read by ADDILL@0x15b, BTLMAIN@0x9083, CALCILL@0x404, DRAWILLTIP@0xd41 and 4 more scripts. |
| `0x12ef13` | character_levels | high | investigation | Its level, 1 to 99. Set by CALCBASELV@0x5, RESULT@0xa, GAMESTART@0xc0f, SAVE@0x131b and 3 more scripts; read by GAMECLEAR@0x782, SCJUMP@0x27c7, ALLMAP@0x4375, BTLMAIN@0x9265 and 34 more scripts. |
| `0x12ef77` | character_exp | high | investigation | Its experience since that level. Set by RESULT@0x11, GAMESTART@0xc19, USEITEM@0x410; read by GAMECLEAR@0x787, GLANCEUNIT@0x1e85, ORGANIZE@0x1615, ORGANIZEART@0x2066 and 4 more scripts. |
| `0x12f0a3` | character_stat_bonuses | high | investigation | What stones added to its twelve values for good. Set by GAMESTART@0xc54, USEITEM@0x3a4; read by GAMECLEAR@0x79d, CALCREVISE@0x199, USEITEM@0x399. |
| `0x12f553` | character_equipment | high | investigation | What it wears: the two hands, armour, the second armour and an accessory. An item's id, 0 for none. Set by BTLMAIN@0xf093, CALCREVISE@0x2e, CALCREVISE2@0x22, GAMESTART@0xc82 and 3 more scripts; read by GAMECLEAR@0x7a9, COUNTEQU@0x54, ORGANIZEEQU@0x10f2. |
| `0x12f747` | character_learned_skill_levels | high | investigation | The skills learned, with their levels. Set by ADDSKILL@0x1a, GAMESTART@0xcb0; read by GAMECLEAR@0x7b5, ADDSKILL@0x1, BTLMAIN@0x9156, CALCREVISE@0x3c2 and 1 more script. |
| `0x147de7` | character_learned_moves | med | investigation | The arts and spells learned. Set by GAMESTART@0xcde; read by GAMECLEAR@0x7c1, CALCREVISE@0x32d. |
| `0x14a4f7` | character_rows | high | investigation | 0 the front row, 1 the back. Set by GAMESTART@0xc23, ORGANIZEFORM@0x8dc, ORGANIZERTN@0x68, UNITECH@0x1f2; read by GAMECLEAR@0x78c, CHECKSALLY@0x112, CALCREVISE@0x701, CALCREVISE2@0x208 and 5 more scripts. |
| `0x14a55b` | character_trust | high | investigation | 信頼値 in tenths, 0 to 999: 2 more for a won battle, 5 less for falling, 1 less for fleeing. From a point on a member joins in TRUST連撃. Set by BTLMAIN@0x42c9, GAMESTART@0xc2d, RESULT@0x29d9, SC4350@0x27959 and 3 more scripts; read by GAMECLEAR@0x791, SCJUMP@0x49e2, BTLMAIN@0x42d7, DRAWFRAME@0x18c7 and 24 more scripts. |
| `0x14a5bf` | character_logic_ids | high | investigation | The rules by which it fights by itself: whom to choose, a row of target_logic. Two sets of ten. Set by GAMESTART@0xd0c, LOINIT@0xe, ORGANIZERTN@0xadd, $1$LOINIT@0xe and 1 more script; read by GAMECLEAR@0x7cd, ORGANIZERTN@0xac7, RTN@0x17b. |
| `0x14ad8f` | character_logic_moves | high | investigation | What to do then: an item's id, or -2 to -11 for a kind of action. Set by GAMESTART@0xd1a, LOINIT@0x1e, ORGANIZERTN@0xb1e, $1$LOINIT@0x1e and 1 more script; read by GAMECLEAR@0x7d9, ORGANIZERTN@0xb08, RTN@0x1a5. |
| `0x163bff` | character_titles | high | investigation | The title it wears, SETCLASS's choice. Set by SETCLASS@0x6c; read by GLANCEUNIT@0x1d77, ORGANIZEART@0x1ef0, ORGANIZERTN@0x1725, ORGANIZESKILL@0x1e2b. |
| `0x163c63` | item_stock | high | investigation | How many the party has: 99 at most, 1 of a key item. Set by RTN@0x0, SELACT@0x166, SELACTITEM@0x6be, ADDITEM@0x16 and 7 more scripts; read by GAMECLEAR@0x7fd, HUNT@0xac2, SCJUMP@0x4743, ADDITEM@0x1d and 20 more scripts. |
| `0x1653d3` | shop_sold_counts | high | investigation | How many of an item each shop sold. Set by SHOP@0x157e; read by SHOP@0x1b87. |
| `0x16f013` | shop_delivered_counts | high | investigation | How many of an item were brought to each shop. Set by GAMESTART@0xe9a, SHOP@0x1530; read by GAMECLEAR@0x813, SHOP@0x1e0d. |
| `0x178c53` | minigame_results | high | investigation | The best result of each, by kind and number. For a mine, the finds as bits. Set by DRUMPUZZLE@0x80e, HUNT@0x1b2d, MINE@0x15a4, SLIDEPUZZLE@0xaa0; read by HUNT@0x1787, MINE@0x1606. |
| `0x17903b` | minigame_played_flags | high | investigation | 1 once it was begun. Set by ALLMAP@0x24e, TOWN@0x22d, MINE@0xcab. |
| `0x179423` | minigame_play_counts | high | investigation | How many times a kind was played. Set by DRUMPUZZLE@0x7f9, EXTRA@0x24b, FISH@0xd15, HUNT@0x1a12 and 1 more script; read by GETMISRECORD@0x16a, DRUMPUZZLE@0x800, EXTRA@0x236, FISH@0xd1c and 2 more scripts. |
| `0x17942d` | hunt_score_ranking | med | investigation | The best scores of a hunting ground, the highest first. Set by HUNT@0x1b9f; read by GETMISRECORD@0x19d, HUNT@0x1b66. |
| `0x179e58` | fish_record_lengths | high | investigation | The longest of each fish caught, in tenths of a millimetre. Set by FISH@0x198; read by FISH@0x118b, GETMISRECORD@0x13a. |
| `0x179e76` | fish_caught_counts | high | investigation | How many of each were caught. Set by FISH@0x1100; read by FISH@0x1107. |
| `0x179e9b` | mine_found_flags | high | investigation | 1 for a find of a mine that was dug out. Set by MINE@0x1099; read by MINE@0xb63. |
| `0x17a157` | gathering_game_counts | med | investigation | How many of each thing a gathering game gave. Set by MOWGAME@0x1f52; read by MOWGAME@0x1fab. |
| `0x17e727` | sound_channels | high | investigation | 0, 4, 5, 7: the sound channels a scene's effects play on. SYSTEM5 writes it. Set by SYSTEM5@0x1ce; read by NOVEL@0x256, SYSTEM5@0x5b8, MPEV013@0x57d, MPEV016@0x7ec and 136 more scripts. |
| `0x17e748` | scene_graphic_element_numbers | med | investigation | The numbers of the page's graphic elements, by what they show. Set by INIT2@0x0, SETPOLYGON@0x2eb, HIDEWIN@0x695, GAMECLEAR@0x557 and 187 more scripts; read by ALLMAP@0x41e5, SETPOLYGON@0x206, HIDEWIN@0x685, GAMECLEAR@0x9e8 and 189 more scripts. |
| `0x17e7e2` | quad_alphas | high | investigation | Four 255: the corners of a rectangle a script draws as a polygon. Set by CALLBACK_LOAD@0x112, INIT2@0x78; read by ALLMAP@0x558, ANIME@0x1282, BTL@0x1d5, BTLMAIN@0x9bd3 and 333 more scripts. |
| `0x17e7e6` | quad_colours | high | investigation | Its corners' colours. Set by CALLBACK_LOAD@0x117, INIT2@0x7d; read by ALLMAP@0x558, ANIME@0x1282, BTL@0x1d5, BTLMAIN@0x9bd3 and 333 more scripts. |
| `0x17eb43` | scene_script_ids | high | investigation | SCINIT: the scene's script. Set by SCINIT@0x0, $1$SCINIT@0x0, $2$SCINIT@0x0; read by SYSTEM5@0x387. |
| `0x186073` | scene_over_screen_flags | high | investigation | SCINIT: 1 for a scene that plays over the screen it was called from, a talk on a map. Set by SCINIT@0x1103, $2$SCINIT@0xaa; read by ALLMAP@0x3ffd, TOWN@0x32d8, MPEV011@0x270, MPEV012@0x1c5 and 105 more scripts. |
| `0x18d5a8` | cg_pass_pictures | med | investigation | EVINIT: the pictures of the event's variant, by set. Set by CGVIEWER@0x27f3, INIT2@0x941, SETMEMOIR@0x421, SETPOLYGON@0x4d1 and 81 more scripts; read by CGVIEWER@0x1461, SETMEMOIR@0x1c3, SETPOLYGON@0x157, SC0000@0x1166 and 76 more scripts. |
| `0x18d5c8` | event_cg_overlay_pictures | med | investigation | EVINIT: the parts laid over it. Set by CGVIEWER@0x27f8, INIT2@0x946, SETMEMOIR@0x426, SETPOLYGON@0x4d6 and 81 more scripts; read by CGVIEWER@0x2863, INIT2@0x9b1, SETPOLYGON@0x379, SC0000@0x305fe and 76 more scripts. |
| `0x18d668` | event_cg_overlay_x | med | investigation | EVINIT: a part's x. Set by CGVIEWER@0x27fd, INIT2@0x94b, SETMEMOIR@0x42b, SETPOLYGON@0x4db and 81 more scripts; read by CGVIEWER@0x2895, INIT2@0x9e3, SETPOLYGON@0x3ab, SC0000@0x30630 and 76 more scripts. |
| `0x18d708` | event_cg_overlay_y | med | investigation | EVINIT: a part's y. Set by CGVIEWER@0x2802, INIT2@0x950, SETMEMOIR@0x430, SETPOLYGON@0x4e0 and 81 more scripts; read by CGVIEWER@0x28a0, INIT2@0x9ee, SETPOLYGON@0x3b6, SC0000@0x3063b and 76 more scripts. |
| `0x18d7a8` | cg_pass_save_pictures | med | investigation | EVINIT: the small pictures of the event for a save's slot. Set by CGVIEWER@0x2807, INIT2@0x955, SETMEMOIR@0x435, SETPOLYGON@0x4e5 and 79 more scripts; read by ALLMAP@0x4187, SAVE@0x105b. |
| `0x18d7cc` | cg_gallery_events | high | investigation | CGINIT: the event picture at 250 x tab + 10 x thumbnail + place. Set by CGINIT@0x0, $1$CGINIT@0x0, $2$CGINIT@0x0, $12$CGINIT@0x0; read by CGVIEWER@0xceb, SETMEMOIR@0x8c. |
| `0x18fedc` | cg_gallery_variants | high | investigation | CGINIT: its variant. Set by CGINIT@0x5, $1$CGINIT@0x5, $2$CGINIT@0x5, $12$CGINIT@0x5; read by CGVIEWER@0xd09, SETMEMOIR@0xaa. |
| `0x1925ec` | cg_view_offset_x | med | investigation | How far the viewer may move the picture sideways. CGINIT leaves it 0. Read by CGVIEWER@0x14d8. |
| `0x194cfc` | cg_view_offset_y | med | investigation | How far down. Read by CGVIEWER@0x14fd. |
| `0x19740c` | cg_gallery_alt_unlocks | med | investigation | Another way to open an entry. CGINIT leaves it 0. Read by CGVIEWER@0xd41, SETMEMOIR@0xe2. |
| `0x19e967` | cg_thumbnail_seen_counts | med | investigation | How many of a thumbnail's pictures were seen, by 25 x tab + thumbnail. Set by SETMEMOIR@0x7; read by CGMODE@0x9d4, CGVIEWER@0xcae, SETMEMOIR@0x1e6. |
| `0x19ed4f` | cg_thumbnail_entry_counts | med | investigation | How many it has. Set by SETMEMOIR@0x13, CGMODE@0xe59; read by CGMODE@0x1690, SETMEMOIR@0x20a. |
| `0x19f139` | replay_entries | high | investigation | SPINIT: the script of a replayed scene, or a movie, by 10 x page + place. Set by SPINIT@0x0, $2$SPINIT@0x0; read by SETMEMOIR@0x2a4 and 2 more scripts. |
| `0x19f2c9` | replay_alternate_entries | med | investigation | SPINIT: another entry for four of them. Set by SPINIT@0x5, $12$SPINIT@0x0 and 1 more script; read by SETMEMOIR@0x2b6 and 2 more scripts. |
| `0x19f459` | replay_kinds | high | investigation | SPINIT: 1 a scene, 2 a movie. Set by SPINIT@0xa, $2$SPINIT@0x5; read by SETMEMOIR@0x2c8 and 1 more script. |
| `0x19f614` | replay_seen_flags | high | investigation | SETMEMOIR: 1 for an open entry. Set by SETMEMOIR@0x256. |
| `0x19f7a4` | music_unlock_resources | high | investigation | MUINIT: the music file whose hearing opens the track. Set by MUINIT@0xa; read by SETMEMOIR@0x377. |
| `0x19f808` | music_bgm_numbers | high | investigation | MUINIT: the track's number as bgm_track_in_play has it. Set by MUINIT@0xf; read by MMODE@0x8ba. |
| `0x19f86c` | music_pages | high | investigation | MUINIT: its page of the music list. Set by MUINIT@0x0; read by MMODE@0x1084, SETMEMOIR@0x385. |
| `0x19f8d0` | music_slots | high | investigation | MUINIT: its place there. Set by MUINIT@0x5; read by MMODE@0x10ce, SETMEMOIR@0x393. |
| `0x19f95f` | music_unlocked_tracks | med | investigation | 1 for a track heard in any play. Set by SETMEMOIR@0x346, MMODE@0xb25; read by MMODE@0x863, SETMEMOIR@0x3a1. |
| `0x19ffa0` | bgm_track_positions | high | investigation | SNINIT: the points the engine repeats the music from: column 1 where it begins, 2 and 3 the stretch it repeats. Set by SNINIT@0x0, MMODE@0x94a, TOWN@0x41e; read by ALLMAP@0x3fa, BTLMAIN@0x29f, CONFIG@0x98d, EXTRA@0x4f and 126 more scripts. |
| `0x1a0131` | room_guide_character_ids | high | investigation | EUINIT: the guide's voice character: 16, エウシュリーちゃん. Set by EUINIT@0x0, ROOM@0x27; read by CGMODE@0x1372, MMODE@0xce9, ROOM@0xbc and 1 more script. |
| `0x1a0145` | room_guide_weights | med | investigation | EUINIT: how likely the guide is. Set by EUINIT@0x5; read by ROOM@0x35. |
| `0x1a0159` | room_guide_bgm | high | investigation | EUINIT: the music with the guide. Set by EUINIT@0xa; read by MMODE@0x11e0, ROOM@0xf4 and 1 more script. |
| `0x1a016d` | room_guide_pictures | high | investigation | EUINIT: the guide's picture. Set by EUINIT@0xf; read by CGMODE@0xf62, ROOM@0x905 and 1 more script. |
| `0x1a0181` | room_guide_backgrounds | high | investigation | EUINIT: the picture behind. Set by EUINIT@0x14; read by CGMODE@0xf4d, ROOM@0x8f0 and 1 more script. |
| `0x1a01e5` | info_guide_character_ids | med | investigation | ININIT: the character on the information pages: 16. Set by ININIT@0x0, INFO@0x22; read by INFO@0x145. |
| `0x1a0225` | glossary_sort_keys | high | investigation | VIINIT: its place in the list. Set by INFOVO@0x7ca, VIINIT@0xa, $2$VIINIT@0x0, $1$VIINIT@0x0. |
| `0x1a060d` | glossary_flags | high | investigation | VIINIT: what opens it: a scene_seen_flags number + 1, any of them. Set by VIINIT@0x19, $2$VIINIT@0xf, $1$VIINIT@0xf; read by SETINFO@0x70. |
| `0x1af06d` | glossary_categories | high | investigation | VIINIT: its page. Set by VIINIT@0x14, INFOVO@0x811, $2$VIINIT@0xa, $1$VIINIT@0xa. |
| `0x1af456` | profile_sort_keys | high | investigation | CIINIT: its place in the list. Set by INFOCH@0x731, CIINIT@0x14. |
| `0x1af83e` | profile_met_speakers | high | investigation | CIINIT: the speakers whose meeting opens it, any of them. Set by CIINIT@0x2d; read by INFOCH@0x1526, SETINFO@0x1f7. |
| `0x1b07de` | profile_flags | high | investigation | CIINIT: the scenes that open it, a scene_seen_flags number + 1. Set by CIINIT@0x113; read by INFOCH@0x148b, SETINFO@0x168. |
| `0x1b3e8e` | profile_pictures | high | investigation | CIINIT: the character's picture. Set by CIINIT@0x28; read by INFOCH@0x1343. |
| `0x1b4277` | rule_book_sort_keys | high | investigation | BIINIT: its place in the list. Set by INFOBA@0x7ca, BIINIT@0xa. |
| `0x1b465f` | rule_book_categories | high | investigation | BIINIT: its page. Set by BIINIT@0x14, INFOBA@0x811. |
| `0x1b4a47` | rule_book_pictures | high | investigation | BIINIT: its picture. Set by BIINIT@0x19; read by INFOBA@0x13f3. |
| `0x1b4e30` | objective_sort_keys | high | investigation | FAINIT: an objective's place in the list ルートマップ. Set by INFOFA@0x9cd, FAINIT@0x0, $1$FAINIT@0x0, $2$FAINIT@0x0. |
| `0x1b5218` | objective_areas | high | investigation | FAINIT: the world area it marks. Set by FAINIT@0x46, $1$FAINIT@0xa, $2$FAINIT@0xa; read by INFOFA@0xbc5, MARKLAB@0x3e, MARKSITE@0x7b. |
| `0x1b5600` | objective_maps | med | investigation | FAINIT: the map it marks. No objective of this version has one. Read by INFOFA@0xc9e, MARKLAB@0xb8, MARKSITE@0x3e. |
| `0x1b59e8` | objective_towns | high | investigation | FAINIT: the town it marks. Set by FAINIT@0x177; read by INFOFA@0xc1d, MARKLAB@0x7b, MARKSITE@0x89. |
| `0x1b5dd0` | objective_town_sites | high | investigation | FAINIT: the site there. Set by FAINIT@0x17c; read by MARKSITE@0xa5. |
| `0x1b61b8` | objective_required_flags | high | investigation | FAINIT: flags + 1 that must be set for it to appear. Set by FAINIT@0xa, $1$FAINIT@0xf, $2$FAINIT@0xf; read by SETFATE@0xbe. |
| `0x1b6d70` | objective_forbidding_flags | high | investigation | FAINIT: flags + 1 that must not be. Set by FAINIT@0x48d; read by SETFATE@0x118. |
| `0x1b7928` | objective_done_required_flags | high | investigation | FAINIT: flags + 1 that must be set for it to be done. Set by FAINIT@0xf, $1$FAINIT@0x14, $2$FAINIT@0x14; read by SETFATE@0x25b. |
| `0x1b84e0` | objective_done_forbidding_flags | high | investigation | FAINIT: flags + 1 that must not be. Read by SETFATE@0x2ba. |
| `0x1b9098` | objective_closed_required_flags | high | investigation | FAINIT: flags + 1 that must be set for it to be closed without being done. Set by FAINIT@0x69, $1$FAINIT@0x19, $2$FAINIT@0x19; read by SETFATE@0x184. |
| `0x1b9c50` | objective_closed_forbidding_flags | high | investigation | FAINIT: flags + 1 that must not be. Read by SETFATE@0x1e3. |
| `0x1ba80a` | option_item_tabs | high | investigation | OPINIT1: the page an option is on, by 100 x section + number. Set by OPINIT1@0x0, CONFIG1@0x13bb. |
| `0x1bb7aa` | option_item_sort_codes | high | investigation | OPINIT1: its place on the page. Set by OPINIT1@0x5; read by CONFIG1@0x13f7. |
| `0x1bc74a` | option_item_controls | high | investigation | OPINIT1: how it is changed: a switch, a gauge, a list. Set by OPINIT1@0xf, CONFIG1@0x156d; read by CONFIG1@0x2bda. |
| `0x1c638a` | option_page_orders | high | investigation | OPINIT2: the place of an option page in the list. Set by OPINIT2@0x0; read by CONFIG1@0x13e9. |
| `0x1c63b2` | new_game_option_kinds | high | investigation | GSINIT: how the choice is drawn, 4 for the two answers of the notice. Set by GAMESTART@0x8fb, GSINIT@0x5; read by GAMESTART@0x5bd. |
| `0x1c63da` | tutorial_window_x | high | investigation | TUINIT: the window's x. Set by TUINIT@0xf; read by TUTORIAL@0x0. |
| `0x1c67c2` | tutorial_window_y | high | investigation | TUINIT: its y. Set by TUINIT@0x14; read by TUTORIAL@0xc. |
| `0x1c6baa` | tutorial_page_counts | med | investigation | TUINIT: how many pages it has. Set by TUINIT@0x0; read by SETTUTORIAL@0x35. |
| `0x1c7762` | tutorial_places | med | investigation | TUINIT: where it is asked for, on six of them. Set by TUINIT@0x5; read by SETTUTORIAL@0xf3. |
| `0x1c7f32` | tutorial_required_flags | high | investigation | TUINIT: flags + 1 that must be set. Set by TUINIT@0xa5; read by SETTUTORIAL@0x14b. |
| `0x1c8aea` | tutorial_barring_flags | high | investigation | TUINIT: flags + 1 that must not be. Set by TUINIT@0xaa; read by SETTUTORIAL@0x1a5. |
| `0x1c96cc` | speaker_history_pictures | high | investigation | CNINIT: the speaker's faces in the history of the page. Set by CNINIT@0xa, $1$CNINIT@0xa, $2$CNINIT@0xf; read by HISTORY@0x1807. |
| `0x1c9e9c` | speaker_name_pictures | med | investigation | CNINIT: a picture of the name. Set by CNINIT@0xf, $1$CNINIT@0xf, $2$CNINIT@0x14; read by SETTOWNTEX@0x109. |
| `0x1ca284` | unit_sexes | high | investigation | EBINIT: 1 a man, 2 a woman, 3 neither. Set by EBINIT@0x5, $1$EBINIT@0x5, $2$EBINIT@0x5; read by ANIME@0x3ea, BTLMAIN@0x710, CONFIG@0x794, CONFIG1@0x3fad and 159 more scripts. |
| `0x1ca66c` | unit_voice_characters | high | investigation | EBINIT: the voice character of a unit, and of the speaker with its number. Set by EBINIT@0x0, $1$EBINIT@0x0, $2$EBINIT@0x0; read by ANIME@0x3f6, BTLMAIN@0x71c, CONFIG@0x7a0, CONFIG1@0x3fb9 and 155 more scripts. |
| `0x1caa54` | voice_setting_by_character | high | investigation | CVINIT: the voice setting that holds a voice character. Set by CVINIT@0xaa, BTLMAIN@0x738, RETRY@0x11d, TITLE@0x187 and 2 more scripts; read by ANIME@0x3fd, BTLMAIN@0x723, CONFIG@0x7a7, CONFIG1@0x3fc0 and 155 more scripts. |
| `0x1cae3c` | voice_setting_name_colors | high | investigation | CVINIT: the setting's text colour to begin with. Set by CVINIT@0x0, $1$CVINIT@0x0, $2$CVINIT@0x0; read by CONFIGCV@0x627, INIT2@0x341, INITCONFIG4@0x68. |
| `0x1cb224` | voice_setting_default_volumes | high | investigation | CVINIT: its volume to begin with, 10000 the whole. Set by CVINIT@0x5, $1$CVINIT@0x5, $2$CVINIT@0x5; read by CONFIGCV@0x63a, INIT2@0x388, INITCONFIG4@0x2c. |
| `0x1cb60f` | voice_setting_speakers | high | investigation | CVINIT: the speaker the option page shows for it. Set by CVINIT@0xa5, $1$CVINIT@0x1e, $2$CVINIT@0x1e; read by CONFIG2@0x1159, CONFIGCV@0x879, ORGANIZEFORM@0x5c, RESULT@0x639. |
| `0x1cb9f7` | voice_setting_sort_keys | high | investigation | CVINIT: its place on the page. Set by CONFIG2@0x1102, CVINIT@0xa, $1$CVINIT@0xa, $2$CVINIT@0xa. |
| `0x1cbddf` | voice_setting_sample_voices | high | investigation | CVINIT: the voice played to try it. Set by CVINIT@0x19, CONFIG2@0x1282, $1$CVINIT@0x28, $2$CVINIT@0x28; read by CONFIG2@0x10a1, CONFIGCV@0xfd. |
| `0x1cc1c7` | voice_setting_pictures | high | investigation | CVINIT: its two pictures. Set by CVINIT@0x1e, CONFIG2@0x1134, $1$CVINIT@0x2d, $2$CVINIT@0x2d; read by CONFIG2@0x14a4, CONFIGCV@0xaf4, ORGANIZEFORM@0x37c1, RESULT@0x6d1. |
| `0x1cc9b0` | character_list | high | investigation | The members as a page lists them. Set by ORGANIZESKILL@0x2e, SELCH@0x909, SELLOGIC@0x766, SETCHLIST@0x71 and 1 more script; read by ORGANIZEART@0x63, ORGANIZEEQU@0x66, ORGANIZERTN@0x63, ORGANIZESKILL@0x63 and 4 more scripts. |
| `0x1ccb02` | gathering_chances | high | investigation | DIINIT: the chance of each of a place's six finds, in hundredths. Set by DIINIT@0x0, $1$DIINIT@0x0, $2$DIINIT@0x0; read by OBJACT@0x196b. |
| `0x1cd462` | gathering_items | high | investigation | DIINIT: the item found. Set by DIINIT@0x5, DRAWLABTIP@0x134, HARVEST@0x1f, INFOIT@0xb07 and 2 more scripts; read by DRAWLABTIP@0x102, HARVEST@0xa8, INFOIT@0xaf5, OBJACT@0x1935. |
| `0x1cddc2` | gathering_required_flags | high | investigation | DIINIT: the flag + 1 a find needs. Read by DRAWLABTIP@0xc86, OBJACT@0x29be. |
| `0x1ce722` | gathering_barring_flags | high | investigation | DIINIT: the flag + 1 that stops it. Read by DRAWLABTIP@0xcc0, OBJACT@0x29f8. |
| `0x1cf082` | harvest_counts | med | investigation | How many of each find the place gave this time. Set by OBJACT@0x18eb; read by HARVEST@0x44, OBJACT@0x198b. |
| `0x1d1d6c` | map_sprite_pictures | high | investigation | MPnnn: a sprite's picture. Set by SETMAPDATA@0x23, MP011@0x0, MP012@0x0, MP013@0x0 and 281 more scripts; read by DRAWFIELD@0x78, SETMAPTEX@0x25e. |
| `0x1d1dd0` | map_sprite_order_offsets | med | investigation | MPnnn: how far before or behind its place it is drawn. Set by MP011@0x5, MP012@0x5, MP013@0x5, MP016@0x5 and 280 more scripts; read by DRAWFIELD@0x20c. |
| `0x1d1e98` | map_sprite_x | high | investigation | MPnnn: its x. Set by MOVESKIN@0x257, MP011@0xa, MP012@0xa, MP013@0xa and 281 more scripts; read by DRAWFIELD@0xbcf, MOVESKIN@0x46. |
| `0x1d1efc` | map_sprite_y | high | investigation | MPnnn: its y. Set by MOVESKIN@0x28f, MP011@0xf, MP012@0xf, MP013@0xf and 281 more scripts; read by DRAWFIELD@0x1ca, MOVESKIN@0x52. |
| `0x1d1f60` | map_sprite_widths | high | investigation | MPnnn: how wide it is. Set by MP011@0x14, MP012@0x14, MP013@0x14, MP016@0x14 and 280 more scripts; read by DRAWFIELD@0xb52, SETMAPTEX@0x30c. |
| `0x1d1fc4` | map_sprite_heights | high | investigation | MPnnn: how high. Set by MP011@0x19, MP012@0x19, MP013@0x19, MP016@0x19 and 280 more scripts; read by DRAWFIELD@0xb7c, SETMAPTEX@0x313. |
| `0x1d2028` | map_sprite_frame_counts | high | investigation | MPnnn: how many pictures its motion has. Set by MP011@0x1e, MP012@0x1e, MP013@0x1e, MP016@0x1e and 280 more scripts; read by DRAWFIELD@0x784, MPEV101@0x4b6, MPEV251@0x413, MPEV252@0x412 and 106 more scripts. |
| `0x1d208c` | map_sprite_frame_columns | high | investigation | MPnnn: how many stand in a row. Set by MP011@0x23, MP012@0x23, MP013@0x23, MP016@0x23 and 280 more scripts; read by DRAWFIELD@0x799, MPEV101@0x4b6, MPEV251@0x413, MPEV252@0x412 and 106 more scripts. |
| `0x1d20f0` | map_sprite_frame_times | high | investigation | MPnnn: how long the motion takes, in milliseconds. Set by MP011@0x28, MP012@0x28, MP013@0x28, MP016@0x28 and 280 more scripts; read by DRAWFIELD@0x776. |
| `0x1d2154` | map_sprite_movie_flags | med | investigation | MPnnn: 1 for a movie. Set by SETMAPDATA@0x28, MP011@0x32, MP012@0x32, MP013@0x32 and 281 more scripts; read by SETMAPTEX@0x2f0. |
| `0x1d21b8` | map_sprite_blend_modes | med | investigation | MPnnn: how it is laid over the map. Set by MP011@0x2d, MP012@0x2d, MP013@0x2d, MP016@0x2d and 280 more scripts; read by DRAWFIELD@0xc6f. |
| `0x1d2280` | map_sprite_movable_flags | med | investigation | MPnnn: 1 for one MOVESKIN moves. Set by SETMAPDATA@0x32, MP011@0x41, MP012@0x41, MP013@0x41 and 281 more scripts; read by MOVESKIN@0x38, MPEV046@0x169, MPEV048@0x1df, MPEV138@0x12b and 131 more scripts. |
| `0x1d22e4` | map_sprite_second_x | high | investigation | MPnnn: the x of its second place. Set by MP011@0x46, MP012@0x46, MP013@0x46, MP016@0x46 and 280 more scripts; read by DRAWFIELD@0xbb4, MOVESKIN@0xaf. |
| `0x1d2348` | map_sprite_second_y | high | investigation | MPnnn: the y. Set by MP011@0x4b, MP012@0x4b, MP013@0x4b, MP016@0x4b and 280 more scripts; read by DRAWFIELD@0xbc0, MOVESKIN@0xc2. |
| `0x1d23ac` | map_wall_point_counts | high | investigation | MPnnn: how many corners a wall has. Set by FIELD@0x1e1a, SETMAPDATA@0x37, MP011@0x375, MP012@0x287 and 285 more scripts; read by FIELD@0x3cc. |
| `0x1d2794` | map_wall_x | high | investigation | MPnnn: their x. Set by FIELD@0x1e00, MP011@0x37a, MP012@0x28c, MP013@0x69a and 284 more scripts. |
| `0x1eae34` | map_wall_y | high | investigation | MPnnn: their y. Set by FIELD@0x1e0d, MP011@0x37f, MP012@0x291, MP013@0x69f and 284 more scripts. |
| `0x2034d4` | map_wall_closed_flags | med | investigation | MPnnn: 1 for a wall that closes on itself. Set by FIELD@0x1a74. |
| `0x2038bc` | map_wall_events | high | investigation | MPnnn: the event it goes with: a passage's. Set by FIELD@0x1e34, SETMAPDATA@0x3c, MP061@0xceb, MP171@0x159 and 102 more scripts; read by FIELD@0x1ad6. |
| `0x203ca4` | map_wall_kinds | med | investigation | MPnnn: what kind of wall it is. Set by FIELD@0x1e41, SETMAPDATA@0x41, MP011@0x384, MP012@0x296 and 285 more scripts. |
| `0x20408c` | map_land_kinds | high | investigation | MPnnn: the kind of a stretch of ground, a row of land. Set by FIELD@0x1e75, SETMAPDATA@0x46, MP011@0x44c, MP012@0x345 and 144 more scripts. |
| `0x2040f0` | map_land_point_counts | high | investigation | MPnnn: how many corners it has. Set by FIELD@0x1e68, SETMAPDATA@0x4b, MP011@0x451, MP012@0x34a and 285 more scripts. |
| `0x204154` | map_land_x | high | investigation | MPnnn: their x. Set by FIELD@0x1e4e, MP011@0x456, MP012@0x34f, MP013@0x6e0 and 140 more scripts. |
| `0x206864` | map_land_y | high | investigation | MPnnn: their y. Set by FIELD@0x1e5b, MP011@0x45b, MP012@0x354, MP013@0x6e5 and 140 more scripts. |
| `0x208f74` | map_object_floor_slots | high | investigation | MPnnn: which object of the floor stands here, a column of floor_object_flags. Set by DRAWMINIMAP@0x116, SETMAPDATA@0x50, MP011@0x48d, MP012@0x39a and 249 more scripts; read by DRAWFIELD@0xb9, DRAWMINIMAP@0x142, FIELD@0x19c2, OBJACT@0x183 and 28 more scripts. |
| `0x20935c` | map_object_x | high | investigation | MPnnn: its x. Set by MP011@0x492, MP012@0x39f, MP013@0x708, MP016@0xd02 and 247 more scripts; read by DRAWFIELD@0xd58, DRAWMINIMAP@0x16e, FIELD@0x1bdd, OBJACT@0x28d. |
| `0x209744` | map_object_y | high | investigation | MPnnn: its y. Set by MP011@0x497, MP012@0x3a4, MP013@0x70d, MP016@0xd07 and 247 more scripts; read by DRAWFIELD@0x264, DRAWMINIMAP@0x19c, FIELD@0x1c13, OBJACT@0x2b4. |
| `0x209b2c` | map_object_events | high | investigation | MPnnn: the map event it starts. Set by SETMAPDATA@0x55, MP087@0x1256, MP456@0x755, MP511@0x212 and 2 more scripts; read by FIELD@0x1c89. |
| `0x209f14` | map_event_flags | high | investigation | MPnnn: how an event starts: 1 by the button, 2 and 4 by touch; 0x10000 it needs flags, 0x20000 flags stop it, 0x40000 only so many times, 0x80000 only with a member. Set by SETMAPDATA@0x5a, FIELD@0x1da1, MP011@0x4a1, MP012@0x3cc and 285 more scripts; read by FIELD@0x182c. |
| `0x209fdc` | map_event_run_limits | high | investigation | MPnnn: how many times it runs. Set by SETMAPDATA@0x5f, MP511@0x2c1, MP013@0x74e, MP024@0x703 and 185 more scripts; read by FIELD@0x1934. |
| `0x20a0a4` | map_event_required_flags | high | investigation | MPnnn: the flags it needs, as they are numbered. Set by SETMAPDATA@0x64, MP563@0x7e8, MP564@0xae1, MP565@0x9f9 and 81 more scripts; read by FIELD@0x185e. |
| `0x20a48c` | map_event_barring_flags | high | investigation | MPnnn: the flags that stop it. Set by SETMAPDATA@0x69, MP013@0x758, MP024@0x708, MP033@0x18d3 and 89 more scripts; read by FIELD@0x18d2. |
| `0x20a874` | map_event_members | high | investigation | MPnnn: the member it needs. Set by SETMAPDATA@0x6e; read by FIELD@0x195f. |
| `0x20a93c` | map_event_point_counts | high | investigation | MPnnn: how many corners its place has. Set by FIELD@0x1e9c, SETMAPDATA@0x73, MP011@0x4a6, MP012@0x3d1 and 285 more scripts; read by FIELD@0x1aee. |
| `0x20aa04` | map_event_x | high | investigation | MPnnn: their x. Set by FIELD@0x1e82, MP011@0x4ab, MP012@0x3d6, MP013@0x73f and 284 more scripts. |
| `0x20f824` | map_event_y | high | investigation | MPnnn: their y. Set by FIELD@0x1e8f, MP011@0x4b0, MP012@0x3db, MP013@0x744 and 284 more scripts. |
| `0x214644` | map_event_icons | med | investigation | MPnnn: the mark shown over it. Set by SETMAPDATA@0x78, FIELD@0x1dc2, MP091@0x8e1, MP139@0xb42 and 43 more scripts; read by FIELD@0x2809. |
| `0x21470c` | map_mob_kinds | high | investigation | MPnnn: an enemy symbol's kind, a row of field_symbol. Set by SETMAPDATA@0x7d, MP051@0x4c9, MP052@0xf01, MP053@0x662 and 28 more scripts; read by FIELD@0x4ee. |
| `0x214770` | map_mob_formations | high | investigation | MPnnn: the party it stands for, a row of ESINIT's. Set by SETMAPDATA@0x82, MP051@0x4ce, MP052@0xf06, MP053@0x667 and 21 more scripts; read by FIELD@0x2372. |
| `0x2147d4` | map_mob_events | high | investigation | MPnnn: the map event it starts in place of a battle. Set by SETMAPDATA@0x87, MP256@0xaaf, MP257@0x8e2, MP261@0x15b7 and 1 more script; read by FIELD@0x2364. |
| `0x219726` | land_step_sounds | med | investigation | LAINIT: the sounds of a step on it. Set by LAINIT@0xa; read by DRAWWALK@0x253, FIELD@0x26d0. |
| `0x2197ee` | land_sprite_sets | high | investigation | LAINIT: how the leader looks on it. Set by LAINIT@0x0; read by DRAWCH@0x11, DRAWJUMP@0x16c, DRAWWALK@0x206, FIELD@0x264f and 1 more script. |
| `0x2198b6` | land_flags | med | investigation | LAINIT: 1 for ground that is drawn otherwise. Set by LAINIT@0x5; read by DRAWCH@0x2c0, DRAWJUMP@0x6ae, DRAWWALK@0x726, FIELD@0x46cc. |
| `0x21997e` | land_speed_percents | high | investigation | LAINIT: what it adds to the leader's speed, in hundredths. Set by LAINIT@0xf; read by DRAWWALK@0x195, FIELD@0x272d. |
| `0x219a46` | land_drift_x | high | investigation | LAINIT: how it carries the leader, across. Set by LAINIT@0x9f; read by FIELD@0x2a55. |
| `0x219b0e` | land_drift_y | high | investigation | LAINIT: down. Set by LAINIT@0xa4; read by FIELD@0x2a76. |
| `0x21a5fe` | object_widths | high | investigation | OBINIT2: how wide a kind of object is. Set by OBINIT@0xaf; read by DRAWLABTIP@0x5b0, DRAWFIELD@0xd12. |
| `0x21a9e6` | object_heights | high | investigation | OBINIT2: how high. Set by OBINIT@0xb4; read by DRAWLABTIP@0x5be, DRAWFIELD@0xd35. |
| `0x21b59e` | object_animation_times | med | investigation | OBINIT2: how long its motion takes. Set by OBINIT@0x345; read by DRAWFIELD@0x844. |
| `0x21bd6e` | object_fade_times | high | investigation | OBINIT2: how long it takes to change into the next kind, in milliseconds. Set by OBINIT@0x186; read by OBJACT@0x158, MPEV032@0x8c1, MPEV043@0x4e3, MPEV081@0x506 and 25 more scripts. |
| `0x21c156` | object_next_kinds | high | investigation | OBINIT2: the kind it becomes when it is used. Set by OBINIT@0x18b; read by OBJACT@0x54, MPEV032@0x7bd, MPEV043@0x3df, MPEV081@0x402 and 25 more scripts. |
| `0x21c53e` | object_use_sounds | high | investigation | OBINIT2: the sound of that. Set by OBINIT@0x192; read by OBJACT@0x13b, MPEV032@0x8a4, MPEV043@0x4c6, MPEV081@0x4e9 and 25 more scripts. |
| `0x21c926` | object_pictures | high | investigation | OBINIT2: its picture. Set by OBINIT@0xa0; read by DRAWLABTIP@0x3fe, DRAWFIELD@0xcf6, OBJACT@0x87, SETFLOORTEX@0x28 and 28 more scripts. |
| `0x21e096` | object_draw_order_offsets | high | investigation | OBINIT2: how far behind its place it is drawn. Set by OBINIT2@0x0; read by DRAWFIELD@0x28b. |
| `0x21e47e` | object_wall_point_counts | high | investigation | OBINIT2: how many corners its wall has. Set by OBINIT2@0x38; read by FIELD@0x1b78. |
| `0x21e866` | object_wall_x | high | investigation | OBINIT2: their x, from its place. Set by OBINIT2@0x3d; read by FIELD@0x1beb. |
| `0x236f06` | object_wall_y | high | investigation | OBINIT2: their y. Set by OBINIT2@0x42; read by FIELD@0x1c21. |
| `0x24f5a6` | object_event_point_counts | high | investigation | OBINIT2: how many corners the place has from which it is used. Set by OBINIT2@0x47; read by FIELD@0x1c66. |
| `0x24f98e` | object_event_x | high | investigation | OBINIT2: their x. Set by OBINIT2@0x4c; read by FIELD@0x1d21. |
| `0x26802e` | object_event_y | high | investigation | OBINIT2: their y. Set by OBINIT2@0x51; read by FIELD@0x1d57. |
| `0x2806ce` | object_category_sort_keys | med | investigation | OBINIT: a class of objects, 1 to 16, in the makers' list. Set by OBINIT@0x5; read by DRAWMINIMAP@0x22e. |
| `0x280732` | floor_areas | high | investigation | MPINIT: the area of the world map the floor belongs to. Set by MPINIT@0x5, $1$MPINIT@0x5, $2$MPINIT@0x5; read by ALLMAP@0x18e2, DRAWLABTIP@0x30, FIELD@0x219, INFOIT@0xa48 and 305 more scripts. |
| `0x280f02` | floor_minimap_offset_y | med | investigation | ATINIT: how far its small map is moved, down. Set by ATINIT@0x4f1; read by DRAWFIELD@0x11eb, DRAWMINIMAP@0x2cb. |
| `0x2812ea` | floor_minimap_scales | med | investigation | ATINIT: 10 for a floor with a small map. Set by ATINIT@0x5, $1$ATINIT@0x5, $2$ATINIT@0x5; read by DRAWFIELD@0x11d6, DRAWFRAME@0x2f9, DRAWMINIMAP@0x2af. |
| `0x2816d2` | floor_minimap_hidden_at_start | high | investigation | ATINIT: 1 for a part hidden until the party has been there. Set by ATINIT@0x23, $1$ATINIT@0x19, $2$ATINIT@0x19; read by FIELD@0x278. |
| `0x290132` | floor_minimap_pictures | high | investigation | ATINIT: the pictures of the small map's parts. Set by ATINIT@0x0, $1$ATINIT@0x0, $2$ATINIT@0x0; read by DRAWMINIMAP@0xa. |
| `0x294f52` | floor_object_kinds | high | investigation | FLnnn, for the floor in play: the kind of each object. Set by SETFLOOROBJ@0x0, FLINIT@0xe, $1$FLINIT@0xe, $2$FLINIT@0xe; read by FIELD@0x41d. |
| `0x294fb6` | floor_object_actions | high | investigation | FLnnn: what it does. Set by SETFLOOROBJ@0x5, FLINIT@0x13, DRAWLABTIP@0x96, $1$FLINIT@0x13 and 1 more script; read by DRAWLABTIP@0x6c, DRAWMINIMAP@0x3c9, FIELD@0x19ce, INFOIT@0xa82 and 1 more script. Values: 1 An item: which and how many, 2 Money, 3 Recovers the party, 4 A locked door: the key, then the map event it opens, 5 A place to gather: its finds and how often, 6 A place to dig, for member 8, 7 A battle: fixed_battle_id and the strength shown, 8 A trap that gives 衰弱, 9 A gathering game, 10 A mine. |
| `0x29501a` | floor_object_params | high | investigation | FLnnn: the numbers floor_object_actions needs. Set by SETFLOOROBJ@0x11, FLINIT@0x37a, $1$FLINIT@0x13b, $2$FLINIT@0x131; read by DRAWLABTIP@0xb9, FIELD@0x2458, INFOIT@0xaac, OBJACT@0x1d3. |
| `0x295147` | map_floors | high | investigation | MPINIT: the floor the map is a part of, whose objects and small map it shares. Set by MPINIT@0xf, $1$MPINIT@0xf, $2$MPINIT@0xf; read by ALLMAP@0x18d6, DRAWLABTIP@0x269, DRAWMINIMAP@0x101, TOWN@0x1aee and 304 more scripts. |
| `0x29552f` | map_scripts | high | investigation | MPINIT: the script MPnnn that builds the map: its sprites, walls, ground, objects and events. Set by MPINIT@0x14, $1$MPINIT@0x14, $2$MPINIT@0x14; read by DRAWMINIMAP@0x11b, FIELD@0x3a1, SETMAPDATA@0xb4. |
| `0x295917` | map_event_scripts | high | investigation | MPINIT: the script MPEVnnn that plays its events. Set by MPINIT@0x19, $1$MPINIT@0x19, $2$MPINIT@0x19; read by FIELD@0x19e8, SC4000@0x13596, SC4050@0xd2fd, SC4060@0xd27 and 11 more scripts. |
| `0x295cff` | map_backgrounds | high | investigation | MPINIT: the picture behind it. Set by MPINIT@0x1e, $1$MPINIT@0x1e, $2$MPINIT@0x1e; read by DRAWFRAME@0x5bb, SETMAPTEX@0x106. |
| `0x2960e7` | map_bgm | high | investigation | MPINIT: its music, by map_music_variant. Set by MPINIT@0x23, $1$MPINIT@0x23, $2$MPINIT@0x23; read by FIELD@0x912, MP051@0x59e, MP052@0xff4, MP053@0x7d3 and 14 more scripts. |
| `0x2968b7` | map_battle_bgm | high | investigation | MPINIT: the music of an encounter there. Set by MPINIT@0x28, $1$MPINIT@0x28, $2$MPINIT@0x28; read by FIELD@0x340b. |
| `0x296c9f` | map_battle_backgrounds | high | investigation | MPINIT: the background of an encounter there, a row of BFINIT's. Set by MPINIT@0x2d, $1$MPINIT@0x2d, $2$MPINIT@0x2d; read by FIELD@0x3434. |
| `0x297087` | map_moving_backgrounds | med | investigation | MPINIT: a picture that moves behind the map, as water does. Set by MPINIT@0x46, $2$MPINIT@0x46; read by SETMAPTEX@0x129. |
| `0x29746f` | map_moving_background_speeds | med | investigation | MPINIT: how fast. Set by MPINIT@0x4b, $2$MPINIT@0x4b; read by DRAWFIELD@0x988. |
| `0x297857` | map_overlays | high | investigation | MPINIT: a picture laid over the map. Set by MPINIT@0x50, $1$MPINIT@0x46; read by SETMAPTEX@0x14c. |
| `0x297c3f` | map_overlay_scales | med | investigation | MPINIT: its size in hundredths. Set by MPINIT@0x55, $1$MPINIT@0x4b; read by DRAWFIELD@0x114f. |
| `0x298027` | map_shade_colours | med | investigation | MPINIT: a colour laid over it. Set by MPINIT@0x171b; read by DRAWFIELD@0x952. |
| `0x29840f` | map_encounter_groups | high | investigation | MPINIT: who may be met there, a group of ENINIT's. 0 for no encounters. Set by MPINIT@0x32, FIELD@0x3322, $1$MPINIT@0x32, $2$MPINIT@0x32; read by DRAWFRAME@0x793, DRAWLABTIP@0x29f, FIELD@0x1536. |
| `0x2987f7` | map_encounter_least_levels | high | investigation | MPINIT: the least level of the enemies. Set by MPINIT@0x37, $1$MPINIT@0x37, $2$MPINIT@0x37; read by FIELD@0x3445. |
| `0x298bdf` | map_encounter_most_levels | high | investigation | MPINIT: the most. Set by MPINIT@0x3c, $1$MPINIT@0x3c, $2$MPINIT@0x3c; read by FIELD@0x3451. |
| `0x298fc7` | map_encounter_columns | high | investigation | MPINIT: how often they come, a column of encounter_chances. Set by MPINIT@0x41, $1$MPINIT@0x41, $2$MPINIT@0x41; read by FIELD@0x2551. |
| `0x2993af` | map_weather | high | investigation | MPINIT: the weather, 3 or 4. Set by MPINIT@0x1dd3; read by SETMAPRAIN@0x12. |
| `0x299797` | map_weather_amounts | high | investigation | MPINIT: how much of it. Set by MPINIT@0x1dd8; read by SETMAPRAIN@0xac. |
| `0x299b7f` | map_weather_pictures | high | investigation | MPINIT: its pictures. Set by MPINIT@0x1ddd; read by SETMAPRAIN@0x61. |
| `0x29a34f` | map_origin_x | high | investigation | MPINIT: where the map lies on the floor's small map, across. Set by MPINIT@0x163, $1$MPINIT@0x131, $2$MPINIT@0x13b; read by ALLMAP@0x1903, DRAWCH@0x147, DRAWFIELD@0x9b4, DRAWJUMP@0x535 and 268 more scripts. |
| `0x29a737` | map_origin_y | high | investigation | MPINIT: down. Set by MPINIT@0x5a, DRAWFIELD@0x25d, $1$MPINIT@0x50, $2$MPINIT@0x50; read by ALLMAP@0x1918, DRAWCH@0x1b1, DRAWFIELD@0x1c3, DRAWJUMP@0x59f and 268 more scripts. |
| `0x29ab1f` | map_widths | high | investigation | MPINIT: how wide it is. Set by MPINIT@0x5f, $1$MPINIT@0x55, $2$MPINIT@0x55; read by DRAWCH@0x172, DRAWJUMP@0x560, DRAWWALK@0x5d8, FIELD@0x457e and 166 more scripts. |
| `0x29af07` | map_heights | high | investigation | MPINIT: how high. Set by MPINIT@0x64, $1$MPINIT@0x5a, $2$MPINIT@0x5a; read by DRAWCH@0x1dc, DRAWJUMP@0x5ca, DRAWWALK@0x642, FIELD@0x45e8 and 166 more scripts. |
| `0x29b2ef` | map_free_camera_flags | med | investigation | MPINIT: 1 for a map the screen follows the leader over. Set by MPINIT@0x69, $1$MPINIT@0x5f, $2$MPINIT@0x5f; read by DRAWCH@0x132, DRAWJUMP@0x520, DRAWWALK@0x598, FIELD@0x453e and 166 more scripts. |
| `0x29b6d7` | map_step_sounds | high | investigation | MPINIT: the sound of a step where the ground has none of its own. Set by MPINIT@0x7d41; read by DRAWWALK@0x270, FIELD@0x26ed. |
| `0x29babf` | map_tile_pictures | high | investigation | MPINIT: the pictures the map is laid out of. Set by MPINIT@0x6e, $1$MPINIT@0x64, $2$MPINIT@0x64; read by DRAWFIELD@0xa67, SETMAPTEX@0x18c. |
| `0x2b415f` | map_tile_upper_pictures | high | investigation | MPINIT: the pictures over the leader's head. Set by MPINIT@0x7d, $1$MPINIT@0x6e, $2$MPINIT@0x69; read by DRAWFIELD@0xa98, SETMAPTEX@0x1cb. |
| `0x2cc7ff` | map_tile_x | high | investigation | MPINIT: a picture's x. Set by MPINIT@0x73, $1$MPINIT@0x73, $2$MPINIT@0x78; read by DRAWFIELD@0xa27. |
| `0x2e4e9f` | map_tile_y | high | investigation | MPINIT: its y. Set by MPINIT@0x87, $1$MPINIT@0x8c, $2$MPINIT@0x96; read by DRAWFIELD@0xa47. |
| `0x2fd53f` | mission_page_speakers | high | investigation | MIINIT: who asks for the page's missions. Set by MIINIT@0x0; read by MISSION@0xbb2. |
| `0x2fd549` | mission_page_pictures | high | investigation | MIINIT: their picture. Set by MIINIT@0x14; read by MISSION@0xafb. |
| `0x2fd553` | mission_pages | high | investigation | MIINIT: the page a mission is on. Set by MIINIT@0xc8, MISSION@0x7ba; read by CHECKMISSION@0x1d, GETMISRECORD@0x22, MISSION@0x7ac. |
| `0x2fd5b7` | mission_slots | high | investigation | MIINIT: its place there. Set by MISSION@0x77a, MIINIT@0xcd, CHECKMISSION@0x37. |
| `0x2fd61b` | mission_previous | high | investigation | MIINIT: a mission that must be done first. Set by MIINIT@0x1db; read by CHECKMISSION@0x2d2. |
| `0x2fd67f` | mission_second_previous | high | investigation | MIINIT: a second one. Read by CHECKMISSION@0x309. |
| `0x2fd6e3` | mission_required_flags | high | investigation | MIINIT: the flags + 1 it needs. Set by MIINIT@0x90b; read by CHECKMISSION@0x223. |
| `0x2fd80f` | mission_barring_flags | high | investigation | MIINIT: the flags + 1 that keep it away. Read by CHECKMISSION@0x27d. |
| `0x2fd93b` | mission_kinds | high | investigation | MIINIT: what it asks for. Set by MIINIT@0xd7; read by CHECKMISSION@0x53, COUNTMISRECORD@0x57, MISSION@0x1220. Values: 1 The whole page, 2 To beat a unit, 3 Enemies beaten, 4 Battles of a member, 5 Battles, 6 Actions of a member, 7 Actions, 8 Arts of a member, 9 Arts, 10 TRUST連撃 of so many, 11 BOOST used, 12 What enemies drop, 13 Rare drops, 14 An item, 15 Items gained, 16 Members at a level, 17 Gathering, 18 Digging, 19 Fishing, 20 A fish of a length, 21 Hunting, 22 A hunting score. |
| `0x2fd99f` | mission_first_params | high | investigation | MIINIT: the member, unit or item it is about. Set by MIINIT@0x5fa; read by CHECKMISSION@0x388, COUNTMISRECORD@0x6d, MISSION@0x14c8. |
| `0x2fda03` | mission_second_params | high | investigation | MIINIT: a second number. Set by MIINIT@0xfa; read by CHECKMISSION@0x394, COUNTMISRECORD@0x83, MISSION@0x14d4. |
| `0x2fda67` | mission_goals | high | investigation | MIINIT: how many it asks for. Set by MIINIT@0xdc; read by CHECKMISSION@0x3d3, MISSION@0x147a. |
| `0x2fdacb` | mission_done_flags | high | investigation | MIINIT: the flags + 1 it sets. Read by CHECKMISSION@0x40b. |
| `0x2fdbf7` | mission_reward_items | high | investigation | MIINIT: the item it brings. Set by MIINIT@0x15e; read by MISSION@0x953. |
| `0x2fdc5b` | mission_reward_counts | high | investigation | MIINIT: how many, or how much money. Set by MIINIT@0xe1; read by MISSION@0x96d. |
| `0x2fdd23` | world_area_marks | high | investigation | MARKLAB: what the map shows over an area, in bits: a scene, a mission, an objective. Set by MARKLAB@0x0; read by ALLMAP@0x3176, INFOFA@0xe2b. |
| `0x2fdd87` | world_area_steps | high | investigation | LABMVSEEK: how many steps each area is from the party's. Set by LABMVSEEK@0x5; read by ALLMAP@0x16c5, LABMVSEEK@0x31. |
| `0x2fdeb4` | ornament_list | high | investigation | SETORN: the moving pictures now on the world map, in the order they are drawn. Set by SETORN@0x5; read by DRAWORN@0x1d, ERASEORN@0x39. |
| `0x2fdf19` | ornament_timers | high | investigation | When each began to move. Set by SETORN@0x0, DRAWORN@0x69, ERASEORN@0x69; read by DRAWORN@0x78. |
| `0x2fdf7d` | world_area_backgrounds | high | investigation | AMINIT: the picture behind the area's name. Set by AMINIT@0x14, $1$AMINIT@0x23, $2$AMINIT@0x2d; read by SETTOWNTEX@0x3f. |
| `0x2fdfe1` | world_area_banners | high | investigation | AMINIT: its name as a picture. Set by AMINIT@0xf, ALLMAP@0x1c6c, $1$AMINIT@0x1e, $2$AMINIT@0x28; read by ALLMAP@0x27c8, SHOWALLMAP@0x1fc. |
| `0x2fe045` | world_area_sort_keys | high | investigation | AMINIT: its place in the list. Set by ALLMAP@0x1c3a, INFOIT@0xb45, AMINIT@0x5, $1$AMINIT@0x5 and 1 more script. |
| `0x2fe0a9` | world_area_towns | high | investigation | AMINIT: the town there, 0 for a dungeon. Set by AMINIT@0xa, ALLMAP@0x1cf0; read by ALLMAP@0x1846, INFOFA@0xc79, MARKLAB@0x12a, MPEV118@0x13c and 3 more scripts. |
| `0x2fe10d` | world_area_maps | high | investigation | AMINIT: the map a dungeon is entered by. Set by AMINIT@0x357, $1$AMINIT@0xa, $2$AMINIT@0x14; read by ALLMAP@0x18ca, INFOFA@0xcfa, MARKLAB@0x136, SHOWALLMAP@0x1ad. |
| `0x2fe171` | world_area_entry_x | high | investigation | AMINIT: the x there. Set by AMINIT@0x35c, $1$AMINIT@0xf, $2$AMINIT@0x19; read by ALLMAP@0x190a. |
| `0x2fe1d5` | world_area_entry_y | high | investigation | AMINIT: the y. Set by AMINIT@0x361, $1$AMINIT@0x14, $2$AMINIT@0x1e; read by ALLMAP@0x191f. |
| `0x2fe239` | world_area_entry_facings | high | investigation | AMINIT: where the leader looks. Set by AMINIT@0x366, $1$AMINIT@0x19, $2$AMINIT@0x23; read by ALLMAP@0x192d. |
| `0x2fe29d` | world_area_icon_x | high | investigation | AMINIT: its x on the world map. Set by AMINIT@0x28, ALLMAP@0x1baa, $1$AMINIT@0x3c, $2$AMINIT@0x4b; read by ALLMAP@0x3b7, INFOFA@0xe39, SHOWALLMAP@0x1cf. |
| `0x2fe3c9` | world_area_icon_y | high | investigation | AMINIT: its y. Set by AMINIT@0x2d, $1$AMINIT@0x41, $2$AMINIT@0x50; read by ALLMAP@0x3c5, INFOFA@0xe4e, SHOWALLMAP@0x1dd. |
| `0x2fe4f5` | world_area_neighbours | high | investigation | AMINIT: the areas a step away. Set by AMINIT@0x32, ALLMAP@0x1744, $2$AMINIT@0x5, $1$AMINIT@0x46; read by LABMVSEEK@0x6a. |
| `0x2fe9a5` | world_area_required_flags | high | investigation | AMINIT: the flags + 1 it needs to appear. Set by AMINIT@0xcd, $1$AMINIT@0x28, $2$AMINIT@0x32; read by ALLMAP@0x1dc2. |
| `0x2fea6d` | world_area_forbidding_flags | high | investigation | AMINIT: the flags + 1 that keep it away. Read by ALLMAP@0x1e1c. |
| `0x2feb35` | world_area_closing_flags | high | investigation | AMINIT: the flags + 1 that close it while it still shows. Set by AMINIT@0x1a4, $2$AMINIT@0x37; read by ALLMAP@0x1eb9. |
| `0x2febfd` | ornament_pictures | high | investigation | WDINIT: a moving picture's sheet. Set by WDINIT@0x0; read by SETORN@0x6b. |
| `0x2fec61` | ornament_widths | high | investigation | WDINIT: how wide it is. Set by WDINIT@0x5; read by DRAWORN@0x99. |
| `0x2fecc5` | ornament_heights | high | investigation | WDINIT: how high. Set by WDINIT@0xa; read by DRAWORN@0xa0. |
| `0x2fed29` | ornament_frame_columns | high | investigation | WDINIT: how many pictures stand in a row. Set by WDINIT@0xf; read by DRAWORN@0x1cc. |
| `0x2fedf1` | ornament_frame_counts | high | investigation | WDINIT: how many it has. Set by WDINIT@0x19; read by DRAWORN@0x112. |
| `0x2fee55` | ornament_animation_lengths | high | investigation | WDINIT: how long they take, in milliseconds. Set by WDINIT@0x23; read by DRAWORN@0x1b0. |
| `0x2feeb9` | ornament_scales | high | investigation | WDINIT: its size in hundredths. Set by WDINIT@0x1e; read by DRAWORN@0xd6. |
| `0x2fef1d` | ornament_orders | high | investigation | WDINIT: its place in the order. Set by SETORN@0x39, WDINIT@0x28. |
| `0x2fef81` | ornament_layer_flags | med | investigation | WDINIT: 1 for one over the areas. Set by WDINIT@0x2d; read by DRAWORN@0x29, ERASEORN@0x45. |
| `0x2fefe5` | ornament_draw_modes | med | investigation | WDINIT: how it is laid over the map. Set by WDINIT@0x1da; read by DRAWORN@0xc6. |
| `0x2ff049` | ornament_x | high | investigation | WDINIT: its x. Set by WDINIT@0x32; read by DRAWORN@0xa7. |
| `0x2ff0ad` | ornament_y | high | investigation | WDINIT: its y. Set by WDINIT@0x37; read by DRAWORN@0xae. |
| `0x2ff111` | ornament_move_x | high | investigation | WDINIT: the x it moves to. Set by WDINIT@0x77; read by DRAWORN@0x1e3. |
| `0x2ff175` | ornament_move_y | high | investigation | WDINIT: the y. Set by WDINIT@0x7c; read by DRAWORN@0x1f8. |
| `0x2ff1d9` | ornament_move_lengths | high | investigation | WDINIT: how long that takes, in milliseconds. Set by WDINIT@0x83; read by DRAWORN@0x119. |
| `0x2ff23d` | ornament_pauses | med | investigation | WDINIT: how long it waits before and after. Set by WDINIT@0x35b; read by DRAWORN@0x133. |
| `0x2ff305` | ornament_required_flags | high | investigation | WDINIT: the flags + 1 it needs. Set by WDINIT@0x3eb; read by SETORN@0xd8. |
| `0x2ff4f9` | ornament_barring_flags | high | investigation | WDINIT: the flags + 1 that keep it away. Set by WDINIT@0x3f0; read by SETORN@0x132. |
| `0x2ff6ed` | town_site_marks | high | investigation | MARKSITE: what the town shows over a place, in bits. Set by MARKSITE@0x0; read by TOWN@0x24a0. |
| `0x2ff70b` | town_site_steps | high | investigation | SITEMVSEEK: how many steps each place is from the leader's. Set by SITEMVSEEK@0x5; read by SITEMVSEEK@0x31, TOWN@0x18ed. |
| `0x2ff72e` | town_site_pictures | high | investigation | SIINIT: a place's picture. Set by SETSITE@0x14, SIINIT@0x27; read by ALLMAP@0x2008, SETTOWNTEX@0xbf, TOWN@0x17aa. |
| `0x2ff74c` | town_site_x | high | investigation | SIINIT: its x. Set by SETSITE@0x19, SIINIT@0x2c; read by TOWN@0x171b. |
| `0x2ff76a` | town_site_y | high | investigation | SIINIT: its y. Set by SETSITE@0x1e, SIINIT@0x31; read by TOWN@0x172e. |
| `0x2ff788` | town_site_maps | high | investigation | SIINIT: the map it leads to. Set by SETSITE@0x23, SIINIT@0x735, TOWN@0x175d; read by MARKSITE@0x117, TOWN@0x167f. |
| `0x2ff7a6` | town_site_map_x | high | investigation | SIINIT: the x there. Set by SETSITE@0x28, SIINIT@0x73a; read by TOWN@0x1b22. |
| `0x2ff7c4` | town_site_map_y | high | investigation | SIINIT: the y. Set by SETSITE@0x2d, SIINIT@0x73f; read by TOWN@0x1b37. |
| `0x2ff7e2` | town_site_map_facings | high | investigation | SIINIT: where the leader looks. Set by SETSITE@0x32, SIINIT@0x744; read by TOWN@0x1b45. |
| `0x2ff800` | town_site_kinds | high | investigation | SIINIT: 1 for a minigame. Set by SETSITE@0x37, SIINIT@0x13c8; read by TOWN@0x16b9. |
| `0x2ff81e` | town_site_minigame_kinds | high | investigation | SIINIT: which minigame, minigame_kind. Set by SETSITE@0x3c, SIINIT@0x13cd; read by TOWN@0x1ba4. |
| `0x2ff83c` | town_site_minigame_ids | high | investigation | SIINIT: which of its fields, minigame_id. Set by SETSITE@0x41, SIINIT@0x13d2; read by TOWN@0x1bb0. |
| `0x2ff85a` | town_site_scripts | high | investigation | SIINIT: the script DEAL runs there, 0 for a place that keeps no shop. Set by SETSITE@0x46, SIINIT@0x4f; read by DEAL@0x0, TOWN@0x169c. |
| `0x2ff878` | town_site_shops | high | investigation | SIINIT: its shop, shop_in_play. Set by SETSITE@0x4b, SIINIT@0x54; read by DEAL@0xe. |
| `0x2ff8f0` | town_site_keepers | high | investigation | SIINIT: who keeps it. Set by SETSITE@0x5c, SIINIT@0x68; read by DEAL@0x4a. |
| `0x2ff90e` | town_site_voices | high | investigation | SIINIT: the keeper's voices, by occasion. Set by SETSITE@0x68, SIINIT@0x6d; read by DEAL@0x73. |
| `0x2ff9e0` | town_site_required_flags | high | investigation | SIINIT: the flags + 1 it needs. Set by SETSITE@0x74, SIINIT@0x749; read by ALLMAP@0x2049, TOWN@0x17dd. |
| `0x2ffa1c` | town_site_barring_flags | high | investigation | SIINIT: the flags + 1 that keep it away. Set by SETSITE@0x80, SIINIT@0x9f3, ALLMAP@0x20b5; read by ALLMAP@0x20a3, TOWN@0x1837. |
| `0x2ffa58` | town_site_neighbours | high | investigation | SIINIT: the places a step away. Set by SETSITE@0x8c, SIINIT@0x36, TOWN@0x196c; read by SITEMVSEEK@0x6a. |
| `0x2ffad0` | town_site_scenes | high | investigation | SCJUMP: the scene that waits at each place, 0 for none. Set by SETADVFLAG@0x18, SCJUMP@0x7802, ALLMAP@0x1fd8, $1$SCJUMP@0x186 and 1 more script; read by TOWN@0x15b1. |
| `0x2ffaee` | town_site_scene_priorities | high | investigation | SCJUMP: its order: the lowest number wins. Set by SETADVFLAG@0x1d, SCJUMP@0x7807, $1$SCJUMP@0x18b, $2$SCJUMP@0x286; read by SCJUMP@0x77f4, $1$SCJUMP@0x178, $2$SCJUMP@0x273. |
| `0x2ffb0c` | town_site_scene_kinds | med | investigation | SCJUMP: what kind of scene it is, which the mark over the place shows. Set by SETADVFLAG@0x24, SCJUMP@0x780c, TOWN@0x1634, $1$SCJUMP@0x190 and 1 more script; read by TOWN@0x1642. |
| `0x2ffb2a` | town_site_scene_speakers | high | investigation | SCJUMP: who is in it. Set by SETADVFLAG@0x30, SCJUMP@0x7811, TOWN@0x15fa, $1$SCJUMP@0x195 and 1 more script; read by TOWN@0x15e8. |
| `0x2ffbc5` | shop_keeper_voices | high | investigation | Their voices, by occasion. Set by DEAL@0x7e; read by SHOP@0x3ff. |
| `0x2ffbcd` | shop_wares | high | investigation | SHINIT: the item of each line of the shop. Set by SETSALE@0x0, SHINIT@0xe, SHOP@0x114a, $1$SHINIT@0x727 and 1 more script; read by SHOP@0x1170. |
| `0x2ffc95` | shop_ware_prices | high | investigation | SHINIT: its price. Set by SETSALE@0x5, SHINIT@0x13, $1$SHINIT@0x72c, $2$SHINIT@0xf9b; read by SHOP@0xec5. |
| `0x2ffe25` | shop_ware_stocks | high | investigation | SHINIT: how many the shop has in all, shop_sold_counts taken off. Set by SETSALE@0xf, SHINIT@0xe57, SHOP@0x1589, $2$SHINIT@0x10e5; read by SHOP@0x1564. |
| `0x2ffeed` | shop_ware_buyable_required_flags | high | investigation | SHINIT: the flags + 1 it needs to be sold. Set by SETSALE@0x1b, SHINIT@0xe7a, $1$SHINIT@0x75e, $2$SHINIT@0xfcd; read by SHOP@0x144c. |
| `0x300145` | shop_ware_buyable_barring_flags | high | investigation | SHINIT: the flags + 1 that stop the sale. Set by SETSALE@0x27; read by SHOP@0x14ad. |
| `0x30039d` | shop_ware_listed_required_flags | high | investigation | SHINIT: the flags + 1 it needs to be on the list. Set by SETSALE@0x33, SHINIT@0x4d50, $1$SHINIT@0x763, $2$SHINIT@0xfd2; read by SHOP@0x11f3. |
| `0x3005f5` | shop_ware_listed_barring_flags | high | investigation | SHINIT: the flags + 1 that take it off. Set by SETSALE@0x3f; read by SHOP@0x1254. |
| `0x30084d` | shop_ware_least_trust | high | investigation | SHINIT: the town_trust it needs. Set by SETSALE@0x44, SHINIT@0xec0, $2$SHINIT@0x42f, $1$SHINIT@0x32f; read by SHOP@0x1298. |
| `0x300915` | shop_ware_members | high | investigation | SHINIT: a member it needs. Set by SETSALE@0x49, SHINIT@0xe7f, $1$SHINIT@0x768, $2$SHINIT@0xfd7; read by SHOP@0x12b5. |
| `0x3009dd` | shop_ware_member_trust | high | investigation | SHINIT: that member's trust. Set by SETSALE@0x4e; read by SHOP@0x12ec. |
| `0x300aa5` | shop_ware_member_levels | high | investigation | SHINIT: that member's level. Set by SETSALE@0x53, SHINIT@0xe84, $1$SHINIT@0x76d, $2$SHINIT@0xfdc; read by SHOP@0x1309. |
| `0x300b6d` | shop_ware_delivered_items | high | investigation | SHINIT: the items that must have been brought to the shop first. Set by SETSALE@0x5f, SHINIT@0xe5c, SHOP@0x3917, $1$SHINIT@0x736 and 1 more script; read by SHOP@0x150e. |
| `0x300f55` | shop_ware_delivered_counts | high | investigation | SHINIT: how many of each. Set by SETSALE@0x6b, SHINIT@0xe61, $1$SHINIT@0x73b, $2$SHINIT@0xfaa; read by SHOP@0x153b. |
| `0x301341` | slide_puzzle_goal | med | investigation | SLINIT: the pieces of a sliding puzzle in nine rows of nine: 0 outside it, -1 the empty place. Set by SETSLAB@0x7, SLIDEPUZZLE@0x177, SLINIT@0xe; read by SLIDEPUZZLE@0x17e. |
| `0x301398` | drum_puzzle_drums | high | investigation | RLINIT: the pictures of a drum puzzle's six drums, 0 for none. Set by DRUMPUZZLE@0xb2, RLINIT@0xe, SETREEL@0x0. |
| `0x30139e` | drum_puzzle_starts | med | investigation | RLINIT: where each stands to begin with. Set by RLINIT@0x13, SETREEL@0x5; read by DRUMPUZZLE@0x139. |
| `0x3013a7` | drum_puzzle_answers | med | investigation | RLINIT: where they must stand, ten answers of six. Set by RLINIT@0x36, SETREEL@0x11; read by DRUMPUZZLE@0x8b6. |
| `0x3013e3` | drum_puzzle_answer_sounds | med | investigation | RLINIT: the sound of an answer. Set by RLINIT@0x40, SETREEL@0x16; read by DRUMPUZZLE@0x853. |
| `0x3013ed` | drum_puzzle_answer_flags | high | investigation | RLINIT: the flag + 1 an answer sets. Set by RLINIT@0x3b, SETREEL@0x1b, DRUMPUZZLE@0x833; read by DRUMPUZZLE@0x81e. |
| `0x3013f7` | hunt_bow_flags | med | investigation | HUINIT2: a bow, by the member of the list it is. Set by HUINIT2@0x0, HUNT@0xd41; read by HUNT@0xba7. |
| `0x30140b` | hunt_bow_powers | high | investigation | HUINIT2: how much it takes off a prey. Set by HUINIT2@0x5; read by HUNT@0x103b. |
| `0x30141f` | hunt_bow_times | high | investigation | HUINIT2: how long until the next arrow, in milliseconds. Set by HUINIT2@0xa; read by HUNT@0xda0. |
| `0x301433` | hunt_prey_lives | high | investigation | HUINIT2: how much a prey stands. Set by HUINIT2@0x4b; read by HUNT@0xeb2. |
| `0x30143d` | hunt_prey_scores | high | investigation | HUINIT2: what it scores, below 0 for one to spare. Set by HUINIT2@0x50; read by HUNT@0x109e. |
| `0x301447` | hunt_prey_radii | high | investigation | HUINIT2: how near an arrow hits it. Set by HUINIT2@0x57; read by HUNT@0x1013. |
| `0x301473` | hunt_rewards | high | investigation | HUINIT: the item a score brings. Set by HUINIT@0x36, SETHUNT@0x5; read by HUNT@0x176b. |
| `0x301478` | hunt_reward_counts | high | investigation | HUINIT: how many. Set by HUINIT@0x3b, SETHUNT@0xa; read by HUNT@0x1aea. |
| `0x30147d` | hunt_reward_scores | high | investigation | HUINIT: the score it takes. Set by HUINIT@0x40, SETHUNT@0xf; read by HUNT@0xcec. |
| `0x301487` | hunt_prey_kinds | high | investigation | HUINIT: the prey that comes, in order. Set by SETHUNT@0x19, HUINIT@0x86, HUNT@0xe25; read by HUNT@0xeab. |
| `0x3014eb` | hunt_prey_times | high | investigation | HUINIT: when, in milliseconds. Set by SETHUNT@0x1e, HUINIT@0x8b; read by HUNT@0xe4f. |
| `0x30154f` | hunt_prey_stays | high | investigation | HUINIT: how long it stays. Set by SETHUNT@0x23, HUINIT@0x90; read by HUNT@0xee4. |
| `0x3015b3` | hunt_prey_x | high | investigation | HUINIT: its x. Set by SETHUNT@0x28, HUINIT@0x95; read by HUNT@0xfd3. |
| `0x301617` | hunt_prey_y | high | investigation | HUINIT: its y. Set by SETHUNT@0x2d, HUINIT@0x9a; read by HUNT@0xfe6. |
| `0x3017bb` | fish_items | high | investigation | FIINIT2: the item a fish is. Set by FIINIT2@0x4b; read by FISH@0x10d8. |
| `0x3017f7` | fish_bite_times | med | investigation | FIINIT2: when it bites, in milliseconds. Set by FIINIT2@0x55; read by FISHHIT@0x522. |
| `0x301815` | fish_bite_lengths | med | investigation | FIINIT2: how long it holds on. Set by FIINIT2@0x5a; read by FISHHIT@0x537. |
| `0x301e69` | fishing_bait_items | med | investigation | The item each bait is. Set by FIINIT2@0x1ac2, FISH@0x95e; read by FISH@0x757. |
| `0x301fbf` | fishing_ground_fish | high | investigation | FIINIT: the fish of the ground. Set by SETFISH@0x5, FIINIT@0x2c, FISH@0x8b9; read by FISH@0x8ce. |
| `0x301fd3` | fishing_ground_least_lengths | high | investigation | FIINIT: the shortest there, in centimetres. Set by SETFISH@0xa, FIINIT@0x31; read by FISH@0x1139. |
| `0x301fe7` | fishing_ground_most_lengths | high | investigation | FIINIT: the longest. Set by SETFISH@0xf, FIINIT@0x36; read by FISH@0x1147. |
| `0x301ffb` | fishing_ground_chances | high | investigation | FIINIT: the chance of each, by how far the line was thrown. Set by SETFISH@0x1b, FIINIT@0x3b, FISH@0x12fe; read by FISH@0x12cc. |
| `0x3020eb` | mine_depths | high | investigation | MNINIT: how many layers lie on each cell of a mine. Set by SETMINE@0xc, MNINIT@0xe, MINE@0xdc6; read by MINE@0xec6. |
| `0x302169` | mine_find_x | high | investigation | MNINIT: the column of each of seven finds. Set by SETMINE@0x11, MNINIT@0x40; read by MINE@0xfd5. |
| `0x302170` | mine_find_y | high | investigation | MNINIT: its row. Set by SETMINE@0x16, MNINIT@0x45; read by MINE@0xfe1. |
| `0x302177` | mine_find_depths | high | investigation | MNINIT: how many layers may lie on it when it shows. Set by SETMINE@0x1b, MNINIT@0x4a; read by MINE@0xff8. |
| `0x30217e` | mine_find_items | high | investigation | MNINIT: the item. Set by MNINIT@0x31, SETMINE@0x20, MINE@0x1567; read by MINE@0xc3a. |
| `0x302185` | mine_find_counts | high | investigation | MNINIT: how many. Set by MNINIT@0x36, SETMINE@0x25; read by MINE@0xc96. |
| `0x3021f9` | sorting_goal_kinds | med | investigation | SGINIT: the ware each of the goals takes. Set by SGINIT@0x4a, SORTGAME@0x23; read by SORTGAME@0x5f7. |
| `0x3021fe` | sorting_goal_items | high | investigation | SGINIT: its item. Set by SGINIT@0x4f; read by SORTGAME@0x2d19. |
| `0x302203` | sorting_goal_pictures | high | investigation | SGINIT: its picture. Set by SGINIT@0x45, SORTGAME@0x28; read by SORTGAME@0x1836. |
| `0x302208` | sorting_field | med | investigation | SGINIT: the cells of the sorting game. Set by SORTGAME@0x2d, SGINIT@0xef; read by SORTGAME@0x16f. |
| `0x30229b` | gathering_game_items | high | investigation | MGINIT: what may grow, an item each. Set by MGINIT@0x5e, MOWGAME@0x0; read by MOWGAME@0x42aa. |
| `0x3022a0` | gathering_game_chances | high | investigation | MGINIT: its chance. Set by MGINIT@0x63, MOWGAME@0x5; read by MOWGAME@0x3515. |
| `0x3022aa` | gathering_game_limits | high | investigation | MGINIT: how many there are in all, 0 for no end. Set by MOWGAME@0x14, MGINIT@0x9a; read by MOWGAME@0x1f96. |
| `0x3022af` | gathering_game_pictures | high | investigation | MGINIT: its picture. Set by MGINIT@0x59, MOWGAME@0xa; read by MOWGAME@0x1488. |
| `0x302305` | battler_damages | high | investigation | The damage of the attack in play, by battler. Set by BTLMAIN@0x494f, ANIME@0xf5e; read by ANIME@0xe49, BTLMAIN@0x578f. |
| `0x302319` | battler_hit_kinds | med | investigation | How well it was hit. Set by BTLMAIN@0x494a; read by ANIME@0x6fa, BTLMAIN@0x5767. |
| `0x30232e` | battle_drops | med | investigation | The items the enemies left. Set by BTLMAIN@0x11d; read by RESULT@0xcc6. |
| `0x302356` | battle_drop_counts | med | investigation | How many of each. Set by BTLMAIN@0x127; read by BTLMAIN@0x8b69, RESULT@0x219f. |
| `0x302372` | battler_recoveries | high | investigation | The HP and SP it gets back. Set by BTLMAIN@0x4a70, CALCDAMAGE@0x1d59; read by ANIME@0xe57, BTLMAIN@0x5dd2, CALCDAMAGE@0x1e34. |
| `0x3023f9` | turn_order_battlers | med | investigation | The battlers in the order of their coming turns. Set by BTLMAIN@0xe37; read by BTLMAIN@0x1e88, CALCDAMAGE@0x2579, DRAWWAITLIST@0x66, GLANCEUNIT@0x15d1. |
| `0x302453` | turn_order_waits | med | investigation | How long each still waits. Set by BTLMAIN@0xe24; read by BTLMAIN@0x2c97, DRAWWAITLIST@0x19b. |
| `0x30255f` | battle_background_pictures | high | investigation | BFINIT: its four layers. Set by BFINIT@0xe, SETBF@0x0, $1$BFINIT@0x3d, $2$BFINIT@0x2e; read by BTLMAIN@0xab9c, DRAWBF@0x1d. |
| `0x302563` | battle_background_scroll_x | high | investigation | BFINIT: how a layer moves, across. Set by BFINIT@0x526, SETBF@0x5, $1$BFINIT@0x42, $2$BFINIT@0x3d; read by DRAWBF@0xec. |
| `0x302567` | battle_background_scroll_y | high | investigation | BFINIT: down. Set by SETBF@0xa, BFINIT@0x12af; read by DRAWBF@0xf3. |
| `0x302574` | encounter_weights | high | investigation | ENINIT: how likely each party of the group is. Set by ENINIT@0xe, SETENC@0x0, $1$ENINIT@0xe, $2$ENINIT@0xe; read by DRAWLABTIP@0xd05, FIELD@0x3370. |
| `0x3025d8` | encounter_formations | high | investigation | ENINIT: the party, a row of ESINIT's. Set by ENINIT@0x13, SETENC@0x5, $1$ENINIT@0x13, $2$ENINIT@0x13; read by DRAWLABTIP@0x2dc, FIELD@0x33ff. |
| `0x30263c` | encounter_least_levels | high | investigation | ENINIT: the party_level it needs. Set by SETENC@0xa, ENINIT@0x8ed; read by DRAWLABTIP@0xd1b, FIELD@0x34da. |
| `0x3026a0` | encounter_required_flags | high | investigation | ENINIT: the flag + 1 it needs. Set by ENINIT@0x15b1, SETENC@0xf; read by DRAWLABTIP@0xd46, FIELD@0x3505. |
| `0x302769` | guest_units | high | investigation | FSINIT: its members. Set by FSINIT@0xe, SETGUEST@0x0; read by CHECKSALLY@0x3b, SETGUEST@0x8f. |
| `0x30276e` | guest_rows | high | investigation | FSINIT: their rows. Set by FSINIT@0x13, SETGUEST@0x5; read by CHECKSALLY@0x71, SETGUEST@0x125. |
| `0x302773` | guest_places | high | investigation | FSINIT: their places in it. Set by FSINIT@0x18, SETGUEST@0xa; read by CHECKSALLY@0x49, SETGUEST@0x150. |
| `0x302778` | guest_required_flags | high | investigation | FSINIT: the flag + 1 each needs. Set by SETGUEST@0xf; read by SETGUEST@0xc1. |
| `0x30277d` | guest_barring_flags | high | investigation | FSINIT: the flag + 1 that keeps each away. Set by SETGUEST@0x14; read by SETGUEST@0xf3. |
| `0x302783` | party_slot_units | high | investigation | ESINIT: the unit of each of the ten places. Set by ESINIT@0xe, SETPARTY@0x0, DRAWLABTIP@0x332, $1$ESINIT@0xe and 1 more script; read by BTLMAIN@0x3789, DRAWLABTIP@0x308. |
| `0x30278d` | party_slot_rows | high | investigation | ESINIT: its row. Set by ESINIT@0x13, SETPARTY@0x5, $1$ESINIT@0x13, $2$ESINIT@0x13; read by BTLMAIN@0x3a8b. |
| `0x302797` | party_slot_columns | high | investigation | ESINIT: its column. Set by ESINIT@0x18, SETPARTY@0xa, $1$ESINIT@0x18, $2$ESINIT@0x18; read by BTLMAIN@0x3a9e. |
| `0x3027a1` | party_slot_chances | high | investigation | ESINIT: the chance that it comes, in hundredths. Set by ESINIT@0x1d, SETPARTY@0xf, $1$ESINIT@0x1d, $2$ESINIT@0x1d; read by BTLMAIN@0x39b2. |
| `0x3027ab` | party_slot_required_flags | high | investigation | ESINIT: the flag + 1 it needs. Set by ESINIT@0x387e, SETPARTY@0x14; read by BTLMAIN@0x39df, DRAWLABTIP@0xdbf. |
| `0x3027b5` | party_slot_barring_flags | high | investigation | ESINIT: the flag + 1 that keeps it away. Set by SETPARTY@0x19, ESINIT@0x425; read by BTLMAIN@0x3a11, DRAWLABTIP@0xdf1. |
| `0x3027bf` | party_slot_hard_only_flags | high | investigation | ESINIT: 1 for one that comes only from current_degree 2 up. Set by ESINIT@0x1a79, SETPARTY@0x1e, $1$ESINIT@0x4a0, $2$ESINIT@0x641; read by BTLMAIN@0x3a43, DRAWLABTIP@0xe23. |
| `0x3027c9` | party_slot_least_levels | high | investigation | ESINIT: the level the party needs for it to come. Set by ESINIT@0x5c9d, SETPARTY@0x23; read by BTLMAIN@0x3a60, DRAWLABTIP@0xe40. |
| `0x3027d3` | party_slot_level_offsets | high | investigation | ESINIT: what is added to its level. Set by ESINIT@0x83, SETPARTY@0x28, BTLMAIN@0x3ac9, $1$ESINIT@0x22 and 1 more script. |
| `0x3027dd` | party_slot_partners | high | investigation | ESINIT: the place, from 1, it comes with or in place of. Set by SETPARTY@0x2d, ESINIT@0x42a, $1$ESINIT@0x45, $2$ESINIT@0x45; read by BTLMAIN@0x37ba. |
| `0x3027e7` | party_slot_talks | high | investigation | ESINIT: what it says and does, SAINIT's number. Set by ESINIT@0x22, SETPARTY@0x32, $1$ESINIT@0x27, $2$ESINIT@0x27; read by BTLMAIN@0x3ab1. |
| `0x3027f1` | routine_condition_scripts | high | investigation | RTNnnn, by routine_step_kinds: the script that says whether the step can be taken and at whom. Set by INIT2@0x248; read by BTLMAIN@0x471c, RTN@0x197. |
| `0x302bde` | routine_step_kinds | high | investigation | RTINIT: a routine's steps in order: whom to choose and when, a row of routine_condition_scripts. Set by RTINIT@0xa, $2$RTINIT@0xa, $1$RTINIT@0xa; read by RTN@0x298. |
| `0x31b27e` | routine_step_chances | high | investigation | RTINIT: the chance that it is taken, in hundredths. Set by RTINIT@0x0, $2$RTINIT@0x0, $1$RTINIT@0x0; read by RTN@0x966. |
| `0x33391e` | routine_step_moves | high | investigation | RTINIT: what to do, the place of unit_moves from 1, 0 for the plain attack. Set by RTINIT@0x5, $2$RTINIT@0x5, $1$RTINIT@0x5; read by RTN@0x9aa. |
| `0x34bfbe` | routine_step_first_params | high | investigation | RTINIT: a number the condition needs. Set by RTINIT@0x2ee, $1$RTINIT@0xaf, $2$RTINIT@0x13b; read by RTN@0x375. |
| `0x36465e` | routine_step_second_params | high | investigation | RTINIT: a second. Set by RTINIT@0x401, $2$RTINIT@0x6bd; read by RTN@0x385. |
| `0x39539e` | routine_step_use_limits | high | investigation | RTINIT: how many times in a battle. Set by RTINIT@0x64, $1$RTINIT@0xb4, $2$RTINIT@0x2e9; read by RTN@0x69c. |
| `0x3ada3e` | routine_step_turn_limits | high | investigation | RTINIT: how many times in one turn. Set by RTINIT@0x69, $2$RTINIT@0x14, $1$RTINIT@0x28; read by RTN@0x6da. |
| `0x3c60de` | routine_step_intervals | high | investigation | RTINIT: every how many turns. Set by RTINIT@0x37a, $1$RTINIT@0x136, $2$RTINIT@0x140; read by RTN@0x83a. |
| `0x3de77e` | routine_step_first_turns | high | investigation | RTINIT: from which turn. Set by RTINIT@0x37f5, $2$RTINIT@0x668; read by RTN@0x7f9. |
| `0x3f6e1e` | routine_step_cycle_turns | high | investigation | RTINIT: the turn of a round it is taken in. The largest of a routine's is how many turns its round has. Read by RTN@0x2cc. |
| `0x40f4be` | routine_step_hard_only_flags | high | investigation | RTINIT: 1 for a step taken only from current_degree 2 up. Set by RTINIT@0x87, $2$RTINIT@0xf, $1$RTINIT@0x23; read by RTN@0x8bc. |
| `0x427b5e` | routine_step_groups | high | investigation | RTINIT: a group of steps of which one in a turn is enough. Set by RTINIT@0x6e, $2$RTINIT@0x19, $1$RTINIT@0x2d; read by RTN@0x718. |
| `0x4401fe` | routine_step_required_flags | high | investigation | RTINIT: the flag + 1 it needs. Set by RTINIT@0x73, $1$RTINIT@0xf; read by RTN@0x8e4. |
| `0x45889e` | routine_step_barring_flags | high | investigation | RTINIT: the flag + 1 that stops it. Set by RTINIT@0x195; read by RTN@0x925. |
| `0x470f40` | target_logic_sort_keys | high | investigation | GAINIT: a rule's place in the list a player chooses from. Set by SELLOGIC@0x78b, GAINIT@0x5, $2$GAINIT@0x5, $1$GAINIT@0x5. |
| `0x471328` | target_logic_kinds | high | investigation | GAINIT: whom it chooses, a row of routine_condition_scripts. Set by GAINIT@0xa, $2$GAINIT@0xa, $1$GAINIT@0xa; read by RTN@0x18b. |
| `0x471710` | target_logic_params | high | investigation | GAINIT: the numbers it needs. Set by GAINIT@0x87, $2$GAINIT@0xf, $1$GAINIT@0xf; read by RTN@0x1f1. |
| `0x4722c8` | target_logic_item_classes | med | investigation | GAINIT: what can be done to such a one, in bits. Set by GAINIT@0xf, $2$GAINIT@0x14, $1$GAINIT@0x14; read by ORGANIZERTN@0x20ec, RTN@0x672, SELLOGIC@0x934. |
| `0x4726b0` | target_logic_members | high | investigation | GAINIT: the member it is about. Set by GAINIT@0xa5a, $1$GAINIT@0x19, $2$GAINIT@0x32; read by SELLOGIC@0x94a. |
| `0x472a98` | encounter_chances | high | investigation | EEINIT: the chance of an encounter at a step, by how far the leader walked and map_encounter_columns. Set by EEINIT@0x0; read by FIELD@0x2586. |
| `0x472ad0` | battle_talk_begin_flags | med | investigation | SAINIT, five talks an enemy: 1 for one at the battle's beginning. Set by BTLMAIN@0xc331, SAINIT@0xe, $1$SAINIT@0xe, $2$SAINIT@0x98; read by BTLMAIN@0xbe68. |
| `0x472ada` | battle_talk_hp_percents | med | investigation | SAINIT: the HP, in hundredths, at which it comes. Set by BTLMAIN@0xc33b, SAINIT@0x57c, $2$SAINIT@0xe; read by BTLMAIN@0xbec5. |
| `0x472aee` | battle_talk_required_flags | high | investigation | SAINIT: the flag + 1 it needs. Set by BTLMAIN@0xc34f, SAINIT@0x5df, $2$SAINIT@0x7ee, $1$SAINIT@0x51; read by BTLMAIN@0xbdbd. |
| `0x472af3` | battle_talk_barring_flags | high | investigation | SAINIT: the flag + 1 that stops it. Set by BTLMAIN@0xc354, SAINIT@0x1671, $2$SAINIT@0x202, $1$SAINIT@0xbe; read by BTLMAIN@0xbdf6. |
| `0x472af8` | battle_talk_limits | high | investigation | SAINIT: how many times it comes. Set by BTLMAIN@0xc359, SAINIT@0x15, $1$SAINIT@0x15, $2$SAINIT@0x13; read by BTLMAIN@0xbd87. |
| `0x472afd` | battle_talk_voices | high | investigation | SAINIT: the voices of its three lines. Set by BTLMAIN@0xc365, SAINIT@0x1f, $1$SAINIT@0x1f, $2$SAINIT@0x1d; read by BTLMAIN@0xa552. |
| `0x472b11` | battle_talk_actions | med | investigation | SAINIT: what follows. Set by BTLMAIN@0xc36f, SAINIT@0x1d4, $2$SAINIT@0x2c, $1$SAINIT@0x60; read by BTLMAIN@0x623. Values: 1 Raises its values, 2 Another unit takes its place, 3 Others come. |
| `0x472b16` | battle_talk_params | med | investigation | SAINIT: the numbers of that. Set by BTLMAIN@0xc37b, SAINIT@0x1d9, $2$SAINIT@0x31, $1$SAINIT@0x65; read by BTLMAIN@0xa167. |
| `0x472b2f` | battle_talk_bgm | high | investigation | SAINIT: the music from then on. Set by BTLMAIN@0xc38a, SAINIT@0x374c; read by BTLMAIN@0xac16. |
| `0x472b34` | battle_talk_backgrounds | high | investigation | SAINIT: the background from then on. Set by BTLMAIN@0xc38f, SAINIT@0x328f, $1$SAINIT@0x74; read by BTLMAIN@0xab56. |
| `0x472b39` | field_symbol_pictures | high | investigation | SYINIT: the sheet of an enemy symbol. Set by SYINIT@0x0; read by SETMAPTEX@0x74, MPEV051@0x2d7, MPEV052@0xd9c, MPEV053@0x361 and 8 more scripts. |
| `0x472b9d` | field_symbol_radii | med | investigation | SYINIT: how near it is touched. Set by SYINIT@0xa; read by FIELD@0x23ce. |
| `0x472c65` | field_symbol_sights | med | investigation | SYINIT: how far it sees the leader. Set by FIELD@0x1ea9, SYINIT@0xf. |
| `0x472d2d` | field_symbol_types | med | investigation | SYINIT: 1 for one that comes after the leader. Set by FIELD@0x1eb6, SYINIT@0x19. |
| `0x472df5` | field_symbol_track_waits | med | investigation | SYINIT: how long it goes on looking. Set by FIELD@0x1ed0, SYINIT@0x14a. |
| `0x472e59` | field_symbol_moves | med | investigation | SYINIT: how it moves. Set by FIELD@0x1edd, SYINIT@0x2d. |
| `0x472ebd` | field_symbol_move_types | med | investigation | SYINIT: where to. Set by FIELD@0x1eea, SYINIT@0x23. |
| `0x472f21` | field_symbol_move_waits | med | investigation | SYINIT: how long it stands between two moves. Set by FIELD@0x1ef7, SYINIT@0x28. |
| `0x47304f` | mob_pictures | high | investigation | MBINIT: the sheet of one of the people who stand about, by its group and number. Set by MBINIT@0xf; read by CHECKMOB@0x46, DRAWFIELD@0x14c, SETMAPTEX@0x443. |
| `0x48b6ef` | mob_frame_counts | high | investigation | MBINIT: how many pictures its motion has. Set by MBINIT@0x14; read by DRAWFIELD@0x8cf. |
| `0x4a3d8f` | mob_frame_times | high | investigation | MBINIT: how long the motion takes. Set by MBINIT@0x19; read by DRAWFIELD@0x8e8. |
| `0x4bc42f` | mob_speech_distances | high | investigation | MBINIT: how near the leader comes before it speaks. Set by MBINIT@0xa; read by FIELD@0x3681. |
| `0x4ed16f` | mob_offset_y | med | investigation | MBINIT: how far its line is moved, up or down. Set by MBINIT@0x55; read by FIELD@0x396f. |
| `0x50580f` | mob_speech_modes | high | investigation | MBINIT: the shape of its balloon, 0 for one who says nothing. Set by MBINIT@0x1e; read by FIELD@0x3607. |
| `0x51deaf` | mob_required_flags | high | investigation | MBINIT: the flags + 1 it needs, five to each. Set by MBINIT@0x0; read by CHECKMOB@0x8d. |
| `0x597fcf` | mob_forbidding_flags | high | investigation | MBINIT: the flags + 1 that keep it away, five to each. Set by MBINIT@0x5; read by CHECKMOB@0x103. |
| `0x62a78f` | mob_maps | high | investigation | MSINIT: the map it stands on. Set by MSINIT@0x0; read by FIELD@0x7f6. |
| `0x642e2f` | mob_x | high | investigation | MSINIT: its x there. Set by MSINIT@0x5; read by DRAWFIELD@0xee9, FIELD@0x3627. |
| `0x65b4cf` | mob_y | high | investigation | MSINIT: its y. Set by MSINIT@0xa; read by DRAWFIELD@0x2d8, FIELD@0x3647. |
| `0x673f59` | unit_sort_keys | high | investigation | EBINIT: its place in a list. Set by DRAWLABTIP@0x38e, INFOEN@0x8b0, INITGAME@0x170, ORGANIZEHEAL@0xf87 and 3 more scripts. |
| `0x674341` | unit_listed_bits | high | investigation | EBINIT: bit 0 puts it into the book of enemies, bit 1 keeps its kind there open. Set by EBINIT@0x2088, INFOEN@0x8e2, $2$EBINIT@0x7a0, $1$EBINIT@0x293; read by ALLMAP@0x2fc, DRAWLABTIP@0x34c, SETINFO@0x28e, TOWN@0x32a. |
| `0x674729` | unit_battle_bgm | high | investigation | EBINIT: the music of a boss. A number here makes the unit a boss: the fight can't be fled from, and skills against bosses work. Set by EBINIT@0x2097, BTLMAIN@0x3b0c, $1$EBINIT@0x2a2, $2$EBINIT@0xcad; read by BTLMAIN@0x1082, CALCDAMAGE@0x28e7, CALCILL@0x165, GLANCEUNIT@0x239e and 3 more scripts. |
| `0x674b11` | unit_routines | high | investigation | EBINIT: how it fights, a row of routine_step. Set by EBINIT@0x19, $1$EBINIT@0x1e, $2$EBINIT@0x23; read by RTN@0x26f. |
| `0x674ef9` | unit_races | high | investigation | EBINIT: its race, race_names. Set by EBINIT@0xf, INFOEN@0x8f7, $1$EBINIT@0x14, $2$EBINIT@0x14; read by ADDILL2@0x188, CALCDAMAGE@0x1546, CALCILL@0x19b, GLANCEUNIT@0x2414 and 6 more scripts. |
| `0x6752e1` | unit_second_races | high | investigation | EBINIT: a second race, for 16. Set by EBINIT@0x551f, $2$EBINIT@0x1513; read by ADDILL2@0x1c3, CALCDAMAGE@0x155f, CALCILL@0x1dc, GLANCEUNIT@0x249f and 6 more scripts. |
| `0x6756c9` | unit_body_types | high | investigation | EBINIT: 1 竜, a dragon, 2 粘体, a slime, 3 飛行, a flier. Set by EBINIT@0x1879, $2$EBINIT@0x19; read by CALCDAMAGE@0x8b2, GLANCEUNIT@0x252a, INFOEN@0x1c36, ORGANIZEART@0x1dde and 5 more scripts. |
| `0x675ab1` | unit_second_body_types | med | investigation | EBINIT: a second one. Read by CALCDAMAGE@0x8c7, GLANCEUNIT@0x25bc, INFOEN@0x1c97, ORGANIZEART@0x1e46 and 5 more scripts. |
| `0x675e99` | unit_defence_elements | high | investigation | EBINIT: the element of its body, 1 to 8. Set by EBINIT@0x14, $1$EBINIT@0x19, $2$EBINIT@0x1e; read by CALCREVISE@0x142, INFOEN@0x1aa4, SETEN@0x1b6. |
| `0x676281` | unit_default_weapons | high | investigation | EBINIT: the attack of each hand while no weapon is worn. An enemy fights with them. Set by EBINIT@0x1a8, BTLMAIN@0x4dac, INFOEN@0x1e9c, $1$EBINIT@0x1b2 and 1 more script; read by BTLMAIN@0x3577, CALCDAMAGE@0x50e, CALCREVISE@0xc6, CALCREVISE2@0xba and 5 more scripts. |
| `0x676a51` | unit_initial_equipment | high | investigation | EBINIT: what a member wears on joining. Set by EBINIT@0x1b2, $1$EBINIT@0x1bc, $2$EBINIT@0x1bc; read by SETEN@0x15d, UNITECH@0x95. |
| `0x677dd9` | unit_weapon_categories | high | investigation | EBINIT: the category of weapon each hand can hold. Set by EBINIT@0x23, $1$EBINIT@0x2d, $2$EBINIT@0x2d; read by BTLMAIN@0x313c, DRAWEQU@0x17d, GLANCEUNIT@0x19e6, ORGANIZEEQU@0x137e and 2 more scripts. |
| `0x6785a9` | unit_equippable_bits | high | investigation | EBINIT: the categories of armour and accessories it can wear, bit c for category c. Set by EBINIT@0x2d, $1$EBINIT@0x37, $2$EBINIT@0x37; read by DRAWEQU@0x103, ORGANIZEEQU@0x1304, SELACTITEM@0x352. |
| `0x678991` | unit_footprint_columns | med | investigation | EBINIT: how many columns of the field it takes up. Set by EBINIT@0x32, $1$EBINIT@0x3c, $2$EBINIT@0x3c; read by INFOEN@0x1714, SETCH@0x24, SETEN@0x1f. |
| `0x678d79` | unit_footprint_rows | med | investigation | EBINIT: how many rows. Set by EBINIT@0x37, $1$EBINIT@0x41, $2$EBINIT@0x41; read by INFOEN@0x1730, SETCH@0x37, SETEN@0x32. |
| `0x679161` | unit_face_pictures | high | investigation | EBINIT: its small pictures, by size. Set by EBINIT@0x167, $1$EBINIT@0x171, $2$EBINIT@0x171; read by DRAWFRAME@0x138b, ORGANIZESKILL@0x1a5b, SAVE@0x3c29, SETCH@0xec and 2 more scripts. |
| `0x67a101` | unit_animation_pictures | high | investigation | EBINIT: the sheet of each of fourteen motions in a battle. Set by EBINIT@0x4f, $1$EBINIT@0x59, $2$EBINIT@0x59; read by INFOEN@0x16e1, ORGANIZE@0x1347, ORGANIZEFORM@0x1b32, ORGANIZEHEAL@0x2725 and 3 more scripts. |
| `0x67d7b1` | unit_battle_pictures | high | investigation | EBINIT: a member's pictures in a battle's windows. Set by EBINIT@0x17b, $1$EBINIT@0x185, $2$EBINIT@0x185; read by BTLMAIN@0x6094, SETCH@0x127, SETEN@0x122. |
| `0x67e751` | unit_popup_pictures | high | investigation | EBINIT: the pictures of a notice about a member. Set by EBINIT@0x18f, $1$EBINIT@0x199, $2$EBINIT@0x199; read by SHOWPOP@0x10d. |
| `0x67ef21` | unit_screen_pictures | high | investigation | EBINIT: a member's picture on the menu's pages. Set by EBINIT@0x199, RESULT@0x4db, $1$EBINIT@0x1a3, $2$EBINIT@0x1a3; read by ORGANIZEART@0x1be8, ORGANIZEEQU@0x1eed, ORGANIZEFORM@0x2d6a, ORGANIZERTN@0x141d and 2 more scripts. |
| `0x67f309` | unit_organize_pictures | high | investigation | EBINIT: its pictures on the party's page. Set by EBINIT@0x19e, $1$EBINIT@0x1a8, $2$EBINIT@0x1a8; read by ORGANIZE@0x113b. |
| `0x67fad9` | unit_book_pictures | high | investigation | EBINIT: the picture in the book of enemies, for those whose own is not used. Set by EBINIT@0x6e2d, $1$EBINIT@0x328, $2$EBINIT@0xd33; read by INFOEN@0x16c4. |
| `0x67fec1` | unit_animation_columns | high | investigation | EBINIT: how many pictures a row of the motion's sheet has. Set by EBINIT@0x54, $1$EBINIT@0x5e, $2$EBINIT@0x5e; read by ORGANIZE@0x1399, ORGANIZEFORM@0x1b84, ORGANIZEHEAL@0x2769, SELCH@0xd92 and 2 more scripts. |
| `0x683571` | unit_animation_frames | high | investigation | EBINIT: how many pictures the motion has. Set by EBINIT@0x59, $1$EBINIT@0x63, $2$EBINIT@0x63; read by ORGANIZE@0x13b0, ORGANIZEFORM@0x1b9b, ORGANIZEHEAL@0x2780, SELCH@0xda9 and 2 more scripts. |
| `0x686c21` | unit_animation_times | med | investigation | EBINIT: how fast the motion plays. Set by EBINIT@0x5e, $1$EBINIT@0x68, $2$EBINIT@0x68; read by ORGANIZE@0x1387, ORGANIZEFORM@0x1b72, ORGANIZEHEAL@0x2757, SELCH@0xd80 and 2 more scripts. |
| `0x68a2d1` | unit_battle_x | high | investigation | EBINIT: how far its picture lies off its place on the field, across. Set by EBINIT@0x20b0, $2$EBINIT@0x7c3, $1$EBINIT@0x2bb; read by ANIME@0xa60, BTLMAIN@0xd0ef, SELTARGET@0x1149. |
| `0x68a6b9` | unit_battle_y | high | investigation | EBINIT: down. Set by EBINIT@0x3c, $1$EBINIT@0x46, $2$EBINIT@0x46; read by ANIME@0xa83, BTLMAIN@0xd112, SELTARGET@0x116c. |
| `0x68aaa1` | unit_effect_x | med | investigation | EBINIT: the same for what is laid over it, across. Set by EBINIT@0x20bc, $2$EBINIT@0x7cf, $1$EBINIT@0x2c7; read by BTLMAIN@0xcf78. |
| `0x68ae89` | unit_effect_y | med | investigation | EBINIT: down. Set by EBINIT@0x43, $1$EBINIT@0x4d, $2$EBINIT@0x4d; read by BTLMAIN@0xcfa2. |
| `0x68b271` | unit_start_levels | high | investigation | EBINIT: the level its base values are for. Set by EBINIT@0x4a, $1$EBINIT@0x54, $2$EBINIT@0x54; read by INFOEN@0x211f, SETEN@0x23a, UNITECH@0x6c. |
| `0x68b659` | unit_base_stats | high | investigation | EBINIT: its twelve values at that level, in stat_names' order. Set by EBINIT@0x20cd, $2$EBINIT@0x7e0, $1$EBINIT@0x2d8; read by INFOEN@0x2159, SETEN@0x2a3. |
| `0x68e539` | unit_growth | high | investigation | EBINIT: what each level above it adds, in hundredths. Set by EBINIT@0x20d2, $2$EBINIT@0x7e5, $1$EBINIT@0x2dd; read by SETEN@0x2ef. |
| `0x691419` | unit_skills | high | investigation | EBINIT: the skills it has from the start. Set by EBINIT@0x1c1, INFOEN@0x1d1a, $1$EBINIT@0x1da, $2$EBINIT@0x1d0; read by BTLMAIN@0x3841, CALCREVISE@0x406, INFOEN@0x1d7e, SELACTITEM@0x1725 and 1 more script. |
| `0x692b89` | unit_skill_levels | high | investigation | EBINIT: their levels, 1 to 3. Set by EBINIT@0x1c6, $1$EBINIT@0x1df, $2$EBINIT@0x1d5; read by BTLMAIN@0x3863, CALCREVISE@0x428, INFOEN@0x1da0, SELACTITEM@0x1747 and 1 more script. |
| `0x6942f9` | unit_moves | high | investigation | EBINIT: the arts and spells it knows. A routine's step names one by its place here. Set by EBINIT@0x1b7, $1$EBINIT@0x1cb, $2$EBINIT@0x1c6; read by BTLMAIN@0x3905, CALCREVISE@0x26a, INFOEN@0x1eb6, RTN@0x9cf and 1 more script. |
| `0x695681` | unit_start_rows | high | investigation | EBINIT: 1 for a member who joins in the back row. Set by EBINIT@0x2a7, $1$EBINIT@0x28, $2$EBINIT@0x293; read by UNITECH@0x1f9. |
| `0x6956e5` | unit_exp_rewards | high | investigation | EBINIT: the experience for beating it. Set by EBINIT@0x2186, $2$EBINIT@0x87b, $1$EBINIT@0x391; read by GLANCEUNIT@0x1e9e, INFOEN@0x213c, RESULT@0x78d. |
| `0x695acd` | unit_money_rewards | high | investigation | EBINIT: the money for beating it. Set by EBINIT@0x218b, $2$EBINIT@0x880, $1$EBINIT@0x396; read by RESULT@0x7d8. |
| `0x695eb5` | unit_drop_items | high | investigation | EBINIT: what it may leave behind. For a member, what it brings on joining. Set by EBINIT@0x1e4, $2$EBINIT@0x88a, $1$EBINIT@0x3a0; read by BTLMAIN@0x8b3d, INFOEN@0x202a, UNITECH@0x1a5. |
| `0x69723d` | unit_drop_chances | high | investigation | EBINIT: the chance of each in thousandths. For a member, a hundred for each one it brings. Set by EBINIT@0x1df, $2$EBINIT@0x885, $1$EBINIT@0x39b; read by BTLMAIN@0xc8a1, UNITECH@0x14f. |
| `0x6985c5` | unit_drop_required_flags | high | investigation | EBINIT: flags + 1 a drop needs, two for each of the five. Set by EBINIT@0x64e4, $2$EBINIT@0x2204; read by BTLMAIN@0xc802. |
| `0x69acd5` | unit_drop_barring_flags | low | investigation | EBINIT: a cell for each drop which no unit of this version fills. Read by BTLMAIN@0xc84d. |
| `0x69c05d` | unit_battle_voices | high | investigation | EBINIT: its voices in a battle, by occasion. Set by EBINIT@0x211, $1$EBINIT@0x20c, $2$EBINIT@0x1f8; read by ANIME@0x3b3, BTLMAIN@0x6d9, ORGANIZEFORM@0xbf0, RESULT@0x1433 and 3 more scripts. |
| `0x6a1a36` | growth_stats | high | investigation | ABINIT: the unit's twelve values at each level. Set by SETABI@0x7, ABINIT@0xe, $1$ABINIT@0xe, $2$ABINIT@0xe; read by CALCREVISE@0x173. |
| `0x6a1ee6` | growth_skills | high | investigation | ABINIT: the skill a level gives. Set by SETABI@0x11, ABINIT@0x1ada, $2$ABINIT@0x2d6, $1$ABINIT@0x45; read by BTLMAIN@0x927a, CALCREVISE@0x4de, RESULT@0x13cd, SELACTITEM@0x1805. |
| `0x6a1f4a` | growth_skill_levels | high | investigation | ABINIT: its level. Set by SETABI@0x16, ABINIT@0x1adf, $2$ABINIT@0x2db, $1$ABINIT@0x4a; read by BTLMAIN@0x9294, CALCREVISE@0x4f8, SELACTITEM@0x181f. |
| `0x6a1fae` | growth_moves | high | investigation | ABINIT: the art or spell a level gives. Set by SETABI@0xc, ABINIT@0xab1, $2$ABINIT@0x22, $1$ABINIT@0x27; read by CALCREVISE@0x2d3, RESULT@0x13a5. |
| `0x6a2013` | title_sort_keys | high | investigation | CLINIT: a title's rank, by 20 x unit + number: the highest one that is open is worn. Set by CLINIT@0x0, $1$CLINIT@0x0, $2$CLINIT@0x0; read by SETCLASS@0x0. |
| `0x6a27e3` | title_required_flags | high | investigation | CLINIT: flags + 1 it needs. Set by CLINIT@0x14; read by SETCLASS@0xbd. |
| `0x6b1243` | title_barring_flags | high | investigation | CLINIT: flags + 1 it must not find. Set by CLINIT@0x19; read by SETCLASS@0x133. |
| `0x6bfca3` | title_required_levels | high | investigation | CLINIT: the unit's least level. Read by SETCLASS@0x17e. |
| `0x6c4ac5` | formation_sort_keys | high | investigation | FOINIT: a formation's place in the list. Set by SELFORM@0x636, FOINIT@0x0, $1$FOINIT@0x0, $2$FOINIT@0x0. |
| `0x6c4af7` | formation_items | high | investigation | FOINIT: the book that teaches it. Set by FOINIT@0x1e, $1$FOINIT@0x1e, $2$FOINIT@0x1e; read by CHECKFORM@0x152, SELFORM@0x80d. |
| `0x6c4b29` | formation_level_flags | high | investigation | FOINIT: the flag + 1 each of its three levels needs, 0 for none. Set by FOINIT@0x96, $1$FOINIT@0xf4, $2$FOINIT@0x2ac; read by CHECKFORM@0x1a7. |
| `0x6c4bbf` | formation_core_boosts | high | investigation | FOINIT: what the members on its needed places gain, by 12 x level + value, in hundredths. Set by FOINIT@0x36, $1$FOINIT@0x36, $2$FOINIT@0x36; read by CALCREVISE@0x7af, CALCREVISE2@0x2b6, ORGANIZEFORM@0x1ea1, SELFORM@0x13b7. |
| `0x6c52c7` | formation_other_boosts | high | investigation | FOINIT: what the members on its other places gain. Set by FOINIT@0x103, $1$FOINIT@0x92, $2$FOINIT@0x16e; read by CALCREVISE@0x7e8, CALCREVISE2@0x2ef, ORGANIZEFORM@0x25af, SELFORM@0x1c15. |
| `0x6c59cf` | formation_places | high | investigation | FOINIT: the ten places, five across in front, then five behind: 1 must be taken, 2 may be. Set by FOINIT@0x5, $1$FOINIT@0x5, $2$FOINIT@0x5; read by BTLMAIN@0x8fdb, CALCREVISE@0x716, CALCREVISE2@0x21d, ORGANIZEFORM@0x16a6 and 3 more scripts. |
| `0x6c5bc3` | formation_skills | high | investigation | FOINIT: the skill it gives, by level. Set by FOINIT@0x82, $1$FOINIT@0xe0, $2$FOINIT@0x298; read by BTLMAIN@0x944b, CALCREVISE@0x808, CHECKFORM@0xbf, ORGANIZEFORM@0x1e22 and 2 more scripts. |
| `0x6c5c59` | formation_skill_levels | high | investigation | FOINIT: that skill's level. Set by FOINIT@0x87, $1$FOINIT@0xe5, $2$FOINIT@0x29d; read by BTLMAIN@0x946d, CALCREVISE@0x82a, CHECKFORM@0xe1, ORGANIZEFORM@0x1e44 and 2 more scripts. |
| `0x6c5d07` | battler_sides | high | investigation | 1 the party, 2 the enemies. Set by BTLMAIN@0x136, SELTARGET@0x136, SETCH@0x11, SETEN@0xc; read by ANIME@0x1ac, BTLMAIN@0x4a8, CALCBTSKABI@0x30, CALCDAMAGE@0xc3 and 24 more scripts. |
| `0x6c5d57` | battler_rows | high | investigation | Its row: 10 the party's front, 11 its back, the lower ones the enemies'. Set by BTLMAIN@0x14a; read by ANIME@0x945, BTLMAIN@0x3ced, CALCBTSKABI@0xf48, CALCDAMAGE@0x20cc and 7 more scripts. |
| `0x6c5d6b` | battler_columns | high | investigation | Its column, from 1. Set by BTLMAIN@0x14f; read by ANIME@0x12f, BTLMAIN@0x3cdf, CALCBTSKABI@0xffc, CALCDAMAGE@0x2180 and 5 more scripts. |
| `0x6c5d93` | battler_talks | high | investigation | What an enemy says and does, SAINIT's number. Set by BTLMAIN@0x159; read by BTLMAIN@0x5bb. |
| `0x6c5da7` | battler_footprint_rows | high | investigation | How many rows it takes up. Set by BTLMAIN@0x15e, SETCH@0x1d, SETEN@0x18; read by ANIME@0x94c, BTLMAIN@0x3d2f, CALCBTSKABI@0x1008, CALCDAMAGE@0x218c and 4 more scripts. |
| `0x6c5dbb` | battler_footprint_columns | high | investigation | How many columns. Set by BTLMAIN@0x163, SETCH@0x30, SETEN@0x2b; read by ANIME@0x97d, BTLMAIN@0x3d42, CALCBTSKABI@0x1014, CALCDAMAGE@0x2198 and 4 more scripts. |
| `0x6c6a8b` | battler_units | high | investigation | The unit it is. Set by BTLMAIN@0x19b, CALCBTSKABI@0x68, GLANCEUNIT@0x4b, RESULT@0x5e0 and 6 more scripts; read by ANIME@0x37d, BTLMAIN@0x4c2, CALCDAMAGE@0x502, CALCILL@0x15e and 11 more scripts. |
| `0x6c6a9f` | battler_levels | high | investigation | Its level. Set by BTLMAIN@0x1a0, RESULT@0x86a, SETCHPARAM@0x4e, SETEN@0x26e; read by CALCDAMAGE@0x143d, GLANCEUNIT@0x1dd5, SETEN@0x1c2. |
| `0x6c6ac7` | battler_defence_elements | high | investigation | The element of its body. Set by BTLMAIN@0x1aa, SETCHPARAM@0x3b, SETEN@0x199; read by BTLMAIN@0xd389, CALCDAMAGE@0x16ad, GLANCEUNIT@0x230b, RTN011@0x94 and 1 more script. |
| `0x6c6adb` | battler_hp | high | investigation | Its HP now. Set by BTLMAIN@0x1af, RETRY@0x8f7, SETCH@0x145, SETCHPARAM@0x20f and 1 more script; read by BTLMAIN@0xeb5, CALCDAMAGE@0x57, GLANCEUNIT@0x1bed, RESULT@0x299c and 14 more scripts. |
| `0x6c6aef` | battler_max_hp | high | investigation | The most. Set by BTLMAIN@0x1b4, CALCBTSKABI@0xf08, RTN008@0x8d, RTN009@0x8d and 2 more scripts; read by BTLMAIN@0x4ff, CALCDAMAGE@0x42, GLANCEUNIT@0x1bfb, RETRY@0x8fe and 8 more scripts. |
| `0x6c6b03` | battler_sp | high | investigation | Its SP now. Set by BTLMAIN@0x1b9, RETRY@0x90a, SETCH@0x158, SETCHPARAM@0x255 and 1 more script; read by BTLMAIN@0x1667, GLANCEUNIT@0x1ca5, RTN@0xb97, RTN067@0xf and 5 more scripts. |
| `0x6c6b17` | battler_max_sp | high | investigation | The most. Set by BTLMAIN@0x1be, CALCBTSKABI@0xf1f, SETCHPARAM@0x22d, SETEN@0xa05; read by BTLMAIN@0x512, GLANCEUNIT@0x1cb3, RETRY@0x911, RTN067@0x1d and 3 more scripts. |
| `0x6c6b2b` | battler_stats | high | investigation | Its twelve values, in stat_names' order. Set by BTLMAIN@0x1ca, CALCBTSKABI@0x137, SETEN@0x2ae; read by BTLMAIN@0x20be, CALCBTSKABI@0x121, CALCDAMAGE@0x41c, CALCILL@0x44b and 8 more scripts. |
| `0x6c6c1b` | battler_equipment | high | investigation | What it wears. Set by BTLMAIN@0x1d6, GLANCEUNIT@0x871, SELACTITEM@0xea5, SETCHPARAM@0x28 and 1 more script; read by BTLMAIN@0x4592, CALCBTSKABI@0xe2a, CALCDAMAGE@0x4e4, DRAWITTIP@0x260 and 5 more scripts. |
| `0x6c6ce3` | battler_skill_levels | high | investigation | The level of each skill in force. Set by BTLMAIN@0x1fb, GLANCEUNIT@0x602, RTN017@0x8d, SELACT@0x360 and 3 more scripts; read by BTLMAIN@0xa51, CALCBTSKABI@0x8e, CALCDAMAGE@0x219, CALCILL@0x0 and 13 more scripts. |
| `0x6d0937` | battler_moves | high | investigation | The arts and spells it can use. Set by BTLMAIN@0x218, SELACTITEM@0xd1; read by BTLMAIN@0x3f81, SELACT@0x31e, SELACTITEM@0xe3, SETCHPARAM@0xd2 and 1 more script. |
| `0x6d1107` | battler_attack_values | med | investigation | The attack of each hand, and the one for spells. Set by BTLMAIN@0x224, CALCBTSKABI@0xe6b, SETEN@0x922; read by BTLMAIN@0x90f1, CALCBTSKABI@0xec0, CALCILL@0x472, DRAWITTIP@0x20c1 and 4 more scripts. |
| `0x6d1143` | battler_condition_levels | high | investigation | The level of each condition on it. Set by BTLMAIN@0x230, CALCILL@0x221, GLANCEUNIT@0x67f, RTN075@0x1e4 and 2 more scripts; read by BTLMAIN@0x12f5, CALCDAMAGE@0x184, CALCILL@0x216, DRAWITTIP@0xa48 and 9 more scripts. |
| `0x6d20e3` | battler_worn_conditions | high | investigation | The levels what it wears gives. Set by BTLMAIN@0x23c, SETEN@0x600; read by CALCILL@0x137, SETCHPARAM@0x19e, SETEN@0x63d. |
| `0x6d3083` | battler_condition_turns | high | investigation | How many turns each lasts yet, -1 for one that is worn. Set by BTLMAIN@0x248, CALCILL@0x2b7, SETEN@0x741; read by BTLMAIN@0x2f20, CALCILL@0x323, DRAWILLTIP@0xccd, GLANCEUNIT@0x2953 and 4 more scripts. |
| `0x6d4fd7` | battler_turn_counts | high | investigation | How many turns it had. Set by BTLMAIN@0x26a; read by BTLMAIN@0x85ec, RTN@0x81d. |
| `0x6d4fed` | item_sort_keys | high | investigation | ITINIT: its place in a list. Set by DRAWLABTIP@0x185, INFOAR@0x7d4, INFOIT@0x7ff, ORGANIZEART@0x11d3 and 8 more scripts; read by INFOEN@0x1ecd, ORGANIZEEQU@0x140d. |
| `0x6d6375` | item_listed_flags | high | investigation | ITINIT: 1 puts it into the book of items. Set by ITINIT@0xa, DRAWLABTIP@0x1b7, $1$ITINIT@0xa, $2$ITINIT@0xa; read by ALLMAP@0x33b, INFOAR@0x806, INFOEN@0x1f4b, INFOIT@0x831 and 3 more scripts. |
| `0x6d76fd` | item_not_carried_flags | high | investigation | ITINIT: 1 for an item a new game never takes over. Set by ITINIT@0x550, $2$ITINIT@0x87; read by GAMESTART@0xdf2. |
| `0x6d8a85` | item_kinds | high | investigation | ITINIT: what it is. Set by ITINIT@0xf, INFOAR@0x859, INFOIT@0x83f, ORGANIZEEQU@0x13ce and 5 more scripts; read by BTLMAIN@0x211e, CALCDAMAGE@0x4b2, DRAWEQU@0xa9, DRAWITTIP@0xc6 and 16 more scripts. Values: 1 重要, a key item, 2 消費, one to use, 3 素材, material, 4 武器, a weapon, 5 主防具, armour, 6 副防具, a shield, shoes or headgear, 7 装飾, an accessory, 8 必殺, an art, 9 魔術, a spell. |
| `0x6d9e0d` | item_categories | high | investigation | ITINIT: its category, what unit_equippable_bits and unit_weapon_categories name. Set by ITINIT@0x14, $1$ITINIT@0x14, $2$ITINIT@0x14; read by ADDITEM@0x1, BTLMAIN@0x3147, CALCDAMAGE@0x533, DRAWEQU@0x10a and 18 more scripts. Values: 1 Key item, 2 To use, 3 Material, 4 服, 5 鎧, 6 盾, 7 靴, 8 頭, 9 首飾り, 10 指輪, 11 腕輪, 12 杖, 13 突剣, 14 剣, 15 槍, 16 箒, 17 鉄槌, 18 弓, 19 魔導帚, 20 魔導晶, 21 An attack by a skill, 22 An enemy's art, 23 An enemy's weapon, 25 A spell that attacks, 26 A spell that heals, 27 One that strengthens, 28 One that weakens. |
| `0x6db195` | item_needed_weapons | high | investigation | ITINIT: the category of weapon an art needs in a hand. Set by ITINIT@0xbf89, $1$ITINIT@0xede, $2$ITINIT@0x20e6; read by BTLMAIN@0x4dca, CALCDAMAGE@0x52c, DRAWITTIP@0x283, ORGANIZEART@0x27b5 and 4 more scripts. |
| `0x6dc51d` | item_slayer_races | high | investigation | ITINIT: the races it hits for half as much again. Set by ITINIT@0x5551, $2$ITINIT@0xdb2; read by CALCDAMAGE@0x1522, DRAWITTIP@0x63f, INFOAR@0x19c5, INFOIT@0x194e. |
| `0x6dec2d` | item_slayer_body_types | high | investigation | ITINIT: the body it does so to, unit_body_types' numbers. Set by ITINIT@0x54d9, $1$ITINIT@0x7af, $2$ITINIT@0x15d5; read by CALCDAMAGE@0x14b3, DRAWITTIP@0x69a, INFOAR@0x1a38, INFOIT@0x19c1. |
| `0x6dffb5` | item_elements | high | investigation | ITINIT: the element it strikes with, 1 to 8. An art without one takes the weapon's. Set by ITINIT@0x103b, $1$ITINIT@0x41, $2$ITINIT@0xb9; read by BTLMAIN@0x4d2f, CALCDAMAGE@0x4a6, CALCREVISE@0x117, DRAWITTIP@0x1b8 and 12 more scripts. |
| `0x6e133d` | item_target_shapes | low | investigation | ITINIT: 1 to 10. A battle reads it for the number that shows what an attack reaches. Set by ITINIT@0x1040, $1$ITINIT@0x46, $2$ITINIT@0xbe; read by BTLMAIN@0x3210. |
| `0x6e26c5` | item_usable_bits | high | investigation | ITINIT: where it can be used: bit 1 in a battle, bit 0 or 2 on the menu. Set by ITINIT@0x893, $2$ITINIT@0x2dee; read by BTLMAIN@0x2125, DRAWITTIP@0x9d8, ORGANIZEART@0x155c, ORGANIZEHEAL@0x1020 and 4 more scripts. |
| `0x6e3a4d` | item_target_sides | high | investigation | ITINIT: 1 the other side, 2 and 3 the user's own. Set by ITINIT@0x898, SELTARGET@0xa6e, $1$ITINIT@0x4b, $2$ITINIT@0xc3; read by BTLMAIN@0x4669, CALCDAMAGE@0x18, DRAWITTIP@0x339, INFOAR@0x179b and 10 more scripts. |
| `0x6e4dd5` | item_ranges | high | investigation | ITINIT: 1 near, 2 far. A near attack from the back row, or into it, misses more by 20 and does half the damage. Set by ITINIT@0x89d, $1$ITINIT@0x50, $2$ITINIT@0xc8; read by ANIME@0x1ba, BTLMAIN@0x6b22, CALCDAMAGE@0x773, DRAWITTIP@0xff and 2 more scripts. |
| `0x6e615d` | item_area_widths | high | investigation | ITINIT: how many columns of the field it hits. Set by ITINIT@0x8a2, $1$ITINIT@0x55, $2$ITINIT@0xcd; read by ANIME@0x1f9, BTLMAIN@0x6b59, DRAWITTIP@0x2e9, INFOAR@0x1759 and 4 more scripts. |
| `0x6e74e5` | item_area_depths | high | investigation | ITINIT: how many rows. Set by ITINIT@0x8a7, SELTARGET@0x36f, $1$ITINIT@0x5a, $2$ITINIT@0xd2; read by ANIME@0x207, BTLMAIN@0x6b67, DRAWITTIP@0x2f7, INFOAR@0x1767 and 3 more scripts. |
| `0x6e886d` | item_effect_columns | med | investigation | ITINIT: the column its picture is centred on. Set by ITINIT@0x105e, $1$ITINIT@0xfd8, $2$ITINIT@0x265d; read by ANIME@0x863. |
| `0x6e9bf5` | item_effect_rows | med | investigation | ITINIT: the row. Set by ITINIT@0xc670, ANIME@0x8ae, $2$ITINIT@0x1870, $1$ITINIT@0x128c; read by ANIME@0x8ca. |
| `0x6eaf7d` | item_effect_delays | med | investigation | ITINIT: the time between one place's picture and the next, in milliseconds. Set by ITINIT@0x1063, $2$ITINIT@0x1875, $1$ITINIT@0xfdd; read by ANIME@0x899. |
| `0x6ec305` | item_ground_only_flags | high | investigation | ITINIT: 1 for an attack a flier is not hit by. Set by ITINIT@0xdb40; read by CALCDAMAGE@0xf11, SETTARGET@0x1ba. |
| `0x6ed68d` | item_magical_flags | high | investigation | ITINIT: 1 for a weapon counted with 魔攻 and 魔防. Set by ITINIT@0x3bc6, $1$ITINIT@0x5f, $2$ITINIT@0xd7; read by BTLMAIN@0x20b0, CALCBTSKABI@0xe3a, CALCDAMAGE@0x1459, CALCREVISE@0xc5e and 6 more scripts. |
| `0x6eea15` | item_weapon_pictures | med | investigation | ITINIT: the kind of weapon the page of a member shows. Set by ITINIT@0x3496, $1$ITINIT@0x64, $2$ITINIT@0xdc; read by DRAWEQU@0x237. |
| `0x6efd9d` | item_stats | high | investigation | ITINIT: what it adds to the twelve values while worn, or the values of an art. Set by ITINIT@0x1068, CALCBTSKABI@0xe60, CALCREVISE@0xc84, CALCREVISE2@0x6da and 3 more scripts; read by CALCBTSKABI@0xe7d, CALCDAMAGE@0x433, CALCREVISE@0x5fb, CALCREVISE2@0x1a7 and 5 more scripts. |
| `0x6fe7fd` | item_waits | high | investigation | ITINIT: the time until the user's next turn. Set by ITINIT@0x8ac, $1$ITINIT@0x6e, $2$ITINIT@0xe6; read by BTLMAIN@0x20c9, DRAWITTIP@0x97f, INFOAR@0x2073, INFOIT@0x24e6 and 1 more script. |
| `0x6ffb85` | item_wait_floors | high | investigation | ITINIT: the least it can become. Set by ITINIT@0x8b1, $1$ITINIT@0x73, $2$ITINIT@0xeb; read by BTLMAIN@0x20e5, DRAWITTIP@0x9a9, INFOAR@0x2107, INFOIT@0x257a and 1 more script. |
| `0x700f0d` | item_sp_costs | high | investigation | ITINIT: the SP it costs. Set by SELACT@0x354, SELACTITEM@0x14a, ITINIT@0xbfb1, $1$ITINIT@0xf10 and 1 more script; read by BTLMAIN@0x5adf, DRAWITTIP@0x243c, INFOAR@0x1fdf, ORGANIZEART@0x1579 and 7 more scripts. |
| `0x702295` | item_powers | high | investigation | ITINIT: the damage in hundredths of the attack's. For an item to use it is the damage itself. Set by ITINIT@0x1077, $1$ITINIT@0xf15, $2$ITINIT@0x2118; read by CALCDAMAGE@0xf5f, DRAWITTIP@0x17f0, INFOAR@0x1cbb, INFOIT@0x2731. |
| `0x70361d` | item_recoveries | high | investigation | ITINIT: the HP and SP it gives back. For a spell, what the user's value is multiplied by. Set by ITINIT@0x8b6, $2$ITINIT@0xf0; read by BTLMAIN@0x467e, CALCDAMAGE@0x1d4e, DRAWITTIP@0x18ae, INFOAR@0x1e97 and 5 more scripts. |
| `0x705d2d` | item_attack_motions | high | investigation | ITINIT: how the user moves, a branch of BTANINIT. Set by ITINIT@0x8bb, $1$ITINIT@0x78, $2$ITINIT@0xf5; read by ANIME@0x6c. |
| `0x7070b5` | item_effects | high | investigation | ITINIT: what is seen where it hits, a row of battle_effect. Set by ITINIT@0x8c0, $1$ITINIT@0x7d, $2$ITINIT@0xfa; read by BTLMAIN@0x84ff, ANIME@0x4cb. |
| `0x7097c5` | item_prices | high | investigation | ITINIT: what a shop pays for it. Set by ITINIT@0x8d4, SHOP@0xf14, SORTGAME@0x2fd3, $1$ITINIT@0x87 and 1 more script; read by ADDITEM@0xc2, SELACTITEM@0xe96, SHOP@0x1634, SORTGAME@0x2d2c. |
| `0x70ab4d` | item_skills | high | investigation | ITINIT: the skill it gives while worn. Set by ITINIT@0x34aa, $2$ITINIT@0x374, $1$ITINIT@0x1b8; read by ADDITEM@0x13e, BTLMAIN@0x9361, CALCREVISE@0x61b, DRAWITTIP@0x4fb and 3 more scripts. |
| `0x70bed5` | item_skill_levels | high | investigation | ITINIT: its level. Set by ITINIT@0x34af, $2$ITINIT@0x379, $1$ITINIT@0x1bd; read by ADDITEM@0x185, BTLMAIN@0x937b, CALCREVISE@0x635, DRAWITTIP@0x515 and 3 more scripts. |
| `0x70d25d` | item_only_units | high | investigation | ITINIT: the one unit that can wear it. Set by ITINIT@0x3e31, $2$ITINIT@0x278, $1$ITINIT@0x488; read by DRAWEQU@0x11f, ORGANIZEEQU@0x1320, SELACTITEM@0x36e. |
| `0x70e5e5` | item_wearer_sexes | high | investigation | ITINIT: the sex that can. Set by ITINIT@0x91ed, $2$ITINIT@0x1a6e; read by DRAWEQU@0x147, ORGANIZEEQU@0x1348, SELACTITEM@0x396. |
| `0x70f96d` | item_conditions_given | high | investigation | ITINIT: the levels it adds to each condition of the target, below 0 to take some off. Set by ITINIT@0xc8a, DRAWITTIP@0x700, INFOAR@0x1ac2, INFOIT@0x1a4b and 3 more scripts; read by BTLMAIN@0x47c1, RTN@0x586, SELACT@0xf56, SELACTITEM@0xce5 and 4 more scripts. |
| `0x7406ad` | item_worn_conditions | high | investigation | ITINIT: the levels of each condition it gives while worn. Set by ITINIT@0x3d3f, DRAWITTIP@0x730, INFOAR@0x1af2, INFOIT@0x1a7b and 2 more scripts; read by CALCREVISE@0x946, CALCREVISE2@0x39c, SETEN@0x648. |
| `0x7713ed` | item_use_sounds | high | investigation | ITINIT: the sound as it is used. Set by ITINIT@0x8c5, $2$ITINIT@0x2e2a; read by SELCH@0x78d. |
| `0x772775` | item_use_pictures | high | investigation | ITINIT: the picture as it is used on the menu. Set by ITINIT@0x8ca, $2$ITINIT@0x2e2f; read by SELCH@0x7bf. |
| `0x773afd` | item_icon_pictures | high | investigation | ITINIT: its icon. Set by ITINIT@0x19, $1$ITINIT@0x19, $2$ITINIT@0x19; read by DRAWITTIP@0x7d, FISH@0x1447, GLANCEUNIT@0x164e, HARVEST@0x207 and 14 more scripts. |
| `0x774e87` | skill_sort_keys | high | investigation | SKINIT: its place in a list. Set by INFOSK@0x806, ORGANIZESKILL@0x114d, SKINIT@0x0, $1$SKINIT@0x5 and 1 more script; read by INFOEN@0x1d38. |
| `0x77526f` | skill_listed_flags | high | investigation | SKINIT: 1 puts it into the book of skills. Set by SKINIT@0x5, $1$SKINIT@0xa, $2$SKINIT@0xa; read by INFOSK@0x838, SETINFO@0x3a3. |
| `0x775a3f` | skill_groups | high | investigation | SKINIT: what it does. Set by SKINIT@0xf, INFOSK@0x846, $1$SKINIT@0x14, $2$SKINIT@0x14; read by BTLMAIN@0x6624, DRAWITTIP@0x59a, GLANCEUNIT@0x2b58, INFOEN@0x1e0b and 2 more scripts. Values: 1 On the field, 2 For its owner, 3 The values of the owner in a battle, 4 As it attacks, 5 As it is attacked, 6 Immunity, 7 For the whole party, 8 For a comrade. |
| `0x775e27` | skill_field_kinds | med | investigation | SKINIT: the range, near or far, a skill against an attack is for, on four skills. Set by $1$SKINIT@0x0, $2$SKINIT@0x0; read by BTLMAIN@0xc95e. |
| `0x77620f` | skill_innate_flags | high | investigation | SKINIT: 1 for a skill that can't be turned off. Set by SKINIT@0x37f, $1$SKINIT@0x19, $2$SKINIT@0x19; read by BTLMAIN@0x94d8, ORGANIZESKILL@0x15a5, SELACTITEM@0x1a5c, SETCHPARAM@0x11b. |
| `0x776dc7` | skill_races | high | investigation | SKINIT: the race it is against. Set by SKINIT@0x11a0; read by INFOSK@0x182c. |
| `0x777597` | skill_body_types | high | investigation | SKINIT: the body it is against, unit_body_types' numbers. Set by SKINIT@0x14e8; read by INFOSK@0x189f. |
| `0x77797f` | skill_chances | high | investigation | SKINIT: its chance in hundredths, by level from 1. Set by SKINIT@0xf70, BTLMAIN@0x1020, CALCDAMAGE@0x290; read by BTLMAIN@0xb16, CALCDAMAGE@0x25d, DRAWSKTIP@0x4a5, INFOSK@0x1918. |
| `0x77a08f` | skill_values | high | investigation | SKINIT: how much it does, by level. Set by SKINIT@0x285, BTLMAIN@0x14eb, SELACT@0x4b4, SELACTITEM@0x2aa; read by BTLMAIN@0x2164, CALCDAMAGE@0x1163, DRAWITTIP@0xa1e, DRAWSKTIP@0xb97 and 10 more scripts. |
| `0x77c79f` | skill_stats | high | investigation | SKINIT: what it adds to the twelve values, by 12 x level + value. Set by SKINIT@0x27, $1$SKINIT@0x31, $2$SKINIT@0x31; read by CALCBTSKABI@0x12c, CALCDAMAGE@0x22ad, DRAWSKTIP@0x581, INFOSK@0x1a6e. |
| `0x799c5f` | skill_pictures | high | investigation | SKINIT: its icon, by level. Set by SKINIT@0xcd, $1$SKINIT@0x5f, $2$SKINIT@0x5f; read by DRAWSKTIP@0x7d, GLANCEUNIT@0x2aa3, INFOSK@0x1699, ORGANIZESKILL@0x27e5. |
| `0x79c36f` | skill_flags | high | investigation | SKINIT: a flag + 1 set when the skill works. Read by CALCDAMAGE@0x11d8. |
| `0x79c757` | skill_effects | high | investigation | SKINIT: what is seen when it works, a row of battle_effect. Set by SKINIT@0x271; read by BTLMAIN@0x1a98, CALCDAMAGE@0x1ac4. |
| `0x79cb3f` | skill_effect_sides | med | investigation | SKINIT: on whom: 1 the owner, 2 the other. Set by SKINIT@0x27b; read by BTLMAIN@0x666c. |
| `0x79cf27` | skill_effect_orders | high | investigation | SKINIT: which is seen when several work at once, the lowest first. Set by SKINIT@0x276; read by CALCDAMAGE@0x1b02, BTLMAIN@0x4fce. |
| `0x79d6f9` | condition_resist_groups | high | investigation | ILINIT: the group by which a race resists it, race_condition_rates. Set by ILINIT@0x0; read by ADDILL2@0x19b, CALCILL@0x1ae. |
| `0x79d721` | condition_sides | high | investigation | ILINIT: 1 a good one, 2 a bad one. Set by ILINIT@0x5; read by BTLMAIN@0x517e, RTN066@0x2c, RTN075@0x86. |
| `0x79d749` | condition_boss_immunity_flags | high | investigation | ILINIT: 1 for one no boss gets. Set by ILINIT@0xa; read by CALCILL@0x150. |
| `0x79d771` | condition_cure_bits | high | investigation | ILINIT: what takes it off: bit 0 leaving a battle, bit 1 the recovery on the field. Set by ILINIT@0xc8; read by RECOVER@0x81. |
| `0x79d799` | condition_icons | high | investigation | ILINIT: its icon. Set by ILINIT@0xcd; read by BTLMAIN@0xda34, DRAWFRAME@0x1976, DRAWITTIP@0x719, GLANCEUNIT@0x691 and 10 more scripts. |
| `0x79d7c1` | condition_turns | high | investigation | ILINIT: how many turns each of its five levels lasts. Set by ILINIT@0xd7; read by ADDILL@0x166, CALCILL@0x32e. |
| `0x79d889` | condition_stats | high | investigation | ILINIT: what it adds to the twelve values, by 12 x level + value, level 1 first: 物攻 to 魔防 in hundredths, the others as they are. Set by ILINIT@0x49b; read by CALCREVISE@0xaff, CALCREVISE2@0x555, DRAWILLTIP@0x4b9, SETEN@0x7d9. |
| `0x79e1e9` | condition_first_values | high | investigation | ILINIT: what it gives or takes each turn, and on the field, by 2 x level: HP in hundredths of the most, then SP. For 2 and 3 the share of the damage the attacker gets. Set by ILINIT@0x23; read by BTLMAIN@0x1335, DRAWILLTIP@0xad6, FIELD@0x2112. |
| `0x79e379` | condition_second_values | med | investigation | ILINIT: the time it adds until the next turn, by level. Set by ILINIT@0x253; read by BTLMAIN@0x21ae, DRAWITTIP@0xa68, SELACT@0x2791. |
| `0x79e772` | battle_effect_parts | high | investigation | BTEFINIT2: the parts an effect is made of, each a branch of BTEFINIT. Set by BTEFINIT2@0x0, $2$BTEFINIT2@0x0, $1$BTEFINIT2@0x0; read by BTEFINIT@0x80, $1$BTEFINIT@0x26, $12$BTEFINIT@0x26, $2$BTEFINIT@0x26. |
| `0x7a2dc2` | battle_effect_part_starts | high | investigation | BTEFINIT2: when each begins, in milliseconds. Set by BTEFINIT2@0xf, ANIME@0x236d, $2$BTEFINIT2@0x5, $1$BTEFINIT2@0x5; read by ANIME@0xb0e, BTLMAIN@0xe756. |
| `0x7a7412` | battle_effect_lengths | high | investigation | BTEFINIT2: how long the whole takes. Set by BTEFINIT2@0x14, $2$BTEFINIT2@0x1e, $1$BTEFINIT2@0x28; read by ANIME@0x517, BTLMAIN@0xe507. |
| `0x7ada56` | stat_minimums | high | investigation | INIT2: the least each of the twelve values can be: 1 for HP, 0 for the others. Set by INIT2@0xb4; read by USEITEM@0x84, CALCREVISE@0xbc0, CALCREVISE2@0x616. |
| `0x7ada62` | stat_maximums | high | investigation | INIT2: the most: row 0 for a member without what is worn, row 1 with it. Both rows are the same in this version. Set by INIT2@0xb9; read by SELCH@0xc15, CALCREVISE@0x1e1, CALCREVISE2@0x650, USEITEM@0x380. |
| `0x7ada7a` | element_affinities | high | investigation | AFINIT: what is added to a damage in hundredths, by the target's element and the attack's: 0, -20 or 50. Set by AFINIT@0x0, RTN011@0xa0; read by CALCDAMAGE@0x16b9. |
| `0x7adacb` | race_condition_rates | high | investigation | AFINIT: how well a race resists a group of conditions, condition_resist_groups, in hundredths. Set by AFINIT@0xe1; read by ADDILL2@0x1a2, CALCILL@0x1b5. |
| `0x7adbb2` | glossary_unlocked_flags | high | investigation | SETINFO: 1 for an open entry. Set by SETINFO@0x39; read by INFOVO@0xabc, SETINFO@0xe7. |
| `0x7adf9a` | profile_unlocked_flags | high | investigation | SETINFO: 1 for an open entry. Set by SETINFO@0x131; read by INFOCH@0xa78, SETINFO@0x1df. |
| `0x7aeb68` | scjump_chain_script_ids | high | investigation | The chain asked which scene comes next, scjump_context_id its question. Slot 0 is the base game's script, slot n append n's. Every slot is asked. Set by INIT2@0x1c6, $1$AUTORUN@0x81, $2$AUTORUN@0x81, $12$AUTORUN@0x8f; read by ALLMAP@0x2ae, BTL@0x88, DEAL@0x2ee, FIELD@0x338 and 1 more script. |
| `0x7aeb88` | tumes_chain_script_ids | high | investigation | The chain that shows a tutorial's page, tutorial_id's. Set by INIT2@0x1cb, $1$AUTORUN@0x86, $2$AUTORUN@0x86, $12$AUTORUN@0x94; read by TUTORIAL@0x51b. |
| `0x7aeba8` | btaninit_chain_script_ids | high | investigation | The chain that animates a unit's attack, attack_motion_in_play's. Set by INIT2@0x239, $1$AUTORUN@0xf4, $2$AUTORUN@0xf4, $12$AUTORUN@0x102; read by ANIME@0xa8. |
| `0x7aebc8` | btefinit_chain_script_ids | high | investigation | The chain that builds a battle effect's parts, battle_effect_in_play's. Set by INIT2@0x23e, $1$AUTORUN@0xf9, $2$AUTORUN@0xf9, $12$AUTORUN@0x107; read by ANIME@0x4f4, BTLMAIN@0xe4ec. |
| `0x7aebe8` | evinit_chain_script_ids | high | investigation | The chain that gives an event picture's parts, event_cg_number's and event_cg_variant's. Set by INIT2@0x1d0, $1$AUTORUN@0x8b, $2$AUTORUN@0x8b, $12$AUTORUN@0x99; read by CGVIEWER@0x2829, INIT2@0x977, SETMEMOIR@0x457, SETPOLYGON@0x507 and 77 more scripts. |
| `0x7aec08` | csinit_chain_script_ids | high | investigation | The chain that gives a speaker's standing picture. Set by INIT2@0x1d5, $1$AUTORUN@0x90, $2$AUTORUN@0x90, $12$AUTORUN@0x9e; read by INIT2@0x8ae, READCS@0x35, SETPOLYGON@0x1c5, SC0000@0x2fdd7 and 103 more scripts. |
| `0x7aec28` | abinit_chain_script_ids | high | investigation | The chain that gives a unit's growth by level, SETABI's. Set by INIT2@0x1da, $1$AUTORUN@0x95, $2$AUTORUN@0x95, $12$AUTORUN@0xa3; read by SETABI@0x46. |
| `0x7aec48` | flinit_chain_script_ids | high | investigation | The chain that places a floor's objects, SETFLOOROBJ's. Set by INIT2@0x1df, $1$AUTORUN@0x9a, $2$AUTORUN@0x9a, $12$AUTORUN@0xa8; read by SETFLOOROBJ@0x46. |
| `0x7aec68` | coinit_chain_script_ids | high | investigation | The chain that gives the leader's sprites, SETMAPTEX's. Set by INIT2@0x1e4, $1$AUTORUN@0x9f, $2$AUTORUN@0x9f, $12$AUTORUN@0xad; read by SETMAPTEX@0xba. |
| `0x7aec88` | siinit_chain_script_ids | high | investigation | The chain that gives a town's sites, SETSITE's. Set by INIT2@0x1e9, $1$AUTORUN@0xa4, $2$AUTORUN@0xa4, $12$AUTORUN@0xb2; read by SETSITE@0xae. |
| `0x7aeca8` | shinit_chain_script_ids | high | investigation | The chain that gives a shop's wares, SETSALE's. Every slot is asked. Set by INIT2@0x1ee, $1$AUTORUN@0xa9, $2$AUTORUN@0xa9, $12$AUTORUN@0xb7; read by SETSALE@0xeb. |
| `0x7aecc8` | duinit_chain_script_ids | high | investigation | The chain that sets up a fixed battle, fixed_battle_id's. Every slot is asked. Set by INIT2@0x1f3, $1$AUTORUN@0xae, $2$AUTORUN@0xae, $12$AUTORUN@0xbc; read by BTL@0x15f. |
| `0x7aece8` | fsinit_chain_script_ids | high | investigation | The chain that gives a battle's own party, SETGUEST's. Set by INIT2@0x1f8, $1$AUTORUN@0xb3, $2$AUTORUN@0xb3, $12$AUTORUN@0xc1; read by SETGUEST@0x57. |
| `0x7aed08` | esinit_chain_script_ids | high | investigation | The chain that gives an enemy formation, SETPARTY's. Set by INIT2@0x1fd, $1$AUTORUN@0xb8, $2$AUTORUN@0xb8, $12$AUTORUN@0xc6; read by SETPARTY@0x75. |
| `0x7aed28` | bfinit_chain_script_ids | high | investigation | The chain that gives a battle's background, SETBF's. Set by INIT2@0x202, $1$AUTORUN@0xbd, $2$AUTORUN@0xbd, $12$AUTORUN@0xcb; read by SETBF@0x57. |
| `0x7aed48` | eninit_chain_script_ids | high | investigation | The chain that gives an encounter group, SETENC's. Set by INIT2@0x207, $1$AUTORUN@0xc2, $2$AUTORUN@0xc2, $12$AUTORUN@0xd0; read by SETENC@0x57. |
| `0x7aed68` | loinit_chain_script_ids | high | investigation | The chain that gives a unit's own rules of automatic battle, SETLOGIC's. Set by INIT2@0x20c, $1$AUTORUN@0xc7, $2$AUTORUN@0xc7, $12$AUTORUN@0xd5; read by SETLOGIC@0x3e. |
| `0x7aed88` | sainit_chain_script_ids | high | investigation | The chain that gives what an enemy says and does in a battle, battle_talk_in_play's. Set by INIT2@0x211, $1$AUTORUN@0xcc, $2$AUTORUN@0xcc, $12$AUTORUN@0xda; read by BTLMAIN@0xc419. |
| `0x7aeda8` | slinit_chain_script_ids | high | investigation | The chain that gives a sliding puzzle, SETSLAB's. Every slot is asked. Set by INIT2@0x216, $1$AUTORUN@0xd1, $2$AUTORUN@0xd1, $12$AUTORUN@0xdf; read by SETSLAB@0x69. |
| `0x7aedc8` | rlinit_chain_script_ids | high | investigation | The chain that gives a drum puzzle, SETREEL's. Every slot is asked. Set by INIT2@0x21b, $1$AUTORUN@0xd6, $2$AUTORUN@0xd6, $12$AUTORUN@0xe4; read by SETREEL@0x78. |
| `0x7aede8` | huinit_chain_script_ids | high | investigation | The chain that gives a hunting ground, SETHUNT's. Every slot is asked. Set by INIT2@0x220, $1$AUTORUN@0xdb, $2$AUTORUN@0xdb, $12$AUTORUN@0xe9; read by SETHUNT@0x85. |
| `0x7aee08` | fiinit_chain_script_ids | high | investigation | The chain that gives a fishing ground, SETFISH's. Every slot is asked. Set by INIT2@0x225, $1$AUTORUN@0xe0, $2$AUTORUN@0xe0, $12$AUTORUN@0xee; read by SETFISH@0x69. |
| `0x7aee28` | mninit_chain_script_ids | high | investigation | The chain that gives a mine, SETMINE's. Every slot is asked. Set by INIT2@0x22a, $1$AUTORUN@0xe5, $2$AUTORUN@0xe5, $12$AUTORUN@0xf3; read by SETMINE@0x7d. |
| `0x7aee48` | sginit_chain_script_ids | high | investigation | The chain that gives a sorting game, SORTGAME's. Set by INIT2@0x22f, $1$AUTORUN@0xea, $2$AUTORUN@0xea, $12$AUTORUN@0xf8; read by SORTGAME@0x7b. |
| `0x7aee68` | mginit_chain_script_ids | high | investigation | The chain that gives a gathering game, MOWGAME's. Set by INIT2@0x234, MOWGAME@0x70, $1$AUTORUN@0xef, $2$AUTORUN@0xef and 1 more script; read by MOWGAME@0x62. |
| `0x7aee88` | btlend_chain_script_ids | high | investigation | The chain run after every battle, before SCJUMP is asked. Set by INIT2@0x243, $1$AUTORUN@0xfe, $2$AUTORUN@0xfe; read by BTL@0x2aa. |
| `0x6` | — | low | auto-shape | array |
| `0xa` | — | low | auto-shape | array |
| `GS 0x3e8` | — | low | auto-shape | array |
| `0x3ee` | — | low | auto-shape | array |
| `GS 0x7d0` | — | low | auto-shape | array |
| `0x7d6` | — | low | auto-shape | array |
| `GS 0xbc3` | — | low | auto-shape | array |
| `GS 0xca0` | — | low | auto-shape | array |
| `GS 0xcb4` | — | low | auto-shape | array |
| `0xfa6` | — | low | auto-shape | array |
| `0x6623` | — | low | auto-shape | array |
| `0x6626` | — | low | auto-shape | array |
| `0x6628` | — | low | auto-shape | array |
| `0x662a` | — | low | auto-shape | array |
| `0x662e` | — | low | auto-shape | array |
| `0x6681` | — | low | auto-shape | array |
| `0x6695` | — | low | auto-shape | array |
| `0x66a9` | — | low | auto-shape | array |
| `0x66bd` | — | low | auto-shape | array |
| `0x66d1` | — | low | auto-shape | array |
| `0x66e5` | — | low | auto-shape | array |
| `0x66f9` | — | low | auto-shape | array |
| `0x76ad` | — | low | auto-shape | array |
| `0x76c1` | — | low | auto-shape | array |
| `0x76d5` | — | low | auto-shape | array |
| `0x76e9` | — | low | auto-shape | array |
| `0x770a` | — | low | auto-shape | array |
| `GS 0xde5e` | — | low | auto-shape | array |
| `0x11355` | — | low | auto-shape | array |
| `0x113e0` | — | low | auto-shape | array |
| `0x113e6` | — | low | auto-shape | array |
| `0x73a84` | — | low | auto-shape | array |
| `0x17a34c` | — | low | auto-shape | array |
| `0x17de52` | — | low | auto-shape | array |
| `0x17e68f` | — | low | auto-shape | array |
| `0x17e76e` | — | low | auto-shape | array |
| `0x17e782` | — | low | auto-shape | array |
| `0x17e7ed` | — | low | auto-shape | array |
| `0x17e999` | — | low | auto-shape | array |
| `0x17e9ae` | — | low | auto-shape | array |
| `0x17ea76` | — | low | auto-shape | array |
| `0x19e93c` | — | low | auto-shape | array |
| `0x19f5e9` | — | low | auto-shape | array |
| `0x19f934` | — | low | auto-shape | array |
| `0x1a01ef` | — | low | auto-shape | array |
| `0x1a01f9` | — | low | auto-shape | array |
| `0x1a0203` | — | low | auto-shape | array |
| `0x1a020f` | — | low | auto-shape | array |
| `0x1a0216` | — | low | auto-shape | array |
| `0x1a021d` | — | low | auto-shape | array |
| `0x1c96a3` | — | low | auto-shape | array |
| `0x1c96b7` | — | low | auto-shape | array |
| `0x1cca16` | — | low | auto-shape | array |
| `0x1cca7f` | — | low | auto-shape | array |
| `0x1cca99` | — | low | auto-shape | array |
| `0x1ccab3` | — | low | auto-shape | array |
| `0x1ccacd` | — | low | auto-shape | array |
| `0x1ccae7` | — | low | auto-shape | array |
| `0x1cf09d` | — | low | auto-shape | array |
| `0x1cf101` | — | low | auto-shape | array |
| `0x1cf165` | — | low | auto-shape | array |
| `0x1cf54d` | — | low | auto-shape | array |
| `0x1cf581` | — | low | auto-shape | array |
| `0x1d1c92` | — | low | auto-shape | array |
| `0x1d1cfd` | — | low | auto-shape | array |
| `0x1d1d2f` | — | low | auto-shape | array |
| `0x1d1d61` | — | low | auto-shape | array |
| `0x1d1e34` | — | low | auto-shape | array |
| `0x214838` | — | low | auto-shape | array |
| `0x219bd6` | — | low | auto-shape | array |
| `0x219c9e` | — | low | auto-shape | array |
| `0x219d66` | — | low | auto-shape | array |
| `0x219e2e` | — | low | auto-shape | array |
| `0x21a216` | — | low | auto-shape | array |
| `0x21adce` | — | low | auto-shape | array |
| `0x21b1b6` | — | low | auto-shape | array |
| `0x21b986` | — | low | auto-shape | array |
| `0x21cd0e` | — | low | auto-shape | array |
| `0x21d0f6` | — | low | auto-shape | array |
| `0x21d4de` | — | low | auto-shape | array |
| `0x21d8c6` | — | low | auto-shape | array |
| `0x21dcae` | — | low | auto-shape | array |
| `0x280b1a` | — | low | auto-shape | array |
| `0x2ffd5d` | — | low | auto-shape | array |
| `0x30167b` | — | low | auto-shape | array |
| `0x301685` | — | low | auto-shape | array |
| `0x30188d` | — | low | auto-shape | array |
| `0x301e4b` | — | low | auto-shape | array |
| `0x3020c3` | — | low | auto-shape | array |
| `0x3020cd` | — | low | auto-shape | array |
| `0x3020d7` | — | low | auto-shape | array |
| `0x3020e1` | — | low | auto-shape | array |
| `0x30218c` | — | low | auto-shape | array |
| `0x302193` | — | low | auto-shape | array |
| `0x3021a9` | — | low | auto-shape | array |
| `0x3021bd` | — | low | auto-shape | array |
| `0x3021d1` | — | low | auto-shape | array |
| `0x3021e5` | — | low | auto-shape | array |
| `0x3022a5` | — | low | auto-shape | array |
| `0x3022b8` | — | low | auto-shape | array |
| `0x3022bd` | — | low | auto-shape | array |
| `0x3022c7` | — | low | auto-shape | array |
| `0x3022ff` | — | low | auto-shape | array |
| `0x302342` | — | low | auto-shape | array |
| `0x30236b` | — | low | auto-shape | array |
| `0x3023e3` | — | low | auto-shape | array |
| `0x3023e9` | — | low | auto-shape | array |
| `0x3023f6` | — | low | auto-shape | array |
| `0x302426` | — | low | auto-shape | array |
| `0x302486` | — | low | auto-shape | array |
| `0x3024b8` | — | low | auto-shape | array |
| `0x3024f1` | — | low | auto-shape | array |
| `0x302523` | — | low | auto-shape | array |
| `0x302557` | — | low | auto-shape | array |
| `0x30256b` | — | low | auto-shape | array |
| `0x30256f` | — | low | auto-shape | array |
| `0x302704` | — | low | auto-shape | array |
| `0x302bd9` | — | low | auto-shape | array |
| `0x472acb` | — | low | auto-shape | array |
| `0x472ad5` | — | low | auto-shape | array |
| `0x472adf` | — | low | auto-shape | array |
| `0x472ae4` | — | low | auto-shape | array |
| `0x472ae9` | — | low | auto-shape | array |
| `0x472b0c` | — | low | auto-shape | array |
| `0x472b25` | — | low | auto-shape | array |
| `0x472b2a` | — | low | auto-shape | array |
| `0x472c01` | — | low | auto-shape | array |
| `0x472d91` | — | low | auto-shape | array |
| `0x6c5d1b` | — | low | auto-shape | array |
| `0x6c5d2f` | — | low | auto-shape | array |
| `0x6c5d43` | — | low | auto-shape | array |
| `0x6c5d7f` | — | low | auto-shape | array |
| `0x6c6a4f` | — | low | auto-shape | array |
| `0x6c6a63` | — | low | auto-shape | array |
| `0x6c6a77` | — | low | auto-shape | array |
| `0x6c6ab3` | — | low | auto-shape | array |
| `0x6c6c7f` | — | low | auto-shape | array |
| `0x6c6c93` | — | low | auto-shape | array |
| `0x6c6ca7` | — | low | auto-shape | array |
| `0x6c6cbb` | — | low | auto-shape | array |
| `0x6c6ccf` | — | low | auto-shape | array |
| `0x6d0923` | — | low | auto-shape | array |
| `0x7769df` | — | low | auto-shape | array |
| `0x79d30f` | — | low | auto-shape | array |
| `0x79e444` | — | low | auto-shape | array |
| `0x79e446` | — | low | auto-shape | array |
| `0x79e44a` | — | low | auto-shape | array |
| `0x79e44c` | — | low | auto-shape | array |
| `0x79e451` | — | low | auto-shape | array |
| `0x79e519` | — | low | auto-shape | array |
| `0x79e5e1` | — | low | auto-shape | array |
| `0x79e6a9` | — | low | auto-shape | array |
| `0x7a7be2` | — | low | auto-shape | array |
| `0x7a83b2` | — | low | auto-shape | array |
| `0x7a8b82` | — | low | auto-shape | array |
| `0x7a9352` | — | low | auto-shape | array |
| `0x7a9b22` | — | low | auto-shape | array |
| `0x7aa2f2` | — | low | auto-shape | array |
| `0x7aaac2` | — | low | auto-shape | array |
| `0x7ab292` | — | low | auto-shape | array |
| `0x7aba62` | — | low | auto-shape | array |
| `0x7ac232` | — | low | auto-shape | array |
| `0x7aca02` | — | low | auto-shape | array |
| `0x7ad1d2` | — | low | auto-shape | array |
| `0x7ad9a2` | — | low | auto-shape | array |
| `0x7ad9ab` | — | low | auto-shape | array |
| `0x7ad9b4` | — | low | auto-shape | array |
| `0x7ad9bd` | — | low | auto-shape | array |
| `0x7ad9c6` | — | low | auto-shape | array |
| `0x7ad9cf` | — | low | auto-shape | array |
| `0x7ad9d8` | — | low | auto-shape | array |
| `0x7ad9e1` | — | low | auto-shape | array |
| `0x7ad9ea` | — | low | auto-shape | array |
| `0x7ad9f3` | — | low | auto-shape | array |
| `0x7ad9fc` | — | low | auto-shape | array |
| `0x7ada05` | — | low | auto-shape | array |
| `0x7ada0e` | — | low | auto-shape | array |
| `0x7ada17` | — | low | auto-shape | array |
| `0x7ada20` | — | low | auto-shape | array |
| `0x7ada29` | — | low | auto-shape | array |
| `0x7ada32` | — | low | auto-shape | array |
| `0x7adb57` | — | low | auto-shape | array |
| `0x7adb7f` | — | low | auto-shape | array |
| `0x7adba7` | — | low | auto-shape | array |
| `0x7ae385` | — | low | auto-shape | array |
| `0x7ae38b` | — | low | auto-shape | array |
| `0x7aeb5c` | — | low | auto-shape | array |
| `0x7aeea8` | — | low | auto-shape | array |
| `0x7aeed0` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | What SYSTEM5 runs next, once a pass of its loop. Any other number stops the game with 不正な実行モード. Set by ALLMAP@0x18bb, BTL@0x372, DEAL@0x327, EXTRA@0x35f and 401 more scripts; read by ADDILL2@0x52, ALLMAP@0x266, BTL@0x40, BUNKI@0x7 and 523 more scripts. Values: 1 A scene: current_scene_id's script, 2 The novel page (NOVEL), 3 The world map (ALLMAP), 4 The field (FIELD), 5 A battle (BTL), 6 A town (TOWN), 7 A shop's front (DEAL), 8 A minigame of EXTRA, 9 A minigame of EXTRA2. |
| `0x1` | system_next_mode | high | investigation | The mode that follows the scene in play, 0 for none: SYSTEM5 copies it into system_mode when the scene ends. Set by ALLMAP@0x18c0, BTL@0xb2, DEAL@0x310, EXTRA@0x369 and 361 more scripts; read by BTL@0xc9, SYSTEM5@0x358. |
| `0x2` | system_base_mode | high | investigation | The mode a scene, a battle or a minigame was entered from. Set by ALLMAP@0x274, BTL@0x4e, DEAL@0x2b4, EXTRA@0x364 and 362 more scripts; read by EXTRA@0x35f, EXTRA2@0x290, TOWN@0x202. |
| `0x3` | special_encounter_in_play | med | investigation | 0 for what the player goes to, 4 for a battle a map object or a symbol starts. Set by ALLMAP@0x18c5, BTL@0x3df, DEAL@0x331, EXTRA@0x36e and 361 more scripts; read by BTL@0x3b2. |
| `0x3aa4` | current_scene_script_id | high | investigation | The script of the scene in play, scene_script_ids of current_scene_id. 145 stands in for a scene without one. Set by SYSTEM5@0x38e, TITLE@0xafe, SC0000@0xa7a; read by NOVEL@0x243, SYSTEM5@0x393, TITLE@0xb01. |
| `0x6624` | adv_face_shown | med | investigation | The face in the message window, -1 for none. Set by GAMECLEAR@0x5dc, NOVEL@0x1c0, SYSTEM5@0x4ee, SC0000@0x734 and 135 more scripts; read by BUNKI@0x110e, CALLBACK_LOAD@0x6a3, CALLBACK_SETTING@0x440, CONFIG@0x71e and 189 more scripts. |
| `0x662c` | current_scene_id | high | investigation | The scene in play, SCINIT's row. Set by BTL@0x37e, GAMESTART@0x18ea, SCJUMP@0x78, SYSTEM5@0x346 and 111 more scripts; read by ALLMAP@0x3ffd, NOVEL@0x3cb, SYSTEM5@0x387, TOWN@0x32d8 and 207 more scripts. |
| `0x662d` | scjump_context_id | high | investigation | Where SCJUMP is asked for a scene. Set by ALLMAP@0x261, BTL@0x3b, DEAL@0x2a1, FIELD@0x2eb and 109 more scripts; read by SCJUMP@0x0, SETADVFLAG@0xa, SYSTEM5@0x574, $1$SCJUMP@0x0 and 2 more scripts. Values: 1 Before the world map opens, 2 On entering an area, 3 The scenes offered in a town: fills town_site_scenes, 4 On entering a site of a town: fills scene_queue, 5 Before a battle of an encounter, 6 After it. |
| `0x7702` | adv_background_voice_speaker | high | investigation | Who speaks behind the page. Set by NOVEL@0x270, SYSTEM5@0x5d2, SC0000@0x7e4, SC0010@0x7e4 and 101 more scripts; read by CONFIG1@0x3f8d, CONFIG2@0xf22, INIT2@0xa28, INITREGSOUND@0x6b and 3 more scripts. |
| `0x7703` | adv_background_voice_clip | high | investigation | The voice that repeats there. Set by NOVEL@0x275, SYSTEM5@0x5d7, SC0000@0x7e9, SC0010@0x7e9 and 101 more scripts; read by CONFIG@0x685, CONFIG1@0x2572, CONFIG2@0xf1b, CONFIGCV@0x6 and 192 more scripts. |
| `0xec42` | event_cg_number | high | investigation | The event picture on the page, 0 for none. Set by CGVIEWER@0xcf6, NOVEL@0x173, SETMEMOIR@0x97, SETPOLYGON@0xd3 and 109 more scripts; read by CGVIEWER@0xdd1, EVINIT@0x0, INIT2@0x466, SETMEMOIR@0x172 and 81 more scripts. |
| `0xec43` | event_cg_variant | high | investigation | Which of its variants, from 1. Set by CGVIEWER@0xd14, NOVEL@0x178, SETMEMOIR@0xb5, SETPOLYGON@0xdf and 109 more scripts; read by CGVIEWER@0xd19, EVINIT@0x7, SETMEMOIR@0xba, SETPOLYGON@0xc2 and 80 more scripts. |
| `0xec44` | cg_pass | med | investigation | Which of the variant's sets of parts EVINIT is asked for. Set by CGVIEWER@0xe0c, SETMEMOIR@0x1a6, SETPOLYGON@0xeb, SC0000@0x113a and 76 more scripts; read by ALLMAP@0x4187, CGVIEWER@0xe14, INIT2@0x9b1, SAVE@0x105b and 79 more scripts. |
| `0x1136f` | current_degree | high | investigation | The difficulty. An enemy grows by a twentieth more from 2 up, and some enemies come only then. Set by GAMESTART@0x5fe, INIT@0x0; read by ALLMAP@0x42fc, BTLMAIN@0x3a51, DRAWLABTIP@0xe31, GAMESTART@0x161e and 45 more scripts. |
| `0x11400` | message_window_colour | high | investigation | Option: the window's colour, 0xRRGGBB. Set by CALLBACK_LOAD@0x11f, CONFIG1@0x2929, INITCONFIG2@0x10, LOADCONFIG@0x47; read by BUNKI@0xda1, CALLBACK_LOAD@0x336, CALLBACK_SETTING@0xd3, CONFIG@0x2ff and 196 more scripts. |
| `0x11405` | message_window_alpha | high | investigation | Option: how solid the window is, 0 to 255, in a talk. Set by CONFIG1@0x28e9, INITCONFIG2@0x20, LOADCONFIG@0x4d; read by BUNKI@0x1370, CALLBACK_LOAD@0x8d1, CALLBACK_SETTING@0x6a2, CONFIG@0x1215 and 196 more scripts. |
| `0x11406` | message_window_alpha_cg | high | investigation | Option: how solid it is before an event picture. Set by CONFIG1@0x2902, INITCONFIG2@0x25, LOADCONFIG@0x50; read by BUNKI@0x13a2, CALLBACK_LOAD@0x903, CALLBACK_SETTING@0x6d4, CONFIG@0x1247 and 194 more scripts. |
| `0x11407` | novel_background_alpha | high | investigation | Option: how dark the novel page's ground is. Set by CONFIG1@0x298f, INITCONFIG2@0x30, LOADCONFIG@0x53; read by BUNKI@0x13b8, CALLBACK_LOAD@0x919, CALLBACK_SETTING@0x6ea, CONFIG@0x125d and 194 more scripts. |
| `0x11408` | speaker_full_name_option | high | investigation | Option: which of a speaker's four names the page shows. Set by CONFIG1@0x2246, INITCONFIG2@0x38, LOADCONFIG@0x56; read by CONFIG@0xb23, CONFIG1@0x1cd3, HISTORY@0x18c3, INITCONFIG2@0x3d and 102 more scripts. |
| `0x1140c` | pad_layout | high | investigation | Option: which of three maps of the pad's buttons is in use. Set by CONFIGJOY@0xe7d, INITCONFIG@0x22, LOADCONFIG@0x71; read by ALLMAP@0x2cc6, CGMODE@0x132e, CGVIEWER@0x1c3e, CONFIG@0x59a and 42 more scripts. |
| `0x1140d` | maze_frame_rate | high | investigation | Option 迷宮ＦＰＳ: 60 or 30 frames of the field in a second. Set by CHECKCONFIG@0xae, CONFIG1@0x2075, INITCONFIG1@0x0, LOADCONFIG@0x17; read by CHECKCONFIG@0x92, CONFIG1@0x1b84, DRAWWALK@0x1c4, FIELD@0x12ab and 3 more scripts. |
| `0x11bfc` | field_mode | high | investigation | What FIELD does next. Set by ALLMAP@0x51f, FIELD@0xb51, TOWN@0x587; read by ALLMAP@0x253, DRAWCH@0xf8, FIELD@0x1dc, OBJACT@0x134 and 69 more scripts. |
| `0x11bfd` | field_current_map | high | investigation | The map the leader is on, a row of map. Set by FIELD@0x1ea, TOWN@0x27d; read by BTLEND@0x5, DRAWCH@0x132, DRAWFIELD@0x1aa, DRAWFRAME@0x5bb and 454 more scripts. |
| `0x11bfe` | field_destination_map | high | investigation | The map a passage or a script sends the leader to. Set by ALLMAP@0x18d1, TOWN@0x1ae9, MPEV011@0xb0, MPEV012@0xa2 and 302 more scripts; read by ALLMAP@0x18d6, FIELD@0x1ea, TOWN@0x1aee, MPEV011@0xb5 and 303 more scripts. |
| `0x11bff` | field_previous_map | high | investigation | The map the leader came from. Set by FIELD@0x115; read by FIELD@0x2ab. |
| `0x11c00` | field_x | high | investigation | The leader's x on the map. Set by DRAWJUMP@0x274, DRAWWALK@0x350, FIELD@0x1f4, MOVESKIN@0x2e9; read by DRAWCH@0xce, DRAWFIELD@0x11cf, DRAWJUMP@0x1e, DRAWWALK@0x60 and 281 more scripts. |
| `0x11c01` | field_destination_x | high | investigation | The x on field_destination_map. Set by ALLMAP@0x1911, FIELD@0x34aa, OBJACT@0x1ebd, TOWN@0x1b29 and 306 more scripts; read by DRAWJUMP@0x28, DRAWWALK@0x6a, FIELD@0x1f4. |
| `0x11c02` | field_y | high | investigation | The leader's y. Set by DRAWJUMP@0x297, DRAWWALK@0x373, FIELD@0x1f9, MOVESKIN@0x2f0; read by DRAWCH@0xdc, DRAWFIELD@0x4f8, DRAWJUMP@0x23, DRAWWALK@0x65 and 281 more scripts. |
| `0x11c03` | field_destination_y | high | investigation | The y there. Set by ALLMAP@0x1926, FIELD@0x34af, OBJACT@0x1ec2, TOWN@0x1b3e and 306 more scripts; read by DRAWJUMP@0x2f, DRAWWALK@0x71, FIELD@0x1f9. |
| `0x11c04` | field_facing | high | investigation | Where the leader looks, 0 to 7. Set by DRAWCH@0x68, DRAWJUMP@0x60, DRAWWALK@0x94, FIELD@0x1fe; read by DRAWCH@0x93, DRAWJUMP@0x1a2, DRAWWALK@0x3d5, FIELD@0x2604 and 266 more scripts. |
| `0x11c05` | field_destination_facing | high | investigation | Where the leader looks there. Set by ALLMAP@0x1934, FIELD@0x34b4, INIT2@0x4eb, MENU@0x1884 and 308 more scripts; read by DRAWCH@0x68, FIELD@0x1fe. |
| `0x11c06` | field_land_kind | high | investigation | The ground under the leader, a row of land. Set by DRAWCH@0x63, FIELD@0x20a, MPEV056@0xad, MPEV076@0x165 and 5 more scripts; read by DRAWCH@0x3, DRAWJUMP@0x16c, DRAWWALK@0x195, FIELD@0xce3 and 156 more scripts. |
| `0x11c07` | field_previous_land_kind | high | investigation | The ground of the step before. Set by INIT2@0x4f0, MENU@0x1889, MPEV011@0x24f, MPEV013@0x227 and 158 more scripts; read by DRAWCH@0x3. |
| `0x11c0b` | field_event_last_run | med | investigation | The map event that ran last, so that one which starts by touch does not start again at once. Set by FIELD@0x214; read by FIELD@0x1809, SC4200@0x29e8b. |
| `0x11c0c` | field_event_requested | high | investigation | The map event FIELD runs next, 0 for none. An object or a map script asks for one here. Set by FIELD@0x2c7, OBJACT@0x13f4, MP018@0x1512, MP026@0x16a0 and 76 more scripts; read by FIELD@0xa44. |
| `0x11c16` | field_leader_shadow_alpha | med | investigation | How dark the leader's shadow is. Set by SETMAPDATA@0xaf; read by DRAWCH@0x303, DRAWJUMP@0x6f1, DRAWWALK@0x769, FIELD@0x470f and 2 more scripts. |
| `0x11c19` | map_music_variant | high | investigation | Which of map_bgm's two columns plays. Set by FIELD@0x129, MP051@0x573, MP052@0xfc9, MP053@0x7a8 and 14 more scripts; read by FIELD@0x8e9, MP051@0x57a, MP052@0xfd0, MP053@0x7af and 14 more scripts. |
| `0xa9b68` | field_current_floor | high | investigation | The floor of the map in play, map_floors. Set by DRAWLABTIP@0x5, FIELD@0x1ef, INFOIT@0xa2b, TOWN@0x278; read by DRAWFIELD@0x24d, DRAWFRAME@0x2f9, DRAWLABTIP@0x0, DRAWMINIMAP@0xa and 410 more scripts. |
| `0xa9b69` | field_destination_floor | high | investigation | The floor of field_destination_map. Set by ALLMAP@0x18dd, TOWN@0x1af5, MPEV011@0xbc, MPEV012@0xae and 302 more scripts; read by ALLMAP@0x18e2, FIELD@0x1ef, TOWN@0x1afa, MPEV011@0xc1 and 303 more scripts. |
| `0xa9b6a` | field_previous_floor | high | investigation | The floor the leader came from. Set by FIELD@0x11a; read by FIELD@0x2b2. |
| `0x10b5eb` | world_map_scroll_x | high | investigation | The x of the world map the screen shows. Set by ALLMAP@0x3be, SHOWALLMAP@0x528; read by ALLMAP@0x88d, INFOFA@0xdf7, SHOWALLMAP@0x552. |
| `0x10b5ec` | world_map_scroll_y | high | investigation | The y. Set by ALLMAP@0x3cc, SHOWALLMAP@0x536; read by ALLMAP@0x89b, INFOFA@0xdfe, SHOWALLMAP@0x559. |
| `0x10b5ee` | world_area_in_play | high | investigation | The area the party is in, AMINIT's row. Set by ALLMAP@0x3aa, INITGAME@0x223, TOWN@0x1b16, MPEV011@0xdd and 309 more scripts; read by ALLMAP@0x387, MARKSITE@0x82, SCJUMP@0x853, SETTOWNTEX@0x3f and 9 more scripts. |
| `0x10b654` | town_in_play | high | investigation | The town the party is in, world_area_towns. Set by ALLMAP@0x185c, MPEV118@0x115, MPEV141@0x2b4, SC0030@0x3befd and 2 more scripts; read by ALLMAP@0x1885, MARKSITE@0x90, SCJUMP@0x1e7c, SETTOWNTEX@0x54 and 9 more scripts. |
| `0x10b6b9` | town_site_in_play | high | investigation | The place in the town the leader is at. Set by TOWN@0x24c, SC1180@0xe092f; read by DEAL@0x0, SCJUMP@0x7cb8, TOWN@0x384. |
| `0x10b6d8` | battle_phase | high | investigation | 1 once the battle in play was entered, 2 while it is fought. Set by ALLMAP@0x220, BTL@0xe, BTLMAIN@0xf0, FIELD@0xf8 and 38 more scripts; read by BTL@0x0, BTLMAIN@0x5b44, DRAWILLTIP@0xcbf, DRAWITTIP@0x252 and 8 more scripts. |
| `0x10b6d9` | fixed_battle_id | high | investigation | The battle DUINIT sets up, 0 for an encounter. Set by FIELD@0x3484, OBJACT@0x1e97, MPEV011@0x31d, MPEV021@0x47d and 94 more scripts; read by BTL@0x26, CALCBASELV@0x7c, DUINIT@0x0, SELACT@0xb8 and 2 more scripts. |
| `0x10b6da` | battle_result | high | investigation | How the battle ended. Set by BTL@0x18, BTLMAIN@0x44ed, RETRY@0x920; read by BTL@0xbb, BTLMAIN@0x907, RETRY@0xe73, SCJUMP@0x7f32 and 56 more scripts. Values: -1 Not over, 0 Won, 1 Lost, 2 Fled. |
| `0x10b6dc` | battle_map_event | high | investigation | The map event to run after it, 0 for none, -1 for an object's own. Set by FIELD@0x8c1, OBJACT@0x1e85, MPEV011@0x318, MPEV021@0x478 and 92 more scripts; read by BTL@0x275, FIELD@0x8ae. |
| `0x10b6e0` | fixed_battle_formation | high | investigation | DUINIT: the enemies, a row of ESINIT's. Set by BTL@0x138, DUINIT@0xe, FIELD@0x3406, $1$DUINIT@0xe and 1 more script; read by BTLMAIN@0x375a. |
| `0x10b6e3` | battle_background | high | investigation | The background, a row of BFINIT's. Set by BTL@0x13d, BTLMAIN@0xab72, DUINIT@0x13, FIELD@0x342c and 2 more scripts; read by BTLMAIN@0x539. |
| `0x10b6e4` | battle_bgm | high | investigation | The music. Set by BTLMAIN@0x279, DUINIT@0x18, FIELD@0x3412, $1$DUINIT@0x18 and 1 more script; read by BTLMAIN@0x27e. |
| `0x110219` | formation_chosen | high | investigation | The formation picked on the party's page. Set by GAMESTART@0xd97, INITGAME@0xe1, SELFORM@0x626; read by BTLMAIN@0x8fb9, GAMECLEAR@0x7ed, ORGANIZEFORM@0x16a6, SELFORM@0x2465 and 1 more script. |
| `0x11021a` | formation_in_force | high | investigation | The same while the members stand as it asks, else 0. Set by BTLMAIN@0x467, CALCILL@0x427, GAMESTART@0xd9a, SELACTITEM@0x1631 and 1 more script; read by BTLMAIN@0x8eec, CALCILL@0x422, CALCREVISE@0x6c3, CALCREVISE2@0x1ca and 3 more scripts. |
| `0x17deb6` | battle_message_time | high | investigation | Option: how long a battle's message stays, in milliseconds. 0 shows none. Set by CONFIG1@0x282e, INITCONFIG1@0x38, LOADCONFIG@0x2c; read by BTLMAIN@0xa332, CONFIG1@0x268d, INITCONFIG1@0x3d. |
| `0x17e71e` | adv_picture_request | med | investigation | The picture a scene is about to put into a slot. Set by CGMODE@0xf77, INIT2@0x442, MISSION@0xb02, ROOM@0x91a and 105 more scripts; read by CGMODE@0xf7c, CSINIT@0x0, INIT2@0x8de, MISSION@0xb07 and 110 more scripts. |
| `0x17e742` | adv_picture_slot_index | med | investigation | The slot of the page's pictures in work. Set by CALLBACK_LOAD@0x1bf, GAMECLEAR@0xc8f, INIT2@0x436, SC0000@0xb73 and 183 more scripts; read by CALLBACK_LOAD@0x1c7, GAMECLEAR@0xc97, INIT2@0x451, SETPOLYGON@0x8 and 184 more scripts. |
| `0x17e7a1` | text_render_mode | high | investigation | How the page's text is drawn, by text_edge_on. Set by CHECKCONFIG@0x11d, CONFIG@0xae5, CONFIG1@0x40e1, CONFIG2@0x1fe6 and 134 more scripts; read by BUNKI@0xca3, CHECKCONFIG@0x13f, CONFIG@0x5ee, CONFIG1@0x36a5 and 146 more scripts. |
| `0x17e7a2` | text_effect_offset | high | investigation | How far its edge lies off it. Set by CHECKCONFIG@0x122, CONFIG@0xaea, CONFIG1@0x40e6, CONFIG2@0x1feb and 134 more scripts; read by BUNKI@0xca6, CHECKCONFIG@0x142, CONFIG@0x5f1, CONFIG1@0x36a8 and 146 more scripts. |
| `0x17e7a3` | text_colour | high | investigation | The page's text colour, by speaker_colour_bits. Set by CHECKCONFIG@0xb5, CONFIG@0xa7d, CONFIG1@0x4079, CONFIG2@0x1f7e and 140 more scripts; read by BUNKI@0xc80, CHECKCONFIG@0x134, CONFIG@0x5cb, CONFIG1@0x3682 and 146 more scripts. |
| `0x17e7a4` | text_effect_colour | high | investigation | The colour of its edge. Set by CHECKCONFIG@0xba, CONFIG@0xa82, CONFIG1@0x407e, CONFIG2@0x1f83 and 140 more scripts; read by BUNKI@0xc83, CHECKCONFIG@0x13c, CONFIG@0x5ce, CONFIG1@0x3685 and 146 more scripts. |
| `0x17e7a5` | message_window_alpha_current | high | investigation | How solid the window is on this page. Set by BUNKI@0x1370, CALLBACK_LOAD@0x8d1, CALLBACK_SETTING@0x6a2, CONFIG@0x1215 and 192 more scripts; read by BUNKI@0xd7d, CALLBACK_LOAD@0x312, CALLBACK_SETTING@0xaf, CONFIG@0xc56 and 192 more scripts. |
| `0x17e7aa` | character_arg_id | high | investigation | The unit or speaker the script called next works on. Set by ANIME@0x3ca, BTLMAIN@0x6f0, CONFIG@0x774, CONFIG1@0x3f8d and 155 more scripts; read by ANIME@0x3cf, BTLMAIN@0x6f5, CONFIG@0x779, CONFIG1@0x3f92 and 155 more scripts. |
| `0x17e7b0` | script_argument | high | investigation | The first argument of the script called next. script_argument_2 to script_argument_4 follow it. Set by ADDITEM@0x39, ALLMAP@0x3ec, BTLMAIN@0x291, CHECKMISSION@0x383 and 458 more scripts; read by ADDITEM@0x1ee, ALLMAP@0x3f3, BTLMAIN@0x298, CONFIG@0x986 and 261 more scripts. |
| `0x17e7b1` | script_argument_2 | med | investigation | The second argument. Set by ADDITEM@0x3e, BTLMAIN@0x4c9, CHECKMISSION@0x38f, MISSION@0x14cf and 167 more scripts; read by COUNTMISRECORD@0x5, GETMISRECORD@0x5, LOOK@0x23, NOVEL@0x324 and 104 more scripts. |
| `0x17e7b2` | script_argument_3 | med | investigation | The third argument. Set by ADDITEM@0x43, BTLMAIN@0x4ce, CHECKMISSION@0x39b, MISSION@0x14db and 63 more scripts; read by COUNTMISRECORD@0xa, GETMISRECORD@0xa, LOOK@0x2a. |
| `0x17e7b3` | script_argument_4 | med | investigation | The fourth argument. Set by ADDITEM@0x48, BTLMAIN@0x4d3, OBJACT@0x19cb, RESULT@0x2942 and 1 more script; read by COUNTMISRECORD@0xf, MPEV501@0xc9e. |
| `0x17e7be` | skill_known_argument | high | investigation | The skill a script is about to look up in skill_known_levels. Set by ADDITEM@0x16f, ADDSKILL@0x46, BTLMAIN@0x38ab, CALCREVISE@0x47d and 21 more scripts; read by ADDITEM@0x174, ADDSKILL@0x4b, BTLMAIN@0x38b0, CALCREVISE@0x482 and 21 more scripts. |
| `0x17e7d4` | unit_script_argument | med | investigation | The unit ADDSKILL or COINIT works on. Set by SETMAPTEX@0x93, SC0020@0x189d0, SC0600@0x3d6f3, SC1000@0x80381 and 20 more scripts; read by ADDSKILL@0x1, COINIT@0x19. |
| `0x18d5a3` | extras_room_page | med | investigation | The page of the extras open last. Set by CGMODE@0x992 and 1 more script. |
| `0x18d7c8` | standing_body_picture | high | investigation | CSINIT: the speaker's body, in the clothes and pose asked for. Set by CSINIT@0x8f, INIT2@0x447, READCS@0x0, SETPOLYGON@0x163 and 107 more scripts; read by INIT2@0x899, READCS@0x20, SETPOLYGON@0x1b0, SC0000@0x2fdc2 and 103 more scripts. |
| `0x18d7c9` | standing_face_picture | high | investigation | CSINIT: the face to lay on it. Set by CSINIT@0x94, INIT2@0x44c, READCS@0x5, SETPOLYGON@0x168 and 107 more scripts; read by INIT2@0x8d0, READCS@0x65, SETPOLYGON@0x1e7, SC0000@0x2fdf9 and 103 more scripts. |
| `0x18d7ca` | standing_face_x | high | investigation | CSINIT: the face's x. Set by CSINIT@0xa6, $1$CSINIT@0xa6, $12$CSINIT@0xb4, $2$CSINIT@0xb4; read by INIT2@0x926, READCS@0x81, SC0000@0x2ffa0, SC0010@0x6ffb0 and 99 more scripts. |
| `0x18d7cb` | standing_face_y | high | investigation | CSINIT: the face's y. Set by CSINIT@0xab, $1$CSINIT@0xab, $12$CSINIT@0xb9, $2$CSINIT@0xb9; read by INIT2@0x926, READCS@0x81, SC0000@0x2ffa0, SC0010@0x6ffb0 and 99 more scripts. |
| `0x19f137` | cg_view_tab | high | investigation | The tab the viewer is on. Set by CGMODE@0x9c3, CGVIEWER@0x26fe; read by CGMODE@0x9d4, CGVIEWER@0x0. |
| `0x19f138` | cg_view_page | high | investigation | The thumbnail it shows. Set by CGMODE@0x9cf, CGVIEWER@0x270e; read by CGMODE@0x9d4, CGVIEWER@0x5. |
| `0x19ff9f` | bgm_track_in_play | high | investigation | The music playing, SNINIT's row. Set by ALLMAP@0x3d9, BTLMAIN@0x27e, CONFIG@0x96c, EXTRA@0x2e and 126 more scripts; read by ALLMAP@0x3de, BTLMAIN@0x283, CONFIG@0x971, EXTRA@0x33 and 126 more scripts. |
| `0x1a0130` | room_guide_id | high | investigation | Who shows the extras round, EUINIT's row. Set by ROOM@0x5; read by CGMODE@0xf4d, MMODE@0xce9, ROOM@0xbc and 1 more script. |
| `0x1a0224` | glossary_entry_id | high | investigation | The entry of the glossary shown. Set by INFOVO@0x128b; read by INFOVO@0x13f2. |
| `0x1af455` | profile_entry_id | high | investigation | The entry of the character book shown. Set by INFOCH@0x11bf; read by INFOCH@0x131b. |
| `0x1b4276` | rule_book_entry_id | high | investigation | The entry of the rules book shown. Set by INFOBA@0x1264; read by INFOBA@0x13cb. |
| `0x1ba808` | config_open_tab | high | investigation | The option page open now. Set by CONFIG@0xd5, CONFIG1@0xc7d, CONFIG2@0xbca, CONFIGJOY@0xc2a; read by CONFIG@0xea, CONFIG1@0xcf, CONFIG2@0xcc, CONFIGJOY@0x835. |
| `0x1cb60d` | current_voice_setting | high | investigation | The voice setting of the page's speaker. Set by ANIME@0x3e2, BTLMAIN@0x708, CONFIG@0x607, CONFIG1@0x36d2 and 155 more scripts; read by ANIME@0x452, BTLMAIN@0x778, CHECKCONFIG@0xcd, CONFIG@0xa95 and 157 more scripts. |
| `0x1cb60e` | current_speaker_sex | high | investigation | Their sex. Set by ANIME@0x3dd, BTLMAIN@0x703, CONFIG@0x787, CONFIG1@0x3fa0 and 155 more scripts; read by ANIME@0x421, BTLMAIN@0x747, CONFIG@0x7cb, CONFIG1@0x3fe4 and 155 more scripts. |
| `0x1cc9ab` | tutorial_id | high | investigation | The tutorial in play. Set by SETTUTORIAL@0x0; read by ALLMAP@0x749, BTLMAIN@0xf0f, DRUMPUZZLE@0x27d, FIELD@0xb72 and 16 more scripts. |
| `0x1ccb01` | gathering_group | high | investigation | The kind of place SETGATHER's tables are read for: 200 more for one to dig than for one to gather. Set by OBJACT@0x18ca; read by HARVEST@0x1f, OBJACT@0x18e4. |
| `0x1cf08f` | field_clash_radius | high | investigation | 20: how near the leader touches an enemy symbol. Set by INIT2@0x136; read by ALLMAP@0x1ad3, DRAWCH@0xa8, DRAWJUMP@0x469, DRAWWALK@0x3ea and 2 more scripts. |
| `0x1cf092` | field_camera_x | high | investigation | The x of the map the screen shows. Set by DRAWCH@0x117, DRAWJUMP@0x505, DRAWWALK@0x57d, FIELD@0x4523 and 167 more scripts; read by DRAWCH@0xd5, DRAWFIELD@0x9bb, DRAWJUMP@0x335, DRAWWALK@0x417 and 168 more scripts. |
| `0x1cf093` | field_camera_y | high | investigation | The y. Set by DRAWCH@0x11c, DRAWJUMP@0x50a, DRAWWALK@0x582, FIELD@0x4528 and 167 more scripts; read by DRAWCH@0xe3, DRAWFIELD@0x9de, DRAWJUMP@0x343, DRAWWALK@0x425 and 168 more scripts. |
| `0x1cf094` | map_script_request | high | investigation | Why a map script runs: 0 to lay the map down to play on. DRAWMINIMAP sets 1 to learn where each map's objects stand, running the map scripts itself, and 2 as it has SETMAPDATA lay the map down again. Set by DRAWMINIMAP@0xdf; read by FIELD@0x922, SETMAPDATA@0x0, MP011@0x532, MP012@0x480 and 286 more scripts. |
| `0x1cf097` | map_event_in_play | high | investigation | The event the map's own script MPEV works on. Set by FIELD@0x8bc, SC4000@0x13590, SC4050@0xd2f7, SC4060@0xd21 and 11 more scripts; read by FIELD@0x1809, MPEV011@0x0, MPEV012@0x0, MPEV013@0x0 and 298 more scripts. |
| `0x1cf09b` | object_slot_in_play | high | investigation | The object of the floor OBJACT works on. Set by FIELD@0x19c9, OBJACT@0x3f, MPEV012@0x533, MPEV013@0xd7 and 102 more scripts; read by FIELD@0x19ce, OBJACT@0x33, MPEV032@0x7ad, MPEV043@0x3cf and 26 more scripts. |
| `0x1cf09c` | object_kind_in_play | high | investigation | Its kind. Set by OBJACT@0x4f, MPEV032@0x7b8, MPEV043@0x3da, MPEV081@0x3fd and 25 more scripts; read by OBJACT@0x54, MPEV032@0x7bd, MPEV043@0x3df, MPEV081@0x402 and 25 more scripts. |
| `0x2ff72d` | town_bgm | high | investigation | SIINIT: the town's music. Set by SETSITE@0x0, SIINIT@0xe; read by TOWN@0x3a0. |
| `0x2ffbc0` | shop_in_play | high | investigation | The shop, SHINIT's number. Set by DEAL@0x15; read by SETSALE@0xc0, SHINIT@0x0, SHOP@0x1530, $1$SHINIT@0x0 and 1 more script. |
| `0x2ffbc1` | shop_keeper_character | high | investigation | Who keeps it. Set by DEAL@0x51; read by SHOP@0x41b. |
| `0x2ffbc2` | shop_keeper_picture | high | investigation | Their picture. Set by DEAL@0x45; read by SHOP@0x210e. |
| `0x2ffbcc` | shop_mode | med | investigation | Whether the page buys or sells. Set by DEAL@0x8d, SHOP@0xdfb; read by SHOP@0xb29. |
| `0x30133d` | minigame_kind | high | investigation | Which minigame. In system_mode 8: 1 the sliding puzzle, 2 the drum puzzle, 3 hunting, 4 fishing, 5 a mine. In 9: 2 the sorting game, 3 the gathering game. Set by OBJACT@0x2384, TOWN@0x1bab, MPEV013@0x157, MPEV026@0x21c and 28 more scripts; read by DRUMPUZZLE@0x7f9, EXTRA@0x1d, EXTRA2@0x1d, FISH@0xd15 and 35 more scripts. |
| `0x30133e` | minigame_id | high | investigation | Which field, ground or puzzle of it. Set by OBJACT@0x2394, TOWN@0x1bb7, MPEV013@0x15c, MPEV026@0x221 and 28 more scripts; read by DRUMPUZZLE@0x80e, FIINIT@0x0, HUINIT@0x0, HUNT@0x1787 and 8 more scripts. |
| `0x3022c3` | battle_attacker | high | investigation | The battler whose turn it is. Set by BTLMAIN@0xa77, SELACT@0x1673; read by ANIME@0xf1, BTLMAIN@0xa7f, CALCDAMAGE@0x2d, DRAWWAITLIST@0x2eb and 24 more scripts. |
| `0x302556` | battle_background_in_play | high | investigation | The background BFINIT is asked for. Set by BTLMAIN@0x539; read by BFINIT@0x0, SETBF@0x19, $1$BFINIT@0x0, $2$BFINIT@0x0. |
| `0x302573` | encounter_group | high | investigation | The group ENINIT is asked for, map_encounter_groups. Set by DRAWLABTIP@0x2a6, FIELD@0x2432; read by DRAWLABTIP@0x2ab, ENINIT@0x0, FIELD@0x333f, SETENC@0x19 and 2 more scripts. |
| `0x302768` | guest_sortie_in_play | high | investigation | The battle's own party FSINIT is asked for, 0 to fight with the roster. Set by CHECKSALLY@0x16; read by FSINIT@0x0, SETGUEST@0x19. |
| `0x302782` | enemy_formation | high | investigation | The enemies ESINIT is asked for. Set by BTLMAIN@0x375a, DRAWLABTIP@0x2e3; read by ESINIT@0x0, SETPARTY@0x37, $1$ESINIT@0x0, $2$ESINIT@0x0. |
| `0x302bdd` | routine_in_work | high | investigation | The routine RTN works on, unit_routines. Set by RTN@0x276; read by RTN@0x298. |
| `0x472aca` | battle_talk_in_play | high | investigation | What SAINIT is asked for, battler_talks. Set by BTLMAIN@0x5de; read by SAINIT@0x0, $1$SAINIT@0x0, $2$SAINIT@0x0. |
| `0x673b6f` | current_unit_id | high | investigation | The unit in work. Set by BTLMAIN@0x3ac4, CALCILL@0x4e1, INFOEN@0x14d1, SETCH@0x0 and 2 more scripts; read by BTLMAIN@0x3ae9, INFOEN@0x1684, SETCH@0xc, SETEN@0x7 and 2 more scripts. |
| `0x6a1a35` | growth_unit_id | high | investigation | The unit SETABI asks the ABINIT chain about. Set by BTLMAIN@0x924e, CALCREVISE@0x14e, RESULT@0x1396, SELACTITEM@0x17d9; read by ABINIT@0x0, SETABI@0x1b, $1$ABINIT@0x0, $2$ABINIT@0x0. |
| `0x6c5cf0` | battle_target | high | investigation | The battler an attack is counted for. Set by BTLMAIN@0x4a9e, CALCDAMAGE@0x332, RTN015@0x7e; read by BTLMAIN@0x415c, CALCDAMAGE@0x2d. |
| `0x6c5cf2` | battler_in_work | high | investigation | The battler a script works on. Set by BTLMAIN@0x4db, SELACTITEM@0x15c1; read by BTLMAIN@0x4f8, CALCBTSKABI@0x0, CALCILL@0x0, SELACTITEM@0x15c6 and 3 more scripts. |
| `0x6d4feb` | item_in_work | high | investigation | The item in work. Set by FISH@0xd84, GLANCEUNIT@0x2e29, HARVEST@0xb3, HUNT@0x1410 and 48 more scripts; read by ADDITEM@0x1, DRAWEQU@0xa9, DRAWITTIP@0x7d, INFOAR@0x1454 and 11 more scripts. |
| `0x774e85` | skill_id_in_work | high | investigation | The skill ADDSKILL gives. Set by GLANCEUNIT@0x2e9c, INFOSK@0x1324, ORGANIZESKILL@0x2a0e, SC0020@0x189d5 and 22 more scripts; read by ADDSKILL@0x1, DRAWSKTIP@0x7d, INFOSK@0x149e, ORGANIZESKILL@0x2c20 and 1 more script. |
| `0x79d6f7` | condition_in_work | high | investigation | The condition ADDILL gives. Set by BTLMAIN@0x5676, GLANCEUNIT@0x2ee3, OBJACT@0x2366, ORGANIZESKILL@0x2a18 and 5 more scripts; read by ADDILL@0x23, ADDILL2@0xb1, BTLMAIN@0x567e, CALCILL@0x19 and 3 more scripts. |
| `0x7ae382` | fellow_screen_character_id | high | investigation | The member the menu's page shows. Set by BTLMAIN@0x3744, ORGANIZE@0x837, ORGANIZEART@0x63, ORGANIZEEQU@0x66 and 3 more scripts; read by DRAWILLTIP@0xd41, DRAWITTIP@0x273, ORGANIZEART@0xa, ORGANIZEEQU@0xd and 8 more scripts. |
| `0x7ae384` | join_unit_id | high | investigation | The unit UNITECH, SETCLASS or CALCREVISE works on. Set by ADDILL2@0x47, ADDSKILL@0x80, BTLMAIN@0x9042, CALCILL@0x3c3 and 41 more scripts; read by ADDILL@0x4e, ADDILL2@0x1, BTLMAIN@0x9047, CALCILL@0x3c8 and 17 more scripts. |
| `0x7ae38a` | revise_unit_id | high | investigation | The unit CALCREVISE counts. Set by ADDSKILL@0x85, BTLMAIN@0x9047, CALCILL@0x3c8, ORGANIZEEQU@0x11ad and 8 more scripts; read by BTLMAIN@0x9156, CALCREVISE@0x0, CALCREVISE2@0x0, SELACTITEM@0x16e1. |
| `0x7aeeca` | scene_run_mode | med | investigation | 0 in the game; TITLE's debugging entries set 1 or -1, which play one scene. Set by TITLE@0xaef, SC0000@0x5df, SC0010@0x5df, SC0020@0x5df and 97 more scripts; read by ALLMAP@0x587, GAMECLEAR@0x5a6, NOVEL@0xb8, SYSTEM5@0x379 and 107 more scripts. |
| `0x7aeecf` | scene_run_backdrop | med | investigation | The picture behind a scene played from the debugging menu. Read by NOVEL@0xbf, SYSTEM5@0x3ed, SC0000@0x633, SC0010@0x633 and 98 more scripts. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3ac0` | scene_played_flags | high | investigation | The flags of the story, 0 or 1. Flag s is 1 once scene s was played in this play. 9000 + i is 1 while a key item i below 1000 is held, and numbers no scene has stand for what a choice, a map or a chapter left behind. The tables name a flag by its number + 1, because 0 there stands for none; map events alone name it as it is. Set by SETDEALFLAG@0xe, GAMESTART@0xfb4, BTLEND@0x0, ADDITEM@0x1d3 and 291 more scripts; read by SCJUMP@0x57, BTLMAIN@0x37f4, CONFIG@0x137, GAMEOVER@0x197 and 340 more scripts. |
| `0x5a00` | flag_cleared_before | high | investigation | scene_played_flags[8000]: 1 in a play begun after a cleared one. Set by GAMESTART@0xfb4; read by MPEV013@0x37b, MPEV016@0x5eb, MPEV049@0x679, MPEV052@0x771 and 12 more scripts. |
| `0x5a01` | flag_second_play_events | high | investigation | scene_played_flags[8001]: 1 with 周回イベント. Set by GAMESTART@0xfc7; read by BTLMAIN@0x37f4, SCJUMP@0x7aca, $2$SCJUMP@0x1c6. |
| `0x5a02` | flag_sealed_place | med | investigation | scene_played_flags[8002]: 1 keeps the menu's pages, the save and the options shut. Scene 4260 sets it while it lasts. Set by SC4260@0x73ba; read by BTLMAIN@0xcacf, CONFIG@0x137, GAMEOVER@0x197, HISTORY@0x12a0 and 7 more scripts. |
| `0x5a03` | flag_assist_mode | high | investigation | scene_played_flags[8003]: the easier battles a place in the game offers. Enemies' values are 75 of 100 at 1 and 50 at 2, and some of their skills stay off. Set by SC4260@0xe3ff; read by ALLMAP@0x689, BTLMAIN@0xae2, CALCDAMAGE@0x229, SAVE@0x129b and 1 more script. Values: 0 Off, 1 Three quarters of an enemy's values, 2 Half of them. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0xbb8` | chapter_title | high | investigation | The chapter's title, shown with a save. Set by INIT@0xf; read by ALLMAP@0x42a4, SAVE@0x1226. |
| `GS 0xbb9` | chapter_subtitle | high | investigation | The line under it. Set by ALLMAP@0x225, FIELD@0x248, INIT@0x14, TOWN@0x265 and 12 more scripts; read by ALLMAP@0x42ba, SAVE@0x123c. |
| `GS 0xbbc` | message_font_name | high | investigation | Option: the page's font. Set by CHECKCONFIG@0x13, CONFIG1@0x2a8a, INITCONFIG0@0x35, LOADCONFIG@0x3b; read by BUNKI@0xc94, CHECKCONFIG@0x0, CONFIG@0x5df, CONFIG1@0x2a18 and 111 more scripts. |
| `GS 0xbbd` | ruby_font_name | high | investigation | Option: the font of its readings. Set by CHECKCONFIG@0x2e, CONFIG1@0x2a6c, INITCONFIG0@0x3d, LOADCONFIG@0x3e; read by BUNKI@0xc9a, CHECKCONFIG@0x1b, CONFIG@0x5e5, CONFIG1@0x2a02 and 112 more scripts. |
| `GS 0xbbe` | parameter_font_name | high | investigation | Option: the font of values and names on the screens. Set by CHECKCONFIG@0x49, CONFIG1@0x2a3a, INITCONFIG0@0x45, LOADCONFIG@0x32; read by ALLMAP@0x27ee, BTLMAIN@0xa445, CHECKCONFIG@0x36, CONFIG1@0x29d6 and 39 more scripts. |
| `GS 0xbbf` | number_font_name | med | investigation | The font of numbers, which no option page offers. Set by CHECKCONFIG@0x7f, INITCONFIG0@0x55, LOADCONFIG@0x35; read by CHECKCONFIG@0x6c, CONFIG1@0x346d, CONFIGCV@0xf0f, INITCONFIG0@0x5a. |
| `GS 0xbc0` | description_font_name | high | investigation | Option: the font of explanations. Set by CHECKCONFIG@0x64, CONFIG1@0x2a53, INITCONFIG0@0x4d, LOADCONFIG@0x38; read by ALLMAP@0x27ff, BUNKI@0x47, CGMODE@0xf92, CHECKCONFIG@0x51 and 24 more scripts. |
| `GS 0xbc2` | speaker_name_plate | high | investigation | The name in the message window. Set by CONFIG@0xb54, CONFIG1@0x11c7, SELFONT@0x911, SC0000@0x315c5 and 101 more scripts; read by CONFIG@0xbac, CONFIG1@0x11d9, SELFONT@0xc4, SC0000@0x3161d and 101 more scripts. |
| `GS 0x348d` | replay_titles | high | investigation | SPINIT: the entry's title. Set by SPINIT@0xf, $2$SPINIT@0xa. |
| `GS 0x361d` | music_titles | high | investigation | MUINIT: its title. Nothing reads it. Set by MUINIT@0x14. |
| `GS 0x37cb` | glossary_titles | high | investigation | VIINIT: its title. Set by VIINIT@0xf, $2$VIINIT@0x5, $1$VIINIT@0x5; read by INFOVO@0x7fc, SETINFO@0x5b. |
| `GS 0x3bb3` | glossary_lines | high | investigation | VIINIT: its text. Set by VIINIT@0x1e, $2$VIINIT@0x14, $1$VIINIT@0x14; read by INFOVO@0x14ba. |
| `GS 0x4b53` | profile_names | high | investigation | CIINIT: the name. Set by CIINIT@0x19; read by INFOCH@0x763, SETINFO@0x153. |
| `GS 0x4f3b` | profile_lines | high | investigation | CIINIT: the text. Set by CIINIT@0x32; read by INFOCH@0x1452. |
| `GS 0x5edb` | rule_book_titles | high | investigation | BIINIT: its title. Set by BIINIT@0xf; read by INFOBA@0x7fc. |
| `GS 0x62c3` | rule_book_lines | high | investigation | BIINIT: its text. Set by BIINIT@0x1e; read by INFOBA@0x14f4. |
| `GS 0x7263` | objective_names | high | investigation | FAINIT: its line. Set by FAINIT@0x5, $1$FAINIT@0x5, $2$FAINIT@0x5; read by INFOFA@0xa01, SETFATE@0x1d. |
| `GS 0x764b` | option_item_names | high | investigation | OPINIT1: its name. Set by OPINIT1@0xa; read by CONFIG1@0x3379, CONFIGCV@0xee4. |
| `GS 0x85eb` | option_item_descriptions | high | investigation | OPINIT1: its two lines of help. Set by OPINIT1@0x14; read by CONFIG1@0x3b1c, CONFIGCV@0x11d2. |
| `GS 0xa52b` | new_game_option_names | high | investigation | GSINIT: the choice's name. Set by GSINIT@0x0; read by GAMESTART@0x1316. |
| `GS 0xa553` | new_game_option_choice_lines | high | investigation | GSINIT: the line for each of its two answers. Set by GSINIT@0xa; read by GAMESTART@0x17df. |
| `GS 0xa5a3` | speaker_full_names | high | investigation | CNINIT: the whole name. Set by CNINIT@0x0, $1$CNINIT@0x0, $2$CNINIT@0x0; read by CONFIG@0xb4d, HISTORY@0x18e6, SC0000@0x315be, SC0010@0x70ecf and 100 more scripts. |
| `GS 0xa98b` | speaker_name_forms | high | investigation | CNINIT: the name before it is known and in its shorter forms, by speaker_full_name_option. Set by CNINIT@0x5, $1$CNINIT@0x5, $2$CNINIT@0x5; read by CGMODE@0x1379, CONFIG@0xb8d, HISTORY@0x1911, INFO@0xb7d and 106 more scripts. |
| `GS 0xc0fb` | voice_setting_labels | high | investigation | CVINIT: the names on the page. Set by CVINIT@0xf, $1$CVINIT@0xf, $2$CVINIT@0xf; read by CONFIG2@0x16d3, CONFIGCV@0xcb4. |
| `GS 0xccb3` | voice_setting_descriptions | high | investigation | CVINIT: a line of help, which three have. Set by CVINIT@0x28; read by CONFIG2@0x1c28. |
| `GS 0xd09d` | object_category_names | high | investigation | OBINIT: its name. Set by OBINIT@0x0. |
| `GS 0xd101` | floor_names | high | investigation | MPINIT: the floor's name. Set by MPINIT@0x0, $1$MPINIT@0x0, $2$MPINIT@0x0. |
| `GS 0xd4e9` | map_names | high | investigation | MPINIT: the map's name, which only the makers saw. Set by MPINIT@0xa, $1$MPINIT@0xa, $2$MPINIT@0xa. |
| `GS 0xd8d1` | mission_page_lines | high | investigation | MIINIT: what they say. Set by MIINIT@0x5; read by MISSION@0xc3b. |
| `GS 0xd8ef` | mission_lines | high | investigation | MIINIT: its text. Set by MIINIT@0xd2; read by MISSION@0x134b. |
| `GS 0xda1b` | world_area_names | high | investigation | AMINIT: its name. Set by AMINIT@0x0, $2$AMINIT@0x0, $1$AMINIT@0x0; read by ALLMAP@0x3985, FIELD@0x241, INFOIT@0x2a58, TOWN@0x25e. |
| `GS 0xda7f` | world_area_lines | high | investigation | AMINIT: its three lines. Set by AMINIT@0x19, $1$AMINIT@0x2d, $2$AMINIT@0x3c; read by ALLMAP@0x2f46. |
| `GS 0xdbab` | town_site_names | high | investigation | SIINIT: its name. Set by SIINIT@0x22; read by DEAL@0x16c, TOWN@0x2e2d. |
| `GS 0xde68` | target_logic_names | high | investigation | GAINIT: the rule as the page shows it. Set by GAINIT@0x0, $2$GAINIT@0x0, $1$GAINIT@0x0; read by ORGANIZERTN@0x1ec0, SELLOGIC@0x1248. |
| `GS 0xe250` | battle_talk_lines | high | investigation | SAINIT: its lines. Set by SAINIT@0x1a, BTLMAIN@0xc3d3, $1$SAINIT@0x1a, $2$SAINIT@0x18; read by BTLMAIN@0x611. |
| `GS 0xe25f` | mob_speech_lines | high | investigation | MBINIT: what it says, two lines to each. Set by MBINIT@0x23; read by SETMAPTEX@0x4a0. |
| `GS 0x3f387` | unit_names | high | investigation | EBINIT: the unit's name. Set by EBINIT@0x1e, $1$EBINIT@0x23, $2$EBINIT@0x28; read by DRAWLABTIP@0x821, GLANCEUNIT@0x1d34, INFOEN@0xcf6, ORGANIZE@0x1b81 and 6 more scripts. |
| `GS 0x3f76f` | title_names | high | investigation | CLINIT: the title. Set by CLINIT@0x5, $1$CLINIT@0x5, $2$CLINIT@0x5; read by GLANCEUNIT@0x1d7e, ORGANIZEART@0x1ef7, ORGANIZERTN@0x172c, ORGANIZESKILL@0x1e32 and 1 more script. |
| `GS 0x3ff3f` | formation_names | high | investigation | FOINIT: its name, by level. Set by FOINIT@0x23, $1$FOINIT@0x23, $2$FOINIT@0x23; read by CHECKFORM@0x1d, ORGANIZEFORM@0x1da4, SELFORM@0x668. |
| `GS 0x3ffd5` | formation_lines | high | investigation | FOINIT: its line, by level. Set by FOINIT@0x8c, $1$FOINIT@0xea, $2$FOINIT@0x2a2; read by ORGANIZEFORM@0x1de3, SELFORM@0x12b3. |
| `GS 0x4006b` | item_names | high | investigation | ITINIT: the name. 1 to 1999 can be held; 2001 and up are arts, 3001 and up spells, 4001 and up what enemies do. Set by ITINIT@0x0, $1$ITINIT@0x0, $2$ITINIT@0x0; read by SELACT@0x3580, BTLMAIN@0xc586, DRAWITTIP@0x16d, DRAWLABTIP@0x9e1 and 19 more scripts. |
| `GS 0x413f3` | item_lines | high | investigation | ITINIT: its two lines. Set by ITINIT@0x1e, $1$ITINIT@0x1e, $2$ITINIT@0x1e; read by DRAWITTIP@0x482, FISH@0x1f93, HUNT@0x348d, INFOAR@0x1932 and 2 more scripts. |
| `GS 0x43b03` | skill_names | high | investigation | SKINIT: its name, by level. Set by SKINIT@0x14, $1$SKINIT@0x1e, $2$SKINIT@0x1e; read by DRAWITTIP@0x547, DRAWSKTIP@0xf4, GLANCEUNIT@0x2bcb, INFOEN@0x1db0 and 7 more scripts. |
| `GS 0x46213` | skill_lines | high | investigation | SKINIT: its two lines, by 2 x level. Set by SKINIT@0xd2, $1$SKINIT@0x64, $2$SKINIT@0x64; read by DRAWSKTIP@0x1a6, INFOSK@0x1746. |
| `GS 0x4b033` | condition_names | high | investigation | ILINIT: its name, by level. Set by ILINIT@0xf; read by ADDILL@0x23, CALCILL@0x10c, DRAWILLTIP@0xa7, GLANCEUNIT@0x28f8 and 1 more script. |
| `GS 0x4b0fb` | condition_lines | high | investigation | ILINIT: its two lines, by level. Set by ILINIT@0x14; read by DRAWILLTIP@0x160. |
| `GS 0x4b28b` | element_names | high | investigation | INIT2: the eight elements from 1: 無属, 物理, 地脈, 冷却, 火炎, 電撃, 神聖, 暗黒. Set by INIT2@0xd7. |
| `GS 0x4b294` | race_names | high | investigation | AFINIT: the fifteen races from 1: 人間, 亜人, 原姿, 鬼族, 巨人, 精霊, 天使, 悪魔, 魔獣, 幻獣, 霊体, 不死体, 創造物, 魔神, 神格位. Set by AFINIT@0xdc. |
| `GS 0x4b2af` | sex_labels | high | investigation | INIT2: ？, 男, 女, 無. Set by INIT2@0xc3. |
| `GS 0xbba` | — | med | auto-shape | string-table (written by SETEROS) |
| `GS 0xbbb` | — | med | auto-shape | string-table (written by SN0000) |
| `GS 0xc9f` | — | med | auto-shape | string-table (written by MPEV602) |
| `GS 0xd7c` | — | med | auto-shape | string-table (written by CONFIG1) |
| `GS 0x348e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x348f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3490` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3497` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3498` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3499` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x349f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34a9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34aa` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34ab` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34ac` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34ad` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34ae` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34af` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34b8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34bf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x34c7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x35b9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x35ba` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x361e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x361f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3620` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3621` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3622` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3623` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3624` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3625` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3626` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3627` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3628` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3629` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x362f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3630` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3631` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3632` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3633` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3634` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3635` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3636` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3637` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3638` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3639` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x363a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x363b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x363c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x363d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x368d` | — | med | auto-shape | string-table (written by EUINIT) |
| `GS 0x3690` | — | med | auto-shape | string-table (written by EUINIT) |
| `GS 0x3693` | — | med | auto-shape | string-table (written by EUINIT) |
| `GS 0x3696` | — | med | auto-shape | string-table (written by EUINIT) |
| `GS 0x3774` | — | med | auto-shape | string-table (written by ININIT) |
| `GS 0x3775` | — | med | auto-shape | string-table (written by ININIT) |
| `GS 0x3790` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3791` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x37a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x37a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x37a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x37b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x37b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x37cc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37cd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37cf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37d9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37da` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37db` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37dc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37dd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37de` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37eb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ed` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37ef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37f0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37f1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37f2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x37f3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3830` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3831` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3832` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3833` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3834` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3835` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3836` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3837` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3838` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3839` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x383f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3840` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3841` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3842` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3843` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3844` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3845` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3846` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3847` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3848` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3849` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x384f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3850` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3851` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3852` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3853` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3854` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3855` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3856` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3857` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3858` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3859` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x385f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3860` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bb7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bb8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bb9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bbb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bbd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bbf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bc9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bcb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bcc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bcf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bdb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bdc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bdd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bdf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3be8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3beb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bed` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bf9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bfa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bfe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3bff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c01` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c32` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c34` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c37` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c3c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c40` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c43` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c44` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c45` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c47` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c48` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c49` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3c55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d47` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d48` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d49` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d59` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d5b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d5c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d5d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d61` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d63` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d65` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d68` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d6f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d70` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d77` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d79` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d83` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d84` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d85` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d89` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d8b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d95` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d98` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d99` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3d9f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3da9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dad` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3daf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3db9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dbb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dbd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dbf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dc9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dcb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dcc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dcd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dcf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3ddb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3ddc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3ddd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3ddf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3de9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3deb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3ded` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3def` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3df9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3dff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e01` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e03` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e08` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x3e09` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4b54` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b55` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b56` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b57` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b58` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b59` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5a` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5b` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5c` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5d` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5e` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b5f` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b60` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b61` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b62` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b63` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b64` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b65` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b66` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b67` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b68` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b69` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b6a` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b6b` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b6c` | — | med | auto-shape | string-table (written by CIINIT) |
| `0x4b6d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b6e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b6f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b70` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b71` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4b72` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f3f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f40` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f41` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f42` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f43` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f44` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f45` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f46` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f47` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f48` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f49` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f4f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f50` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f51` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f52` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f53` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f54` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f55` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f56` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f57` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f58` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f59` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f5f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f60` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f61` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f62` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f63` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f64` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f65` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f66` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f67` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f68` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f69` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f6f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f70` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f71` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f72` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f73` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f74` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f75` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f76` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f77` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f78` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f79` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f7f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f80` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f81` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f82` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f83` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f84` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f85` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f86` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f87` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f88` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f89` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f8f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f90` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f91` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f92` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f93` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f94` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f95` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f96` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f97` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f98` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f99` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4f9f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fa9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4faa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4faf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x4fb9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x5edc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5edd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ede` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5edf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ee5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5eeb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5eec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5eed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5ef9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5efa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5efb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f04` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f05` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f06` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f07` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f17` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f18` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f19` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f1f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f20` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f21` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f22` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f23` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f24` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f25` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f26` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f27` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f28` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f29` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f2f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f30` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f31` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f32` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f33` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f34` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f35` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f36` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f37` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f38` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f39` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f3f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f40` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f41` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f42` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f43` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f44` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f45` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f46` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f47` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f48` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f49` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x5f4f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62c7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62d9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62db` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62de` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x62ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6303` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6304` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6307` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6308` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6309` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x630b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x630c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6317` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6318` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x631b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x631c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x631d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x631f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6320` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6323` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6324` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6327` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6328` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6329` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x632b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x632c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x632d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x632f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6330` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6331` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6333` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6334` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6335` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6337` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6338` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6339` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x633b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x633c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x633d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x633f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6340` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6341` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6343` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6344` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6345` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6367` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6368` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x636b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x636c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x636d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x636f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6370` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6371` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6373` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6374` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6375` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63bd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63d9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63db` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63de` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63ed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63ef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63f9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63fb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63fc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63fd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x63ff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6400` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6401` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6403` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6404` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6405` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6407` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6408` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x640b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x640c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x640d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x640f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6410` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6413` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6414` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6415` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6417` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6418` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6419` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x641b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x641c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x641d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x641e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x641f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6420` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6421` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6423` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6424` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6425` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6427` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6428` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6429` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x642a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x642b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x642c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x642f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6430` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6431` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6433` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6434` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6435` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6437` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6438` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6439` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x643b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x643c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x643d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x643f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6440` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6441` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6443` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6444` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6445` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6446` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6447` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6448` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6449` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x644a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x644b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x644c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x644d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x644f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6450` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6451` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6453` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6454` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6455` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6457` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6458` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6459` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x645b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x645c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x645d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x645f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6460` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6461` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6463` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6464` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6465` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6467` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6468` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x646b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x646c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x646d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x646f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6470` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6471` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6473` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6474` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6475` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6477` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6478` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x647b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x647c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x647f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6480` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6481` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6483` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6484` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6485` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6486` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6487` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6488` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x648b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x648c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x648d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x648f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6490` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6491` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6493` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x6494` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7264` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7265` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x726e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x726f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7270` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7271` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7272` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7273` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x728c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x728d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x728e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x728f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7290` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7291` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7292` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7293` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7294` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72aa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ab` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ac` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ad` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ae` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72af` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72b5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72c8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72c9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ca` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72cb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72cc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72cd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ce` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72cf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72d0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72e6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72e7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72e8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72e9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ea` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72eb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ec` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ed` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x72ee` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7304` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7305` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7306` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7307` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7308` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7309` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x730a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7322` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7323` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7324` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7325` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7326` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7327` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7328` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7329` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x732a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x732b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x732c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x732d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7340` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7341` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7342` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7343` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7344` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7345` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7346` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7347` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7348` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7349` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x734a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x734b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x735e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x735f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7360` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x737c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x737d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x737e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x737f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7516` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7520` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7521` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7522` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7523` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7524` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7525` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x753e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x753f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7540` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7541` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7542` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7543` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7544` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7545` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7546` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x755c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x755d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x755e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x755f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7560` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7561` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7562` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7563` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7564` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7565` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7566` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7567` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7568` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7569` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x756a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x756b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x756c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x756d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x76b0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x76b6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7714` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7778` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7779` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x777a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x777b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x777c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x777d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x77dc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x77dd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x77de` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x77df` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x77e0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7840` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7841` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78a9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78aa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7908` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7909` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x790a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x790b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x790c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x796c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x796d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x796e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x796f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x79d7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a34` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a35` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a36` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a37` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a98` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7a9a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7afc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7afd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7b60` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7b61` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7b62` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7b63` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x7b64` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8268` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8269` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x826a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x826b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86b5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86b6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86b7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86b8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86b9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86ba` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86bb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86bc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86bd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86be` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86bf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86c0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86c1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x86c2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x877d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8845` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8846` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8847` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8848` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8849` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x884f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8850` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x890d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x890e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x890f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8910` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8911` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8912` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8913` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8914` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8915` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8916` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x89d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x89d6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x89d7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x89d8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8a9d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8a9f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aa9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8aaa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b65` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b66` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b67` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b68` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b69` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b6a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b6b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b6c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b6d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8b6e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8c2d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8c2f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8c31` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8c33` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cf5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cf7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cf9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cfa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cfb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cfc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cfd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cfe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8cff` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8d01` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8d03` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8dbd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8dbf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8dc1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8dc3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8e85` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8e86` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8e89` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8e8a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8f4d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8f4e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8f4f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x8f50` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9015` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9016` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9017` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9018` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9019` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x901b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x901d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x901e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9e25` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9e27` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9e29` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x9e2b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xa52c` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa52d` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa536` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa540` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa541` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa542` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa543` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa54a` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa555` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa556` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa557` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa558` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa569` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa56a` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa57d` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa57e` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa57f` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa580` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa581` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa582` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa583` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa584` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa591` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa592` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xa5a4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5a5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5a6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5a7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5a8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5a9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5aa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5ab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5ac` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5ad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5b3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5b4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5c9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5ca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5cb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5cc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5cd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5d6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5d7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5d8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5db` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5f4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa608` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa609` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa60f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa610` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa611` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa612` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa613` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa614` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa615` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa616` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa617` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa618` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa619` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa61a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa61b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa61c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa61d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa61e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa626` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa627` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa991` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa997` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa998` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa99d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa99e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9a3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9a4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9a7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9a9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9aa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9af` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9b0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9b3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9b5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9b6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9bb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9bc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9c1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9c2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9c7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9c8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9eb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9ec` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9f1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9f2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa9f3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa45` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa46` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa4b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa4c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa51` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa52` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa53` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa57` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa58` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa5d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa5e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa63` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa64` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa69` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa6a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa6f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa70` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa75` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa76` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa7b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa7c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa81` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa82` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa87` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaa88` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaabd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaabe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaac1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaac3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaac4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaac9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaaca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaadb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaadc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xab71` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xab72` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabe9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabf3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabf5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabf9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xabfb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac01` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac07` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac0d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac13` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac19` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac1f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac25` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac26` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac2b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac31` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac37` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac3d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac41` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac43` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac49` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac4f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac55` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac5b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac61` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac67` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac6d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac71` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac9d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xac9e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaca3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xaca4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xc0fe` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc100` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc101` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc103` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc104` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc106` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc107` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc108` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc109` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc10f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc110` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc111` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc112` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc113` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc114` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc115` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc116` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc117` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc118` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc119` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc11f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc120` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc121` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc122` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc123` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc124` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc125` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc126` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc127` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc128` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc129` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc12f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc130` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc131` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc132` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc133` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc134` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc135` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc136` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc137` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc138` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc139` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc13f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc140` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc141` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc142` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc143` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc144` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc145` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc146` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc147` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc148` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc149` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc14f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc150` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc151` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc152` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc153` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc154` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc155` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc156` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc157` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc158` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc159` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc15a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc15b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc15c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xc15d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xccb4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xccb5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xccb6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xd09e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd09f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0a9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0aa` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0ab` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0ac` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd0ad` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0xd102` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd103` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd104` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd105` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd106` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd107` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd108` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd109` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd10f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd110` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd111` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd112` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd113` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd114` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd115` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd116` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd117` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd118` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd119` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd11f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd120` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd121` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd122` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd123` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd124` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd125` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd126` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd127` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd128` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd129` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd12f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd130` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd131` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd132` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd133` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd134` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd135` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd136` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd137` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd138` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd139` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd13a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd13b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd13c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd149` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd14f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd150` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd152` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd153` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd154` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd155` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd156` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd157` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd158` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd159` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd15a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd15b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd15c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd15d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd15e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4f4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4f5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4f6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4f9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4fa` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4fb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4fc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4fe` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd4ff` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd500` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd501` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd503` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd504` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd508` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd509` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd50a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd50d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd50e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd512` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd513` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd514` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd517` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd518` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd519` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd51a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd51c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd51d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd51e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd521` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd526` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd527` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd528` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd52b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd530` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd535` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd53f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd540` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd544` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd545` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd546` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd549` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd54e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd54f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd553` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd554` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd558` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd559` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd55a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd55b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd55d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd55e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd55f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd562` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd563` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd564` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd567` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd568` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd569` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd56c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd56d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd56e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd571` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd572` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd573` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd574` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd576` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd577` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd57b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd580` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd585` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd58a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd58b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd58c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd58f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd590` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd591` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd594` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd595` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd596` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd597` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd59e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd59f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5a9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5aa` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ab` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ac` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ad` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5b9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ba` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5bb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5c6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5c7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5c8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5cb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5cc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5cd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ce` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5d7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5da` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5db` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5df` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5e0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5e1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5e4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5e5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5e9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ea` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ee` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5ef` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5f9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd5fd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd602` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd607` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd60c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd60d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd611` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd612` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd616` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd617` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd61b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd61c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd620` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd621` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd622` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd623` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd624` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd625` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd626` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd627` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd628` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd629` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd62f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd630` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd631` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd632` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd634` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd635` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd636` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd637` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd67f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd680` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd684` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd685` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd686` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd687` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd688` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd689` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd68a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd68b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd68e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd68f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd690` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd691` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd692` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd693` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd694` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd698` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd699` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd69f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6a0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6a2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6a3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6a4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6a5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6ac` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6ad` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6ae` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6b1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6b6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6b7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6de` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6e8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6e9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6ea` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6f2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6f3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6f4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6f5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6f6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6fc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6fd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6fe` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd6ff` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd700` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd701` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd702` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd703` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd704` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd705` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd706` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd707` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd708` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd709` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd70a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd70b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd70c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd70d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd710` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd71f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd720` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd721` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd722` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd724` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd725` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd72e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd72f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd730` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd738` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd739` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd73a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd73b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd73c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd73d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd73e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd742` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd743` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd747` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd74c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd74d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd74e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd74f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd750` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd756` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd757` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd758` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd759` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0xd8d4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8d5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8d6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8d7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8d8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8dc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8de` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8df` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8e9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8ea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8eb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8f2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8f5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8fb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd8fe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd901` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd904` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd907` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd910` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd913` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd916` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd919` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd91c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd91f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd922` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd925` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd92e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd931` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd934` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd937` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd93a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd93d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd940` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd943` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd94c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd94f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd952` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd955` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd958` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd95b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd95e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd961` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd96a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd96d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd970` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd973` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd976` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd979` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd97c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd97f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd988` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd98b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd98e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd991` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd994` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd997` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd99a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd99d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9a6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9a9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9ac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9af` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9b2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9b5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9b8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9bb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9c4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9ca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9cd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9d0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9d3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9d6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xd9d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0xda1c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda1d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda1e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda1f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda20` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda21` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda22` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda23` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda24` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda25` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda26` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda27` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda30` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda3f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda40` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda41` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda42` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda43` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda44` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda45` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda46` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda47` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda48` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda49` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda4f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda50` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda58` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda59` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda5a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda61` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda82` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda83` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda84` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda85` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda86` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda87` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda88` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda89` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda8f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda90` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda91` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda92` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda93` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda94` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda95` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda96` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda97` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda98` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda99` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xda9f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa1` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa2` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa3` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa4` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaa5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdabe` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdabf` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdac0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdadc` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdadd` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdade` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdadf` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae1` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae2` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae3` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae4` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae6` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdae9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaea` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaeb` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaec` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaed` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaee` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaef` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf1` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf2` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf3` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf4` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf6` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaf9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdafa` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdafb` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdafc` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdafd` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdafe` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdaff` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb00` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb01` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb02` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb03` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb04` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb05` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb06` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb07` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb08` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb09` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb0f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb10` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb11` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb12` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb13` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb14` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb15` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb16` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb17` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb18` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb19` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1c` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1d` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1e` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb1f` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb20` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb36` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb37` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb38` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb39` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb3a` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdb3b` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0xdbac` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbad` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbae` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbaf` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb0` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb1` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb2` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb3` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb4` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb6` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb7` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb8` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbb9` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbba` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbbb` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbbc` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbbd` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbbe` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbbf` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc0` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc1` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc2` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc3` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc4` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbc5` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0xdbcb` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbcd` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbcf` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbd1` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbd3` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbd5` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbd7` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbd9` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbdb` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbdd` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbdf` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbe1` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbe3` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbe5` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbe7` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbe9` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbeb` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbed` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbef` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbf1` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbf3` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbf5` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbf7` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbf9` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbfb` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbfd` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdbff` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc01` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc03` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc05` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc07` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc09` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc0b` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc0d` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc0f` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc11` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc13` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc15` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc17` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc19` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc1b` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc1d` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc1f` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc21` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc23` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc25` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc27` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc29` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc2b` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc2d` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc2f` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc31` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc33` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc35` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc37` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc39` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc3b` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc3d` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc3f` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc41` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc43` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc45` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc47` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc49` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc4b` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc4d` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdc4f` | — | med | auto-shape | string-table (written by SHINIT) |
| `GS 0xdd59` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd5a` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd5b` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd5c` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd5e` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd5f` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd60` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd61` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd62` | — | med | auto-shape | string-table (written by SLINIT) |
| `GS 0xdd64` | — | med | auto-shape | string-table (written by RLINIT) |
| `GS 0xdd65` | — | med | auto-shape | string-table (written by RLINIT) |
| `GS 0xdd66` | — | med | auto-shape | string-table (written by RLINIT) |
| `GS 0xdd71` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd72` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd73` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd74` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd75` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd76` | — | med | auto-shape | string-table (written by HUINIT) |
| `GS 0xdd83` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd84` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd89` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd8a` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd8f` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd90` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd91` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd92` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd97` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd98` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd99` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd9a` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd9b` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd9c` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdd9f` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda0` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda1` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda2` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda3` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda4` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda5` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda6` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdda9` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddaa` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddad` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddae` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddaf` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb0` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb1` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb2` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb3` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb4` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddb8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddbb` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddbc` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddbd` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddbe` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddbf` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc0` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc1` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc2` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc3` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc4` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc5` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc6` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddc8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddcd` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddce` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddcf` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd0` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd3` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd4` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd5` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd6` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddd9` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddda` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdddb` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdddc` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdddd` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddde` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde1` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde2` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde5` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde6` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdde9` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddea` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddeb` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddec` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xdded` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddee` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddef` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf0` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf1` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf2` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf3` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf4` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf7` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf8` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddf9` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xddfa` | — | med | auto-shape | string-table (written by FIINIT2) |
| `GS 0xde3b` | — | med | auto-shape | string-table (written by FIINIT) |
| `GS 0xde3c` | — | med | auto-shape | string-table (written by FIINIT) |
| `GS 0xde3d` | — | med | auto-shape | string-table (written by FIINIT) |
| `GS 0xde3e` | — | med | auto-shape | string-table (written by FIINIT) |
| `GS 0xde3f` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde40` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde41` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde42` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde43` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde44` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde45` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde46` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde47` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde48` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde49` | — | med | auto-shape | string-table (written by MNINIT) |
| `GS 0xde4a` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde4b` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde4c` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde4d` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde4e` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde4f` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde50` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde51` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde52` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde53` | — | med | auto-shape | string-table (written by SGINIT) |
| `GS 0xde54` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde55` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde56` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde57` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde58` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde59` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde5a` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde5b` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde5c` | — | med | auto-shape | string-table (written by MGINIT) |
| `GS 0xde67` | — | med | auto-shape | string-table (written by BTLMAIN) |
| `GS 0xde69` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde6a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde6b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde6e` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde6f` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde73` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde74` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde75` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde76` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde77` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde78` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde79` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde7d` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde7e` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde7f` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde80` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde81` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde82` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde83` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde87` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde88` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde89` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde8a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde8b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde8c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde91` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde92` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde9b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde9c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde9d` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde9e` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xde9f` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea2` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea3` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdea9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeaa` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeac` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeaf` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeb0` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeb1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeb9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeba` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdebb` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdebc` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdec4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdec5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdec6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdecd` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xded7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xded8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xded9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeda` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdedb` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdedc` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdedd` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdede` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdedf` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee0` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee2` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee3` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdee9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeea` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeeb` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeec` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeed` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeee` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeef` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdef5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdef6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdeff` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf00` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf09` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf0a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf0b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf0c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf13` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf14` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf15` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf16` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf17` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf18` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf19` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf1a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf1b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf1c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf26` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf27` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf28` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf29` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf2a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf2b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf31` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf32` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf33` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf34` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf35` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf36` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf37` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf38` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf39` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf3a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf3b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xdf3c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0xe251` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe252` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe253` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe254` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe256` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe257` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe258` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe259` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe25a` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe25c` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe25d` | — | med | auto-shape | string-table (written by SAINIT) |
| `GS 0xe3f1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0xfc29` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0xfdb9` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0xff49` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x13149` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1314b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1314d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1314f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x13151` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x13153` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x13851` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x13853` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x140e9` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x141b1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x192f1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x192f3` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x192f5` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x192f7` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x192f9` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x19549` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1954b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x19611` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x19613` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x19615` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x196d9` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x197a1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1cd89` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1ce51` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1cf19` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1cf1b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1cf1d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1cfe1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1d0a9` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1d0ab` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x3f388` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f389` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f38f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f390` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f391` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f397` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f398` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f450` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f451` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f452` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f455` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f456` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f457` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f458` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f459` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f45a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f45b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f45c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f45f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f460` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f461` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f462` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f463` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f469` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f46f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f470` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f471` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f473` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f474` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f475` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f477` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f478` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f479` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f47a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f47b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f482` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f483` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f487` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f488` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f489` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f48a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f48b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f48c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f48d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f48e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f491` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f496` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f49b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f49c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f518` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f519` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f51f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f520` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f521` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f522` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f523` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f524` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f527` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f528` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f529` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f52c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f52d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f52e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f536` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f537` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f538` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f539` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f53a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f53b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f53c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f53d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f54a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f54b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f54f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f550` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f554` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f555` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f558` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f559` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f55a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f55e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f55f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f563` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f564` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f565` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f566` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f568` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f569` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f56f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f570` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f571` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f572` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f57c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f57d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f57e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f57f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f580` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f586` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f587` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f588` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f58b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f58c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f590` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f591` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f592` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f593` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f595` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f596` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f597` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f59a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f59b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f59c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f59d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f59f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f603` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f604` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f605` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f606` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f607` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f608` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f609` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f60a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f60d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f60e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f612` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f617` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f618` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f619` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f61f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f626` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f627` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f628` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f629` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f62b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f630` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f631` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f632` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f635` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f636` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f637` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f644` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f645` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f646` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f647` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f649` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f64f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f650` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f651` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f652` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f653` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f654` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f655` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f656` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f657` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f658` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f659` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f65a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f65b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f65c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f65d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f662` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f667` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f66c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f66d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f671` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f675` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f676` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f677` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f67a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f67b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f680` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f681` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f682` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f683` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f684` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f685` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f686` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f687` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f688` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f689` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f68f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f690` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f691` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f692` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f693` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f694` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f695` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f696` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f697` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f698` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f699` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f784` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f785` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f798` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f799` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7ac` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7ad` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7c0` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7c1` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7c2` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7d4` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7d5` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7e8` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f7fc` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f810` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f811` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f824` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f825` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f838` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f8b0` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3f8c4` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0x3ff42` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff43` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff44` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff45` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff46` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff47` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff48` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff49` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4e` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff4f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff50` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff51` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff52` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff53` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff54` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff55` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff56` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff57` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff58` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff59` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5e` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff5f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff60` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff61` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ff62` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffd8` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffd9` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffda` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffdb` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffdc` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffdd` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffde` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffdf` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe0` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe1` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe2` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe3` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe4` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe5` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe6` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe7` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe8` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffe9` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffea` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffeb` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffec` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffed` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffee` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3ffef` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff0` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff1` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff2` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff3` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff4` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff5` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff6` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff7` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x3fff8` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x4006c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4006d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4006e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40071` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40076` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40077` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40078` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40079` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4007a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40080` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40081` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40082` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40083` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40084` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4008f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40090` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40091` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40092` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40093` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40094` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40095` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40096` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40097` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40098` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4009a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4009b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4009c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4009e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4009f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x400ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40100` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4010c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4010d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4010e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4010f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4011f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40125` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40126` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40127` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40128` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40129` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4012f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40130` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40133` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40134` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40135` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40136` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40139` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4013a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4013e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4013f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40140` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40143` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40144` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40148` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4014d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4014e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4014f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40150` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40151` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40152` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40157` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40158` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40159` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4015a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4015c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4015d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4015e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40161` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40162` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40163` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40166` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40168` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4016a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4016c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4016e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40170` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40172` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40176` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4017a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4017b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4017f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40181` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40182` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40184` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40198` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40199` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4019a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4019b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4019c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4019d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4019e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x401ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40200` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40202` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40203` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40204` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40206` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40207` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40208` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40209` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4020a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40210` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40211` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40212` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40213` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40214` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4021f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40220` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40226` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40227` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40228` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40229` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4022a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4022b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4022e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4022f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40230` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40231` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40264` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4026f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40275` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40278` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4027e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4027f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40280` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40281` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4029f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x402ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40300` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40301` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40302` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4030a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40315` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40316` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40328` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40329` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4032f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40330` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4033c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4035a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4035c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4035d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4035e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4035f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40367` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4036a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40379` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4038c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40394` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40397` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40398` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4039f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x403dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40454` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40455` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40456` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40458` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4045f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40460` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40462` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40464` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40465` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40466` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4047c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4047d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4047e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4047f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40480` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40481` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40482` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40483` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40490` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40491` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40492` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40493` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40494` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40495` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40496` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40497` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40498` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40499` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4049a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4049b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x404a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x404a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x404a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x404a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4051c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4051d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4051e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4051f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40520` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40521` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40522` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40523` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40524` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40525` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40526` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40527` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40528` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40529` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4052a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4052b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4052c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4052d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40530` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40531` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40532` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40533` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40534` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40535` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40536` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40537` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40538` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40539` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4053a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4053b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40648` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40649` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4064a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4064b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4064c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4064d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4064e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40650` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40651` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40652` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4065c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4065d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4065e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4065f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40661` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40662` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40663` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40670` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40671` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40672` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40673` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40674` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40684` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40685` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40686` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40687` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40688` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40689` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4068a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40698` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40699` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4069f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x406a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x406a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x406a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x406a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x406a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40710` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40711` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40712` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40715` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40716` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40717` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4071a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4071b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4071c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4071f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40720` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40721` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40722` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40724` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40725` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40726` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40727` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40728` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40729` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40738` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40739` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4073a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4073b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4073c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4073d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40747` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4074c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4074d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4074e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4074f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40750` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40751` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40760` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40761` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40765` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40766` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4076d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4076e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4076f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40770` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40771` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40772` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40773` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40774` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40775` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40776` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40777` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40778` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4083f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40840` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4086e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4086f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40870` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x408e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40904` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40905` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40906` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40907` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40908` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40909` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4091a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40936` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40937` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40938` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40939` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4093a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4093b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4094a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4094b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4094c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40968` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40969` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4096a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4096b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4096c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4096d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4097c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4097d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4097e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4099f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x409ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40a99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40c9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ca0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cc4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ced` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40cf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40d54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fc6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fc7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fc8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40fef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ff9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x40ffa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41001` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41002` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41004` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4100c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4100d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41016` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41017` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4101b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4101c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41020` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4102a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41034` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4103e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4103f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41049` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41052` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41053` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4105c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4105d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4105e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4105f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41062` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41066` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41067` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41068` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41070` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41071` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41072` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41073` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41074` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4107a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4107b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4107c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4107d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41084` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41085` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41086` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4108e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4108f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41090` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41098` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4109a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4109c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4109d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4109e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4109f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x410fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4111a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4111f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41125` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41126` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41127` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4112e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4112f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41130` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41131` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41133` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41134` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41138` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41139` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4113a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4113b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41142` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41143` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41144` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41145` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41146` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4114c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4114d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4114e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41156` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41157` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41158` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41160` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41161` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41162` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4116a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4116b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4116c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4116d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4116e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41175` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41176` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41178` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4117e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4117f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41188` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41192` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4119c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4119d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4119e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4119f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x411f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41200` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4123a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4123c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4123d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4123e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4123f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41241` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4125d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4125e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4125f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41261` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41262` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41264` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4126f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41275` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41278` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41279` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4127f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41280` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41281` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41282` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41283` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41284` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41285` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41286` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41287` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41288` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41289` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4128f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41290` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41294` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4129a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4129b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4129c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4129d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4129f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x412ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41300` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41301` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41302` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4130a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4130b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4130d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4130e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4130f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41310` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41312` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41313` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4132c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4132d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41331` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41332` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41336` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41338` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41340` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41341` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41342` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4134f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41350` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41351` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41354` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41355` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41358` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4135a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4135b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4135c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4135e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4135f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4136a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41372` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41373` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41374` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4137c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4137d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4137e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4137f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41386` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41387` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41388` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4138a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4138b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4139a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4139b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4139c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x413ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41400` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41409` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4140f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41410` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41411` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41412` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4141d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4141e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4141f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41420` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41421` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41422` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41423` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41424` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41431` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41432` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41435` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41436` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41437` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41438` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41439` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4143f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41440` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41441` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41442` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41443` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41444` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41445` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41446` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41447` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41448` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41449` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4144f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41450` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41451` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41452` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41453` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41454` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41455` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41456` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4145a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4145b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4145d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4145f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41465` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41469` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4146b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4146d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4146f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41471` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41473` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41475` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41479` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4147b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4147d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4147f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41481` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41483` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41485` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x414ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4150d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4150e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4150f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41510` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41511` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41512` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41513` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41514` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41515` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41516` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41517` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41518` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41519` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4151f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41520` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41521` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41522` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41523` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41524` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41525` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41526` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41527` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41528` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41529` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4152f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41530` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41535` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41536` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41537` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41538` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41539` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4153f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41540` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41541` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41542` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41543` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41544` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41547` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41548` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41549` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4154f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41550` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41553` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41554` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41555` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41556` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41557` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41558` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41559` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4155f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41560` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41561` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41562` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41563` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41564` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41565` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41566` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41567` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41568` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41569` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4156f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41570` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41571` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41572` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41573` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41574` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41575` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41576` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41577` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41578` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41579` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4157a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4157b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4157c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4157d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4157e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41583` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41584` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41585` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41587` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41589` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4158f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41590` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41591` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41592` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41599` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4159b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4159d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x415fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41601` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41605` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41609` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41611` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41613` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4161b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4161d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4161f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41621` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41625` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4164d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4164f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41651` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41653` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41655` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41657` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41659` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41661` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41663` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41665` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41667` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41669` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4166b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41675` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41677` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41679` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4167b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4167d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4167f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41689` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4168b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4168d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41693` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41695` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41697` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4169d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4169f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x416f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41715` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41717` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41719` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4171b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4171d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4171f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41721` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41723` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41725` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41729` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4172b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4172d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4172f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41731` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4173d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4173f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41751` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41753` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41757` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41759` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4175b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4175d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4175f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41765` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x41767` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41769` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4176b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4176d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4176f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41771` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41773` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41779` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4177b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4177d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4177f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41781` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41783` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41785` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41787` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x417ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41800` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41801` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41802` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41803` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41808` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41809` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4180a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4180b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4180c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4180d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4180e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41819` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4181f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41820` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4184f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41857` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41858` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41859` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4185b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4185c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4185d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4185e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4185f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41860` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41861` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41863` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41865` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41866` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41867` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41868` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4186a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4187d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4187e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4187f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41880` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41881` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41882` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x418fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41909` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4190f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41911` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41915` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41916` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4191a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4191b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4191d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4191f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41922` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41923` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41924` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41925` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41926` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41927` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41928` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41929` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4192b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4192d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4192e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4192f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41930` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41931` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41932` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41945` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41946` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41947` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41948` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41949` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4194a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4196d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4196e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4196f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41970` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41971` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41972` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41973` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41974` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41975` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41976` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41977` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41978` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41979` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4197a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4197b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4197c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4197d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4197e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41995` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41996` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x419f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41a9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aa0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aa1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aa2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aa5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aa6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41aaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ab6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bc7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bcb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bcd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bcf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41bdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41be9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41beb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41c6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41d93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41faf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fe1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41ffd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x41fff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42001` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42002` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42005` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42025` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42027` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42028` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42029` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4202b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4202d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4202e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4202f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42030` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42031` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4204d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4204f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42051` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42053` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42055` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42059` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4205b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4205d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4205f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42065` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4213d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4213f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42141` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42147` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42149` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4214b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42151` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42153` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42155` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4215b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4215d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4215f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42161` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42165` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42167` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42169` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4216b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4216d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4216f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4218d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4218f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42191` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42195` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42197` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x421ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42200` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42202` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42203` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42205` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42207` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42209` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4220b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4220d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42397` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4239a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4239b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4239d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4239e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4239f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x423fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4245d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4245e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4245f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42465` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42466` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42485` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42487` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42489` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4248a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x424ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42525` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42527` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42528` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42529` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4252a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4252b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4252d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4252f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42530` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4254d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4254e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4254f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42589` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4258b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4258d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4258f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42590` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42591` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42593` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42594` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x425f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42615` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42616` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42617` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42618` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42619` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4261a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42651` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42652` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42653` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42654` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42655` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42656` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42657` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42659` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4265a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4265b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4265c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42679` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4267b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4267d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4267e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x426e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42719` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4271a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4271b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4271d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4271e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4271f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42720` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42721` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42722` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42723` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42724` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x427eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42845` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4284b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4284d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4284f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42b99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ba6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42baf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bcb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bcc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bcd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bcf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42bd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42c9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ca5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ca6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ca7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42ca8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42cf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42cf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42cf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42cfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42cfd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42d70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dc4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x42dc6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x432ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43301` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4330d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4330f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43311` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4331f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43321` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43323` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43325` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43335` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43349` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4334b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43353` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43354` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43355` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4335d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43371` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43372` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43385` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43386` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4339b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4339c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x433ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43401` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43402` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43403` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43405` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43411` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43413` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43414` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43415` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43416` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43417` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43427` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43439` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4343b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4343d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4344d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4344f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43451` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43455` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4345b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4345d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4345e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4345f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43461` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43464` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43475` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43477` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43489` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4348a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4348b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4348c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4349b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4349d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4349f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x434f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43501` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43503` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43505` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43515` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43517` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43529` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4352b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4352c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4352d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4352e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4352f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4353d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4353f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43541` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43547` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43549` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4354b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4354c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4354d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4354e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4354f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43550` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4355b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4355c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4355d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43561` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43565` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43567` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43569` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4356b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43579` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4357b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4357d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4357e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4357f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43583` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43584` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43585` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4358d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4358f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43591` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43593` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x435f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43605` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43607` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43608` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43609` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4360a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4360b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4360d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43619` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4361b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4361d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4362d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43641` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43655` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43657` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43659` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4365b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4365d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4365f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43660` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43661` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43663` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43669` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4366f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43670` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43673` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43674` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4367d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4367e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4367f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43680` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43687` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43688` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43689` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4368a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4368b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4368c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43691` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43693` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43695` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43697` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x436f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43709` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4370b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4371d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4371f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x437ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43801` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43803` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43806` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43809` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4380b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4380d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4380f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43811` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43812` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43813` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43815` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43817` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43819` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4381b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4381c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4381d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4381e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4381f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43821` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43823` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43825` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43827` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43829` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4382b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4382d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4382f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43831` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43832` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43833` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43834` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43835` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43837` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43839` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4383a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4383b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4383d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4383f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43840` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43841` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43843` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43845` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43847` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43849` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4384b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4384c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4384d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4384e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4384f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43854` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43856` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43857` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4385b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4385c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4385d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4385f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43860` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43861` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43862` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43863` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43864` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43865` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43867` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4386b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4386d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4386f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43870` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43871` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43873` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43874` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43875` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43876` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43877` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43878` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43879` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4387a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4387b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4387d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4387e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4387f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43880` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43881` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43882` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43883` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43885` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43886` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43887` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43889` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4388b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4388c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4388d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4388f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43891` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43893` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43895` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43897` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43899` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4389b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4389d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4389f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x438ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43900` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43901` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43903` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43905` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43907` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43909` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4390a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4390b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4390d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4390f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43911` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43915` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4391f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43920` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43922` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43923` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43924` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43925` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43927` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43929` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4392b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4392d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4392f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43931` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43933` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43934` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43937` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43938` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43939` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4393b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4393d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43941` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43942` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43943` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43945` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43946` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43975` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43977` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4397f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43981` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43989` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4398b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4398c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4398d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4398e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4399d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4399f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x439f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43a9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x43b0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43b9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ba4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ba5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ba6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43baf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43be0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43bfe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43c08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43c12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43c1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43c26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ca8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ce4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43cf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43d02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ef6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ef7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ef8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43f96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fa0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43faa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43fe6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ff0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ffa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ffb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x43ffc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44004` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4400e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4400f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44010` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44018` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44019` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4401a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44022` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44023` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44024` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4402c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44036` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44040` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44041` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44042` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x442fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44306` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44310` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4431a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44324` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4432e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44338` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44342` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4434c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44356` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44360` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4436a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44374` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4437e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44388` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44392` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4439c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x443f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44400` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44401` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44402` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4440a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4440b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4440c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44414` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44415` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44416` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4441e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4441f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44420` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44428` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44432` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4443c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4443d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4443e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44446` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44447` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44448` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4475c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x44766` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4477a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4477b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4477c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46229` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4622b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4622d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4623d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4623f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46241` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46251` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46253` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46255` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46265` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46267` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46269` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46279` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4627b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4627d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4628d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4628f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46291` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x462a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x462b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x462c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x462dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x462f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46305` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46319` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4632d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46341` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46343` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46345` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46355` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46357` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46359` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46369` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4636b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4636d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4637d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46391` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x463a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x463b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x463cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x463e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x463f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46409` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4641d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46431` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46445` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46459` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4655d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46571` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46585` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46599` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x465ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x465c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x465d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x465e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x465fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46611` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x469f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x469fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x469fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46a99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46aad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46ac1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46ad5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46ae9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46b9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46bb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46bd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46bed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x46c91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x471f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47205` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47206` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47207` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47208` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47209` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4720a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47219` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4721a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4722d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4722e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47241` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47242` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47255` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47256` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47269` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4726a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4727d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4727e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47291` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47292` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x472f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47309` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4730a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4731d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4731e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47331` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47332` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47345` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47346` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47359` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4735a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4736d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4736e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47381` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47383` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47385` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47395` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47397` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47399` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x473fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4740d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4740f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47411` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47421` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47423` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47425` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47435` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47437` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47439` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47449` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4744b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4744d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4745d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47471` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47472` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47485` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47487` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47489` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47499` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4749b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4749d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47ac5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47ac6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47ad9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47ada` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x47b06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4b038` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b03d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b03e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b03f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b040` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b041` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b042` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b043` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b044` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b045` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b046` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b047` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b048` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b049` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b04f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b050` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b051` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b052` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b053` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b054` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b055` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b056` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b057` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b058` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b059` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b05f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b060` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b061` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b062` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b063` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b064` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b065` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b066` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b067` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b068` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b069` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b06f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b070` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b071` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b072` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b073` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b074` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b075` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b076` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b077` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b078` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b079` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b07f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b080` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b081` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b082` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b083` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b084` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b085` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b086` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b087` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b088` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b089` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b08f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b090` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b091` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b092` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b093` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b094` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b095` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b096` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b097` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b098` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b099` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b09f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0a9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0aa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ab` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ac` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ad` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ae` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0af` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0b9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ba` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0bb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0bc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0bd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0be` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0bf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0c9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0ca` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0cb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0cc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b0cd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b105` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b10f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b111` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b113` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b115` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b117` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b119` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b11b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b11d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b11f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b121` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b123` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b124` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b125` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b126` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b127` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b128` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b129` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b12f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b130` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b131` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b132` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b133` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b134` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b135` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b136` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b137` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b138` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b139` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b13f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b140` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b141` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b143` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b145` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b147` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b149` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b14b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b14c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b14d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b14e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b14f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b150` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b151` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b152` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b153` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b154` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b155` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b156` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b157` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b158` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b159` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b15f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b160` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b161` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b162` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b163` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b164` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b165` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b166` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b167` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b168` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b169` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b16b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b16d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b16f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b171` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b173` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b175` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b177` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b179` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b17b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b17d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b17f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b181` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b183` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b185` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b187` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b189` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b18b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b18d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b18f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b191` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b193` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b195` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b197` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b199` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b19b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b19d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b19f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1a1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1a3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1a5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1a7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1a9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1ab` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1ad` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1af` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1b1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1b3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1b5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1b7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1b9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1bb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1bd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1bf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1c1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1c3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1c5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1c7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1c9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1cb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1cd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1cf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1d1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1d3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1d5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1d7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1d9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1db` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1dd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1df` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1e1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1e3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1e5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1e7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1e9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1eb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1ed` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1ef` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1f1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1f3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1f5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1f7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1f9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1fb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1fd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b1ff` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b201` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b203` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b205` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b207` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b209` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b20b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b20d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b20f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b211` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b213` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b215` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b217` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b219` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b21b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b21d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b227` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b229` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b22b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b22d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b22f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x4b28c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b28d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b28e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b28f` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b290` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b291` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b292` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b293` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b295` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b296` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b297` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b298` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b299` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b29f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b2a0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b2a1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b2a2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b2a3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x4b2b0` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b2b1` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x4b2b2` | — | med | auto-shape | string-table (written by INIT2) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5` | options_stored | high | investigation | 1 once the options are in the shared profile. SYSTEM5 runs LOADCONFIG then, else INITCONFIG. Set by SYSTEM5@0x1b0; read by SYSTEM5@0x1b3. |
| `0x3aa7` | adv_window_shown | high | investigation | 1 while the message window is on the page. Set by ALLMAP@0x4154, GAMECLEAR@0x552, NOVEL@0x1d5, SAVE@0x1160 and 186 more scripts; read by ALLMAP@0x4141, BUNKI@0xd28, CALLBACK_LOAD@0x2bd, CALLBACK_SETTING@0x39 and 195 more scripts. |
| `0x6239` | voice_mute_switches | high | investigation | 1 mutes the voice setting's voice, an option page of its own. Set by INITCONFIG4@0x0, CONFIG2@0xf05, LOADCONFIG@0x94, MINE@0x1390 and 1 more script; read by ANIME@0x452, BTLMAIN@0x778, CONFIG1@0x4015, CONFIG2@0xf11 and 120 more scripts. |
| `0x6621` | font_setup_state | high | investigation | 2 once the page's fonts are set; a script that changes the font clears it. Set by BUNKI@0x58, CALLBACK_LOAD@0x11, CHECKCONFIG@0x8a, CONFIG@0x602 and 117 more scripts; read by BUNKI@0x39, CONFIG@0x5d1, CONFIG1@0x3355, CONFIG2@0x167d and 114 more scripts. |
| `0x6622` | adv_page_has_text | high | investigation | 1 once the page in play has a line. Set by GAMECLEAR@0x59c, NOVEL@0xb22, SYSTEM5@0xfa3, SC0000@0x59c and 184 more scripts; read by BUNKI@0x1346, CALLBACK_SETTING@0x678, CONFIG@0x48, GAMECLEAR@0x1587 and 185 more scripts. |
| `0x6680` | scene_keep_screen | high | investigation | 1 keeps the pictures of the page for what comes next. Set by BTL@0x109, NOVEL@0x1e6, SYSTEM5@0x514, SC0000@0x75a and 99 more scripts; read by NOVEL@0x79, SYSTEM5@0x3a7, SC0000@0x5ed, SC0010@0x5ed and 98 more scripts. |
| `0x7705` | scene_over_screen | high | investigation | 1 plays the scene over the screen it was called from: scene_over_screen_flags of the scene. Set by ALLMAP@0x4004, BTL@0x13, FIELD@0xb4c, TITLE@0xaf9 and 108 more scripts; read by ALLMAP@0x4010, FIELD@0x861, GAMECLEAR@0xf37, GAMEOVER@0xd and 379 more scripts. |
| `0x7706` | adv_sp_scene_flag | high | investigation | 1 in a scene of the replay list. Read by BUNKI@0xd89, CALLBACK_LOAD@0x122, CALLBACK_SETTING@0xbb, CONFIG@0xc62 and 196 more scripts. |
| `0x7707` | h_scene_off | med | investigation | An option this game's list leaves out: item 10 of its first page. A new profile starts with 1. Set by CONFIG1@0x2045, INITCONFIG0@0x30, LOADCONFIG@0x12; read by CONFIG1@0x1b5e. |
| `0x1136a` | game_cleared_bits | high | investigation | Bit 0 once the game was cleared. Set by GAMECLEAR@0x5ae, GAMESTART@0x0; read by GAMECLEAR@0x5b6, GAMESTART@0x9a0. |
| `0x1136c` | carry_over_data_stored | high | investigation | 1 once GAMECLEAR wrote what a new game can take over. Set by GAMECLEAR@0x5c0, GAMESTART@0x3; read by GAMECLEAR@0x65a, GAMESTART@0x98d. |
| `0x1136d` | new_game_carry_over_bits | high | investigation | What the new game takes over, new_game_option's 11 and up, bit 0 the first. Set by GAMESTART@0x64d; read by ALLMAP@0x42e6, GAMESTART@0xaf5, INITGAME@0xb2, SAVE@0x1268 and 1 more script. |
| `0x1136e` | new_game_switch_bits | high | investigation | The new game's switches, new_game_option's 21 and up: bit 0 クローンモード, the members of the play before fight along; bit 1 周回イベント, the events of a second play; bit 2 the enemies' levels have no upper limit; bit 3 the enemies' values are doubled. Set by GAMESTART@0x6a9; read by GAMESTART@0xafc, INITGAME@0xc0, LEAVECH@0x35, RECALLCH@0x35 and 1 more script. |
| `0x11370` | character_joined_marks | high | investigation | 1 for a member the play before ended with: クローンモード lets it fight. Set by GAMESTART@0xf39, UNITECH@0x28b, $2$SC5020@0x16a33; read by GAMECLEAR@0x876, GAMESTART@0xf43. |
| `0x113ee` | confirm_save_load | high | investigation | Option: asks before a save (bit 0) and a load (bit 1). Set by CONFIG1@0x2149, INITCONFIG0@0x20, LOADCONFIG@0xc; read by CONFIG1@0x1c29, INITCONFIG0@0x25, SAVE@0xd9d. |
| `0x113ef` | confirm_commands | high | investigation | Option: asks before the title (bit 0), quitting (bit 1) and the rest (bit 2). Set by CONFIG1@0x2199, INITCONFIG0@0x28, LOADCONFIG@0xf; read by CONFIG1@0xdbc, CONFIG2@0xd09, FIELD@0x15bd, INITCONFIG0@0x2d and 1 more script. |
| `0x113f0` | cursor_follow_bits | high | investigation | Option: the mouse cursor moves to a choice by itself: bit 0 a scene's choice, 1 the map and a town, 2 a battle's. Set by CONFIG1@0x1fe7, GAMESTART@0x6f3, INITCONFIG0@0x8, LOADCONFIG@0x3; read by ALLMAP@0x4be, BUNKI@0x289, CONFIG1@0x1b16, GAMESTART@0x712 and 5 more scripts. |
| `0x113f1` | screen_switch_initial_select | high | investigation | Option: 1 lets a screen open with nothing chosen. Set by CONFIG1@0x1fb2, GAMESTART@0x6ee, INITCONFIG0@0x18, LOADCONFIG@0x9; read by ALLMAP@0x4fc, BUNKI@0x26d, CGMODE@0x123, CGVIEWER@0xb2 and 55 more scripts. |
| `0x113f2` | autosave_off | high | investigation | Option: 1 stops the save the game makes itself on coming back to the world map. Set by CONFIG1@0x1f7c, INITCONFIG0@0x0, LOADCONFIG@0x0; read by ALLMAP@0x5aa, CONFIG1@0x1abb, INITCONFIG0@0x5. |
| `0x113f4` | live2d_off | low | investigation | An option this game's list leaves out: item 8 of its first page. Set by CONFIG1@0x200f; read by CONFIG1@0x1b2e. |
| `0x113f5` | effect_movie_off | low | investigation | An option this game's list leaves out: item 9 of its first page. Set by CONFIG1@0x202a; read by CONFIG1@0x1b46. |
| `0x113f8` | tutorials_off | high | investigation | 1 for a play without the tutorials, chosen as it begins. Set by GAMESTART@0x5e8 and 2 more scripts; read by GAMESTART@0x1608, SETTUTORIAL@0x5. |
| `0x113f9` | male_voice_off | high | investigation | Option: 1 mutes the men's voices in the scenes of the replay list. Set by CONFIG1@0x24e3, INITCONFIG3@0x8, LOADCONFIG@0x5c; read by CONFIG1@0x1e40, CONFIG2@0x1f3d, HISTORY@0xd3f, INIT2@0xad3 and 101 more scripts. |
| `0x113fa` | control_help_pad_only | med | investigation | 1 hides the picture of a pad's button on a screen's button. Set by CONFIGJOY@0xd41, INITCONFIG@0x12, LOADCONFIG@0x6b; read by ALLMAP@0x2b11, CGMODE@0x1179, CGVIEWER@0x1a27, CONFIG@0x383 and 40 more scripts. |
| `0x113fb` | shop_voice_off | high | investigation | Option: 1 mutes a shop's keeper. Set by CONFIG1@0x24fe, INITCONFIG3@0x10, LOADCONFIG@0x5f; read by CONFIG1@0x1e58, INITCONFIG3@0x15, SHOP@0x406. |
| `0x113fc` | save_comment_kept | high | investigation | Option: 1 keeps a slot's comment when it is saved over. Set by CONFIG1@0x1f97, INITCONFIG0@0x10, LOADCONFIG@0x6; read by CONFIG1@0x1ad3, INITCONFIG0@0x15, SAVE@0xf8e. |
| `0x113fd` | animations_off_bits | high | investigation | Option: the animations turned off: bit 0 a battle's actions, 1 the field's weather, 2 the walk on the world map and in a town, 3 the world map's background, 4 the menu's palette, 16 the rest. Set by CONFIG1@0x20dd, INITCONFIG1@0x30, LOADCONFIG@0x29; read by ALLMAP@0x169d, ANIME@0x49, BTLMAIN@0x1b1e, CONFIG1@0x1bd6 and 12 more scripts. |
| `0x113fe` | background_voice_off | high | investigation | Option: 1 leaves out the voices that repeat behind an event picture. Set by CONFIG1@0x2568, INITCONFIG3@0x18, LOADCONFIG@0x65; read by CONFIG1@0x1e96, CONFIG2@0x1e7f, GAMECLEAR@0x636, INIT2@0xa15 and 127 more scripts. |
| `0x113ff` | background_sound_off | high | investigation | Option: 1 leaves out the sounds that repeat behind an event picture. Set by CONFIG1@0x2527, INITCONFIG3@0x20, LOADCONFIG@0x62; read by CALLBACK_LOAD@0x84, CONFIG1@0x1e7e, INITCONFIG3@0x25, INITREGSOUND@0x34 and 3 more scripts. |
| `0x11401` | message_window_frame_off_bits | high | investigation | Option: 1 leaves the window's frame out, 2 its shadow. Set by CONFIG1@0x2380, INITCONFIG2@0x18, LOADCONFIG@0x4a; read by BUNKI@0xdad, CALLBACK_LOAD@0x342, CALLBACK_SETTING@0xdf, CONFIG@0xc86 and 194 more scripts. |
| `0x11402` | voice_continues_past_page | high | investigation | Option: 1 lets a voice go on when the next page has none. Set by CONFIG1@0x24ca, INITCONFIG3@0x0, LOADCONFIG@0x59; read by CONFIG1@0x1e2a, GAMECLEAR@0x1461, INITCONFIG3@0x5, NOVEL@0xaf8 and 188 more scripts. |
| `0x11403` | speaker_colour_bits | high | investigation | Option: 1 colours a speaker's text, 2 its edge, by character. Set by CONFIG1@0x22e2, INITCONFIG2@0x8, LOADCONFIG@0x44; read by CHECKCONFIG@0xbf, CONFIG@0xa87, CONFIG1@0x1d37, CONFIG2@0x1f88 and 135 more scripts. |
| `0x11404` | text_edge_on | high | investigation | Option: 1 draws the text's edge. Set by CONFIG1@0x22bd, INITCONFIG2@0x0, LOADCONFIG@0x41; read by CHECKCONFIG@0x116, CONFIG@0xade, CONFIG1@0x1d21, CONFIG2@0x1fdf and 135 more scripts. |
| `0x1140b` | pad_mode_bits | high | investigation | Option: bit 0 uses the pad, bit 1 its hat, as op map-joystick takes it. Set by CONFIG1@0x25f8, INITCONFIG5@0x0, LOADCONFIG@0x68; read by CONFIG1@0x1ef2, INITCONFIG5@0x5, SYSTEM5@0x271. |
| `0x1140f` | battle_switch_bits | med | investigation | The battle's own switches, 0 to begin with. Set by INITCONFIG1@0x20, LOADCONFIG@0x23; read by BTLMAIN@0x36c7, INITCONFIG1@0x25, RETRY@0x71a, SELACT@0xdbf and 1 more script. |
| `0x11bfa` | field_active | high | investigation | 1 while the field is on the screen, 0 on the world map and in a town. Set by ALLMAP@0x238, FIELD@0x110, TOWN@0x217; read by ALLMAP@0x22a, CALCREVISE@0xd56, CALCREVISE2@0x7ac, DEAL@0x336 and 164 more scripts. |
| `0x11bfb` | autosave_due | high | investigation | 1 while a save the game makes itself is due: ALLMAP makes it on coming back, unless autosave_off is set. Set by ALLMAP@0x52b, FIELD@0xb56; read by ALLMAP@0x524. |
| `0x11c12` | field_encounters_off | high | investigation | 1 for a visit in which no encounter comes. Set by ALLMAP@0x382, TOWN@0x287, MP011@0x556, MP066@0x664 and 6 more scripts; read by DRAWFRAME@0x78c, FIELD@0x152f. |
| `0x11c13` | field_leaving_off | high | investigation | 1 where 飛翔の耳飾り, the item that leads out of a dungeon, does not work. Set by ALLMAP@0x37d, TOWN@0x282, MP011@0x571, MP061@0x16fd and 44 more scripts; read by DRAWFRAME@0x766, FIELD@0x15a7. |
| `0x11c14` | field_frame_shown | high | investigation | 1 while the frame round the field is shown. Set by BTLEND@0x4b, FADEMAPFRAME@0x0, FIELD@0xaaf, MPEV231@0x689 and 1 more script; read by DRAWFIELD@0x120e, FADEMAPFRAME@0x8, FIELD@0x37a5, OBJACT@0x2a47 and 163 more scripts. |
| `0x11c15` | field_leader_hidden | high | investigation | 1 while the leader is neither drawn nor walked. Set by MP011@0x649, MP271@0x379, MP286@0x10c3, MPEV011@0x245 and 12 more scripts; read by DRAWCH@0x222, DRAWJUMP@0x610, DRAWWALK@0x23e, FIELD@0x462e. |
| `0x10b6e1` | auto_battle_on | high | investigation | AUTO: 1 while the members fight by their own rules. Set by ANIME@0x246b, BTLMAIN@0x36a9, FIELD@0x167d, MENU@0xe4e and 1 more script; read by ANIME@0x245d, BTLMAIN@0x8da, DRAWBTAUTO@0x1f, DRAWFRAME@0x747 and 3 more scripts. |
| `0x10b6e5` | speaker_met_marks | high | investigation | How far a speaker is known, in this and any play: bit 0 heard, and the bits by which the page chooses among its names. Set by TUMES@0x290, TUTORIAL@0x1047, CONFIG2@0x116e, CONFIGCV@0x88e and 105 more scripts; read by TUMES@0x295, TUTORIAL@0x104c, CONFIG2@0x1186, CONFIGCV@0x89f and 106 more scripts. |
| `0x10e1dd` | unit_known_flags | high | investigation | 1 once the unit was fought, kept in the shared profile: the book of enemies opens it. Set by ALLMAP@0x311, BTLMAIN@0x380e, SETINFO@0x2a3, TOWN@0x33f; read by BTLMAIN@0x381a, DRAWLABTIP@0x813, INFOEN@0xce8, SETINFO@0x2c0. |
| `0x10e5c5` | item_known_flags | high | investigation | 1 once it was held or seen used, kept in the shared profile: the book of items opens it. Set by ADDITEM@0x128, ALLMAP@0x349, BTLMAIN@0x3929, CALCREVISE@0x39e and 2 more scripts; read by ADDITEM@0x134, BTLMAIN@0x3940, CALCREVISE@0x3b5, DRAWLABTIP@0x9d3 and 3 more scripts. |
| `0x10fd36` | objective_states | high | investigation | SETFATE: bit 0 it has appeared, bit 1 it is closed, bit 2 it is done. Set by SETFATE@0x95; read by INFOFA@0xa16, MARKLAB@0x22, MARKSITE@0x22, SETFATE@0x32. |
| `0x12eeaf` | character_join_states | high | investigation | Bit 0 it can fight, bit 1 it is a member of the party in the story, bit 2 it came with クローンモード, bit 16 it is with the party now, bit 17 it can't come along for a while. Set by LEAVECH@0x43, ORGANIZEHEAL@0xfb9, RECALLCH@0x43, RESULT@0x594 and 1 more script; read by OBJACT@0x25d0, SCJUMP@0x27b2, TOWN@0x1bd1, ADDILL2@0x74 and 83 more scripts. |
| `0x14b55f` | character_skills_off | high | investigation | 1 for a skill turned off on the menu's page. Set by GAMESTART@0xd48, ORGANIZESKILL@0x15ce; read by GAMECLEAR@0x7e5, BTLMAIN@0x94e6, GLANCEUNIT@0x2b09, ORGANIZESKILL@0x15bc and 2 more scripts. |
| `0x164433` | item_obtained_flags | high | investigation | 1 once it was held in this play. Set by ADDITEM@0x100, GAMESTART@0xe18; read by GAMECLEAR@0x802, FISH@0x1a90, HARVEST@0x25e, HUNT@0x2f7f and 8 more scripts. |
| `0x17a734` | mission_states | high | investigation | Bit 0 the mission is shown, bit 1 it is done, bit 4 the player saw that. Set by CHECKMISSION@0x35c, MISSION@0xa8f; read by CHECKMISSION@0xbe, COUNTMISRECORD@0x3a, GETMISRECORD@0x59, MISSION@0x937. |
| `0x17a798` | mission_page_states | high | investigation | The same for a page. 0x100 its reward was taken. Set by CHECKMISSION@0x80; read by CHECKMISSION@0xd3, MISSION@0x625. |
| `0x17a7a2` | tutorial_seen_flags | high | investigation | 1 once the tutorial was shown. Set by GAMESTART@0xbe5, TUTORIAL@0x12c6; read by GAMECLEAR@0x77d, SETTUTORIAL@0x43. |
| `0x17ab8a` | objective_read_flags | high | investigation | 1 once the player looked at the objective: an unread one is marked as new. Set by INFOFA@0x184d; read by INFOFA@0x142c. |
| `0x17af72` | item_seen_marks | high | investigation | 1 once the player looked at it on the menu: one without it is marked as new. Set by GAMESTART@0xe22, ORGANIZEEQU@0x3355, ORGANIZEITEM@0x23f9; read by GAMECLEAR@0x807, ORGANIZEEQU@0x2b30, ORGANIZEITEM@0x1e19. |
| `0x17b742` | always_run | high | investigation | Option 常時俊足移動: 1 lets the leader run without a key held. Set by CONFIG1@0x2096, INITCONFIG1@0x8, LOADCONFIG@0x1a, ALLMAP@0x682 and 1 more script; read by CONFIG1@0x1b9c, FIELD@0xe56, INITCONFIG1@0xd, ALLMAP@0x695 and 1 more script. |
| `0x17b743` | random_encounters_off | high | investigation | Option ランダムエンカウントを無効: 1 stops the encounters that come while walking. Set by CONFIG1@0x20af, INITCONFIG1@0x10, LOADCONFIG@0x1d; read by CONFIG1@0x1bb2, FIELD@0x204d, INITCONFIG1@0x15. |
| `0x17deb7` | battle_message_waits_voice | high | investigation | Option: 1 lets a battle's message wait for its voice. Set by CONFIG1@0x2218, INITCONFIG1@0x40, LOADCONFIG@0x2f; read by BTLMAIN@0xa6df, CONFIG1@0x1caf, INITCONFIG1@0x45. |
| `0x17debf` | character_logic_off | med | investigation | 1 for a rule turned off on the member's page. Set by ORGANIZERTN@0xb6a; read by ORGANIZERTN@0xb58, RTN@0x162. |
| `0x17e6a4` | puzzle_seen_flags | med | investigation | 1 for a puzzle that was shown. Set by GAMESTART@0xed5, SLIDEPUZZLE@0x2dc; read by GAMECLEAR@0x81d, SLIDEPUZZLE@0x10df. |
| `0x17e70b` | load_restore_pending | high | investigation | 1 after a load, until the screen loaded into has drawn itself. Set by CALLBACK_LOAD@0x2a0; read by INIT2@0x4f8. |
| `0x17e721` | extras_room_active | high | investigation | 1 while the title's extras are open. Set by ROOM@0x0; read by GAMECLEAR@0x223, NOVEL@0x3b6, SYSTEM5@0x718, SC0000@0x223 and 184 more scripts. |
| `0x17e79b` | messages_off | med | investigation | 1 keeps SHOWPOP's notices from showing. Nothing outside the debugging scripts sets it. Set by ORGANIZE@0x9; read by FISH@0xd2a, GAMESTART@0xf51, HUNT@0x13c4, INITGAME@0x0 and 52 more scripts. |
| `0x1cb60c` | current_voice_muted | high | investigation | 1 if the page's voice is not to be heard. Set by CONFIG1@0x404d, CONFIG2@0x1f52, HISTORY@0xd54, INIT2@0xae8 and 100 more scripts; read by CONFIG1@0x4054, CONFIG2@0x1f59, HISTORY@0xd5b, INIT2@0xaef and 100 more scripts. |
| `0x1cc9a1` | scene_seen_block | high | investigation | 1 keeps a scene from marking anything as seen: a scene played from a list. Read by ADDITEM@0x10c, ADDSKILL@0x2a, BTLMAIN@0x388f, CALCREVISE@0x461 and 111 more scripts. |
| `0x1cc9ad` | tutorial_page_flags | med | investigation | What TUMES did with the page asked for. Set by TUMES@0x272, TUTORIAL@0x4eb; read by TUTORIAL@0x489. |
| `0x1cf089` | field_redraw_bits | med | investigation | What of the field is to be drawn again. Set by FIELD@0x19a8, OBJACT@0xc8, MP012@0x4b4, MP017@0xb1f and 285 more scripts; read by FIELD@0x1a33, SC4000@0x135e6, SC4050@0xd34d, SC4060@0xd77 and 11 more scripts. |
| `0x301482` | hunt_reward_taken_flags | med | investigation | 1 for one that was given. Set by SETHUNT@0x14, HUINIT@0x14c1; read by HUNT@0x1779. |
| `0x6c5cf3` | battler_flags | high | investigation | For each of the battle's twenty: its state. Bit 0 it takes part and bit 1 it stands; both are set for one who can act. Set by BTLMAIN@0x131, CALCDAMAGE@0x2e8, RETRY@0x87e; read by ANIME@0x1753, BTLMAIN@0x48c, CALCBTSKABI@0x45, CALCDAMAGE@0x65 and 23 more scripts. |
| `0x7aeb66` | installed_appends_mask | high | investigation | The append packages this start found, bit n for append n. Each append's AUTORUN sets its own bit. Set by GAMESTART@0xb, $1$AUTORUN@0x10d, $12$AUTORUN@0x116, $2$AUTORUN@0x108; read by ALLMAP@0x4399, GAMECLEAR@0x777, GAMESTART@0x6, SAVE@0xd47 and 2 more scripts. |
| `0x7aeb67` | chain_handled | high | investigation | 1 once a script of a hook chain has answered; the walk stops there. Set by ABINIT@0x2a2, ANIME@0x78, BFINIT@0x22, BTANINIT@0x2c and 131 more scripts; read by ANIME@0x93, BTLMAIN@0x5e6, SETBF@0x42, SETENC@0x42 and 3 more scripts. |
| `0x7aeecb` | debug_battle_mode | med | investigation | A developers' switch: a battle started from the debugging menu. Read by BTL@0x1f, BTLMAIN@0x4aa3, NOVEL@0x3a8, RTN@0xeb and 109 more scripts. |
| `0x7aeecc` | debug_world_active | med | investigation | A developers' switch of the debugging menu: 1 keeps SCJUMP from being asked and the profile from being written. Read by ADDITEM@0x113, ADDSKILL@0x31, ALLMAP@0x27c, BTL@0x56 and 119 more scripts. |
| `0x7aeecd` | debug_gallery_open | med | investigation | A developers' switch: 1 shows the whole gallery and replay list. Read by CGVIEWER@0xdf6, SETMEMOIR@0x197. |
| `0x7aeece` | debug_minigames_open | med | investigation | A developers' switch: 1 lets a minigame begin without the member it needs. Read by OBJACT@0x2399, TOWN@0x1bbc, MPEV013@0x161, MPEV026@0x226 and 28 more scripts. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x181253` | scene_kinds | low | investigation | SCINIT: 1 to 6 on 299 scenes. Nothing reads it. Set by SCINIT@0x5, $1$SCINIT@0x5, $2$SCINIT@0x5. |
| `0x183963` | scene_orders | low | investigation | SCINIT: 10 to 12 on 299 scenes. Nothing reads it. Set by SCINIT@0xa, $1$SCINIT@0xa, $2$SCINIT@0xa. |
| `0x1b36be` | profile_groups | low | investigation | CIINIT: 1 to 4. Nothing reads it. Set by CIINIT@0x1e. |
| `0x1b3aa6` | profile_sexes | low | investigation | CIINIT: 1 or 2. Nothing reads it. Set by CIINIT@0x23. |
| `0x673b71` | unit_unread_marks | low | investigation | EBINIT: 1 or 2 on 42 units. Nothing reads it. Set by $1$EBINIT@0xa, $2$EBINIT@0xa. |
| `0x775657` | skill_unread_marks | low | investigation | SKINIT: 2 to 6. Nothing reads it. Set by SKINIT@0xa, $1$SKINIT@0xf, $2$SKINIT@0xf. |
| `0x7765f7` | skill_unread_flags | low | investigation | SKINIT: 1 on seven skills. Nothing reads it. Set by SKINIT@0xf57. |
| `0x138e` | — | med | auto-shape | record-table[stride 5] |
| `0x2716` | — | med | auto-shape | record-table[stride 5] |
| `GS 0x3681` | — | med | auto-shape | record-table[stride 12] |
| `GS 0x3771` | — | med | auto-shape | record-table[stride 3] |
| `0x6644` | — | med | auto-shape | record-table[stride 3] |
| `0x670d` | — | med | auto-shape | record-table[stride 100] |
| `0x6edd` | — | med | auto-shape | record-table[stride 100] |
| `GS 0xdbc9` | — | med | auto-shape | record-table[stride 2] |
| `GS 0xdd7d` | — | med | auto-shape | record-table[stride 6] |
| `0x110b7b` | — | med | auto-shape | record-table[stride 5] |
| `0x179941` | — | med | auto-shape | record-table[stride 13] |
| `0x179e96` | — | low | auto-shape | index/counter? |
| `0x179e97` | — | low | auto-shape | index/counter? |
| `0x179e98` | — | med | auto-shape | current-entity-index? |
| `0x17e71d` | — | med | auto-shape | current-entity-index? |
| `0x1a0195` | — | med | auto-shape | record-table[stride 4] |
| `0x1be68a` | — | med | auto-shape | record-table[stride 200] |
| `0x1c05ca` | — | med | auto-shape | record-table[stride 200] |
| `0x1c250a` | — | med | auto-shape | record-table[stride 200] |
| `0x1c444a` | — | med | auto-shape | record-table[stride 200] |
| `0x1c6f92` | — | med | auto-shape | record-table[stride 2] |
| `0x1cca7b` | — | low | auto-shape | index/counter? |
| `0x21489c` | — | med | auto-shape | record-table[stride 100] |
| `0x216fac` | — | med | auto-shape | record-table[stride 100] |
| `0x2864f2` | — | med | auto-shape | record-table[stride 20] |
| `0x28b312` | — | med | auto-shape | record-table[stride 20] |
| `0x2ff896` | — | med | auto-shape | record-table[stride 3] |
| `0x30168f` | — | med | auto-shape | record-table[stride 30] |
| `0x301833` | — | med | auto-shape | record-table[stride 3] |
| `0x3018ab` | — | med | auto-shape | record-table[stride 12] |
| `0x301a13` | — | med | auto-shape | record-table[stride 12] |
| `0x301b7b` | — | med | auto-shape | record-table[stride 12] |
| `0x301ce3` | — | med | auto-shape | record-table[stride 12] |
| `0x301e73` | — | med | auto-shape | record-table[stride 30] |
| `0x3022c2` | — | low | auto-shape | index/counter? |
| `0x3022c4` | — | low | auto-shape | index/counter? |
| `0x3022c6` | — | low | auto-shape | index/counter? |
| `0x30239b` | — | med | auto-shape | record-table[stride 12] |
| `0x37ccfe` | — | med | auto-shape | record-table[stride 100] |
| `0x470f3e` | — | low | auto-shape | index/counter? |
| `0x6c5dcf` | — | med | auto-shape | record-table[stride 4] |
| `0x6c5e1f` | — | med | auto-shape | record-table[stride 14] |
| `0x6c5f37` | — | med | auto-shape | record-table[stride 2] |
| `0x6c6707` | — | med | auto-shape | record-table[stride 14] |
| `0x6c681f` | — | med | auto-shape | record-table[stride 14] |
| `0x6c6937` | — | med | auto-shape | record-table[stride 14] |
| `0x6cbb03` | — | med | auto-shape | record-table[stride 1000] |
| `0x6d4037` | — | med | auto-shape | record-table[stride 100] |
| `0x6d4807` | — | med | auto-shape | record-table[stride 100] |
| `0x79e771` | — | low | auto-shape | index/counter? |
| `0x7ada3b` | — | med | auto-shape | record-table[stride 3] |
