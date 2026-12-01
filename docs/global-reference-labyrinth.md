<!-- DO NOT EDIT -- generated from vm-map/globals-labyrinth.toml by tools/globals_build.py --build -->
# Global Variable Reference — labyrinth (generated)

10177 globals (731 curated, 9446 auto shape-inferred). Source of truth: `vm-map/globals-labyrinth.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[10000]

Built by: `boot`.

SCINIT scenes keyed by scene id, 0 to 6871 (334 base, 19 from $1$, 18 from $2$SCINIT): SCJUMP's rules choose one, SYSTEM4's pass plays its script. The played and seen cells are saved (scene_seen_flags also in the shared profile); the SCINIT arrays are not.

| field | global | address | type |
|---|---|---|---|
| script | scene_script_ids | `0xf02c6` | `int[10000]` |
| offer_context | scene_offer_contexts | `0xf29d6` | `int[10000]` |
| over_screen | scene_over_screen_flags | `0xf77f6` | `int[10000]` |
| played | scene_played_flags | `0xfc8` | `int[10000]` |
| seen | scene_seen_flags | `0x7bf82` | `int[10000]` |

### room_guide[20]

Built by: `boot`.

EUINIT guides of the extras room keyed by guide id, 1 to 3 (base, $1$, $2$): a character, a chance, a BGM, a picture, a background and five voices. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | room_guide_character_ids | `0x1116fc` | `int[20]` | |
| weight | room_guide_weights | `0x111710` | `int[20]` | |
| bgm | room_guide_bgm_tracks | `0x111724` | `int[20]` | `bgm_position` |
| picture | room_guide_pictures | `0x111738` | `int[20]` | pictures |
| background | room_guide_backgrounds | `0x11174c` | `int[20]` | pictures |
| voices | room_guide_voices | `0x111760` | `int[20][5]` | |

### cg_gallery_entry[10000]

Built by: `boot`.

CGINIT gallery cells keyed by 250 x tab + 10 x page + place (379 set; tabs 0 to 6 base, 20 from $1$, 21 from $2$CGINIT): a CG event and variation EVINIT composes, CGVIEWER's offsets and alternative unlocks. SETMEMOIR counts the passes seen. Not saved.

| field | global | address | type |
|---|---|---|---|
| event | cg_gallery_events | `0xfef4f` | `int[10000]` |
| variation | cg_gallery_variations | `0x10165f` | `int[10000]` |
| view_offset_x | cg_view_offset_x | `0x103d6f` | `int[10000]` |
| view_offset_y | cg_view_offset_y | `0x10647f` | `int[10000]` |
| alt_unlocks | cg_gallery_alt_unlocks | `0x108b8f` | `int[10000][3]` |

### replay[400]

Built by: `boot`.

SPINIT scene replays keyed by 10 x page + slot (49 set: pages 0 to 4 and 30 base, 10 from $1$, 11 from $2$SPINIT): a replay script or a movie, its kind and title. SETMEMOIR builds replay_seen_flags, by page and slot. Not saved.

| field | global | address | type |
|---|---|---|---|
| entry | replay_entries | `0x1108bc` | `int[400]` |
| kind | replay_kinds | `0x110a4c` | `int[400]` |
| title | replay_titles | `GS 0x3575` | `string[400]` |

### music[100]

Built by: `boot`.

MUINIT music room tracks keyed by track id, 1 to 38: the resource that unlocks it, the BGM it plays, its page, place and title. Not saved.

| field | global | address | type |
|---|---|---|---|
| unlock | music_unlock_resources | `0x110d97` | `int[100]` |
| bgm | music_bgm_numbers | `0x110dfb` | `int[100]` |
| page | music_pages | `0x110e5f` | `int[100]` |
| slot | music_slots | `0x110ec3` | `int[100]` |
| title | music_titles | `GS 0x3705` | `string[100]` |

### bgm_position[100]

Built by: `boot`.

SNINIT, by BGM track (an append's at its number + 60; 23 base): four cells passed to ops 0x35c and 0x35d when the track restarts. Not saved.

| field | global | address | type |
|---|---|---|---|
| positions | bgm_track_positions | `0x11156b` | `int[100][4]` |

### option_item[4000]

Built by: `boot`.

OPINIT1 options screen items keyed by 100 x page + item (75 set: pages 1 to 4, 6 to 13 and 31): the tab, its order, name and two help lines. The controls are keyed 200 x page + item (option_control). Not saved.

| field | global | address | type |
|---|---|---|---|
| tab | option_item_tabs | `0x1117c6` | `int[4000]` |
| sort_code | option_item_sort_codes | `0x112766` | `int[4000]` |
| name | option_item_names | `GS 0x3769` | `string[4000]` |
| descriptions | option_item_descriptions | `GS 0x4709` | `string[4000][2]` |

### option_control[8000]

Built by: `boot`.

OPINIT1's controls keyed by 200 x page + item (an option_item's page and item): the control kind, the slider's style, lowest and highest value and step. Not saved.

| field | global | address | type |
|---|---|---|---|
| control | option_item_controls | `0x113706` | `int[8000]` |
| gauge_style | option_item_gauge_styles | `0x115646` | `int[8000]` |
| minimum | option_item_minimums | `0x117586` | `int[8000]` |
| maximum | option_item_maximums | `0x1194c6` | `int[8000]` |
| step | option_item_steps | `0x11b406` | `int[8000]` |

### option_page[40]

Built by: `boot`.

OPINIT2 options screen pages keyed by page, 1 to 4 and 6 to 13: the order CONFIG1 sorts the pages in. Not saved.

| field | global | address | type |
|---|---|---|---|
| order | option_page_orders | `0x11d346` | `int[40]` |

### new_game_option[40]

Built by: `boot`.

GSINIT new-game options keyed by option id (1, 2, 11 to 14, 21 to 23, 31): the kind, the name and the two choices' help lines. The settings chosen are saved in new_game_difficulty, new_game_carry_over_bits, new_game_switch_bits and tutorials_off; the table is not.

| field | global | address | type |
|---|---|---|---|
| kind | new_game_option_kinds | `0x11d36e` | `int[40]` |
| name | new_game_option_names | `GS 0x6649` | `string[40]` |
| choice_lines | new_game_option_choice_lines | `GS 0x6671` | `string[40][2]` |

### objective[1000]

Built by: `boot`.

FAINIT objectives (INFOFA) keyed by objective id, 1 to 87 (83, 84 from $1$, 85 to 87 from $2$FAINIT): the name, the order and the played flags that open it (bit 0) and set bits 1 and 2. Not saved; SETFATE keeps the state in objective_states, which is saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | objective_sort_keys | `0x11d397` | `int[1000]` |
| required_flags | objective_required_flags | `0x11d77f` | `int[1000][3]` |
| forbidding_flags | objective_forbidding_flags | `0x11e337` | `int[1000][3]` |
| bit2_required_flags | objective_bit2_required_flags | `0x11eeef` | `int[1000][3]` |
| bit2_forbidding_flags | objective_bit2_forbidding_flags | `0x11faa7` | `int[1000][3]` |
| bit1_required_flags | objective_bit1_required_flags | `0x12065f` | `int[1000][3]` |
| bit1_forbidding_flags | objective_bit1_forbidding_flags | `0x121217` | `int[1000][3]` |
| name | objective_names | `GS 0x66c1` | `string[1000]` |
| state | objective_states | `0x80a84` | `int[1000]` |

### glossary_entry[1000]

Built by: `boot`.

VIINIT glossary entries (INFOVO, tab 0 of INFO's book) keyed by entry id, 1 to 99 and 111 to 115 ($1$VIINIT): the order, category, title, ten lines and the scene-seen conditions of each line. Not saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | glossary_sort_keys | `0x121dd0` | `int[1000]` |
| line_conditions | glossary_line_conditions | `0x1221b8` | `int[1000][60]` |
| category | glossary_categories | `0x130c18` | `int[1000]` |
| title | glossary_titles | `GS 0x7a49` | `string[1000]` |
| lines | glossary_lines | `GS 0x7e31` | `string[1000][10]` |
| unlocked | glossary_unlocked_flags | `0x4af6d3` | `int[1000]` |

### character_profile[1000]

Built by: `boot`.

CIINIT profiles (INFOCH, tab 1 of INFO's book) keyed by profile id, 1 to 34 (29 from $1$CIINIT): the order, category, frame, picture, name and five lines with their conditions and characters. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | profile_sort_keys | `0x131001` | `int[1000]` | |
| line_characters | profile_line_characters | `0x1313e9` | `int[1000][5]` | |
| line_conditions | profile_line_conditions | `0x132771` | `int[1000][15]` | |
| category | profile_categories | `0x136209` | `int[1000]` | |
| frame | profile_frames | `0x1365f1` | `int[1000]` | |
| picture | profile_pictures | `0x1369d9` | `int[1000]` | pictures |
| name | profile_names | `GS 0xa541` | `string[1000]` | |
| lines | profile_lines | `GS 0xa929` | `string[1000][5]` | |
| unlocked | profile_unlocked_flags | `0x4afabb` | `int[1000]` | |

### battle_info[1000]

Built by: `boot`.

BIINIT information topics (INFOBA, tab 5 of INFO's book) keyed by topic id, 1 to 182 (91, base only): the order, category, picture, name and seven lines. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | battle_info_sort_keys | `0x136dc2` | `int[1000]` | |
| category | battle_info_categories | `0x1371aa` | `int[1000]` | |
| picture | battle_info_pictures | `0x137592` | `int[1000]` | pictures |
| name | battle_info_names | `GS 0xbcb1` | `string[1000]` | |
| lines | battle_info_lines | `GS 0xc099` | `string[1000][7]` | |

### tutorial[1000]

Built by: `boot`.

TUINIT tutorials keyed by tutorial id, 1 to 25 and 101 ($1$TUINIT): where the tutorial window goes; the pages are TUMES's. Not saved.

| field | global | address | type |
|---|---|---|---|
| window_x | tutorial_window_x | `0x13797a` | `int[1000]` |
| window_y | tutorial_window_y | `0x137d62` | `int[1000]` |

### unit[1000]

Built by: `boot`.

EBINIT units keyed by unit id, 1..920 (212 base, $1$ 11, $2$ 11), with 23 base records for speakers who are no unit (sex and voice character only): the name and title, sort key, bestiary listing, race, sex, element, resistances, equipment, spells, eight skills, levels, the 12-column stat row with its growth and caps, rewards and drops, pictures, Live2D files, voices and routines (docs/labyrinth-data-tables.md, People: EBINIT). Not saved; INIT2 rebuilds it at every boot and load. UNITECH copies a character's start level, stats, caps, resistances, skills and title into saved per-character state on its first join, and SETEN a battle slot's each time it builds one, so a patch reaches characters who join later and every new slot.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x14518` | `string[1000]` | |
| title | unit_titles | `GS 0x14900` | `string[1000]` | |
| sort_key | unit_sort_keys | `0x3c0f84` | `int[1000]` | |
| bestiary_listed | unit_bestiary_listed | `0x3c136c` | `int[1000]` | |
| race | unit_races | `0x3c1754` | `int[1000]` | `race` |
| sex | unit_sexes | `0x138575` | `int[1000]` | |
| boss_class | unit_boss_classes | `0x3c1b3c` | `int[1000]` | |
| element | unit_elements | `0x3c230c` | `int[1000]` | `element` |
| resistances | unit_resistances | `0x3c26f4` | `int[1000][8]` | |
| default_attack_item | unit_default_attack_items | `0x3c4634` | `int[1000]` | `item` |
| exclusive_slot_mask | unit_exclusive_slot_masks | `0x3c4a1c` | `int[1000]` | |
| equippable_mask | unit_equippable_masks | `0x3c4e04` | `int[1000]` | |
| element_mask | unit_element_masks | `0x3c51ec` | `int[1000]` | |
| initial_equipment | unit_initial_equipment | `0x3c55d4` | `int[1000][5]` | `item` |
| initial_spells | unit_initial_spells | `0x3c695c` | `int[1000][3]` | `item` |
| skills | unit_skills | `0x3c7514` | `int[1000][8]` | `skill` |
| start_level | unit_start_levels | `0x3c9454` | `int[1000]` | |
| level_cap | unit_level_caps | `0x3c983c` | `int[1000]` | |
| auto_level_divisor | unit_auto_level_divisors | `0x3c9c24` | `int[1000]` | |
| exp_level_limit | unit_exp_level_limits | `0x3ca00c` | `int[1000]` | |
| base_stats | unit_base_stats | `0x3ca3f4` | `int[1000][12]` | |
| stat_growth | unit_stat_growth | `0x3cd2d4` | `int[1000][12]` | |
| stat_caps | unit_stat_caps | `0x3d01b4` | `int[1000][12]` | |
| exp_reward | unit_exp_rewards | `0x3d3094` | `int[1000]` | |
| drop_items | unit_drop_items | `0x3d347c` | `int[1000][5]` | `item` |
| drop_chances | unit_drop_chances | `0x3d4804` | `int[1000][5]` | |
| drop_required_flags | unit_drop_required_flags | `0x3d5b8c` | `int[1000][10]` | |
| drop_excluding_flags | unit_drop_excluding_flags | `0x3d829c` | `int[1000][5]` | |
| wide_picture | unit_wide_picture_flags | `0x3d9624` | `int[1000]` | |
| character | unit_character_ids | `0x3c1f24` | `int[1000]` | |
| field_object_type | unit_field_object_types | `0x3d9a0c` | `int[1000]` | `object_type` |
| move_routine | unit_move_routines | `0x3d9df4` | `int[1000]` | |
| battle_routine | unit_battle_routines | `0x3da1dc` | `int[1000]` | |
| sound | unit_sounds | `0x3b290c` | `int[1000]` | |
| voices | unit_voices | `0x3b2cf4` | `int[1000][40]` | |
| pictures | unit_pictures | `0x3bc934` | `int[1000][15]` | pictures |
| live2d_model | unit_live2d_models | `0x3c03cc` | `int[1000]` | |
| live2d_motion | unit_live2d_motions | `0x3c07b4` | `int[1000]` | |
| append_stamp | unit_append_stamps | `0x3c0b9c` | `int[1000]` | |

### speaker[1000]

Built by: `boot`.

CNINIT speakers keyed by speaker id, which is a unit id (1..118; 50 base, $1$ 21, $2$ 53): the full name, the name forms the plate shows and the CT picture; their sex (unit_sexes) and voice character, which every scene reads by speaker, are written by EBINIT (docs/labyrinth-data-tables.md, People: CNINIT). Not saved; every scene reads it for each line, so a patch reaches old saves.

| field | global | address | type | refers to |
|---|---|---|---|---|
| full_name | speaker_full_names | `GS 0xdc2d` | `string[1000]` | |
| name_forms | speaker_name_forms | `GS 0xe015` | `string[1000][6]` | |
| voice_character | speaker_voice_characters | `0x13895d` | `int[1000]` | |
| ct_picture | speaker_ct_pictures | `0x13818d` | `int[1000]` | pictures |

### voice_setting[1000]

Built by: `boot`.

CVINIT voice settings keyed by setting id, 0 ナレーション … 30 ($1$ adds 31, $2$ 32): the 設定 voice page's rows, their order, labels, sample voices and pictures, the speaker each stands for, and the default name colour and volume (docs/labyrinth-data-tables.md, People: CVINIT). Not saved; INIT2 copies the colours and volumes into voice_name_colors and voice_volumes, kept in the shared profile, where those are negative, and INITCONFIG4 resets them, so a patched default reaches a profile only where its value is negative or reset. voice_settings_by_character, which CVINIT writes too, is keyed by voice character, not by setting, and is not a field.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name_color | voice_setting_name_colors | `0x13912d` | `int[1000]` | |
| default_volume | voice_setting_default_volumes | `0x139515` | `int[1000]` | |
| speaker | voice_setting_speakers | `0x139900` | `int[1000]` | `speaker` |
| sort_key | voice_setting_sort_keys | `0x139ce8` | `int[1000]` | |
| sample_voice | voice_setting_sample_voices | `0x13a0d0` | `int[1000]` | |
| pictures | voice_setting_pictures | `0x13a4b8` | `int[1000][2]` | pictures |
| labels | voice_setting_labels | `GS 0xf785` | `string[1000][3]` | |
| description | voice_setting_descriptions | `GS 0x1033d` | `string[1000]` | |

### style[3000]

Built by: `boot`.

COINIT styles (スタイル) keyed 30 × character + style, styles 1..29 (45 base, $1$ 631, $2$ 1591): the name and labels, the sort key, the 情報 listing, and the pictures, voices and Live2D files that replace the unit's (docs/labyrinth-data-tables.md, People: COINIT). Not saved; SETCOS copies a style's files into the battle slot each time it runs, so a patch reaches every new slot; which styles a character has is saved (character_styles_owned, roster_styles).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | style_names | `GS 0x158a1` | `string[3000]` | |
| labels | style_labels | `GS 0x16459` | `string[3000][3]` | |
| sort_key | style_sort_keys | `0x3dadb8` | `int[3000]` | |
| info_listed | style_info_listed | `0x3db970` | `int[3000]` | |
| pictures | style_pictures | `0x3dc528` | `int[3000][15]` | pictures |
| voices | style_voices | `0x3e74f0` | `int[3000][40]` | |
| live2d_model | style_live2d_models | `0x4049b0` | `int[3000]` | |
| live2d_motion | style_live2d_motions | `0x405568` | `int[3000]` | |
| wide_picture | style_wide_picture_flags | `0x406120` | `int[3000]` | |

### bond[400]

Built by: `boot`.

DUINIT bonds (天縁の絆 and its kind) keyed by bond id, 1..34 for unit pairs and 301..307 for element pairs (36 base, $1$ 30 and 31, $2$ 32..34), five levels each: the pair, the order they are tried in, each level's points, names, descriptions, nine stat bonuses, 痛打 and 発動率 bonuses and three skills (docs/labyrinth-data-tables.md, People: DUINIT). Not saved; CALCREVISE works a slot's bond out each time it runs, so a patch reaches old saves; the points earned (bond_points) are saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character_pair | bond_character_pairs | `0x4a02fa` | `int[400][2]` | `unit` |
| element_pair | bond_element_pairs | `0x4a061a` | `int[400][2]` | `element` |
| sort_key | bond_sort_keys | `0x4a093a` | `int[400]` | |
| level_points | bond_level_points | `0x4a0aca` | `int[400][5]` | |
| level_stats | bond_level_stats | `0x4a129a` | `int[400][45]` | |
| level_critical_bonuses | bond_level_critical_bonuses | `0x4a58ea` | `int[400][5]` | |
| level_activation_bonuses | bond_level_activation_bonuses | `0x4a60ba` | `int[400][5]` | |
| level_skills | bond_level_skills | `0x4a688a` | `int[400][15]` | `skill` |
| names | bond_names | `GS 0x1ff09` | `string[400][5]` | |
| descriptions | bond_descriptions | `GS 0x206d9` | `string[400][5]` | |

### class_change[1]

Built by: `class_change`.

What a title change gives, as CALCCC adds it up for current_character_id (docs/labyrinth-data-tables.md, People: CCINIT): it zeroes the block, runs every slot of ccinit_chain_script_ids (CCINIT, then $1$CCINIT and $2$CCINIT) and applies the block to the character when a rule fired. A rule fires once (bit 0 of character_class_change_state[character][column]) when the character's level reaches its level (15, 30, 50 or 99); it takes the title when its level beats the level so far. No data file edits it: it is the sum of the rules that fire, rebuilt on every call. The rules themselves are CCINIT's code, which an OMS patch changes.

| field | global | address | type |
|---|---|---|---|
| title | class_change_title_out | `GS 0x158a0` | `string` |
| title_level | class_change_title_level | `0x3da9ac` | `int` |
| resistance_deltas | class_change_resistance_deltas | `0x3da9ad` | `int[8]` |
| stat_deltas | class_change_stat_deltas | `0x3da9b5` | `int[12]` |
| stat_cap_deltas | class_change_stat_cap_deltas | `0x3da9c2` | `int[12]` |
| skill_learn_flags | class_change_skill_learn_flags | `0x3da9cf` | `int[1000]` |

### item[5000]

Built by: `boot`.

