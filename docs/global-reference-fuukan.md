<!-- DO NOT EDIT -- generated from vm-map/globals-fuukan.toml by tools/globals_build.py --build -->
# Global Variable Reference — fuukan (generated)

10736 globals (903 curated, 9833 auto shape-inferred). Source of truth: `vm-map/globals-fuukan.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[10000]

Built by: `boot`.

SCINIT scenes keyed by scene number, 0 to 9003 (816 base; 18, 63, 3 and 27 from $1$ to $4$SCINIT): SCJUMP's rules or the field's markers choose one, SYSTEM4 plays its script. The played and seen cells are saved (scene_seen_flags also in the shared profile); the table itself is not.

| field | global | address | type |
|---|---|---|---|
| script | scene_script_ids | `0x1857c2` | `int[10000]` |
| offer_context | scene_offer_contexts | `0x187ed2` | `int[10000]` |
| priority | scene_priorities | `0x18a5e2` | `int[10000]` |
| over_screen | scene_over_screen_flags | `0x18ccf2` | `int[10000]` |
| marker_icon | scene_marker_icons | `0x18f402` | `int[10000]` |
| marker_override | scene_marker_overrides | `0x191b12` | `int[10000]` |
| played | scene_played_flags | `0x17bf` | `int[10000]` |
| seen | scene_seen_flags | `0xda6bb` | `int[10000]` |

### cg_gallery_entry[10000]

Built by: `boot`.

CGINIT gallery entries keyed by 250 x tab + 10 x thumbnail + k (473: 426 base on tabs 0 to 5, 6, 23 and 18 from $1$, $2$ and $4$CGINIT on tabs 20, 21 and 23): an EVINIT event and variant. Not saved; the seen bits (event_cg_seen_bits) are.

| field | global | address | type |
|---|---|---|---|
| event | cg_gallery_events | `0x194225` | `int[10000]` |
| variant | cg_gallery_variants | `0x196935` | `int[10000]` |

### replay[400]

Built by: `boot`.

SPINIT replays keyed by 10 x page + slot (53: pages 0 to 4 and 30 base, 21 from $2$, 23 from $4$SPINIT): a scene script or a movie. replay_seen_flags is built by SETMEMOIR. Not saved.

| field | global | address | type |
|---|---|---|---|
| entry | replay_entries | `0x1a0d72` | `int[400]` |
| kind | replay_kinds | `0x1a0f02` | `int[400]` |
| seen | replay_seen_flags | `0x1a10bd` | `int[400]` |

### music[100]

Built by: `boot`.

MUINIT tracks 1 to 28 of the music room: the unlocking resource, the BGM and the title. Not saved.

| field | global | address | type |
|---|---|---|---|
| unlock | music_unlock_resources | `0x1a124d` | `int[100]` |
| bgm | music_bgm_numbers | `0x1a12b1` | `int[100]` |
| title | music_titles | `GS 0x348c` | `string[100]` |

### bgm_position[100]

Built by: `boot`.

SNINIT, by BGM track (an append's at its number + 60; 17 base, 4 from $2$SNINIT): three cells passed to ops 0x35c and 0x35d when the track restarts. Not saved.

| field | global | address | type |
|---|---|---|---|
| positions | bgm_track_positions | `0x1a1387` | `int[100][4]` |

### room_guide[10]

Built by: `boot`.

EUINIT guides of the extras room keyed by guide id, 1 to 4 (base, $2$, $3$, $4$): a character, a weight, a BGM, a picture, a background and five voices. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | room_guide_character_ids | `0x1a1518` | `int[10]` | |
| weight | room_guide_weights | `0x1a1522` | `int[10]` | |
| bgm | room_guide_bgm | `0x1a152c` | `int[10]` | |
| picture | room_guide_pictures | `0x1a1536` | `int[10]` | pictures |
| background | room_guide_backgrounds | `0x1a1540` | `int[10]` | pictures |
| voices | room_guide_voices | `0x1a154a` | `int[10][5]` | |

### glossary_entry[1000]

Built by: `boot`.

VIINIT glossary entries (INFOVO) keyed by entry id, 1 to 57 (47, base only): tab, order, the scenes that unlock each line, picture, name and lines. Not saved; the read marks are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| tab | glossary_tabs | `0x1a639e` | `int[1000]` | |
| sort_key | glossary_sort_keys | `0x1a6786` | `int[1000]` | |
| line_conditions | glossary_line_conditions | `0x1a6b6e` | `int[1000][60]` | |
| picture | glossary_pictures | `0x1b55ce` | `int[1000]` | pictures |
| title | glossary_titles | `GS 0x4878` | `string[1000]` | |
| lines | glossary_lines | `GS 0x4c60` | `string[1000][10]` | |
| read | glossary_read_flags | `0xdf0f3` | `int[1000]` | |

### profile[1000]

Built by: `boot`.

CIINIT character profiles (INFOCH) keyed by profile id, 1 to 71 (51 base, 4 from $1$, 12 from $2$CIINIT): order, unlock marks, the scenes that unlock each line, picture, name and lines. Not saved; the read marks are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | profile_sort_keys | `0x1b59b7` | `int[1000]` | |
| unlock_marks | profile_unlock_marks | `0x1b5d9f` | `int[1000][5]` | |
| line_conditions | profile_line_conditions | `0x1b7127` | `int[1000][15]` | |
| picture | profile_pictures | `0x1babbf` | `int[1000]` | pictures |
| name | profile_names | `GS 0x7370` | `string[1000]` | |
| lines | profile_lines | `GS 0x7758` | `string[1000][5]` | |
| read | profile_read_flags | `0xdf4db` | `int[1000]` | |

### rule_book_entry[1000]

Built by: `boot`.

BIINIT entries of the rules and settings book (INFOBA) keyed by entry id, 1 to 39 (base only): tab, order, picture, name and lines. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| tab | rule_book_tabs | `0x1bafa8` | `int[1000]` | |
| sort_key | rule_book_sort_keys | `0x1bb390` | `int[1000]` | |
| picture | rule_book_pictures | `0x1bb778` | `int[1000]` | pictures |
| title | rule_book_titles | `GS 0x8ae0` | `string[1000]` | |
| lines | rule_book_lines | `GS 0x8ec8` | `string[1000][10]` | |
| unlocked | rule_book_unlocked_flags | `0xded0b` | `int[1000]` | |

### objective[1000]

Built by: `boot`.

FAINIT objectives (INFOFA) keyed by objective id, 1 to 175 (110 base; 6, 4 and 5 from $1$, $2$ and $4$FAINIT): the name, story lines, order, a floor and the played flags that open it (bit 0) and set bits 1 and 2. Not saved; SETFATE works the saved objective_states out from them after every scene pass.

| field | global | address | type |
|---|---|---|---|
| sort_key | objective_sort_keys | `0x1a157d` | `int[1000]` |
| required_flags | objective_required_flags | `0x1a1965` | `int[1000][3]` |
| forbidding_flags | objective_forbidding_flags | `0x1a251d` | `int[1000][3]` |
| bit2_required_flags | objective_bit2_required_flags | `0x1a30d5` | `int[1000][3]` |
| bit2_forbidding_flags | objective_bit2_forbidding_flags | `0x1a3c8d` | `int[1000][3]` |
| bit1_required_flags | objective_bit1_required_flags | `0x1a4845` | `int[1000][3]` |
| bit1_forbidding_flags | objective_bit1_forbidding_flags | `0x1a53fd` | `int[1000][3]` |
| floor | objective_floors | `0x1a5fb5` | `int[1000]` |
| name | objective_names | `GS 0x34f0` | `string[1000]` |
| lines | objective_lines | `GS 0x38d8` | `string[1000][4]` |
| state | objective_states | `0xe3745` | `int[1000]` |
| read | objective_read_flags | `0xe1803` | `int[1000]` |

### option_item[4000]

Built by: `boot`.

OPINIT1 items of the options panel keyed by 100 x page + item (62; pages 1 to 13 and 31, items 1 to 8): tab, order, name and two help lines. Not saved.

| field | global | address | type |
|---|---|---|---|
| tab | option_item_tabs | `0x1bc332` | `int[4000]` |
| sort_code | option_item_sort_codes | `0x1bd2d2` | `int[4000]` |
| name | option_item_names | `GS 0xb5d8` | `string[4000]` |
| descriptions | option_item_descriptions | `GS 0xc578` | `string[4000][2]` |

### option_control[8000]

Built by: `boot`.

OPINIT1 controls of the options panel keyed by 200 x page + item: kind, gauge style, minimum, maximum and step. Not saved.

| field | global | address | type |
|---|---|---|---|
| control | option_item_controls | `0x1be272` | `int[8000]` |
| gauge_style | option_item_gauge_styles | `0x1c01b2` | `int[8000]` |
| minimum | option_item_minimums | `0x1c20f2` | `int[8000]` |
| maximum | option_item_maximums | `0x1c4032` | `int[8000]` |
| step | option_item_steps | `0x1c5f72` | `int[8000]` |

### option_page[40]

Built by: `boot`.

OPINIT2: the order of the options panel's pages 1 to 13. Not saved.

| field | global | address | type |
|---|---|---|---|
| order | option_page_orders | `0x1c7eb2` | `int[40]` |

### new_game_option[30]

Built by: `boot`.

GSINIT new-game settings keyed by id, 1, 11, 21 and 22: kind, help script and name. Not saved; the settings chosen are.

| field | global | address | type |
|---|---|---|---|
| kind | new_game_option_kinds | `0x1c7edc` | `int[30]` |
| help_script | new_game_option_help_scripts | `0x1c7efa` | `int[30]` |
| name | new_game_option_names | `GS 0xe4b8` | `string[30]` |

### tutorial[1000]

Built by: `boot`.

TUINIT tutorials keyed by tutorial id, 1 to 50 (48, base only): where TUTORIAL puts the window. Not saved; the seen marks are.

| field | global | address | type |
|---|---|---|---|
| window_x | tutorial_window_x | `0x1bbb60` | `int[1000]` |
| window_y | tutorial_window_y | `0x1bbf48` | `int[1000]` |
| seen | tutorial_seen_flags | `0xe335b` | `int[1000]` |

### event_cg[32]

Built by: `evinit`.

EVINIT's event CG for event_cg_number and event_cg_variant, keyed by difference 1 to 31: the base picture, five overlays with their places and the save picture. Not saved: the scene library, SETMEMOIR, CGVIEWER, SETPOLYGON and INIT2 clear it and walk the chain each time.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | event_cg_pictures | `0x8fa9d2` | `int[32]` | pictures |
| overlay_pictures | event_cg_overlay_pictures | `0x8fa9f2` | `int[32][5]` | pictures |
| overlay_x | event_cg_overlay_x | `0x8faa92` | `int[32][5]` | |
| overlay_y | event_cg_overlay_y | `0x8fab32` | `int[32][5]` | |
| save_picture | event_cg_save_pictures | `0x8fabd2` | `int[32]` | pictures |

### standing_picture[1]

Built by: `csinit`.

CSINIT's split of the standing picture adv_picture_request: the body and the face pasted on it at a place. Not saved: the scene library, READCS and INIT2 walk the chain each time.

| field | global | address | type | refers to |
|---|---|---|---|---|
| body | standing_body_picture | `0x8fabf2` | `int` | pictures |
| face | standing_face_picture | `0x8fabf3` | `int` | pictures |
| face_x | standing_face_x | `0x8fabf4` | `int` | |
| face_y | standing_face_y | `0x8fabf5` | `int` | |

### unit[1000]

Built by: `boot`.

EBINIT units keyed by unit id, 1..985 (284 base; 15, 74, 2 and 15 from $1$ to $4$EBINIT): 360 units with stats (enemies, story variants and the 34 joinable characters 1, 3..29, 38, 39, 42, 43, 53, 59) and 30 voices without a unit; a unit id is also a speaker id. SETEN copies a unit into a battle slot; a joining character copies its first-join fields into saved state (docs/fuukan-data-tables.md, People: EBINIT). Not saved; SETEN reads it at every battle, so a patch reaches old saves for enemies, and CALCREVISE recomputes a character's stats from the base and growth.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sex | unit_sexes | `0x1c86e9` | `int[1000]` | |
| voice_character | unit_voice_characters | `0x1c8ad1` | `int[1000]` | |
| append_stamp | unit_append_stamps | `0x6d1177` | `int[1000]` | |
| sort_key | unit_sort_keys | `0x6d155f` | `int[1000]` | |
| bestiary_listed | unit_bestiary_listed | `0x6d1947` | `int[1000]` | |
| person | unit_person_ids | `0x6d1d2f` | `int[1000]` | |
| footprint_columns | unit_footprint_columns | `0x6d28e7` | `int[1000]` | |
| footprint_rows | unit_footprint_rows | `0x6d2ccf` | `int[1000]` | |
| armor_type | unit_armor_types | `0x6d30b7` | `int[1000]` | |
| battle_bgm | unit_battle_bgm | `0x6d349f` | `int[1000]` | |
| race | unit_races | `0x6d3887` | `int[1000]` | |
| routine | unit_routines | `0x6d3c6f` | `int[1000]` | |
| position_class | unit_position_classes | `0x6d443f` | `int[1000]` | |
| initial_equipment | unit_initial_equipment | `0x6d4827` | `int[1000][3]` | `item` |
| basic_card | unit_basic_cards | `0x6d53df` | `int[1000]` | `card` |
| cards | unit_cards | `0x6d57c7` | `int[1000][3]` | `card` |
| skill_levels | unit_skill_levels | `0x6d637f` | `int[1000][1000]` | |
| start_level | unit_start_levels | `0x7ca5bf` | `int[1000]` | |
| level_cap | unit_level_caps | `0x7ca9a7` | `int[1000]` | |
| auto_level_divisor | unit_auto_level_divisors | `0x7cad8f` | `int[1000]` | |
| base_stats | unit_base_stats | `0x7cb55f` | `int[1000][7]` | |
| stat_growth | unit_stat_growth | `0x7cd0b7` | `int[1000][7]` | |
| exp_reward | unit_exp_rewards | `0x7ceff7` | `int[1000]` | |
| drop_items | unit_drop_items | `0x7cf3df` | `int[1000][5]` | `item` |
| drop_chances | unit_drop_chances | `0x7d0767` | `int[1000][5]` | |
| drop_required_flags | unit_drop_required_flags | `0x7d1aef` | `int[1000][10]` | |
| drop_excluding_flags | unit_drop_excluding_flags | `0x7d41ff` | `int[1000][5]` | |
| retire_flag | unit_retire_flags | `0x7d596f` | `int[1000]` | |
| hire_stays | unit_hire_stays | `0x7d5d57` | `int[1000]` | |
| hire_price | unit_hire_prices | `0x7d613f` | `int[1000]` | |
| status_picture | unit_status_pictures | `0x7d690f` | `int[1000]` | pictures |
| portraits | unit_portraits | `0x7d6cf7` | `int[1000][4]` | pictures |
| card_pictures | unit_card_pictures | `0x7d7c97` | `int[1000][3]` | pictures |
| battle_pictures | unit_battle_pictures | `0x7d884f` | `int[1000][2]` | pictures |
| cut_in_picture | unit_cut_in_pictures | `0x7d901f` | `int[1000]` | pictures |
| voices | unit_voices | `0x7d9407` | `int[1000][31]` | |
| name | unit_names | `GS 0x4273b` | `string[1000]` | |
| title | unit_titles | `GS 0x42b23` | `string[1000]` | |
| hire_descriptions | unit_hire_descriptions | `GS 0x42f0b` | `string[1000][6]` | |
| hire_farewell | unit_hire_farewells | `GS 0x4467b` | `string[1000]` | |

### speaker[1000]

Built by: `boot`.

CNINIT speakers keyed by speaker id, which is a unit id (1..973; 88 base, $1$ 15..18, $2$ 19, 22..29, 966, $3$ 38, $4$ 39, 42, 43, 53, 59): the full name, the name forms the plate shows and the history pictures; the speaker's sex and voice character are EBINIT's (unit). Not saved; every scene reads it for each line, so a patch reaches old saves.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | speaker_names | `GS 0xe4d6` | `string[1000]` | |
| name_forms | speaker_name_forms | `GS 0xe8be` | `string[1000][6]` | |
| history_pictures | speaker_history_pictures | `0x1c7f19` | `int[1000][2]` | pictures |

### voice_setting[1000]

Built by: `boot`.

CVINIT voice settings keyed by setting id, 0 ナレーション, 1..3 the generic voices, 4..45 the characters' ($1$ 27..30, $2$ 35..44, $4$ 45): the default name colour, the speaker whose met flag lists it, the sample voice, pictures and labels of the voice options. Not saved; INIT2 copies a colour into voice_name_colors only where that is negative, so a patched colour reaches a profile only there. voice_setting_by_character, which CVINIT writes too, is keyed by voice character and is not a field.

| field | global | address | type | refers to |
|---|---|---|---|---|
| color | voice_setting_colors | `0x1c92a1` | `int[1000]` | |
| speaker | voice_setting_speakers | `0x1c968c` | `int[1000]` | `speaker` |
| sort_key | voice_setting_sort_keys | `0x1c9a74` | `int[1000]` | |
| sample_voice | voice_setting_samples | `0x1c9e5c` | `int[1000]` | |
| pictures | voice_setting_pictures | `0x1ca244` | `int[1000][2]` | pictures |
| labels | voice_setting_labels | `GS 0x1002e` | `string[1000][3]` | |
| description | voice_setting_descriptions | `GS 0x10be6` | `string[1000]` | |

### rank[100]

Built by: `boot`.

CCINIT ranks keyed by character id, each row 10 ranks (only character 1's ranks 1..5 are written, CCINIT@0x0..0x2d; the layers write nothing): the item a rank needs held and its title. CALCCC gives the ranks into character_ranks and character_rank_bits, which are saved; the level requirement and the bonuses are never written.

| field | global | address | type | refers to |
|---|---|---|---|---|
| required_level | rank_required_levels | `0x7e0d20` | `int[100][10]` | |
| required_item | rank_required_items | `0x7e1108` | `int[100][10]` | `item` |
| title | rank_titles | `GS 0x44a63` | `string[100][10]` | |
| stat_bonuses | rank_stat_bonuses | `0x7e18d8` | `int[100][70]` | |
| skill_bonuses | rank_skill_bonuses | `0x7e3818` | `int[100][50]` | |

### clothes[100]

Built by: `boot`.

CLINIT clothes keyed by character id, each row 10 clothes (33 records for 23 characters, clothes 1..3; base 1, $2$ 28, $3$ 1, $4$ 3): the order SETCLOTH tries them in, what each needs, and the pictures and voices SETCH puts over the unit's. Not saved; the clothes a character wears (character_clothes) is saved, and SETCH reads the clothes' pictures and voices at every battle.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | clothes_sort_keys | `0x7e5f29` | `int[100][10]` | |
| scene_flag | clothes_scene_flags | `0x7e8639` | `int[100][10]` | |
| required_skill | clothes_required_skills | `0x7ead49` | `int[100][10]` | `skill` |
| required_skill_level | clothes_required_skill_levels | `0x7ed459` | `int[100][10]` | |
| required_rank | clothes_required_ranks | `0x7efb69` | `int[100][10]` | |
| required_flag | clothes_required_flags | `0x7f2279` | `int[100][10]` | |
| excluding_flag | clothes_excluding_flags | `0x7f4989` | `int[100][10]` | |
| status_picture | clothes_status_pictures | `0x7f7099` | `int[100][10]` | pictures |
| portraits | clothes_portraits | `0x7f97a9` | `int[100][40]` | pictures |
| card_pictures | clothes_card_pictures | `0x8033e9` | `int[100][30]` | pictures |
| battle_pictures | clothes_battle_pictures | `0x80a919` | `int[100][20]` | pictures |
| cut_in_picture | clothes_cut_in_pictures | `0x80f739` | `int[100][10]` | pictures |
| voices | clothes_voices | `0x811e49` | `int[100][310]` | |

### target_logic[1000]

Built by: `boot`.

GAINIT targeting logics keyed by logic id, 1 to 244 (75 base; 4, 9, 1 and 4 from $1$ to $4$GAINIT): a name, sort key, provider kind with parameters, the card classes it suits and the person a kind-74 logic waits for. LOINIT's per-character lists name them and RTN runs them for side-1 units. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | target_logic_sort_keys | `0x3dda76` | `int[1000]` | |
| kind | target_logic_kinds | `0x3dde5e` | `int[1000]` | |
| params | target_logic_params | `0x3de246` | `int[1000][3]` | |
| card_classes | target_logic_card_classes | `0x3dedfe` | `int[1000]` | |
| person | target_logic_persons | `0x3df1e6` | `int[1000]` | `unit` |
| name | target_logic_names | `GS 0x115ad` | `string[1000]` | |

### routine[1000]

Built by: `boot`.

RTINIT unit routines keyed by routine id, 1 to 100 (52 base; 2, 27, 1 and 10 from $1$ to $4$RTINIT), up to 10 steps each (column = step, 541 in all): each step's provider kind, chance, card slot, parameters, use limit, interval and first turn. RTN walks the routine EBINIT's unit_routines G[0x6d3c6f + unit id] names for a unit off side 1. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type |
|---|---|---|---|
| step_kinds | routine_step_kinds | `0x301ed4` | `int[1000][100]` |
| step_chances | routine_step_chances | `0x31a574` | `int[1000][100]` |
| step_card_slots | routine_step_card_slots | `0x332c14` | `int[1000][100]` |
| step_first_params | routine_step_first_params | `0x34b2b4` | `int[1000][100]` |
| step_second_params | routine_step_second_params | `0x363954` | `int[1000][100]` |
| step_third_params | routine_step_third_params | `0x37bff4` | `int[1000][100]` |
| step_use_limits | routine_step_use_limits | `0x394694` | `int[1000][100]` |
| step_intervals | routine_step_intervals | `0x3acd34` | `int[1000][100]` |
| step_first_turns | routine_step_first_turns | `0x3c53d4` | `int[1000][100]` |

### command_combination[1000]

Built by: `boot`.

CMINIT card combinations keyed by combination id, 1 to 59 (47 base; 1, 10 and 1 from $1$, $2$ and $4$CMINIT): the card two ingredient cards make. SELACT lists up to five that the acting unit's cards can make, after the card in play. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| result_card | command_combination_result_cards | `0x300377` | `int[1000]` | `card` |
| ingredient_cards | command_combination_ingredient_cards | `0x30075f` | `int[1000][5]` | `card` |

### formation[20]

Built by: `boot`.

FOINIT formations keyed by formation id, 1 to 17 (11 base; 4 and 2 from $1$ and $2$FOINIT): the 5 x 5 grid of cells with their boost groups, the two groups' stat boosts, the item it needs, picture, name and texts. FELLOWFORM, SETSALLY, CHECKFORM and SETBOOST read them. Not saved; the chosen formation and each formation's placements and facings are (formation_chosen, formation_placements, formation_placement_facings).

| field | global | address | type | refers to |
|---|---|---|---|---|
| cells | formation_cells | `0x8dbcca` | `int[20][25]` | |
| boosts | formation_boosts | `0x8dbebe` | `int[20][14]` | |
| required_item | formation_required_items | `0x8dbfd6` | `int[20]` | `item` |
| picture | formation_pictures | `0x8dbfea` | `int[20]` | pictures |
| name | formation_names | `GS 0x52523` | `string[20]` | |
| texts | formation_texts | `GS 0x52537` | `string[20][6]` | |

### party_slot[16]

Built by: `setparty`.

ESINIT's enemy formation in play (party_formation_in_play, ids 101..1724), keyed by slot, 0 to 14: the unit, where it stands and when it comes. Not saved: SETPARTY rebuilds it for each wave BTLMAIN or ARENAMATCH places.

| field | global | address | type | refers to |
|---|---|---|---|---|
| unit | party_slot_units | `0x2ffe7a` | `int[16]` | `unit` |
| area | party_slot_areas | `0x2ffe8a` | `int[16]` | |
| first_column | party_slot_first_columns | `0x2ffe9a` | `int[16]` | |
| last_column | party_slot_last_columns | `0x2ffeaa` | `int[16]` | |
| first_row | party_slot_first_rows | `0x2ffeba` | `int[16]` | |
| last_row | party_slot_last_rows | `0x2ffeca` | `int[16]` | |
| chance | party_slot_chances | `0x2ffeda` | `int[16]` | |
| required_flag | party_slot_required_flags | `0x2ffeea` | `int[16]` | |
| barring_flag | party_slot_barring_flags | `0x2ffefa` | `int[16]` | |
| drop_item | party_slot_drop_items | `0x2fff0a` | `int[16]` | `item` |
| link | party_slot_links | `0x2fff1a` | `int[16]` | |

### pack_entry[100]

Built by: `setpack`.

PAINIT's battle pack in play (pack_in_play: 999 for every battle, then the battle's pack, ids 1..58), keyed by slot, 0 to 45: a field or weather card put into the battle's turn order with its wait and uses, when its tests hold. Not saved: SETPACK rebuilds it for each pack BTLMAIN loads.

| field | global | address | type | refers to |
|---|---|---|---|---|
| card | pack_entry_cards | `0x2fff2b` | `int[100]` | `card` |
| chance | pack_entry_chances | `0x2fff8f` | `int[100]` | |
| wait | pack_entry_waits | `0x2ffff3` | `int[100]` | |
| uses | pack_entry_uses | `0x300057` | `int[100]` | |
| skill | pack_entry_skills | `0x3000bb` | `int[100]` | `skill` |
| min_skill_level | pack_entry_min_skill_levels | `0x30011f` | `int[100]` | |
| max_skill_level | pack_entry_max_skill_levels | `0x300183` | `int[100]` | |
| character | pack_entry_characters | `0x3001e7` | `int[100]` | `unit` |
| min_margin | pack_entry_min_margins | `0x30024b` | `int[100]` | |
| required_flag | pack_entry_required_flags | `0x3002af` | `int[100]` | |
| barring_flag | pack_entry_barring_flags | `0x300313` | `int[100]` | |

### logic_row[100]

Built by: `setlogic`.

The battle logic of each character, keyed by character id, 14 rows each in order: a condition, an action and an off switch. LOINIT writes the first 3 to 5 rows of 34 characters when UNITECH first sets one up; the player edits them in FELLOWLOGIC. Saved: the cells lie below the prefix, and GAMECLEAR carries them into the shared profile for GAMESTART.

| field | global | address | type | refers to |
|---|---|---|---|---|
| condition | logic_conditions | `0x14f711` | `int[100][14]` | `target_logic` |
| action | logic_actions | `0x14fc89` | `int[100][14]` | |
| disabled | logic_disabled | `0x150201` | `int[100][14]` | |

### guest_slot[8]

Built by: `setguest`.

FSINIT's guest sortie in play (guest_sortie_in_play, 1..5), keyed by guest slot, 0 to 7: a character CHECKSALLY puts into the party grid, with its place, two flag tests and equipment. Not saved: SETGUEST rebuilds it when a battle names a sortie.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | guest_characters | `0x2ffe39` | `int[8]` | `unit` |
| column | guest_columns | `0x2ffe41` | `int[8]` | |
| row | guest_rows | `0x2ffe49` | `int[8]` | |
| required_flag | guest_required_flags | `0x2ffe51` | `int[8]` | |
| barring_flag | guest_barring_flags | `0x2ffe59` | `int[8]` | |
| equipment | guest_equipment | `0x2ffe61` | `int[8][3]` | `item` |

### item[4000]

Built by: `boot`.

ITINIT items keyed by item id, 1 to 3699 (452 base; 24, 62, 4 and 19 from $1$..$4$ITINIT): name and lines, class and kind, wearers and the skill needed, element, stat rows, roll maxima, growth caps, quality skills, prices, appraisal, battle animation and icon. Not saved; a save keeps the instances (item_instance).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x44e4b` | `string[4000]` | |
| lines | item_lines | `GS 0x45deb` | `string[4000][4]` | |
| sort_key | item_sort_keys | `0x85d93d` | `int[4000]` | |
| book | item_book_flags | `0x85e8dd` | `int[4000]` | |
| item_class | item_classes | `0x85f87d` | `int[4000]` | |
| kind | item_kinds | `0x86081d` | `int[4000]` | |
| icon_frame | item_icon_frames | `0x86275d` | `int[4000]` | |
| wearers | item_wearers | `0x86469d` | `int[4000][5]` | `unit` |
| required_skill | item_required_skill_families | `0x86a45d` | `int[4000]` | `skill` |
| required_level | item_required_skill_levels | `0x86b3fd` | `int[4000]` | |
| element | item_elements | `0x86d33d` | `int[4000]` | |
| quality_skills | item_quality_skill_families | `0x87021d` | `int[4000][3]` | `skill` |
| quality_skill_levels | item_quality_skill_levels | `0x8730fd` | `int[4000][3]` | |
| base_stats | item_base_stats | `0x876f7d` | `int[4000][7]` | |
| roll_maxima | item_roll_maxima | `0x87dcdd` | `int[4000][7]` | |
| amount | item_amounts | `0x884a3d` | `int[4000]` | |
| growth_caps | item_growth_caps | `0x8859dd` | `int[4000][9]` | |
| prices | item_prices | `0x8924fd` | `int[4000][3]` | |
| appraised | item_appraised_ids | `0x8953dd` | `int[4000]` | `item` |
| battle_flag | item_battle_flag_numbers | `0x89637d` | `int[4000]` | |
| battle_animation | item_battle_animations | `0x89731d` | `int[4000]` | `battle_animation` |
| icon | item_icons | `0x8982bd` | `int[4000]` | pictures |

### item_instance[10000]

Built by: `addasset`.

Items carried, one per instance: the item, flags, list order, a rolled bonus row, growth and quality, written by ADDASSET and read by CALCARM and CALCREVISE. Saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| item | item_instance_items | `0xe63dd` | `int[10000]` | `item` |
| flags | item_instance_flags | `0xe8aed` | `int[10000]` | |
| order | item_instance_order | `0xeb1fd` | `int[10000]` | |
| bonus_stats | item_instance_bonus_stats | `0xf001d` | `int[10000][7]` | |
| growth | item_instance_growth | `0x10118d` | `int[10000][9]` | |
| quality | item_instance_quality | `0x11982d` | `int[10000]` | |

### skill[1000]

Built by: `boot`.

SKINIT skill families keyed by family id, 2 to 557 (119 base; 10, 27, 3 and 10 from $1$..$4$SKINIT), nine levels each: list order, kind, group, chance and value per level, a stat row per level, level costs, animation, picture, level names. Not saved; the units' levels are saved in G[0xbd6a6].

| field | global | address | type | refers to |
|---|---|---|---|---|
| append | skill_append_numbers | `0x89925f` | `int[1000]` | |
| sort_key | skill_sort_keys | `0x899647` | `int[1000]` | |
| kind | skill_kinds | `0x899e17` | `int[1000]` | |
| group | skill_groups | `0x89a1ff` | `int[1000]` | |
| chances | skill_chances | `0x89b587` | `int[1000][9]` | |
| values | skill_values | `0x89d8af` | `int[1000][9]` | |
| stat_rows | skill_stat_rows | `0x8a1eff` | `int[1000][63]` | |
| level_costs | skill_level_costs | `0x8b1517` | `int[1000][9]` | |
| flag | skill_flag_numbers | `0x8b383f` | `int[1000]` | |
| animation | skill_animations | `0x8b3c27` | `int[1000]` | `battle_screen_animation` |
| priority | skill_priorities | `0x8b43f7` | `int[1000]` | |
| picture | skill_pictures | `0x8b47df` | `int[1000]` | pictures |
| level_names | skill_level_names | `GS 0x49c6b` | `string[1000][9]` | |
| level_lines | skill_level_lines | `GS 0x4bf93` | `string[1000][18]` | |

### card[1000]

Built by: `boot`.

CDINIT cards (the battle's actions) keyed by card id, 1 to 983 (485 base; 28, 161, 7 and 30 from $1$..$4$CDINIT): name and lines, kind and group, range, target side and area, element, wait, power row, heal amount, the granting skill and uses, animation and pictures. Not saved; the uses spent are saved in G[0x1507dd].

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | card_names | `GS 0x505e3` | `string[1000]` | |
| lines | card_lines | `GS 0x509cb` | `string[1000][2]` | |
| sort_key | card_sort_keys | `0x8b4bc8` | `int[1000]` | |
| book | card_book_flags | `0x8b4fb0` | `int[1000]` | |
| kind | card_kinds | `0x8b5398` | `int[1000]` | |
| group | card_groups | `0x8b5780` | `int[1000]` | |
| ranged | card_ranged_flags | `0x8b6338` | `int[1000]` | |
| target_side | card_target_sides | `0x8b6720` | `int[1000]` | |
| element | card_elements | `0x8b6b08` | `int[1000]` | |
| area_width | card_area_widths | `0x8b6ef0` | `int[1000]` | |
| area_depth | card_area_depths | `0x8b72d8` | `int[1000]` | |
| wait | card_waits | `0x8b76c0` | `int[1000]` | |
| power | card_power_rows | `0x8d5350` | `int[1000][7]` | |
| heal | card_heal_amounts | `0x8d6ea8` | `int[1000]` | |
| skill | card_skill_families | `0x8d7290` | `int[1000]` | `skill` |
| uses | card_uses_by_level | `0x8d7678` | `int[1000][9]` | |
| animation | card_animations | `0x8d9d88` | `int[1000]` | `battle_animation` |
| info_picture | card_info_pictures | `0x8da170` | `int[1000]` | pictures |
| icon | card_icons | `0x8da558` | `int[1000]` | pictures |
| select_picture | card_select_pictures | `0x8da940` | `int[1000]` | pictures |
| battle_picture | card_battle_pictures | `0x8dad28` | `int[1000]` | pictures |

### battle_animation[1000]

Built by: `boot`.

BTANINIT2 battle animations keyed by id, 1 to 518 (137 base; 5, 2 and 2 from $1$, $3$ and $4$): up to three parts, an effect per side and a start time each. Not saved.

| field | global | address | type |
|---|---|---|---|
| effects | battle_animation_effects | `0x6b266e` | `int[1000][6]` |
| part_starts | battle_animation_part_starts | `0x6b3dde` | `int[1000][3]` |

### battle_screen_animation[200]

Built by: `boot`.

BFANINIT whole-screen battle animations keyed by id, 1 to 154 (29, base only): picture or movie, size, scale, cell animation, placement and sound. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | battle_screen_animation_pictures | `0x6b49e3` | `int[200]` | pictures |
| load_modes | battle_screen_animation_load_modes | `0x6b4aab` | `int[200]` | |
| blend_modes | battle_screen_animation_blend_modes | `0x6b4b73` | `int[200]` | |
| widths | battle_screen_animation_widths | `0x6b4c3b` | `int[200]` | |
| heights | battle_screen_animation_heights | `0x6b4d03` | `int[200]` | |
| scale_x | battle_screen_animation_scale_x | `0x6b4dcb` | `int[200]` | |
| scale_y | battle_screen_animation_scale_y | `0x6b4e93` | `int[200]` | |
| columns | battle_screen_animation_columns | `0x6b4f5b` | `int[200]` | |
| frames | battle_screen_animation_frames | `0x6b50eb` | `int[200]` | |
| durations | battle_screen_animation_durations | `0x6b51b3` | `int[200]` | |
| anchors | battle_screen_animation_anchors | `0x6b527b` | `int[200]` | |
| offset_x | battle_screen_animation_offset_x | `0x6b5343` | `int[200]` | |
| offset_y | battle_screen_animation_offset_y | `0x6b540b` | `int[200]` | |
| sounds | battle_screen_animation_sounds | `0x6b54d3` | `int[200]` | |
| sound_delays | battle_screen_animation_sound_delays | `0x6b559b` | `int[200]` | |

### field_symbol[100]

Built by: `boot`.

SYINIT enemy symbols of the field keyed by id, 1 to 99 (77 base; 5, 2 and 2 from $1$, $2$ and $4$): a picture and the values FIELD hands to AGERC.DLL's scouting functions. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | field_symbol_pictures | `0x3df60a` | `int[100]` | pictures |
| sights | field_symbol_sights | `0x3df66e` | `int[100][2]` | |
| types | field_symbol_types | `0x3df736` | `int[100]` | |
| options | field_symbol_options | `0x3df79a` | `int[100]` | |
| track_waits | field_symbol_track_waits | `0x3df7fe` | `int[100]` | |
| moves | field_symbol_moves | `0x3df862` | `int[100]` | |
| move_types | field_symbol_move_types | `0x3df8c6` | `int[100]` | |
| move_waits | field_symbol_move_waits | `0x3df92a` | `int[100]` | |
| wall_through | field_symbol_wall_through | `0x3df98e` | `int[100]` | |

### battle_effect_part[4]

Built by: `battle_effect`.

BTANINIT: the cells of an effect's parts 0..2, which SETEFFECT clears and the chain fills for the effect in battle_effect_in_play. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | battle_effect_pictures | `0x6b4996` | `int[4]` | pictures |
| load_modes | battle_effect_load_modes | `0x6b499a` | `int[4]` | |
| blend_modes | battle_effect_blend_modes | `0x6b499e` | `int[4]` | |
| widths | battle_effect_widths | `0x6b49a2` | `int[4]` | |
| heights | battle_effect_heights | `0x6b49a6` | `int[4]` | |
| scale_x | battle_effect_scale_x | `0x6b49aa` | `int[4]` | |
| scale_y | battle_effect_scale_y | `0x6b49ae` | `int[4]` | |
| columns | battle_effect_columns | `0x6b49b2` | `int[4]` | |
| frames | battle_effect_frames | `0x6b49ba` | `int[4]` | |
| durations | battle_effect_durations | `0x6b49be` | `int[4]` | |
| offset_x | battle_effect_offset_x | `0x6b49c6` | `int[4]` | |
| offset_y | battle_effect_offset_y | `0x6b49ca` | `int[4]` | |
| sounds | battle_effect_sounds | `0x6b49ce` | `int[4]` | |
| sound_delays | battle_effect_sound_delays | `0x6b49d2` | `int[4]` | |

### battle_row[5]

Built by: `fixed_battle`.

DUINIT (or BTL for a random battle): the battle's rows, each an enemy party with its exchanges, music and background. The parties are saved, the rest not.

| field | global | address | type | refers to |
|---|---|---|---|---|
| party | battle_wave_formations | `0xbd2af` | `int[5]` | |
| exchanges | battle_row_exchanges | `0x6b17b3` | `int[5][2]` | |
| music | battle_row_music | `0x6b17bd` | `int[5]` | |
| background | battle_row_backgrounds | `0x6b17c2` | `int[5]` | pictures |

### place[200]

Built by: `boot`.

FLINIT2 places, ids 1 to 182 (120: 97 base, 23 $2$FLINIT2); MPINIT adds the full names of the 120 places its maps name, 32 of which have no FLINIT2 record, and FLINIT2's 32 kind-3 places (the generated mazes) have no map (they use map 0). Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | place_names | `GS 0x110fd` | `string[200]` | |
| full_name | place_full_names | `GS 0x11035` | `string[200]` | |
| kind | place_kinds | `0x28b0d3` | `int[200]` | |
| delivery | place_delivery_flags | `0x28b19b` | `int[200]` | |
| contract | place_contract_flags | `0x28b263` | `int[200]` | |
| overview_x | place_overview_x | `0x28b32b` | `int[200]` | |
| overview_y | place_overview_y | `0x28b3f3` | `int[200]` | |
| overview_size | place_overview_sizes | `0x28b4bb` | `int[200]` | |
| links | place_links | `0x28b583` | `int[200][6]` | `place` |
| required_flag | place_required_flags | `0x28ba33` | `int[200]` | |
| forbidding_flag | place_forbidding_flags | `0x28bafb` | `int[200]` | |
| exit_places | place_maze_exit_places | `0x28bbc3` | `int[200][3]` | `place` |
| exit_maps | place_maze_exit_maps | `0x28be1b` | `int[200][3]` | `map` |
| exit_x | place_maze_exit_x | `0x28c073` | `int[200][3]` | |
| exit_y | place_maze_exit_y | `0x28c2cb` | `int[200][3]` | |
| exit_facings | place_maze_exit_facings | `0x28c523` | `int[200][3]` | |
| picture | place_pictures | `0x28c77b` | `int[200]` | pictures |
| maze_floor | place_maze_floor_pictures | `0x28c843` | `int[200]` | pictures |
| battle_background | place_battle_backgrounds | `0x28c90b` | `int[200]` | pictures |
| bgm | place_bgm | `0x28c9d3` | `int[200][3]` | |
| enemy_level | place_enemy_levels | `0x28cc2b` | `int[200]` | |
| enemy_level_spread | place_enemy_level_spreads | `0x28ccf3` | `int[200]` | |

### place_minimap[200]

Built by: `boot`.

ATINIT minimaps keyed by place (122 places: 108 base, 2 $1$, 10 $2$, 2 $4$ATINIT): up to 20 pieces drawn while unrevealed. Not saved; INIT2 rebuilds it on every boot and load; the revealed pieces are saved in field_minimap_pieces.

| field | global | address | type | refers to |
|---|---|---|---|---|
| origin_x | place_minimap_origin_x | `0x28cdbb` | `int[200]` | |
| origin_y | place_minimap_origin_y | `0x28ce83` | `int[200]` | |
| scales | place_minimap_scales | `0x28cf4b` | `int[200][2]` | |
| initial_pieces | place_minimap_initial_pieces | `0x28d0db` | `int[200][20]` | |
| piece_x | place_minimap_piece_x | `0x28e07b` | `int[200][40]` | |
| piece_y | place_minimap_piece_y | `0x28ffbb` | `int[200][40]` | |
| pictures | place_minimap_pictures | `0x291efb` | `int[200][40]` | pictures |

### map[1000]

Built by: `boot`.

MPINIT maps, ids 11 to 921 (273 base, 5 $1$, 27 $2$, 12 $4$MPINIT): the place, builder and event scripts, BGM, encounters, origin and tiles; no map 0, which a maze uses. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | map_names | `GS 0x111c5` | `string[1000]` | |
| place | map_place_ids | `0x2944bb` | `int[1000]` | `place` |
| script | map_scripts | `0x2948a3` | `int[1000]` | |
| event_script | map_event_scripts | `0x294c8b` | `int[1000]` | |
| bgm | map_bgm | `0x295073` | `int[1000][3]` | |
| encounter_groups | map_encounter_groups | `0x295c2b` | `int[1000][2]` | |
| enemy_level | map_enemy_levels | `0x2963fb` | `int[1000]` | |
| enemy_level_spread | map_enemy_level_spreads | `0x2967e3` | `int[1000]` | |
| encounter_rate_column | map_encounter_rate_columns | `0x296bcb` | `int[1000]` | |
| overview_mode | map_overview_modes | `0x296fb3` | `int[1000]` | |
| labyrinth_flag | map_labyrinth_flags | `0x29739b` | `int[1000]` | |
| battle_background | map_battle_backgrounds | `0x297783` | `int[1000]` | pictures |
| raw_picture | map_raw_pictures | `0x297b6b` | `int[1000]` | pictures |
| raw_picture_scale | map_raw_picture_scales | `0x298723` | `int[1000]` | |
| overlay_picture | map_overlay_pictures | `0x298b0b` | `int[1000]` | pictures |
| overlay_factor | map_overlay_factors | `0x298ef3` | `int[1000]` | |
| effect_pictures | map_effect_pictures | `0x2992db` | `int[1000][2]` | pictures |
| effect_modes | map_effect_modes | `0x299aab` | `int[1000][2]` | |
| effect_values | map_effect_values | `0x29a27b` | `int[1000][2]` | |
| model_mode | map_model_modes | `0x29c1bb` | `int[1000]` | |
| model_value | map_model_values | `0x29c5a3` | `int[1000]` | |
| models | map_models | `0x29c98b` | `int[1000][2]` | |
| origin_x | map_origin_x | `0x29d15b` | `int[1000]` | |
| origin_y | map_origin_y | `0x29d543` | `int[1000]` | |
| width | map_widths | `0x29d92b` | `int[1000]` | |
| height | map_heights | `0x29dd13` | `int[1000]` | |
| tile_pictures | map_tile_pictures | `0x29e0fb` | `int[1000][100]` | pictures |
| tile_upper_pictures | map_tile_upper_pictures | `0x2b679b` | `int[1000][100]` | pictures |
| tile_x | map_tile_x | `0x2cee3b` | `int[1000][100]` | |
| tile_y | map_tile_y | `0x2e74db` | `int[1000][100]` | |

### object_kind[1000]

Built by: `boot`.

OBINIT and OBINIT2 object kinds, ids 1 to 510 (111: OBINIT 99, OBINIT2 110, base only): picture, sprite box, the kind it becomes when used, wall and event polygons. Not saved; INIT2 rebuilds it on every boot and load; a slot's current kind is saved in field_object_kinds.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | object_pictures | `0x221056` | `int[1000]` | pictures |
| anchor_x | object_anchor_x | `0x21e55e` | `int[1000]` | |
| anchor_y | object_anchor_y | `0x21e946` | `int[1000]` | |
| width | object_widths | `0x21ed2e` | `int[1000]` | |
| height | object_heights | `0x21f116` | `int[1000]` | |
| animation_a | object_animation_a | `0x21f4fe` | `int[1000]` | |
| animation_b | object_animation_b | `0x21f8e6` | `int[1000]` | |
| animation_c | object_animation_c | `0x21fcce` | `int[1000]` | |
| fade_time | object_fade_times | `0x22049e` | `int[1000]` | |
| next_kind | object_next_kinds | `0x220886` | `int[1000]` | |
| use_sound | object_use_sounds | `0x220c6e` | `int[1000]` | |
| effect_picture | object_effect_pictures | `0x22143e` | `int[1000]` | pictures |
| effect_frames | object_effect_frames | `0x221826` | `int[1000]` | |
| effect_columns | object_effect_columns | `0x221c0e` | `int[1000]` | |
| effect_value | object_effect_values | `0x221ff6` | `int[1000]` | |
| category | object_categories | `0x2223de` | `int[1000]` | `object_category` |
| draw_order_offset | object_draw_order_offsets | `0x2227c6` | `int[1000]` | |
| wall_points | object_wall_point_counts | `0x222bae` | `int[1000]` | |
| wall_x | object_wall_x | `0x222f96` | `int[1000][100]` | |
| wall_y | object_wall_y | `0x23b636` | `int[1000][100]` | |
| event_points | object_event_point_counts | `0x253cd6` | `int[1000]` | |
| event_x | object_event_x | `0x2540be` | `int[1000][100]` | |
| event_y | object_event_y | `0x26c75e` | `int[1000][100]` | |

### object_category[100]

Built by: `boot`.

OBINIT's category list, 1 to 4, written before its first kind: the item and count DUNGEON needs before it marks a category's objects. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| skill | object_category_skills | `0x284dfe` | `int[100]` | `skill` |
| skill_level | object_category_skill_levels | `0x284e62` | `int[100]` | |
| enabled | object_category_enabled | `0x284ec6` | `int[100]` | |

### dig_table[1000]

Built by: `boot`.

DIINIT rows 1 to 87 of five entries (72 base, 2 $1$, 10 $2$, 1 $4$DIINIT); a dig spot names its row in param 0. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| chance | dig_chances | `0x284f2b` | `int[1000][5]` | |
| item | dig_items | `0x2862b3` | `int[1000][5]` | `item` |
| item_count | dig_item_counts | `0x28763b` | `int[1000][5]` | |
| required_skill | dig_required_skills | `0x2889c3` | `int[1000][5]` | `skill` |
| required_skill_level | dig_required_skill_levels | `0x289d4b` | `int[1000][5]` | |

### land_kind[200]

Built by: `boot`.

LAINIT land kinds 1 to 130 (55 written, base only; the footstep sound covers 38), keyed by the kind AGERC's _GetLand reports under the leader. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type | refers to |
|---|---|---|---|---|
| step_sound | land_step_sounds | `0x21db36` | `int[200]` | |
| sprite_set | land_sprite_sets | `0x21dbfe` | `int[200]` | |
| draw_flags | land_draw_flags | `0x21dcc6` | `int[200]` | |
| speed_percent | land_speed_percents | `0x21dd8e` | `int[200]` | |
| drift_x | land_drift_x | `0x21de56` | `int[200]` | |
| drift_y | land_drift_y | `0x21df1e` | `int[200]` | |
| drift_free | land_drift_free | `0x21dfe6` | `int[200]` | |
| special | land_special_flags | `0x21e0ae` | `int[200]` | |
| enemy_blocked | land_enemy_blocked | `0x21e176` | `int[200]` | |
| encounter_rate_column | land_encounter_rate_columns | `0x21e23e` | `int[200]` | |
| damage | land_damage | `0x21e306` | `int[200]` | |
| guard_skill | land_guard_skills | `0x21e3ce` | `int[200]` | `skill` |
| guard_skill_level | land_guard_skill_levels | `0x21e496` | `int[200]` | |

### mob[1000]

Built by: `boot`.

MBINIT and MSINIT people on the maps, keyed by row (a person), each field 100 columns of appearances (MBINIT gives 353 a sprite: 321 base, 5 $1$, 13 $2$, 1 $3$, 13 $4$; MSINIT places 351, in 82 rows of 1 to 162). Not saved; INIT2 rebuilds it on every boot and load; mob_present and mob_dismissed are saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| portraits | mob_portraits | `0x3dfa58` | `int[1000][100]` | pictures |
| pictures | mob_pictures | `0x3f80f8` | `int[1000][100]` | pictures |
| frame_counts | mob_frame_counts | `0x410798` | `int[1000][100]` | |
| offset_x | mob_offset_x | `0x4414d8` | `int[1000][100]` | |
| offset_y | mob_offset_y | `0x459b78` | `int[1000][100]` | |
| facings | mob_facings | `0x472218` | `int[1000][100]` | |
| speech_modes | mob_speech_modes | `0x48a8b8` | `int[1000][100]` | |
| actions | mob_actions | `0x4bb5f8` | `int[1000][100]` | |
| dungeon_marks | mob_dungeon_marks | `0x4d3c98` | `int[1000][100]` | |
| action_values_a | mob_action_values_a | `0x4ec338` | `int[1000][100]` | |
| action_values_b | mob_action_values_b | `0x5049d8` | `int[1000][100]` | |
| required_flags | mob_required_flags | `0x51d078` | `int[1000][500]` | |
| forbidding_flags | mob_forbidding_flags | `0x597198` | `int[1000][500]` | |
| maps | mob_maps | `0x65a698` | `int[1000][100]` | `map` |
| x | mob_x | `0x672d38` | `int[1000][100]` | |
| y | mob_y | `0x68b3d8` | `int[1000][100]` | |
| speech_lines | mob_speech_lines | `GS 0x11995` | `string[1000][200]` | |

### world_area[100]

Built by: `boot`.

AMINIT world map areas 1 to 9 (6 base, 2 $1$, 1 $4$AMINIT), read by ALLMAP. Not saved; INIT2 rebuilds it on every boot and load; world_area_states is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | world_area_pictures | `0x8f9c24` | `int[100]` | pictures |
| map | world_area_maps | `0x8f9c88` | `int[100]` | `map` |
| x | world_area_x | `0x8f9cec` | `int[100]` | |
| y | world_area_y | `0x8f9d50` | `int[100]` | |
| facing | world_area_facings | `0x8f9db4` | `int[100]` | |
| icon_x | world_area_icon_x | `0x8f9e18` | `int[100]` | |
| icon_y | world_area_icon_y | `0x8f9e7c` | `int[100]` | |
| required_flags | world_area_required_flags | `0x8fa070` | `int[100][2]` | |
| forbidding_flags | world_area_forbidding_flags | `0x8fa138` | `int[100][2]` | |
| closing_flags | world_area_closing_flags | `0x8fa200` | `int[100][2]` | |

### floor_object[100]

Built by: `setfloorobj`.

FLINIT object slots of the current place, 1 to 52, by field_current_place: SETFLOOROBJ clears them and walks the FLINIT chain (SETFLOOROBJ@0x0..0x5b). Not saved; FIELD copies the kinds into field_object_kinds.

| field | global | address | type | refers to |
|---|---|---|---|---|
| kind | floor_object_kinds | `0x293e3b` | `int[100]` | `object_kind` |
| type | floor_object_types | `0x293e9f` | `int[100]` | |
| params | floor_object_params | `0x293f03` | `int[100][3]` | |

### maze_object_cell[100]

Built by: `setmaze`.

MZINIT's fixed maze cells of the current place's object slots, by field_current_place (SETMAZE@0x609..0x631). Not saved: SETMAZE walks the chain each time a maze map is built.

| field | global | address | type |
|---|---|---|---|
| x | maze_object_x | `0x2943f3` | `int[100]` |
| y | maze_object_y | `0x294457` | `int[100]` |

### leader_sprite_set[26]

Built by: `changeleader`.

COINIT's field sprites of the leader character_arg_id, by sprite set (land_sprite_sets; 0 off any land). Not saved: CHANGELEADER, FIELD and SETMAPTEX walk the chain.

| field | global | address | type | refers to |
|---|---|---|---|---|
| walk | leader_walk_sprites | `0x1d2445` | `int[26]` | pictures |
| w | leader_sprites_w | `0x1d245f` | `int[26]` | pictures |
| r | leader_sprites_r | `0x1d2479` | `int[26]` | pictures |
| jump | leader_jump_sprites | `0x1d2493` | `int[26]` | pictures |

### encounter_pattern[100]

Built by: `setenc`.

ENINIT's patterns of the group encounter_group_selector, up to 15: weight, the five waves' ESINIT formations, the PAINIT pack. Not saved: SETENC walks the chain for each encounter; FIELD copies the chosen pattern into the battle setup.

| field | global | address | type |
|---|---|---|---|
| weight | encounter_weights | `0x2ffb7c` | `int[100]` |
| formations | encounter_formations | `0x2ffbe0` | `int[100][5]` |
| pack | encounter_packs | `0x2ffdd4` | `int[100]` |

### clerk[50]

Built by: `boot`.

CKINIT's clerks, by 10 x facility + slot (GUILD 1, BROTHEL 2, STUDIO 3, TRADE 4; 7 records, base only): character, BGM, figure, background, voices. SETCLERK copies one into clerk_in_play_*. Not saved; INIT2 rebuilds it on every boot and load; town_companion, which picks the clerk, is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | clerk_characters | `0x8f9a62` | `int[50]` | |
| bgm | clerk_bgms | `0x8f9a94` | `int[50]` | |
| figure | clerk_figures | `0x8f9ac6` | `int[50]` | pictures |
| background | clerk_backgrounds | `0x8f9af8` | `int[50]` | pictures |
| voices | clerk_voices | `0x8f9b2a` | `int[50][5]` | |

### quest[1000]

Built by: `boot`.

QUINIT's guild quests, ids 1..618 (188: 187 base, 1 $2$). CHECKCONTRACT opens and grades them, GUILDREWARD pays them. Not saved; INIT2 rebuilds it on every boot and load; quest_states and quest_progress are saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | quest_names | `GS 0x53539` | `string[1000]` | |
| client | quest_clients | `GS 0x53921` | `string[1000]` | |
| bill_lines | quest_bill_lines | `GS 0x53d09` | `string[1000][8]` | |
| order | quest_sort_keys | `0x8eac0a` | `int[1000]` | |
| place | quest_places | `0x8eaff2` | `int[1000]` | `place` |
| prerequisite | quest_prerequisites | `0x8eb3da` | `int[1000]` | `quest` |
| open_flags | quest_open_flags | `0x8eb7c2` | `int[1000][3]` | |
| closed_flags | quest_closed_flags | `0x8ec37a` | `int[1000][3]` | |
| kind | quest_kinds | `0x8ecf32` | `int[1000]` | |
| target | quest_targets | `0x8ed31a` | `int[1000]` | `unit` |
| count | quest_counts | `0x8ed702` | `int[1000]` | |
| achieve_flags | quest_achieve_flags | `0x8edaea` | `int[1000][3]` | |
| fail_flags | quest_fail_flags | `0x8ee6a2` | `int[1000][3]` | |
| reward_gp | quest_reward_gp | `0x8ef25a` | `int[1000]` | |
| reward_items | quest_reward_items | `0x8ef642` | `int[1000][8]` | `item` |
| report_flag | quest_report_flags | `0x8f1582` | `int[1000]` | |

### arena_match[400]

Built by: `boot`.

ARINIT's arena matches, ids 1..222 (81: 76 base, 5 $2$): the tournament 1..33, duels with people 101..131 and monsters 201..222. Not saved; INIT2 rebuilds it on every boot and load; arena_match_states and the tournament's cells are saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | arena_match_names | `GS 0x52729` | `string[400]` | |
| order | arena_match_sort_keys | `0x8dc271` | `int[400]` | |
| mission_group | arena_match_mission_groups | `0x8dc401` | `int[400]` | |
| parties | arena_match_parties | `0x8dc591` | `int[400][5]` | |
| argues | arena_match_argues | `0x8dcd61` | `int[400][10]` | |
| battlefield | arena_match_battlefields | `0x8ddd01` | `int[400]` | |
| repeatable | arena_match_repeatable | `0x8dde91` | `int[400]` | |
| slot_group | arena_match_slot_groups | `0x8de021` | `int[400]` | |
| weight | arena_match_weights | `0x8de1b1` | `int[400]` | |
| prerequisite | arena_match_prerequisites | `0x8de341` | `int[400]` | |
| level | arena_match_levels | `0x8de4d1` | `int[400]` | |
| required_skill | arena_match_required_skills | `0x8de661` | `int[400]` | `skill` |
| required_skill_level | arena_match_required_skill_levels | `0x8de7f1` | `int[400]` | |
| required_flags | arena_match_required_flags | `0x8de981` | `int[400][2]` | |
| hiding_flags | arena_match_hiding_flags | `0x8deca1` | `int[400][2]` | |
| scenes | arena_match_scenes | `0x8defc1` | `int[400][3]` | |
| seat | arena_match_seats | `0x8df471` | `int[400]` | |
| strength | arena_match_strengths | `0x8df601` | `int[400]` | |
| lent_items | arena_match_lent_items | `0x8df791` | `int[400][16]` | `item` |
| fee | arena_match_fees | `0x8e1091` | `int[400]` | |
| picture | arena_match_pictures | `0x8e1221` | `int[400]` | pictures |

### arena_mission[2800]

Built by: `boot`.

MIINIT's arena missions, by 7 x group + slot, the group an arena_match_mission_groups value (348: 327 base, 21 $2$). CHECKMISSION grades each arena battle. Not saved; INIT2 rebuilds it on every boot and load; arena_mission_states is saved.

| field | global | address | type |
|---|---|---|---|
| name | arena_mission_names | `GS 0x528b9` | `string[2800]` |
| kind | arena_mission_kinds | `0x8e13b1` | `int[2800]` |
| least | arena_mission_least_values | `0x8e1ea1` | `int[2800]` |
| most | arena_mission_most_values | `0x8e2991` | `int[2800]` |
| medal_rewards | arena_mission_medal_rewards | `0x8e3481` | `int[2800][3]` |

### arena_prize[1000]

Built by: `boot`.

PRINIT's arena prizes, ids 1..112 (109: 70 base, 1 $1$, 33 $2$, 1 $3$, 4 $4$), bought with arena_medals at ARENASHOP. Not saved; INIT2 rebuilds it on every boot and load; arena_prizes_bought is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| kind | arena_prize_kinds | `0x8e56e1` | `int[1000]` | |
| item | arena_prize_items | `0x8e5ac9` | `int[1000]` | `item` |
| limit | arena_prize_limits | `0x8e5eb1` | `int[1000]` | |
| medal | arena_prize_medals | `0x8e6299` | `int[1000]` | |
| price | arena_prize_prices | `0x8e6681` | `int[1000]` | |
| level | arena_prize_levels | `0x8e6a69` | `int[1000]` | |
| round | arena_prize_rounds | `0x8e6e51` | `int[1000]` | |
| required_skill | arena_prize_required_skills | `0x8e7239` | `int[1000]` | `skill` |
| required_skill_level | arena_prize_required_skill_levels | `0x8e7621` | `int[1000]` | |
| required_flags | arena_prize_required_flags | `0x8e7a09` | `int[1000][2]` | |
| hiding_flags | arena_prize_hiding_flags | `0x8e81d9` | `int[1000][2]` | |

### studio_ware[1000]

Built by: `setsale`.

SHINIT's wares of the studio shop in play (studio_shop_in_play, shops 1 and 2), by slot: shop 1 92 wares (base 86, $1$ 6), shop 2 28 (base 22, $1$ 4, $3$ 1, $4$ 1). Not saved: SETSALE rebuilds them on each studio visit; studio_ware_sold is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| item | studio_ware_items | `0x8f196c` | `int[1000]` | `item` |
| stock | studio_ware_stocks | `0x8f1d54` | `int[1000]` | |
| restock_days | studio_ware_restock_days | `0x8f213c` | `int[1000]` | |
| restock_chance | studio_ware_restock_chances | `0x8f2524` | `int[1000]` | |
| companions | studio_ware_companions | `0x8f290c` | `int[1000][2]` | |
| required_skills | studio_ware_required_skills | `0x8f30dc` | `int[1000][2]` | `skill` |
| required_skill_levels | studio_ware_required_skill_levels | `0x8f38ac` | `int[1000][2]` | |
| required_flags | studio_ware_required_flags | `0x8f407c` | `int[1000][6]` | |
| barring_flags | studio_ware_barring_flags | `0x8f57ec` | `int[1000][6]` | |
| purchase_flag | studio_ware_purchase_flags | `0x8f6f5c` | `int[1000]` | |

### gem[1000]

Built by: `boot`.

GMINIT's 魔王石, ids 1..133 (100 base, 5 $1$, 26 $2$, 2 $4$), each found once in a map. Not saved; INIT2 rebuilds it on every boot and load; gem_found and gem_seen are saved and shared.

| field | global | address | type |
|---|---|---|---|
| place | gem_places | `GS 0x5119b` | `string[1000]` |
| hint_lines | gem_hint_lines | `GS 0x51583` | `string[1000][4]` |
| order | gem_sort_keys | `0x8db111` | `int[1000]` |
| kind | gem_kinds | `0x8db4f9` | `int[1000]` |
| marks | gem_marks | `0x8db8e1` | `int[1000]` |

### trade_fact[1000]

Built by: `boot`.

FCINIT's trade facts, ids 3..708 (82: 55 base, 4 $1$, 21 $2$, 2 $4$), bought with 魔王石: bonuses CALCFACT applies and items. Not saved; INIT2 rebuilds it on every boot and load; trade_fact_states is saved and shared.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | trade_fact_names | `GS 0x55c49` | `string[1000]` | |
| order | trade_fact_sort_keys | `0x8f7345` | `int[1000]` | |
| cost | trade_fact_costs | `0x8f772d` | `int[1000]` | |
| prerequisite | trade_fact_prerequisites | `0x8f7b15` | `int[1000]` | `trade_fact` |
| kind | trade_fact_kinds | `0x8f7efd` | `int[1000]` | |
| target | trade_fact_targets | `0x8f82e5` | `int[1000]` | |
| amount | trade_fact_amounts | `0x8f86cd` | `int[1000]` | |
| required_flags | trade_fact_required_flags | `0x8f8ab5` | `int[1000][2]` | |
| picture | trade_fact_pictures | `0x8f9285` | `int[1000]` | pictures |

### brothel_girl[400]

Built by: `boot`.

HAINIT's brothel girls, by 100 x (brothel - 1) + entry (11, base only: 1..8 and 101..103). Not saved; INIT2 rebuilds it on every boot and load; brothel_visits is saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | brothel_girl_names | `GS 0x533a9` | `string[400]` | |
| requirements | brothel_girl_requirements | `0x8e89a9` | `int[400][5]` | |
| required_flags | brothel_girl_required_flags | `0x8e9179` | `int[400][3]` | |
| hiding_flags | brothel_girl_hiding_flags | `0x8e9629` | `int[400][3]` | |
| price | brothel_girl_prices | `0x8e9ad9` | `int[400]` | |
| visit_counts | brothel_girl_visit_counts | `0x8e9c69` | `int[400][4]` | |
| scenes | brothel_girl_scenes | `0x8ea2a9` | `int[400][4]` | |
| flag | brothel_girl_flags | `0x8ea8e9` | `int[400]` | |
| picture | brothel_girl_pictures | `0x8eaa79` | `int[400]` | pictures |

### Scope cg_event

Ids 10 to 9569. A data file reaches each table below as `cg_event.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

An event CG, by 10 x event_cg_number + event_cg_variant - 1, the key event_cg_seen_bits uses (SC0010@0x266e3..0x26744): events 1 to 956, variants 1 to 10. EVINIT dispatches on the pair and fills event_cg for it; the walkers clear it first.

| name | table |
|---|---|
| cg | event_cg |

### Scope party_formation

Ids 101 to 1724. A data file reaches each table below as `party_formation.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

An enemy formation, by party_formation_in_play (ESINIT's 398 ids: base 101..1503, $1$ 701..1604, $2$ 711..1704, $3$ 801, $4$ 811..1724). SETPARTY clears party_slot and walks the ESINIT chain for the formation, the first layer that has it winning (SETPARTY@0x0..0x8a); no id has two.

| name | table |
|---|---|
| slot | party_slot |

### Scope pack

Ids 1 to 999. A data file reaches each table below as `pack.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A battle pack, by pack_in_play (PAINIT's 55 ids: base 1..47 with gaps and 999, $1$ 43, $2$ 48..57, $4$ 58). SETPACK clears pack_entry and runs every layer of the PAINIT chain for the pack (SETPACK@0x0..0x7d); no id has two branches.

| name | table |
|---|---|
| entry | pack_entry |

### Scope guest_sortie

Ids 1 to 5. A data file reaches each table below as `guest_sortie.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A guest sortie, by guest_sortie_in_play (FSINIT's 1..5, base only). SETGUEST clears guest_slot and walks the FSINIT chain for the sortie (SETGUEST@0x0..0x7b).

| name | table |
|---|---|
| guest | guest_slot |

### Scope fixed_battle

Ids 1 to 257. A data file reaches each table below as `fixed_battle.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A fixed battle, by fixed_battle_id. BTL clears the battle's cells and walks every DUINIT slot (BTL@0x53d..0x586); one branch of one layer writes them (base 1..104, $1$ 201..210, $2$ 221..238, $3$ 241, $4$ 251..257).

| name | table |
|---|---|
| row | battle_row |

### Scope battle_effect

Ids 1 to 515. A data file reaches each table below as `battle_effect.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

One effect of a battle animation, by battle_effect_in_play. SETEFFECT clears the part cells and walks BTANINIT until the part's picture is set (SETEFFECT@0x0..0x116).

| name | table |
|---|---|
| part | battle_effect_part |

### Scope floor

Ids 1 to 182. A data file reaches each table below as `floor.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A place, by field_current_place (FLINIT's 122 base, 2 $1$, 23 $2$, 2 $4$ branches). SETFLOOROBJ walks the FLINIT chain for the place on every entry (SETFLOOROBJ@0x1b..0x5b); one branch writes its slots.

| name | table |
|---|---|
| object | floor_object |

### Scope maze

Ids 40 to 125. A data file reaches each table below as `maze.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A maze place, by field_current_place (MZINIT's 19 base and 14 $2$ branches). SETMAZE walks the MZINIT chain when it builds a maze map (SETMAZE@0x1f0..0x235).

| name | table |
|---|---|
| object_cell | maze_object_cell |

### Scope field_leader

Ids 1 to 20. A data file reaches each table below as `field_leader.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A leader, by character_arg_id (COINIT's 1 and 20, $1$COINIT's 7). CHANGELEADER walks the COINIT chain (CHANGELEADER@0x1a..0x4c).

| name | table |
|---|---|
| sprite_set | leader_sprite_set |

### Scope encounter

Ids 1 to 632. A data file reaches each table below as `encounter.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

An encounter group, by encounter_group_selector (ENINIT's 137 base, 6 $1$, 10 $2$, 2 $4$ groups). SETENC walks the ENINIT chain until a branch sets the stop flag (SETENC@0xf..0x65).

| name | table |
|---|---|
| pattern | encounter_pattern |

### Scope studio_shop

Ids 1 to 2. A data file reaches each table below as `studio_shop.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A studio shop, by studio_shop_in_play (the clerk slot STUDIO picks by town_companion; SHINIT's shops 1 and 2). STUDIO calls SETSALE each visit, which clears the ware arrays and calls every slot of shinit_chain_script_ids (SETSALE@0x0..0x98); one branch of each layer writes the shop's wares.

| name | table |
|---|---|
| ware | studio_ware |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x4325` | current_scene_id | high | investigation | The scene the scene pass plays: a SCJUMP choose rule sets it (SCJUMP@0x8f..0xc3), FIELD from the marker grid (FIELD@0x51de..0x5209), the map events directly (MPEV312@0x3dc..0x401), SYSTEM4 from scene_queue (SYSTEM4@0x2d9..0x2ff). Saved. |
| `0xc93c` | new_game_party_bits | low | investigation | Bits GAMESTART draws the kind-2 setting (仲間) from (GAMESTART@0x172f). Not decoded further. Saved. |
| `0xc93d` | new_game_switch_bits | low | investigation | Bits GAMESTART draws the kind-3 settings (クローンモード, 周回イベント) from (GAMESTART@0x1740). Not decoded further. Saved. |
| `0xc95f` | new_game_tutorial_setting | med | investigation | The new game's tutorial setting (GAMESTART@0x850, @0xac4); 1 makes TUTORIAL skip every tutorial (TUTORIAL@0x0..0x28). Saved. |
| `0xd60ab` | arena_loadout | med | investigation | The columns of arena_match_lent_items picked: three in cells 0..2, the toggled columns 12..15 in 3..6 (ARENAMATCH@0xc11..0xcb9). Saved. |
| `0x301ed2` | routine_provider_result | high | investigation | RTN's result: cleared at its start (RTN@0x0), set to 1 by a provider that found a target, -1 when a routine's step kind is 0 (RTN@0x317); RTN stops walking at a nonzero value and gives the unit card 1 when it is at most 0 (RTN@0x393..0x3ab). Not saved. |
| `0x3df602` | battle_exchange_state | high | investigation | Bit 0 a line was shown, bit 1 no more lines, bit 2 skip this step (ARGUE@0x13f..0x18d, SETARGUE@0xe, @0x40). Not saved: the battle rebuilds it. |
| `0x7e5f28` | clothes_chosen | high | investigation | SETCLOTH's result: the clothes 1..9 it picks for G[0x185459], 0 for none (SETCLOTH@0x0, @0x71). Not saved. |
| `0x8dc270` | arena_match_choice | med | investigation | The match the arena screens chose, or ARENACAP's next opponent; ARENAMATCH@0xc07 and ARENACAP@0xa5b copy it to arena_match_in_play. Not saved. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x7b15` | scene_queue_count | med | investigation | scene_queue's length; only ever cleared (SETADVFLAG@0x5, BTL, GAMESTART, BROTHELMAIN, SN0000). Saved. |
| `0x7b16` | scene_queue_index | med | investigation | The next entry of scene_queue (SYSTEM4@0x2d9..0x2ff, @0x70c..0x72b). Saved. |
| `0xa8668` | field_mob_count | high | investigation | How many, at most 100 (FIELD@0xa33..0xae8). Saved. |
| `0xd6068` | arena_duel_wins | high | investigation | Arena wins on pages other than the tournament (BTL@0x807); INIT@0x14 clears it; no script reads it. Saved. |
| `0xd6089` | arena_tournament_seat_wins | med | investigation | The rounds each tournament seat has won (ARENACAP@0xc63..0xfea). Saved. |
| `0xd60a9` | arena_tournament_round | high | investigation | The tournament round reached; BTL adds 1 on a page 1 win (BTL@0x7e4); arena_prize_rounds compares with it. Saved. |
| `0xd6244` | brothel_visits | high | investigation | By girl: visits (BROTHELMAIN@0xe33..0xe41). Saved. |
| `0xd775f` | quest_progress | high | investigation | By quest: the progress; BTLMAIN adds kind 1 defeats (BTLMAIN@0x3476..0x34df, @0x35d4..0x3634), CHECKCONTRACT sets kinds 2 and 4. Saved. |
| `0xe3743` | town_day_counter | high | investigation | The day; STAY adds 1 (STAY@0x185); SETSALE restocks by the days passed. Saved. |
| `0xe3b2d` | studio_ware_sold | high | investigation | By shop and slot: wares sold and not yet restocked (STUDIOSHOP@0x15f5..0x1612, SETSALE@0x176..0x18c). Saved. |
| `0xe4acd` | studio_shop_last_days | high | investigation | By shop: the day of the last visit, town_day_counter at SETSALE (SETSALE@0x9b..0xb5). Saved. |
| `0xe4c61` | arena_prizes_bought | high | investigation | By prize: times bought (ARENASHOP@0x11be..0x11cc); a prize bought before is listed without its tests. Saved. |
| `0xe5049` | money_gp | high | investigation | GP, clamped to 0..99,999,999 wherever it changes (GUILDREWARD, DELIVERY, ARENAMATCH, BROTHELMAIN, STUDIOSHOP, STUDIOAPPRAISE, GUILDSHOP). Saved. |
| `0xe504a` | arena_medals | high | investigation | The three arena medals, capped at 999 (CHECKMISSION@0x12c..0x14d); ARENASHOP spends them (ARENASHOP@0x1121..0x1152). Saved. |
| `0xe5c0a` | gems_in_hand | high | investigation | 魔王石 in hand: found less spent, clamped to 0..999 (COUNTGEM@0xc0..0xeb); TRADEFACT and TRADESHOP refuse a cost above it; many scenes read it. Saved. |
| `0xe5c0b` | gems_spent | high | investigation | 魔王石 spent: gems_spent_in_scenes plus the costs of bought facts (COUNTGEM@0x6, @0x79..0xb8); GAMECLEAR stores it (@0x1742), GAMESTART loads it (@0xf08). Saved, and kept in the shared profile. |
| `0xe5c0c` | gems_found_count | high | investigation | 魔王石 found (COUNTGEM@0x1..0x59); READY tests it above 4 (READY@0x8a). Saved. |
| `0x1507dd` | card_uses_spent | med | investigation | Uses spent per character and card; CHECKCARD@0xb9 subtracts them, RECOVER@0x1..0x8 clears them all. Saved. |
| `0x16ba3f` | delivered_item_totals | high | investigation | By item: items DELIVERY has delivered for good (DELIVERY@0x123..0x266); COUNTITEM starts delivered_item_counts from it. Saved. |
| `0x16c9df` | gems_spent_in_scenes | high | investigation | 魔王石 that scenes spend (SC0220@0x556c, SC4850@0x69d4 …); INFOGM draws it (INFOGM@0xf34). Saved. |
| `0x16cd03` | quest_ready_count | high | investigation | The quests achieved and not reported (state & 0xf = 5), counted by CHECKCONTRACT; DRAWFRAME@0xfa5 and DUNGEON@0x2908 draw it. Saved. |
| `0x185443` | scjump_priority | high | investigation | The best priority so far in a SCJUMP walk: SETADVFLAG sets 0x7fffffff (SETADVFLAG@0x0), a choose rule fires when it is above the rule's P and writes P (SCJUMP@0x8f..0xc3). Not saved. |
| `0x1a059d` | cg_seen_percent | high | investigation | SETMEMOIR: 100 x cg_seen_count / cg_entry_count. Not saved. |
| `0x1a059e` | cg_seen_count | high | investigation | SETMEMOIR: the gallery's shown differences; ROOM draws it (ROOM@0xdcc..0xdfb). Not saved. |
| `0x1a059f` | cg_entry_count | high | investigation | SETMEMOIR: the gallery's differences with a picture. Not saved. |
| `0x1a05a0` | cg_thumbnail_seen_counts | high | investigation | SETMEMOIR: each thumbnail's shown differences; CGMODE draws a locked tile where it is 0. Not saved. |
| `0x1a0988` | cg_thumbnail_entry_counts | high | investigation | SETMEMOIR: each thumbnail's differences with a picture. Not saved. |
| `0x1a10ba` | replay_seen_percent | high | investigation | SETMEMOIR: 100 x unlocked / all replays. Not saved. |
| `0x1a10bb` | replay_seen_count | high | investigation | SETMEMOIR: the unlocked replays. Not saved. |
| `0x1a10bc` | replay_entry_count | high | investigation | SETMEMOIR: the replays. Not saved. |
| `0x1a131f` | music_unlocked_percent | high | investigation | SETMEMOIR: 100 x unlocked / all tracks. Not saved. |
| `0x1a1320` | music_unlocked_count | high | investigation | SETMEMOIR: the unlocked tracks. Not saved. |
| `0x1a1321` | music_track_count | high | investigation | SETMEMOIR: the tracks with a resource. Not saved. |
| `0x1d2050` | card_uses_left | med | investigation | CHECKCARD: uses left, the level's uses less those spent (CHECKCARD@0xb9..0xf5). Not saved: CHECKCARD rebuilds it. |
| `0x29402f` | floor_object_count | high | investigation | FLINIT chain: one past the place's last object slot; SETMAZE adds six for a maze's exits (SETMAZE@0xe21). Not saved: the chain rebuilds it each time its walker runs. |
| `0x3df601` | battle_exchange_step | high | investigation | ARGUE's step through the exchange, which AGINIT's branches test (ARGUE@0xef, @0x14d). Not saved: the battle rebuilds it. |
| `0x6c2ef7` | battle_unit_skill_counts | med | investigation | Counts per unit and family that REACTSS@0x20..0x36 raises and PREPARESS@0x1f tests. Not saved: the battle rebuilds it. |
| `0x6cf247` | routine_step_use_counts | med | investigation | How many times battle unit u has used step s of its routine: RTN adds one after a provider succeeds (RTN@0x373..0x389) and tests it against routine_step_use_limits (RTN@0x769..0x786). Who clears it is not checked. Not saved. |
| `0x85d93b` | item_count_in_work | high | investigation | How many of item_in_work ADDINV and ADDBRING give: ADDITEM adds it to the held count G[0x11bf3d + item] (ADDITEM@0x14..0x22), and ADDINV makes that many instances through ADDASSET (ADDINV@0x42..0x83). Most callers set 1. Not saved. |
| `0x8fdad7` | delivered_item_counts | high | investigation | By item: delivered_item_totals plus the inventory slots marked for delivery; cell 0 the sum over items with an ITINIT sub-kind, which every kind 2 quest reads. COUNTITEM rebuilds it (COUNTITEM@0x0..0x11c). Not saved. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5405` | scene_queue | med | investigation | Scenes SYSTEM4 would play in turn (SYSTEM4@0x2d9..0x2ff); no script writes it, so the queue is unused. Saved. |
| `0xc93e` | joystick_buttons | high | investigation | The ten joystick buttons' actions: INITCONFIG6 copies one of three maps by pad_layout and stores them (INITCONFIG6@0x0..0x66); SYSTEM4 maps the buttons from them (SYSTEM4@0x1f1..0x21e); CONFIGJOY changes them. Saved, and kept in the shared profile. |
| `0xd154` | field_x | high | investigation | The leader's x in pixels (FIELD@0x220; INIT2@0x894). Saved. |
| `0xd155` | field_destination_x | high | investigation | Arrival x: origin plus offset (ALLMAP@0x566, MAZEACT@0x110). Saved. |
| `0xd156` | field_y | high | investigation | The leader's y in pixels (FIELD@0x225; INIT2@0x89b). Saved. |
| `0xd157` | field_destination_y | high | investigation | Arrival y (ALLMAP@0x57b, MAZEACT@0x129). Saved. |
| `0xd158` | field_facing | med | investigation | The leader's facing, from field_destination_facing on entry (FIELD@0x22a). Saved. |
| `0xd159` | field_destination_facing | med | investigation | Arrival facing (ALLMAP@0x589, MAZEACT@0x13b); INIT2 copies the facing into it on a load (INIT2@0x491). Saved. |
| `0xdb44` | place_visit_states | med | investigation | Per place: FIELD marks the place visited and seeds the minimap on a first visit (FIELD@0x24c..0x296). Saved. |
| `0xdf2c` | place_states | low | investigation | Per place: bit 0 set by FIELD (FIELD@0x2a2); bit 1 tested by CHECKCONTRACT (CHECKCONTRACT@0x33). Saved. |
| `0xe314` | map_states | low | investigation | Per map: bit 0 set by FIELD on entry (FIELD@0x2ae). Saved. |
| `GS 0xe4d6` | speaker_names | high | investigation | CNINIT: a speaker's full name, the table's leader (108 records, speakers 1..973). The ADV name plate shows it when speaker_full_name_option bit 0 is set and the name form is 0 (SC0010@0x27110..0x2713a). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xe8be` | speaker_name_forms | high | investigation | CNINIT: a speaker's name forms 0..5, short names and epithets; the plate shows form G[0x4323] (SC0010@0x2715e). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x1002e` | voice_setting_labels | high | investigation | CVINIT: a setting's name, epithet and the ？？？？ shown before its speaker is met (CONFIG2@0x16af, CONFIGCV@0xc8e). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x10be6` | voice_setting_descriptions | high | investigation | CVINIT: the descriptions of the generic settings 1..3 (CONFIG2@0x1bda). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x4273b` | unit_names | high | investigation | EBINIT: a unit's name (360 units); SETEN@0x18..0x26 into the slot's GS[0x426d7]. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x42b23` | unit_titles | high | investigation | EBINIT: a unit's title (349 units); SETEN@0x2b..0x39 into GS[0x42709], which SETCH replaces by the rank title. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x42f0b` | unit_hire_descriptions | high | investigation | EBINIT: the hire screen's six lines for the nine hireables (EMPLOY@0xb36). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x4467b` | unit_hire_farewells | high | investigation | EBINIT: the line a hired unit leaves with (the nine hireables; STAY@0xc6d, @0xd12). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x44a63` | rank_titles | high | investigation | CCINIT: a rank's title (character 1, 下隷士 … 迎撃王); CALCCC@0x22 skips a rank without one; SETCH@0x3c..0x63 shows the current rank's in place of the unit's title; DRAWSTATUS@0x16e. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x57adc` | map_wall_states | low | investigation | Per map and wall: bit 16 mirrors wall k of the map's geometry (FIELD@0x67b..0x6b5). Saved. |
| `0x701e0` | field_mob_rows | high | investigation | The rows of the mobs on the current map (FIELD@0xab2). Saved. |
| `0x70244` | field_mob_columns | high | investigation | Their columns (FIELD@0xabe). Saved. |
| `0x778b9` | map_symbol_hints | high | investigation | Per symbol slot: the current point of its route, 0 at set-up (FIELD@0xa18), cell 7 of _CalcSymParams, written back each frame (FIELD@0x44b2, @0x4528). Saved. |
| `0x778c3` | map_symbol_flags | high | investigation | Per symbol slot: bit 0 on the field, bit 1 chasing, bits 16 and 20 FIELD's; set to 1 at set-up (FIELD@0xa24), cell 8 of _CalcSymParams, written back each frame (FIELD@0x4534). A map script sets bit 20 and clears bit 0 to keep a slot off (MP703@0xd2a), and set-up then only clears bit 20 (FIELD@0x9a1..0x9bd); bit 16 is set as the slot's mob starts a battle (FIELD@0x32ae). Cleared on entering another map (FIELD@0x5d5). Saved. |
| `0x778cd` | map_symbol_kinds | high | investigation | Per symbol slot: its field_symbol id, from the map's route symbols (FIELD@0x81f) or its mob's (FIELD@0x90b); 0 leaves the slot unset (FIELD@0x9d1). Passed whole to AGERC.DLL's _SetSymScout (FIELD@0x2ee4). Saved. |
| `0x778d7` | map_symbol_routes | high | investigation | Per symbol slot: the hint route it walks, the map's route symbol index, 0 for a mob (FIELD@0x807, @0x8e8). Passed whole to AGERC.DLL's _SetSymHnt (FIELD@0x2ed7). Saved. |
| `0x778e1` | map_symbol_facings | high | investigation | Per symbol slot: its facing, 0 to 7, 0 at set-up (FIELD@0xa0c), cell 11 of _CalcSymParams, written back each frame (FIELD@0x4582); DRAWSNEAK runs when it matches the leader's (FIELD@0x363d). Saved. |
| `0x778eb` | map_symbol_target_x | high | investigation | Per symbol slot: the x it heads for, in field coordinates, cell 12 of _CalcSymParams, written back each frame (FIELD@0x44f2, @0x458e). Saved. |
| `0x778f5` | map_symbol_target_y | high | investigation | Per symbol slot: the y it heads for, cell 13 of _CalcSymParams (FIELD@0x44fe, @0x459a). Saved. |
| `0x778ff` | map_symbol_waits | high | investigation | Per symbol slot: its wait in milliseconds, cell 14 of _CalcSymParams (FIELD@0x450a, @0x45a6). Saved. |
| `0x77909` | map_symbol_mobs | high | investigation | Per symbol slot: the mob it stands for, 0 for a route symbol, which walks its route (FIELD@0x813, @0x8f4); a battle from a slot above 0 marks it (FIELD@0x3292). Passed whole to AGERC.DLL's _SetSymBase (FIELD@0x2ef1). Saved. |
| `0x77913` | map_symbol_start_x | high | investigation | Per symbol slot: its start x in field coordinates, the map's origin plus its route's first point (FIELD@0x83d) or its mob's position (FIELD@0x937); set-up puts the slot's float x there (FIELD@0x9e6). Passed whole to AGERC.DLL's _SetSymStX (FIELD@0x2efe). Saved. |
| `0x7791d` | map_symbol_start_y | high | investigation | Per symbol slot: its start y, as map_symbol_start_x, 20 above a mob's position (FIELD@0x85d, @0x96c, @0x9f9). Passed whole to AGERC.DLL's _SetSymStY (FIELD@0x2f0b). Saved. |
| `0x77928` | mob_present | high | investigation | Bit 0: the appearance is shown; CHECKMOB clears and recomputes it (CHECKMOB@0x0..0x178). Saved. |
| `0x8ffc8` | mob_dismissed | med | investigation | Bit 0 hides the appearance (CHECKMOB@0x14e..0x167; DRAWFIELD@0x12c). Saved. |
| `0xa8669` | maze_layout | high | investigation | The generated maze of the current place (SETMAZE@0x242..0x58c), read back when SETMAZE rebuilds the walls (SETMAZE@0x768..0x922, @0xe58). Saved. |
| `0xa89b3` | maze_exit_open | med | investigation | Bit 0: exit k leads somewhere open (SETMAZE@0x373..0x396; MAZEACT@0x164). Saved. |
| `0xa89b6` | maze_exit_x | high | investigation | Exit k's template column (SETMAZE@0x33a..0x341). Saved. |
| `0xa89b9` | maze_exit_y | high | investigation | Exit k's template row (SETMAZE@0x346..0x34d). Saved. |
| `0xa89c3` | field_minimap_pieces | high | investigation | Per place and minimap piece: bit 0 revealed (DRAWMINIMAP@0x52); seeded from place_minimap_initial_pieces (FIELD@0x26f..0x28f). Saved. |
| `0xa9a2e` | field_object_states | med | investigation | Per place and object slot: bit 0 used, bit 1 wall removed, bit 2 event shape removed, bit 16 present (FIELD@0x72a); bit 17 cleared on entry (FIELD@0x523..0x555). Saved. |
| `0xae84e` | field_object_kinds | high | investigation | Per place and slot: the current kind, FLINIT's (FIELD@0x708..0x71a) or what object_next_kinds made it (MPEV046@0x524..0x536). Saved. |
| `0xb366e` | field_object_offset_x | low | investigation | Per place and slot: added to the slot's x (DRAWFIELD@0x1044, FIELD@0x2bd7); who writes it, not decoded. Saved. |
| `0xb848e` | field_object_offset_y | low | investigation | Per place and slot: added to the slot's y (FIELD@0x2c0d); who writes it, not decoded. Saved. |
| `0xbd2af` | battle_wave_formations | med | investigation | The ESINIT formation of each of the battle's five waves, which BTLMAIN puts into party_formation_in_play in turn while nonzero (BTLMAIN@0x3cf, @0x915..0x921); DUINIT, BTL@0x4b6, or FIELD from an ENINIT pattern (FIELD@0x4a44..0x4a73) fill it. Saved. |
| `0xbd386` | character_stats | high | investigation | The seven stats (unit_base_stats' columns): CALCREVISE's sum of character_stat_bonuses, base, growth (CALCREVISE@0x28a..0x343) and rank bonuses, then the equipment's through CALCARM (@0x754..0x7e3), clamped to 0 and capped by row 1 of G[0x8dc258] (@0x84c..0x8d4); SETCHPARAM@0xd1, DRAWSTATUS; UNITECH@0x1ff adds column 0 to G[0xe504d]. Saved, and recomputed whenever CALCREVISE runs. |
| `0xbd6a6` | character_skill_levels | med | investigation | A character's skill levels, CALCREVISE's sum of unit_skill_levels, G[0x11e715] and rank bonuses; SETCHPARAM@0x175, CALCCLAN, SETSKILLLIST. Saved, and recomputed whenever CALCREVISE runs. |
| `0xd5d46` | character_effective_equipment | med | investigation | CALCREVISE's equipment for a character: character_equipment, or unit_initial_equipment before the first join (CALCREVISE@0xf9..0x135), with a guest's items over it (G[0x6d109d], CALCREVISE@0x13a..0x1c2); column 0 becomes 1000 when empty (CALCREVISE@0x5a4..0x5ff). SETCHPARAM@0x1d puts it in the battle slot. Saved, and recomputed whenever CALCREVISE runs. |
| `0xd5e72` | character_armor_types | low | investigation | The armor's ITINIT type G[0x86d33d + armor] when it has one, else unit_armor_types (CALCREVISE@0x805..0x847); SETCHPARAM@0x82 puts it in the slot's G[0x6d0697]. Saved, and recomputed whenever CALCREVISE runs. |
| `0xd5ed7` | arena_match_states | high | investigation | By match: bit 1 won (BTL@0x7eb..0x815). Saved. |
| `0xd6069` | arena_tournament_seats | high | investigation | The tournament's entrant in each seat, seat 1 the player (ARENACAP@0xd9d..0xdb2). Saved. |
| `0xd7377` | quest_states | high | investigation | By quest: bit 0 open, bit 1 closed by a fail flag, bit 2 achieved, bit 3 reported. CHECKCONTRACT sets bits 0..2, GUILDREWARD bit 3 (GUILDREWARD@0xa07..0xc36). Saved. |
| `0xd7b48` | world_area_states | high | investigation | Per world area: bit 0 shown (sticky), bit 1 open to travel, recomputed (ALLMAP@0x702..0x866). Saved. |
| `0xd7baf` | event_cg_seen_bits | high | investigation | By 10 x event + variant - 1: bit d - 1 set once difference d was shown, loaded from and stored to the shared profile (SC0010@0x266e3..0x26744); SETMEMOIR counts them for the CG gallery (SETMEMOIR@0x0..0x194). Saved, and kept in the shared profile. |
| `0xda2bf` | adv_slot_base_pictures | med | investigation | Each picture slot's standing picture as requested, the face where CSINIT split one (SC0010@0x26357..0x26371); INIT2 redraws the slots from it after a load. Saved. |
| `0xda2d3` | speaker_met_marks | med | investigation | By speaker (G[0x4320], a CNINIT and EBINIT id): set when a line shows the speaker with name form 0 outside the carry-over and replay modes, and stored in the shared profile (SC0010@0x26538..0x265a6). The voice options list a setting once its speaker's mark is set (CONFIG2@0x1119..0x1135, CONFIGCV@0x868..0x884), and INFO reads it (INFO@0x332..0x373). Saved, and kept in the shared profile. |
| `0xda6bb` | scene_seen_flags | high | investigation | Seen scenes: SYSTEM4 sets the scene's cell after a pass unless a run or debug switch is on (SYSTEM4@0x690..0x705), as do the scene library (SC0000@0x1242..0x1255), NOVEL, HMODE (@0x1098) and DEBUGADV; each stores it to the shared profile. The books test it: glossary_line_conditions, profile_line_conditions (INFOVO@0x1028, INFOCH@0xf00). Saved, and kept in the shared profile. |
| `0xde923` | quest_reported_ever | high | investigation | By quest: 1 once reported in any playthrough; GUILDREWARD stores it in the shared profile when G[0x1caa39] is 0, INFO loads and counts it (INFO@0x697..0x6c2), INFOQU lists those quests. Saved, and kept in the shared profile. |
| `0xded0b` | rule_book_unlocked_flags | low | investigation | INFOBA loads it from the shared profile per entry; no script writes it by this address. Not decoded. Saved, and kept in the shared profile. |
| `0xdf0f3` | glossary_read_flags | med | investigation | INFOVO's read mark per entry: INFOVO loads it from the shared profile, sets it to 1 and stores it back. Saved, and kept in the shared profile. |
| `0xdf4db` | profile_read_flags | med | investigation | INFOCH's read mark per profile: INFOCH loads it from the shared profile, sets it to 1 and stores it back. Saved, and kept in the shared profile. |
| `0xe1803` | objective_read_flags | med | investigation | INFOFA's read mark per objective (INFOFA@0xf88, @0x1557). Saved. |
| `0xe1beb` | gem_seen | high | investigation | By stone: 1 once INFOGM has listed it found (INFOGM@0x15e7); 0 draws a new mark (INFOGM@0x10ad); GAMECLEAR stores it (@0x1784). Saved, and kept in the shared profile. |
| `0xe335b` | tutorial_seen_flags | high | investigation | 1 once a tutorial was shown; TUTORIAL skips it then (TUTORIAL@0x7) and sets it at the end (TUTORIAL@0x12be..0x12d1). Saved, and kept in the shared profile. |
| `0xe3745` | objective_states | high | investigation | By objective id. SETFATE, run after every scene pass (SYSTEM4@0x709) and at a new game (GAMESTART@0x19cc), recomputes bit 0 (open) while bits 1 and 2 are clear, and for an open objective sets bit 1 or bit 2 when that bit's flags are all played and none of its blocks is (SETFATE@0x0..0x30f). INFOFA draws a stamp for each (INFOFA@0xfdf, @0x101d); which is success is not decoded. Saved. |
| `0xe4ad1` | arena_mission_states | high | investigation | By group: a bit per mission slot achieved (kinds 2 and up; CHECKMISSION). Saved. |
| `0xe504f` | party_skill_levels | high | investigation | By skill (SKINIT's family): the party's level, which CALCCLAN clears and rebuilds from the joined characters' skill levels G[0xbd6a6 + 1000 x ch + skill], their sum or their best by the skill (CALCCLAN@0x0..0x1df). PAINIT's entries test it (BTLMAIN@0x4a0..0x50f), and so do the clothes (SETCLOTH@0xa3..0xbc), digging's tools (OBJACT@0xf39..0xf4b), the land guards (FIELD@0x38d3..0x38e1), the object categories (DUNGEON@0x1f82..0x1fbd), and the arena's and the studio's conditions (ARENASHOP@0x1041, STUDIOSHOP@0x12f6..0x1338), each a level to reach. Saved; CALCCLAN rebuilds it when the party changes (UNITECH, LAYOFFCH, LEAVECH). |
| `0xe543a` | formation_placements | high | investigation | The character placed on each cell of each formation: FELLOWFORM writes it (FELLOWFORM@0xfcc, @0x1425) and clears a formation's row (FELLOWFORM@0xf50..0xf60); SETSALLY@0x63 and CHECKSALLY@0x12c read it; UNITECH writes a joining character into the cell SETSALLY returns in G[0x903897] (UNITECH@0x2de..0x2fa). Saved. GAMECLEAR stores it in the shared profile (GAMECLEAR@0x10f7) and GAMESTART loads it (GAMESTART@0xc22). |
| `0xe562e` | formation_placement_facings | med | investigation | A value of 0..3 per placed character, likely its facing: FELLOWFORM turns it by one mod 4 (FELLOWFORM@0x1044..0x1059; written @0xfdc, @0x1081, @0x1435; UNITECH@0x2ff..0x30a writes 1), CHECKSALLY copies it to G[0x6b16c9 + cell] (CHECKSALLY@0x1d3), from which BTLMAIN sets the battle unit's G[0x6d0859] turned by G[0xbd2b6] (BTLMAIN@0x7ab..0x7f4). Saved. GAMECLEAR stores it in the shared profile (GAMECLEAR@0x1105) and GAMESTART loads it (GAMESTART@0xc30). |
| `0xe5822` | trade_fact_states | high | investigation | By fact: bit 0 open (CHECKFACT@0xe6..0xed), bit 1 bought (TRADEFACT@0xd32, TRADESHOP@0x107d); GAMECLEAR stores it (@0x17c3), GAMESTART loads it (@0xf78). Saved, and kept in the shared profile. |
| `0xe5c0d` | gem_found | high | investigation | By stone: 1 once found (ADDGEM@0x2e..0x35); map events test it, COUNTGEM counts it, and FIELD, OBJACT and SETMAZE read it for a FLINIT type-6 object, whose param 0 is the stone (FIELD@0x767, OBJACT@0x1099, SETMAZE@0x197); GAMECLEAR stores it (@0x1745) and GAMESTART loads it (@0xf36). Saved, and kept in the shared profile. |
| `0xe63dd` | item_instance_items | med | investigation | The item an instance is (ADDASSET; CALCARM's G[0x6d10a3]). Saved. |
| `0xe8aed` | item_instance_flags | low | investigation | An instance's flags (ADDASSET). Not decoded per bit. Saved. |
| `0xeb1fd` | item_instance_order | low | investigation | An instance's list order (ADDASSET). Saved. |
| `0xf001d` | item_instance_bonus_stats | med | investigation | An instance's rolled bonus row (ADDASSET@0x108..0x157; CALCARM adds it). Saved. |
| `0x10118d` | item_instance_growth | med | investigation | An instance's growth in hundredths, nine columns (CALCARM@0xb3..0xfc). Saved. |
| `0x11982d` | item_instance_quality | med | investigation | An instance's quality; CALCREVISE@0x64f..0x6dd picks the item's skill bracket from it. Saved. |
| `0x11de7d` | character_flags | high | investigation | Bits: 0 in the roster, 1 a full member, 2 carried over or gone under the carry-over option, 3 hired, 4 joined by the story, 16 present, 17 and 18 left (UNITECH@0x1bc..0x2cf, LAYOFFCH@0x2a..0x82, LEAVECH@0x2a..0x66); SETCHLIST lists bit 0. Saved. |
| `0x11dee1` | character_levels | high | investigation | A character's level, 0 until the first join, which takes unit_start_levels (UNITECH@0x5e..0x81); ADDEXP raises it. Saved. |
| `0x11df45` | character_exp | high | investigation | Experience toward the next level, which takes (level² / 2 + 1) × 120 (ADDEXP@0x3f..0x150; capped at 999,999, 0 at the cap). Saved. |
| `0x11dfa9` | character_ranks | high | investigation | The highest rank CALCCC has given (CALCCC@0x106..0x122); SETCH@0x3c shows its title, SETCLOTH@0xe1 tests it. Saved. |
| `0x11e00d` | character_rank_bits | high | investigation | Bit 0 set once a rank is given (CALCCC@0xf6..0x101); CALCREVISE adds the set ranks' bonuses. Saved. |
| `0x11e459` | character_stat_bonuses | med | investigation | Stat points added to a character outside its level (USEITEM, SELCH2), which CALCREVISE@0x2a7 adds; GAMESTART@0xc9c carries it over. Saved. |
| `0x11e715` | character_added_skill_levels | med | investigation | Skill levels a character gains outside its unit (ADDSKILL@0x2f, DELSKILL@0x11, CASTSKILL), which CALCREVISE@0x39d adds; GAMESTART@0xcca carries it over. Saved. |
| `0x136db5` | character_equipment | high | investigation | Weapon, armor and accessory a character has on; a first join copies unit_initial_equipment (UNITECH@0xa3..0xb9); the equipment screens change it; CALCREVISE derives character_effective_equipment from it. Saved. |
| `0x136ee1` | character_clothes | high | investigation | The clothes a character wears, 0 for the unit's own look (EMPLOY@0x784..0x78b from clothes_chosen); SETCH@0x1d, DRAWSTATUS, DRAWFELLOW. Saved. |
| `0x136f45` | character_cards | high | investigation | A character's three cards; a first join copies unit_cards (UNITECH@0x179..0x18f); FELLOWCARD, SETDECK, SETCHPARAM@0x237. Saved. |
| `0x14f711` | logic_conditions | high | investigation | A character's 14 battle logic rows, the condition of each: GAINIT's condition id (names GS[0x115ad + id]); RTN puts it in G[0x3dda74] and runs its routine G[0x3dde5e + id] (RTN@0xa5..0xc8). LOINIT writes rows 0 to 2..4 of 34 characters at their first set-up; SELLOGIC edits it (FELLOWLOGIC@0xe19..0xe52). Saved (below the prefix); GAMECLEAR also stores it into the shared SAVE.DAT profile (GAMECLEAR@0x136e..0x1401) and GAMESTART loads it back (GAMESTART@0xd25..0xd69). |
| `0x14fc89` | logic_actions | high | investigation | A logic row's action (RTN@0xcf, decoded at RTN@0x3b3..0x54a): 0 nothing; negative the first of the unit's six cards G[0x6b6a7b + 6 x unit]; 1..999 a CDINIT card; 1000 and up the item action - 1000. LOINIT writes it with the condition; SELCARD edits it (FELLOWLOGIC@0xdc5..0xe16). Saved (below the prefix); GAMECLEAR also stores it into the shared SAVE.DAT profile (GAMECLEAR@0x136e..0x1401) and GAMESTART loads it back (GAMESTART@0xd25..0xd69). |
| `0x150201` | logic_disabled | high | investigation | A logic row's off switch: RTN skips a row whose cell is nonzero (RTN@0x8c..0x9e); FELLOWLOGIC flips it between 0 and 1 (FELLOWLOGIC@0xe63..0xe80). LOINIT does not write it. Saved (below the prefix); GAMECLEAR also stores it into the shared SAVE.DAT profile (GAMECLEAR@0x136e..0x1401) and GAMESTART loads it back (GAMESTART@0xd25..0xd69). |
| `0x150779` | character_logic_switches | med | investigation | Bit 0, set and cleared by FELLOWLOGIC (@0xc07..0xc0e, @0xc4c), which SETCH@0x340 copies into the battle slot's G[0x6b6409] bit 8; SELACT@0xae2 reads it. Read as the switch between the character's logic rows and the player's commands; not confirmed. GAMESTART@0xd6f carries it over. Saved. |
| `0x168e7d` | character_stay_counts | high | investigation | A hired character's stays so far (UNITECH@0x268 zeroes it, STAY@0x2c9..0x2d7 adds one, LAYOFFCH@0x87 clears). Saved. |
| `0x16b655` | quest_seen | high | investigation | By quest: 1 once listed; GUILDREWARD marks a quest new while it is 0 (GUILDREWARD@0x1379) and sets it on leaving (@0x181d), QUEST for open quests (QUEST@0x1452). Saved. |
| `0x16c9e0` | character_stats_unequipped | med | investigation | character_stats before the equipment's, capped by row 0 of G[0x8dc258] (CALCREVISE@0x515..0x58c); SELCH2@0x7c3 reads it. Saved, and recomputed whenever CALCREVISE runs. |
| `0x16cd04` | scjump_marker_grid | high | investigation | The field's scene markers at 100 x row + column: SETADVFLAG fills -1 for context 4 (SETADVFLAG@0x18..0x26), context-4 rules write a scene (SCJUMP@0x1ac4..0x1b10), FIELD marks and draws the cells of the map's markers (FIELD@0x4c3f, @0x5a5b) and plays the one stepped on (FIELD@0x51de..0x5209); DUNGEON reads it (@0x1fc9). It ends at G[0x1853a3], just below the last saved cell. Saved, but every context-4 walk refills it. |
| `0x1853c5` | sound_channels | med | investigation | 0, 4, 5, 7, copied by SYSTEM4 from its inline array (SYSTEM4@0x1a8); 210 scripts read it. Not saved; SYSTEM4 writes it on every boot and load. |
| `0x1853e5` | scene_graphic_element_numbers | high | investigation | 201000, 201020, 201100 to 201260 by 20, and 203000, from INIT2 (INIT2@0x0..0x37): the graphic element numbers of a scene's layers, which 236 scripts index by the layer G[0x1853df] ($1$SC0290@0x6d3e); SYSTEM4 erases from the first (SYSTEM4@0x38e). Not saved; INIT2 writes it on every boot and load. |
| `0x185458` | outfit_check_result | med | investigation | NKINIT: G[0x7e8639 + 10 x character_arg_id + G[0x7e5f28]] after SETCLOTH (NKINIT@0x58c4..0x58d2); set, the request becomes the other outfit's picture. Not saved. |
| `0x185461` | quad_alphas | high | investigation | 255 x 4 from INIT2's inline array (INIT2@0x78): a quad's vertices' alpha, which 398 scripts' create-polygon takes (SYSTEM4@0x41a). Not saved; INIT2 writes it on every boot and load. |
| `0x185465` | quad_colours | high | investigation | 0xffffff x 4 from INIT2's inline array (INIT2@0x7d): a quad's vertices' colour, with quad_alphas. Not saved; INIT2 writes it on every boot and load. |
| `0x1857c2` | scene_script_ids | high | investigation | SCINIT: the scene's script (SC….BIN, SP….BIN, an append's with its selector in the top byte), 927 scenes; SYSTEM4 calls it (SYSTEM4@0x33b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x187ed2` | scene_offer_contexts | med | investigation | SCINIT: a context 1 to 10, the offering rule's for 467 of 488 rule and scene pairs; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18a5e2` | scene_priorities | high | investigation | SCINIT: 4 to 15 for 523 scenes; context-4 rules keep the scene with the lower one in a marker cell (SCJUMP@0x1ac4..0x1b10); the choose rules carry the same values as constants. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18ccf2` | scene_over_screen_flags | high | investigation | SCINIT: 1 for 294 scenes that play over the screen they start from; FIELD, ALLMAP and the map events copy it into scene_over_screen (FIELD@0x5202, ALLMAP@0xd9c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18f402` | scene_marker_icons | high | investigation | SCINIT: the icon 1 to 14 of a scene's field marker, a 0x39 x 0x49 cut of texture 0xac (FIELD@0x5a5b..0x5ab9, @0x6554); 339 scenes. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x191b12` | scene_marker_overrides | low | investigation | Read by FIELD@0x4fbd to override a marker's value (FIELD@0x4f94..0x4fd2); no script writes it. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x194225` | cg_gallery_events | high | investigation | CGINIT at 250 x tab + 10 x thumbnail + k: an EVINIT event number, 166 events 1 to 956; with cg_gallery_variants one of EVINIT's 473 pairs (SETMEMOIR@0x0..0x194, CGVIEWER@0xcf3). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x196935` | cg_gallery_variants | high | investigation | CGINIT: the variant, 1 to 10, of cg_gallery_events' event (CGVIEWER@0xd11). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a0575` | cg_tab_sheets | high | investigation | The CG gallery's tab sheets, SO041A..F at 0 to 5 (INIT2@0x28c..), $1$ at 20, $2$ at 21, $4$ at 23 ($1$AUTORUN@0x11f, $2$AUTORUN@0x124, $4$AUTORUN@0x110); CGMODE cuts the thumbnails from it (CGMODE@0xc10, @0x137f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a0d72` | replay_entries | high | investigation | SPINIT at 10 x page + slot: a replay script (SP….BIN) or a movie (OP.MPG, ED.MPG); HMODE@0xb09, @0xe7c, @0x114c. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a0f02` | replay_kinds | high | investigation | SPINIT: 1 a movie (HMODE@0x1157), 2 a script run as a scene (HMODE@0x9bc..0x9db, @0xc67). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1092` | replay_page_sheets | high | investigation | The replay pages' sheets, SO042A..E at 0 to 4 and SO042Z at 30 (INIT2), $2$ at 21 and $4$ at 23 ($2$AUTORUN@0x129, $4$AUTORUN@0x115); HMODE@0xab6, @0x183b. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a10bd` | replay_seen_flags | high | investigation | SETMEMOIR: 1 where the catalog has the replay's resource unlocked (SETMEMOIR@0x202..0x224); HMODE@0x99a, @0x18a3. Not saved. |
| `0x1a124d` | music_unlock_resources | high | investigation | MUINIT: the resource whose catalog unlock opens the track (BGM….WAV, BGM….XWM, OP.BIN, ED.BIN; SETMEMOIR@0x283..0x298). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a12b1` | music_bgm_numbers | high | investigation | MUINIT: the BGM MMODE plays, 2 to 51 (MMODE@0x684, @0x770, @0x821, @0x8e0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1315` | music_page_sheet | med | investigation | The music room's sheet, SO043A (INIT2@0x2c8); no script reads it by this address. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1322` | music_unlocked_tracks | high | investigation | SETMEMOIR: slot n, the n-th track with a resource, holds its id when unlocked and 0 when not (SETMEMOIR@0x252..0x2b7). Not saved. |
| `0x1a1387` | bgm_track_positions | med | investigation | SNINIT, by track (an append's at its number + 60): columns 0 and 1 go to op 0x35c, 2, 3 and -1 to op 0x35d before the track restarts (INIT2@0x4ca..0x54b, SC0000@0x132c..0x135d, ROOM@0x107..0x13f; 234 scripts). Column 0 is never written; column 1 is column 2 plus column 3 on all 21 tracks. What the ops do is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1518` | room_guide_character_ids | high | investigation | EUINIT: the guide's character, 14, 19, 51, 2 for guides 1 to 4; its voice setting and mute decide whether ROOM plays a voice (ROOM@0x68b..0x74c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1522` | room_guide_weights | high | investigation | EUINIT: the guide's weight in ROOM's draw (ROOM@0x3f), 50, 50, 30, 50. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a152c` | room_guide_bgm | high | investigation | EUINIT: the BGM the room plays with the guide, 41 or 52 (ROOM@0xfb..0x146; HMODE@0x10b5, MMODE@0xd86). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1536` | room_guide_pictures | high | investigation | EUINIT: the guide's standing picture, drawn through READCS (ROOM@0x786..0x7b3; CGMODE@0xd7a, HMODE@0x11ff). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1540` | room_guide_backgrounds | high | investigation | EUINIT: the background, BG016CA for all four (ROOM@0x771, CGMODE@0xd65, HMODE@0x11ea). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a154a` | room_guide_voices | high | investigation | EUINIT: five voices of the guide (ROOM@0x679, @0x741). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a157d` | objective_sort_keys | high | investigation | FAINIT: what INFOFA sorts objectives by (INFOFA@0xb3f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a1965` | objective_required_flags | high | investigation | FAINIT: up to three conditions v, each played flag v - 1, all 1 for bit 0 of objective_states (SETFATE@0xbe..0xf7); 125 objectives, 10 name two and 3 name three. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a251d` | objective_forbidding_flags | high | investigation | FAINIT's block: conditions any of which keeps bit 0 clear (SETFATE@0x118..0x151); no record writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a30d5` | objective_bit2_required_flags | high | investigation | FAINIT: the flags bit 2 of objective_states requires (SETFATE@0x25b..0x299); every objective names one. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a3c8d` | objective_bit2_forbidding_flags | high | investigation | FAINIT's block: the flags that keep bit 2 clear (SETFATE@0x2ba..0x2f8); no record writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a4845` | objective_bit1_required_flags | high | investigation | FAINIT: the flags bit 1 of objective_states requires (SETFATE@0x184..0x1c2); 15 objectives. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a53fd` | objective_bit1_forbidding_flags | high | investigation | FAINIT's block: the flags that keep bit 1 clear (SETFATE@0x1e3..0x221); no record writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a5fb5` | objective_floors | med | investigation | FAINIT: a floor, 1 to 75, for 89 objectives: DUNGEON sets bit 3 of G[0xa9966 + floor] for an open objective (DUNGEON@0x1627..0x166b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a639e` | glossary_tabs | high | investigation | VIINIT: the entry's tab, 1 or 4 (INFOVO@0xc21, @0xc40; INFO@0x196). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a6786` | glossary_sort_keys | high | investigation | VIINIT: what INFOVO sorts entries by (INFOVO@0xbef). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a6b6e` | glossary_line_conditions | high | investigation | VIINIT: six cells a line, ten lines, each a scene + 1: a line shows when its first cell is 0 or one scene's seen flag is set (INFOVO@0xfa3..0x1036). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1b55ce` | glossary_pictures | high | investigation | VIINIT: the picture, VI001..VI057.AGF. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1b59b7` | profile_sort_keys | high | investigation | CIINIT: what INFOCH sorts profiles by (INFOCH@0xba4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1b5d9f` | profile_unlock_marks | med | investigation | CIINIT: indexes of speaker_met_marks; INFO counts the profile as known when its first cell's mark is set (INFO@0x332..0x3a2). Cells 1 to 4 not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1b7127` | profile_line_conditions | high | investigation | CIINIT: three cells a line, five lines, each a scene + 1: a line shows when its first cell is 0 or one scene's seen flag is set (INFOCH@0xe7b..0xf0e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1babbf` | profile_pictures | high | investigation | CIINIT: the character's standing picture (INFOCH@0xf3b..0xf57). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bafa8` | rule_book_tabs | high | investigation | BIINIT: the entry's tab, 1 for all 39 (INFO@0x136, INFOBA). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bb390` | rule_book_sort_keys | high | investigation | BIINIT: what INFOBA sorts entries by (INFOBA@0xba4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bb778` | rule_book_pictures | high | investigation | BIINIT: the picture, BI000.AGF for all. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bbb60` | tutorial_window_x | high | investigation | TUINIT: the tutorial window's x, 70, 470 or 770 (TUTORIAL@0x29..0xae). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bbf48` | tutorial_window_y | high | investigation | TUINIT: the tutorial window's y, 110 to 640 (TUTORIAL@0x35..0xae). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bc332` | option_item_tabs | high | investigation | OPINIT1 at 100 x page + item: the tab, 1 to 6, of 62 items (CONFIG1@0x1353). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bd2d2` | option_item_sort_codes | high | investigation | OPINIT1: the item's order within its page, 1 to 80 (CONFIG1@0x138f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1be272` | option_item_controls | med | investigation | OPINIT1 at 200 x page + item: the control kind, 1 to 6; kinds 4 and 6 step a value between the minimum and maximum (CONFIG1@0x1086..0x1103). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c01b2` | option_item_gauge_styles | low | investigation | OPINIT1: 1 to 4 for 19 items (CONFIG1@0x2afb, CONFIGCV@0xe5f). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c20f2` | option_item_minimums | high | investigation | OPINIT1 writes none, so 0: a value at or below it does not step down (CONFIG1@0x103b..0x1054). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c4032` | option_item_maximums | high | investigation | OPINIT1: 100, 255, 1000 or 10000: a value at or above it does not step up (CONFIG1@0x10b3..0x10cc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c5f72` | option_item_steps | high | investigation | OPINIT1: 1, 10 or 100: a value moves by it and rounds to it (CONFIG1@0x105c..0x1079, @0x10cd..0x10fc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c7eb2` | option_page_orders | high | investigation | OPINIT2: the order of pages 1 to 13, 10 to 120 (CONFIG1@0x1381). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c7edc` | new_game_option_kinds | high | investigation | GSINIT: 1, 2 or 3; GAMESTART sorts the settings by it (GAMESTART@0x921) and draws kind 1 from new_game_tutorial_setting, kind 2 from a bit of G[0xc93c], kind 3 from a bit of G[0xc93d] (GAMESTART@0x16fd..0x1763). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c7efa` | new_game_option_help_scripts | high | investigation | GSINIT: the help script, GSMES.BIN for all four (GAMESTART@0x18d2..0x1920). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c7f19` | speaker_history_pictures | high | investigation | CNINIT: the face the text history shows for a speaker; HISTORY@0x156d takes column 1 when the name form is 4 or more. 71 speakers write column 0, each record writing it before its name (CNINIT@0x0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c86e9` | unit_sexes | high | investigation | EBINIT: 1 male, 2 female, 3 neither (390 ids); on CNINIT's grid, not EBINIT's. Every scene reads it by the speaker G[0x4320] (SC0010@0x149d) to choose the generic voice setting and the male-voice switch. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Male, 2 Female, 3 Neither. |
| `0x1c8ad1` | unit_voice_characters | high | investigation | EBINIT: the voice character of a unit or speaker, the key of voice_setting_by_character (SC0010@0x14a9..0x14cc); the table's leader, written first by all 390 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c8eb9` | voice_setting_by_character | high | investigation | CVINIT: the voice setting of a voice character (42 characters, settings 4..45; setting 4 writes G[0x1c8eba], CVINIT@0xb9), keyed by voice character, not by setting. SC0010@0x14a9..0x14cc takes it for unit_voice_characters[speaker], else the generic setting by sex. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c92a1` | voice_setting_colors | high | investigation | CVINIT: a voice setting's default name colour, the table's leader (46 records, settings 0..45). INIT2@0x2eb..0x32f copies it into voice_name_colors[setting] where that is negative and stores it in the shared profile; INITCONFIG4@0x3d, CONFIGCV@0x61d. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c968c` | voice_setting_speakers | high | investigation | CVINIT: the speaker whose met flag G[0xda2d3 + speaker] makes the options list a setting (42 settings; CONFIG2@0x1119..0x1135, CONFIGCV@0x868..0x884). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c9a74` | voice_setting_sort_keys | low | investigation | CVINIT: 10..1000 for the 46 settings; no script indexes it (the options' order, by its values). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1c9e5c` | voice_setting_samples | high | investigation | CVINIT: the voice the options play for a setting (45 settings; CONFIG2@0x1064..0x1081, CONFIGCV@0xfd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1ca244` | voice_setting_pictures | high | investigation | CVINIT: two pictures of a setting's row (CONFIG2@0x10f4, CONFIGCV@0xae3). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1d1880` | card_check_bits | med | investigation | CHECKCARD: bit 0 the unit has the granting family, bit 1 the card has uses, bit 2 a heal can be used, bit 4 one of the unit's three cards. Not saved: CHECKCARD rebuilds it. |
| `0x1d243b` | tutorial_page_bits | med | investigation | TUMES sets bit 0 when it handles the page, which stops the walk (TUTORIAL@0x54b); bit 1 is set once a tutorial and looks like the last-page mark (TUTORIAL@0x4ce, @0xc29). Not saved. |
| `0x1d2445` | leader_walk_sprites | med | investigation | COINIT chain CPM###??.AGF by sprite set, on slot 0x67, six frames by eight directions (FIELD@0x385e..0x3881, DRAWWALK@0x1cb). Not saved: the chain rebuilds it each time its walker runs. |
| `0x1d245f` | leader_sprites_w | med | investigation | COINIT chain CPW###??.AGF by sprite set (CHANGELEADER@0x52..0x7c, FIELD@0x493c). Not saved: the chain rebuilds it each time its walker runs. |
| `0x1d2479` | leader_sprites_r | med | investigation | COINIT chain CPR###??.AGF by sprite set, on slot 0x66 (FIELD@0x3849..0x3857). Not saved: the chain rebuilds it each time its walker runs. |
| `0x1d2493` | leader_jump_sprites | med | investigation | COINIT chain CPJ###??.AGF by sprite set (DRAWJUMP@0x19b). Not saved: the chain rebuilds it each time its walker runs. |
| `0x1d24ad` | leader_pictures | med | investigation | A picture per leader: + 1 CPS001AA (INIT2@0x287), + 7 $1$CPS007AA ($1$AUTORUN@0x11a); DRAWSNEAK draws the one of party_leader (DRAWSNEAK@0x23, @0x31). Not saved; INIT2 and $1$AUTORUN write it on every boot and load. |
| `0x1d2518` | field_clash_radius | high | investigation | The radius _CalcSymParams's wall checks use (cell 5), 20 from INIT2 (INIT2@0x82); DRAWWALK and FIELD add 450 to it for the walk's own checks (DRAWWALK@0x3b2, FIELD@0x5814). Not saved; INIT2 sets it on every boot and load. |
| `0x21db36` | land_step_sounds | high | investigation | LAINIT: the footstep sound looped on the land, 0x5478 when 0 (FIELD@0x388f..0x38b1; DRAWWALK). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21dbfe` | land_sprite_sets | high | investigation | LAINIT 1, 2, 4, 5, 8, 9, 14: the column of the leader's sprite arrays (COINIT) on the land (FIELD@0x3823..0x3881, CHANGELEADER@0x52). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21dcc6` | land_draw_flags | low | investigation | LAINIT: bit 0 changes the leader's draw colour (FIELD@0x70a9..0x70cc; DRAWCH@0x1d2); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21dd8e` | land_speed_percents | high | investigation | LAINIT -50..-20: speed times (100 + v) / 100, at least 25 (FIELD@0x390a..0x393b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21de56` | land_drift_x | med | investigation | LAINIT -35 or 35: the leader drifts by v times speed / 1000 a step (FIELD@0x3d4e..0x3d63). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21df1e` | land_drift_y | med | investigation | LAINIT -35 or 35: the same for y (FIELD@0x3d6a..0x3d7f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21dfe6` | land_drift_free | low | investigation | LAINIT 1: when 0, the leader's own motion against the drift stops (FIELD@0x3cf7..0x3d49). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e0ae` | land_special_flags | low | investigation | LAINIT 1 on land 91 (FIELD@0x18ba, @0x1ace); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e176` | land_enemy_blocked | med | investigation | LAINIT 1: passed whole to AGERC's _SetLandEnMvLimit (FIELD@0x2ebd), with a count of 1000 though the arrays lie 200 apart. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e23e` | land_encounter_rate_columns | high | investigation | LAINIT 1..9: the column of EEINIT's chance table G[0x3df5ce] [5][10] (map_encounter_rate_columns when 0), plus G[0xd170], clamped 0..9 (FIELD@0x372a..0x37b1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e306` | land_damage | med | investigation | LAINIT 2..100: taken from G[0xe504d] as the step counter passes multiples of 16, never below 1 (FIELD@0x3022..0x309a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e3ce` | land_guard_skills | high | investigation | LAINIT: a party skill (families 5 and 9..14) that, at land_guard_skill_levels in party_skill_levels, sets field_land_guarded, which cancels the land's damage, slowdown and drift (FIELD@0x38b4..0x38ef; DRAWFRAME@0x273). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e496` | land_guard_skill_levels | high | investigation | LAINIT 1..9: the level of the guard skill party_skill_levels must reach (FIELD@0x38da..0x38e1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e55e` | object_anchor_x | low | investigation | OBINIT 8..128: the sprite's anchor x in its picture (DRAWFIELD@0xffe). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21e946` | object_anchor_y | low | investigation | OBINIT 16..256: the sprite's anchor y (DRAWFIELD@0x100c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21ed2e` | object_widths | med | investigation | OBINIT 16..256: the sprite's width (DRAWFIELD@0xff0, @0x1021, @0x1056). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21f116` | object_heights | med | investigation | OBINIT 16..256: the sprite's height (DRAWFIELD@0x1013, @0x1028; SETMAZE@0xeb9). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21f4fe` | object_animation_a | low | investigation | OBINIT 8..30: an argument of op 0x231 (DRAWFIELD@0xaaf..0xabd); which, not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21f8e6` | object_animation_b | low | investigation | OBINIT 5..20: an argument of op 0x231 (DRAWFIELD@0xab6). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21fcce` | object_animation_c | low | investigation | OBINIT 100: nonzero animates the object; an argument of op 0x231 (DRAWFIELD@0xa93..0xaa8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x22049e` | object_fade_times | med | investigation | OBINIT 200 or 600: the sprite's fade when used (MPEV046@0x613..0x668). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x220886` | object_next_kinds | high | investigation | OBINIT -1..266: the kind an object becomes when used; -1 removes it, setting slot bits 0..2 (MPEV046@0x50f..0x5e0, OBJACT@0x10ca); 1940 reads in 135 scripts. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x220c6e` | object_use_sounds | med | investigation | OBINIT: the sound played when the object is used (MPEV046@0x5f6..0x610). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x221056` | object_pictures | high | investigation | OBINIT MO###A.AGF: set on slot 600 + slot (SETFLOORTEX@0x62..0x9b), drawn by DRAWFIELD (DRAWFIELD@0xfd4); 727 reads. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x22143e` | object_effect_pictures | med | investigation | OBINIT SO027A/C/D.AGF: an effect picture (OBJACT; MAZEACT@0x386). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x221826` | object_effect_frames | low | investigation | OBINIT 15..30 (OBJACT, MAZEACT); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x221c0e` | object_effect_columns | med | investigation | OBINIT 5 or 6: the effect picture's width is divided by it (MAZEACT@0x3a9..0x3be). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x221ff6` | object_effect_values | low | investigation | OBINIT 20 or 50 (OBJACT, MAZEACT); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2223de` | object_categories | med | investigation | OBINIT 1, 2, 4: the object's category in DUNGEON (DUNGEON@0x171c, @0x1f60). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2227c6` | object_draw_order_offsets | med | investigation | OBINIT2 -9999..9999: added to the sprite's sort key (DRAWFIELD@0x28b..0x292, @0x545). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x222bae` | object_wall_point_counts | high | investigation | OBINIT2 5 or 6: the wall polygon's points, copied into the map's walls (FIELD@0x2b7d..0x2c43). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x222f96` | object_wall_x | high | investigation | OBINIT2: wall point x from the slot's position (FIELD@0x2bf0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x23b636` | object_wall_y | high | investigation | OBINIT2: wall point y (FIELD@0x2c26). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x253cd6` | object_event_point_counts | high | investigation | OBINIT2 4 or 6: the event polygon's points, copied into the map's event shapes (FIELD@0x2c6b..0x2d5c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2540be` | object_event_x | high | investigation | OBINIT2: event point x (FIELD@0x2d26). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x26c75e` | object_event_y | high | investigation | OBINIT2: event point y (FIELD@0x2d5c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x284dfe` | object_category_skills | med | investigation | OBINIT's head: the party skill a category needs before DUNGEON marks its objects, family 212 (DUNGEON@0x1f82..0x1fbd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x284e62` | object_category_skill_levels | med | investigation | OBINIT's head: the level of that skill party_skill_levels must reach (DUNGEON@0x1f9c..0x1fb6). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x284ec6` | object_category_enabled | med | investigation | OBINIT's head: 0 never marks the category (DUNGEON@0x1f6c..0x1f81). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x284f2b` | dig_chances | high | investigation | DIINIT percent: an entry gives when a draw below 100 is under it (OBJACT@0xf60..0xf77). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2862b3` | dig_items | high | investigation | DIINIT item id of the entry; 0 skips it (OBJACT@0xf10, @0xf7e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28763b` | dig_item_counts | high | investigation | DIINIT 1 or 2: how many (OBJACT@0xf8e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2889c3` | dig_required_skills | high | investigation | DIINIT: the party skill an entry needs, family 15, 0 for none (OBJACT@0xf22..0xf44). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x289d4b` | dig_required_skill_levels | high | investigation | DIINIT 2..9: the level of that skill party_skill_levels must reach (OBJACT@0xf39..0xf4b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b0d3` | place_kinds | med | investigation | FLINIT2 place kind 1..3; 3 is a generated maze: SETFLOORTEX sets the maze floor only then (SETFLOORTEX@0x0..0x3e) and DUNGEON shows view mode 2 (DUNGEON@0x18d..0x1a2); FIELD reads it on entry (FIELD@0x10b, @0x119, @0x34e). Kinds 1 and 2 not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b19b` | place_delivery_flags | med | investigation | FLINIT2: 1 makes FIELD run DELIVERY on entering the place (FIELD@0x162a..0x1644); 10 places. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x28b263` | place_contract_flags | low | investigation | FLINIT2: 1 for 90 places; CHECKCONTRACT tests it with bit 1 of place_states (CHECKCONTRACT@0x25..0x41). Meaning not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b32b` | place_overview_x | low | investigation | FLINIT2 -47..13: DUNGEON's layout of the labyrinth overview (28 reads, DUNGEON@0x64b..). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b3f3` | place_overview_y | low | investigation | FLINIT2 1..31: DUNGEON's layout of the overview (49 reads, DUNGEON@0x606..). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b4bb` | place_overview_sizes | low | investigation | FLINIT2 3 or 4: DUNGEON's layout of the overview (20 reads, DUNGEON@0x60d..). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b583` | place_links | med | investigation | FLINIT2: up to six places linked to this one in DUNGEON's overview (DUNGEON@0x3036..0x3048); columns 0..2 written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28ba33` | place_required_flags | high | investigation | FLINIT2 flag v (G[0x17bf + v - 1]) that must be 1 for DUNGEON to show the place (DUNGEON@0x1ef1..0x1f22) and for a maze exit to it to open (SETMAZE@0xf3e..0xf6f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28bafb` | place_forbidding_flags | high | investigation | FLINIT2 flag v whose being set hides the place (DUNGEON@0x1f23..0x1f54, SETMAZE@0xf70..0xfa1); flags 7012 and 7016. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28bbc3` | place_maze_exit_places | high | investigation | FLINIT2: the maze place behind exit k, entered on map 0 (MAZEACT@0x30..0xb7); SETMAZE takes the exit back to the previous place as the entrance (SETMAZE@0x58..0xab). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28be1b` | place_maze_exit_maps | high | investigation | FLINIT2: the map behind maze exit k when it names no place, into G[0xd152] (MAZEACT@0xe2..0xf9; SETMAZE@0x78..0x91). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c073` | place_maze_exit_x | high | investigation | FLINIT2: arrival x from the exit map's origin (MAZEACT@0xfe..0x110). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c2cb` | place_maze_exit_y | high | investigation | FLINIT2: arrival y from the exit map's origin (MAZEACT@0x117..0x129). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c523` | place_maze_exit_facings | med | investigation | FLINIT2: arrival facing 2..7, into G[0xd159] (MAZEACT@0x130..0x13b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c77b` | place_pictures | med | investigation | FLINIT2 FT###.AGF: DUNGEON's picture of the place (DUNGEON@0x2f7c, @0x2fde). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c843` | place_maze_floor_pictures | high | investigation | FLINIT2 MU###.AGF: a maze place's floor picture on slot 600, MU000 (0x54b3) when 0 (SETFLOORTEX@0x15..0x3e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c90b` | place_battle_backgrounds | med | investigation | FLINIT2 MPB###.AGF: BTLMAIN's battle background for the place (BTLMAIN@0x39aa, @0x39b8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28c9d3` | place_bgm | high | investigation | FLINIT2: the place's BGM for column G[0xd172] when the map has none (FIELD@0xc63..0xc80; MP### scripts that switch the column, MP211@0x1dc8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28cc2b` | place_enemy_levels | high | investigation | FLINIT2 8..100: SETEN's base enemy level when the map has none (SETEN@0x162). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28ccf3` | place_enemy_level_spreads | high | investigation | FLINIT2 2: SETEN adds a random -v..+v to the enemy level (SETEN@0x16e, @0x1c7..0x1e8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28cdbb` | place_minimap_origin_x | low | investigation | Subtracted from the leader's x before the minimap scale (DRAWFIELD@0x1870; DUNGEON@0x1bf0); no table writes it, so 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28ce83` | place_minimap_origin_y | low | investigation | Subtracted from the leader's y before the minimap scale (DRAWFIELD@0x1897; DUNGEON@0x1c25); ATINIT writes places 50 and 51 only. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28cf4b` | place_minimap_scales | med | investigation | ATINIT percent: column 0 the field minimap's (DRAWFIELD@0x187e..0x18b7), column 1 DUNGEON's (DUNGEON@0x1bfe, @0x1c33). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28d0db` | place_minimap_initial_pieces | med | investigation | ATINIT: minimap pieces revealed on the first visit, copied into field_minimap_pieces (FIELD@0x26f..0x28f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28e07b` | place_minimap_piece_x | low | investigation | Minimap piece k's x at column 2k (DRAWMINIMAP@0xca; DUNGEON@0x344b); no table writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28ffbb` | place_minimap_piece_y | low | investigation | Minimap piece k's y at column 2k (DRAWMINIMAP@0xdc; DUNGEON@0x346b); no table writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x291efb` | place_minimap_pictures | med | investigation | ATINIT MPS###A/B.AGF: column 2k piece k, drawn while its field_minimap_pieces bit 0 is clear (DRAWMINIMAP@0x39..0xe7); column 0 empty means no minimap (DRAWMINIMAP@0xa); column 2k + 1 is DUNGEON's (DUNGEON@0x1a04, @0x3356). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x293e3b` | floor_object_kinds | high | investigation | FLINIT chain: object slot k's kind (OBINIT id) for the current place; FIELD copies it into field_object_kinds (FIELD@0x708..0x71a). Not saved: the chain rebuilds it each time its walker runs. SETFLOOROBJ clears it (SETFLOOROBJ@0x0). |
| `0x293e9f` | floor_object_types | high | investigation | FLINIT chain: slot k's type, OBJACT's case (OBJACT@0x0..0x2b): 1 chest, 2 a SHOWPOP of mode 2, 3 RECOVER, 4 message and key item, 5 dig spot (DIINIT), 6 gate keyed by param 0, 7 symbol enemy. Not saved: the chain rebuilds it each time its walker runs. |
| `0x293f03` | floor_object_params | high | investigation | FLINIT chain: three parameters of slot k; type 1 item and count (OBJACT@0x2d5..0x32e), type 5 the DIINIT row (OBJACT@0xede), type 7 the encounter group in param 1 (FIELD@0x32fc..0x3319). Not saved: the chain rebuilds it each time its walker runs. |
| `0x294030` | maze_width | high | investigation | MZINIT chain: the maze template's width, 29 in every branch (SETMAZE@0x281). Not saved: the chain rebuilds it each time its walker runs. |
| `0x294031` | maze_height | high | investigation | MZINIT chain: the maze template's height, 29 (SETMAZE@0x264). Not saved: the chain rebuilds it each time its walker runs. |
| `0x294032` | maze_template | high | investigation | MZINIT chain: the current place's maze template, rows 1..29 (MZINIT@0x18..0xa4): 2 a cell the generator may open, 3 an open cell, 4 + k exit k (SETMAZE@0x28f..0x39e). Not saved: the chain rebuilds it each time its walker runs. |
| `0x2943f3` | maze_object_x | med | investigation | MZINIT chain: the fixed maze column of FLINIT slot k (SETMAZE@0x625, @0xc7e). Not saved: the chain rebuilds it each time its walker runs. |
| `0x294457` | maze_object_y | med | investigation | MZINIT chain: the fixed maze row of FLINIT slot k (SETMAZE@0x631, @0xc8c). Not saved: the chain rebuilds it each time its walker runs. |
| `0x2944bb` | map_place_ids | high | investigation | MPINIT: the map's place; a move sets G[0xa9965] from it (ALLMAP@0x54c, MAZEACT@0xf2); 1078 reads in 359 scripts. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2948a3` | map_scripts | high | investigation | MPINIT MP###.BIN: the map's builder, run by SETMAPDATA (SETMAPDATA@0x139..0x14e); 0 runs SETMAZE (SETMAPDATA@0x154). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x294c8b` | map_event_scripts | high | investigation | MPINIT MPEV###.BIN: run by FIELD on an event (FIELD@0x29ce..0x29dc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x295073` | map_bgm | high | investigation | MPINIT: the map's BGM for column G[0xd172], into G[0x18544f] (FIELD@0xc3e..0xc5b); place_bgm when 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x295c2b` | map_encounter_groups | high | investigation | MPINIT: the ENINIT group for column G[0xd171], into G[0x2ffb7b] (FIELD@0x32cb, @0x4963). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2963fb` | map_enemy_levels | high | investigation | MPINIT 2..120: SETEN's base enemy level; 0 falls back to place_enemy_levels (SETEN@0x139..0x14e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2967e3` | map_enemy_level_spreads | high | investigation | MPINIT 2: the random spread SETEN adds to the level (SETEN@0x153, @0x1c7..0x1e8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x296bcb` | map_encounter_rate_columns | high | investigation | MPINIT 1..6: the column of EEINIT's chance table G[0x3df5ce] when the land kind names none (FIELD@0x372a..0x374e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x296fb3` | map_overview_modes | low | investigation | MPINIT 1 or 2: DUNGEON's view mode on a map that is not a maze (DUNGEON@0x1aa..0x1b1); meaning not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29739b` | map_labyrinth_flags | low | investigation | MPINIT 1 on 207 maps: into G[0x1d57cb] (SETMAPDATA@0x128..0x12f); OBJACT then gives dug items with 0x10003 rather than 0x10001 (OBJACT@0xf9e..0xfad); RESULT reads it. Otherwise not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x297783` | map_battle_backgrounds | med | investigation | MPINIT MPB###.AGF: BTLMAIN's battle background (BTLMAIN@0x398d, @0x399b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x297b6b` | map_raw_pictures | med | investigation | MPINIT MP#####C.AGF: into G[0x1d57c7] (SETMAPDATA@0xec), loaded as a raw surface into slot 0x70 (SETMAPTEX@0x186..0x194). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x298723` | map_raw_picture_scales | low | investigation | MPINIT 20: into G[0x1d57c9] (SETMAPDATA@0x104), a divisor in DRAWFIELD's geometry (DRAWFIELD@0xcd1..0xcdf); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x298b0b` | map_overlay_pictures | med | investigation | MPINIT SO031A/B/C.AGF: into G[0x1d57c6], set on texture slot 0x74 (SETMAPDATA@0x110, SETMAPTEX@0x1ed..0x1fb). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x298ef3` | map_overlay_factors | low | investigation | MPINIT 100..280: into G[0xd179] (SETMAPDATA@0x11c), a factor in DRAWFIELD (DRAWFIELD@0x1821); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2992db` | map_effect_pictures | med | investigation | MPINIT SO056##.AGF: two effect pictures (SETMAPTEX@0x1b8..0x1ca, FIELD@0x682b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x299aab` | map_effect_modes | low | investigation | MPINIT 1 (FIELD@0x689a, @0x68d9); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29a27b` | map_effect_values | low | investigation | MPINIT 100 (FIELD@0x68c0); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29c1bb` | map_model_modes | low | investigation | MPINIT 1, 3, 4 (SETMAPTEX@0x68b, BTL@0x589); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29c5a3` | map_model_values | low | investigation | MPINIT 50, 100 (SETMAPTEX@0x717, BTL@0x5a3); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29c98b` | map_models | med | investigation | MPINIT .X models, ICE.X to CUBE.X (SETMAPTEX@0x6cc..0x6de, BTL@0x5af, @0x5bf). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29d15b` | map_origin_x | high | investigation | MPINIT: the map's origin x; every map position is added to it (FIELD@0x62f, DRAWFIELD@0xd10, ALLMAP@0x558, MAZEACT@0x109; 1369 reads in 291 scripts). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29d543` | map_origin_y | high | investigation | MPINIT: the map's origin y (FIELD@0x64b, DRAWFIELD@0xd30, ALLMAP@0x56d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29e0fb` | map_tile_pictures | high | investigation | MPINIT MP#####A.AGF: tile k, 1000x1000, set on slot 200 + k (SETMAPTEX@0x21f..0x231) and drawn at the origin plus (map_tile_x, map_tile_y) (DRAWFIELD@0xd45..0xd65). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2b679b` | map_tile_upper_pictures | med | investigation | MPINIT MP#####B.AGF: a second picture for tile k on slot 70000 + k (SETMAPTEX@0x25e..0x270, DRAWFIELD@0xd76..0xd96). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2cee3b` | map_tile_x | high | investigation | MPINIT: tile k's x from the map's origin (DRAWFIELD@0xd05). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2e74db` | map_tile_y | high | investigation | MPINIT: tile k's y from the map's origin (DRAWFIELD@0xd25). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2ffb7c` | encounter_weights | high | investigation | ENINIT chain: pattern k's weight; 0 skips it (FIELD@0x4bb0..0x4bcb); FIELD draws below the sum (FIELD@0x499d..0x4a41). Not saved: the chain rebuilds it each time its walker runs. |
| `0x2ffbe0` | encounter_formations | high | investigation | ENINIT chain: pattern k's five ESINIT formations, one a wave, copied into battle_wave_formations G[0xbd2af]..G[0xbd2b3] (FIELD@0x4a44..0x4a73). Not saved: the chain rebuilds it each time its walker runs. |
| `0x2ffdd4` | encounter_packs | low | investigation | ENINIT chain: pattern k's PAINIT pack, 1..58, copied into battle_pack G[0xbd2b4] (FIELD@0x4a7b..0x4a82); the packs rise with the floors. Not saved: the chain rebuilds it each time its walker runs. |
| `0x2ffe39` | guest_characters | high | investigation | The guest slot's character (1, 5, 7, 9, 20 written); 0 is no guest. SETGUEST checks and equips it (SETGUEST@0x7e..0x12b); CHECKSALLY writes it into the party grid G[0x6b16b0] (CHECKSALLY@0x40..0x86). Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe41` | guest_columns | high | investigation | The guest's column in the party grid, 1..5 (2..4 written); outside 1..5 SETGUEST drops the guest (SETGUEST@0x19a..0x1c4); the grid cell is 5 x (row - 1) + column - 1 (CHECKSALLY@0x4e..0x71). Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe49` | guest_rows | high | investigation | The guest's row in the party grid, 1..5 (3 written), the same test (SETGUEST@0x1c5..0x1ef, CHECKSALLY@0x4e..0x5c). Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe51` | guest_required_flags | high | investigation | A story flag + 1 that must be set for the guest to come, G[0x17bf + v - 1] (SETGUEST@0x136..0x167); FSINIT writes none. Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe59` | guest_barring_flags | high | investigation | A story flag + 1 that must not be set for the guest to come (SETGUEST@0x168..0x199); FSINIT writes none. Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe61` | guest_equipment | high | investigation | The guest's three equipment items: SETGUEST copies each nonzero one into G[0x6d109d + i] for CALCREVISE, which puts it in place of the unit's own (SETGUEST@0xe1..0x111, CALCREVISE@0x13a..0x1c2); FSINIT writes none. Not saved; SETGUEST rebuilds it for each sortie. |
| `0x2ffe7a` | party_slot_units | high | investigation | The formation slot's enemy unit, an EBINIT id (30..985 written): BTLMAIN copies it to G[0x6d1176] (BTLMAIN@0xa4f) and skips a slot with 0 (BTLMAIN@0x957); slot 0's is read at BTLMAIN@0x149 and ARENAMATCH@0x1a1c. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffe8a` | party_slot_areas | med | investigation | The field area the slot's enemy stands in, 1..4; 0 draws one (BTLMAIN@0xb66..0xb91). It indexes the area's width and height G[0x6b17da], G[0x6b17df] and its block of rows. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffe9a` | party_slot_first_columns | high | investigation | The slot's first column, 1-based (1..5); 0 means any of 0..4 (BTLMAIN@0xa86..0xaf1). Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffeaa` | party_slot_last_columns | high | investigation | The slot's last column, 1-based; one not above the first column means the first only (BTLMAIN@0xaa8..0xaf1). Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffeba` | party_slot_first_rows | high | investigation | The slot's first row, 1-based (1..5); 0 means any of 0..4 (BTLMAIN@0xaf6..0xb61). Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffeca` | party_slot_last_rows | high | investigation | The slot's last row, 1-based; one not above the first row means the first only (BTLMAIN@0xb18..0xb61). Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffeda` | party_slot_chances | high | investigation | The slot's chance in percent (3..100 written): random(100) at or above it skips the slot (BTLMAIN@0x9c2..0x9ea). Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffeea` | party_slot_required_flags | high | investigation | A story flag + 1 that must be set: G[0x17bf + v - 1] must be 1, else the slot is skipped (BTLMAIN@0x9eb..0xa1c); 0 is no test. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2ffefa` | party_slot_barring_flags | high | investigation | A story flag + 1 that must not be set, else the slot is skipped (BTLMAIN@0xa1d..0xa4e); 0 is no test. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2fff0a` | party_slot_drop_items | med | investigation | The slot's fixed drop: nonzero goes to G[0x6d07f5 + battle slot], else BTLMAIN draws one from the unit's G[0x7cf3df] list (BTLMAIN@0xe29..0xe95). No script writes it: always 0 after SETPARTY's clear. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2fff1a` | party_slot_links | med | investigation | A 1-based link to another slot of the formation: G[0x6d0827 + battle slot of k] becomes the battle slot of slot v - 1 (BTLMAIN@0x988..0x9b9); what the link does in battle is not decoded. Not saved; SETPARTY rebuilds it for each wave. |
| `0x2fff2b` | pack_entry_cards | high | investigation | The pack entry's card, a CDINIT id (701..982 written; kind G[0x8b5398 + card] 4 for field cards, 5 for weather): it becomes a battle entry's G[0x6b1a43 + e] (BTLMAIN@0x638..0x657); a slot with 0 is skipped (BTLMAIN@0x462..0x470). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x2fff8f` | pack_entry_chances | high | investigation | The entry's chance in percent (100, 80 or 40 written): random(100) at or above it skips the entry (BTLMAIN@0x477..0x49f); 0 is no test. Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x2ffff3` | pack_entry_waits | high | investigation | The entry's wait (10..120 written), copied to G[0x6b1c9b + e] (BTLMAIN@0x6a7..0x6b5), the time until it acts in the turn order (BTLMAIN@0x138a..0x13d4). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x300057` | pack_entry_uses | high | investigation | The entry's uses (4..30 written), copied to G[0x6b1dc7 + e] (BTLMAIN@0x6ba..0x6c8): each action lowers it and at 0 removes the entry (BTLMAIN@0x2249..0x228f). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x3000bb` | pack_entry_skills | high | investigation | A skill (SKINIT id; 201..204 and 217 written) whose party level G[0xe504f + skill] (CALCCLAN's) must lie between pack_entry_min_skill_levels and pack_entry_max_skill_levels (BTLMAIN@0x4a0..0x50f); 0 is no test. The entry's G[0x6b1b6f + e] gets SKINIT's G[0x89d8af + 9 x skill + level - 1] (BTLMAIN@0x668..0x6a2). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x30011f` | pack_entry_min_skill_levels | high | investigation | The lowest party level of the entry's skill (1..9 written); below it the entry is skipped (BTLMAIN@0x4ba..0x4d6). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x300183` | pack_entry_max_skill_levels | high | investigation | The highest party level of the entry's skill (1..9 written); above it the entry is skipped when this is not below the lowest (BTLMAIN@0x4d7..0x50f). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x3001e7` | pack_entry_characters | high | investigation | A character who must take part in the battle (1, 3, 4, 10, 20 written): G[0x6b15db + character], which the party placement sets (BTLMAIN@0x8c3..0x8ca), must be nonzero (BTLMAIN@0x510..0x53f); 0 is no test. Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x30024b` | pack_entry_min_margins | med | investigation | The margin one side must outnumber the other by (1..4 written): the entry is skipped when G[0x6b584c] - G[0x6b584b] is below it (BTLMAIN@0x540..0x56a); that this is the enemies minus the party is inferred; 0 is no test. Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x3002af` | pack_entry_required_flags | high | investigation | A story flag + 1 that must be set, G[0x17bf + v - 1] (BTLMAIN@0x56b..0x59c); 0 is no test; one entry writes it (PAINIT@0x1d3c). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x300313` | pack_entry_barring_flags | high | investigation | A story flag + 1 that must not be set (BTLMAIN@0x59d..0x5ce); 0 is no test; one entry writes it (PAINIT@0x1d3c). Not saved; SETPACK rebuilds it for each pack BTLMAIN loads. |
| `0x300377` | command_combination_result_cards | high | investigation | CMINIT: the card a combination makes, 801..983 (a CDINIT card), each record's first write; SELACT offers it when the cards hold its ingredients (SELACT@0xf06..0xf4d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x30075f` | command_combination_ingredient_cards | high | investigation | CMINIT: the combination's ingredient cards, two per record (columns 0 and 1; sometimes the same card twice), 0 none; each needs its own entry of the five-cell card list G[0x6b15d6] (SELACT@0x122e..0x12fe). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x301ae7` | routine_provider_scripts | high | investigation | The unit routines' providers: + n holds RTN0nn's script id for n = 1 to 18, 51, 61 to 65, 71 to 74 and 81 to 83 (INIT2@0x1ec..0x282); RTN runs the script of a step's provider (RTN@0xc1, @0x321, @0x857). Not saved; INIT2 writes it on every boot and load. |
| `0x301ed4` | routine_step_kinds | high | investigation | RTINIT: the step's provider kind (12 used: 63, 1, 62, 6, 2, 61, 71, 15, 74, 10, 13, 51), read at RTN@0x2f9; 0 ends the routine (RTN@0x309..0x317). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x31a574` | routine_step_chances | high | investigation | RTINIT: the step's chance in percent, 10..100, each step's first write (the table's leader); a roll of 0..99 at or above it skips the step (RTN@0x7e9..0x807). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x332c14` | routine_step_card_slots | high | investigation | RTINIT: the card slot the step plays, 0..3: the card is G[0x6b6a7b + 6 x unit + slot] when the slot is below the unit's usable count (1 with bit 0x20000 of G[0x6b6409 + unit], else 4; RTN@0x5..0x22), else none and the step is skipped (RTN@0x808..0x83f, @0x332). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x34b2b4` | routine_step_first_params | high | investigation | RTINIT: the step's first parameter, to routine_params_in_work[0] (RTN@0x339..0x344): kind 63's percentage, kind 6's stat, kind 62's 50..91, kind 71's 30 or 50, kind 74's person. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x363954` | routine_step_second_params | high | investigation | RTINIT: the step's second parameter, 1 or 2, kind 71's steps only; to routine_params_in_work[1] (RTN@0x349..0x354). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x37bff4` | routine_step_third_params | high | investigation | RTINIT's third step parameter, to routine_params_in_work[2] (RTN@0x359..0x364); no layer writes it and no provider reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x394694` | routine_step_use_limits | high | investigation | RTINIT: how many times a unit may use the step (1..10); the step is skipped once routine_step_use_counts reaches it, 0 no limit (RTN@0x757..0x78d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3acd34` | routine_step_intervals | high | investigation | RTINIT: the step's interval, 2..5: when nonzero the step runs only where (G[0x6d05cf + unit] - its first turn) mod it is 0 (RTN@0x7b6..0x7e8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3c53d4` | routine_step_first_turns | high | investigation | RTINIT: the step's first turn, 1..6: the step is skipped while G[0x6d05cf + unit] is below it (RTN@0x78e..0x7b5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3dda76` | target_logic_sort_keys | high | investigation | GAINIT: the logic's sort key, 10..2440, all distinct; SELLOGIC sorts the 1000 logics by it for its list (SELLOGIC@0xa3d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3dde5e` | target_logic_kinds | high | investigation | GAINIT: the logic's provider kind, 1..83 (20 used): RTN calls the provider routine_provider_scripts[kind] for it (RTN@0xb5..0xc8, @0x857..0x85e). By the logics' names: 1 random enemy, 2 nearest, 3 farthest, 5 an area, 6/7 lowest/highest stat, 11 weak to an element, 14 sex, 16 race, 51 hits at least n, 61 self, 63 own durability at most n %, 74 a person present, 83 outnumbered. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3de246` | target_logic_params | high | investigation | GAINIT: the provider's three parameters, copied to routine_params_in_work before the call (RTN@0x106..0x118): an area, a stat, an element (with 110 in column 1, kind 11 only), a sex, a race, a count, a percentage or a person; column 2 is never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3dedfe` | target_logic_card_classes | high | investigation | GAINIT: the card classes the logic suits, a mask of four bits (1, 8, 13, 14, 15): RTN ANDs it with the bits it derives from the card's CDINIT G[0x8b5780] and G[0x8b6720] and drops the entry on 0 (RTN@0x686..0x739); FELLOWLOGIC@0x16a6 and SELCARD@0x14f3 draw a misfit in red; SELLOGIC leaves a logic with 0 out (SELLOGIC@0xb90) and draws a mark per bit (SELLOGIC@0xfd9). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df1e6` | target_logic_persons | high | investigation | GAINIT: the person a kind-74 logic (ids 201..244) waits for, the same as its first parameter; SELLOGIC lists the logic only when the person is in the party list it builds from G[0x1caa3d] (SELLOGIC@0x9e6..0xa2b, @0xba6..0xbd0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df5ce` | encounter_chances | med | investigation | EEINIT: the chance in % of a random encounter, by a bracket of FIELD's counter local 0x57a and a level 0..9 (FIELD@0x36be..0x37b1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df606` | battle_exchange_face | med | investigation | AGINIT: the speaker's face picture (SETARGUE@0x1d9..0x1ee). Not saved: the battle rebuilds it. |
| `0x3df608` | battle_exchange_box | med | investigation | AGINIT: the text box 1 to 3; 0 ends the exchange (SETARGUE@0x0..0xe). Not saved: the battle rebuilds it. |
| `0x3df60a` | field_symbol_pictures | med | investigation | SYINIT: the symbol's picture (MPEV132@0x915, MP703@0xdb7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df66e` | field_symbol_sights | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutSight (FIELD@0x2e2e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df736` | field_symbol_types | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutType (FIELD@0x2e3b); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df79a` | field_symbol_options | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutOption (FIELD@0x2e48); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df7fe` | field_symbol_track_waits | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutTrackWait (FIELD@0x2e55); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df862` | field_symbol_moves | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutMv (FIELD@0x2e62); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df8c6` | field_symbol_move_types | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutMvType (FIELD@0x2e6f); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df92a` | field_symbol_move_waits | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutMvWait (FIELD@0x2e7c); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3df98e` | field_symbol_wall_through | med | investigation | SYINIT: passed whole to AGERC.DLL's _SetScoutWallThrough (FIELD@0x2e89); what AGERC.DLL makes of it is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3dfa58` | mob_portraits | med | investigation | MBINIT CT###?.AGF of appearance (row, column): DUNGEON's portrait (DUNGEON@0x3655). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x3f80f8` | mob_pictures | high | investigation | MBINIT: the appearance's field sprite; 0 means no mob (CHECKMOB@0x46, SETMAPTEX@0x4cf, DRAWFIELD@0x14c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x410798` | mob_frame_counts | low | investigation | MBINIT 1 or 6 (DRAWFIELD@0xb1e..0xb42); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x4414d8` | mob_offset_x | low | investigation | MBINIT -120..100 (FIELD@0x5263, DUNGEON@0x1310); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x459b78` | mob_offset_y | low | investigation | MBINIT -40..110 (FIELD@0x528e, DUNGEON@0x133b); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x472218` | mob_facings | low | investigation | MBINIT 2..6 (FIELD@0x52a0, DUNGEON@0x134d); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x48a8b8` | mob_speech_modes | low | investigation | MBINIT 1..3, set where mob_speech_lines has a line (FIELD@0x4d0c, @0x5ea5..0x5f91). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x4bb5f8` | mob_actions | low | investigation | MBINIT 1..9: what talking to the mob does (13 reads in FIELD from FIELD@0x4c64; DUNGEON@0x2077); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x4d3c98` | mob_dungeon_marks | low | investigation | MBINIT 1 (DUNGEON@0x1fea); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x4ec338` | mob_action_values_a | low | investigation | MBINIT 454..9003 (FIELD@0x50b8, DUNGEON@0x2003); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x5049d8` | mob_action_values_b | low | investigation | MBINIT 8062, 8063 (FIELD@0x50f2, DUNGEON@0x203d); not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x51d078` | mob_required_flags | high | investigation | MBINIT: up to five flags v per appearance (column x 5 + k), all set for it to appear (CHECKMOB@0x62..0xd4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x597198` | mob_forbidding_flags | high | investigation | MBINIT: up to five flags v per appearance; any set hides it (CHECKMOB@0xd8..0x14a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x65a698` | mob_maps | high | investigation | MSINIT: the map the appearance stands on (FIELD@0xa92, DUNGEON@0x12db). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x672d38` | mob_x | high | investigation | MSINIT: x from the map's origin (FIELD@0x4d2c, DUNGEON@0x12f7, DRAWFIELD@0x11c7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x68b3d8` | mob_y | high | investigation | MSINIT: y from the map's origin (FIELD@0x4d4c, DUNGEON@0x1322, DRAWFIELD@0x2d8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6a3ab8` | ss_fired_levels | med | investigation | The level at which each family fired this exchange, attacker and defender (OPENSS, CHECKSS1..4 clear them). Not saved: the battle rebuilds it. |
| `0x6b16ad` | battle_guest | med | investigation | DUINIT: a guest who joins; CHECKSALLY@0xf..0x20 passes it to SETGUEST. Not saved: the battle rebuilds it. |
| `0x6b17b3` | battle_row_exchanges | med | investigation | DUINIT: the exchange ids ARGUE plays for a row, at two moments (BTLMAIN@0x323, @0x3a7). Not saved: the battle rebuilds it. |
| `0x6b17bd` | battle_row_music | med | investigation | DUINIT: the row's music, copied to G[0x1a1386] (BTLMAIN@0x2ab..0x2cd). Not saved: the battle rebuilds it. |
| `0x6b17c2` | battle_row_backgrounds | med | investigation | DUINIT: the row's background picture (BTLMAIN@0x3970..0x3985). Not saved: the battle rebuilds it. |
| `0x6b17c7` | battle_weather_kind | med | investigation | DUINIT or BTL@0x589: a weather effect (snow, leaves; BTLMAIN@0x3823..0x38f1). Not saved: the battle rebuilds it. |
| `0x6b17c8` | battle_weather_count | med | investigation | DUINIT or BTL: the weather effect's count (BTLMAIN@0x388f, @0x38f1). Not saved: the battle rebuilds it. |
| `0x6b17c9` | battle_weather_pictures | med | investigation | DUINIT or BTL: the weather's two pictures (BTLMAIN@0x385a..0x3868). Not saved: the battle rebuilds it. |
| `0x6b2666` | arena_mission_bits_before | med | investigation | The group's arena_mission_states before the last battle, for SHOWMISSION (BTL@0x94d). Not saved. |
| `0x6b2667` | arena_mission_bits_now | med | investigation | The missions the last battle achieved, for SHOWMISSION. Not saved. |
| `0x6b266e` | battle_animation_effects | high | investigation | BTANINIT2: part p's effect id in column 2p + s, s = 1 when the actor's side G[0x6b643b] is at most 1 (SETEFFECT@0x5c..0xb4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b3dde` | battle_animation_part_starts | med | investigation | BTANINIT2: each part's start time in ms (ANIME@0x229, @0x28c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4996` | battle_effect_pictures | med | investigation | BTANINIT, per part: the part's picture or movie (ANIME@0x78, @0x27e); a set cell stops the walk (SETEFFECT@0xdf). Not saved: the battle rebuilds it. |
| `0x6b499a` | battle_effect_load_modes | med | investigation | BTANINIT, per part: nonzero a picture, 0 a movie (ANIME@0x1bd, @0x260). Not saved: the battle rebuilds it. |
| `0x6b499e` | battle_effect_blend_modes | med | investigation | BTANINIT, per part: a blend mode (ANIME@0x2ba..0x2d6). Not saved: the battle rebuilds it. |
| `0x6b49a2` | battle_effect_widths | med | investigation | BTANINIT, per part: width (ANIME@0x116). Not saved: the battle rebuilds it. |
| `0x6b49a6` | battle_effect_heights | med | investigation | BTANINIT, per part: height (ANIME@0x11d). Not saved: the battle rebuilds it. |
| `0x6b49aa` | battle_effect_scale_x | med | investigation | BTANINIT, per part: horizontal scale (ANIME@0x179). Not saved: the battle rebuilds it. |
| `0x6b49ae` | battle_effect_scale_y | med | investigation | BTANINIT, per part: vertical scale (ANIME@0x193). Not saved: the battle rebuilds it. |
| `0x6b49b2` | battle_effect_columns | med | investigation | BTANINIT, per part: the cell animation's columns (ANIME@0x249). Not saved: the battle rebuilds it. |
| `0x6b49ba` | battle_effect_frames | med | investigation | BTANINIT, per part: the cell animation's frame count (ANIME@0x242). Not saved: the battle rebuilds it. |
| `0x6b49be` | battle_effect_durations | med | investigation | BTANINIT, per part: the cell animation's duration (ANIME@0x23b). Not saved: the battle rebuilds it. |
| `0x6b49c6` | battle_effect_offset_x | med | investigation | BTANINIT, per part: horizontal offset (ANIME@0xe2). Not saved: the battle rebuilds it. |
| `0x6b49ca` | battle_effect_offset_y | med | investigation | BTANINIT, per part: vertical offset (ANIME@0xf5). Not saved: the battle rebuilds it. |
| `0x6b49ce` | battle_effect_sounds | med | investigation | BTANINIT, per part: a sound effect (ANIME@0x359). Not saved: the battle rebuilds it. |
| `0x6b49d2` | battle_effect_sound_delays | med | investigation | BTANINIT, per part: the sound's delay (ANIME@0x38c). Not saved: the battle rebuilds it. |
| `0x6b49e3` | battle_screen_animation_pictures | med | investigation | BFANINIT: the picture (BTLMAIN@0x7969, @0x79be). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4aab` | battle_screen_animation_load_modes | med | investigation | BFANINIT: 1 or 2 a picture, otherwise a movie (BTLMAIN@0x79a9..0x7a4d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4b73` | battle_screen_animation_blend_modes | med | investigation | BFANINIT: a blend mode (BTLMAIN@0x7c44..0x7c59). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4c3b` | battle_screen_animation_widths | med | investigation | BFANINIT: width (BTLMAIN@0x7a11). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4d03` | battle_screen_animation_heights | med | investigation | BFANINIT: height (BTLMAIN@0x7a18). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4dcb` | battle_screen_animation_scale_x | med | investigation | BFANINIT: horizontal scale in %, 100 when 0 (BTLMAIN@0x7bb1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4e93` | battle_screen_animation_scale_y | med | investigation | BFANINIT: vertical scale in %, 100 when 0 (BTLMAIN@0x7bcb). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b4f5b` | battle_screen_animation_columns | med | investigation | BFANINIT: the cell animation's columns (BTLMAIN@0x7c30). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b50eb` | battle_screen_animation_frames | med | investigation | BFANINIT: the cell animation's frame count (BTLMAIN@0x7c29). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b51b3` | battle_screen_animation_durations | med | investigation | BFANINIT: the cell animation's duration in ms (BTLMAIN@0x7c22, @0x7c67). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b527b` | battle_screen_animation_anchors | med | investigation | BFANINIT: 1 placed by the bottom centre, else by the centre (BTLMAIN@0x7ad8..0x7b8d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b5343` | battle_screen_animation_offset_x | med | investigation | BFANINIT: horizontal offset (BTLMAIN@0x7ab2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b540b` | battle_screen_animation_offset_y | med | investigation | BFANINIT: vertical offset (BTLMAIN@0x7ac5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b54d3` | battle_screen_animation_sounds | med | investigation | BFANINIT: a sound effect (BTLMAIN@0x7a52..0x7a91). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b559b` | battle_screen_animation_sound_delays | med | investigation | BFANINIT: the sound's delay (BTLMAIN@0x7a9d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b584d` | ss_side_levels | med | investigation | SETBOOST: each side's skill levels, kind 4 summed and the rest the highest, capped at 9 (SETBOOST@0x0..0x15d). Not saved: the battle rebuilds it. |
| `0x6b6887` | battle_unit_stat_boosts | med | investigation | SETBOOST clears it, SETSSBOOST fills it from the side's levels; DRAWTIPCD@0x1d9 adds it to a card's power. Not saved: the battle rebuilds it. |
| `0x6b6ba7` | battle_unit_skill_levels | med | investigation | Each battle unit's skill levels (SETBOOST@0x9a, REACTSS@0x0, CHECKSS2@0x74). Not saved: the battle rebuilds it. |
| `0x6d1112` | character_retired | med | investigation | SETRETIRE's marks: bit 0 retired, bit 1 too unless G[0xc93d] bit 0 is set (SETRETIRE@0x0..0x80); DRAWSTATUS, STAY, RESULT@0xad3. Not saved; SETRETIRE rebuilds it. |
| `0x6d1177` | unit_append_stamps | med | investigation | EBINIT: n for a record of $n$EBINIT (106 records), 0 for the base. READBOARD@0x6b reads it for units 1..99; $2$SETSSBOOST@0x92 too. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d155f` | unit_sort_keys | high | investigation | EBINIT: the order of the character list (SETCHLIST@0xb9), 10..8160, all 390 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d1947` | unit_bestiary_listed | med | investigation | EBINIT: 1 for the 360 units with stats; INFO@0x3c9 and INFOEN@0xe1d list them with the seen flags G[0xdcdcb + unit] and G[0xdf8c3 + unit]. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d1d2f` | unit_person_ids | high | investigation | EBINIT: the person a joinable unit is (34 units; the unit itself, except units 20 and 59 → 2 and unit 21 → 54). SETSALLY@0x7f..0xb9 keeps two units of one person out of a formation; BTLMAIN@0x8cf, SELLOGIC@0xa0f, RTN010 and RTN074 compare it with G[0x301ecf]. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d28e7` | unit_footprint_columns | med | investigation | EBINIT: the cells a unit covers along the battle grid's inner (5-wide) index, 1, 2, 3 or 5; SETEN@0x3e..0x4c copies it into the slot's G[0x6d0601], which BTLMAIN@0x2bdf..0x2c06 spans from G[0x6d075f]. Equal to unit_footprint_rows for every unit. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d2ccf` | unit_footprint_rows | med | investigation | EBINIT: the cells a unit covers along the battle grid's outer index; SETEN@0x51..0x5f copies it into the slot's G[0x6d0633], which BTLMAIN@0x2bb4..0x2bc9 spans from G[0x6d0791]. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d30b7` | unit_armor_types | low | investigation | EBINIT: a type 1..8 (360 units) SETEN puts in the slot's G[0x6d0697] unless the armor's ITINIT G[0x86d33d] gives one; CALCREVISE@0x840 copies it into the character's G[0xd5e72] (saved), INFOEN@0x15ed draws it as an icon, CALCDAMAGE@0x24f and RTN011@0x6b read the slot's. Its meaning is a reading, not confirmed. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d349f` | unit_battle_bgm | high | investigation | EBINIT: the battle music number of a boss unit (190 units; 27..30 and 59, BGM027.. and BGM059). BTLMAIN@0x168..0x1aa takes the enemy groups' highest into G[0x6b17bd + group] when G[0xbd2bc] is 0 and plays it; a set value also skips the continue offer (BTLMAIN@0x265e). SETTARGET@0x21f, CHECKSS2@0x5a, RTN018@0x66, ARENAMATCH@0x1a3b read it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d3887` | unit_races | high | investigation | EBINIT: AFINIT's race 1..16 (360 units); SETEN@0x64..0x72 into the slot's G[0x6d06c9], DRAWSTATUS@0x1e9, INFOEN@0x162f. Not saved; INIT2 rebuilds it on every boot and load. Names: `race_names`, element 0 naming 0. |
| `0x6d3c6f` | unit_routines | med | investigation | EBINIT: the unit's routine 1..100 (360 units), read by RTN only (RTINIT). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d443f` | unit_position_classes | high | investigation | EBINIT: 1, 2 or 3 for the 34 joinables, ANDed with FOINIT's formation cells (FELLOWFORM@0x1891, SETSALLY@0x1f8..0x238); SETCHLIST's sort mode 3, the list colours (DRAWFELLOW, SELCH, SELCH2) and CHECKMISSION@0x2eb..0x349 read it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d4827` | unit_initial_equipment | high | investigation | EBINIT: weapon, armor and accessory item ids (34 joinables); SETEN@0x94..0xaa into the slot's G[0x6b69e5]; a first join copies them into character_equipment and the bag (UNITECH@0xa3..0xef). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d53df` | unit_basic_cards | high | investigation | EBINIT: the CDINIT card a unit attacks with (326 units, cards 1..155), slot G[0x6b6a7b] column 0 (SETEN@0x417); INFOEN@0x114c draws its name GS[0x505e3 + card]. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d57c7` | unit_cards | high | investigation | EBINIT: three CDINIT cards 101..696 (349 units), slot G[0x6b6a7b] columns 1..3; a first join copies them into character_cards (UNITECH@0x179..0x18f); EMPLOY@0x8fa, INFOEN@0x117c. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6d637f` | unit_skill_levels | high | investigation | EBINIT: a unit's level 1..9 in each skill 2..557 (1,669 cells, 351 units); SETEN copies the row into the slot's G[0x6b6ba7]; CALCREVISE adds it for a character; INFOEN@0x1cd8 draws GS[0x49c6b + 9 skill + level - 1]. Not saved; INIT2 rebuilds it on every boot and load. Column k is record k of `skill`. |
| `0x7ca5bf` | unit_start_levels | high | investigation | EBINIT: the level a unit starts at and its floor (1..120, 360 units); a first join takes it (UNITECH@0x73..0x81); growth counts from it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7ca9a7` | unit_level_caps | high | investigation | EBINIT: 50 (the 34 joinables), 99 or 120; SETEN clamps an enemy's level to it, ADDEXP@0x1..0x25 caps a character's at the lower of it and G[0x8f9a5e]. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7cad8f` | unit_auto_level_divisors | high | investigation | EBINIT: 1 for 263 units; SETEN@0x17a moves an enemy's level toward the leader's (G[0x11dee1 + G[0xe5438]]) by the difference over it, plus the floor's random spread. A unit without one keeps its start level. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7cb55f` | unit_base_stats | med | investigation | EBINIT: the seven stats at the start level (360 units): 0 ＨＰ, 1 物理攻撃, 2 物理防御, 3 魔法攻撃, 4 魔法防御, 5 命中, 6 回避, named from FOINIT's descriptions against its bonus columns ($1$FOINIT@0x5a..0x109) and SETBOOST@0x314..0x335. SETEN into the slot's G[0x6b65cb]; CALCREVISE into the character's stats. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7cd0b7` | unit_stat_growth | high | investigation | EBINIT: hundredths of a stat per level above the start level (296 units); SETEN@0x269..0x2e4, CALCREVISE@0x2a7..0x33c. Not saved; INIT2 rebuilds it on every boot and load. Shown as the value × 0.01. |
| `0x7ceff7` | unit_exp_rewards | high | investigation | EBINIT: the experience a defeated enemy adds to the battle's pool G[0x6b16e3] (BTLMAIN@0x33eb..0x33f9; 326 units), which RESULT@0xba1..0xc69 shares out through ADDEXP. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7cf3df` | unit_drop_items | high | investigation | EBINIT: five held-item slots (236 units); BTLMAIN@0x34e0..0x3634 takes the first slot, from 4 down, that passes its roll and limits into the enemy's G[0x6d07f5 + slot]; a joining character gets each with count chance / 100 (UNITECH@0x104..0x150). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d0767` | unit_drop_chances | high | investigation | EBINIT: the percent chance of each drop slot, 1..300 (BTLMAIN@0x35af..0x35c6: random(100) below it). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d1aef` | unit_drop_required_flags | med | investigation | EBINIT's grid, unwritten: two story flags (+1) a drop slot needs (BTLMAIN@0x351c..0x3571). Always 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d41ff` | unit_drop_excluding_flags | med | investigation | EBINIT's grid, unwritten: a story flag (+1) that refuses a drop slot (BTLMAIN@0x3575..0x35ae). Always 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d596f` | unit_retire_flags | high | investigation | EBINIT: a story flag + 1 for units 5, 7, 10 and 12; SETRETIRE@0x27..0x80 marks the unit retired in G[0x6d1112] once the flag G[0x17bf + value - 1] is 1. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d5d57` | unit_hire_stays | high | investigation | EBINIT: how many stays a hired unit serves, 2..5 (the nine hireables); STAY@0x298..0x2fa lays it off when character_stay_counts reaches it; DRAWSTATUS@0x9da draws it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d613f` | unit_hire_prices | high | investigation | EBINIT: a hireable unit's price, 200..1080; EMPLOY@0x790 reads it, refuses it above the money G[0xe5049] (EMPLOY@0x596) and takes it (EMPLOY@0x6c4..0x6d9). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d690f` | unit_status_pictures | high | investigation | EBINIT: the status screen picture CA###F of the 34 joinables (DRAWSTATUS@0x31). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d6cf7` | unit_portraits | high | investigation | EBINIT: four portraits CA###A..D of the 34 joinables; DRAWFELLOW@0xcf, DRAWSTATUS@0xc7, RESULT@0xf14, SELCH@0xc84 and six more. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d7c97` | unit_card_pictures | high | investigation | EBINIT: card pictures CDC###A.. (360 units); SETEN@0x495 into the slot's G[0x6d09b7]; INFOEN@0x1d5b. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d884f` | unit_battle_pictures | high | investigation | EBINIT: the battle picture CPB###A in column 0 (360 units); SETEN@0x500 into the slot's G[0x6d0953]; FELLOWFORM, SHOWPOP, STAY, INFOEN. Column 1 is never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d901f` | unit_cut_in_pictures | low | investigation | EBINIT: a WTC### picture (360 units); SETEN@0x46c into the slot's G[0x6d0a4d], which BTLMAIN@0x40f3 reads. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7d9407` | unit_voices | high | investigation | EBINIT: a unit's voices by situation (215 units); SETEN@0x53b into the slot's G[0x6d0a7f]; EMPLOY@0xa7 (column 27), @0x5f6 (28), SHOWGROW@0x131 (23), RESULT@0x17a. The columns' situations are not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e0d20` | rank_required_levels | med | investigation | The level a rank needs (CALCCC@0x64..0xb8: the level, or the start level at level 0, must reach it); no table writes it, so no rank needs a level. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e1108` | rank_required_items | high | investigation | CCINIT: the item a rank needs held (G[0x11bf3d + item] nonzero, CALCCC@0xb9..0xf0): character 1's ranks 1..5 need items 1..5, the 階級証 certificates; the table's leader (CCINIT@0x0..0x28). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e18d8` | rank_stat_bonuses | med | investigation | Stats a rank adds, [character][rank × 7 + stat], for each rank whose bit in character_rank_bits is set (CALCREVISE@0x3da..0x45c); no table writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e3818` | rank_skill_bonuses | med | investigation | Up to five skill ids a rank raises by one level, [character][rank × 5 + n] (CALCREVISE@0x49f..0x508); no table writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e5f29` | clothes_sort_keys | high | investigation | CLINIT: [character][clothes] order SETCLOTH tries clothes in (SETCLOTH@0x5..0x60); the table's leader, 33 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7e8639` | clothes_scene_flags | low | investigation | CLINIT: 1 for 23 clothes; NKINIT@0x58c7 and $1$NKINIT@0x641 read it for the worn clothes into G[0x185458] and choose a scene by it. Its purpose is a reading. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7ead49` | clothes_required_skills | high | investigation | CLINIT: the party skill a clothes needs (family 290 for all 23), an index of party_skill_levels (SETCLOTH@0x81..0xbc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7ed459` | clothes_required_skill_levels | high | investigation | CLINIT: the level 1..9 party_skill_levels of that skill must reach (SETCLOTH@0xa3..0xbc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7efb69` | clothes_required_ranks | med | investigation | The rank a clothes needs, which must equal the character's rank (SETCLOTH@0xc4..0xf6); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7f2279` | clothes_required_flags | high | investigation | CLINIT: a story flag + 1 that must be 1 (10 clothes; SETCLOTH@0xf7..0x130). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7f4989` | clothes_excluding_flags | med | investigation | A story flag + 1 that must not be 1 (SETCLOTH@0x131..0x16a); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7f7099` | clothes_status_pictures | high | investigation | CLINIT: the status picture in the clothes (DRAWSTATUS@0xc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x7f97a9` | clothes_portraits | high | investigation | CLINIT: four portraits a clothes, [character][4 clothes + n]; DRAWFELLOW@0xa3, DRAWGROW@0x6e, DRAWSTATUS@0x94, RESULT@0xee1, SELACT@0x13da, SELCH@0xc58, SELCH2@0xcd0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8033e9` | clothes_card_pictures | high | investigation | CLINIT: three card pictures a clothes, over unit_card_pictures (SETCH@0x19a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x80a919` | clothes_battle_pictures | high | investigation | CLINIT: two battle pictures a clothes, column 0 written once (character 8, clothes 1); SETCH@0x251, FELLOWFORM@0x2cf8, SHOWPOP@0x21c, STAY@0x4cd. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x80f739` | clothes_cut_in_pictures | high | investigation | CLINIT: the WTC picture in the clothes, over unit_cut_in_pictures (SETCH@0x130). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x811e49` | clothes_voices | high | investigation | CLINIT: 31 voices a clothes, over unit_voices (SETCH@0x2e4, EMPLOY@0x74, RESULT@0x147, SHOWGROW@0xfe). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x85d93d` | item_sort_keys | high | investigation | ITINIT: list order, the sort key of the item lists (ARENASHOP@0xd3a, INFOIT, SETASSETSORT). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x85e8dd` | item_book_flags | med | investigation | ITINIT: 1 when the item book lists it (INFO@0x430, INFOIT). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x85f87d` | item_classes | high | investigation | ITINIT: class 1 to 4, named by GS[0x5271a + class] (SELITEM@0xba5, DRAWTIP, CASTARM). Not saved; INIT2 rebuilds it on every boot and load. Names: `item_class_names`, element 0 naming 0. |
| `0x86081d` | item_kinds | high | investigation | ITINIT: kind within the class, named by AFINIT's GS[0x525b8 + 32 x class + kind] (USEITEM@0x22, DRAWTIP@0x57a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86275d` | item_icon_frames | med | investigation | ITINIT: which of four frames the icon is drawn on (BTLMAIN@0x80f1..0x8122 and the list drawers). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86469d` | item_wearers | med | investigation | ITINIT: the characters who may wear the item (SETFIT@0xa6, SETUSABLE). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86a45d` | item_required_skill_families | med | investigation | ITINIT: the weapon-mastery skill family (101..120) needed to wear the item (SETFIT@0x143..0x1c5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86b3fd` | item_required_skill_levels | med | investigation | ITINIT: the level of that family needed (SETFIT@0x143..0x1c5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86d33d` | item_elements | med | investigation | ITINIT: element 1 to 8; CALCREVISE@0x815 puts it on the unit (G[0xd5e72 + u], saved), CALCDAMAGE@0x279 on the attack. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x87021d` | item_quality_skill_families | med | investigation | ITINIT: the skill family the item gives, one per quality bracket of the instance (below -25, -25..25, above 25; CALCREVISE@0x64f..0x6dd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8730fd` | item_quality_skill_levels | med | investigation | ITINIT: that skill's level per bracket (CALCREVISE@0x64f..0x6dd); CALCREVISE copies the result into the unit's saved skill levels. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x876f7d` | item_base_stats | high | investigation | ITINIT: the base stat row in the seven-stat order (CALCARM@0x29). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x87dcdd` | item_roll_maxima | med | investigation | ITINIT: the most each stat may roll on a new instance (ADDASSET@0x108..0x157), which keeps the roll in G[0xf001d] (saved). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x884a3d` | item_amounts | med | investigation | ITINIT: an eighth value CALCARM@0x43 returns beside the row (G[0x6d10ad]). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8859dd` | item_growth_caps | med | investigation | ITINIT: growth caps, nine columns (CALCARM@0xb3..0xfc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8924fd` | item_prices | med | investigation | ITINIT: prices, three columns (STUDIOSHOP@0xe40, GUILDSHOP, STUDIOAPPRAISE, DRAWTIP). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8953dd` | item_appraised_ids | med | investigation | ITINIT: for an unappraised item, the item it is once appraised (ADDASSET@0x15f..0x1f6, DRAWTIP@0x106..0x13b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89637d` | item_battle_flag_numbers | med | investigation | ITINIT: an event flag number n; BTLMAIN@0x1b62..0x1b95 sets G[0x17bf + n - 1] (saved) for the defender's item. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89731d` | item_battle_animations | med | investigation | ITINIT: the item's battle animation, a BTANINIT2 id, used in place of the card's (BTLMAIN@0x61d3..0x6221). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8982bd` | item_icons | high | investigation | ITINIT: the icon picture (BTLMAIN@0x8133..0x8185, RESULT@0x984 and the list drawers). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89925f` | skill_append_numbers | med | investigation | SKINIT: the append that defined the family, stamped before the leader; BTLMAIN@0x37ca copies its label from that append's sheet. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x899647` | skill_sort_keys | high | investigation | SKINIT: list order, the sort key (BTLMAIN@0x1bc, INFOSK@0xc07, EMPLOY@0x9d2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x899a2f` | skill_book_flags | low | investigation | SKINIT: 1 for every family, read by INFO@0x5cd and INFOSK@0xc39. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x899e17` | skill_kinds | high | investigation | SKINIT: kind 1 to 5, named by GS[0x5271f + kind] (DRAWTIPSK@0x2e2); SETBOOST@0x7a sums kind 4 across a side. Not saved; INIT2 rebuilds it on every boot and load. Names: `skill_kind_names`, element 0 naming 0. |
| `0x89a1ff` | skill_groups | high | investigation | SKINIT: group 1 to 8, named by AFINIT's GS[0x52658 + group] (DRAWTIPSK@0x2f9, CHECKSS@0xd1). Not saved; INIT2 rebuilds it on every boot and load. Names: `skill_group_names`, element 0 naming 0. |
| `0x89adb7` | skill_miss_cleared_flags | med | investigation | SKINIT: COMMITSS@0x30 clears the family's fired level when the action missed. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89b19f` | skill_per_action_flags | low | investigation | SKINIT: the family is rolled per action (OPENSS@0x142, CHECKSS@0x8a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89b587` | skill_chances | med | investigation | SKINIT: the chance to fire, per level (OPENSS@0xc0, CHECKSS@0x142, DRAWTIPSK). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89d8af` | skill_values | med | investigation | SKINIT: a value per level (SETSSBONUS@0x10c, $2$SETSSFLAG@0x23, BTLMAIN@0x1229). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8a1eff` | skill_stat_rows | med | investigation | SKINIT: a seven-stat row per level, nine levels (SETSSBOOST@0x124, SETSSBONUS), written through local pointers. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b1517` | skill_level_costs | med | investigation | SKINIT: the cost of each level, columns 1..8 (CASTSKILL@0xc7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b383f` | skill_flag_numbers | med | investigation | SKINIT: an event flag number n; CLOSESS@0x145..0x168 sets G[0x17bf + n - 1] (saved) when the skill fires. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b3c27` | skill_animations | high | investigation | SKINIT: the whole-screen animation, a BFANINIT id (BTLMAIN@0x56aa..0x56d2, CLOSESS@0x78, COMMITSS). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b43f7` | skill_priorities | med | investigation | SKINIT: the order in which fired skills are applied, a sort key (COMMITSS@0x126, CLOSESS@0x38). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b47df` | skill_pictures | med | investigation | SKINIT: a picture (SETSSTEX@0x4a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b4bc8` | card_sort_keys | high | investigation | CDINIT: list order, the sort key (SETDECK@0xda, SELCARD@0xa9b, INFOCD@0xbea). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b4fb0` | card_book_flags | med | investigation | CDINIT: listed in the card book, whose known flags are the shared profile's G[0xe0c4b + card] (INFOCD@0xc1c..0xc31). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b5398` | card_kinds | med | investigation | CDINIT: kind 1 to 7, named by AFINIT's GS[0x52698 + kind]; a basic (7) card takes the weapon's animation (BTLMAIN@0x61e7). Not saved; INIT2 rebuilds it on every boot and load. Names: `card_kind_names`, element 0 naming 0. |
| `0x8b5780` | card_groups | high | investigation | CDINIT: effect group 1 to 7, named by GS[0x52678 + group] (DRAWTIPCD@0x534); group 3 heals (CALCDAMAGE@0xaa..0xcd). Not saved; INIT2 rebuilds it on every boot and load. Names: `card_group_names`, element 0 naming 0. |
| `0x8b6338` | card_ranged_flags | high | investigation | CDINIT: 1 for a ranged card, else melee (DRAWTIPCD@0x509..0x524). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x8b6720` | card_target_sides | low | investigation | CDINIT: 1 to 5, which side's field the card targets with the actor's side (SETBOUND@0x49..0x101). Not decoded per value. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b6b08` | card_elements | med | investigation | CDINIT: element 1 to 8 (CALCDAMAGE@0x243 into G[0x6b15aa]; DRAWTIPCD@0xe5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b6ef0` | card_area_widths | med | investigation | CDINIT: the target area's width in cells (SETBOUND@0x31, DRAWTIPCD@0x544..0x680). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b72d8` | card_area_depths | med | investigation | CDINIT: the target area's depth in cells (SETBOUND@0x3d, DRAWTIPCD@0x62b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b76c0` | card_waits | med | investigation | CDINIT: the wait; BTLMAIN@0x167b adds the unit's G[0x6b6567] into G[0x6a3a80], RTN064@0x5 sorts on it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d5350` | card_power_rows | med | investigation | CDINIT: the power row in the seven-stat order (CALCDAMAGE@0x25b..0x26b, DRAWTIPCD@0xfd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d6ea8` | card_heal_amounts | med | investigation | CDINIT: a healing card's amount, dealt as negative damage (CALCDAMAGE@0xbf..0xcd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d7290` | card_skill_families | high | investigation | CDINIT: the skill family (121..162) that grants the card (CHECKCARD@0x3a, DRAWTIPCD@0x4a4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d7678` | card_uses_by_level | med | investigation | CDINIT: the card's uses at each level of that family (CHECKCARD@0x89..0xb4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d9d88` | card_animations | high | investigation | CDINIT: the card's battle animation, a BTANINIT2 id (BTLMAIN@0x6229). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8da170` | card_info_pictures | med | investigation | CDINIT: a picture (INFOCD@0x10cc..0x10e8, BTLMAIN@0x5d88). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8da558` | card_icons | med | investigation | CDINIT: the picture SELACT draws for each card offered (SELACT@0x173a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8da940` | card_select_pictures | low | investigation | CDINIT: a picture (SELACT@0x149f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dad28` | card_battle_pictures | low | investigation | CDINIT: a picture (BTLMAIN@0x410e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8db111` | gem_sort_keys | high | investigation | GMINIT: the sort key, 10..1330 (INFOGM@0xb44). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8db4f9` | gem_kinds | med | investigation | GMINIT: 2 in every record; INFOGM lists and COUNTGEM counts the records above 0 (INFOGM@0xb76, COUNTGEM@0x28); the value is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8db8e1` | gem_marks | med | investigation | GMINIT: 1..5, the number of marks INFOGM draws (INFOGM@0xe0e..0xe53); what they rate is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dbcca` | formation_cells | high | investigation | FOINIT: the 5 x 5 grid, a unit's cell G[0x6d0791 + unit] x 5 + G[0x6d075f + unit] (SETBOOST@0x1f5..0x20a); values 0x101, 0x102, 0x200, 0x201, 0x202. Bits 0x300: a unit may stand there (SETSALLY@0x55, FELLOWFORM@0x1857); 0x100: the cell must be filled for the boost (SETBOOST@0x242..0x27c) and its person available (CHECKFORM@0x32..0x6c); bits 0..1: the boost group 1 or 2 (SETBOOST@0x2a8..0x2f0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dbebe` | formation_boosts | med | investigation | FOINIT: seven stat boosts per group (group 1 at 0..6, group 2 at 7..13), -10..50, written through local pointers (FOINIT@0x69..0x82); SETBOOST adds them to each placed unit's G[0x6b6887 + 7 x unit + s] (SETBOOST@0x2e9..0x335), FELLOWFORM shows them (FELLOWFORM@0x22d2). Column 0 of a group is never written; by the formations' texts 1 physical attack, 2 physical defence, 3 magic attack, 4 magic defence, 5 accuracy, 6 evasion. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dbfd6` | formation_required_items | high | investigation | FOINIT: the item (an ITINIT 秘伝書, 81..96) formations 2..17 need; FELLOWFORM sorts the formations by the item's G[0x85d93d] (FELLOWFORM@0x15e6..0x1611) and lists one only when it needs none or the saved item count G[0x11bf3d + item] is above 0 (FELLOWFORM@0x1651..0x167b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dbfea` | formation_pictures | high | investigation | FOINIT: the formation's picture (FN001.AGF..; an append's carries its layer in the top byte), each record's first write; a formation exists when it is nonzero (FELLOWFORM@0x1643, @0x1f44). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dbffe` | element_affinity | med | investigation | AFINIT: [defender's element][attack element], a percentage added to 100 (CALCDAMAGE@0x6bd..0x6e8, RTN011@0x77). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc0a0` | item_kind_cards | high | investigation | AFINIT: the card an item kind acts with, by class and kind (DRAWTIP@0x534, SELCARD@0x10f1, SELITEM@0xd35, RTN@0x598). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc140` | item_kind_use_flags | med | investigation | AFINIT: bit 0 usable from the menu (SELITEM@0xc51), bit 1 in battle (SELCARD@0xb5a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc258` | battle_stat_limits | high | investigation | INIT2@0xbe, @0xc3: row 0 500 and row 1 999 for each of the seven stats; CALCREVISE@0x515..0x58c and @0x84c..0x8d4 clamp to them. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc266` | clerk_in_play_bgm | high | investigation | SETCLERK's copy of clerk_bgms for the clerk in play. Not saved. |
| `0x8dc267` | clerk_in_play_character | high | investigation | SETCLERK's copy of clerk_characters; the screens make it the voice speaker G[0x185459] (BROTHELMAIN@0x7fe). Not saved. |
| `0x8dc268` | clerk_in_play_figure | high | investigation | SETCLERK's copy of clerk_figures, drawn through G[0x1853bc] (BROTHELFRONT@0x6aa); ARENASHOP sets 0x446 itself (ARENASHOP@0x1200). Not saved. |
| `0x8dc269` | clerk_in_play_background | high | investigation | SETCLERK's copy of clerk_backgrounds (GUILD@0x1b2). Not saved. |
| `0x8dc26a` | clerk_in_play_voices | med | investigation | SETCLERK's copies of clerk_voices: 0 and 1 played by BROTHEL, GUILD, STUDIO and TRADE (on entering and leaving, as GUILD shows; STUDIO@0x3e), 2 after a payment by BROTHELMAIN, GUILDREWARD, GUILDSHOP, STUDIOAPPRAISE, STUDIOSHOP, TRADEFACT and TRADESHOP, 3 by BROTHELFRONT; 4 is never read. Not saved. |
| `0x8dc271` | arena_match_sort_keys | high | investigation | ARINIT: the sort key, 10..330, each record's first write (ARENAMATCH@0xe80, ARENACAP@0xc98). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc401` | arena_match_mission_groups | high | investigation | ARINIT: the MIINIT group of the match's missions, usually its id; 0 for the tournament (CHECKMISSION@0x5, SHOWMISSION@0x0, ARENAMATCH@0x1bb4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc591` | arena_match_parties | high | investigation | ARINIT: the enemy party of each round, 895..993; BTL copies them to G[0xbd2af] (BTL@0x4b6) for SETPARTY (BTLMAIN@0x12c, @0x915). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dcd61` | arena_match_argues | high | investigation | ARINIT: two ARGUE ids a round (column 2k before, 2k + 1 after a win), 10..19; BTL copies them to G[0x6b17b3] (BTL@0x4d4..0x518). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ddd01` | arena_match_battlefields | high | investigation | ARINIT: the battlefield, 11 always; BTL copies it to G[0xbd2b4] (BTL@0x51b), PAINIT's selector (BTLMAIN@0x432). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dde91` | arena_match_repeatable | high | investigation | ARINIT: 1 if a won match stays listed (ARENAMATCH@0x10e8..0x1112); 1 in all 48 duels. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x8de021` | arena_match_slot_groups | high | investigation | ARINIT: the list slot, 1..13; each lists one eligible match of the group chosen by arena_match_weights (ARENAMATCH@0xe93..0xf3f, @0x126b..0x12cc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de1b1` | arena_match_weights | high | investigation | ARINIT: the weight of the match in its slot group, 5..100. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de341` | arena_match_prerequisites | high | investigation | ARINIT: the match of the same page to win first, as 100 x (page - 1) + value (bit 1 of arena_match_states; ARENAMATCH@0x1113). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de4d1` | arena_match_levels | med | investigation | ARINIT: a level character 1's G[0x11dee2] must reach (ARENAMATCH@0x115f); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de661` | arena_match_required_skills | med | investigation | ARINIT: a party skill, an index of party_skill_levels (ARENAMATCH@0x1175); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de7f1` | arena_match_required_skill_levels | med | investigation | ARINIT: the level party_skill_levels must reach; never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8de981` | arena_match_required_flags | high | investigation | ARINIT: story flags all needed (ARENAMATCH@0x11b1..0x1208). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8deca1` | arena_match_hiding_flags | high | investigation | ARINIT: story flags that hide the match (ARENAMATCH@0x120b..0x1262). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8defc1` | arena_match_scenes | high | investigation | ARINIT: scenes before the battle (BTL@0x34..0x6e), after a win and otherwise (BTL@0x965..0x9ba). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8df471` | arena_match_seats | high | investigation | ARINIT: the tournament seat of entrants 3..33, 2..32 (ARENACAP@0xd9d..0xdb2, @0x1006..0x1036). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8df601` | arena_match_strengths | med | investigation | ARINIT: an entrant's strength, 50 or 100; 100 always wins against an NPC rival, else a weighted draw (ARENACAP@0xedb..0xf4c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8df791` | arena_match_lent_items | high | investigation | ARINIT: the equipment lent for the match, columns 0..3 swords, 4..7 armour, 8..11 accessories, 12 and 13 a potion; the player's picks go to arena_loadout and BTL gives them (BTL@0x35f..0x3e6). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e1091` | arena_match_fees | high | investigation | ARINIT: the entry fee in GP, 50..1000 (ARENAMATCH@0xb50..0xc06). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e1221` | arena_match_pictures | high | investigation | ARINIT: the picture (AT001.AGF …; ARENAMATCH@0x1502, ARENACAP@0x1741). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e13b1` | arena_mission_kinds | med | investigation | MIINIT: what CHECKMISSION compares: 0 none, 2 a win, 3 G[0x6b17ad], 4 G[0x6b17ae], 5 G[0x6b17af], 6 G[0x6b17b0], 7 the HP percentage, 8..13 counts of the party's units, 14 G[0x6b17b2], 15 G[0x6b17b1] (CHECKMISSION@0x0..0x3ed). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e1ea1` | arena_mission_least_values | high | investigation | MIINIT: the least value; only group 222 slot 2 (50). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e2991` | arena_mission_most_values | high | investigation | MIINIT: the most value, 2..600 (222 records). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e3481` | arena_mission_medal_rewards | high | investigation | MIINIT: the reward in each arena medal (CHECKMISSION@0x12c..0x14d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e5551` | arena_mission_group_flags | high | investigation | MIINIT, by group: a story flag set when all the group's named missions are achieved; only group 106 (CHECKMISSION@0xcb..0x10a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e56e1` | arena_prize_kinds | high | investigation | PRINIT: 1, the prize exists (ARENASHOP@0xc79..0xcd0); a 2 would sort by G[0x899647] instead (@0xcf2..0xd52), none has it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e5ac9` | arena_prize_items | high | investigation | PRINIT: the item, 24..3606, one per purchase (ARENASHOP@0x118c..0x11bb). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e5eb1` | arena_prize_limits | high | investigation | PRINIT: how many times it can be bought, 1 or 5 (ARENASHOP@0xb89..0xbc2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e6299` | arena_prize_medals | high | investigation | PRINIT: the medal of arena_medals it costs, 0..2. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e6681` | arena_prize_prices | high | investigation | PRINIT: the price in that medal, 1..100 (ARENASHOP@0xbcb..0xc46). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e6a69` | arena_prize_levels | high | investigation | PRINIT: a level character 1's G[0x11dee2] must reach, 10..70 (ARENASHOP@0xfef). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e6e51` | arena_prize_rounds | high | investigation | PRINIT: must be at most arena_tournament_round + 2; never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e7239` | arena_prize_required_skills | high | investigation | PRINIT: a party skill, families 101..120, an index of party_skill_levels (ARENASHOP@0x1041). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e7621` | arena_prize_required_skill_levels | high | investigation | PRINIT: the level party_skill_levels must reach, 5. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e7a09` | arena_prize_required_flags | high | investigation | PRINIT: story flags all needed. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e81d9` | arena_prize_hiding_flags | high | investigation | PRINIT: story flags that hide the prize. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e89a9` | brothel_girl_requirements | med | investigation | HAINIT: ids whose G[0xd63d4 + id] must be nonzero (BROTHELMAIN@0x992..0x9eb); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e9179` | brothel_girl_required_flags | high | investigation | HAINIT: story flags all needed (BROTHELMAIN@0x9ef..0xa46). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e9629` | brothel_girl_hiding_flags | high | investigation | HAINIT: story flags that hide the girl; one record (BROTHELMAIN@0xa49..0xaa0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e9ad9` | brothel_girl_prices | high | investigation | HAINIT: the price in GP, charged while brothel_visits is at most brothel_girl_visit_counts column 3 (BROTHELMAIN@0x70d..0x7e0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8e9c69` | brothel_girl_visit_counts | high | investigation | HAINIT: columns 0..2 the visit that plays scene column k (only column 0 written, 1), column 3 the visits charged (BROTHELMAIN@0xe48..0xedc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ea2a9` | brothel_girl_scenes | high | investigation | HAINIT: scene numbers 6900..6918 by column; column 3 for every other visit (BROTHELMAIN@0xedf..0xf1e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ea8e9` | brothel_girl_flags | high | investigation | HAINIT: a story flag set once the visits exceed column 3 (BROTHELMAIN@0xe68..0xe8b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8eaa79` | brothel_girl_pictures | high | investigation | HAINIT: the picture, HA001.AGF..HA011.AGF; a record without one is not listed (BROTHELMAIN@0x8ff, @0xb16). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8eac0a` | quest_sort_keys | high | investigation | QUINIT: the sort key, 10..6180 (QUEST@0x9c5, INFOQU@0xc30, GUILDREWARD@0xcf9). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8eaff2` | quest_places | high | investigation | QUINIT: the place a kind 1 defeat must be in, compared with field_current_place G[0xa9963] (BTLMAIN@0x35d9); DRAWBILL names it from place_full_names, else place_names (DRAWBILL@0x9d..0xef). 61 records, places 2..162. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8eb3da` | quest_prerequisites | high | investigation | QUINIT: the quest that must be reported first (bit 3 of its quest_states; CHECKCONTRACT@0x11b..0x151). 136 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8eb7c2` | quest_open_flags | high | investigation | QUINIT: story flags all needed to open the quest (CHECKCONTRACT@0x152..0x1a9); only column 0 written, 92 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ec37a` | quest_closed_flags | high | investigation | QUINIT: story flags that keep the quest from opening (CHECKCONTRACT@0x1ac..0x203); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ecf32` | quest_kinds | high | investigation | QUINIT: the kind, 1 defeats (128), 2 deliveries (15), 3 flags only (33), 4 floors (12); chooses how CHECKCONTRACT counts progress and GUILDREWARD's icon. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Defeat (討伐), 2 Delivery (納品), 3 Investigation or request (調査, 依頼), 4 Exploration (踏破). |
| `0x8ed31a` | quest_targets | high | investigation | QUINIT: kind 1 the enemy unit to defeat (BTLMAIN@0x3604, 65 records); kind 2 the index into delivered_item_counts (CHECKCONTRACT@0x2a7), 0 in every kind 2 record. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ed702` | quest_counts | high | investigation | QUINIT: the progress needed, 1..5000 (CHECKCONTRACT@0x2e5; GUILDREWARD@0x1174..0x1290). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8edaea` | quest_achieve_flags | high | investigation | QUINIT: story flags all needed to achieve the quest (CHECKCONTRACT@0x2fb..0x352); column 0 written, 46 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ee6a2` | quest_fail_flags | high | investigation | QUINIT: story flags any of which sets bit 1 of quest_states (CHECKCONTRACT@0x213..0x27e); column 0 written, 11 kind 3 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ef25a` | quest_reward_gp | high | investigation | QUINIT: the GP reward, 75..50000, added to money_gp on reporting (GUILDREWARD@0xaf3..0xb59; DRAWBILL@0x1f8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8ef642` | quest_reward_items | high | investigation | QUINIT: reward items, one of each through ADDINV or ADDBRING (GUILDREWARD@0xb5d..0xbc5; DRAWBILL@0x158..0x1d6); columns 0..3 written, 40 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f1582` | quest_report_flags | high | investigation | QUINIT: a story flag reporting sets (GUILDREWARD@0xbd9..0xbfc); never written. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f196c` | studio_ware_items | high | investigation | SHINIT, by slot of the shop in play: the item sold (STUDIOSHOP@0xdab, @0x15bc). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f1d54` | studio_ware_stocks | high | investigation | SHINIT: the stock; a ware whose studio_ware_sold has reached it is not listed (STUDIOSHOP@0x1279..0x1292). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f213c` | studio_ware_restock_days | high | investigation | SHINIT: the restocking interval in days (SETSALE@0xf7..0x121). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f2524` | studio_ware_restock_chances | high | investigation | SHINIT: the chance in % that an interval restocks one (SETSALE@0x15c..0x18c). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f290c` | studio_ware_companions | high | investigation | SHINIT: per condition set, a character who must have joined (bit 0 of G[0x11de7d + character]; STUDIOSHOP@0x12b7..0x12f5). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f30dc` | studio_ware_required_skills | high | investigation | SHINIT: per condition set, a party skill, an index of party_skill_levels (STUDIOSHOP@0x12f6..0x1338); never written. Not saved. |
| `0x8f38ac` | studio_ware_required_skill_levels | high | investigation | SHINIT: per condition set, the level party_skill_levels must reach; never written. Not saved. |
| `0x8f407c` | studio_ware_required_flags | high | investigation | SHINIT: three story flags all needed per condition set, 3k + j (STUDIOSHOP@0x1339..0x13ac). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f57ec` | studio_ware_barring_flags | high | investigation | SHINIT: three story flags that bar the ware per condition set (STUDIOSHOP@0x13af..0x1422). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f6f5c` | studio_ware_purchase_flags | high | investigation | SHINIT: a story flag set when the ware is bought (STUDIOSHOP@0x1619..0x163c). Not saved. SETSALE rebuilds it on each studio visit. |
| `0x8f7345` | trade_fact_sort_keys | high | investigation | FCINIT: the sort key, each record's first write (TRADEFACT@0xa79, TRADESHOP@0xce5). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f772d` | trade_fact_costs | high | investigation | FCINIT: the cost in 魔王石, 1..6 (TRADEFACT@0x840, TRADESHOP@0xa86; COUNTGEM@0xaa). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f7b15` | trade_fact_prerequisites | high | investigation | FCINIT: the fact to buy first (CHECKFACT@0x55..0x84). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f7efd` | trade_fact_kinds | high | investigation | FCINIT: 1 a fixed bonus, 2 an item (TRADESHOP), 3 a storage box, 4 the level cap, 5 the carried-items limit; 0 no fact (CHECKFACT@0x1d, CALCFACT@0x101..0x1de). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Fixed bonus, 2 Item, 3 Storage box, 4 Level cap, 5 Carried-items limit. |
| `0x8f82e5` | trade_fact_targets | high | investigation | FCINIT: kind 3 the box 1..6 (CALCFACT@0x147), kind 2 the item (TRADESHOP@0x1044). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f86cd` | trade_fact_amounts | high | investigation | FCINIT: kind 2 how many items, kinds 3..5 the amount added (CALCFACT@0x17f, @0x1a5, @0x1d0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f8ab5` | trade_fact_required_flags | high | investigation | FCINIT: story flags all needed to open the fact (CHECKFACT@0xa9..0xe2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9285` | trade_fact_pictures | high | investigation | FCINIT: the picture of a bonus fact, TB001.AGF..TB401.AGF (TRADEFACT@0x1269). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f966d` | trade_fact_states_on_entry | high | investigation | TRADE's copy of trade_fact_states on entry (TRADE@0x1b); TRADEFACT marks facts not open then (TRADEFACT@0x1563..0x158d). Not saved. |
| `0x8f9a56` | trade_fact_exp_rate | high | investigation | CALCFACT: the EXP rate in tenths, 10, 12, 15 or 20 by facts 3..5 (CALCFACT@0x0..0x57); RESULT@0xbb4 multiplies by it. Not saved; INIT2 rebuilds it on every boot and load. CALCFACT also reruns after each fact bought. |
| `0x8f9a57` | trade_fact_box_sizes | high | investigation | CALCFACT: the storage boxes' sizes, 30, 0, 0, 0, 0, 0 plus the kind 3 amounts (CALCFACT@0xd5, @0x132..0x18d); STORAGEBRING and STORAGEINV refuse a full box (STORAGEINV@0x12df..0x1303). Not saved; INIT2 rebuilds it on every boot and load. CALCFACT also reruns after each fact bought. |
| `0x8f9a5d` | trade_fact_skill_level_cap | high | investigation | CALCFACT: the skill level cap, 5..9 by facts 11..14 (CALCFACT@0x5c..0xd0); CALCREVISE, CASTSKILL and CALCCLAN cap at it. Not saved; INIT2 rebuilds it on every boot and load. CALCFACT also reruns after each fact bought. |
| `0x8f9a5e` | trade_fact_level_cap | high | investigation | CALCFACT: the level cap, 50 plus the kind 4 amounts (CALCFACT@0xda, @0x190..0x1b8); ADDEXP caps at it (ADDEXP@0x8..0x38). Not saved; INIT2 rebuilds it on every boot and load. CALCFACT also reruns after each fact bought. |
| `0x8f9a5f` | trade_fact_carry_bonus | med | investigation | CALCFACT: 0 plus the kind 5 amounts (CALCFACT@0xdf, @0x1bb..0x1de); CALCCLAN starts G[0xe5437] from it (CALCCLAN@0xa). Not saved; INIT2 rebuilds it on every boot and load. CALCFACT also reruns after each fact bought. |
| `0x8f9a62` | clerk_characters | high | investigation | CKINIT, by 10 x facility + slot (7 records): the clerk's character, 51, 75, 73, 74, 11, 80, 14; SETCLERK matches it against town_companion and copies it to clerk_in_play_character. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9a94` | clerk_bgms | high | investigation | CKINIT: the facility's BGM with this clerk (3, 7 or 6); SETCLERK copies it to clerk_in_play_bgm. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9ac6` | clerk_figures | high | investigation | CKINIT: the clerk's figure (CS051AAG.AGF …); SETCLERK copies it to clerk_in_play_figure. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9af8` | clerk_backgrounds | high | investigation | CKINIT: the facility's background (BG013AA …); SETCLERK copies it to clerk_in_play_background, drawn by set-texture 0x52 (GUILD@0x1b2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9b2a` | clerk_voices | high | investigation | CKINIT: five voices (CHE0428.XWM …); SETCLERK copies them to clerk_in_play_voices. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9c24` | world_area_pictures | med | investigation | AMINIT MI###.AGF: the area's picture on ALLMAP (ALLMAP@0x5e3, @0x8c8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9c88` | world_area_maps | high | investigation | AMINIT: the area's map, into G[0xd152], its place into G[0xa9965] (ALLMAP@0x540..0x553); 0 never opens (ALLMAP@0x7ea..0x7ff). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9cec` | world_area_x | high | investigation | AMINIT: arrival x from the map's origin (ALLMAP@0x55f..0x566). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9d50` | world_area_y | high | investigation | AMINIT: arrival y from the map's origin (ALLMAP@0x574..0x57b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9db4` | world_area_facings | med | investigation | AMINIT 1..7: arrival facing, into G[0xd159] (ALLMAP@0x582). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9e18` | world_area_icon_x | med | investigation | AMINIT: the area icon's x on the world map (ALLMAP@0x6d8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8f9e7c` | world_area_icon_y | med | investigation | AMINIT: the area icon's y (ALLMAP@0x6eb). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8fa070` | world_area_required_flags | high | investigation | AMINIT: flags all set before world_area_states bit 0 is set (ALLMAP@0x71e..0x775). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8fa138` | world_area_forbidding_flags | high | investigation | Any set keeps world_area_states bit 0 clear (ALLMAP@0x778..0x7ce); no table writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8fa200` | world_area_closing_flags | high | investigation | AMINIT: any set keeps world_area_states bit 1, travel, clear (ALLMAP@0x800..0x861). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8fa9d2` | event_cg_pictures | high | investigation | EVINIT: each difference's base picture (EV….AGF) for event_cg_number and event_cg_variant; the scene library requests it for picture slot 1. Not saved: the chain rebuilds it on demand. |
| `0x8fa9f2` | event_cg_overlay_pictures | high | investigation | EVINIT: up to five overlay pictures per difference (EV…_AB.AGF …). Not saved: the chain rebuilds it on demand. |
| `0x8faa92` | event_cg_overlay_x | high | investigation | EVINIT: each overlay's x. Not saved: the chain rebuilds it on demand. |
| `0x8fab32` | event_cg_overlay_y | high | investigation | EVINIT: each overlay's y. Not saved: the chain rebuilds it on demand. |
| `0x8fabd2` | event_cg_save_pictures | high | investigation | EVINIT: the picture a save shows (EVM….AGF; SAVE@0xfca..0x1015, FIELD@0x6e16, GAMECLEAR@0x19fb). Not saved: the chain rebuilds it on demand. |
| `0x8fabf2` | standing_body_picture | high | investigation | CSINIT: the body picture of adv_picture_request (CS001AAA for CS001AAA..AAH, CSINIT@0x0..0xa2). Not saved: the chain rebuilds it on demand. |
| `0x8fabf3` | standing_face_picture | high | investigation | CSINIT: the face pasted on the body, 0 for the body itself; pasted at SC0010@0x264c9 and INIT2@0x674. Not saved: the chain rebuilds it on demand. |
| `0x8fabf4` | standing_face_x | high | investigation | CSINIT: the face's x on the body. Not saved: the chain rebuilds it on demand. |
| `0x8fabf5` | standing_face_y | high | investigation | CSINIT: the face's y on the body. Not saved: the chain rebuilds it on demand. |
| `0x90389a` | scjump_chain_script_ids | high | investigation | The SCJUMP hook chain: slot 0 SCJUMP, slot n $nSCJUMP. Walked over every slot with no stop test (FIELD@0x393..0x3c8; ARENA, BROTHEL, BTL, GUILD, STAY, STUDIO, TRADE), after SETADVFLAG. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x9038ba` | evinit_chain_script_ids | high | investigation | The EVINIT hook chain, walked over every slot by the scene library (SC0010@0x26749..0x26797), SETMEMOIR (@0x2d8..0x329), CGVIEWER, SETPOLYGON and INIT2 (@0x6ab..0x6fc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x9038da` | csinit_chain_script_ids | high | investigation | The CSINIT hook chain, walked until standing_body_picture is set by the scene library (SC0010@0x26311..0x26354), READCS (@0x0..0xa6) and INIT2 (@0x60d..0x672). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x9038fa` | nkinit_chain_script_ids | high | investigation | The NKINIT hook chain, walked until G[0x903899] is set by the scene library (SC0010@0x262aa..0x2630e) and INIT2 (@0x5a6..0x60a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x90391a` | flinit_chain_script_ids | high | investigation | Hook chain: slot 0 FLINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETFLOOROBJ (SETFLOOROBJ@0x46); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x90393a` | mzinit_chain_script_ids | high | investigation | Hook chain: slot 0 MZINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETMAZE (SETMAZE@0x220), which stops once chain_handled is 1, but no MZINIT layer sets it, so every slot runs. Not saved; the drivers write it on every boot and load. |
| `0x90395a` | coinit_chain_script_ids | high | investigation | Hook chain: slot 0 COINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by CHANGELEADER, FIELD and SETMAPTEX (CHANGELEADER@0x37, FIELD@0xbad, SETMAPTEX@0xe2); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x90397a` | eninit_chain_script_ids | high | investigation | Hook chain: slot 0 ENINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETENC (SETENC@0x4d); the walk stops once chain_handled is 1. Not saved; the drivers write it on every boot and load. |
| `0x90399a` | fsinit_chain_script_ids | high | investigation | Hook chain: slot 0 FSINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETGUEST (SETGUEST@0x63); the walk stops once chain_handled is 1. Not saved; the drivers write it on every boot and load. |
| `0x9039ba` | esinit_chain_script_ids | high | investigation | Hook chain: slot 0 ESINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETPARTY (SETPARTY@0x75); the walk stops once chain_handled is 1. Not saved; the drivers write it on every boot and load. |
| `0x9039da` | painit_chain_script_ids | high | investigation | Hook chain: slot 0 PAINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETPACK (SETPACK@0x62); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x9039fa` | duinit_chain_script_ids | high | investigation | Hook chain: slot 0 DUINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by BTL (BTL@0x56b); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903a1a` | aginit_chain_script_ids | high | investigation | Hook chain: slot 0 AGINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by ARGUE (ARGUE@0x124); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903a3a` | loinit_chain_script_ids | high | investigation | Hook chain: slot 0 LOINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETLOGIC (SETLOGIC@0x3e); the walk stops once chain_handled is 1. Not saved; the drivers write it on every boot and load. |
| `0x903a5a` | shinit_chain_script_ids | high | investigation | The shop chain: SHINIT in slot 0, $1$..$4$SHINIT in slots 1..4; SETSALE calls every nonzero slot without testing G[0x903899] (SETSALE@0x63..0x98). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x903a7a` | btaninit_chain_script_ids | high | investigation | Hook chain: slot 0 BTANINIT from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETEFFECT (SETEFFECT@0xfb); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903a9a` | tumes_chain_script_ids | high | investigation | The TUMES hook chain, walked while tutorial_page_bits is 0 (TUTORIAL@0x535..0x578). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x903aba` | close_chain_script_ids | high | investigation | Hook chain: slot 0 CLOSE from INIT2, slot n $n$'s from $n$AUTORUN; row 0 of the [3][32] block FIELD walks, every slot, on entering a map whose G[0x28b0d3 + G[0xa9965]] is 1 (FIELD@0x1a1..0x200); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903ada` | start_chain_script_ids | high | investigation | Hook chain: slot 0 START from INIT2, slot n $n$'s from $n$AUTORUN; row 1 of the same block, walked on entering any other map (FIELD@0x1be); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903afa` | ready_chain_script_ids | high | investigation | Hook chain: slot 0 READY from INIT2, slot n $n$'s from $n$AUTORUN; row 2 of the same block, walked every slot when the map changes (FIELD@0x563..0x5b6); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903b1a` | preparess_chain_script_ids | high | investigation | Hook chain: slot 0 PREPARESS from INIT2, slot n $n$'s from $n$AUTORUN; walked by OPENSS (OPENSS@0x360); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903b3a` | checkss_chain_script_ids | high | investigation | Hook chain: slot 0 CHECKSS1 to CHECKSS4, one a row from INIT2, slot n $n$'s from $n$AUTORUN; the [4][32] block CHECKSS walks by a row it names (CHECKSS@0x2c3); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903bba` | setssbonus_chain_script_ids | high | investigation | Hook chain: slot 0 SETSSBONUS from INIT2, slot n $n$'s from $n$AUTORUN; walked by CALCSS (CALCSS@0x37); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903bda` | setssflag_chain_script_ids | high | investigation | Hook chain: slot 0 SETSSFLAG from INIT2, slot n $n$'s from $n$AUTORUN; walked by COMMITSS (COMMITSS@0x7e); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903bfa` | reactss_chain_script_ids | high | investigation | Hook chain: slot 0 REACTSS from INIT2, slot n $n$'s from $n$AUTORUN; walked by CLOSESS (CLOSESS@0x1d); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903c1a` | setssboost_chain_script_ids | high | investigation | Hook chain: slot 0 SETSSBOOST from INIT2, slot n $n$'s from $n$AUTORUN; walked by SETBOOST (SETBOOST@0x185); every nonzero slot is called. Not saved; the drivers write it on every boot and load. |
| `0x903c3a` | battle_skill_label_sheets | high | investigation | Slot n is $n$SO053.AGF, filled by $n$AUTORUN; BTLMAIN@0x378a..0x381a copies from it the labels of families 301..600 whose G[0x89925f] is n. Not saved; INIT2 and the appends refill it on every boot and load. |
| `0x903c5a` | board_append_sheets | med | investigation | A picture per append, slot n $n$SO046 ($1$AUTORUN@0x110, $2$AUTORUN@0x11f, $3$AUTORUN@0x106, $4$AUTORUN@0x10b); READBOARD reads it (READBOARD@0x2b). Not saved; the drivers write it on every boot and load. |
| `0x903c7f` | scene_run_backdrop | med | investigation | The picture run mode lays over the screen, SO015.AGF (0x5464) at TITLE@0x8e2 (SYSTEM4@0x39a..0x3d1). Not saved. |
| `0x6` | — | low | auto-shape | array |
| `0xa` | — | low | auto-shape | array |
| `GS 0x3e8` | — | low | auto-shape | array |
| `0x3ee` | — | low | auto-shape | array |
| `GS 0x7d0` | — | low | auto-shape | array |
| `0x7d6` | — | low | auto-shape | array |
| `GS 0xbc2` | — | low | auto-shape | array |
| `GS 0xbd6` | — | low | auto-shape | array |
| `GS 0xc9f` | — | low | auto-shape | array |
| `GS 0xcb3` | — | low | auto-shape | array |
| `0xfa6` | — | low | auto-shape | array |
| `0x138e` | — | low | auto-shape | array |
| `0x1798` | — | low | auto-shape | array |
| `0x17a1` | — | low | auto-shape | array |
| `0x437a` | — | low | auto-shape | array |
| `0x438e` | — | low | auto-shape | array |
| `0x43a2` | — | low | auto-shape | array |
| `0x43b6` | — | low | auto-shape | array |
| `0x43ca` | — | low | auto-shape | array |
| `0x43de` | — | low | auto-shape | array |
| `0x43f2` | — | low | auto-shape | array |
| `0x53a6` | — | low | auto-shape | array |
| `0x53ba` | — | low | auto-shape | array |
| `0x53ce` | — | low | auto-shape | array |
| `0x53e2` | — | low | auto-shape | array |
| `0x5402` | — | low | auto-shape | array |
| `0x7b17` | — | low | auto-shape | array |
| `0xa227` | — | low | auto-shape | array |
| `0xc948` | — | low | auto-shape | array |
| `0xc94e` | — | low | auto-shape | array |
| `GS 0x426d7` | — | low | auto-shape | array |
| `GS 0x42709` | — | low | auto-shape | array |
| `0x7017c` | — | low | auto-shape | array |
| `0x777d8` | — | low | auto-shape | array |
| `0x777dd` | — | low | auto-shape | array |
| `0x778aa` | — | low | auto-shape | array |
| `0x778af` | — | low | auto-shape | array |
| `0x778b4` | — | low | auto-shape | array |
| `0xbd2b7` | — | low | auto-shape | array |
| `0xbd322` | — | low | auto-shape | array |
| `0xbd642` | — | low | auto-shape | array |
| `0xd60b4` | — | low | auto-shape | array |
| `0xd63d4` | — | low | auto-shape | array |
| `0xdcdcb` | — | low | auto-shape | array |
| `0xdd1b3` | — | low | auto-shape | array |
| `0xde153` | — | low | auto-shape | array |
| `0xde53b` | — | low | auto-shape | array |
| `0xdf8c3` | — | low | auto-shape | array |
| `0xdfcab` | — | low | auto-shape | array |
| `0xe0c4b` | — | low | auto-shape | array |
| `0xe1033` | — | low | auto-shape | array |
| `0xe141b` | — | low | auto-shape | array |
| `0xe1fd3` | — | low | auto-shape | array |
| `0xed90d` | — | low | auto-shape | array |
| `0x11711d` | — | low | auto-shape | array |
| `0x11bf3d` | — | low | auto-shape | array |
| `0x11e3f5` | — | low | auto-shape | array |
| `0x168ee1` | — | low | auto-shape | array |
| `0x16cc9e` | — | low | auto-shape | array |
| `0x1853d3` | — | low | auto-shape | array |
| `0x18540b` | — | low | auto-shape | array |
| `0x18541f` | — | low | auto-shape | array |
| `0x18546c` | — | low | auto-shape | array |
| `0x185481` | — | low | auto-shape | array |
| `0x185549` | — | low | auto-shape | array |
| `0x185618` | — | low | auto-shape | array |
| `0x18562d` | — | low | auto-shape | array |
| `0x1856f5` | — | low | auto-shape | array |
| `0x1caa1e` | — | low | auto-shape | array |
| `0x1caa27` | — | low | auto-shape | array |
| `0x1caa30` | — | low | auto-shape | array |
| `0x1caaa5` | — | low | auto-shape | array |
| `0x1cae90` | — | low | auto-shape | array |
| `0x1cc9eb` | — | low | auto-shape | array |
| `0x1cca50` | — | low | auto-shape | array |
| `0x1cf167` | — | low | auto-shape | array |
| `0x1d1c68` | — | low | auto-shape | array |
| `0x1d251b` | — | low | auto-shape | array |
| `0x1d257f` | — | low | auto-shape | array |
| `0x1d25e3` | — | low | auto-shape | array |
| `0x1d3034` | — | low | auto-shape | array |
| `0x1d3098` | — | low | auto-shape | array |
| `0x1d309d` | — | low | auto-shape | array |
| `0x1d30a7` | — | low | auto-shape | array |
| `0x1d57d0` | — | low | auto-shape | array |
| `0x1d5834` | — | low | auto-shape | array |
| `0x1d5bbf` | — | low | auto-shape | array |
| `0x1d5c28` | — | low | auto-shape | array |
| `0x1d6010` | — | low | auto-shape | array |
| `0x1d6027` | — | low | auto-shape | array |
| `0x1d608b` | — | low | auto-shape | array |
| `0x1d60ef` | — | low | auto-shape | array |
| `0x1d6153` | — | low | auto-shape | array |
| `0x1d61b7` | — | low | auto-shape | array |
| `0x1d621b` | — | low | auto-shape | array |
| `0x1d627f` | — | low | auto-shape | array |
| `0x1d62e3` | — | low | auto-shape | array |
| `0x1d6347` | — | low | auto-shape | array |
| `0x1d63ab` | — | low | auto-shape | array |
| `0x1d640f` | — | low | auto-shape | array |
| `0x1d6473` | — | low | auto-shape | array |
| `0x1d653b` | — | low | auto-shape | array |
| `0x1d659f` | — | low | auto-shape | array |
| `0x1d6603` | — | low | auto-shape | array |
| `0x1d6667` | — | low | auto-shape | array |
| `0x20778f` | — | low | auto-shape | array |
| `0x207b77` | — | low | auto-shape | array |
| `0x20d22f` | — | low | auto-shape | array |
| `0x20d617` | — | low | auto-shape | array |
| `0x20d9ff` | — | low | auto-shape | array |
| `0x20dde7` | — | low | auto-shape | array |
| `0x20e1cf` | — | low | auto-shape | array |
| `0x20e297` | — | low | auto-shape | array |
| `0x20eb2f` | — | low | auto-shape | array |
| `0x20ebf7` | — | low | auto-shape | array |
| `0x20ecbf` | — | low | auto-shape | array |
| `0x20ed87` | — | low | auto-shape | array |
| `0x218a8f` | — | low | auto-shape | array |
| `0x218b7f` | — | low | auto-shape | array |
| `0x218be3` | — | low | auto-shape | array |
| `0x218c47` | — | low | auto-shape | array |
| `0x2200b6` | — | low | auto-shape | array |
| `0x6a3a84` | — | low | auto-shape | array |
| `0x6a5228` | — | low | auto-shape | array |
| `0x6b15cc` | — | low | auto-shape | array |
| `0x6b15d6` | — | low | auto-shape | array |
| `0x6b15db` | — | low | auto-shape | array |
| `0x6b163f` | — | low | auto-shape | array |
| `0x6b16b0` | — | low | auto-shape | array |
| `0x6b16c9` | — | low | auto-shape | array |
| `0x6b16e4` | — | low | auto-shape | array |
| `0x6b17ad` | — | low | auto-shape | array |
| `0x6b17cb` | — | low | auto-shape | array |
| `0x6b17d0` | — | low | auto-shape | array |
| `0x6b17d5` | — | low | auto-shape | array |
| `0x6b17da` | — | low | auto-shape | array |
| `0x6b17df` | — | low | auto-shape | array |
| `0x6b17e4` | — | low | auto-shape | array |
| `0x6b17e9` | — | low | auto-shape | array |
| `0x6b1917` | — | low | auto-shape | array |
| `0x6b1a43` | — | low | auto-shape | array |
| `0x6b1b6f` | — | low | auto-shape | array |
| `0x6b1c9b` | — | low | auto-shape | array |
| `0x6b1dc7` | — | low | auto-shape | array |
| `0x6b1ef3` | — | low | auto-shape | array |
| `0x6b201f` | — | low | auto-shape | array |
| `0x6b214b` | — | low | auto-shape | array |
| `0x6b227b` | — | low | auto-shape | array |
| `0x6b49b6` | — | low | auto-shape | array |
| `0x6b49c2` | — | low | auto-shape | array |
| `0x6b5666` | — | low | auto-shape | array |
| `0x6b5698` | — | low | auto-shape | array |
| `0x6b56ca` | — | low | auto-shape | array |
| `0x6b56fd` | — | low | auto-shape | array |
| `0x6b5702` | — | low | auto-shape | array |
| `0x6b5707` | — | low | auto-shape | array |
| `0x6b570c` | — | low | auto-shape | array |
| `0x6b5711` | — | low | auto-shape | array |
| `0x6b5716` | — | low | auto-shape | array |
| `0x6b571d` | — | low | auto-shape | array |
| `0x6b5781` | — | low | auto-shape | array |
| `0x6b57e5` | — | low | auto-shape | array |
| `0x6b584a` | — | low | auto-shape | array |
| `0x6b6409` | — | low | auto-shape | array |
| `0x6b643b` | — | low | auto-shape | array |
| `0x6b646d` | — | low | auto-shape | array |
| `0x6b649f` | — | low | auto-shape | array |
| `0x6b64d1` | — | low | auto-shape | array |
| `0x6b6503` | — | low | auto-shape | array |
| `0x6b6535` | — | low | auto-shape | array |
| `0x6b6567` | — | low | auto-shape | array |
| `0x6b6599` | — | low | auto-shape | array |
| `0x6d05cf` | — | low | auto-shape | array |
| `0x6d0601` | — | low | auto-shape | array |
| `0x6d0633` | — | low | auto-shape | array |
| `0x6d0665` | — | low | auto-shape | array |
| `0x6d0697` | — | low | auto-shape | array |
| `0x6d06c9` | — | low | auto-shape | array |
| `0x6d072d` | — | low | auto-shape | array |
| `0x6d075f` | — | low | auto-shape | array |
| `0x6d0791` | — | low | auto-shape | array |
| `0x6d07c3` | — | low | auto-shape | array |
| `0x6d07f5` | — | low | auto-shape | array |
| `0x6d0827` | — | low | auto-shape | array |
| `0x6d0859` | — | low | auto-shape | array |
| `0x6d088b` | — | low | auto-shape | array |
| `0x6d08bd` | — | low | auto-shape | array |
| `0x6d08ef` | — | low | auto-shape | array |
| `0x6d0921` | — | low | auto-shape | array |
| `0x6d0a4d` | — | low | auto-shape | array |
| `0x6d1095` | — | low | auto-shape | array |
| `0x6d109d` | — | low | auto-shape | array |
| `0x6d10a0` | — | low | auto-shape | array |
| `0x6d10a5` | — | low | auto-shape | array |
| `0x6d10ae` | — | low | auto-shape | array |
| `0x7cb177` | — | low | auto-shape | array |
| `0x7cec0f` | — | low | auto-shape | array |
| `0x7d5587` | — | low | auto-shape | array |
| `0x8dc1f4` | — | low | auto-shape | array |
| `0x8fabf6` | — | low | auto-shape | array |
| `0x8fafde` | — | low | auto-shape | array |
| `0x8fb3c7` | — | low | auto-shape | array |
| `0x8ffa17` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | The mode SYSTEM4 runs (SYSTEM4@0x2d2..0x804): 1 the scene pass, 2 NOVEL, 3 FIELD, 4 BTL, 5 ARENA, 6 ALLMAP, 7 BROTHEL, 8 GUILD, 9 STUDIO, 10 STAY, 11 TRADE; another value prints 不正な実行モード and exits (SYSTEM4@0x7fb..0x803). A SCJUMP choose rule and FIELD's markers set 1 (SCJUMP@0x8f.., FIELD@0x51de). Saved. |
| `0x1` | system_next_mode | high | investigation | The mode after a scene: SYSTEM4 takes it when the queue is empty and after a scene pass when it is above 0 (SYSTEM4@0x302..0x31a, @0x70c..0x72b); FIELD's markers set 3 (FIELD@0x51de..0x5209). Saved. |
| `0x2` | system_base_mode | med | investigation | A copy of system_mode taken when it is not 1, before a SCJUMP walk (FIELD@0x368..0x376) and before a new game's first scene (GAMESTART@0x19cf..0x19dd); scene and map-event scripts write it the same way. No reader decoded. Saved. |
| `0x177c` | current_scene_script_id | high | investigation | The script the scene pass calls (SYSTEM4@0x55d): scene_script_ids[current_scene_id] unless scene_run_mode is set (SYSTEM4@0x32d..0x342), SC0000.BIN (0x69) where that is 0 (SYSTEM4@0x347..0x355). Saved. |
| `0x431f` | font_setup_state | high | investigation | 0 after INITCONFIG2, CALLBACK_LOAD and a font change (INITCONFIG2@0x40, CALLBACK_LOAD@0x19, CONFIG1@0x282a); SYSTEM4 sets the message font only while it is not 2 and sets 2 after (SYSTEM4@0x288..0x2b9); 305 scripts. Saved. |
| `0x4326` | scjump_context_id | high | investigation | The offer context SCJUMP dispatches on (SCJUMP@0x0..0x8c): FIELD 1, 2, 3 by floor change (FIELD@0x363, @0x3ce, @0x439), 4 for the marker grid (FIELD@0xaf3 …), 6 (FIELD@0x4ae8, no rules), 9 (FIELD@0xde7); STAY 5 (STAY@0xe12); BTL 7 before and 8 after a battle (BTL@0x84, @0x9d0); ARENA, BROTHEL, GUILD, STUDIO and TRADE 10. Choosing a marker and the map events set 0. Saved. |
| `0xd151` | field_current_map | high | investigation | The current map (MPINIT id), from field_destination_map on entry (FIELD@0x216). Saved. |
| `0xd152` | field_destination_map | high | investigation | The map a move goes to (ALLMAP@0x547, MAZEACT@0xed). Saved. |
| `0xd153` | field_previous_map | med | investigation | The previous map; FIELD compares it with the current one before CHECKMOB (FIELD@0x2ba) and clears it when the field starts (FIELD@0x154). Saved. |
| `0xd15a` | field_land_kind | high | investigation | The land kind under the leader from AGERC's _GetLand (FIELD@0x3808); LAINIT's index. Saved. |
| `0xd15b` | field_previous_land_kind | med | investigation | The land kind before (DRAWCH@0x3e; INIT2@0x496). Saved. |
| `0xd171` | field_encounter_column | high | investigation | The column of map_encounter_groups (FIELD@0x32cb); reset when FIELD starts (FIELD@0x181). Saved. |
| `0xd172` | field_bgm_column | high | investigation | The column of map_bgm and place_bgm (FIELD@0xc3e); MP### scripts switch it (MP211@0x1d9e); reset when FIELD starts (FIELD@0x186). Saved. |
| `0x77927` | map_symbol_count | high | investigation | How many of the ten symbol slots the current map uses: FIELD sets 0 on entering a map (FIELD@0x5da) and adds one per symbol it sets up, the map's route symbols then its mobs, at most 10 (FIELD@0x7eb..0x97a); every frame steps slots below it (FIELD@0x4472; docs/engine-re.md, AGE 4.72's AGERC map). Saved. |
| `0xa89b2` | maze_entrance | high | investigation | The exit the leader entered by (SETMAZE@0x36..0xab). Saved. |
| `0xa9963` | field_current_place | high | investigation | The current place (FLINIT2 id), from field_destination_place on entry (FIELD@0x21b); FLINIT's and MZINIT's selector. Saved. |
| `0xa9964` | field_previous_place | high | investigation | The previous place; SETMAZE generates a new maze only when it differs from the current one (SETMAZE@0x28, @0x242). Saved. |
| `0xa9965` | field_destination_place | high | investigation | The place a move goes to (ALLMAP@0x553, MAZEACT@0x6f, @0xf9). Saved. |
| `0xbd2b4` | battle_pack | med | investigation | The pack BTLMAIN@0x432..0x439 copies into PAINIT's selector G[0x2fff2a]; DUINIT, BTL@0x51b, or FIELD from an ENINIT pattern (FIELD@0x4a7b..0x4a82) fill it. Saved. |
| `0xbd2bc` | fixed_battle_id | high | investigation | The fixed battle DUINIT's branches test; map events set it, BTL@0x53d walks DUINIT when it is nonzero. Saved. |
| `0xd6067` | arena_page | high | investigation | ARENA's page: 0 ARENAFRONT, 1 ARENACAP, 2 and 3 ARENAMATCH, 4 ARENASHOP (ARENA@0x7b..0xab); page p lists matches 100 x (p - 1) + n. Saved. |
| `0xd60aa` | arena_match_in_play | high | investigation | The arena match BTL plays (ARENAMATCH@0xc07, ARENACAP@0xa5b). Saved. |
| `0xd60b2` | brothel_in_play | high | investigation | The brothel, the clerk slot (BROTHEL@0x20..0x36); FIELD@0x55aa clears it, SC1800 and TITLE set 1. Saved. |
| `0xd60b3` | brothel_page | high | investigation | BROTHEL's page: 0 BROTHELFRONT, 1 BROTHELMAIN (BROTHEL@0x166..0x17b); BROTHELMAIN@0xf31 clears it. Saved. |
| `0xd7374` | guild_page | high | investigation | GUILD's page: 0 GUILDFRONT, 1 GUILDREWARD, 2 GUILDSHOP (GUILD@0x169..0x189). Saved. |
| `0xd7375` | studio_page | high | investigation | STUDIO's page: 0 STUDIOFRONT, 1 STUDIOSHOP, 2 STUDIOAPPRAISE (STUDIO@0x15a..0x17b). Saved. |
| `0xd7376` | trade_page | high | investigation | TRADE's page: 0 TRADEFRONT, 1 TRADEFACT, 2 TRADESHOP (TRADE@0x15d..0x17d). Saved. |
| `0xd7bac` | event_cg_number | high | investigation | The event CG a scene shows, EVINIT's first selector (a scene sets 0x320 at SC0010@0x1729); SYSTEM4 clears it around each scene (SYSTEM4@0x455, @0x66a). INIT2 redraws the scene from it after a load (INIT2@0x35e..0x44e). Saved. |
| `0xd7bad` | event_cg_variant | high | investigation | The event CG's variant, 1 to 10, EVINIT's second selector (SC0010@0x172e); cleared with event_cg_number. Saved. |
| `0xd7bae` | event_cg_difference | high | investigation | The difference of the event CG shown, 1 to 31, an index of event_cg_pictures (SC0010@0x1733). Saved. |
| `0xe5438` | party_leader | med | investigation | The leader: 1 from INIT (INIT@0xf); CHANGELEADER sets it from G[0x6d108d] and copies it into COINIT's selector character_arg_id (CHANGELEADER@0x1, @0xd); DRAWSNEAK picks leader_pictures by it (DRAWSNEAK@0x23); CHECKSALLY copies it into LOINIT's selector G[0x6d1090] (CHECKSALLY@0x202). Saved. |
| `0xe5439` | formation_chosen | high | investigation | The chosen formation: INIT sets 1 (INIT@0x20), FELLOWFORM the player's choice (FELLOWFORM@0x12df); CHECKSALLY copies it to the battle's G[0x6b16ae] (CHECKSALLY@0xf1), which CHECKFORM and SETBOOST read; BTLMAIN and DRAWFRAME draw an extra picture for 12 to 14 (BTLMAIN@0x71da, DRAWFRAME@0x57a). Saved. GAMECLEAR stores it in the shared profile (GAMECLEAR@0x10ba) and GAMESTART loads it (GAMESTART@0xbe5). |
| `0x16ba3e` | town_companion | high | investigation | The character the player brought, which picks the clerk (SETCLERK@0x0..0x5c): FIELD sets it (FIELD@0x5723), DEBUGTOWN copies clerk_characters' studio slot 1 (DEBUGTOWN@0x22e), SC1500, SC1800, SC4050 and TITLE clear it. Saved. |
| `0x1853a6` | boot_done | med | investigation | 1 at the end of INIT2, on every boot and load (INIT2@0x59f); FIELD and 52 map scripts test it (FIELD@0xc32). Not saved (one cell above the prefix). |
| `0x1853a7` | bgm_restore_pending | med | investigation | Set by CALLBACK_LOAD after a numbered load (CALLBACK_LOAD@0x261); while it is set INIT2 restarts the BGM in play with SNINIT's loop row and the voice ducking (INIT2@0x49e..0x59a). Not saved. |
| `0x1853bc` | adv_picture_request | high | investigation | The standing picture a slot asks for, the selector of CSINIT and NKINIT; NKINIT replaces it by the other outfit's and the scene library by CSINIT's body (SC0010@0x26357..0x26371). Not saved. |
| `0x1853df` | adv_picture_slot_index | med | investigation | The picture slot, 2 to 10, the scene library and INIT2 walk NKINIT for (SC0010@0x262aa..0x2630e, INIT2@0x5a6..0x60a). Not saved. |
| `0x185441` | chain_walk_slot | high | investigation | The slot a hook-chain walk is at: the mode scripts' SCJUMP walks (FIELD@0x393..0x3c8; ARENA, BROTHEL, BTL, GUILD, STAY, STUDIO and TRADE alike), BTL's DUINIT walk, and the COINIT walks (CHANGELEADER@0x1a..0x4c, FIELD@0xbad, SETMAPTEX@0xe2). Not saved. |
| `0x185442` | scjump_grid_occupant | med | investigation | The scene already in a marker cell, which a context-4 rule compares by scene_priorities (SCJUMP@0x1ac4..0x1b10). Not saved. |
| `0x185444` | script_argument | high | investigation | The argument a caller sets just before it runs a script that takes one: UNITECH (63 sites; INITGAME@0x5 sets 0), MOVESKIN (55), LOOK (50), COUNTGEM (6), FADEMAPFRAME (3) and ADDEXP, whose amount of experience it is (RESULT@0xc64, before ADDEXP at RESULT@0xc69; ADDEXP@0x4d adds it to character_exp below the level cap). Not saved (above the prefix). |
| `0x185459` | character_arg_id | med | investigation | A character handed to a called script, set by 34 scripts: the character SETCLOTH picks clothes for (SETCLOTH@0x5), which NKINIT (NKINIT@0xe), EMPLOY (EMPLOY@0xbe), SHOWGROW (SHOWGROW@0x148), FELLOW and STORAGE set first; COINIT's selector, the leader CHANGELEADER copies in (CHANGELEADER@0xd, COINIT@0x14); TUMES writes it too. Not saved. |
| `0x1a0d70` | cg_cursor_tab | med | investigation | The tab CGMODE opens CGVIEWER on (CGMODE@0xaaf). Not saved. |
| `0x1a0d71` | cg_cursor_thumbnail | med | investigation | The thumbnail CGMODE opens CGVIEWER on (CGMODE@0xaaf). Not saved. |
| `0x1a1386` | bgm_current_track | med | investigation | The BGM to restart: INIT2 takes the playing track (INIT2@0x4a5..0x4a9) and the scenes and ROOM set it before reading bgm_track_positions; an append's track has a high byte. Not saved. |
| `0x1a1517` | room_guide_id | high | investigation | The extras room's guide: 1, or a draw by room_guide_weights once bit 0 of G[0xc939] is set (ROOM@0xa..0xc3). Not saved. |
| `0x1bc330` | config_open_tab | med | investigation | The options panel's tab, 0-based: CONFIG1 reads option_item_tabs beside it + 1 (CONFIG1@0x134c..0x1353). Not saved. |
| `0x1c7eda` | new_game_cursor_option | high | investigation | The new-game setting under the cursor; GAMESTART runs its help script when it changes (GAMESTART@0x18a7..0x1920), and GSMES dispatches on it. Not saved. |
| `0x1c7edb` | new_game_cursor_value | med | investigation | The column under the cursor (GAMESTART@0x18ac). Not saved. |
| `0x1c968a` | current_voice_setting | high | investigation | The voice setting of the line's speaker (SC0010@0x1482..0x1500); the volume is voice_volumes[it] (SC0010@0x159f). Not saved. |
| `0x1c968b` | current_speaker_sex | high | investigation | unit_sexes[speaker] of the line (SC0010@0x149d..0x14a4), 0 without a speaker. Not saved. |
| `0x1caa3d` | character_list | high | investigation | SETCHLIST's sorted list of the characters in the roster, its length in G[0x1caaa1] (SETCHLIST@0x1f9..0x205); the party screens read it. Not saved; INIT2@0x45e rebuilds it. |
| `0x1d2439` | tutorial_id | high | investigation | The tutorial asked for (ARENACAP@0x1ef, BTLMAIN@0x36b …), TUMES's selector; TUTORIAL clears it when it skips (TUTORIAL@0x23). Not saved. |
| `0x1d243a` | tutorial_page | high | investigation | The tutorial's page, TUMES's second selector (TUTORIAL@0xe3, @0x4b2..0x4e3). Not saved. |
| `0x2ffb7b` | encounter_group_selector | high | investigation | ENINIT's selector: the encounter group FIELD picks (FIELD@0x32cb..0x3355, @0x4963); 0 makes SETENC walk nothing (SETENC@0xf). Not saved (above the prefix). |
| `0x2ffe38` | guest_sortie_in_play | high | investigation | FSINIT's selector, a guest sortie 1..5: CHECKSALLY copies the battle's G[0x6b16ad] (DUINIT's) into it before SETGUEST (CHECKSALLY@0xf..0x20); SETGUEST exits on 0 (SETGUEST@0x25). Not saved. |
| `0x2ffe79` | party_formation_in_play | high | investigation | ESINIT's selector, an enemy formation id (101..1724): BTLMAIN sets it from the battle's wave cells G[0xbd2af + wave] (BTLMAIN@0x12c..0x146, 0x915..0x921), ARENAMATCH from ARINIT's G[0x8dc591 + 5 x match + wave] (ARENAMATCH@0x19f7..0x1a19); SETPARTY exits on 0 (SETPARTY@0x37). Not saved; the wave cells it comes from are. |
| `0x2fff2a` | pack_in_play | high | investigation | PAINIT's selector, a battle pack id: BTLMAIN sets 999 and then the battle's pack G[0xbd2b4] when it is nonzero (BTLMAIN@0x42a..0x441); SETPACK exits on 0 (SETPACK@0x37). Not saved; G[0xbd2b4], below the prefix, is. |
| `0x301ecf` | routine_params_in_work | high | investigation | The three parameters of the logic or step RTN is trying, from target_logic_params (RTN@0x106..0x118) or the routine step's (RTN@0x339..0x364); the providers read the first two (RTN062@0x0, RTN071@0x15..0x1a), none the third. Not saved. |
| `0x301ed3` | routine_in_work | high | investigation | The routine RTN walks for a unit off side 1: EBINIT's unit_routines G[0x6d3c6f + id] for the slot's unit id G[0x6b64d1 + unit] (RTN@0x2bb..0x2c9). Not saved. |
| `0x3dda74` | target_logic_in_work | high | investigation | The GAINIT logic of the party entry RTN is trying, from the character's LOINIT list (RTN@0xa5..0xb0); RTN reads its kind, parameters and card classes (RTN@0xb5, @0x106, @0x72b), SELCARD its card classes (SELCARD@0x14f3); FELLOWLOGIC and SELLOGIC also write it (FELLOWLOGIC@0xdd5, SELLOGIC@0x9b2). Not saved. |
| `0x3df600` | battle_exchange_id | high | investigation | The exchange ARGUE plays and AGINIT's branches test; BTLMAIN@0x32e sets it from G[0x6b17b3]. Not saved: the battle rebuilds it. |
| `0x6b2668` | battle_effect_in_play | high | investigation | The effect BTANINIT's branches test (SETEFFECT@0xb4). Not saved: the battle rebuilds it. |
| `0x6b2669` | battle_effect_part_in_play | high | investigation | The part 0..2 SETEFFECT fills (SETEFFECT@0x7e..0x8d). Not saved: the battle rebuilds it. |
| `0x6b266a` | battle_animation_in_play | med | investigation | The BTANINIT2 animation SETEFFECT plays, set by BTLMAIN@0x620c..0x6230. Not saved: the battle rebuilds it. |
| `0x6b49e2` | battle_screen_animation_in_play | high | investigation | The BFANINIT animation BTLMAIN draws (BTLMAIN@0x7969), set from a skill's G[0x8b3c27] (BTLMAIN@0x56d2) or fixed ids. Not saved: the battle rebuilds it. |
| `0x6d108d` | fellow_screen_character_id | med | investigation | The character the party screens (FELLOWITEM, FELLOWCARD, FELLOWFORM, EMPLOY, SETCH) work on. Not saved. |
| `0x6d1090` | current_character_id | high | investigation | The character UNITECH, ADDEXP, CALCCC, CALCREVISE, LAYOFFCH and LEAVECH work on; INITGAME@0x0 sets 1. Not saved. |
| `0x6d1176` | current_unit_id | high | investigation | The EBINIT unit SETEN, SETCH, UNITECH, EMPLOY and the fellow screens work on; UNITECH@0x2f sets it to the character. Not saved. |
| `0x85d939` | item_in_work | high | investigation | The item ADDINV, ADDBRING, ADDITEM and ADDASSET work on; the caller sets it before it runs ADDINV, or ADDBRING when G[0xd147] is 1 (GUILDREWARD@0xb5d..0xbc5, OBJACT@0x2d5..0x32e, the scenes). ADDINV passes an item of class 1 and kind 1 to ADDITEM (ADDINV@0x0..0x2a) and makes instances of any other through ADDASSET (ADDINV@0x33..0x86). Not saved. |
| `0x8db110` | gem_in_play | high | investigation | The 魔王石 ADDGEM gives; map events, DEBUGTOWN and DEBUGFIELD set it (MPEV012@0x94 …). Not saved. |
| `0x8eac09` | quest_cursor | high | investigation | The quest in hand: CHECKCONTRACT's loop index (CHECKCONTRACT@0x65..0x74) and the quest DRAWBILL draws; scenes (SC1100@0x4879 …), QUEST@0xb8d and INFOQU@0xf08 set it. Not saved. |
| `0x8f196a` | studio_shop_in_play | high | investigation | The studio's shop, the clerk slot (STUDIO@0x28): SHINIT has shops 1 and 2. Not saved. |
| `0x8f9a60` | clerk_facility | high | investigation | The facility whose clerk SETCLERK loads: GUILD 1, BROTHEL 2, STUDIO 3, TRADE 4 (GUILD@0x1b, BROTHEL@0x1b, STUDIO@0x1b, TRADE@0x25). Not saved. |
| `0x8f9a61` | clerk_slot | high | investigation | The clerk's slot in the facility: 0 lets SETCLERK pick the clerk whose character is town_companion, else 1 (SETCLERK@0x0..0x6d); GUILD sets 1 or 2 by G[0x3f33], BROTHEL brothel_in_play, STUDIO and TRADE 0. STUDIO copies it to studio_shop_in_play (STUDIO@0x28). Not saved. |
| `0x903898` | installed_appends_mask | high | investigation | Bit n set by $n$AUTORUN for each mounted append ($1$AUTORUN@0x124, $2$AUTORUN@0x164, $3$AUTORUN@0x10b, $4$AUTORUN@0x11a); 238 scripts read it: the scenes, TITLE, SAVE, and GAMESTART, which compares it with the mask GAMECLEAR stores in the shared profile (GAMESTART@0x6..0x69, GAMECLEAR@0x106c). Not saved; the drivers set it on every boot and load. |
| `0x903899` | chain_handled | high | investigation | The stop flag of six hook chains' walks, NKINIT, MZINIT, ENINIT, FSINIT, ESINIT and LOINIT: the walker clears it and walks the slots while it is 0 (SETPARTY@0x45..0x6e), and a layer that handles the request sets it to 1 (NKINIT@0x22, FSINIT@0x1d), so the first such layer wins. The other chains' walkers do not test it. Not saved. |
| `0x903c7b` | scene_run_mode | high | investigation | 1 for TITLE's debug start of scene 0 with a typed script (TITLE@0x8ec); -1 for the debug scripts 0x599b and 0x599c (TITLE@0x912, @0x930) and a replay (HMODE@0xc6d); 0 again at HMODE@0xe77 and in the scene library (SC0000@0xe9d). Set, the scene pass keeps current_scene_script_id and records no seen flag (SYSTEM4@0x32d, @0x690). Not saved. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x17bf` | scene_played_flags | high | investigation | Played scenes and the game's other event flags, flag n at G[0x17bf + n]: a scene sets its own as it starts (SC0000@0x12ed for scene 0, @0x131e for 1); 1401 comments ▼Gnnnn in 142 scene scripts name numbers 0 to 9109. SCJUMP's rules test them (714 of the base context 4's 826 tests); SETFATE and SETCLOTH read condition v as flag v - 1 (SETFATE@0xdb, SETCLOTH@0x11b); READY, CLOSE and START keep event flags up to 8627 (G[0x3972]). Saved. |
| `0xc939` | extras_random_guide_bits | med | investigation | GAMECLEAR@0xe6f sets bit 0; set, ROOM draws a random guide (ROOM@0xa..0xc3). Loaded from the shared profile. Saved, and kept in the shared profile. |
| `0xe2f73` | battle_exchange_seen_flags | med | investigation | 1 once an exchange has played; ARGUE@0x0..0x13 skips a played one, ARGUE@0x1b5 sets it. Sized for ids 1..96; its extent is not established. Saved. |
| `0x11cedd` | item_known_flags | med | investigation | Set when an item is first obtained (ADDASSET@0x1c9..0x1f6). Saved. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0xbb8` | chapter_title | med | investigation | The chapter's title, 第○章 from INIT (INIT@0x0); the scenes set it; 237 scripts. Saved. |
| `GS 0xbb9` | chapter_subtitle | med | investigation | The chapter's subtitle, a debug line from INIT (INIT@0x5); the scenes set it. Saved. |
| `GS 0x348c` | music_titles | high | investigation | MUINIT: the track's title (『…』); no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x34f0` | objective_names | high | investigation | FAINIT: the objective (ユトレからの依頼任務をこなそう …); SETFATE works only on objectives with one (SETFATE@0x1d). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x38d8` | objective_lines | high | investigation | FAINIT: four lines of story INFOFA shows (INFOFA@0xdcd). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x4878` | glossary_titles | high | investigation | VIINIT: the entry's name (ラウルバーシュ大陸 …). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x4c60` | glossary_lines | high | investigation | VIINIT: the description lines. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x7370` | profile_names | high | investigation | CIINIT: the character's name. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x7758` | profile_lines | high | investigation | CIINIT: the description lines. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x8ae0` | rule_book_titles | high | investigation | BIINIT: the entry's name (【初期設定】 チュートリアル …). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x8ec8` | rule_book_lines | high | investigation | BIINIT: the description lines. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xb5d8` | option_item_names | high | investigation | OPINIT1: the item's name (ウィンドウ表示 …; CONFIG1@0x300c, CONFIGCV@0xf18). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xc578` | option_item_descriptions | high | investigation | OPINIT1: two help lines, at 200 x page + 2 x item and + 1 (CONFIG1@0x3785, @0x37a7). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xe4b8` | new_game_option_names | high | investigation | GSINIT: the setting's name (チュートリアル, 仲間, クローンモード, 周回イベント); no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x10fd1` | object_category_names | low | investigation | OBINIT's head: names of categories 1..4 (転移, 財宝 ...); no script reads them. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x11035` | place_full_names | high | investigation | Place full names, written by MPINIT beside each place's first map (MPINIT@0x0): the location label's second choice (FIELD@0x302..0x31e), DUNGEON (DUNGEON@0x32bd), DRAWBILL (DRAWBILL@0xb7). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x110fd` | place_names | high | investigation | FLINIT2 place short names (鎮守府迎撃広場 ...): the location label's last choice (FIELD@0x326), DUNGEON (DUNGEON@0x32e1), DRAWBILL (DRAWBILL@0xdb). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x111c5` | map_names | high | investigation | MPINIT map names: the location label GS[0x10fd0]'s first choice (FIELD@0x2de..0x2fa). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x115ad` | target_logic_names | high | investigation | GAINIT: the logic's name (ランダムに選んだ敵, 一番近い敵, …), each record's first write; FELLOWLOGIC@0x14f5 and SELLOGIC@0x1048 draw it. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x11995` | mob_speech_lines | med | investigation | MBINIT: two lines drawn over appearance (row, column) at column x 2 + j (FIELD@0x26ad..0x273c; SETMAPTEX@0x52c..0x66a). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x426d5` | battle_place_name | med | investigation | DUINIT: the battle's place name. Not saved: the battle rebuilds it. |
| `GS 0x44e4b` | item_names | high | investigation | ITINIT: the item's name (DRAWTIP@0x3de). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x45deb` | item_lines | high | investigation | ITINIT: the description's lines, columns 0..2 (DRAWTIP@0x3de). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x49c6b` | skill_level_names | high | investigation | SKINIT: each level's name (DRAWTIPCD@0x4ed, DRAWTIPSK, INFOSK). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x4bf93` | skill_level_lines | high | investigation | SKINIT: two description lines per level. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x505e3` | card_names | high | investigation | CDINIT: the card's name (DRAWTIPCD@0x3e1). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x509cb` | card_lines | high | investigation | CDINIT: two description lines (DRAWTIPCD@0x460). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x5119b` | gem_places | high | investigation | GMINIT: where the stone is (INFOGM@0xd51, @0x1069). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x51583` | gem_hint_lines | high | investigation | GMINIT: how the stone is found, up to four lines (INFOGM@0xdd0). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52523` | formation_names | med | investigation | FOINIT: the formation's name (基本陣形, …). No script indexes this base; it follows from the records' writes (FOINIT@0x5) and lies just before formation_texts. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52537` | formation_texts | high | investigation | FOINIT: 0 and 1 the description's lines, 2 and 3 group 1's raised and lowered stats, 4 and 5 group 2's; FELLOWFORM draws them (FELLOWFORM@0x1f00, @0x2280). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x525b8` | item_kind_names | high | investigation | AFINIT: kind names by class 1..4 (DRAWTIP@0x57a). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52658` | skill_group_names | high | investigation | AFINIT: the skill groups' names 1..8 (DRAWTIPSK@0x2f9). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52678` | card_group_names | high | investigation | AFINIT: the card effect groups' names 1..7 (DRAWTIPCD@0x534). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52698` | card_kind_names | med | investigation | AFINIT: the card kinds' names 1..7; no script reads them by this base. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x526a2` | race_names | med | investigation | AFINIT: the races' names 1..16. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x5271a` | item_class_names | med | investigation | INIT2: the item classes' names 1..4. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x5271f` | skill_kind_names | high | investigation | INIT2: the skill kinds' names 1..5 (DRAWTIPSK@0x2e2). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x52729` | arena_match_names | high | investigation | ARINIT: the match's or entrant's name. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x528b9` | arena_mission_names | high | investigation | MIINIT, by 7 x group + slot: the mission's name (348 records). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x533a9` | brothel_girl_names | high | investigation | HAINIT, by 100 x (brothel - 1) + entry: the girl's name (11 records). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x53539` | quest_names | high | investigation | QUINIT: the quest's name; an empty one is no quest (CHECKCONTRACT@0x82..0x90). 188 records. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x53921` | quest_clients | high | investigation | QUINIT: the client (DRAWBILL@0xf8). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x53d09` | quest_bill_lines | high | investigation | QUINIT: the bill's eight lines (DRAWBILL@0x133). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x55c49` | trade_fact_names | high | investigation | FCINIT: the fact's name; kind 2 facts take the item's. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xbba` | — | med | auto-shape | string-table (written by SN0000) |
| `0xbbe` | — | med | auto-shape | string-table (written by CHECKCONFIG) |
| `GS 0xbc1` | — | med | auto-shape | string-table (written by CONFIG) |
| `GS 0xc9e` | — | med | auto-shape | string-table (written by SC0220) |
| `GS 0xd7b` | — | med | auto-shape | string-table (written by CONFIG1) |
| `GS 0x348d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x348e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x348f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3490` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3491` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3492` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3493` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3494` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3495` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3496` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3497` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3498` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x3499` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x349f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a0` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a1` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a2` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a3` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a4` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a5` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a6` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a7` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34a8` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x34f1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34f9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34fa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34fb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34fc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34fd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34fe` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x34ff` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3500` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3501` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3502` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3503` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3504` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3505` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3506` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3507` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3508` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3509` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x350a` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x350b` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x350c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x350d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x350e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x350f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3510` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3511` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3512` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3513` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3514` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3515` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3516` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3517` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3518` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3519` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x351f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3520` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3521` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3522` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3523` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3524` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3525` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3526` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3527` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3528` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3529` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x352f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3530` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3531` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3532` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3533` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3534` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3535` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3536` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3537` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3538` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3539` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x353f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3540` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3541` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3542` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3543` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3544` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3545` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3546` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3547` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3548` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3549` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x354f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3550` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3551` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3552` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3553` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3554` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3555` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3556` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3557` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3558` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3559` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x355a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x355b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x355c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x355d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x355e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38dc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38dd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38de` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38df` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38e9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ea` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38eb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ec` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ed` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ee` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ef` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38f9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38fa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38fb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38fc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38fd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38fe` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x38ff` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3900` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3901` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3902` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3903` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3904` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3905` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3906` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3907` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3908` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3909` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x390f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3910` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3911` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3912` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3913` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3914` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3915` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3916` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3917` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3918` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3919` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x391f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3920` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3921` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3922` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3923` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3924` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3925` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3926` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3927` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3928` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3929` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x392f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3930` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3931` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3932` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3933` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3934` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3935` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3936` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3937` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3938` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3939` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x393f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3940` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3941` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3942` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3943` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3944` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3945` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3946` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3947` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3948` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3949` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x394f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3950` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3951` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3952` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3953` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3954` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3955` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3956` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3957` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3958` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3959` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395a` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395b` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395c` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395d` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395e` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x395f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3960` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3961` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3962` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3963` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3964` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3965` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3966` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3967` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3968` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3969` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x396a` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x396b` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x396c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x396d` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x396e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x396f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3970` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3971` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3972` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3973` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3974` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3975` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3976` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3977` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3978` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3979` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x397f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3980` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3981` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3982` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3983` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3984` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3985` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3986` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3987` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3988` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3989` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x398f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3990` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3991` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3992` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3993` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3994` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3995` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3996` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3997` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3998` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3999` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x399f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39a9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39aa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ab` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ac` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ad` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ae` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39af` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39b9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ba` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39bb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39bc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39bd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39be` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39bf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39c9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ca` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39cb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39cc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39cd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ce` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39cf` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39d9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39da` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39db` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39dc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39dd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39de` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39df` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39e9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ea` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39eb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ec` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ed` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ee` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ef` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f0` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f1` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f2` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f3` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f4` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f5` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f6` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f7` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f8` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39f9` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39fa` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39fb` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39fc` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39fd` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39fe` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x39ff` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a00` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a01` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a02` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a03` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a04` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a05` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a06` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a07` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a08` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a09` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a0f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a10` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a11` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a12` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a13` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a14` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a15` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a16` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a17` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a18` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a19` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a1f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a20` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a21` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a22` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a23` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a24` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a25` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a26` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a27` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a28` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a29` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a2f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a30` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a31` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a32` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a33` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a34` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a35` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a36` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a37` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a38` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a39` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a3f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a40` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a41` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a42` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a43` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a44` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a45` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a46` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a47` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a48` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a49` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a4f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a50` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a51` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a52` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a53` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a54` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a55` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a56` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a57` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a58` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a59` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a5f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a60` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a61` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a62` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a63` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a64` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a65` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a66` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a67` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a68` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a69` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a6f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a70` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a71` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a72` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a73` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a74` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a75` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a76` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a77` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a78` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a79` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7b` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7c` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a7f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a80` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a81` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a82` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a83` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a84` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a85` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3a86` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a87` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a88` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a89` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a8a` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a8b` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3a8c` | — | med | auto-shape | string-table (written by FAINIT) |
| `0x3a8d` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a8e` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a8f` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a90` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a91` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a92` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x3a93` | — | med | auto-shape | string-table (written by FAINIT) |
| `GS 0x4879` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x487f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4880` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4881` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4882` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4883` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4884` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4885` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4886` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4887` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4888` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4889` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x488f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4890` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4891` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4892` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4894` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4896` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4897` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4898` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x489a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x489c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x489d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x489e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48a9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48aa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48ab` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48ad` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48ae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48af` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48b0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x48b1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c6a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c6f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c70` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c71` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c77` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c82` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c84` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c85` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c89` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c8a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c8e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c8f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c94` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c98` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c99` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4c9f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ca9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4caa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cac` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cad` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cae` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cb9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cba` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cbb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cbd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cbf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cc9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ccb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ccc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ccf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cda` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cdc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cdd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cde` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cdf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ce9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ceb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ced` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cf9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4cfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d01` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d03` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d06` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d08` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d0c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d14` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d16` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d1c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d1e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d1f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d20` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d25` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d26` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d28` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d29` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d2a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d2b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d2c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d2e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d32` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d37` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d3c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d3e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d43` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d46` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d47` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d48` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d49` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d4e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d51` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d52` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d53` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d58` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d59` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d5a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d5b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d5c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d64` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d65` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d66` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d67` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d69` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d6a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d6b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d6c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d6d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d78` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d79` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d7b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d7f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d80` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d81` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d8d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d8e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4d98` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4da7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4db4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4db5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4db6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4db7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4db8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dba` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dbb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dbc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dc8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dc9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dca` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dcb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dcc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ddc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ddd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dde` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4ddf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4de0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dfa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4dfe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e11` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e24` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e37` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e3a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e3e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e40` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e43` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e4a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e4b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e4c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e4d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e4f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e50` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e54` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e55` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e56` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e57` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e5e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e5f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e60` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e72` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e73` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e74` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e75` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e76` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e77` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e7c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e7d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e7e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e86` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e87` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e88` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e8a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e8b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e8c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e90` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e91` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e92` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e93` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e95` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e96` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e97` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e9a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e9b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e9c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x4e9d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x7371` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7372` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7373` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7374` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7375` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7376` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7377` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7378` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7379` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x737f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7380` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7381` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7382` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7383` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7384` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7385` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7386` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7387` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7388` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7389` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x738f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7390` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7391` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7392` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7393` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7394` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7395` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7396` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7397` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7398` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7399` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x739a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x739f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x73a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x775d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x775e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x775f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7760` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7761` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7762` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7763` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7764` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7765` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7766` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7767` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7768` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7769` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x776f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7770` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7771` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7772` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7773` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7774` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7775` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7776` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7777` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7778` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7779` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x777f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7780` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7781` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7782` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7783` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7784` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7785` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7786` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7787` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7788` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7789` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x778f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7790` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7791` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7792` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7793` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7794` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7795` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7796` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7797` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7798` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7799` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x779f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77a9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77aa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77af` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77b9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ba` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77bb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77bc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77bd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77be` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77bf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77c9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ca` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77cb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77cc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77cd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ce` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77cf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77d9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77da` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77db` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77dc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77dd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77de` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77df` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77e9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ea` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77eb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ec` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ee` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ef` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77f9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77fa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77fb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77fd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77fe` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x77ff` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7800` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7802` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7803` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7804` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7805` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7806` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7807` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7808` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7809` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x780f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7810` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7811` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7812` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7813` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7814` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7815` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7816` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7817` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7818` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7819` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x781f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7820` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7821` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7822` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7823` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7825` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7826` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7827` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7828` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7829` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x782a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x782b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x782c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x782d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7843` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7844` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7845` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7846` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7847` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7848` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7849` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x784f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7850` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7852` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7853` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7854` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7855` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7857` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7858` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7859` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x785f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7861` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7862` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7863` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7864` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7865` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7866` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7867` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7868` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7869` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x786f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x8ae1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ae9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aeb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8af9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8afa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8afb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8afc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8afd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8afe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8aff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b00` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b01` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b02` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b03` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b04` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b05` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b06` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8b07` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ed2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ed3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ed4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ed5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8edc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8edd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ede` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8edf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ee9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8eea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8eeb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8eed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8eee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ef0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ef1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ef2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ef4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ef5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8efa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8efb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8efc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8efd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8efe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8eff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f04` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f05` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f06` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f07` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f08` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f09` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f0a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f0e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f0f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f11` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f12` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f18` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f19` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f1a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f1c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f22` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f23` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f25` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f26` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f27` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f28` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f29` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f2a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f2c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f2d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f2e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f2f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f30` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f31` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f32` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f33` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f34` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f35` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f36` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f37` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f38` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f39` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f3a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f3b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f3c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f3d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f40` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f41` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f42` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f4f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f50` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f51` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f52` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f53` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f54` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f55` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f56` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f57` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f58` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f59` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f5f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f60` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f61` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f62` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f63` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f64` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f65` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f66` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f67` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f68` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f69` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f6a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f6b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f6c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f6d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f6e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f72` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f73` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f74` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f75` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f76` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f77` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f78` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f79` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f7c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f7d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f7e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f7f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f80` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f81` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f82` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f83` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f86` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f87` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f88` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f90` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f91` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f92` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f93` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8f9f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fa9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fab` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8faf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fb9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fbb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fbc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fbd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fbe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fc2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fc3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fc4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fc5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fcc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fcd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fce` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fd6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fd7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fd8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fd9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fda` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fdb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fdc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fe6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fea` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8feb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fec` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fed` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fee` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fef` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ff0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ff4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ff5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ff6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ff7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8ffe` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8fff` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9000` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9001` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9008` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9009` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x900a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x900b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9012` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9013` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9014` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9015` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9016` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9017` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9018` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x901c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x901d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x901e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x901f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9020` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9026` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9027` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9028` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9029` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x902b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x902c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x902d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x902e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9030` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9031` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9032` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9033` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x903a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x903b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x903c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9044` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9045` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9046` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9047` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9049` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x904a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x904b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x904e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x904f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9050` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9051` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9053` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x9054` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0xb63d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb63e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb63f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb640` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb641` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb642` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb6a1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb6a2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb6a3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb705` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb706` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb707` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb708` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb709` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb769` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb76a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb76b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb76c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb76d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb76e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb831` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb832` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb833` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb834` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb835` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb836` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb837` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb895` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb896` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb897` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb898` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb899` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb8f9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb8fa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb8fb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb8fc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb8fd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb95d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb95e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb95f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb960` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb961` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb962` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb963` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb964` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb9c1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb9c2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb9c3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xb9c4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xba25` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xba89` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xba8a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xbaed` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xbaee` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xbaef` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xbaf0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xbaf1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc1f5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc1f6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc1f7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc1f8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc642` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc643` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc644` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc645` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc646` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc647` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc648` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc649` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc64a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc64b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc64c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc64d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc70a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc70c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc70d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc70e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc70f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7d9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7da` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc7db` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc89f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xc8a5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca2a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca2c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca2d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca2e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca2f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca30` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca31` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca32` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca33` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca34` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca35` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca36` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xca37` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcaf9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcafa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcafb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcbba` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcbbc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcbbe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcbc0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcbc2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc82` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc84` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc86` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc87` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc88` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc89` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc8a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc8b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc8c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc8e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcc90` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcd4a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcd4c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcd4e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcd50` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xce12` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xce13` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xceda` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcedb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcedc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcedd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfa9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfaa` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xcfab` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xddb2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xddb4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xddb6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xddb8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0xe4b9` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xe4c3` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xe4cd` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xe4ce` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0xe4d7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4d8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4d9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4da` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4db` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4dc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4de` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4df` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4e0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4e1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4e2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4e3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4ea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4f9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4fa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4fb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4fe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4ff` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe502` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe503` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe504` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe505` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe506` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe507` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe508` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe509` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe50a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe50c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe50d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe50e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe50f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe510` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe512` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe514` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe515` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe516` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe517` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe518` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe519` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe51f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe520` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe521` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe522` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe523` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe524` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe525` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe526` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe527` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe528` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe529` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe52a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe52b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe52c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe533` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe534` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe535` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe536` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe537` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe538` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe539` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe53a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe54f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe550` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe551` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe552` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe553` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe648` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe6cb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe751` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe756` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe75c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe7c5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe896` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe897` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8a0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8a3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8c4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8ca` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8cb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8ce` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8d0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8d6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8d7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8dc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8e2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8e3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8e8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8e9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8ee` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8ef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8f4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8f5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8fa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8fb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe900` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe901` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe906` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe90c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe90d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe912` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe913` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe936` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe972` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe973` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe978` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe979` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe97e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe97f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe984` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe985` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe98a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe990` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe991` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe996` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe99c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe99d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9ae` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9b4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9b5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9b8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9c6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9cc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9d2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9d8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9de` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9df` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9e5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9ea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9ee` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9f0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9f1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9f4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9f6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe9fa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea02` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea08` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea0e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea14` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea1a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea26` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea32` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea38` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea3e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea44` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea4a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea50` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea54` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea56` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea57` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea5a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea5c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea5d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea62` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea68` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea6e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea72` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea74` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea75` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea7a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea7b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea80` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea81` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea86` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea8c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea92` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea93` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea98` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea99` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea9e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xea9f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeaa4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeaaa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeab0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeab6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeabc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeac2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeaec` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeaf2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeaf8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeafe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb04` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb0a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb10` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb16` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb94` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb9a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb9b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeb9c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xeba8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xebac` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xebad` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xebae` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xebaf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf16a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf47c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7a0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7be` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xf7e2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xfa58` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xff3e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xff44` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xff7a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xff8c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10030` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10031` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10033` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10034` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10036` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10037` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10039` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1003f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10040` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10041` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10042` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10043` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10044` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10045` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10046` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10047` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10048` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10049` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1004f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10050` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10051` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10052` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10053` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10054` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10055` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10056` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10057` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10058` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10059` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1005f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10060` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10061` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10062` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10063` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10064` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10065` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10066` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10067` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10068` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10069` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1006f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10070` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10071` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10072` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10073` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10074` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10075` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10076` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10077` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10078` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10079` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1007a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1007b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1007c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1007d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1007e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1008b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1008c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1008d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1008e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x1008f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10090` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10091` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10092` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10093` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10094` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10095` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10096` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10be7` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10be8` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10be9` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0x10fd0` | — | med | auto-shape | string-table (written by FIELD) |
| `GS 0x10fd2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10fd3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10fd4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x10fd5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x11036` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11037` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11038` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11039` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1103a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1103b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1103c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1103d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1103e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11041` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11042` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11043` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11044` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11045` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11046` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11047` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11048` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11049` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1104a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1104b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1104c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1104e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1104f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11050` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11051` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11052` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11053` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11054` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11055` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11056` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11057` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11058` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11059` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1105a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1105b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1105c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1105e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1105f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11060` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11061` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11062` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11063` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11064` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11065` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11066` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11067` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11068` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11069` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1106a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1106d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1106e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1106f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11070` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11071` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11072` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11073` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11074` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11075` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11076` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11077` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1107f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11080` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11085` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11088` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1108a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1108b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1108c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1108f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11092` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11094` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11095` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11096` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11098` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1109b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110b9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110ba` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110bb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110bc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110bd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110be` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110bf` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110c7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110cc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110cd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110ce` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110cf` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110d8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x110fe` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x110ff` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11100` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11101` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11102` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11103` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11104` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11105` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11106` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11109` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110a` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1110f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11110` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11111` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11112` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11113` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11114` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11116` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11117` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11118` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11119` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111a` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1111f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11120` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11121` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11122` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11123` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11124` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11125` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11126` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11127` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11128` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11129` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112a` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1112f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11130` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11131` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11132` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11133` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11134` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11135` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11136` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11137` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11138` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11139` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113a` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1113f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11140` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11141` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11142` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11143` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11144` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11145` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11146` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11147` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11148` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1114b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1114c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1114d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1114e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1114f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11150` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11151` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11152` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11153` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11154` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11155` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11156` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11157` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11158` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11159` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115a` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115b` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115c` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115d` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115e` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x1115f` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11160` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11161` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11162` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x11163` | — | med | auto-shape | string-table (written by FLINIT2) |
| `GS 0x111d0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111d1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111d5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111d6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111da` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111df` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111e4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111e9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111ee` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111f3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x111f8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11207` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1120c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11211` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11216` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1121b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11220` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11225` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11226` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11227` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1122a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1122f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11230` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11234` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11239` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1123e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11248` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11249` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1124a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1124b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1124d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11252` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11253` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11254` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11255` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11257` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1127a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1127b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1127c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1127d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11284` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11285` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11286` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11287` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11288` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1128e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1128f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11290` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11291` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11292` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11298` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11299` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1129f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112a9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ac` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ad` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ae` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112b6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112b7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112b9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ba` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112bb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112bc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112bd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112be` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112bf` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112c5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ca` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112cb` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112cc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112cd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ce` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112cf` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112d9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112da` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112db` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112dc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112dd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112de` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112df` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112e0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112e1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112e2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112e4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112e5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112fc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112fd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112fe` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x112ff` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11300` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11301` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11302` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11303` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11304` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11305` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11306` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11307` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1130b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1130c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1130d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1130e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1130f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11310` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11311` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11312` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11313` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11314` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11315` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11316` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11317` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11318` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11319` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1131a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1131b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1131c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1131f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11320` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11321` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11322` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11324` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11325` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11326` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11327` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11328` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11329` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1132a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1132b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1132c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1132e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1132f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11330` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11331` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11342` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11344` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11345` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11346` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11347` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11349` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1134a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1134c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1134d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1134f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11350` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11351` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11353` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11355` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1137d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11383` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11387` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11389` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1138a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1138c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1138d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11393` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11399` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1139d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1139e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a2` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113a7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113ab` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113ac` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113ad` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113ae` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113b4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113b5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113b6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113b7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x113b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11446` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11447` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11448` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11449` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1144f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11450` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11451` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11452` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11453` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11454` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11455` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11456` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11457` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11458` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11459` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1145a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1145b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1145c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1145f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11482` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11483` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11484` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11485` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11486` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11487` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1148c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1148d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1148e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x1148f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11490` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11491` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11496` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11497` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x11498` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114a0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114a1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114aa` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ab` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ac` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ad` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ae` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114af` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114b4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114b5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114b6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114b7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114b8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114be` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114bf` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c3` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c4` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c5` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114c6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114dc` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114dd` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114de` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114df` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114e6` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114e7` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114e8` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114e9` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ea` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ec` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ed` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ee` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114ef` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114f0` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x114f1` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x115ae` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115af` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b0` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b2` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b3` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115b9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ba` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115bb` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115bc` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115bd` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115be` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c2` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c3` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c5` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115c8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115cc` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115cd` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ce` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115cf` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115d0` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115d1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115d6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115d7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e0` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e2` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e4` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e6` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e7` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e8` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115e9` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ea` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115eb` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ec` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ed` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ee` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ef` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115f1` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115fe` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x115ff` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11600` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11601` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11608` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11609` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1160a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11612` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1161c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1161d` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1161e` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1161f` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11620` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11676` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11677` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11678` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11679` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167a` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167b` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167c` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167d` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167e` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x1167f` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11680` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11681` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11682` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11683` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11684` | — | med | auto-shape | string-table (written by GAINIT) |
| `GS 0x11b2d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11b31` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11bef` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11bf1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11d7f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11e47` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x11e4d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1209f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x120a3` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x12167` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x12231` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x122f7` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1248b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1367f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x138d7` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1399f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1416f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14559` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14563` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14565` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1456b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14571` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14573` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14575` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1457b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1457d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1457f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14621` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14877` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14879` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1487d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14881` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14883` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1488d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1488f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14890` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14891` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14892` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14893` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14894` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14895` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14896` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14897` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14898` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14899` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1489a` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14def` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14df1` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14dfb` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14e0b` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14e0d` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14e0f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14e11` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x14e13` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x1542f` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x15431` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x15753` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x15759` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x178e7` | — | med | auto-shape | string-table (written by MBINIT) |
| `GS 0x4273c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4273e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4273f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42740` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42741` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42742` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42743` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42744` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42745` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42746` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42747` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42748` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42749` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4274f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42750` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42759` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4275c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4275d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4275e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4275f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42764` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42767` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42768` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42769` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4276a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4276b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4276c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4276d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4276f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42771` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42772` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42773` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42777` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42779` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4277b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4277e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4277f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42781` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42782` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42783` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4278c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4278d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4278e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4278f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4279b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4279c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4279d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4279e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4279f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427a2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x427e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42804` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42805` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42806` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42807` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42808` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42809` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4280a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4280e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4280f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42810` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42811` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42813` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42814` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42815` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42816` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42818` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42819` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4281a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4281b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42840` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42841` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42842` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42843` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42844` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42845` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42846` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42847` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42848` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42849` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4284a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4284b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4284c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4284d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42868` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42869` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4286a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4286b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42890` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42891` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42892` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42893` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42894` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4289a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4289b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4289c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4289d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4289e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428ab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428ac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428ad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428ae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428af` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428cc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428cd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x428f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42930` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42931` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42932` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42933` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42934` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4293a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4293b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4293c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4293d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42944` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42945` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42946` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42958` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42959` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4295a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4295b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x4295c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429a8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429a9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429aa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429b5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429b6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429b8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429b9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x429fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a02` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a03` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a04` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a20` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a21` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a2a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a34` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a5c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a66` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a67` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a68` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a69` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a6a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a6d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a6f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a70` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a74` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a75` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a76` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ab6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ab7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ac0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ac1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ac2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ac5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ac6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42aca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42acb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42acc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ade` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42adf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ae0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ae1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ae2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ae8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ae9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42af2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42af3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42af5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42af8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42afb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42afc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42afd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42afe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b05` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b08` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b0b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b0e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b11` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b14` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b24` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b26` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b27` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b28` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b2f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b30` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b37` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b38` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b47` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b59` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b5a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b5b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b5f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b61` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b63` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b66` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b67` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b69` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b6a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b6b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b74` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b75` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b76` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b77` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b84` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b85` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b87` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b8a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bbf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bc4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bc5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bc7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bc9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bf9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bfb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bfc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bfd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42bfe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c01` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c02` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c03` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c28` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c2f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c30` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c32` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c33` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c34` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c35` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c78` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c79` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c7a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c82` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c84` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c85` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c91` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c92` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c93` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c94` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c95` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c96` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c98` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c99` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42caa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cb9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cbd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cbe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cbf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cdc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42cdd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d18` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d19` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d1a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d1b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d1c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d22` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d23` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d24` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d25` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d42` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d43` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d91` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d92` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d9d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d9e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d9f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42da9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42daa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dab` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dac` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42daf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42db0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42db1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42db8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ddb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ddc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42de0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42de1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42de2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42de3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42de4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42deb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42dec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e08` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e09` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e12` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e13` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e14` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e15` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e1c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e3a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e3b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e3c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e58` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e5c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e9e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e9f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ea8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ea9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eaa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ead` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eb2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eb3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eb4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ec6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ec7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ec8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ec9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ed0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ed1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42edb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42edd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ee0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ee3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ee4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ee5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ee6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42eed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ef0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ef3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ef6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42ef9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42efc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f2f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f30` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f32` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f33` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f34` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f3b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f3c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f3d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f3e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f3f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f42` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f43` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f47` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f48` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f49` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f56` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f58` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44680` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44681` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44683` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44684` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44685` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44686` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44687` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44a6e` | — | med | auto-shape | string-table (written by CCINIT) |
| `GS 0x44a6f` | — | med | auto-shape | string-table (written by CCINIT) |
| `GS 0x44a70` | — | med | auto-shape | string-table (written by CCINIT) |
| `GS 0x44a71` | — | med | auto-shape | string-table (written by CCINIT) |
| `GS 0x44a72` | — | med | auto-shape | string-table (written by CCINIT) |
| `GS 0x44e4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e4e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e59` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e61` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e62` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e65` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e6e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44e9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ea9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ee9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44eea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f25` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f29` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f2a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f39` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44f7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fdd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fde` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fe9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44feb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fee` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44fef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ff0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x44ff1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45040` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45041` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45043` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45044` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45045` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45046` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45049` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4504a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4504f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45050` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45051` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45052` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45055` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45056` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45059` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4505f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45061` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45062` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45064` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45065` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45066` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45067` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45068` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45069` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4506f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45070` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45071` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x450a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45233` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45265` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45266` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45268` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45269` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4526f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45271` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45272` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45273` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45274` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45275` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45276` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45277` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45278` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45296` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45297` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45298` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4529f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x452ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45300` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45301` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45302` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4530f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45310` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45311` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45312` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4532c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4532d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4532e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4532f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45330` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45331` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45332` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45333` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45334` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45335` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45336` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45338` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45339` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4533a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4535e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4535f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45360` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45362` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45363` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45364` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45365` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45366` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45367` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45368` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45369` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4536a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4536b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4536c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45390` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45391` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45392` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45393` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45394` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45395` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45396` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45397` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45398` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45399` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4539a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4539b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4539c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4539d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4539e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453ce` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x453ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45400` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45401` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45402` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45426` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45427` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45428` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4542f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45430` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45431` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45432` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45458` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45459` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4545a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4545b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4545c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4545d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4545e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4548a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4561b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4561c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4561d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4561e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4561f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45620` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45621` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45622` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45624` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45625` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45626` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45628` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45629` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4567e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4567f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45680` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45682` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45684` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45685` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45686` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45687` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45688` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45689` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4568f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45690` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45691` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45692` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45693` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45694` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x456e2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a66` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a69` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a6a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a6d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a72` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a76` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45a7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45aca` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45acb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45acc` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45acd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45ace` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45acf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45ad0` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45ad1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45ad2` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45ad3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45ad4` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x45ad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45ad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b2e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b31` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b32` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b35` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b92` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b96` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45b98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bf6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bf7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bf8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bf9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bfa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45bfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45c5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45cbe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45def` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45df0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45df3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45df4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45df7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45df8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45dfb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45dfc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45dff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e00` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e13` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e20` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e28` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e34` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e40` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e70` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45e77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f8d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f91` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f95` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45f9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x45fa0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4604b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4604c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4604f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46050` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46053` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46054` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46057` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46058` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4605b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4605c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4605f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46060` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46063` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46064` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46067` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46068` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4610f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46127` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46128` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4612b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4612c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46137` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46138` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4613b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4613c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4613f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46140` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4614b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4614c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4614f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46150` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46153` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46154` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4615f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46160` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46163` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46164` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46167` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46168` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46173` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46178` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4617b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4617c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46187` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46188` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4618b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4618c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4618f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46190` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4619b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4619c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4619f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x461a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4629f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x462b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4642f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46433` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46437` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4643b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4643f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46443` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46447` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4644b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4644f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46453` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46457` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4645b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4645f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46463` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46467` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4646b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4646f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46473` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46477` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4647b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4647f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46483` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x465ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46600` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46603` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46604` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46607` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46608` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4660f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46610` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46613` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46614` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46617` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46618` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4661b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4661c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4662b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4662f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46637` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4663b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4663f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46643` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46647` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4664b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4664f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46653` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46657` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4665b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4665f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46663` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46667` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4666b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4666f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46673` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46677` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4667b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4667f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4674f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46750` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46d8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e68` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e77` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e7b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e7f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e83` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e90` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46e9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f17` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f1b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f1c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f1d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f27` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f30` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46f74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fe0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fe3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fe4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fe5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46feb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ff0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ff7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ff8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ffb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46ffc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x46fff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47004` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47007` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4700b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4700f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47013` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47014` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47017` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47018` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4701b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4701f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47020` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47023` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47024` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47027` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47028` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4702b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4702c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x470ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47100` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4716f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47170` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47173` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47174` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47175` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4717b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4717f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47180` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47187` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47188` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4718b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4718f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47190` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47197` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4719b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4719c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4719f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x471a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47238` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4723b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4723c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4723d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4723f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47243` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47247` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4724b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4724f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47250` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47253` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47257` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47258` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4725b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4725f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47263` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47267` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4726b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4726c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4726f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47270` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x472ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47300` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47303` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4730b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4730c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4730f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47313` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47317` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47318` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4731b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4731f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47323` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47324` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47327` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4732b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4732c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4732f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47333` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47334` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47337` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47338` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473cf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473d3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473d7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473df` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473e0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473e3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473ef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473f3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473f7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473fb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x473ff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47400` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47403` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47404` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47407` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47408` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4748f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47490` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47493` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47494` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47495` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47497` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4749b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4749c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4749f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474bf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474c3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x474c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47557` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47558` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4755b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4755c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4755d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4755f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47563` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47567` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47568` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4756b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4756f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47570` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47573` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47577` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4757b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4757c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4757f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47583` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47587` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4758b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4758c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4758f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47590` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4761f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47620` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47624` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47625` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4762b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4762c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4762f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47630` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47634` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47637` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47638` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x476e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x476e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d2b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d2c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d2d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d2f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d33` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d37` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d38` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d3b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d3c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d3f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d43` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d47` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d4b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d4f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d53` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d60` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47d64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eb8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ebb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ebc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ebd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ebf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ec0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ec3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ec7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ec8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ecb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ecf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ed3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ed7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ed8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47edb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47edc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47edf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ee3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ee7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eeb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ef0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ef3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ef4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47ef7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47efb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47eff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47f03` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47f07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47f0b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x47f0f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ccb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ccc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ccd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ccf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cd3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cd4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cd7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cd8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cdb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cdc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48cdf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ce0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ce3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ce4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e58` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e5d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e5f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e63` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e64` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e67` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e6b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e6c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e6f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e73` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e87` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e8b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e8c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e8f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e93` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e94` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e97` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48e9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ea0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48eaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fe7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fe8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48feb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fef` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ff3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ff4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ff7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ff8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ffb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48ffc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x48fff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49000` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49003` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49007` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4900b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4900c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4900f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49013` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49017` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49018` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49177` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49178` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4917b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4917c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4917d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4917f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49183` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49184` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49187` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4918b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4918c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4918f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49193` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49194` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x491bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49307` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4930b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4930c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4930d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4930f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49310` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49313` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49314` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49317` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49318` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4931b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4931c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4931f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49320` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49497` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49498` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4949b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4949c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4949d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4949f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494a7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x494ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49627` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49628` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4962b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4962c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4962d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4962f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49630` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49633` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49634` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49637` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49638` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4963b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x4963c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x497b7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x497b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x49c7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49c98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ca1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49caa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49caf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ccb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ccc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ccd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ccf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cdc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ce9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ceb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ced` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49cfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ff8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ff9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ffa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ffb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ffc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ffd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49ffe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x49fff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a000` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a001` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a002` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a003` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a004` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a005` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a006` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a007` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a008` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a009` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a00f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a010` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a011` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a012` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a013` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a014` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a015` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a016` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a017` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a018` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a019` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a01f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a020` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a021` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a022` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a023` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a024` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a025` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a026` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a027` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a028` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a029` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a02f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a030` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a031` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a032` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a033` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a034` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a035` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a036` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a037` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a038` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a039` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a03f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a040` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a041` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a042` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a043` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a044` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a045` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a046` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a047` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a048` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a049` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a04f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a050` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a051` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a052` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a053` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a054` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a055` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a056` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a057` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a058` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a059` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a05a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a06d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a06e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a06f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a070` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a071` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a072` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a073` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a074` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a075` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a0ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a100` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a101` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a102` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a103` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a104` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a105` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a106` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a107` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a108` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a109` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a10f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a110` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a111` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a112` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a113` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a114` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a115` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a116` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a117` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a118` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a119` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a11f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a120` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a12f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a130` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a131` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a132` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a133` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a134` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a135` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a136` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a137` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a138` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a139` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a13a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a13b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a160` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a161` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a162` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a163` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a164` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a165` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a166` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a167` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a168` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a169` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a16f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a170` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a171` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a172` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a173` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a174` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a175` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a176` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a177` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a178` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a179` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a17f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a180` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a181` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a182` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a183` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a214` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a215` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a216` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a217` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a218` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a219` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a21f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a220` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a221` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a222` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a223` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a224` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a225` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a2ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a300` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a301` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a302` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a303` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a304` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a305` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a306` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a37c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a37d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a37e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a37f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a380` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a381` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a382` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a383` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a384` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a385` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a386` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a387` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a388` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a389` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a38f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a390` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a391` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a392` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a393` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a394` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a395` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a396` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a397` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a398` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a399` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a39f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a3fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a403` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a40c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a40d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a40e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a40f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a410` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a411` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a412` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a413` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a414` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a700` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a701` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a702` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a703` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a704` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a705` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a706` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a707` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a708` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a709` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a70f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a710` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a711` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a712` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a713` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a714` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a715` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a716` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a717` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a718` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a719` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4a71a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aa9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaa8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaa9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aab0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aabb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aabc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aabd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aabe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aabf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aac9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aacb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aacc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aacd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aace` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aacf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aad9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aada` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aadb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aadc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aadd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aade` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aadf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aae9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aafa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aafb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aafc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aafd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aafe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aaff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ab9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4aba9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4abe3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ae61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfe1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfe3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfe5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfe7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4bfff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c011` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c013` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c015` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c017` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c019` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c01b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c01d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c01f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c021` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c023` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c025` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c027` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c029` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c02b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c02d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c02f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c031` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c033` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c035` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c037` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c039` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c03b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c03d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c03f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c041` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c043` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c045` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c047` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c049` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c04b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c04d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c04f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c051` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c053` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c055` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c057` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c059` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c05b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c05d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c05f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c061` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c063` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c065` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c067` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c069` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c06b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c06d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c06f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c071` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c073` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c075` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c077` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c079` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c07b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c07d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c07f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c081` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c083` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c085` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c087` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c089` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c08b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c08d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c08f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c091` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c093` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c095` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c097` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c099` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c09b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c09d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c09f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c0b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c6ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c701` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c703` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c705` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c707` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c709` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c70b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c70d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c70f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c711` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c713` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c715` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c717` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c719` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c71b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c71d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c71f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c721` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c723` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c725` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c727` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c729` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c72b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c72d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c72f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c731` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c733` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c735` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c737` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c739` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c73b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c73d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c73f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c741` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c743` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c745` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c747` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c749` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c74b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c74d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c74f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c751` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c753` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c755` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c757` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c759` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c75b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c75d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c75f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c761` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c763` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c765` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c767` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c769` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c76b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c76d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c76f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c771` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c797` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c799` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c79b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c79d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c79f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c7a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c7a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c7a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c7a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c815` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c817` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c819` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c81b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c81d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c81f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c821` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c823` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c825` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c827` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c829` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c82b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c82d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c82f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c831` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c833` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c835` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c837` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c839` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c83b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c83d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c83e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c83f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c840` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c841` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c842` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c843` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c844` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c845` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c846` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c847` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c848` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c849` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c84a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c84b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c84d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c84f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c850` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c851` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c852` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c853` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c854` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c855` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c856` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c857` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c858` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c859` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c85a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c85b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c85c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c85d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c85f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c861` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c863` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c865` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c867` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c869` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c86b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c86d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c86f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c871` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c873` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c874` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c875` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c876` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c877` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c878` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c879` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c87f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c880` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c881` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c883` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c884` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c885` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c886` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c887` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c888` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c889` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c88f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c890` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c891` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c892` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c893` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c895` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c897` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c899` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c89b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c89d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c89f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c8fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c911` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c913` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c915` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c917` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c919` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c91b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c91d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c91f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c921` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c923` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c925` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c927` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c928` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c929` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c92f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c930` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c931` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c932` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c933` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c934` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c97d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c97f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c981` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c983` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c984` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c985` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c986` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c987` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c988` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c989` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c98f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c991` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c993` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c995` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c997` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c999` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c99b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c99d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c99f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4c9c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cae5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cae7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cae9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cafb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cafd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4caff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cb01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cb03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cb05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cb07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cc9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cca9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ccca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cddb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cddc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cddd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cddf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cde9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cded` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cdfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ce9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cea9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cead` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cec3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ced5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ced6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ced7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ced8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ced9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ceda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cedb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cedc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cedd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cede` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cedf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4cee6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4d4f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbe1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbe3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbe5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbe7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbe9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dbf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dc9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dca1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dca3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dca5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dca7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dca9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dccb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dccd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dccf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcdb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcdd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcdf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dce1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dce3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dce5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dce7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dce9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dceb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dced` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dcff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd61` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd62` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd63` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd64` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd67` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd70` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd91` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd94` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd97` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dd9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dda9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddaa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddbd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddc9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddcc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddcd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddcf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddd9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddda` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dddb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dddc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dddd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddde` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dddf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dde9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddeb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4dded` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddf9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddfa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddfb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddfc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddfd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddfe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4ddff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de00` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de01` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de02` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de03` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de04` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de05` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de06` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de07` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de08` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de09` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de0f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de10` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de11` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de12` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de13` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de14` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de15` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de16` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de17` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de18` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de19` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de27` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de28` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de29` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de32` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de35` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de36` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de37` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de38` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de39` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de52` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de58` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de5f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de60` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4de84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e2ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e300` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e301` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e302` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e303` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e304` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e305` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e306` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e307` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e308` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e309` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e30f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e310` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e311` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e312` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e313` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e314` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e327` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e328` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e329` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e32f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e330` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e331` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e332` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e333` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e334` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e335` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e336` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e337` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e338` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e339` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e33f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e340` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e341` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e342` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e343` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e344` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e345` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e346` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e347` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e348` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e349` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e34f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e350` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e351` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e352` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e353` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e354` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e355` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e356` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e357` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e358` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e359` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e35f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e360` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e361` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e362` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e363` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e364` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e365` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e366` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e367` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e368` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e369` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e36f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e370` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e371` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e372` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e373` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e374` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e375` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e376` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e377` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e378` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e379` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e37f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x4e380` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x505e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505fc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x505ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50600` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50601` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50602` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50603` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50604` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50605` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50606` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50607` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50608` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50609` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5060f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50610` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50611` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50612` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50613` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50614` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50615` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50616` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50617` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50618` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50619` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5061f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50620` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50621` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50622` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50623` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50624` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50625` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50626` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50627` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50628` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50629` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5062f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50630` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50631` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50632` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50633` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50634` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50635` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50636` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50637` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50638` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50639` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5063f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50640` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50641` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50642` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50643` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50648` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50649` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5064a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5065c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5065d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5065e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50670` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50671` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50672` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50684` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50685` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50686` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50698` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50699` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5069a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x506c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50710` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50711` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50712` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50713` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50714` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50715` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50716` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50717` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50718` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50719` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5071f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50720` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50721` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50722` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50723` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50724` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50725` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50726` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50727` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50728` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50729` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5072f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50730` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50731` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50732` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50733` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50734` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50735` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50736` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50737` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50738` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50739` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5073f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50740` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50741` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50742` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50743` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50744` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50745` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50747` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50748` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50749` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5074f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50750` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50752` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50753` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50754` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50755` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5075f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50760` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50774` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50775` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50776` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50779` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5077a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5077b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50788` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50789` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5078a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5079c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5079d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5079e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x507f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50800` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50801` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50802` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50803` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50804` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5080a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5080b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5080c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5080d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5081e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5081f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50828` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50829` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5082a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5082b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5082c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5082d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50832` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50833` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50834` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5083c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5083d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5083e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50841` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50842` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50843` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50846` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50847` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50848` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5084b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5084c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5084d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50850` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50851` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50852` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50855` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50856` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50857` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5085a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5085b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5085c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5085f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50860` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50861` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50864` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50865` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50866` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50869` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5086a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5086b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5086e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5086f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50870` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50871` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50873` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50874` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50875` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50876` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50877` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50878` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50882` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50883` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50884` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50885` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50886` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50887` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50888` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50889` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5088a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5088f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50890` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50891` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50892` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50893` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50894` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50895` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508a9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508aa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508af` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508b9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508bb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508bc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508bd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508be` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508bf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508c8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508cb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508cc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x508f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50904` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50905` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50906` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50907` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50908` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50909` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5090f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50910` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50911` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50912` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50913` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50914` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50915` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50916` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50917` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50918` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50919` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5091a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5091c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5091d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5091e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5091f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50920` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50921` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50922` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50923` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50924` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50925` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50926` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50927` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50928` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50929` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5092f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50930` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50931` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50934` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50935` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50936` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50937` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50938` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50939` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5093f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50940` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50941` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50942` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50943` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50944` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50945` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50946` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50947` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50968` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50969` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5096f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50970` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50972` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50973` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50974` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50975` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50976` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50977` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50978` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50979` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5097a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5097c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5097d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5097e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5097f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50980` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50981` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50982` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50983` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50984` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50986` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50987` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50988` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50989` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5098a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5098b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5098c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5098d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5098e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50990` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50991` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50992` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50993` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50994` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50995` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50996` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50997` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50998` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50999` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509cd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509ce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509cf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509d1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509d3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509fb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x509ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a01` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a03` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a05` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a21` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a31` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a3b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a63` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a98` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50a9a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50abd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50abe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50abf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ac0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ac1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ac2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ae5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ae6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ae7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ae8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ae9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50aea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b10` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b12` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b36` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b38` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b3a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50b86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c31` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c33` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c35` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c37` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c39` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c3b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c63` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c97` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c99` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50c9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ca1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ca3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ca5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ca9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50caf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cb9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cbb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cbd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cc1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cc3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cc5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ced` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cf9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cfa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cfb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50cfc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d16` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d18` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d1a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d3d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d3e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d3f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d40` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50d92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50da6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50db5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50db6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50db7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50db8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50db9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dcb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dcc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dcd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ddd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50dde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ddf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50de0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50de1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50de2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50df6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e05` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e06` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e07` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e08` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e0a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e0c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e0e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e1b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e1d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e1f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e41` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e42` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e43` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e44` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50e9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ea5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ea7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ea9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eaf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eb1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eb3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eb9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ebb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ebd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ec3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ec5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ec7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ecd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ecf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ed1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ed7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ed9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50edb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ee1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ee3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ee5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ee7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eeb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50eef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ef1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ef3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50ef5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f09` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f0b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f0d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f0f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f11` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f13` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f15` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f17` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f19` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f23` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f25` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f27` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f29` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f2b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f2d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f2f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f45` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f46` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f47` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f48` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f49` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f4f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f50` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f51` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f52` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f53` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f54` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f55` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f56` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f57` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f58` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f59` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f5f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f60` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f61` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f62` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f63` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f64` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f65` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f66` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f67` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f68` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f69` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f6f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f70` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f71` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f72` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f73` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f74` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f75` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f76` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f77` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f78` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f79` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f7f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f80` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f81` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f82` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f83` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f84` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f85` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f86` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f87` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f88` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f89` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f8f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f90` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f91` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f92` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f93` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f94` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f95` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f96` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f9b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f9c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f9d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f9e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50f9f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fa9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50faa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fab` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fac` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fad` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fae` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50faf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fb9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fba` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fbb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fbc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fbd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fbe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fbf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fc9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fca` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fcb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fcc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fcd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fce` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fcf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fd9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fda` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fdb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fdc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fdd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fde` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fdf` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fe9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50feb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x50fec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5100d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5100f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51011` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51013` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51015` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51017` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51019` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5101b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5101d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5101f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51021` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51023` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51025` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51027` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51029` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5102b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5102d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5102f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51031` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51033` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51035` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51037` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51039` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5103d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5103f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51041` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51043` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51045` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51047` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51049` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5104b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5104d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5104f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51051` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51053` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51055` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51057` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51059` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5105b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5105c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5105d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5105f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51061` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51063` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51065` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51067` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5106d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5106f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51071` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51073` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51075` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51077` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51079` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5107b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5107d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5107f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51081` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51082` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51083` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51085` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51086` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51087` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51088` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51089` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5108a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5108b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5108c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5108d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5108f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51090` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51091` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51093` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510d5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510d6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510d7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510d8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510d9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510da` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510db` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510dc` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510dd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510de` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510df` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510e9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ea` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510eb` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ec` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ed` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ee` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ef` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f0` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f1` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f2` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f3` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f4` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f5` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f6` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f7` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f8` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510f9` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510fa` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510fd` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510fe` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x510ff` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51100` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51101` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51102` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51103` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51104` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51105` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51106` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51107` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51108` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51109` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5110a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5110b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5110c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5110d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5110e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51111` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51112` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51113` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51114` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51115` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51116` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51117` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51118` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51119` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5111f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51120` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51121` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51122` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51125` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51126` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51127` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51128` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51129` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112a` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112b` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112c` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112d` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112e` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5112f` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51130` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51131` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51132` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51133` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51134` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51135` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51136` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51137` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x51138` | — | med | auto-shape | string-table (written by CDINIT) |
| `GS 0x5119c` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5119d` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5119e` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5119f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511a9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511aa` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ab` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ac` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ad` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ae` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511af` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511b9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ba` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511bb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511bc` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511bd` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511be` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511bf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511c9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ca` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511cb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511cc` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511cd` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ce` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511cf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511d9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511da` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511db` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511dc` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511dd` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511de` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511df` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511e9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ea` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511eb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ec` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ed` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ee` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ef` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f0` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f1` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f2` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f4` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f5` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f6` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f8` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511f9` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511fa` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511fc` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511fd` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511fe` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x511ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51587` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5158b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5158f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51593` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51597` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5159b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5159f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515a3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515a7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515ab` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515ac` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515af` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515b3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515b7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515bb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515bf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515c3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515c7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515cb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515cf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515d3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515d7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515db` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515df` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515e3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515e7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515eb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515ef` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x515ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51603` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51607` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5160b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5160f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51613` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51617` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5161b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5161f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51623` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51627` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5162b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5162f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51633` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51637` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5163b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5163f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51643` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51647` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5164b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5164f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51653` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51657` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5165b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5165f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51663` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51667` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5166b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5166f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51673` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51677` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5167b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5167f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51683` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51687` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5168b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5168f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51693` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51697` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5169b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5169f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516a3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516a7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516ab` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516af` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516b3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516b7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516bb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516bf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516c3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516c7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516cb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516cf` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516d3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516d7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516db` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516df` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516e3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516e7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516eb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516ef` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516f3` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516f7` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516fb` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x516ff` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51703` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51704` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51707` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5170b` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x5170f` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x51713` | — | med | auto-shape | string-table (written by GMINIT) |
| `GS 0x52524` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52525` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52526` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52527` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52528` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52529` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5252a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5252b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5252c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5252d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52532` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5253d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5253e` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5253f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52541` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52543` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52544` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52545` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52546` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52547` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52548` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52549` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5254a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5254b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5254c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5254d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5254f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52550` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52551` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52552` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52553` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52554` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52555` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52556` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52557` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52558` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52559` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5255a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5255b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5255d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5255e` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5255f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52560` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52561` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52563` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52564` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52565` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52566` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52567` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52569` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5256a` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5256b` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5256c` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5256d` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x5256f` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52571` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52573` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52575` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52577` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52591` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52592` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52593` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52595` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x52596` | — | med | auto-shape | string-table (written by FOINIT) |
| `GS 0x525d9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525da` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525db` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525dc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525dd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525de` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525df` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525e9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525ea` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525f9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525fa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525fb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525fc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525fd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525fe` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x525ff` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52600` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52601` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52602` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52603` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52604` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52605` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52606` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52619` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5261a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5261b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52639` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5263f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52659` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5265f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52660` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52679` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5267f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x52699` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269a` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269b` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269c` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269d` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5269f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526a9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526aa` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526ab` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526ac` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526ad` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526ae` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526af` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b7` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b8` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526b9` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526ba` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526bb` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526bc` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526bd` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526be` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x526bf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0x5271b` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x5271c` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x5271d` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x5271e` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x52720` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x52721` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x52722` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x52723` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x52724` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x5272a` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5272b` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5272c` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5272d` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5272e` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5272f` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52730` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52731` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52732` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52733` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52734` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52735` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52736` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52737` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52738` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52739` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273a` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273b` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273c` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273d` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273e` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5273f` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52740` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52741` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52742` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52743` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52744` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52745` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52746` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52747` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52748` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52749` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5274a` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5278e` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5278f` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52790` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52791` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52792` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52793` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52794` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52795` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52796` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52797` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52798` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52799` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279a` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279b` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279c` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279d` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279e` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x5279f` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a0` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a1` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a2` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a3` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a4` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a5` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527a6` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f2` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f3` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f4` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f5` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f6` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f7` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f8` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527f9` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527fa` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527fb` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527fc` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527fd` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527fe` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x527ff` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52800` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52801` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52802` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x52803` | — | med | auto-shape | string-table (written by ARINIT) |
| `GS 0x528c0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x528c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x528ce` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x528d5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x528dc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b7c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b7d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b7e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b7f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b80` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b81` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b82` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b83` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b85` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b86` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b87` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b88` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b89` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b8f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b90` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b91` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b92` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b93` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b94` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b95` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b96` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b97` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b98` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b99` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52b9f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ba9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52baa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bad` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bae` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52baf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bb9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bba` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bbb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bbc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bbd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bbe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bbf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bc9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bcb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bcc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bcd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bce` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bcf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bd9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bda` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bdb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bdc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bdd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bde` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bdf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52be9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52beb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bec` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bee` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bf9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bfa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bfb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bfc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bfd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bfe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52bff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c00` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c01` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c02` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c03` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c04` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c05` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c06` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c07` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c08` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c09` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c0f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c10` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c11` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c12` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c13` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c14` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c15` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c16` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c17` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c18` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c19` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c1f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c20` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c21` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c22` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c23` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c24` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c25` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c26` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c27` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c28` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c29` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c2f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c30` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c31` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c32` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c33` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c34` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c35` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c36` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c37` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52c38` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e38` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e39` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e3f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e40` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e41` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e42` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e43` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e44` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e45` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e46` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e47` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e48` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e49` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e4f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e50` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e51` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e52` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e53` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e54` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e55` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e56` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e57` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e58` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e59` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e5f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e60` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e61` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e62` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e63` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e64` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e65` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e66` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e67` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e68` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e69` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e6f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e70` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e71` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e72` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e73` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e74` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e75` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e76` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e77` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e78` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e79` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e7f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e80` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e81` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e82` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e83` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e93` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e94` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e95` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e96` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e97` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e98` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e99` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52e9f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ea9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eaa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ead` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eae` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eaf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eb9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eba` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ebb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ebc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ebd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ebe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ebf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52ec9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x52eca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x533aa` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533ab` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533ac` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533ad` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533ae` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533af` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533b0` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x533b1` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x5340e` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x5340f` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x53410` | — | med | auto-shape | string-table (written by HAINIT) |
| `GS 0x5353a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5353b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5353c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5353d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5353e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5353f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53540` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53541` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53542` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53543` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53544` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53545` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53546` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53547` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53548` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53549` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5354a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5354b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5354c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5354d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53550` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53551` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53552` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53553` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53554` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53555` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53556` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53557` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53558` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53559` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5355a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5355b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5359e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5359f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a0` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a7` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a8` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535a9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535aa` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535ab` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x535ac` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53602` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53603` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53604` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53605` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53606` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53607` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53608` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53609` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5360f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53610` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53611` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53612` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53613` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53614` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53615` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53616` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53617` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53618` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53619` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5361f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53620` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53621` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53622` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53623` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53624` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53625` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53666` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53667` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53668` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53669` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5366f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53670` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53671` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53672` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53673` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53674` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53675` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53676` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53677` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53678` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53679` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5367f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53680` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53681` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53682` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53683` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53684` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53685` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53686` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53687` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53688` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53689` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5368f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53690` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53691` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53692` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53693` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53694` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53695` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53696` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53697` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536ca` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536cb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536cc` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536cd` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536ce` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536cf` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d0` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x536d5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5372e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5372f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53730` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53731` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53732` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53733` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53734` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53735` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53736` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53737` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53738` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53739` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5373f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53740` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53741` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53742` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53743` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53744` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53745` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53792` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53793` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53794` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53795` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53796` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53797` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53798` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53799` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5379f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x537a0` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x537a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x537a2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x537a3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53922` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53923` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53924` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53925` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53926` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53927` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53928` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53929` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5392f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53930` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53931` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53932` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53933` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53934` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53935` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53938` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53939` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5393f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53940` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53941` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53942` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53943` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53986` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53987` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53988` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53989` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x5398f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53990` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53991` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53992` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53993` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53994` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ea` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539eb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ec` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ed` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ee` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ef` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f0` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f7` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f8` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539f9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539fa` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539fb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539fc` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539fd` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539fe` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x539ff` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a00` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a01` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a02` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a03` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a04` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a05` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a06` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a07` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a08` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a09` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a0a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a0b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a0c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a0d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a4e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a4f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a50` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a51` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a52` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a53` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a54` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a55` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a56` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a57` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a58` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a59` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a5f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a60` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a61` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a62` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a63` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a64` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a65` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a66` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a67` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a68` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a69` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a6f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a70` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a71` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a72` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a73` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a74` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a75` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a76` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a77` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a78` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a79` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53a7f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab7` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab8` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ab9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53aba` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53abb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53abc` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53abd` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b16` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b17` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b18` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b19` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b1f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b20` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b21` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b22` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b23` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b24` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b25` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b26` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b27` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b28` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b29` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b2a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b2b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b2c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b2d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b7f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b80` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b81` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b82` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b83` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b84` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b85` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b86` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b87` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b88` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b89` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b8a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53b8b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d11` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d12` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d13` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d14` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d15` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d16` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d17` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d18` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d19` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d1f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d21` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d22` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d23` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d24` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d25` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d26` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d27` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d29` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d2f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d30` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d31` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d32` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d33` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d34` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d35` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d36` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d37` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d38` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d39` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d3f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d40` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d41` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d42` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d43` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d44` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d45` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d46` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d47` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d48` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d49` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d4f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d50` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d51` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d52` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d53` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d54` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d55` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d56` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d57` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d59` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d5f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d60` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d61` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d62` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d63` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d64` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d65` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d66` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d67` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d68` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d69` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d6f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d70` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d71` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d72` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d73` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d74` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d75` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d76` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d77` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d78` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d79` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7e` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d7f` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d81` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d82` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d83` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d89` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d8a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d8b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d91` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d92` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d99` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53d9a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53da1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53da2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53da3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53da4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53da9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53daa` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dab` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dc9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dca` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dcb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dcc` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dcd` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dd9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dda` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ddb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ddc` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de2` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de3` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de4` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de5` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de6` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de7` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53de9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dea` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53deb` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dec` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53ded` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53dee` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53df1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53df9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e01` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e02` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e03` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e04` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e09` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e0a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e0b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e0c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e0d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e11` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e12` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e13` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e14` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e15` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e19` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e1a` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e1b` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e1c` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x53e1d` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54031` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54039` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54041` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54049` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54051` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54059` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54061` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54069` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54071` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54079` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54081` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54089` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54091` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54099` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x540a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54351` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54359` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54361` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54369` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54371` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54379` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54381` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54389` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54391` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54399` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543a9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543b1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543b9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543c1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543c9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543d1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543d9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543e1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543e9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543f1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x543f9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54401` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54409` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54411` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54419` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54421` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54429` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54431` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54439` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54441` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54449` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54451` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54459` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54461` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54469` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54671` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54679` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54681` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54689` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54691` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54699` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546a9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546b1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546b9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546c1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546c9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546d1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546d9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546e1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546e9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546f1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x546f9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54701` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54709` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54711` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54719` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54721` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54729` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54731` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54739` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54741` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54749` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54751` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54759` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54761` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54769` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54771` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54779` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54781` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54789` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54791` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54799` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547a9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547b1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547b9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547c1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547c9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547d1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547d9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547e1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547e9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547f1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x547f9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54991` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54999` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549a1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549a9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549b1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549b9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549c1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549c9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549d1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549d9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549e1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x549e9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cb1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cb9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cc1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cc9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cd1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cd9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54ce1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54ce9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cf1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54cf9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d01` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d09` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d11` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d19` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d21` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d29` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d31` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d39` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d41` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d49` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d51` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d59` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d61` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54d69` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54fd1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54fd9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54fe1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54fe9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54ff1` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x54ff9` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55001` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55009` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55011` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55019` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55021` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55029` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55031` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55039` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55041` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55049` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55051` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55059` | — | med | auto-shape | string-table (written by QUINIT) |
| `GS 0x55c4c` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c4d` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c4e` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c54` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c55` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c56` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55c57` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cae` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55caf` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cb8` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cb9` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cba` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cc2` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cc3` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cc4` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ccc` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ccd` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cce` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cd6` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cd7` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55cd8` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ce0` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ce1` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ce2` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55d12` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55d13` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55d14` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55d15` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55d16` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55dda` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ddb` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ddc` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ddd` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55dde` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea2` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea3` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea4` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea5` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea6` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea7` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea8` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ea9` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eaa` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eab` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eac` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ead` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eae` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eaf` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eb0` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eb3` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55eb6` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55ebb` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55f06` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55f07` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x55f0d` | — | med | auto-shape | string-table (written by FCINIT) |
| `GS 0x56032` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x56033` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x56034` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x56035` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x56036` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x56037` | — | med | auto-shape | string-table (written by AMINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5` | options_stored | high | investigation | 1 once the options have been stored in the shared profile: SYSTEM4 loads it (SYSTEM4@0x184) and runs LOADCONFIG and LOADCHARM when it is set, else INITCONFIG and INITCHARM, then sets it and stores it (SYSTEM4@0x18e..0x1a2). Saved, and kept in the shared profile. |
| `GS 0xbbb` | message_font_name | high | investigation | Option page 8 item 5, ＡＤＶメッセージ: the font's name (CONFIG1@0x2725..0x282a), stored with store-shared-profile-string. INITCONFIG0 sets it. SYSTEM4 sets it as the message font in bold (SYSTEM4@0x296). Saved, and kept in the shared profile. |
| `GS 0xbbc` | ruby_font_name | high | investigation | Option page 8 item 4, ＡＤＶルビ: the font's name (CONFIG1@0x2725..0x282a), stored with store-shared-profile-string. INITCONFIG0 sets it. SYSTEM4 sets it as the ruby font (op 0x2fe, SYSTEM4@0x29c). Saved, and kept in the shared profile. |
| `GS 0xbbd` | parameter_font_name | high | investigation | Option page 8 item 1, パラメータ文字: the font's name (CONFIG1@0x2725..0x282a), stored with store-shared-profile-string. INITCONFIG0 sets it. Saved, and kept in the shared profile. |
| `GS 0xbbe` | number_font_name | high | investigation | Option page 8 item 2, パラメータ数字: the font's name (CONFIG1@0x2725..0x282a), stored with store-shared-profile-string. INITCONFIG0 sets it. Saved, and kept in the shared profile. |
| `GS 0xbbf` | description_font_name | high | investigation | Option page 8 item 3, 説明文: the font's name (CONFIG1@0x2725..0x282a), stored with store-shared-profile-string. INITCONFIG0 sets it. Saved, and kept in the shared profile. |
| `0x3f37` | voice_mute_switches | high | investigation | One switch per voice setting (CVINIT's), cleared and stored by INITCONFIG4 (INITCONFIG4@0x0); a voice line is muted while its setting's is 1 (INITREGSOUND@0xee..0xf5, INIT2@0x815); 211 scripts. Saved, and kept in the shared profile. |
| `0x4379` | scene_keep_screen | med | investigation | Set, SYSTEM4 skips the scene pass's screen setup (SYSTEM4@0x35b..0x44c) and the release after the call (SYSTEM4@0x5a5); SYSTEM4@0x500 clears it, and no script sets it to anything but 0 (149 writes of 0). Saved. |
| `0x53fe` | scene_over_screen | high | investigation | 1 plays the scene over the screen it starts from: SYSTEM4 erases objects 0x31128..0x61a80 instead of clearing the screen (SYSTEM4@0x38e). FIELD, ALLMAP and the map events copy scene_over_screen_flags into it (FIELD@0x5202, ALLMAP@0xd9c); ALLMAP@0xdc5, BTL@0x13, FIELD@0x1423 clear it. Saved. |
| `0xc956` | confirm_save_load | high | investigation | Option page 4 items 1 and 2, 確認メッセージ表示 【データセーブ】 and 【データロード】, bits 0 and 1 (CONFIG1@0x1a99, @0x1ab1); SAVE tests them (SAVE@0xd46, @0xe3f). INITCONFIG0 sets 3. Saved, and kept in the shared profile. |
| `0xc957` | confirm_commands | high | investigation | Option page 4 items 3 to 6, 【タイトルへ戻る】, 【ゲームを終了】, 【その他】 and 【アイテム廃棄】, bits 0, 1, 2 and 4 (CONFIG1@0x1ac9..0x1b11); 238 scripts. INITCONFIG0 sets 31. Saved, and kept in the shared profile. |
| `0xc958` | cursor_follow_bits | high | investigation | Option page 1 items 5 and 6, マウスカーソル自動追尾【選択肢】 and 【戦闘】, bits 0 and 1 (CONFIG1@0x19fa, @0x1e33); 19 scripts test them (BUNKI@0x29a, CASTARM@0xaa3). INITCONFIG0 sets 3. Saved, and kept in the shared profile. |
| `0xc959` | screen_change_default_choice | med | investigation | Option page 1 item 4, 画面切替時の初期選択 (CONFIG1@0x19cf, @0x1dfe); 72 scripts branch on it as a screen opens (ALLMAP@0x35, ARENAFRONT@0x69). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xc95a` | autosave_off | med | investigation | Option page 1 item 2, オートセーブの実行 (ON while 0; CONFIG1@0x199f, @0x1dc8): FIELD autosaves on the return to town only while it is 0 (FIELD@0x1677). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xc960` | male_voice_off | med | investigation | Option page 11 item 2, which OPINIT1 does not name (CONFIG1 shows 1 - the cell; CONFIG1@0x1ca4, @0x22bb). INITREGSOUND and INIT2 mute a voice line while bit 0 is set, G[0x53ff] is 1 and the speaker's sex unit_sexes G[0x1c86e9 + G[0x53fb]] (copied into G[0x1c968b]) is 1, male (INITREGSOUND@0x86, @0xfc..0x126), as amayui's male_voice_off; 187 scripts. INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xc961` | save_comment_kept | med | investigation | Option page 1 item 3, 上書きセーブ時のコメント削除 (ON while 0; CONFIG1@0x19b7, @0x1de3): SAVE tests it when a slot is overwritten (SAVE@0xefd, @0x116a). INITCONFIG0 sets 0. Saved, and kept in the shared profile. |
| `0xc962` | battle_effects_off_bits | high | investigation | Option page 3 items 1 to 6, 戦闘アニメ, ヒットエフェクト, スキル発動エフェクト, ラウンド開始演出, 行動中エフェクト, レベルアップ演出: bit item - 1 set turns the item off (CONFIG1@0x1a6c, @0x1ee3); BTLMAIN tests them (BTLMAIN@0x1766, @0x1e6d). INITCONFIG1 sets 0. Saved, and kept in the shared profile. |
| `0xc963` | maze_skip_locked | high | investigation | Option page 13 item 4, 迷宮中スキップ状態固定, bit 0 (CONFIG1@0x1d5d, @0x23dd); FIELD tests it (FIELD@0x1a26). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xc964` | background_voice_off | high | investigation | Option page 12 item 2, 音声 (ON while 0; CONFIG1@0x1ce2, @0x2325): INITREGSOUND and INIT2 play the background voice only while it is 0 (INITREGSOUND@0x58, INIT2@0x77f). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xc965` | background_sound_off | high | investigation | Option page 12 item 1, 効果音 (ON while 0; CONFIG1@0x1cca, @0x22e4): while it is set INITREGSOUND releases channel 9 instead of looping the page's sound (INITREGSOUND@0x34). INITCONFIG3 sets 0. Saved, and kept in the shared profile. |
| `0xc966` | message_window_colour | high | investigation | Option page 9 items 3 to 5, 色変更 Ｒ, Ｇ, Ｂ: 0xRRGGBB, split and joined by CONFIG1 (CONFIG1@0x2515..0x26df); 272 scripts draw with it. INITCONFIG2 sets 0x4040c0. Saved, and kept in the shared profile. |
| `0xc967` | message_window_frame_off_bits | high | investigation | Option page 9 items 7 and 8, ウィンドウ枠表示 and ウィンドウ影表示: bit item - 7 set turns the item off (CONFIG1@0x1c10, @0x2158); 270 scripts. INITCONFIG2 sets 0. Saved, and kept in the shared profile. |
| `0xc968` | voice_continues_past_page | high | investigation | Option page 11 item 1, 文章切替時の音声継続 (CONFIG1@0x1c8e, @0x22a2); 239 scripts. INITCONFIG3 sets 1. Saved, and kept in the shared profile. |
| `0xc969` | speaker_colour_bits | high | investigation | Option page 6 items 6 and 7, キャラクター別縁色変更 and キャラクター別文字色変更, bits 0 and 1 (CONFIG1@0x1b9b, @0x1bb3); 236 scripts. INITCONFIG2 sets 2. Saved, and kept in the shared profile. |
| `0xc96a` | text_edge_on | high | investigation | Option page 6 item 5, ＡＤＶ文字効果／縁表示 (CONFIG1@0x1b85, @0x2095); CHECKCONFIG picks the render mode and offset from it; 236 scripts. INITCONFIG2 sets 1. Saved, and kept in the shared profile. |
| `0xc96b` | message_window_alpha | high | investigation | Option page 9 item 1, 透明度 【通常】 (CONFIG1@0x24e9, @0x264d); 272 scripts. INITCONFIG2 sets 0xc0. Saved, and kept in the shared profile. |
| `0xc96c` | message_window_alpha_cg | high | investigation | Option page 9 item 2, 透明度 【ＣＧ表示時】 (CONFIG1@0x24ff, @0x2666); 269 scripts. INITCONFIG2 sets 0xa0. Saved, and kept in the shared profile. |
| `0xc96d` | novel_background_alpha | high | investigation | Option page 9 item 6, 透明度 【ノベルモード時】 (CONFIG1@0x257a, @0x26f3); 269 scripts. INITCONFIG2 sets 0x80. Saved, and kept in the shared profile. |
| `0xc96e` | speaker_full_name_option | high | investigation | Option page 6 item 2, フルネーム表記, bit 0 (CONFIG1@0x1b37, @0x201e); 203 scenes test it. INITCONFIG2 sets 0. Saved, and kept in the shared profile. |
| `0xc96f` | battle_click_keeps_auto | med | investigation | Option page 13 item 3, 戦闘中にクリックで自動選択解除 (ON while bit 0 is clear; CONFIG1@0x1d3e, @0x23b5); ANIME and BTLMAIN test it (ANIME@0x3d4, BTLMAIN@0x364e). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xc970` | battle_skip_locked | high | investigation | Option page 13 item 5, 戦闘中スキップ状態固定, bit 0 (CONFIG1@0x1d7a, @0x2405); ANIME, BTLMAIN and CONTINUE test it (ANIME@0x61c, BTLMAIN@0x36ee, CONTINUE@0x539). INITCONFIG5 sets 0. Saved, and kept in the shared profile. |
| `0xc971` | maze_frame_rate | high | investigation | Option page 2 item 1, 迷宮ＦＰＳ: 30 while ON, 60 while OFF (CONFIG1@0x1a20, @0x1e70..0x1e78); CHECKCONFIG reads it (CHECKCONFIG@0x92), and op 0xd4's deadlines are 1000 over it (docs/engine-re.md). INITCONFIG1 sets 60. Saved, and kept in the shared profile. |
| `0xc973` | pad_layout | med | investigation | 0 to 2: the button map INITCONFIG6 copies into joystick_buttons (INITCONFIG6@0x0..0x3a); CONFIGJOY changes it (CONFIGJOY@0xd40); 27 scripts test it (ALLMAP@0xb70). INITCONFIG sets 1. Saved, and kept in the shared profile. |
| `0xc974` | voice_volumes | high | investigation | One volume per voice setting (CVINIT's), 10000 from INITCONFIG4 (INITCONFIG4@0x5), armed before a voice plays (INITREGSOUND@0x13b, INIT2@0x862); option page 31 item 4 ボイス音量; CONFIGCV changes them. Saved, and kept in the shared profile. |
| `0xcd5c` | voice_name_colors | high | investigation | One name colour per voice setting: CVINIT's G[0x1c92a1 + i], or -1 where that is 0, each stored (INITCONFIG4@0x3d..0x6f); INIT2 fills a -1 again once CVINIT has a colour (INIT2@0x2ce..0x332); option page 31 items 1 to 3 色変更 Ｒ, Ｇ, Ｂ. Saved, and kept in the shared profile. |
| `0xd15d` | field_active | high | investigation | 1 while the field runs (FIELD@0x14f); INIT2 rebuilds the map on a load only while it is set (INIT2@0x46e). Saved. |
| `0xa89c2` | field_land_guarded | high | investigation | 1 while LAINIT's guard item for the land is held (FIELD@0x38b4..0x38ef). Saved. |
| `0xd5ed6` | arena_mode | med | investigation | 1 while the arena runs (ARENA sets it, STUDIO@0xa clears it); BTL tests it. Saved. |
| `0x16cc9d` | auto_placement_bits | high | investigation | Option page 2 items 2 and 3, 再加入時の自動配置 and 初回加入時の自動配置, bits 0 and 1 (CONFIG1@0x1a4d, @0x1ead); UNITECH tests them as a character joins (UNITECH@0x34, @0x57). INITCONFIG1 sets 2. Saved, and kept in the shared profile. |
| `0x1853bf` | extras_room_active | med | investigation | 1 at ROOM@0x0, the extras room; set, the scene pass records no seen flag (SYSTEM4@0x690..0x705). Not saved. |
| `0x1c9689` | current_voice_muted | high | investigation | 1 when the line's voice is not played: voice_mute_switches[current_voice_setting] is 1, or for a male speaker G[0x53ff] is 1 and male_voice_off bit 0 is set (SC0010@0x1527..0x155f). Not saved. |
| `0x903c7c` | debug_battle_mode | med | investigation | 1 at DEBUGBTL@0x0; set, the scene pass records no seen flag (SYSTEM4@0x690..0x705). Not saved. |
| `0x903c7d` | debug_field_mode | med | investigation | 1 at DEBUGFIELD@0xdb8 and DEBUGFIELD2@0x0; bit 0 set, FIELD skips its SCJUMP walks (FIELD@0x37e) and the scene pass records no seen flag. Not saved. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xd149` | asset_sort_bits | low | investigation | 1 from INIT (INIT@0x2f); GAMECLEAR stores it in the shared profile and GAMESTART loads it (GAMECLEAR@0x1078, GAMESTART@0xba3); SETASSETSORT tests its low and high halves (SETASSETSORT@0x6, @0xe4). Not decoded further. Saved, and kept in the shared profile. |
| `0xd150` | field_mode | low | investigation | ALLMAP sets 2 around its MENU call and 1 after it (ALLMAP@0x59f..0x5b8); SETMAPDATA clears the geometry when it is 0 (SETMAPDATA@0xa..0x26). Otherwise not decoded. Saved. |
| `0xa89bc` | maze_exit_cells_x | low | investigation | Per exit (SETMAZE@0x70f, @0xdf8); not decoded. Saved. |
| `0xa89bf` | maze_exit_cells_y | low | investigation | Per exit (SETMAZE@0x71d, @0xe06); not decoded. Saved. |
| `0xa9966` | place_flags | low | investigation | Per place: DUNGEON tests bit 0 (DUNGEON@0x1e1); not decoded. Saved. |
| `0xe5ff5` | gem_gate_states | low | investigation | By stone, as gem_found, for a FLINIT type-6 object whose param 0 is the stone: SETMAZE sets it to 1 for a stone not yet found (SETMAZE@0x179..0x1c8); FIELD sets it to 1 and the object's kind to 0x67 once the stone is found (FIELD@0x742..0x7b8); OBJACT acts on the object while it is above 0 and the stone is not found (OBJACT@0x107b..0x10ae). What its values mean is not decoded. Saved. |
| `0x1caa39` | scene_seen_block | low | investigation | 1 at TITLE@0x88c (after INITGAME) and GAMESTART@0xfb6, 0 at GAMESTART@0x101b; set, the scene pass records no seen flag (SYSTEM4@0x690..0x705). Not decoded further. Not saved. |
| `0x29833b` | map_animation_frame_counts | low | investigation | Copied into G[0x1d57c8] (SETMAPDATA@0xf8), a frame count for op 0x231 in DRAWFIELD (DRAWFIELD@0x963, @0x98e); no table writes it, so 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29d92b` | map_widths | low | investigation | MPINIT 1000..7060 on every map; no script reads it; likely the map's width in pixels (not checked). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x29dd13` | map_heights | low | investigation | MPINIT 1000..4900 on every map; no script reads it; likely the height (not checked). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x428e38` | mob_unwritten_values | low | investigation | Read by DRAWFIELD (DRAWFIELD@0x1234, @0x124d); no table writes it, so 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x629958` | mob_unread_values_a | low | investigation | MBINIT writes 1 for four appearances; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x641ff8` | mob_unread_values_b | low | investigation | MBINIT writes 2 for the same four appearances; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x6b16ab` | battle_flags | low | investigation | DUINIT: battle flags (BTL@0x535 sets bit 6). Not decoded per bit. Not saved: the battle rebuilds it. |
| `0x8617bd` | item_gamestart_marks | low | investigation | ITINIT: 1 for 36 items, read by GAMESTART@0xda7 alone. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8636fd` | item_unread_marks | low | investigation | ITINIT: 1 for 70 items; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8694bd` | item_wearer_rules | low | investigation | ITINIT: a value tested against G[0x1c86e9 + character] (SETFIT@0x10c). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x86e2dd` | item_arena_values | low | investigation | ITINIT: 25 or 30 for 14 items, read by BTLMAIN@0x262 and the arena (ARENACAP@0x1ab4). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x875fdd` | item_unit_bonuses | low | investigation | ITINIT: added to the wearer's G[0xbd322 + u] (CALCREVISE@0x7f4). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x88e67d` | item_castarm_kinds | low | investigation | ITINIT: 1 to 8, read by CASTARM@0x10f4 and SETMATLIST (crafting). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x88f61d` | item_castarm_values | low | investigation | ITINIT: 20 to 10000, read by CASTARM@0x10e6 and SETMATLIST (crafting). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8905bd` | item_matlist_flags | low | investigation | ITINIT: 1 for 17 items, read by SETMATLIST@0x202. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89155d` | item_matlist_values | low | investigation | ITINIT: 6 to 14 for 17 items, read by SETMATLIST@0x234. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89a5e7` | skill_unread_values | low | investigation | SKINIT: 1 to 4 for 82 families; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x89a9cf` | skill_clan_flags | low | investigation | SKINIT: 1 for 79 families, read by CALCCLAN@0x8f, DRAWSKILLLIST@0x173, FELLOWSKILL, SETCHPARAM. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b400f` | skill_sides | low | investigation | SKINIT: 1 or 2, read with a fired skill (BTLMAIN@0x5826, CLOSESS@0x8d, COMMITSS@0x17b). Not decoded per value. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8b5f50` | card_book_sections | low | investigation | CDINIT: 1 for 311 cards; INFOCD@0xc34 files them under its fifth heading. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8d99a0` | card_required_states | low | investigation | CDINIT: a battle state G[0x6b163f + n] the card needs (RTN@0x517, SELACT@0xfe6). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc04f` | element_craft_grid | low | investigation | AFINIT: a grid by two elements, read by CASTARM@0x1197 and @0x11e1. Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x8dc1e0` | race_values | low | investigation | AFINIT: a number 1..16 per race (BTLMAIN@0x3b32, DRAWSTATUS@0x1f0, INFOEN@0x1636). Not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x4320` | — | low | auto-shape | index/counter? |
| `0x433d` | — | med | auto-shape | record-table[stride 3] |
| `0x4406` | — | med | auto-shape | record-table[stride 100] |
| `0x4bd6` | — | med | auto-shape | record-table[stride 100] |
| `0xe6fc` | — | med | auto-shape | record-table[stride 200] |
| `0x3f43c` | — | med | auto-shape | record-table[stride 100] |
| `0x702a8` | — | med | auto-shape | record-table[stride 5] |
| `0x71630` | — | med | auto-shape | record-table[stride 5] |
| `0x729b8` | — | med | auto-shape | record-table[stride 5] |
| `0x73d40` | — | med | auto-shape | record-table[stride 5] |
| `0x750c8` | — | med | auto-shape | record-table[stride 5] |
| `0x76450` | — | med | auto-shape | record-table[stride 5] |
| `0x777e2` | — | med | auto-shape | record-table[stride 20] |
| `0x77846` | — | med | auto-shape | record-table[stride 20] |
| `0x137071` | — | med | auto-shape | record-table[stride 1000] |
| `0x1853cf` | — | low | auto-shape | index/counter? |
| `0x18544f` | — | low | auto-shape | index/counter? |
| `0x185453` | — | med | auto-shape | current-entity-index? |
| `0x199045` | — | med | auto-shape | record-table[stride 250] |
| `0x19b755` | — | med | auto-shape | record-table[stride 250] |
| `0x19de65` | — | med | auto-shape | record-table[stride 250] |
| `0x1cb27b` | — | med | auto-shape | record-table[stride 60] |
| `0x1d243f` | — | med | auto-shape | current-entity-index? |
| `0x1d2ceb` | — | med | auto-shape | record-table[stride 29] |
| `0x1d57bb` | — | low | auto-shape | index/counter? |
| `0x1d57bd` | — | low | auto-shape | index/counter? |
| `0x1d6a4f` | — | med | auto-shape | record-table[stride 100] |
| `0x1ef0ef` | — | med | auto-shape | record-table[stride 100] |
| `0x20e35f` | — | med | auto-shape | record-table[stride 5] |
| `0x20e747` | — | med | auto-shape | record-table[stride 5] |
| `0x20ee4f` | — | med | auto-shape | record-table[stride 100] |
| `0x213c6f` | — | med | auto-shape | record-table[stride 100] |
| `0x218d0f` | — | med | auto-shape | record-table[stride 100] |
| `0x21b41f` | — | med | auto-shape | record-table[stride 100] |
| `0x21db30` | — | low | auto-shape | index/counter? |
| `0x29aa4b` | — | med | auto-shape | record-table[stride 2] |
| `0x29b21b` | — | med | auto-shape | record-table[stride 2] |
| `0x29b9eb` | — | med | auto-shape | record-table[stride 2] |
| `0x4a2f58` | — | med | auto-shape | record-table[stride 100] |
| `0x6a3a7d` | — | low | auto-shape | index/counter? |
| `0x6a3a7e` | — | low | auto-shape | index/counter? |
| `0x6a3a81` | — | low | auto-shape | index/counter? |
| `0x6a4288` | — | med | auto-shape | record-table[stride 1000] |
| `0x6a4a58` | — | med | auto-shape | record-table[stride 1000] |
| `0x6a525a` | — | med | auto-shape | record-table[stride 1000] |
| `0x6b15ab` | — | med | auto-shape | current-entity-index? |
| `0x6b15ac` | — | med | auto-shape | record-table[stride 7] |
| `0x6b16ae` | — | med | auto-shape | current-entity-index? |
| `0x6b16e2` | — | low | auto-shape | index/counter? |
| `0x6b49d6` | — | med | auto-shape | record-table[stride 3] |
| `0x6b6405` | — | low | auto-shape | index/counter? |
| `0x6b6406` | — | low | auto-shape | index/counter? |
| `0x6b6407` | — | low | auto-shape | index/counter? |
| `0x6b6408` | — | med | auto-shape | current-entity-index? |
| `0x6b65cb` | — | med | auto-shape | record-table[stride 7] |
| `0x6b6729` | — | med | auto-shape | record-table[stride 7] |
| `0x6b69e5` | — | med | auto-shape | record-table[stride 3] |
| `0x6b6a7b` | — | med | auto-shape | record-table[stride 6] |
| `0x6d0953` | — | med | auto-shape | record-table[stride 2] |
| `0x6d09b7` | — | med | auto-shape | record-table[stride 3] |
| `0x6d0a7f` | — | med | auto-shape | record-table[stride 31] |
| `0x6d108f` | — | med | auto-shape | current-entity-index? |
| `0x6d10a3` | — | low | auto-shape | index/counter? |
| `0x6d10a4` | — | low | auto-shape | index/counter? |
| `0x7e14f0` | — | med | auto-shape | record-table[stride 10] |
| `0x7e3430` | — | med | auto-shape | record-table[stride 10] |
| `0x89925d` | — | med | auto-shape | current-entity-index? |
| `0x8b4bc7` | — | low | auto-shape | index/counter? |
| `0x8fb3c6` | — | low | auto-shape | index/counter? |
| `0x9009b7` | — | med | auto-shape | record-table[stride 3] |
