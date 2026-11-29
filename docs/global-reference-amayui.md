<!-- DO NOT EDIT -- generated from vm-map/globals-amayui.toml by tools/globals_build.py --build -->
# Global Variable Reference — amayui (generated)

8887 globals (793 curated, 8094 auto shape-inferred). Source of truth: `vm-map/globals-amayui.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[10000]

Built by: `boot`.

SCINIT scenes keyed by scene number, 0 to 6876 (741 base; 31, 6, 70, 14 and 22 from $1$ to $5$SCINIT): SCJUMP's rules choose or queue one, SYSTEM4 plays its script. The played and seen cells are saved (scene_seen_flags also in the shared profile); the table itself is not.

| field | global | address | type |
|---|---|---|---|
| script | scene_script_ids | `0xf8fa9` | `int[10000]` |
| offer_context | scene_offer_contexts | `0xfb6b9` | `int[10000]` |
| over_screen | scene_over_screen_flags | `0x1004d9` | `int[10000]` |
| marks | scene_marks | `0x102be9` | `int[10000][2]` |
| played | scene_played_flags | `0x13d7` | `int[10000]` |
| seen | scene_seen_flags | `0xa44ca` | `int[10000]` |

### room_guide[10]

Built by: `boot`.

EUINIT guides of the extras room keyed by guide id, 1 to 3 (base, $1$, $3$): a character, a chance, a picture and five voices. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | room_guide_character_ids | `0x122795` | `int[10]` | |
| weight | room_guide_weights | `0x12279f` | `int[10]` | |
| picture | room_guide_pictures | `0x1227a9` | `int[10]` | pictures |
| voices | room_guide_voices | `0x1227b3` | `int[10][5]` | |

### cg_gallery_entry[3000]

Built by: `boot`.

CGINIT gallery entries keyed by entry id, 1 to 1270 (1139 to 1270 from $1$, $3$, $4$ and $5$CGINIT): a CG, its thumbnail and save picture, its tab, page and place, CGVIEWER's offsets and an alternative unlock; SETMEMOIR files the unlocked ones in cg_gallery_grid. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | cg_gallery_pictures | `0x107a0c` | `int[3000][3]` | pictures |
| tab | cg_gallery_tabs | `0x109d34` | `int[3000]` | |
| page | cg_gallery_pages | `0x10a8ec` | `int[3000]` | |
| slot | cg_gallery_slots | `0x10b4a4` | `int[3000]` | |
| view_offset_x | cg_view_offset_x | `0x10c05c` | `int[3000]` | |
| view_offset_y | cg_view_offset_y | `0x10cc14` | `int[3000]` | |
| alt_unlock | cg_gallery_alt_unlocks | `0x10d7cc` | `int[3000]` | pictures |

### replay[320]

Built by: `boot`.

SPINIT scene replays keyed by 8 x page + slot (40 pages of 8; 29 set, pages 0 to 2 and 30 base, 22 to 24 from $3$ to $5$SPINIT): a replay script or a movie. replay_seen_flags is built by SETMEMOIR. Not saved.

| field | global | address | type |
|---|---|---|---|
| entry | replay_entries | `0x122271` | `int[320]` |
| kind | replay_kinds | `0x1223b1` | `int[320]` |
| seen | replay_seen_flags | `0x12251c` | `int[320]` |

### music[100]

Built by: `boot`.

MUINIT music room tracks keyed by track id, 1 to 36: the resource that unlocks it, the BGM it plays, its title. Not saved.

| field | global | address | type |
|---|---|---|---|
| unlock | music_unlock_resources | `0x12265c` | `int[100]` |
| bgm | music_bgm_numbers | `0x1226c0` | `int[100]` |
| title | music_titles | `GS 0x3628` | `string[100]` |

### option_item[4000]

Built by: `boot`.

OPINIT1 options screen items keyed by 100 x page + item (40 pages of 100; 63 set, pages 1 to 4, 6 to 13 and 31): the tab it shows on, its order, name and two help lines. The control and the slider's range are keyed 200 x page + item, in option_control. Which cell an item changes is CONFIG1's code, not the table's. Not saved.

| field | global | address | type |
|---|---|---|---|
| tab | option_item_tabs | `0x127220` | `int[4000]` |
| sort_code | option_item_sort_codes | `0x1281c0` | `int[4000]` |
| name | option_item_names | `GS 0x4a14` | `string[4000]` |
| descriptions | option_item_descriptions | `GS 0x59b4` | `string[4000][2]` |

### option_control[8000]

Built by: `boot`.

OPINIT1's controls keyed by 200 x page + item (an option_item's page and item): the control kind, the slider's picture row, lowest and highest value and step. Not saved.

| field | global | address | type |
|---|---|---|---|
| control | option_item_controls | `0x129160` | `int[8000]` |
| gauge_style | option_item_gauge_styles | `0x12b0a0` | `int[8000]` |
| minimum | option_item_minimums | `0x12cfe0` | `int[8000]` |
| maximum | option_item_maximums | `0x12ef20` | `int[8000]` |
| step | option_item_steps | `0x130e60` | `int[8000]` |

### option_page[40]

Built by: `boot`.

OPINIT2 options screen pages keyed by page, 1 to 4 and 6 to 13: the order CONFIG1 sorts the pages in. Not saved.

| field | global | address | type |
|---|---|---|---|
| order | option_page_orders | `0x132da0` | `int[40]` |

### new_game_option[30]

Built by: `boot`.

GSINIT new-game options keyed by option id (1, 11, 12, 21 to 23): the kind, the help script, the name. The settings chosen are saved in new_game_difficulty, new_game_carry_over_bits and new_game_switch_bits; the table is not.

| field | global | address | type |
|---|---|---|---|
| kind | new_game_option_kinds | `0x132dca` | `int[30]` |
| help_script | new_game_option_help_scripts | `0x132de8` | `int[30]` |
| name | new_game_option_names | `GS 0x78f4` | `string[30]` |

### glossary_entry[1000]

Built by: `boot`.

VIINIT glossary entries (INFOVO, tab 0 of INFO's book) keyed by entry id, 1 to 31 without 20: the title with its category, a picture, ten lines and the scene-seen conditions of each line. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | glossary_sort_keys | `0x132e07` | `int[1000]` | |
| line_conditions | glossary_line_conditions | `0x1331ef` | `int[1000][60]` | |
| picture | glossary_pictures | `0x141c4f` | `int[1000]` | pictures |
| title | glossary_titles | `GS 0x7912` | `string[1000]` | |
| lines | glossary_lines | `GS 0x7cfa` | `string[1000][10]` | |

### character_profile[1000]

Built by: `boot`.

CIINIT profiles (INFOCH, tab 1 of INFO's book) keyed by profile id, 1 to 35 (32 to 35 from $1$, $3$ and $5$CIINIT): the name, two labels, a picture, up to six lines with their conditions and the character that opens the profile. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | profile_sort_keys | `0x142038` | `int[1000]` | |
| line_characters | profile_line_characters | `0x142420` | `int[1000][7]` | |
| line_conditions | profile_line_conditions | `0x143f78` | `int[1000][21]` | |
| picture | profile_pictures | `0x149180` | `int[1000]` | pictures |
| name | profile_names | `GS 0xa40a` | `string[1000]` | |
| lines | profile_lines | `GS 0xa7f2` | `string[1000][7]` | |
| labels | profile_labels | `GS 0xc34a` | `string[1000][2]` | |

### battle_info[1000]

Built by: `boot`.

BIINIT information topics (INFOBA, tab 7 of INFO's book) keyed by topic id, 1 to 127: the order, the name with its category, a picture and up to ten lines. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | battle_info_sort_keys | `0x149569` | `int[1000]` | |
| picture | battle_info_pictures | `0x149951` | `int[1000]` | pictures |
| name | battle_info_names | `GS 0xcb1a` | `string[1000]` | |
| lines | battle_info_lines | `GS 0xcf02` | `string[1000][10]` | |

### objective[1000]

Built by: `boot`.

FAINIT objectives (INFOFA) keyed by objective id, 1 to 242 (171 to 242 from $1$, $3$, $4$ and $5$FAINIT): the name, the order and the played flags that open it (bit 0), complete it (bit 2) and set bit 1. Not saved; SETFATE works the saved objective_states out from them at every scene pass.

| field | global | address | type |
|---|---|---|---|
| sort_key | objective_sort_keys | `0x1227e6` | `int[1000]` |
| required_flags | objective_required_flags | `0x122bce` | `int[1000][3]` |
| forbidding_flags | objective_forbidding_flags | `0x123786` | `int[1000][3]` |
| bit2_required_flags | objective_bit2_required_flags | `0x12433e` | `int[1000][3]` |
| bit2_forbidding_flags | objective_bit2_forbidding_flags | `0x124ef6` | `int[1000][3]` |
| bit1_required_flags | objective_bit1_required_flags | `0x125aae` | `int[1000][3]` |
| bit1_forbidding_flags | objective_bit1_forbidding_flags | `0x126666` | `int[1000][3]` |
| name | objective_names | `GS 0x368c` | `string[1000]` |
| state | objective_states | `0xdef7c` | `int[1000]` |
| read | objective_read_flags | `0xe68b2` | `int[1000]` |

### unit[1000]

Built by: `boot`.

EBINIT units keyed by unit id, 1..998 (284 base; $1$ 15, $2$ 18, $3$ 49, $4$ 10, $5$ 19): the name and title, sort key, bestiary listing, race, sex, element, resistances, equipment, skills, cost, levels, stats with their growth and caps, rewards and drops, pictures, Live2D files, voices and routines (docs/amayui-data-tables.md, People: EBINIT). Not saved; INIT2 rebuilds it at every boot and load. UNITECH copies a character's cost, start level, stats, caps, resistances, skills and title into saved per-character state on its first join, and SETEN copies a battle slot's from it each time it builds one, so a patch reaches characters who join later and every new slot.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x17ab6` | `string[1000]` | |
| title | unit_titles | `GS 0x17e9e` | `string[1000]` | |
| sort_key | unit_sort_keys | `0x5298e4` | `int[1000]` | |
| bestiary_listed | unit_bestiary_listed | `0x529ccc` | `int[1000]` | |
| race | unit_races | `0x52a0b4` | `int[1000]` | `race` |
| sex | unit_sexes | `0x52a49c` | `int[1000]` | |
| boss_class | unit_boss_classes | `0x52a884` | `int[1000]` | |
| element | unit_elements | `0x52b054` | `int[1000]` | `element` |
| resistances | unit_resistances | `0x52b43c` | `int[1000][8]` | |
| default_attack_item | unit_default_attack_items | `0x52d37c` | `int[1000]` | `item` |
| exclusive_slot_mask (formerly arm_state_bits) | unit_exclusive_slot_masks | `0x52d764` | `int[1000]` | |
| equippable_mask | unit_equippable_masks | `0x52db4c` | `int[1000]` | |
| initial_equipment | unit_initial_equipment | `0x52df34` | `int[1000][5]` | `item` |
| skills | unit_skills | `0x52f2bc` | `int[1000][8]` | `skill` |
| party_cost | unit_party_costs | `0x5319cc` | `int[1000]` | |
| start_level | unit_start_levels | `0x531db4` | `int[1000]` | |
| level_cap | unit_level_caps | `0x53219c` | `int[1000]` | |
| auto_level_divisor | unit_auto_level_divisors | `0x532584` | `int[1000]` | |
| exp_level_limit | unit_exp_level_limits | `0x53296c` | `int[1000]` | |
| base_stats | unit_base_stats | `0x532d54` | `int[1000][13]` | |
| stat_growth | unit_stat_growth | `0x53601c` | `int[1000][13]` | |
| stat_caps | unit_stat_caps | `0x5392e4` | `int[1000][13]` | |
| exp_reward | unit_exp_rewards | `0x53c5ac` | `int[1000]` | |
| drop_items | unit_drop_items | `0x53cd7c` | `int[1000][5]` | `item` |
| drop_chances | unit_drop_chances | `0x53e104` | `int[1000][5]` | |
| drop_excluding_flags | unit_drop_excluding_flags | `0x542f24` | `int[1000][5]` | |
| wide_picture | unit_wide_picture_flags | `0x5442ac` | `int[1000]` | |
| dependent_kind | unit_dependent_kinds | `0x544694` | `int[1000]` | |
| dependent_owner | unit_dependent_owners | `0x544a7c` | `int[1000]` | `unit` |
| sortie_link | unit_sortie_links | `0x544e64` | `int[1000]` | `unit` |
| character | unit_character_ids | `0x52ac6c` | `int[1000]` | |
| field_object_type | unit_field_object_types | `0x54524c` | `int[1000]` | `object_type` |
| cut_in_column | unit_cut_in_columns | `0x545634` | `int[1000]` | |
| move_routine | unit_move_routines | `0x545a1c` | `int[1000]` | |
| battle_routine | unit_battle_routines | `0x545e04` | `int[1000]` | |
| rank | unit_ranks | `0x5461ec` | `int[1000]` | |
| sound | unit_sounds | `0x519afc` | `int[1000]` | |
| voices | unit_voices | `0x519ee4` | `int[1000][40]` | |
| pictures | unit_pictures | `0x523b24` | `int[1000][17]` | pictures |
| ct_picture | unit_ct_pictures | `0x14a509` | `int[1000]` | pictures |
| live2d_models | unit_live2d_models | `0x527d8c` | `int[1000][3]` | |
| live2d_motions | unit_live2d_motions | `0x528944` | `int[1000][3]` | |

### speaker[1000]

Built by: `boot`.

CNINIT speakers keyed by speaker id, which is a unit id (1..985; 73 base, $1$ 21, 22, 129, $2$ 97, $3$ 25, 95, 96, 131, $4$ 94, $5$ 26, 93, 985): the full name, the name forms the name plate shows, the voice character and the history pictures (docs/amayui-data-tables.md, People: CNINIT). Not saved; every scene reads it for each line, so a patch reaches old saves.

| field | global | address | type | refers to |
|---|---|---|---|---|
| full_name | speaker_full_names | `GS 0xf612` | `string[1000]` | |
| name_forms | speaker_name_forms | `GS 0xf9fa` | `string[1000][6]` | |
| voice_character | speaker_voice_characters | `0x14acdc` | `int[1000]` | |
| history_pictures | speaker_history_pictures | `0x149d39` | `int[1000][2]` | pictures |

### voice_setting[1000]

Built by: `boot`.

CVINIT voice settings keyed by setting id, 0 ナレーション … 29 ($1$ adds 26 and 27, $3$ 28, $5$ 29): the 設定 voice page's rows, their order, labels, sample voices and pictures, the speaker whose name shows them, and the default name colour (docs/amayui-data-tables.md, People: CVINIT). Not saved; INITCONFIG4 copies the colours into voice_name_colors, kept in the shared profile, and INIT2 fills a -1 there again, so a patched colour reaches a profile only where its colour is -1 or reset. voice_settings_by_character, which CVINIT writes too, is keyed by voice character, not by setting, and is not a field.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name_color | voice_setting_name_colors | `0x14a8f1` | `int[1000]` | |
| speaker | voice_setting_speakers | `0x14b4ac` | `int[1000]` | `speaker` |
| sort_key | voice_setting_sort_keys | `0x14b894` | `int[1000]` | |
| sample_voice | voice_setting_sample_voices | `0x14bc7c` | `int[1000]` | |
| pictures | voice_setting_pictures | `0x14c064` | `int[1000][2]` | pictures |
| labels | voice_setting_labels | `GS 0x1116a` | `string[1000][3]` | |
| description | voice_setting_descriptions | `GS 0x11d22` | `string[1000]` | |

### degree[100]

Built by: `boot`.

DGINIT degrees of the 女神 (フィア) keyed by degree id, 1..16; no layer adds one: the name, the points each needs, the story flag it sets, the class change column it unlocks and its cost limit (docs/amayui-data-tables.md, People: DGINIT). Not saved; CALCDR and CHECKDEGREE read it whenever they run, so a patch reaches old saves, but a degree's story flag and class change bit stay set once given.

| field | global | address | type |
|---|---|---|---|
| name | degree_names | `GS 0x1e52a` | `string[100]` |
| threshold | degree_thresholds | `0x6daf72` | `int[100]` |
| story_flag | degree_story_flags | `0x6daf0e` | `int[100]` |
| class_change_column | degree_class_change_columns | `0x6daeaa` | `int[100]` |
| cost_limit | degree_cost_limits | `0x6dae46` | `int[100]` |

### class_change[1]

Built by: `class_change`.

What a title change gives, as CALCCC adds it up for current_character_id (docs/amayui-data-tables.md, People: CCINIT): it zeroes the block, runs every slot of ccinit_chain_script_ids (CCINIT, then each append's $n$CCINIT) and applies the block to the character when a rule fired. A rule fires once (bit 0 of character_class_change_state[character][column]) when the character's level reaches its level, or, for an event rule, once bit 1 is set (CHECKDEGREE for フィア's degrees); it takes the title when its level beats the level so far, an event's counting as -1. No data file edits it: it is the sum of the rules that fire, rebuilt on every call. The rules themselves are CCINIT's code, which an OMS patch changes.

| field | global | address | type | refers to |
|---|---|---|---|---|
| title | class_change_title_out | `GS 0x18e3e` | `string` | |
| title_level | class_change_title_level | `0x5465d4` | `int` | |
| party_cost_delta | class_change_party_cost_delta | `0x5465d5` | `int` | |
| resistance_deltas | class_change_resistance_deltas | `0x5465d6` | `int[8]` | |
| stat_deltas | class_change_stat_deltas | `0x5465de` | `int[13]` | |
| stat_cap_deltas | class_change_stat_cap_deltas | `0x5465eb` | `int[13]` | |
| skill_slot_replacements | class_change_skill_slot_replacements | `0x5465f8` | `int[8]` | `skill` |
| skill_learn_flags | class_change_skill_learn_flags | `0x546600` | `int[1000]` | |

### item[4000]

Built by: `boot`.

ITINIT items keyed by item id, 1 to 3185 (732 base; 30, 24, 112, 14 and 11 from $1$..$5$ITINIT): name, texts, category, rank, ranges, element, affinity changes, wearers, conditions, granted skill, stats, recovery, battle animation, prices, refining stones, defence unit. Not saved; item_stock and item_known_flags (saved) hold what the player has.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x18e40` | `string[4000]` | |
| short_line | item_short_lines | `GS 0x19de0` | `string[4000]` | |
| book_text | item_book_texts | `GS 0x1ad80` | `string[4000][2]` | |
| sort_key | item_sort_keys | `0x558745` | `int[4000]` | |
| rank | item_ranks | `0x5596e5` | `int[4000]` | |
| category | item_categories | `0x55a685` | `int[4000]` | `item_category` |
| book | item_book_flags | `0x55b625` | `int[4000]` | |
| not_carried | item_not_carried_flags | `0x55c5c5` | `int[4000]` | |
| least_range | item_least_ranges | `0x55d565` | `int[4000]` | |
| greatest_range | item_greatest_ranges | `0x55e505` | `int[4000]` | |
| element | item_elements | `0x55f4a5` | `int[4000]` | `element` |
| affinity_changes | item_affinity_changes | `0x5613e5` | `int[4000][8]` | |
| wearers | item_wearers | `0x5690e5` | `int[4000][5]` | `unit` |
| race_mask | item_race_masks | `0x56df05` | `int[4000]` | |
| outfit_mask | item_outfit_masks | `0x56eea5` | `int[4000]` | |
| cursed | item_cursed_flags | `0x56fe45` | `int[4000]` | |
| attack_conditions | item_attack_conditions | `0x570de5` | `int[4000][30]` | |
| worn_conditions | item_worn_conditions | `0x58e2a5` | `int[4000][30]` | |
| skill | item_skills | `0x5ab765` | `int[4000]` | `skill` |
| stats | item_stats | `0x5ac705` | `int[4000][13]` | |
| extra_bonus | item_extra_bonuses | `0x5b9225` | `int[4000]` | |
| recovery | item_recoveries | `0x5ba1c5` | `int[4000][3]` | |
| battle_animation | item_battle_animations | `0x5be045` | `int[4000]` | `battle_animation` |
| prices | item_prices | `0x5befe5` | `int[4000][3]` | |
| refining_stones | item_refining_stones | `0x5c2e65` | `int[4000][6]` | |
| defence_unit | item_defence_units | `0x5c8c25` | `int[4000]` | `unit` |
| stock | item_stock | `0x8cebb` | `int[4000]` | |
| obtained | item_known_flags | `0x8de5b` | `int[4000]` | |

### item_category[27]

Built by: `boot`.

AFINIT's item categories 0..26 (基本 to 投擲): name, icon frame, equipment slots. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | item_category_names | `GS 0x1f556` | `string[27]` |
| icon | item_category_icons | `0x6f23c3` | `int[27]` |
| slot_mask | item_category_slot_masks | `0x6f23eb` | `int[27]` |

### skill[1000]

Built by: `boot`.

SKINIT skills keyed by skill id, 1 to 803 (388 base; 13, 2, 22, 14 and 11 from $1$..$5$SKINIT): name, texts, category, ranges, area, conditions, stats, recovery, cost, bundled skills, battle animation. Not saved; skill_known_flags and each unit's skill cells are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | skill_names | `GS 0x1d4f4` | `string[1000]` | |
| short_line | skill_short_lines | `GS 0x1d8dc` | `string[1000]` | |
| book_text | skill_book_texts | `GS 0x1dcc4` | `string[1000][2]` | |
| sort_key | skill_sort_keys | `0x6c65a2` | `int[1000]` | |
| rank_one | skill_rank_one_ids | `0x6c698a` | `int[1000]` | `skill` |
| capture_family | skill_capture_families | `0x6c6d72` | `int[1000]` | `skill` |
| category | skill_categories | `0x6c715a` | `int[1000]` | `skill_category` |
| transfer_target | skill_transfer_targets | `0x6c7542` | `int[1000]` | |
| book | skill_book_flags | `0x6c792a` | `int[1000]` | |
| set_on_learn | skill_set_on_learn_flags | `0x6c7d12` | `int[1000]` | |
| cost | skill_costs | `0x6c80fa` | `int[1000]` | |
| bundled_skills | skill_bundled_skills | `0x6c84e2` | `int[1000][5]` | `skill` |
| least_range | skill_least_ranges | `0x6c986a` | `int[1000]` | |
| greatest_range | skill_greatest_ranges | `0x6c9c52` | `int[1000]` | |
| area_target | skill_area_targets | `0x6ca422` | `int[1000]` | |
| area_shape | skill_area_shapes | `0x6ca80a` | `int[1000]` | |
| area_size | skill_area_sizes | `0x6cabf2` | `int[1000]` | |
| conditions | skill_conditions | `0x6cb7aa` | `int[1000][30]` | |
| stats | skill_stats | `0x6d2cda` | `int[1000][13]` | |
| extra_bonus | skill_extra_bonuses | `0x6d5fa2` | `int[1000]` | |
| recovery | skill_recoveries | `0x6d638a` | `int[1000][3]` | |
| exp_reward (formerly duration) | skill_exp_rewards | `0x6d6f42` | `int[1000]` | |
| chance | skill_chances | `0x6d732a` | `int[1000]` | |
| battle_animation | skill_battle_animations | `0x6d7712` | `int[1000]` | `battle_animation` |
| capture | skill_capture_flags | `0x6d926a` | `int[1000]` | |
| area_picture | skill_area_pictures | `0x6d9a3a` | `int[1000]` | |
| learned | skill_known_flags | `0xa6fc2` | `int[1000]` | |

### skill_category[14]

Built by: `boot`.

AFINIT's skill categories 1..13 (移動 to 常時): name and icon frame. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | skill_category_names | `GS 0x1f57e` | `string[14]` |
| icon | skill_category_icons | `0x6f243b` | `int[14]` |

### condition[30]

Built by: `boot`.

ILINIT conditions keyed by condition id, 1 to 29 (27 conditions, base only), each with levels Ⅰ..Ⅴ: level names, race group, ward skill, icon, turns, stat changes, per-turn recovery. Not saved; a unit's levels lie in the saved range (G[0x6f1ee]).

| field | global | address | type | refers to |
|---|---|---|---|---|
| level_names | condition_level_names | `GS 0x1e494` | `string[30][5]` | |
| group | condition_groups | `0x6da5f4` | `int[30]` | |
| ward_skill | condition_ward_skills | `0x6da612` | `int[30]` | `skill` |
| unrestricted | condition_unrestricted_flags | `0x6da630` | `int[30]` | |
| recover | condition_recover_flags | `0x6da64e` | `int[30]` | |
| icon | condition_icons | `0x6da66c` | `int[30]` | |
| turns | condition_turns | `0x6da68a` | `int[30][5]` | |
| stat_changes | condition_stat_changes | `0x6da720` | `int[30][45]` | |
| critical_step | condition_critical_steps | `0x6dac66` | `int[30]` | |
| turn_recoveries | condition_turn_recoveries | `0x6dac84` | `int[30][15]` | |

### element[8]

Built by: `boot`.

The elements 0..7 of INIT2 (無属 to 暗黒), the columns of an element row. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | element_names | `GS 0x1f542` | `string[8]` |

### race[16]

Built by: `boot`.

AFINIT's races 1..15 (人間 to 神格) and their percent per condition group. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | race_names | `GS 0x1f52e` | `string[16]` |
| condition_percents | race_condition_percents | `0x6f22fb` | `int[16][10]` |

### affinity_level[12]

Built by: `boot`.

AFINIT's affinity levels 0..11 (激弱 to 吸収): name and damage percent. Not saved.

| field | global | address | type |
|---|---|---|---|
| name | affinity_level_names | `GS 0x1f54a` | `string[12]` |
| percent | affinity_level_percents | `0x6f22ef` | `int[12]` |

### outfit_link[1000]

Built by: `boot`.

OFINIT equipment links (装備リンク) keyed by link id, 1 to 97 (83 base; 85, 86..88, 91..95 and 97 from $1$, $2$, $3$ and $5$OFINIT): the slots and items they want, and the stats, affinities, conditions and skill they give. Not saved; the unit's link G[0x71d18 + unit] is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | outfit_link_names | `GS 0x1e58e` | `string[1000]` | |
| condition_line | outfit_link_condition_lines | `GS 0x1e976` | `string[1000]` | |
| book_text | outfit_link_book_texts | `GS 0x1ed5e` | `string[1000][2]` | |
| sort_key | outfit_link_sort_keys | `0x6dafd7` | `int[1000]` | |
| slot_masks | outfit_link_slot_masks | `0x6db3bf` | `int[1000][5]` | |
| slot_items | outfit_link_slot_items | `0x6dc747` | `int[1000][5]` | `item` |
| affinity_changes | outfit_link_affinity_changes | `0x6ddeb7` | `int[1000][8]` | |
| attack_conditions | outfit_link_attack_conditions | `0x6dfdf7` | `int[1000][30]` | |
| worn_conditions | outfit_link_worn_conditions | `0x6e7327` | `int[1000][30]` | |
| skill | outfit_link_skills | `0x6ee857` | `int[1000]` | `skill` |
| stats | outfit_link_stats | `0x6eec3f` | `int[1000][13]` | |
| extra_bonus | outfit_link_extra_bonuses | `0x6f1f07` | `int[1000]` | |

### formation_link[30]

Built by: `boot`.

LKINIT 結陣 formations keyed by formation id, 1 to 6 (base only): name, what it raises, stat row, shape patterns. Not saved; COUNTLINK's counts G[0x93488] are.

| field | global | address | type |
|---|---|---|---|
| name | formation_link_names | `GS 0x1fc5e` | `string[30]` |
| effect | formation_link_effects | `GS 0x1fc7c` | `string[30]` |
| stats | formation_link_stats | `0x707dde` | `int[30][13]` |
| weight | formation_link_weights | `0x707f64` | `int[30]` |
| patterns | formation_link_patterns | `0x707f82` | `int[30][4]` |

### battle_animation[1000]

Built by: `boot`.

BTANINIT2 battle animations keyed by animation id, 1 to 744 (129 base; 5 from $1$, 4 from $4$BTANINIT2): six parts' effects and times and the length; BTANINIT fills the parts. Not saved.

| field | global | address | type |
|---|---|---|---|
| part_effects | battle_animation_part_effects | `0x6f3420` | `int[1000][6]` |
| part_times | battle_animation_part_times | `0x6f4b90` | `int[1000][6]` |
| length | battle_animation_lengths | `0x6f6300` | `int[1000]` |

### routine[1000]

Built by: `boot`.

RTINIT unit routines keyed by routine id, 1 to 999 (261 base; 8, 42, 2 and 11 from $1$, $3$, $4$ and $5$RTINIT), up to 50 steps each: MVRTN walks the move half, BTRTN the battle half. Not saved; each unit's routines G[0x70382] are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| move_providers | routine_move_providers | `0x1d0eba` | `int[1000][50]` | |
| move_chances | routine_move_chances | `0x1dd20a` | `int[1000][50]` | |
| move_first_params | routine_move_first_params | `0x1e955a` | `int[1000][50]` | |
| move_second_params | routine_move_second_params | `0x1f58aa` | `int[1000][50]` | |
| move_third_params | routine_move_third_params | `0x201bfa` | `int[1000][50]` | |
| battle_providers | routine_battle_providers | `0x2f5e3a` | `int[1000][50]` | |
| battle_chances | routine_battle_chances | `0x30218a` | `int[1000][50]` | |
| battle_skills | routine_battle_skills | `0x30e4da` | `int[1000][50]` | `skill` |

### castle_cell[1156]

Built by: `boot`.

CTINIT's board, keyed by cell 34 x y + x: the cell's kind, region, fixed facility and unit spot. The fragments rewrite cells of the base ($1$, $3$, $5$). REIGN builds its slots and flags from it on entering. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| kind | castle_cell_kinds | `0x702b4b` | `int[1156]` | |
| region | castle_cell_regions | `0x702fcf` | `int[1156]` | `castle_region` |
| fixed_facility | castle_cell_fixed_facilities | `0x703453` | `int[1156]` | `facility` |
| unit_spot | castle_cell_unit_spots | `0x7038d7` | `int[1156]` | |

### castle_region[30]

Built by: `boot`.

CTINIT's castle regions keyed by region id, 1 to 27 (base 1..16, 18, 24..26; $1$ 23; $3$ 19..22; $5$ 27): the item or facility that opens one, its place, picture and order. castle_region_open_flags is saved; the table is not.

| field | global | address | type | refers to |
|---|---|---|---|---|
| order | castle_region_orders | `0x703d5c` | `int[30]` | |
| min_goddess_rank | castle_region_min_goddess_ranks | `0x703d7a` | `int[30]` | |
| required_item | castle_region_required_items | `0x703d98` | `int[30]` | `item` |
| required_facility | castle_region_required_facilities | `0x703db6` | `int[30]` | `facility` |
| x | castle_region_x | `0x703dd4` | `int[30]` | |
| y | castle_region_y | `0x703df2` | `int[30]` | |
| picture | castle_region_pictures | `0x703e10` | `int[30]` | pictures |
| open | castle_region_open_flags | `0x934a6` | `int[30]` | |

### facility[300]

Built by: `boot`.

PLINIT facilities keyed by facility id, 1 to 143 (83 base, 11 from $1$, 126 from $2$, 16 and 127..136 from $3$, 137..143 from $5$): the kind, footprint, 結陣 bit, picture and animation, the bonuses a placed copy gives, production and the goddess rank of each copy. The owned, placed and seen counts and the progress are saved; the table is not.

| field | global | address | type | refers to |
|---|---|---|---|---|
| order | facility_orders | `0x703e31` | `int[300]` | |
| book | facility_book_flags | `0x703f5d` | `int[300]` | |
| grade | facility_grades | `0x704089` | `int[300]` | |
| ground | facility_ground_flags | `0x7041b5` | `int[300]` | |
| kind | facility_kinds | `0x7042e1` | `int[300]` | |
| kind_argument | facility_kind_arguments | `0x70440d` | `int[300]` | |
| width | facility_widths | `0x704539` | `int[300]` | |
| depth | facility_depths | `0x704665` | `int[300]` | |
| fixed | facility_fixed_flags | `0x704791` | `int[300]` | |
| link_bits | facility_link_bits | `0x7049e9` | `int[300]` | |
| picture | facility_pictures | `0x704b15` | `int[300]` | pictures |
| draw_width | facility_draw_widths | `0x704d6d` | `int[300]` | |
| draw_height | facility_draw_heights | `0x704e99` | `int[300]` | |
| frame_columns | facility_frame_columns | `0x704fc5` | `int[300]` | |
| frame_rows | facility_frame_rows | `0x7050f1` | `int[300]` | |
| frame_count | facility_frame_counts | `0x70521d` | `int[300]` | |
| animation_length | facility_animation_lengths | `0x705349` | `int[300]` | |
| upkeep | facility_upkeep | `0x7055a1` | `int[300]` | |
| income | facility_incomes | `0x7056cd` | `int[300]` | |
| command | facility_command_bonuses | `0x7057f9` | `int[300]` | |
| gather_dig | facility_gather_dig_bonuses | `0x705925` | `int[300][2]` | |
| capture | facility_capture_bonuses | `0x705b7d` | `int[300]` | |
| defense | facility_defense_bonuses | `0x705dd5` | `int[300]` | |
| skill_rate | facility_skill_rate_bonuses | `0x705f01` | `int[300]` | |
| skill_physical | facility_skill_physical_bonuses | `0x70602d` | `int[300]` | |
| skill_magic | facility_skill_magic_bonuses | `0x706159` | `int[300]` | |
| resistances | facility_resistance_bonuses | `0x706285` | `int[300][8]` | |
| recovery | facility_recovery_bonuses | `0x706be5` | `int[300][3]` | |
| production_period | facility_production_periods | `0x706f69` | `int[300]` | |
| product | facility_products | `0x707095` | `int[300]` | `item` |
| placed_flag | facility_placed_story_flags | `0x7071c1` | `int[300]` | |
| copy_goddess_ranks | facility_copy_goddess_ranks | `0x7072ed` | `int[300][9]` | |
| owned | facility_owned_counts | `0xa3140` | `int[300]` | |
| placed | facility_placed_counts | `0xa3528` | `int[300]` | |
| seen | facility_seen_flags | `0xa3910` | `int[300]` | |
| production_progress | facility_production_progress | `0xf7943` | `int[300]` | |

### ornament[100]

Built by: `boot`.

WDINIT's world map ornaments keyed by ornament id, 1 to 61 (37 base, 14 from $2$, 16 from $3$, 18 from $4$, 19 from $5$): picture, size, animation, move, and the story flags that show or hide one. SETORN lists them for ALLMAP, DRAWORN draws them. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | ornament_pictures | `0x14cc1f` | `int[100]` | pictures |
| width | ornament_widths | `0x14cc83` | `int[100]` | |
| height | ornament_heights | `0x14cce7` | `int[100]` | |
| frame_columns | ornament_frame_columns | `0x14cd4b` | `int[100]` | |
| frame_rows | ornament_frame_rows | `0x14cdaf` | `int[100]` | |
| frame_count | ornament_frame_counts | `0x14ce13` | `int[100]` | |
| animation_length | ornament_animation_lengths | `0x14ce77` | `int[100]` | |
| scale | ornament_scales | `0x14cedb` | `int[100]` | |
| order | ornament_orders | `0x14cf3f` | `int[100]` | |
| layer | ornament_layer_flags | `0x14cfa3` | `int[100]` | |
| draw_mode | ornament_draw_modes | `0x14d007` | `int[100]` | |
| x | ornament_x | `0x14d06b` | `int[100]` | |
| y | ornament_y | `0x14d0cf` | `int[100]` | |
| move_x | ornament_move_x | `0x14d133` | `int[100]` | |
| move_y | ornament_move_y | `0x14d197` | `int[100]` | |
| move_length | ornament_move_lengths | `0x14d1fb` | `int[100]` | |
| pauses | ornament_pauses | `0x14d25f` | `int[100][2]` | |
| required_flags | ornament_required_flags | `0x14d327` | `int[100][5]` | |
| barring_flags | ornament_barring_flags | `0x14d51b` | `int[100][5]` | |

### recipe[1000]

Built by: `boot`.

ALINIT recipes keyed by recipe id, 1 to 986 (346 base, 17 from $1$, 4 from $2$, 75 from $3$, 4 from $4$, 12 from $5$): an item (356) or a facility (102) made from up to four ingredients, gated by goddess rank, held items and story flags. The mutation, counter and facility gates are read but never written. The unlocked flags and made counts are saved; the table is not.

| field | global | address | type | refers to |
|---|---|---|---|---|
| kind | recipe_kinds | `0x6ba756` | `int[1000]` | |
| output | recipe_outputs | `0x6bab3e` | `int[1000]` | |
| listed_first | recipe_listed_first_flags | `0x6bb30e` | `int[1000]` | |
| not_carried | recipe_not_carried_flags | `0x6bb6f6` | `int[1000]` | |
| first_make_goddess_power | recipe_first_make_goddess_power | `0x6bbade` | `int[1000]` | |
| counter | recipe_counter_ids | `0x6bbec6` | `int[1000]` | |
| counter_minimum | recipe_counter_minimums | `0x6bc2ae` | `int[1000]` | |
| unlock_chance | recipe_unlock_chances | `0x6bc696` | `int[1000]` | |
| min_goddess_rank | recipe_min_goddess_ranks | `0x6bca7e` | `int[1000]` | |
| required_items | recipe_required_items | `0x6bce66` | `int[1000][3]` | `item` |
| required_facilities | recipe_required_facilities | `0x6bda1e` | `int[1000][3]` | `facility` |
| required_flags | recipe_required_flags | `0x6be5d6` | `int[1000][5]` | |
| barring_flags | recipe_barring_flags | `0x6bf95e` | `int[1000][5]` | |
| ingredient_items | recipe_ingredient_items | `0x6c0ce6` | `int[1000][4]` | `item` |
| ingredient_counts | recipe_ingredient_counts | `0x6c1c86` | `int[1000][4]` | |
| mutation_chance | recipe_mutation_chances | `0x6c2c26` | `int[1000]` | |
| mutation_kind | recipe_mutation_kinds | `0x6c300e` | `int[1000]` | |
| mutation_output | recipe_mutation_outputs | `0x6c33f6` | `int[1000]` | |
| mutation_required_flags | recipe_mutation_required_flags | `0x6c37de` | `int[1000][2]` | |
| mutation_barring_flag | recipe_mutation_barring_flags | `0x6c3fae` | `int[1000]` | |
| unlocked | recipe_unlocked_flags | `0x91cdb` | `int[1000]` | |
| made | recipe_made_counts | `0x920c3` | `int[1000]` | |

### equipment_growth[4000]

Built by: `boot`.

IMINIT's growth of an equipment item, keyed by item id, 1001 to 2930 (234 base, 16 from $1$, 1 from $2$, 58 from $3$, 6 from $5$): the levels it has, thirteen values and a skill a level. The level reached is saved; the table is not.

Record r is record r of `item`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| levels | equipment_growth_levels | `0x5ccaa5` | `int[4000][11]` | |
| stat_bonuses | equipment_growth_stat_bonuses | `0x5d7685` | `int[4000][80]` | |
| param_bonuses | equipment_growth_param_bonuses | `0x625885` | `int[4000][130]` | |
| extra_values | equipment_growth_extra_values | `0x6a47c5` | `int[4000][10]` | |
| skills | equipment_growth_skills | `0x6ae405` | `int[4000][10]` | `skill` |
| next_item | equipment_growth_next_items | `0x6b8045` | `int[4000]` | `item` |
| next_flag | equipment_growth_next_flags | `0x6b8fe5` | `int[4000]` | |
| level_reached | equipment_growth_levels_reached | `0x90d3b` | `int[4000]` | |

### trainee[100]

Built by: `boot`.

RCINIT's pupils of the training ground keyed by character id, 50 to 56 (50..53, 55, 56): the picture and five voices. A character with a picture has DRINIT drills. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | trainee_pictures | `0x6c533d` | `int[100]` | pictures |
| voices | trainee_voices | `0x6c53a1` | `int[100][5]` | |

### shop_setting[1]

Built by: `shop`.

SHINIT's settings of the shop shop_in_play: background, keeper and voices. Not saved: SHOP walks the chain G[0x708a76] each visit.

| field | global | address | type | refers to |
|---|---|---|---|---|
| keeper | shop_keeper_character | `0x6c61b2` | `int` | |
| keeper_picture | shop_keeper_picture | `0x6c61b3` | `int` | pictures |
| background | shop_background | `0x6c61b4` | `int` | pictures |
| keeper_voices | shop_keeper_voices | `0x6c61b5` | `int[4]` | |

### shop_offer[200]

Built by: `shop`.

SHINIT's offers of the shop in play (shop_in_play, shops 1 and 2), keyed by slot, 1 to 81: an item, each gated by goddess rank and story flags as SHINIT writes it. Not saved: SHOP loads them each visit and keeps no record of a purchase.

| field | global | address | type | refers to |
|---|---|---|---|---|
| item | shop_offer_items | `0x6c60ea` | `int[200]` | `item` |

### drill[100]

Built by: `setdrill`.

DRINIT's drills of the character character_in_play, keyed by drill id: 1 to 54 for each of 50..53, 55 and 56, $3$DRINIT 55..80 for 50..53 and 55..60 for 55 and 56. The units a drill takes and the stats, resistances or skill it gives. Not saved: SETDRILL loads them for REACH and CALCREVISE; drill_states is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| order | drill_orders | `0x6c5595` | `int[100]` | |
| prerequisite | drill_prerequisites | `0x6c55f9` | `int[100]` | |
| material_count | drill_material_counts | `0x6c565d` | `int[100]` | |
| material_race | drill_material_races | `0x6c56c1` | `int[100]` | `race` |
| material_sex | drill_material_sexes | `0x6c5725` | `int[100]` | |
| material_element | drill_material_elements | `0x6c5789` | `int[100]` | `element` |
| material_min_rank | drill_material_min_ranks | `0x6c57ed` | `int[100]` | |
| resistances | drill_resistance_bonuses | `0x6c5851` | `int[100][8]` | |
| stats | drill_stat_bonuses | `0x6c5b71` | `int[100][13]` | |
| skill | drill_skills | `0x6c6085` | `int[100]` | `skill` |

### labyrinth[100]

Built by: `boot`.

STINIT2's labyrinth names keyed by labyrinth id: 34 named, 1..32, 80 and 86 (docs/amayui-data-tables.md, Stages and their maps). A stage's labyrinth is stage_catalog's labyrinth_id; labyrinth -1, stages 901..921, has no name.

| field | global | address | type |
|---|---|---|---|
| name | labyrinth_names | `GS 0x1216e` | `string[100]` |

### stage_catalog[1000]

Built by: `boot`.

STINIT2's stage catalog keyed by stage id, the id current_stage_id and the stage scope take; 145 named stages, ids 1..921 (base 102, $1$ 10, $2$ 6, $3$ 19, $4$ 2, $5$ 6). Not named stage, which is the scope of the stage loader's tables. SELSTAGE lists the stages; CHECKSTAGE opens them; FIELD reads the floor, the cleared and event flags.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | stage_display_names | `GS 0x121e2` | `string[1000]` | |
| select_picture | stage_select_picture_ids | `0x14e0f8` | `int[1000]` | pictures |
| labyrinth_id | stage_labyrinth_ids | `0x14e4e0` | `int[1000]` | |
| floor_number | stage_floor_numbers | `0x14e8c8` | `int[1000]` | |
| progress_cost | stage_progress_costs | `0x14ecb0` | `int[1000]` | |
| required_party_unit_ids | stage_required_party_unit_ids | `0x14f098` | `int[1000][10]` | |
| prerequisite_labyrinth_id | stage_prerequisite_labyrinth_ids | `0x1517a8` | `int[1000]` | |
| prerequisite_floor_number | stage_prerequisite_floor_numbers | `0x151b90` | `int[1000]` | |
| required_story_flags | stage_required_story_flag_ids | `0x151f78` | `int[1000][7]` | |
| forbidden_story_flags | stage_forbidden_story_flag_ids | `0x153ad0` | `int[1000][7]` | |
| select_number | stage_select_numbers | `0x155628` | `int[1000]` | |
| treat_as_cleared | stage_treat_as_cleared_flags | `0x155df8` | `int[1000]` | |
| event_entry_flag | stage_event_entry_flags | `0x1561e0` | `int[1000]` | |
| second_point_group_flag | stage_second_point_group_flags | `0x1565c8` | `int[1000]` | |
| sort_key | stage_sort_keys | `0x1569b0` | `int[1000]` | |

### stage_object[50]

Built by: `stage`.

The current stage's map objects, slots 1 to 49 (SETOBJ@0x14..0xa6 walks them). STINIT, then each append's $n$STINIT, write them with the rest of the stage after SETSTAGE clears them (SETSTAGE@0x0..0x147). A slot's kind is an OBINIT kind (the object_type table). A data file reaches it through the stage scope.

| field | global | address | type | refers to |
|---|---|---|---|---|
| tile_x | stage_object_tile_x | `0x14d73c` | `int[50]` | |
| tile_y | stage_object_tile_y | `0x14d76e` | `int[50]` | |
| type_id | stage_object_type_ids | `0x14d7a0` | `int[50]` | `object_type` |
| base_value | stage_object_base_value | `0x14d7d2` | `int[50]` | |
| primary_param | stage_object_primary_param | `0x14d804` | `int[50]` | |
| secondary_param | stage_object_secondary_param | `0x14d836` | `int[50]` | |
| reinforcement_interval_turns | stage_object_reinforcement_interval_turns | `0x14d868` | `int[50]` | |
| reinforcement_spawn_limit | stage_object_reinforcement_spawn_limit | `0x14d89a` | `int[50]` | |
| difficulty_mask | stage_object_difficulty_mask | `0x14d8cc` | `int[50]` | |
| required_story_flags | stage_object_required_story_flags | `0x14d8fe` | `int[50][7]` | |
| forbidden_story_flags | stage_object_forbidden_story_flags | `0x14da5c` | `int[50][5]` | |
| use_story_flags_by_side | stage_object_use_story_flags_by_side | `0x14db56` | `int[50][5]` | |

### stage_enemy[30]

Built by: `stage`.

The current stage's enemy slots, 1 to 29. STINIT, then each append's $n$STINIT, the stage loader SETSTAGE walks (FIELD@0x581), write them after SETSTAGE clears all 30. FIELD@0xb00..0xdf4 places them at a floor's start or puts them in their object's spawn list; SETEN copies a slot's level bounds and routines into its unit. SELSTAGE previews them. A data file reaches it through the stage scope.

| field | global | address | type | refers to |
|---|---|---|---|---|
| spawn_tile_x | stage_enemy_spawn_tile_x | `0x14dc50` | `int[30]` | |
| spawn_tile_y | stage_enemy_spawn_tile_y | `0x14dc6e` | `int[30]` | |
| spawn_object_slot | stage_enemy_spawn_object_slot | `0x14dc8c` | `int[30]` | |
| side_id | stage_enemy_side_ids | `0x14dcaa` | `int[30]` | |
| difficulty_mask | stage_enemy_difficulty_mask | `0x14dcc8` | `int[30]` | |
| excluded_runs_mask | stage_enemy_excluded_runs_mask | `0x14dce6` | `int[30]` | |
| random_selection_weight | stage_enemy_random_selection_weight | `0x14dd22` | `int[30]` | |
| unit_id | stage_enemy_unit_id | `0x14dd40` | `int[30]` | `unit` |
| min_level | stage_enemy_min_level | `0x14dd5e` | `int[30]` | |
| max_level | stage_enemy_max_level | `0x14dd7c` | `int[30]` | |
| auto_level_scale_divisor | stage_enemy_auto_level_scale_divisor | `0x14dd9a` | `int[30]` | |
| movement_routine_ids | stage_enemy_movement_routine_ids | `0x14ddb8` | `int[30][3]` | |
| battle_routine_ids | stage_enemy_battle_routine_ids | `0x14de12` | `int[30][3]` | |
| required_story_flags | stage_enemy_required_story_flags | `0x14de6c` | `int[30][7]` | |
| forbidden_story_flags | stage_enemy_forbidden_story_flags | `0x14df3e` | `int[30][5]` | |

### stage_deploy_point[10]

Built by: `stage`.

The current stage's deployment points, 1 to 9, where FIELD@0xedb..0xffe and ORGANIZE@0xb41..0xc48 put the party; STINIT and the appends' fragments write them after SETSTAGE clears them. A data file reaches it through the stage scope.

| field | global | address | type |
|---|---|---|---|
| tile_x | stage_deploy_point_tile_x | `0x14dfd4` | `int[10]` |
| tile_y | stage_deploy_point_tile_y | `0x14dfde` | `int[10]` |
| unit_id | stage_deploy_point_unit_ids | `0x14dfe8` | `int[10]` |
| first_visit_only | stage_deploy_point_first_visit_only | `0x14dff2` | `int[10]` |
| required_story_flags | stage_deploy_point_required_story_flags | `0x14dffc` | `int[10][5]` |
| forbidden_story_flags | stage_deploy_point_forbidden_story_flags | `0x14e02e` | `int[10][5]` |

### terrain[40]

Built by: `boot`.

LAINIT's terrain kinds keyed by terrain id, the values of floor_map_template and floor_map: 35 kinds, ids 1..39, all in the base (no $n$LAINIT writes anything). Several ids share a name and differ in layer and tile graphic.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | terrain_names | `GS 0x173ea` | `string[40]` | |
| tile_graphic | terrain_tile_graphics | `0x510cfb` | `int[40]` | |
| layer | terrain_layers | `0x510d73` | `int[40]` | |
| movement_cost | terrain_movement_costs | `0x510dc3` | `int[40]` | |
| required_skill_ids | terrain_required_skill_ids | `0x510deb` | `int[40][3]` | `skill` |
| battle_picture | terrain_battle_picture_ids | `0x510e8b` | `int[40]` | pictures |
| battle_picture_draw_mode | terrain_battle_picture_draw_modes | `0x510eb3` | `int[40]` | |

### object_type[100]

Built by: `boot`.

OBINIT's map object kinds keyed by kind, the values of stage_object's type_id: 52 kinds, ids 1..96; 51 in the base, 68 (ユエラEV) from $3$OBINIT, nothing from the other appends.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | object_type_names | `GS 0x17412` | `string[100]` | |
| description_lines | object_type_description_lines | `GS 0x17476` | `string[100][2]` | |
| picture | object_type_picture_ids | `0x510ef0` | `int[100]` | pictures |
| picture_width | object_type_picture_widths | `0x510f54` | `int[100]` | |
| picture_height | object_type_picture_heights | `0x510fb8` | `int[100]` | |
| frame_count | object_type_frame_counts | `0x51101c` | `int[100]` | |
| mode | object_type_modes | `0x511080` | `int[100]` | |
| draw_mode | object_type_draw_modes | `0x5110e4` | `int[100]` | |
| use_limit | object_type_use_limits | `0x5111ac` | `int[100]` | |
| uses_reset_each_visit | object_type_uses_reset_each_visit | `0x511210` | `int[100]` | |
| required_story_flag | object_type_required_story_flag | `0x511274` | `int[100]` | |
| side_1_only | object_type_side_1_only | `0x5112d8` | `int[100]` | |
| allowed_unit_ids | object_type_allowed_unit_ids | `0x51133c` | `int[100][3]` | |
| required_skill_id | object_type_required_skill_id | `0x511468` | `int[100]` | `skill` |
| sparing_skill_ids | object_type_sparing_skill_ids | `0x5114cc` | `int[100][3]` | `skill` |
| unit_bonuses | object_type_unit_bonuses | `0x5115f8` | `int[100][7]` | |
| turn_hp_sp_fs | object_type_turn_hp_sp_fs | `0x5118b4` | `int[100][3]` | |
| holder_points | object_type_holder_points | `0x5119e0` | `int[100]` | |
| barrier | object_type_barriers | `0x511aa8` | `int[100]` | |
| state_pictures | object_type_state_picture_ids | `0x511b0c` | `int[100][2]` | |

### hall_art[1000]

Built by: `boot`.

HAINIT's hall pictures: each record hangs a picture on a floor's cell or the room around it, which SETROOM places and SETHALLTEX loads. 256 records, ids 1..269 (base 157, $1$ 2, $2$ 10, $3$ 59, $4$ 9, $5$ 19; no layer writes a base id).

| field | global | address | type | refers to |
|---|---|---|---|---|
| labyrinth_id | hall_art_labyrinth_ids | `0x512021` | `int[1000]` | |
| floor_number | hall_art_floor_numbers | `0x512409` | `int[1000]` | |
| tile_x | hall_art_tile_x | `0x5127f1` | `int[1000]` | |
| tile_y | hall_art_tile_y | `0x512bd9` | `int[1000]` | |
| picture | hall_art_picture_ids | `0x511c39` | `int[1000]` | pictures |
| centered | hall_art_centered | `0x512fc1` | `int[1000]` | |
| cell_only | hall_art_cell_only | `0x5133a9` | `int[1000]` | |
| required_story_flags | hall_art_required_story_flags | `0x513791` | `int[1000][2]` | |
| forbidden_story_flags | hall_art_forbidden_story_flags | `0x513f61` | `int[1000][2]` | |

### world_area[100]

Built by: `boot`.

AMINIT2's world areas keyed by area id, the places of the world map: 45 areas, ids 1 to 71 (base 1 to 10, 21 to 23 and 31 to 56; $1$ 61, 62; $3$ 66 to 68; $5$ 71). Kind 1 is a labyrinth, 2 a town, 3 the castle (REIGN), 4 水闘獣の針団 (the studio and the shops). The sort key and destination are AMINIT's (world_area_setting); which areas are open is saved state (world_area_states).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | world_area_names | `GS 0x1210a` | `string[100]` | |
| picture | world_area_pictures | `0x14c963` | `int[100]` | pictures |
| kind | world_area_kinds | `0x14ca2b` | `int[100]` | |
| map_x | world_area_map_x | `0x14caf3` | `int[100]` | |
| map_y | world_area_map_y | `0x14cb57` | `int[100]` | |

### world_area_setting[100]

Built by: `world_map`.

AMINIT's per-area settings, keyed by area id: ALLMAP clears all but bit 0 of each state and walks aminit_chain_script_ids, and AMINIT writes the sort key, the destination (a labyrinth, or the shop for 21 to 23) and state 3 where the area's story flags hold. No data file edits it: AMINIT writes it on each walk, and its tests are AMINIT's code, which an OMS patch changes. state is saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | world_area_sort_keys | `0x14c9c7` | `int[100]` |
| destination | world_area_destinations | `0x14ca8f` | `int[100]` |
| state | world_area_states | `0xb1bd` | `int[100]` |

### dig_table[200]

Built by: `boot`.

DIINIT's gathering drop tables, ten slots each: table (object kind - 31) x 100 + payload, so 採取ポイント tables are 1 to 85 and 発掘ポイント 101 to 185; 170 written. For each pending roll DIG tries the slots in order and the first whose item's level, flags and roll pass drops its item. pending_rolls is saved state.

| field | global | address | type | refers to |
|---|---|---|---|---|
| roll_thresholds | dig_table_roll_thresholds | `0x5173bc` | `int[200][10]` | |
| item_ids | dig_table_item_ids | `0x517b8c` | `int[200][10]` | `item` |
| required_story_flags | dig_table_required_story_flags | `0x518b2c` | `int[200][10]` | |
| forbidden_story_flags | dig_table_forbidden_story_flags | `0x5192fc` | `int[200][10]` | |
| pending_rolls | dig_table_pending_rolls | `0x5b7e6` | `int[200]` | |

### card[200]

Built by: `boot`.

CDINIT2's field cards keyed by card id, 130 written, ids 1 to 156 ($1$CDINIT2 writes none). A card object (kinds 28 女神カード取得 and 33 エウカード取得) draws one from the card list its payload names (card_list_entry); FIELD applies its item, money, recovery, damage, conditions and movie, and type 6 (転送のカード) runs a branch of its own.

| field | global | address | type | refers to |
|---|---|---|---|---|
| type_id | card_types | `0x514732` | `int[200]` | |
| required_story_flags | card_required_story_flags | `0x5147fa` | `int[200][3]` | |
| forbidden_story_flags | card_forbidden_story_flags | `0x514a52` | `int[200][3]` | |
| item_id | card_item_ids | `0x514caa` | `int[200]` | `item` |
| item_count | card_item_counts | `0x514d72` | `int[200]` | |
| money_minimum | card_money_minimums | `0x514f02` | `int[200]` | |
| money_maximum | card_money_maximums | `0x514fca` | `int[200]` | |
| recovery_minimums | card_recovery_minimums | `0x515092` | `int[200][3]` | |
| recovery_maximums | card_recovery_maximums | `0x5152ea` | `int[200][3]` | |
| damage_minimums | card_damage_minimums | `0x515542` | `int[200][3]` | |
| damage_maximums | card_damage_maximums | `0x51579a` | `int[200][3]` | |
| condition_levels | card_condition_levels | `0x5159f2` | `int[200][30]` | |
| movie_id | card_movie_ids | `0x517162` | `int[200]` | |
| name | card_names | `GS 0x1753e` | `string[200]` | |
| result_message | card_result_messages | `GS 0x17606` | `string[200]` | |

### card_list_entry[100]

Built by: `card_list`.

The card list CDINIT builds for card_list_in_play, slots 1 to 23 at most: FIELD sets the list from a card object's first payload, clears it, walks cdinit_chain_script_ids, and draws one card by weight. 47 lists are written (base 1 to 23, 31 to 37 and 39; $1$ 24 to 30; $2$ 38; $3$ 40 to 42 and 44 to 46; $4$ 47; $5$ 43). No data file edits it: CDINIT writes it on each use, and its lists are CDINIT's code, which an OMS patch changes.

| field | global | address | type | refers to |
|---|---|---|---|---|
| weights | card_list_weights | `0x51722b` | `int[100][3]` | |
| card_id | card_list_card_ids | `0x517357` | `int[100]` | `card` |

### mission[10000]

Built by: `boot`.

MIINIT's missions keyed by 10 x stage + slot (slots 1 to 6), 340 on 103 stages. CHECKMISSION opens a stage's missions and marks them achieved when the clears, occupation, defeats, progress and flags they name are reached; STAGECLEAR pays the achieved ones their 女神力, お金 and item. state and progress are saved state; the opening conditions, the plant and flag rewards and the counted item are never written.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | mission_names | `GS 0x125ca` | `string[10000]` | |
| kind | mission_kinds | `0x156d98` | `int[10000]` | |
| sort_key | mission_sort_keys | `0x1594a8` | `int[10000]` | |
| dp_reward | mission_dp_rewards | `0x15bbb8` | `int[10000]` | |
| money_reward | mission_money_rewards | `0x15e2c8` | `int[10000]` | |
| reward_item_id | mission_reward_item_ids | `0x1609d8` | `int[10000]` | `item` |
| reward_item_count | mission_reward_item_counts | `0x1630e8` | `int[10000]` | |
| reward_plant_id | mission_reward_plant_ids | `0x1657f8` | `int[10000]` | |
| reward_plant_count | mission_reward_plant_counts | `0x167f08` | `int[10000]` | |
| reward_story_flag | mission_reward_story_flags | `0x16a618` | `int[10000]` | |
| required_clears | mission_required_clears | `0x16cd28` | `int[10000]` | |
| required_occupation | mission_required_occupation | `0x16f438` | `int[10000]` | |
| required_defeats | mission_required_defeats | `0x171b48` | `int[10000]` | |
| counted_item_id | mission_counted_item_ids | `0x174258` | `int[10000]` | `item` |
| required_item_progress | mission_required_item_progress | `0x176968` | `int[10000]` | |
| counted_object_kind | mission_counted_object_kinds | `0x179078` | `int[10000]` | `object_type` |
| required_object_progress | mission_required_object_progress | `0x17b788` | `int[10000]` | |
| all_achieved | mission_all_achieved_flags | `0x17de98` | `int[10000]` | |
| required_story_flags | mission_required_story_flags | `0x1805a8` | `int[10000][2]` | |
| forbidden_story_flags | mission_forbidden_story_flags | `0x1853c8` | `int[10000][2]` | |
| open_required_units | mission_open_required_units | `0x18a1e8` | `int[10000][10]` | |
| open_unit_minimums | mission_open_unit_minimums | `0x1a2888` | `int[10000][10]` | |
| open_required_item | mission_open_required_items | `0x1baf28` | `int[10000]` | `item` |
| open_required_plant | mission_open_required_plants | `0x1bd638` | `int[10000]` | |
| open_required_story_flags | mission_open_required_story_flags | `0x1c2458` | `int[10000][3]` | |
| open_forbidden_story_flags | mission_open_forbidden_story_flags | `0x1c9988` | `int[10000][3]` | |
| state | mission_states | `0x5cd88` | `int[10000]` | |
| progress | mission_progress | `0x5f498` | `int[10000]` | |

### Scope shop

Ids 1 to 2. A data file reaches each table below as `shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A shop, by shop_in_play (SHINIT's 1 and 2). SHOP walks the SHINIT chain for the shop in play each visit (SHOP@0xbb0..0xbe8); SHINIT clears its cells and one branch writes them.

| name | table |
|---|---|
| setting | shop_setting |
| offer | shop_offer |

### Scope drill_trainee

Ids 50 to 56. A data file reaches each table below as `drill_trainee.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A training ground pupil, by character id in character_in_play (DRINIT's 50..53, 55 and 56). SETDRILL clears the integer arrays and walks the DRINIT chain for the character (SETDRILL@0x0..0x78); one branch writes each cell it uses.

| name | table |
|---|---|
| drill | drill |

### Scope stage

Ids 1 to 999. A data file reaches each table below as `stage.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A stage, by current_stage_id. STINIT's branches are stages 1 to 918 in the base and reach 921 with the appends, and the per-stage arrays hold 1,000 (stage_display_names). The stage loader SETSTAGE rebuilds the scoped tables at every floor entry.

| name | table |
|---|---|
| object | stage_object |
| enemy | stage_enemy |
| deploy_point | stage_deploy_point |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3f3c` | current_scene_id | high | investigation | The scene being played: SYSTEM4 takes it from scene_queue (SYSTEM4@0x2e6..0x2ed), a single-scene SCJUMP rule sets it (SCJUMP@0xf6), REIGN from scjump_facility_scenes and scjump_character_scenes (REIGN@0x1002, @0x1585); STAGERAID sets it too (@0x336). The scene scripts branch on it (SC0000@0x11e2..0x1260) and the pass marks it seen (SYSTEM4@0x6dc..0x6ef). Saved. |
| `0xa9bb` | new_game_difficulty | med | investigation | The difficulty: 0 ヘタレ, 1 通常, 2 強敵 (INFOFA@0xe20..0xe4c); GAMESTART@0x837 sets 1, $1$SC1820@0x8994..0x89e2 sets 0, 1 or 2. Saved. |
| `0xa9bf` | new_game_carry_over_bits | med | investigation | A bit per carry-over option, 引継 when set and 初期 when clear (GAMESTART@0x604..0x636, INFOFA@0xe69); GAMESTART clears it while carry_over_data_stored is 0 (@0x847..0x855) and applies bits 0 and 1 (@0x86d..0x883, @0xcb1). Saved. |
| `0xa9c0` | new_game_switch_bits | med | investigation | A bit per new-game switch, ＯＮ when set (GAMESTART@0x659..0x68b, INFOFA@0xe87); GAMESTART clears it while game_cleared_bits is 0 (@0x85a..0x868). DELCH tests bit 0 (@0x144), SETEN bit 2 (@0x276). Saved. |
| `GS 0x18e3e` | class_change_title_out | high | investigation | CALCCC's block: the title of the rule that set class_change_title_level (鉱床達人 …); CALCCC@0x3ae..0x3b5 writes it to character_titles. Not saved. |
| `GS 0x18e3f` | class_change_previous_title | med | investigation | The character's title before CALCCC applies a class change (CALCCC@0x62..0x69). Not saved. |
| `0x5465d4` | class_change_title_level | high | investigation | CALCCC's block: zeroed (CALCCC@0x0), raised by each CCINIT rule that fires to its level (−1 for an event rule) when it beats the level so far; CALCCC applies the block only when it is nonzero (CALCCC@0x5b). Not saved. Values: -1 Event. |
| `0x5465d5` | class_change_party_cost_delta | high | investigation | CALCCC's block, added to character_party_costs (CALCCC@0x12f..0x13d). Not saved. |
| `0x5465d6` | class_change_resistance_deltas | high | investigation | CALCCC's block, added to character_resistances (CALCCC@0x249..0x28a). Not saved. Column names: `element_names`, element 0 naming column 0. |
| `0x5465de` | class_change_stat_deltas | high | investigation | CALCCC's block, added to character_stats, each stat then held at its cap (CALCCC@0x14c..0x246). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x5465eb` | class_change_stat_cap_deltas | high | investigation | CALCCC's block, added to character_stat_caps, a cap held at the global row G[0x510015] (CALCCC@0x185..0x1e3). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x5465f8` | class_change_skill_slot_replacements | high | investigation | CALCCC's block: a skill id per skill slot, written to character_skills where nonzero (CALCCC@0x28d..0x2d6). Not saved. |
| `0x546600` | class_change_skill_learn_flags | high | investigation | CALCCC's block: 1 per skill a rule teaches; CALCCC@0x2d9..0x3a5 sets character_learned_skill_flags and, for a character with a unit in the roster, skill_known_flags; SHOWGROW@0x852 lists them. Not saved. |
| `0x5469e8` | class_change_previous_level | med | investigation | character_levels before a class change (CALCCC@0x6e..0x75). Not saved. |
| `0x5469e9` | class_change_previous_party_cost | med | investigation | character_party_costs before a class change (CALCCC@0x7a..0x81). Not saved. |
| `0x5469ea` | class_change_previous_stats | med | investigation | character_stats before a class change (CALCCC@0x86..0x96); ADDEXP and SHOWGROW read it. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x5469f7` | class_change_previous_skill_flags | med | investigation | character_learned_skill_flags before a class change (CALCCC@0x9d..0xad); SHOWGROW@0x860 compares it. Not saved. |
| `0x703e30` | facility_count_change | high | investigation | ADDPLANT's count, added to facility_owned_counts of facility_in_play (ADDPLANT@0x24). Not saved. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3f39` | speaker_name_half_length | med | investigation | Half the length of speaker_name_plate (halve-strlen at SC0000@0x1cb80). Saved. |
| `0x76f0` | scene_queue_count | high | investigation | The number of scenes in scene_queue: SETADVFLAG and the first queue rule that holds clear it, a rule adds 1 (below 10000, SCJUMP@0x64b2..0x64cc); SYSTEM4 clears it at the queue's end (SYSTEM4@0x2f5); GAMESTART and STAGERAID clear it (GAMESTART@0x14db, STAGERAID@0x33b). Saved. |
| `0x76f1` | scene_queue_index | high | investigation | The queued scene being played: SYSTEM4 moves it on after each scene (SYSTEM4@0x6f6..0x6fd) and clears it at the queue's end (SYSTEM4@0x2fa). Saved. |
| `0xa9bd` | game_clear_count | high | investigation | The number of clears, クリア回数 on INFOFA's ゲーム設定 page (INFOFA@0xd77..0xd80): GAMECLEAR adds 1 (@0xe01) and keeps it in the shared profile (@0xf7f), GAMESTART loads it (@0x879). Saved. |
| `0xb236` | current_turn | high | investigation | The turn of the floor in play; FIELD@0x35f, @0x1323, @0x663f, @0xda50 write it, and FIELD@0xb7b7 compares stage_turn_limit with it. Saved. |
| `0xc1d8` | stage_occupation | med | investigation | By stage: the occupation reached, a percentage by the 占有 missions: FIELD sets it from G[0x56d7a] unless it is already 100 (FIELD@0x10ac4..0x10ae0) and 0 at FIELD@0x6f2; mission_required_occupation is compared with it (CHECKMISSION@0x276); SELSTAGE@0x1b25 shows it. Saved. |
| `0x25048` | stage_clear_counts | med | investigation | By stage: FIELD adds 1 when stage_result is 1 (FIELD@0x10ae5..0x10b01); mission_required_clears is compared with it (CHECKMISSION@0x255). The array's size is inferred from the stage ids (missions hold 10 a stage in 10000). Saved. |
| `0x25818` | stage_defeat_counts | med | investigation | By stage: FIELD adds 1 for each unit defeated whose G[0x6f158][unit] is 1 (FIELD@0xaea1..0xaec4; also FIELD@0xd5c8, @0xda55); mission_required_defeats is compared with it (CHECKMISSION@0x297). Saved. |
| `0x5b7e6` | dig_table_pending_rolls | high | investigation | By dig table: the rolls a stage's gathering points gave: using one adds the object's second payload and G[0xa3528][118 - kind] (FIELD@0xa4c2..0xa555). After the field DIG makes the rolls, adds them to G[0x701543], runs REWARD and clears the 200 (DIG@0x0..0xea). Saved. |
| `0x5f498` | mission_progress | high | investigation | By mission id: the count CHECKMISSION compares with mission_required_item_progress and mission_required_object_progress (CHECKMISSION@0x2ad..0x2f6); FIELD adds 1 for each object of the counted kind used (FIELD@0x9170..0x9186), ADDITEM the count of the counted item gained (ADDITEM@0x271..0x287). Saved. |
| `0x8ca65` | money | med | investigation | The money (ギフル): INIT sets 3000 (INIT@0x28); ADDITEM turns an item's stock past 99 into money at the item's price G[0x5befe5 + 3 * item + 1] (ADDITEM@0x71..0xbd) and holds the money between -9999999 and 9999999 (ADDITEM@0x294..0x2ca), and COUNTLINK does nothing while it is below 0 (COUNTLINK@0x52). A scene writing a numbered save copies it into the shared profile's entry for the slot, G[0x7d6 + slot] (SC0000@0x1b72f..0x1b742). Saved. |
| `0x924ab` | recipes_made_total | high | investigation | ALCHEMY: makes in all (ALCHEMY@0xdc5). Saved. |
| `0x93475` | castle_command_power | high | investigation | COUNTLINK: 指揮力, ten times, from facility_command_bonuses (COUNTLINK@0x2a, @0xcf). Saved, rebuilt. |
| `0x93476` | castle_income | high | investigation | COUNTLINK: the day's income, ten times, from facility_incomes less facility_upkeep (COUNTLINK@0x25..0xba); ADDPROG adds a tenth of it a day to the money G[0x8ca65] (ADDPROG@0x153..0x189). Saved, rebuilt. |
| `0x93486` | castle_link_bonus | high | investigation | COUNTLINK: LKINIT's G[0x707f64 + link] times each link's count (COUNTLINK@0x501..0x516); CALCREVISE adds a tenth to a unit's G[0x62a84 + unit] (CALCREVISE@0x1a4..0x1b9). Saved, rebuilt. |
| `0x934c4` | castle_unit_count | med | investigation | The entries of castle_units (REIGN@0x1ecd, SETREIGNTEX@0xe9; REIGN@0x3a and @0x211f clear it). Saved. |
| `0xa40e0` | degree_points | med | investigation | The 女神's points: CALCDR@0x0..0xb7 holds them at the highest degree_thresholds and works current_degree out of them; ADDDP writes them. Saved. |
| `0xdeb90` | castle_capture_bonus | high | investigation | COUNTLINK: 捕獲上限, ten times, from facility_capture_bonuses (COUNTLINK@0x2f, @0xe4). Saved, rebuilt. |
| `0xdeb92` | castle_defense_level | high | investigation | COUNTLINK: 防衛LV, ten times, from facility_defense_bonuses (COUNTLINK@0x39, @0x10e). Saved, rebuilt. |
| `0xdeb93` | castle_skill_rate_bonus | high | investigation | COUNTLINK: スキル発動率 in tenths of a percent (COUNTLINK@0x3e, @0x123); CALCREVISE adds a tenth to a unit's G[0x71ce6 + unit] (CALCREVISE@0x1c0..0x1d5). Saved, rebuilt. |
| `0xf7fe9` | recipes_unlocked_and_made | med | investigation | ALCHEMY: the recipes both unlocked and made, counted on leaving (ALCHEMY@0x4013..0x405f). Saved. |
| `0xf7fed` | castle_skill_physical_bonus | high | investigation | COUNTLINK: スキルの物攻, ten times (COUNTLINK@0x43, @0x138). Saved, rebuilt. |
| `0xf7fee` | castle_skill_magic_bonus | high | investigation | COUNTLINK: スキルの魔攻, ten times (COUNTLINK@0x48, @0x14d). Saved, rebuilt. |
| `0xf8080` | scjump_priority | high | investigation | The priority of the scene a single-scene SCJUMP rule chose: a rule holds only while its priority is below it, and sets it (SCJUMP@0xe3..0xfb); for context 15 a rule queues while it is not below 0, and the first sets it to 0 and empties the queue (SCJUMP@0x648c..0x64ad). SETADVFLAG sets 0x7fffffff (SETADVFLAG@0x38). Not saved. |
| `0xf8469` | scjump_facility_priorities | high | investigation | The priority of each scjump_facility_scenes slot: a context-12 rule holds only while its priority is below it, and sets it (SCJUMP@0x253a..0x2548); SETADVFLAG fills 0x7fffffff (SETADVFLAG@0x5e). Not saved. |
| `0xf8851` | scjump_character_priorities | high | investigation | The priority of each scjump_character_scenes slot, as scjump_facility_priorities is for context 12; SETADVFLAG fills 0x7fffffff (SETADVFLAG@0x84). Not saved. |
| `0x10e3ac` | cg_seen_percent | high | investigation | SETMEMOIR: 100 x cg_seen_count / cg_entry_count (SETMEMOIR@0x165..0x173); CGMODE draws it (CGMODE@0xee0). Not saved. |
| `0x10e3ad` | cg_seen_count | high | investigation | SETMEMOIR: the gallery's unlocked entries (SETMEMOIR@0x122); CGMODE draws it (CGMODE@0xeb1). Not saved. |
| `0x10e3ae` | cg_entry_count | high | investigation | SETMEMOIR: the gallery's entries (SETMEMOIR@0x15b); CGMODE draws it (CGMODE@0xed1). Not saved. |
| `0x121c2f` | cg_page_seen_counts | high | investigation | SETMEMOIR: the unlocked entries of each tab's page (SETMEMOIR@0x105..0x11b). Not saved. |
| `0x121f4f` | cg_page_entry_counts | high | investigation | SETMEMOIR: the entries of each tab's page (SETMEMOIR@0x13e..0x154). Not saved. |
| `0x122519` | replay_seen_percent | high | investigation | SETMEMOIR: 100 x replay_seen_count / replay_entry_count (SETMEMOIR@0x21c..0x22a); HMODE draws it (HMODE@0x12ed). Not saved. |
| `0x12251a` | replay_seen_count | high | investigation | SETMEMOIR: the unlocked replays (SETMEMOIR@0x208); HMODE draws it (HMODE@0x12be). Not saved. |
| `0x12251b` | replay_entry_count | high | investigation | SETMEMOIR: the replays (SETMEMOIR@0x20f); HMODE draws it (HMODE@0x12de). Not saved. |
| `0x12272e` | music_unlocked_percent | high | investigation | SETMEMOIR: 100 x music_unlocked_count / music_track_count (SETMEMOIR@0x2a0..0x2ae). Not saved. |
| `0x12272f` | music_unlocked_count | high | investigation | SETMEMOIR: the unlocked tracks (SETMEMOIR@0x28f). Not saved. |
| `0x122730` | music_track_count | high | investigation | SETMEMOIR: the tracks (SETMEMOIR@0x296); MMODE pages by it (MMODE@0x11a, @0x6a1). Not saved. |
| `0x14c898` | world_map_listed_count | high | investigation | How many areas world_map_listed_areas holds: ALLMAP@0xca6 sets 0 and adds one for each area it lists (ALLMAP@0xd46..0xd7d). Not saved. |
| `0x14c8fe` | ornament_list_count | high | investigation | SETORN: the entries of ornament_list (SETORN@0x5, @0x7c). Not saved. |
| `0x546dff` | join_count | med | investigation | How many of join_unit_ids UNITECH adds (UNITECH@0x10). Not saved. |
| `0x546e04` | item_count_in_work | high | investigation | The count ADDITEM gives of item_in_work; the scenes set it (ADDITEM, SC1800). Not saved. |
| `0x6c477e` | drill_fitting_units | high | investigation | CHECKFIT: the stock of units that fit drill_in_play (CHECKFIT@0x5, @0x93..0x9a). Not saved. |
| `0x6da5f3` | condition_level_in_work | med | investigation | The level ADDILLSUB adds of condition_in_work (ADDILLSUB@0x4c, @0x77; CALCILL@0x4a). Not saved. |
| `0x6f341a` | battle_exp_award | high | investigation | The experience COMMITBTL works out for the fight it commits: 0 first (COMMITBTL@0x5), then, unless it leaves before, the opponent's unit_exp_rewards × a percentage by the level gap / 100, at least 1 (COMMITBTL@0x1a9..0x311) (docs/amayui-data-tables.md, Items, skills and the battle: Experience). In a fight COMMITBTL passes it to experience_award_amount (COMMITBTL@0x329); FIELD's area attack adds (value − 1) / 2 + 1 of each target's (FIELD@0x82c2..0x82de). It is before ADDEXP's 努力家 bonus. Not saved. |
| `0x70154a` | castle_slot_count | high | investigation | REIGN: the castle cells numbered as slots (REIGN@0x1c5d..0x1cfd, comment BlockTotal=). Not saved. |
| `0x708023` | experience_award_amount | high | investigation | The experience ADDEXP adds, which its four callers set just before it (docs/amayui-data-tables.md, Items, skills and the battle: Experience): after a fight, battle_exp_award (COMMITBTL@0x329, system_mode 5); on the field (system_mode 4), an area attack's sum over its targets (FIELD@0x8302) or a skill's skill_exp_rewards (FIELD@0x71e9, @0x837a). ADDEXP goes on only for a character below its unit_level_caps and an amount above 0 (ADDEXP@0x6c..0x8f; a dependant's owner gets it), makes it half again for a battle slot with skill 50, 努力家 (ADDEXP@0xc9..0xe2), adds it to character_exp a level each 100 up to the cap, where the rest is lost (ADDEXP@0x16d..0x3d3), and sets it to 0 (ADDEXP@0x4b5). Not saved. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x4fe0` | scene_queue | high | investigation | The scenes to play, in order: each context-15 SCJUMP rule that holds appends its scene (SCJUMP@0x6470..0x64cc); SYSTEM4 plays them one by one (SYSTEM4@0x2cc..0x2f2). Ends right before scene_queue_count. Saved. |
| `0xa1ea` | scjump_facility_scenes | high | investigation | Context 12's scene for each castle facility, -1 for none: SETADVFLAG fills -1 (SETADVFLAG@0x57), a rule sets its slot (SCJUMP@0x254d). REIGN offers it when the player picks the facility, which the castle grid G[0xa2054] names, and plays it (REIGN@0xfc0..0x1011, @0x2cb7). The base rules use slots 1, 2, 4, 7, 9, 10, 12, 13, 32 and 34. Saved. |
| `0xa5d2` | scjump_character_scenes | med | investigation | Context 13's scene for each castle character, -1 for none: SETADVFLAG fills -1 (SETADVFLAG@0x7d), a rule sets its slot; REIGN walks its character list G[0x934c5] with it and plays one (REIGN@0x4fb..0x56b, @0x1561..0x1585, @0x2156). The base rules use slots 1 to 10 and 99. Saved. |
| `0xa9c1` | joystick_buttons | high | investigation | 0, 3, 2, 1, 4, 5, 6, 7, copied by SYSTEM4 (SYSTEM4@0x1e4) and mapped to the eight joystick buttons (SYSTEM4@0x1e9..0x20c). Saved; SYSTEM4 writes it again on every boot and load. |
| `0xb1bd` | world_area_states | high | investigation | By world area: bit 0 once opened, bit 1 open now, bit 2 its arrival scene played. ALLMAP clears all but bit 0 before it walks the AMINIT chain (ALLMAP@0xee..0x120, also AMINIT@0x0..0x32), and AMINIT sets 3 where the area's story flags hold. The map lists an area with bit 0 (kinds 3 and 4 need bit 1, ALLMAP@0xceb..0xd38); on arrival an area with bit 1 looks for a scene and gets bit 2 when one is queued (ALLMAP@0x15b..0x38f). Saved. |
| `0xb238` | stage_availability_bits | med | investigation | By stage: CHECKSTAGE@0x4a, @0x56 set bits 0 and 1 from the catalog's conditions (stage_required_story_flag_ids, stage_prerequisite_*). Saved. |
| `0xba08` | stage_cleared_flags | high | investigation | By stage: set at a clear (STAGECLEAR@0xb54). Picks the cleared row of STINIT's conditions, turn limit and required units; CHECKSTAGE's prerequisite reads it. Saved. |
| `0xbdf0` | stage_missions_achieved | med | investigation | By stage: 1 once every named mission of the stage but a mission_all_achieved_flags one is achieved; FIELD then achieves that one (FIELD@0x10b96..0x10cb3). SETLAND@0x9f, RESETLAND@0xcb and SELSTAGE@0x1ccc test it. Saved. |
| `0x25c00` | stage_hidden_cells_found | med | investigation | By stage: a bit per cell read with a cell's coordinates (check-bit, MVSEEK@0x589, DRAWOBJ@0x2ec); FIELD@0x7ae, @0x7e6, @0xca6b and CALCOCC@0x2a1 set them. MVSEEK lets units onto a found hidden terrain. Saved. |
| `0x3e2a0` | stage_object_use_counts | high | investigation | By stage and object slot: its uses (CHECKOBJ@0x1f against object_type_use_limits; SETOBJ@0x62 turns a used kind 41..44 into kind + 4); FIELD and $3$STAGECLOSE write it. Saved. |
| `0x4a5f0` | stage_object_owner_sides | high | investigation | By stage and object slot: the side that holds it; FIELD@0x87a starts a mode-1 object at stage_object_primary_param, and a capture changes it (FIELD@0x941e ..). The base tests (FIELD@0xcec0) and CALCOCC read it. Saved. |
| `0x56d7e` | floor_map | high | investigation | The live floor map, floor_map_template's layout: FIELD@0x6c8 copies the template in on a fresh entry, and the stage chains' SETLAND, DELLAND and RESETLAND change it. ATSEEK@0xe1, BOMBSEEK@0x4fb, BTL@0xf7, MVSEEK, DRAWMAP and SETROOM@0x90 read it. Saved. |
| `0x581ff` | floor_room_map | high | investigation | SETROOM@0x0..0x129: by cell [y][x], the number of the room it belongs to, a connected run of cells of floor_map. Saved. |
| `0x58645` | floor_room_count | high | investigation | SETROOM@0x31, @0xb0: how many rooms floor_room_map holds; SETHALLTEX@0x19 loops over them. Saved. |
| `0x5945a` | floor_room_hall_art_ids | high | investigation | SETROOM@0x27e..0x290: by room, the hall_art record placed in it; SETROOM@0x2c clears 901 cells. SETHALLTEX@0x27 loads each one's picture. Saved. |
| `0x5bd01` | field_bgm_id | med | investigation | FIELD@0x5ed: stage_bgm_id on a fresh entry; FIELD@0x65e restores stage_bgm_id from it when nonzero on a resumed floor, and FIELD@0x84df sets it from G[0x5bd03]. Saved. |
| `0x5bd02` | field_bgm_default_id | med | investigation | FIELD@0x5e8: stage_bgm_id on a fresh entry; FIELD@0x666 restores stage_bgm_id from it when field_bgm_id is 0. Saved. |
| `0x5bd04` | floor_map_template | high | investigation | MPINIT, the floor in play: the map in doubled coordinates, cell (x, y) at [2y][2x] and the connections between; a value is a terrain id (LAINIT), 0 nothing. SETFIELD@0x0 clears it and walks mpinit_chain_script_ids; FIELD@0x6c8 copies it into floor_map on a fresh entry. Rebuilt at every floor entry. Saved. |
| `0x5cd85` | floor_width | high | investigation | MPINIT: the floor's width in cells, 5..28; SETFIELD@0xc clears it. ADDEN, CALCOCC, DRAWMAP, DRAWMINIMAP, FIELD@0x67a and SETROOM bound their loops by it. Saved. |
| `0x5cd86` | floor_height | high | investigation | MPINIT: the floor's height in cells, 6..29 (SETFIELD@0x11). Saved. |
| `0x5cd88` | mission_states | high | investigation | By mission id: bit 0 open (CHECKMISSION@0x239..0x244), bit 1 achieved (CHECKMISSION@0x399..0x3a4, FIELD@0x10ca3), bit 16 paid (STAGECLEAR@0x9e8..0x9f3). STAGECLEAR pays the missions whose bits 0, 1 and 16 read 3 (STAGECLEAR@0x31b..0x334, @0x9c8..0x9e1). Saved. |
| `0x61c74` | slot_pictures | high | investigation | A battle slot's copy of unit_pictures (SETEN@0xfb..0x11b); FIELD, BTL and DRAWCH read it. Saved. |
| `0x61fc6` | slot_unit_ids | high | investigation | A battle slot's EBINIT unit (SETEN@0x0..0x7); BTL, CALCDMG@0x954, COMMITBTL@0x1a9 and the slot scripts read it. Saved. |
| `0x61ff8` | slot_stage_enemies | med | investigation | A battle slot's stage enemy record, 0 for none (SETEN@0xc..0x13 into current_slot_stage_enemy); 17 scripts read it. Saved. |
| `0x62156` | slot_levels | high | investigation | A battle slot's level (SETEN@0x157..0x21e): a unit keeps its own, raised to unit_start_levels; a stage enemy takes the start level, raised by the auto-level step (unit_auto_level_divisors, or the stage enemy's G[0x14dd9a]). COMMITBTL@0x1b5 and DRAWSTATUS read it. Saved. |
| `0x624da` | slot_stats | high | investigation | A battle slot's stats, from unit_base_stats (SETEN@0x122..0x142). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x629ee` | slot_current_points | high | investigation | A battle slot's current ＨＰ, ＳＰ and ＦＳ, whose greatest values are slot_stats' columns 10..12 (FIELD@0x815e..0x823b). BTL, RECOVER, USEITEM, SETEN and SETCH write it; COMMITBTL tests ＨＰ 0 for battle_outcome_bits (COMMITBTL@0xa, @0x2b). Saved. Columns: 0=hp, 1=sp, 2=fs. |
| `0x62d72` | slot_skill_flags | high | investigation | A battle slot's skills by skill id, 1 when it has the skill: CALCREVISE clears the row and sets them (CALCREVISE@0x75a..0xa2c). ADDEXP tests 50, 努力家 (ADDEXP@0xc9), COMMITBTL 99 (COMMITBTL@0x64f), MVSEEK and CHECKOBJ the skills a terrain or an object needs. Saved. |
| `0x6f0c2` | slot_party_costs | med | investigation | A battle slot's party cost, unit_party_costs at SETEN@0x2b..0x39. Saved. |
| `0x6f0f4` | slot_action_skill_ids | high | investigation | The skill a battle slot acts with, as SELACT sets it (SELACT@0x1a3, @0x6b9, @0xf08); 防御 is skill 1, and an attack with the weapon is 0 (アヴァロ's counter with 機軸鎚, 2026-11-29, the port). FIELD tests it for 強制転送 (416), 転送救助 (419) and 憑依融合 (421) (FIELD@0x709b..0x70b0, @0x7173) and gives an area attack's experience by its skill_categories 9 and 10 (FIELD@0x8259..0x828a); CALCBTPARAM and the battle routines read it. Saved. |
| `0x6f158` | slot_sides | high | investigation | A battle slot's side, the sides of stage_side_alliances: 1 is the player's (FIELD@0x53a sets slot 0's). FIELD, FELLOW, CALCOCC and DEBUGBTL write it. Experience goes only to a slot of side 1 (COMMITBTL@0x51..0xac, FIELD@0x71a5, @0x82e8, @0x8336). Saved. |
| `0x70382` | slot_move_routines | med | investigation | A battle slot's three move routines, unit_move_routines or the stage enemy's G[0x14ddb8] (SETEN@0x3e..0xc6); MVRTN and FIELD read them. Saved. |
| `0x70418` | slot_battle_routines | med | investigation | A battle slot's three battle routines, unit_battle_routines or the stage enemy's G[0x14de12] (SETEN@0x5c..0xf3); BTRTN and FIELD read them. Saved. |
| `0x71d7c` | roster_unit_ids | low | investigation | A roster entry's unit; CALCCC@0xeb walks entries 1..99 whose roster_flags bit 0 is set. Saved. |
| `0x72164` | roster_flags | low | investigation | Flags of a roster entry; CALCCC@0xd6..0xe4 tests bit 0. Saved. |
| `0x7254c` | character_levels | high | investigation | A character's level, 0 until it first joins (UNITECH@0xb6..0xec); CCINIT's level rules test it. Saved. |
| `0x725b0` | character_exp | med | investigation | A character's experience, 0 on the first join (UNITECH@0xf1..0xf8); ADDEXP, DRAWSTATUS and FELLOW read it. Saved. |
| `0x72614` | character_resistances | high | investigation | From unit_resistances on the first join (UNITECH@0x14b..0x16b), changed by class changes. Saved. |
| `0x72934` | character_stats | high | investigation | From unit_base_stats on the first join (UNITECH@0xfd..0x11d), changed by class changes and growth. Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x72e48` | character_stat_caps | high | investigation | From unit_stat_caps on the first join (UNITECH@0x124..0x144); 0 falls back to the global row G[0x510015] (CALCCC@0x1e8..0x218). Saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x73870` | character_party_costs | med | investigation | From unit_party_costs on the first join (UNITECH@0xcb..0xd9), changed by class changes; ORGANIZE and SETCH read it. Saved. |
| `0x738d4` | character_skills | high | investigation | From unit_skills on the first join (UNITECH@0x172..0x192), changed by class changes. Saved. |
| `0x73bf4` | character_learned_skill_flags | high | investigation | 1 per skill the character has learned: set from character_skills on the first join (UNITECH@0x199..) and by class changes (CALCCC@0x304). Saved. |
| `0x8c294` | character_class_change_state | high | investigation | Per character and CCINIT column: bit 0 once the rule fired, bit 1 when an event (CHECKDEGREE@0x89 for フィア's degrees) allows an event rule. FIELD@0xd946 and @0xddd3 copy it to and from G[0xd959e]; GAMESTART@0x9e4 and GAMECLEAR@0x10dc read it. Saved. |
| `0x8cebb` | item_stock | high | investigation | How many of each item the player holds: ADDITEM raises it to at most 99 (1 for category 1) and sells the rest (ADDITEM@0x86); GAMESTART reloads it from the shared profile for a new game from a cleared one (GAMESTART@0xcdf). Saved. |
| `0x8de5b` | item_known_flags | high | investigation | By item: 1 once the item is known, which INFOIT needs to show its name and details (INFOIT@0xf22, @0x1c51). ADDITEM sets it when the item is given (ADDITEM@0xf4..0x100), CHECKRECIPE for a recipe's four ingredients when it unlocks the recipe (CHECKRECIPE@0x298..0x2c2), and 22 scenes set it (SC0160@0xea79 ..); each stores it in the shared profile, unless G[0x708024] or G[0x708ad8] is set. Saved, and kept in the shared profile. |
| `0x90d3b` | equipment_growth_levels_reached | high | investigation | By item: the growth level reached; ALCHEMY adds the strengthen count (ALCHEMY@0xe28..0xe3d); CALCARM and DRAWTOOLTIP read it. Saved. |
| `0x91cdb` | recipe_unlocked_flags | high | investigation | By recipe: 1 once CHECKRECIPE unlocks it (CHECKRECIPE@0x253). GAMESTART loads it from the shared profile unless recipe_not_carried_flags (GAMESTART@0xaaa). Saved. |
| `0x920c3` | recipe_made_counts | high | investigation | By recipe: how many times it was made (ALCHEMY@0xda2..0xdb7). GAMESTART loads it from the shared profile unless recipe_not_carried_flags (GAMESTART@0xab4). Saved. |
| `0x9346d` | castle_resistance_bonuses | high | investigation | COUNTLINK: facility_resistance_bonuses x placed copies, by element (COUNTLINK@0x1b..0x226). Saved, rebuilt on entering REIGN. |
| `0x93477` | castle_gather_dig_levels | high | investigation | COUNTLINK: 採取LV and 発掘LV, ten times (COUNTLINK@0x11, @0x154..0x198). Saved, rebuilt. Columns: 0=gather, 1=dig. |
| `0x93479` | castle_link_stat_bonuses | high | investigation | COUNTLINK: LKINIT's thirteen stat bonuses G[0x707dde + 13 x link + k] times each link's count (COUNTLINK@0x4bb..0x4fe). Saved, rebuilt. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x93488` | castle_link_counts | high | investigation | COUNTLINK, by LKINIT link: the matched 3 x 3 windows (COUNTLINK@0x487..0x495). Saved, rebuilt. |
| `0x934a6` | castle_region_open_flags | high | investigation | By region: 1 once open. REIGN opens region 1 at once and each other region whose tests hold (REIGN@0x1d05..0x1e17); REIGN and SETREIGNTEX read it. Saved. |
| `0x934c5` | castle_units | med | investigation | The units standing in the castle: SETREIGNTEX loads each one's picture G[0x523b24 + 17 x unit + 7] as texture 600 + index (SETREIGNTEX@0xda..0x153), and REIGN marks each one's spot slot (REIGN@0x1ebe..0x1f35). Saved. |
| `0x93529` | castle_unit_slots | med | investigation | By the value of castle_cell_unit_spots (taken to be a unit id): the slot of that spot's cell (REIGN@0x2100..0x2117); REIGN reads it for each of castle_units (REIGN@0x1ee7..0x1f1d). Saved. |
| `0x9358e` | castle_layout_flags | med | investigation | By layout: bit 0 once SETGARDEN has filled the layout with CTINIT's fixed facilities (SETGARDEN@0xc1..0xc8; until then it puts every fixed cell in), bit 1 when the layout holds a facility that is not fixed (SETGARDEN@0x186..0x18d). Saved. |
| `0x935f2` | castle_layouts | med | investigation | By layout and slot: the facility placed at the slot (SETGARDEN@0xab..0xb6, @0x12c..0x157). SETGARDEN rebuilds the placed counts and the cell grids from the layout in play. Saved. |
| `0xa2054` | castle_cell_facilities | high | investigation | SETGARDEN, by cell 38 x y + x: the facility standing on the cell, over its whole footprint (SETGARDEN@0x1e8..0x1f3), rebuilt on each entry. COUNTLINK, DRAWPLANT and REIGN read it. Saved. |
| `0xa2b9c` | castle_cell_facility_slots | high | investigation | SETGARDEN, by cell: the layout slot of the facility standing on the cell (SETGARDEN@0x206..0x211, @0x238); DRAWPLANT draws a facility at the cell whose value is the slot itself (DRAWPLANT@0xc1..0xda). Saved. |
| `0xa3140` | facility_owned_counts | high | investigation | By facility: copies owned, raised by ADDPLANT (ADDPLANT@0x16..0xdd) and ALCHEMY; read by REIGN, SELPLANT, ALCHEMY, CHECKRECIPE. GAMESTART loads it from the shared profile for facilities of a kind above 0 (GAMESTART@0xaf3). Saved. |
| `0xa3528` | facility_placed_counts | high | investigation | By facility: copies placed in the layout in play, rebuilt by SETGARDEN (SETGARDEN@0xcd, @0x15c..0x16a); COUNTLINK, ADDPROG and SETREIGNTEX read it. GAMESTART loads it from the shared profile (@0xafd). Saved. |
| `0xa3910` | facility_seen_flags | high | investigation | By facility: 1 once gained or placed (ADDPLANT@0xfe, SETGARDEN@0x2a0), stored in the shared profile; INFO loads it (INFO@0x93f). Saved. |
| `0xa40e2` | speaker_named_flags | high | investigation | 1 once a speaker has spoken under name form 0: the speaker routine sets it and stores it in the shared profile (SC0000@0x1c4a9..0x1c4df, unless G[0x708024], G[0x708ad6], G[0x708ad7] or G[0x708ad8] is set); CONFIG2@0x10a7..0x10b5 loads it to show a voice setting's name. Saved. Kept in the shared profile. |
| `0xa44ca` | scene_seen_flags | high | investigation | Seen scenes by number, kept in the shared profile: set and stored after a scene by the pass (SYSTEM4@0x6dc..0x6ef), NOVEL (@0x407) and HMODE (@0xfda). INFO loads all 10000 (INFO@0x538..0x55f); the glossary's and profiles' conditions read condition v as scene v - 1 (INFOVO@0xb1a, INFOCH@0xca7, INFO@0x633, @0x735). Saved. |
| `0xa6bda` | unit_seen_flags | med | investigation | One flag per unit, kept in the shared profile: INFO@0x803..0x80a loads the listed units'; BTL, FIELD, INFOEN and INFOIT read it. Where it is set is not read. Saved. Kept in the shared profile. |
| `0xa6fc2` | skill_known_flags | high | investigation | By skill: 1 once the skill is known, which INFOSK needs to show its name and details (INFOSK@0xe4d, @0x1665). ADDSKILL sets it with the skill's bundled skills (ADDSKILL@0xff..0x166), ADDITEM for an item's skills (ADDITEM@0x13b..0x14e), and CALCCC for a class change's skills and their linked skills (CALCCC@0x337..0x3a5); each stores it in the shared profile. Saved, and kept in the shared profile. |
| `0xdc47f` | drill_states | high | investigation | By character and drill, 100 x character + drill: bit 0 listed (REACH@0x1b95), bit 1 done (REACH@0xd92); CALCREVISE adds the bonuses of the done ones (CALCREVISE@0x21d..0x236). Saved. |
| `0xdef7c` | objective_states | high | investigation | By objective id. SETFATE, run by every scene pass (SYSTEM4@0x6f3) and GAMESTART (@0x14bb), recomputes bit 0 while bits 1 and 2 are clear, and while only bit 0 is set sets bit 1 or else bit 2 from their flags (SETFATE@0x32..0x8c). INFOFA lists those with bit 0 and stamps bit 1 and bit 2 apart (INFOFA@0x876, @0x10f2..0x115a). FIELD copies it into G[0xda53e] and back (FIELD@0xd962, @0xddf6). Saved. |
| `0xdf364` | stage_enemy_defeated | high | investigation | By stage and enemy slot: FIELD@0xaeef records a defeat; FIELD@0x5b76 leaves a slot with stage_enemy_excluded_runs_mask bit 2 out once set. Saved. |
| `0xe68b2` | objective_read_flags | high | investigation | INFOFA sets the flag of each objective it listed when it closes (INFOFA@0x13df..0x140f) and marks an open objective without one as new (INFOFA@0x10a2..0x10e1). Saved. |
| `0xe9b7a` | stage_visited_flags | high | investigation | By stage: FIELD@0x269 and SELSTAGE@0x779 set it; INFOEN@0xeac shows a stage's name only once it is set. Saved. |
| `0xea7fa` | recipe_unlocked_when_left | med | investigation | By recipe: recipe_unlocked_flags as they were when the workshop was last left (ALCHEMY@0x400c), for the new marks. Saved. |
| `0xeabe2` | floor_cell_hall_art_ids | high | investigation | SETROOM@0x26b..0x276: by cell [y][x], the hall_art record placed on the cell itself (hall_art_cell_only). SETHALLTEX@0x88 and DRAWMAP@0x153b read it. Saved. |
| `0xeafe2` | castle_recovery_percents | high | investigation | COUNTLINK: HP, SP and FS recovery in percent, from facility_recovery_bonuses (COUNTLINK@0x16, @0x19b..0x1df). Saved, rebuilt. Columns: 0=hp, 1=sp, 2=fs. |
| `0xf7943` | facility_production_progress | high | investigation | By facility: days of production towards the next yield; ADDPROG adds the days and keeps the remainder (ADDPROG@0x65..0x116). Saved. |
| `0xf800f` | sound_channels | med | investigation | 0, 4, 5, 7, copied by SYSTEM4 from its inline array (SYSTEM4@0x1a5). Not saved; SYSTEM4 writes it on every boot and load. |
| `0xf8023` | scene_graphic_element_numbers | med | investigation | INIT2's graphic element numbers of a scene's layers: 101000, 101020, 101100, 101120, 101140, 101160, 101180, 101200, 101220, 101240, 101260, 103000 (INIT2@0x0..0x37); 8537 reads; SYSTEM4 erases from the first (SYSTEM4@0x381..0x388). Not saved. |
| `0xf8c48` | quad_alphas | med | investigation | A quad's four vertex alphas, 255 each (INIT2@0x78); 1688 reads. Not saved. |
| `0xf8c4c` | quad_colours | med | investigation | A quad's four vertex colours, 0xffffff each (INIT2@0x7d); 1688 reads. Not saved. |
| `0xf8fa9` | scene_script_ids | high | investigation | SCINIT: the script that plays each scene, a packed script id (115 is SC0000.BIN; an append's scenes carry its selector in the top byte). 884 scenes, 0 to 6876: 741 base, 31 $1$, 6 $2$, 70 $3$, 14 $4$, 22 $5$; 175 scripts. Only the scene pass reads it (SYSTEM4@0x32e). Not saved. |
| `0xfb6b9` | scene_offer_contexts | high | investigation | SCINIT: the SCJUMP context, 1 to 15, whose rules offer the scene; for 1122 of the 1151 pairs of a rule and its scene it is the rule's context. No script reads it. Not saved. |
| `0x1004d9` | scene_over_screen_flags | high | investigation | SCINIT: 1 on a scene played over the walker's screen (373 scenes, 2500 to 6876: 307 base, 14 $1$, 32 $3$, 9 $4$, 11 $5$). ALLMAP, REIGN and FIELD copy it into scene_over_screen after a walk (ALLMAP@0x18ae, REIGN@0x3d19, FIELD@0x10d33); REIGN@0xee tests it on entry. Not saved. |
| `0x102be9` | scene_marks | med | investigation | SCINIT: column 0 a character, 1 to 99, whose face REIGN draws on the castle map for the scene it holds (through G[0xd9d6e + 1000 + c] and G[0x14a509 + c], REIGN@0x2e6c..0x2f11); column 1 an icon 1 to 5 from texture 0x49 (REIGN@0x2f18..0x2f74). 174 scenes, 1486 to 6141. Not saved. |
| `0x107a0c` | cg_gallery_pictures | high | investigation | CGINIT: 0 the CG (EV….AGF), 1 its thumbnail (EVT….AGF), 2 the save picture (EVM….AGF, 430 entries). CGVIEWER draws 0 and 1 (CGVIEWER@0x10c4..0x1440), SETMEMOIR unlocks by 0 (SETMEMOIR@0xaf); while the CG on show, G[0xa9ba], is an entry's column 0, SAVE and 339 scene scripts make the slot's 320 x 180 thumbnail from its column 2 (SAVE@0x106a..0x1165, SN0000@0x2f3d..0x3025). 1270 entries, 1 to 1270: 1138 base, 11 $1$, 43 $3$, 23 $4$, 55 $5$. Not saved. |
| `0x109d34` | cg_gallery_tabs | high | investigation | CGINIT: the entry's tab, 1 to 8 for the base table, 21, 23, 24 and 25 for the appends (SETMEMOIR@0x5e, CGVIEWER@0xc4d). Not saved. |
| `0x10a8ec` | cg_gallery_pages | high | investigation | CGINIT: the entry's page in its tab, 1 to 20 (SETMEMOIR@0x6c, CGVIEWER@0xc5b). Not saved. |
| `0x10b4a4` | cg_gallery_slots | high | investigation | CGINIT: the entry's place on the page, 1 to 31; SETMEMOIR leaves an entry with 0 out (SETMEMOIR@0x50, @0x81; CGVIEWER@0xc3f). Not saved. |
| `0x10c05c` | cg_view_offset_x | med | investigation | CGINIT's block: CGVIEWER places the picture at minus it across (CGVIEWER@0x198d..0x19b3). No record writes it. Not saved. |
| `0x10cc14` | cg_view_offset_y | med | investigation | CGINIT: CGVIEWER places the picture at minus it down (CGVIEWER@0x19a0..0x19b3); only entry 1079 has one, 300. Not saved. |
| `0x10d7cc` | cg_gallery_alt_unlocks | high | investigation | CGINIT: a second picture that unlocks the entry when its CG is not unlocked (CIC…B.AGF, CS….AGF; six base entries, 561 to 900) (SETMEMOIR@0xc6..0xe9). Not saved. |
| `0x10e384` | cg_tab_sheets | high | investigation | The CG gallery's tab pictures, SO041A to SO041H for tabs 0 to 7 (INIT2@0x20d..0x230), $1$SO041A at 20, $3$, $4$ and $5$SO041A at 22 to 24 (the drivers); CGMODE reads tabs 0 to 39 (CGMODE@0xb26..0xb34, @0x1088). Not saved. |
| `0x10e3af` | cg_gallery_grid | high | investigation | SETMEMOIR: the entry at [tab - 1][100 x (page - 1) + slot - 1], the first id to claim the cell, -1 when neither its CG nor its alternative is unlocked (SETMEMOIR@0x0..0x13e). Not saved. |
| `0x122271` | replay_entries | high | investigation | SPINIT: a replay script (SP….BIN, 26) or a movie (OP.MPG, ED.MPG and a third ED movie, page 30), at 8 x page + slot. 29 entries: 23 base (pages 0, 1, 2, 30), 2 $3$ (page 22), 1 $4$ (23), 3 $5$ (24). HMODE plays it (HMODE@0x104e) or calls it (@0xdbd..0xdc8); SETMEMOIR checks it is unlocked (SETMEMOIR@0x1e1..0x1ec). Not saved. |
| `0x1223b1` | replay_kinds | high | investigation | SPINIT: 1 a movie, 2 a replay script; HMODE branches on it (HMODE@0x907..0x926). Not saved. |
| `0x1224f1` | replay_page_sheets | high | investigation | The replay room's page pictures, SO042A to SO042C for pages 0 to 2 and SO042Z for 30 (INIT2@0x235..0x244), $3$, $4$ and $5$SO042A for 22 to 24 (the drivers); HMODE reads pages 0 to 39 (HMODE@0x9f3..0xa01, @0x14e1). Not saved. |
| `0x12251c` | replay_seen_flags | high | investigation | SETMEMOIR: 1 for each replay unlocked in the catalog (SETMEMOIR@0x1f8..0x203); HMODE reads it (HMODE@0x8e5, @0x156f). Not saved. |
| `0x12265c` | music_unlock_resources | high | investigation | MUINIT: the catalog resource that unlocks the track (BGM….OGG for 33; the scripts OP.BIN, ED.BIN and a second ED script for 3) (SETMEMOIR@0x262..0x277). 36 tracks, 1 to 36, base only. Not saved. |
| `0x1226c0` | music_bgm_numbers | high | investigation | MUINIT: the BGM MMODE plays for the track (MMODE@0x636, @0x6de, @0x74b, @0x7c6). Not saved. |
| `0x122724` | music_page_sheet | high | investigation | The music room's page picture, SO043A (INIT2@0x249), which MMODE sets as texture 0x52 (MMODE@0x800). Not saved. |
| `0x122731` | music_unlocked_tracks | high | investigation | SETMEMOIR: the track at each position when it is unlocked, 0 otherwise (SETMEMOIR@0x283..0x28a); MMODE plays from it (MMODE@0x62f, @0x6c4). Not saved. |
| `0x122795` | room_guide_character_ids | high | investigation | EUINIT: the extras room guide's character (20, 2, 25 for guides 1 to 3: base, $1$, $3$), whose voice setting ROOM reads (G[0x52a49c + c], G[0x14acdc + c], ROOM@0x6a3..0x732). ROOM draws only among guides with one (ROOM@0x31..0x6a). Not saved. |
| `0x12279f` | room_guide_weights | high | investigation | EUINIT: the guide's chance, 50, 50, 30: ROOM draws a guide by them (random-modulo, ROOM@0x3f..0xc3) when game_cleared_bits is set, and takes guide 1 otherwise. Not saved. |
| `0x1227a9` | room_guide_pictures | high | investigation | EUINIT: the guide's picture (CS020BAF.AGF, $1$CS002CAS, $3$CS025AAD), centred on x 280 and standing on the screen's bottom edge (ROOM@0x789..0x7a5, @0x8b4..0x8de). Not saved. |
| `0x1227b3` | room_guide_voices | high | investigation | EUINIT: five voices a guide (EUA0088.OGG to EUA0092.OGG; $1$FIA…E, $3$YUE…); ROOM plays the one its local 0x112 names (ROOM@0x691..0x764). Not saved. |
| `0x1227e6` | objective_sort_keys | high | investigation | FAINIT: INFOFA lists the objectives from the highest key down (INFOFA@0x82f..0x8b3). 137 objectives, 1 to 242: 102 base, 10 $1$, 12 $3$, 6 $4$, 7 $5$. Not saved. |
| `0x122bce` | objective_required_flags | high | investigation | FAINIT: up to three conditions v, each the played flag v - 1, all 1 for bit 0 of objective_states (SETFATE@0xbe..0xf7); five objectives name two. Not saved. |
| `0x123786` | objective_forbidding_flags | high | investigation | FAINIT's block: conditions any of which keeps bit 0 clear (SETFATE@0x118..0x151); no record writes it. Not saved. |
| `0x12433e` | objective_bit2_required_flags | med | investigation | FAINIT: the flags bit 2 of objective_states requires (SETFATE@0x25b..0x299), the scene that completes the objective; every objective has one. Not saved. |
| `0x124ef6` | objective_bit2_forbidding_flags | high | investigation | FAINIT's block: the flags that keep bit 2 clear (SETFATE@0x2ba..0x2f1); no record writes it. Not saved. |
| `0x125aae` | objective_bit1_required_flags | high | investigation | FAINIT: the flags bit 1 of objective_states requires (SETFATE@0x184..0x1c2); 65 objectives, eight flags, 2214 for 47. Not saved. |
| `0x126666` | objective_bit1_forbidding_flags | high | investigation | FAINIT's block: the flags that keep bit 1 clear (SETFATE@0x1e3..0x21a); no record writes it. Not saved. |
| `0x127220` | option_item_tabs | high | investigation | OPINIT1: the tab an item shows on, 1 to 6, at 100 x page + item (CONFIG1@0x12d5); tab 5 is page 31's, which CONFIGCV shows. 63 items on pages 1 to 4, 6 to 13 and 31, base only. Not saved. |
| `0x1281c0` | option_item_sort_codes | high | investigation | OPINIT1: the item's order in its page; CONFIG1 sorts by page order x 0x10000 + this (CONFIG1@0x1303..0x133e). Not saved. |
| `0x129160` | option_item_controls | high | investigation | OPINIT1: the item's control at 200 x page + item: 5 a two-state switch (39 items), 1 a slider (11), 2 the master volume (1), 3 a volume slider (3), 4 a font choice (5); CONFIG1 branches on it, 1 to 6 (CONFIG1@0x147a..0x17f7). Page 31's items have none. Not saved. |
| `0x12b0a0` | option_item_gauge_styles | high | investigation | OPINIT1: the slider's picture row, 1 to 4, at 200 x page + item (CONFIG1@0x2980, CONFIGCV@0xc86). 19 items. Not saved. |
| `0x12cfe0` | option_item_minimums | high | investigation | OPINIT1's block: the slider's lowest value at 200 x page + item, read by CONFIG1 (@0xfbd, @0x122d); no record writes it. Not saved. |
| `0x12ef20` | option_item_maximums | high | investigation | OPINIT1: the slider's highest value, 100, 255, 1000 or 10000 (CONFIG1@0x1035, @0x1222). Not saved. |
| `0x130e60` | option_item_steps | high | investigation | OPINIT1: the slider's step, 1, 10 or 100 (CONFIG1@0xfde, @0x104f). Not saved. |
| `0x132da0` | option_page_orders | high | investigation | OPINIT2: the order of pages 1 to 4 and 6 to 13, 10 to 120; CONFIG1 sorts the items by it (CONFIG1@0x1303). Not saved. |
| `0x132dca` | new_game_option_kinds | high | investigation | GSINIT: 1 the difficulty (option 1), 2 a carry-over (11, 12), 3 a switch (21 to 23); GAMESTART sorts by it (GAMESTART@0x694) and INFOFA shows the setting by it (INFOFA@0xe0b..0xe9d). 6 options, base only. Not saved. |
| `0x132de8` | new_game_option_help_scripts | high | investigation | GSINIT: the script that writes the option's help, GSMES (0x4cd3) for all six; GAMESTART calls it when the cursor moves (GAMESTART@0x13cd..0x140f). Not saved. |
| `0x132e07` | glossary_sort_keys | high | investigation | VIINIT: INFOVO's order (sort-indices-by-key-sum, INFOVO@0x7c7). 30 entries, 1 to 31 without 20, base only. Not saved. |
| `0x1331ef` | glossary_line_conditions | high | investigation | VIINIT: six conditions a line, ten lines, at 6 x line + k: a line shows when its first is 0 or a scene it names is seen (condition v is scene v - 1) (INFOVO@0xa8e..0xb30); the entry opens by its first line's (INFO@0x5c3..0x652). Not saved. |
| `0x141c4f` | glossary_pictures | high | investigation | VIINIT: the entry's picture, VI….AGF, VI000.AGF where 0 (INFOVO@0xb5c..0xb85). Not saved. |
| `0x142038` | profile_sort_keys | high | investigation | CIINIT's block: what INFOCH sorts the profiles by (INFOCH@0x876); no record writes it. Not saved. |
| `0x142420` | profile_line_characters | med | investigation | CIINIT: the profile's character, written at each line; only column 0 is read: the profile opens only once G[0xa40e2 + c], from the shared profile, is set (INFO@0x75e..0x79f). 32 of the 35 profiles have one. Not saved. |
| `0x143f78` | profile_line_conditions | high | investigation | CIINIT: three conditions a line, seven lines, at 3 x line + k: a line shows when its first is 0 or a scene it names is seen (INFOCH@0xc1b..0xcbd); the profile opens by its first line's (INFO@0x6c5..0x754). Five profiles, between 24 and 31, have any. Not saved. |
| `0x149180` | profile_pictures | high | investigation | CIINIT: the character's picture (CS….AGF, four VIC….AGF), drawn when the profile is open (INFOCH@0xa1d..0xa47). Not saved. |
| `0x149569` | battle_info_sort_keys | high | investigation | BIINIT: INFOBA's order (sort-indices-by-key-sum, INFOBA@0x7c7). 116 topics, 1 to 127, base only. Not saved. |
| `0x149951` | battle_info_pictures | high | investigation | BIINIT: the topic's picture, BI….AGF (INFOBA@0xa91..0xaad). Not saved. |
| `0x149d39` | speaker_history_pictures | med | investigation | CNINIT: two pictures a speaker (62 speakers); HISTORY draws column 0 for a logged line whose name form was below 4 and column 1 for forms 4 and 5 (HISTORY@0x143c..0x149c). Not saved. |
| `0x14a509` | unit_ct_pictures | med | investigation | EBINIT (on CNINIT's grid): a CT###A.AGF picture for 32 ids, written before the unit's sort key; $4$EBINIT writes it for 94, a speaker with no unit. DRAWCHP@0x1063, REIGN@0x2eb7, SELACT@0xdbb and SELBOMB@0xc3a read it by a unit taken through G[0xd9d6e]. Not saved. |
| `0x14a8f1` | voice_setting_name_colors | high | investigation | CVINIT: the default name colour of a voice setting (0xffffff; アヴァロ 0xffe100); the table's leader. INITCONFIG4@0x3d..0x68 copies it, or −1 where it is 0, into voice_name_colors; INIT2@0x24f..0x2b0 fills a −1 again where CVINIT has a colour; CONFIGCV@0x5bf resets a setting's colour to it. Not saved. |
| `0x14acdc` | speaker_voice_characters | high | investigation | CNINIT: the voice character a speaker (a unit id) speaks as, the index of voice_settings_by_character: the speaker itself except 11, 12 → 10, 98 → 1, 312 → 306, 368 → 2, 499 → 492, $2$'s 97 → 2, $3$'s 95 → 9 and 96 → 25; the table's leader. Every scene's speaker routine reads it (SC0000@0x20b3, @0x1c509; 348 scripts). Not saved. |
| `0x14b0c4` | voice_settings_by_character | high | investigation | CVINIT: the voice setting of a voice character (speaker_voice_characters' value): setting r writes cell voice_setting_speakers[r] = r (CVINIT@0xb4..0xb9: setting 4 アヴァロ writes G[0x14b0c5] = 4); 0 sends the speaker to a generic setting by sex. Read at SC0000@0x20ba by every scene (349 scripts); init_layout reports it at G[0x14b0c1]. Not saved. |
| `0x14b4ac` | voice_setting_speakers | high | investigation | CVINIT: the speaker of voice setting r (1..565; settings 4..29): CONFIG2@0x1099..0x10cd loads speaker_named_flags[speaker] from the shared profile and shows label column 0 and picture column 0 once the speaker has been named, else column 1; CONFIGCV@0x7e6 reads it. Not saved. |
| `0x14b894` | voice_setting_sort_keys | high | investigation | CVINIT: the order of the voice page (CONFIG2@0x1042, sort-indices-by-key-sum over 1,000). Not saved. |
| `0x14bc7c` | voice_setting_sample_voices | high | investigation | CVINIT: the sample voice CONFIG2@0xfe4 and CONFIGCV@0x608 play at the setting's volume (setting 4: AVA0026.OGG). Not saved. |
| `0x14c064` | voice_setting_pictures | high | investigation | CVINIT: the setting's picture, column 0 once its speaker is named and column 1 before (CONFIG2@0x13d6..0x1408); CONFIG2@0x1074 lists a setting only when column 0 is set. Not saved. |
| `0x14c834` | world_map_listed_areas | high | investigation | ALLMAP's list of the areas it shows, in the order of world_area_sort_keys (ALLMAP@0xca6..0xd4b); read at ALLMAP@0xb2e, @0x11f9, @0x15b9. Not saved. |
| `0x14c89a` | ornament_list | high | investigation | SETORN: the ornaments shown, in order (SETORN@0x70..0x7c); DRAWORN draws them. Not saved. |
| `0x14c8ff` | ornament_timers | med | investigation | DRAWORN, by list index: the time left before the next run, counted down by 16 a frame (DRAWORN@0x29..0x37, @0x2ce..0x2ee). Not saved. |
| `0x14c963` | world_area_pictures | high | investigation | AMINIT2: the area's picture on the world map; an append's carries its layer in the top byte ($1$ 0x1000172, $5$ 0x5000004). ALLMAP@0x1205, MOVERUIN@0x20d and SHOWALLMAP@0xee, @0x103 draw it. Not saved. |
| `0x14c9c7` | world_area_sort_keys | high | investigation | AMINIT (on demand, the chain ALLMAP walks): the area's place in the map's list, 10 x id for each of the base's 39 areas, none for the appends' (AMINIT@0x3a ...). ALLMAP@0xcab sorts the 100 areas by it. Not saved. |
| `0x14ca2b` | world_area_kinds | high | investigation | AMINIT2: the area's kind: 1 a labyrinth (28 areas), 2 a town (32, 36, 44, 51), 3 the castle (areas 1 to 10), 4 水闘獣の針団 (21 to 23). Choosing a kind 3 area sets mode 3, REIGN (ALLMAP@0xb67..0xbaf); any other runs SELSTAGE, with the destination as the labyrinth in play for kind 1 (ALLMAP@0xbb3..0xbdc); a kind 4 area offers the studio and two shop choices (SELSTAGE@0x1354..0x13ee). The map lists kinds 3 and 4 only while open now (ALLMAP@0xcdd..0xd38). Not saved. |
| `0x14ca8f` | world_area_destinations | high | investigation | AMINIT (on demand): where the area leads: for a kind 1 area its labyrinth, which ALLMAP copies into the labyrinth in play G[0xb228] (ALLMAP@0xbc8) and matches against the stages' labyrinths on arrival (ALLMAP@0x217); for areas 21 to 23 the shop 2, which SELSTAGE@0x13cf copies into the shop in play G[0x6c60e9]. 32 written (base 26, $1$ 2, $3$ 3, $5$ 1), 2 to 80; town 51's 23 has no reader. Not saved. |
| `0x14caf3` | world_area_map_x | high | investigation | AMINIT2: the area's x on the world map, 150 to 1140 (ALLMAP@0x3d3, @0xd5e, @0x102a; MOVERUIN@0x150 ...; SHOWALLMAP). ALLMAP's label_1012 scrolls the map to x - 0x280. Not saved. |
| `0x14cb57` | world_area_map_y | high | investigation | AMINIT2: the area's y on the world map, 150 to 2040 (ALLMAP@0x3e1, @0xd71, @0x1038; MOVERUIN@0x134 ...; SHOWALLMAP). ALLMAP's label_1012 scrolls the map to y - 0x168. Not saved. |
| `0x14cbbb` | world_area_unused_values | med | investigation | AMINIT@0x35 writes 1 for area 1 only, the seventh array of the area grid; no script reads it. Not saved. |
| `0x14cc1f` | ornament_pictures | high | investigation | WDINIT: the ornament's picture, loaded by SETORN as texture 400 + list index (SETORN@0x3c..0x69); an id without one is skipped. 41 ornaments: base 37, $2$ 14, $3$ 16, $4$ 18, $5$ 19. Not saved. |
| `0x14cc83` | ornament_widths | high | investigation | WDINIT: the width drawn (DRAWORN@0x7e..0x9a). Not saved. |
| `0x14cce7` | ornament_heights | high | investigation | WDINIT: the height drawn (DRAWORN@0x85). Not saved. |
| `0x14cd4b` | ornament_frame_columns | med | investigation | WDINIT: the frame columns, the last argument of both animations (DRAWORN@0x1d5, @0x24e). Not saved. |
| `0x14ce13` | ornament_frame_counts | high | investigation | WDINIT: the frame count; 0 a still picture (DRAWORN@0xf7, @0x1b9). Not saved. |
| `0x14ce77` | ornament_animation_lengths | high | investigation | WDINIT: the animation's length; a frame lasts this divided by ornament_frame_counts (DRAWORN@0x1b2..0x1c0). Not saved. |
| `0x14cedb` | ornament_scales | high | investigation | WDINIT: the scale in percent, applied when set (DRAWORN@0xbb..0xee). Not saved. |
| `0x14cf3f` | ornament_orders | high | investigation | WDINIT: the order SETORN lists them in (SETORN@0xa). Not saved. |
| `0x14cfa3` | ornament_layer_flags | med | investigation | WDINIT: set, the ornament is object 100 + index, else 1900 + index (DRAWORN@0x3e..0x56). Not saved. |
| `0x14d007` | ornament_draw_modes | med | investigation | WDINIT: the mode given to gfx-draw-color (DRAWORN@0xab..0xb2). Not saved. |
| `0x14d06b` | ornament_x | high | investigation | WDINIT: the x (DRAWORN@0x8c). Not saved. |
| `0x14d0cf` | ornament_y | high | investigation | WDINIT: the y (DRAWORN@0x93). Not saved. |
| `0x14d133` | ornament_move_x | high | investigation | WDINIT: the x the ornament moves to (set-anim-transform-abs, DRAWORN@0x1de..0x20f). Not saved. |
| `0x14d197` | ornament_move_y | high | investigation | WDINIT: the y it moves to (DRAWORN@0x1fa..0x20f). Not saved. |
| `0x14d1fb` | ornament_move_lengths | high | investigation | WDINIT: the move's length, 0 for one that does not move; with bit 8 of G[0xa9d6] set a moving ornament is hidden (DRAWORN@0x105..0x121, @0x1a4..0x20f). Not saved. |
| `0x14d25f` | ornament_pauses | high | investigation | WDINIT: the pause before each run, a random time between the two columns (DRAWORN@0x135..0x19d). Not saved. Columns: 0=least, 1=most. |
| `0x14d327` | ornament_required_flags | high | investigation | WDINIT: story flags that must all be set for the ornament to show (SETORN@0xa9..0xe2). Not saved. |
| `0x14d51b` | ornament_barring_flags | high | investigation | WDINIT: story flags any of which hides the ornament (SETORN@0x103..0x13c). Not saved. |
| `0x14d710` | stage_background_picture_id | high | investigation | STINIT, the stage in play: the floor's background picture; SETMAPTEX@0x7 loads it on texture 0x48, which DRAWMAP@0x4d7 draws under each cell. 130 stages. Not saved. |
| `0x14d711` | stage_map_tint_color | med | investigation | STINIT: a colour 0xRRGGBB SETMAPTEX@0x262 gives set-polygon-color (DRAWMAP@0x198 reads it too); 0 in 63 stages. Not saved. |
| `0x14d712` | stage_bgm_id | high | investigation | STINIT: the stage's BGM. FIELD@0x5e8 copies it into field_bgm_id and field_bgm_default_id on a fresh entry and FIELD@0x65e takes it back from them on a resumed one; FIELD@0x1365 plays it. STAGEREADY, $5$STAGEREADY, STAGEROUND and four scenes change it. Not saved. |
| `0x14d713` | stage_map_y_offset | high | investigation | STINIT: pixels subtracted from the map's drawn y (DRAWMAP@0x220, @0x24e, @0x16b9, FIELD@0xf7f0); 0, -20 (7 stages) or -40 (1). Not saved. |
| `0x14d714` | stage_cell_alpha | med | investigation | STINIT: the alpha DRAWMAP@0x4ef colours a cell's background with (gfx-draw-color); 128 or 64. Not saved. |
| `0x14d715` | stage_cell_color | med | investigation | STINIT: that colour, 0x808080 in every stage (DRAWMAP@0x4ef). Not saved. |
| `0x14d716` | stage_turn_limit_outcome | high | investigation | STINIT, by cleared row: 1 makes reaching stage_turn_limit a victory, 0 a defeat (FIELD@0xb7c5..0xb7db sets stage_result to 1 or 2). Row 0 set in 7 stages, row 1 in 103. Not saved. |
| `0x14d718` | stage_turn_limit | high | investigation | STINIT, by cleared row (stage_cleared_flags \| stage_treat_as_cleared_flags): the turn at which FIELD@0xb7b0 ends the battle (current_turn equal); 10..99, 40 and 50 most. DRAWCHP@0xbc7 and FIELD@0xfe3f read it. Not saved. |
| `0x14d71b` | stage_victory_capture_object_slots | high | investigation | STINIT: -1 in the first cell wins only with every base (OBINIT kind 1) held by side 1; else one of the listed object slots must be a base side 1 holds (FIELD@0xcfdb..0xd0dc). One stage writes only the second cell (2), which FIELD@0xcfdb skips. Not saved. |
| `0x14d71e` | stage_victory_defeat_unit | high | investigation | STINIT: -1 wins when no hostile side has a unit left (G[0x56d74][side], FIELD@0xd0eb..0xd16a); -2 when no living hostile unit's unit record has G[0x52a884] > 0 (likely a boss flag, as Kamidori's); a positive unit id when no living hostile unit is that unit (FIELD@0xd226..0xd2b8). 46 stages (-2 in 40). Not saved. |
| `0x14d71f` | stage_victory_story_flag | high | investigation | STINIT: a story flag that must be set to win (FIELD@0xd2bc). FIELD@0xcfb0 skips the victory test when this, stage_victory_capture_object_slots and stage_victory_defeat_unit are all 0. 41 stages. Not saved. |
| `0x14d720` | stage_defeat_base_loss_mode | high | investigation | STINIT: 1 loses when there are bases and side 1 holds none; 2 when side 1 holds no stage_object_base_value; 3 when it holds less than all of it (FIELD@0xce58..0xcf7d, 拠点陥落). 2 in 113 stages, 3 in 11. Not saved. |
| `0x14d721` | stage_defeat_story_flag | high | investigation | STINIT: a story flag that loses the stage when set (FIELD@0xcf7e, 敗北条件達成). 5 stages. Not saved. |
| `0x14d722` | stage_side_alliances | high | investigation | STINIT, by side 1..4: a side k other than 1 is hostile to side 1 when its value is 0 or differs from side 1's (FIELD@0xd132..0xd163, CALCBTPARAM@0x3b, CALCREVISE@0xbdc, CALCSUPPORT@0x120, COMMITBTL@0xd0, SETEN@0x40e). 23 stages ally side 3 with side 1; 2 ally sides 2 and 4. Not saved. |
| `0x14d727` | stage_first_visit_party_rule | med | investigation | STINIT: FIELD@0x10d6 and ORGANIZE@0xc1e test it with the stage's cleared state; every stage writes 0. Not saved. |
| `0x14d728` | stage_tile_picture_ids | high | investigation | STINIT, by tile graphic 1..19 (terrain_tile_graphics): the picture SETMAPTEX@0xa4..0x129 loads on texture 0x52 + k; a negative one takes terrain_tile_default_picture_ids[k]. Column 1 in every stage, the others in 15..42 (mostly -1). Not saved. |
| `0x14d73c` | stage_object_tile_x | high | investigation | STINIT, by object slot 1..49: its x. DRAWOBJ@0x43, FIELD and others; an enemy born from it takes it (FIELD@0xc05). Not saved. |
| `0x14d76e` | stage_object_tile_y | high | investigation | STINIT, by object slot: its y (DRAWOBJ@0x4f, FIELD@0xc18). Not saved. |
| `0x14d7a0` | stage_object_type_ids | high | investigation | STINIT, by object slot: its kind, an OBINIT id; SETOBJ@0xd copies them into field_object_type_ids. AIM@0x3aa, SELSTAGE@0x9a1 and SETMAPTEX@0x150 read them. Not saved. |
| `0x14d7d2` | stage_object_base_value | high | investigation | STINIT, by object slot: its weight as a base for stage_defeat_base_loss_mode 2 and 3 (FIELD@0xceb2, @0xcee0); 1 wherever written. Not saved. |
| `0x14d804` | stage_object_primary_param | med | investigation | STINIT, by object slot: a parameter by kind. A mode-1 kind starts held by this side (FIELD@0x853..0x87a, into stage_object_owner_sides); a 転移門 sends a unit to x = this (FIELD@0x968a, CHECKOBJ@0x1e5). Other kinds' uses (FIELD@0x9850.., CHECKOBJ@0x28c..) are not decoded. Not saved. |
| `0x14d836` | stage_object_secondary_param | med | investigation | STINIT, by object slot: a second parameter; a 転移門's destination y (FIELD@0x969d, CHECKOBJ@0x1fa). The routines RTN_M004..RTN_M030 and FIELD read it for other kinds. Not saved. |
| `0x14d868` | stage_object_reinforcement_interval_turns | high | investigation | STINIT, by object slot: the turns between its spawns; FIELD@0xc266..0xc2eb counts down by (current_turn - G[0x585ff][slot]) mod this. 1..8. Not saved. |
| `0x14d89a` | stage_object_reinforcement_spawn_limit | high | investigation | STINIT, by object slot: how many times it spawns; FIELD@0xc274 stops once G[0x56944][slot] reaches it. Not saved. |
| `0x14d8cc` | stage_object_difficulty_mask | high | investigation | STINIT, by object slot: bit difficulty set for each difficulty it is in (check-bit with G[0xa9bb], SETOBJ@0xb3; SELSTAGE@0xf3b); 7 in most. Not saved. |
| `0x14d8fe` | stage_object_required_story_flags | high | investigation | STINIT, by object slot: story flags that must all be set (SETOBJ@0xe4..0x133; SELSTAGE@0xf75). Not saved. |
| `0x14da5c` | stage_object_forbidden_story_flags | high | investigation | STINIT, by object slot: story flags none of which may be set (SETOBJ@0x145..0x194; SELSTAGE@0xfd6). Not saved. |
| `0x14db56` | stage_object_use_story_flags_by_side | high | investigation | STINIT, by object slot and side: a story flag set when a unit of that side uses the object (FIELD@0x90bc..0x90f5). Two stages write side 1's. Not saved. |
| `0x14dc50` | stage_enemy_spawn_tile_x | high | investigation | STINIT, by enemy slot 1..29: its x, used when stage_enemy_spawn_object_slot is 0 (FIELD@0xc2e). Not saved. |
| `0x14dc6e` | stage_enemy_spawn_tile_y | high | investigation | STINIT, by enemy slot: its y (FIELD@0xc41). Not saved. |
| `0x14dc8c` | stage_enemy_spawn_object_slot | high | investigation | STINIT, by enemy slot: the object slot it is placed at (FIELD@0xbf7..0xc1f) or, with stage_enemy_random_selection_weight, spawns from (FIELD@0xb18..0xbbb). Not saved. |
| `0x14dcaa` | stage_enemy_side_ids | high | investigation | STINIT, by enemy slot: its side, 2..4; FIELD@0xbdf copies it into the field unit's side G[0x6f158]. Not saved. |
| `0x14dcc8` | stage_enemy_difficulty_mask | high | investigation | STINIT, by enemy slot: bit difficulty set for each difficulty it is in (FIELD@0x5b27, SELSTAGE@0xdf9); 7 in every slot. Not saved. |
| `0x14dce6` | stage_enemy_excluded_runs_mask | high | investigation | STINIT, by enemy slot: bit 0 leaves it out of a run before the first clear, bit 1 of one after (check-bit with stage_cleared_flags, FIELD@0x5b44..0x5b60), bit 2 for good once defeated (stage_enemy_defeated, FIELD@0x5b61..0x5b96); SELSTAGE@0xe1b reads it. 2 in 313 slots. Not saved. |
| `0x14dd22` | stage_enemy_random_selection_weight | med | investigation | STINIT, by enemy slot: nonzero puts it in its object's spawn list in place of placing it (FIELD@0xb24..0xbbb); 1 or 2. Kamidori draws a list member by this weight; amayui's draw was not traced. Not saved. |
| `0x14dd40` | stage_enemy_unit_id | high | investigation | STINIT, by enemy slot: its unit (EBINIT id); FIELD@0xbcc..0xbd3 makes field unit 10 + slot of it and SETEN reads its records. 324 distinct. Not saved. |
| `0x14dd5e` | stage_enemy_min_level | high | investigation | STINIT, by enemy slot: SETEN@0x21e..0x248 raises the unit's level to it. Not saved. |
| `0x14dd7c` | stage_enemy_max_level | high | investigation | STINIT, by enemy slot: SETEN@0x24d..0x2d9 holds the level at it (else the unit's G[0x53219c]; 99 with G[0xa9c0] bit 2), never above the unit's own cap. Not saved. |
| `0x14dd9a` | stage_enemy_auto_level_scale_divisor | high | investigation | STINIT, by enemy slot: SETEN@0x1a8..0x217 adds (base level G[0x56942] - the unit's level) / this to its level (else the unit's G[0x532584]); 1 in every slot. Not saved. |
| `0x14ddb8` | stage_enemy_movement_routine_ids | high | investigation | STINIT, by enemy slot and difficulty: SETEN@0x9e..0xc6 copies it into the unit's G[0x70382], whose column G[0xa9bb] MVRTN@0xcd runs. The three columns agree in every slot. Not saved. |
| `0x14de12` | stage_enemy_battle_routine_ids | high | investigation | STINIT, by enemy slot and difficulty: SETEN@0xcb..0xf3 copies it into G[0x70418], whose column G[0xa9bb] BTRTN@0x23 runs. 10 stages. Not saved. |
| `0x14de6c` | stage_enemy_required_story_flags | high | investigation | STINIT, by enemy slot: story flags that must all be set (FIELD@0x5bb4, SELSTAGE@0xe90). Not saved. |
| `0x14df3e` | stage_enemy_forbidden_story_flags | high | investigation | STINIT, by enemy slot: story flags none of which may be set (FIELD@0x5c15, SELSTAGE@0xef1). Not saved. |
| `0x14dfd4` | stage_deploy_point_tile_x | high | investigation | STINIT, by deployment point 1..9: its x; FIELD@0x59fd keeps it on the floor (floor_width). Not saved. |
| `0x14dfde` | stage_deploy_point_tile_y | high | investigation | STINIT, by deployment point: its y (floor_height). Not saved. |
| `0x14dfe8` | stage_deploy_point_unit_ids | high | investigation | STINIT, by deployment point: the party member whose base unit (G[0x71d7c] -> G[0x52ac6c] -> G[0x546e02]) is this is put on it (FIELD@0xedb..0xffe; ORGANIZE@0xb41..0xc48 for the sortie list). 81 stages. Not saved. |
| `0x14dff2` | stage_deploy_point_first_visit_only | high | investigation | STINIT, by deployment point: 1 places stage_deploy_point_unit_ids only while the stage is not cleared (FIELD@0xedb..0xffe). Not saved. |
| `0x14dffc` | stage_deploy_point_required_story_flags | high | investigation | STINIT, by deployment point: story flags that must all be set (FIELD@0x5a52..0x5b06). Not saved. |
| `0x14e02e` | stage_deploy_point_forbidden_story_flags | high | investigation | STINIT, by deployment point: story flags none of which may be set (FIELD@0x5a52..0x5b06). Not saved. |
| `0x14e060` | stage_second_point_tile_x | med | investigation | STINIT, by point 1..9 of a second group: its x. FIELD@0x3268..0x32fd, only with current_stage_second_point_flag, finds the point under a cell; FIELD@0x4810, @0x5c64, @0x5ebf, @0xe834 read it. What a point does is not decoded. 12 stages. Not saved. |
| `0x14e06a` | stage_second_point_tile_y | med | investigation | STINIT, by second-group point: its y (FIELD@0x32d4, @0x5c87). Not saved. |
| `0x14e07e` | stage_second_point_difficulty_mask | med | investigation | STINIT, by second-group point: its difficulty mask (FIELD@0x5cb9); 7 or 1. Not saved. |
| `0x14e092` | stage_second_point_required_story_flags | med | investigation | STINIT, by second-group point: story flags that must all be set (FIELD@0x5d09); no stage writes one. Not saved. |
| `0x14e0c4` | stage_second_point_forbidden_story_flags | med | investigation | STINIT, by second-group point: story flags none of which may be set (FIELD@0x5d63); no stage writes one. Not saved. |
| `0x14e0f7` | stage_objective_voice_id | high | investigation | STINIT: a voice the objective screen plays (AIM@0x13 tests it, AIM@0xe5 play-voice). 46 stages. Not saved. |
| `0x14e0f8` | stage_select_picture_ids | high | investigation | STINIT2, by stage: the picture SELSTAGE@0x1935..0x1958 loads for it (set-texture); 121 stages, an append's in its high byte; 0 none. Not saved. |
| `0x14e4e0` | stage_labyrinth_ids | high | investigation | STINIT2, by stage: its labyrinth, -1..86 (labyrinth -1 holds stages 901..921). FIELD@0x7 copies it into current_labyrinth_id; SELSTAGE@0x6e8, @0xb82, @0x11cf read it. Not saved. |
| `0x14e8c8` | stage_floor_numbers | high | investigation | STINIT2, by stage: its floor, 1..31. FIELD@0x13 copies it into current_floor_number. Not saved. |
| `0x14ecb0` | stage_progress_costs | high | investigation | STINIT2, by stage: the progress launching it costs, passed to ADDPROG in G[0xf8c43] (SELSTAGE@0x1248..0x1254, FIELD@0x10ece) and drawn at SELSTAGE@0x1a81; 1 for 124 stages, 0 for 1, 2 and 901..921. Not saved. |
| `0x14f098` | stage_required_party_unit_ids | high | investigation | STINIT2, by stage: units the party must take, columns 0..4 before a clear and 5..9 after (5 x (stage_cleared_flags \| stage_treat_as_cleared_flags), SELSTAGE@0xbff); SELSTAGE@0x10c3..0x11b4 refuses to launch without them (必須ユニットが同行していません). No stage writes one. Not saved. |
| `0x1517a8` | stage_prerequisite_labyrinth_ids | high | investigation | STINIT2, by stage: the labyrinth of the stage that must be cleared first; CHECKSTAGE@0x127..0x196 finds the stage with it and stage_prerequisite_floor_numbers and opens this one when that one is cleared. 6 stages. Not saved. |
| `0x151b90` | stage_prerequisite_floor_numbers | high | investigation | STINIT2, by stage: that stage's floor (see stage_prerequisite_labyrinth_ids). Not saved. |
| `0x151f78` | stage_required_story_flag_ids | high | investigation | STINIT2, by stage: story flags (n is G[0x13d7 + n - 1]) that must all be set, else CHECKSTAGE@0x90..0x123 keeps the stage shut. 101 stages, columns 0 and 1. Not saved. |
| `0x153ad0` | stage_forbidden_story_flag_ids | high | investigation | STINIT2, by stage: story flags none of which may be set (CHECKSTAGE@0x90..0x123). 95 stages; 88 forbid 2215 in column 6. Not saved. |
| `0x155628` | stage_select_numbers | low | investigation | STINIT2, by stage: a number 1..80 SELSTAGE@0x1be5 draws in two digits (draw-decimal-glyphs); likely the recommended level, as Kamidori's, but its label is a picture and was not read. 130 stages. Not saved. |
| `0x155df8` | stage_treat_as_cleared_flags | high | investigation | STINIT2, by stage: 1 makes the stage use its cleared row from the start: FIELD@0x61b, SETSTAGE@0x1ad, SELSTAGE@0xbc6, DRAWCHP@0xb08 and FIELD@0x509c, @0xb7a2, @0xfe31 or it with stage_cleared_flags. 43 stages. Not saved. |
| `0x1561e0` | stage_event_entry_flags | high | investigation | STINIT2, by stage: 1 makes launching the stage walk scjump_chain_script_ids (SELSTAGE@0x11c1) in place of ORGANIZE; ALLMAP@0x202 matches it against the AMINIT2 areas of kind 1. 15 stages, each its labyrinth's last. Not saved. |
| `0x1565c8` | stage_second_point_group_flags | med | investigation | STINIT2, by stage: FIELD@0x648 copies it into current_stage_second_point_flag, which turns on the stage_second_point_* points (FIELD@0x3268); SETSTAGE@0x184 sets G[0x510911] to 0x28 for it, else 0x31. 11 stages (861..863, 903, 908..912, 917, 921). What the points do is not decoded. Not saved. |
| `0x1569b0` | stage_sort_keys | med | investigation | STINIT2, by stage: SELSTAGE@0x6b6 orders the stage list by it; 0 (19 stages), 10, 110..230. Not saved. |
| `0x156d98` | mission_kinds | med | investigation | MIINIT: 1 to 5, never read: 1 on the 62 named 初回クリア, 3 on 23 (全ての敵を撃破 x12, １５ターン以内に全ての敵を撃破 x3 ...), 4 and 5 once each, 2 on the rest. Not saved. |
| `0x1594a8` | mission_sort_keys | high | investigation | MIINIT: 10 x slot in every mission; STAGECLEAR@0x58a and AIM@0x307 order the stage's ten slots by it (sort-indices-by-key-sum). Not saved. |
| `0x15bbb8` | mission_dp_rewards | high | investigation | MIINIT: the 女神力 reward, 20 to 240 (36 missions): STAGECLEAR sums them (STAGECLEAR@0x33b..0x364), puts the sum in G[0xf8c43] and runs ADDDP (STAGECLEAR@0xb0c..0xb11). Not saved. |
| `0x15e2c8` | mission_money_rewards | high | investigation | MIINIT: the お金 reward, 200 to 30000 (92 missions): STAGECLEAR sums them into G[0xf8c39] (STAGECLEAR@0x367..0x390, @0xb04). Not saved. |
| `0x1609d8` | mission_reward_item_ids | high | investigation | MIINIT: the item reward, 202 to 2926 (212 missions): ADDITEM, after SHOWPOP in mode 1 (STAGECLEAR@0x9f8..0xa60). Not saved. |
| `0x1630e8` | mission_reward_item_counts | high | investigation | MIINIT: how many of the item reward, 1 to 10 (STAGECLEAR@0xa50..0xa5b). Not saved. |
| `0x1657f8` | mission_reward_plant_ids | med | investigation | A reward for ADDPLANT, as G[0x703e2e] (STAGECLEAR@0xa66..0xace): never written. Not saved. |
| `0x167f08` | mission_reward_plant_counts | med | investigation | The count for ADDPLANT's reward, as G[0x703e30] (STAGECLEAR@0xa9b..0xac9): never written. Not saved. |
| `0x16a618` | mission_reward_story_flags | high | investigation | A story flag the paid mission sets (STAGECLEAR@0xad1..0xafc): never written. Not saved. |
| `0x16cd28` | mission_required_clears | high | investigation | MIINIT: the stage's clears stage_clear_counts must reach (CHECKMISSION@0x24a..0x26a); 1 on 65 missions, every 初回クリア. Not saved. |
| `0x16f438` | mission_required_occupation | high | investigation | MIINIT: the occupation stage_occupation must reach (CHECKMISSION@0x26b..0x28b); 89 missions, 100 on the 占有１００％ ones, 25, 50 and 75 once. Not saved. |
| `0x171b48` | mission_required_defeats | high | investigation | MIINIT: the defeats stage_defeat_counts must reach (CHECKMISSION@0x28c..0x2ac); 6 missions, 敵を通算１５体撃破 to ２５体. Not saved. |
| `0x174258` | mission_counted_item_ids | high | investigation | An item whose gains add to the mission's progress (ADDITEM@0x238..0x287): never written. Not saved. |
| `0x176968` | mission_required_item_progress | med | investigation | The progress the counted item must reach (CHECKMISSION@0x2ad..0x2d1): never written. Not saved. |
| `0x179078` | mission_counted_object_kinds | high | investigation | MIINIT: an object kind whose use adds 1 to the mission's progress (FIELD@0x9137..0x9186); 37 missions, kinds 18 to 44: 41 萎れた芽 x11, 42 壊れた石碑 x9, 43 壊れた像 x11 .... Not saved. |
| `0x17b788` | mission_required_object_progress | high | investigation | MIINIT: the progress the counted object kind must reach, 1 to 11 (CHECKMISSION@0x2d2..0x2f6). Not saved. |
| `0x17de98` | mission_all_achieved_flags | high | investigation | MIINIT: 1 for a mission achieved when every other named mission of its stage is: mission 1015 only (stage 101's ミッションコンプリート). CHECKMISSION skips it (CHECKMISSION@0x59..0x92); FIELD achieves it (FIELD@0x10b96..0x10cb3). Not saved. |
| `0x1805a8` | mission_required_story_flags | high | investigation | MIINIT: story flags that must be set for the mission to be achieved (CHECKMISSION@0x2f7..0x35b); 142 missions, column 0 only, flags 8105 to 8319 (全ての敵を撃破, 全ての『女神カード』を回収 ...). Not saved. |
| `0x1853c8` | mission_forbidden_story_flags | high | investigation | Story flags that keep the mission from being achieved (CHECKMISSION@0x35c..0x395): never written. Not saved. |
| `0x18a1e8` | mission_open_required_units | low | investigation | Ids whose G[0x724e8][id] must have bits 0 and 1 for the mission to open (CHECKMISSION@0x109..0x172): never written. Not saved. |
| `0x1a2888` | mission_open_unit_minimums | low | investigation | Beside mission_open_required_units: a minimum of G[0x7254c][id] (CHECKMISSION@0x173..0x193): never written. Not saved. |
| `0x1baf28` | mission_open_required_items | med | investigation | An item the player must hold, G[0x8cebb][item] above 0, for the mission to open (CHECKMISSION@0x99..0xd0): never written. Not saved. |
| `0x1bd638` | mission_open_required_plants | med | investigation | A plant the player must hold, G[0xa3140][plant] above 0 (ADDPLANT's counts), for the mission to open (CHECKMISSION@0xd1..0x108): never written. Not saved. |
| `0x1c2458` | mission_open_required_story_flags | high | investigation | Story flags that must be set for the mission to open (CHECKMISSION@0x197..0x1fb): never written. Not saved. |
| `0x1c9988` | mission_open_forbidden_story_flags | high | investigation | Story flags that keep the mission from opening (CHECKMISSION@0x1fc..0x236): never written. Not saved. |
| `0x1d0eba` | routine_move_providers | high | investigation | The move step's provider p: MVRTN calls RTN_M<p> (MVRTN@0x12b..0x186); 0 ends the routine. RTINIT. Not saved. |
| `0x1dd20a` | routine_move_chances | high | investigation | The move step's chance in percent (MVRTN@0x157..0x16e). RTINIT. Not saved. |
| `0x1e955a` | routine_move_first_params | med | investigation | The step's first parameter, read by 29 providers. RTINIT. Not saved. |
| `0x1f58aa` | routine_move_second_params | med | investigation | The step's second parameter, read by 18 providers (RTN_M007@0xc2). RTINIT. Not saved. |
| `0x201bfa` | routine_move_third_params | med | investigation | The step's third parameter (RTN_M011@0x326 and 7 more providers). RTINIT. Not saved. |
| `0x2f5e3a` | routine_battle_providers | high | investigation | The battle step's provider p: BTRTN calls RTN_B<p> (BTRTN@0x191..0x1f2). RTINIT. Not saved. |
| `0x30218a` | routine_battle_chances | high | investigation | The battle step's chance in percent, against the unit's pre-rolled G[0x5697a + 20 x unit + step] (BTRTN@0x1bd..0x1da). RTINIT. Not saved. |
| `0x30e4da` | routine_battle_skills | med | investigation | The battle step's skill (319, 788..792). RTINIT. Not saved. |
| `0x41adba` | unit_stage_appearance_flags | high | investigation | STINIT2, by unit and stage: 1 when the unit appears on the stage. INFOEN@0xe84 lists a unit's stages on its information page, up to 35 then （以下略）, each by name once visited (stage_visited_flags). 860 cells, units 5..998; every layer writes its own stages'. Not saved. |
| `0x50effa` | item_source_bits | high | investigation | By item: where it can be had, a bit each: 0 and 1 DIINIT, 2 EBINIT, 3 ALINIT (an item recipe makes it, ALINIT@0x48b7..), 4 SHINIT2 (a shop sells it); each with its fragments. INFOIT draws a mark per set bit 0..4 (INFOIT@0x153d..0x156e) and for bit 2 lists the units (@0x1582..0x1590). Not saved. |
| `0x50ff9f` | field_object_state_bits | med | investigation | SETOBJ label_ac: by object slot, bit 0 present, bit 1 not used up, bit 2 by its kind's mode (SETOBJ@0xd0, @0x1f2, @0x216, @0x222); FIELD@0xce81 and CALCOCC@0x5d4 test bit 1. Not saved. |
| `0x50ffd1` | field_object_type_ids | high | investigation | SETOBJ@0xd: stage_object_type_ids of the floor in play, raised by 4 for a used kind 41..44 (SETOBJ@0x90); CHECKOBJ, DRAWOBJ, FIELD and the routines read it. Not saved. |
| `0x510008` | direction_step_x | high | investigation | The x step of directions 0 to 4: 0, 0, -1, 0, 1 (INIT2@0x104); ATSEEK, BOMBSEEK, CALCSCOPE, FIELD and others index it by a direction (ATSEEK@0xb4, FIELD@0x2210). Not saved. |
| `0x51000d` | direction_step_y | high | investigation | The y step of directions 0 to 4: 0, 1, 0, -1, 0 (INIT2@0x109), read beside direction_step_x. Not saved. |
| `0x510cfb` | terrain_tile_graphics | high | investigation | LAINIT, by terrain: its tile graphic, 1..19; DRAWMAP@0x703..0x98c picks a cell's graphic by its and its neighbours', and SETMAPTEX loads graphic k from stage_tile_picture_ids or terrain_tile_default_picture_ids. Not saved. |
| `0x510d73` | terrain_layers | med | investigation | LAINIT, by terrain: 1, 2 or 3; MVSEEK@0x55e refuses a cell of 0, and one of 3 (the 隠し kinds) until found unless a side-1 unit has skill 11 (MVSEEK@0x574..0x5d7). BTL, CALCOCC, CALCSCOPE, CALCSUPPORT, DRAWMAP, FIELD, RESETLAND and SETLAND read it; what 1 and 2 tell apart is not decoded. Not saved. |
| `0x510dc3` | terrain_movement_costs | high | investigation | LAINIT, by terrain: 1..4, subtracted from a unit's remaining movement (MVSEEK@0x4da; tripled at MVSEEK@0x517 for a side-1 unit when G[0x61ba8] is 0 and G[0x56d70] > G[0x56d6b]). FELLOW@0x1f4d, STATUS@0xf42. Not saved. |
| `0x510deb` | terrain_required_skill_ids | high | investigation | LAINIT, by terrain: when column 0 is set, a unit enters only with one of these skills (G[0x62d72][unit][skill], MVSEEK@0x5db..0x641): 16 『飛行』 for 吹き抜け, 崖 and 空中, 22 for 水中, 23 for 溶岩流 and 業炎, 24 for 電撃流, 21 for 沼地, 11 for the hidden kinds, 40 for 進行不可. FELLOW, FIELD@0x4140 and STATUS read it. Not saved. |
| `0x510e8b` | terrain_battle_picture_ids | high | investigation | LAINIT, by terrain: the picture BTL@0x1faa..0x1fcd loads on texture 0xc4 + k for a unit standing on it; 0 none. Not saved. |
| `0x510eb3` | terrain_battle_picture_draw_modes | med | investigation | LAINIT, by terrain: the mode BTL@0x2469 draws that picture with (gfx-draw-color); 1 for 11 kinds. Not saved. |
| `0x510edb` | terrain_tile_default_picture_ids | high | investigation | LAINIT@0x596..0x5d7, by tile graphic 1..19: the default picture SETMAPTEX@0x10a loads when the stage's stage_tile_picture_ids is negative; 14 written. Not saved. |
| `0x510ef0` | object_type_picture_ids | high | investigation | OBINIT, by kind: its picture, which SETMAPTEX@0x281..0x2ba loads. Not saved. |
| `0x510f54` | object_type_picture_widths | high | investigation | OBINIT, by kind: the picture's width, 60..100 (DRAWOBJ@0x131..0x29c). Not saved. |
| `0x510fb8` | object_type_picture_heights | high | investigation | OBINIT, by kind: its height, 60..100 (DRAWOBJ@0x7b..0x2bf). Not saved. |
| `0x51101c` | object_type_frame_counts | high | investigation | OBINIT, by kind: its frame count, 1..30 (DRAWOBJ@0x241..0x269). Not saved. |
| `0x511080` | object_type_modes | med | investigation | OBINIT, by kind: 1 for the bases, gates, doors, hazards and 出撃の旗; 2 for 魔物の渦, chests, events, cards and the objects to restore; 3 for 採取 and 発掘; 0 for the rest. A mode-1 object is held by a side (FIELD@0x853); SETOBJ@0x1d6..0x216 sets its bit 2 by it. Not saved. |
| `0x5110e4` | object_type_draw_modes | med | investigation | OBINIT, by kind: the mode DRAWOBJ@0x305 draws a found object with (gfx-draw-color); 1 for 回復の羽 and 回復の羽／赤. Not saved. |
| `0x5111ac` | object_type_use_limits | high | investigation | OBINIT, by kind: how many uses it has; CHECKOBJ@0x11..0x38 refuses an object used that often (stage_object_use_counts), and SETOBJ@0x19c..0x1ca marks it used up. 13 kinds, 1 each. Not saved. |
| `0x511210` | object_type_uses_reset_each_visit | high | investigation | OBINIT, by kind: FIELD@0x5af..0x5cf clears its stage_object_use_counts as the floor starts (魔物の渦, 出撃の旗, 採取ポイント, 発掘ポイント). Not saved. |
| `0x511274` | object_type_required_story_flag | high | investigation | OBINIT, by kind: a story flag that must be set to use it (CHECKOBJ@0x3f..0x69); the doors 12..14 need 9002..9004, 封鎖された扉 8051. Not saved. |
| `0x5112d8` | object_type_side_1_only | high | investigation | OBINIT, by kind: 1 lets only a side-1 unit use it (CHECKOBJ@0x85..0xa1). 14 kinds. Not saved. |
| `0x51133c` | object_type_allowed_unit_ids | high | investigation | OBINIT, by kind: when column 0 is set, only these unit ids (G[0x61fc6]) use it (CHECKOBJ@0xa8..0x109): the event points 60..68, one per character. Not saved. |
| `0x511468` | object_type_required_skill_id | high | investigation | OBINIT, by kind: a unit needs this skill to use it (G[0x62d72][unit][skill], CHECKOBJ@0x110..0x13c): 52 (『開錠』 by the texts) for the chest and doors, 46 (『鍛梁師』) for the objects to restore, 51 for 発掘ポイント. A barrier reads it too (MVSEEK@0x1c9, FELLOW@0x24fb, FIELD@0x469d). Not saved. |
| `0x5114cc` | object_type_sparing_skill_ids | high | investigation | OBINIT, by kind: a unit with one of these skills is spared the object (CHECKOBJ@0x143..0x19b): 16 『飛行』, 23 『耐熱』, 24 『耐電』, 22 『潜水』, 21 『土流』, 76 『毒無効』 for the hazards. Not saved. |
| `0x5115f8` | object_type_unit_bonuses | med | investigation | OBINIT, by kind: the bonus a unit on it gets, columns 0, 1, 3, 5 written (拠点 10, 10, 2, 2); CALCBTPARAM@0x7f0..0x877 and STATUS@0xc3c..0xdc8 read it. What each column raises is not decoded. Not saved. |
| `0x5118b4` | object_type_turn_hp_sp_fs | high | investigation | OBINIT, by kind: HP, SP and FS added each turn, as the texts say (針 -8 HP, 泥沼 -2 FS, 凍土 -999); STATUS@0xcba..0xd20, FIELD@0x9d81, @0xbb52. Not saved. |
| `0x5119e0` | object_type_holder_points | med | investigation | OBINIT, by kind: points CALCOCC@0x5f5..0x628 adds to its holder's G[0x56d6a][side] (出撃門 5, 精域の芽 2, 祭祀の石碑 3, 像 4, 祠 5). Not saved. |
| `0x511aa8` | object_type_barriers | med | investigation | OBINIT, by kind: 1 bars the cell (MVSEEK@0x1a6, FIELD@0x4688, FELLOW@0x24e6): 飛行結界 (with object_type_required_skill_id 16; its text bars flying units), 全結界, 石筍. Not saved. |
| `0x511b0c` | object_type_state_picture_ids | med | investigation | OBINIT, by kind: two ids FIELD@0xcb41..0xcb5f picks between by the object's state (column 1 or 0); 19802..19849. Not saved. |
| `0x511c39` | hall_art_picture_ids | high | investigation | HAINIT: the picture; SETHALLTEX@0xb4..0x15a loads at most ten a floor on textures 0x98..0xa1. An append's carry its layer in the high byte. Not saved. |
| `0x512021` | hall_art_labyrinth_ids | high | investigation | HAINIT, by record 1..269: the labyrinth it hangs in; SETROOM@0x149 matches it with current_labyrinth_id. Not saved. |
| `0x512409` | hall_art_floor_numbers | high | investigation | HAINIT: the floor (SETROOM@0x157, current_floor_number). Not saved. |
| `0x5127f1` | hall_art_tile_x | high | investigation | HAINIT: the x of its cell (SETROOM@0x245). Not saved. |
| `0x512bd9` | hall_art_tile_y | high | investigation | HAINIT: the y of its cell (SETROOM@0x251). Not saved. |
| `0x512fc1` | hall_art_centered | med | investigation | HAINIT: 1 draws the picture centred on its cell (DRAWMAP@0x158e..0x15e5). 52 records, the same as hall_art_cell_only. Not saved. |
| `0x5133a9` | hall_art_cell_only | high | investigation | HAINIT: 1 places it on its cell (floor_cell_hall_art_ids), else on the cell's room (floor_room_hall_art_ids) (SETROOM@0x25d..0x290). Not saved. |
| `0x513791` | hall_art_required_story_flags | high | investigation | HAINIT: story flags that must all be set (SETROOM@0x173..0x1d8); column 0 written, 14 records. Not saved. |
| `0x513f61` | hall_art_forbidden_story_flags | high | investigation | HAINIT: story flags none of which may be set (SETROOM@0x1db..0x23b); 19 records. Not saved. |
| `0x514732` | card_types | high | investigation | CDINIT2: the card's type: 2 an item (116: 素材のカード, アイテムのカード, 星石のカード ...), 3 money (お金のカード), 4 recovery (癒しのカード), 5 a trap (罠のカード), 6 転送のカード (card 21). Only type 6 is tested (FIELD@0xa28a); the other effects run wherever their arrays are set. 130 cards, ids 1 to 156 (base 89, $2$ 4, $3$ 29, $4$ 3, $5$ 5; $1$ none). Not saved. |
| `0x5147fa` | card_required_story_flags | high | investigation | Story flags a card needs to be drawn (FIELD@0xa788..0xa79a, label_a766): never written. Not saved. |
| `0x514a52` | card_forbidden_story_flags | high | investigation | Story flags that bar a card from the draw (FIELD@0xa7e2..0xa7f4): never written. Not saved. |
| `0x514caa` | card_item_ids | high | investigation | CDINIT2: the item the card gives, 201 to 2926 (116 cards): ADDITEM, after SHOWPOP in mode 1 (FIELD@0xa185..0xa1d9). Not saved. |
| `0x514d72` | card_item_counts | high | investigation | CDINIT2: how many of the item the card gives, 1, 3 or 30 (FIELD@0xa1b2, @0xa1cd). Not saved. |
| `0x514f02` | card_money_minimums | high | investigation | CDINIT2: the least money the card gives (cards 7 to 9: 100, 1000, 5000); FIELD adds a draw below the most minus the least and puts the sum in G[0xf8c39] (FIELD@0xa1dc..0xa238). Not saved. |
| `0x514fca` | card_money_maximums | high | investigation | CDINIT2: the most money the card gives (500, 3000, 10000; FIELD@0xa1f6..0xa227). Not saved. |
| `0x515092` | card_recovery_minimums | med | investigation | CDINIT2: the least recovery of each of three values of the unit (FIELD's local 0x80e9, which values is not decoded), cards 1 to 3: 2, 10, 30. FIELD adds it, then, when the most is above it, it plus a draw below the difference once more (FIELD@0xa009..0xa0a1). Not saved. |
| `0x5152ea` | card_recovery_maximums | med | investigation | CDINIT2: the most recovery of each of the three values, cards 1 to 3: 5, 20, 50 (FIELD@0xa03b..0xa075). Not saved. |
| `0x515542` | card_damage_minimums | med | investigation | CDINIT2: the least damage to each of the three values (4 trap cards, 2 to 10); FIELD subtracts it, then, when the most is above it, it plus a draw below the difference once more (FIELD@0xa0a8..0xa140). Not saved. |
| `0x51579a` | card_damage_maximums | med | investigation | CDINIT2: the most damage to each of the three values (5 or 10; FIELD@0xa0da..0xa114). Not saved. |
| `0x5159f2` | card_condition_levels | high | investigation | CDINIT2, by card and condition: for each column with a value, FIELD runs ADDILL with the unit, the column as the condition and the value (FIELD@0xa23b..0xa287); cards 16, 17 and 18 give conditions 8, 9 and 10 at 1. Not saved. |
| `0x517162` | card_movie_ids | med | investigation | CDINIT2: the movie the draw plays, 15122 to 15131 (FIELD@0xa14d..0xa182). Not saved. |
| `0x51722b` | card_list_weights | high | investigation | CDINIT (on demand), by slot of the list in play: column 0 the base weight, 1 the growth interval, 2 the growth weight. FIELD's draw weighs a slot base + growth x (G[0xb236] / interval) when the interval is not 0, and keeps it when above 0 and its card's story flags pass (FIELD@0x9ec8..0x9fe4). Not saved. |
| `0x517357` | card_list_card_ids | high | investigation | CDINIT (on demand), by slot of the list in play, slots 1 to 23 at most: the card, a CDINIT2 id; the drawn slot's card becomes card_in_play (FIELD@0x9efa). Not saved. |
| `0x5173bc` | dig_table_roll_thresholds | high | investigation | DIINIT, by table and slot (table = (object kind - 31) x 100 + the object's first payload: 採取ポイント 1 to 85, 発掘ポイント 101 to 185): the slot drops its item when DIG's roll is below it (DIG@0x1ad..0x1c7); 5 to 100, the last slot of every table 100. 781 slots in 170 tables (base 106, $1$ 18, $2$ 6, $3$ 28, $4$ 4, $5$ 8), no table over six. Not saved. |
| `0x517b8c` | dig_table_item_ids | high | investigation | DIINIT: the item the slot drops, 401 to 778, into G[0x6ff603][item] (DIG@0x6c..0xa6); an empty slot ends the table's walk. SELSTAGE@0x9a1..0xb52 previews the stage's drops. Not saved. |
| `0x518b2c` | dig_table_required_story_flags | high | investigation | DIINIT: a story flag the slot needs (DIG@0x11b..0x154); 3 slots, flags 1596, 6751 and 6752. Not saved. |
| `0x5192fc` | dig_table_forbidden_story_flags | high | investigation | A story flag that bars the slot (DIG@0x155..0x18e, SELSTAGE@0xabb): never written. Not saved. |
| `0x519afc` | unit_sounds | med | investigation | EBINIT: a sound file (SEM###.WAV) for 127 units; FIELD@0x8d29 takes it into locals 0x819d and 0x819e. Not saved. |
| `0x519ee4` | unit_voices | high | investigation | EBINIT: voice files, columns 0..33 written for 182 units (unit 1: AVA0001.OGG at column 0 … AVA0029.OGG at 33). FIELD plays columns 0, 2 and 10..12 (FIELD@0x6ee5..0x6f11, @0x94af), BTL 13..28 (BTL@0x3e30, @0x58e4, @0x5f77..0x5f95), SHOWGROW 29 or 30 (SHOWGROW@0x8d6), REIGN 33 and computed ones (REIGN@0x15ce, @0x605), REWARD a computed one (REWARD@0x391); what each column says is not decoded. Not saved. |
| `0x523b24` | unit_pictures | high | investigation | EBINIT: picture files: columns 0..2 CS###AZA..AZC, 3 never written, 4..6 CA###AA..AC, 7 and 8 CP###AA and AB, 9..12 CIC###A..D, 13..15 CB###AA, 16 CE###A. SETEN@0xfb..0x11b copies the 17 into slot_pictures (saved); column 7 is read by ten scripts (DRAWCHP, FELLOW, ORGANIZE, CHECKFIT …), 13 by INFOEN@0xaa5 (the still without Live2D), 16 by SHOWGROW. Not saved. |
| `0x527d8c` | unit_live2d_models | high | investigation | EBINIT: the unit's Live2D model file (BM###A.MOC), the same in all three columns, only column 0 read: BTL@0x1ed3 (+7 sites) and INFOEN@0xae0 load it while live2d_off is 0, writing it to live2d_model_file_arg and walking setl2dmoc_chain_script_ids. 329 files, each with a SETL2DMOC branch. Not saved. |
| `0x528944` | unit_live2d_motions | high | investigation | EBINIT: the model's motion (BM###A.MTN), the same in all three columns; BTL@0x1f47 and INFOEN@0x1fa2 load column 0 into the slot as the looping motion. Not saved. |
| `0x5298e4` | unit_sort_keys | high | investigation | EBINIT: the order, 10 a step (EBINIT@0x5: unit 1 → 10); the table's leader, written by all 395 records. SETUNITLIST@0x9a, REACH@0x1d57 and DRAWTOOLTIP@0xbe read it. Not saved. |
| `0x529ccc` | unit_bestiary_listed | high | investigation | EBINIT: 1 for the 361 units the bestiary lists; INFO@0x7f5 walks the units it marks and loads unit_seen_flags for them, INFOEN@0x8cc and SELSTAGE@0xdc7 read it too. Not saved. |
| `0x52a0b4` | unit_races | high | investigation | EBINIT: the race id, 1..15 (the race table, docs/amayui-data-tables.md, Items, skills and the battle); CALCDMG@0x87f, CALCILL@0x5f, ADDILLSUB@0x7, CHECKFIT@0xe1 and DRAWSTALL@0x424 read it. Not saved. |
| `0x52a49c` | unit_sexes | high | investigation | EBINIT: 1 男, 2 女, 3 無, the labels GS[0x1f5ad + sex] (INIT2@0xa0..0xaa, drawn at INFOEN@0x153d). A scene's speaker routine reads the speaker's (a speaker id is a unit id) into current_speaker_sex and takes generic voice setting 1, 2 or 3 by it when the speaker's voice character has none (SC0000@0x20a7..0x210a); 355 scripts read it. Not saved. Values: 1 Male, 2 Female, 3 Neither. |
| `0x52a884` | unit_boss_classes | low | investigation | EBINIT: 1 for the named story enemies (140 女騎士キスニル, 150 ギルシュ第三王子, 153 ファーブル将帥 …), 2 for 25 units, 3 for two, −1 for four (168 魔シキ封錬ノ礎 among them). CALCDMG@0x95b adds a bonus from G[0x6d2cda] while it is nonzero; CALCILL@0x2e, CHECKFIT@0x4e, DRAWCHSTATE@0xf5 and FIELD@0xac11 test it. Named after Kamidori's EBINIT column in the same place; what each value means is not decoded. Not saved. |
| `0x52ac6c` | unit_character_ids | high | investigation | EBINIT: the character a story variant stands for, 0 for a unit that is its own (unit 98 アヴァロ → 1, EBINIT; unit 97 フィア → 2, $2$EBINIT; no other unit writes it). UNITECH@0x2a..0x47, CHECKDEGREE@0x5..0x22, CALCCC@0xf7 and SETARMSTATE@0x4a put the character in current_character_id from it; 31 scripts read it. Not saved. |
| `0x52b054` | unit_elements | med | investigation | EBINIT: 1..7, an element of the resistance columns 1..7; DRAWSTATUS@0x600 draws icon value − 1, CALCREVISE@0xed, CHECKFIT@0x145 and DRAWSTALL@0x3a7 read it. Not saved. |
| `0x52b43c` | unit_resistances | high | investigation | EBINIT: resistances in columns 1..7, −5..6; the column labels are GS[0x1f542 + column] (INIT2@0xaf..0xd2: 0 無属, 1 物理, 2 地脈, 3 冷却, 4 火炎, 5 電撃, 6 神聖, 7 暗黒). UNITECH@0x14b copies them to character_resistances on the first join (saved); SETEN@0x541 and INFOEN@0x17e9 read them. Not saved. |
| `0x52d37c` | unit_default_attack_items | med | investigation | EBINIT: the item (3001..3185) an empty weapon slot holds: EQUIP@0x4a writes it into column 0 of the slot's equipment G[0x6205c] [50][5]; FIELD@0x483, CALCSCOPE@0x52e, DRAWSTATUS@0x9e and FELLOW@0x40dd read it. Not saved. |
| `0x52d764` | unit_exclusive_slot_masks (formerly unit_arm_state_bits) | high | investigation | EBINIT: a mask over the equipment slots, bit k slot k (item_category_slot_masks: 0 weapon to 4 accessory). An item whose slot's bit is set may go on the unit only when its item_wearers lists the unit's character, so one listing no one is refused (SETARMSTATE@0xbf..0x159, by current_unit_id). 1, the weapon slot, for units 20, 22, 23 and 24 only; DRAWTOOLTIP@0xbc1 reads it too. Not saved. |
| `0x52db4c` | unit_equippable_masks | high | investigation | EBINIT: a mask over the item categories, bit c category c, by character (23 units): SETARMSTATE@0x4f..0x8d passes over every item whose category's bit is clear, so the character may equip none of them; STATUS@0x318 and DRAWTOOLTIP@0x149 read it (Kamidori's equippable-category mask). Not saved. |
| `0x52df34` | unit_initial_equipment | med | investigation | EBINIT: five item ids (49 units); SETEN@0x583, UNITECH@0x436 and INFOEN@0x15b3 read them. Not saved. |
| `0x52f2bc` | unit_skills | high | investigation | EBINIT: eight skill ids (2..801; the skill table, Items, skills and the battle). UNITECH@0x172 copies them to character_skills on the first join and sets their learned flags; SETEN@0x5a4 (+7 sites), INFOEN@0x1578 and FIELD@0xc719 read them. Not saved. |
| `0x5319cc` | unit_party_costs | med | investigation | EBINIT: 4..50 for the 24 units who join; UNITECH@0xd2 copies it to character_party_costs on the first join and SETEN@0x32 to the slot's slot_party_costs; INFOEN@0x16a9 and ADDEN@0xde read it. Not saved. |
| `0x531db4` | unit_start_levels | high | investigation | EBINIT: 1..80; UNITECH@0xe5 sets character_levels from it on the first join, SETEN@0x157..0x1a3 sets or raises the slot's level to it, GAMESTART@0xe53, INFOEN@0x1639 and FIELD@0x5eec read it. Not saved. |
| `0x53219c` | unit_level_caps | high | investigation | EBINIT: 99 for all 368 units that write it; SETEN@0x186 and ADDEXP@0x73 read it. Not saved. |
| `0x532584` | unit_auto_level_divisors | high | investigation | EBINIT: 1 for 321 units; SETEN@0x1c5..0x202 raises a slot's level by (G[0x56942] − unit_start_levels) / divisor when G[0x56942] is higher, a stage enemy's own divisor G[0x14dd9a] winning (SETEN@0x1a8). Not saved. |
| `0x53296c` | unit_exp_level_limits | high | investigation | EBINIT: 8..85; the highest level of the unit a fight counts: COMMITBTL@0x1a9..0x1e7 takes the opponent's slot_levels, lowered to this, as its level in the award's level gap (docs/amayui-data-tables.md, Items, skills and the battle: Experience). $3$AGENCY@0x11b9 reads it. Not saved. |
| `0x532d54` | unit_base_stats | high | investigation | EBINIT: base stats; columns by REACH's labels (REACH@0x0..0x3c, read by column at REACH@0x261a): 0 命中, 1 回避, 2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＣＰ, 10 ＨＰ, 11 ＳＰ, 12 ＦＳ. SETEN@0x122 copies them to slot_stats, UNITECH@0xfd to character_stats on the first join; INFOEN draws them (INFOEN@0x1661..0x177d), CALCREVISE@0x320 reads them. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x53601c` | unit_stat_growth | med | investigation | EBINIT: growth per level, columns 2..12 written (アヴァロ's ＨＰ 130); SETEN@0x321, ADDEXP@0x267 and UNITECH@0x264 apply it; hundredths as in Kamidori. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x5392e4` | unit_stat_caps | high | investigation | EBINIT: stat caps, columns 0..8, for the 23 units who join; UNITECH@0x124 copies them to character_stat_caps on the first join. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x53c5ac` | unit_exp_rewards | high | investigation | EBINIT: 10..100; the experience a fight against the unit gives at an equal level, which COMMITBTL scales by the level gap into battle_exp_award (COMMITBTL@0x1a9..0x311) (docs/amayui-data-tables.md, Items, skills and the battle: Experience); INFOEN@0x164d draws it. Not saved. |
| `0x53cd7c` | unit_drop_items | high | investigation | EBINIT: five drop item ids; COMMITBTL@0x445 rolls them, INFOEN@0xd6b and INFOIT@0x1607 list them, UNITECH@0x4ee reads them. Not saved. |
| `0x53e104` | unit_drop_chances | med | investigation | EBINIT: each drop's chance, 1..500 (COMMITBTL@0x613, UNITECH@0x4c2). Not saved. |
| `0x53f48c` | unit_drop_minimums | low | investigation | EBINIT's grid, never written (so 0): a drop counts only when it is at most G[0x928a7 + …] (COMMITBTL@0x457..0x469). Not saved. |
| `0x540814` | unit_drop_required_flags | med | investigation | EBINIT's grid, never written: two story flags (+ 1) a drop, both set in G[0x13d7] for the drop to count (COMMITBTL@0x4ae..0x4f5). Not saved. |
| `0x542f24` | unit_drop_excluding_flags | med | investigation | EBINIT: a story flag (+ 1) per drop that stops it when set in G[0x13d7] (COMMITBTL@0x4fd..0x536); five units write column 0 (5713..5985). Not saved. |
| `0x5442ac` | unit_wide_picture_flags | low | investigation | EBINIT: 1 for 85 units; INFOEN@0xb3f puts the unit's still at x 720 when it is 1, BTL@0x218a reads it at eight sites. Not saved. |
| `0x544694` | unit_dependent_kinds | low | investigation | EBINIT: 2 for カトリト's forms 11 and 12, 1 for the 結騎 50..53 and the 傀 55 and 56; with unit_dependent_owners, ADDEXP@0x2e and COMMITGROW@0x0 take another path for kind 2 with an owner. FELLOW, FIELD, CALCREVISE and DRAWSTATUS read it (13 scripts). Not saved. |
| `0x544a7c` | unit_dependent_owners | low | investigation | EBINIT: the unit a dependant belongs to: 10 カトリト for 11 and 12, 2 フィア for 50..53, 7 ロズリーヌ for 55 and 56 (ADDEXP@0x3c, COMMITGROW@0xe, REACH@0x13e5; 11 scripts). Not saved. |
| `0x544e64` | unit_sortie_links | low | investigation | EBINIT: 10 for units 11 and 12 (カトリト's forms), no other unit; STAGEREADY@0xa1f marks a unit in G[0xea732] when it is unit 8 or its link is 8; the stage-ready scripts, DELCH@0x9e and STAGERAID@0x908 read it. Not saved. |
| `0x54524c` | unit_field_object_types | low | investigation | EBINIT: 7 for the eight 捕食箱 units (725..728; $2$ 769..772), an object type of the stage maps; DRAWOBJ@0x1e0, SETMAPTEX@0x1cf, FIELD@0xc50, SELSTAGE@0xddc and STATUS@0x256 read it. Not saved. |
| `0x545634` | unit_cut_in_columns | low | investigation | EBINIT: 1..3 for 63 units; BTL@0x5513 picks a cell of a local table by it and G[0x6f2466] and creates a texture from it. Not saved. |
| `0x545a1c` | unit_move_routines | med | investigation | EBINIT: SETEN@0x4e..0x55 copies it into the three cells of the slot's slot_move_routines, which MVRTN reads; a stage enemy's G[0x14ddb8] replaces them. Not saved. |
| `0x545e04` | unit_battle_routines | med | investigation | EBINIT: SETEN@0x6c..0x73 copies it into the three cells of the slot's slot_battle_routines, which BTRTN reads; a stage enemy's G[0x14de12] replaces them. Not saved. |
| `0x5461ec` | unit_ranks | med | investigation | EBINIT: 0..4; DRAWSTATUS@0x685, INFOEN@0x14a1 and DRAWSTALL@0x527 draw as many icons as the rank; CHECKFIT@0xb6 and $3$AGENCY@0xc8a read it. Not saved. |
| `0x546ddf` | join_unit_ids | med | investigation | The units UNITECH adds to the party, join_count of them (UNITECH@0x10..0x25); G[0x546de7] and G[0x546def], read with them, are not decoded. Not saved. |
| `0x558745` | item_sort_keys | high | investigation | The list order: INFOIT sorts the ids by it (INFOIT@0x898). ITINIT. Not saved. |
| `0x5596e5` | item_ranks | high | investigation | The rank 0..4, drawn as stars (DRAWTOOLTIP@0x89c); DIG compares it with the dig level (DIG@0x105). ITINIT. Not saved. |
| `0x55a685` | item_categories | high | investigation | The category 0..26 (item_category_names; INFOIT@0xf77); ADDITEM gives nothing of category 0. ITINIT. Not saved. |
| `0x55b625` | item_book_flags | high | investigation | 1 when the item has a book entry (INFOIT@0x8ca, INFO@0x85c). ITINIT. Not saved. |
| `0x55c5c5` | item_not_carried_flags | high | investigation | 1 on 41 key items 5..45 that a new game from a cleared one does not carry over (GAMESTART@0xcdf..0xd1a). ITINIT. Not saved. |
| `0x55d565` | item_least_ranges | high | investigation | The weapon's least range (CALCSCOPE@0x4c; INFOIT@0x11a7). ITINIT. Not saved. |
| `0x55e505` | item_greatest_ranges | high | investigation | The weapon's greatest range (CALCSCOPE@0x58). ITINIT. Not saved. |
| `0x55f4a5` | item_elements | high | investigation | The attack's element 1..7 (INFOIT@0xfaa draws element_names). ITINIT. Not saved. |
| `0x5613e5` | item_affinity_changes | high | investigation | An affinity change per element, in levels (CALCARM@0x0, INFOIT@0x148d, CALCREVISE@0x50b). ITINIT. Not saved. |
| `0x5690e5` | item_wearers | high | investigation | Up to five characters who may equip it, from column 0: SETARMSTATE compares each with current_character_id (the unit's canonical character, else the unit) and refuses the item to any other (SETARMSTATE@0x168..0x1cd); an item with column 0 empty is open to every character, but in a slot of the unit's unit_exclusive_slot_masks (SETARMSTATE@0xfd..0x156). 74 items, characters 1 to 26, three at most. ITINIT. Not saved. |
| `0x56df05` | item_race_masks | high | investigation | A mask over the races, bit r race r: SETARMSTATE@0x1d0..0x208 refuses a nonzero mask's item to a unit whose unit_races bit is clear; DRAWTOOLTIP@0xc8d reads it. No ITINIT layer writes it, so no item has one. Not saved. Bits: bit k stands for `race_names` value k. |
| `0x56eea5` | item_outfit_masks | high | investigation | A mask over the sexes, bit s unit_sexes value s: SETARMSTATE@0x20d..0x245 refuses a nonzero mask's item to a unit whose sex's bit is clear. 4, female only, on 12 revealing outfits; 誘惑の水着鎧's line says 女性専用. ITINIT. Not saved. Bits: bit k stands for `unit_sexes` value k. |
| `0x56fe45` | item_cursed_flags | high | investigation | 1 on ten items FELLOW will not take off (FELLOW@0x10fd). ITINIT. Not saved. |
| `0x570de5` | item_attack_conditions | high | investigation | The level of each condition an attack with it gives (USEITEM@0x55c, CALCDMG@0x1438; INFOIT@0x1045). ITINIT. Not saved. |
| `0x58e2a5` | item_worn_conditions | high | investigation | The level of each condition its wearer has (EQUIP@0xf9, CALCREVISE@0x3d2). ITINIT. Not saved. |
| `0x5ab765` | item_skills | high | investigation | The skill it gives (INFOIT@0xfc1; CALCARM@0x3a; ADDITEM marks it learned). ITINIT. Not saved. |
| `0x5ac705` | item_stats | high | investigation | The stat row, 命中 to ＦＳ (CALCARM@0x17; INFOIT). ITINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x5b9225` | item_extra_bonuses | med | investigation | One more bonus beside the stat row, into G[0x519af6] (CALCARM@0x2e); likely the critical rate. ITINIT. Not saved. |
| `0x5ba1c5` | item_recoveries | high | investigation | The ＨＰ, ＳＰ and ＦＳ a use restores (USEITEM@0x332; INFOIT@0x1280). ITINIT. Not saved. |
| `0x5be045` | item_battle_animations | high | investigation | The weapon's battle animation, into battle_animation_in_play (CALCDMG@0xe6). ITINIT. Not saved. |
| `0x5befe5` | item_prices | high | investigation | Column 0 the price (SHOP), column 1 what it sells for (ADDITEM@0x86, ADDSTOCK, USEITEM, CHANGEARM, ALCHEMY). ITINIT. Not saved. |
| `0x5c2e65` | item_refining_stones | high | investigation | The 錬石 its 錬成 takes, column k for item 391 + k (ALCHEMY@0x58 inline list, ALCHEMY@0x149b..0x14eb; INFOIT@0x14e5). ITINIT. Not saved. |
| `0x5c8c25` | item_defence_units | high | investigation | For a 防衛 item 801..836, the EBINIT unit it sets on the map (FIELD@0x33b5, DRAWCHP@0x959). ITINIT. Not saved. |
| `0x5ccaa5` | equipment_growth_levels | high | investigation | IMINIT, by item: 1 for each growth level the item has (columns 0..8). ALCHEMY strengthens only an item with column 0 (ALCHEMY@0x1fb3), to a level whose column is set (@0x223c); DRAWTOOLTIP draws a mark per column (@0x9d4..0xa0e). 315 items 1001..2930: base 234, $1$ 16, $2$ 1, $3$ 58, $5$ 6. Not saved. |
| `0x5d7685` | equipment_growth_stat_bonuses | med | investigation | IMINIT: never written. Eight values a level that CALCARM would add to ITINIT's G[0x5613e5 + 8 x item] (CALCARM@0x8e). Not saved. |
| `0x625885` | equipment_growth_param_bonuses | high | investigation | IMINIT: thirteen values a level, 13 x level + k: CALCARM adds those of the levels reached to ITINIT's G[0x5ac705 + 13 x item + k] (CALCARM@0xdc..0xf5). 312 items. Not saved. |
| `0x6a47c5` | equipment_growth_extra_values | low | investigation | IMINIT: a value a level on 17 base items; CALCARM adds it to G[0x5b9225 + item], giving G[0x519af6] (CALCARM@0xff..0x111); CALCREVISE@0x4c2 and DRAWTOOLTIP@0x319 read it. What it is, is not established. Not saved. |
| `0x6ae405` | equipment_growth_skills | high | investigation | IMINIT: a skill the item has from level L on; replaces G[0x5ab765 + item] as G[0x519af8] (CALCARM@0x116..0x133), named GS[0x1d4f4 + skill] (DRAWTOOLTIP@0x3d8); ALCHEMY marks it seen (ALCHEMY@0x40aa..0x416b). 97 items: base 61, $1$ 6, $2$ 1, $3$ 26, $5$ 3. Not saved. |
| `0x6b8045` | equipment_growth_next_items | med | investigation | IMINIT's grid: never written. The item a strengthened item would turn into, through SHOWPOP 3 and ADDITEM (ALCHEMY@0xe64..0xeaa). Not saved. |
| `0x6b8fe5` | equipment_growth_next_flags | low | investigation | IMINIT's grid: never written; a flag ALCHEMY sets along with equipment_growth_next_items (ALCHEMY@0xec2..0xeec). Not saved. |
| `0x6b9f86` | recipe_unlocked_snapshot | med | investigation | CHECKRECIPE's copy of recipe_unlocked_flags before it tests (CHECKRECIPE@0x0..). Not saved. |
| `0x6ba36e` | recipe_made_snapshot | med | investigation | CHECKRECIPE's copy of recipe_made_counts at its end. Not saved. |
| `0x6ba756` | recipe_kinds | high | investigation | ALINIT: what the recipe makes, 1 an item, 2 a facility. 458 recipes: base 346, $1$ 17, $2$ 4, $3$ 75, $4$ 4, $5$ 12. GAMESTART loads unlocked and made back for kind above 0 (GAMESTART@0xa80). Not saved. Values: 1 Item, 2 Facility. |
| `0x6bab3e` | recipe_outputs | high | investigation | ALINIT: the item or the facility made, by recipe_kinds (ALCHEMY@0x101d..0x1056, SHOWPOP@0xb2..0xeb); CHECKRECIPE skips a recipe without one. Not saved. |
| `0x6bb30e` | recipe_listed_first_flags | med | investigation | ALINIT: 1 on 17 recipes, listed before the rest (ALCHEMY adds 0x200000 to the sort key of the others, ALCHEMY@0x1947..0x196a) and drawn with a mark (@0x2fac..0x2fcf). Not saved. |
| `0x6bb6f6` | recipe_not_carried_flags | med | investigation | ALINIT: 1 on 65 recipes, whose unlocked flag and made count GAMESTART does not load from the shared profile (GAMESTART@0xa8e..0xabb); while one's made count is 0 ALCHEMY counts the player's holding instead (ALCHEMY@0x1a3a..0x1aab). Not saved. |
| `0x6bbade` | recipe_first_make_goddess_power | high | investigation | ALINIT: the 女神力 the first make gives, through G[0xf8c43] and ADDDP (ALCHEMY@0xbb8..0xbdb, @0xf14..0xf20); shown until made (@0x2ef0..0x2f45). Not saved. |
| `0x6bbec6` | recipe_counter_ids | low | investigation | ALINIT: never written. CHECKRECIPE would test a counter by this id against recipe_counter_minimums (CHECKRECIPE@0x5c..0xd8). Not saved. |
| `0x6bc2ae` | recipe_counter_minimums | low | investigation | ALINIT: never written; the least value of recipe_counter_ids' counter (CHECKRECIPE@0x5c..0xd8). Not saved. |
| `0x6bc696` | recipe_unlock_chances | low | investigation | ALINIT: never written; a chance CHECKRECIPE tests (CHECKRECIPE@0x5c..0xd8). Not saved. |
| `0x6bca7e` | recipe_min_goddess_ranks | high | investigation | ALINIT: the least goddess rank G[0xa40e1] (CHECKRECIPE@0xd9..0xe7); 20 recipes, 4, 8 or 12. Not saved. |
| `0x6bce66` | recipe_required_items | high | investigation | ALINIT: items the player must hold (CHECKRECIPE@0x10c..0x13c); 65 recipes, column 0. Not saved. |
| `0x6bda1e` | recipe_required_facilities | med | investigation | ALINIT: never written; facilities the player must own (CHECKRECIPE@0x164..0x194). Not saved. |
| `0x6be5d6` | recipe_required_flags | high | investigation | ALINIT: story flags that must all be set (CHECKRECIPE@0x1bc..0x1f5). Not saved. |
| `0x6bf95e` | recipe_barring_flags | high | investigation | ALINIT: story flags any of which bars the recipe (CHECKRECIPE@0x216..0x24f). Not saved. |
| `0x6c0ce6` | recipe_ingredient_items | high | investigation | ALINIT: the ingredients, items (columns 0..2 written); ALCHEMY takes them and CHECKRECIPE marks them seen. Not saved. |
| `0x6c1c86` | recipe_ingredient_counts | high | investigation | ALINIT: how many of each ingredient, 1..30. Not saved. |
| `0x6c2c26` | recipe_mutation_chances | med | investigation | ALINIT: never written; the chance of a mutation, 「..の制作で突然変異発生！」 (ALCHEMY@0xbea..0xd14, @0x105b). Not saved. |
| `0x6c300e` | recipe_mutation_kinds | med | investigation | ALINIT: never written; what a mutation makes, 2 a facility (ALCHEMY@0xbea..0xbf8). Not saved. |
| `0x6c33f6` | recipe_mutation_outputs | med | investigation | ALINIT: never written; the item or facility a mutation makes (ALCHEMY@0xbff, @0x22d1). Not saved. |
| `0x6c37de` | recipe_mutation_required_flags | med | investigation | ALINIT: never written; story flags that must be set for a mutation (ALCHEMY@0x2304..0x233d). Not saved. |
| `0x6c3fae` | recipe_mutation_barring_flags | med | investigation | ALINIT: never written; a story flag that bars a mutation (ALCHEMY@0x2341..). Not saved. |
| `0x6c533d` | trainee_pictures | high | investigation | RCINIT, by character: the picture, CR050..CR056.AGF on 50..53, 55, 56 (REACH@0x1920); CALCREVISE loads a unit's drills only when its character has one (CALCREVISE@0x1dc..0x1ea). Not saved. |
| `0x6c53a1` | trainee_voices | high | investigation | RCINIT, by character: five voices (REACH@0x13f1, @0x14b2, @0x2027, @0x21a8). Not saved. |
| `0x6c5595` | drill_orders | high | investigation | DRINIT, by drill: the order REACH sorts by (REACH@0x19b6). Not saved. |
| `0x6c55f9` | drill_prerequisites | high | investigation | DRINIT, by drill: the drill that must be done first; the drill is open only once that one's drill_states has bits 0 and 1 (REACH@0x1a8e..0x1ac8). Not saved. |
| `0x6c565d` | drill_material_counts | high | investigation | DRINIT, by drill: how many units it takes; a drill exists where it is set (REACH@0x19e8, @0xcbe..0xcc5). Not saved. |
| `0x6c56c1` | drill_material_races | high | investigation | DRINIT, by drill: the units' race when set, matched with G[0x52a0b4 + unit] (鬼 is 4; CHECKFIT@0xcc..0xfd). Not saved. |
| `0x6c5725` | drill_material_sexes | high | investigation | DRINIT, by drill: the units' sex when set, matched with G[0x52a49c + unit] (CHECKFIT@0xfe..0x12f). Not saved. Values: 1 Male, 2 Female. |
| `0x6c5789` | drill_material_elements | high | investigation | DRINIT, by drill: the units' element when set, matched with G[0x52b054 + unit] (冷却 is 3; CHECKFIT@0x130..0x161). Not saved. |
| `0x6c57ed` | drill_material_min_ranks | high | investigation | DRINIT, by drill: the units' least rank, G[0x5461ec + unit] at least this (CHECKFIT@0xaf..0xcb); the text's ★n以上 is the value + 1. Not saved. |
| `0x6c5851` | drill_resistance_bonuses | high | investigation | DRINIT, by drill: resistances it adds, by element 1..7 (REACH@0x265b); CALCREVISE adds a done drill's into G[0x621ba + 8 x unit + k] (CALCREVISE@0x245..0x282). Not saved. |
| `0x6c5b71` | drill_stat_bonuses | high | investigation | DRINIT, by drill: the thirteen stats it adds (ＨＰ ＳＰ ＦＳ 命中 回避 物攻 物防 魔攻 魔防 敏捷 運 移動 ＣＰ; REACH@0x2608); CALCREVISE adds a done drill's into G[0x624da + 13 x unit + k] (CALCREVISE@0x28d..0x2ca). Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x6c6085` | drill_skills | high | investigation | DRINIT, by drill: a skill it teaches, named GS[0x1d4f4 + skill] (REACH@0x25c9..0x25ea), given through ADDSKILL when done (REACH@0xdbf..0xe05). Not saved. |
| `0x6c60ea` | shop_offer_items | high | investigation | SHINIT, by slot of the shop in play: the item offered, slots 1..81 (items 204..2819, the same in shops 1 and 2), gated by goddess rank and story flags as written. SHOP marks them in buy mode, sorts by G[0x558745] and prices by ITINIT's G[0x5befe5 + 3 x item + mode] (SHOP@0xbe9..0xc4e). Not saved. |
| `0x6c61b2` | shop_keeper_character | med | investigation | SHINIT: the keeper's character, 1 in shop 1, 2 in shop 2; SHOP puts it in character_in_play (SHOP@0x121b). Not saved. |
| `0x6c61b3` | shop_keeper_picture | high | investigation | SHINIT: the keeper's figure, 0x24e CS006BAA.AGF in shop 1 (SHOP@0x1372, @0x140d..0x1430). Not saved. |
| `0x6c61b4` | shop_background | high | investigation | SHINIT: the background, 0x4e00 BG006AA.AGF in shop 1, 0x24d BG022AA.AGF in shop 2 (SHOP@0x135d, @0x138d). Not saved. |
| `0x6c61b5` | shop_keeper_voices | high | investigation | SHINIT: the keeper's voices, DIE0460..0463.OGG in shop 1 (SHOP@0x120d, @0x12ca..0x12d1). Not saved. |
| `0x6c65a2` | skill_sort_keys | high | investigation | The list order (INFOSK@0x8a9, BTL@0x360; CALCDMG, SETTOOLLIST and SHOWGROW sort by it). SKINIT. Not saved. |
| `0x6c698a` | skill_rank_one_ids | med | investigation | For a ranked skill, the id of its rank Ⅰ (BTL@0xae1, CALCREVISE@0x8cf). SKINIT. Not saved. |
| `0x6c6d72` | skill_capture_families | med | investigation | 501 on 結騎捕獲 and 結騎捕獲・改; SCJUMP@0xec81 tests the acting unit's skill for 501. SKINIT. Not saved. |
| `0x6c715a` | skill_categories | high | investigation | The category 1..13 (skill_category_names; INFOSK@0xea2; FIELD, CALCBTPARAM, SELACT, CALCSCOPE). SKINIT. Not saved. |
| `0x6c7542` | skill_transfer_targets | low | investigation | On the four transfer skills, which cells FIELD lets it target (FIELD@0x4b6a..0x4ba6). SKINIT. Not saved. |
| `0x6c792a` | skill_book_flags | high | investigation | 1 when the skill has a book entry (INFOSK@0x8db, INFO@0x998). SKINIT. Not saved. |
| `0x6c7d12` | skill_set_on_learn_flags | med | investigation | 1 on four skills ADDSKILL also writes into column 3 of the unit's G[0x71fd4] entries (ADDSKILL@0x51..0xdb); FELLOW and SETTOOLLIST test it. SKINIT. Not saved. |
| `0x6c80fa` | skill_costs | med | investigation | The cost of setting the skill, checked against G[0x624e3] (FELLOW@0x135e; INFOSK@0x1063). SKINIT. Not saved. |
| `0x6c84e2` | skill_bundled_skills | high | investigation | The skills learning it also teaches (ADDSKILL@0x132, ADDITEM@0x17c). SKINIT. Not saved. |
| `0x6c986a` | skill_least_ranges | high | investigation | The least range (INFOSK@0xfad; CALCSCOPE, SELACT). SKINIT. Not saved. |
| `0x6c9c52` | skill_greatest_ranges | high | investigation | The greatest range (INFOSK@0xfdf, CALCSCOPE@0x193). SKINIT. Not saved. |
| `0x6ca422` | skill_area_targets | med | investigation | For an area skill, whom it strikes, 3 on the 範回 and 範支 ones (SETBOMBTARGET@0x61, BOMBSEEK, SELBOMB, FIELD). SKINIT. Not saved. |
| `0x6ca80a` | skill_area_shapes | med | investigation | For an area skill, its area shape 1..5 (BOMBSEEK@0x50, INFOSK@0x130f). SKINIT. Not saved. |
| `0x6cabf2` | skill_area_sizes | med | investigation | For an area skill, the area's size 2..5 (INFOSK@0x100f, FIELD@0x6b37, SELBOMB). SKINIT. Not saved. |
| `0x6cb7aa` | skill_conditions | high | investigation | The level of each condition it gives (INFOSK@0xf0a, FIELD@0x705a, CALCDMG). SKINIT. Not saved. |
| `0x6d2cda` | skill_stats | high | investigation | The stat row while it acts (INFOSK@0x1077..0x1302; CALCDMG, CALCBTPARAM, CALCREVISE, CALCSUPPORT). SKINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x6d5fa2` | skill_extra_bonuses | med | investigation | One more bonus beside the stat row (INFOSK@0x119d, CALCDMG@0xa02, CALCREVISE, CALCSUPPORT); likely the critical rate. SKINIT. Not saved. |
| `0x6d638a` | skill_recoveries | high | investigation | ＨＰ healed, the ＳＰ it costs as a negative, ＦＳ (INFOSK@0x111f..0x1190, FIELD@0x3586). SKINIT. Not saved. |
| `0x6d6f42` | skill_exp_rewards (formerly skill_durations) | high | investigation | SKINIT: 5 on 15 skills of categories 7, 8, 11 and 12 (回復, 支援, 範回, 範支: 401..404, 411..413, 451..454, 731, 732, 802, 803): the experience a use on the field gives its user. Its only readers are FIELD's two skill awards, which set experience_award_amount to it when it is above 0 and the user is on side 1 (FIELD@0x71a5..0x71e9, @0x8336..0x837a). Not saved. |
| `0x6d732a` | skill_chances | low | investigation | A percent drawn as 100 when 0 (INFOSK@0x1031..0x1056, CALCDMG@0x764, BTL@0xb14); likely the chance it works. SKINIT. Not saved. |
| `0x6d7712` | skill_battle_animations | high | investigation | The battle animation, into battle_animation_in_play (BTL@0x13a0, CALCDMG@0xc0). SKINIT. Not saved. |
| `0x6d926a` | skill_capture_flags | med | investigation | 1 on the three capturing attacks (BTRTN@0xfe, FIELD@0xb381). SKINIT. Not saved. |
| `0x6d9a3a` | skill_area_pictures | med | investigation | A picture FIELD sets as a texture for an area skill (FIELD@0x78fd..0x7920). SKINIT. Not saved. |
| `0x6da5f4` | condition_groups | high | investigation | The group whose race_condition_percents entry applies (ADDILLSUB@0x13, CALCILL@0x89). ILINIT. Not saved. |
| `0x6da612` | condition_ward_skills | high | investigation | The skill that keeps it off: ADDILLSUB gives no level to a unit with it (ADDILLSUB@0x33..0x5a). ILINIT. Not saved. |
| `0x6da630` | condition_unrestricted_flags | med | investigation | 1 when CALCILL gives it also to units whose G[0x52a884 + ...] is set (CALCILL@0x19..0x43). ILINIT. Not saved. |
| `0x6da64e` | condition_recover_flags | med | investigation | 1 on 6..13: RECOVER resets the unit's level to G[0x6fda6 + 30 x unit + condition] (RECOVER@0x71); EQUIP@0x196. ILINIT. Not saved. |
| `0x6da66c` | condition_icons | high | investigation | A frame, the condition's icon (DRAWILLTIP@0x225, DRAWCHSTATE@0x164). ILINIT. Not saved. |
| `0x6da68a` | condition_turns | med | investigation | A number per level ADDILLSUB uses when it gives the condition (ADDILLSUB@0x179); likely the turns it lasts, -1 for good. ILINIT. Not saved. |
| `0x6da720` | condition_stat_changes | high | investigation | The change to stats 0..8 per level, 9 x (level - 1) + stat, added to the unit's G[0x624da] (CALCREVISE@0xb3c..0xb7d). ILINIT. Not saved. |
| `0x6dac66` | condition_critical_steps | med | investigation | On 高揚 and 痛打, value x level / 5 added to the unit's G[0x62a84] (CALCREVISE@0xb8e). ILINIT. Not saved. |
| `0x6dac84` | condition_turn_recoveries | high | investigation | The ＨＰ, ＳＰ and ＦＳ change per turn and level, 3 x (level - 1) + k (CALCDMG@0x1560, FIELD@0xbc1d). ILINIT. Not saved. |
| `0x6dae46` | degree_cost_limits | low | investigation | DGINIT: 10..160 by degree; the table's leader. ORGANIZE@0x197 adds G[0x93475] / 10 to the current degree's, CALCOCC@0x59a writes it with more into G[0x56d6b], and CALCDR@0xbc..0xd8 adds a degree change's difference to G[0x56d6b] while G[0xb226] is set. What G[0x56d6b] limits is not read. Not saved. |
| `0x6daeaa` | degree_class_change_columns | high | investigation | DGINIT: the column of フィア's character_class_change_state a degree unlocks (1..15 for degrees 2..16): CHECKDEGREE@0x27..0x9d sets bit 1 there for each degree up to current_degree whose bit 0 is clear, then runs CALCCC. Not saved. |
| `0x6daf0e` | degree_story_flags | high | investigation | DGINIT: a story flag + 1 (7502..7517), which CALCDR@0x77..0xa1 sets in G[0x13d7] for each degree the points reach. Not saved. |
| `0x6daf72` | degree_thresholds | high | investigation | DGINIT: the points a degree needs, 100 for degree 2 … 99,000 for 16 (degree 1 has none), each written ahead of its degree's leader (so init_layout reports G[0x6daf73]). CALCDR@0x27..0x72 sets current_degree to the highest degree degree_points reaches; ALCHEMY, ALLMAP, DRAWCHP, FELLOW, INFOFA and REIGN read the current degree's. Not saved. |
| `0x6dafd7` | outfit_link_sort_keys | high | investigation | The list order; the highest link that fits wins (CALCOUTFIT@0x8b). OFINIT. Not saved. |
| `0x6db3bf` | outfit_link_slot_masks | high | investigation | Per slot, -1 for an empty slot or a mask of item categories (CALCOUTFIT@0x144..0x1a8, INFOOF@0xd72). OFINIT. Not saved. |
| `0x6dc747` | outfit_link_slot_items | high | investigation | Per slot, the item that must be worn (CALCOUTFIT@0x10e, INFOOF@0xd34). OFINIT. Not saved. |
| `0x6ddeb7` | outfit_link_affinity_changes | high | investigation | An affinity change per element, added to the unit's G[0x621ba] (CALCREVISE@0x6b3, DRAWOUTFITTIP@0x254). OFINIT. Not saved. |
| `0x6dfdf7` | outfit_link_attack_conditions | high | investigation | The level of each condition its attacks give (CALCDMG@0x144a, INFOOF@0xe9a). OFINIT. Not saved. |
| `0x6e7327` | outfit_link_worn_conditions | high | investigation | The level of each condition its wearer has (EQUIP@0x124, CALCREVISE@0x644). OFINIT. Not saved. |
| `0x6ee857` | outfit_link_skills | high | investigation | The skill it gives, written into the unit's G[0x62ab6 + 14 x unit + 9] (CALCREVISE@0x742, DRAWOUTFITTIP@0x84). OFINIT. Not saved. |
| `0x6eec3f` | outfit_link_stats | high | investigation | The stat row (INFOOF@0xfe0, CALCREVISE). OFINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x6f1f07` | outfit_link_extra_bonuses | med | investigation | One more bonus, added to the unit's G[0x62a84] (CALCREVISE@0x729); likely the critical rate. OFINIT. Not saved. |
| `0x6f22ef` | affinity_level_percents | high | investigation | The damage percent of each affinity level, 150 down to 0, and -100 for 吸収 (CALCBTPARAM@0x8df, SELACT@0x18e0, the RTN_M providers). AFINIT. Not saved. |
| `0x6f22fb` | race_condition_percents | high | investigation | A race's percent for a condition group, 10 x race + group, groups 1..7 (the group is condition_groups); ADDILLSUB gives no condition whose entry is 0 (ADDILLSUB@0x13..0x2c, CALCILL@0x90). AFINIT. Not saved. |
| `0x6f23c3` | item_category_icons | med | investigation | A frame per item category, its icon (21, 31..61). AFINIT. Not saved. |
| `0x6f23eb` | item_category_slot_masks | high | investigation | The equipment slots an item category takes, bit 4 x slot for slots 0 weapon to 4 accessory (DRAWTOOLTIP@0x39, CHANGEARM@0x49, FELLOW@0x287d, SETARMSTATE@0xbf); bits 5, 6 and 14 are set too, their meaning unread. AFINIT. Not saved. |
| `0x6f243b` | skill_category_icons | high | investigation | A frame per skill category, its icon (DRAWSTATUS@0xa76, FELLOW@0x3fef, SELACT@0x128c, SELBOMB@0xf00). AFINIT. Not saved. |
| `0x6f3420` | battle_animation_part_effects | high | investigation | The effect of each of six parts, a BTANINIT case (BTANINIT@0x7b). BTANINIT2. Not saved. |
| `0x6f4b90` | battle_animation_part_times | med | investigation | A time per part in milliseconds (BTL@0x45ed, @0x4706); likely when it starts. BTANINIT2. Not saved. |
| `0x6f6300` | battle_animation_lengths | med | investigation | The animation's length: BTL ends it once its clock passes it and 500 more (BTL@0x4a10..0x4a4e). BTANINIT2. Not saved. |
| `0x6ff5ac` | item_category_tabs | high | investigation | The book tab of each item category 1..27, an inline copy at INIT2@0x122 (基本 keeps 0); read by INFOIT@0x8e9, @0xf8e, ALCHEMY@0x1b56, DRAWTOOLTIP@0x7fe, SETTOOLLIST@0x105, SHOP and FELLOW@0xb84. INIT2. Not saved. |
| `0x70154b` | castle_slot_x | high | investigation | REIGN, by slot: the slot cell's x on the 38 x 38 board, CTINIT's column + 2 (REIGN@0x1cba..0x1ccf). Not saved. |
| `0x7017a3` | castle_slot_y | high | investigation | REIGN, by slot: the slot cell's y, CTINIT's row + 2 (REIGN@0x1cd4..0x1cdb). Not saved. |
| `0x7019fb` | castle_cell_slot_indexes | high | investigation | REIGN, by cell 38 x y + x of the 38 x 38 board: the cell's slot (REIGN@0x1ce0..0x1ceb); SETGARDEN looks a fixed facility's slot up in it (SETGARDEN@0x9b). Not saved. |
| `0x701f9f` | castle_cell_link_marks | high | investigation | COUNTLINK, by cell: bit k set when the cell is part of a matched pattern of link k (COUNTLINK@0x471..0x47c). Not saved. |
| `0x702543` | castle_cell_flags | high | investigation | REIGN, by cell: bit 0 a placeable cell of an open region (REIGN@0x1e1d..0x1eb8), bit 1 a unit's spot (REIGN@0x1ebe..0x1f35); SETGARDEN places only on bit 0 cells (SETGARDEN@0x113..0x125). Not saved. |
| `0x702ae7` | facility_kind_scripts | high | investigation | The script a facility of a kind runs: 3 SHOP, 6 REACH (INIT2@0x203, @0x208), 7 $3$AGENCY ($3$AUTORUN@0xd4). DEAL and REIGN read it by PLINIT's kind G[0x7042e1 + facility] and run the script (DEAL@0xa2..0xc5, REIGN@0x109a). Not saved. |
| `0x702b4b` | castle_cell_kinds | high | investigation | CTINIT, by cell 34 x y + x: 0 no cell; any other value a castle cell, which REIGN numbers as a slot (REIGN@0x1c5d..0x1cfd); 2 a cell a facility may stand on once its region is open (REIGN@0x1e63..0x1eb3); 3 a cell where a unit stands (REIGN@0x20c2). The fragments turn some 1 cells into 2 or 3. Not saved. Values: 0 No cell, 1 Castle cell, 2 Placeable, 3 Unit spot. |
| `0x702fcf` | castle_cell_regions | high | investigation | CTINIT, by cell: the region the cell belongs to, 0..27 (REIGN@0x371, @0x1e7c, @0x20e2); its cells are placeable only while castle_region_open_flags holds for it. Not saved. |
| `0x703453` | castle_cell_fixed_facilities | high | investigation | CTINIT, by cell: a fixed facility standing there (1..4, 7, 9..13, 15, 16), which SETGARDEN puts into the layout's slot of that cell (SETGARDEN@0x3a..0xb6). $1$CTINIT adds 15 at (9, 17), $3$CTINIT 16 at (14, 3). Not saved. |
| `0x7038d7` | castle_cell_unit_spots | med | investigation | CTINIT, by cell, 0..50: on a kind 3 cell of an open region REIGN keeps the cell's slot in castle_unit_slots at this value (REIGN@0x20b0..0x2117); that the value is a unit id is inferred from that and from SETREIGNTEX's drawing of castle_units. $3$ adds 25, $5$ 26. Not saved. |
| `0x703d5c` | castle_region_orders | high | investigation | CTINIT, by region: the drawing order; REIGN sorts the 30 ids by it (REIGN@0x286). Not saved. |
| `0x703d7a` | castle_region_min_goddess_ranks | high | investigation | CTINIT, by region: the least goddess rank to open the region (REIGN@0x1da4..0x1db9). Never written, so 0. Not saved. |
| `0x703d98` | castle_region_required_items | high | investigation | CTINIT, by region: an item the player must hold (stock above 0) for the region to open (REIGN@0x1dba..0x1de4); 12 regions, items 45..58. Not saved. |
| `0x703db6` | castle_region_required_facilities | high | investigation | CTINIT, by region: a facility the player must own (facility_owned_counts above 0) for the region to open (REIGN@0x1de5..0x1e0f); 14 regions, facilities 1..16. Not saved. |
| `0x703dd4` | castle_region_x | med | investigation | CTINIT, by region: its x on the castle picture (REIGN@0x26f1). Not saved. |
| `0x703df2` | castle_region_y | med | investigation | CTINIT, by region: its y; when the region opens REIGN lowers castle_view_top to y - 100 if it is above (REIGN@0x1d73..0x1d96), and draws at it (@0x26ff). Not saved. |
| `0x703e10` | castle_region_pictures | high | investigation | CTINIT, by region: the picture, loaded as texture 0x52 + region while the region is open (SETREIGNTEX@0x47..0x86); a region without one never opens (REIGN@0x1d33). 26 regions: base 1..16, 18, 24..26; $1$ 23; $3$ 19..22; $5$ 27. Not saved. |
| `0x703e31` | facility_orders | high | investigation | PLINIT: the order; ALCHEMY sorts by it or'ed with 0x100000 (ALCHEMY@0x191c), INFOPL (@0x7c7), SELPLANT and SELFORT too. Not saved. |
| `0x703f5d` | facility_book_flags | high | investigation | PLINIT: 1 when the facility has a book entry: INFO loads its facility_seen_flags from the shared profile (INFO@0x931..0x946) and INFOPL lists only these (@0x7f9). Set on all 113. Not saved. |
| `0x704089` | facility_grades | low | investigation | PLINIT: 1..4 on 59 facilities, drawn as four marks filled up to it (INFOPL@0x1062..0x108c; DRAWPLANTTIP@0x203). What it grades is not established. Not saved. |
| `0x7041b5` | facility_ground_flags | med | investigation | PLINIT: 1 on 花畑 96 and the fields 107..110, 120, 121, drawn as ground, object 0x5dc + slot, instead of by depth (DRAWPLANT@0xfd..0x152); REIGN tests it (@0x1384, @0x19a5). Not saved. |
| `0x7042e1` | facility_kinds | high | investigation | PLINIT: what clicking the facility does (REIGN@0x102e..0x10d8): 1 system mode 7, STUDIO; 2 CHECKSTAGE and SELSTAGE; else facility_kind_scripts' script through DEAL. 1 アヴァロの工房, 2 城砦内部入口, 3 ディートヘルムの店, 6 訓練場, 7 ホカモンセンター ($3$), 4 the other 108. ADDPLANT ignores a facility of kind 0 (ADDPLANT@0x1..0xf). Not saved. Values: 1 Workshop, 2 Stage select, 3 Shop, 4 Building, 5 Ornament, 6 Training, 7 Agency. |
| `0x70440d` | facility_kind_arguments | high | investigation | PLINIT: the kind's argument: facility 3's stage group 2, put into G[0xb228] for SELSTAGE (REIGN@0x107e), and facility 11's shop 1, put into shop_in_play (REIGN@0x10b4). Not saved. |
| `0x704539` | facility_widths | high | investigation | PLINIT: the footprint's width in cells, 1 or 2 (INFOPL@0xcee; SETGARDEN@0x1c5..0x1d3; DRAWPLANT@0x159). Not saved. |
| `0x704665` | facility_depths | high | investigation | PLINIT: the footprint's depth in cells, 1 or 2 (INFOPL@0xd0b; SETGARDEN@0x1a1..0x1af; DRAWPLANT@0x121). Not saved. |
| `0x704791` | facility_fixed_flags | high | investigation | PLINIT: 1 for the 12 固定配置 facilities (1..4, 7, 9..13, 15, 16): placed by castle_cell_fixed_facilities and never moved (SETGARDEN@0x5c..0x86, @0x171..0x18d), one copy at most (ADDPLANT@0x4f..0x5d, ALCHEMY@0xc17). Not saved. |
| `0x7049e9` | facility_link_bits | high | investigation | PLINIT: the 結陣 the facility takes part in, bit k for LKINIT's link k (2 双, 4 列, 8 箱, 16 突, 32 鈎, 64 雷, matching the heading's note); COUNTLINK copies it into the cells and matches LKINIT's 3 x 3 patterns (COUNTLINK@0x295, @0x2a4..0x51d). Not saved. |
| `0x704b15` | facility_pictures | high | investigation | PLINIT: the picture, loaded as texture 300 + facility for each placed one (SETREIGNTEX@0x90..0xd0); ALCHEMY, INFOPL, SHOWPOP, DEBUGREIGN. Not saved. |
| `0x704d6d` | facility_draw_widths | high | investigation | PLINIT: the width drawn (DRAWPLANT@0x252, SHOWPOP@0x354). Not saved. |
| `0x704e99` | facility_draw_heights | high | investigation | PLINIT: the height drawn (DRAWPLANT@0x259, SHOWPOP@0x35b). Not saved. |
| `0x704fc5` | facility_frame_columns | med | investigation | PLINIT: the picture's frame columns (animate-gfx-srcrect-loop's last argument, DRAWPLANT@0x242; ALCHEMY@0x3dac divides the width by it). Not saved. |
| `0x7050f1` | facility_frame_rows | med | investigation | PLINIT: the picture's frame rows; ALCHEMY and INFOPL divide the height by it (ALCHEMY@0x3dcd, INFOPL@0xfe9). Not saved. |
| `0x70521d` | facility_frame_counts | high | investigation | PLINIT: the frame count; DRAWPLANT animates the facility only when set (DRAWPLANT@0x1e6..0x242). Not saved. |
| `0x705349` | facility_animation_lengths | high | investigation | PLINIT: the animation loop's length; DRAWPLANT gives each frame this divided by facility_frame_counts (DRAWPLANT@0x21f..0x22d). Not saved. |
| `0x7055a1` | facility_upkeep | med | investigation | PLINIT: never written. COUNTLINK subtracts value x placed copies from castle_income (COUNTLINK@0xac..0xba) and INFOPL shows income - upkeep (@0xd26). Not saved. |
| `0x7056cd` | facility_incomes | high | investigation | PLINIT: income, ten times the gifl a placed copy brings a day (宿屋 1000 is 【配置】収入100ギフル): COUNTLINK sums value x copies into castle_income (COUNTLINK@0x97..0xa5). 23 facilities. Not saved. |
| `0x7057f9` | facility_command_bonuses | high | investigation | PLINIT: 指揮力, ten times (+1 is 10), summed into castle_command_power (COUNTLINK@0xc1..0xcf). Not saved. |
| `0x705925` | facility_gather_dig_bonuses | high | investigation | PLINIT: 採取LV and 発掘LV, ten times, summed into castle_gather_dig_levels (COUNTLINK@0x154..0x198). Not saved. Columns: 0=gather, 1=dig. |
| `0x705b7d` | facility_capture_bonuses | high | investigation | PLINIT: 捕獲上限, ten times (檻 +20, 訓練用詰所 +40, and 訓練場), summed into castle_capture_bonus (COUNTLINK@0xd6..0xe4). Not saved. |
| `0x705dd5` | facility_defense_bonuses | high | investigation | PLINIT: 防衛LV, ten times, summed into castle_defense_level (COUNTLINK@0x100..0x10e). Not saved. |
| `0x705f01` | facility_skill_rate_bonuses | high | investigation | PLINIT: スキル発動率 in tenths of a percent, summed into castle_skill_rate_bonus (COUNTLINK@0x115..0x123). Not saved. |
| `0x70602d` | facility_skill_physical_bonuses | high | investigation | PLINIT: スキルの物攻, ten times, summed into castle_skill_physical_bonus (COUNTLINK@0x12a..0x138). Not saved. |
| `0x706159` | facility_skill_magic_bonuses | high | investigation | PLINIT: スキルの魔攻, ten times, summed into castle_skill_magic_bonus (COUNTLINK@0x13f..0x14d). Not saved. |
| `0x706285` | facility_resistance_bonuses | high | investigation | PLINIT: resistances in tenths, by element 1..7 (物理, 地脈, 冷却, 火炎, 電撃, 神聖, 暗黒, as the 【配置】 lines name them), summed into castle_resistance_bonuses (COUNTLINK@0x1e2..0x226; INFOPL@0xd78..0xe85). Not saved. |
| `0x706be5` | facility_recovery_bonuses | high | investigation | PLINIT: HP, SP and FS recovery in percent, summed into castle_recovery_percents (COUNTLINK@0x19b..0x1df). Not saved. Columns: 0=hp, 1=sp, 2=fs. |
| `0x706f69` | facility_production_periods | high | investigation | PLINIT: the days between yields of facility_products (養蚕水車 5); ADDPROG produces only with it (ADDPROG@0x90..0x108). 18 facilities. Not saved. |
| `0x707095` | facility_products | high | investigation | PLINIT: the item a placed copy produces, given through ADDITEM (ADDPROG@0xeb). Not saved. |
| `0x7071c1` | facility_placed_story_flags | med | investigation | PLINIT: never written. A story flag that SETGARDEN would set to whether the facility is placed (SETGARDEN@0x2b6..0x2e7); GAMESTART@0xb07 reads it too. Not saved. |
| `0x7072ed` | facility_copy_goddess_ranks | high | investigation | PLINIT: the goddess rank copy k needs, column k, 0 for no more: ADDPLANT keeps the owned count within the leading columns at or below the rank (ADDPLANT@0x65..0xdd), ALCHEMY likewise (@0xc2d..0xc89), INFOPL shows them (@0xea1..0xeec). Not saved. |
| `0x707dde` | formation_link_stats | high | investigation | The stat row (DRAWLINKTIP@0xb1..). LKINIT. Not saved. Columns: 0=accuracy, 1=evasion, 2=physical_attack, 3=physical_defense, 4=magic_attack, 5=magic_defense, 6=agility, 7=luck, 8=movement, 9=cp, 10=max_hp, 11=max_sp, 12=max_fs. |
| `0x707f64` | formation_link_weights | low | investigation | 5 on 雷結陣: COUNTLINK adds it times the formation's count into G[0x93486] (COUNTLINK@0x501..0x516). LKINIT. Not saved. |
| `0x707f82` | formation_link_patterns | med | investigation | Up to four bit patterns of the shape COUNTLINK matches on the grid (COUNTLINK@0x2c1, @0x3be..0x3f4). LKINIT. Not saved. |
| `0x708025` | glossary_unlocked_flags | high | investigation | The glossary entries INFO has found open, rebuilt each time it runs (INFO@0x58c..0x684). Not saved. |
| `0x70840d` | profile_unlocked_flags | high | investigation | The profiles INFO has found open, rebuilt each time it runs (INFO@0x68e..0x7c7); INFOCH reads it (INFOCH@0xa0f). Not saved. |
| `0x7087f5` | installed_appends_mask | high | investigation | Bit n is set by $n$AUTORUN, for the five appends ($1$AUTORUN@0xde, $2$AUTORUN@0xd4, $3$AUTORUN@0xef, $4$AUTORUN@0xde, $5$AUTORUN@0xde). 684 reads: the scenes, TITLE, SAVE, and GAMESTART, which compares it with the mask GAMECLEAR stores in the shared profile (GAMESTART@0x6..0x69, GAMECLEAR@0xf7c). Not saved (it lies above the prefix); the drivers set it on every boot and load. |
| `0x708876` | close_chain_script_ids | high | investigation | Hook chain: slot 0 CLOSE (INIT2@0x1e0), slot n $n$CLOSE (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 0 of the [2][32] block it starts, walked by ALLMAP (ALLMAP@0x36), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708896` | start_chain_script_ids | high | investigation | Hook chain: slot 0 START (INIT2@0x1e5), slot n $n$START (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 1 of the [2][32] block close_chain_script_ids starts, walked by REIGN (REIGN@0x5c), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7088b6` | stageready_chain_script_ids | high | investigation | Hook chain: slot 0 STAGEREADY (INIT2@0x1ea), slot n $n$STAGEREADY (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 0 of the [5][32] block it starts, which FIELD walks by a row it sets first (FIELD@0xdf9, walk @0x3e24), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7088d6` | stageclose_chain_script_ids | high | investigation | Hook chain: slot 0 STAGECLOSE (INIT2@0x1ef), slot n $n$STAGECLOSE (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 1 of the [5][32] block from stageready_chain_script_ids (FIELD@0x10ab7, walk @0x3e24), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7088f6` | stageround_chain_script_ids | high | investigation | Hook chain: slot 0 STAGEROUND (INIT2@0x1f4), slot n $n$STAGEROUND (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 2 of the [5][32] block from stageready_chain_script_ids (FIELD@0xb76e, walk @0x3e24), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708916` | stageraid_chain_script_ids | high | investigation | Hook chain: slot 0 STAGERAID (INIT2@0x1f9), slot n $n$STAGERAID (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 3 of the [5][32] block from stageready_chain_script_ids (FIELD@0xccc2, walk @0x3e24), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708936` | setstageflag_chain_script_ids | high | investigation | Hook chain: slot 0 SETSTAGEFLAG (INIT2@0x1fe), slot n $n$SETSTAGEFLAG (the drivers' writes, $1$AUTORUN@0x75..0xcf); row 4 of the [5][32] block from stageready_chain_script_ids (FIELD@0xcd6d), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708956` | sunset_chain_script_ids | high | investigation | Hook chain: slot 0 SUNSET (INIT2@0x1db), slot n $n$SUNSET (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by ADDPROG (ADDPROG@0x136), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708976` | ready_chain_script_ids | high | investigation | Hook chain: slot 0 READY (INIT2@0x1d6), slot n $n$READY (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by SETADVFLAG (SETADVFLAG@0x1d), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708996` | scjump_chain_script_ids | high | investigation | Hook chain: slot 0 SCJUMP (INIT2@0x1a4), slot n $n$SCJUMP (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by ALLMAP, FIELD, REIGN, SELSTAGE and STUDIO (ALLMAP@0xc5, FIELD@0x2fe, REIGN@0xc5, SELSTAGE@0xcc4), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7089b6` | btaninit_chain_script_ids | high | investigation | Hook chain: slot 0 BTANINIT (INIT2@0x1a9), slot n $n$BTANINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by BTL (BTL@0x456b, @0x4641), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7089d6` | ccinit_chain_script_ids | high | investigation | Hook chain: slot 0 CCINIT (INIT2@0x1b3), slot n $n$CCINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by CALCCC (CALCCC@0x40), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x7089f6` | aminit_chain_script_ids | high | investigation | Hook chain: slot 0 AMINIT (INIT2@0x1ae), slot n $n$AMINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by ALLMAP (ALLMAP@0x140), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708a16` | cdinit_chain_script_ids | high | investigation | Hook chain: slot 0 CDINIT (INIT2@0x1b8), slot n $n$CDINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by FIELD (FIELD@0x9ea3), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708a36` | mpinit_chain_script_ids | high | investigation | Hook chain: slot 0 MPINIT (INIT2@0x1bd), slot n $n$MPINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by SETFIELD (SETFIELD@0x33), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708a56` | stinit_chain_script_ids | high | investigation | Hook chain: slot 0 STINIT (INIT2@0x1c2), slot n $n$STINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by SETSTAGE (SETSTAGE@0x169), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708a76` | shinit_chain_script_ids | high | investigation | Hook chain: slot 0 SHINIT (INIT2@0x1c7), slot n $n$SHINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by SHOP (SHOP@0xbcd), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708a96` | drinit_chain_script_ids | high | investigation | Hook chain: slot 0 DRINIT (INIT2@0x1cc), slot n $n$DRINIT (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by SETDRILL (SETDRILL@0x5d), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x708ab6` | setl2dmoc_chain_script_ids | high | investigation | Hook chain: slot 0 SETL2DMOC (INIT2@0x1d1), slot n $n$SETL2DMOC (the drivers' writes, $1$AUTORUN@0x75..0xcf); walked by BTL, INFOEN and TITLE (BTL@0x1f25, @0x36df, INFOEN@0x1f80, TITLE@0x82e), running every nonzero slot in order. Not saved; the boot writes it again on every load. |
| `0x6` | — | low | auto-shape | array |
| `GS 0x3e8` | — | low | auto-shape | array |
| `0x3ee` | — | low | auto-shape | array |
| `GS 0x7d0` | — | low | auto-shape | array |
| `0x7d6` | — | low | auto-shape | array |
| `GS 0xcc0` | — | low | auto-shape | array |
| `GS 0xcc6` | — | low | auto-shape | array |
| `GS 0xcf8` | — | low | auto-shape | array |
| `GS 0xd5e` | — | low | auto-shape | array |
| `GS 0xd72` | — | low | auto-shape | array |
| `GS 0xe3b` | — | low | auto-shape | array |
| `GS 0xe4f` | — | low | auto-shape | array |
| `0xfa6` | — | low | auto-shape | array |
| `0x13b0` | — | low | auto-shape | array |
| `0x13b9` | — | low | auto-shape | array |
| `0x3f91` | — | low | auto-shape | array |
| `0x3fa5` | — | low | auto-shape | array |
| `0x3fb9` | — | low | auto-shape | array |
| `0x3fcd` | — | low | auto-shape | array |
| `0x3fe1` | — | low | auto-shape | array |
| `0x3ff5` | — | low | auto-shape | array |
| `0x4009` | — | low | auto-shape | array |
| `0x4fbd` | — | low | auto-shape | array |
| `0x4fdd` | — | low | auto-shape | array |
| `0x76f2` | — | low | auto-shape | array |
| `0xb620` | — | low | auto-shape | array |
| `0x56944` | — | low | auto-shape | array |
| `0x56d6a` | — | low | auto-shape | array |
| `0x56d6f` | — | low | auto-shape | array |
| `0x56d74` | — | low | auto-shape | array |
| `0x56d79` | — | low | auto-shape | array |
| `0x585ff` | — | low | auto-shape | array |
| `0x58631` | — | low | auto-shape | array |
| `0x5863b` | — | low | auto-shape | array |
| `0x58646` | — | low | auto-shape | array |
| `0x589cb` | — | low | auto-shape | array |
| `0x58d50` | — | low | auto-shape | array |
| `0x590d5` | — | low | auto-shape | array |
| `0x5afe2` | — | low | auto-shape | array |
| `0x5afec` | — | low | auto-shape | array |
| `0x5affc` | — | low | auto-shape | array |
| `0x5b006` | — | low | auto-shape | array |
| `0x5b015` | — | low | auto-shape | array |
| `0x5b3fd` | — | low | auto-shape | array |
| `0x5b8b1` | — | low | auto-shape | array |
| `0x5b8bb` | — | low | auto-shape | array |
| `0x5bccb` | — | low | auto-shape | array |
| `0x61c0e` | — | low | auto-shape | array |
| `0x6202a` | — | low | auto-shape | array |
| `0x62188` | — | low | auto-shape | array |
| `0x62a84` | — | low | auto-shape | array |
| `0x6f126` | — | low | auto-shape | array |
| `0x6f18a` | — | low | auto-shape | array |
| `0x6f1bc` | — | low | auto-shape | array |
| `0x71c1e` | — | low | auto-shape | array |
| `0x71c50` | — | low | auto-shape | array |
| `0x71c82` | — | low | auto-shape | array |
| `0x71cb4` | — | low | auto-shape | array |
| `0x71ce6` | — | low | auto-shape | array |
| `0x71d18` | — | low | auto-shape | array |
| `0x71d4a` | — | low | auto-shape | array |
| `0x721c8` | — | low | auto-shape | array |
| `0x72358` | — | low | auto-shape | array |
| `0x72420` | — | low | auto-shape | array |
| `0x72484` | — | low | auto-shape | array |
| `0x724e8` | — | low | auto-shape | array |
| `0x8ca66` | — | low | auto-shape | array |
| `0x8caca` | — | low | auto-shape | array |
| `0x8ceb2` | — | low | auto-shape | array |
| `0x8edfb` | — | low | auto-shape | array |
| `0x92894` | — | low | auto-shape | array |
| `0x92896` | — | low | auto-shape | array |
| `0x92898` | — | low | auto-shape | array |
| `0x9289a` | — | low | auto-shape | array |
| `0x9289c` | — | low | auto-shape | array |
| `0x9289e` | — | low | auto-shape | array |
| `0x928a0` | — | low | auto-shape | array |
| `0x928a2` | — | low | auto-shape | array |
| `0x928a4` | — | low | auto-shape | array |
| `0x928a7` | — | low | auto-shape | array |
| `0x92c8f` | — | low | auto-shape | array |
| `0x93077` | — | low | auto-shape | array |
| `0xa7792` | — | low | auto-shape | array |
| `0xaf29e` | — | low | auto-shape | array |
| `0xdeb94` | — | low | auto-shape | array |
| `0xe6c9a` | — | low | auto-shape | array |
| `0xe7082` | — | low | auto-shape | array |
| `0xe746a` | — | low | auto-shape | array |
| `0xe7852` | — | low | auto-shape | array |
| `0xe87f2` | — | low | auto-shape | array |
| `0xe8bda` | — | low | auto-shape | array |
| `0xe8fc2` | — | low | auto-shape | array |
| `0xe93aa` | — | low | auto-shape | array |
| `0xe9792` | — | low | auto-shape | array |
| `0xea732` | — | low | auto-shape | array |
| `0xf7b39` | — | low | auto-shape | array |
| `0xf7d91` | — | low | auto-shape | array |
| `0xf8049` | — | low | auto-shape | array |
| `0xf805d` | — | low | auto-shape | array |
| `0xf8c53` | — | low | auto-shape | array |
| `0xf8c68` | — | low | auto-shape | array |
| `0xf8d30` | — | low | auto-shape | array |
| `0xf8dff` | — | low | auto-shape | array |
| `0xf8e14` | — | low | auto-shape | array |
| `0xf8edc` | — | low | auto-shape | array |
| `0x14dd04` | — | low | auto-shape | array |
| `0x14e074` | — | low | auto-shape | array |
| `0x14e088` | — | low | auto-shape | array |
| `0x50ff9a` | — | low | auto-shape | array |
| `0x510012` | — | low | auto-shape | array |
| `0x51002f` | — | low | auto-shape | array |
| `0x51003c` | — | low | auto-shape | array |
| `0x510051` | — | low | auto-shape | array |
| `0x510439` | — | low | auto-shape | array |
| `0x51049e` | — | low | auto-shape | array |
| `0x5108a4` | — | low | auto-shape | array |
| `0x5108aa` | — | low | auto-shape | array |
| `0x510912` | — | low | auto-shape | array |
| `0x510d23` | — | low | auto-shape | array |
| `0x510d4b` | — | low | auto-shape | array |
| `0x510d9b` | — | low | auto-shape | array |
| `0x510e63` | — | low | auto-shape | array |
| `0x511148` | — | low | auto-shape | array |
| `0x511bd4` | — | low | auto-shape | array |
| `0x519acc` | — | low | auto-shape | array |
| `0x519ad1` | — | low | auto-shape | array |
| `0x519ae1` | — | low | auto-shape | array |
| `0x519ae9` | — | low | auto-shape | array |
| `0x546de7` | — | low | auto-shape | array |
| `0x546def` | — | low | auto-shape | array |
| `0x5bd0a5` | — | low | auto-shape | array |
| `0x5c9bc5` | — | low | auto-shape | array |
| `0x5cab65` | — | low | auto-shape | array |
| `0x5cbb05` | — | low | auto-shape | array |
| `0x6c4396` | — | low | auto-shape | array |
| `0x6c4780` | — | low | auto-shape | array |
| `0x6c4b6c` | — | low | auto-shape | array |
| `0x6c4f55` | — | low | auto-shape | array |
| `0x6c61ba` | — | low | auto-shape | array |
| `0x6ca03a` | — | low | auto-shape | array |
| `0x6cafda` | — | low | auto-shape | array |
| `0x6cb3c2` | — | low | auto-shape | array |
| `0x6d9652` | — | low | auto-shape | array |
| `0x6d9e22` | — | low | auto-shape | array |
| `0x6da20a` | — | low | auto-shape | array |
| `0x6f2469` | — | low | auto-shape | array |
| `0x6f246c` | — | low | auto-shape | array |
| `0x6f66e8` | — | low | auto-shape | array |
| `0x6f66ee` | — | low | auto-shape | array |
| `0x6f66f4` | — | low | auto-shape | array |
| `0x6f66fa` | — | low | auto-shape | array |
| `0x6f6700` | — | low | auto-shape | array |
| `0x6f6706` | — | low | auto-shape | array |
| `0x6f670c` | — | low | auto-shape | array |
| `0x6f6712` | — | low | auto-shape | array |
| `0x6f6718` | — | low | auto-shape | array |
| `0x6f671e` | — | low | auto-shape | array |
| `0x6f6724` | — | low | auto-shape | array |
| `0x6f672a` | — | low | auto-shape | array |
| `0x6f6730` | — | low | auto-shape | array |
| `0x6f6736` | — | low | auto-shape | array |
| `0x6f673c` | — | low | auto-shape | array |
| `0x6f6742` | — | low | auto-shape | array |
| `0x6f68ef` | — | low | auto-shape | array |
| `0x6ff597` | — | low | auto-shape | array |
| `0x6ff5a1` | — | low | auto-shape | array |
| `0x6ff5cb` | — | low | auto-shape | array |
| `0x6ff5d0` | — | low | auto-shape | array |
| `0x6ff5de` | — | low | auto-shape | array |
| `0x6ff5e6` | — | low | auto-shape | array |
| `0x6ff5f3` | — | low | auto-shape | array |
| `0x6ff603` | — | low | auto-shape | array |
| `0x7005a3` | — | low | auto-shape | array |
| `0x708003` | — | low | auto-shape | array |
| `0x70800c` | — | low | auto-shape | array |
| `0x708015` | — | low | auto-shape | array |
| `0x708816` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM4 runs a pass of (SYSTEM4@0x2c5..0x79e): 1 a scene, 2 ALLMAP (the world map), 3 REIGN (the castle), 4 FIELD (a stage), 6 NOVEL, 7 STUDIO, 8 DEAL; any other value shows 不正な実行モード and asks to exit. BTL sets 5 for the fight it runs and 4 again as it ends (BTL@0x438, @0x686d), so the loop never sees 5; COMMITBTL@0x316 and ADDEXP@0xa0 test it. Saved. |
| `0x1` | system_next_mode | high | investigation | The mode after a scene: SYSTEM4 takes it at the queue's end and after a pass when it is above 0 (SYSTEM4@0x2ff..0x30d, @0x707..0x715); ALLMAP sets 2, REIGN 3, FIELD 4 when their walk chose a scene (ALLMAP@0x18a9, REIGN@0x3d14, FIELD@0x10d2e). Saved. |
| `0x2` | system_base_mode | med | investigation | The mode a SCJUMP walker copies in when it is not 1 (ALLMAP@0x84..0x92, REIGN@0x84..0x92); REIGN sets 3 before it plays a facility's scene (REIGN@0x1007). Its readers are not traced. Saved. |
| `0x1394` | current_scene_script_id | high | investigation | The script the scene pass calls (SYSTEM4@0x546): scene_script_ids[current_scene_id] unless scene_run_mode is set (SYSTEM4@0x320..0x335), SC0000 (0x73) when 0 (@0x33a..0x348). TITLE writes DEBUGADV and DEBUGADV2 into it (TITLE@0x74e, @0x76c) and keeps it in the shared profile for its debug start (@0x726..0x732); NOVEL uses it. Saved. |
| `0x3f36` | font_setup_state | med | investigation | INITCONFIG2 and CHECKCONFIG set 0 (INITCONFIG2@0x38, CHECKCONFIG@0x8a); SYSTEM4 sets up the message font only while it is not 2 and sets it to 2 after (SYSTEM4@0x27b, @0x2ac); 2102 reads in 391 scripts. Saved. |
| `0x3f37` | speaker_id | high | investigation | The speaker of the next line, a CNINIT speaker (a unit id), −1 for none; a scene sets it with speaker_name_form before its speaker routine (SC0000@0x2017..0x2023), which logs it as history metadata 2 and 4 and works out current_voice_setting from it. Saved. |
| `0x3f3a` | speaker_name_form | high | investigation | The column of speaker_name_forms the name plate shows (0..5; anything else shows ？？？？; SC0000@0x1cb4c..0x1cb7b); logged as history metadata 3. Saved. |
| `0x3f3d` | scjump_context_id | high | investigation | The SCJUMP context, 1 to 15: ALLMAP sets 1 and 11, FIELD 2 to 11, SELSTAGE 11, REIGN 12 to 15, STUDIO 15 before their walks (ALLMAP@0x7f, FIELD@0x6818, REIGN@0x1f36, STUDIO@0xd7 …); SCJUMP dispatches on it (SCJUMP@0x0..0xd2) and SETADVFLAG clears the slot arrays for 12 and 13 (SETADVFLAG@0x42..0x84). Saved. |
| `0xb1b9` | world_map_scroll_x | med | investigation | The world map's horizontal scroll, clamped by ALLMAP@0xdce..0xe32; label_1012 sets it to the chosen area's x - 0x280. Saved. |
| `0xb1ba` | world_map_scroll_y | med | investigation | The world map's vertical scroll, clamped by ALLMAP@0xdce..0xe32; label_1012 sets it to the chosen area's y - 0x168. Saved. |
| `0xb1bc` | world_area_in_play | high | investigation | The world area in play, an AMINIT2 id: ALLMAP and SELSTAGE read its kind, destination and name (ALLMAP@0xbb3, @0xbc8, SELSTAGE@0x1354, @0x13cf, @0x150b); REIGN@0x22 sets it from castle_area_in_play; SCJUMP's rules test it. Saved. |
| `0xb221` | castle_area_in_play | med | investigation | The castle's world area (one of areas 1 to 10, the one open in the story's chapter): ALLMAP keeps it (ALLMAP@0xc77..0xc93, @0xda7) and REIGN@0x22 makes it the area in play. Saved. |
| `0xb222` | current_stage_id | high | investigation | The stage in play (a STINIT2 id); SELSTAGE and scenes set it, and STINIT's branches and the per-stage arrays are keyed by it. Saved. |
| `0xb228` | current_labyrinth_id | high | investigation | The labyrinth in play: FIELD@0xe sets it from stage_labyrinth_ids; MPINIT, HAINIT (SETROOM@0x149) and the stage chains branch on it. Saved. |
| `0xb229` | current_floor_number | high | investigation | The floor in play: FIELD@0x1a sets it from stage_floor_numbers; MPINIT, HAINIT and the stage chains branch on it. Saved. |
| `0xb22a` | floor_resume_state | med | investigation | 0 on a fresh entry to a floor: FIELD@0x5da and @0x6a7 then take the stage's BGM and texts and copy floor_map_template into floor_map; nonzero keeps the saved ones. FIELD, ALLMAP and DEAL write it. Saved. |
| `0xb22b` | current_stage_second_point_flag | med | investigation | FIELD@0x64f: stage_second_point_group_flags of the stage in play; FIELD@0x66b and @0x3268 test it. Saved. |
| `0x61c72` | battle_actor_slot | med | investigation | The battle slot that acts: a fight's attacker, a skill's user (SELACT@0xea9, @0x13ec; FIELD@0x1328, @0x3529; ADDEN). In a fight an enemy starts, it is the enemy (2026-11-29, the port). COMMITBTL tests its ＨＰ (COMMITBTL@0x2b); FIELD gives a skill's experience to it (FIELD@0x71a5..0x71ee, @0x82e8..0x8307, @0x8336..0x837f). Saved. |
| `0x61c73` | battle_target_slot | med | investigation | The battle slot battle_actor_slot acts on: a fight's defender, each target of an area attack in turn (FIELD@0x82ba); FIELD, DEBUGBTL and the battle routines set it. COMMITBTL tests its ＨＰ (COMMITBTL@0xa). Saved. |
| `0x928a6` | battle_outcome_bits | high | investigation | How the fight COMMITBTL commits ended (COMMITBTL@0x0..0x4c): 1 when battle_target_slot's ＨＰ is 0, else 2 when battle_actor_slot's is, else 4. COMMITBTL's experience and drops go by it (COMMITBTL@0x12f, @0x16a, @0x1ff, @0x331); the SCJUMP chains test 1 with the target's unit to start a scene ($1$SCJUMP@0x87c..0x8a6); FIELD zeroes it and sets it for its own actions (FIELD@0x633d, @0x83a4..0x83d1). Saved. |
| `0x9358d` | castle_layout_in_play | med | investigation | The castle layout in use, a row of castle_layouts (SETGARDEN@0x6a, @0x12c). Saved. |
| `0xa40e1` | current_degree | high | investigation | The 女神's degree, 1..16 (DGINIT), set by CALCDR@0x72; CHECKDEGREE@0x36, ORGANIZE@0x197 and the degree_thresholds readers index by it. Saved. |
| `0xdeb8f` | deal_facility | high | investigation | The facility whose kind script DEAL runs (REIGN@0x10af, DEAL@0xa2). Saved. |
| `0xf807f` | scjump_chain_index | high | investigation | The slot index the walkers walk scjump_chain_script_ids with (ALLMAP@0xa8..0xdd, REIGN@0xa8..0xdd, @0x1f5f ..). Not saved. |
| `0xf8c44` | character_in_play | med | investigation | A character in play: DRINIT's selector (50..53, 55, 56), which REACH and CALCREVISE set before SETDRILL (CALCREVISE@0x1f8); SHOP sets it to the keeper and reads G[0x52a49c] and G[0x14acdc] by it (SHOP@0x121b..0x125c). Not saved. |
| `0xf8c46` | live2d_model_file_arg | high | investigation | The model file SETL2DMOC loads: BTL@0x1efe and INFOEN set it from unit_live2d_models before walking setl2dmoc_chain_script_ids; each SETL2DMOC branch compares it with its file (SETL2DMOC@0x0). Not saved. |
| `0xf8c47` | live2d_slot_arg | high | investigation | The Live2D slot SETL2DMOC loads into (0..2 in battle, BTL@0x1f03). Not saved. |
| `0x12721e` | config_open_tab | med | investigation | The options screen's open tab, from 0: CONFIG1 lists the items whose option_item_tabs cell is it + 1 (CONFIG1@0x12ce..0x12e7). Not saved. |
| `0x132dc8` | new_game_cursor_option | med | investigation | The new-game option under GAMESTART's cursor (GAMESTART@0x1319); GSMES picks its lines by it (GSMES@0x6). Not saved. |
| `0x132dc9` | new_game_cursor_value | med | investigation | The value under GAMESTART's cursor, 0 or 1 (GAMESTART@0x131e); GSMES picks its lines by it (GSMES@0xd). Not saved. |
| `0x14acda` | current_voice_setting | high | investigation | The line's CVINIT voice setting: voice_settings_by_character[speaker_voice_characters[speaker_id]], else generic setting 1, 2 or 3 by current_speaker_sex, 0 without a speaker (SC0000@0x2075..0x210a). The voice plays at voice_volumes[setting] (SC0000@0x21a9) and the name in voice_name_colors[setting]. Not saved. |
| `0x14acdb` | current_speaker_sex | high | investigation | unit_sexes of speaker_id, 0 without a speaker (SC0000@0x20a7..0x20ae). Not saved. |
| `0x14c899` | world_map_selected_entry | med | investigation | The entry of world_map_listed_areas under the cursor (ALLMAP@0xb27, @0xb2e). Not saved. |
| `0x1d0eb8` | routine_in_work | high | investigation | The routine MVRTN and BTRTN walk, the unit's G[0x70382 + 3 x unit + phase] (MVRTN@0xd8, BTRTN@0x2e). Not saved. |
| `0x1d0eb9` | routine_step_in_work | high | investigation | The step 0..49 MVRTN and BTRTN are at (MVRTN@0x10e, BTRTN@0x174). Not saved. |
| `0x51004c` | stage_result | med | investigation | How the floor in play ended: FIELD sets 0 as it enters a floor, then 1 for a clear (the victory conditions met, the turn limit on a stage it wins, or 探索を終了 from the menu) or 2 for a defeat (全滅, 拠点陥落, the turn limit on a stage it loses, or 試合を放棄 from the menu; FIELD@0xb7c5..0xb7db for the turn limit). FIELD's loops test it to leave the floor; the STAGECLOSE chain runs with it (FIELD@0x10ab7..0x10abc) and stage_clear_counts counts a 1 (FIELD@0x10ae5..0x10b01). REIGN, ALLMAP, DEAL and DEBUGFIELD set 1 when they drop a floor left in progress (G[0xb226]), and SC0000 as it resets the stage. Not saved. |
| `0x514731` | card_in_play | high | investigation | The card FIELD's draw chose, a CDINIT2 id (FIELD@0x9efa, @0x9fda); FIELD applies its effects (FIELD@0xa009..0xa29f) and shows its name and line (FIELD@0xa45c, @0xa476). Not saved. |
| `0x51722a` | card_list_in_play | high | investigation | The card list CDINIT builds: FIELD sets it to the card object's first payload (object kinds 28 and 33, FIELD@0x9e61..0x9e70) before it clears the list and walks cdinit_chain_script_ids; each CDINIT branch tests it. Lists 1 to 47 are written. Not saved. |
| `0x519af9` | current_battle_slot | high | investigation | The battle slot (0..49) SETEN and the slot scripts work on. Not saved. |
| `0x519afa` | current_slot_stage_enemy | med | investigation | The stage enemy record of the slot SETEN builds (SETEN@0xc from slot_stage_enemies), 0 for a unit the stage did not place; its overrides G[0x14ddb8], G[0x14de12] and G[0x14dd9a] are indexed by it. Not saved. |
| `0x519afb` | current_unit_id | high | investigation | The EBINIT unit SETEN, UNITECH, ADDEXP, COMMITGROW, DRAWSTATUS and the rest work on (SETEN@0x7 from slot_unit_ids). Not saved. |
| `0x546e02` | current_character_id | high | investigation | The character the per-character scripts work on: unit_character_ids[unit], else the unit itself (UNITECH@0x2a..0x47, CHECKDEGREE@0x5..0x22). Not saved. |
| `0x546e03` | item_in_work | high | investigation | The item ADDITEM, USEITEM, ALCHEMY, FELLOW, DRAWTOOLTIP and the scenes work on (USEITEM@0x332, ALCHEMY@0x145d). Not saved. |
| `0x6c477f` | drill_in_play | high | investigation | REACH: the drill CHECKFIT matches units against (REACH@0x1a82, CHECKFIT@0xa8). Not saved. |
| `0x6c60e9` | shop_in_play | high | investigation | SHINIT's selector, the shop, 1 or 2: REIGN sets it from facility_kind_arguments (REIGN@0x10bb), SELSTAGE from G[0x14ca8f + G[0xb1bc]] (SELSTAGE@0x13d6). Not saved. |
| `0x6da5f2` | condition_in_work | high | investigation | The condition ADDILLSUB, CALCILL, EQUIP and CALCDMG work on (ADDILLSUB@0x13, EQUIP@0x92, FIELD@0x7071). Not saved. |
| `0x6dafd6` | outfit_link_in_work | high | investigation | The equipment link CALCOUTFIT found (CALCOUTFIT@0xde); CALCREVISE, EQUIP and DRAWOUTFITTIP read it. Not saved. |
| `0x6f341e` | battle_animation_in_play | high | investigation | The battle animation of the attack in play, from the weapon or the skill (CALCDMG@0xc0..0xed); BTANINIT and BTL read it. Not saved. |
| `0x703e2e` | facility_in_play | high | investigation | ADDPLANT's facility (ADDPLANT@0x1); scenes set it before ADDPLANT ($1$SC1820@0x869f ..), ALCHEMY, REIGN and SELPLANT for the facility in hand (ALCHEMY@0xb5c, REIGN@0x11c2). Not saved. |
| `0x707ddd` | formation_link_in_work | med | investigation | The formation DRAWLINKTIP draws (DRAWLINKTIP@0x74); SELFORT and SELPLANT use it. Not saved. |
| `0x708ad6` | scene_run_mode | high | investigation | 1 for TITLE's debug start of scene 0 (TITLE@0x717); -1 for DEBUGADV and DEBUGADV2 (TITLE@0x742, @0x760) and a replay's setup (HMODE@0xbb8), 0 before the replay's call (HMODE@0xdb8). While set, the pass keeps current_scene_script_id and marks nothing seen (SYSTEM4@0x320, @0x681), and over a screen lays G[0x708ada] or a grey screen on it (SYSTEM4@0x38d..0x3c4). Not saved. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x13d7` | scene_played_flags | high | investigation | Played scenes and the game's other event flags, flag n at G[0x13d7 + n]: each scene's branch sets its cell as it starts (SC0000@0x126e for scene 0, @0x129f for 1); 1780 comments ▼Gnnnn in the scene scripts name numbers 0 to 8161. SCJUMP's base rules test them 1781 times; SETFATE reads condition v as flag v - 1 (SETFATE@0xdb..0xe2); READY keeps flags 8007 to 8009 and $5$READY sets 7146 (READY@0x0..0x56, $5$READY@0x28). Saved. |
| `0xa9bc` | game_cleared_bits | med | investigation | Bit 0 set by GAMECLEAR, which keeps it in the shared profile (GAMECLEAR@0xdf6..0xdfe). GAMESTART loads it (GAMESTART@0x0), clears new_game_switch_bits while it is 0 (@0x85a..0x868) and branches on it (@0x739, @0xeb7); ROOM draws its guide at random only while it is set (ROOM@0xa..0xd). Saved. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0xbb8` | chapter_title | high | investigation | The chapter's title: INIT sets the placeholder 第○章 (INIT@0x32), the scenes set their chapter's (SC0000@0x1277), and a scene writing a numbered save copies it into the shared profile's entry for the slot, GS[0x3e8 + slot] (SC0000@0x1b6ab..0x1b6be). Saved. |
| `GS 0xbb9` | chapter_subtitle | high | investigation | The chapter's subtitle: INIT sets a debug placeholder (INIT@0x37), the scenes set their chapter's (SC0000@0x127c), and a scene writing a numbered save copies it into the shared profile's entry for the slot, GS[0x7d0 + slot] (SC0000@0x1b6c1..0x1b6d4). Saved. |
| `GS 0xbc0` | stage_condition_texts_in_force | high | investigation | FIELD@0x63b: the stage's stage_condition_texts row on a fresh entry; AIM@0x52c.. draws 0..2 as the victory and 3..5 as the defeat conditions; $1$SC6830@0x2465 writes them itself. Saved. |
| `GS 0xbc6` | slot_titles | high | investigation | A battle slot's title, unit_titles at SETEN@0x18..0x26. Saved. |
| `GS 0xbf8` | character_titles | high | investigation | A character's class title: unit_titles on the first join (UNITECH@0x30c..0x31a), class_change_title_out after a class change. Saved. |
| `GS 0xd5d` | speaker_name_plate | high | investigation | The name plate's text, set by the plate routine (SC0000@0x1cb3d..0x1cb7b) and shown with show-text 0x2 (SC0000@0x1cb88). Not saved. |
| `GS 0x3628` | music_titles | high | investigation | MUINIT: the track's title (『infinite knots Ga…』, 『現に輝いて』, 『大地を駆ける城砦』 …). No script reads it. Not saved. |
| `GS 0x368c` | objective_names | high | investigation | FAINIT: the objective (遺跡の調査を始めよう, キスニルと共に魔物を追い払おう …); SETFATE works only on objectives with one (SETFATE@0x1d), INFOFA draws it (INFOFA@0x1092). Not saved. |
| `GS 0x4a14` | option_item_names | high | investigation | OPINIT1: the item's name (ウィンドウ表示, オートセーブの実行 …) (CONFIG1@0x2e37, CONFIGCV@0xd3f). Not saved. |
| `GS 0x59b4` | option_item_descriptions | high | investigation | OPINIT1: two help lines at 200 x page + 2 x item + k (ゲーム画面の表示方式を変更 / ＯＦＦでフルスクリーン表示 …), the second for 46 items (CONFIG1@0x343d, @0x345f, CONFIGCV@0xfed). Not saved. |
| `GS 0x78f4` | new_game_option_names | high | investigation | GSINIT: 1 難易度, 11 ユニット・城砦, 12 アイテム・所持金, 21 クローンモード, 22 周回イベント, 23 敵ＬＶ上限解除 (GAMESTART@0x10ec). Not saved. |
| `GS 0x7912` | glossary_titles | high | investigation | VIINIT: the title padded to a category tag (グアラクーナ城砦 …【地名】, 鍛梁師（たんりょうし） …【組織】 …) (INFOVO@0x7f9, @0xa20); INFO counts only entries with one (INFO@0x5ae). Not saved. |
| `GS 0x7cfa` | glossary_lines | high | investigation | VIINIT: the entry's ten lines (INFOVO@0xb45). Not saved. |
| `GS 0xa40a` | profile_names | high | investigation | CIINIT: the profile's name (“神を覚醒させた鍛梁師”アヴァロ, “縁結びの女神”フィア …); INFOCH shows ？？？？？？？？？ while it is closed (INFOCH@0xaf4..0xb03). 35 profiles: 1 to 31 base, 32 and 33 $1$, 34 $3$, 35 $5$. Not saved. |
| `GS 0xa7f2` | profile_lines | high | investigation | CIINIT: up to six lines (INFOCH@0xcc4). Not saved. |
| `GS 0xc34a` | profile_labels | high | investigation | CIINIT: two labels INFOCH draws on the profile's top line, a race and a standing (ハーフエルフ, 城砦の主; 光の現神, 自身 …) (INFOCH@0xbbd..0xbdc). Not saved. |
| `GS 0xcb1a` | battle_info_names | high | investigation | BIINIT: the topic's name with its category (【基本】　女神力（めがりょく）, 【基本】　女神ランク …); INFOBA lists every topic with one (INFOBA@0x7f9..0x824). Not saved. |
| `GS 0xcf02` | battle_info_lines | high | investigation | BIINIT: up to ten lines (INFOBA@0xa7a). Not saved. |
| `GS 0xf612` | speaker_full_names | high | investigation | CNINIT: the full name (アヴァロ・ルクレール; 85 speakers); the name plate shows it for name form 0 while bit 0 of speaker_full_name_option is set (SC0000@0x1cb1a..0x1cb44; 206 scripts carry the routine). Not saved. |
| `GS 0xf9fa` | speaker_name_forms | high | investigation | CNINIT: name forms 0..5: 0 the short name, 1..4 a description before the name is known (魔石の中にいた女の子, 外套を纏った暗殺者), 5 ？？？？ (34 speakers). The plate draws form speaker_name_form when it is 0..5, else ？？？？ (SC0000@0x1cb4c..0x1cb7b). Not saved. |
| `GS 0x1116a` | voice_setting_labels | high | investigation | CVINIT: 0 the name (ナレーション, 一般男性, アヴァロ), 1 a description of the character (女神を目覚めさせた鍛梁師), 2 the cast credit, or ？？？？ for settings 0..3. CONFIG2@0x15f6 draws column 0 or 1 by the speaker's named flag, CONFIG2@0x199a column 2. Not saved. |
| `GS 0x11d22` | voice_setting_descriptions | high | investigation | CVINIT: a description for settings 1..3 only (男性のモブキャラ（兵士や雄型モンスターなど）…), drawn with label column 2 (CONFIG2@0x19ae). Not saved. |
| `GS 0x1210a` | world_area_names | high | investigation | AMINIT2: the world area's name (グアラクーナ城砦, クミル村, 遺跡発掘現場 …; areas 1 to 10 and 56 are all グアラクーナ城砦, 21 to 23 水闘獣の針団); 45 areas, ids 1 to 71 (base 39, $1$ 61 and 62, $3$ 66 to 68, $5$ 71). SELSTAGE shows the name of the area in play (SELSTAGE@0x150b, @0x1dee). Not saved. |
| `GS 0x1216e` | labyrinth_names | high | investigation | STINIT2, by labyrinth id: the labyrinth's name (遺跡発掘現場, グアラクーナ城砦 …); 1..16, 19..28, 80, 86 in the base, 17, 18 from $1$, 29, 30, 32 from $3$, 31 from $5$. SELSTAGE@0x14fc draws the current labyrinth's (current_labyrinth_id). Labyrinth -1 has none. Not saved. |
| `GS 0x121d2` | stage_condition_texts | high | investigation | STINIT, by cleared row: three victory and three defeat texts (全ての『壊れた石碑』を修理する, ３０ターン経過 …). FIELD@0x5f7..0x640 copies the row into stage_condition_texts_in_force on a fresh entry. Not saved. |
| `GS 0x121e2` | stage_display_names | high | investigation | STINIT2, by stage: the stage's name (遺跡地下の調査区域 …); 145 named, ids 1..921. AIM@0x4ff, INFOEN@0xeba, SELSTAGE@0x1925. Not saved. |
| `GS 0x125ca` | mission_names | high | investigation | MIINIT, by 10 x stage + slot (slots 1 to 6): the mission's name (初回クリア, 占有１００％, 全ての敵を撃破 ...); a slot without one is no mission (CHECKMISSION@0x1d, STAGECLEAR@0x5cc, FIELD@0x10bd7; AIM, SELSTAGE). 340 missions on 103 stages (base 228, $1$ 22, $2$ 14, $3$ 53, $4$ 8, $5$ 15). Not saved. |
| `GS 0x173ea` | terrain_names | high | investigation | LAINIT, by terrain id 1..39: the name (平地, 隠し平地, 進行不可, 水中 …; several ids share one). STATUS@0xe6f. Not saved. |
| `GS 0x17412` | object_type_names | high | investigation | OBINIT, by kind 1..96: the name (拠点, 出撃門, 魔物の渦 …); 52 kinds, 68 from $3$. FIELD@0x9468.., STATUS@0xbba. Not saved. |
| `GS 0x17476` | object_type_description_lines | high | investigation | OBINIT, by kind: two description lines (ユニットの出撃可能な重要拠点 …; 『開錠』必須 …). Not saved. |
| `GS 0x1753e` | card_names | high | investigation | CDINIT2: the card's name (癒しのカード・小, お金のカード・銅, 罠のカード, 転送のカード ...), shown when drawn (FIELD@0xa45c). Not saved. |
| `GS 0x17606` | card_result_messages | high | investigation | CDINIT2: the line shown after the card's name (ステータスが回復した, お金を拾った ...; FIELD@0xa476). Not saved. |
| `GS 0x17ab6` | unit_names | high | investigation | EBINIT: the unit's name (アヴァロ, フィア, イオル; 373 units). BTL@0x27f2, DRAWCHP@0x37a, DRAWSTATUS@0xfdf, INFOEN@0xca1 and seven more scripts read it. Not saved. |
| `GS 0x17e9e` | unit_titles | high | investigation | EBINIT: the class title a unit starts with (ハーフエルフ鍛梁師, 怪しい自称女神, 獣人の暗殺者). SETEN@0x1f copies it to slot_titles, UNITECH@0x30c..0x31a to character_titles; COMMITGROW@0xff and INFOEN@0x150f read it. Not saved. |
| `GS 0x18e40` | item_names | high | investigation | The item's name, the ITINIT leader. ITINIT. Not saved. |
| `GS 0x19de0` | item_short_lines | high | investigation | A short line (DRAWTOOLTIP@0xafe, FIELD@0x10394). ITINIT. Not saved. |
| `GS 0x1ad80` | item_book_texts | high | investigation | The book's title line and description. ITINIT. Not saved. |
| `GS 0x1d490` | drill_material_texts | high | investigation | DRINIT, by drill: the units it takes, in words (★１以上の冷却属性　×５ ..; REACH@0x24f9). SETDRILL does not clear it. Not saved. |
| `GS 0x1d4f4` | skill_names | high | investigation | The skill's name, the SKINIT leader (16 readers). SKINIT. Not saved. |
| `GS 0x1d8dc` | skill_short_lines | high | investigation | A short line (REACH@0x290d, FELLOW@0x459e, STATUS). SKINIT. Not saved. |
| `GS 0x1dcc4` | skill_book_texts | high | investigation | The book's title line and description (INFOSK@0xeb2, FELLOW@0x4910). SKINIT. Not saved. |
| `GS 0x1e494` | condition_level_names | high | investigation | The name of each level Ⅰ..Ⅴ of a condition, the ILINIT leader (INFOIT@0x1045, INFOSK@0xf5f, DRAWILLTIP). ILINIT. Not saved. |
| `GS 0x1e52a` | degree_names | high | investigation | DGINIT: the degree's name, 1 怪しい自称女神 … 16 天縁を極めし神. No listing reads it by index; fourteen of the fifteen titles of CCINIT's event rules for フィア are these names. Not saved. |
| `GS 0x1e58e` | outfit_link_names | high | investigation | The equipment link's name, the OFINIT leader (CALCOUTFIT@0xbf, INFOOF, DRAWOUTFITTIP). OFINIT. Not saved. |
| `GS 0x1e976` | outfit_link_condition_lines | high | investigation | A line for the conditions its attacks give (DRAWOUTFITTIP). OFINIT. Not saved. |
| `GS 0x1ed5e` | outfit_link_book_texts | high | investigation | The book's title line and description (INFOOF). OFINIT. Not saved. |
| `GS 0x1f52e` | race_names | high | investigation | The race names 1..15, 人間 to 神格 (INFOEN@0x1526, $3$AGENCY@0x176c). AFINIT. Not saved. |
| `GS 0x1f542` | element_names | high | investigation | The element names 0..7, 無属 物理 地脈 冷却 火炎 電撃 神聖 暗黒, an element row's columns (INFOIT@0xfaa; REACH@0x266d after 耐性＋). INIT2. Not saved. |
| `GS 0x1f54a` | affinity_level_names | high | investigation | The affinity level names 0..11, 激弱 to 吸収 (DRAWSTATUS@0x12d0, INFOEN@0x1800). AFINIT. Not saved. |
| `GS 0x1f556` | item_category_names | high | investigation | The item category names 0..26, 基本 to 投擲 (INFOIT@0xf77). AFINIT. Not saved. |
| `GS 0x1f57e` | skill_category_names | high | investigation | The skill category names 1..13, 移動 to 常時 (INFOSK@0xea2). AFINIT. Not saved. |
| `GS 0x1f5a6` | rarity_labels | low | investigation | Ｃ ＵＣ Ｒ ＳＲ ＵＲ; no reader was found. INIT2. Not saved. |
| `GS 0x1f5b1` | item_book_tab_names | med | investigation | The item book's tab names 0..8, 重要 素材 消費 武器 盾 防具 靴 装飾 施設; no script reads them by this base (item_category_tabs gives an item's tab). INIT2. Not saved. |
| `GS 0x1f5ba` | facility_names | high | investigation | PLINIT: the facility's name (アヴァロの工房 ..; DRAWPLANTTIP@0x8f, INFOPL, SELPLANT, ALCHEMY, SHOWPOP@0xb2). 113 facilities: base 83, $1$ 11, $2$ 126, $3$ 11 (16, 127..136), $5$ 137..143. Not saved. |
| `GS 0x1f6e6` | facility_effect_lines | high | investigation | PLINIT: two lines, what placing the facility gives (【配置】..) and what it does (【特殊】..) (DRAWPLANTTIP@0x18a, @0x19e; INFOPL@0xc96). Not saved. |
| `GS 0x1f93e` | facility_heading_lines | high | investigation | PLINIT: the heading 【施設：..】 and its placement note (固定配置, 結陣なし or 『..結陣』対応) (ALCHEMY@0x3e44, SELPLANT@0x18af, INFOPL@0xc6e). Not saved. |
| `GS 0x1fb96` | facility_kind_names | med | investigation | DPINIT, by facility kind: 1 工房, 2 迷宮, 3 商店, 4 建物, 5 飾り, 6 訓練; $3$DPINIT 7 斡旋. No script reads it by this base. Not saved. |
| `GS 0x1fbfa` | facility_kind_actions | med | investigation | DPINIT, by facility kind: what clicking does (アヴァロの工房へ入る, ステージ選択へ, お店に入る, 配置効果あり, 配置のみ, 訓練所に入る). No script reads it by this base. Not saved. |
| `GS 0x1fc5e` | formation_link_names | high | investigation | The 結陣 formation's name, the LKINIT leader (DRAWLINKTIP@0x74). LKINIT. Not saved. |
| `GS 0x1fc7c` | formation_link_effects | high | investigation | What the formation raises, 命中上昇 and so on (DRAWLINKTIP). LKINIT. Not saved. |
| `GS 0xbba` | — | med | auto-shape | string-table (written by SN0000) |
| `GS 0xbc1` | — | med | auto-shape | string-table (written by SC6580) |
| `GS 0xbc2` | — | med | auto-shape | string-table (written by SC6580) |
| `GS 0xbc3` | — | med | auto-shape | string-table (written by SC6580) |
| `GS 0xbc4` | — | med | auto-shape | string-table (written by SC6580) |
| `GS 0xbc5` | — | med | auto-shape | string-table (written by SC6580) |
| `GS 0xc5c` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc5d` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc5e` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc5f` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc60` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc61` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc62` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc63` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xc64` | — | med | auto-shape | string-table (written by SELFORT) |
| `GS 0xe3a` | — | med | auto-shape | string-table (written by SC0650) |
| `GS 0xf17` | — | med | auto-shape | string-table (written by CONFIG1) |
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
| `GS 0x363e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x363f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3640` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3641` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3642` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3643` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3644` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3645` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3646` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3647` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3648` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3649` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x364a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x364b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x364c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x368d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x368e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x368f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3690` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3691` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3692` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3693` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3694` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3695` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3696` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3697` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3698` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3699` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x369f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36a9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36aa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ab` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ac` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ad` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ae` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36af` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36b9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ba` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36bb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36bc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36bd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36be` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36bf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36c9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ca` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36cb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36cc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36cd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ce` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36cf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36d9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36da` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36db` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36f1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36f3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36f4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36fb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36fc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36fd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36fe` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x36ff` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3700` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3701` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3702` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3703` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3704` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3705` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3706` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3707` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3708` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3723` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3724` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3725` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3726` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3727` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3728` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3729` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x372a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x372b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x372c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x372d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x4a79` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a7a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a7b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a7c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4a7d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4add` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ade` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4adf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ae0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ae1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ae2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ae3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4b41` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4b42` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4b43` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4b44` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4b45` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ba5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ba6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ba7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ba8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ba9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c6d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c6e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c6f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c70` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c71` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c72` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4c73` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4cd1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4cd2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4cd3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4cd4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4cd5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d35` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d36` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d37` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d38` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d39` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d99` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d9a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d9b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d9c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d9d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4d9e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4dfd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4dfe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4dff` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e00` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4e61` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ec5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4ec6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f29` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4f2f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5631` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5632` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5633` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5634` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a7e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a7f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a80` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a81` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a82` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a83` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a84` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a85` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a86` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5a87` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b46` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b47` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b48` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b49` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b4f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b50` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b51` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b52` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5b53` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c0e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c0f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c10` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c11` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c12` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c13` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c14` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c15` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c16` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5c17` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cd6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cd7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cd8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cd9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cda` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cdb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cdc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cdd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cde` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5cdf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e66` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e68` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e69` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e6f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e70` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e71` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e72` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5e73` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f2e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f2f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f30` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f31` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f32` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f33` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f34` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f35` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f36` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5f37` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5ff6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5ff8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5ffa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5ffc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5ffe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60be` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x60c8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6186` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6188` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x618a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x618c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x624e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x624f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6316` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6317` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6318` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x6319` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63de` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63df` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63e9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63ea` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x63eb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x71ee` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x71f0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x71f2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x71f4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x78f5` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x78ff` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x7900` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x7909` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x790a` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x790b` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x7913` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7914` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7915` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7916` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7917` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7918` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7919` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x791f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7920` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7921` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7922` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7923` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7924` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7925` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7927` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7928` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7929` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x792f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7930` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7931` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d06` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d09` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d11` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d13` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d16` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d19` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d1d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d1e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d24` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d25` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d26` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d28` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d29` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d2c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d2d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d2e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d32` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d34` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d37` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d3a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d3e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d40` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d44` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d45` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d46` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d47` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d48` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d49` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d52` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d59` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d61` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d63` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d65` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d66` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d68` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d6e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d6f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d70` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d79` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d83` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d84` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d89` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d8a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d8e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d98` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d9a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7d9e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7da9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7daa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7daf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7db9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dba` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dbd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dbe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dbf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dc0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dcc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dcd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dcf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dda` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ddb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ddd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dde` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7de9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7deb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7ded` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7def` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7df9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dfa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dfe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7dff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e01` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e02` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e06` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e08` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e09` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e13` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e14` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e16` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e1c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e1d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e1f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e20` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e21` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e26` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e27` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e28` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e29` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e2b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e2c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e2d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e2e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e34` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7e36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0xa40b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa40c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa40d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa40e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa40f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa410` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa411` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa412` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa413` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa414` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa415` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa416` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa417` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa418` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa419` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa41f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa420` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa421` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa422` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa423` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa424` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa425` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa426` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa427` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa428` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa429` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa7f9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa7fa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa7fb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa7fc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa7fd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa800` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa801` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa802` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa803` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa804` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa807` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa808` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa809` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa80a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa80b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa80e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa80f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa810` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa811` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa812` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa815` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa816` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa817` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa818` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa819` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa81a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa81c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa81d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa81e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa81f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa820` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa823` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa824` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa825` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa826` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa827` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa828` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa82f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa831` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa832` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa833` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa834` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa835` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa838` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa839` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa83a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa83b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa83c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa83f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa840` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa841` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa842` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa843` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa844` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa846` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa847` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa848` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa849` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa84a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa84b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa84d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa84e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa84f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa850` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa851` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa854` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa855` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa856` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa857` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa85b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa85c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa85d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa85e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa85f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa862` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa863` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa864` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa865` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa866` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa867` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa869` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa86a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa86b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa86c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa86d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa86e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa870` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa871` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa872` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa873` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa874` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa875` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa877` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa878` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa879` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa87a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa87e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa87f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa880` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa881` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa882` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa883` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa885` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa886` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa887` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa888` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa88c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa88d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa88e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa88f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa893` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa894` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa895` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa896` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa897` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa89a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa89b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa89c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa89e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa89f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8a9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8aa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8ab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8af` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8b9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8ba` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8bb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8bd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8be` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8bf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8c8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8cb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8cc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8cd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xa8ce` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc34c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc34d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc34e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc34f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc350` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc351` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc352` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc353` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc354` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc355` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc356` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc357` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc358` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc359` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc35f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc360` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc361` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc362` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc363` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc364` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc365` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc366` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc367` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc368` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc369` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc36f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc370` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc371` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc372` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc373` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc374` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc375` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc376` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc377` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc378` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc379` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc37f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc380` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc381` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc382` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc383` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc384` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc385` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc386` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc387` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc388` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xc389` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0xcb1b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb1c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb1d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb1e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb1f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb20` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb22` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb23` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb24` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb25` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb26` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb27` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb28` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb29` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb2f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb30` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb31` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb34` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb35` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb36` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb37` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb38` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb39` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb3f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb40` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb41` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb42` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb43` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb44` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb45` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb46` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb47` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb48` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb49` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb4f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb50` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb51` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb52` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb53` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb54` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb55` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb56` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb57` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb58` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb59` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb5f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb60` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb61` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb63` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb64` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb65` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb66` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb67` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb68` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb69` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb6f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb70` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb71` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb72` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb73` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb74` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb75` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb76` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb77` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb78` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb79` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb7f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb80` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb81` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb82` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb83` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb84` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb85` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb86` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb87` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb89` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb8f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb90` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb91` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb92` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcb99` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf0c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf0d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf0e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf0f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf11` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf12` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf16` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf17` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf18` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf1a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf1b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf20` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf21` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf22` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf24` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf25` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf2a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf2b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf2c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf2d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf34` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf35` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf37` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf38` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf39` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf3a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf3e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf3f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf40` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf42` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf43` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf52` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf53` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf54` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf5c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf5d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf5f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf60` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf62` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf64` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf65` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf66` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf67` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf69` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf6a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf70` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf71` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf72` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf73` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf74` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf75` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf7a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf7b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf7c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf7e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf7f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf84` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf86` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf87` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf88` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf8e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf90` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf91` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf98` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf9a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf9b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcf9c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfa2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfa4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfa5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfa6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfa7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfad` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfaf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfb0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfb6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfb7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfb8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfc0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfc1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfcc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfcd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfcf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfd4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfd6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfd7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfd9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfde` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfdf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfe8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfeb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xcfed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd006` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd007` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd009` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd00a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd00b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd00c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd00e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd00f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd010` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd011` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd013` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd014` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd015` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd017` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd01a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd01b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd01d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd024` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd025` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd027` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd02e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd02f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd038` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd039` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd03b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd042` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd043` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd045` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd046` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd047` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd048` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd049` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd04c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd04d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd04f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd050` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd051` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd052` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd053` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd056` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd057` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd059` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd05a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd05b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd05c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd05d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd060` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd061` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd063` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd064` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd065` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd066` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd067` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd06a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd06b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd06c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd06e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd06f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd070` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd071` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd072` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd074` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd075` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd076` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd078` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd079` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd07a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd07b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd07c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd07e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd07f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd080` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd081` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd083` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd084` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd085` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd086` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd087` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd088` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd089` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd08a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd08b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd08d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd08e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd08f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd090` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd091` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd092` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd093` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd094` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd095` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd097` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd098` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd099` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd09f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ab` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ad` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0be` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ce` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0d9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0da` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0de` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0e9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0ee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0f8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0fb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0fc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0fd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd0fe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd100` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd101` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd102` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd104` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd105` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd106` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd107` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd108` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd10a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd10b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd10c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd10e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd10f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd110` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd111` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd112` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd114` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd115` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd116` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd118` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd119` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd11a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd11b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd11c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd11e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd11f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd120` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd122` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd123` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd124` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd125` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd126` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd128` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd129` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd12a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd12c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd12d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd12e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd12f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd130` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd132` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd133` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd135` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd136` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd138` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd13c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd13d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd13f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd140` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd141` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd146` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd147` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd150` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd151` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd153` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd154` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd155` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd157` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd158` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd15a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd15b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd15d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd15e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd164` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd165` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd167` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd168` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd16e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd16f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd170` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd172` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd173` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd178` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd179` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd17b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd17c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd182` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd183` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd185` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd186` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd18c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd18d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd18e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd190` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd191` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd196` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1a5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1ab` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1ac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1ae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1b5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1be` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1de` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1e6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1e7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1e8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1ea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1f2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1fb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1fd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd1fe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd204` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd206` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd207` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd209` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd20e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd20f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd211` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd212` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd213` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd214` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd215` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd216` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd218` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd219` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd21a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd21c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd222` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd223` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd224` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd226` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd227` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd22c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd22d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd22e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd230` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd236` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd237` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd239` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd23a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd23c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd23d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd240` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd241` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd242` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd244` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd246` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd247` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd24a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd24b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd24c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd254` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd255` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd256` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd25e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd25f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd260` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd268` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd269` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd26a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd26c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd26d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd272` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd273` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd275` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd276` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd27c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd27d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd27f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd280` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd286` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd287` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd289` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd28a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd28c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd290` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd291` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd292` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd294` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd295` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd29a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd29c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd29d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd29e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2a5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2af` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2c2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2c5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2c6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ce` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2d9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2e6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2eb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2f9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2fe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd2ff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd308` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd309` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd30b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd30c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd30e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd30f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd311` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd312` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd313` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd315` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd316` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd317` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd31c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd31d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd31e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd31f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd321` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd326` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd327` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd328` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd329` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd32b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd32c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd32d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd32e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd32f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd330` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd331` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd333` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd334` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd33a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd33c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd33d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd33e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd344` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd345` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd347` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd348` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd349` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd358` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd359` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd35b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd35c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd35e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd362` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd363` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd365` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd366` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd367` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd36c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd36d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd36f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd370` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd372` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd376` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd377` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd378` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd379` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd380` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd381` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd38a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd38b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd38c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd394` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd395` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd396` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd397` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd39e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3a9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3ac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3ad` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3b2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3b6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3f8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3f9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3fa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xd3fb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xf613` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf614` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf615` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf616` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf617` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf618` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf619` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf61a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf61b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf61c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf61d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf61e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf626` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf629` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf62a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf644` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf645` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf646` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf647` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf649` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf64a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf674` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf675` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf676` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf67b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf67c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf67d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf680` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf681` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf682` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf683` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf685` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf68f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf690` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf691` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf692` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf694` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6a8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6ab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6ad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6ae` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6af` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6b7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6bc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6c6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6c7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6cb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6da` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6dc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf6e5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf70e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf71b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf744` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf74a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf75c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf770` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf782` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7ad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7e8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7fe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf800` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf805` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf847` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf84a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf84b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf8dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa00` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa05` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa06` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa07` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa0b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa0c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa0d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa11` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa12` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa13` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa17` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa18` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa19` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa1d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa1e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa1f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa23` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa24` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa25` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa29` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa2a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa2f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa30` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa31` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa35` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa36` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa37` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa3b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa3c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa41` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa42` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa47` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa72` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa73` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa77` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa84` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa85` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa89` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa8a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa8f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb26` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb2b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb2c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb31` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb32` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb37` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb38` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb3d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb44` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb45` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb49` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb4a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb4b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfb4f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc46` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc4c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc52` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc57` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc70` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc75` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc76` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc77` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc7c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc8e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc94` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc95` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfc9a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfca0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcac` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcd0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcd6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcdc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcdd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcde` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfce8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcee` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcf4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfcfa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd06` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd7e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd83` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd90` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd91` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd95` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd9c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfd9d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfda2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfda8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfdd8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfdf6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfdf7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfdfb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfe32` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfe38` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfe3c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfe50` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfeaa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfeaf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfeb6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfebb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfebc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfec1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfee6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfeea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfeec` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xffe2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10030` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10126` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1014a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x101b6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1022e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1029a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1039c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x104fe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10582` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1058e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x105ac` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10738` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1073d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1074a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1074e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10750` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10abc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1116c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1116d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1116f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11170` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11172` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11173` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11175` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11176` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11177` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11178` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11179` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1117f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11180` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11181` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11182` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11183` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11184` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11185` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11186` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11187` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11188` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11189` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1118f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11190` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11191` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11192` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11193` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11194` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11195` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11196` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11197` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11198` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11199` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1119f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111a9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111aa` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111ab` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111ac` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111ad` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111ae` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111af` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b0` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b1` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b2` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b3` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b4` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b5` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b6` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x111b7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11d23` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11d24` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x11d25` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1210b` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1210c` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1210d` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1210e` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1210f` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12110` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12111` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12112` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12113` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12114` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1211f` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12120` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12121` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12129` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212a` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212b` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212c` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212d` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212e` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1212f` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12130` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12131` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12132` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12133` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12134` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12135` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12136` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12137` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12138` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12139` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213a` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213b` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213c` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213d` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213e` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1213f` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12140` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12141` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x12142` | — | med | auto-shape | string-table (written by AMINIT2) |
| `GS 0x1216f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12170` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12171` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12172` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12173` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12174` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12175` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12176` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12177` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12178` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12179` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1217a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1217b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1217c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1217d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1217e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12181` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12182` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12183` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12184` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12185` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12186` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12187` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12188` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12189` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1218a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121be` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121c4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121d3` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d4` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d5` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d6` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d7` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d8` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121d9` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121da` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121db` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121dc` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121dd` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121de` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121df` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121e0` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121e1` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x121e3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121e4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121ed` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121ee` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121ef` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x121f5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1220b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1220c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1220d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12215` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1221f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12233` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12234` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12235` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12236` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1223d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1223e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12247` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12248` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12249` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1224a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12251` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1225b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1226f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12270` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12271` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12283` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12284` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12297` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122ab` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122ac` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122ad` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122ae` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122b5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122bf` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122d3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122d4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122dd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122e7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122fb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122fc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122fd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122fe` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x122ff` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12300` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1230f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12310` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12319` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1234b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1234c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1234d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1234e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12355` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1235f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12360` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12361` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12362` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12373` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12374` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12375` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12387` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12388` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12389` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1239b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123af` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123b0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123c3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123c4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123c5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123c6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123c7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123cd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123d7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123eb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x123ff` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12400` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12409` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12503` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1253f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12540` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12541` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12567` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12568` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12569` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1256f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12570` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12571` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12572` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12573` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12576` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12577` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x12578` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x125d5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x125df` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12639` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1263a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1263b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12643` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12644` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12645` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12646` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1264d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1264e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1264f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12650` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12657` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12658` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12659` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1265a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12661` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12662` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12663` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1266b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1266c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1266d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1266e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12675` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12676` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12677` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1267f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12680` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12689` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1268a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1268b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12765` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12766` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12767` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12768` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12769` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1276f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12770` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12771` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12772` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12779` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1277a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1277b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128f5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128f6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128fa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x128ff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12900` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12901` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12902` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12903` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12904` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12909` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1290a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1290b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12913` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12914` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12915` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12916` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12917` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129bd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129be` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129bf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129c0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129c1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129c8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129c9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129ca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129d1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129d2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129d3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129dc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x129dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b4d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b4e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b4f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b50` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b57` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b58` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b59` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b5a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b5b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b61` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b62` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b63` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b64` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12b65` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c15` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c16` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c17` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c18` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c19` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c1f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c20` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c21` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12c22` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12cdd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12cde` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12cdf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12da5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12da6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12da7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12da8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12daf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12db0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12db1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12db2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12db3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12db9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dba` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dbb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dbc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dc3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dc4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dc5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dc6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12dc7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12e6d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12e6e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12e6f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12e70` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12f35` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12f36` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12f37` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12f38` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12ffd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12ffe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x12fff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13000` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13001` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13002` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130c5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130c6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130c8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130cf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130d0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130d1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130e3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130e4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130ed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130ee` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130ef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x130f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1318d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1318e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1318f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13190` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13191` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13197` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13198` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13199` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1319a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133e6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133e7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133e8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133ef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133f0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133f1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133f2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x133f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13403` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x134ad` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x134b7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x134c1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x134cb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13575` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13576` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13577` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1357f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13580` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13581` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1363d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1363e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1363f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13640` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13647` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13648` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13649` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1364a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13651` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13652` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13653` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137cd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137ce` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137cf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137d7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137d8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x137d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13895` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13896` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13897` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13898` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1389f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138a0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138a1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138a9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138aa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138ab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138ac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138b3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138b4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138bd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138be` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138bf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x138c0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1395d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1395e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x1395f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13a25` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13a26` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13a27` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13aed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x13af7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x14515` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x173eb` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173ec` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173ed` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173ee` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173ef` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f0` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f1` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f2` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f4` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f5` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f6` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f7` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f8` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173f9` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173fa` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173fb` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173fc` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173fd` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173fe` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x173ff` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17400` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17402` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17403` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17404` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17405` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17406` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17407` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17408` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1740a` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1740b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1740c` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1740d` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1740e` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17410` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17411` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x17413` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17414` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17417` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17418` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17419` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1741f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17420` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17421` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17422` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17423` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17424` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17425` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17426` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17427` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17428` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17429` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1742a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1742b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1742c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1742e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1742f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17430` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17431` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17432` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17433` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17434` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17435` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17436` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17437` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1743b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1743c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1743d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1743e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1743f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17440` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17441` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17442` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1744e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1744f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17450` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17451` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17452` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17453` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17454` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17455` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17472` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17478` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1747a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17480` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17481` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17482` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17484` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17485` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17486` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17488` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1748f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17490` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17491` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17492` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17493` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17494` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17496` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17497` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17498` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17499` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1749f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174a8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174aa` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ab` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ae` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174b8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ba` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174bc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174bd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174be` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174c0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174c8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ca` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174cc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ce` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174d7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ee` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174ef` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174f9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174fa` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174fb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174fc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x174fd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x17536` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1753f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17540` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17541` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17545` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17546` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17547` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17548` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17549` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1754a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1754c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1754d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1754e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1754f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17550` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17551` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17552` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17553` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17554` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17555` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17556` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17557` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17558` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17559` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1755f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17560` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17561` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17562` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17563` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17564` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17567` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17568` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17569` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1756f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17570` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17571` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17572` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17573` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17574` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17575` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17576` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17577` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17578` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17579` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1757f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17580` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17581` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17582` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17583` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17584` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17585` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17586` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17587` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17588` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17589` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1758f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175a2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175a3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175a4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175ac` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175ad` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175ae` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175af` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b0` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b1` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b2` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b3` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b4` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b5` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x175b6` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17607` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17608` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17609` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1760d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1760e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1760f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17610` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17611` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17612` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17614` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17615` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17616` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17617` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17618` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17619` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1761f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17620` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17621` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17622` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17623` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17624` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17625` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17626` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17627` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17628` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17629` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1762a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1762b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1762c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1762f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17630` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17631` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17632` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17633` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17634` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17635` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17636` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17637` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17638` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17639` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1763f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17640` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17641` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17642` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17643` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17644` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17645` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17646` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17647` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17648` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17649` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1764f` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17650` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17651` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17652` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17653` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17654` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17655` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17656` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17657` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1766a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1766b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1766c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17674` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17675` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17676` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17677` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17678` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17679` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1767a` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1767b` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1767c` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1767d` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x1767e` | — | med | auto-shape | string-table (written by CDINIT2) |
| `GS 0x17ab7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ab8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ab9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17abb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17abc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17abd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17abe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17abf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ac0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ac1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ac2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17acd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ace` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ae8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ae9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aeb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17aee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b18` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b33` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b42` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b43` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b47` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b56` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b58` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b5f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b60` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b61` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b62` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b63` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b64` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b65` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b66` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b67` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b68` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b69` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b6a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b6b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b6c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b6d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b6f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b74` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b75` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b76` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b77` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b7e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b80` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b81` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b84` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b89` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b8a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b92` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b93` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17b94` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bb0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bb1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bb2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bb3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bb4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bbb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bbc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bbf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bc0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bc1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bd8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17be9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bfb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bfc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17bfe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c01` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c07` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c0a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c0b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c0c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c0d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c0f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c10` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c11` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c12` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c14` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c1d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c1e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c1f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c20` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c21` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c22` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c23` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c24` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c25` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c26` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c27` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c49` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c78` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c79` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c7d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c91` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c96` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17c97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ca9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17caa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ccc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ccd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ccf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cdc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cdd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cde` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cdf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ce9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ceb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ced` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cf7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cfa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17cff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d01` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d04` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d05` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d09` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d0a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d0b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d0c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d0e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d0f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d10` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d11` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d42` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d72` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d73` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d74` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d75` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d76` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d78` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d79` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d7d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d7e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d81` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d82` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d87` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d88` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d89` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d92` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d93` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d94` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d95` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d98` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d9a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d9b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17d9f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17da1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17da4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dd7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dd8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ddb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ddc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17de5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17deb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17df5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17df6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17df7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17df8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17df9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17dfa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17e09` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17e9f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ea9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17eaa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17eb2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17eb5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17eb6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ed6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f11` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f1b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f2f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f34` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f35` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f36` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f37` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f39` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f3a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f3b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f3e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f47` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f48` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f49` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f5c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f5f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f66` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f68` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f69` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f6b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f6c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f71` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f72` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f7a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f98` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f99` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f9a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f9b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17f9c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fa9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fc0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fc1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fc2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fcb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fcc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fcd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fcf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fd6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fe3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fe4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fe6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fe8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fe9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17fef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ff9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ffa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x17ffc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18005` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18006` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18007` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18008` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18009` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1800f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1802e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18031` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18032` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18033` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18036` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18038` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18039` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1803a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1803b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18060` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18061` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18063` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18065` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18074` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18075` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18076` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18079` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1807e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1807f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18088` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18089` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1808a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1808c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1808d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1808e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1808f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18090` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18091` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18092` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180b4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x180f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18128` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1812a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1812c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1812d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1812e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18132` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18133` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18134` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1815a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1815b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1815c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1815d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1815e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18160` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18161` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18164` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18165` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18166` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18169` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1816a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1816b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1816e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1816f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18170` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18171` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18173` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18174` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18175` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18176` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18178` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1817a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1817b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1817c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1817d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1817f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18180` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18182` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18183` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18187` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18189` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x1818c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x181f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x18e41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18e7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18f8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fc7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fc8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fc9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fcb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fcc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fd9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fe9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18feb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18fec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19035` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19036` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19037` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19038` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19039` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1903f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19040` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19041` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19042` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19043` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19044` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19045` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19046` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19049` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1904a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1904b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1904c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1904d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1904f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19050` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19051` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19052` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19053` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19055` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19056` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19058` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19059` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1905f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19062` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19064` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19065` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19066` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19067` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19068` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19069` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1906f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19070` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19071` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19072` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19073` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19074` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19075` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1909a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1909b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1909c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1909d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1909f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x190ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1910f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1911f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1912f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19161` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19162` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19163` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19164` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19165` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19166` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1916f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19175` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19176` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1917f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19181` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19182` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19184` | — | med | auto-shape | string-table (written by ITINIT) |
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
| `GS 0x1923d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1923f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19247` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19248` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1924a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1924b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19251` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1928d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1928e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1928f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19290` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19294` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x192fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19353` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19355` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19356` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19358` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19359` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1935f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x193c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1941b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1941e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1941f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19420` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19421` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19422` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19423` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19424` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19427` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1944f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19450` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19453` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1947f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19482` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19483` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19484` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19485` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19486` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19487` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19488` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19489` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1948a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1948b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x194ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19547` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1954f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19550` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x195cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1960f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19611` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19612` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19613` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19614` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19616` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19617` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19618` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19619` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1961a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1961b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1962f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19630` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19631` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19632` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19673` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19675` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19676` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19677` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19678` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19679` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1967f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19680` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19682` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19684` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19685` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19686` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x196e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1973d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1973e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1973f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19747` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19748` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x197b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19805` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19806` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19807` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19808` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19809` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1980f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19869` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1986f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19870` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19871` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19873` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x198d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19931` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19932` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19933` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19934` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19935` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19936` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19937` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19938` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19939` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1993f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19940` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19941` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19942` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19943` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19944` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19945` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19946` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19947` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19948` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19949` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1994a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1994b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1994c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1994d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1994f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19950` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19951` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19952` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19953` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19954` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19955` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19956` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19957` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19958` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19959` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1995f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19960` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19961` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19962` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19963` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19996` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19997` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19998` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19999` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1999a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x199ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a71` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x19a8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a10f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a11f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a1eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a25f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a263` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a294` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a295` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a29a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a2fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a357` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a35e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a3f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a424` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a425` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a42a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a42b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a48a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a48c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a48e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a4f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a551` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a553` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a555` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a556` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a56f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a5d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a619` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a61f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a67f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a680` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a682` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a6e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a748` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a74a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a74b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a74e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a8f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a938` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a99a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1a9ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aa2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ad9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ada9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adc5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ade6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ade7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ade8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ade9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aded` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1adf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af21` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af41` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af42` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af46` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1af4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afbb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afbc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afbd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afbf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afc0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afc1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afc2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afc3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afda` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afe5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1afef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1aff5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b002` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b004` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b005` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b018` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b019` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b01f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b08e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b08f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b090` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b091` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b092` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b093` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b094` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b095` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b096` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b097` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b098` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b099` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b0d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b16f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b170` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b171` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b172` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b173` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b175` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b176` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b178` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b179` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b17f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b181` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b182` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b184` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b185` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b186` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b187` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b188` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b189` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b18f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b190` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b191` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b192` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b194` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b195` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b196` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b197` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b198` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b199` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b19a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b19b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b19e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b19f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b1eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b232` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b234` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b239` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b23a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b23b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b23e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b23f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b240` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b241` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b242` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b243` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b245` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b246` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b247` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b248` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b24f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b250` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b251` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b252` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b253` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b255` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b256` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b257` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b258` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b259` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b25f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b260` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b261` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b262` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b263` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b264` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b26a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b26b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b26e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b26f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b278` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b279` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b27a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b27b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b27c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b27d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b282` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b283` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b284` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b285` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b286` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b287` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b288` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b289` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b28f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b290` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b291` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b292` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b293` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b29a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b29b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b2ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b302` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b30f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b310` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b311` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b312` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b313` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b315` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b316` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b317` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b318` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b319` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b31f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b320` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b321` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b322` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b323` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b324` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b325` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b326` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b327` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b332` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b333` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b334` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b335` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b336` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b338` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b339` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b33f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b340` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b341` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b342` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b343` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b344` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b345` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b346` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b347` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b35e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b35f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b3ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b400` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b401` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b402` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b403` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b404` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b405` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b406` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b407` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b408` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b409` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b552` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b553` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b554` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b555` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b556` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b557` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b558` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b559` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b55f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b560` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b561` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b562` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b563` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b564` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b565` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b57f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b580` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b581` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b58e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b58f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b590` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b591` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b592` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b593` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b594` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b595` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b596` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b597` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b5a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b61f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b620` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b621` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b622` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b624` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b625` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b626` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b628` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b629` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b62f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b630` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b631` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b632` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b67e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b67f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b680` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b682` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b686` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b687` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6ee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b6f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b7bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b86e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b86f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b872` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b873` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b874` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b875` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b876` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b877` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b878` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b879` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b87f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b880` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b881` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b882` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b883` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b884` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b885` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b936` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b937` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b93c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b93d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b93e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b93f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b940` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b941` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b942` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b943` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b944` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b945` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b946` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b947` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b948` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b949` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b94f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b99e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b99f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1b9ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1ba17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bac6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bac7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bacc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bacd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bace` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bacf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bad9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bada` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1badb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1badc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1badd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bb9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bba5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bc9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd22` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd26` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd36` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bd67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bde7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bded` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdfa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdfc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdfd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdfe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bdff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be01` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be02` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1be0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beb9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bebb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bebc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bebd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bebe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bebf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bec9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1beca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1becb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1bf91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c042` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c043` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c044` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c045` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c046` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c049` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c04f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c050` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c051` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c052` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c053` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c055` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c056` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c058` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c059` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c05f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c10f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c11f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1de` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c1e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c29f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c2ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c367` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c36f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c370` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c371` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c372` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c373` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c374` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c376` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c377` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c379` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c37f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c380` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c381` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c382` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c383` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c384` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c385` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c386` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c387` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c388` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c38f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c394` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c397` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c398` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c39a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c39b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c39e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c39f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c3c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c42c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c42d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c42e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c42f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c430` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c431` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c432` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c435` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4f2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c4f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c51e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1c51f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1d491` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d492` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d493` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d494` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d495` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d496` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d497` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d498` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d499` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49a` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49b` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49c` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49d` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49e` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d49f` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a0` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a1` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a2` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a3` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a4` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a5` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a6` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a7` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a8` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4a9` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4aa` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4ab` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4ac` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4ad` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4ae` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4af` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b0` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b1` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b2` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b3` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b4` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b5` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b6` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b7` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b8` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4b9` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4ba` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4bb` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4bc` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4bd` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4be` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4bf` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c0` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c1` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c2` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c3` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c4` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c5` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4c6` | — | med | auto-shape | string-table (written by DRINIT) |
| `GS 0x1d4f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d4f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d4f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d4ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d500` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d504` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d505` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d506` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d507` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d508` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d509` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d50a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d50b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d50c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d50d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d50e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d51c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d51d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d51e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d51f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d520` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d521` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d522` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d523` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d524` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d525` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d526` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d527` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d528` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d529` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d52a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d52c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d52d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d531` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d532` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d533` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d534` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d536` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d537` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d538` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d539` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d53a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d53b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d53c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d540` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d541` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d542` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d543` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d544` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d545` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d546` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d547` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d548` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d549` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d54a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d54f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d550` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d551` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d552` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d554` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d559` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d55f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d560` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d561` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d563` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d564` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d565` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d568` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d569` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d56a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d56d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d56e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d56f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d572` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d573` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d574` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d577` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d578` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d579` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d57c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d57d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d57e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d581` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d582` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d583` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d586` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d587` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d588` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d58b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d58c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d58d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d590` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d591` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d592` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d595` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d596` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d597` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d59a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d59b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d59c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d59f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d5fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d617` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d621` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d622` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d623` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d624` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d625` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d626` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d627` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d628` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d629` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d62f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d630` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d631` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d632` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d633` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d634` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d635` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d636` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d637` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d638` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d639` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d63f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d640` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d641` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d642` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d646` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d647` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d648` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d649` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d64a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d64c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d64d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d64e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d64f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d650` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d653` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d65f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d660` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d661` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d662` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d663` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d664` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d665` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d666` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d667` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d668` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d669` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d66f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d670` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d671` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d672` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d673` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d674` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d675` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d676` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d677` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d678` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d679` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d67a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d67b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d67e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d685` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d686` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d687` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d688` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d68f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d690` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d691` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d694` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d695` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d696` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d697` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d699` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d6ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d700` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d702` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d703` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d704` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d705` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d707` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d708` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d709` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d70a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d70c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d70d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d70e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d70f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d711` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d712` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d713` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d716` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d717` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d71b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d71c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d71d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d71e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d720` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d721` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d722` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d725` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d726` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d727` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d728` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d72a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d72b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d72f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d730` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d734` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d735` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d739` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d73a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d74d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d74e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d74f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d752` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d77f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d780` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d781` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d782` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d783` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d784` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d785` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d786` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d787` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d788` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d789` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d78f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d790` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d791` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d792` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d7fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d800` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d801` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d802` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d803` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d804` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d805` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d806` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d807` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d808` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d809` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d80a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d80b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d80c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d815` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d816` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d817` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d8f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d905` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d906` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d907` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d908` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d909` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d90f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d910` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d911` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d912` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d914` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d915` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d919` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d91a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d91b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d91c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d91e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d91f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d920` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d921` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d922` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d923` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d924` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d928` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d929` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d92f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d930` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d931` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d932` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d937` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d938` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d939` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d93a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d93c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d941` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d942` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d943` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d944` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d945` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d946` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d947` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d948` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d949` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d94b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d94c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d94d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d950` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d951` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d952` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d955` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d956` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d957` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d95a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d95b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d95c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d95f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d960` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d961` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d964` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d965` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d966` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d969` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d96a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d96b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d96e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d96f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d970` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d973` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d974` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d975` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d978` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d979` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d97a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d97d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d97e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d97f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d982` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d983` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d984` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d987` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d988` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d989` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d98c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d98d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d98e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d991` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d992` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d993` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d996` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d997` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d998` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d99b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d99c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d99d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1d9ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1da9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daa0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daa1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daa2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dad1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dad2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dadb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dadc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dadd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dae8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dafa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dafb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dafe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1daff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1db9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dba8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbe0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbe1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbe4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbe8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbfe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dbff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dccb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dce9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dceb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dced` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dcf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dd9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dda7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dddf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dde9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dded` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddfe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ddff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1de97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dea6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dea7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dea8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dea9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1deba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1debb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1debc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1debd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1debe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1debf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dec5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dece` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1decf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ded9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1df9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfa9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfe6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfe7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfe8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dffa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dffb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dffc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dffd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dffe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1dfff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e004` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e005` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e006` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e007` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e008` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e009` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e00a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e00b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e00e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e00f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e04f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e050` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e051` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e0ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e100` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e101` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e102` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e103` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e108` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e109` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e10a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e10b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e112` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e113` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e114` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e115` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e116` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e117` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e118` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e119` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e11c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e11d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e11e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e11f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e120` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e121` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e126` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e127` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e128` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e129` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e12a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e12b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e12c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e12d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e130` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e131` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e132` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e133` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e13a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e13b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e13c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e13d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e144` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e145` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e146` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e147` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e14e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e14f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e150` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e151` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e176` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e177` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e178` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e179` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e17a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e17b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e180` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e181` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e1ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e200` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e201` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e23e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e23f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e240` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e241` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e248` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e249` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e24a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e24b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e252` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e253` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e254` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e255` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e256` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e257` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e258` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e259` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e25a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e25b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e25c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e25d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e260` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e261` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e262` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e263` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e264` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e265` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e266` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e267` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e268` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e269` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e26c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e26d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e26e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e26f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e270` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e271` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e272` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e273` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e274` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e275` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e276` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e277` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e278` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e279` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e27a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e27b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e27c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e27d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e28e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e28f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e290` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e291` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e292` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e293` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e298` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e299` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e2f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e306` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e307` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e308` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e309` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e30a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e30b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1e499` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e49e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e49f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4a9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4aa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ab` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ac` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4b9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ba` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4bb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4bc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4bd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4be` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4bf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4c9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ca` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4cb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4cc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4cd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ce` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4cf` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4d9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4da` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4db` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4dc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4dd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4de` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4df` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4e9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ea` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4eb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ec` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ed` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ee` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ef` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f0` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f1` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f2` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f3` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f4` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f5` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f6` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f7` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f8` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4f9` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4fa` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4fb` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4fc` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4fd` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4fe` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e4ff` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e500` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e501` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e502` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e503` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e504` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e505` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e506` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e507` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e508` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e509` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50c` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50d` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50e` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e50f` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e510` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e511` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e512` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e513` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e514` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e515` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e516` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e517` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e518` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e519` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e51a` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e51b` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e525` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e526` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e527` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e528` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e529` | — | med | auto-shape | string-table (written by ILINIT) |
| `GS 0x1e52b` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e52c` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e52d` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e52e` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e52f` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e530` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e531` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e532` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e533` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e534` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e535` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e536` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e537` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e538` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e539` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e53a` | — | med | auto-shape | string-table (written by DGINIT) |
| `GS 0x1e58f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e590` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e591` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e592` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e593` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e594` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e595` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e596` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e597` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e598` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e599` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59a` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59b` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59c` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59d` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59e` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e59f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5a9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5aa` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ab` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ac` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ad` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ae` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5af` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5b9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ba` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5bb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5bc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5bd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5be` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5bf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5c9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ca` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5cb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5cc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5cd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5ce` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5cf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5d9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5da` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5db` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5dc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5dd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5de` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5df` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5e0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5e1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e5e2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e98b` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e997` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9a9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9aa` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9ab` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9ac` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9ad` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9ae` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9af` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9b8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9b9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9ba` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9bb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9bc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9bd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9be` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9bf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9c0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9c1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9c2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1e9c3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed60` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed61` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed62` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed63` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed64` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed65` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed66` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed67` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed68` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed69` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6a` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6b` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6c` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6d` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6e` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed6f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed70` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed71` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed72` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed73` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed74` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed75` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed76` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed77` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed78` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed79` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7a` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7b` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7c` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7d` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7e` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed7f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed80` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed81` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed82` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed83` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed84` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed85` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed86` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed87` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed88` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed89` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed8c` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed8d` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed8e` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed8f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed90` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed91` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed92` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed93` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed94` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed95` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed96` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed97` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed98` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed99` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9a` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9b` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9c` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9d` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9e` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ed9f` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eda9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edaa` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edab` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edac` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edad` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edae` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edaf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edb9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edba` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edbb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edbc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edbd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edbe` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edbf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edc9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edca` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edcb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edcc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edcd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edce` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edcf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edd9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edda` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eddb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eddc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eddd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edde` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eddf` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ede9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edea` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edeb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edec` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1eded` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edee` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edef` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf0` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf1` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf2` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf3` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf4` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf5` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf6` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf7` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf8` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edf9` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edfa` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edfb` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edfc` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edfd` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edfe` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1edff` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee00` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee01` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee02` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee03` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee04` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee05` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee06` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1ee07` | — | med | auto-shape | string-table (written by OFINIT) |
| `GS 0x1f52f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f530` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f531` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f532` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f533` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f534` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f535` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f536` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f537` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f538` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f539` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f53a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f53b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f53c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f53d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f543` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f544` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f545` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f546` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f547` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f548` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f549` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f54b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f54c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f54d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f54e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f54f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f550` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f551` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f552` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f553` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f554` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f555` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f557` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f558` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f559` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f55f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f560` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f561` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f562` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f563` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f564` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f565` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f566` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f567` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f568` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f569` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f56f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f570` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f57f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f580` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f581` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f582` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f583` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f584` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f585` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f586` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f587` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f588` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f589` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f58a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f58b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x1f5a7` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5a8` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5a9` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5aa` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5ad` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5ae` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5af` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b0` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b2` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b3` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b4` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b5` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b6` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b7` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b8` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5b9` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1f5bb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5bc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5bd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5be` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5bf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5c7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5d9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5da` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5db` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5dc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5dd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5de` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5ec` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5ed` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5ee` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5ef` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5f9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5fa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5fb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5fc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5fd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5fe` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f5ff` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f600` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f601` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f602` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f603` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f604` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f605` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f606` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f607` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f608` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f609` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f60f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f610` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f611` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f612` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f613` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f614` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f615` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f616` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f617` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f618` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f619` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f61a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f61e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f61f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f620` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f621` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f623` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f625` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f626` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f627` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f628` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f62c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f62f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f630` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f631` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f632` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f633` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f634` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f635` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6e8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6e9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ea` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6eb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ec` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ed` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ee` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ef` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6f9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6fa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6fb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6fc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6fd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6fe` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f6ff` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f700` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f701` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f724` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f725` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f726` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f727` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f728` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f729` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f72f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f74f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f750` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f751` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f752` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f753` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f754` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f755` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f756` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f757` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f758` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f759` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f75f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f760` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f761` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f762` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f763` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f764` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f765` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f766` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f767` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f768` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f769` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f76f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f770` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f771` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f772` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f773` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f774` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f775` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f776` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f777` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f778` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f779` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f77f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f780` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f781` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f782` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f783` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f784` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f785` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f786` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f787` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f788` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f789` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f78f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f790` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f791` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f792` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f793` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f794` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f795` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f796` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f797` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f798` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f799` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f79f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7a7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7ae` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7af` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7b9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7bc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7bd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7be` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7bf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7c0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7c1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7c2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7c3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7ca` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7cb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7d9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7da` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7db` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7dc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f7dd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f940` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f941` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f942` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f943` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f944` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f945` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f946` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f947` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f948` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f949` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f94f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f950` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f951` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f952` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f953` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f954` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f955` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f956` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f957` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f958` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f959` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f97c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f97d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f97e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f97f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f980` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f981` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f982` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f983` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f984` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f985` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f986` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f987` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9a9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9aa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ab` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ac` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ad` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ae` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9af` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9b9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ba` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9bb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9bc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9bd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9be` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9bf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9c9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ca` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9cb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9cc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9cd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ce` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9cf` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9d9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9da` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9db` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9dc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9dd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9de` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9df` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9e9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ea` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9eb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ec` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ed` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ee` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ef` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f0` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f1` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f2` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f3` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f4` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f5` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f6` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f7` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f8` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9f9` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9fa` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9fb` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9fc` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9fd` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9fe` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1f9ff` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa06` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa07` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa08` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa09` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa0a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa0b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa0c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa0d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa10` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa11` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa14` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa15` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa16` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa17` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa18` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa19` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa1a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa1b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa22` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa23` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa28` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa29` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2a` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2b` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2c` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2d` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2e` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa2f` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa30` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa31` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa32` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa33` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa34` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fa35` | — | med | auto-shape | string-table (written by PLINIT) |
| `GS 0x1fb97` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fb98` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fb99` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fb9a` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fb9b` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fb9c` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fbfb` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fbfc` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fbfd` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fbfe` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fbff` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fc00` | — | med | auto-shape | string-table (written by DPINIT) |
| `GS 0x1fc5f` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc60` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc61` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc62` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc63` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc64` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc7d` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc7e` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc7f` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc80` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc81` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc82` | — | med | auto-shape | string-table (written by LKINIT) |
| `GS 0x1fc9a` | — | med | auto-shape | string-table (written by REACH) |
| `GS 0x1fc9b` | — | med | auto-shape | string-table (written by REACH) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5` | options_stored | high | investigation | 1 once the options have been stored in the shared profile: SYSTEM4 loads it (SYSTEM4@0x181) and runs LOADCONFIG and LOADCHARM when it is set, else INITCONFIG and INITCHARM, then sets it and stores it (SYSTEM4@0x18b..0x19f). Saved, and kept in the shared profile. |
| `GS 0xbbb` | message_font_name | high | investigation | Option page 8 item 5, ＡＤＶメッセージ: the message font (SYSTEM4@0x289). INITCONFIG0 sets メイリオ; CHECKCONFIG puts ＭＳ 明朝 back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbbc` | ruby_font_name | high | investigation | Option page 8 item 4, ＡＤＶルビ: op 0x2fe's font, the ruby (SYSTEM4@0x28f). INITCONFIG0 sets ＭＳ ゴシック; CHECKCONFIG puts ＭＳ ゴシック back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbbd` | parameter_font_name | high | investigation | Option page 8 item 1, パラメータ文字: the parameter panels' font (CONFIG1@0x2609, @0x2683). INITCONFIG0 sets 游ゴシック; CHECKCONFIG puts ＭＳ ゴシック back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbbe` | number_font_name | high | investigation | Option page 8 item 2, パラメータ数字: the font of the panels' numbers (CONFIG1@0x261f, @0x269c). INITCONFIG0 sets ＭＳ ゴシック; CHECKCONFIG puts ＭＳ ゴシック back when it is not installed. Saved, and kept in the shared profile. |
| `GS 0xbbf` | description_font_name | high | investigation | Option page 8 item 3, 説明文: the descriptions' font (CONFIG1@0x2635). INITCONFIG0 sets メイリオ; CHECKCONFIG puts ＭＳ 明朝 back when it is not installed. Saved, and kept in the shared profile. |
| `0x3b4e` | voice_mute_switches | high | investigation | One switch per voice setting, cleared and stored by INITCONFIG4 (INITCONFIG4@0x0..0x30) and loaded by LOADCONFIG; a scene mutes a voice line whose setting's switch is 1 (SC0000@0x2131); 14,135 reads in 216 scripts. Saved, and kept in the shared profile. |
| `0x4fd9` | scene_over_screen | high | investigation | 1 while the scene plays over the walker's screen: ALLMAP, REIGN and FIELD copy the chosen scene's scene_over_screen_flags cell into it (ALLMAP@0x18b5, REIGN@0x3d20, FIELD@0x10d3a); DEAL, FIELD and REIGN clear it (DEAL@0xe, FIELD@0x346, REIGN@0x18). The pass then erases only the elements 0x18a88..0x30d40 (SYSTEM4@0x37a..0x388). TITLE's debug start sets it from G[0xf8c52] (TITLE@0x721). Saved. |
| `0xa9be` | carry_over_data_stored | med | investigation | Bit 0 set by GAMECLEAR once it has stored the carry-over data, the 30 cells from G[0x934a6], in the shared profile (GAMECLEAR@0x1388..0x13b7). GAMESTART loads it (GAMESTART@0x3) and clears new_game_carry_over_bits while it is 0 (@0x847..0x855). Saved. |
| `0xa9cb` | confirm_save_load | high | investigation | Option page 4 items 1 and 2, 確認メッセージ表示 【データセーブ】 and 【データロード】 (bits 0 and 1; CONFIG1@0x1a42, @0x1a5a): SAVE asks セーブしますか？ on bit 0 (SAVE@0xedf) and ロードしますか？ on bit 1 (SAVE@0xde6). INITCONFIG0 sets 3. Saved, and kept in the shared profile. |
| `0xa9cc` | confirm_commands | high | investigation | Option page 4 items 3 to 5, 確認メッセージ表示 【タイトルへ戻る】, 【ゲームを終了】, 【その他】 (bits 0 to 2; CONFIG1@0x1a72..0x1aa2). 691 reads in 340 scripts. INITCONFIG0 sets 31. Saved, and kept in the shared profile. |
| `0xa9cd` | choice_cursor_follow | high | investigation | Option page 1 item 3, 選択肢カーソル自動追尾 (bit 0; CONFIG1@0x194d, @0x1d31): while bit 0 is set a choice menu puts the cursor on its first row (BUNKI@0x27d). ALLMAP and SELSTAGE test bit 1 (ALLMAP@0xc03, SELSTAGE@0x99), which no option item sets. INITCONFIG0 sets 1. Saved, and kept in the shared profile. |
| `0xa9ce` | autosave_off | high | investigation | Option page 1 item 2, オートセーブの実行 (ON while 0; CONFIG1@0x1935, @0x1d0f): ALLMAP and REIGN autosave (comment オートセーブ実行) only while it is 0 (ALLMAP@0x4d3, REIGN@0x761). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xa9d0` | live2d_off | high | investigation | Option page 1 item 5, Ｌｉｖｅ２Ｄ (ON while 0; CONFIG1@0x197d, @0x1d6d): BTL walks setl2dmoc_chain_script_ids only while it is 0 (BTL@0x1ecc..0x1f33), as INFOEN and TITLE test it before theirs; the item's help line is ＯＦＦで静止画を表示. INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xa9d2` | field_keys_off | high | investigation | Option page 13 items 4 to 7, a set bit item - 4 turns off Ｃｔｒｌでキャラ移動アニメスキップ, Ｓｈｉｆｔで行動前に戻る, Ｓｐａｃｅで占有勢力色表示切り替え, Ｔａｂでターン送り (CONFIG1@0x1cbf); FIELD tests bits 0 to 3 (FIELD@0x1ddb..0x1ea9), SELACT and SELBOMB bit 1 (SELACT@0x50a). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xa9d4` | male_voice_off | med | investigation | Option page 11 item 2, which OPINIT1 does not list (ON while 0; CONFIG1@0x1c01, @0x21a4 write 1 - the item). A scene mutes a voice line while bit 0 is set, G[0x4fda] is 1 and the speaker's EBINIT value G[0x52a49c + unit], copied into G[0x14acdb], is 1 (SC0000@0x2131..0x2169); 14,099 reads in 205 scripts. INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xa9d5` | save_comment_kept | med | investigation | Option page 1 item 4, 上書きセーブ時のコメント削除 (ON while 0; CONFIG1@0x1965, @0x1d52): SAVE tests it for 1 and 0 when a slot is overwritten (SAVE@0xf9d, @0x1250). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xa9d6` | effects_off_bits | high | investigation | Option page 3: item 1 システムエフェクト is bit 16, items 2 to 5 戦闘アニメ, 迷宮マップアニメ, 城砦マップアニメ, 全体マップアニメ bits 0 to 3; a set bit turns its item off (CONFIG1@0x19ef..0x1a15, @0x1e09..0x1e47). 51 reads in 21 scripts: REIGN tests bit 2 (REIGN@0x1214), ALLMAP bits 3 and 16 (ALLMAP@0x1600, @0x17e0). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xa9d9` | background_voice_off | med | investigation | Option page 12 item 2, 音声 (ON while 0; CONFIG1@0x1c3f): INITREGSOUND plays the background voice only while it is 0 (INITREGSOUND@0x58); the scenes test it (SC0000@0x1ae5). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xa9da` | background_sound_off | high | investigation | Option page 12 item 1, 効果音 (ON while 0; CONFIG1@0x1c27, @0x21cd): while it is set INITREGSOUND releases channel 9 instead of looping the page's sound G[0x4fd8] (INITREGSOUND@0x34). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xa9db` | message_window_colour | high | investigation | Option page 9 items 3 to 5, 色変更 Ｒ, Ｇ, Ｂ: 0xRRGGBB, split and joined by CONFIG1 (CONFIG1@0x23e4..0x242c, @0x2555..0x25ae); 1054 reads. INITCONFIG2 sets 0. Saved, and kept in the shared profile. |
| `0xa9dc` | voice_continues_past_page | med | investigation | Option page 11 item 1, 文章切替時の音声継続 (CONFIG1@0x1beb, @0x218b); 674 reads in 340 scripts. INITCONFIG3 sets 1. Saved, and kept in the shared profile. |
| `0xa9dd` | speaker_colour_bits | high | investigation | Option page 6 items 6 and 7, ＡＤＶ文字効果／キャラクター別縁色変更 and キャラクター別文字色変更 (bits 0 and 1; CONFIG1@0x1b2c, @0x1b44): bit 0 puts the speaker's voice_name_colors[G[0x14acda]] into the effect colour, bit 1 into the text colour (CHECKCONFIG@0x9e..0xf0). INITCONFIG2 sets 2. Saved, and kept in the shared profile. |
| `0xa9de` | text_edge_on | high | investigation | Option page 6 item 5, ＡＤＶ文字効果／縁表示 (CONFIG1@0x1b16, @0x1fc2): set, CHECKCONFIG picks render mode 3 and offset 1; clear, mode 1, offset 0 and the effect colour the text colour (CHECKCONFIG@0xf5..0x113). INITCONFIG2 sets 1. Saved, and kept in the shared profile. |
| `0xa9df` | message_window_alpha | med | investigation | Option page 9 item 1, 透明度 【通常】 (CONFIG1@0x23b8, @0x251c); read in 349 scripts. INITCONFIG2 sets 0xc0. Saved, and kept in the shared profile. |
| `0xa9e0` | message_window_alpha_cg | med | investigation | Option page 9 item 2, 透明度 【ＣＧ表示時】 (CONFIG1@0x23ce, @0x2535). INITCONFIG2 sets 0xa0. Saved, and kept in the shared profile. |
| `0xa9e1` | novel_background_alpha | med | investigation | Option page 9 item 6, 透明度 【ノベルモード時】 (CONFIG1@0x2449, @0x25c2). INITCONFIG2 sets 0x80. Saved, and kept in the shared profile. |
| `0xa9e2` | speaker_full_name_option | med | investigation | Option page 6 item 2, フルネーム表記 (bit 0; CONFIG1@0x1ac8, @0x1f4b); CONFIG and the scenes test it (CONFIG@0x745, SC0000@0x1cb1a). INITCONFIG2 sets 0. Saved, and kept in the shared profile. |
| `0xa9e3` | drag_to_move | med | investigation | Option page 13 item 3, ドラッグ＆ドロップでキャラ移動 (bit 0; CONFIG1@0x1c9b); FIELD tests it (FIELD@0x374d, @0x3c8c, @0x54cf). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xa9e4` | hp_gauge_ticks_off | med | investigation | Option page 2 item 7, 戦闘ＨＰゲージの目盛り表示 (ON while bit 0 is clear; CONFIG1@0x19c2, @0x1dcc); BTL tests it (BTL@0x2e04). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xa9e5` | voice_volumes | med | investigation | One volume per voice setting, 10000 by INITCONFIG4 (INITCONFIG4@0x5) and stored; option page 31 item 4, ボイス音量; CONFIGCV changes them. Saved, and kept in the shared profile. |
| `0xadcd` | voice_name_colors | high | investigation | One name colour per voice setting (option page 31 items 1 to 3, 色変更 Ｒ, Ｇ, Ｂ): INITCONFIG4 copies CVINIT's colour G[0x14a8f1 + id] or -1 where that is 0, and stores each (INITCONFIG4@0x3d..0x76); INIT2 fills a -1 again once CVINIT has a colour (INIT2@0x24f..0x2b3); CHECKCONFIG reads the speaker's (CHECKCONFIG@0xac). Saved, and kept in the shared profile. |
| `0xb1b6` | map_switches_off | high | investigation | Option page 2 items 1 to 6, bit item - 1 set turns off 拠点制圧時の待機・帰還表示, ターン自動送り, 行動キャラ選択自動送り, 視点切り替えスクロール, ナビゲーション画像, 占有勢力色表示 (CONFIG1@0x19aa, @0x1da4). DRAWMAP and FIELD test bit 5 (DRAWMAP@0xa, FIELD@0x1e20); FIELD flips bit 5 and stores the cell when the Space option (field_keys_off bit 2) is on (FIELD@0x1ddb..0x1e3b). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xf8009` | extras_room_active | high | investigation | ROOM sets 1 (ROOM@0x0); while set the pass marks nothing seen (SYSTEM4@0x6ab). GAMECLEAR, HMODE, NOVEL and SETCHARM read it. Not saved. |
| `0xf8079` | text_render_mode | high | investigation | The text render mode CHECKCONFIG picks by text_edge_on, 3 or 1 (CHECKCONFIG@0xfc, @0x109), which SYSTEM4 applies (SYSTEM4@0x298). Not saved (it lies above the saved prefix); CHECKCONFIG sets it again on every boot. |
| `0xf807a` | text_effect_offset | high | investigation | The text effect offset CHECKCONFIG picks by text_edge_on, 1 or 0 (CHECKCONFIG@0x101, @0x10e). Not saved (it lies above the saved prefix); CHECKCONFIG sets it again on every boot. |
| `0xf807b` | text_colour | high | investigation | The message text colour CHECKCONFIG sets, 0xffffff or the speaker's name colour (CHECKCONFIG@0x94, @0xf0), and SYSTEM4 applies (SYSTEM4@0x275). Not saved (it lies above the saved prefix); CHECKCONFIG sets it again on every boot. |
| `0xf807c` | text_effect_colour | high | investigation | The text effect (edge) colour CHECKCONFIG sets, 0, the speaker's name colour or the text colour (CHECKCONFIG@0x99, @0xd6, @0x113). Not saved (it lies above the saved prefix); CHECKCONFIG sets it again on every boot. |
| `0x14acd9` | current_voice_muted | high | investigation | 1 when the line's voice is not played: voice_mute_switches[current_voice_setting] is 1, or male_voice_off bit 0 is set for a male speaker while G[0x4fda] is 1 (SC0000@0x2131..0x2169). Not saved. |
| `0x6b9f85` | recipe_unlock_notice | med | investigation | Set when CHECKRECIPE unlocks a recipe (CHECKRECIPE@0x2c8), cleared by ALCHEMY (ALCHEMY@0x3f83). Not saved. |
| `0x708ad7` | debug_battle_active | med | investigation | 1 or 2 while TITLE runs a debug battle (TITLE@0x7a9, @0x7c1; 0 after, @0x7b4, @0x7cf); while set the pass marks nothing seen (SYSTEM4@0x69d). BTL and CALCSUPPORT read it. Not saved. |
| `0x708ad8` | debug_reign_active | med | investigation | Set by DEBUGREIGN (@0x1ce): ALLMAP and REIGN then skip the SCJUMP walk (ALLMAP@0x9a, REIGN@0x9a), INFO's books and INFOFA show every entry (INFO@0x65c, INFOFA@0x88b), and the pass marks nothing seen (SYSTEM4@0x68f). Not saved. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xa2053` | castle_view_top | low | investigation | REIGN lowers it to a newly opened region's y - 100 when it is above that (REIGN@0x1d81..0x1d96); taken to be the castle view's top edge. Saved. |
| `0xdeb91` | castle_unwritten_bonus | low | investigation | COUNTLINK: the sum of facility_unwritten_bonuses, always 0 (COUNTLINK@0x34, @0xf9). Saved, rebuilt. |
| `0x14cdaf` | ornament_frame_rows | low | investigation | WDINIT: 1, 4, 5 or 8 on every ornament; no script reads it. The name is a guess from its place after ornament_frame_columns. Not saved. |
| `0x6baf26` | recipe_unread_values | low | investigation | ALINIT: 10..57830 on every recipe; no script reads it. Not saved. |
| `0x705ca9` | facility_unwritten_bonuses | low | investigation | PLINIT: never written; COUNTLINK sums value x copies into castle_unwritten_bonus (COUNTLINK@0xeb..0xf9). Its meaning is not established. Not saved. |
| `0x707d79` | facility_kind_values | low | investigation | DPINIT, by facility kind: 91..95 on 1..6 (93 on 3 and 6). No script reads it by this base. Not saved. |
| `0x3f54` | — | med | auto-shape | record-table[stride 3] |
| `0x401d` | — | med | auto-shape | record-table[stride 100] |
| `0x47ed` | — | med | auto-shape | record-table[stride 100] |
| `0xb225` | — | low | auto-shape | index/counter? |
| `0xc5c0` | — | med | auto-shape | record-table[stride 100] |
| `0x5697a` | — | med | auto-shape | record-table[stride 20] |
| `0x56d63` | — | low | auto-shape | index/counter? |
| `0x57dff` | — | med | auto-shape | record-table[stride 32] |
| `0x597df` | — | med | auto-shape | record-table[stride 32] |
| `0x59bdf` | — | med | auto-shape | record-table[stride 32] |
| `0x59fdf` | — | med | auto-shape | record-table[stride 32] |
| `0x5a3df` | — | med | auto-shape | record-table[stride 32] |
| `0x5a7df` | — | med | auto-shape | record-table[stride 32] |
| `0x5abe2` | — | med | auto-shape | record-table[stride 32] |
| `0x5b8cb` | — | med | auto-shape | record-table[stride 32] |
| `0x6205c` | — | med | auto-shape | record-table[stride 5] |
| `0x621ba` | — | med | auto-shape | record-table[stride 8] |
| `0x6234a` | — | med | auto-shape | record-table[stride 8] |
| `0x62764` | — | med | auto-shape | record-table[stride 13] |
| `0x62ab6` | — | med | auto-shape | record-table[stride 14] |
| `0x6f1ee` | — | med | auto-shape | record-table[stride 30] |
| `0x6f7ca` | — | med | auto-shape | record-table[stride 30] |
| `0x6fda6` | — | med | auto-shape | record-table[stride 30] |
| `0x704ae` | — | med | auto-shape | record-table[stride 50] |
| `0x70e72` | — | med | auto-shape | record-table[stride 50] |
| `0x71836` | — | med | auto-shape | record-table[stride 10] |
| `0x71a2a` | — | med | auto-shape | record-table[stride 10] |
| `0x71de0` | — | med | auto-shape | record-table[stride 5] |
| `0x71fd4` | — | med | auto-shape | record-table[stride 4] |
| `0x7222c` | — | med | auto-shape | record-table[stride 3] |
| `0x7335c` | — | med | auto-shape | record-table[stride 13] |
| `0x92895` | — | low | auto-shape | index/counter? |
| `0x93465` | — | low | auto-shape | index/counter? |
| `0xeb3cd` | — | med | auto-shape | record-table[stride 5] |
| `0xeb5c1` | — | med | auto-shape | record-table[stride 50] |
| `0xf7a71` | — | med | auto-shape | record-table[stride 2] |
| `0xf801d` | — | low | auto-shape | index/counter? |
| `0xf8c39` | — | low | auto-shape | index/counter? |
| `0xf8c3a` | — | low | auto-shape | index/counter? |
| `0x12226f` | — | low | auto-shape | index/counter? |
| `0x20df4a` | — | med | auto-shape | record-table[stride 50] |
| `0x2265ea` | — | med | auto-shape | record-table[stride 50] |
| `0x23293a` | — | med | auto-shape | record-table[stride 150] |
| `0x25732a` | — | med | auto-shape | record-table[stride 150] |
| `0x27bd1a` | — | med | auto-shape | record-table[stride 250] |
| `0x2b8daa` | — | med | auto-shape | record-table[stride 250] |
| `0x34b56a` | — | med | auto-shape | record-table[stride 50] |
| `0x3578ba` | — | med | auto-shape | record-table[stride 150] |
| `0x37c2aa` | — | med | auto-shape | record-table[stride 150] |
| `0x3a0c9a` | — | med | auto-shape | record-table[stride 250] |
| `0x3ddd2a` | — | med | auto-shape | record-table[stride 250] |
| `0x510004` | — | low | auto-shape | index/counter? |
| `0x510015` | — | med | auto-shape | record-table[stride 13] |
| `0x51004e` | — | low | auto-shape | index/counter? |
| `0x5104a4` | — | med | auto-shape | record-table[stride 32] |
| `0x519adf` | — | med | auto-shape | current-entity-index? |
| `0x546e00` | — | med | auto-shape | current-entity-index? |
| `0x6c61b9` | — | low | auto-shape | index/counter? |
| `0x6d7afa` | — | med | auto-shape | record-table[stride 4] |
| `0x6d8a9a` | — | med | auto-shape | record-table[stride 2] |
| `0x6f2466` | — | med | auto-shape | current-entity-index? |
| `0x6f2467` | — | low | auto-shape | index/counter? |
| `0x6f246f` | — | med | auto-shape | record-table[stride 1000] |
| `0x6f2c3f` | — | med | auto-shape | record-table[stride 1000] |
| `0x6f340f` | — | med | auto-shape | record-table[stride 5] |
| `0x6f341d` | — | med | auto-shape | current-entity-index? |
| `0x6f6748` | — | med | auto-shape | record-table[stride 3] |
| `0x6f675a` | — | med | auto-shape | record-table[stride 100] |
| `0x6f68f7` | — | med | auto-shape | record-table[stride 4000] |
| `0x701546` | — | low | auto-shape | index/counter? |