ITINIT items keyed by item id, 1 to 4125 (463 base; 34 and 34 from $1$ and $2$ITINIT): name, texts, category, rank, ranges, element, affinity changes, wearers, conditions, granted skill, stats (12 columns, no ＣＰ), recovery, battle animation, prices. Not saved; item_stock, item_obtained_flags and item_known_flags (saved) hold what the player has.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x18781` | `string[5000]` | |
| short_line | item_short_lines | `GS 0x19b09` | `string[5000]` | |
| book_text | item_book_texts | `GS 0x1ae91` | `string[5000][3]` | |
| sort_key | item_sort_keys | `0x406cda` | `int[5000]` | |
| rank | item_ranks | `0x408062` | `int[5000]` | |
| category | item_categories | `0x4093ea` | `int[5000]` | `item_category` |
| book | item_book_flags | `0x40a772` | `int[5000]` | |
| not_carried | item_not_carried_flags | `0x40bafa` | `int[5000]` | |
| least_range | item_least_ranges | `0x40ce82` | `int[5000]` | |
| greatest_range | item_greatest_ranges | `0x40e20a` | `int[5000]` | |
| element | item_elements | `0x40f592` | `int[5000]` | `element` |
| affinity_changes | item_affinity_changes | `0x41091a` | `int[5000][8]` | |
| wearers | item_wearers | `0x41a55a` | `int[5000][5]` | `unit` |
| race_mask | item_race_masks | `0x420702` | `int[5000]` | |
| outfit_mask | item_outfit_masks | `0x421a8a` | `int[5000]` | |
| attack_conditions | item_attack_conditions | `0x42419a` | `int[5000][30]` | |
| worn_conditions | item_worn_conditions | `0x448b8a` | `int[5000][30]` | |
| skill | item_skills | `0x46d57a` | `int[5000]` | `skill` |
| stats | item_stats | `0x46e902` | `int[5000][12]` | |
| extra_bonus | item_extra_bonuses | `0x47d362` | `int[5000]` | |
| recovery | item_recoveries | `0x47e6ea` | `int[5000][3]` | |
| battle_animation | item_battle_animations | `0x48350a` | `int[5000]` | `battle_animation` |
| prices | item_prices | `0x484892` | `int[5000][3]` | |
| stock | item_stock | `0x9b5a4` | `int[5000]` | |
| obtained | item_obtained_flags | `0x9c92c` | `int[5000]` | |
| known | item_known_flags | `0x7ea7a` | `int[5000]` | |

### item_category[28]

Built by: `boot`.

AFINIT's item categories 0..27 (基本 to 精装): name, icon frame, equipment slot. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | item_category_names | `GS 0x20ed1` | `string[28]` |
| icon | item_category_icons | `0x4a80d8` | `int[28]` |
| slot_mask | item_category_slot_masks | `0x4a8100` | `int[28]` |

### skill[1000]

Built by: `boot`.

SKINIT skills keyed by skill id, 1 to 988 (535 base; 19 and 32 from $1$ and $2$SKINIT): name, texts, category, ranges, element, area, conditions, stats, recovery, bundled skills, union units, battle animation, area pictures and sound. Not saved; skill_known_flags and each character's learned skills are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | skill_names | `GS 0x1e929` | `string[1000]` | |
| short_line | skill_short_lines | `GS 0x1ed11` | `string[1000]` | |
| book_text | skill_book_texts | `GS 0x1f0f9` | `string[1000][3]` | |
| sort_key | skill_sort_keys | `0x489a9b` | `int[1000]` | |
| rank_one | skill_rank_one_ids | `0x489e83` | `int[1000]` | `skill` |
| category | skill_categories | `0x48a653` | `int[1000]` | `skill_category` |
| book | skill_book_flags | `0x48ae23` | `int[1000]` | |
| bundled_skills | skill_bundled_skills | `0x48b5f3` | `int[1000][5]` | `skill` |
| least_range | skill_least_ranges | `0x48c97b` | `int[1000]` | |
| greatest_range | skill_greatest_ranges | `0x48cd63` | `int[1000]` | |
| holder_units | skill_holder_units | `0x48d14b` | `int[1000][5]` | `unit` |
| weapon_category_mask | skill_weapon_category_masks | `0x48e4d3` | `int[1000]` | |
| area_target | skill_area_targets | `0x48e8bb` | `int[1000]` | |
| area_shape | skill_area_shapes | `0x48eca3` | `int[1000]` | |
| element_plus_one | skill_elements | `0x48f08b` | `int[1000]` | `element` (value − 1) (1 names record 0) |
| conditions | skill_conditions | `0x48f473` | `int[1000][30]` | |
| stats | skill_stats | `0x4969a3` | `int[1000][12]` | |
| extra_bonus | skill_extra_bonuses | `0x499883` | `int[1000]` | |
| recovery | skill_recoveries | `0x499c6b` | `int[1000][3]` | |
| exp_reward | skill_exp_rewards | `0x49a823` | `int[1000]` | |
| context_bits | skill_context_bits | `0x49ac0b` | `int[1000]` | |
| chance | skill_chances | `0x49b3db` | `int[1000]` | |
| battle_animation | skill_battle_animations | `0x49b7c3` | `int[1000]` | `battle_animation` |
| union_units | skill_union_units | `0x49cb4b` | `int[1000][2]` | `unit` |
| area_pictures | skill_area_pictures | `0x49e2bb` | `int[1000][4]` | pictures |
| area_sound | skill_area_sounds | `0x49f25b` | `int[1000]` | |
| field_movie | skill_field_movies | `0x49f643` | `int[1000]` | |
| known | skill_known_flags | `0x7fe02` | `int[1000]` | |

### skill_category[15]

Built by: `boot`.

AFINIT's skill categories 1..14 (移動 to 援護): name and icon frame. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | skill_category_names | `GS 0x20ef9` | `string[15]` |
| icon | skill_category_icons | `0x4a8150` | `int[15]` |

### condition[30]

Built by: `boot`.

ILINIT conditions keyed by condition id, 1 to 27 (26 conditions, base only), each with levels Ⅰ..Ⅴ: level names and texts, race group, ward skill, flags, icon, turns, stat and 痛打 changes, per-turn recovery. Not saved; a slot's levels lie in the saved range (G[0x75a29]).

| field | global | address | type | refers to |
|---|---|---|---|---|
| level_names | condition_level_names | `GS 0x1fcb1` | `string[30][5]` | |
| level_texts | condition_level_texts | `GS 0x1fd47` | `string[30][15]` | |
| group | condition_groups | `0x49fa2d` | `int[30]` | |
| ward_skill | condition_ward_skills | `0x49fa4b` | `int[30]` | `skill` |
| unrestricted | condition_unrestricted_flags | `0x49fa69` | `int[30]` | |
| recover | condition_recover_flags | `0x49fa87` | `int[30]` | |
| icon | condition_icons | `0x49faa5` | `int[30]` | |
| turns | condition_turns | `0x49fac3` | `int[30][5]` | |
| stat_changes | condition_stat_changes | `0x49fb59` | `int[30][45]` | |
| critical_changes | condition_critical_changes | `0x4a009f` | `int[30][5]` | |
| turn_recoveries | condition_turn_recoveries | `0x4a0135` | `int[30][15]` | |

### element[8]

Built by: `boot`.

The elements 0..7 of INIT2 (無属 to 暗黒), the columns of an element row. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | element_names | `GS 0x20ebd` | `string[8]` |

### race[16]

Built by: `boot`.

AFINIT's races 1..15 (人間 to 神格) and their percent per condition group. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | race_names | `GS 0x20ea9` | `string[16]` |
| condition_percents | race_condition_percents | `0x4a8006` | `int[16][10]` |

### affinity_level[12]

Built by: `boot`.

AFINIT's affinity levels 0..11 (激弱 to 吸収): name and damage percent. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | affinity_level_names | `GS 0x20ec5` | `string[12]` |
| percent | affinity_level_percents | `0x4a7ffa` | `int[12]` |

### battle_animation[1000]

Built by: `boot`.

BTANINIT2 battle animations keyed by animation id, 1 to 768 (328 base; 7 and 13 from $1$ and $2$BTANINIT2): six parts' effects and times and the length; BTANINIT fills the parts on demand. Not saved.

| field | global | address | type |
|---|---|---|---|
| part_effects | battle_animation_part_effects | `0x4a889e` | `int[1000][6]` |
| part_times | battle_animation_part_times | `0x4aa00e` | `int[1000][6]` |
| length | battle_animation_lengths | `0x4ab77e` | `int[1000]` |

### routine[1000]

Built by: `boot`.

RTINIT unit routines keyed by routine id, 1 to 999 (174 base; 5 and 11 from $1$ and $2$RTINIT; 106 with battle steps), up to 50 steps each: MVRTN walks the move half, BTRTN the battle half. Not saved; each slot's routines G[0x77d51] and G[0x77e7d] are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| move_providers | routine_move_providers | `0x1416c6` | `int[1000][50]` | |
| move_chances | routine_move_chances | `0x14da16` | `int[1000][50]` | |
| move_first_params | routine_move_first_params | `0x159d66` | `int[1000][50]` | |
| move_second_params | routine_move_second_params | `0x1660b6` | `int[1000][50]` | |
| move_third_params | routine_move_third_params | `0x172406` | `int[1000][50]` | |
| move_use_limits | routine_move_use_limits | `0x196df6` | `int[1000][50]` | |
| move_required_flags | routine_move_required_flags | `0x1a3146` | `int[1000][150]` | |
| move_forbidden_flags | routine_move_forbidden_flags | `0x1c7b36` | `int[1000][150]` | |
| battle_providers | routine_battle_providers | `0x1ec526` | `int[1000][50]` | |
| battle_chances | routine_battle_chances | `0x1f8876` | `int[1000][50]` | |
| battle_skills | routine_battle_skills | `0x204bc6` | `int[1000][50]` | `skill` |
| battle_use_limits | routine_battle_use_limits | `0x241c56` | `int[1000][50]` | |
| battle_required_flags | routine_battle_required_flags | `0x24dfa6` | `int[1000][150]` | |
| battle_forbidden_flags | routine_battle_forbidden_flags | `0x272996` | `int[1000][150]` | |

### world_area[100]

Built by: `boot`.

AMINIT2's world areas keyed by area id: 13 areas, ids 2 to 14 (base 2..11 and 14; $1$ 12, 13). Kind 1 is a labyrinth, 2 the town (area 2). The sort key and destination are AMINIT's (world_area_setting); which areas are open is saved state (world_area_states).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | world_area_names | `GS 0x20f2c` | `string[100]` | |
| banner | world_area_banners | `0x63566e` | `int[100]` | pictures |
| picture | world_area_pictures | `0x6356d2` | `int[100]` | pictures |
| kind | world_area_kinds | `0x63579a` | `int[100]` | |
| map_x | world_area_map_x | `0x635862` | `int[100]` | |
| map_y | world_area_map_y | `0x6358c6` | `int[100]` | |

### world_area_setting[100]

Built by: `world_map`.

AMINIT's per-area settings, keyed by area id: ALLMAP clears all but bit 0 of each state and walks aminit_chain_script_ids, and AMINIT writes the sort key, the destination (a labyrinth) and state 3 where the area's story flags hold. AMINIT writes it on each walk, and its tests are AMINIT's code, which an OMS patch changes. state is saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | world_area_sort_keys | `0x635736` | `int[100]` |
| destination | world_area_destinations | `0x6357fe` | `int[100]` |
| state | world_area_states | `0xe3fc9` | `int[100]` |

### ornament[100]

Built by: `boot`.

WDINIT's world map ornaments keyed by ornament id: 12, ids 1..10, 14, 15, base only: picture, size, animation, move, and the story flags that show or hide one. SETORN lists them for ALLMAP, DRAWORN draws them. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | ornament_pictures | `0x63592a` | `int[100]` | pictures |
| width | ornament_widths | `0x63598e` | `int[100]` | |
| height | ornament_heights | `0x6359f2` | `int[100]` | |
| frame_columns | ornament_frame_columns | `0x635a56` | `int[100]` | |
| frame_rows | ornament_frame_rows | `0x635aba` | `int[100]` | |
| frame_count | ornament_frame_counts | `0x635b1e` | `int[100]` | |
| animation_length | ornament_animation_lengths | `0x635b82` | `int[100]` | |
| scale | ornament_scales | `0x635be6` | `int[100]` | |
| order | ornament_orders | `0x635c4a` | `int[100]` | |
| layer | ornament_layer_flags | `0x635cae` | `int[100]` | |
| draw_mode | ornament_draw_modes | `0x635d12` | `int[100]` | |
| x | ornament_x | `0x635d76` | `int[100]` | |
| y | ornament_y | `0x635dda` | `int[100]` | |
| move_x | ornament_move_x | `0x635e3e` | `int[100]` | |
| move_y | ornament_move_y | `0x635ea2` | `int[100]` | |
| move_length | ornament_move_lengths | `0x635f06` | `int[100]` | |
| pauses | ornament_pauses | `0x635f6a` | `int[100][2]` | |
| required_flags | ornament_required_flags | `0x636032` | `int[100][5]` | |
| barring_flags | ornament_barring_flags | `0x636226` | `int[100][5]` | |

### town_setting[1]

Built by: `town`.

SIINIT's settings of the town in play (world_area_in_play; area 2 only): its music and background. Not saved: TOWN clears them and walks siinit_chain_script_ids on every pass.

| field | global | address | type | refers to |
|---|---|---|---|---|
| bgm | town_bgm | `0x63641b` | `int` | |
| background | town_background | `0x63641a` | `int` | pictures |

### town_site[30]

Built by: `town`.

SIINIT's sites of the town in play, keyed by site id, 1 to 12 for area 2: picture and place, the script DEAL runs, the shop, the screen's pictures, keeper and voices, a labyrinth, and the story flags that show or hide one. Not saved: TOWN clears the integer cells and walks siinit_chain_script_ids on every pass (TOWN@0x210..0x2a2).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | town_site_names | `GS 0x20f90` | `string[30]` | |
| picture | town_site_pictures | `0x63641c` | `int[30]` | pictures |
| x | town_site_x | `0x63643a` | `int[30]` | |
| y | town_site_y | `0x636458` | `int[30]` | |
| script | town_site_scripts | `0x636476` | `int[30]` | |
| shop | town_site_shops | `0x636494` | `int[30]` | |
| scene_pictures | town_site_scene_pictures | `0x6364b2` | `int[30][2]` | pictures |
| keeper | town_site_keepers | `0x6364ee` | `int[30]` | |
| voices | town_site_voices | `0x63650c` | `int[30][7]` | |
| labyrinth | town_site_labyrinths | `0x6365de` | `int[30]` | |
| required_flags | town_site_required_flags | `0x6365fc` | `int[30][2]` | |
| barring_flags | town_site_barring_flags | `0x636638` | `int[30][2]` | |

### shop_offer[200]

Built by: `mart`.

SHINIT's offers of the shop in play (shop_in_play, shop 1), keyed by slot, 1 to 89 and $2$SHINIT's 90 to 107: an item and its price, gated by the clear count and story flags as SHINIT writes it. Not saved: MART clears and loads them each visit and keeps no record of a purchase.

| field | global | address | type | refers to |
|---|---|---|---|---|
| item | shop_offer_items | `0x637b1a` | `int[200]` | `item` |
| price | shop_offer_prices | `0x637be2` | `int[200]` | |

### recipe[1000]

Built by: `boot`.

ALINIT recipes keyed by recipe id: the furnace's 1 to 66 (base) and the workshop's 501 to 725 (155 base, 24 from $1$, 25 from $2$): an item made from up to five ingredients, gated by story flags and a party character's level unless open after a clear, and a cost for the workshop's. The barring flags are read but never written. Nothing of it is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| output | recipe_outputs | `0x637cb6` | `int[1000]` | `item` |
| ingredient_items | recipe_ingredient_items | `0x63809e` | `int[1000][5]` | `item` |
| ingredient_counts | recipe_ingredient_counts | `0x639426` | `int[1000][5]` | |
| required_flags | recipe_required_flags | `0x63a7ae` | `int[1000][3]` | |
| barring_flags | recipe_barring_flags | `0x63b366` | `int[1000][3]` | |
| character | recipe_characters | `0x63bf1e` | `int[1000]` | `unit` |
| character_min_level | recipe_character_min_levels | `0x63c306` | `int[1000]` | |
| open_after_clear | recipe_open_after_clear | `0x63c6ee` | `int[1000]` | |
| cost | recipe_costs | `0x63cad6` | `int[1000]` | |

### equipment_growth[5000]

Built by: `boot`.

IMINIT's growth of an equipment item, keyed by item id, 1001 to 2768 (215 base, 29 from $1$, 29 from $2$): the levels it has, a price and materials a level, twelve values and a replacement a level. The level reached is saved; the table is not.

Record r is record r of `item`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| levels | equipment_growth_levels | `0x4b395f` | `int[5000][11]` | |
| skills | equipment_growth_skills | `0x4c1037` | `int[5000][10]` | |
| stat_bonuses | equipment_growth_stat_bonuses | `0x4cd387` | `int[5000][80]` | |
| param_bonuses | equipment_growth_param_bonuses | `0x52ee07` | `int[5000][120]` | |
| extra_values | equipment_growth_extra_values | `0x5c15c7` | `int[5000][10]` | |
| material_items | equipment_growth_material_items | `0x5d9c67` | `int[5000][5]` | `item` |
| material_counts | equipment_growth_material_counts | `0x5dfe0f` | `int[5000][50]` | |
| prices | equipment_growth_prices | `0x61ce9f` | `int[5000][10]` | |
| level_reached | equipment_growth_levels_reached | `0xa03c4` | `int[5000]` | |

### fortune[100]

Built by: `boot`.

ORINIT's fortunes keyed by fortune id: 15, ids 1..3, 11..13 and 21..29, base only, five kinds in three grades, sold by AUGURATE at the 占い屋: name, texts, effects, order and price. The uses left are saved (fortune_uses_left); the table is not.

| field | global | address | type |
|---|---|---|---|
| name | fortune_names | `GS 0x20fae` | `string[100]` |
| texts | fortune_texts | `GS 0x21012` | `string[100][3]` |
| effects | fortune_effects | `0x63cebf` | `int[100][10]` |
| order | fortune_orders | `0x63d2a7` | `int[100]` |
| price | fortune_prices | `0x63d30b` | `int[100]` |
| uses_left | fortune_uses_left | `0x80a20` | `int[100]` |

### labyrinth[100]

Built by: `boot`.

STINIT2's labyrinth names keyed by labyrinth id: 13 named, 2..14 (docs/labyrinth-data-tables.md, Stages, their maps and the field). A stage's labyrinth is stage_catalog's labyrinth_id; labyrinth -1, the event battles 901..907, has no name.

| field | global | address | type |
|---|---|---|---|
| name | labyrinth_names | `GS 0x10727` | `string[100]` |

### stage_catalog[1000]

Built by: `boot`.

STINIT2's stage catalog keyed by stage id, the id current_stage_id and the stage scope take: 106 stages, ids 11..907 (base 95, $1$ 5, $2$ 6). CHECKSTAGE opens them, SELSTAGE lists them, FIELD reads the labyrinth, floor, sortie limit and cleared row.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | stage_display_names | `GS 0x1079b` | `string[1000]` | |
| labyrinth_id | stage_labyrinth_ids | `0x13bcec` | `int[1000]` | `labyrinth` |
| floor_number | stage_floor_numbers | `0x13c0d4` | `int[1000]` | |
| prerequisite_labyrinth_id | stage_prerequisite_labyrinth_ids | `0x13c4bc` | `int[1000]` | `labyrinth` |
| prerequisite_floor_number | stage_prerequisite_floor_numbers | `0x13c8a4` | `int[1000]` | |
| required_story_flags | stage_required_story_flag_ids | `0x13cc8c` | `int[1000][7]` | |
| forbidden_story_flags | stage_forbidden_story_flag_ids | `0x13e7e4` | `int[1000][7]` | |
| select_number | stage_select_numbers | `0x14033c` | `int[1000]` | |
| treat_as_cleared | stage_treat_as_cleared_flags | `0x140724` | `int[1000]` | |
| event_entry_flag | stage_event_entry_flags | `0x140b0c` | `int[1000]` | |
| sortie_limit | stage_sortie_limits | `0x140ef4` | `int[1000]` | |
| sort_key | stage_sort_keys | `0x1412dc` | `int[1000]` | |

### stage_object[50]

Built by: `stage`.

The current stage's map objects, slots 1 to 48 written. STINIT, then each append's $n$STINIT, write them with the rest of the stage after SETSTAGE clears them (SETSTAGE@0x0..0x148). A slot's kind is an OBINIT kind (the object_type table). A data file reaches it through the stage scope.

| field | global | address | type | refers to |
|---|---|---|---|---|
| tile_x | stage_object_tile_x | `0x13acf0` | `int[50]` | |
| tile_y | stage_object_tile_y | `0x13ad22` | `int[50]` | |
| type_id | stage_object_type_ids | `0x13ad54` | `int[50]` | `object_type` |
| base_value | stage_object_base_value | `0x13ad86` | `int[50]` | |
| primary_param | stage_object_primary_param | `0x13adb8` | `int[50]` | |
| secondary_param | stage_object_secondary_param | `0x13adea` | `int[50]` | |
| reinforcement_interval_turns | stage_object_reinforcement_interval_turns | `0x13ae1c` | `int[50]` | |
| reinforcement_spawn_limit | stage_object_reinforcement_spawn_limit | `0x13ae4e` | `int[50]` | |
| difficulty_mask | stage_object_difficulty_mask | `0x13ae80` | `int[50]` | |
| required_story_flags | stage_object_required_story_flags | `0x13aeb2` | `int[50][7]` | |
| forbidden_story_flags | stage_object_forbidden_story_flags | `0x13b010` | `int[50][5]` | |
| use_story_flags_by_side | stage_object_use_story_flags_by_side | `0x13b10a` | `int[50][5]` | |

### stage_enemy[50]

Built by: `stage`.

The current stage's enemy slots, 1 to 44 written. STINIT and the appends' fragments write them after SETSTAGE clears all 50. FIELD label_5b2f admits a slot; FIELD@0x993..0xce3 places the admitted slots and FIELD@0xd645..0xd70e spawns them from their objects; SETEN sets a unit's level bounds and routines. SELSTAGE previews them. A data file reaches it through the stage scope.

| field | global | address | type | refers to |
|---|---|---|---|---|
| spawn_tile_x | stage_enemy_spawn_tile_x | `0x13b204` | `int[50]` | |
| spawn_tile_y | stage_enemy_spawn_tile_y | `0x13b236` | `int[50]` | |
| spawn_object_slot | stage_enemy_spawn_object_slot | `0x13b268` | `int[50]` | |
| side_id | stage_enemy_side_ids | `0x13b29a` | `int[50]` | |
| difficulty_mask | stage_enemy_difficulty_mask | `0x13b2cc` | `int[50]` | |
| excluded_runs_mask | stage_enemy_excluded_runs_mask | `0x13b2fe` | `int[50]` | |
| random_selection_weight | stage_enemy_random_selection_weight | `0x13b362` | `int[50]` | |
| unit_id | stage_enemy_unit_id | `0x13b394` | `int[50]` | `unit` |
| min_level | stage_enemy_min_level | `0x13b3c6` | `int[50]` | |
| max_level | stage_enemy_max_level | `0x13b3f8` | `int[50]` | |
| auto_level_scale_divisor | stage_enemy_auto_level_scale_divisor | `0x13b42a` | `int[50]` | |
| movement_routine_ids | stage_enemy_movement_routine_ids | `0x13b45c` | `int[50][3]` | |
| battle_routine_ids | stage_enemy_battle_routine_ids | `0x13b4f2` | `int[50][3]` | |
| required_story_flags | stage_enemy_required_story_flags | `0x13b588` | `int[50][7]` | |
| forbidden_story_flags | stage_enemy_forbidden_story_flags | `0x13b6e6` | `int[50][5]` | |

### stage_deploy_point[20]

Built by: `stage`.

The current stage's deployment points, 1 to 12 written, where FIELD and FELLOWDECK put the party; STINIT and the appends' fragments write them after SETSTAGE clears them. A data file reaches it through the stage scope.

| field | global | address | type |
|---|---|---|---|
| tile_x | stage_deploy_point_tile_x | `0x13b7e0` | `int[20]` |
| tile_y | stage_deploy_point_tile_y | `0x13b7f4` | `int[20]` |
| unit_id | stage_deploy_point_unit_ids | `0x13b808` | `int[20]` |
| first_visit_only | stage_deploy_point_first_visit_only | `0x13b81c` | `int[20]` |
| required_story_flags | stage_deploy_point_required_story_flags | `0x13b830` | `int[20][5]` |
| forbidden_story_flags | stage_deploy_point_forbidden_story_flags | `0x13b894` | `int[20][5]` |

### terrain[40]

Built by: `boot`.

LAINIT's terrain kinds keyed by terrain id, the values of floor_map_template and floor_map: 36 kinds, ids 1..39, all in the base. Several ids share a name and differ in layer and tile graphic.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | terrain_names | `GS 0x10b83` | `string[40]` | |
| tile_graphic | terrain_tile_graphics | `0x297387` | `int[40]` | |
| layer | terrain_layers | `0x2973ff` | `int[40]` | |
| element_id | terrain_element_ids | `0x297427` | `int[40]` | |
| movement_cost | terrain_movement_costs | `0x29744f` | `int[40]` | |
| required_skill_ids | terrain_required_skill_ids | `0x297477` | `int[40][3]` | `skill` |
| footstep_sound | terrain_footstep_sound_ids | `0x2974ef` | `int[40]` | |
| battle_picture | terrain_battle_picture_ids | `0x297517` | `int[40]` | pictures |
| battle_picture_draw_mode | terrain_battle_picture_draw_modes | `0x29753f` | `int[40]` | |

### object_type[100]

Built by: `boot`.

OBINIT's map object kinds keyed by kind, the values of stage_object's type_id: 48 kinds, ids 1..83; 45 in the base, 81..83 from $2$OBINIT.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | object_type_names | `GS 0x10bab` | `string[100]` | |
| description_lines | object_type_description_lines | `GS 0x10c0f` | `string[100][2]` | |
| picture | object_type_picture_ids | `0x29757c` | `int[100]` | pictures |
| picture_width | object_type_picture_widths | `0x2975e0` | `int[100]` | |
| picture_height | object_type_picture_heights | `0x297644` | `int[100]` | |
| frame_count | object_type_frame_counts | `0x2976a8` | `int[100]` | |
| mode | object_type_modes | `0x29770c` | `int[100]` | |
| draw_mode | object_type_draw_modes | `0x297770` | `int[100]` | |
| use_limit | object_type_use_limits | `0x297838` | `int[100]` | |
| uses_reset_each_visit | object_type_uses_reset_each_visit | `0x29789c` | `int[100]` | |
| required_story_flag | object_type_required_story_flag | `0x297900` | `int[100]` | |
| side_1_only | object_type_side_1_only | `0x297964` | `int[100]` | |
| allowed_unit_ids | object_type_allowed_unit_ids | `0x2979c8` | `int[100][3]` | |
| required_skill_id | object_type_required_skill_id | `0x297af4` | `int[100]` | `skill` |
| sparing_skill_ids | object_type_sparing_skill_ids | `0x297b58` | `int[100][3]` | `skill` |
| unit_bonuses | object_type_unit_bonuses | `0x297c84` | `int[100][7]` | |
| turn_hp_sp_fs | object_type_turn_hp_sp_fs | `0x297f40` | `int[100][3]` | |
| barrier | object_type_barriers | `0x29806c` | `int[100]` | |
| door_mode | object_type_door_modes | `0x2980d0` | `int[100]` | |
| state_pictures | object_type_state_picture_ids | `0x298134` | `int[100][2]` | |
| use_movie | object_type_use_movie_ids | `0x2981fc` | `int[100]` | |

### hall_art[1000]

Built by: `boot`.

HAINIT's hall pictures: each record hangs a picture on a floor's cell or the room around it, which SETROOM places and SETHALLTEX loads. 158 records, ids 1..158, all in the base.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | hall_art_picture_ids | `0x298261` | `int[1000]` | pictures |
| labyrinth_id | hall_art_labyrinth_ids | `0x298649` | `int[1000]` | |
| floor_number | hall_art_floor_numbers | `0x298a31` | `int[1000]` | |
| tile_x | hall_art_tile_x | `0x298e19` | `int[1000]` | |
| tile_y | hall_art_tile_y | `0x299201` | `int[1000]` | |
| centered | hall_art_centered | `0x2995e9` | `int[1000]` | |
| cell_only | hall_art_cell_only | `0x2999d1` | `int[1000]` | |
| required_story_flags | hall_art_required_story_flags | `0x29a971` | `int[1000][2]` | |
| forbidden_story_flags | hall_art_forbidden_story_flags | `0x29b141` | `int[1000][2]` | |

### dig_table[200]

Built by: `boot`.

DIINIT's gathering drop tables, ten slots each: table (object kind - 31) x 100 + payload; 898 slots. For each pending roll DIG tries the slots and drops a slot's item when its roll passes. pending_rolls is saved state.

| field | global | address | type | refers to |
|---|---|---|---|---|
| roll_thresholds | dig_table_roll_thresholds | `0x2acffc` | `int[200][10]` | |
| item_ids | dig_table_item_ids | `0x2ad7cc` | `int[200][10]` | `item` |
| pending_rolls | dig_table_pending_rolls | `0x57248` | `int[200]` | |

### card[200]

Built by: `boot`.

CDINIT2's field cards keyed by card id, 91 written, ids 1 to 133, all in the base. A card object draws one from the card list its payload names (card_list_entry) and FIELD acts on it by type.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | card_names | `GS 0x1205f` | `string[200]` | |
| result_message | card_result_messages | `GS 0x12127` | `string[200]` | |
| type | card_types | `0x2aa372` | `int[200]` | |
| item_id | card_item_ids | `0x2aa8ea` | `int[200]` | `item` |
| item_count | card_item_counts | `0x2aa9b2` | `int[200]` | |
| money_minimum | card_money_minimums | `0x2aab42` | `int[200]` | |
| money_maximum | card_money_maximums | `0x2aac0a` | `int[200]` | |
| recovery_minimums | card_recovery_minimums | `0x2aacd2` | `int[200][3]` | |
| recovery_maximums | card_recovery_maximums | `0x2aaf2a` | `int[200][3]` | |
| damage_minimums | card_damage_minimums | `0x2ab182` | `int[200][3]` | |
| damage_maximums | card_damage_maximums | `0x2ab3da` | `int[200][3]` | |
| condition_levels | card_condition_levels | `0x2ab632` | `int[200][30]` | |
| movie | card_movie_ids | `0x2acda2` | `int[200]` | |

### card_list_entry[100]

Built by: `card_list`.

The card list CDINIT builds for card_list_in_play: FIELD sets the list from a card object's primary parameter, walks cdinit_chain_script_ids and draws one card by weight. 25 lists are written (base 1 to 21, 31, 32; $1$ 22, 23). No data file edits it: CDINIT writes it on each use, and its lists are CDINIT's code, which an OMS patch changes.

| field | global | address | type | refers to |
|---|---|---|---|---|
| weights | card_list_weights | `0x2ace6b` | `int[100][3]` | |
| card_id | card_list_card_ids | `0x2acf97` | `int[100]` | `card` |

### mission[5000]

Built by: `boot`.

MIINIT's missions keyed by 5 x stage + slot (slots 0 to 4), 358 (base 326, $1$ 14, $2$ 18). CHECKMISSION offers a stage's missions and marks them achieved when the count its kind names reaches the target; STAGECLEAR pays the money and item. state and progress are saved state.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | mission_names | `GS 0x10cd7` | `string[5000]` | |
| sort_key | mission_sort_keys | `0x29b911` | `int[5000]` | |
| money_reward | mission_money_rewards | `0x29cc99` | `int[5000]` | |
| reward_item_id | mission_reward_item_ids | `0x29e021` | `int[5000]` | `item` |
| reward_item_count | mission_reward_item_counts | `0x29f3a9` | `int[5000]` | |
| kind | mission_kinds | `0x2a1ab9` | `int[5000]` | |
| counted_id | mission_counted_ids | `0x2a2e41` | `int[5000]` | |
| required_count | mission_required_counts | `0x2a41c9` | `int[5000]` | |
| required_story_flags | mission_required_story_flags | `0x2a5551` | `int[5000][2]` | |
| state | mission_states | `0x58396` | `int[5000]` | |
| progress | mission_progress | `0x5971e` | `int[5000]` | |

### genma_point[1000]

Built by: `boot`.

GMINIT's 玄磨ポイント keyed by point id, 120 (1..120, all in the base). A 古びた石碑's primary parameter names one; ADDGEM marks it taken and COUNTGEM recounts the points. taken is saved state.

| field | global | address | type |
|---|---|---|---|
| name | genma_point_names | `GS 0x121ef` | `string[1000]` |
| value | genma_point_values | `0x2af325` | `int[1000]` |
| taken | genma_points_taken | `0x80e70` | `int[1000]` |

### genma_panel[1000]

Built by: `boot`.

GEINIT's 玄磨パネル keyed by panel id, 252 (base 120, $1$ 60, $2$ 72; ids 1..355), bought with points on GENMAPANEL's board; COUNTGENMA sums the bought panels' effects into party totals. state is saved state.

| field | global | address | type |
|---|---|---|---|
| name | genma_panel_names | `GS 0x13577` | `string[1000]` |
| description | genma_panel_descriptions | `GS 0x1395f` | `string[1000][2]` |
| cost | genma_panel_costs | `0x2afaf6` | `int[1000]` |
| element_power | genma_panel_element_power | `0x2b1266` | `int[1000][8]` |
| element_resistance | genma_panel_element_resistance | `0x2b31a6` | `int[1000][8]` |
| enemy_element_resistance | genma_panel_enemy_element_resistance | `0x2b50e6` | `int[1000][8]` |
| stat_bonuses | genma_panel_stat_bonuses | `0x2b7026` | `int[1000][12]` |
| skill_rate | genma_panel_skill_rate | `0x2b9f06` | `int[1000]` |
| sp_cost_cut | genma_panel_sp_cost_cut | `0x2ba2ee` | `int[1000]` |
| enemy_skill_rate | genma_panel_enemy_skill_rate | `0x2ba6d6` | `int[1000]` |
| gather_levels | genma_panel_gather_levels | `0x2baea6` | `int[1000][2]` |
| icon | genma_panel_icons | `0x2bb676` | `int[1000]` |
| state | genma_panel_states | `0x80638` | `int[1000]` |

### Scope town

Ids 1 to 99. A data file reaches each table below as `town.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A town, by world area id in world_area_in_play (SIINIT writes only for area 2). TOWN clears the town's cells and walks the SIINIT chain on every pass (TOWN@0x210..0x2a2), SELSTAGE for a town area too (SELSTAGE@0xcb4..0xd01).

| name | table |
|---|---|
| setting | town_setting |
| site | town_site |

### Scope shop

Ids 1 to 1. A data file reaches each table below as `shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A shop, by shop_in_play (SHINIT's 1, the 雑貨屋). MART clears the offers and walks the SHINIT chain each visit (MART@0xa6e..0xaad).

| name | table |
|---|---|
| offer | shop_offer |

### Scope stage

Ids 1 to 999. A data file reaches each table below as `stage.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A stage, by current_stage_id. STINIT's branches are stages 11 to 907 (labyrinths 2 to 14 and the event battles 901..907), and the per-stage arrays hold 1,000 (stage_display_names). The stage loader SETSTAGE rebuilds the scoped tables at every floor entry and INIT2 at a load while a field is active.

| name | table |
|---|---|
| object | stage_object |
| enemy | stage_enemy |
| deploy_point | stage_deploy_point |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xe870` | new_game_carry_over_bits | high | investigation | A bit per carry-over option 11 to 14 (bit id − 11): 玄磨の導, ユニット, アイテム, 所持金 in the cleared state (GAMESTART@0x646..0x65c); default 0xf, cleared while G[0xe86f] is 0 (GAMESTART@0xad3, @0xade..0xaec); INFOFA shows it (INFOFA@0xed3). Saved. |
| `0xe871` | new_game_switch_bits | high | investigation | A bit per switch 21 to 23 (bit id − 21): クローンモード, 周回イベント, 敵ＬＶ上限解除 (GAMESTART@0x6a2..0x6b8); default 3, cleared while G[0xe86d] and G[0xe86f] are 0 (GAMESTART@0xad8, @0xaf1..0xb0d); SELSTAGE and SETEN read it. Saved. |
| `0xe872` | new_game_difficulty | high | investigation | The difficulty: GAMESTART sets 1 + the choice (GAMESTART@0x5fe) after a default of 1 (@0xace); $1$SC0800 sets 0, 1 or 2 ($1$SC0800@0xbc35..0xbc83); INFOFA tests 0 and 1 (INFOFA@0xe91, @0xea7); SELSTAGE, BTRTN, MVRTN, SETEN, SETOBJ and CALCREVISE read it. Saved. |
| `0xe897` | tutorials_off | high | investigation | 1 when new-game option 1 skips the tutorials (GAMESTART@0x5e8); the callers of TUTORIAL test it for 0 (STAGERAID@0x37f); DEBUGWORLD, DEBUGFIELD and DEBUGFIELD2 set 1. Saved. |
| `GS 0x1412f` | class_change_previous_title | high | investigation | The character's title before CALCCC applies the block (CALCCC@0x58..0x5f). Not saved. |
| `GS 0x158a0` | class_change_title_out | high | investigation | CALCCC's block: the title of that rule (CCINIT@0x82 for 城砦団長); CALCCC writes it to character_titles (CALCCC@0x369..0x370). Not saved. |
| `0xfef4b` | scene_picture_body | high | investigation | CSINIT's answer for the scene picture asked for in G[0xecfd7]: the group's whole-body picture (CSINIT@0xca..0xf9). The walkers run csinit_chain_script_ids while it is 0: each scene script's picture routine ($1$SC0200@0xa9e4..0xaa4e), SETPOLYGON (SETPOLYGON@0x1a9..0x1fa), INIT2 for picture slots 2..10 on a load (INIT2@0x78f..0x815) and READCS, which loads it into the texture G[0xeff5f] (READCS@0x0..0x5e). Not saved. |
| `0xfef4c` | scene_picture_face | high | investigation | CSINIT's answer: the face picture drawn on scene_picture_body, 0 when the body itself was asked for (CSINIT@0xd8..0xea); INIT2 keeps it in the slot's G[0xe858 + slot] and draws it on the body (INIT2@0x7fd..0x833). Not saved. |
| `0xfef4d` | scene_picture_face_x | high | investigation | CSINIT's answer: where the face goes on the body, x (570 for the first group, CSINIT@0xef); INIT2@0x833 draws it there. Not saved. |
| `0xfef4e` | scene_picture_face_y | high | investigation | CSINIT's answer: where the face goes on the body, y (112 for the first group, CSINIT@0xf4). Not saved. |
| `0x3b2513` | class_change_previous_level | high | investigation | The character's level before CALCCC applies the block (CALCCC@0x64..0x6b). Not saved. |
| `0x3b2514` | class_change_previous_stats | high | investigation | The character's stats before CALCCC applies the block (CALCCC@0x70..0x80). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3b2520` | class_change_previous_skill_flags | high | investigation | The character's learned skill flags before CALCCC applies the block (CALCCC@0x87..0x97). Not saved. |
| `0x3da9ac` | class_change_title_level | high | investigation | CALCCC's block: the level of the best rule that fired (15, 30, 50 or 99), 0 for none; a rule sets it when its level beats it (CCINIT@0x53..0x7d), and CALCCC applies the block only when it is nonzero (CALCCC@0x51). Not saved. |
| `0x3da9ad` | class_change_resistance_deltas | high | investigation | CALCCC's block, added to character_resistances (CALCCC@0x25f..0x28a). Not saved. Column names: `element_names`, element 0 naming column 0. |
| `0x3da9b5` | class_change_stat_deltas | high | investigation | CALCCC's block, added to character_stats, each stat then held at its cap (CALCCC@0x136..0x153, @0x224..0x248). The next cell, G[0x3da9c1], amayui's 13th column, is unused. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3da9c2` | class_change_stat_cap_deltas | high | investigation | CALCCC's block, added to character_stat_caps, held at stat_bounds (CALCCC@0x15a..0x1b8). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3da9cf` | class_change_skill_learn_flags | high | investigation | CALCCC's block, by skill: 1 sets the character's character_learned_skill_flags entry, and for a character in the roster outside replay and debug runs also skill_known_flags G[0x7fe02 + skill] and its linked skills', kept in the shared profile (CALCCC@0x2a3..0x360). Not saved. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3b2c` | speaker_name_half_length | high | investigation | Half the length of speaker_name_plate, which the plate sets after choosing the name (SC0000@0x27142). Saved. |
| `0x7323` | scene_queue_count | high | investigation | The queue's length (SYSTEM4@0x32f); every writer sets 0 (GAMESTART@0x1a24, SETADVFLAG@0x3d, SN0000@0x49a3, STAGERAID@0x719). Saved. |
| `0x7324` | scene_queue_index | high | investigation | The queue's next place (SYSTEM4@0x336, @0x726). Saved. |
| `0x80637` | money | med | investigation | The money: ADDITEM turns an item's stock past the cap into money at item_prices column 1 and keeps it to 0..999999999 (ADDITEM@0x86..0x126, @0x25e); the shops, ALCHEMY and IMPROVE spend it. Saved. |
| `0xecbd4` | town_money_spent | high | investigation | Money spent: element 0 at the workshop (ALCHEMY@0x136f, IMPROVE@0x126c), element 1 at the fortune teller (AUGURATE@0xe5c); CHECKCONSUME sets story flags at four sums each (CHECKCONSUME@0x67..0xdb). Saved; also kept in the shared profile (GAMECLEAR@0xd1d, GAMESTART@0x109e). |
| `0xed061` | scjump_priority | high | investigation | The best priority SCJUMP's form A rules have found; a rule takes the scene only while it is above the rule's (SCJUMP@0xc7); SETADVFLAG sets 0x7fffffff (SETADVFLAG@0x38). Not saved. |
| `0x1100e7` | cg_seen_percent | high | investigation | SETMEMOIR: 100 × cg_seen_count / cg_entry_count (SETMEMOIR@0x23a..0x248). Not saved. |
| `0x1100e8` | cg_seen_count | high | investigation | SETMEMOIR: the gallery's passes seen (SETMEMOIR@0x203). Not saved. |
| `0x1100e9` | cg_entry_count | high | investigation | SETMEMOIR: the gallery's passes (SETMEMOIR@0x227). Not saved. |
| `0x110c04` | replay_seen_percent | high | investigation | SETMEMOIR: 100 × replay_seen_count / replay_entry_count (SETMEMOIR@0x2f8..0x306). Not saved. |
| `0x110c05` | replay_seen_count | high | investigation | SETMEMOIR: the replays unlocked (SETMEMOIR@0x2e4). Not saved. |
| `0x110c06` | replay_entry_count | high | investigation | SETMEMOIR: the replays (SETMEMOIR@0x2eb). Not saved. |
| `0x110f4f` | music_unlocked_percent | high | investigation | SETMEMOIR: 100 × music_unlocked_count / music_track_count (SETMEMOIR@0x3d8..0x3e6). Not saved. |
| `0x110f50` | music_unlocked_count | high | investigation | SETMEMOIR: the tracks unlocked (SETMEMOIR@0x3b2). Not saved. |
| `0x110f51` | music_track_count | high | investigation | SETMEMOIR: the tracks (SETMEMOIR@0x3ce). Not saved. |
| `0x13814c` | info_unlocked_percents | high | investigation | INFO, by tab: 100 × open / all (INFO@0x5c7..0x618). Not saved. |
| `0x138153` | info_unlocked_counts | high | investigation | INFO, by tab: the open entries (INFO@0x275). Not saved. |
| `0x13815a` | info_entry_counts | high | investigation | INFO, by tab: all entries (INFO@0x27c). Not saved. |
| `0x13ac99` | experience_award_amounts | high | investigation | The experience ADDEXP adds, cell 0 to the slot in work G[0x3b2909] and cell 1 to its union partner; its callers set them just before it: COMMITBTL copies battle_exp_awards (COMMITBTL@0x387), FIELD sums half of each target's (FIELD@0x8cf9..0x8d7f) or sets a skill's skill_exp_rewards (FIELD@0x7839). ADDEXP raises them by the ORINIT rows' and skills 50 and 89's percent and keeps them to 0..999 (ADDEXP@0x19f..0x239). Not saved. |
| `0x406cd9` | item_count_in_work | med | investigation | The count ADDITEM gives of item_in_work. Not saved. |
| `0x49fa2c` | condition_level_in_work | med | investigation | The level ADDILLSUB adds of condition_in_work (CALCILL@0x4a). Not saved. |
| `0x4a8897` | battle_exp_awards | high | investigation | The experience COMMITBTL works out for the side-1 slot and its partner: the other unit's G[0x3d3094 + unit] x a percentage by level gap and outcome / 100, at least 1 (COMMITBTL@0x1ff..0x36c). Not saved. |
| `0x4afec3` | join_count | high | investigation | How many of join_unit_ids UNITECH adds (UNITECH@0x10..0x17). Not saved. |
| `0x6355a3` | world_map_listed_count | high | investigation | ALLMAP: the entries of world_map_listed_areas (ALLMAP@0x1521..0x160d). Not saved. |
| `0x635609` | ornament_list_count | high | investigation | SETORN: the entries of ornament_list; DRAWORN and SHOWALLMAP read it. Not saved. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x4c13` | scene_queue | high | investigation | Scenes the pass would play in turn (SYSTEM4@0x349..0x350); no script fills it and only SYSTEM4 reads it. Saved. |
| `0xc148` | cg_seen_bits | high | investigation | [event][variation − 1], bit pass − 1: set, loaded and stored in the shared profile when a scene shows the pass (SC0000@0x264b2..0x26513); SETMEMOIR counts the gallery by it (SETMEMOIR@0x16b..0x192). Saved, and kept in the shared profile. |
| `0xf092` | field_turn_number | med | investigation | The turn of the floor: FIELD@0xc8a8 compares it with stage_turn_limit, and FIELD@0xac40 grows a card list's weights with it. Saved. |
| `0xf094` | stage_availability_bits | high | investigation | By stage: bit 0 opened once, bit 1 open now; CHECKSTAGE@0x1d..0x65 sets and clears them from STINIT2's conditions. SELSTAGE@0x743 lists stages with bit 0, ALLMAP@0x255 tests bit 1. Saved. |
| `0xf864` | stage_cleared_flags | high | investigation | By stage: 1 once cleared. It picks the cleared row of the turn limit and condition texts (FIELD@0x616, @0xc88c), SETSTAGE's cleared conditions (SETSTAGE@0x18a) and the prerequisite test (CHECKSTAGE@0x18a). Saved. |
| `0x1041c` | stage_occupation | high | investigation | By stage: the occupation percentage SELSTAGE@0x1da1..0x1e34 draws; mission kind 5 compares it (CHECKMISSION@0x331); FIELD@0x6ff clears it on an uncleared stage's fresh entry. Saved. |
| `0x18504` | stage_hidden_cells_found | med | investigation | By stage and row: likely the hidden cells found, a bit a column; MVSEEK@0x668, DRAWMAP@0x3f5, SETLAND@0xd7, FIELD@0x70b and 11 more read it. Saved. |
| `0x20204` | stage_object_use_counts | high | investigation | By stage and object slot: how often it was used (CHECKOBJ@0x1f, SETOBJ@0x229); FIELD@0x58c clears it for object_type_uses_reset_each_visit. Saved. |
| `0x2c554` | stage_object_restored_flags | med | investigation | By stage and object slot: 1 once a mode-3 object was used (FIELD@0xa126); AIM@0x343, DRAWOBJ@0xce, FIELD@0x47b6 and SELSTAGE@0xa49 read it. Saved. |
| `0x388a4` | stage_object_owner_sides | high | investigation | By stage and object slot: the side holding it (FIELD@0xa1e4.., @0xb325); the victory, defeat and STAGECLOSE tests read it. Saved. |
| `0x44bf4` | stage_enemy_defeated | high | investigation | By stage and enemy slot: its defeats; bit 2 of stage_enemy_excluded_runs_mask leaves a defeated slot out (FIELD@0x5b99, SELSTAGE@0xe46). Saved. |
| `0x5178e` | floor_map | high | investigation | The live floor map, copied from floor_map_template on a fresh entry (FIELD@0x6e3); MVSEEK, DRAWCH@0x190, BTL, CALCOCC, CALCSUPPORT, ATSEEK and BOMBSEEK read it, SETLAND changes it. Saved. |
| `0x57248` | dig_table_pending_rolls | high | investigation | By dig table: rolls a gathering point added (FIELD@0xb2d8..0xb307), which DIG@0x1d.. spends. Saved. |
| `0x57313` | floor_map_template | high | investigation | MPINIT's floor: a cell (x, y) at (2y, 2x), the entries between two cells between them, terrain ids. SETFIELD clears it and walks mpinit_chain_script_ids; FIELD@0x6dc..0x6e3 copies it into floor_map on a fresh entry. Saved. |
| `0x58394` | floor_width | high | investigation | MPINIT: the floor's width in cells, 8..26 (SETHALLTEX@0x7a). Saved. |
| `0x58395` | floor_height | high | investigation | MPINIT: the floor's height in cells, 8..22 (SETHALLTEX@0x5d). Saved. |
| `0x58396` | mission_states | high | investigation | By mission: bit 0 offered, bit 1 set by flags never written, bit 2 achieved (CHECKMISSION@0x1e5, @0x1d1, @0x3d2). Saved. |
| `0x5971e` | mission_progress | high | investigation | By mission: the count kinds 4, 6 and 7 compare with mission_required_counts (CHECKMISSION@0x340). Saved. |
| `0x5abb1` | slot_pictures | high | investigation | Per battle slot: the 15 pictures, from unit_pictures (SETEN@0xfc..0x10c), or the style's (SETCOS@0x87..0x10b); BTL, DRAWCH, DRAWCHP, DRAWSTATUS, FIELD, SELACT, SELBOMB and SHOWGROW read them. Saved. |
| `0x5b18d` | slot_live2d_models | high | investigation | Per battle slot: the Live2D model, from unit_live2d_models (SETEN@0x123..0x12a) or the style's (SETCOS@0x10e..0x176); BTL loads it through SETL2DMOC (BTL@0x20e6..0x2145). Saved. |
| `0x5b1f1` | slot_live2d_motions | high | investigation | Per battle slot: the model's motion (SETEN@0x136..0x13d, SETCOS@0x137..0x189); BTL loads it (BTL@0x215e..0x2165). Saved. |
| `0x5b255` | slot_unit_ids | high | investigation | Per battle slot: the unit; SETCH sets it (SETCH@0x33..0x3a), SETEN builds the slot from it (SETEN@0x0). Saved. |
| `0x5b2b9` | slot_stage_enemies | low | investigation | Per battle slot: a record id: SETCH puts the roster entry in it for a party unit (SETCH@0x3f..0x46); SETEN reads it into current_slot_stage_enemy and, when nonzero, takes the slot's routines and more from the stage_enemy arrays by it (SETEN@0xc..0x13, @0x54..0xb7). How the two meanings are told apart is not decoded. Saved. |
| `0x5b381` | slot_equipment | med | investigation | Per battle slot: five items, from unit_initial_equipment (SETEN@0x627..0x632) or the roster entry's; FIELD copies it with the slots (FIELD@0xec26). Saved. |
| `0x5b575` | slot_spells | med | investigation | Per battle slot: three items, from unit_initial_spells (SETEN@0x662..0x66d) or the roster entry's; CALCREVISE puts each item's item_skills into slot_skills columns 9..11 (CALCREVISE@0x488..0x4d0). Saved. |
| `0x5b6a1` | slot_levels | high | investigation | Per battle slot: the level (SETEN@0x371..0x393); FIELD copies it with the slots (FIELD@0xec2d). Saved. |
| `0x5b705` | slot_elements | high | investigation | Per battle slot: the unit's unit_elements, set by CALCREVISE (CALCREVISE@0xf6..0x10b); the element bonds match it (CALCREVISE@0x507..0x521); COMMITBTL, DRAWSTATUS and FIELD read it, FIELD copies it with the slots (FIELD@0xec34, @0xf107). Saved. |
| `0x5b769` | slot_resistances | med | investigation | Per battle slot: resistances by element_names, from unit_resistances (SETEN@0x5e5..0x5f7). Saved. Column names: `element_names`, element 0 naming column 0. |
| `0x5bda9` | slot_stats | high | investigation | Per battle slot: the stat row, from the unit's or the character's (SETEN@0x16c..0x7b3), with the bond's added (CALCREVISE@0x619..0x63a); MVSEEK takes column 8 as the move range (MVSEEK@0x2c). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x5c835` | slot_critical_bonuses | med | investigation | Per battle slot: the 痛打 bonus; CALCREVISE clears it, adds the bond level's, and holds it between −99 and 200 (CALCREVISE@0xde..0xe5, @0x644..0x65d, @0xd2d..0xd76). Other adders are not decoded here. Saved. |
| `0x5c899` | slot_activation_bonuses | med | investigation | Per battle slot: the 発動率 bonus; CALCREVISE clears it and adds the bond level's (CALCREVISE@0xea..0xf1, @0x664..0x67d). Saved. |
| `0x5c8fd` | slot_bond_ids | high | investigation | Per battle slot: the bond CALCREVISE found, 0 for none (CALCREVISE@0x110..0x117, @0x6e8..0x6ef). Saved. |
| `0x5c961` | slot_skills | med | investigation | Per battle slot: 19 skill columns: the unit's eight (SETEN@0x683..0x760), the spells' at 9..11 and the bond level's from 12 (CALCREVISE@0x4b9..0x4cb, @0x684..0x6de). Saved. |
| `0x7576d` | slot_wide_picture_flags | low | investigation | Per battle slot: from unit_wide_picture_flags or the style's (SETEN@0x149, SETCOS@0x14e..0x19c). Saved. |
| `0x757d1` | slot_union_partners | high | investigation | Per battle slot: the partner slot of a union (bit 4 of G[0x5b31d + slot]); ADDEXP gives the partner cell 1 of the award (ADDEXP@0xdd), CALCREVISE pairs the two units for a bond (CALCREVISE@0x4f4..0x502, @0x513). Saved. |
| `0x77d51` | slot_move_routines | med | investigation | Per battle slot: move routines, from unit_move_routines or the stage enemy's (SETEN@0x18..0x95). Saved. |
| `0x77e7d` | slot_battle_routines | med | investigation | Per battle slot: battle routines, from unit_battle_routines or the stage enemy's (SETEN@0x36..0xc2). Saved. |
| `0x7ba0a` | bond_points | high | investigation | Per bond: the points earned, the union experience of Items' Experience: ADDEXP adds 1 plus an ORINIT bonus for the bond of a union slot (ADDEXP@0x2dd..0x454, @0x641..0x769), and CALCREVISE works the level out of them (CALCREVISE@0x581..0x5eb). Saved. |
| `0x7bb9a` | speaker_named_flags | high | investigation | By speaker: 1 once a plain line (name form 0) of the speaker has been shown outside replay and debug runs; stored in the shared profile (SC0000@0x2639c..0x2640a). Saved, and kept in the shared profile. |
| `0x7ea7a` | item_known_flags | high | investigation | 1 once the item is known: ADDITEM sets it and stores it in the shared profile (ADDITEM@0x153..0x166); INFO and INFOIT read it (INFOIT@0x1713). Saved. |
| `0x7fe02` | skill_known_flags | high | investigation | 1 once the skill is known: ADDITEM and ADDSKILL set it and store it in the shared profile (ADDITEM@0x19a, ADDSKILL@0xff); INFOSK needs it to show the skill (INFOSK@0x14d2). Saved. |
| `0x801ea` | style_seen_flags | high | investigation | Per character: the style bits ever given, ORed in by ADDCOS and kept in the shared profile (ADDCOS@0xd7..0x104); INFO loads it (INFO@0x440..0x447). Saved, and kept in the shared profile. |
| `0x8024e` | stage_visited_flags | high | investigation | By stage: 1 once entered (FIELD@0x2d5, SELSTAGE@0x7c7..0x7da), also kept in the shared profile (store-shared-profile-int). Saved. |
| `0x80638` | genma_panel_states | high | investigation | By panel: bits 0 and 1 a bought panel (COUNTGEM@0x69, COUNTGENMA@0x4b); GAMECLEAR@0xc0d keeps it in the shared profile and GAMESTART@0xc37 reads it back. Saved. |
| `0x80a20` | fortune_uses_left | high | investigation | By fortune: the uses left; a fortune is in effect while above 0. AUGURATE adds the uses bought, at most 99 held (AUGURATE@0xad1..0xae6, @0xd29..0xd3e); FIELD takes one from each on leaving a stage (FIELD@0x11e81..0x11ecd). Saved; also kept in the shared profile at a clear (GAMECLEAR@0xd22) and loaded at a new game (GAMESTART@0x10c4). |
| `0x80a84` | objective_states | high | investigation | By objective: bit 0 open, bits 1 and 2 two outcomes. SETFATE, run after every scene (SYSTEM4@0x71c) and by GAMESTART (@0x1a04), recomputes bit 0 while bits 1 and 2 are clear and, while only bit 0 is set, sets bit 1 or bit 2 from their flags (SETFATE@0x0..0x30f); INFOFA lists those with bit 0 and marks bits 1 and 2 (INFOFA@0x8ab, @0x1108..0x1170); FIELD copies them to G[0xa3f5a] and back (FIELD@0xeb70, @0xf043). Saved. |
| `0x80e6c` | genma_points_available | high | investigation | COUNTGEM: gained less spent, clamped to 0..9999 (COUNTGEM@0x9b..0xc6). Saved; COUNTGEM recounts it. |
| `0x80e6d` | genma_points_spent | high | investigation | COUNTGEM: G[0x80e6e] plus the costs of the bought panels (COUNTGEM@0x6, @0x4c..0x98). Saved; COUNTGEM recounts it. |
| `0x80e6f` | genma_points_gained | high | investigation | COUNTGEM: the values of the taken points (COUNTGEM@0x1..0x44). Saved; COUNTGEM recounts it at every boot and load (INIT2@0x442). |
| `0x80e70` | genma_points_taken | high | investigation | By 玄磨ポイント: 1 once taken (ADDGEM@0x2b); COUNTGEM@0x28 sums their values. Saved. |
| `0x81258` | genma_party_gather_levels | high | investigation | COUNTGENMA: genma_panel_gather_levels summed, 採取ＬＶ and 発掘ＬＶ (COUNTGENMA@0x159..0x176). Saved; COUNTGENMA recounts it. |
| `0x8125a` | genma_party_element_resistance | high | investigation | COUNTGENMA: genma_panel_element_resistance summed (COUNTGENMA@0xbd..0xd6). Saved; COUNTGENMA recounts it. Column names: `element_names`, element 0 naming column 0. |
| `0x81262` | genma_enemy_element_resistance | high | investigation | COUNTGENMA: genma_panel_enemy_element_resistance summed (COUNTGENMA@0xdd..0xf6). Saved; COUNTGENMA recounts it. Column names: `element_names`, element 0 naming column 0. |
| `0x8126a` | genma_party_element_power | high | investigation | COUNTGENMA: the bought panels' genma_panel_element_power summed (COUNTGENMA@0xfd..0x116). Saved; COUNTGENMA recounts it. Column names: `element_names`, element 0 naming column 0. |
| `0x81272` | genma_party_stat_bonuses | high | investigation | COUNTGENMA: genma_panel_stat_bonuses summed (COUNTGENMA@0x7d..0x96). Saved; COUNTGENMA recounts it. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x8127f` | genma_party_skill_rate | high | investigation | COUNTGENMA: genma_panel_skill_rate summed (COUNTGENMA@0x120..0x12e). Saved; COUNTGENMA recounts it. |
| `0x81280` | roster_unit_ids | high | investigation | Per roster entry 1..99: the unit; UNITECH fills a free entry (UNITECH@0x2e5..0x34f, @0x685..0x6a1); CALCCC walks them (CALCCC@0xa3..0x116). Saved. |
| `0x812e4` | roster_equipment | high | investigation | Per roster entry: five items, from unit_initial_equipment when the entry is made (UNITECH@0x3d5..0x3e0); a unit that comes back gives them to the inventory (UNITECH@0x56b..0x5d2). Saved. |
| `0x814d8` | roster_spells | med | investigation | Per roster entry: three items, from unit_initial_spells (UNITECH@0x410..0x41b); a unit that comes back gives them to the inventory (UNITECH@0x5e0..0x647). Saved. |
| `0x81604` | roster_skills | med | investigation | Per roster entry: four skills, copied when the entry is made (UNITECH@0x463..0x478). Saved. |
| `0x81794` | roster_styles | high | investigation | Per roster entry: the style in use; ADDCOS sets a new style on each entry of the character (ADDCOS@0x61..0xb5), SETCH puts it into style_in_play before SETCOS (SETCH@0x4b..0x57). Saved. |
| `0x817f8` | roster_flags | med | investigation | Per roster entry: UNITECH sets bit 0 and clears bit 2 (UNITECH@0x515..0x528), sets or clears bit 1 and bit 8 by join_modes (UNITECH@0x52d..0x55e, @0x650..0x680); CALCCC looks only at entries with bit 0 (CALCCC@0xc0..0xce), ADDCOS at entries with bits 0 and 1 (ADDCOS@0x61..0x76). What the bits stand for is not decoded. Saved. |
| `0x81be0` | character_levels | high | investigation | Per character: the level; 0 until the first join, when UNITECH sets unit_start_levels (UNITECH@0xd8..0xfb); CCINIT's rules test it. Saved. |
| `0x81c44` | character_exp | high | investigation | Per character: the experience toward the next level, in hundredths of a level; ADDEXP raises the level at 100 (ADDEXP@0x58d..0x63e); zeroed on the first join (UNITECH@0x100..0x107). Saved. |
| `0x81ca8` | character_resistances | high | investigation | Per character: resistances by element_names, from unit_resistances on the first join (UNITECH@0x15a..0x17a), changed by class changes. Saved. Column names: `element_names`, element 0 naming column 0. |
| `0x81fc8` | character_stats | high | investigation | Per character: the stat row, from unit_base_stats on the first join (UNITECH@0x10c..0x12c), with growth for a higher join level, changed by class changes (CALCCC@0x136..0x248). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x82478` | character_stat_caps | high | investigation | Per character: stat caps, from unit_stat_caps on the first join (UNITECH@0x133..0x153), changed by class changes (CALCCC@0x15a..0x1b8). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x82928` | character_stat_remainders | med | investigation | Per character: the hundredths of growth left over, kept by UNITECH (UNITECH@0x250..0x26d). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x82dd8` | character_learned_skill_flags | high | investigation | Per character and skill: 1 once learned; UNITECH sets the unit's skills on the first join (UNITECH@0x19e..0x1cb), class changes add theirs (CALCCC@0x2b1..0x2ca). Saved. |
| `0x9b478` | character_styles_owned | high | investigation | Per character: bit s once style s is given; ADDCOS sets it (ADDCOS@0x28..0xc4), CHANGECOS tests it (CHANGECOS@0x3d..0x44). Saved. |
| `0x9b5a4` | item_stock | high | investigation | How many of each item the player holds: ADDITEM raises it to at most 99 (1 for category 1) and sells the rest (ADDITEM@0x16..0x126); GAMECLEAR stores it in the shared profile and GAMESTART loads it for a new game from a cleared one (GAMESTART@0xeb7). Saved. |
| `0x9c92c` | item_obtained_flags | med | investigation | 1 once the item has been had: ADDITEM sets it (ADDITEM@0x12b); REWARD, IMPROVE and SETTOOLLIST read it, and it is carried over like item_stock (GAMESTART@0xec1). Saved. |
| `0xa03c4` | equipment_growth_levels_reached | high | investigation | By item: the growth level reached; IMPROVE adds the levels bought (IMPROVE@0x10a6..0x10bb); CALCREVISE and DRAWARM read it. Saved; also kept in the shared profile at a clear (GAMECLEAR@0xd15) and loaded at a new game (GAMESTART@0xedf). |
| `0xe3fc9` | world_area_states | high | investigation | By area: bit 0 listed, bit 1 open (it can be entered), bit 2 a scene was queued on arrival. ALLMAP clears all but bit 0 (ALLMAP@0x117..0x149) and walks aminit_chain_script_ids; AMINIT writes 3 where the area's story flags hold; ALLMAP sets bit 2 (@0x30d, @0x3b9), and bits 0 and 1 for every area with the debug cell G[0x64af0b] = 1 (@0x1a9..0x1df). Saved. |
| `0xe402f` | town_site_states | high | investigation | TOWN: by site, rebuilt on every pass (TOWN@0xef7..0x1060): bit 0 listed, 1 a scene waits, 2 a labyrinth with an open stage, 3 a script (DEAL), 4 site 1 (back to the map). Saved. |
| `0xe676a` | genma_party_sp_cost_cut | high | investigation | COUNTGENMA: genma_panel_sp_cost_cut summed (COUNTGENMA@0x133..0x141). Saved; COUNTGENMA recounts it. |
| `0xe676b` | character_class_change_state | high | investigation | Per character and CCINIT column 1..4: bit 0 once the rule fired (CCINIT@0x7..0x4e). Saved. |
| `0xe770b` | slot_voices | high | investigation | Per battle slot: the 40 voices, from unit_voices (SETEN@0xd5..0xe5), or the style's (SETCOS@0x0..0x84). Saved. |
| `0xe9a35` | genma_enemy_skill_rate | high | investigation | COUNTGENMA: genma_panel_enemy_skill_rate summed (COUNTGENMA@0x146..0x154). Saved; COUNTGENMA recounts it. |
| `0xed000` | scene_graphic_element_numbers | high | investigation | The graphic element numbers of a scene's layers, 101000, 101020, 101100 … 101260 and 103000 (INIT2@0x0..0x37): about 20,000 reads in 169 scripts ($1$SC0200@0xa1cb); INIT2's load restore reads them too (INIT2@0x387). Not saved; INIT2 writes it at every boot and load. |
| `0xeff65` | quad_alphas | high | investigation | 255 four times (INIT2@0x78): the alphas the scenes' screen polygon takes ($1$SC0200@0xb58); 1007 reads in 220 scripts. Not saved; INIT2 writes it at every boot and load. |
| `0xeff69` | quad_colours | high | investigation | 0xffffff four times (INIT2@0x7d): the colours the scenes' screen polygon takes ($1$SC0200@0xb58); 1007 reads in 220 scripts. Not saved; INIT2 writes it at every boot and load. |
| `0xf02c6` | scene_script_ids | high | investigation | SCINIT, by scene id: the scene's script (76 scripts; an append's carries its number in the top byte); the scene pass calls it (SYSTEM4@0x391). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xf29d6` | scene_offer_contexts | high | investigation | SCINIT, by scene id: the SCJUMP context that offers the scene, 1 to 12; scenes 6720 to 6722 are written twice, 2 then 9 (SCINIT@0xba4, @0xd43), while SCJUMP offers them in 2. No script reads it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0xf77f6` | scene_over_screen_flags | high | investigation | SCINIT, by scene id: 1 for the 64 scenes, 4000 to 6871, that play over the walker's screen; ALLMAP, FIELD and TOWN copy it into scene_over_screen (ALLMAP@0x2407, FIELD@0x11cb3, TOWN@0x1e7e). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xfed2b` | cg_pass_pictures | high | investigation | By pass: the base picture EVINIT sets (EVINIT@0x1c..0x21); the scene draws it (SC0000@0x1330). Not saved. |
| `0xfed4b` | cg_overlay_pictures | high | investigation | By pass: up to five pictures laid over the base (EVINIT@0x26); INIT2 copies them onto the CG after a load (INIT2@0x8be..0x917). Not saved. |
| `0xfedeb` | cg_overlay_x | high | investigation | By pass and overlay: the overlay's x (EVINIT@0x2b, INIT2@0x8f0). Not saved. |
| `0xfee8b` | cg_overlay_y | high | investigation | By pass and overlay: the overlay's y (EVINIT@0x30, INIT2@0x8fb). Not saved. |
| `0xfef2b` | cg_pass_save_pictures | high | investigation | By pass: the picture SAVE uses for the slot (SAVE@0x10af..0x10de); EVINIT sets it for 627 passes. Not saved. |
| `0xfef4f` | cg_gallery_events | high | investigation | CGINIT, by 250 × tab + 10 × page + place: the cell's CG event; SETMEMOIR and CGVIEWER set cg_event_id from it (SETMEMOIR@0x8c, CGVIEWER@0xcf8). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10165f` | cg_gallery_variations | high | investigation | CGINIT: the cell's variation, 1 to 8; 0 leaves the cell empty (SETMEMOIR@0xaa..0xc1, CGVIEWER@0xd16). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x103d6f` | cg_view_offset_x | high | investigation | By gallery cell: CGVIEWER draws the CG at minus it (CGVIEWER@0x14e5..0x14f7, @0x1e1e); no script writes it. Not saved. |
| `0x10647f` | cg_view_offset_y | high | investigation | By gallery cell: as cg_view_offset_x for y (CGVIEWER@0x150a, @0x1e43); no script writes it. Not saved. |
| `0x108b8f` | cg_gallery_alt_unlocks | high | investigation | CGINIT: up to three catalog resources, any of which unlocks every pass of the cell (SETMEMOIR@0xe2..0x150, CGVIEWER@0xd4e); only cells 121 to 123 have one. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1100bf` | cg_tab_sheets | high | investigation | The CG gallery's tab pictures: SO041A … SO041G at 0..6 (INIT2@0x23a..0x258), $1$SO041A at 20 and $2$SO041A at 21 ($1$AUTORUN@0xe6, $2$AUTORUN@0xe6); CGMODE reads them by tab (CGMODE@0xbd2, 0x145b). Not saved; INIT2 writes it at every boot and load. |
| `0x1100ea` | cg_page_seen_counts | high | investigation | SETMEMOIR, by tab and page: the passes seen (SETMEMOIR@0x1e6..0x1fc); CGMODE and CGVIEWER read it (CGMODE@0x97b, CGVIEWER@0xcbb). Not saved. |
| `0x1104d2` | cg_page_entry_counts | high | investigation | SETMEMOIR, by tab and page: the passes (SETMEMOIR@0x20a..0x220). Not saved. |
| `0x1108bc` | replay_entries | high | investigation | SPINIT, by 10 × page + slot: a replay script (SP….BIN) or a movie (OP.MP4, ED.MP4); HMODE runs or plays it (HMODE@0xf45..0xf50, @0x1234..0x123f). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110a4c` | replay_kinds | high | investigation | SPINIT: 1 a movie, 2 a script (HMODE@0x93c..0x95b). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110bdc` | replay_page_sheets | high | investigation | The replay room's page pictures: SO042A … SO042E at 0..4 and SO042Z at 30 (INIT2@0x25d..0x276), $1$SO042A at 10 and $2$SO042A at 11 ($1$AUTORUN@0xeb, $2$AUTORUN@0xeb); HMODE reads them by page (HMODE@0xa74, 0x191b). Not saved; INIT2 writes it at every boot and load. |
| `0x110c07` | replay_seen_flags | high | investigation | SETMEMOIR, by page and slot: 1 when the replay is unlocked in the catalog (SETMEMOIR@0x2a4..0x2df); HMODE reads it (HMODE@0x91a, @0x1983). Not saved. |
| `0x110d97` | music_unlock_resources | high | investigation | MUINIT, by track: the catalog resource that unlocks it (BGM….WAV or .XWM; OP.BIN and ED.BIN for tracks 1 and 37) (SETMEMOIR@0x388..0x38f). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110dfb` | music_bgm_numbers | high | investigation | MUINIT: the BGM MMODE plays, 2 to 52 (MMODE@0x97d). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110e5f` | music_pages | high | investigation | MUINIT: the track's page, 1 for all (SETMEMOIR@0x353). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110ec3` | music_slots | high | investigation | MUINIT: the track's place on its page, 1 to 38 (SETMEMOIR@0x361). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x110f27` | music_page_sheet | high | investigation | SO043A (INIT2@0x27b), the music room's page picture (MMODE@0xaea, 0x1075). Not saved; INIT2 writes it at every boot and load. |
| `0x110f52` | music_unlocked_tracks | high | investigation | SETMEMOIR, by page − 1 and place − 1: the track when unlocked, −1 when not (SETMEMOIR@0x36f..0x3c7); MMODE reads it (MMODE@0x926). Not saved. |
| `0x11156b` | bgm_track_positions | high | investigation | SNINIT, by track (an append's at its number + 60): columns 0 and 1 go to op 0x35c, 2 and 3 to op 0x35d (INIT2@0x44c..0x4f2, ROOM@0xd0..0xf6); column 0 is never written; 116 scripts read it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1116fc` | room_guide_character_ids | high | investigation | EUINIT, by guide: the character (20, 21, 52); ROOM sets the speaker cells from it (ROOM@0x759..0x78c) and draws only among guides with one (ROOM@0x27). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x111710` | room_guide_weights | high | investigation | EUINIT: the guide's chance (50, 30, 30) (ROOM@0x35..0x43). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x111724` | room_guide_bgm_tracks | high | investigation | EUINIT: the guide's BGM, 52 for all; ROOM puts it in bgm_track_in_play and applies its bgm_track_positions (ROOM@0xc4..0xf6); HMODE and MMODE return to it (HMODE@0x119d, MMODE@0x1299). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x111738` | room_guide_pictures | high | investigation | EUINIT: the guide's picture (CS020BAB.AGF, $1$'s, CS052AAA.AGF) (ROOM@0x885, HMODE@0x12e7, CGMODE@0xe71). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11174c` | room_guide_backgrounds | high | investigation | EUINIT: the background, BG001AA.AGF for all (ROOM@0x870, HMODE@0x12d2, CGMODE@0xe5c). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x111760` | room_guide_voices | high | investigation | EUINIT: five voices a guide (ANA0104.XWM to ANA0108.XWM; the appends' own) (ROOM@0x747, @0x80f). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1117c6` | option_item_tabs | high | investigation | OPINIT1, by 100 × page + item: the tab, 1 to 6 (page 31's 5 is CONFIGCV's). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x112766` | option_item_sort_codes | high | investigation | OPINIT1: the item's order in its tab (CONFIG1@0x13e5). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x113706` | option_item_controls | high | investigation | OPINIT1, by 200 × page + item (CONFIG1@0x195e): 1 a slider, 2 the master volume, 3 a volume, 4 a font list, 5 a switch. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x115646` | option_item_gauge_styles | med | investigation | OPINIT1, by 200 × page + item: a slider's style, 1 to 4 (1 the text speed, 2 the auto times, 3 colours and volumes, 4 alphas). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x117586` | option_item_minimums | med | investigation | OPINIT1, by 200 × page + item: a slider's lowest value; never written, so 0. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1194c6` | option_item_maximums | high | investigation | OPINIT1, by 200 × page + item: a slider's highest value (100, 255, 1000, 10000). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11b406` | option_item_steps | high | investigation | OPINIT1, by 200 × page + item: a slider's step (1, 10, 100). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11d346` | option_page_orders | high | investigation | OPINIT2, by page: the order CONFIG1 sorts the pages in (CONFIG1@0x13d7). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11d36e` | new_game_option_kinds | high | investigation | GSINIT, by option: 1 a choice (1 tutorials, 2 difficulty), 2 a bit of new_game_carry_over_bits (11 to 14), 3 a bit of new_game_switch_bits (21 to 23), 4 the recommended settings (31) (GAMESTART@0x5bd..0x715); INFOFA lists them by kind (INFOFA@0x7da..0x852). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11d397` | objective_sort_keys | high | investigation | FAINIT, by objective: INFOFA's order (INFOFA@0x862). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11d77f` | objective_required_flags | high | investigation | FAINIT: played flags (scene_played_flags[v − 1]) that must all be set for bit 0 (SETFATE@0xbe..0xf7). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11e337` | objective_forbidding_flags | high | investigation | FAINIT: played flags none of which may be set for bit 0 (SETFATE@0x118..0x151). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11eeef` | objective_bit2_required_flags | high | investigation | FAINIT: played flags that must all be set for bit 2 (SETFATE@0x25b..0x299). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11faa7` | objective_bit2_forbidding_flags | high | investigation | FAINIT: played flags that bar bit 2 (SETFATE@0x2ba..0x2f8); never written. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x12065f` | objective_bit1_required_flags | high | investigation | FAINIT: played flags that must all be set for bit 1 (SETFATE@0x184..0x1c2). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x121217` | objective_bit1_forbidding_flags | high | investigation | FAINIT: played flags that bar bit 1 (SETFATE@0x1e3..0x221); never written. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x121dd0` | glossary_sort_keys | high | investigation | VIINIT, by entry: INFOVO's order (INFOVO@0xc29). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1221b8` | glossary_line_conditions | high | investigation | VIINIT: six conditions for each of ten lines; a line shows when its first is 0 or one names a seen scene (scene_seen_flags[v − 1]) (INFOVO@0x110f..0x1181); line 0's open the entry (INFO@0x1c5..0x24a). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x130c18` | glossary_categories | high | investigation | VIINIT: the category, 1 to 9 (names in GS[0xdbf2..0xdbfa]); INFO counts only entries with one (INFO@0x1b7, INFOVO@0xc5b). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x131001` | profile_sort_keys | high | investigation | CIINIT, by profile: INFOCH's order (INFOCH@0xc7e). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1313e9` | profile_line_characters | high | investigation | CIINIT: a character for each of five lines; a line with one shows only while G[0x7bb9a + character] is set (INFOCH@0x1270..0x12a0, INFO@0x345..0x357). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x132771` | profile_line_conditions | high | investigation | CIINIT: three conditions for each of five lines, read as the glossary's (INFOCH@0x11ce..0x1268, INFO@0x2b6..0x314). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x136209` | profile_categories | high | investigation | CIINIT: the category, 1 to 10 (names in GS[0xdc06..0xdc0f]) (INFO@0x2a8, INFOCH@0xcb0). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1365f1` | profile_frames | high | investigation | CIINIT: 1 or 2, each drawn with its own frame (INFOCH@0x12fe..0x1343). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1369d9` | profile_pictures | high | investigation | CIINIT: the picture (CZ001B.AGF …) (INFOCH@0x109d). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x136dc2` | battle_info_sort_keys | high | investigation | BIINIT, by topic: INFOBA's order (INFOBA@0xc29). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1371aa` | battle_info_categories | high | investigation | BIINIT: the category, 1 to 8 (names in GS[0xdc1a..0xdc21]); INFO counts every topic with one as open (INFO@0x15e..0x18b). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x137592` | battle_info_pictures | high | investigation | BIINIT: the picture, BI001.AGF to BI182.AGF (INFOBA@0x1059). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13797a` | tutorial_window_x | high | investigation | TUINIT, by tutorial: the window's x, 325 for all; TUTORIAL lays the text at x + 18 (TUTORIAL@0x0..0x18), TUMES the picture by it (TUMES@0x45). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x137d62` | tutorial_window_y | high | investigation | TUINIT: the window's y, 610 for all (TUTORIAL@0xc..0x1f, TUMES@0x61). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x138162` | title_voice_speakers | med | investigation | 2, 13 and 14 at indexes 1..3 (INIT2@0x136..0x14a): the speaker of each title voice; TITLE reads it by the voice it picks, G[0x138161] (TITLE@0xd5, 0x1bd). Not saved; INIT2 writes it at every boot and load. |
| `0x138176` | title_voices | high | investigation | FIA1928.XWM, KUN1723.XWM and ANB1837.XWM at indexes 1..3 (INIT2@0x13b..0x14f): the voice TITLE plays, by the one it picks (TITLE@0xc7, 0x273). Not saved; INIT2 writes it at every boot and load. |
| `0x13818d` | speaker_ct_pictures | med | investigation | CNINIT: the speaker's CT###.AGF picture, for 40 speakers. STAGEREADY sets G[0x9b4dc + s] for each speaker 0..99 that has one (STAGEREADY@0x5cc..0x5ef) and TOWN tests it (TOWN@0x13bf); what draws the picture is not decoded. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x138575` | unit_sexes | high | investigation | EBINIT, for every unit and speaker: 1 男, 2 女, 3 無 (sex_labels). Every scene puts the speaker's into current_speaker_sex (SC0000@0x1069..0x1070), which picks a mob voice setting and the male voice switch. On CNINIT's grid. Not saved; INIT2 rebuilds it at every boot and load. Values: 1 Male, 2 Female, 3 Neither. |
| `0x13895d` | speaker_voice_characters | high | investigation | EBINIT, for every unit and speaker: the id whose voice setting its lines use, its own for 219 of 257 (150 and 151 → 30, 855 → 18, monsters → speakers 81..90; $2$ 53 → 52). Every scene reads voice_settings_by_character of it (SC0000@0x1075..0x1098). Written by EBINIT, not CNINIT, unlike amayui. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x138d45` | voice_settings_by_character | high | investigation | CVINIT, keyed by voice character (not by setting): the voice setting, 4..32 for 29 speakers; every scene reads it for the speaker's speaker_voice_characters, and takes setting 1, 2 or 3 by sex where it is 0 (SC0000@0x1075..0x10cc). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13912d` | voice_setting_name_colors | high | investigation | CVINIT: the setting's default name colour (0xffffff for 0..3, 0xffe100 for アヴァロ). INIT2 copies it into voice_name_colors where the profile left that negative (INIT2@0x29e..0x2e2), INITCONFIG4 resets them all to it (INITCONFIG4@0x68..0xa1); CONFIGCV@0x627 reads it. Not saved. |
| `0x139515` | voice_setting_default_volumes | high | investigation | CVINIT: the setting's default volume, 10000 for 28 settings, 9000, 8500 or 8000 for five. INIT2 copies it into voice_volumes where the profile left that negative (INIT2@0x2e5..0x329), INITCONFIG4 resets them all to it (INITCONFIG4@0x2c..0x65); CONFIGCV@0x63a reads it. Not saved. |
| `0x139900` | voice_setting_speakers | high | investigation | CVINIT: the speaker (1..118) a voice page row stands for; CONFIG2@0x1123..0x1149 and CONFIGCV@0x879 read it. Not saved. |
| `0x139ce8` | voice_setting_sort_keys | high | investigation | CVINIT: the voice page's order; CONFIG2 sorts the 1000 settings by it (CONFIG2@0x10cc). Not saved. |
| `0x13a0d0` | voice_setting_sample_voices | high | investigation | CVINIT: the sample voice the voice page plays (CONFIG2@0x106e, CONFIGCV). Not saved. |
| `0x13a4b8` | voice_setting_pictures | med | investigation | CVINIT: two pictures of the voice page row (CONFIG2@0x10fe, @0x146a; CONFIGCV@0xaf4). Not saved. |
| `0x13acc3` | stage_background_picture_id | high | investigation | STINIT: the floor's background picture (SETMAPTEX@0x7). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acc4` | stage_map_tint_color | high | investigation | STINIT: a colour for set-polygon-color (SETMAPTEX@0x233, DRAWMAP@0x198). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acc5` | stage_bgm_id | high | investigation | STINIT: the BGM, copied into G[0x57310] and G[0x57311] on a fresh entry (FIELD@0x5e3); STAGEREADY sets it for 19 floors. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acc6` | stage_battle_bgm_ids | med | investigation | STINIT, by the side fighting (0 side 1 and its allies, 1 a hostile side): copied into G[0x5177d] (FIELD@0xbd5b..0xbd94), which BTL@0x10b6 takes; likely the battle BGM. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acc8` | stage_map_y_offset | high | investigation | STINIT: subtracted from a drawn y (DRAWMAP@0x29b, FIELD@0x10702). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acc9` | stage_cell_alpha | high | investigation | STINIT: the alpha DRAWMAP@0x56a colours a cell with. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acca` | stage_cell_color | high | investigation | STINIT: that colour (DRAWMAP@0x56a). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13accb` | stage_turn_limit_outcome | high | investigation | STINIT, by cleared row: 1 wins at the turn limit (FIELD@0xc8b6). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13accd` | stage_turn_limit | high | investigation | STINIT, by cleared row: the turn limit (FIELD@0xc8a1). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13accf` | stage_cleared_conditions_kept | high | investigation | STINIT: 0 (every stage) lets SETSTAGE@0x1ad..0x1c2 overwrite a cleared stage's conditions. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd0` | stage_victory_capture_object_slots | high | investigation | STINIT: object slots one of which side 1 must hold to win, -1 every base (FIELD@0xe489..0xe598); only SETSTAGE's override writes it. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd3` | stage_victory_defeat_unit | high | investigation | STINIT: the enemies to defeat to win, -1 or -2 (FIELD@0xe599..0xe769). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd4` | stage_victory_story_flag | high | investigation | STINIT: a flag that must be set to win (FIELD@0xe76a). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd5` | stage_defeat_base_loss_mode | high | investigation | STINIT: how losing bases loses, 1 to 3 (FIELD@0xe306..0xe42b). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd6` | stage_defeat_story_flag | high | investigation | STINIT: a flag that loses the stage (FIELD@0xe42c). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acd7` | stage_side_alliances | high | investigation | STINIT, by side: its alliance (FIELD@0xe5e7, CALCBTPARAM@0xcc, CALCREVISE@0x20e, SETEN@0x30a). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acdc` | stage_tile_picture_ids | high | investigation | STINIT, by tile graphic: the floor's picture for it, else LAINIT's default (SETMAPTEX@0x94..0xd6). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13acf0` | stage_object_tile_x | high | investigation | STINIT, by object slot: its x (DRAWOBJ@0x43, FIELD@0x92f). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ad22` | stage_object_tile_y | high | investigation | STINIT, by object slot: its y (DRAWOBJ@0x4f, FIELD@0x93b). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ad54` | stage_object_type_ids | high | investigation | STINIT, by object slot: its kind, an OBINIT id; SETOBJ@0xd copies them into the live kinds G[0x3b1a21]. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ad86` | stage_object_base_value | high | investigation | STINIT, by object slot: its weight as a base (FIELD@0xe360, @0xe38e). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13adb8` | stage_object_primary_param | high | investigation | STINIT, by object slot: its payload by kind: a 玄磨ポイント (FIELD@0xb3bd), a card list (FIELD@0xab73), a dig table (FIELD@0xb2e6). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13adea` | stage_object_secondary_param | high | investigation | STINIT, by object slot: CHECKOBJ@0x388, FIELD@0xa506..0xa61c. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ae1c` | stage_object_reinforcement_interval_turns | high | investigation | STINIT, by object slot: the turns between its spawns (FIELD@0xd743..0xd797). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ae4e` | stage_object_reinforcement_spawn_limit | high | investigation | STINIT, by object slot: how many times it spawns (FIELD@0xd751). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13ae80` | stage_object_difficulty_mask | high | investigation | STINIT, by object slot: a bit by difficulty (SETOBJ@0x12b, SELSTAGE@0xf34). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13aeb2` | stage_object_required_story_flags | high | investigation | STINIT, by object slot: flags that must all be set (SETOBJ@0x171). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b010` | stage_object_forbidden_story_flags | high | investigation | STINIT, by object slot: flags none of which may be set (SETOBJ@0x1d2). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b10a` | stage_object_use_story_flags_by_side | high | investigation | STINIT, by object slot, by side: a flag its use sets (FIELD@0x9ecd..0x9eed). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b204` | stage_enemy_spawn_tile_x | high | investigation | STINIT, by enemy slot: its x (FIELD@0xaa5). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b236` | stage_enemy_spawn_tile_y | high | investigation | STINIT, by enemy slot: its y. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b268` | stage_enemy_spawn_object_slot | high | investigation | STINIT, by enemy slot: the object it is born from (FIELD@0x9a4, @0xd672). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b29a` | stage_enemy_side_ids | high | investigation | STINIT, by enemy slot: its side (FIELD@0x9f8, ADDEN@0x93). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b2cc` | stage_enemy_difficulty_mask | high | investigation | STINIT, by enemy slot: check-bit by the difficulty G[0xe872] (FIELD@0x5b4a). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b2fe` | stage_enemy_excluded_runs_mask | high | investigation | STINIT, by enemy slot: bit 0 leaves it out of an uncleared run, bit 1 a cleared one, bit 2 once defeated (FIELD@0x5b67..0x5bb9). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b362` | stage_enemy_random_selection_weight | med | investigation | STINIT, by enemy slot: nonzero puts it in its object's spawn list in place of placing it (FIELD@0x9b0, @0xd65a); 1 or 3. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b394` | stage_enemy_unit_id | high | investigation | STINIT, by enemy slot: its unit (FIELD@0x5b34, ADDEN@0xb, SELSTAGE@0xda8). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b3c6` | stage_enemy_min_level | high | investigation | STINIT, by enemy slot: SETEN@0x235..0x251 raises the level to it. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b3f8` | stage_enemy_max_level | high | investigation | STINIT, by enemy slot: copied into G[0x3b2392] (SETEN@0x256..0x26b). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b42a` | stage_enemy_auto_level_scale_divisor | high | investigation | STINIT, by enemy slot: the step of the level's rise, else the unit's own (SETEN@0x1cd..0x22e). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b45c` | stage_enemy_movement_routine_ids | med | investigation | STINIT, by enemy slot: copied into the unit's G[0x77d51] [3] (SETEN@0x78..0xa0); likely its move routines. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b4f2` | stage_enemy_battle_routine_ids | med | investigation | STINIT, by enemy slot: copied into G[0x77e7d] [3] (SETEN@0xa5..0xc2); never written. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b588` | stage_enemy_required_story_flags | high | investigation | STINIT, by enemy slot: flags that must all be set (FIELD@0x5bd7..0x5c17). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b6e6` | stage_enemy_forbidden_story_flags | high | investigation | STINIT, by enemy slot: flags none of which may be set (FIELD@0x5c38..0x5c78). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b7e0` | stage_deploy_point_tile_x | high | investigation | STINIT, by deployment point: its x (FIELD@0xde2, FELLOWDECK@0x16cd). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b7f4` | stage_deploy_point_tile_y | high | investigation | STINIT, by deployment point: its y. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b808` | stage_deploy_point_unit_ids | high | investigation | STINIT, by deployment point: a party member put on it (FIELD@0xeef..0xf2e, FELLOWDECK@0x1734). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b81c` | stage_deploy_point_first_visit_only | high | investigation | STINIT, by deployment point: 1 places that member only while the stage is not cleared (FIELD@0xefd). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b830` | stage_deploy_point_required_story_flags | high | investigation | STINIT, by deployment point: flags that must all be set (FIELD@0x5a92..0x5aa4). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13b894` | stage_deploy_point_forbidden_story_flags | high | investigation | STINIT, by deployment point: flags none of which may be set (FIELD@0x5aec); never written. Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `0x13bcec` | stage_labyrinth_ids | high | investigation | STINIT2, by stage: its labyrinth, -1 for the event battles 901..907 (FIELD@0x7, ALLMAP@0x239, CHECKSTAGE@0x1d, SELSTAGE@0x735). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13c0d4` | stage_floor_numbers | high | investigation | STINIT2, by stage: its floor (FIELD@0x13, CHECKSTAGE@0x167, SELSTAGE@0xc16). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13c4bc` | stage_prerequisite_labyrinth_ids | high | investigation | STINIT2, by stage: with stage_prerequisite_floor_numbers, the stage that must be cleared first (CHECKSTAGE@0x127..0x196). 21 stages. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13c8a4` | stage_prerequisite_floor_numbers | high | investigation | STINIT2, by stage: that stage's floor (CHECKSTAGE@0x16e). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13cc8c` | stage_required_story_flag_ids | high | investigation | STINIT2, by stage: flags that must all be set to open it (CHECKSTAGE@0x90..0xc9). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x13e7e4` | stage_forbidden_story_flag_ids | high | investigation | STINIT2, by stage: flags none of which may be set (CHECKSTAGE@0xea..0x123). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x14033c` | stage_select_numbers | med | investigation | STINIT2, by stage: a number SELSTAGE@0x1e43..0x1eb8 draws; likely the recommended level. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x140724` | stage_treat_as_cleared_flags | high | investigation | STINIT2, by stage: 1 plays it with the cleared row of the turn limit, texts and conditions (FIELD@0x616, @0xc893; SETSTAGE@0x198). 26 stages. Not saved; INIT2 rebuilds it at every boot and load. Values: 1 Yes. |
| `0x140b0c` | stage_event_entry_flags | med | investigation | STINIT2, by stage: 1 (stage 21 only) makes SELSTAGE@0x10a5 enter it at once and ALLMAP@0x22b list it on the world map. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x140ef4` | stage_sortie_limits | high | investigation | STINIT2, by stage: the most units the party deploys, 12 (FIELD@0x690, FELLOWDECK@0x1659). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1412dc` | stage_sort_keys | high | investigation | STINIT2, by stage: SELSTAGE@0x703 orders the floors by it; INFOEN@0x10b5. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1416c6` | routine_move_providers | high | investigation | The move step's provider p: MVRTN calls RTN_M<p> (MVRTN@0x12b..0x186); 0 ends the routine. RTINIT. Not saved. |
| `0x14da16` | routine_move_chances | high | investigation | The move step's chance in percent (MVRTN@0x157..0x16e). RTINIT. Not saved. |
| `0x159d66` | routine_move_first_params | high | investigation | The step's first parameter, read by 29 providers. RTINIT. Not saved. |
| `0x1660b6` | routine_move_second_params | high | investigation | The step's second parameter, read by 18 providers. RTINIT. Not saved. |
| `0x172406` | routine_move_third_params | high | investigation | The step's third parameter (RTN_M011 and 7 more providers). RTINIT. Not saved. |
| `0x196df6` | routine_move_use_limits | med | investigation | How many times the step runs for a slot: MVRTN skips it once the slot's count G[0x77fa9 + 50 x slot + step] has reached it (MVRTN@0x2b6..0x2f3). RTINIT. Not saved. |
| `0x1a3146` | routine_move_required_flags | high | investigation | Three flags a step, 3 x step + k, each of which must be set (G[0xfc8 + flag - 1] = 1) for MVRTN to run the step (MVRTN@0x1c5..0x23c). RTINIT writes no record of it. Not saved. |
| `0x1c7b36` | routine_move_forbidden_flags | high | investigation | Three flags a step, 3 x step + k, each of which must be clear for MVRTN to run the step (MVRTN@0x240..0x2b2). RTINIT. Not saved. |
| `0x1ec526` | routine_battle_providers | high | investigation | The battle step's provider p: BTRTN calls RTN_B<p> (BTRTN@0x2fb..0x35c); 0 ends the routine. RTINIT. Not saved. |
| `0x1f8876` | routine_battle_chances | high | investigation | The battle step's chance in percent, against the slot's pre-rolled G[0x50fad + 20 x slot + step] (BTRTN@0x327..0x344). RTINIT. Not saved. |
| `0x204bc6` | routine_battle_skills | high | investigation | The battle step's skill (5, 353.., 685..689; RTN_B004@0x0); 788..792 name no SKINIT record. RTINIT. Not saved. |
| `0x241c56` | routine_battle_use_limits | med | investigation | As routine_move_use_limits, against G[0x79331 + 50 x slot + step] (BTRTN@0x49e..0x4db). RTINIT writes no record of it. Not saved. |
| `0x24dfa6` | routine_battle_required_flags | high | investigation | As routine_move_required_flags, for BTRTN (BTRTN@0x3ad..0x424). RTINIT writes no record of it. Not saved. |
| `0x272996` | routine_battle_forbidden_flags | high | investigation | As routine_move_forbidden_flags, for BTRTN (BTRTN@0x428..0x49a). RTINIT writes no record of it. Not saved. |
| `0x297387` | terrain_tile_graphics | high | investigation | LAINIT, by terrain: the tile graphic DRAWMAP@0x77e draws. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2973ff` | terrain_layers | high | investigation | LAINIT, by terrain: 1 or 2 by pair, 3 the 隠し平地 kinds (MVSEEK@0x63d, FIELD@0x7a2, SETLAND@0x91 and six more); what 1 and 2 tell apart is not decoded. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297427` | terrain_element_ids | med | investigation | LAINIT, by terrain: likely its element (冷却 3 for water, 火炎 4 for lava, 電撃 5 for 電撃流); CALCSUPPORT@0x638, STATUS@0x173c. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29744f` | terrain_movement_costs | high | investigation | LAINIT, by terrain: its movement cost, 1..3 (MVSEEK@0x5cd). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297477` | terrain_required_skill_ids | high | investigation | LAINIT, by terrain: skills that let a unit in (MVSEEK@0x6af..0x6e3, FIELD@0x42d4). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2974ef` | terrain_footstep_sound_ids | high | investigation | LAINIT, by terrain: the sound effect FIELD@0x9b7f..0x9bdd plays as a unit steps on it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297517` | terrain_battle_picture_ids | med | investigation | LAINIT, by terrain: likely the picture BTL@0x221b..0x2230 loads for a unit standing on it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29753f` | terrain_battle_picture_draw_modes | med | investigation | LAINIT, by terrain: BTL@0x2841..0x285d; 1 for 11 kinds. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297567` | terrain_tile_default_picture_ids | high | investigation | LAINIT, by tile graphic: the picture SETMAPTEX@0x94 uses where the stage has none. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29757c` | object_type_picture_ids | high | investigation | OBINIT, by kind: its picture (SETMAPTEX@0x252). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2975e0` | object_type_picture_widths | high | investigation | OBINIT, by kind: DRAWOBJ@0x131. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297644` | object_type_picture_heights | high | investigation | OBINIT, by kind: DRAWOBJ@0x7b. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2976a8` | object_type_frame_counts | high | investigation | OBINIT, by kind: DRAWOBJ@0x241. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29770c` | object_type_modes | high | investigation | OBINIT, by kind: 1 held objects, 2 objects used up, 3 採取 and 発掘 (FIELD@0xa0e1.., SETOBJ@0x255). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297770` | object_type_draw_modes | high | investigation | OBINIT, by kind: DRAWOBJ@0x30c; 1 for 回復の羽／赤 only. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297838` | object_type_use_limits | high | investigation | OBINIT, by kind: CHECKOBJ@0x11, SETOBJ@0x21b. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29789c` | object_type_uses_reset_each_visit | high | investigation | OBINIT, by kind: FIELD@0x57e..0x597 clears its use counts as the floor starts. Not saved; INIT2 rebuilds it at every boot and load. Values: 1 Yes. |
| `0x297900` | object_type_required_story_flag | high | investigation | OBINIT, by kind: a flag that must be set to use it (CHECKOBJ@0x3f, FIELD@0xb538); the doors 9002..9004 and 9042. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297964` | object_type_side_1_only | high | investigation | OBINIT, by kind: CHECKOBJ@0x85. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2979c8` | object_type_allowed_unit_ids | high | investigation | OBINIT, by kind: only these units use it (CHECKOBJ@0xa8). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297af4` | object_type_required_skill_id | high | investigation | OBINIT, by kind: 52 開錠, 51 発掘, 16 飛行 (CHECKOBJ@0x110, MVSEEK@0x2a2). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297b58` | object_type_sparing_skill_ids | high | investigation | OBINIT, by kind: skills that spare a unit the hazard (CHECKOBJ@0x204). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297c84` | object_type_unit_bonuses | high | investigation | OBINIT, by kind: for a unit on it (CALCBTPARAM@0x910, STATUS@0xd77). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x297f40` | object_type_turn_hp_sp_fs | high | investigation | OBINIT, by kind: the change a unit on it gets each turn (FIELD@0xaa71, STATUS@0xfd8). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29806c` | object_type_barriers | high | investigation | OBINIT, by kind: 1 bars the cell (FIELD@0x46ea, MVSEEK@0x28d). Not saved; INIT2 rebuilds it at every boot and load. Values: 1 Yes. |
| `0x2980d0` | object_type_door_modes | med | investigation | OBINIT, by kind: the doors, 1 those that open, 2 封鎖された扉 and 茸扉 (CHECKOBJ@0x2df, MVSEEK@0x2e1, CALCOCC@0x35c). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x298134` | object_type_state_picture_ids | high | investigation | OBINIT, by kind: FIELD@0xe02c picks one by the object's state. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2981fc` | object_type_use_movie_ids | med | investigation | OBINIT, by kind: what FIELD@0xa7a0 passes to label_1067b as it is used, as card_movie_ids; likely a movie. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x298261` | hall_art_picture_ids | high | investigation | HAINIT, by record: its picture (SETHALLTEX@0xf4). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x298649` | hall_art_labyrinth_ids | high | investigation | HAINIT, by record: its labyrinth (SETROOM@0x149). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x298a31` | hall_art_floor_numbers | high | investigation | HAINIT, by record: its floor (SETROOM@0x157). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x298e19` | hall_art_tile_x | high | investigation | HAINIT, by record: its cell's x (SETROOM@0x245). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x299201` | hall_art_tile_y | high | investigation | HAINIT, by record: its cell's y (SETROOM@0x251). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2995e9` | hall_art_centered | high | investigation | HAINIT, by record: DRAWMAP@0x1609. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2999d1` | hall_art_cell_only | high | investigation | HAINIT, by record: 1 places it on its cell, else on the cell's room (SETROOM@0x25d..0x290). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29a971` | hall_art_required_story_flags | high | investigation | HAINIT, by record: flags that must be set (SETROOM@0x195). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29b141` | hall_art_forbidden_story_flags | high | investigation | HAINIT, by record: flags that must not be (SETROOM@0x1f8). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29b911` | mission_sort_keys | med | investigation | MIINIT, by mission (5 x stage + slot): 10 x (slot + 1); AIM@0x656 and STAGECLEAR@0x4e4 take the stage's row; likely its order. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29cc99` | mission_money_rewards | high | investigation | MIINIT, by mission (5 x stage + slot): AIM@0x85a, CHECKMISSION@0x1f5, STAGECLEAR@0x91d. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29e021` | mission_reward_item_ids | high | investigation | MIINIT, by mission (5 x stage + slot): AIM@0x889, STAGECLEAR@0x94c. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x29f3a9` | mission_reward_item_counts | high | investigation | MIINIT, by mission (5 x stage + slot): CHECKMISSION@0x208, STAGECLEAR@0x9a6. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2a1ab9` | mission_kinds | high | investigation | MIINIT, by mission (5 x stage + slot): 1 all, 2 first clear, 3 turns, 4 gates or enemies, 5 occupation, 6 collect, 7 defeats (CHECKMISSION@0x1d..0x3e2). Not saved; INIT2 rebuilds it at every boot and load. Values: 1 Every mission, 2 First clear, 3 Turns, 4 Gates or enemies, 5 Occupation, 6 Collection, 7 Defeats. |
| `0x2a2e41` | mission_counted_ids | med | investigation | MIINIT, by mission (5 x stage + slot): the object kind kind 6 counts or the unit kind 7 counts (FIELD@0x9f77, SETOBJ@0xf5). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2a41c9` | mission_required_counts | high | investigation | MIINIT, by mission (5 x stage + slot): the target (CHECKMISSION@0x199, @0x2c5, @0x350). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2a5551` | mission_required_story_flags | high | investigation | MIINIT, by mission (5 x stage + slot): flags that must be set (CHECKMISSION@0x395). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aa372` | card_types | high | investigation | CDINIT2, by card: 2 item, 3 money, 4 recovery, 5 trap, 6 transfer (FIELD@0xafdb). Not saved; INIT2 rebuilds it at every boot and load. Values: 2 Item, 3 Money, 4 Recovery, 5 Trap, 6 Transfer. |
| `0x2aa8ea` | card_item_ids | high | investigation | CDINIT2, by card: the item given (FIELD@0xae9d..0xaef1). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aa9b2` | card_item_counts | high | investigation | CDINIT2, by card: FIELD@0xaeca. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aab42` | card_money_minimums | high | investigation | CDINIT2, by card: FIELD@0xaef4..0xaf3f. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aac0a` | card_money_maximums | high | investigation | CDINIT2, by card: FIELD@0xaf0e. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aacd2` | card_recovery_minimums | high | investigation | CDINIT2, by card: by value, the least recovered (FIELD@0xad13..0xad86). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2aaf2a` | card_recovery_maximums | high | investigation | CDINIT2, by card: FIELD@0xad45. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ab182` | card_damage_minimums | high | investigation | CDINIT2, by card: the trap's damage (FIELD@0xadb2..0xae25). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ab3da` | card_damage_maximums | high | investigation | CDINIT2, by card: FIELD@0xade4. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ab632` | card_condition_levels | high | investigation | CDINIT2, by card: by condition, the level given (FIELD@0xaf70..0xafd5). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2acda2` | card_movie_ids | med | investigation | CDINIT2, by card: what FIELD@0xae65 passes to label_1067b. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ace6b` | card_list_weights | high | investigation | CDINIT, by list entry: weight = column 0 + (turn / column 1) x column 2 (FIELD@0xac13..0xac59). Not saved; CDINIT writes it on each use. |
| `0x2acf97` | card_list_card_ids | high | investigation | CDINIT, by list entry: its card (FIELD@0xabef..0xac04). Not saved; CDINIT writes it on each use. |
| `0x2acffc` | dig_table_roll_thresholds | high | investigation | DIINIT, by table and slot: the roll that drops the item (DIG@0x1c0). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ad7cc` | dig_table_item_ids | high | investigation | DIINIT, by table and slot: the item (DIG@0x6c, SELSTAGE@0xaaf). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2af325` | genma_point_values | high | investigation | GMINIT, by point: the points it gives, 1 (ADDGEM@0x1, COUNTGEM@0x36, FIELD@0xb3ae). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2afaf6` | genma_panel_costs | high | investigation | GEINIT, by panel: its cost in points, 1 (COUNTGEM@0x85, GENMAPANEL@0xef8). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2b1266` | genma_panel_element_power | high | investigation | GEINIT, by panel, by element: the party's power, in tenths (COUNTGENMA@0xfd). Not saved; INIT2 rebuilds it at every boot and load. Column names: `element_names`, element 0 naming column 0. |
| `0x2b31a6` | genma_panel_element_resistance | high | investigation | GEINIT, by panel, by element: the party's resistance, in tenths (COUNTGENMA@0xbd). Not saved; INIT2 rebuilds it at every boot and load. Column names: `element_names`, element 0 naming column 0. |
| `0x2b50e6` | genma_panel_enemy_element_resistance | high | investigation | GEINIT, by panel, by element: the enemies' resistance, in tenths (COUNTGENMA@0xdd). Not saved; INIT2 rebuilds it at every boot and load. Column names: `element_names`, element 0 naming column 0. |
| `0x2b7026` | genma_panel_stat_bonuses | high | investigation | GEINIT, by panel: stat bonuses in tenths (COUNTGENMA@0x7d). Not saved; INIT2 rebuilds it at every boot and load. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x2b9f06` | genma_panel_skill_rate | high | investigation | GEINIT, by panel: スキル発動率, in tenths (COUNTGENMA@0x120). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ba2ee` | genma_panel_sp_cost_cut | high | investigation | GEINIT, by panel: 消費SP軽減, in tenths (COUNTGENMA@0x133). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2ba6d6` | genma_panel_enemy_skill_rate | high | investigation | GEINIT, by panel: the enemies' スキル発動率, in tenths (COUNTGENMA@0x146). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2baea6` | genma_panel_gather_levels | high | investigation | GEINIT, by panel: 採取ＬＶ and 発掘ＬＶ, in tenths (COUNTGENMA@0x159). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2bb676` | genma_panel_icons | med | investigation | GEINIT, by panel: 0..13, GENMAPANEL@0x9459; likely its icon. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2bba5e` | genma_panel_board | high | investigation | GEINIT, by row and column: the panel there, one cell a panel, rows 0..44 and columns 0..22 written (GENMAPANEL@0x1b56..0x1ca3). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x2bc422` | unit_stage_appearances | high | investigation | STINIT2, by unit and stage (1000 x unit + stage): 1 where the unit appears in the stage, 749 cells; INFOEN@0x203b..0x21b5 lists them as the unit's 出現ステージ, with イベント戦闘 for labyrinth -1. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x3b0662` | item_source_bits | high | investigation | By item: where it can be had, a bit each: 0 and 1 DIINIT, 2 EBINIT, 3 ALINIT (a workshop recipe makes it), 4 SHINIT2 (the shop sells it), 5 ALINIT (a furnace recipe makes it); each with its fragments. INFOIT draws a mark per set bit 0..4 (INFOIT@0x272d..0x279c); no script reads bit 5. Not saved. |
| `0x3b1a53` | party_sortie_limit | high | investigation | The most units the party deploys on this floor: stage_sortie_limits clamped to 1..15 (FIELD@0x690..0x6bd); DRAWCHP@0x11ae and FIELD@0x54fe, @0x5c82 read it. Not saved; FIELD sets it on entry. |
| `0x3b1a5a` | direction_step_x | high | investigation | 0, 0, −1, 0, 1 (INIT2@0xf0): a step's x by direction 0..4; ATSEEK, BOMBSEEK, DRAWMAP, FIELD, MVSEEK, SETROOM and SETROUTE index it by a direction (ATSEEK@0xb4). Not saved; INIT2 writes it at every boot and load. |
| `0x3b1a5f` | direction_step_y | high | investigation | 0, 1, 0, −1, 0 (INIT2@0xf5): a step's y by direction 0..4 (ATSEEK@0xce). Not saved; INIT2 writes it at every boot and load. |
| `0x3b1a67` | stat_bounds | med | investigation | Two rows of twelve bounds by stat column, 100 × 9, 999, 100, 100 and 200 × 9, 999, 200, 200 (INIT2@0xff, 0x104): ADDEXP, CALCCC, DRAWSTATUS, SETEN, UNITECH and USEITEM read row 0 (ADDEXP@0x9cc), CALCREVISE row 1 (CALCREVISE@0xc89). Not decoded further. Not saved; INIT2 writes it at every boot and load. |
| `0x3b1a7f` | stat_minimums | med | investigation | −99, −99, 0 × 6, 1, 1, 0, 0 by stat column (INIT2@0x109); CALCREVISE reads them (CALCREVISE@0xc4f). Not decoded further. Not saved; INIT2 writes it at every boot and load. |
| `0x3b290c` | unit_sounds | med | investigation | EBINIT: a sound file (SEM###.WAV) for 99 units; FIELD reads it (FIELD@0x9afa..0x9b14); what it plays for is not decoded. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x3b2cf4` | unit_voices | high | investigation | EBINIT: voice files, columns 0..29 written for 115 units (unit 1 AVA0017.XWM …). SETEN copies the 40 into slot_voices (SETEN@0xd5), SETCOS where the style has none (SETCOS@0x69); FELLOWPREPARE plays column 0 (@0x15dd), STAGECLEAR 6 (@0x8a), REWARD a computed one (@0x39c); what each column says is not decoded. Not saved. |
| `0x3bc934` | unit_pictures | high | investigation | EBINIT: picture files: 0 CN###A, 1 CO###A, 2 CR###A, 3..5 CA###AA..AC, 6 and 7 CIC###AD, AE, 8 and 9 CP###AA, AB, 10 and 11 CIC###AA, AC, 12 CB###AA, 13 CE###A, 14 CD###A. SETEN copies the 15 into slot_pictures (SETEN@0xfc), SETCOS where the style has none (SETCOS@0xf0); column 5 is read by DRAWCHP, DRAWUNITLIST and FELLOWDECK, 0, 8 and 12 by INFOEN (@0xcf4, @0x190a, @0x2250). Not saved. |
| `0x3c03cc` | unit_live2d_models | high | investigation | EBINIT: the unit's Live2D model (BM###A.MOC3), each with a SETL2DMOC branch. SETEN copies it into slot_live2d_models (SETEN@0x12a), SETCOS where the style has none (SETCOS@0x16f); INFOEN@0x2260. Not saved. |
| `0x3c07b4` | unit_live2d_motions | high | investigation | EBINIT: the model's motion (BM###A.MOTION3.JSON); SETEN copies it into slot_live2d_motions (SETEN@0x13d), which BTL loads (BTL@0x215e..0x2165); SETCOS@0x182, INFOEN@0x226c. Not saved. |
| `0x3c0b9c` | unit_append_stamps | high | investigation | EBINIT: the append a unit comes from ($n$ writes n: 1 or 2; 22 units); no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3c0f84` | unit_sort_keys | med | investigation | EBINIT: the unit's order (10..14220), written by every unit; DRAWFIT, INFOEN, SELSTAGE and SETUNITLIST read it. Not saved. |
| `0x3c136c` | unit_bestiary_listed | med | investigation | EBINIT: 1 for 233 units, the ones the 情報 book lists; INFO, INFOEN and SELSTAGE read it. Not saved. |
| `0x3c1754` | unit_races | high | investigation | EBINIT: the race, 1..15 (race_names); CALCILL@0x5f, CALCDMG, SETARMSTATE, DRAWSTATUS, INFOEN and four more read it. Not saved. |
| `0x3c1b3c` | unit_boss_classes | med | investigation | EBINIT: 1..4 for 29 units; a condition whose G[0x49fa69] entry is 0 does not take on a unit with one (CALCILL@0x19..0x43); DRAWCHSTATE draws a mark for it (DRAWCHSTATE@0xf3..0x108); CALCDMG@0x849 and FIELD@0xbd0a read it. Named after amayui's. Not saved. |
| `0x3c1f24` | unit_character_ids | high | investigation | The character a unit stands for, else (0) the unit's own id: UNITECH, SETCH, ADDCOS, CALCCC and 29 more read it (UNITECH@0x2a..0x47). No script writes it, so every character is the unit of the same id. Not saved. |
| `0x3c230c` | unit_elements | high | investigation | EBINIT: the unit's element, 1..7 (element_names); CALCREVISE copies it into slot_elements (CALCREVISE@0xf6..0x10b), which the element bonds match; DRAWCHP, DRAWUNITLIST, FELLOWDECK and FELLOWUNION read it. Not saved. |
| `0x3c26f4` | unit_resistances | high | investigation | EBINIT: resistances in columns 1..7, −5..6, by element_names. UNITECH copies them to character_resistances on the first join (UNITECH@0x15a..0x17a), SETEN to slot_resistances (SETEN@0x5e5..0x5f7); INFOEN reads them. Not saved. Column names: `element_names`, element 0 naming column 0. |
| `0x3c4634` | unit_default_attack_items | med | investigation | EBINIT: the item (3001..3075) an empty weapon slot holds; EQUIP, CALCSCOPE, CALCVOL, DRAWSTATUS, FELLOWPREPARE and INFOEN read it. Not saved. |
| `0x3c4a1c` | unit_exclusive_slot_masks | med | investigation | A mask over the equipment slots that SETARMSTATE tests by the item's slot before the item's wearer list (SETARMSTATE@0xd5..0xf1; DRAWFIT@0x32a), as amayui's. No script writes it, so no slot is restricted. Not saved. |
| `0x3c4e04` | unit_equippable_masks | high | investigation | EBINIT: a mask over the item categories, for 30 units; an item of slots 0..4 may be equipped only when its item_categories bit is set (SETARMSTATE@0x4f..0x56, @0xc0..0xc7); STATUS, DRAWFIT and DRAWSTATUS read it. Not saved. |
| `0x3c51ec` | unit_element_masks | med | investigation | EBINIT: three elements a unit, as bits (14..162), for 30 units; an item of slot 5 (the spells, 魔術) may be set only when its item_elements bit is set (SETARMSTATE@0x5b..0xb6); DRAWFIT and DRAWSTATUS read it. Not saved. |
| `0x3c55d4` | unit_initial_equipment | high | investigation | EBINIT: five items (1005..3071) for 42 units; UNITECH copies them into roster_equipment (UNITECH@0x3d5..0x3e0), SETEN into the slot's equipment G[0x5b381] (SETEN@0x627..0x632). Not saved. |
| `0x3c695c` | unit_initial_spells | med | investigation | EBINIT: three items 4003..4111 for 13 units, likely spells (the items CALCREVISE turns into skills, item_skills, CALCREVISE@0x488..0x4d0); UNITECH copies them into roster_spells (UNITECH@0x410..0x41b), SETEN into slot_spells (SETEN@0x662..0x66d); INFOEN@0x1baa. Not saved. |
| `0x3c7514` | unit_skills | high | investigation | EBINIT: eight skills; SETEN copies them into slot_skills (SETEN@0x683..0x760), UNITECH sets their character_learned_skill_flags on the first join (UNITECH@0x19e..0x1cb); FIELD and INFOEN read them. Not saved. |
| `0x3c9454` | unit_start_levels | high | investigation | EBINIT: the starting level, 1..70; UNITECH copies it into character_levels on the first join (UNITECH@0xed..0xfb); SETEN, GAMESTART, INFOEN and SELSTAGE read it. Not saved. |
| `0x3c983c` | unit_level_caps | high | investigation | EBINIT: 99 for every unit; ADDEXP gives experience only while the character's level is below it, and no more than it leaves (ADDEXP@0x239..0x2cb); SELSTAGE and SETEN read it. Not saved. |
| `0x3c9c24` | unit_auto_level_divisors | med | investigation | EBINIT: 1 for 204 units; SETEN@0x1ea and SELSTAGE@0x240c read it. Named after amayui's. Not saved. |
| `0x3ca00c` | unit_exp_level_limits | med | investigation | EBINIT: 8..99 for 204 units; COMMITBTL takes a defeated slot's level at most this for the level gap its experience percentage comes from (COMMITBTL@0x1a9..0x32f, the reads at @0x1bc and @0x1e0). Named after amayui's. Not saved. |
| `0x3ca3f4` | unit_base_stats | high | investigation | EBINIT: base stats; the row has 12 columns, amayui's 13 without ＣＰ: 0 命中, 1 回避, 2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＨＰ, 10 ＳＰ, 11 ＦＳ, read from GEINIT's bonus names and the columns they write (GEINIT@0x0..0x876), USEITEM's growth item for 運 (USEITEM@0xf9..0x107) and MVSEEK's range (MVSEEK@0x2c). UNITECH copies them to character_stats on the first join (UNITECH@0x10c..0x12c), SETEN to slot_stats; INFOEN draws them (INFOEN@0x1da0..0x1f0b). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3cd2d4` | unit_stat_growth | med | investigation | EBINIT: growth per level in hundredths (アヴァロ's ＨＰ 150), column 8 never written; UNITECH (UNITECH@0x21a..0x26d), SETEN and ADDEXP apply it. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3d01b4` | unit_stat_caps | high | investigation | EBINIT: stat caps, columns 0..8, for the 30 units who join; UNITECH copies them to character_stat_caps on the first join (UNITECH@0x133..0x153). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x3d3094` | unit_exp_rewards | high | investigation | EBINIT: 10..50 for 203 units; the experience a fight with the unit gives, times COMMITBTL's percentage for the level gap, at least 1 (COMMITBTL@0x334..0x36c); DRAWSTATUS and INFOEN read it. Not saved. |
| `0x3d347c` | unit_drop_items | high | investigation | EBINIT: five drop items; COMMITBTL gives one when its chance comes up (COMMITBTL@0x4fd, @0x6fe..0x717); INFOEN reads them; on joining a drop of chance 100 or more is given as items (UNITECH@0x48e..0x4fd). Not saved. |
| `0x3d4804` | unit_drop_chances | high | investigation | EBINIT: each drop's chance, 1..500; COMMITBTL rolls against it (COMMITBTL@0x6e0..0x709); UNITECH gives chance / 100 of an item whose chance is 100 or more (UNITECH@0x49c..0x4e3). Not saved. |
| `0x3d5b8c` | unit_drop_required_flags | high | investigation | EBINIT: two story flags a drop, column 2 × drop + k, each the flag + 1; COMMITBTL keeps a drop only while each nonzero one is set (COMMITBTL@0x51b..0x58d). Every unit writes 8001 for its first drop's first. Not saved. |
| `0x3d829c` | unit_drop_excluding_flags | high | investigation | A story flag + 1 a drop: COMMITBTL drops a drop whose flag is set (COMMITBTL@0x595..0x5ce). No script writes it, so no drop is excluded. Not saved. |
| `0x3d9624` | unit_wide_picture_flags | low | investigation | EBINIT: 1 for 25 units; SETCOS copies it into slot_wide_picture_flags when the style has no Live2D model (SETCOS@0x18e..0x19c); INFOEN@0x234d, @0x23b8, @0x2cc6 read it. Named after amayui's. Not saved. |
| `0x3d9a0c` | unit_field_object_types | low | investigation | EBINIT: 7 for unit 700 only (EBINIT@0xfb55); FIELD@0xad8, @0x44ed, DRAWOBJ@0x1e0, SELSTAGE@0xdda, SETMAPTEX and STATUS read it. Named after amayui's. Not saved. |
| `0x3d9df4` | unit_move_routines | med | investigation | EBINIT: the move routine, 101..215, for 204 units; SETEN copies it into slot_move_routines. Not saved. |
| `0x3da1dc` | unit_battle_routines | med | investigation | EBINIT: the battle routine, 101..215, for 204 units; SETEN copies it into slot_battle_routines. Not saved. |
| `0x3dadb8` | style_sort_keys | high | investigation | COINIT, keyed 30 × character + style: 10, 20 or 30, written by every style; INFOEN sorts a character's 30 styles by it (INFOEN@0xe17..0xe27); SETTOOLLIST@0x33e. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x3db970` | style_info_listed | med | investigation | COINIT: 1 for six styles; a style 2 or above with 1 is its own entry of the 情報 book (INFOEN@0xe59..0xe79, INFO@0x452..0x487). Not saved. |
| `0x3dc528` | style_pictures | high | investigation | COINIT: the style's pictures, unit_pictures' columns (CN001B …), for 17 styles; SETCOS puts each nonzero one into slot_pictures, the unit's where 0 (SETCOS@0x87..0x10b); DRAWCHP, DRAWFIT, DRAWUNITLIST, FELLOWDECK, FELLOWUNION, INFOEN and SHOWPOP read it. Not saved. |
| `0x3e74f0` | style_voices | high | investigation | COINIT: the style's voices, unit_voices' columns (AVA0047.XWM …), columns 0..29 for 13 styles (the 精神入替状態 ones, 魔法天使, 城砦精霊); SETCOS puts each nonzero one into slot_voices, the unit's where 0 (SETCOS@0x0..0x84); FELLOWPREPARE, REWARD and STAGECLEAR read it. Not saved. |
| `0x4049b0` | style_live2d_models | high | investigation | COINIT: the style's Live2D model (BM001B.MOC3 …), for 10 styles; when set, SETCOS puts it, style_live2d_motions and style_wide_picture_flags into the slot, else the unit's (SETCOS@0x10e..0x19c); INFOEN@0x22bd. Not saved. |
| `0x405568` | style_live2d_motions | high | investigation | COINIT: the model's motion (BM001B.MOTION3.JSON …); SETCOS@0x137, INFOEN@0x22df. Not saved. |
| `0x406120` | style_wide_picture_flags | low | investigation | The style's counterpart of unit_wide_picture_flags, which SETCOS copies into slot_wide_picture_flags with a style model (SETCOS@0x14e..0x160). No script writes it. Not saved. |
| `0x406cda` | item_sort_keys | high | investigation | The list order: the item screens sort the ids by it (INFOIT@0xc29, ALCHEMY@0xd66, FURNACE@0xd61, IMPROVE@0xd6f, MART@0xb4a, PAWN@0xa93, REWARD, SELSTAGE, SETTOOLLIST). ITINIT. Not saved. |
| `0x408062` | item_ranks | high | investigation | The rank 0..4: DIG compares it with the dig level (DIG@0x118), REWARD with 4 and 5 (REWARD@0x8ab, @0x121d), SELSTAGE with a stage's level (SELSTAGE@0x2b65). ITINIT. Not saved. |
| `0x4093ea` | item_categories | high | investigation | The category 0..27 (item_category_names; 101 reads in 32 scripts); ADDITEM gives nothing of category 0 (ADDITEM@0x1..0xf). ITINIT. Not saved. |
| `0x40a772` | item_book_flags | high | investigation | 1 when the item has a book entry (INFO@0x4ec, INFOIT@0xc5b, SETTOOLLIST@0x1d4); SETSLOT gives an item without it no slot (SETSLOT@0xc). ITINIT. Not saved. |
| `0x40bafa` | item_not_carried_flags | high | investigation | 1 on the 27 key items 4..30 that a new game from a cleared one does not carry over: GAMESTART loads the stock arrays from the shared profile only for items of category above 0 without it (GAMESTART@0xe62..0xf1a). ITINIT. Not saved. Values: 1 Yes. |
| `0x40ce82` | item_least_ranges | high | investigation | The weapon's least range, one above what a line shows (CALCARM@0x46, CALCSCOPE@0x40, BTL@0x266, INFOIT@0x2646). ITINIT. Not saved. Shown as the value − 1. 0 means none. |
| `0x40e20a` | item_greatest_ranges | high | investigation | The weapon's greatest range, one above what a line shows (CALCARM@0x52, CALCSCOPE@0x4c, BTL@0x274, SELACT@0x1803, INFOIT@0x2611). ITINIT. Not saved. Shown as the value − 1. 0 means none. |
| `0x40f592` | item_elements | high | investigation | The attack's element 1..7, an element_names id (47 reads in 31 scripts; BTRTN@0x2ac takes it when the skill names no element). ITINIT. Not saved. |
| `0x41091a` | item_affinity_changes | high | investigation | An affinity change per element, in levels, columns 1..7 (CALCARM@0x0, INFOIT@0x2680). ITINIT. Not saved. Column names: `element_names`, element 0 naming column 0. |
| `0x41a55a` | item_wearers | high | investigation | The characters who may equip it, from column 0; a nonempty list lets only those equip it (SETARMSTATE@0x100..0x154; DRAWFIT@0x33f, SETUSABLE@0xe7). ITINIT. Not saved. |
| `0x420702` | item_race_masks | med | investigation | A mask over the races, bit r race r: SETARMSTATE refuses a nonzero mask's item to a unit whose race G[0x3c1754 + unit] is not in it (SETARMSTATE@0x1d3..0x20b; DRAWFIT@0x3f6). ITINIT writes no record of it. Not saved. |
| `0x421a8a` | item_outfit_masks | med | investigation | A mask over the value of the unit's G[0x138575 + unit]: SETARMSTATE refuses a nonzero mask's item when that bit is clear (SETARMSTATE@0x210..0x248; DRAWFIT@0x42c). 4 on 2007, 2307, 2507 and 2716 only. ITINIT. Not saved. |
| `0x42419a` | item_attack_conditions | high | investigation | The level of each condition an attack or a use gives, -5 to take it off (CALCDMG@0x11f8, USEITEM@0x467, INFOIT@0x183a). ITINIT. Not saved. |
| `0x448b8a` | item_worn_conditions | high | investigation | The level of each condition its wearer has, columns 13..17 (EQUIP@0xd9, CALCREVISE@0x370, INFOIT@0x18fc). ITINIT. Not saved. |
| `0x46d57a` | item_skills | high | investigation | The skill it gives; a 玄磨 stone's is its spell (CALCARM@0x3a, CALCREVISE@0x4ad, DRAWTIP@0x2c, INFOIT; ADDITEM marks it known, ADDITEM@0x169). ITINIT. Not saved. |
| `0x46e902` | item_stats | high | investigation | The stat row, 命中 to ＦＳ, 12 columns without ＣＰ (CALCARM@0x17, INFOIT@0x1a75). ITINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x47d362` | item_extra_bonuses | high | investigation | One more bonus beside the stat row, the 痛打 (critical) bonus as the 玄磨 lines say (CALCARM@0x2e, INFOIT@0x1f76). ITINIT. Not saved. |
| `0x47e6ea` | item_recoveries | high | investigation | The ＨＰ, ＳＰ and ＦＳ a use restores, on 201..212 (USEITEM@0x27c, INFOIT@0x1d51, CALCSCOPE@0x363). ITINIT. Not saved. |
| `0x48350a` | item_battle_animations | high | investigation | The weapon's battle animation, into battle_animation_in_play when the skill has none (CALCDMG@0xe9..0x10d). ITINIT. Not saved. |
| `0x484892` | item_prices | med | investigation | Column 1 what it sells for (ADDITEM@0x86, ADDSTOCK@0x3b, PAWN@0x9a3); column 0 is twice column 1 on every priced item, likely the price (no reader of it by this base). ITINIT. Not saved. |
| `0x489a9b` | skill_sort_keys | high | investigation | The list order (INFOSK@0xc29, BTL@0x1d8 and CALCDMG@0x504 sort by it; CALCREVISE@0x885 keeps the higher of two). SKINIT. Not saved. |
| `0x489e83` | skill_rank_one_ids | high | investigation | For a ranked skill, the first of its family (56 and 57 have 56, 273 has 231); BTL and CALCREVISE keep only the member with the higher sort key (BTL@0x331..0x35d, CALCREVISE@0x864..0x88c). SKINIT. Not saved. |
| `0x48a653` | skill_categories | high | investigation | The category 1..14 (skill_category_names; 124 reads in 26 scripts: BTL@0x2b2, CALCBTPARAM@0x22a, CALCDMG@0x60, CALCREVISE@0x78c, FIELD). SKINIT. Not saved. |
| `0x48ae23` | skill_book_flags | high | investigation | 1 when the skill has a book entry (INFO@0x57d, INFOSK@0xc5b). SKINIT. Not saved. |
| `0x48b5f3` | skill_bundled_skills | high | investigation | The skills it brings with it; ADDSKILL and ADDITEM mark them learned and known (ADDSKILL@0x132, ADDITEM@0x1db); FIELD reads them 33 times. SKINIT. Not saved. |
| `0x48c97b` | skill_least_ranges | high | investigation | The least range, one above what the line shows (CALCSCOPE@0x16b, CALCBTPARAM@0x325, CALCREVISE@0x7b6, DRAWART@0xa9e). SKINIT. Not saved. Shown as the value − 1. 0 means none. |
| `0x48cd63` | skill_greatest_ranges | high | investigation | The greatest range, one above what the line shows (skill 312: 2 and 5 for 射程1-4) (CALCSCOPE@0x187, CALCREVISE@0x7ee, INFOSK@0x22de). SKINIT. Not saved. Shown as the value − 1. 0 means none. |
| `0x48d14b` | skill_holder_units | high | investigation | On the union attacks 841..988, the unit that holds it, column 0: CALCREVISE counts the skill only for a slot whose unit is in the list (CALCREVISE@0xe8e..0xee7). SKINIT. Not saved. |
| `0x48e4d3` | skill_weapon_category_masks | high | investigation | On 27 必殺 skills, a mask over item categories (bits 17 機杖 to 25 投擲): CALCSCOPE sets the bit of each weapon the unit holds and compares (CALCSCOPE@0x511..0x549). SKINIT. Not saved. |
| `0x48e8bb` | skill_area_targets | med | investigation | For an area skill, whom it strikes, 3 on the 範回 ones (BOMBSEEK@0xc, SETBOMBTARGET@0x9f, FIELD@0x8b95). SKINIT. Not saved. |
| `0x48eca3` | skill_area_shapes | high | investigation | For an area skill, its area shape 1..5 (BOMBSEEK@0x50; INFOSK@0x14e0 draws skill_area_shape_pictures). SKINIT. Not saved. |
| `0x48f08b` | skill_elements | high | investigation | The attack's element plus 1, 0 for the weapon's: INFOSK draws element_names at the value - 1 (INFOSK@0x15bd..0x15d9), BTRTN and CALCBTPARAM take the value - 1 (BTRTN@0x27d, CALCBTPARAM@0x250). SKINIT. Not saved. |
| `0x48f473` | skill_conditions | high | investigation | The level of each condition it gives (CALCDMG@0x11ed, FIELD@0x7641, INFOSK@0x163b). SKINIT. Not saved. |
| `0x4969a3` | skill_stats | high | investigation | The stat row while it acts, columns 0..7 written (INFOSK; CALCDMG@0x795, CALCBTPARAM@0x7bf, CALCREVISE@0x8de, CALCSUPPORT@0x1aa). SKINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=max_hp, 10=max_sp, 11=max_fs. |
| `0x499883` | skill_extra_bonuses | high | investigation | The 痛打 (critical) bonus, as the lines say (CALCDMG@0x8d8, CALCBTPARAM@0x86d, CALCREVISE@0x90c, CALCSUPPORT@0x852). SKINIT. Not saved. |
| `0x499c6b` | skill_recoveries | high | investigation | ＨＰ healed (negative: paid), the ＳＰ it costs as a negative, ＦＳ (BTL@0x5f5, CALCBTPARAM@0x411, CALCSCOPE@0x415, FIELD, INFOSK, SELACT, SELBOMB). SKINIT. Not saved. |
| `0x49a823` | skill_exp_rewards | high | investigation | 5 on 33 skills (支援, 回復 and a few area ones): the experience FIELD gives for using it on the map (FIELD@0x780a..0x7843, @0x8def..0x8e28). SKINIT. Not saved. |
| `0x49ac0b` | skill_context_bits | low | investigation | A bit set; FIELD, CHECKOBJ and CALCSUPPORT count a held skill only with bit 0 (FIELD@0x3f7a, CHECKOBJ@0x144, CALCSUPPORT@0x776), CALCDMG tests bit 2 (CALCDMG@0x13b..0x150), BTL a bit it computes (BTL@0x31c); INFOSK draws the union of a skill's and its bundled skills' bits. Likely where the skill works. SKINIT. Not saved. |
| `0x49b3db` | skill_chances | high | investigation | The percent the lines state, 確率 (BTL@0x9bd, CALCDMG@0x642, INFOSK@0x2337, DRAWART@0x32b). SKINIT. Not saved. |
| `0x49b7c3` | skill_battle_animations | high | investigation | The battle animation, into battle_animation_in_play (BTL@0x4952, CALCDMG@0xe9). SKINIT. Not saved. |
| `0x49cb4b` | skill_union_units | high | investigation | The two units of a union attack (BTL@0x4370, CALCSCOPE, SELACT, SELBOMB). SKINIT. Not saved. |
| `0x49e2bb` | skill_area_pictures | high | investigation | Up to four pictures (MA###.AGF) FIELD sets as textures for an area skill (FIELD@0x8440..0x84a6); a value from 0x1000000 names an append's file. SKINIT. Not saved. |
| `0x49f25b` | skill_area_sounds | med | investigation | A sound (SEB###.WAV) FIELD plays with an area skill's effect (FIELD@0x8b0d). SKINIT. Not saved. |
| `0x49f643` | skill_field_movies | med | investigation | A movie (MVS041.MP4 on the 支援 skills, MVS115 on 回復) FIELD plays when the skill is used on the map (FIELD@0x317e). SKINIT. Not saved. |
| `0x49fa2d` | condition_groups | high | investigation | The group whose race_condition_percents entry applies (ADDILLSUB@0x13, CALCILL@0x89). ILINIT. Not saved. |
| `0x49fa4b` | condition_ward_skills | high | investigation | The skill that keeps it off (79 即死無効 … 85 恐怖無効, 76 毒無効, 22 潜水, 23 耐熱; ADDILLSUB@0x33). ILINIT. Not saved. |
| `0x49fa69` | condition_unrestricted_flags | high | investigation | 1 on the helpful ones; CALCILL gives a condition without it to no unit whose G[0x3c1b3c + unit] is set (CALCILL@0x19..0x43). ILINIT. Not saved. |
| `0x49fa87` | condition_recover_flags | high | investigation | 1 on 6..13: RECOVER resets the slot's level of these (RECOVER@0x71); EQUIP reads it (EQUIP@0x14e). ILINIT. Not saved. |
| `0x49faa5` | condition_icons | high | investigation | A frame, the condition's icon (DRAWCHSTATE@0x162, DRAWILLTIP@0x16f, DRAWSTATUS@0xacd). ILINIT. Not saved. |
| `0x49fac3` | condition_turns | med | investigation | Per level, the number ADDILLSUB uses when it gives the condition (ADDILLSUB@0x179): 5 or 10, -1 on the drains, regenerations, 能低 and 帰還不可; likely the turns it lasts. ILINIT. Not saved. |
| `0x49fb59` | condition_stat_changes | high | investigation | The change to stat columns 0..8 per level, 9 x (level - 1) + stat (CALCREVISE@0xae4). ILINIT. Not saved. |
| `0x4a009f` | condition_critical_changes | med | investigation | Per level, the 痛打 change of 高揚, 痛打 (2..10) and 能低 (CALCREVISE@0xb2f). ILINIT. Not saved. |
| `0x4a0135` | condition_turn_recoveries | high | investigation | The ＨＰ, ＳＰ and ＦＳ change per turn and level, 3 x (level - 1) + k (CALCDMG@0x12c2, FIELD@0xcd2d). ILINIT. Not saved. |
| `0x4a02fa` | bond_character_pairs | high | investigation | DUINIT: the two unit ids a bond joins, in either order (1 and 2 for 天縁の絆), for bonds 1..34; CALCREVISE matches the battle slot's unit and its partner's (CALCREVISE@0x4e8..0x502, @0xd86..0xe06). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x4a061a` | bond_element_pairs | high | investigation | DUINIT: two elements, the same twice, for bonds 301..307 (大地の盟 2 … 闇界の盟 7, 鉄の結束 1), used where the unit pair is 0; matched against the slots' slot_elements (CALCREVISE@0x507..0x521, @0xe09..0xe6d). Not saved. |
| `0x4a093a` | bond_sort_keys | high | investigation | DUINIT: CALCREVISE tries the 400 bonds in this order and keeps the first that matches (CALCREVISE@0x526..0x55b). Not saved. |
| `0x4a0aca` | bond_level_points | high | investigation | DUINIT: the bond_points each level needs (30, 60, 120, 240 for unit pairs; 25, 50, 75, 100 for elements), levels 0..3; CALCREVISE raises the level, at most 4, while the points reach them (CALCREVISE@0x58d..0x5eb); ADDEXP reads it. Not saved. |
| `0x4a129a` | bond_level_stats | high | investigation | DUINIT: per level nine stat columns 0..8 (命中 … 移動), column 9 × level + stat; CALCREVISE adds the level's to slot_stats (CALCREVISE@0x5fd..0x63a). Not saved. |
| `0x4a58ea` | bond_level_critical_bonuses | med | investigation | DUINIT: per level the 痛打 bonus the descriptions name (5, 10, 15); CALCREVISE adds it to slot_critical_bonuses (CALCREVISE@0x644..0x65d). Not saved. |
| `0x4a60ba` | bond_level_activation_bonuses | med | investigation | DUINIT: per level the 発動率 bonus the descriptions name (2 … 10); CALCREVISE adds it to slot_activation_bonuses (CALCREVISE@0x664..0x67d). Not saved. |
| `0x4a688a` | bond_level_skills | high | investigation | DUINIT: per level three skills, column 3 × level + k; CALCREVISE puts each the slot may take into slot_skills from column 12 on (CALCREVISE@0x698..0x6de). Not saved. |
| `0x4a7ffa` | affinity_level_percents | high | investigation | The damage percent of each affinity level, 150 down to 0, and -100 for 吸収 (CALCBTPARAM@0xa75, BTRTN@0x2cf, SELACT@0x244c, SETMVWORK@0x1d3, nine RTN_M providers). AFINIT. Not saved. |
| `0x4a8006` | race_condition_percents | high | investigation | A race's percent for a condition group, 10 x race + group, groups 1..7 (the group is condition_groups); ADDILLSUB@0x1a and CALCILL@0x90 read it. Copied inline row by row (AFINIT@0xc5..). AFINIT. Not saved. |
| `0x4a80ce` | skill_area_shape_pictures | high | investigation | By area shape 1..5: SO038E.AGF, SO038D, SO038C, SO038B, SO038A (INIT2@0xd7..0xeb); INFOSK draws the one of the skill's skill_area_shapes (INFOSK@0x14e0..0x1503). INIT2. Not saved. |
| `0x4a80d8` | item_category_icons | med | investigation | A frame per item category, its icon (21..48; DRAWSTATUS@0x947, MART@0x1e4a, PAWN@0x1fc4 and 12 more). AFINIT. Not saved. |
| `0x4a8100` | item_category_slot_masks | high | investigation | The equipment slot an item category takes, bit 4 x slot for slots 0 weapon, 1 shield, 2 body, 3 boots, 4 accessory, 5 玄磨: SETSLOT puts the item in the first slot whose bit is set (SETSLOT@0x29..0x5f), SETARMSTATE offers only categories with a mask (SETARMSTATE@0x84..0x92). AFINIT. Not saved. |
| `0x4a8150` | skill_category_icons | high | investigation | A frame per skill category, its icon (71..84; DRAWSTATUS@0xdb5, DRAWARM@0x567, DRAWART@0x58a, SELACT@0x173e, SELBOMB@0x163f, SHOWGROW@0x798). AFINIT. Not saved. |
| `0x4a889e` | battle_animation_part_effects | high | investigation | The effect of each of six parts, a BTANINIT case (BTANINIT@0x7b). BTANINIT2. Not saved. |
| `0x4aa00e` | battle_animation_part_times | med | investigation | A time per part in milliseconds; BTL adds it to the part's sound delay (BTL@0x49fd..0x4a16); likely when the part starts. BTANINIT2. Not saved. |
| `0x4ab77e` | battle_animation_lengths | med | investigation | The animation's length in milliseconds (BTL@0x4358; BTL@0x63fb schedules a voice by it). BTANINIT2. Not saved. |
| `0x4af6d3` | glossary_unlocked_flags | high | investigation | The glossary entries INFO finds open, rebuilt each time (INFO@0x195..0x267). Not saved. |
| `0x4afabb` | profile_unlocked_flags | high | investigation | The profiles INFO finds open, rebuilt each time (INFO@0x286..0x3b5). Not saved. |
| `0x4afea3` | join_unit_ids | high | investigation | The units UNITECH adds, join_count of them (UNITECH@0x10..0x25); INITGAME puts units 1 and 2 through it (INITGAME@0x22..0x65). Not saved. |
| `0x4afeab` | join_modes | low | investigation | Per listed unit: how it joins (UNITECH@0x4c..0x53); modes 0 and 2 set roster_flags bit 1 unless bit 8 is set, others clear it (UNITECH@0xa5..0xd3, @0x52d..0x55e, @0x650..0x657), and mode 2 sets bit 8, others clear it (UNITECH@0x65c..0x680). INITGAME writes 0. What the modes stand for is not decoded. Not saved. |
| `0x4afeb3` | join_levels | med | investigation | Per listed unit: the level it joins at when that is above the character's (UNITECH@0x58..0x5f); UNITECH adds twice the growth hundredths of each level between (UNITECH@0x1d3..0x2bd). Not saved. |
| `0x4b395f` | equipment_growth_levels | high | investigation | IMINIT, by item: set for each growth level the item has (columns 0..8). IMPROVE offers an item with column 0 and counts its levels (IMPROVE@0xcab..0xd63, @0x20bb); DRAWARM draws a mark per level (DRAWARM@0xb9d..0xc37). Only whether a column is set is read; the values (20 mostly, 17, 4, 1) are not established. 273 items 1001..2768: base 215, $1$ 29, $2$ 29. Not saved. |
| `0x4c1037` | equipment_growth_skills | low | investigation | IMINIT: from level L on, replaces the item's skill, item_skills (G[0x46d57a + item]), in G[0x3b24f5] (CALCARM@0x133..0x150), which CALCREVISE copies to the unit (CALCREVISE@0x442) and DRAWARM draws (DRAWARM@0x3d8). 110 items. Not saved. |
| `0x4cd387` | equipment_growth_stat_bonuses | med | investigation | IMINIT: never written. Eight values a level that CALCARM adds to ITINIT's G[0x41091a + 8 x item + k] (CALCARM@0x9d..0xcb). Not saved. |
| `0x52ee07` | equipment_growth_param_bonuses | high | investigation | IMINIT: twelve values a level, level L at 12 x L + k, written through a local pointer (IMINIT@0xe); CALCARM adds the levels reached to ITINIT's G[0x46e902 + 12 x item + k] (CALCARM@0xce..0x119). Not saved. |
| `0x5c15c7` | equipment_growth_extra_values | med | investigation | IMINIT: one value a level that CALCARM adds to the item's 痛打 bonus, item_extra_bonuses (G[0x47d362 + item]), in G[0x3b24f4] (CALCARM@0x11c..0x12e; CALCREVISE@0x429); 38 items. Not saved. |
| `0x5d9c67` | equipment_growth_material_items | high | investigation | IMINIT: up to three materials, items, columns 0..2 (IMPROVE@0xa8c..0xac3, @0xb7d..0xbc2). Not saved. |
| `0x5dfe0f` | equipment_growth_material_counts | high | investigation | IMINIT: how many of material k level L takes, at 5 x L + k (IMPROVE@0xac3, @0xbc2, @0xc5c). Not saved. |
| `0x61ce9f` | equipment_growth_prices | high | investigation | IMINIT: the price of level L (100..30000; IMPROVE@0xaed, @0xb24, @0x2248). Not saved. |
| `0x63553f` | world_map_listed_areas | high | investigation | ALLMAP: the areas listed on the map, in the order of world_area_sort_keys: every area with a kind and bit 0 of its state (ALLMAP@0x1521..0x160d). Not saved. |
| `0x6355a5` | ornament_list | high | investigation | SETORN: the ornaments shown, in the order of ornament_orders (SETORN@0xa..0x69); DRAWORN draws them. Not saved. |
| `0x63560a` | ornament_timers | med | investigation | DRAWORN: by list index, the countdown to an ornament's next run, drawn from ornament_pauses (DRAWORN@0x2b6..0x2ec); SETORN clears it (SETORN@0x0). Not saved. |
| `0x63566e` | world_area_banners | high | investigation | AMINIT2: the area's name banner, LN###.AGF; an append's carries its layer in the top byte ($1$ 0x1000000 +). ALLMAP loads each listed area's as texture 0x12c + list index (ALLMAP@0x1984); SHOWALLMAP draws it 0x140 x 0x44 under the area (SHOWALLMAP@0x1ac..0x1f2). Not saved. |
| `0x6356d2` | world_area_pictures | high | investigation | AMINIT2: the area's picture, LT###.AGF, which SELSTAGE shows as texture 0xc0 (SELSTAGE@0x1215). Not saved. |
| `0x635736` | world_area_sort_keys | high | investigation | AMINIT: 10 x area for every area (base 2..11 and 14, $1$ 12 and 13), written on each ALLMAP walk; ALLMAP lists the areas in its order (ALLMAP@0x1534). Not saved. |
| `0x63579a` | world_area_kinds | high | investigation | AMINIT2: 1 a labyrinth (12 areas), 2 a town (area 2 メフィ・リウェロン). Choosing a town sets mode 6, TOWN; a labyrinth sets the labyrinth in play to the destination and runs SELSTAGE (ALLMAP@0x13df..0x14f0). Also ALLMAP@0x1b0, @0x1f9, @0x31d, @0x1566, @0x1597; FIELD@0x11edd; SELSTAGE@0xcb4, @0x1177. Not saved. Values: 1 Labyrinth, 2 Town. |
| `0x6357fe` | world_area_destinations | high | investigation | AMINIT: the labyrinth a kind 1 area leads to (3 to 3, 4 to 5, 5 to 6, 6 to 9, 7 to 2, 8 to 7, 9 to 8, 10 to 4, 11 to 11, 14 to 12; $1$ 12 to 13, 13 to 14), written on each ALLMAP walk; ALLMAP@0x240 matches it against the stages, @0x1468 copies it into the labyrinth in play. Not saved. |
| `0x635862` | world_area_map_x | high | investigation | AMINIT2: the area's x on the map (ALLMAP@0x403, @0x15e7; SHOWALLMAP). Not saved. |
| `0x6358c6` | world_area_map_y | high | investigation | AMINIT2: the area's y on the map (ALLMAP@0x411, @0x15fa; SHOWALLMAP). Not saved. |
| `0x63592a` | ornament_pictures | high | investigation | WDINIT: the ornament's picture, WE###.AGF, loaded by SETORN as texture 400 + list index (SETORN@0x3c..0x69); an id without one is skipped. 12 ornaments, ids 1..10, 14, 15, base only. Not saved. |
| `0x63598e` | ornament_widths | high | investigation | WDINIT: the width drawn (DRAWORN@0x99..0xb5). Not saved. |
| `0x6359f2` | ornament_heights | high | investigation | WDINIT: the height drawn (DRAWORN@0x99..0xb5). Not saved. |
| `0x635a56` | ornament_frame_columns | med | investigation | WDINIT: the last argument of the animations (DRAWORN@0x1cc, @0x251, @0x289), the frame columns as in amayui. Not saved. |
| `0x635aba` | ornament_frame_rows | low | investigation | WDINIT: 1..8, read by no script; perhaps the frame rows. Not saved. |
| `0x635b1e` | ornament_frame_counts | high | investigation | WDINIT: the frame count (DRAWORN@0x112, @0x1b7, @0x24a). Not saved. |
| `0x635b82` | ornament_animation_lengths | high | investigation | WDINIT: the animation's length; a frame lasts this / the frame count (DRAWORN@0x1b0, @0x243). Not saved. |
| `0x635be6` | ornament_scales | high | investigation | WDINIT: the scale in percent, 100 on every ornament (DRAWORN@0xd6..0x109). Not saved. |
| `0x635c4a` | ornament_orders | high | investigation | WDINIT: the order SETORN lists the ornaments in (SETORN@0xa). Not saved. |
| `0x635cae` | ornament_layer_flags | high | investigation | WDINIT: which layer: object 100 + index when set, else 0x76c + index; 0x1d4c0 more with G[0xed056] set (DRAWORN@0x29..0x4f). Not saved. |
| `0x635d12` | ornament_draw_modes | med | investigation | WDINIT: never written; the draw mode DRAWORN gives the ornament (DRAWORN@0xc6). Not saved. |
| `0x635d76` | ornament_x | high | investigation | WDINIT: the x. Not saved. |
| `0x635dda` | ornament_y | high | investigation | WDINIT: the y. Not saved. |
| `0x635e3e` | ornament_move_x | high | investigation | WDINIT: the x the ornament moves to (DRAWORN@0x1dc..0x20d); 4 ornaments. Not saved. |
| `0x635ea2` | ornament_move_y | high | investigation | WDINIT: the y the ornament moves to (DRAWORN@0x1dc..0x20d). Not saved. |
| `0x635f06` | ornament_move_lengths | high | investigation | WDINIT: the move's length; 0 for an ornament that does not move (DRAWORN@0x119, @0x1a2, @0x1dc). With bit 3 of the option G[0xe89a] set, DRAWORN erases every ornament (DRAWORN@0x56..0x75). Not saved. |
| `0x635f6a` | ornament_pauses | med | investigation | WDINIT: never written; the pause before each run, a random time from column 0 to column 1 (DRAWORN@0x133..0x19b), counted down in ornament_timers. Not saved. |
| `0x636032` | ornament_required_flags | high | investigation | WDINIT: story flags that must all be set for the ornament to show (SETORN@0xa9..0xe2); one: ornament 15, flag 8002. Not saved. |
| `0x636226` | ornament_barring_flags | high | investigation | WDINIT: story flags any of which hides the ornament (SETORN@0x103..0x13c); one: ornament 15, flag 1230. Not saved. |
| `0x63641a` | town_background | high | investigation | SIINIT: the town's background (area 2: BG015AA.AGF), set as texture 0x52 by TOWN (TOWN@0x1321); SELSTAGE tests it (SELSTAGE@0xd01). TOWN clears it before walking the chain (TOWN@0x210..0x268). Not saved. |
| `0x63641b` | town_bgm | high | investigation | SIINIT: the town's music (area 2: 3), which TOWN plays (TOWN@0x2b1, @0x2f5). Not saved. |
| `0x63641c` | town_site_pictures | high | investigation | SIINIT: the site's picture, MTS002A..K.AGF, texture 0x12c + site (TOWN@0x1356..0x136b); a site without one is skipped (TOWN@0x10b0). Not saved. |
| `0x63643a` | town_site_x | high | investigation | SIINIT: the site's x; TOWN goes through the sites in its order (TOWN@0xf0f, @0x106c). Not saved. |
| `0x636458` | town_site_y | high | investigation | SIINIT: the site's y (TOWN@0x107f). Not saved. |
| `0x636476` | town_site_scripts | high | investigation | SIINIT: the site's script (3 AUGURATE.BIN, 4 SHOP.BIN, 9 ATELIER.BIN), which DEAL calls (DEAL@0xc8..0xcf); TOWN sends a site with one to DEAL (TOWN@0xfed, @0x207f). Not saved. |
| `0x636494` | town_site_shops | high | investigation | SIINIT: the shop number DEAL copies into shop_in_play (DEAL@0x4b); site 4 is shop 1. Not saved. |
| `0x6364b2` | town_site_scene_pictures | high | investigation | SIINIT: column 0 the background, column 1 the keeper's figure of the site's screen (3 BG018AA, CS060AAC; 4 BG019AA, CS105AAB; 9 BG021AA, CS112AAB), copied by DEAL to deal_background and deal_keeper_picture. Not saved. Columns: 0=background, 1=keeper_figure. |
| `0x6364ee` | town_site_keepers | high | investigation | SIINIT: the keeper's character (3: 60, 4: 105, 9: 112), copied by DEAL to deal_keeper. Not saved. |
| `0x63650c` | town_site_voices | high | investigation | SIINIT: the keeper's voices (SAR0096..0098, HMD0001..0007, POP0098..0102 .XWM), copied by DEAL to deal_voices (DEAL@0x4b..0xc5). Not saved. |
| `0x6365de` | town_site_labyrinths | high | investigation | SIINIT: a labyrinth the site leads to (site 11 メフィの塔: 10). The site shows while a stage of it is open (TOWN@0xf68..0xfdc); choosing it sets the labyrinth in play and runs SELSTAGE (TOWN@0x1222..0x122e). Not saved. |
| `0x6365fc` | town_site_required_flags | high | investigation | SIINIT: story flags that must all be set for the site to show (3: 1008, 5: 1003, 9: 1007, 11: 101; TOWN@0x10f1..0x112b). Not saved. |
| `0x636638` | town_site_barring_flags | high | investigation | SIINIT: story flags any of which hides the site (1: 7015, 11: 104; TOWN@0x114b..0x1185). Not saved. |
| `0x636674` | town_site_scenes | high | investigation | SCJUMP: the scene queued at a site; SETADVFLAG clears it (SETADVFLAG@0x50). A site with one gets bit 1 of its state (TOWN@0xf4b) and choosing it plays the scene, as G[0x3b2f] (TOWN@0x11f9). Not saved. |
| `0x636692` | town_site_scene_priorities | med | investigation | SCJUMP: the priority of the scene queued at a site; SETADVFLAG sets 0x7fffffff (SETADVFLAG@0x55) and SCJUMP writes a scene only over a larger one (SCJUMP@0x1f10..0x1f2d). Not saved. |
| `0x6366b0` | town_site_scene_marks | med | investigation | SCJUMP: the mark drawn over a site with a queued scene, texture x 0x164 + 0x56 x value (TOWN@0x15b4..0x15e5); SETADVFLAG clears it. Not saved. |
| `0x6366ce` | town_site_figures | med | investigation | SCJUMP: characters drawn at a site with a queued scene (TOWN@0x138f..0x1405, the picture G[0x13818d + character]); SETADVFLAG clears it (SETADVFLAG@0x61..0x68). Not saved. |
| `0x636768` | furnace_material_items | high | investigation | INIT2: forty items in five rows of eight (401..408, 411..418, 421..428, 431..438, 301..308; INIT2@0x11d..0x131), the materials FURNACE draws as a grid with each one's name and holding (FURNACE@0x266c..0x27e6). Not saved. |
| `0x636790` | furnace_material_slots | high | investigation | FURNACE: by item, its index in furnace_material_items, -1 for the rest (FURNACE@0x172..0x1b0); FURNACE and DRAWMIX read it. Not saved. |
| `0x637b1a` | shop_offer_items | high | investigation | SHINIT: the item offered in slot 1..89 ($2$SHINIT 90..107), 107 distinct; 51 of the base's gated by the clear count or a story flag, $2$'s by flag 8001. MART clears it and walks shinit_chain_script_ids (MART@0xa6e..0xaad). Not saved. |
| `0x637be2` | shop_offer_prices | high | investigation | SHINIT: the offer's price (96..62400; $2$ 40..4400); MART keeps it by item for an item whose category has a tab (MART@0xab0..0xb37) and charges the sum (MART@0x99f..0x9eb). Not saved. |
| `0x637cab` | deal_keeper_picture | high | investigation | DEAL: the site's keeper figure (town_site_scene_pictures column 1), drawn by the site's script (SHOP@0x92a). Not saved. |
| `0x637cac` | deal_background | high | investigation | DEAL: the site's background (town_site_scene_pictures column 0), set as texture 0x52 by the site's script (SHOP@0x915..0x923). Not saved. |
| `0x637cad` | deal_voices | high | investigation | DEAL: the site's keeper voices (town_site_voices); the scripts play them by column (ATELIER@0x965, ALCHEMY@0x133c, SHOP@0xdc8). Not saved. |
| `0x637cb6` | recipe_outputs | high | investigation | ALINIT: the item a recipe makes, given through ADDITEM (ALCHEMY@0x11f2..0x1255); 270 recipes: 1..66 the furnace's (items 4001..4125, category 6), 501..725 the workshop's (base 155, $1$ 24, $2$ 25). FURNACE lists those whose product is of category 6 (FURNACE@0xcf2..0xd5e), ALCHEMY those whose product's category has a tab (ALCHEMY@0xd00..0xd60). Not saved. |
| `0x63809e` | recipe_ingredient_items | high | investigation | ALINIT: the ingredients, items (ALCHEMY@0xb6e..0xbb7, @0xc32..0xc6d; FURNACE, DRAWMIX, SELNUM). Not saved. |
| `0x639426` | recipe_ingredient_counts | high | investigation | ALINIT: how many of each ingredient (ALCHEMY@0xba5). Not saved. |
| `0x63a7ae` | recipe_required_flags | high | investigation | ALINIT: story flags that must all be set for the recipe to be listed (ALCHEMY@0x10eb..0x1142, FURNACE@0x10ee); 142 workshop recipes, 8001 on 47. Not saved. |
| `0x63b366` | recipe_barring_flags | high | investigation | ALINIT: never written; story flags any of which bars the recipe (ALCHEMY@0x1145..0x119c). Not saved. |
| `0x63bf1e` | recipe_characters | high | investigation | ALINIT: a character who must be among the party's units (ALCHEMY@0xc90..0xcff marks them; @0x119f..0x11ce); 144 recipes, 52 furnace recipes name 13 (クーナ). Not saved. |
| `0x63c306` | recipe_character_min_levels | med | investigation | ALINIT: the least level of the recipe character, character_levels (G[0x81be0 + character]) (ALCHEMY@0x11cf..0x11e4). Not saved. |
| `0x63c6ee` | recipe_open_after_clear | high | investigation | ALINIT: 1 on every furnace recipe and 139 of the workshop's: with the clear count G[0xe86e] at least 1 the flag and character tests are skipped (ALCHEMY@0x10c8..0x10e4, FURNACE@0x10ae). Not saved. Values: 1 Yes. |
| `0x63cad6` | recipe_costs | high | investigation | ALINIT: the workshop's price per make (30..10000; ALCHEMY@0xa28, @0x2375); ALCHEMY takes the sum from the money (ALCHEMY@0x1365..0x136c). The furnace's recipes have none. Not saved. |
| `0x63cebf` | fortune_effects | high | investigation | ORINIT: summed over the fortunes in effect (fortune_uses_left above 0): 0 the experience bonus in percent (ADDEXP@0x37, @0x19f), 1 the union proficiency gained, 1 + sum (ADDEXP@0x31b..0x335), 2 the growth bonus in percent on a level-up (ADDEXP@0x88, @0x7d0), 3 more drop rolls (COMMITBTL@0x62e), 4 and 5 the least and most extra items when gathering (FIELD@0x3a6, @0x3f7, @0xb25c..0xb289). DRAWFRAME marks the kinds in effect (DRAWFRAME@0x86). Not saved. Columns: 0=experience_percent, 1=union_proficiency, 2=growth_percent, 3=drop_rolls, 4=gather_min, 5=gather_max. |
| `0x63d2a7` | fortune_orders | high | investigation | ORINIT: AUGURATE sorts the fortunes by it (AUGURATE@0xa91). Not saved. |
| `0x63d30b` | fortune_prices | high | investigation | ORINIT: the price of one use (50..15000); AUGURATE lists the fortunes with one (AUGURATE@0xac3) and charges it (@0x9b3, @0x195a). Not saved. |
| `0x64ac21` | item_category_tabs | high | investigation | The item book's tab of each item category 1..27, 0, 2, 2, 1, 1, 8, 7, 5, 5, 5, 6, 6, 4, 4, 3 × 12, 5, written in two copies (INIT2@0x113, 0x118): INFOIT@0x17b5, ALCHEMY, IMPROVE, MART and FELLOWPREPARE read it by category. Not saved; INIT2 writes it at every boot and load. |
| `0x64ac47` | installed_appends_mask | high | investigation | Bit n is set by $n$AUTORUN, for the two appends ($1$AUTORUN@0xf0, $2$AUTORUN@0xf0). 344 reads: the scenes, TITLE, SAVE, ALLMAP and GAMESTART, which compares it with the mask GAMECLEAR stores in the shared profile (GAMESTART@0x6..0x69, GAMECLEAR@0xbfa). Not saved (it lies above the prefix); the drivers set it on every boot and load. |
| `0x64ac49` | scjump_chain_script_ids | high | investigation | Hook chain: slot 0 SCJUMP (INIT2@0x1cc), slot n $n$SCJUMP (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by ALLMAP, DEAL, FIELD, SELSTAGE and TOWN (ALLMAP@0xee, DEAL@0x19e, FIELD@0x346, SELSTAGE@0xc74, TOWN@0x1dc), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ac69` | tumes_chain_script_ids | high | investigation | Hook chain: slot 0 TUMES (INIT2@0x1d1), slot n $n$TUMES (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by TUTORIAL (TUTORIAL@0x53f), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ac89` | evinit_chain_script_ids | high | investigation | Hook chain: slot 0 EVINIT (INIT2@0x1d6), slot n $n$EVINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by CGVIEWER, SETMEMOIR, SETPOLYGON, 96 scene scripts and INIT2's load restore (CGVIEWER@0x232c, INIT2@0x884), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64aca9` | csinit_chain_script_ids | high | investigation | Hook chain: slot 0 CSINIT (INIT2@0x1db), slot n $n$CSINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by READCS, SETPOLYGON, DEBUGADV, 123 scene scripts and INIT2's load restore (INIT2@0x7db), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64acc9` | ccinit_chain_script_ids | high | investigation | Hook chain: slot 0 CCINIT (INIT2@0x1e0), slot n $n$CCINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by CALCCC (CALCCC@0x36), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ace9` | mpinit_chain_script_ids | high | investigation | Hook chain: slot 0 MPINIT (INIT2@0x1ef), slot n $n$MPINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by SETFIELD (SETFIELD@0x33), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ad09` | stinit_chain_script_ids | high | investigation | Hook chain: slot 0 STINIT (INIT2@0x1f4), slot n $n$STINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by SETSTAGE (SETSTAGE@0x16a), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ad29` | cdinit_chain_script_ids | high | investigation | Hook chain: slot 0 CDINIT (INIT2@0x1f9), slot n $n$CDINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by FIELD (FIELD@0xabad), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ad49` | aminit_chain_script_ids | high | investigation | Hook chain: slot 0 AMINIT (INIT2@0x1e5), slot n $n$AMINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by ALLMAP (ALLMAP@0x169), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ad69` | siinit_chain_script_ids | high | investigation | Hook chain: slot 0 SIINIT (INIT2@0x1ea), slot n $n$SIINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by TOWN and SELSTAGE (TOWN@0x28a, SELSTAGE@0xce6), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ad89` | shinit_chain_script_ids | high | investigation | Hook chain: slot 0 SHINIT (INIT2@0x1fe), slot n $n$SHINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by MART (MART@0xa95), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ada9` | btaninit_chain_script_ids | high | investigation | Hook chain: slot 0 BTANINIT (INIT2@0x203), slot n $n$BTANINIT (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by BTL (BTL@0x497b, 0x4a51), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64adc9` | setl2dmoc_chain_script_ids | high | investigation | Hook chain: slot 0 SETL2DMOC (INIT2@0x208), slot n $n$SETL2DMOC (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by BTL and INFOEN (BTL@0x2130, INFOEN@0x2c8f), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ade9` | close_chain_script_ids | high | investigation | Hook chain: slot 0 CLOSE (INIT2@0x212), slot n $n$CLOSE (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 0 of the [2][32] block from here: ALLMAP (ALLMAP@0x62), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ae09` | start_chain_script_ids | high | investigation | Hook chain: slot 0 START (INIT2@0x217), slot n $n$START (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 1 of the [2][32] block from close_chain_script_ids: TOWN (TOWN@0x154), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ae29` | stageready_chain_script_ids | high | investigation | Hook chain: slot 0 STAGEREADY (INIT2@0x21c), slot n $n$STAGEREADY (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 0 of the [6][32] block from here: FIELD's walk (FIELD@0x3d6c), the row set at FIELD@0xceb, running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ae49` | stageclose_chain_script_ids | high | investigation | Hook chain: slot 0 STAGECLOSE (INIT2@0x221), slot n $n$STAGECLOSE (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 1 of the [6][32] block from stageready_chain_script_ids: FIELD (FIELD@0x11a81), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ae69` | stageround_chain_script_ids | high | investigation | Hook chain: slot 0 STAGEROUND (INIT2@0x226), slot n $n$STAGEROUND (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 2 of that block: FIELD (FIELD@0xc83b), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64ae89` | stageraid_chain_script_ids | high | investigation | Hook chain: slot 0 STAGERAID (INIT2@0x22b), slot n $n$STAGERAID (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 3 of that block: FIELD (FIELD@0xe17e), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64aea9` | setstageflag_chain_script_ids | high | investigation | Hook chain: slot 0 SETSTAGEFLAG (INIT2@0x230), slot n $n$SETSTAGEFLAG (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 4 of that block: FIELD (FIELD@0xe230), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64aec9` | stagestart_chain_script_ids | high | investigation | Hook chain: slot 0 STAGESTART (INIT2@0x235), slot n $n$STAGESTART (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by row 5 of that block: FIELD (FIELD@0xc884), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x64aee9` | ready_chain_script_ids | high | investigation | Hook chain: slot 0 READY (INIT2@0x20d), slot n $n$READY (the drivers' writes, $1$AUTORUN@0x78..0xe1); walked by SETADVFLAG (SETADVFLAG@0x1d), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x6` | — | low | auto-shape | array |
| `GS 0x3e8` | — | low | auto-shape | array |
| `0x3ee` | — | low | auto-shape | array |
| `GS 0x7d0` | — | low | auto-shape | array |
| `0x7d6` | — | low | auto-shape | array |
| `GS 0xbc7` | — | low | auto-shape | array |
| `GS 0xbd1` | — | low | auto-shape | array |
| `GS 0xbd7` | — | low | auto-shape | array |
| `GS 0xc45` | — | low | auto-shape | array |
| `GS 0xcab` | — | low | auto-shape | array |
| `GS 0xd88` | — | low | auto-shape | array |
| `GS 0xd9c` | — | low | auto-shape | array |
| `0x3b31` | — | low | auto-shape | array |
| `0x3b84` | — | low | auto-shape | array |
| `0x3b98` | — | low | auto-shape | array |
| `0x3bac` | — | low | auto-shape | array |
| `0x3bc0` | — | low | auto-shape | array |
| `0x3bd4` | — | low | auto-shape | array |
| `0x3be8` | — | low | auto-shape | array |
| `0x3bfc` | — | low | auto-shape | array |
| `0x4bb0` | — | low | auto-shape | array |
| `0x4bd8` | — | low | auto-shape | array |
| `0x4bec` | — | low | auto-shape | array |
| `0x4c0d` | — | low | auto-shape | array |
| `0x7325` | — | low | auto-shape | array |
| `GS 0xdbf1` | — | low | auto-shape | array |
| `GS 0xdc05` | — | low | auto-shape | array |
| `GS 0xdc19` | — | low | auto-shape | array |
| `0xe858` | — | low | auto-shape | array |
| `0xe87f` | — | low | auto-shape | array |
| `0xe885` | — | low | auto-shape | array |
| `0xf47c` | — | low | auto-shape | array |
| `0xfc4c` | — | low | auto-shape | array |
| `0x10034` | — | low | auto-shape | array |
| `0x50f48` | — | low | auto-shape | array |
| `0x51784` | — | low | auto-shape | array |
| `0x51789` | — | low | auto-shape | array |
| `0x5340f` | — | low | auto-shape | array |
| `0x53442` | — | low | auto-shape | array |
| `0x537c7` | — | low | auto-shape | array |
| `0x53b4c` | — | low | auto-shape | array |
| `0x53ed1` | — | low | auto-shape | array |
| `0x54256` | — | low | auto-shape | array |
| `0x55dde` | — | low | auto-shape | array |
| `0x55de8` | — | low | auto-shape | array |
| `0x55df8` | — | low | auto-shape | array |
| `0x55e02` | — | low | auto-shape | array |
| `0x55e20` | — | low | auto-shape | array |
| `0x56208` | — | low | auto-shape | array |
| `0x565f0` | — | low | auto-shape | array |
| `0x569dd` | — | low | auto-shape | array |
| `0x569e7` | — | low | auto-shape | array |
| `0x56df7` | — | low | auto-shape | array |
| `0x56e5f` | — | low | auto-shape | array |
| `0x5ab97` | — | low | auto-shape | array |
| `0x5b31d` | — | low | auto-shape | array |
| `0x75835` | — | low | auto-shape | array |
| `0x75899` | — | low | auto-shape | array |
| `0x758fd` | — | low | auto-shape | array |
| `0x75961` | — | low | auto-shape | array |
| `0x759c5` | — | low | auto-shape | array |
| `0x7ae89` | — | low | auto-shape | array |
| `0x7b0e1` | — | low | auto-shape | array |
| `0x7b145` | — | low | auto-shape | array |
| `0x7b20d` | — | low | auto-shape | array |
| `0x7b211` | — | low | auto-shape | array |
| `0x7b215` | — | low | auto-shape | array |
| `0x7b219` | — | low | auto-shape | array |
| `0x7b21d` | — | low | auto-shape | array |
| `0x7b221` | — | low | auto-shape | array |
| `0x7b225` | — | low | auto-shape | array |
| `0x7b229` | — | low | auto-shape | array |
| `0x7b22d` | — | low | auto-shape | array |
| `0x7b231` | — | low | auto-shape | array |
| `0x7b235` | — | low | auto-shape | array |
| `0x7b23a` | — | low | auto-shape | array |
| `0x7b622` | — | low | auto-shape | array |
| `0x7e692` | — | low | auto-shape | array |
| `0x81988` | — | low | auto-shape | array |
| `0x819ec` | — | low | auto-shape | array |
| `0x81b18` | — | low | auto-shape | array |
| `0x81b7c` | — | low | auto-shape | array |
| `0x9b4dc` | — | low | auto-shape | array |
| `0x9b540` | — | low | auto-shape | array |
| `0x9dcb4` | — | low | auto-shape | array |
| `0x9f03c` | — | low | auto-shape | array |
| `0xe9c90` | — | low | auto-shape | array |
| `0xea460` | — | low | auto-shape | array |
| `0xea4c4` | — | low | auto-shape | array |
| `0xea8ac` | — | low | auto-shape | array |
| `0xeac94` | — | low | auto-shape | array |
| `0xeb07c` | — | low | auto-shape | array |
| `0xeb464` | — | low | auto-shape | array |
| `0xec7ec` | — | low | auto-shape | array |
| `0xecbd7` | — | low | auto-shape | array |
| `0xed026` | — | low | auto-shape | array |
| `0xed03a` | — | low | auto-shape | array |
| `0xeff70` | — | low | auto-shape | array |
| `0xf011c` | — | low | auto-shape | array |
| `0xf0131` | — | low | auto-shape | array |
| `0xf01f9` | — | low | auto-shape | array |
| `0x13aca3` | — | low | auto-shape | array |
| `0x13b330` | — | low | auto-shape | array |
| `0x13b904` | — | low | auto-shape | array |
| `0x2973af` | — | low | auto-shape | array |
| `0x2973d7` | — | low | auto-shape | array |
| `0x2977d4` | — | low | auto-shape | array |
| `0x299db9` | — | low | auto-shape | array |
| `0x29a1a1` | — | low | auto-shape | array |
| `0x29a589` | — | low | auto-shape | array |
| `0x2afede` | — | low | auto-shape | array |
| `0x3b19ea` | — | low | auto-shape | array |
| `0x3b19ef` | — | low | auto-shape | array |
| `0x3b1a21` | — | low | auto-shape | array |
| `0x3b1a64` | — | low | auto-shape | array |
| `0x3b1a8c` | — | low | auto-shape | array |
| `0x3b1aa0` | — | low | auto-shape | array |
| `0x3b1e88` | — | low | auto-shape | array |
| `0x3b1eee` | — | low | auto-shape | array |
| `0x3b1ef4` | — | low | auto-shape | array |
| `0x3b1efb` | — | low | auto-shape | array |
| `0x3b22e3` | — | low | auto-shape | array |
| `0x3b2347` | — | low | auto-shape | array |
| `0x3b235c` | — | low | auto-shape | array |
| `0x3b2372` | — | low | auto-shape | array |
| `0x3b2381` | — | low | auto-shape | array |
| `0x3b2396` | — | low | auto-shape | array |
| `0x3b24c3` | — | low | auto-shape | array |
| `0x3b24c8` | — | low | auto-shape | array |
| `0x3b24cb` | — | low | auto-shape | array |
| `0x3b24e0` | — | low | auto-shape | array |
| `0x3b24e8` | — | low | auto-shape | array |
| `0x3b24f9` | — | low | auto-shape | array |
| `0x3b2501` | — | low | auto-shape | array |
| `0x3b2510` | — | low | auto-shape | array |
| `0x482182` | — | low | auto-shape | array |
| `0x48aa3b` | — | low | auto-shape | array |
| `0x48b20b` | — | low | auto-shape | array |
| `0x49aff3` | — | low | auto-shape | array |
| `0x49d31b` | — | low | auto-shape | array |
| `0x49d703` | — | low | auto-shape | array |
| `0x49daeb` | — | low | auto-shape | array |
| `0x49ded3` | — | low | auto-shape | array |
| `0x4a8180` | — | low | auto-shape | array |
| `0x4a8183` | — | low | auto-shape | array |
| `0x4abb66` | — | low | auto-shape | array |
| `0x4abb6c` | — | low | auto-shape | array |
| `0x4abb72` | — | low | auto-shape | array |
| `0x4abb78` | — | low | auto-shape | array |
| `0x4abb7e` | — | low | auto-shape | array |
| `0x4abb84` | — | low | auto-shape | array |
| `0x4abb8a` | — | low | auto-shape | array |
| `0x4abb90` | — | low | auto-shape | array |
| `0x4abb96` | — | low | auto-shape | array |
| `0x4abb9c` | — | low | auto-shape | array |
| `0x4abba2` | — | low | auto-shape | array |
| `0x4abba8` | — | low | auto-shape | array |
| `0x4abbae` | — | low | auto-shape | array |
| `0x4abbb4` | — | low | auto-shape | array |
| `0x4abbba` | — | low | auto-shape | array |
| `0x4abbc0` | — | low | auto-shape | array |
| `0x4abbd8` | — | low | auto-shape | array |
| `0x4abbdd` | — | low | auto-shape | array |
| `0x4abbe0` | — | low | auto-shape | array |
| `0x4abbf3` | — | low | auto-shape | array |
| `0x4abbfb` | — | low | auto-shape | array |
| `0x4abc07` | — | low | auto-shape | array |
| `0x4abc1a` | — | low | auto-shape | array |
| `0x4abc38` | — | low | auto-shape | array |
| `0x4acfc0` | — | low | auto-shape | array |
| `0x4ae348` | — | low | auto-shape | array |
| `0x4afec7` | — | low | auto-shape | array |
| `0x4b124f` | — | low | auto-shape | array |
| `0x4b25d7` | — | low | auto-shape | array |
| `0x63d504` | — | low | auto-shape | array |
| `0x64abed` | — | low | auto-shape | array |
| `0x64abf9` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | SYSTEM4's mode: 1 a scene, 2 NOVEL, 3 ALLMAP, 4 FIELD, 6 TOWN, 7 DEAL (SYSTEM4@0x375..0x7d3); any other ends the loop with 不正な実行モード (SYSTEM4@0x7d9). Saved. |
| `0x1` | system_next_mode | high | investigation | The mode after a scene, NOVEL or the end of the queue when it is above 0 (SYSTEM4@0x362..0x370, @0x730..0x74c, @0x765..0x781); TOWN sets 6 before a site's scene (TOWN@0x1e79). Saved. |
| `0xfac` | current_scene_script_id | high | investigation | The script the scene pass calls (SYSTEM4@0x56d): scene_script_ids[current_scene_id] unless scene_run_mode is set (SYSTEM4@0x383..0x398), script 0x8a when 0 (@0x3ab); TITLE's debug runner loads it from the shared profile (TITLE@0xa49). Saved. |
| `0x3b2a` | speaker_id | high | investigation | The speaker of the scene line, a speaker id (a unit id); negative for none. The plate and the voice read the speaker tables by it (SC0000@0x1037..0x10cc, @0x270ff..0x2712a). Saved. |
| `0x3b2d` | speaker_name_form | high | investigation | The column of speaker_name_forms the plate shows, 0..5, else ？？？？ (SC0000@0x2710e..0x2713d); scenes set 0 18,971 times, 1 83, 2 229 and 3 four. Saved. |
| `0x3b2f` | current_scene_id | high | investigation | The scene to play: SCJUMP's rules (SCJUMP@0xda), TOWN (TOWN@0x1200), STAGERAID (STAGERAID@0x714..0x1934), GAMESTART (@0x1a1f) and SN0000 (@0x499e) set it; the scene pass looks up its script (SYSTEM4@0x391) and sets its seen flag (@0x6e9..0x718); the scene scripts branch on it. Saved. |
| `0x3b30` | scjump_context_id | high | investigation | The SCJUMP context, 1 to 13, which each layer branches on (SCJUMP@0x0..0xb6): 1 ALLMAP's arrival (ALLMAP@0xa1), 2 to 10 FIELD (FIELD@0x6a8a..0x11c2a), 11 an area or stage (ALLMAP@0x290, SELSTAGE@0xc27, TOWN@0x18f), 12 the town's sites (TOWN@0xe8f), 13 DEAL (DEAL@0x151). Saved. |
| `0xc145` | cg_event_id | high | investigation | The CG event a scene shows; the scene scripts write it (10,143 uses), EVINIT's layers branch on it with cg_variation (EVINIT@0x0); the pass clears it (SYSTEM4@0x4ab). Saved. |
| `0xc146` | cg_variation | high | investigation | The CG's variation, from 1 (EVINIT@0x7); the pass clears it (SYSTEM4@0x4b0). Saved. |
| `0xc147` | cg_pass | high | investigation | The CG's pass, from 1: the index into cg_pass_pictures and its sibling arrays (SC0000@0x1330, INIT2@0x8be). Saved. |
| `0xf07e` | current_stage_id | high | investigation | The stage in play (FIELD's comment `Field StageNo=`); the stage scope's key. SELSTAGE@0x790 sets it; FIELD@0x7 and @0x13 read its labyrinth and floor from STINIT2. Saved. |
| `0xf082` | field_active | med | investigation | Set while a stage of a labyrinth is in play: INIT2 rebuilds the stage on a load while it is set (INIT2@0x42c..0x43f); ALLMAP and DEAL clear it (ALLMAP@0x8e, DEAL@0x1ef); 89 reads in 38 scripts. Saved. |
| `0xf084` | current_labyrinth_id | high | investigation | The labyrinth in play (FIELD's comment `LabNo`), from stage_labyrinth_ids (FIELD@0x7, ORGANIZE@0x7, SELSTAGE@0x10b3); MPINIT and the stage chains branch on it. Saved. |
| `0xf085` | current_floor_number | high | investigation | The floor in play (`FloorNo`), from stage_floor_numbers (FIELD@0x13, SELSTAGE@0x10bf); MPINIT and the stage chains branch on it with current_labyrinth_id. Saved. |
| `0xf087` | floor_resume_state | high | investigation | `MapContinue`: 0 on a fresh entry, when FIELD@0x5d5..0x6e3 copies the BGM, the condition texts, the sortie limit and the map. Saved. |
| `0x7b239` | battle_outcome_bits | high | investigation | How the fight COMMITBTL commits ended (COMMITBTL@0x0..0x4c): 1 when the target slot G[0x5abb0] is down, else 2 when the acting slot G[0x5abaf] is, else 4. COMMITBTL's experience and drops go by it (COMMITBTL@0x12f, @0x16a, @0x245). Saved. |
| `0xe3fc5` | world_map_scroll_x | med | investigation | ALLMAP: the map's scroll x; ALLMAP scrolls to the area's x - 0x320 (ALLMAP@0x403). Saved. |
| `0xe3fc6` | world_map_scroll_y | med | investigation | ALLMAP: the map's scroll y; ALLMAP scrolls to the area's y - 0x1c2 (ALLMAP@0x411). Saved. |
| `0xe3fc8` | world_area_in_play | high | investigation | The area in play: ALLMAP sets it when a town is chosen (ALLMAP@0x13df..0x14f0) and uses it as its counter on arrival, restoring it after (ALLMAP@0x187..0x3c6); FIELD sets 2 (FIELD@0x11f0d). SIINIT writes only for area 2 (SIINIT@0x0); SELSTAGE shows its name. Saved. |
| `0xe402e` | town_site_in_play | high | investigation | TOWN: the site in play (TOWN@0xf3c, @0x11aa); DEAL copies that site's cells (DEAL@0x4b..0xc5); SC1000 sets 9. Saved. |
| `0xecfc4` | boot_done | high | investigation | Set to 1 at INIT2's end, on every boot and load (INIT2@0x788); no script reads it. Not saved. |
| `0xecfc5` | load_restore_pending | med | investigation | Set by CALLBACK_LOAD as it ends (CALLBACK_LOAD@0x284), cleared by no script; INIT2 restores the BGM only while it is set (INIT2@0x445). Not saved (one cell above the prefix). |
| `0xed05e` | scjump_chain_index | high | investigation | The slot ALLMAP walks scjump_chain_script_ids with (ALLMAP@0xd1..0x106). Not saved. |
| `0xed05f` | replay_title_lookup_script | high | investigation | A scene sets it to a replay script before it runs SETEROS (SC0020@0x21d17), which looks it up in replay_entries (SETEROS@0x40..0x52). Not saved. |
| `0xeff5d` | live2d_model_file_arg | high | investigation | The model file SETL2DMOC loads (SETL2DMOC@0x0); BTL sets it from slot_live2d_models (BTL@0x2102..0x2109), INFOEN from the unit's or style's model (INFOEN@0x2c68). Not saved. |
| `0xeff5e` | live2d_slot_arg | high | investigation | The Live2D slot SETL2DMOC loads into (op 0x341, SETL2DMOC@0xe); BTL sets the battle position (BTL@0x210e), INFOEN 0 (INFOEN@0x2c6d). Not saved. |
| `0xfed29` | cg_previous_event | high | investigation | The event shown before; a scene rebuilds the pass arrays through EVINIT only when the event or variation changed (SC0000@0x12f0, @0x130c..0x1328). Not saved. |
| `0xfed2a` | cg_previous_variation | high | investigation | The variation shown before (SC0000@0x12f5, @0x1313). Not saved. |
| `0x1108ba` | cg_view_tab | high | investigation | The gallery tab in view (CGMODE@0x96a, CGVIEWER@0x0, @0x220b). Not saved. |
| `0x1108bb` | cg_view_page | high | investigation | The gallery page in view (CGMODE@0x976, CGVIEWER@0x5, @0x221b). Not saved. |
| `0x11156a` | bgm_track_in_play | high | investigation | The BGM track a script plays: 3746 sites in 116 scripts set it and play it with its SNINIT positions ($1$SC0200@0x17ed..0x1831); INIT2 reads the engine's current track into it on a load (INIT2@0x44c..0x450). An append's track carries its selector in the top byte. Not saved (above the prefix). |
| `0x1116fb` | room_guide_id | high | investigation | The extras room's guide: ROOM draws one by weight (ROOM@0x5..0xaf); HMODE, MMODE and CGMODE read its cells (HMODE@0x119d). Not saved. |
| `0x1117c4` | config_open_tab | high | investigation | The options screen's tab in view, from 0; CONFIG1's reset runs that tab's INITCONFIG part (CONFIG1@0xe91..0xf08). Not saved. |
| `0x13814a` | info_book_tab | high | investigation | INFO's tab, 0 to 6: INFOVO, INFOCH, INFOEN, INFOIT, INFOSK, INFOBA, INFOMA (INFO@0x4c..0x9c). Not saved. |
| `0x1398fe` | current_voice_setting | high | investigation | The voice setting of the scene line: 0 for no speaker, else voice_settings_by_character of the speaker's voice character, else 1, 2 or 3 by current_speaker_sex (SC0000@0x104e..0x10cc). Not saved. |
| `0x1398ff` | current_speaker_sex | high | investigation | The speaker's unit_sexes entry, 0 for no speaker (SC0000@0x105c, @0x1069..0x1070). Not saved. |
| `0x13aca0` | tutorial_id | high | investigation | The tutorial to show: a caller sets it, runs TUTORIAL and sets 0 (STAGERAID@0x39b..0x3a0); TUMES's layers branch on it (TUMES@0x0). Not saved. |
| `0x13aca1` | tutorial_page | high | investigation | The tutorial's page; TUTORIAL clears it and steps it (TUTORIAL@0xc1, @0x49f, @0x4c2). Not saved. |
| `0x1416c4` | routine_in_work | high | investigation | The routine MVRTN and BTRTN walk, the slot's G[0x77d51 + 3 x slot + G[0xe872]] (MVRTN@0xd8) or G[0x77e7d + …] (BTRTN@0x2e). Not saved. |
| `0x1416c5` | routine_step_in_work | high | investigation | The step 0..49 MVRTN and BTRTN are at (MVRTN@0x10e, BTRTN@0x2de). Not saved. |
| `0x2aa371` | card_in_play | high | investigation | The field card drawn (FIELD@0xac04, @0xace4) and acted on by its type (FIELD@0xad0c..0xb22b). Not saved. |
| `0x2ace6a` | card_list_in_play | high | investigation | The card list CDINIT builds: a card object's primary parameter (FIELD@0xab7a). Not saved. |
| `0x2aef3c` | genma_point_in_play | high | investigation | The 玄磨ポイント a 古びた石碑 gives, its primary parameter (FIELD@0xb3c4), which ADDGEM takes. Not saved. |
| `0x3b1a9b` | stage_result | med | investigation | How the floor in play ended: FIELD sets 0 as it enters a floor (FIELD@0x297), then 1 for a clear (勝利条件達成 FIELD@0xe792, the turn limit on a stage it wins FIELD@0xc8c4, or 探索を終了 from the menu FIELD@0x29fa) or 2 for a defeat (全滅 FIELD@0xe2fb, 拠点陥落 @0xe421, 敗北条件達成 @0xe453, the turn limit on a stage it loses @0xc8cc). FIELD's loops test it to leave the floor; the STAGECLOSE chain runs with it (FIELD@0x11a81..0x11a86), and on a 1 FIELD updates the objects' owners first and counts the clear after (FIELD@0x1192e, @0x11aaa..0x11afc). ALLMAP, DEAL, DEBUGFIELD and FIELD's own exits to the world map and the town set 1 as they drop a floor left in progress (field_active), and scene scripts set it too. Not saved. |
| `0x3b2909` | current_battle_slot | high | investigation | The battle slot SETEN, SETCOS and CALCREVISE work on, 0..49. Not saved. |
| `0x3b290a` | current_slot_stage_enemy | low | investigation | The slot's slot_stage_enemies entry while SETEN builds it (SETEN@0xc..0x13); when nonzero SETEN reads the stage_enemy arrays by it (SETEN@0x54..0xb7, @0x1cd, @0x235). Not saved. |
| `0x3b290b` | current_unit_id | high | investigation | The unit the people scripts work on; UNITECH takes it from join_unit_ids (UNITECH@0x1e..0x25), SETCH puts it into slot_unit_ids (SETCH@0x33..0x3a). Not saved. |
| `0x3dadb7` | style_in_play | high | investigation | The style ADDCOS gives, CHANGECOS checks and SETCOS applies for current_character_id; SETCH sets it from roster_styles (SETCH@0x4b..0x52); a style below 2 is the unit's own look (CHANGECOS@0x2f..0x53). Not saved. |
| `0x406cd8` | item_in_work | high | investigation | The item ADDITEM, USEITEM, DRAWTIP, DRAWFIT and the shops work on (249 reads). Not saved. |
| `0x4896b2` | skill_in_work | high | investigation | The skill ADDSKILL, BOMBSEEK, FIELD, FELLOWPREPARE, RTN_M071 and RTN_M072 work on (ADDSKILL@0x28). Not saved. |
| `0x49fa2b` | condition_in_work | high | investigation | The condition ADDILLSUB, CALCILL, CALCDMG, EQUIP and DRAWILLTIP work on (ADDILLSUB@0x13, CALCILL@0x0). Not saved. |
| `0x4a889c` | battle_animation_in_play | high | investigation | The battle animation of the attack in play: the skill's, else the weapon's (CALCDMG@0xe9..0x10d), or the skill's when BTL starts it (BTL@0x4952..0x4959); BTANINIT reads it. Not saved. |
| `0x4afec6` | current_character_id | high | investigation | The character the people scripts work on, 1..99 (UNITECH refuses others, UNITECH@0x6d..0xa4): UNITECH, SETCH, ADDCOS and SETARMSTATE take it from unit_character_ids, else the unit (UNITECH@0x2a..0x47). Not saved. |
| `0x6355a4` | world_map_selected_entry | med | investigation | ALLMAP: the selected entry of world_map_listed_areas. Not saved. |
| `0x637b19` | shop_in_play | high | investigation | DEAL: the site's shop number (town_site_shops; DEAL@0x4b); SHINIT and $2$SHINIT write only for shop 1 (SHINIT@0x0). Not saved. |
| `0x637caa` | deal_keeper | high | investigation | DEAL: the site's keeper (town_site_keepers); the site's script puts it in G[0xeff5b] for its lines (AUGURATE@0x2e4, SHOP@0x142). Not saved. |
| `0x63cebe` | fortune_in_view | high | investigation | AUGURATE: the fortune whose text is drawn (AUGURATE@0x1b02, @0x1c80..0x1cc0). Not saved. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xfc8` | scene_played_flags | high | investigation | By scene id: 1 once played; a scene script sets its own cell as it starts (SC0000@0xe98). Cells 7000 to 7120 and 8000 on are progress flags no SCINIT scene owns (92 writes in 17 scripts, $1$SETSTAGEFLAG@0x9d). SCJUMP's rules, SETFATE, FIELD and SELSTAGE read them. Saved. |
| `0x7bf82` | scene_seen_flags | high | investigation | By scene id: 1 once seen; the scene pass sets and stores it in the shared profile unless a run switch is set (SYSTEM4@0x6a3..0x718, SC0000@0xd8b..0xe00). INFO loads all (INFO@0xc3..0xe7) and opens the glossary and profiles by them; NOVEL and HMODE test it (NOVEL@0x3cd, HMODE@0x1180). Saved, and kept in the shared profile. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0xbe1` | character_titles | high | investigation | Per character: the title, from unit_titles on the first join (UNITECH@0x2c2..0x2d0), replaced by a class change (CALCCC@0x369..0x370); DRAWSTATUS, FIELD, GAMECLEAR, GAMESTART and SHOWGROW read it. Saved. |
| `GS 0xcaa` | speaker_name_plate | high | investigation | The name the plate shows for the scene line (SC0000@0x270ff..0x2714a): the full name, a name form or ？？？？. The first string above the saved prefix: not saved. |
| `GS 0x3575` | replay_titles | high | investigation | SPINIT: the replay's title (新婚旅行の夜は…… …); SETEROS copies the title of the replay replay_title_lookup_script names into GS[0xbba] (SETEROS@0x40..0x7d). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x3705` | music_titles | high | investigation | MUINIT: the track's title (『innocent knots Ga…』 …). No script reads it. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x3769` | option_item_names | high | investigation | OPINIT1: the item's name (ウィンドウ表示 …) (CONFIG1@0x33df, CONFIGCV@0xf37). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x4709` | option_item_descriptions | high | investigation | OPINIT1: two help lines (CONFIG1@0x3b55, @0x3b77). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x6649` | new_game_option_names | high | investigation | GSINIT: the option's name (チュートリアル, 難易度 …) (GAMESTART@0x15e7). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x6671` | new_game_option_choice_lines | high | investigation | GSINIT: the help line of each of the two choices (GAMESTART@0x1914). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x66c1` | objective_names | high | investigation | FAINIT: the objective's name (噂の幽霊を探そう …); SETFATE walks only objectives with one (SETFATE@0x1d), INFOFA draws it (INFOFA@0x10cb). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x7a49` | glossary_titles | high | investigation | VIINIT: the title (INFOVO@0x1060). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x7e31` | glossary_lines | high | investigation | VIINIT: ten lines (INFOVO@0x1197). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xa541` | profile_names | high | investigation | CIINIT: the name with its title (INFOCH@0x1147). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xa929` | profile_lines | high | investigation | CIINIT: five lines (INFOCH@0x11a1, @0x12b3). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xbcb1` | battle_info_names | high | investigation | BIINIT: the topic's name (初期設定 …) (INFOBA@0x10b0). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xc099` | battle_info_lines | high | investigation | BIINIT: seven lines (INFOBA@0x110a). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xdc2d` | speaker_full_names | high | investigation | CNINIT: the speaker's full name (アヴァロ・ルクレール); the plate shows it for name form 0 while speaker_full_name_option bit 0 is set (SC0000@0x270dc..0x27106). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xe015` | speaker_name_forms | high | investigation | CNINIT: name forms 0..5, columns 0..3 written: 0 the short name, 1 a description before the name is known (物静かな猫獣人), 2 another character's name for the eleven characters with a 精神入替状態 style and 52 (likely the mind in the body while swapped), 3 speaker 1's 嵐燐結騎. The plate shows column speaker_name_form for forms 0..5, else ？？？？ (SC0000@0x2710e..0x2713d). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0xf785` | voice_setting_labels | high | investigation | CVINIT: 0 the name, 1 an epithet (天縁神の使徒), 2 the cast credit, ？？？？ for settings 0..3 (CONFIG2@0x16c2, @0x1bd6; CONFIGCV@0xcad). Not saved. |
| `GS 0x1033d` | voice_setting_descriptions | high | investigation | CVINIT: a description line for settings 1..3, the mobs (CONFIG2@0x1bea). Not saved. |
| `GS 0x10727` | labyrinth_names | high | investigation | STINIT2, by labyrinth: its name, 13 for 2..14 (INFOEN@0x214f). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x1078b` | stage_condition_texts | high | investigation | STINIT, by cleared row: three victory and three defeat texts, copied into GS[0xbc1].. on a fresh entry (FIELD@0x5f2..0x63b). Not saved; SETSTAGE rebuilds it at every floor entry and INIT2 at a load while a field is active. |
| `GS 0x1079b` | stage_display_names | high | investigation | STINIT2, by stage: its name (AIM@0x445, INFOEN@0x21c8, SELSTAGE@0x1c95, STAGECLEAR@0x705). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x10b83` | terrain_names | high | investigation | LAINIT, by terrain: its name. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x10bab` | object_type_names | high | investigation | OBINIT, by kind: its name. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x10c0f` | object_type_description_lines | high | investigation | OBINIT, by kind: two lines STATUS@0xd0c shows. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x10cd7` | mission_names | high | investigation | MIINIT, by mission (5 x stage + slot): its name (AIM@0x7a2, SELSTAGE@0x2f47, STAGECLEAR@0x865). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x1205f` | card_names | high | investigation | CDINIT2, by card: its name (FIELD@0xb1f6). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x12127` | card_result_messages | high | investigation | CDINIT2, by card: its message (FIELD@0xb210). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x121ef` | genma_point_names | high | investigation | GMINIT, by point: its name; not read. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x13577` | genma_panel_names | high | investigation | GEINIT, by panel: its name (GENMAPANEL@0x1944). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x1395f` | genma_panel_descriptions | high | investigation | GEINIT, by panel: two lines (GENMAPANEL@0x32aa, @0x32db). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x14518` | unit_names | high | investigation | EBINIT: the unit's name; BTL, DRAWCHP, DRAWSTATUS, FELLOWUNION, INFOEN, SELACT, SELSTAGE, SHOWGROW and SHOWPOP read it. Not saved. |
| `GS 0x14900` | unit_titles | high | investigation | EBINIT: the unit's starting title (女神の使徒); UNITECH copies it into character_titles on the first join (UNITECH@0x2c2..0x2d0); DRAWSTATUS, INFOEN and SHOWGROW read it. Not saved. |
| `GS 0x158a1` | style_names | high | investigation | COINIT: the style's name (鍛梁師, 精神入替状態); FELLOWPREPARE@0x3272, INFOEN, SETTOOLLIST, SHOWGROW and SHOWPOP read it. Not saved. |
| `GS 0x16459` | style_labels | high | investigation | COINIT: 0 the heading (【 鍛梁師 】), 1 a description line, 2 never written; FELLOWPREPARE reads them (FELLOWPREPARE@0x3ebc..0x3ef8). Not saved. |
| `GS 0x18781` | item_names | high | investigation | The item's name, the ITINIT leader. ITINIT. Not saved. |
| `GS 0x19b09` | item_short_lines | high | investigation | A short line, on 175 items (攻撃時『炎症Ⅰ』付与 …); no script reads it by this base. ITINIT. Not saved. |
| `GS 0x1ae91` | item_book_texts | high | investigation | The book's title line, description and a third line (on 166 items, the 玄磨 stones' cost), read by column (INFOIT@0x1a0a, ALCHEMY@0x2d95, DRAWARM@0x35c, FELLOWPREPARE@0x3f45, IMPROVE, MART). ITINIT. Not saved. |
| `GS 0x1e929` | skill_names | high | investigation | The skill's name, the SKINIT leader (33 reads in 16 scripts). SKINIT. Not saved. |
| `GS 0x1ed11` | skill_short_lines | high | investigation | A short line; no script reads it by this base. SKINIT. Not saved. |
| `GS 0x1f0f9` | skill_book_texts | high | investigation | The book's title line, description and a third line (INFOSK@0x16f3, DRAWART@0xc23, FELLOWPREPARE@0x3f12). SKINIT. Not saved. |
| `GS 0x1fcb1` | condition_level_names | high | investigation | The name of each level Ⅰ..Ⅴ of a condition, the ILINIT leader (DRAWILLTIP@0x11c, DRAWSTATUS@0x1c1b, INFOIT@0x1865, INFOSK@0x1666). ILINIT. Not saved. |
| `GS 0x1fd47` | condition_level_texts | high | investigation | Three lines per level, a heading, a description and a third, 3 x (level - 1) + k (DRAWILLTIP@0x206). ILINIT. Not saved. |
| `GS 0x1ff09` | bond_names | high | investigation | DUINIT: each level's name (天縁の絆Ⅰ … Ⅴ); DRAWDUO@0x80, FELLOWDECK, FELLOWUNION and SHOWRANKUP read it. Not saved. |
| `GS 0x206d9` | bond_descriptions | high | investigation | DUINIT: each level's description (what it raises); DRAWDUO and DRAWTIP read it. Not saved. |
| `GS 0x20ea9` | race_names | high | investigation | The race names 1..15, 人間 to 神格 (DRAWSTATUS@0x1a4a, INFOEN@0x1a80). AFINIT. Not saved. |
| `GS 0x20ebd` | element_names | high | investigation | The element names 0..7, 無属 物理 地脈 冷却 火炎 電撃 神聖 暗黒, an element row's columns (INIT2@0xaf..0xd2; DRAWSTATUS@0x19aa, FELLOWUNION@0x1932, INFOIT@0x17d8, INFOSK@0x15d9). INIT2. Not saved. |
| `GS 0x20ec5` | affinity_level_names | high | investigation | The affinity level names 0..11, 激弱 to 吸収 (DRAWSTATUS@0x1ace, INFOEN@0x1c64). AFINIT. Not saved. |
| `GS 0x20ed1` | item_category_names | high | investigation | The item category names 0..27, 基本 to 精装 (INFOIT@0x1765, @0x2833; FIELD@0xa5eb). AFINIT. Not saved. |
| `GS 0x20ef9` | skill_category_names | high | investigation | The skill category names 1..14, 移動 to 援護 (INFOSK@0x1582, @0x25c8). AFINIT. Not saved. |
| `GS 0x20f21` | rarity_labels | med | investigation | Ｃ, ＵＣ, Ｒ, ＳＲ, ＵＲ (INIT2@0x82..0x96); no script reads them by these cells. Not saved; INIT2 writes it at every boot and load. |
| `GS 0x20f28` | sex_labels | high | investigation | ？, 男, 女, 無 by sex 0..3 (INIT2@0x9b..0xaa); INFOEN and DRAWSTATUS draw GS[0x20f28 + sex]. Not saved; INIT2 writes it at every boot and load. |
| `GS 0x20f2c` | world_area_names | high | investigation | AMINIT2: the world area's name (メフィ・リウェロン, 獣戦迷宮エボベテ, 夜神の街ラジェル・リノト …); 13 areas, ids 2 to 14 (base 2..11 and 14, $1$ 12 and 13). SELSTAGE shows the name of the area in play (SELSTAGE@0x1cb9). Not saved. |
| `GS 0x20f90` | town_site_names | high | investigation | SIINIT: the site's name (1 街を出る, 2 メフィの塔, 3 占い屋, 4 雑貨屋, 5 研究所, 6 酒場, 7 広場, 8 裏路地, 9 工房, 10 グアラクーナ城砦, 11 メフィの塔, 12 正門); DEAL draws it for a site without a script (DEAL@0x13b). Not cleared, not saved. |
| `GS 0x20fae` | fortune_names | high | investigation | ORINIT: the fortune's name (経験の占術・人 …): 1..3 経験, 11..13 相性, 21..23 成長, 24..26 判定, 27..29 個数, each in grades 人 地 天 (AUGURATE@0x17db). Not saved. |
| `GS 0x21012` | fortune_texts | high | investigation | ORINIT: column 0 the heading, column 1 the description, drawn for fortune_in_view (AUGURATE@0x1cc0). Not saved. Columns: 0=heading, 1=description. |
| `GS 0xbb8` | — | med | auto-shape | string-table (written by SC0000) |
| `GS 0xbb9` | — | med | auto-shape | string-table (written by SC0000) |
| `GS 0xbba` | — | med | auto-shape | string-table (written by SETEROS) |
| `GS 0xbbb` | — | med | auto-shape | string-table (written by SN0000) |
| `GS 0xbbf` | — | med | auto-shape | string-table (written by CHECKCONFIG) |
| `GS 0xbc1` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc2` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc3` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc4` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc5` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc6` | — | med | auto-shape | string-table (written by STAGEREADY) |
| `GS 0xbc8` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbc9` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbca` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbcb` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbcc` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbcd` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbce` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbcf` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xbd0` | — | med | auto-shape | string-table (written by INIT) |
| `GS 0xd87` | — | med | auto-shape | string-table (written by BUNKI) |
| `GS 0xe64` | — | med | auto-shape | string-table (written by CONFIG1) |
| `GS 0x3576` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3577` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3578` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3579` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x357f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3580` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3581` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3582` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3583` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3584` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3585` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3586` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3587` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3588` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3589` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x358f` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3590` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3591` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3592` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3593` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3594` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3595` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3596` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3597` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3598` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3599` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x359a` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x359b` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x359c` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x359d` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x359e` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x36a1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x36a2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x3706` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3707` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3708` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3709` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x370f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3710` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3711` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3712` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3713` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3714` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3715` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3716` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3717` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3718` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3719` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x371f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3720` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3721` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3722` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3723` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3724` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3725` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3726` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3727` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3728` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3729` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x372a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x372b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x37ce` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37cf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x37d7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3832` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3833` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3834` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3835` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3836` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3837` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3838` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3896` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3897` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3898` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3899` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x389a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x389b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38fa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38fb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38fc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38fd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38fe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x38ff` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x39c8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a26` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a27` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a28` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a29` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a2a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a8a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a8b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a8c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3a8d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3aee` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3aef` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3af5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x3b52` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x3b53` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x3b54` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x3b55` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3bb6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3bb8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c1a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c1b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c7e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c7f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c80` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c81` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c82` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c83` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c84` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c85` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c86` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3c87` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4386` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4387` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4388` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4389` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47d9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47da` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47db` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47dc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47dd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47de` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47df` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47e6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x489b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x489c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x489d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x489e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x489f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x48a8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4963` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4964` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4965` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4966` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4967` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4968` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4969` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x496a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x496b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x496c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x496d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x496e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a2b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a2c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a2d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a2e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a2f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a30` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a31` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a32` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a33` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a34` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a35` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a36` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bbb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bbd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bbe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bbf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x4bc4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4bc8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c83` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c84` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c85` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c86` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c87` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c88` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c89` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c8a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c8b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c8c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d4b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d4d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d4f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d51` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e13` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e15` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e17` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e18` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e19` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e1a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e1b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e1c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e1d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e1f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e21` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4edb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4edd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4edf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ee1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4fa3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4fa4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4fa7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4fa8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x506b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x506c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x506d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x506e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5133` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5134` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5135` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5136` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5137` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5139` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x513b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x513c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x513d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x513e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x513f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5140` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5141` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5142` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5143` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5144` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5145` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5146` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f43` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f45` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f47` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f49` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x664a` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x664b` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6654` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6655` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6656` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6657` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x665e` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x665f` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6660` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6668` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6673` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6674` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6675` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6676` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6687` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6688` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x6689` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x668a` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x668b` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x668c` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x668d` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x668e` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x669b` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x669c` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x669d` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x669e` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x669f` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x66a0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x66af` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x66b0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x66c2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66c9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ca` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66cb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66cc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66cd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ce` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66cf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66d9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66da` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66db` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66dc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66dd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66de` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66df` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66e9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ea` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66eb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ec` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ed` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ee` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ef` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66f9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66fa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66fb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66fc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66fd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66fe` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x66ff` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6700` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6701` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6702` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6703` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6704` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6705` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6706` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6707` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6708` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6709` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x670f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6710` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6711` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6712` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x6713` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x7a4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a4e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a52` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a59` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a61` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a62` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a63` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a65` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a66` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a68` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a6f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a70` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a77` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a79` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a82` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a83` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a84` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a85` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a89` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a95` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a98` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a99` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7a9f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aa9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aaa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7aac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e3c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e3e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e45` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e46` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e47` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e48` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e59` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e5a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e5b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e5d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e61` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e62` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e63` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e65` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e66` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e68` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e6f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e70` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e77` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e79` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e82` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e83` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e84` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e85` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e89` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e8b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e8e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e95` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e99` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e9f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ea9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eaa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ead` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eb9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ebd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ebe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ebf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ec9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eca` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ecc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ecd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ece` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ecf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ed9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eda` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7edb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7edc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7edd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7edf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ee9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eeb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ef9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7efa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7efb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7efc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7efe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7eff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f03` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f06` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f09` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f11` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f14` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f19` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f1d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f1e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f1f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f20` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f21` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f24` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f26` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f27` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f28` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f29` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f32` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f3a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f40` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f43` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f44` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f45` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f49` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f4e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f5d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f61` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f63` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f6a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f85` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f8a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f8b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f95` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f99` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7f9f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fa8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fad` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7faf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fb9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fba` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fbb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fbd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fc6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fcb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fcc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fcd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fcf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fda` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fdb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fdc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fdd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fde` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fdf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fe0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fe1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fe2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fe3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fe9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7feb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fed` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ff9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ffa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ffb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ffd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ffe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7fff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8000` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8002` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8003` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8004` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8007` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8008` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8009` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x800a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x800c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x800d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x800e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x800f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8011` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8012` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8013` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8014` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8015` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8016` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x801b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x801c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x801d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x801e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x801f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8025` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8026` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8027` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8028` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x802a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x802b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x802c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x802d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x802f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8030` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8031` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8032` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8033` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8034` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8035` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8037` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8038` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8039` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x803a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x803b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x803c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x803d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8043` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8044` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8045` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8047` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8048` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8049` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x804f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8050` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8051` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8057` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8058` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8059` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x805a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x805b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x805c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8061` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8062` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8063` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8064` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8065` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8066` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8067` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x806b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x806c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x806d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x806e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x806f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8070` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8071` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8072` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8075` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8076` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8077` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8078` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8079` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x807a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x807f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8080` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8081` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8082` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8083` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8089` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x808a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x808b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x808c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x808d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x808e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8093` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8094` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8095` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8096` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8097` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8098` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x809d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x809e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x809f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80a9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80aa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ad` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80b1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80b2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80b3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80b5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80b6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80bb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80bc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80bd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80be` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80c9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ca` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80cb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80cf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80d9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80da` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80db` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80dd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80de` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80e8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80eb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ed` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80f9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80fa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80fb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80fc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80fd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80fe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x80ff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8100` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8101` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8102` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8103` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8104` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8105` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8106` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8107` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8108` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x810b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x810c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x810d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x810e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8110` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8111` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8112` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8115` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8116` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8117` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8118` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8119` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x811a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x811f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8120` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8121` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8123` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8124` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8125` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8129` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x812b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x812c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x812d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8133` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8134` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8135` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8136` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8137` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8139` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x813a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x813b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x813d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x813e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x813f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8141` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8142` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8147` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8148` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8149` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x814a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x814b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8151` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8152` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8153` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8154` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8155` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x815b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x815c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x815d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x815e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8160` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8161` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8165` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8166` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8167` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8168` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8169` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x816f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8170` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8171` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8172` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8173` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8179` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x817a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x817b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x817c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x817e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x817f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8180` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8183` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8184` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8185` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8186` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8187` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8189` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x818f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8190` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8191` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8192` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8197` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8198` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8199` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x819b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x819c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x819d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x819e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81a9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81af` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81b9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81bf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81c9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ca` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81cb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81cc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81cd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81cf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81d9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81da` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81db` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81dd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81de` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81df` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81e9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81eb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ed` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81f1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81f2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81f3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81f5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81f6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81fb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81fc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81fd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x81ff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8200` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8205` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8206` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8207` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8209` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x820a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x820b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x820f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8210` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8211` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8212` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8213` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x8215` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xa542` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa543` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa544` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa545` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa546` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa547` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa548` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa549` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa54f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa550` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa551` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa552` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa553` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa554` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa555` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa556` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa557` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa558` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa559` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa55a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa55b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa55c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa55d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa55f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa560` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa561` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa562` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa563` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa92e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa92f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa930` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa931` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa932` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa933` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa934` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa935` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa936` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa937` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa938` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa939` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa93f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa940` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa941` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa942` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa943` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa944` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa945` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa946` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa947` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa948` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa949` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa94f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa950` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa951` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa952` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa953` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa954` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa955` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa956` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa957` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa958` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa959` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa95f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa960` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa961` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa962` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa963` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa964` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa965` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa966` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa967` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa968` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa969` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa96f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa970` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa971` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa972` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa973` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa974` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa975` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa976` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa977` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa978` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa979` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa97f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa980` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa981` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa982` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa983` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa984` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa985` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa986` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa987` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa988` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa989` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa98f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa990` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa991` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa992` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa993` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa994` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa995` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa996` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa997` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa998` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa999` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa99f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9a9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9aa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9af` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9b9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9bf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9c9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ca` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9cb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9cc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9cd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9ce` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9cf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa9d7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xbcb2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcb9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcbc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcbd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcbe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcbf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcc6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcd7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbce9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbceb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbced` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcf9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcfa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcfb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbcfc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd16` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd17` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd18` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd19` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd1f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd20` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd21` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd22` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd23` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd24` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd25` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd26` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd27` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd28` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd29` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd2a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd2b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd2c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd48` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd49` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd4f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd50` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd51` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd52` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd53` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd54` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd55` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd66` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xbd67` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0a9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ad` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0af` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0bd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0be` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0e6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0f8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0fb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0fc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0fd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0fe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc0ff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc100` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc102` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc103` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc104` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc106` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc107` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc109` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc10a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc10c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc10d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc10e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc110` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc112` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc113` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc117` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc119` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc11a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc11b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc11e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc120` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc121` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc123` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc125` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc126` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc128` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc129` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc12a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc12b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc12c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc12d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc12e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc130` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc131` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc172` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc173` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc174` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc179` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc17a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc17c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc17d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc17e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc180` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc182` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc183` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc185` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc187` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc189` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc18a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc18c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc18e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc18f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc190` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc195` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc197` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc198` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc19a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc19c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc19d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc19f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1a6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1fe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc1ff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc201` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc205` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc206` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc20c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc20d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc213` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc214` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc21a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc21b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc221` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc222` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc223` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc228` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc229` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc22a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc22f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc230` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc231` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc232` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc236` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc237` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc238` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc239` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc23d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc23e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc23f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc240` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc244` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc245` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc246` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc247` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc24b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc24c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc24d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc252` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc253` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc254` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc259` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc25a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc25b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc260` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc261` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc262` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc267` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc268` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc269` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc26e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc26f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc270` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc275` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc276` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc277` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc27c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc27d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc27e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc283` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc284` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc285` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc28a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc28b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc28c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc291` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc292` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc293` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc298` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc299` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc29a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc29f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc2a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc2a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc2a6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc2a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc2a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc35c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc35e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc35f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc360` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc363` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc364` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc366` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc367` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc36a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc36c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc36d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc36f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc371` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc372` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc373` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc374` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc375` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc376` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc377` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc378` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc379` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc37a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc37c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc37f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc381` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc382` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc386` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc387` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc388` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc38a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc38d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc38e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc390` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc391` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc394` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc395` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc396` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc398` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc399` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc39b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc39c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc39e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc39f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3a9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3ab` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3ba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3bd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3be` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3da` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3db` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3e9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3ef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3f9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc3fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4bd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4da` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4db` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4ef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4f9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4fc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc4fd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc500` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc501` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc507` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc508` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc509` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc50a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc50e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc50f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc510` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc512` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc513` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc514` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc515` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc516` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc517` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc518` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc58c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc58d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc58f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc590` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc592` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc593` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc594` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc595` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xc596` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdbf2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbf9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdbfa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xdc06` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc07` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc08` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc09` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc0f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xdc1a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc1b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc1c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc1d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc1e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc1f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc20` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc21` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xdc2e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc2f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc30` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc31` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc32` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc33` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc34` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc35` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc36` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc37` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc3f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc41` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc4b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc4c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc50` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc51` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc61` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc69` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc6a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc7e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc7f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc80` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc81` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc82` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc83` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc84` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc85` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc86` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc87` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc91` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc92` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc93` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc94` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc95` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc97` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc98` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc99` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc9a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc9d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc9e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc9f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdca0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdca1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdca2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdca3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe01b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe01d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe01e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe021` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe023` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe027` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe028` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe029` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe02d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe02e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe02f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe033` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe035` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe039` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe03b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe03f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe040` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe041` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe045` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe047` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe04b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe04c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe04d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe051` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe063` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe064` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe069` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe06b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe06f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe070` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe075` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe076` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe07b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe07c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe081` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe082` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe083` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe08d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0c9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0ca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0cf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0d0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0e7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0e8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0ed` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe14d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe14e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe14f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe17d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe183` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe184` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe1fb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe201` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe207` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe20d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe213` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe219` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe21f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe225` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe22b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe231` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe26d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe273` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe279` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe27f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe285` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe291` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe297` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe29d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2a3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2b5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2b6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2bb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2c1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2c7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2cd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2d3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2d4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2d9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2da` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf787` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf788` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf78a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf78b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf78d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf78e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf790` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf791` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf792` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf793` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf794` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf795` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf796` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf797` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf798` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf799` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf79f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7a9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7aa` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ab` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ac` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ad` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ae` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7af` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7b9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ba` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7bb` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7bc` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7bd` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7be` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7bf` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7c9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ca` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7cb` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7cc` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7cd` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7ce` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7cf` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7d9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7da` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7db` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7dc` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7dd` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7de` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7df` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7e0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xf7e1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1033e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1033f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10340` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10729` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1072f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10730` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10731` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10732` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10733` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1078c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1078d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1078e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1078f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10790` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10791` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10792` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10793` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10794` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10795` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10796` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10797` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10798` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x10799` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1079a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x107a6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107a7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107a8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107a9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107aa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107ab` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107ac` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107b0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107ba` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107bb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107bc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107bd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107be` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107bf` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107c0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107ce` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107cf` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107d6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107e8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107f6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107f7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107f8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107f9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107fa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x107fb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1080a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1080b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1080c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1080d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1080e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1081e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1081f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10820` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10821` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10822` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10823` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10824` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10832` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10833` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10834` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10835` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10836` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10837` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10838` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10839` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10846` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10847` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10848` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10849` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1084a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1085f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10860` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10861` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10862` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10863` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10864` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10865` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10866` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10867` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10868` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10869` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1086e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1086f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10870` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10871` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10872` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10873` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10874` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10875` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10876` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10877` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b20` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b21` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b22` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b23` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b24` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b25` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b26` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x10b84` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b85` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b86` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b87` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b88` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b89` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b8a` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b8b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b8d` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b8e` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b8f` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b90` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b91` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b92` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b93` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b94` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b95` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b96` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b97` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b98` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b99` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b9a` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b9b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b9c` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b9e` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10b9f` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba0` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba1` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba2` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba4` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba5` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba6` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba7` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba8` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10ba9` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10baa` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x10bac` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bad` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bb9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bba` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bbb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bbc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bbd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bbe` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bbf` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bc9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bca` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bcb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bcd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bce` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bd4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bd5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bdd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bde` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bdf` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10be0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10be8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10be9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bea` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10beb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bec` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bed` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bee` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10bf2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c11` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c13` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c19` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c1a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c1b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c1d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c1e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c1f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c21` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c23` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c24` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c25` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c26` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c27` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c28` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c29` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c2a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c2b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c2c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c2d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c2f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c30` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c31` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c32` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c33` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c34` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c35` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c36` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c37` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c38` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c39` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c3a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c3b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c3c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c3d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c3f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c41` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c43` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c44` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c47` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c49` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c4b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c4d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c4e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c4f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c50` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c53` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c55` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c61` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c63` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c73` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c75` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c77` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c79` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c89` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c8b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c8d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c8f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c91` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c93` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c95` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c9d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10c9e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10d0e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d0f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d10` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d13` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d14` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d15` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d16` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d18` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d19` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d1a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d1d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d1e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d1f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d20` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d22` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d23` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d24` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d25` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d27` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d28` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d29` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d2c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d2d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d2e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d2f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d72` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d73` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d74` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d75` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d77` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d78` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d79` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d7f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d81` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d82` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d83` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d86` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d87` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d88` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d8b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d8c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d8d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d90` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d91` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10d92` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dd6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dd7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dd8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dd9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ddb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ddc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ddd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10de9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10deb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dec` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10def` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10df9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dfa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dfb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dfc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dfe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10dff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e00` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e3a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e3b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e3c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e3f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e40` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e41` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e42` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e44` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e45` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e46` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e47` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e49` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e4a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e4b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e4c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e4e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e4f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e50` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e53` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e54` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e55` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e58` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e59` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e5a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e9e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10e9f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ea9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eaa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10ead` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eae` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eaf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10eb9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f02` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f03` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f04` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f07` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f08` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f09` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f0c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f0d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f0e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f0f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f10` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f11` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f12` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f13` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f14` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f15` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f16` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f17` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f18` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f66` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f67` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f68` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f69` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f6b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f6c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f6d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f6e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f70` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f71` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f72` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f73` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f74` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f75` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f76` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f77` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f78` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f79` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f7a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f7b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f7c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f7f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f80` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f81` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f82` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f85` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10f86` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fcb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fcc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fcd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fcf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fd9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fda` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fdb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fdc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fde` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fdf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fe9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10feb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fee` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x10fef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1102e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1102f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11030` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11033` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11034` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11035` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11038` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11039` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1103a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1103d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1103e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1103f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11042` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11043` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11044` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11092` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11093` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11094` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11095` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11097` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11098` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11099` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1109c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1109d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1109e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110a8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ad` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110b8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ba` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110bb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110bc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110bf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110c9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110cb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110cc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110ce` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110cf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110de` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110df` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110e0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110f6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110fb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110fc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110fd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x110fe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11100` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11101` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11102` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11103` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11105` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11106` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11107` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11108` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1110a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1110b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1110c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1110d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1110f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11110` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11111` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11112` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11114` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11115` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11116` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11117` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11119` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1111a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1111b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1111c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1111e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1111f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11120` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11121` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11123` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11124` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11125` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11126` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e70` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e75` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e7a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e7f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e89` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x11e8e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12060` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12061` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12062` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12066` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12067` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12068` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1206d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1206e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1206f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12070` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12071` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12072` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12073` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12074` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12075` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12076` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12077` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12078` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12079` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1207f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12080` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12081` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12082` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12083` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12084` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12085` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12086` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12088` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12089` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1208f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12090` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12091` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12092` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12093` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12094` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12095` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12096` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12097` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12098` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12099` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1209f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a0` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a1` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a5` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a6` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120a7` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120c3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120c4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120c5` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120cd` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120ce` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120cf` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d0` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d1` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d5` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d6` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d7` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d8` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120d9` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120da` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120db` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120dc` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120dd` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120de` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120df` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120e0` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120e1` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120e2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120e3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x120e4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12128` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12129` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1212a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1212e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1212f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12130` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12135` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12136` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12137` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12138` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12139` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1213f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12140` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12141` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12142` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12143` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12144` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12145` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12146` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12147` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12148` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12149` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1214a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1214b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1214c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1214d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1214e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12150` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12151` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12152` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12153` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12154` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12155` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12156` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12157` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12158` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12159` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1215f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12160` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12161` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12162` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12163` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12164` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12165` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12166` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12167` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12168` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12169` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1216f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1218b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1218c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1218d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12195` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12196` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12197` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12198` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x12199` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1219f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a0` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a1` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a5` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a6` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a7` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a8` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121a9` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121aa` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121ab` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121ac` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x121f0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121f9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121fa` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121fc` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121fd` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121fe` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x121ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12200` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12201` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12202` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12203` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12204` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12205` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12206` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12207` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12208` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12209` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1220f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12210` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12211` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12212` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12213` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12214` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12215` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12216` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12217` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12218` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12219` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1221f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12220` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12221` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12222` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12223` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12224` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12225` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12226` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12227` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12228` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12229` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1222f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12230` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12231` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12232` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12233` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12234` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12235` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12236` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12237` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12238` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12239` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1223f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12240` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12241` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12242` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12243` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12244` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12245` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12246` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12247` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12248` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12249` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1224f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12250` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12251` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12252` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12253` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12254` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12255` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12256` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12257` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12258` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12259` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225a` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1225f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12260` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12261` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12262` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12263` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12264` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12265` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12266` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12267` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125db` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125df` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125e3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125e7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125eb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125ef` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x125ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12603` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12607` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1260b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1260f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12613` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12617` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1261b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1261f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12623` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12627` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1262b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1262f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12633` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12637` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1263b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1263f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12643` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12647` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1264b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1264f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12653` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12657` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1265b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1265f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12663` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12667` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1266b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1266f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12673` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12677` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1267b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1267f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12683` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12687` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1268b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1268f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12693` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12697` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1269b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1269f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126a3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126a7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126ab` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126af` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126b3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126b7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126bb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126bf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126c3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126c7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126cb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126cf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126d3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126d7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126db` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126df` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126e3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126e7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126eb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126ef` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x126ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12703` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12707` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1270b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1270f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12713` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12717` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1271b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1271f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12723` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12727` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1272b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1272f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12733` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12737` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1273b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1273f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12743` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12747` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1274b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1274f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12753` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12757` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1275b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1275f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12763` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12767` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1276b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1276f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12773` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12777` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1277b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1277f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12783` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12787` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1278b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1278f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12793` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x12797` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1279b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x1279f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127a3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127a7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127ab` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127af` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127b3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x127b7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x13578` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13579` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1357f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13580` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13581` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13582` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13583` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13584` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13585` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13586` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13587` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13588` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13589` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1358a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1358b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135b9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135ba` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135bb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135bc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135bd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135be` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135bf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135c7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135f9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135fa` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135fb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135fc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135fd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135fe` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x135ff` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13600` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13601` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13602` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13603` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1362c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1362d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1362e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1362f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13630` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13631` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13632` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13633` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13634` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13635` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13636` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13637` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13638` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13639` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1363f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13668` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13669` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1366f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13670` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13671` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13672` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13673` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13674` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13675` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13676` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13677` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13678` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13679` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1367a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1367b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136a9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136aa` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136ab` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136ac` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136ad` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136ae` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136af` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x136b7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13961` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13962` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13963` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13964` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13965` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13966` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13967` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13968` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13969` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1396f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13970` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13971` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13972` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13973` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13974` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13975` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13976` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13977` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13978` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13979` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x1397f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13980` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13981` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13982` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13983` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13984` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13985` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13986` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13987` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13988` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139d9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139da` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139db` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139dc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139dd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139de` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139df` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139e9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ea` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139eb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ec` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ed` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ee` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ef` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139f9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139fa` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139fb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139fc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139fd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139fe` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x139ff` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a00` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a51` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a52` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a53` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a54` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a55` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a56` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a57` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a58` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a59` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a5f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a60` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a61` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a62` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a63` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a64` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a65` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a66` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a67` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a68` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a69` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a6f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a70` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a71` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a72` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a73` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a74` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a75` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a76` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a77` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13a78` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ac9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aca` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13acb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13acc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13acd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ace` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13acf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ad9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ada` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13adb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13adc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13add` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ade` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13adf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13ae9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aea` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aeb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aec` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aed` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aee` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13aef` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13af0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b41` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b42` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b43` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b44` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b45` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b46` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b47` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b48` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b49` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b4f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b50` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b51` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b52` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b53` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b54` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b55` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b56` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b57` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b58` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b59` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5a` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5b` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5c` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5d` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5e` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b5f` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b60` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b61` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b62` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b63` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b64` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b65` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b66` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b67` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13b68` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bb9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bba` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bbb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bbc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bbd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bbe` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bbf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bc9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bca` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bcb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bcc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bcd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bce` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bcf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd1` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd2` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd3` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd4` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd5` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd6` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd7` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd8` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bd9` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bda` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bdb` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bdc` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bdd` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bde` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13bdf` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x13be0` | — | med | auto-shape | string-table (written by GEINIT) |
| `GS 0x14519` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1451f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14520` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14521` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14522` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14525` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14526` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14527` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14528` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14529` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1452a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1452c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1453b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14569` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1456f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14570` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14571` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14572` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x145f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14608` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14609` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14612` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14613` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14614` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14615` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14617` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14618` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14626` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14627` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14644` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14645` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14646` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14649` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1464a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1464b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1464e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1464f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14650` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14651` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14652` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14658` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14659` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1465d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1465e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14662` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14663` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14664` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14665` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14666` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1466c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1466d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1466e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1466f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14676` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14677` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1467b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1467c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1467d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146eb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x146fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14702` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14703` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1470c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1470d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14711` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14712` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14713` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14714` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14715` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14716` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14717` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14718` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1471b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1471c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1471d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14734` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1473e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1473f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14740` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14741` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14743` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14748` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14749` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1474a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1474d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1474e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14752` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14753` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14754` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14757` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14758` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1475c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1475d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1475e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1475f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14760` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14761` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14762` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14766` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14767` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14768` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14770` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14771` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14775` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14776` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1477a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x147ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14800` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14806` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14807` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1480b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1480c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1480d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1480e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1480f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14815` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14816` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1481a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1481b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14838` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1483d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1486a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1486b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1486f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14901` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14902` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14903` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14904` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14905` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14906` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14907` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14908` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14909` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1490a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1490d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1490e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1490f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14910` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14911` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14912` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14914` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14923` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14951` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14952` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14953` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14954` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14955` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14956` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14957` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14958` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14959` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1495a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14996` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14997` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1499b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1499c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1499d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1499e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149a0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149a1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x149ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a0e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a0f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a32` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a33` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a36` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a37` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a38` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a39` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a3a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a56` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a5f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a63` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a64` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14a65` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ac9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14aca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14acb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ad6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14adb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14adc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14add` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ade` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ae1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14ae2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14aea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14aeb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14af4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14af5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14af9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14afa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14afb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14afc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14afd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14afe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14aff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b03` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b04` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b05` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b1c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b26` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b27` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b28` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b30` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b32` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b35` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b36` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b3a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b3b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b3c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b3f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b47` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b48` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b49` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b58` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b59` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b62` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b8a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b95` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b96` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14b97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bb2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bbc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bc8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bcb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bcc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bcd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bdb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bdc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bdd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bde` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bdf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14be8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bf3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bf4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bf5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bf6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bf7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bfd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14bfe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c02` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c03` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c20` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c25` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x14c57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x158c0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158c1` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158c2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158de` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158df` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158e0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158fc` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x158fd` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1591a` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1591b` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15938` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15939` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15956` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15957` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15974` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15975` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15976` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15992` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15993` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x159b0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x159b1` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x159b2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x159ce` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a28` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a29` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a46` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a47` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a64` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15a82` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15aa0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15abe` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15abf` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15afa` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15afb` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x15cbc` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16220` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1623e` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1625c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1627a` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16298` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x162b6` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x162d4` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x162f2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16310` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1632e` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164b6` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164b7` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164b9` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164ba` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164bc` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x164bd` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16510` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16511` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16513` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16514` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16516` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16517` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1656a` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1656b` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1656d` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1656e` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x165c4` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x165c5` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x165c7` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x165c8` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1661e` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1661f` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16621` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16622` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16678` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16679` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1667b` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1667c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d3` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d5` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d6` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d8` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x166d9` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1672c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1672d` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1672f` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16730` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16786` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16787` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16789` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1678a` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1678c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1678d` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x167e0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x167e1` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x168ee` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x168ef` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x168f1` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x168f2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16948` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16949` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1694b` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1694c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x169a2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x169a3` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x169fc` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x169fd` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16a56` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16a57` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16ab0` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16ab1` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16ab3` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16ab4` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16b64` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16b65` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16b67` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x16b68` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x170aa` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x170ab` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x180d6` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x180d7` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18130` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18131` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1818a` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1818b` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x181e4` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x181e5` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1823e` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1823f` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18298` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18299` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x182f2` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x182f3` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1834c` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x1834d` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x183a6` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x183a7` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18400` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18401` | — | med | auto-shape | string-table (written by COINIT) |
| `GS 0x18782` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18783` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18784` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18785` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18786` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18787` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18788` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18789` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1878f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18790` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18791` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18792` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18793` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18794` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18795` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18796` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18797` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18798` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18799` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1879f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1884f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18850` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18851` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18852` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18853` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18854` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18855` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18856` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18857` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18858` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18859` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1885a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1885b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1889f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x188b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18912` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18913` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18914` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18915` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18916` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18917` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18918` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18919` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1891f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18920` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18921` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18922` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18923` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18926` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18927` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18928` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18929` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1892d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18930` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18931` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18932` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18933` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18934` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18935` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18936` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18937` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ba8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bcd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bcf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18bd6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18c9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cc8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ccb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ccc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ccd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ccf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cfa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cfc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cfd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cfe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18cff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18d98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18eee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18eef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ef0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ef1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ef2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ef3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1901f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19020` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19021` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1907e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1907f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19080` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19081` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19082` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19083` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19084` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19085` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19086` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19146` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19147` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19148` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19149` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1914e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x191b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1920e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1920f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19210` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19211` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19212` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19213` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19214` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19215` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19216` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19217` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19218` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1921f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19220` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19222` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19223` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19226` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19227` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19228` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19229` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1922f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19230` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19231` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1933f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19340` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19341` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19342` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19343` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19344` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19345` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19346` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19347` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19348` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19349` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1934f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19350` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19351` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19352` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19353` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19354` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19355` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19358` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19367` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1936f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19370` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19371` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19372` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19373` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19374` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19376` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19377` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19379` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1937a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1937b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1937c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1937d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19722` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19723` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19724` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19725` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19726` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1972c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1972d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1972e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1972f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19730` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19736` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19737` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19738` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19739` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1973a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1974a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1974b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1974c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1974d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1974e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19754` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19756` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19757` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19758` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1975e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1975f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19760` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19761` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19762` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19768` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19769` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1976a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1976b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1976c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19772` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19773` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19774` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19775` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19776` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1977c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1977d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1977e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1977f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19780` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19786` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19787` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19788` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19789` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1978a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1978b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19790` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19791` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19792` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19793` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19794` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1979a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1979b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1979c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1979d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1979e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ef5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ef6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ef7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ef9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19efa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19f90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19fef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ff1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19ff4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a020` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a021` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a025` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a026` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a050` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a055` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a058` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a087` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a089` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a0ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a27a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a343` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a40b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a40d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a535` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aab4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aab5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aab6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aab7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aab8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aabe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aabf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aac0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aac1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aac2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aac8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aac9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aacb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aacc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aad2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aad3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aad4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aadc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aadd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aade` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aadf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aae0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aae6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aae7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aae8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aae9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aaf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aafa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aafb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aafc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aafd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aafe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ab26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ae9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aea9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aead` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aebb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aebc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aebe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aebf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aec8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aecb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aecd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aece` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aed9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aedc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aedd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aedf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aee9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aeec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b10a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b10b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b10d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b10e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b11a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b11c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b11d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b11f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b218` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b21b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b21c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b21e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b21f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b222` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b227` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b228` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b22a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b22b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b22d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b22e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b344` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b345` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b347` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b348` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b34a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b34b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b34d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b34e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b350` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b351` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b353` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b354` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b35a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b36b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b36c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b36e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b36f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b371` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b372` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b374` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b377` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b383` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b384` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b386` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b387` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b38a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b38c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b38d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b38f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b39e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b39f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bae9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1baf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bafa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bafb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bafc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bafd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bafe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bca4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bca5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bca7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bca8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bca9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bcbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bddb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bddc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bddd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bddf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1befc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1befd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfa9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bfac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c028` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c029` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c02b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c02c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c02e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c02f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c031` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c032` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c033` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c034` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c035` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c037` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c038` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c039` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c03a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c03b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c03d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c03e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c03f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c040` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c041` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c042` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c043` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c044` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c0d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c604` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c605` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c607` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c608` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c60a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c60b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c60d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c60e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c60f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c610` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c611` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c613` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c614` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c615` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c616` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c617` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c619` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c61a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c61c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c61d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c730` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c731` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c733` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c734` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c736` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c737` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c739` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c73a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c73c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c73d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c73f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c85c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c85d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c85f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c860` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c862` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c863` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c865` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c866` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c868` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c86a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c86b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c86c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c86e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c86f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c871` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c988` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c989` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c98b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c98c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c98e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c98f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c991` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c992` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c994` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c995` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c997` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c998` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c999` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c99f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c9a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cab4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cab5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cab7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cab8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1caba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cabb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cabd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cabe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cac9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1caca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbe9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cbf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cd22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ce9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cea8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cead` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ceba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cebc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cebd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cebf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cec9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cecb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cecc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cece` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1cecf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d1ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d202` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d204` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d205` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d207` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d208` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d20f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d210` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d211` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d212` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d213` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d214` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d215` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d216` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d217` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d219` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d21a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d21c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d21d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d21f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d220` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d221` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d222` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d223` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d224` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d225` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d226` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d227` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d228` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d229` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d22b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d22c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d22e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d22f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d23e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d241` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d243` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d246` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d247` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d248` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d24f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d250` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d252` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d253` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d255` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d256` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d257` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d258` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d259` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d25f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d261` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d262` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d263` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d264` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d26f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d279` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d27a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d27c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d27d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d27f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d280` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d282` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d283` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d285` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d286` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dd9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dda0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddcf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dddb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dddc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dded` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ddfa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1de90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dea9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dead` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1debe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1debf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dec9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1decb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1decc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dedc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dedd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dede` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dedf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1dee9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1deea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1e92a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e92b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e92c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e92d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e92e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e92f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e934` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e935` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e936` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e937` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e939` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e93f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e940` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e941` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e942` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e943` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e951` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e954` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e955` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e956` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e957` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e958` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e959` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e95f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e960` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e961` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e962` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e963` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e964` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e965` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e966` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e967` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e968` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e969` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e96f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e970` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e971` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e972` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e973` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e974` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e975` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e976` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e977` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e978` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e979` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e97f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e980` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e982` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e983` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e984` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e985` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e986` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e987` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e988` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e989` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e98a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e98b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e98c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e98e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e98f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e990` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e991` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e992` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e993` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e994` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e995` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e996` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e997` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e998` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e99d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e99e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e99f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e9fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ea9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaa9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eab0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eab1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eab2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eab3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eab4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eabb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eabc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eabd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eac4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eac5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eac6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eac9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eacb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eacc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eace` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eacf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ead9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eada` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eadb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eadc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eadd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eade` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eadf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eae9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eafa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eafb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eafc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eafd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eafe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eaff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eb9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ebff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ec9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eca9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eccb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eccc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eccd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eccf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ece9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eceb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eced` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ecfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ed9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eda3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eda8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eda9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eddf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ede4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ede5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ede9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1edf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ee9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eea2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eea3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eea4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eea5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eead` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eebb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eebc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eebd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eebe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eebf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eec9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eecb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eecc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eecd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eece` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eecf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eed9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eedb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eedc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eedd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eede` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eedf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eee9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eeef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eef0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1eef1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ef9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efa9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1efec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f000` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f001` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f002` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f003` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f004` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f00a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f00b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f00c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f00d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f00e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f014` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f015` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f016` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f017` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f019` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f01a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f01b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f032` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f05f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f060` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f061` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f062` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f063` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f064` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f065` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f066` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f067` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f068` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f069` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f06f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f070` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f071` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f072` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f073` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f074` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f075` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f076` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f077` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f0ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f100` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f102` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f103` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f105` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f106` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f108` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f109` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f10b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f10c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f11a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f11b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f11d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f11e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f120` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f121` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f123` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f124` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f129` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f12a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f12c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f12d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f12f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f130` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f132` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f133` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f135` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f136` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f138` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f139` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f13b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f13c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f13e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f13f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f141` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f142` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f144` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f145` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f147` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f148` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f17a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f17b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f17d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f17e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f180` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f181` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f183` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f184` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f186` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f187` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f189` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f18a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f18c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f18d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f18f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f190` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f192` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f193` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f195` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f196` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f198` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f199` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f19b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f19c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f19e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f19f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f1ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f204` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f205` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f207` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f208` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f209` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f20a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f20b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f20c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f20d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f20e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f210` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f211` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f213` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f214` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f215` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f216` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f217` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f218` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f219` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f21f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f220` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f222` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f223` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f228` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f229` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f22b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f22c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f22d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f22e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f22f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f231` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f232` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f234` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f235` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f237` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f238` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f23a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f23b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f23d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f23e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f240` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f241` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f243` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f244` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f245` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f246` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f247` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f248` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f255` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f256` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f257` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f258` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f259` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f25a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f25b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f25c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f25d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f264` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f265` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f266` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f273` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f274` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f275` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f282` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f283` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f284` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f291` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f292` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f293` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f294` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f295` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f2ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f309` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f30a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f30b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f318` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f319` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f31a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f32d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f32e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f33c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f33d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f34b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f34c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f354` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f355` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f356` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f363` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f364` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f365` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f372` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f373` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f374` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f375` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f376` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f377` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f381` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f382` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f383` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f390` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f391` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f393` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f394` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f396` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f397` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f39f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f3f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f408` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f409` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f40a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f417` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f418` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f419` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f41a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f41b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f45f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f460` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f461` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f462` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f463` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f465` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f466` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f467` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f468` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f469` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f480` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f481` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f482` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f483` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f484` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f485` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f486` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f487` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f488` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f489` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f48f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f490` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f491` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f492` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f493` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f494` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f495` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f496` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f497` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f498` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f499` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f49f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f4e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f519` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f51f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f520` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f521` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f522` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f523` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f524` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f525` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f526` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f527` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f528` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f529` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f52f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f530` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f531` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f532` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f533` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f534` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f535` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f536` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f537` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f538` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f539` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f53f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f540` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f541` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f542` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f543` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f544` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f545` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f546` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f547` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f548` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f549` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f54f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f550` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f551` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f552` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f553` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f554` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f555` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f556` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f557` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f558` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f559` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f55f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f560` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f561` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f562` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f563` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f564` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f565` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f566` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f567` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f568` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f569` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f56f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f570` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f571` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f572` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f573` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f574` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f575` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f576` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f577` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f578` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f579` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f57f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f580` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f581` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f582` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f583` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f584` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f585` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f586` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f587` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f588` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f589` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f58f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f590` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f591` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f592` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f593` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f594` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f595` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f596` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f597` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f598` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f599` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f59a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f59b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f59c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f5ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f600` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f601` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f602` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f603` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f604` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f605` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f606` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f607` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f608` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f609` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f60f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f610` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f611` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f612` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f613` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f614` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f615` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f616` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f617` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f618` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f619` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f61f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f620` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f621` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f622` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f623` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f624` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f625` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f626` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f627` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f628` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f629` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f62f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f630` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f631` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f632` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f633` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f634` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f635` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f636` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f637` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f638` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f639` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f63f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f640` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f641` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f642` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f643` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f644` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f645` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f646` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f647` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f648` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f649` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f64f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f650` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f651` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f652` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f653` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f654` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f655` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f656` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f657` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f658` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f659` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f65f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f660` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f661` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f662` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f663` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f664` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f665` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f666` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f667` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f668` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f669` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f66f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f670` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f671` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f672` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f673` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f674` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f675` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f676` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f677` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f678` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f679` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f67f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f680` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f681` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f682` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f683` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f693` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f694` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f695` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f696` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f697` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f698` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f699` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f69a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f69b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f6ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f700` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f701` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f702` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f703` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f704` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f714` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f715` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f716` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f717` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f718` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f719` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f71f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f720` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f721` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f722` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f732` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f733` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f734` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f735` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f736` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f737` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f738` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f739` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f73f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f740` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f750` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f751` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f752` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f753` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f754` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f755` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f756` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f757` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f758` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f759` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f75a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f75b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f75c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f75d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f75e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f76e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f76f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f770` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f771` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f772` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f773` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f774` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f775` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f776` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f777` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f778` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f779` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f77a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f77b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f77c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f78c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f78d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f78e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f78f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f790` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f791` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f792` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f793` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f794` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f795` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f796` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f797` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f798` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f799` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f79a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f7f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f804` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f805` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f806` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f807` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f808` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f809` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f80f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f810` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f811` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f812` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f813` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f814` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f815` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f822` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f823` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f824` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f825` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f826` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f827` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f828` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f829` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f82f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f830` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f840` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f841` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f842` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f843` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f844` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f845` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f846` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f847` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f848` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f849` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f84a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f84b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f84c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f84d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f84e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f897` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f898` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f899` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f89f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f8ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f900` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f901` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f902` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f903` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f904` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f905` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f906` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f907` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f908` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f909` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f90f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f910` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f911` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f912` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f913` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f914` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f915` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f916` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f917` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f918` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f919` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f91a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f93c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f93d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f93e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f93f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f940` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f941` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f942` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f943` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f944` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f945` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f946` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f947` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f94e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f94f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f950` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f951` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f952` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f953` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f954` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f955` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f956` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f957` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f958` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f959` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f96c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f96d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f96e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f96f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f970` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f971` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f972` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f973` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f974` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f97b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f97c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f97d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f97e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f97f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f980` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f981` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f982` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f983` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f98a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f98b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f98c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1f9f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fa5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fad9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fada` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fadb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fadc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fadd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fade` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fadf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fae9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fafa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fafb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fafc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fafd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fafe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1faff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fb87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbfe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fbff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fc77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1fcb6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcbb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcbc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcbd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcbe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcbf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcc9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fccf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcd9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcda` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcdb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcdc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcdd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcde` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcdf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fce9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcea` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fceb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcec` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fced` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcee` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcef` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcf9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcfa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcfb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcfc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcfd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcfe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fcff` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd00` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd01` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd02` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd03` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd04` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd05` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd06` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd07` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd08` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd09` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd0f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd10` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd11` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd12` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd13` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd14` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd15` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd16` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd17` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd18` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd19` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd1f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd20` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd21` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd22` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd23` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd24` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd25` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd26` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd27` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd28` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd29` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd2f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd30` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd31` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd32` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd33` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd34` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd35` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd36` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd37` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd38` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd56` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd57` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd65` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd66` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd67` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd68` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd69` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd6f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd70` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd71` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd72` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd73` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd74` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd75` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd76` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd77` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd78` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd79` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd7f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd80` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd81` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd82` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd83` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd84` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd85` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd86` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd87` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd88` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd89` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd8f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd90` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fd91` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fda8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdaa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdab` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdad` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdae` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdb9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdba` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdbb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdbc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdbd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdbe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdbf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdc9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdcb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdcc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdce` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdcf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdd8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdda` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fddb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fddd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdde` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fde9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdea` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdec` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fded` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdef` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdf9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdfb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdfc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdfe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fdff` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe01` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe02` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe04` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe05` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe07` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe08` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe0a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe0b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe0d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe0e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe10` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe11` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe13` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe14` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe16` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe17` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe19` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe1a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe1c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe1d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe1f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe20` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe22` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe23` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe25` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe26` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe28` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe29` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe2b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe2c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe2e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe2f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe31` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe32` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe34` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe35` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe37` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe38` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe3a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe3b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe3d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe3e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe40` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe41` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe43` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe44` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe46` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe47` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe48` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe49` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe4f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe50` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe51` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe52` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe53` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe54` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe55` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe56` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe58` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe59` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe5b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe5c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe5e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe5f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe61` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe62` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe64` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe65` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe67` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe68` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe6a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe6b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe6d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe6e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe70` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe71` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe73` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe74` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe76` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe77` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe79` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe7a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe7c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe7d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe7f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe80` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe82` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe83` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe85` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe86` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe88` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe89` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe8b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe8c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe8e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe8f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe91` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe92` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe94` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe95` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe97` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe98` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe9a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe9b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe9d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fe9e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fea9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feaa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feac` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fead` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feaf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feb9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1febb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1febc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1febe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1febf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fec8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feca` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fecb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fecd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fece` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fed9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1feda` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fedb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fedc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1fedd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1ff0e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff0f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff10` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff11` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff12` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff13` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff14` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff15` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff16` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff17` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff18` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff19` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff1f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff20` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff21` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff22` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff23` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff24` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff25` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff26` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff27` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff28` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff29` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff2f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff30` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff31` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff32` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff33` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff34` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff35` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff36` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff37` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff38` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff39` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff3f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff40` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff41` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff42` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff43` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff44` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff45` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff46` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff47` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff48` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff49` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff4f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff50` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff51` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff52` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff53` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff54` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff55` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff56` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff57` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff58` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff59` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff5f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff60` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff61` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff62` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff63` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff64` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff65` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff66` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff67` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff68` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff69` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff6f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff70` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff71` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff72` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff73` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff74` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff75` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff76` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff77` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff78` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff79` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff7f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff80` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff81` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff82` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff83` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff84` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff85` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff86` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff87` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff88` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff89` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff8f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff90` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff91` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff92` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff93` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff94` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff95` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff96` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff97` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff98` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff99` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff9a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff9b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff9c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff9d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x1ff9e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ea` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204eb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ec` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ed` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ee` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ef` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f0` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f1` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f2` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f3` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f4` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f5` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f6` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f7` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f8` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204f9` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204fa` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204fb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204fc` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204fd` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204fe` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x204ff` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20500` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20501` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20502` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20503` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20504` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20505` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20506` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20507` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20508` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20509` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2050a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2050b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2050c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206de` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206df` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e0` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e1` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e2` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e3` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e4` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e5` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e6` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e7` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e8` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206e9` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ea` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206eb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ec` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ed` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ee` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ef` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f0` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f1` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f2` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f3` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f4` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f5` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f6` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f7` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f8` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206f9` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206fa` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206fb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206fc` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206fd` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206fe` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x206ff` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20700` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20701` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20702` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20703` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20704` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20705` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20706` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20707` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20708` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20709` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2070f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20710` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20711` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20712` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20713` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20714` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20715` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20716` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20717` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20718` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20719` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2071f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20720` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20721` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20722` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20723` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20724` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20725` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20726` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20727` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20728` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20729` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2072f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20730` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20731` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20732` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20733` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20734` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20735` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20736` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20737` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20738` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20739` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2073f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20740` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20741` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20742` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20743` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20744` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20745` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20746` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20747` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20748` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20749` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2074f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20750` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20751` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20752` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20753` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20754` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20755` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20756` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20757` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20758` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20759` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2075f` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20760` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20761` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20762` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20763` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20764` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20765` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20766` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20767` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20768` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20769` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2076a` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2076b` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2076c` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2076d` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x2076e` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cba` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cbb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cbc` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cbd` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cbe` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cbf` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc0` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc1` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc2` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc3` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc4` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc5` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc6` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc7` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc8` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cc9` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cca` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20ccb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20ccc` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20ccd` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cce` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20ccf` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd0` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd1` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd2` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd3` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd4` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd5` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd6` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd7` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd8` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cd9` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cda` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cdb` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20cdc` | — | med | auto-shape | string-table (written by DUINIT) |
| `GS 0x20eaa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eab` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eac` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ead` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eae` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eaf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eb8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ebe` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ebf` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec0` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec1` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec2` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec3` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec4` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20ec6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ec7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ec8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ec9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eca` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ecb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ecc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ecd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ece` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ecf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ed9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eda` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20edb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20edc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20edd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ede` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20edf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20ee9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eea` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eeb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eec` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20efa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20efb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20efc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20efd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20efe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20eff` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f00` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f01` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f02` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f03` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f04` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f05` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f06` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f07` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x20f22` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f23` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f24` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f25` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f29` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f2a` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f2b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x20f2e` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f2f` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f30` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f31` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f32` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f33` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f34` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f35` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f36` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f37` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f3a` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x20f91` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f92` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f93` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f94` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f95` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f96` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f97` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f98` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f99` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f9a` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f9b` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20f9c` | — | med | auto-shape | string-table (written by SIINIT) |
| `GS 0x20faf` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fb0` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fb1` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fb9` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fba` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fbb` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc3` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc4` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc5` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc6` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc7` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc8` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fc9` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fca` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x20fcb` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21015` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21016` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21018` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21019` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2101b` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2101c` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21033` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21034` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21036` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21037` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21039` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2103a` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21051` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21052` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21054` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21055` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21057` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21058` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2105a` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2105b` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2105d` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2105e` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21060` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21061` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21063` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21064` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21066` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21067` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x21069` | — | med | auto-shape | string-table (written by ORINIT) |
| `GS 0x2106a` | — | med | auto-shape | string-table (written by ORINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5` | options_stored | high | investigation | 1 once the options are in the shared profile: SYSTEM4 loads it and runs LOADCONFIG when it is set, else INITCONFIG, then sets and stores it (SYSTEM4@0x1b0..0x1c8). Saved, and kept in the shared profile. |
| `GS 0xbbc` | message_font_name | high | investigation | Option 8, 4 ＡＤＶメッセージ (CONFIG1@0x2a48): the message font of the scene pass (SYSTEM4@0x536). INITCONFIG0 sets メイリオ; CHECKCONFIG puts ＭＳ 明朝 back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbbd` | ruby_font_name | high | investigation | Option 8, 3 ＡＤＶルビ (CONFIG1@0x2a32): op 0x2fe's font in the scene pass (SYSTEM4@0x53c). INITCONFIG0 sets ＭＳ ゴシック. Saved, and kept in the shared profile. |
| `GS 0xbbe` | parameter_font_name | high | investigation | Option 8, 1 パラメータ (CONFIG1@0x2a06); CONFIG1's own font (CONFIG1@0x33c9). INITCONFIG0 sets 游ゴシック; CHECKCONFIG puts ＭＳ ゴシック back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbc0` | description_font_name | high | investigation | Option 8, 2 説明文 (CONFIG1@0x2a1c, @0x3b01). INITCONFIG0 sets メイリオ; CHECKCONFIG puts ＭＳ 明朝 back when it is not installed. Saved, and kept in the shared profile. |
| `0x3741` | voice_mute_switches | high | investigation | By voice setting: 1 mutes the setting's voices; every scene sets current_voice_muted from it (SC0000@0x10f3..0x112b). INITCONFIG4 clears it and stores each entry in the shared profile (INITCONFIG4@0x0..0x29). Saved, and kept in the shared profile. |
| `0x3b29` | font_setup_state | high | investigation | INITCONFIG2 and CHECKCONFIG set 0 (INITCONFIG2@0x40, CHECKCONFIG@0x8a); the scene pass sets the message font and 2, and skips that at 2 (SYSTEM4@0x528..0x559); CONFIG1 sets 14 after its own font (CONFIG1@0x34c5..0x34e4); 571 reads in 185 scripts. Saved. |
| `0x4c08` | scene_over_screen | high | investigation | 1 while the scene plays over the walker's screen: ALLMAP, FIELD and TOWN copy the chosen scene's scene_over_screen_flags cell into it (ALLMAP@0x240e, FIELD@0x11cba, TOWN@0x1e85), FIELD and TOWN clear it (FIELD@0x430, TOWN@0x20a); the pass then erases only elements 0x18a88 to 0x30d40 (SYSTEM4@0x3dd..0x3eb). Saved. |
| `0x4c0a` | h_scene_off | high | investigation | Option 1, 10 Ｈシーンの実行, ON while 0; 47 scene scripts test it for 1 ($1$SP0203@0xa56). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe873` | pad_button_map | high | investigation | Twelve pad buttons, which SYSTEM4 maps with op 0x107 (SYSTEM4@0x23a) and CONFIGJOY reads (CONFIGJOY@0xc85); INITCONFIG6 fills them by pad_button_layout. Saved, and kept in the shared profile. |
| `0xe88d` | confirm_save_load | high | investigation | Options 4, 1 and 2 確認メッセージ表示 【データセーブ】, 【データロード】 (bits 0, 1) (SAVE@0xe08). INITCONFIG0 sets 3. Saved, and kept in the shared profile. |
| `0xe88e` | confirm_commands | high | investigation | Options 4, 3 to 6 【タイトルへ戻る】, 【ゲームを終了】, 【その他】, 【出撃セット】 (bits 0, 1, 2, 4) (CONFIG1@0x1c3f..0x1c87; MENU@0x8c3, CONFIG2@0xce0, FELLOWDECK@0xfce). INITCONFIG0 sets 31. Saved, and kept in the shared profile. |
| `0xe88f` | cursor_follow_bits | high | investigation | Options 1, 5 to 7 マウスカーソル自動追尾 (bits 0 to 2, ON while set); ALLMAP and TOWN test bit 1 (ALLMAP@0x4b2, TOWN@0x1242), FIELD bit 2 (FIELD@0x1d43). INITCONFIG0 sets 7. Saved, and kept in the shared profile. |
| `0xe890` | screen_switch_initial_select | high | investigation | Option 1, 4 画面切替時の初期選択, ON while set; 52 reads in 34 scripts (ATELIER@0x75); new-game option 31 sets it (GAMESTART@0x6ee). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe891` | autosave_off | high | investigation | Option 1, 2 オートセーブの実行, ON while 0; ALLMAP autosaves only while 0 (ALLMAP@0x5fa). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe893` | live2d_off | high | investigation | Option 1, 8 Ｌｉｖｅ２Ｄ, ON while 0 (BTL@0x20df, INFOEN@0x2308). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe894` | effect_movie_off | high | investigation | Option 1, 9 エフェクトムービー, ON while 0 (TITLE@0xb0d). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe896` | field_keys_off | high | investigation | Options 13, 7 to 10 Ｃｔｒｌ, Ｓｈｉｆｔ, Ｓｐａｃｅ, Ｔａｂ shortcuts (bits 0 to 3, ON while clear; CONFIG1@0x1f49, @0x26ae..0x26de); FIELD tests bit 2 (FIELD@0x1d01), DRAWCHP bit 3 (DRAWCHP@0xc90), SELACT bit 1 (SELACT@0x593). INITCONFIG5 sets 4. Saved, and kept in the shared profile. |
| `0xe898` | male_voice_off | med | investigation | Option 11, 2, which OPINIT1 does not list: CONFIG1 shows 1 − the cell (CONFIG1@0x1e1a, @0x2505); a scene mutes the line while bit 0 is set and the speaker's sex cell G[0x1398ff] is 1 (SC0140@0x2223..0x2246); 14,508 reads in 127 scripts. INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xe899` | save_comment_kept | high | investigation | Option 1, 3 上書きセーブ時のコメント削除, ON while 0 (SAVE@0xfe2). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xe89a` | animations_off_bits | high | investigation | Options 3, 1 システムエフェクト (bit 16) and 3, 2 to 6 戦闘アニメ to メニューパレットアニメ (bits 0 to 4), ON while clear (CONFIG1@0x1bbc..0x1be9); FIELD tests bits 1 and 16 (FIELD@0x39cd, @0xe80e). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xe89b` | hp_gauge_ticks_off | high | investigation | Option 2, 7 戦闘ＨＰゲージの目盛り表示, ON while bit 0 is clear (BTL@0x3572). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xe89c` | background_voice_off | high | investigation | Option 12, 2 音声, ON while 0; 7328 reads in 146 scripts (SC0000@0x14ad, INIT2@0x922). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xe89d` | background_sound_off | high | investigation | Option 12, 1 効果音, ON while 0; 108 reads in 48 scripts (SP0043@0xe6d). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xe89e` | message_window_colour | high | investigation | Options 9, 3 to 5 色変更 Ｒ, Ｇ, Ｂ: 0xRRGGBB, split and joined by CONFIG1 (CONFIG1@0x27e1..0x2829, @0x2952..0x29ab); CALLBACK_LOAD reloads it after a load (CALLBACK_LOAD@0x122). INITCONFIG2 sets 0x808080. Saved, and kept in the shared profile. |
| `0xe89f` | message_window_off_bits | high | investigation | Options 9, 7 and 8 ウィンドウ枠表示, ウィンドウ影表示 (bits 0, 1, ON while clear, CONFIG1@0x1d86); 1219 reads in 174 scripts (HISTORY@0x1b02). INITCONFIG2 sets 0. Saved, and kept in the shared profile. |
| `0xe8a0` | voice_continues_past_page | high | investigation | Option 11, 1 文章切替時の音声継続 (CONFIG1@0x1e04); 532 reads in 172 scripts (TUMES@0x231). INITCONFIG3 sets 1. Saved, and kept in the shared profile. |
| `0xe8a1` | speaker_colour_bits | high | investigation | Options 6, 6 and 7 (bits 0, 1): the speaker's voice_name_colors cell goes into the effect colour G[0xed05b] (bit 0) and the text colour G[0xed05a] (bit 1) (CHECKCONFIG@0x9e..0xf0). INITCONFIG2 sets 2. Saved, and kept in the shared profile. |
| `0xe8a2` | text_edge_on | high | investigation | Option 6, 5 ＡＤＶ文字効果／縁表示: set, render mode 3 and offset 1; clear, mode 1 and offset 0 (CHECKCONFIG@0xf5..0x10e). INITCONFIG2 sets 1. Saved, and kept in the shared profile. |
| `0xe8a3` | message_window_alpha | high | investigation | Option 9, 1 透明度 【通常】 (CONFIG1@0x27b5, @0x2919); 181 reads in 176 scripts. INITCONFIG2 sets 180. Saved, and kept in the shared profile. |
| `0xe8a4` | message_window_alpha_cg | high | investigation | Option 9, 2 透明度 【ＣＧ表示時】 (CONFIG1@0x27cb, @0x2932); scenes copy it into G[0xed05c] ($1$SC0200@0xb700). INITCONFIG2 sets 180. Saved, and kept in the shared profile. |
| `0xe8a5` | novel_background_alpha | high | investigation | Option 9, 6 透明度 【ノベルモード時】 (CONFIG1@0x2846, @0x29bf). INITCONFIG2 sets 128. Saved, and kept in the shared profile. |
| `0xe8a6` | speaker_full_name_option | med | investigation | Bit 0: the plate shows speaker_full_names for name form 0 (SC0000@0x270dc..0x27106). Which option page sets it is not decoded here. Saved. |
| `0xe8a7` | drag_to_move | high | investigation | Option 13, 6 ドラッグ＆ドロップでキャラ移動 (bit 0, ON while set) (FIELD@0x347c). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xe8a9` | pad_mode_bits | high | investigation | Options 13, 3 ＸＩｎｐｕｔ使用 (bit 0, ON while set), 13, 4 ＤｉｒｅｃｔＩｎｐｕｔ使用 (bit 1, ON while clear), 13, 5 マルチ入力対応 (bit 4, ON while set) (CONFIG1@0x1ecc..0x1f0f); SYSTEM4 passes it to op 0x30c (SYSTEM4@0x276). INITCONFIG5 sets 3. Saved, and kept in the shared profile. |
| `0xe8aa` | pad_button_layout | high | investigation | The pad's button layout, 0 to 2: INITCONFIG6 copies its inline list into pad_button_map (INITCONFIG6@0x0..0x3a); CONFIGJOY steps it modulo 3 (CONFIGJOY@0xe7d). INITCONFIG sets 1. Saved, and kept in the shared profile. |
| `0xe8ab` | voice_volumes | high | investigation | By voice setting: the volume its voices play at (SC0000@0x1181..0x118f; INIT2@0x91f..0xa1a for a voice pending after a load). INIT2 fills an entry the shared profile left negative from voice_setting_default_volumes (INIT2@0x2e5..0x329), INITCONFIG4 resets all to them (INITCONFIG4@0x2c..0x65). Saved, and kept in the shared profile. |
| `0xec93` | voice_name_colors | high | investigation | By voice setting: the colour of the speaker's name (SC0000@0x2707d..0x270c6). INIT2 fills an entry the shared profile left negative from voice_setting_name_colors (INIT2@0x29e..0x2e2), INITCONFIG4 resets all to them (INITCONFIG4@0x68..0xa1). Saved, and kept in the shared profile. |
| `0xf07c` | labyrinth_switches_off | high | investigation | Options 2, 1 to 6 (拠点制圧時の待機・帰還表示 to 占有勢力色表示), ON while bit item − 1 is clear (CONFIG1@0x1b77); FIELD and DRAWMAP test bit 5 (FIELD@0x1d59, DRAWMAP@0xa). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xe402d` | town_started | high | investigation | TOWN: 0 until the first entry, when TOWN sets it, clears field_active and walks start_chain_script_ids (TOWN@0x11f..0x174). Saved. |
| `0xecfbf` | shop_voice_off | high | investigation | Option 11, 3 店員ボイス, ON while 0 (CONFIG1@0x1e32, @0x2520); ATELIER, AUGURATE and SHOP play the keeper's voice only while 0 (SHOP@0x12d). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xecfda` | extras_room_active | high | investigation | ROOM sets 1 (ROOM@0x0) and no script clears it: no seen flag while set (SYSTEM4@0x6d4); a scene registers some buttons only outside the room (SC0000@0x11b..0x146); 1975 reads in 176 scripts. Not saved. |
| `0x1398fd` | current_voice_muted | high | investigation | Set for the scene line when the setting's voice_mute_switches entry is 1, or when G[0x4c09] is 1, the speaker is male and G[0xe898] bit 0 is set; the line's voice is then muted (SC0000@0x10f3..0x1179). Not saved. |
| `0x13aca2` | tutorial_page_flags | med | investigation | TUTORIAL clears it per page and walks tumes_chain_script_ids until a layer sets it (TUTORIAL@0x50f..0x557): bit 0 a page drawn, bit 1 set on 25 pages, likely each tutorial's last (TUTORIAL@0x4ad). Not saved. |
| `0x64af09` | scene_run_mode | high | investigation | 0 normally; TITLE sets 1 for its debug runner (TITLE@0xa3a) and −1 (TITLE@0xa65), HMODE −1 for a replay (HMODE@0xd7c) and 0 before the call (HMODE@0xf40). While set the pass keeps current_scene_script_id and sets no seen flag (SYSTEM4@0x383, @0x6aa); at 1 a scene script runs its own copy of the pass (SC0000@0xa51..0xa63). Not saved. |
| `0x64af0a` | debug_battle_active | high | investigation | TITLE sets 1 or 2 around its debug battles (TITLE@0xaae..0xad4); no seen flag while set (SYSTEM4@0x6c6). Not saved. |
| `0x64af0b` | debug_world_active | high | investigation | DEBUGWORLD, DEBUGFIELD and DEBUGFIELD2 set 1 (DEBUGWORLD@0x14): no seen flag (SYSTEM4@0x6b8), no SCJUMP walk in ALLMAP (ALLMAP@0xbc..0xca), every book entry and objective open (INFO@0x254, INFOFA@0x8c0). Not saved. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3b47` | — | med | auto-shape | record-table[stride 3] |
| `0x3c10` | — | med | auto-shape | record-table[stride 100] |
| `0x43e0` | — | med | auto-shape | record-table[stride 100] |
| `0xf081` | — | low | auto-shape | index/counter? |
| `0x10804` | — | med | auto-shape | record-table[stride 32] |
| `0x50fad` | — | med | auto-shape | record-table[stride 20] |
| `0x5177e` | — | low | auto-shape | index/counter? |
| `0x5280f` | — | med | auto-shape | record-table[stride 32] |
| `0x52c0f` | — | med | auto-shape | record-table[stride 32] |
| `0x5300f` | — | med | auto-shape | record-table[stride 32] |
| `0x545db` | — | med | auto-shape | record-table[stride 32] |
| `0x549db` | — | med | auto-shape | record-table[stride 32] |
| `0x54ddb` | — | med | auto-shape | record-table[stride 32] |
| `0x551db` | — | med | auto-shape | record-table[stride 32] |
| `0x555db` | — | med | auto-shape | record-table[stride 32] |
| `0x559de` | — | med | auto-shape | record-table[stride 32] |
| `0x569f7` | — | med | auto-shape | record-table[stride 32] |
| `0x5aaa6` | — | med | auto-shape | current-entity-index? |
| `0x5aaa7` | — | med | auto-shape | record-table[stride 24] |
| `0x5abaf` | — | low | auto-shape | index/counter? |
| `0x5abb0` | — | low | auto-shape | index/counter? |
| `0x5ba89` | — | med | auto-shape | record-table[stride 8] |
| `0x5c259` | — | med | auto-shape | record-table[stride 12] |
| `0x5c709` | — | med | auto-shape | record-table[stride 3] |
| `0x5d0cd` | — | med | auto-shape | record-table[stride 1000] |
| `0x75a29` | — | med | auto-shape | record-table[stride 30] |
| `0x765e1` | — | med | auto-shape | record-table[stride 30] |
| `0x77199` | — | med | auto-shape | record-table[stride 30] |
| `0x77fa9` | — | med | auto-shape | record-table[stride 50] |
| `0x79331` | — | med | auto-shape | record-table[stride 50] |
| `0x7a6b9` | — | med | auto-shape | record-table[stride 10] |
| `0x7aaa1` | — | med | auto-shape | record-table[stride 10] |
| `0x7aeed` | — | med | auto-shape | record-table[stride 5] |
| `0x7b20e` | — | low | auto-shape | index/counter? |
| `0x8185c` | — | med | auto-shape | record-table[stride 3] |
| `0xe4054` | — | low | auto-shape | index/counter? |
| `0xe9a37` | — | med | auto-shape | record-table[stride 3] |
| `0xecfea` | — | low | auto-shape | index/counter? |
| `0xecffa` | — | low | auto-shape | index/counter? |
| `0xeff43` | — | low | auto-shape | index/counter? |
| `0xeff44` | — | low | auto-shape | index/counter? |
| `0x17e756` | — | med | auto-shape | record-table[stride 50] |
| `0x2a0731` | — | med | auto-shape | record-table[stride 5] |
| `0x2a7c61` | — | med | auto-shape | record-table[stride 10] |
| `0x2aa43a` | — | med | auto-shape | record-table[stride 3] |
| `0x2aa692` | — | med | auto-shape | record-table[stride 3] |
| `0x2adf9c` | — | med | auto-shape | record-table[stride 10] |
| `0x2ae76c` | — | med | auto-shape | record-table[stride 10] |
| `0x2b02c6` | — | med | auto-shape | record-table[stride 2] |
| `0x2b0a96` | — | med | auto-shape | record-table[stride 2] |
| `0x3b1a55` | — | low | auto-shape | index/counter? |
| `0x3b1a9d` | — | med | auto-shape | current-entity-index? |
| `0x3b1eec` | — | med | auto-shape | current-entity-index? |
| `0x3b24de` | — | med | auto-shape | current-entity-index? |
| `0x3b250f` | — | low | auto-shape | index/counter? |
| `0x49bbab` | — | med | auto-shape | record-table[stride 4] |
| `0x4a02f7` | — | med | auto-shape | current-entity-index? |
| `0x4a817b` | — | med | auto-shape | current-entity-index? |
| `0x4a817c` | — | low | auto-shape | index/counter? |
| `0x4a8186` | — | med | auto-shape | record-table[stride 300] |
| `0x4a83de` | — | med | auto-shape | record-table[stride 300] |
| `0x4a8893` | — | low | auto-shape | index/counter? |
| `0x4a889b` | — | med | auto-shape | current-entity-index? |
| `0x4abbc6` | — | med | auto-shape | record-table[stride 3] |
| `0x4afec4` | — | med | auto-shape | current-entity-index? |
| `0x4afec5` | — | med | auto-shape | current-entity-index? |
| `0x637cb4` | — | med | auto-shape | current-entity-index? |
| `0x63d36f` | — | med | auto-shape | record-table[stride 100] |
| `0x63d515` | — | med | auto-shape | record-table[stride 5000] |
