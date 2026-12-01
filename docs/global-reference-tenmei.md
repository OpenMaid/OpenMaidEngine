<!-- DO NOT EDIT -- generated from vm-map/globals-tenmei.toml by tools/globals_build.py --build -->
# Global Variable Reference — tenmei (generated)

4549 globals (581 curated, 3968 auto shape-inferred). Source of truth: `vm-map/globals-tenmei.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[10000]

Built by: `boot`.

SCINIT scenes keyed by scene number, 0 to 5556 (265 base; 13, 173, 172 and 7 from $1$, $2$, $3$ and $11$SCINIT): SCJUMP's rules choose one, SYSTEM4 plays its script. The played and seen flags are saved (scene_seen_flags also in the shared profile); the table itself is not.

| field | global | address | type |
|---|---|---|---|
| script | scene_script_ids | `0xdbcc5` | `int[10000]` |
| offer_context | scene_offer_contexts | `0xde3d5` | `int[10000]` |
| priority | scene_priorities | `0xe0ae5` | `int[10000]` |
| over_screen | scene_over_screen_flags | `0xe31f5` | `int[10000]` |
| played | scene_played_flags | `0x1b80` | `int[10000]` |
| seen | scene_seen_flags | `0xaaa85` | `int[10000]` |

### cg_gallery_entry[3000]

Built by: `boot`.

CGINIT gallery entries keyed by entry id, 1 to 1255 (601 base; 10, 11, 309 and 324 from $1$, $11$, $2$ and $3$CGINIT): the pictures and their place. Not saved; SETMEMOIR rebuilds the grid.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | cg_gallery_pictures | `0xea728` | `int[3000][3]` | |
| tab | cg_gallery_tabs | `0xeca50` | `int[3000]` | |
| thumbnail | cg_gallery_thumbnails | `0xed608` | `int[3000]` | |
| slot | cg_gallery_slots | `0xee1c0` | `int[3000]` | |
| alt_unlock | cg_gallery_alt_unlocks | `0xf04e8` | `int[3000]` | pictures |

### replay[400]

Built by: `boot`.

SPINIT replays keyed by 10 x page + slot (103: 44 base, 27 from $2$, 31 from $3$, 1 from $11$SPINIT): an SP script or a movie. Not saved.

| field | global | address | type |
|---|---|---|---|
| entry | replay_entries | `0x109f3d` | `int[400]` |
| kind | replay_kinds | `0x10a0cd` | `int[400]` |
| title | replay_titles | `GS 0x2cbd` | `string[400]` |
| seen | replay_seen_flags | `0x10a288` | `int[400]` |

### music[100]

Built by: `boot`.

MUINIT tracks 1 to 21 of the music room, base only: the unlocking resource, the BGM, the page, the slot and the title. Not saved.

| field | global | address | type |
|---|---|---|---|
| unlock | music_unlock_resources | `0x10a418` | `int[100]` |
| bgm | music_bgm_numbers | `0x10a47c` | `int[100]` |
| page | music_pages | `0x10a4e0` | `int[100]` |
| slot | music_slots | `0x10a544` | `int[100]` |
| title | music_titles | `GS 0x2e4d` | `string[100]` |

### bgm_position[100]

Built by: `boot`.

SNINIT, by BGM track (an append's at its number + 60; 18 base, 1 from $3$SNINIT): four cells passed to ops 0x35c and 0x35d when the track restarts. Not saved.

| field | global | address | type |
|---|---|---|---|
| positions | bgm_track_positions | `0x10a994` | `int[100][4]` |

### room_guide[20]

Built by: `boot`.

EUINIT guides of the extras room keyed by guide id, 1 to 4 (base, $1$, $11$, $2$): a character, a weight, a BGM, a picture, a background and five voices. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | room_guide_character_ids | `0x10ab25` | `int[20]` | |
| weight | room_guide_weights | `0x10ab39` | `int[20]` | |
| bgm | room_guide_bgm | `0x10ab4d` | `int[20]` | |
| picture | room_guide_pictures | `0x10ab61` | `int[20]` | pictures |
| background | room_guide_backgrounds | `0x10ab75` | `int[20]` | pictures |
| voices | room_guide_voices | `0x10ab89` | `int[20][5]` | |

### glossary_entry[1000]

Built by: `boot`.

VIINIT glossary entries (INFOVO) keyed by entry id, 1 to 36 (27 base; 2, 1, 3 and 2 from $1$, $11$, $2$ and $3$VIINIT): order, the scenes that unlock it, name and lines. Not saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | glossary_sort_keys | `0x1167d4` | `int[1000]` |
| line_conditions | glossary_line_conditions | `0x116bbc` | `int[1000][18]` |
| title | glossary_titles | `GS 0x5e09` | `string[1000]` |
| lines | glossary_lines | `GS 0x61f1` | `string[1000][3]` |
| unlocked | glossary_unlocked_flags | `0x312e20` | `int[1000]` |

### profile[1000]

Built by: `boot`.

CIINIT character book entries (INFOCH) keyed by entry id, 1 to 24 (14 base; 1, 1, 5 and 3 from $1$, $11$, $2$ and $3$CIINIT): order, unlock marks, the scenes that unlock it, picture, name and lines. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sort_key | profile_sort_keys | `0x11b5f5` | `int[1000]` | |
| unlock_marks | profile_unlock_marks | `0x11b9dd` | `int[1000][3]` | |
| line_conditions | profile_line_conditions | `0x11c595` | `int[1000][9]` | |
| picture | profile_pictures | `0x11e8bd` | `int[1000]` | pictures |
| name | profile_names | `GS 0x6da9` | `string[1000]` | |
| lines | profile_lines | `GS 0x7191` | `string[1000][3]` | |
| unlocked | profile_unlocked_flags | `0x313208` | `int[1000]` | |

### rules_entry[1000]

Built by: `boot`.

BIINIT rules book entries (INFOBA) keyed by entry id, 1 to 59 (58 base; entry 22 from $2$ and $3$BIINIT): order, name and lines. Not saved.

| field | global | address | type |
|---|---|---|---|
| sort_key | rule_book_sort_keys | `0x11eca6` | `int[1000]` |
| title | rule_book_titles | `GS 0x7d49` | `string[1000]` |
| lines | rule_book_lines | `GS 0x8131` | `string[1000][3]` |

### tutorial[1000]

Built by: `boot`.

TUINIT tutorials keyed by tutorial id (26 base, 109 from $3$TUINIT): where TUTORIAL places its window. Not saved.

| field | global | address | type |
|---|---|---|---|
| window_x | tutorial_window_x | `0x11f476` | `int[1000]` |
| window_y | tutorial_window_y | `0x11f85e` | `int[1000]` |

### option_item[4000]

Built by: `boot`.

OPINIT1 items of the options panel keyed by 100 x page + item (68; pages 1 to 4, 6 to 13 and 31, items 1 to 8), base only: tab, order, name and two help lines. Not saved.

| field | global | address | type |
|---|---|---|---|
| tab | option_item_tabs | `0x10abef` | `int[4000]` |
| sort_code | option_item_sort_codes | `0x10bb8f` | `int[4000]` |
| name | option_item_names | `GS 0x2eb1` | `string[4000]` |
| descriptions | option_item_descriptions | `GS 0x3e51` | `string[4000][2]` |

### option_control[8000]

Built by: `boot`.

OPINIT1's controls of the option items keyed by 200 x page + item: the control and a gauge's group, range and divisor. Not saved.

| field | global | address | type |
|---|---|---|---|
| control | option_item_controls | `0x10cb2f` | `int[8000]` |
| gauge_style | option_item_gauge_styles | `0x10ea6f` | `int[8000]` |
| minimum | option_item_minimums | `0x1109af` | `int[8000]` |
| maximum | option_item_maximums | `0x1128ef` | `int[8000]` |
| step | option_item_steps | `0x11482f` | `int[8000]` |

### new_game_setting[40]

Built by: `boot`.

GSINIT new-game options keyed by option id (11 of 1 to 31, base only): kind, name and two help lines. Not saved.

| field | global | address | type |
|---|---|---|---|
| kind | new_game_option_kinds | `0x116797` | `int[40]` |
| name | new_game_option_names | `GS 0x5d91` | `string[40]` |
| help | new_game_option_help | `GS 0x5db9` | `string[40][2]` |

### speaker[1000]

Built by: `boot`.

CNINIT speakers keyed by speaker id, which is a unit id (202 ids 1..973; base 97, $1$ 3, $2$ 54, $3$ 44 and speaker 16 again, $11$ 4): the full name, the name forms the plate shows and the history pictures; the speaker's sex and voice character are EBINIT's (unit). Not saved; every scene reads it for each line, so a patch reaches old saves.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | speaker_names | `GS 0x8ce9` | `string[1000]` | |
| name_forms | speaker_name_forms | `GS 0x90d1` | `string[1000][6]` | |
| history_pictures | speaker_history_pictures | `0x11fc49` | `int[1000][2]` | pictures |

### unit[1000]

Built by: `boot`.

EBINIT units keyed by unit id (202 ids 1..973, the same as speaker's; a character is a unit below 100): sex and voice character, faction, class, start level, base values and growth of HP, SP and seven stats, three items and three skills. Not saved. ADDUNIT copies the base values and growth into a roster slot only when a unit joins, so a patched one reaches units added after it; SETUN reads the faction and gauge each time a battle slot is filled.

| field | global | address | type | refers to |
|---|---|---|---|---|
| sex | unit_sexes | `0x120419` | `int[1000]` | |
| voice_character | unit_voice_characters | `0x120801` | `int[1000]` | `speaker` |
| append_stamp | unit_append_stamps | `0x123577` | `int[1000]` | |
| sort_key | unit_sort_keys | `0x12395f` | `int[1000]` | |
| gauge_max | unit_gauge_maxima | `0x12412f` | `int[1000]` | |
| faction | unit_factions | `0x124517` | `int[1000]` | |
| class | unit_classes | `0x1248ff` | `int[1000]` | `class` |
| start_level | unit_start_levels | `0x124ce7` | `int[1000]` | |
| base_hp | unit_base_hp | `0x1250cf` | `int[1000]` | |
| hp_growth | unit_hp_growth | `0x1254b7` | `int[1000]` | |
| base_sp | unit_base_sp | `0x12589f` | `int[1000]` | |
| sp_growth | unit_sp_growth | `0x125c87` | `int[1000]` | |
| base_stats | unit_base_stats | `0x12606f` | `int[1000][7]` | |
| stat_growth | unit_stat_growth | `0x127bc7` | `int[1000][7]` | |
| initial_equipment | unit_initial_equipment | `0x12971f` | `int[1000][3]` | `item` |
| initial_skills | unit_initial_skills | `0x12a2d7` | `int[1000][3]` | `skill` |
| name | unit_names | `GS 0xb918` | `string[1000]` | |
| race_name | unit_race_names | `GS 0xbd00` | `string[1000]` | |

### voice_setting[1000]

Built by: `boot`.

CVINIT voice settings keyed by setting id: 0 ナレーション, 1..3 the generic voices, 4..21 the characters' (base 0..15, $1$ 16, $2$ 18..20, $3$ 21, $11$ 17): the default name colour, the speaker whose met mark lists it, the sample voice, pictures and labels of the voice options. Not saved; INIT2 copies a colour into the saved voice_name_colors only where that is negative, so a patched colour reaches a profile only there. voice_setting_by_character, which CVINIT writes too, is keyed by voice character and is not a field.

| field | global | address | type | refers to |
|---|---|---|---|---|
| color | voice_setting_colors | `0x120fd1` | `int[1000]` | |
| speaker | voice_setting_speakers | `0x1213bc` | `int[1000]` | `speaker` |
| sort_key | voice_setting_sort_keys | `0x1217a4` | `int[1000]` | |
| sample_voice | voice_setting_samples | `0x121b8c` | `int[1000]` | |
| pictures | voice_setting_pictures | `0x121f74` | `int[1000][2]` | pictures |
| labels | voice_setting_labels | `GS 0xa841` | `string[1000][3]` | |
| description | voice_setting_descriptions | `GS 0xb3f9` | `string[1000]` | |

### class[1000]

Built by: `boot`.

CLINIT classes keyed by class id (228 ids 11..973; base 98, $1$ 3, $2$ 65, $3$ 57, $11$ 5; a character's are 10 x unit + 1 and on, the summonable ones 501..973): name, faction, move, jump, terrain adaptation, bonuses, growth, caps, skills, research and summon costs, picture and voices. Not saved. CALCSPEC and SETUN read the bonuses, caps, move, jump, adaptation and default weapon each time a battle slot is filled, so those reach saved units; the growth and skills reach a unit only when it joins or changes class.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | class_names | `GS 0xc0e8` | `string[1000]` | |
| sort_key | class_sort_keys | `0x12ae90` | `int[1000]` | |
| listed | class_listed | `0x12b278` | `int[1000]` | |
| faction | class_factions | `0x12b660` | `int[1000]` | |
| terrain_adaptation | class_terrain_adaptation | `0x12ba48` | `int[1000][6]` | |
| move | class_moves | `0x12d1b8` | `int[1000]` | |
| jump | class_jumps | `0x12d5a0` | `int[1000]` | |
| hp_bonus | class_hp_bonuses | `0x12d988` | `int[1000]` | |
| hp_growth | class_hp_growth | `0x12dd70` | `int[1000]` | |
| sp_bonus | class_sp_bonuses | `0x12e158` | `int[1000]` | |
| sp_growth | class_sp_growth | `0x12e540` | `int[1000]` | |
| stat_bonuses | class_stat_bonuses | `0x12e928` | `int[1000][7]` | |
| stat_growth | class_stat_growth | `0x130480` | `int[1000][7]` | |
| stat_caps | class_stat_caps | `0x131fd8` | `int[1000][7]` | |
| level_cap | class_level_caps | `0x133b30` | `int[1000]` | |
| equip_masks | class_equip_masks | `0x133f18` | `int[1000][2]` | |
| default_weapon | class_default_weapons | `0x1346e8` | `int[1000]` | `item` |
| skills | class_skills | `0x134ad0` | `int[1000][4]` | `skill` |
| skill_levels | class_skill_levels | `0x135a70` | `int[1000][4]` | |
| research_requirement | class_research_requirements | `0x136a10` | `int[1000]` | |
| summon_cost | class_summon_costs | `0x136df8` | `int[1000]` | |
| picture | class_pictures | `0x1375c8` | `int[1000]` | pictures |
| voices | class_voices | `0x1379b0` | `int[1000][40]` | |

### class_change[1000]

Built by: `boot`.

BRINIT class-change (輪廻) rules keyed by the class they lead to (145 ids; base 56, $1$ 212 and 213, $2$ 43, $3$ 43, $11$ 222); rules 0 and 1 are the resets 輪始 and 廻清. Each pair of columns is the unit's and the material's, the unit the change consumes. Not saved; SETCCTABLE and SETLINK rebuild their lists from it at every boot and load, so a patched rule applies at once.

Record r is record r of `class`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| cost | class_change_costs | `0x1415f9` | `int[1000]` | |
| source_class | class_change_sources | `0x141dc9` | `int[1000][2]` | `class` |
| faction | class_change_factions | `0x142599` | `int[1000][2]` | |
| sex | class_change_sexes | `0x142d69` | `int[1000][2]` | |
| level | class_change_levels | `0x143539` | `int[1000][2]` | |
| stats | class_change_stats | `0x143d09` | `int[1000][14]` | |
| texts | class_change_texts | `GS 0xc4d0` | `string[1000][2]` | |

### awakening_goal[30000]

Built by: `boot`.

AWINIT awakening goals keyed by 30 x character + goal (114 goals of 14 characters, 31..633; base 25, $1$ 6, $2$ 28, $3$ 51, $11$ 4): a scene or a battle that opens at a level and pays money, a skill or a raise of army_capacities. Not saved; the goals' state is (awakening_goal_states, awakening_achieved_bits), so a patched goal applies at once and a patched bonus at the next CALCFACT.

Record r belongs to record r ÷ 30 of `unit`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | awakening_goal_names | `GS 0xcca0` | `string[30000]` | |
| sort_key | awakening_goal_sort_keys | `0x1477a1` | `int[30000]` | |
| notice | awakening_goal_notices | `0x14ecd1` | `int[30000]` | |
| level | awakening_goal_levels | `0x156201` | `int[30000]` | |
| scene | awakening_goal_scenes | `0x15d731` | `int[30000]` | `scene` |
| battle | awakening_goal_battles | `0x164c61` | `int[30000]` | `stage` |
| skill | awakening_goal_skills | `0x16c191` | `int[30000]` | `skill` |
| money | awakening_goal_money | `0x1736c1` | `int[30000]` | |
| bonuses | awakening_goal_bonuses | `0x17abf1` | `int[30000][2]` | |
| state | awakening_goal_states | `0xd50c` | `int[30000]` | |

### class_look[1]

Built by: `setcp`.

CPINIT's battle look of the class in current_class_id (a unit's own where a branch names current_unit_id): the scale and eight pictures. Not saved: SETCP clears it and runs the chain for every battle slot SETUN fills.

| field | global | address | type | refers to |
|---|---|---|---|---|
| scale | class_look_scale | `0x1415f0` | `int` | |
| pictures | class_look_pictures | `0x1415f1` | `int[8]` | pictures |

### roster[1000]

Built by: `addunit`.

The army's units keyed by roster slot (a character's slot is its unit id, others 100 and up): flags, join order, unit, class, level, experience, HP, SP and stats x 100, equipment and skills. Saved; GAMECLEAR stores it in the shared profile and GAMESTART loads it for a new game by G[0xccfe]'s bits.

| field | global | address | type | refers to |
|---|---|---|---|---|
| flags | roster_flags | `0xbb8dc` | `int[1000]` | |
| join_order | roster_join_order | `0xbbcc4` | `int[1000]` | |
| unit | roster_units | `0xbc0ac` | `int[1000]` | `unit` |
| class | roster_classes | `0xbc494` | `int[1000]` | `class` |
| level | roster_levels | `0xbc87c` | `int[1000]` | |
| exp | roster_exp | `0xbcc64` | `int[1000]` | |
| hp | roster_hp | `0xbd04c` | `int[1000]` | |
| sp | roster_sp | `0xbd434` | `int[1000]` | |
| stats | roster_stats | `0xbd81c` | `int[1000][7]` | |
| equipment | roster_equipment | `0xbf374` | `int[1000][3]` | `item` |
| skills | roster_skills | `0xbff2c` | `int[1000][3]` | `skill` |
| learned_skills | roster_learned_skills | `0xc0ae4` | `int[1000][65]` | |
| unsummonable | roster_unsummonable | `0xd0cb4` | `int[1000]` | |

### item[4000]

Built by: `boot`.

ITINIT items keyed by item id, 101 to 3908 (150 base; 9, 38, 119 and 8 from $1$, $2$, $3$ and $11$ITINIT, 324 in all): name and lines, list order and mark, class and kind, the units who may wear it and the sex it needs, target, area, range and reach, the magic flag, four bonuses, a stat row, ＨＰ and ＳＰ restored, battle animation and the skill it gives. Not saved; a save keeps the counts (item_counts) and the growth (item_levels, item_experience).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x141d0` | `string[4000]` | |
| lines | item_lines | `GS 0x15170` | `string[4000][4]` | |
| sort_key | item_sort_keys | `0x189654` | `int[4000]` | |
| list_mark | item_list_marks | `0x18a5f4` | `int[4000]` | |
| item_class | item_classes | `0x18b594` | `int[4000]` | |
| kind | item_kinds | `0x18c534` | `int[4000]` | |
| carry_exclusion | item_carry_exclusions | `0x18d4d4` | `int[4000]` | |
| unread_mark | item_unread_marks | `0x18e474` | `int[4000]` | |
| wearers | item_wearers | `0x18f414` | `int[4000][5]` | `unit` |
| required_sex | item_required_sex | `0x194234` | `int[4000]` | |
| target_kind | item_target_kinds | `0x196174` | `int[4000]` | |
| area_shape | item_area_shapes | `0x197114` | `int[4000]` | |
| range_minimum | item_range_minimums | `0x1980b4` | `int[4000]` | |
| range_maximum | item_range_maximums | `0x199054` | `int[4000]` | |
| reach_up | item_reach_up | `0x199ff4` | `int[4000]` | |
| reach_down | item_reach_down | `0x19af94` | `int[4000]` | |
| magic | item_magic_flags | `0x19bf34` | `int[4000]` | |
| move_bonus | item_move_bonuses | `0x19ced4` | `int[4000]` | |
| jump_bonus | item_jump_bonuses | `0x19de74` | `int[4000]` | |
| hp_bonus | item_hp_bonuses | `0x19ee14` | `int[4000]` | |
| sp_bonus | item_sp_bonuses | `0x19fdb4` | `int[4000]` | |
| stats | item_stats | `0x1a0d54` | `int[4000][8]` | |
| hp_restore | item_hp_restores | `0x1a8a54` | `int[4000]` | |
| sp_restore | item_sp_restores | `0x1a99f4` | `int[4000]` | |
| battle_animation | item_battle_animations | `0x1aa994` | `int[4000]` | `battle_animation` |
| skill | item_skills | `0x1ab934` | `int[4000]` | `skill` |

### item_growth[4000]

Built by: `boot`.

IMINIT: the growth of the items that grow, keyed by item id, 1002 to 3712 (49 base; 2, 13, 19 and 1 from $1$, $2$, $3$ and $11$IMINIT, 84 in all): the experience each level needs, the skills a level puts in place of the item's, and a stat row per level. Not saved; a save keeps each item's level and experience.

Record r is record r of `item`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| needs | item_growth_needs | `0x1ac8d4` | `int[4000][10]` | |
| skills | item_growth_skills | `0x1b6514` | `int[4000][9]` | `skill` |
| stats | item_growth_stats | `0x1bf1b4` | `int[4000][72]` | |

### skill[2000]

Built by: `boot`.

SKINIT skills keyed by skill id, 1 to 1903 (231 base; 3, 41 and 27 from $1$, $2$ and $3$SKINIT, 302 in all): name and lines, list order and book flag, kind and group, a kind 4 skill's condition and chance, target, area, range and reach, the charm value, adaptations, four bonuses, a stat row, regeneration, the ＨＰ healed, the ＳＰ cost and the battle animation. Not saved; a save keeps what each roster entry learned (roster_learned_skills).

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | skill_names | `GS 0x18ff0` | `string[2000]` | |
| lines | skill_lines | `GS 0x197c0` | `string[2000][3]` | |
| sort_key | skill_sort_keys | `0x2056b5` | `int[2000]` | |
| book | skill_book_flags | `0x205e85` | `int[2000]` | |
| chance_cap | skill_chance_caps | `0x206655` | `int[2000]` | |
| dropped_on_miss | skill_dropped_on_miss | `0x206e25` | `int[2000]` | |
| kind | skill_kinds | `0x2075f5` | `int[2000]` | |
| group | skill_groups | `0x207dc5` | `int[2000]` | |
| compare_stat | skill_compare_stats | `0x208595` | `int[2000]` | |
| compare_mode | skill_compare_modes | `0x208d65` | `int[2000]` | |
| chance_stat | skill_chance_stats | `0x209535` | `int[2000]` | |
| chance_percent | skill_chance_percents | `0x209d05` | `int[2000]` | |
| target_kind | skill_target_kinds | `0x20a4d5` | `int[2000]` | |
| area_shape | skill_area_shapes | `0x20aca5` | `int[2000]` | |
| range_minimum | skill_range_minimums | `0x20b475` | `int[2000]` | |
| range_maximum | skill_range_maximums | `0x20bc45` | `int[2000]` | |
| reach_up | skill_reach_up | `0x20c415` | `int[2000]` | |
| reach_down | skill_reach_down | `0x20cbe5` | `int[2000]` | |
| knockback | skill_knockback_flags | `0x20d3b5` | `int[2000]` | |
| capture | skill_capture_flags | `0x20db85` | `int[2000]` | |
| charm | skill_charm_values | `0x20e355` | `int[2000]` | |
| adaptations | skill_adaptations | `0x20eb25` | `int[2000][6]` | |
| move_bonus | skill_move_bonuses | `0x211a05` | `int[2000]` | |
| jump_bonus | skill_jump_bonuses | `0x2121d5` | `int[2000]` | |
| hp_bonus | skill_hp_bonuses | `0x2129a5` | `int[2000]` | |
| sp_bonus | skill_sp_bonuses | `0x213175` | `int[2000]` | |
| stats | skill_stats | `0x213945` | `int[2000][8]` | |
| hp_regen | skill_hp_regens | `0x2177c5` | `int[2000]` | |
| sp_regen | skill_sp_regens | `0x217f95` | `int[2000]` | |
| heal_amount | skill_heal_amounts | `0x218765` | `int[2000]` | |
| sp_cost | skill_sp_costs | `0x218f35` | `int[2000]` | |
| battle_animation | skill_battle_animations | `0x219705` | `int[2000]` | `battle_animation` |

### routine_step[1000]

Built by: `boot`.

RTINIT unit routines keyed by routine id, 1 to 171 and 901 (48 base; 18 and 21 from $2$ and $3$RTINIT), up to 25 steps each (column = step, 1,472 in all): each step's provider kind, chance, four parameters, use limit and three required and barring flags. MVRTN walks the routine SETUN gives a field unit. Not saved; INIT2 rebuilds it on every boot and load.

| field | global | address | type |
|---|---|---|---|
| step_kinds | routine_step_kinds | `0x229b01` | `int[1000][50]` |
| step_chances | routine_step_chances | `0x235e51` | `int[1000][50]` |
| step_first_params | routine_step_first_params | `0x2421a1` | `int[1000][50]` |
| step_second_params | routine_step_second_params | `0x24e4f1` | `int[1000][50]` |
| step_third_params | routine_step_third_params | `0x25a841` | `int[1000][50]` |
| step_fourth_params | routine_step_fourth_params | `0x266b91` | `int[1000][50]` |
| step_use_limits | routine_step_use_limits | `0x27f231` | `int[1000][50]` |
| step_required_flags | routine_step_required_flags | `0x28b581` | `int[1000][150]` |
| step_barring_flags | routine_step_barring_flags | `0x2aff71` | `int[1000][150]` |

### battle_animation[2000]

Built by: `boot`.

BTANINIT2 battle animations keyed by id, 1 to 1524 (123: 108 base, 2, 11 and 2 from $1$, $2$ and $3$BTANINIT2): up to ten parts with an effect and a start each, the hit time and the actor's two frame times. SKINIT and ITINIT name them. Not saved.

| field | global | address | type |
|---|---|---|---|
| effects | battle_animation_effects | `0x219eda` | `int[2000][10]` |
| part_starts | battle_animation_part_starts | `0x21ecfa` | `int[2000][10]` |
| part_layers | battle_animation_part_layers | `0x223b1a` | `int[2000][2]` |
| hit_times | battle_animation_hit_times | `0x224aba` | `int[2000]` |
| actor_frame_times | battle_animation_actor_frame_times | `0x22528a` | `int[2000][2]` |

### battle_effect_part[10]

Built by: `battle_effect`.

BTANINIT: the cells of the animation's parts 0..9, which FIELD clears and the chain fills for the effect in battle_effect_in_play. Not saved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| pictures | battle_effect_pictures | `0x22622a` | `int[10]` | pictures |
| widths | battle_effect_widths | `0x226248` | `int[10]` | |
| heights | battle_effect_heights | `0x226252` | `int[10]` | |
| columns | battle_effect_columns | `0x22625c` | `int[10]` | |
| frames | battle_effect_frames | `0x226270` | `int[10]` | |
| durations | battle_effect_durations | `0x22627a` | `int[10]` | |
| offset_x | battle_effect_offset_x | `0x226284` | `int[10]` | |
| offset_y | battle_effect_offset_y | `0x22628e` | `int[10]` | |
| scales | battle_effect_scales | `0x226298` | `int[10]` | |
| mirrors | battle_effect_mirrors | `0x2262a2` | `int[10]` | |
| sounds | battle_effect_sounds | `0x2262ac` | `int[10]` | |
| sound_delays | battle_effect_sound_delays | `0x2262b6` | `int[10]` | |

### land_kind[100]

Built by: `boot`.

LAINIT land kinds keyed by land id, 0 to 91 (38: 28 base, 1 from $2$, 9 from $3$LAINIT): name, colour, adaptation class. Not saved; field_land_grid, which holds the ids, is.

| field | global | address | type |
|---|---|---|---|
| name | land_kind_names | `GS 0x1af30` | `string[100]` |
| color | land_kind_colors | `0x2d533d` | `int[100]` |
| draw_flag | land_kind_draw_flags | `0x2d53a1` | `int[100]` |
| adaptation | land_kind_adaptations | `0x2d5405` | `int[100]` |

### object_kind[1000]

Built by: `boot`.

OBINIT object kinds keyed by object kind id, 1 to 947 (371: 156 base, 5, 52, 142 and 16 from $1$, $2$, $3$ and $11$OBINIT): start points, treasure, goals, walls and props of the field, with picture, size, animation and passability. Not saved; field_object_grid, which holds the ids, is.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | object_kind_names | `GS 0x1af94` | `string[1000]` | |
| picture | object_kind_pictures | `0x2d546b` | `int[1000]` | pictures |
| sounds | object_kind_sounds | `0x2d5853` | `int[1000][2]` | |
| width | object_kind_widths | `0x2d6023` | `int[1000]` | |
| height | object_kind_heights | `0x2d640b` | `int[1000]` | |
| y_offset | object_kind_y_offsets | `0x2d67f3` | `int[1000]` | |
| frames | object_kind_frames | `0x2d6bdb` | `int[1000]` | |
| frame_time | object_kind_frame_times | `0x2d6fc3` | `int[1000]` | |
| turn_rows | object_kind_turn_rows | `0x2d73ab` | `int[1000]` | |
| depth_side | object_kind_depth_sides | `0x2d7793` | `int[1000]` | |
| draw_mode | object_kind_draw_modes | `0x2d7b7b` | `int[1000]` | |
| class | object_kind_classes | `0x2d7f63` | `int[1000]` | |
| passable | object_kind_passable | `0x2d834b` | `int[1000]` | |
| attack_block | object_kind_attack_blocks | `0x2d8733` | `int[1000]` | |
| player_only | object_kind_player_only | `0x2d8b1b` | `int[1000]` | |
| opening_skill | object_kind_opening_skills | `0x2d8f03` | `int[1000]` | `skill` |
| listed | object_kind_listed | `0x2d92eb` | `int[1000]` | |
| height_offset | object_kind_height_offsets | `0x2d96d3` | `int[1000]` | |

### stage[1000]

Built by: `boot`.

STINIT stages keyed by stage id, 1 to 503 (129: 53 base, 6, 30, 37 and 3 from $1$, $2$, $3$ and $11$STINIT): the title and goals, the field's background, overlays and weather, the map and unit setup variant, BGM, the enemies' level, the turn limit and CAMP's rules for offering it. Not saved; current_stage_id, next_stage_id and stage_cleared_flags are.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | stage_names | `GS 0x1bf66` | `string[1000]` | |
| goal_texts | stage_goal_texts | `GS 0x1c34e` | `string[1000][6]` | |
| background | stage_backgrounds | `0x2da3b8` | `int[1000]` | pictures |
| overlays | stage_overlay_pictures | `0x2da7a0` | `int[1000][2]` | pictures |
| sort_key | stage_sort_keys | `0x2daf70` | `int[1000]` | |
| overlay_draw | stage_overlay_draw_values | `0x2db358` | `int[1000][2]` | |
| overlay_fade | stage_overlay_fades | `0x2dbb28` | `int[1000][2]` | |
| overlay_color_time | stage_overlay_color_times | `0x2dc2f8` | `int[1000][2]` | |
| overlay_shift | stage_overlay_shifts | `0x2dcac8` | `int[1000][2]` | |
| overlay_shift_time | stage_overlay_shift_times | `0x2dd298` | `int[1000][2]` | |
| overlay_columns | stage_overlay_columns | `0x2dda68` | `int[1000][2]` | |
| overlay_rows | stage_overlay_rows | `0x2de238` | `int[1000][2]` | |
| overlay_cells | stage_overlay_cells | `0x2dea08` | `int[1000][2]` | |
| overlay_cell_time | stage_overlay_cell_times | `0x2df1d8` | `int[1000][2]` | |
| overlay_scale | stage_overlay_scales | `0x2df9a8` | `int[1000][2]` | |
| weather | stage_weather_kinds | `0x2e0178` | `int[1000]` | |
| weather_amount | stage_weather_amounts | `0x2e0560` | `int[1000]` | |
| weather_resources | stage_weather_resources | `0x2e0948` | `int[1000][2]` | |
| map | stage_maps | `0x2e1118` | `int[1000]` | |
| tint | stage_tints | `0x2e1500` | `int[1000]` | |
| bgm | stage_bgm | `0x2e18e8` | `int[1000]` | |
| unit_variant | stage_unit_variants | `0x2e1cd0` | `int[1000]` | |
| enemy_level | stage_enemy_levels | `0x2e20b8` | `int[1000]` | |
| voice_unit | stage_voice_units | `0x2e24a0` | `int[1000]` | `unit` |
| voice | stage_voices | `0x2e2888` | `int[1000]` | |
| goals | stage_goals | `0x2e2c70` | `int[1000][4]` | |
| turn_limit | stage_turn_limits | `0x2e3c10` | `int[1000]` | |
| turn_limit_win | stage_turn_limit_wins | `0x2e3ff8` | `int[1000]` | |
| prerequisite | stage_prerequisites | `0x2e43e0` | `int[1000]` | `stage` |
| route_bits | stage_route_bits | `0x2e47c8` | `int[1000]` | |
| required_flags | stage_required_flags | `0x2e4bb0` | `int[1000][2]` | |
| barring_flags | stage_barring_flags | `0x2e5380` | `int[1000][2]` | |
| organize | stage_organize_flags | `0x2e5b50` | `int[1000]` | |
| side | stage_side_flags | `0x2e5f38` | `int[1000]` | |

### stage_briefing[1000]

Built by: `boot`.

STINIT2 briefings keyed by stage id, 2 to 325 (102: 52 base, 25 from $2$, 25 from $3$STINIT2): the picture and up to ten lines CAMP shows for the stage it offers. Not saved.

Record r is record r of `stage`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| picture | stage_briefing_pictures | `0x2d9fd0` | `int[1000]` | pictures |
| lines | stage_briefing_lines | `GS 0x1dabe` | `string[1000][10]` | |

### mission[1000]

Built by: `boot`.

MIINIT missions keyed by stage id, 1 to 503, each a row of ten slots of which 1 to 5 are written (129 stages: 53 base, 6, 30, 37 and 3 from $1$, $2$, $3$ and $11$MIINIT): text, kind, target, count and rewards. Not saved; mission_states and mission_progress are.

Record r is record r of `stage`.

| field | global | address | type | refers to |
|---|---|---|---|---|
| reward | mission_rewards | `0x2e6321` | `int[1000][10]` | |
| reward_item | mission_reward_items | `0x2e8a31` | `int[1000][10]` | `item` |
| reward_item_count | mission_reward_item_counts | `0x2eb141` | `int[1000][10]` | |
| required_unit | mission_required_units | `0x2ed851` | `int[1000][10]` | `unit` |
| required_bit | mission_required_bits | `0x2eff61` | `int[1000][10]` | |
| open_flags | mission_open_flags | `0x2f2671` | `int[1000][30]` | |
| open_barring_flags | mission_open_barring_flags | `0x2f9ba1` | `int[1000][30]` | |
| kind | mission_kinds | `0x3010d1` | `int[1000][10]` | |
| target | mission_targets | `0x3037e1` | `int[1000][10]` | |
| count | mission_counts | `0x305ef1` | `int[1000][10]` | |
| goal_flags | mission_goal_flags | `0x308601` | `int[1000][30]` | |
| text | mission_texts | `GS 0x201ce` | `string[1000][10]` | |
| display_text | mission_display_texts | `GS 0x228de` | `string[1000][10]` | |

### map_setting[1]

Built by: `setmapdata`.

MPINIT's size and tile pictures of the map in play (current_map_id). Not saved: SETMAPDATA walks the MPINIT chain on field entry and after a load; FIELD copies the size into field_width and field_height.

| field | global | address | type | refers to |
|---|---|---|---|---|
| width | map_width | `0x2d4961` | `int` | |
| height | map_height | `0x2d4962` | `int` | |
| tile_pictures | map_tile_pictures | `0x2d52d7` | `int[100]` | pictures |

### map_row[22]

Built by: `setmapdata`.

MPINIT's five cell grids of the map in play, keyed by row, 1 to 20, each row's columns from 1: land kind, tile texture, height, object kind and marker number. Not saved: FIELD copies the grids into the saved field_*_grid cells on entry.

| field | global | address | type | refers to |
|---|---|---|---|---|
| land | map_land_grid | `0x2d4963` | `int[22][22]` | `land_kind` |
| tile | map_tile_grid | `0x2d4b47` | `int[22][22]` | |
| height | map_height_grid | `0x2d4d2b` | `int[22][22]` | |
| object | map_object_grid | `0x2d4f0f` | `int[22][22]` | `object_kind` |
| marker | map_marker_grid | `0x2d50f3` | `int[22][22]` | |

### unit_setup[50]

Built by: `setmapdata`.

USINIT's unit setup slots of the map in play (current_map_id) and its variant (current_unit_setup_variant), keyed by slot, 1 to 49: where each unit starts, its faction, unit, level and item, and the flags and turn that bring it on. Not saved: SETMAPDATA clears and rebuilds it with the map.

| field | global | address | type | refers to |
|---|---|---|---|---|
| start_kind | unit_setup_start_kinds | `0x2d9abc` | `int[50]` | `object_kind` |
| marker | unit_setup_markers | `0x2d9aee` | `int[50]` | |
| object | unit_setup_objects | `0x2d9b20` | `int[50]` | `object_kind` |
| faction | unit_setup_factions | `0x2d9b52` | `int[50]` | |
| facing | unit_setup_facings | `0x2d9b84` | `int[50]` | |
| unit | unit_setup_units | `0x2d9bb6` | `int[50]` | `unit` |
| mark | unit_setup_marks | `0x2d9be8` | `int[50]` | |
| unit_flag | unit_setup_unit_flags | `0x2d9c1a` | `int[50]` | |
| level_bonus | unit_setup_level_bonuses | `0x2d9c4c` | `int[50]` | |
| param | unit_setup_params | `0x2d9c7e` | `int[50]` | |
| items | unit_setup_items | `0x2d9cb0` | `int[50][2]` | `item` |
| difficulty_mask | unit_setup_difficulty_masks | `0x2d9d14` | `int[50]` | |
| required_flags | unit_setup_required_flags | `0x2d9d46` | `int[50][2]` | |
| barring_flags | unit_setup_barring_flags | `0x2d9daa` | `int[50][2]` | |
| ambush | unit_setup_ambush_flags | `0x2d9e0e` | `int[50]` | |
| arrival | unit_setup_arrivals | `0x2d9e40` | `int[50]` | |
| arrival_turn | unit_setup_arrival_turns | `0x2d9e72` | `int[50]` | |
| arrival_flags | unit_setup_arrival_flags | `0x2d9ea4` | `int[50][2]` | |
| arrival_barring_flags | unit_setup_arrival_barring_flags | `0x2d9f08` | `int[50][2]` | |
| column | unit_setup_columns | `0x2d9f6c` | `int[50]` | |
| row | unit_setup_rows | `0x2d9f9e` | `int[50]` | |
| label | unit_setup_labels | `GS 0x1bf34` | `string[50]` | |

### Scope look_class

Ids 11 to 973. A data file reaches each table below as `look_class.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A class's battle look, by current_class_id (CPINIT's 234 branches: base 98 classes 11..962, $1$ 6 211..503, $2$ 66 15..963, $3$ 59 16..965, $11$ 5 221..973; 56 branches also test a unit). SETCP clears class_look and runs every slot of cpinit_chain_script_ids; classes 501..503, 534, 706 and 707 have branches in two layers, the later winning.

| name | table |
|---|---|
| look | class_look |

### Scope battle_effect

Ids 10 to 713. A data file reaches each table below as `battle_effect.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

One effect of a battle animation, by battle_effect_in_play. FIELD clears the part cells and walks BTANINIT until the part's picture is set (FIELD@0xed5e..0xee5d); one branch of one layer writes them (base 10..603, $1$ 512, $2$ 701..713), 25 base effects and 703 by battle_effect_direction, 201..208 by battle_effect_vertical.

| name | table |
|---|---|
| part | battle_effect_part |

### Scope map

Ids 1 to 503. A data file reaches each table below as `map.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

A map, by current_map_id (MPINIT's 127 ids: base 1..51, $1$ 101..106, $2$ 201..225 and 231..235, $3$ 301..325 and 331..342, $11$ 501..503; stage_maps names them). SETMAPDATA clears map_tile_pictures, map_land_grid and the unit setup, then walks the 32 slots of both chains, MPINIT's slot k and then USINIT's (SETMAPDATA@0x0..0xea). USINIT's branches test current_unit_setup_variant too: 1 for every map, 2 also for maps 26 and 32.

| name | table |
|---|---|
| setting | map_setting |
| row | map_row |
| units | unit_setup |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x46e7` | current_scene_id | high | investigation | The scene SYSTEM4 plays: SCJUMP's rules choose it, the queue fills it (SYSTEM4@0x30f); its script is scene_script_ids of it (SYSTEM4@0x350). Saved. |
| `0x8b0c9` | battle_result | med | investigation | The battle's outcome, 1 won, 2 lost, from the goals and the turn limit (FIELD@0x2b1f..0x2e41, @0x3f7e..0x3fd2); RESULT reads it and sets it to 0 (RESULT@0x594, @0x654); a non-zero one after RESULT marks the stage cleared (FIELD@0x11ae4..0x11aff); CHECKMISSION reads it (CHECKMISSION@0x35f). Saved. |
| `0x2282a5` | stay_allowed | high | investigation | CHECKSTAY's result: 0 when the cell range_origin_x/y of G[0x8be30] holds a unit other than G[0x22737e], else 1 (CHECKSTAY@0x0..0x37). Not saved. |
| `0x22848e` | action_unusable | high | investigation | CHECKACT's result, 1 when skill_in_work may not be used: its G[0x20e355] is above 0 for a unit whose G[0x8da2f] is not 1, or the unit's G[0x8df75] + the action's G[0x218f35] is below 0; else the 32 hook scripts G[0x226b9c + 2 x n] may set it (CHECKACT@0x0..0xb0). Not saved. |
| `0x229a9a` | routine_provider_result | high | investigation | MVRTN's result, a set of values: cleared at its start (MVRTN@0x0); 1 wait (RTN_M001, and MVRTN when it is still 0 at the end, MVRTN@0x2ba..0x2c8), 2 move to field_move_target_x/y (bit-set index 1 by the moving providers), 4 act on field_action_target_x/y (the acting providers, ATRTN@0x1f9), 6 both. MVRTN stops at the first nonzero value (MVRTN@0x2a2); FIELD acts on it after MVRTN (FIELD@0x4839..0x48aa), and on 8, which no script read here sets. Not saved. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x7ed8` | scene_queue_count | high | investigation | Scenes in scene_queue; SETADVFLAG clears it (SETADVFLAG@0x5), SYSTEM4 at the queue's end (SYSTEM4@0x317). Saved. |
| `0x7ed9` | scene_queue_index | high | investigation | The next scene of scene_queue SYSTEM4 plays (SYSTEM4@0x2f5, 0x6c7). Saved. |
| `0x8cd90` | field_turn | med | investigation | The battle's turn: the turn limit (FIELD@0x3f7e), a slot's arrival turn (FIELD@0x35dd) and kind 9 missions (CHECKMISSION@0x379) compare with it. Saved. |
| `0x8d60d` | field_enemy_count | med | investigation | Cleared on entry (FIELD@0x16f) and raised for each placed unit whose faction is hostile, G[0x8f141][faction] not G[0x8f142] (FIELD@0x3777..0x3798): kind 1 missions are achieved when their progress reaches it (CHECKMISSION@0x3a4..0x3b6). Saved. |
| `0x8e425` | field_unit_routine_step_uses | high | investigation | How many times field unit u has used step s of its routine: each provider that succeeds adds one (RTN_M001@0x0..0x16, RTN_M013@0x121..0x137); MVRTN skips a step whose routine_step_use_limits it has reached (MVRTN@0x20a..0x247). FIELD zeroes it at its start (FIELD@0x1d1..0x1d8), RETREATUN a leaving unit's row (RETREATUN@0xb5..0xd3). Saved. |
| `0xb27ea` | field_victories | med | investigation | Raised by 1 each time a stage is marked cleared (FIELD@0x11b04). No other script names it. Saved. |
| `0xb2bd6` | item_counts | high | investigation | The party's count of each item, 0 to 999, a class 1 kind 1 item 1 at most (ADDITEM@0x2b..0x55); GAMECLEAR stores it in the shared profile (GAMECLEAR@0x1253) and GAMESTART loads it for a new game with bit 3 of G[0xccfe], for items with a list mark (GAMESTART@0x13e8..0x1469); FIELD copies it to item_counts_copy. Saved. |
| `0xb4b16` | item_experience | high | investigation | The item's growth experience, by item kind: FIELD adds 1, and 1 more for each skill 116 (追求) in the unit's list, for a player unit's first equipped item (FIELD@0x852c..0x8645); GAMECLEAR stores it in the shared profile (GAMECLEAR@0x12d1) and GAMESTART loads it with bit 4 of G[0xccfe]. Saved. |
| `0xb5ab6` | item_levels | high | investigation | The item's growth level, by item kind: FIELD raises it when item_experience reaches item_growth_needs for the level (FIELD@0x85e8..0x8645); CALCARM's callers pass it as calcarm_level; GAMECLEAR stores it in the shared profile (GAMECLEAR@0x1310) and GAMESTART loads it with bit 4 of G[0xccfe]. Saved. |
| `0xd8a60` | scjump_priority | high | investigation | The priority of the scene SCJUMP has chosen: a rule chooses only while it is greater than the rule's (SCJUMP@0xc7..0xdf); SETADVFLAG sets 0x7fffffff (SETADVFLAG@0x0). Not saved. |
| `0xf10c8` | cg_seen_percent | high | investigation | Unlocked CG entries in percent (SETMEMOIR@0x173). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0xf10c9` | cg_seen_count | high | investigation | Unlocked CG entries (SETMEMOIR@0x122). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0xf10ca` | cg_entry_count | high | investigation | CG entries (SETMEMOIR@0x15b). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10976b` | cg_thumbnail_seen_counts | high | investigation | Unlocked entries per tab and thumbnail (SETMEMOIR@0x105..0x11b). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x109b53` | cg_thumbnail_entry_counts | high | investigation | Entries per tab and thumbnail (SETMEMOIR@0x13e..0x154). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a285` | replay_seen_percent | high | investigation | Unlocked replays in percent (SETMEMOIR@0x22a). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a286` | replay_seen_count | high | investigation | Unlocked replays (SETMEMOIR@0x208). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a287` | replay_entry_count | high | investigation | Replays (SETMEMOIR@0x20f). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a5d0` | music_unlocked_percent | high | investigation | Unlocked tracks in percent (SETMEMOIR@0x303). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a5d1` | music_unlocked_count | high | investigation | Unlocked tracks (SETMEMOIR@0x2cf). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a5d2` | music_track_count | high | investigation | Tracks (SETMEMOIR@0x2eb). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x1167c8` | glossary_unlocked_count | high | investigation | Unlocked glossary entries (SETINFO@0x12a). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x1167c9` | profile_unlocked_count | high | investigation | Unlocked character book entries (SETINFO@0x274). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x1167ce` | glossary_entry_count | high | investigation | Glossary entries (SETINFO@0x131). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x1167cf` | profile_entry_count | high | investigation | Character book entries (SETINFO@0x27b). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x12278b` | experience_award | high | investigation | The experience ADDEXP gives field_unit_in_work: FIELD sets it for an action (5 at FIELD@0x6902; an action's award added at FIELD@0x77a0) and TRAININVEST for a training (TRAININVEST@0x8dd..0xa2e). In the field ADDEXP raises it by half for each of the unit's five skills that is 302 or 307 (ADDEXP@0x40..0xb3), draws it, adds it to roster_exp one point at a time, a level for each 100, and clears it at its end (ADDEXP@0xa28). Not saved. |
| `0x122f8e` | class_child_counts | high | investigation | SETLINK: how many classes change from a class. Not saved; INIT2@0x48d rebuilds it. |
| `0x12356a` | level_cap_bonus | high | investigation | $2$AUTORUN@0xbe and $3$AUTORUN@0xb4 each add 20; INIT2@0x305..0x344 adds it to every class_level_caps entry (held at 99). Not saved; no script zeroes it. |
| `0x12356d` | hp_cap_bonus | high | investigation | $2$ and $3$AUTORUN each add 100; CALCSPEC@0x942 and ADDEXP@0x18c hold HP at 200 plus it. Not saved; no script zeroes it. |
| `0x12356e` | sp_cap_bonus | high | investigation | $2$ and $3$AUTORUN each add 50; CALCSPEC@0x990 holds SP at 100 plus it. Not saved; no script zeroes it. |
| `0x12356f` | stat_cap_bonuses | high | investigation | $2$ and $3$AUTORUN each add 10 to each of the seven; INIT2@0x366..0x38a adds half to class_stat_caps. Not saved; no script zeroes it. |
| `0x189652` | item_count_in_work | high | investigation | How many of item_in_work ADDITEM adds (ADDITEM@0x39, @0x24b); the callers set it, most to 1 (ASSIGNSALLY@0x819, BANISH@0x57). Not saved. |
| `0x22849c` | unit_item_count | high | investigation | How many unit_item_list entries are set (SETACTLIST@0x19, @0x139). Not saved. |
| `0x2284a9` | unit_action_count | high | investigation | How many unit_action_list entries are set, 1 (the plain attack) and up (SETACTLIST@0x14, @0xa4). Not saved. |
| `0x312a38` | class_change_target_counts | high | investigation | SETCCTABLE: how many of class_change_targets a class has, at most 4. Not saved; INIT2@0x48a rebuilds it. |
| `0x3135f0` | item_worn_counts | high | investigation | How many of the roster's entries whose G[0xbb8dc + entry] & 7 is 3 wear each item, counted by SETEQUIP from roster_equipment (SETEQUIP@0x0..0x87); ARMORY reads it. Not saved. |
| `0x314590` | army_capacities | high | investigation | CALCFACT: 24 and 30 plus the achieved goals' awakening_goal_bonuses (CALCFACT@0x0..0xdf); CAMP@0x17f0..0x183a shows them beside the counts G[0x31030c], and while the second count is over the second CAMP refuses its first menu entry (CAMP@0xaa1..0xad3) and AWAKEEVENT refuses to start a goal (AWAKEEVENT@0x8de..0x8f4). Not saved; INIT2@0x487 rebuilds it. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x57c8` | scene_queue | high | investigation | Scenes SCJUMP's context 2 queues (SCJUMP@0x1bc); SYSTEM4 plays them in order (SYSTEM4@0x308). Saved. |
| `0xd50c` | awakening_goal_states | high | investigation | A goal's bits: 0 open, 1 chosen, 4 done and its reward due, 16 set with bit 0 (CAMP@0x12de, @0x136c, @0x115f; AWAKEEVENT@0x90d). Saved. |
| `0x14a3c` | awakening_achieved_bits | high | investigation | Bit g for a character's goal g whose reward is paid (AWAKEEVENT@0x25c); CALCFACT adds those goals' bonuses. GAMECLEAR stores it in the shared profile and GAMESTART loads it. Saved. |
| `0x14e29` | map_cell_states | med | investigation | A cell state by map and cell, 22 x row + column: an object kind is counted in field_object_kind_counts only while its cell's state is 0 (FIELD@0x599..0x5c0); FIELD, ATSEEK test it (FIELD@0x500, ATSEEK@0x62d) and FIELD backs up and restores the current map's row (FIELD@0x9e79, @0xa1d6). The extent follows the largest map id, 503; no script names a cell between it and 0x50709. Saved. |
| `0x8b0ca` | stage_cleared_flags | high | investigation | 1 for each stage cleared, by stage id (FIELD@0x11af8..0x11aff): CAMP skips a cleared stage and checks prerequisites with it (CAMP@0x1180, @0x11e2); GAMECLEAR reads it (GAMECLEAR@0xd27). Saved. |
| `0x8b4bc` | field_land_grid | high | investigation | The field's land kind per cell, copied from map_land_grid on entry (FIELD@0x14c); FIELD (FIELD@0x4c98, @0xa75a) and SETCUBE (SETCUBE@0x5d) read it. Saved. |
| `0x8b6a0` | field_tile_grid | high | investigation | The field's tile texture per cell, copied from map_tile_grid on entry (FIELD@0x15a); FIELD draws it (FIELD@0xa707..0xa85c). Saved. |
| `0x8b884` | field_height_grid | high | investigation | The field's height per cell, copied from map_height_grid on entry (FIELD@0x168): FIELD draws a cell (20 - height) x 30 down (FIELD@0xa741..0xa753); ATSEEK, SELSALLY, ASSIGNSALLY read it. Saved. |
| `0x8ba68` | field_object_grid | high | investigation | The field's object kind per cell, copied from map_object_grid on entry (FIELD@0x185); unit_setup_objects write into it (FIELD@0x375c); FIELD, MVSEEK and ATSEEK read it (MVSEEK@0x1b7, ATSEEK@0x5ef). Saved. |
| `0x8bc4c` | field_marker_grid | med | investigation | The field's marker number per cell, copied from map_marker_grid on entry (FIELD@0x193); FIELD reads it at the cursor (FIELD@0x8a44, @0x8bf0) and backs it up with the map (FIELD@0x9ecf, @0xa22c). Saved. |
| `0x8c5c0` | field_object_kind_textures | high | investigation | The texture slot of each object kind on the field, from 500 up, cleared on entry (FIELD@0x20b) and given out by the map scan (FIELD@0x54e..0x584); SETMAPTEX loads object_kind_pictures into them (SETMAPTEX@0x162..0x185). Saved. |
| `0x8c9a8` | field_object_kind_counts | high | investigation | The number of cells of each object kind whose map_cell_states cell is 0, counted on entry (FIELD@0x210, @0x599..0x5c0): stage_goals column 1 wins when it reaches 0. Saved. |
| `0x8e3f3` | field_unit_routines | high | investigation | Field unit u's RTINIT routine: SETUN copies G[0x2d9c7e + G[0x2d9abb]] (SETUN@0x57..0x65), which SETMAPDATA clears (SETMAPDATA@0x3e) and USINIT writes for the units a stage places; MVRTN walks it (MVRTN@0x1b..0x22). FIELD copies it into G[0x93f3b] and back (FIELD@0xa057, @0xa3b4). Saved. |
| `0x8f146` | field_tint | med | investigation | Five cells set to the stage's stage_tints colour, 0xffffff when it has none (FIELD@0xcb..0xf4). Saved. |
| `0xaa69d` | speaker_met_marks | high | investigation | 1 once a speaker has spoken with name form 0; the scene stores it in the shared profile (SC2010@0x16d71..0x16da7). CONFIG2@0x1119..0x114d lists a voice setting only when its speaker's mark is set. Saved, and in the shared profile. |
| `0xaaa85` | scene_seen_flags | high | investigation | 1 once SYSTEM4 has played the scene with five state cells all 0, stored in the shared profile (SYSTEM4@0x647..0x6bc); SETINFO's unlocks read them (SETINFO@0xe0). Saved, and kept in the shared profile. |
| `0xae905` | class_seen_marks | high | investigation | 1 once a unit of the class has joined, stored in the shared profile (ADDUNIT@0x58a..0x5ae). Saved, and in the shared profile. |
| `0xb2786` | character_joined_marks | med | investigation | 1 once UNITECH leaves a character's join bits 0..2 at 3 (UNITECH@0x186..0x210); GAMECLEAR stores it in the shared profile. Saved. |
| `0xb27ee` | class_research_progress | med | investigation | A class's lab research points, compared with class_research_requirements (LABOSTUDY@0x716); GAMECLEAR stores it in the shared profile, GAMESTART loads it. Saved. |
| `0xb6a57` | mission_states | high | investigation | Each mission's state by stage and slot: bit 0 open, bit 1 achieved (CHECKMISSION@0x318..0x323, @0x44e..0x459); FIELD and ADDITEM count progress only for an open, unachieved one (FIELD@0x7dae..0x7dc7, ADDITEM@0x1ca); RESULT pays the open, achieved ones (RESULT@0x6be..0x6f0). Saved. |
| `0xb9167` | mission_progress | high | investigation | Each mission's progress by stage and slot: FIELD adds 1 per matching event (FIELD@0x7e19..0x7e2f …), ADDITEM the items obtained (ADDITEM@0x235..0x24b), CHECKMISSION sets kind 8's to the achieved count (CHECKMISSION@0x13c..0x147). Saved. |
| `0xbb877` | character_join_states | high | investigation | A character's (unit below 100) join bits: 0 joined, 1 unless kind 1, 2 for kind 2, 16 set and 17 cleared at each join (UNITECH@0x186..0x210); UNITECH adds the character only while bit 0 is clear. FIELD@0xa14c copies it to G[0xd109c]. Saved. |
| `0xbb8dc` | roster_flags | high | investigation | A roster slot's bits: 0 in use, 1 the army's own (ADDUNIT kind 0), 2 kind 1 (ADDUNIT@0xd1..0x10f); CAMP counts & 7 == 3. GAMECLEAR stores the roster in the shared profile, GAMESTART loads it by G[0xccfe]. Saved. |
| `0xbbcc4` | roster_join_order | high | investigation | One more than the largest at joining (ADDUNIT@0x114..0x130); ADDUNIT takes a slot from 100 up whose join order is 0. Saved. |
| `0xbc0ac` | roster_units | high | investigation | A roster slot's unit id (ADDUNIT@0x162..0x18d); a character's slot is its own id. Saved. |
| `0xbc494` | roster_classes | high | investigation | A roster slot's class id (ADDUNIT@0x162..0x18d); PRECC and SELCC change it. Saved. |
| `0xbc87c` | roster_levels | high | investigation | A roster slot's level (ADDUNIT@0x162..0x18d, clamped to 1..class_level_caps at @0x9d..0xcc); ADDEXP raises it. Saved. |
| `0xbcc64` | roster_exp | med | investigation | A roster slot's experience: 0 at joining (ADDUNIT@0x162..0x18d); ADDEXP reads and writes it. Saved. |
| `0xbd04c` | roster_hp | med | investigation | HP x 100: unit_base_hp x 100 + (unit_hp_growth + class_hp_growth) x level at joining (ADDUNIT@0x192..0x1fb). Saved. |
| `0xbd434` | roster_sp | med | investigation | SP x 100, as roster_hp (ADDUNIT@0x192..0x1fb). Saved. |
| `0xbd81c` | roster_stats | high | investigation | The seven stats x 100, as roster_hp (ADDUNIT@0x202..0x267). Saved. |
| `0xbf374` | roster_equipment | high | investigation | Three items; UNITECH@0xcb..0x180 equips a joining character's initial equipment by item kind. Saved. |
| `0xbff2c` | roster_skills | high | investigation | The three skills set, filled from the learned skills while there is room (ADDUNIT). Saved. |
| `0xc0ae4` | roster_learned_skills | high | investigation | Learned skills as bits: skill s at bit s mod 31 of word s / 31 (ADDUNIT). Saved. |
| `0xd0cb4` | roster_unsummonable | med | investigation | 1 when the slot's class has no class_summon_costs (ADDUNIT@0x53d); BARRACKEQUIP, PRISON, SELCC. Saved. |
| `0xd37ad` | class_joined_marks | high | investigation | 1 once a unit of the class has joined (ADDUNIT@0x58a..0x5ae). GAMESTART loads it from the shared profile. Saved. |
| `0xd3f7d` | item_counts_copy | med | investigation | A copy of item_counts: FIELD copies it here with the roster (FIELD@0xa130) and back (FIELD@0xa48d..0xa4a2). Why is not decoded. Saved. |
| `0xd4f1d` | item_obtained_copy | med | investigation | A copy of item_obtained_flags: FIELD copies it here with the roster (FIELD@0xa137) and back (FIELD@0xa48d..0xa4a2). Why is not decoded. Saved. |
| `0xd5ebd` | item_experience_copy | med | investigation | A copy of item_experience: FIELD copies it here with the roster (FIELD@0xa13e) and back (FIELD@0xa48d..0xa4a2). Why is not decoded. Saved. |
| `0xd6e5d` | item_levels_copy | med | investigation | A copy of item_levels: FIELD copies it here with the roster (FIELD@0xa145) and back (FIELD@0xa48d..0xa4a2). Why is not decoded. Saved. |
| `0xd8152` | class_best_levels | high | investigation | The highest level a unit of the class has joined at (ADDUNIT@0x5b1). Saved. |
| `0xd8a61` | scene_offer_marks | high | investigation | Scenes SCJUMP's context 3 offers, 1 each; SETADVFLAG clears them (SETADVFLAG@0x3c), CAMP reads them (CAMP@0x134b). Not saved. |
| `0xdb171` | scene_list | med | investigation | Scenes SCJUMP's context 2 lists, by unit: PRISON reads the one of G[0x123576] (PRISON@0x139f); SETADVFLAG clears it (SETADVFLAG@0x26). Not saved. |
| `0xdb559` | scene_list_priorities | med | investigation | The priorities of scene_list; SETADVFLAG sets them to 0x7fffffff (SETADVFLAG@0x1f). Not saved. |
| `0xdbcc5` | scene_script_ids | high | investigation | SCINIT: the scene's script (SYSTEM4@0x350). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xde3d5` | scene_offer_contexts | high | investigation | SCINIT: the SCJUMP context, 1 to 11, whose rules choose the scene; read by no script. Not saved; INIT2 rebuilds it at every boot and load. |
| `0xe0ae5` | scene_priorities | high | investigation | SCINIT: the scene's SCJUMP priority, 10 or 9; read by no script. Not saved; INIT2 rebuilds it at every boot and load. |
| `0xe31f5` | scene_over_screen_flags | high | investigation | SCINIT: 1 for a scene played over the field, which FIELD copies to scene_over_screen (FIELD@0x11cc5). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xea728` | cg_gallery_pictures | high | investigation | CGINIT: column 0 the CG, whose unlock SETMEMOIR checks (SETMEMOIR@0xaf); column 1 a second picture drawn over it (CGVIEWER@0x12d5, $1$SC2060@0x15afb). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xeca50` | cg_gallery_tabs | high | investigation | CGINIT: the tab, 1 to 31; SETMEMOIR uses row value - 1 (SETMEMOIR@0x5e). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xed608` | cg_gallery_thumbnails | high | investigation | CGINIT: the thumbnail on the tab, 1 to 25 (SETMEMOIR@0x6c). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xee1c0` | cg_gallery_slots | high | investigation | CGINIT: the picture within the thumbnail, 1 to 31; nonzero marks an entry (SETMEMOIR@0x50). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xf04e8` | cg_gallery_alt_unlocks | high | investigation | CGINIT: a second picture whose unlock also counts (SETMEMOIR@0xc6..0xe9); entry 1 only. Not saved; INIT2 rebuilds it at every boot and load. |
| `0xf10a0` | cg_tab_sheets | high | investigation | The CG mode's picture per tab: 0 to 3 from INIT2 (INIT2@0x249..0x258), 20 to 24 and 30 from the appends' AUTORUNs; CGMODE draws it (CGMODE@0xc99). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xf10cb` | cg_gallery_grid | high | investigation | By tab and 100 x (thumbnail - 1) + picture - 1: the entry when unlocked, -1 when not (SETMEMOIR@0x0..0x137); CGVIEWER reads it (CGVIEWER@0xce5). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x109f3d` | replay_entries | high | investigation | SPINIT, by 10 x page + slot: the SP script, or on page 30 the movie, HMODE plays (HMODE@0xffb). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a0cd` | replay_kinds | high | investigation | SPINIT: 2, or 1 for page 30's movies (HMODE@0x95d). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a25d` | replay_page_sheets | high | investigation | HMODE's picture per page: 0 to 4 and 30 from INIT2 (INIT2@0x25d..0x276), 11 to 16 and 20 from the appends' AUTORUNs, 30 replaced by $3$ (HMODE@0x1cb4). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a288` | replay_seen_flags | high | investigation | 1 for each replay whose entry is unlocked (SETMEMOIR@0x1cf..0x203). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a418` | music_unlock_resources | high | investigation | MUINIT: the resource whose unlock opens the track, a BGM file or, for track 1, a script (SETMEMOIR@0x2b3). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a47c` | music_bgm_numbers | high | investigation | MUINIT: the BGM track MMODE plays (MMODE@0x952). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a4e0` | music_pages | high | investigation | MUINIT: the page, 1 (SETMEMOIR@0x277). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a544` | music_slots | high | investigation | MUINIT: the slot, 1 to 21 (SETMEMOIR@0x285). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a5a8` | music_page_sheets | high | investigation | MMODE's picture per page, SO043A for page 0 (INIT2@0x27b, MMODE@0xb4a). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10a5d3` | music_unlocked_tracks | high | investigation | By page and slot: the track when unlocked, -1 when not (SETMEMOIR@0x231..0x2e4). Not saved; SETMEMOIR rebuilds it whenever it runs. |
| `0x10a994` | bgm_track_positions | high | investigation | SNINIT, by track (an append's at its number + 60): columns 0 and 1 go to op 0x35c, 2 and 3 to op 0x35d (INIT2@0x62d..0x665, MMODE@0x95e); column 0 is never written. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab25` | room_guide_character_ids | high | investigation | EUINIT: the guide's character; nonzero marks a guide (ROOM@0x27). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab39` | room_guide_weights | high | investigation | EUINIT: the weight ROOM draws the guide by (ROOM@0x35). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab4d` | room_guide_bgm | high | investigation | EUINIT: the BGM track ROOM plays for the guide (ROOM@0xc4); HMODE and MMODE read it too. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab61` | room_guide_pictures | high | investigation | EUINIT: the guide's picture (ROOM@0x7ce, CGMODE@0xf50). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab75` | room_guide_backgrounds | high | investigation | EUINIT: the background (ROOM@0x857, CGMODE@0xf3b). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ab89` | room_guide_voices | high | investigation | EUINIT: five voices of the guide (ROOM@0x72e, INFO@0xca). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10abef` | option_item_tabs | high | investigation | OPINIT1, by 100 x page + item: the tab, 1 to 6 (CONFIG1@0x139f). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10bb8f` | option_item_sort_codes | high | investigation | OPINIT1: the item's order on its page (CONFIG1@0x13db). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10cb2f` | option_item_controls | high | investigation | OPINIT1, by 200 x page + item: 1 a gauge, 2 the master volume, 3 the other volumes, 4 a font, 5 a switch, 7 a choice (CONFIG1@0x1544). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x10ea6f` | option_item_gauge_styles | med | investigation | OPINIT1: a gauge's group, 1 the text speed, 2 the auto-message times, 3 the colours and volumes, 4 the alphas (CONFIG1@0x2d56). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1109af` | option_item_minimums | low | investigation | Read beside option_item_maximums (CONFIG1@0x103b); no table writes it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1128ef` | option_item_maximums | med | investigation | OPINIT1: a gauge's greatest value, 100 to 10000 (CONFIG1@0x10b3). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11482f` | option_item_steps | high | investigation | OPINIT1: the divisor CONFIG1 shows a gauge's value by, 1 to 100 (CONFIG1@0x35f1). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11676f` | option_page_orders | high | investigation | OPINIT2: the page's order, 10 to 120 (CONFIG1@0x13cd). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x116797` | new_game_option_kinds | high | investigation | GSINIT: the new-game option's kind, 1 to 4; GAMESTART handles kind 1 (GAMESTART@0x69e). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x1167d4` | glossary_sort_keys | high | investigation | VIINIT: the entry's sort key. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x116bbc` | glossary_line_conditions | high | investigation | VIINIT: scene + 1 of the scenes whose seen flag unlocks the entry, columns 0 to 5 (SETINFO@0x70, 0xb5); each record writes columns 0, 6 and 12 alike. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11b20c` | glossary_pictures | low | investigation | Read by INFOVO with glossary_entry_id (INFOVO@0x1203), as INFOCH reads profile_pictures; no table writes it. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11b5f5` | profile_sort_keys | high | investigation | CIINIT: the entry's sort key. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11b9dd` | profile_unlock_marks | med | investigation | CIINIT: column 0 names a cell of G[0xaa69d] that must also be set for the entry to unlock (SETINFO@0x20b..0x24c); each record writes the entry's own id to all three. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11c595` | profile_line_conditions | high | investigation | CIINIT: scene + 1 of the scenes whose seen flag unlocks the entry, columns 0 to 2 (SETINFO@0x172, 0x1b7); one record, $3$'s entry 22, written to columns 0, 3 and 6 alike. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11e8bd` | profile_pictures | high | investigation | CIINIT: the entry's picture (INFOCH@0x1203). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11eca6` | rule_book_sort_keys | high | investigation | BIINIT: the entry's sort key. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11f476` | tutorial_window_x | high | investigation | TUINIT: the tutorial window's x, 413 for every tutorial (TUTORIAL@0x0). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11f85e` | tutorial_window_y | high | investigation | TUINIT: the tutorial window's y, 655 for every tutorial (TUTORIAL@0xc). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x11fc49` | speaker_history_pictures | high | investigation | CNINIT: a speaker's face in the text history, 18 speakers, column 0 only; HISTORY@0x15c7..0x15f9 takes column 1 when the line's history value is 4 or more. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x120419` | unit_sexes | high | investigation | EBINIT: a unit's sex, 1..3 (201 units), on CNINIT's grid. Every scene's speaker routine reads it for the speaker (SC2010@0x1036): 1 and 2 pick the generic voice settings 1 (male) and 2 (female), else 3; SETCCTABLE@0x13d. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x120801` | unit_voice_characters | high | investigation | EBINIT: the speaker whose voice setting a unit uses, the table's leader (202 units; 31 name another, unit 211 names 16); the key of voice_setting_by_character (SC2010@0x1042..0x1065). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x120be9` | voice_setting_by_character | high | investigation | CVINIT: the voice setting of a voice character (18 characters, settings 4..21; setting 4 writes G[0x120bea], CVINIT@0xb9), keyed by voice character, not by setting. SC2010@0x1049..0x1065 takes it for unit_voice_characters[speaker], else the generic setting by sex. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x120fd1` | voice_setting_colors | high | investigation | CVINIT: a voice setting's default name colour (RGB), the table's leader (22 settings 0..21). INIT2@0x281..0x2e2 copies it into voice_name_colors[setting] where that is negative and stores it in the shared profile; INITCONFIG4, CONFIGCV. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1213bc` | voice_setting_speakers | high | investigation | CVINIT: the speaker a setting belongs to (18 settings); CONFIG2@0x1119..0x114d lists the setting only when that speaker's speaker_met_marks is set. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1217a4` | voice_setting_sort_keys | high | investigation | CVINIT: the voice options' order, 10..1000 (CONFIG2@0x10c2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x121b8c` | voice_setting_samples | high | investigation | CVINIT: a setting's sample voice (a voice resource; 21 settings); CONFIG2, CONFIGCV. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x121f74` | voice_setting_pictures | high | investigation | CVINIT: two pictures of a setting in the voice options; CONFIG2, CONFIGCV. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x122794` | calcarm_skill | high | investigation | CALCARM's output: the skill the item gives at its level (CALCARM@0x0, @0x90..0xa2); DRAWARM draws its name (DRAWARM@0x13a3). Not saved. |
| `0x122795` | calcarm_stats | high | investigation | CALCARM's output: the item's stat row plus the growth rows of the levels reached (CALCARM@0x29, @0xdd); DRAWARM draws it (DRAWARM@0x54c..0xe60). Not saved. Columns: 0=hit, 1=evasion, 2=critical, 3=critical_evasion, 4=physical_attack, 5=magic_attack, 6=physical_defense, 7=magic_defense. |
| `0x12279d` | calcarm_bonuses | high | investigation | CALCARM's output: the item's move, jump, ＨＰ and ＳＰ bonuses (CALCARM@0x43..0x67); CALCSPEC adds them to the unit (CALCSPEC@0x5a7..0x5e6). Not saved. Columns: 0=move, 1=jump, 2=max_hp, 3=max_sp. |
| `0x1227b2` | calcart_target_kind | high | investigation | CALCART's output for the tips: the target kind, the skill's or the item's (CALCART@0xe, @0x29); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b3` | calcart_area_shape | high | investigation | CALCART's output for the tips: the area shape (CALCART@0x1a, @0x35); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b4` | calcart_effect_picture | high | investigation | CALCART's output for the tips: a picture number: 3 for an action that heals or restores, 1 for target kind 1, 2 otherwise (CALCART@0x504..0x537); DRAWTIP takes a frame 54 pixels apart by it (DRAWTIP@0x108); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b5` | calcart_sort_picture | high | investigation | CALCART's output for the tips: a picture number: 1 for a physical action, 2 for magic, 3 for a class 1 item, plus 3 with an area (CALCART@0x4be..0x4fd); DRAWTIP takes a frame 54 pixels apart by it (DRAWTIP@0xf3); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b6` | calcart_range_minimum | high | investigation | CALCART's output for the tips: the range minimum (CALCART@0x48, @0x8c); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b7` | calcart_range_maximum | high | investigation | CALCART's output for the tips: the range maximum (CALCART@0xbe); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b8` | calcart_reach_up | high | investigation | CALCART's output for the tips: the reach upward (CALCART@0xf0); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227b9` | calcart_reach_down | high | investigation | CALCART's output for the tips: the reach downward (CALCART@0x111, @0x122); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227ba` | calcart_hit | high | investigation | CALCART's output for the tips: the hit chance, 0 to 999 (CALCART@0x18c, @0x28b, @0x44a..0x460); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227bb` | calcart_critical | high | investigation | CALCART's output for the tips: the critical chance (CALCART@0x19c, @0x290); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227bc` | calcart_power | high | investigation | CALCART's output for the tips: the power, or the amount healed or restored, 0 to 999 (CALCART@0x1bd..0x489); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227bd` | calcart_sp_cost | high | investigation | CALCART's output for the tips: the ＳＰ cost, positive (CALCART@0x48e..0x4b9); DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw it. Not saved. |
| `0x1227be` | class_root_units | high | investigation | SETLINK: the unit a class's tree starts from (a summonable class's own unit, else the first unit in unit_sort_keys order whose class it is, else its root's through SEARCHROOT; SETLINK@0x0..0x1eb); PRECC, SELCC. Not saved; INIT2@0x48d rebuilds it. |
| `0x122ba6` | class_parents | high | investigation | SETLINK: the class a class changes from (class_change_sources column 0). Not saved; INIT2@0x48d rebuilds it. |
| `0x12337e` | afinit_signed_grid | low | investigation | AFINIT: eight inline rows of eight values, −50 to 50, at rows 1 to 8 and columns 0 to 7 (AFINIT@0x0..0x23); no script reads a cell of it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12341f` | item_kind_use_flags | high | investigation | AFINIT: a flag by item class and kind; AFINIT sets class 1's kinds 2, 3 and 6 (回復, 絵札, 本) to 1 (AFINIT@0x32..0x50). The readers test class 1 alone: SELITEM offers such an item (SELITEM@0x98c), SETACTLIST puts it in the action list (SETACTLIST@0x108), UNITECH@0x109. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x123563` | stat_display_order | high | investigation | INIT2's inline array 0, 1, 2, 3, 5, 6, 4 (INIT2@0x96): the order DRAWRESUME@0xb9 and DRAWUNITLIST@0x1045 show the seven stats in. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x123577` | unit_append_stamps | high | investigation | EBINIT: the append a unit comes from ($n$ writes n: 1, 2, 3 or 11; 106 units); no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12395f` | unit_sort_keys | high | investigation | EBINIT: a unit's sort key, 10..9730 (202 units); SETLINK@0x118 walks the units in this order. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12412f` | unit_gauge_maxima | med | investigation | EBINIT: 5..300 (170 units). SETUN@0xb4 copies it into the battle slot's G[0x8eeb1], the most G[0x8eee3] fills to in battle (FIELD@0x7513..0x75fd), drawn as a bar (DRAWSTATUS@0x3da); what a full gauge does is not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x124517` | unit_factions | high | investigation | EBINIT: a unit's faction, 1..5 (AFINIT's names 天, 冥, 理, 造, 神 at GS[0xb8ef]..); SETUN@0x8e puts it in the battle slot's G[0x8e3c1] where the class has none. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 天, 2 冥, 3 理, 4 造, 5 神. |
| `0x1248ff` | unit_classes | high | investigation | EBINIT: a unit's class (CLINIT id); a character's is 10 x unit + 1, and 144 other units have the class of their own id. UNITECH@0x35 and INIT2@0x43c pass it to ADDUNIT; SETLINK@0x14a. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x124ce7` | unit_start_levels | high | investigation | EBINIT: 1..90; the level UNITECH and INIT2 give ADDUNIT, and an enemy's least level (CALCSPEC@0x14f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1250cf` | unit_base_hp | med | investigation | EBINIT: HP at level 0; ADDUNIT@0x192 sets roster_hp to it x 100 plus the growth times the level. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1254b7` | unit_hp_growth | med | investigation | EBINIT: hundredths of HP a level, with class_hp_growth (ADDUNIT@0x1a0). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12589f` | unit_base_sp | med | investigation | EBINIT: SP at level 0 (ADDUNIT@0x1ca). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x125c87` | unit_sp_growth | med | investigation | EBINIT: hundredths of SP a level, with class_sp_growth (ADDUNIT@0x1d8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12606f` | unit_base_stats | high | investigation | EBINIT: the seven stats at level 0 (0 腕力, 1 魔力, 2 敏捷, 3 技量, 4 幸運, 5 防御, 6 not named), x 100 in roster_stats (ADDUNIT@0x21f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x127bc7` | unit_stat_growth | high | investigation | EBINIT: hundredths of each stat a level, with class_stat_growth (ADDUNIT@0x231). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12971f` | unit_initial_equipment | high | investigation | EBINIT: three items (37 units); UNITECH@0xcb..0x180 gives each to a joining character with ADDITEM and puts it in roster_equipment when its kind allows, SETUN@0x215 into an enemy's slot. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12a2d7` | unit_initial_skills | high | investigation | EBINIT: three skills (199 units); ADDUNIT@0x31c learns each and sets them in roster_skills. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12ae90` | class_sort_keys | high | investigation | CLINIT: a class's sort key, 110..9730 (228 classes); SETLINK@0xf, INFOCL@0x8f0, LABO@0x9e4. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12b278` | class_listed | high | investigation | CLINIT: 1 for every class (228); SETLINK, SETCCTABLE@0x3c, INFOCL@0x922 and GAMESTART@0x13b9 skip a class without it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12b660` | class_factions | high | investigation | CLINIT: a class's faction, 1..5 (天, 冥, 理, 造, 神); SETUN@0x6a puts it in the battle slot's G[0x8e3c1] (else unit_factions); CHECKVICT@0xa6 tests class_change_factions against it. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 天, 2 冥, 3 理, 4 造, 5 神. |
| `0x12ba48` | class_terrain_adaptation | med | investigation | CLINIT: six adaptations, 1..2; CALCSPEC@0xa4 copies them into the battle slot's G[0x8dc55], adds G[0x20eb25] rows and clamps to 0..2 (CALCSPEC@0x6db..0x6fc). INIT2 writes six names after 移動不可 (GS[0xb912]..GS[0xb917]: 空中, 地上, 水上, 雪原, 溶岩, 荒地), taken to be the columns'. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12d1b8` | class_moves | med | investigation | CLINIT: 1..5; CALCSPEC@0x7 copies it into the battle slot's G[0x8e00b] (clamped 0..9), which MVSEEK@0xbb walks. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12d5a0` | class_jumps | med | investigation | CLINIT: 1..9; CALCSPEC@0x1a copies it into G[0x8e03d], which FIELD@0x53e0..0x53f3 compares with the difference of two G[0x8b884] cells, taken to be heights. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12d988` | class_hp_bonuses | med | investigation | CLINIT: -4..30; CALCSPEC@0x2d starts the battle slot's HP maximum G[0x8df11] from it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12dd70` | class_hp_growth | med | investigation | CLINIT: hundredths of HP a level, added to unit_hp_growth (ADDUNIT@0x1a7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12e158` | class_sp_bonuses | med | investigation | CLINIT: -2..25; CALCSPEC@0x40 starts the battle slot's SP maximum G[0x8dfa7] from it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12e540` | class_sp_growth | med | investigation | CLINIT: hundredths of SP a level, added to unit_sp_growth (ADDUNIT@0x1df). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x12e928` | class_stat_bonuses | high | investigation | CLINIT: -1..14 for each stat; CALCSPEC@0x69 starts the battle slot's G[0x8dd81] from them. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x130480` | class_stat_growth | high | investigation | CLINIT: hundredths of each stat a level, added to unit_stat_growth (ADDUNIT@0x23c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x131fd8` | class_stat_caps | high | investigation | CLINIT: 8..50; INIT2@0x366..0x38a adds half of each stat_cap_bonuses entry; CALCSPEC, PRECC, ADDEXP. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x133b30` | class_level_caps | high | investigation | CLINIT: 60 for every class; INIT2@0x305..0x344 adds level_cap_bonus and holds it at 99; ADDUNIT@0x9d, CALCSPEC@0x170. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x133f18` | class_equip_masks | med | investigation | CLINIT: two words of bits; SETADAPT@0x11..0x2c copies them into G[0x12278e] and G[0x12278f], taken to be the item kinds the class may equip. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1346e8` | class_default_weapons | high | investigation | CLINIT: a weapon (ITINIT kind 2, items 1001..1814); SETUN@0xa8 puts it in the battle slot's G[0x8e38f] unless the unit equips a weapon. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x134ad0` | class_skills | high | investigation | CLINIT: four skills; column 0 is learned at once, 1..3 at class_skill_levels (ADDUNIT@0x3c9..0x53a), and set in roster_skills while there is room. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x135a70` | class_skill_levels | high | investigation | CLINIT: the level each of class_skills 1..3 is learned at, 5..80 (column 0 unused). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x136a10` | class_research_requirements | high | investigation | CLINIT: research points of the 140 summonable classes 501..973; LABO@0x707 and LABOSTUDY compare class_research_progress with it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x136df8` | class_summon_costs | high | investigation | CLINIT: 300..50000 (140 classes 501..973); LABO@0x7a6 and PRESUMMON@0x7e3 charge it x (10 + 2n) / 10 for the n-th; ADDUNIT@0x53d sets roster_unsummonable where it is 0. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1375c8` | class_pictures | med | investigation | CLINIT: a class's picture; INFOCL, REMAINLIST. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1379b0` | class_voices | high | investigation | CLINIT: 40 voice resources a class (columns 0..31 written, 158 classes); FIELD, PLAYCRY, ADDEXP, ASSIGNSALLY, DEFEATCH, SELSALLY, SHOWRECRUIT. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1415f0` | class_look_scale | high | investigation | CPINIT: a class's battle picture scale, a percentage (SETCP@0x0 sets 100, most branches 50); SETUN copies it into the slot's G[0x8efdd], which ASSIGNSALLY@0xce8 and DRAWGROW@0x27b pass to gfx-set-scale-current. Not saved; SETCP rebuilds it for each battle slot. |
| `0x1415f1` | class_look_pictures | high | investigation | CPINIT: eight pictures of a class (or a unit's own): 0..2 into the slot's G[0x8f00f], 3 and 4 into G[0x8f0a5], 5 the captured sprite, the unit's head bound in rope, which DRAWRESUME@0x40b, DRAWUNITLIST, PRECC, PRISON and SHOWPOP read, 6 into G[0x8f109], 7 into G[0xd895c] (SETUN@0x127..0x199). Not saved; SETCP rebuilds them for each battle slot. |
| `0x1415f9` | class_change_costs | high | investigation | BRINIT: the money a class change costs, the table's leader (145 rules keyed by the class they lead to; 0 and 1 the resets 輪始 and 廻清); SETBREEDLIST@0x15f compares it with G[0xb27ec], SELCC@0x1ada shows it; SETCCTABLE lists a rule only with a cost. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x141dc9` | class_change_sources | high | investigation | BRINIT: column 0 the class the unit must have (143 rules; rule 12 needs 11), column 1 a class the material must have (17 rules: 550 冥の素体, 596 天の素体 ..); SETCCTABLE, SETLINK. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x142599` | class_change_factions | high | investigation | BRINIT: column 1 the material's faction, 1..4 (85 rules); CHECKVICT@0xa6 tests it against class_factions. Column 0, the unit's, is never written; SETCCTABLE@0xda tests it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x142d69` | class_change_sexes | high | investigation | BRINIT: column 1 the material's sex, 1 or 2 (8 rules); column 0 is never written (SETCCTABLE@0x10d tests it against unit_sexes). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x143539` | class_change_levels | high | investigation | BRINIT: the least level of the unit (column 0, 126 rules) and of the material (column 1, 114 rules). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x143d09` | class_change_stats | high | investigation | BRINIT: least stats, columns 0..6 the unit's and 7..13 the material's (45 cells; rule 82's 幸運１５以上 is column 11 = 15), written through pointers (BRINIT@0x262); CHECKVICT@0x15d, SETVICTLIST, SETBREEDLIST. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1473b9` | awakening_portraits | high | investigation | AWINIT: the portrait of a character with awakening goals (14 characters), keyed by unit id; AWAKE@0xdc2, AWAKEEVENT@0xc03, and CALCFACT@0x27 and CAMP@0x1071 skip a character without one. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1477a1` | awakening_goal_sort_keys | high | investigation | AWINIT: 10..240; AWAKE@0x764 and AWAKEEVENT@0x9f8 list a character's goals by it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x14ecd1` | awakening_goal_notices | med | investigation | AWINIT: 1 for 113 goals; CAMP@0x10ed shows a notice while such a goal is open. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x156201` | awakening_goal_levels | high | investigation | AWINIT: the character_best_levels a goal opens at, 10..70 (CAMP@0x12e3). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x15d731` | awakening_goal_scenes | high | investigation | AWINIT: the scene a goal plays, 1500..2079 (AWAKEEVENT@0x979 into G[0x46e7] with mode 1); CAMP@0x133b opens the goal only while G[0xd8a61][scene] is set. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x164c61` | awakening_goal_battles | high | investigation | AWINIT: the stage a goal fights, 101..503 (AWAKEEVENT@0x94e into G[0x8d9fa] with mode 4). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x16c191` | awakening_goal_skills | high | investigation | AWINIT: a reward skill, 101..1901, given through ADDSKILL (AWAKEEVENT@0x224). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1736c1` | awakening_goal_money | high | investigation | AWINIT: a reward, 2500..5000, added to G[0xb27ec] and held in 0..999999 (AWAKEEVENT@0x182..0x1c2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x17abf1` | awakening_goal_bonuses | high | investigation | AWINIT: what an achieved goal adds to army_capacities 0 and 1 (CALCFACT@0xb6). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x189654` | item_sort_keys | high | investigation | ITINIT: the list order, a sort key, in 190 records (ARMORY@0x7ea, INFOIT@0x7e4, SELITEM@0x9b7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18a5f4` | item_list_marks | high | investigation | ITINIT: 1 for an item the item book and the item lists show (INFOIT@0x816, SELITEM@0xb93, SETINFO@0x309), 2 for the nine growth stones 501 to 509; GAMESTART carries the counts of both into a new game (GAMESTART@0x1413). The 134 records without one are never listed. Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Listed, 2 Growth stone. |
| `0x18b594` | item_classes | high | investigation | ITINIT: the class: 1 the goods below id 1000, 2 the weapons 1001 to 1814, 3 armour from 2001, 4 accessories from 3101; row class of kind_names names its kinds (ADDITEM@0x1, CALCART@0x16c, CALCSPEC, ARMORY; 53 sites). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Goods, 2 Weapon, 3 Armour, 4 Accessory. |
| `0x18c534` | item_kinds | high | investigation | ITINIT: the kind within the class, 1 to 8, named by row class of kind_names (class 2: 拳 杖 短剣 剣 連接 斧 槍 弓); a class 1 kind 1 item (重要) is held once at most (ADDITEM@0xf..0x72; SELITEM@0xc09, DRAWARM, DRAWEQUIP; 22 sites). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18d4d4` | item_carry_exclusions | med | investigation | ITINIT field no record writes: GAMESTART carries an item's count into a new game only while it is 0 (GAMESTART@0x1421). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18e474` | item_unread_marks | low | investigation | ITINIT: 1 to 4 in 152 records; no script reads it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x18f414` | item_wearers | high | investigation | ITINIT: the units who may wear the item, up to five (ids 1 to 16): SELITEM offers it only to a roster entry whose unit G[0xbc0ac + entry] is one of them, and to any when column 0 is 0 (SELITEM@0xc26..0xc86, SELCC@0x1098). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x194234` | item_required_sex | med | investigation | ITINIT: 2 in five records, whose descriptions say 女性専用: the wearer's G[0x120419 + unit] must equal it, and 0 lets any wear it (SELITEM@0xc98..0xcbb, SELCC@0x10fe). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x196174` | item_target_kinds | high | investigation | ITINIT: whom the item acts on (CALCART@0x22, CALCDAMAGE@0x129, ATSEEK@0x126, FIELD, SETBOMBTARGET). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Enemies, 2 Allies, 3 No target. |
| `0x197114` | item_area_shapes | med | investigation | ITINIT: the area shape, 1 to 5 in 14 records, 0 a single target (CALCART@0x2e, CALCDAMAGE@0x135, BOMBSEEK, ATSEEK; DRAWTIP@0x394 multiplies it by 60 for its picture). The shapes are not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1980b4` | item_range_minimums | high | investigation | ITINIT: the range minimum (CALCART@0x85, ATSEEK@0x240, BOMBSEEK). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x199054` | item_range_maximums | high | investigation | ITINIT: the range maximum (CALCART@0xb7, ATSEEK@0x272, CALCDAMAGE@0x141). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x199ff4` | item_reach_up | high | investigation | ITINIT: the reach upward: ATSEEK keeps a cell only while its G[0x8b884] value less the actor's is at most this (ATSEEK@0x2a4, @0xbaf..0xbf6; CALCART@0xe9, DRAWARM@0x10d9). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x19af94` | item_reach_down | high | investigation | ITINIT: the reach downward: that difference must be at least minus this (ATSEEK@0x2d6, @0xbda; CALCART@0x11b, DRAWARM@0x1104). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x19bf34` | item_magic_flags | high | investigation | ITINIT: 1 for an item or weapon that attacks with magic (CALCART@0x13c, CALCDAMAGE@0x10f, @0x198; RTN_M022, RTN_M026, RTN_M036). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x19ced4` | item_move_bonuses | med | investigation | ITINIT field no record writes: the move bonus CALCARM returns in calcarm_bonuses (CALCARM@0x43), which CALCSPEC adds to the unit's G[0x8e00b] (CALCSPEC@0x5a7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x19de74` | item_jump_bonuses | high | investigation | ITINIT: the jump bonus, 2 in one record (3609): CALCARM returns it (CALCARM@0x4f) and CALCSPEC adds it to the unit's G[0x8e03d] (CALCSPEC@0x5bc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x19ee14` | item_hp_bonuses | high | investigation | ITINIT: the ＨＰ bonus: CALCARM returns it (CALCARM@0x5b) and CALCSPEC adds it to the unit's G[0x8df11] (CALCSPEC@0x5d1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x19fdb4` | item_sp_bonuses | high | investigation | ITINIT: the ＳＰ bonus: CALCARM returns it (CALCARM@0x67) and CALCSPEC adds it to the unit's G[0x8dfa7] (CALCSPEC@0x5e6). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a0d54` | item_stats | high | investigation | ITINIT: the stat row (CALCARM@0x29; CALCART@0x181 takes columns 0 and 2 for a class 1 item, @0x20f column 5 for its power; CALCDAMAGE, FIELD). Not saved; INIT2 rebuilds it on every boot and load. Columns: 0=hit, 1=evasion, 2=critical, 3=critical_evasion, 4=physical_attack, 5=magic_attack, 6=physical_defense, 7=magic_defense. |
| `0x1a8a54` | item_hp_restores | high | investigation | ITINIT: the ＨＰ the item restores (CALCART@0x1a1; CALCDAMAGE@0x23c makes it a negative loss). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1a99f4` | item_sp_restores | high | investigation | ITINIT: the ＳＰ the item restores (CALCART@0x1ca, CALCDAMAGE@0x277). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1aa994` | item_battle_animations | high | investigation | ITINIT: the battle animation, a BTANINIT2 id: FIELD puts the item's, or the weapon's, in G[0x219ed7] (FIELD@0xecc4, @0xecf7). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1ab934` | item_skills | high | investigation | ITINIT: the skill the item gives (CALCARM@0x0 → calcarm_skill; ADDITEM@0x11b marks it known; FIELD). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1ac8d4` | item_growth_needs | high | investigation | IMINIT: the experience the item needs to leave each level, columns 0 to 6 (FIELD@0x85e8); its levels are its nonzero columns plus 1 (DRAWARM@0x4b2), and DRAWARM draws the bar as 138 × experience / need (DRAWARM@0x2c3); 14 records end in 99. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1b6514` | item_growth_skills | high | investigation | IMINIT: a skill, in columns 4 to 6 of eight records: column c replaces the skill the item gives once its level passes c (CALCARM@0x82..0xa2). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x1bf1b4` | item_growth_stats | high | investigation | IMINIT: a stat row [9][8] per level, in item_stats' order: CALCARM adds rows 0 to level − 1 to the item's row (CALCARM@0xdd). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2056b5` | skill_sort_keys | high | investigation | SKINIT: the list order, a sort key (FIELD@0x622, INFOSK, SELSKILL). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x205e85` | skill_book_flags | high | investigation | SKINIT: 1 for a skill the skill book lists (INFOSK@0x816; SETINFO@0x377 counts the known ones). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x206655` | skill_chance_caps | high | investigation | SKINIT: the highest chance in percent the skill fires with, in two records (50, 90) (CHECKSS@0x76e..0x79f). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x206e25` | skill_dropped_on_miss | high | investigation | SKINIT: 1 in 26 records: CALCDAMAGE drops the skill's fired count on both sides when the action missed (CALCDAMAGE@0xa0e..0xa70). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Yes. |
| `0x2075f5` | skill_kinds | high | investigation | SKINIT: the kind: 1 the plain actions 1000 and 1001, 2 the techniques and 3 the magic a unit chooses, 4 the skills that fire in a fight (CHECKSS@0x117 keeps only these), 5 the movement skills 1 to 3, 6 the skills always in force (CALCDAMAGE, CALCART, CALCSPEC; 20 scripts). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Plain action, 2 Technique (武技), 3 Magic (魔術), 4 Fires in a fight, 5 Movement, 6 Always in force. |
| `0x207dc5` | skill_groups | high | investigation | SKINIT: the group within the kind, named by row 7 of kind_names for kinds 4 to 6, row 5 for kind 2 and row 6 for kind 3; CHECKSS keeps group 1 for the attacker and 2 for the defender (CHECKSS@0x12d). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x208595` | skill_compare_stats | high | investigation | SKINIT: the stat a kind 4 skill's condition compares between the two units, in 13 records: 1 G[0x8db5b], 2 G[0x8e00b] (move), 3 G[0x8e03d] (jump), 4 G[0x8dedf] (the ＨＰ, $2$CHECKSS2@0xa0..0xb5), 5 G[0x8df75] (the ＳＰ, CHECKACT@0x3e), 6 to 12 columns 0 to 6 of G[0x8dd81] (CHECKSS@0x178..0x528). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x208d65` | skill_compare_modes | high | investigation | SKINIT: the test: 1 its own stat higher, 2 lower, 0 no test (CHECKSS@0x528..0x547). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Own stat higher, 2 Own stat lower. 0 means none. |
| `0x209535` | skill_chance_stats | high | investigation | SKINIT: the stat the chance to fire comes from, 6 to 12, coded as skill_compare_stats (CHECKSS@0x588..0x754). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x209d05` | skill_chance_percents | high | investigation | SKINIT: the chance to fire, in percent of that stat, 40 to 500; 0 fires without a roll (CHECKSS@0x55d, @0x759). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x20a4d5` | skill_target_kinds | high | investigation | SKINIT: whom the skill acts on; 4 only in 1051 and 1052 (解錠, 破壊) (CALCART@0x7, CALCDAMAGE@0x17d). Not saved; INIT2 rebuilds it on every boot and load. Values: 1 Enemies, 2 Allies, 3 No target, 4 Kind 4 (解錠, 破壊). |
| `0x20aca5` | skill_area_shapes | med | investigation | SKINIT: the area shape, 1 to 5 in 32 records, 0 a single target (CALCART@0x13, CALCDAMAGE@0x189). The shapes are not decoded. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x20b475` | skill_range_minimums | high | investigation | SKINIT: the range minimum plus 1, in 140 records; at 0 CALCART and ATSEEK take the item's in work instead (CALCART@0x5f, ATSEEK@0x21a). Not saved; INIT2 rebuilds it on every boot and load. Shown as the value − 1. 0 means none. |
| `0x20bc45` | skill_range_maximums | high | investigation | SKINIT: the range maximum plus 1, in 140 records; at 0 CALCART and ATSEEK take the item's in work instead (CALCART@0x91, ATSEEK@0x24c). Not saved; INIT2 rebuilds it on every boot and load. Shown as the value − 1. 0 means none. |
| `0x20c415` | skill_reach_up | high | investigation | SKINIT: the reach upward plus 1, in 140 records; at 0 CALCART and ATSEEK take the item's in work instead (CALCART@0xc3, ATSEEK@0x27e). Not saved; INIT2 rebuilds it on every boot and load. Shown as the value − 1. 0 means none. |
| `0x20cbe5` | skill_reach_down | high | investigation | SKINIT: the reach downward plus 1, in 140 records; at 0 CALCART and ATSEEK take the item's in work instead (CALCART@0xf5, ATSEEK@0x2b0). Not saved; INIT2 rebuilds it on every boot and load. Shown as the value − 1. 0 means none. |
| `0x20d3b5` | skill_knockback_flags | low | investigation | SKINIT: 1 in 31 records, whose descriptions say 吹き飛ばす; FIELD reads it for the action's skill (FIELD@0xeb63). Not decoded further. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x20db85` | skill_capture_flags | low | investigation | SKINIT: 1 in two records, 1201 and 1440; 1201's description says it takes the enemy it defeats prisoner; FIELD reads it for the action's skill (FIELD@0x76a5). Not decoded further. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x20e355` | skill_charm_values | high | investigation | SKINIT: the charm value, 5 to 50 in seven records, which CALCDAMAGE copies into exchange_charm (CALCDAMAGE@0x86f); CHECKACT refuses the skill to a unit whose force is not 1 (CHECKACT@0x1a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x20eb25` | skill_adaptations | high | investigation | SKINIT: the adaptation per terrain in the order of adaptation_names 1 to 6 (空中, 地上, 水上, 雪原, 溶岩, 荒地), 2 in the records 701 to 707; CALCSPEC adds it to the unit's G[0x8dc55] [50][6] (CALCSPEC@0x6db..0x6fc). Not saved; INIT2 rebuilds it on every boot and load. Column names: `adaptation_names`, element 0 naming column -1. |
| `0x211a05` | skill_move_bonuses | med | investigation | SKINIT field no record writes: a move bonus CALCSPEC adds to the unit's G[0x8e00b] (CALCSPEC@0x714). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2121d5` | skill_jump_bonuses | high | investigation | SKINIT: the jump bonus, 6 in one record (707): CALCSPEC adds it to the unit's G[0x8e03d] (CALCSPEC@0x730). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2129a5` | skill_hp_bonuses | med | investigation | SKINIT field no record writes: an ＨＰ bonus CALCSPEC adds to the unit's G[0x8df11] (CALCSPEC@0x74c). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x213175` | skill_sp_bonuses | med | investigation | SKINIT field no record writes: an ＳＰ bonus CALCSPEC adds to the unit's G[0x8dfa7] (CALCSPEC@0x768). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x213945` | skill_stats | high | investigation | SKINIT: the stat row: CALCDAMAGE adds the action's (CALCDAMAGE@0xc0) and each fired skill's times its count (@0x492); CALCSPEC adds a group 7 skill's to the unit (CALCSPEC@0x79e); CALCART@0x42a, DRAWSKILL. Not saved; INIT2 rebuilds it on every boot and load. Columns: 0=hit, 1=evasion, 2=critical, 3=critical_evasion, 4=physical_attack, 5=magic_attack, 6=physical_defense, 7=magic_defense. |
| `0x2177c5` | skill_hp_regens | high | investigation | SKINIT: the ＨＰ regenerated, in three records: CALCSPEC adds it to the unit's G[0x8df43] (CALCSPEC@0x7cc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x217f95` | skill_sp_regens | high | investigation | SKINIT: the ＳＰ regenerated, in three records: CALCSPEC adds it to the unit's G[0x8dfd9] (CALCSPEC@0x7e8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x218765` | skill_heal_amounts | high | investigation | SKINIT: the ＨＰ the skill heals (CALCART@0x35d, CALCDAMAGE@0x36d, ATSEEK@0x14c, FIELD, RTN_M012, RTN_M013). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x218f35` | skill_sp_costs | high | investigation | SKINIT: the ＳＰ cost, negative, −60 to −1: CHECKACT refuses the skill when the unit's G[0x8df75] plus it is below 0 (CHECKACT@0x3e); CALCART returns it as a positive cost (CALCART@0x48e..0x4b1). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x219705` | skill_battle_animations | high | investigation | SKINIT: the battle animation, a BTANINIT2 id: FIELD puts it in G[0x219ed7] (FIELD@0xecd3), and tests column 8 of that animation's G[0x219eda] row (FIELD@0x654..0x66e). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x219eda` | battle_animation_effects | high | investigation | BTANINIT2: part p's effect id, the BTANINIT selector (FIELD@0xedf4..0xee11); parts 0, 1, 2, 5, 6, 7 and 8 are written. Part 0 is drawn at the actor, 1 too, 2 between actor and target, 3, 4 and 6 at the target, 5 on the area's cells, 7 and 8 on the units hit (FIELD@0xeeb4..0xfa5b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x21ecfa` | battle_animation_part_starts | high | investigation | BTANINIT2: part p's start in ms, the delay of its cell animation (FIELD@0xf030..0xf057) and of its sound (FIELD@0xfa9f..0xfab8). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x223b1a` | battle_animation_part_layers | med | investigation | Parts 0 and 1: nonzero draws the part on the object 0x226 + G[0x226be1 + actor cell] + part, else on 0x2ea18 + part (FIELD@0xeefa..0xef3e). No script writes it. Not saved. |
| `0x224aba` | battle_animation_hit_times | high | investigation | BTANINIT2: the hit's time in ms, 750..1900, at which FIELD starts the targets' result marks and a sound (FIELD@0xff7a..0xff81, @0x100a7..0x100cb, @0x10356..0x1035b). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x22528a` | battle_animation_actor_frame_times | high | investigation | BTANINIT2: the times in ms, 100 and 300 in every record, at which FIELD steps the actor's frame from texture slot 350 to its second and third column (FIELD@0x10b3d..0x10bae); each record's first two writes (the table's leader). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x22622a` | battle_effect_pictures | high | investigation | BTANINIT, per part: the picture, loaded into texture slot 0x84 + part (FIELD@0xeed0..0xeee5); a set cell stops the chain walk; the appends' carry their number in the high byte. FIELD clears it before the walks (FIELD@0xed5e). Not saved: FIELD rebuilds it. |
| `0x226248` | battle_effect_widths | high | investigation | BTANINIT, per part: one cell's width (FIELD@0xefdc..0xf014). Not saved: FIELD rebuilds it. |
| `0x226252` | battle_effect_heights | high | investigation | BTANINIT, per part: one cell's height (FIELD@0xefe3..0xf014). Not saved: FIELD rebuilds it. |
| `0x22625c` | battle_effect_columns | high | investigation | BTANINIT, per part: the cell animation's columns (FIELD@0xf050..0xf057). Not saved: FIELD rebuilds it. |
| `0x226270` | battle_effect_frames | high | investigation | BTANINIT, per part: the cell animation's frame count (FIELD@0xf049..0xf057). Not saved: FIELD rebuilds it. |
| `0x22627a` | battle_effect_durations | high | investigation | BTANINIT, per part: the cell animation's duration in ms, 33 or 20 a frame (FIELD@0xf042..0xf057); start + duration gives the animation's length (FIELD@0xee63..0xee98). Not saved: FIELD rebuilds it. |
| `0x226284` | battle_effect_offset_x | high | investigation | BTANINIT, per part: horizontal offset (set-gfx-geom3-c, FIELD@0xefb3..0xefc1). Not saved: FIELD rebuilds it. |
| `0x22628e` | battle_effect_offset_y | high | investigation | BTANINIT, per part: vertical offset (FIELD@0xefba..0xefc1). Not saved: FIELD rebuilds it. |
| `0x226298` | battle_effect_scales | high | investigation | BTANINIT, per part: the scale is 100 + it percent (FIELD@0xef59..0xef9f); -50 in the five branches that write it. Not saved: FIELD rebuilds it. |
| `0x2262a2` | battle_effect_mirrors | high | investigation | BTANINIT, per part: nonzero negates the horizontal scale (FIELD@0xef7f..0xef8d). Not saved: FIELD rebuilds it. |
| `0x2262ac` | battle_effect_sounds | high | investigation | BTANINIT, per part: a sound effect (FIELD@0xfa5b..0xfa9a). Not saved: FIELD rebuilds it. |
| `0x2262b6` | battle_effect_sound_delays | high | investigation | BTANINIT, per part: the sound's delay after the part's start (FIELD@0xfaaa..0xfab8). Not saved: FIELD rebuilds it. |
| `0x2262c4` | exchange_hit_chance | high | investigation | CALCDAMAGE: the hit chance, 0 to 100, stat column 0 of the attacker less column 1 of the defender (CALCDAMAGE@0x603..0x6ab). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262c5` | exchange_critical_chance | high | investigation | CALCDAMAGE: the critical chance, 0 to 100, column 2 less column 3, for every action but kind 3 groups 3 and above (CALCDAMAGE@0x6ab..0x700). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262c6` | exchange_outcome | high | investigation | CALCDAMAGE: the outcome; a critical doubles the attack value (CALCDAMAGE@0x78e..0x816). Not saved: CALCDAMAGE writes it for each exchange. Values: 0 Missed, 1 Hit, fully cut, 2 Hit, 3 Critical. 0 is a value, not none. |
| `0x2262c7` | exchange_hp_loss | high | investigation | CALCDAMAGE: the defender's ＨＰ loss, −999 to 999; a heal is negative (CALCDAMAGE@0x23c, @0x978..0xa0e). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262c8` | exchange_attacker_hp_gain | high | investigation | CALCDAMAGE: the attacker's ＨＰ gain: 精気吸収 adds 30 % of the damage, and a reflected hit makes it the negated damage (SETSSABSORB). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262c9` | exchange_sp_loss | high | investigation | CALCDAMAGE: the defender's ＳＰ loss; an item's or skill's ＳＰ restore is negative (CALCDAMAGE@0x277, SETSSDAMAGE@0x39..0x87). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262ca` | exchange_attacker_sp_gain | high | investigation | CALCDAMAGE: the attacker's ＳＰ gain: 魔力吸収 adds 10 % of the damage (SETSSABSORB@0x5a..0x82). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262cb` | exchange_charm | high | investigation | CALCDAMAGE: the action's charm value, skill_charm_values' (CALCDAMAGE@0x86f), plus 5 per count of 923 (SETSSDAMAGE@0x8f..0xab). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262cc` | exchange_revive_hp | high | investigation | CALCDAMAGE: the ＨＰ a falling defender revives with: 1 for 復活, its maximum for 不死者 (SETSSABSORB@0xb1..0xcb). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262cd` | exchange_judgement_item | high | investigation | CALCDAMAGE: the item 301 or 302 (最後の審判, 最後の大審判) whose blast the defender's skill 218 or 220 sets off (SETSSABSORB@0xd0..0xe3). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262ce` | exchange_is_magic | high | investigation | CALCDAMAGE: 1 for a magic action, a kind 3 skill or an item or weapon with item_magic_flags (CALCDAMAGE@0x10f..0x1ad); the damage then takes stat columns 5 and 7 (CALCDAMAGE@0x61f..0x674). Not saved: CALCDAMAGE writes it for each exchange. Values: 1 Yes. |
| `0x2262cf` | exchange_target_kind | high | investigation | CALCDAMAGE: the action's target kind (CALCDAMAGE@0x129, @0x17d). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262d0` | exchange_area_shape | high | investigation | CALCDAMAGE: the action's area shape (CALCDAMAGE@0x135, @0x189). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262d1` | exchange_range_maximum | high | investigation | CALCDAMAGE: the action's range maximum (CALCDAMAGE@0x141, @0x1e0..0x1f5); CHECKSS2 drops the melee or ranged skills by it. Not saved: CALCDAMAGE writes it for each exchange. |
| `0x2262d2` | fired_skill_counts | high | investigation | CALCDAMAGE: each side's fired skills, a count by skill, side 0 the attacker: CALCDAMAGE clears it (CALCDAMAGE@0x46), CHECKSS sets a passing kind 4 skill's to 1 (CHECKSS@0x7d1), CHECKSS1 counts the command skills and CHECKSS2 to 4 drop skills; CALCDAMAGE adds each skill's row times its count (CALCDAMAGE@0x492), doubling a command skill's while its side has 311 (CALCDAMAGE@0x4af..0x4eb). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x226aa2` | exchange_side_stats | high | investigation | CALCDAMAGE: each side's stat row, the unit's row plus the action's and the fired skills' (CALCDAMAGE@0xc0, @0x492). Not saved: CALCDAMAGE writes it for each exchange. Columns: 0=hit, 1=evasion, 2=critical, 3=critical_evasion, 4=physical_attack, 5=magic_attack, 6=physical_defense, 7=magic_defense. |
| `0x226ab2` | exchange_stat_percents | high | investigation | CALCDAMAGE: a percentage per stat, 100 at the start (CALCDAMAGE@0x561); SETSSBONUS changes them (SETSSBONUS@0x0..0x29d). Not saved: CALCDAMAGE writes it for each exchange. Columns: 0=hit, 1=evasion, 2=critical, 3=critical_evasion, 4=physical_attack, 5=magic_attack, 6=physical_defense, 7=magic_defense. |
| `0x226aba` | exchange_damage_boost | high | investigation | CALCDAMAGE: the damage boost, applied with exchange_damage_cut (CALCDAMAGE@0x81d..0x86a). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x226abb` | exchange_damage_cut | high | investigation | CALCDAMAGE: the damage cut in percent: SETSSBONUS takes the highest of 30, 50 or 100 a fired defence skill grants, and 50 for a physical hit on a unit with state bit 14; the damage stays at least 1 while it is below 100 (CALCDAMAGE@0x81d..0x86a). Not saved: CALCDAMAGE writes it for each exchange. |
| `0x226abc` | checkss_chain_script_ids | high | investigation | Hook chains CHECKSS1 to CHECKSS4 as columns 0 to 3, a row per slot: slot 0 from INIT2 (INIT2@0x13b..0x14a), slot 1 columns 2 and 3 from $1$, slot 2 columns 0 to 3 from $2$, slot 3 columns 0 to 2 from $3$AUTORUN; CHECKSS walks each column's 32 slots (CHECKSS@0xa3..0xeb). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x226b3c` | setss_chain_script_ids | high | investigation | Hook chains SETSSBONUS, SETSSDAMAGE and SETSSABSORB as columns 0 to 2: slot 0 from INIT2 (INIT2@0x14f..0x159), slot 1 column 2 from $1$, slot 2 columns 0 and 1 from $2$AUTORUN; CALCDAMAGE walks columns 0 and 1 (CALCDAMAGE@0x59f, 0x8b2), CALCART column 1 (CALCART@0x315). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x226b9c` | skact_chain_script_ids | high | investigation | Two hook chains: column 1 slot 0 is SKACT (INIT2@0x15e), which FIELD walks (FIELD@0x7b36); column 0, which CHECKACT walks until G[0x22848e] is set (CHECKACT@0x8d), has no script in the base or the appends. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x227373` | step_direction_dx | high | investigation | The column step of direction d = 1..4: 0, -1, 0, 1 (INIT2@0x82); SETRANGE and RTN_M061 read it (SETRANGE@0x90). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x227378` | step_direction_dy | high | investigation | The row step of direction d = 1..4: 1, 0, -1, 0 (INIT2@0x87); SETRANGE and RTN_M061 read it (SETRANGE@0xaa). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x227568` | seek_cells | med | investigation | ATSEEK's cells, 22 x row + column: bit 0x10 marks a cell the providers take a target on (RTN_M021@0xbc..0xce, ATRTN@0xd8..0xea). Its other bits are not decoded. Not saved. |
| `0x22774c` | seek_action_bits | med | investigation | ATSEEK's per-cell bits: bit n set when unit_action_list entry n reaches the cell (ATRTN@0x138..0x14a, RTN_M036@0xee..0x100). Not saved. |
| `0x227930` | range_distances | high | investigation | SETRANGE's breadth-first steps from range_origin_x/y over the 22 x 22 cells (22 x row + column): 1 at the origin, +1 a step, 0 not reached; a cell whose land G[0x8b4bc + cell] has G[0x2d5405 + land] = 0 is not entered (SETRANGE@0x0..0x139). Not saved. |
| `0x227b14` | routine_distances | high | investigation | MVRTN's copy of range_distances from the unit's own cell (MVRTN@0x53..0x5a), copied back at its end (MVRTN@0x2ac..0x2b3); the providers pick the nearest target by it (RTN_M021@0xd5..0x119, RTN_M052@0xc3..0xe0). Not saved. |
| `0x228490` | unit_item_list | high | investigation | SETACTLIST's list of the unit's usable items, at most two: its items G[0x8e1ff + 3 x u + n], n = 1, 2, whose G[0x18b594] is 1 and whose bit 0 of G[0x12341f + 0x20 + G[0x18c534 + item]] is set (SETACTLIST@0xba..0x139); RTN_M041 looks its item up there (RTN_M041@0x2f..0x4b). Not saved. |
| `0x228496` | unit_item_list_slots | high | investigation | The item slot of each unit_item_list entry (SETACTLIST@0x12d..0x134). Not saved. |
| `0x22849d` | unit_action_list | high | investigation | SETACTLIST's list of the unit G[0x30fb32]'s actions: entry 0 stays 0, the plain attack; then each of its five skills G[0x8e295 + 5 x u + n] whose G[0x2075f5] is 1..3, once each (SETACTLIST@0x0..0xb2). Read by MVRTN, the providers and SELACT. Not saved. |
| `0x2284a3` | unit_action_list_slots | high | investigation | The skill slot + 1 of each unit_action_list entry (SETACTLIST@0x96..0x9d). Not saved. |
| `0x2284aa` | unit_action_scores | high | investigation | By action: MVRTN zeroes it and gives each listed action CHECKACT allows 100 + its G[0x218f35] (MVRTN@0x69..0xbd); a provider takes an action only with a score above 0 (RTN_M021@0x10..0x1e) and prefers the highest. Not saved. |
| `0x229a9d` | routine_provider_scripts | high | investigation | The unit routines' providers: + kind holds RTN_M<kind>'s script id (0x1fd1..0x1ff2) for 34 kinds, 1, 11..14, 21..28, 31..39, 41, 42, 51..56, 58, 60..62 (INIT2@0x163..0x208); MVRTN skips a step whose cell is 0 and calls the script (MVRTN@0x103, @0x271..0x278). No append writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x229b01` | routine_step_kinds | high | investigation | RTINIT: the step's provider kind (24 used: 41, 37, 36, 1, 32, 35, 33, 31, 13, 14, 52, 12, 21, 56, 61 and nine rarer), each step's first write (the table's leader), read at MVRTN@0xe5; 0 ends the routine (MVRTN@0xf5..0xfc). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x235e51` | routine_step_chances | high | investigation | RTINIT: the step's chance in percent, 10..100; random(100) must be below it (MVRTN@0x253..0x26a). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2421a1` | routine_step_first_params | high | investigation | RTINIT: the step's first parameter, read by the provider (for example RTN_M021@0x0): kind 21, 31, 32's action (0 the plain attack, else a skill), kind 13, 14 and 12's percentage, kind 37's least target count, kind 41's item, kind 35 and 36's side filter, kind 52's reach. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x24e4f1` | routine_step_second_params | high | investigation | RTINIT: the step's second parameter: kind 12's least unit count, kind 31, 32, 37 and 52's side filter, kind 33 and 41's percentage, kind 36's action test (RTN_M036@0x113). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x25a841` | routine_step_third_params | high | investigation | RTINIT: the step's third parameter: kind 32 and 61's value the target's G[0x8dbbf] must equal (RTN_M032@0xaf..0xb6), kind 33's side filter. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x266b91` | routine_step_fourth_params | med | investigation | RTINIT: the step's fourth parameter, 6 or 8 on kind 51's three steps; RTN_M051 and RTN_M062 read it (RTN_M051@0x34, RTN_M062@0x32). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x27f231` | routine_step_use_limits | high | investigation | RTINIT: how many times a unit may use the step, 1..10; 0 no limit; the step is skipped once field_unit_routine_step_uses reaches it (MVRTN@0x20a..0x247). Not saved; INIT2 rebuilds it on every boot and load. |
| `0x28b581` | routine_step_required_flags | high | investigation | RTINIT's three required flags of a step, 3 x step + n: a nonzero flag needs G[0x1b80 + flag - 1] = 1 or the step is skipped (MVRTN@0x116..0x188); no layer writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2aff71` | routine_step_barring_flags | high | investigation | RTINIT's three barring flags of a step, 3 x step + n: a nonzero flag with G[0x1b80 + flag - 1] = 1 skips the step (MVRTN@0x190..0x202); no layer writes it. Not saved; INIT2 rebuilds it on every boot and load. |
| `0x2d4961` | map_width | high | investigation | MPINIT's width of the map in play, 5 to 20 columns: FIELD copies it into field_width (FIELD@0x11f); SETMAPDATA's slot search reads it (SETMAPDATA@0x14b). Not saved. |
| `0x2d4962` | map_height | high | investigation | MPINIT's height of the map in play, 10 to 20 rows: FIELD copies it into field_height (FIELD@0x124); SETMAPDATA reads it (SETMAPDATA@0x127). Not saved. |
| `0x2d4963` | map_land_grid | high | investigation | MPINIT's land kind of each cell, row r column c at 22 x r + c from 1: FIELD copies it into field_land_grid (FIELD@0x14c); SETMAPDATA clears it first (SETMAPDATA@0xc). Not saved. |
| `0x2d4b47` | map_tile_grid | high | investigation | MPINIT's tile texture of each cell, 400 + k for map_tile_pictures slot k (SETMAPTEX loads slot k as texture 0x190 + k, SETMAPTEX@0x118): FIELD copies it into field_tile_grid (FIELD@0x15a). Not saved. |
| `0x2d4d2b` | map_height_grid | high | investigation | MPINIT's height of each cell, 0 to 20: FIELD copies it into field_height_grid (FIELD@0x168). Not saved. |
| `0x2d4f0f` | map_object_grid | high | investigation | MPINIT's object kind of each cell (1 to 5 the start points): SETMAPDATA places the unit setup slots on it (SETMAPDATA@0x160); FIELD copies it into field_object_grid (FIELD@0x185) and compares the two (FIELD@0x4bb). Not saved. |
| `0x2d50f3` | map_marker_grid | high | investigation | MPINIT's marker number of each cell, 1 to about 170: a slot goes where the object kind and the number match its unit_setup_start_kinds and unit_setup_markers (SETMAPDATA@0x179..0x199); FIELD copies it into field_marker_grid (FIELD@0x193). Not saved. |
| `0x2d52d7` | map_tile_pictures | high | investigation | MPINIT's tile pictures of the map in play, slots 0 to 34 used: SETMAPTEX loads slot k as texture 0x190 + k (SETMAPTEX@0x118); SETMAPDATA clears them first (SETMAPDATA@0x0). Not saved. |
| `0x2d533d` | land_kind_colors | med | investigation | LAINIT's land kind colour, 0xRRGGBB (white for plain land, 0xacffff for water …): FIELD passes a non-zero one to gfx-draw-color for the cell (FIELD@0xb117..0xb12c). Not saved. |
| `0x2d53a1` | land_kind_draw_flags | low | investigation | LAINIT's one write, 1 for land 91 テーマパーク (LAINIT@0x186): a set flag sends the cell's tile down another drawing path (FIELD@0xa765..0xa7f5). Not decoded further. Not saved. |
| `0x2d5405` | land_kind_adaptations | high | investigation | LAINIT's land kind adaptation class, 1 to 6 (0 impassable): INIT2 names them in GS[0xb911] + class, 移動不可 … 荒地適応 (INIT2@0xa0..0xbe), which FIELD's cell panel shows (FIELD@0x116a0); MVSEEK, SETRANGE, SETROUTE, ATSEEK, SETCUBE and CHECKSS2 read it (MVSEEK@0x47a, SETCUBE@0x2c6 …). Not saved. Names: `adaptation_names`, element 0 naming 0. |
| `0x2d546b` | object_kind_pictures | high | investigation | OBINIT's object kind picture: FIELD gives each kind on the map a texture slot from 500 up in field_object_kind_textures (FIELD@0x54e..0x584) and SETMAPTEX loads the picture into it (SETMAPTEX@0x162..0x185). Not saved. |
| `0x2d5853` | object_kind_sounds | med | investigation | OBINIT's object kind sound effects: FIELD plays column 0 at FIELD@0x86fe..0x871b and column 1 at FIELD@0x67dd..0x67fa. What sets each off is not decoded. Not saved. |
| `0x2d6023` | object_kind_widths | med | investigation | OBINIT's object kind picture width, 32 to 1020: FIELD's draw-texture size (FIELD@0xaa74, @0x8838). Not saved. |
| `0x2d640b` | object_kind_heights | med | investigation | OBINIT's object kind picture height, 90 to 2000: FIELD's draw-texture size, and a frame row's offset (FIELD@0xa96e, @0xaa7b). Not saved. |
| `0x2d67f3` | object_kind_y_offsets | med | investigation | OBINIT's object kind vertical drawing offset, -340 to 540, 29 kinds (FIELD@0xaa9e, @0x885b). Not saved. |
| `0x2d6bdb` | object_kind_frames | med | investigation | OBINIT's object kind animation cells, 1 to 60: above 1, and with G[0xcd25] bit 2 clear, FIELD animates the picture with object_kind_frame_times (FIELD@0xa890..0xa8c8). Not saved. |
| `0x2d6fc3` | object_kind_frame_times | med | investigation | OBINIT's object kind animation time, 50 to 120, 38 kinds (FIELD@0xa8ba). Not saved. |
| `0x2d73ab` | object_kind_turn_rows | med | investigation | Never written by any OBINIT layer: when set, FIELD draws the picture row (4 - field_rotation) mod 4 (FIELD@0xa952..0xa97c). Not saved. |
| `0x2d7793` | object_kind_depth_sides | low | investigation | OBINIT's object kind depth side, 1 (32 kinds) or -1 (16): 1 draws the object at the cell's depth G[0x226be1] plus 100, -1 takes the other branch (FIELD@0xaa07..0xaa31, @0x878d, @0x6802). Not saved. |
| `0x2d7b7b` | object_kind_draw_modes | low | investigation | OBINIT's object kind draw value, 1 for 25 kinds, passed to gfx-draw-color (FIELD@0x88be..0x88cc, @0xaacb). Not decoded. Not saved. |
| `0x2d7f63` | object_kind_classes | low | investigation | OBINIT's object kind class: 1 for 19 kinds (目的地, 危険地帯 …), 2 for 19 (財宝, イベント, 鉄扉 …), else 0. FIELD tests it when it scans a map (FIELD@0x4e4), plays the second sound for class 0 or 2 (FIELD@0x67b3..0x67fa) and tests 3 (FIELD@0xa984). Not decoded further. Not saved. |
| `0x2d834b` | object_kind_passable | med | investigation | OBINIT's object kind passable flag, 1 for 74 kinds: MVSEEK blocks a cell whose object kind has 0 (MVSEEK@0x1b7..0x1f5); SETROUTE and FIELD read it (SETROUTE@0x1aa, FIELD@0x8be2, @0x11822). Not saved. |
| `0x2d8733` | object_kind_attack_blocks | med | investigation | OBINIT's object kind flag, 1 for 219 kinds (walls, pillars …): ATSEEK stops at such a cell (ATSEEK@0xb87..0xb95) and FIELD's cell panel shows × for it, else ○ (FIELD@0x117e6..0x117fc). Not saved. |
| `0x2d8b1b` | object_kind_player_only | med | investigation | OBINIT's object kind flag, 1 for 財宝 and 目的地: FIELD leaves the object alone for a unit whose faction G[0x8da2f] is not 1 (FIELD@0x8ea1..0x8ecb). Not saved. |
| `0x2d8f03` | object_kind_opening_skills | med | investigation | OBINIT's object kind skill, 1051 (解錠, 17 kinds) or 1052 (破壊, 54): ATSEEK takes the cell as a target for that skill (ATSEEK@0x611..0x646), and FIELD's cell panel shows its name from SKINIT's GS[0x18ff0] (FIELD@0x117a4..0x117ab). Not saved. |
| `0x2d92eb` | object_kind_listed | med | investigation | OBINIT's object kind flag, 1 for 306 kinds: FIELD's cell panel shows the object (its name, skill and flags) only for these (FIELD@0x11743..0x11822), and FIELD@0x4c6d tests it. Not saved. |
| `0x2d96d3` | object_kind_height_offsets | med | investigation | OBINIT's object kind height offset, -7 to -1, 15 kinds (水面 -4, 橋 -2 …): FIELD moves the object's y by 30 per step, the unit a height step takes (FIELD@0xa71e..0xa73a, @0xa74c). Not saved. |
| `0x2d9abc` | unit_setup_start_kinds | high | investigation | USINIT's start point object kind of each slot, 1 to 5 (2 for 2,876 slots, 1 for 1,209): with unit_setup_markers it finds the slot's cell (SETMAPDATA@0x160..0x199). Not saved. |
| `0x2d9aee` | unit_setup_markers | high | investigation | USINIT's marker number of each slot, matched against map_marker_grid (SETMAPDATA@0x179..0x18b). Not saved. |
| `0x2d9b20` | unit_setup_objects | med | investigation | USINIT's object kind, 77 slots: FIELD writes it into field_object_grid at the slot's cell and does not run SALLYUN for the slot (FIELD@0x374e..0x3773). Not saved. |
| `0x2d9b52` | unit_setup_factions | high | investigation | USINIT's faction of each slot, 1 to 4 (1 the player's): SETUN copies it into the unit's G[0x8da2f] (SETUN@0x38); FIELD sorts the slots by it at entry (FIELD@0x265..0x2c4) and takes a player slot's unit from the roster (FIELD@0x36ae..0x36e7). Not saved. |
| `0x2d9b84` | unit_setup_facings | low | investigation | USINIT's value 0 to 3 of each slot, which FIELD copies into the placed unit's G[0x8daf7], beside its column G[0x8da93] and row G[0x8dac5] (FIELD@0x3720..0x3746). Probably the facing; not verified. Not saved. |
| `0x2d9bb6` | unit_setup_units | high | investigation | USINIT's unit of each slot (1 クラウス, 2 ヘルミィナ …; 198 ids): a non-player slot places it (FIELD@0x36ef..0x3702); a player slot with a unit below 100 that has joined takes that unit from the roster (FIELD@0x27f..0x2bc, @0x334..0x3d8); SETUN marks a match (SETUN@0x536..0x56e). Not saved. |
| `0x2d9be8` | unit_setup_marks | low | investigation | USINIT's flag, 1 for 15 slots: SETUN sets bit 5 of the unit's G[0x8d9fd] (SETUN@0x573..0x588), FIELD bit 1 of the roster entry's G[0xd08cc] (FIELD@0x3b2..0x3c7). Not decoded. Not saved. |
| `0x2d9c1a` | unit_setup_unit_flags | low | investigation | USINIT's value, 1 for 48 slots, which SETUN copies into the unit's G[0x8da61] (SETUN@0x4b). Not decoded. Not saved. |
| `0x2d9c4c` | unit_setup_level_bonuses | high | investigation | USINIT's level added to stage_enemy_levels for the slot's unit, 1 to 10 (SETUN@0x3ab..0x3b9); CALCSPEC reads it too. Not saved. |
| `0x2d9c7e` | unit_setup_params | low | investigation | USINIT's value, 83 distinct from 1, which SETUN copies into the unit's G[0x8e3f3] (SETUN@0x5e). Not decoded. Not saved. |
| `0x2d9cb0` | unit_setup_items | med | investigation | USINIT's item of each slot by difficulty G[0xcd00]: when non-zero SETUN puts it in the unit's first G[0x8e1ff] cell, over the unit's own, and in G[0x8e38f] when G[0x18b594] of it is 2 (SETUN@0x233..0x28c). Not saved. |
| `0x2d9d14` | unit_setup_difficulty_masks | high | investigation | USINIT's difficulty mask, 1 or 2: the slot is not placed when its bit G[0xcd00] is set, tested with check-bit (FIELD@0x34e5..0x3508). Not saved. |
| `0x2d9d46` | unit_setup_required_flags | high | investigation | USINIT's two flags that must both be set for the slot to be placed, flag v being G[0x1b80 + v - 1] (FIELD@0x3509..0x3560). Not saved. |
| `0x2d9daa` | unit_setup_barring_flags | high | investigation | USINIT's two flags either of which keeps the slot off the field (FIELD@0x3563..0x35ba). Not saved. |
| `0x2d9e0e` | unit_setup_ambush_flags | low | investigation | USINIT's flag, 1 for 203 slots: FIELD opens a two-way choice (待ち構える, 身を隠してやり過ごす) for the slot's unit (FIELD@0x96d9..0x972a). Not decoded further. Not saved. |
| `0x2d9e40` | unit_setup_arrivals | med | investigation | USINIT's arrival mode: 0 placed at entry; 1 (812 slots) placed at the start of its faction's turn once unit_setup_arrival_turns and the arrival flags allow (FIELD@0x246..0x254, @0x43b1..0x440b); 2 (7 slots) a placed unit rechecked at those turns (FIELD@0x934d..0x939b). Not saved. |
| `0x2d9e72` | unit_setup_arrival_turns | high | investigation | USINIT's arrival turn, 1 to 30: a non-zero one holds the slot back until field_turn equals it (FIELD@0x35c8..0x35f2). Not saved. |
| `0x2d9ea4` | unit_setup_arrival_flags | high | investigation | USINIT's two flags that must be set for the slot to arrive (FIELD@0x35f3..0x364a). Not saved. |
| `0x2d9f08` | unit_setup_arrival_barring_flags | med | investigation | Never written by any USINIT layer: two flags either of which stops the slot's arrival (FIELD@0x364d..0x36a4). Not saved. |
| `0x2d9f6c` | unit_setup_columns | high | investigation | The slot's column, which SETMAPDATA finds on map_object_grid (SETMAPDATA@0x1a0..0x1a7); FIELD places the unit there (FIELD@0x43b); RTN_M027, RTN_M038 and RTN_M054 read it. Not saved. |
| `0x2d9f9e` | unit_setup_rows | high | investigation | The slot's row, found with the column (SETMAPDATA@0x1ac..0x1b3; FIELD@0x447). Not saved. |
| `0x2d9fd0` | stage_briefing_pictures | high | investigation | STINIT2's briefing picture, stages 2 to 325 (0x1f1e for all 102): CAMP sets it as texture 0x4a and draws it beside the lines (CAMP@0x1c73..0x1c96). Not saved. |
| `0x2da3b8` | stage_backgrounds | high | investigation | STINIT's field background picture, all 129 stages: SETMAPTEX loads it as texture 0x52 (SETMAPTEX@0x2a); FIELD draws it (FIELD@0x9b60, @0x9d70, @0xa609). Not saved. |
| `0x2da7a0` | stage_overlay_pictures | med | investigation | STINIT's two overlay layers' pictures, 112 stages: SETMAPTEX loads layer k as texture 0x53 + k (SETMAPTEX@0x6a); FIELD animates them with the stage_overlay_* fields (FIELD@0xab49..0xadb0). Not saved. |
| `0x2daf70` | stage_sort_keys | high | investigation | STINIT's stage order, 10 to 3250, 103 stages: CAMP sorts the stages by it with sort-indices-by-key-sum before choosing the next one (CAMP@0xf03). No lookup reads it. Not saved. |
| `0x2db358` | stage_overlay_draw_values | low | investigation | STINIT's overlay layer draw value, 1 or 3, passed to gfx-draw-color (FIELD@0xacc9). Not saved. |
| `0x2dbb28` | stage_overlay_fades | low | investigation | STINIT's overlay layer fade value, 100 in column 1 of four stages (FIELD@0xacef). Not saved. |
| `0x2dc2f8` | stage_overlay_color_times | med | investigation | STINIT's overlay layer colour loop time, 4000 for four stages: FIELD runs animate-gfx-color-loop with it (FIELD@0xacdd). Not saved. |
| `0x2dcac8` | stage_overlay_shifts | low | investigation | STINIT's overlay layer translation amount, 40 for four stages (FIELD@0xadb0). Not saved. |
| `0x2dd298` | stage_overlay_shift_times | low | investigation | Never written by any STINIT layer: FIELD reads it with the translation (FIELD@0xad8c). Not saved. |
| `0x2dda68` | stage_overlay_columns | med | investigation | STINIT's overlay layer frame columns, 1, 5 or 6 (FIELD@0xab49). Not saved. |
| `0x2de238` | stage_overlay_rows | med | investigation | STINIT's overlay layer frame rows, 1, 6 or 7 (FIELD@0xab72). Not saved. |
| `0x2dea08` | stage_overlay_cells | med | investigation | STINIT's overlay layer animation cells, 1, 35 or 36 (FIELD@0xac35). Not saved. |
| `0x2df1d8` | stage_overlay_cell_times | med | investigation | STINIT's overlay layer animation time, 2000 or 3000 (FIELD@0xac4e). Not saved. |
| `0x2df9a8` | stage_overlay_scales | med | investigation | STINIT's overlay layer scale, 110 to 410 (FIELD@0xac8a). Not saved. |
| `0x2e0178` | stage_weather_kinds | med | investigation | STINIT's 3D weather, 45 stages: 2 snow, 3 and 4 leaves, any other non-zero rain; SETMAPTEX sets it up unless G[0xcd25] bit 3 is set (SETMAPTEX@0x18f..0x364). Not saved. |
| `0x2e0560` | stage_weather_amounts | med | investigation | STINIT's weather amount, 50 to 500 (SETMAPTEX@0x18f..0x364). Not saved. |
| `0x2e0948` | stage_weather_resources | med | investigation | STINIT's weather textures or meshes (0x1f04 is HAPPA.CMO), SETMAPTEX's weather setup (SETMAPTEX@0x18f..0x364). Not saved. |
| `0x2e1118` | stage_maps | high | investigation | STINIT's map, the MPINIT and USINIT key: FIELD copies it into current_map_id on entry (FIELD@0xa2); CAMP offers only stages with one (CAMP@0x116a..0x117f). A stage's map is its own id, except base stages 27 to 53: 27 has map 26 and 34 map 32, each with unit variant 2, the stages between map s - 1 and the rest s - 2. Not saved. |
| `0x2e1500` | stage_tints | med | investigation | STINIT's field tint, 0xRRGGBB, 76 stages: FIELD fills field_tint's five cells with it, 0xffffff when 0 (FIELD@0xcb..0xf4). Not saved. |
| `0x2e18e8` | stage_bgm | high | investigation | STINIT's field BGM track (BGM032 to BGM052, 0x1000001 an append's): FIELD copies it into field_bgm (FIELD@0xba..0xc1), which it plays (FIELD@0x730); SC5510, $2$SC5520 and $3$SC5540 read it again. Not saved. |
| `0x2e1cd0` | stage_unit_variants | high | investigation | STINIT's unit setup variant, the second USINIT key: 1 for 127 stages, 2 for two; FIELD copies it into current_unit_setup_variant (FIELD@0xae). Not saved. |
| `0x2e20b8` | stage_enemy_levels | high | investigation | STINIT's base level of the units it places, 1 to 90: SETUN starts from it, raises it to G[0xbc87d] when G[0xccff] bit 2 is set, adds the slot's unit_setup_level_bonuses and 5 x the difficulty G[0xcd00], then keeps it between the unit's G[0x124ce7] and its class's G[0x133b30] (SETUN@0x37e..0x40b); a set G[0x30fb33] replaces it (SETUN@0x36f); CALCSPEC reads it too. Not saved. |
| `0x2e24a0` | stage_voice_units | med | investigation | STINIT's opening voice unit, 22 stages (1 for 20): FIELD copies it into G[0xdb95a] and reads the unit's voice cells (FIELD@0x3981..0x39d0). Not saved. |
| `0x2e2888` | stage_voices | med | investigation | STINIT's opening voice, 32 stages: FIELD plays it (FIELD@0x3a37), else PLAYCRY with 0x19 (FIELD@0x3a48). Not saved. |
| `0x2e2c70` | stage_goals | high | investigation | STINIT's goals (FIELD@0x2b1f..0x2e41): column 0 -1 every hostile faction gone, -2 every living side-1 unit of a hostile faction gone, v > 0 unit v defeated (a victory); column 1 an object kind (202 目的地, 38 stages) none of which is left, a victory; column 2 a flag set, a victory; column 3 a flag set, a defeat (flag v is G[0x1b80 + v - 1]). Not saved. |
| `0x2e3c10` | stage_turn_limits | high | investigation | STINIT's turn limit, 5 to 30, 14 stages: the battle ends when field_turn reaches it (FIELD@0x3f7e..0x3fd2); FIELDMENU shows it (FIELDMENU@0x1da). Not saved. |
| `0x2e3ff8` | stage_turn_limit_wins | high | investigation | STINIT's turn limit outcome, 1 for four stages: reaching the limit is then a victory, else a defeat (FIELD@0x3f7e..0x3fd2). Not saved. Values: 1 Yes. |
| `0x2e43e0` | stage_prerequisites | high | investigation | STINIT's prerequisite stage, 100 stages: CAMP offers the stage only once that one has a map and is in stage_cleared_flags (CAMP@0x11ba..0x11fe). Not saved. |
| `0x2e47c8` | stage_route_bits | high | investigation | STINIT's route, 1, 2 or 4: a non-zero value has CAMP offer the stage only when its bit G[0x42f4] is set, tested with check-bit (CAMP@0x118f..0x11b9). Not saved. |
| `0x2e4bb0` | stage_required_flags | high | investigation | STINIT's two required flags: CAMP offers the stage only when each non-zero flag v has G[0x1b80 + v - 1] = 1 (CAMP@0x121c). Not saved. |
| `0x2e5380` | stage_barring_flags | high | investigation | STINIT's two barring flags: CAMP does not offer the stage when one is set (CAMP@0x1276). Not saved. |
| `0x2e5b50` | stage_organize_flags | low | investigation | STINIT's one write, 1 for stage 1 (STINIT): ORGANIZE reads it for the current stage (ORGANIZE@0x802). Not decoded. Not saved. |
| `0x2e5f38` | stage_side_flags | med | investigation | STINIT's flag, 1 for the 26 stages 101..106, 231..235, 331..342 and 501..503: CAMP's choice of the next stage skips them (CAMP@0xf43..0xf51), and CAMP runs a camera move on return only after a stage without it (CAMP@0x2a4..0x2c8). Not saved. |
| `0x2e6321` | mission_rewards | high | investigation | MIINIT's reward by stage and mission slot 1 to 5, 20 to 30000: RESULT adds the rewards of the achieved missions to G[0xb27ec], capped to 0..999,999 (RESULT@0x6be..0x7cc); DRAWMISSION shows it (DRAWMISSION@0x662). Not saved. |
| `0x2e8a31` | mission_reward_items | high | investigation | MIINIT's item reward, 109 stages: RESULT runs ADDITEM with it and mission_reward_item_counts for an achieved mission (RESULT@0x73b..0x77b); DRAWMISSION shows it (DRAWMISSION@0x6a4). Not saved. |
| `0x2eb141` | mission_reward_item_counts | high | investigation | MIINIT's item reward count, always 1 (RESULT@0x76b, DRAWMISSION@0x74b). Not saved. |
| `0x2ed851` | mission_required_units | med | investigation | Never written by any MIINIT layer: a unit whose G[0xbb877] state must be 3 (low three bits) for the mission to open (CHECKMISSION@0x19e..0x1dc). Not saved. |
| `0x2eff61` | mission_required_bits | med | investigation | Never written by any MIINIT layer: a bit, of G[0xc0ae4][c][v / 31] bit v mod 31, that some unit c with G[0xbb8dc] state 3 must have for the mission to open (CHECKMISSION@0x1dd..0x275). Not saved. |
| `0x2f2671` | mission_open_flags | med | investigation | Never written by any MIINIT layer: three required flags a mission slot, at 3 x slot + k (CHECKMISSION@0x276..0x2da). Not saved. |
| `0x2f9ba1` | mission_open_barring_flags | med | investigation | Never written by any MIINIT layer: three barring flags a mission slot, at 3 x slot + k (CHECKMISSION@0x2db..0x314). Not saved. |
| `0x3010d1` | mission_kinds | high | investigation | MIINIT's mission kind, every stage's slots 1 to 5: 1 defeat every enemy, 2 defeat units (of mission_targets' kind, 0 any), 3 capture units, 4 a given unit defeats units, 5 obtain items, 6 take objects of a kind, 8 achieve every other mission, 9 win within a number of turns (FIELD@0x7dce..0x8e6a, ADDITEM@0x1ea, CHECKMISSION@0x329..0x3e5). Not saved. |
| `0x3037e1` | mission_targets | high | investigation | MIINIT's mission target, by kind: a unit for 2 and 3, the acting unit for 4, an item for 5, an object kind for 6 (12, 財宝); 0 any (FIELD@0x7de0..0x8e55, ADDITEM@0x1fc). Not saved. |
| `0x305ef1` | mission_counts | high | investigation | MIINIT's mission count, 1 to 30, slots 1 to 4: the progress mission_progress must reach, or the turn limit for kind 9 (CHECKMISSION@0x36e, @0x3c1..0x3d7); CHECKMISSION writes the open missions' number into it for kind 8 (CHECKMISSION@0x14c..0x157). Not saved. |
| `0x308601` | mission_goal_flags | med | investigation | Never written by any MIINIT layer: three flags a mission slot that must be set before CHECKMISSION marks it achieved (CHECKMISSION@0x3e6..0x44b). Not saved. |
| `0x311a98` | class_change_targets | high | investigation | SETCCTABLE: up to four classes a class can change into, with class_change_target_counts (SETCCTABLE@0x0..0x17f). Not saved; INIT2@0x48a rebuilds it on every boot and load. |
| `0x312e20` | glossary_unlocked_flags | high | investigation | 1 for each unlocked glossary entry (SETINFO@0x39..0x11c). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x313208` | profile_unlocked_flags | high | investigation | 1 for each unlocked character book entry (SETINFO@0x13b..0x266). Not saved; SETINFO rebuilds it whenever it runs. |
| `0x314592` | character_best_levels | high | investigation | CAMP@0xfd8..0x104c: each character's best roster_levels among its own roster units (flags & 7 == 3); awakening_goal_levels is tested against it. Not saved. |
| `0x314d64` | scenario_alt_pictures | low | investigation | A second picture per scenario_id, for 1 and 2 only ($2$AUTORUN@0x9b, $3$AUTORUN@0x8c); GAMESTART draws it (GAMESTART@0x1dcf). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314d84` | scenario_pictures | med | investigation | A picture per scenario_id: SJ001 for 0 (INIT2@0x244), 1 and 2 from $2$ and $3$AUTORUN; GAMESTART draws it (GAMESTART@0xc46, 0x1519). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314da6` | scjump_chain_script_ids | high | investigation | Hook chain: slot 0 SCJUMP (INIT2@0x11d), slot n by $n$AUTORUN ($1$, $2$, $3$, $11$); FIELD (FIELD@0x6f) and CAMP (CAMP@0x80, 0xfe) call every nonzero slot. Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314dc6` | btaninit_chain_script_ids | high | investigation | Hook chain: slot 0 BTANINIT from INIT2 (INIT2@0x127), slot n $n$BTANINIT from $n$AUTORUN (for example $1$AUTORUN@0x64, $11$AUTORUN@0x64); FIELD walks it while the part's picture is 0 (FIELD@0xee25..0xee5d, @0xfb6f..0xfba7). Not saved; the drivers write it on every boot and load. |
| `0x314de6` | mpinit_chain_script_ids | high | investigation | Hook chain: slot 0 MPINIT (INIT2@0x12c), slot n by $n$AUTORUN ($1$, $2$, $3$, $11$); SETMAPDATA calls every nonzero slot, each before the same slot of usinit_chain_script_ids (SETMAPDATA@0xba). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314e06` | usinit_chain_script_ids | high | investigation | Hook chain: slot 0 USINIT (INIT2@0x131), slot n by $n$AUTORUN ($1$, $2$, $3$, $11$); SETMAPDATA calls every nonzero slot (SETMAPDATA@0xd2). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314e46` | cpinit_chain_script_ids | high | investigation | Hook chain: slot 0 CPINIT (INIT2@0x136), slot n by $n$AUTORUN ($1$, $2$, $3$, $11$); SETCP calls every nonzero slot (SETCP@0x36). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x314e66` | tumes_chain_script_ids | high | investigation | Hook chain: slot 0 TUMES (INIT2@0x122), slot n by $n$AUTORUN ($1$, $2$, $3$, $11$); TUTORIAL calls the slots until tutorial_handled is set (TUTORIAL@0x531). Not saved; INIT2 rebuilds it at every boot and load. |
| `0x6` | — | low | auto-shape | array |
| `GS 0x3f3` | — | low | auto-shape | array |
| `GS 0x407` | — | low | auto-shape | array |
| `GS 0x4d0` | — | low | auto-shape | array |
| `GS 0x4e4` | — | low | auto-shape | array |
| `0x7d6` | — | low | auto-shape | array |
| `0xbbe` | — | low | auto-shape | array |
| `0xfa6` | — | low | auto-shape | array |
| `0x138e` | — | low | auto-shape | array |
| `0x1776` | — | low | auto-shape | array |
| `0x42f9` | — | low | auto-shape | array |
| `0x46e9` | — | low | auto-shape | array |
| `0x473c` | — | low | auto-shape | array |
| `0x4750` | — | low | auto-shape | array |
| `0x4764` | — | low | auto-shape | array |
| `0x4778` | — | low | auto-shape | array |
| `0x478c` | — | low | auto-shape | array |
| `0x47a0` | — | low | auto-shape | array |
| `0x5768` | — | low | auto-shape | array |
| `0x57c5` | — | low | auto-shape | array |
| `0x7eda` | — | low | auto-shape | array |
| `0xa5ea` | — | low | auto-shape | array |
| `GS 0xb7e2` | — | low | auto-shape | array |
| `0xcd0c` | — | low | auto-shape | array |
| `0xcd12` | — | low | auto-shape | array |
| `0x8d186` | — | low | auto-shape | array |
| `0x8d1bc` | — | low | auto-shape | array |
| `0x8d5a4` | — | low | auto-shape | array |
| `0x8d5d6` | — | low | auto-shape | array |
| `0x8d60e` | — | low | auto-shape | array |
| `0x8d9fd` | — | low | auto-shape | array |
| `0x8da2f` | — | low | auto-shape | array |
| `0x8da61` | — | low | auto-shape | array |
| `0x8da93` | — | low | auto-shape | array |
| `0x8dac5` | — | low | auto-shape | array |
| `0x8daf7` | — | low | auto-shape | array |
| `0x8db29` | — | low | auto-shape | array |
| `0x8db5b` | — | low | auto-shape | array |
| `0x8db8d` | — | low | auto-shape | array |
| `0x8dbbf` | — | low | auto-shape | array |
| `0x8dbf1` | — | low | auto-shape | array |
| `0x8dc23` | — | low | auto-shape | array |
| `0x8dedf` | — | low | auto-shape | array |
| `0x8df11` | — | low | auto-shape | array |
| `0x8df43` | — | low | auto-shape | array |
| `0x8df75` | — | low | auto-shape | array |
| `0x8dfa7` | — | low | auto-shape | array |
| `0x8dfd9` | — | low | auto-shape | array |
| `0x8e00b` | — | low | auto-shape | array |
| `0x8e03d` | — | low | auto-shape | array |
| `0x8e38f` | — | low | auto-shape | array |
| `0x8e3c1` | — | low | auto-shape | array |
| `0x8ee1b` | — | low | auto-shape | array |
| `0x8ee4d` | — | low | auto-shape | array |
| `0x8ee7f` | — | low | auto-shape | array |
| `0x8eeb1` | — | low | auto-shape | array |
| `0x8eee3` | — | low | auto-shape | array |
| `0x8ef15` | — | low | auto-shape | array |
| `0x8ef79` | — | low | auto-shape | array |
| `0x8efab` | — | low | auto-shape | array |
| `0x8efdd` | — | low | auto-shape | array |
| `0x8f109` | — | low | auto-shape | array |
| `0x8f13c` | — | low | auto-shape | array |
| `0x8f141` | — | low | auto-shape | array |
| `0x9259b` | — | low | auto-shape | array |
| `0x925a5` | — | low | auto-shape | array |
| `0xb239d` | — | low | auto-shape | array |
| `0xd08cc` | — | low | auto-shape | array |
| `0xd7ff2` | — | low | auto-shape | array |
| `0xd8024` | — | low | auto-shape | array |
| `0xd80ba` | — | low | auto-shape | array |
| `0xd811f` | — | low | auto-shape | array |
| `0xd853c` | — | low | auto-shape | array |
| `0xd856e` | — | low | auto-shape | array |
| `0xd895c` | — | low | auto-shape | array |
| `0xd8a01` | — | low | auto-shape | array |
| `0xd8a27` | — | low | auto-shape | array |
| `0xd8a3b` | — | low | auto-shape | array |
| `0xdb96f` | — | low | auto-shape | array |
| `0xdb984` | — | low | auto-shape | array |
| `0xdba4c` | — | low | auto-shape | array |
| `0xdbb1b` | — | low | auto-shape | array |
| `0xdbb30` | — | low | auto-shape | array |
| `0xdbbf8` | — | low | auto-shape | array |
| `0xeed78` | — | low | auto-shape | array |
| `0xef930` | — | low | auto-shape | array |
| `0x1167c1` | — | low | auto-shape | array |
| `0x1167c7` | — | low | auto-shape | array |
| `0x1167cd` | — | low | auto-shape | array |
| `0x11f08e` | — | low | auto-shape | array |
| `0x12278c` | — | low | auto-shape | array |
| `0x1227a2` | — | low | auto-shape | array |
| `0x1227aa` | — | low | auto-shape | array |
| `0x12353b` | — | low | auto-shape | array |
| `0x12354f` | — | low | auto-shape | array |
| `0x1371e0` | — | low | auto-shape | array |
| `0x226234` | — | low | auto-shape | array |
| `0x22623e` | — | low | auto-shape | array |
| `0x226266` | — | low | auto-shape | array |
| `0x22718d` | — | low | auto-shape | array |
| `0x228c7b` | — | low | auto-shape | array |
| `0x22942e` | — | low | auto-shape | array |
| `0x229460` | — | low | auto-shape | array |
| `0x229492` | — | low | auto-shape | array |
| `0x2296b1` | — | low | auto-shape | array |
| `0x30fb35` | — | low | auto-shape | array |
| `0x31030c` | — | low | auto-shape | array |
| `0x31030e` | — | low | auto-shape | array |
| `0x3106f7` | — | low | auto-shape | array |
| `0x3106fc` | — | low | auto-shape | array |
| `0x310702` | — | low | auto-shape | array |
| `0x310aea` | — | low | auto-shape | array |
| `0x310ed3` | — | low | auto-shape | array |
| `0x3112bf` | — | low | auto-shape | array |
| `0x3116aa` | — | low | auto-shape | array |
| `0x31497c` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | SYSTEM4's mode loop (SYSTEM4@0x334..0x75b): 1 the scene pass, 2 NOVEL, 4 FIELD, 5 CAMP; other values stop the game. GAMESTART starts a new game in 5 (GAMESTART@0x2390). Saved. |
| `0x1` | system_next_mode | high | investigation | The mode SYSTEM4 moves to after a scene pass or the queue's end, when positive (SYSTEM4@0x321, 0x6d8). Saved. |
| `0x2` | system_base_mode | med | investigation | CAMP copies system_mode here before a walk when it is not 1 (CAMP@0x38..0x46). Saved. |
| `0x1b64` | current_scene_script_id | high | investigation | The script SYSTEM4 calls for the scene (SYSTEM4@0x357, 0x51b); SC0000 when scene_script_ids holds 0 (SYSTEM4@0x36a). Saved. |
| `0x42f4` | scenario_id | high | investigation | The scenario: 0 本編, 1 第二部 ($2$), 2 第三部 ($3$), named by scenario_names (SAVE@0x2a88); SCJUMP's base, $1$ and $11$ rules need 0, $2$'s 1 and $3$'s 2; GAMESTART reads it. Saved. |
| `0x46e1` | font_setup_state | high | investigation | 2 once SYSTEM4 has set the message font up (SYSTEM4@0x29d..0x2ce, 0x4d6..0x507); INITCONFIG2 writes 0 (INITCONFIG2@0x40); 212 scene scripts test it ($1$SC2060@0xbe2). Saved. |
| `0x46e8` | scjump_context_id | high | investigation | SCJUMP's context, 0 to 12, set before a walk by CAMP (CAMP@0x33, 0xb1, 0xf6b), FIELD (FIELD@0x22) and PRISON (PRISON@0xa); SCJUMP dispatches on it (SCJUMP@0x7e), SETADVFLAG too (SETADVFLAG@0xa). Saved. |
| `0xd50a` | awakening_selected_unit | med | investigation | The character whose goals AWAKEEVENT shows and starts. Saved. |
| `0xd50b` | awakening_selected_goal | med | investigation | The goal AWAKEEVENT starts; CAMP@0x115f marks it done (bit 4) once it is no longer open. Saved. |
| `0x14e25` | current_map_id | high | investigation | The map in play, from stage_maps (FIELD@0xa2): the key of MPINIT's and USINIT's branches (MPINIT@0x0, USINIT@0x0) and the row of map_cell_states. Saved. |
| `0x8b4ba` | field_bgm | high | investigation | The field's BGM, from stage_bgm (FIELD@0xc1), played through G[0x10a993] (FIELD@0x730); $2$SC4000, $3$SC4010 set 0x15 and $2$SC5520, $3$SC5540 set a stage's. Saved. |
| `0x8d180` | field_move_target_x | med | investigation | The cell column a moving provider or ATRTN sends the unit to; FIELD moves the unit there on result value 2 (FIELD@0x4847). Saved. |
| `0x8d181` | field_move_target_y | med | investigation | The cell row of field_move_target_x (FIELD@0x484c). Saved. |
| `0x8d182` | field_action_target_x | med | investigation | The cell column of the chosen action's target (RTN_M013@0xf1..0xf8, RTN_M021@0x155, ATRTN@0x1df); BTANINIT2's parts 3, 4 and 6 are drawn there (FIELD@0xec68). Saved. |
| `0x8d183` | field_action_target_y | med | investigation | The cell row of field_action_target_x (RTN_M013@0xfd..0x104, RTN_M021@0x163). Saved. |
| `0x8d9f9` | current_unit_setup_variant | high | investigation | The USINIT variant in play, from stage_unit_variants (FIELD@0xae); USINIT's branches test it with current_map_id (USINIT@0x0..0x15). Saved. |
| `0x8d9fa` | current_stage_id | high | investigation | The stage in play: CAMP sets it from next_stage_id on a sortie (CAMP@0xafe), SC0000 to 1 (SC0000@0xeba), $2$SC0010 to 201, $3$SC0020 to 301, AWAKEEVENT from G[0x164c61] (AWAKEEVENT@0x959). Every STINIT, STINIT2 and MIINIT reader indexes by it. Saved. |
| `0x8ede9` | field_unit_actions | med | investigation | The action a provider chose for field unit u, an action list entry's value (0 the plain attack, else a skill), for example RTN_M013@0x109..0x110 and ATRTN@0x1ed..0x1f4; FIELD acts with it on result value 4. Saved. |
| `0x8ef47` | field_unit_absorbers | med | investigation | The unit that took field unit u over: SETSSABSORB writes the acting unit G[0x30fb31] into the cell of G[0x8d9fc] (SETSSABSORB@0xa5..0xac); while nonzero MVRTN walks routine 901 for u (MVRTN@0x5..0x13). FIELD clears it at its start (FIELD@0x1b8) and the acting unit's own (FIELD@0x7629..0x763e); RETREATUN clears the cells naming a leaving unit (RETREATUN@0xe5..0x114). Saved. |
| `0xb27ed` | next_stage_id | high | investigation | The stage CAMP offers: the first stage in stage_sort_keys order with a map, no stage_side_flags, not cleared, on the route and with its prerequisite and flags met (CAMP@0xefe..0xf62, @0x1165..0x12b8); CAMP shows its title and briefing (CAMP@0x1c73, @0x1d68) and SAVE its title (SAVE@0x1316). Saved. |
| `0xd895b` | field_save_requested | high | investigation | 1 after an action with item 401 (SKACT@0x0..0x5f); FIELD clears it and runs SAVE (FIELD@0x92b5..0x92db). Saved. |
| `0xd89c5` | boot_done | high | investigation | INIT2's last write, 1 (INIT2@0x6c0). Not saved; INIT2 rebuilds it at every boot and load. |
| `0xd89c6` | load_restore_pending | med | investigation | Set by CALLBACK_LOAD (CALLBACK_LOAD@0x25d); INIT2 runs its unit loop and its BGM restore only when it is set (INIT2@0x397, 0x5bf). Not saved. |
| `0xd8a5d` | chain_walk_slot | high | investigation | The slot FIELD and CAMP walk scjump_chain_script_ids by (FIELD@0x52, CAMP@0x63). Not saved. |
| `0x10a993` | bgm_current_track | high | investigation | The BGM track playing, read back on a load (INIT2@0x5ca), set by MMODE (MMODE@0x959) and ROOM (ROOM@0xcb). Not saved. |
| `0x10ab24` | room_guide_id | high | investigation | The extras room's guide, drawn by room_guide_weights (ROOM@0x35..0xaf). Not saved. |
| `0x1167d3` | glossary_entry_id | high | investigation | The glossary entry INFOVO shows (INFOVO@0x129e). Not saved. |
| `0x11b5f4` | profile_entry_id | high | investigation | The character book entry INFOCH shows (INFOCH@0x1203). Not saved. |
| `0x11eca5` | rule_book_entry_id | high | investigation | The rules book entry INFOBA shows (INFOBA@0x1260). Not saved. |
| `0x1213ba` | current_voice_setting | high | investigation | The voice setting of the line's speaker (SC2010@0x101b..0x109e), 0 without a speaker; the volume is G[0xcd37][it] (SC2010@0x1138). Not saved. |
| `0x1213bb` | current_speaker_sex | high | investigation | unit_sexes[speaker] of the line (SC2010@0x1036), 0 without a speaker. Not saved. |
| `0x122791` | calcarm_item | high | investigation | CALCARM's input, the item (CALCARM@0x0..0xdd); ARMORY (ARMORY@0x150a..0x1522), CALCSPEC, ASSIGNSALLY, BARRACKEQUIP, PRISONTREAT, INFOCLEX and INFOIT set it. Not saved. |
| `0x122792` | calcarm_level | high | investigation | CALCARM's input, the item's level from item_levels (CALCARM@0x82, @0xdd). Not saved. |
| `0x122793` | calcarm_experience | high | investigation | Set beside calcarm_level from item_experience by CALCARM's callers (ARMORY@0x150a..0x1522); DRAWARM draws it and the bar 138 × experience / need (DRAWARM@0x2d5, @0x35d); CALCARM does not read it. Not saved. |
| `0x123378` | tutorial_id | high | investigation | The tutorial TUTORIAL shows: it places its window at tutorial_window_x and tutorial_window_y of it (TUTORIAL@0x0, 0xc); 13 scripts set it. Not saved. |
| `0x12337a` | tutorial_handled | med | investigation | Cleared by TUTORIAL before its walk (TUTORIAL@0x501), set by the TUMES script that shows the tutorial ($3$TUMES@0x252); TUTORIAL stops the walk once it is set (TUTORIAL@0x51c). Not saved. |
| `0x123576` | current_unit_id | high | investigation | The unit id ADDUNIT, UNITECH, SETUN, CALCSPEC and CPINIT's unit branches read. Not saved. |
| `0x12ae8f` | current_class_id | high | investigation | The class id ADDUNIT, CALCSPEC, SETUN and CPINIT read; UNITECH and INIT2 set it from unit_classes. Not saved. |
| `0x189651` | item_in_work | high | investigation | The item an item script works on: ADDITEM adds item_count_in_work of it (ADDITEM@0x1..0x24b), CALCART describes it while skill_in_work is 0 (CALCART@0x22); 26 scripts. Not saved. |
| `0x2056b4` | skill_in_work | high | investigation | The skill a skill script works on: CALCART describes it ahead of item_in_work (CALCART@0x0), ADDSKILL teaches it (ADDSKILL@0x1..0xe6); ADDEXP, DRAWSKILL, SELACT; 28 scripts. Not saved. |
| `0x219ed5` | battle_effect_in_play | high | investigation | The effect BTANINIT's branches test: battle_animation_effects of the part (FIELD@0xee06..0xee11, @0xfb50..0xfb5b). Not saved: FIELD sets it for each part. |
| `0x219ed6` | battle_effect_part_in_play | high | investigation | The part 0..9 BTANINIT fills and FIELD draws (FIELD@0xedd7..0xede6, @0xface). Not saved: FIELD sets it. |
| `0x219ed7` | battle_animation_in_play | high | investigation | The BTANINIT2 animation FIELD plays: the item's G[0x1aa994 + G[0x2262c1]] when G[0x2262c1] is set, else the skill's G[0x219705 + G[0x2262c0]] when set, else the acting unit's G[0x8e38f] item's (FIELD@0xecbd..0xecfe). Not saved: FIELD sets it for each action. |
| `0x219ed8` | battle_effect_direction | high | investigation | (G[0x8daf7 + actor] - G[0x8b4b9] + 4) mod 4 (FIELD@0xed03..0xed18); 25 base effects and $2$'s 703 have a branch for each of 0..3, and FIELD picks the actor's frame row by it (FIELD@0x10b84). Not saved: FIELD sets it. |
| `0x219ed9` | battle_effect_vertical | high | investigation | 1 when the actor and the target lie farther apart on the screen vertically than horizontally, else 0 (FIELD@0xed1f..0xed4d); the part-2 effects 201..208 have a branch for each, and FIELD lays part 2 out by it (FIELD@0xf075). Not saved: FIELD sets it. |
| `0x2262c0` | exchange_skill | high | investigation | CALCDAMAGE's input, the action's skill: FIELD sets the actor's G[0x8ede9] (FIELD@0x6d0a..0x6d11), PREACT and RTN_M023 too; CALCDAMAGE reads its rows (CALCDAMAGE@0xc0, @0x163..0x1f5). Not saved. |
| `0x2262c1` | exchange_item | high | investigation | CALCDAMAGE's input, the action's item: FIELD sets the actor's G[0x8ee4d] (FIELD@0x6d16..0x6d1d), PREACT and RTN_M023 too (CALCDAMAGE@0x108..0x277). Not saved. |
| `0x2262c2` | exchange_steps_moved | med | investigation | CALCDAMAGE's input: the actor's G[0x8ef79] (FIELD@0x6d22..0x6d29; PREACT@0x545); CHECKSS2 makes it the count of 突撃 (105, CHECKSS2@0x2e1) and $2$CHECKSS2 of 突貫 (124, $2$CHECKSS2@0x132), whose descriptions give their row per step moved; CALCDAMAGE clears it (CALCDAMAGE@0xa7d). Not saved. |
| `0x2262c3` | exchange_mode_bits | high | investigation | CALCDAMAGE's input: bit 0 skips the rolls (CHECKSS@0x56b, CALCDAMAGE@0x705), bits 4 and 5 keep side 0's or side 1's skills out of CHECKSS (CHECKSS@0x1d..0x32), and with both set no SETSS chain runs (CALCDAMAGE@0x56d..0x57b); CALCDAMAGE clears it (CALCDAMAGE@0xa78). Not saved. |
| `0x22737d` | seek_mode | low | investigation | A mode the providers give ATSEEK and MVSEEK: 0x10000 (RTN_M014@0x22), 0x20000 (RTN_M035@0x22, ATRTN@0x7a) or 1 (RTN_M052@0x139). Its values' meaning is not decoded. Not saved. |
| `0x22737f` | range_origin_x | high | investigation | The column SETRANGE fills range_distances from (SETRANGE@0xc..0x1f); MVRTN sets it to the unit's G[0x8da93] (MVRTN@0x38..0x3f); CHECKSTAY tests the cell. Not saved. |
| `0x227380` | range_origin_y | high | investigation | The row of range_origin_x (MVRTN@0x44..0x4b). Not saved. |
| `0x227381` | seek_action | med | investigation | The action ATSEEK and MVSEEK seek for, set by the providers before calling them (RTN_M021@0x54, RTN_M031@0x3a). Not saved. |
| `0x227382` | seek_item | med | investigation | The item ATSEEK seeks for (RTN_M041@0x7e); 0 for a skill. Not saved. |
| `0x227383` | seek_unit | med | investigation | The unit ATSEEK and MVSEEK seek from, the acting field unit (RTN_M014@0x10, ATRTN@0x75). Not saved. |
| `0x229a9b` | routine_in_work | high | investigation | The routine MVRTN walks for field unit G[0x8d9fb]: 901 while field_unit_absorbers is set for it, else field_unit_routines (MVRTN@0x5..0x22). Not saved. |
| `0x229a9c` | routine_step_in_work | high | investigation | The step MVRTN tests and the providers read their parameters by, 0..49 (MVRTN@0xc8..0xde). Not saved. |
| `0x2d9abb` | unit_setup_cursor | high | investigation | The unit setup slot being placed: FIELD sets it before SETUN (FIELD@0x371b), which copies the slot's cells into the unit (SETUN@0x2c..0x5e); SELSALLY and ASSIGNSALLY read it (SELSALLY@0x7a9, ASSIGNSALLY@0x87e). Not saved. |
| `0x2e6320` | mission_slot_cursor | high | investigation | The mission slot FIELD and ADDITEM loop over, 0 to 9, when they count progress (FIELD@0x7d91, ADDITEM@0x1bc). Not saved. |
| `0x30fb32` | field_unit_in_work | high | investigation | The field unit (battle slot) a unit script works on, which 22 scripts set: ADDEXP reads its roster slot G[0x8dc23 + u], class G[0x8db8d + u] and unit G[0x8dbbf + u] (ADDEXP@0x0..0x1f); FIELD sets it to the acting unit G[0x8d9fb] or its target G[0x8d9fc] before ADDEXP (FIELD@0x68fd, @0x851f, @0x8527); SETACTLIST lists its actions. Not saved. |
| `0x31497a` | join_unit_id | med | investigation | UNITECH's argument: the unit to join. Not saved. |
| `0x31497b` | current_roster_slot | high | investigation | The roster slot ADDUNIT chose (0 when it fails), and the one later scripts work on. Not saved. |
| `0x314da4` | installed_appends_mask | high | investigation | Bit n set by $n$AUTORUN ($1$AUTORUN@0x8c, $2$AUTORUN@0x108, $3$AUTORUN@0x10a, $11$AUTORUN@0x82); SAVE copies it into a slot (SAVE@0x135f) and compares a slot's with it (SAVE@0xdab); scene scripts test a scene's needed appends against it ($2$SC0010@0x4f1). Not saved; the appends' AUTORUNs rebuild it at every boot and load. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1b80` | scene_played_flags | high | investigation | 1 once the scene has played: each scene script sets its own as its body starts (SC0000@0xe60, SC2000@0xe60); SCJUMP's rules test them (SCJUMP@0xab). Saved. |
| `0xad195` | item_known_flags | high | investigation | 1 once the item is known: ADDITEM sets it while G[0x12274c] and G[0x314e88] are 0 and stores it in the shared profile one cell at a time (ADDITEM@0x100..0x148); SETINFO loads them and counts them for the item book (SETINFO@0x309..0x3b0). Saved, and kept in the shared profile. |
| `0xae135` | skill_known_flags | high | investigation | 1 once the skill is known: ADDITEM for an item's skill, ADDSKILL for a skill 1 to 1999 (ADDSKILL@0xb2..0xe6) and ADDUNIT (ADDUNIT@0x394..0x3ac), each storing it in the shared profile, while G[0x12274c] and G[0x314e88] are 0; SETINFO counts them for the skill book (SETINFO@0x377). Saved, and kept in the shared profile. |
| `0xb3b76` | item_obtained_flags | high | investigation | 1 once the item was obtained (ADDITEM); GAMECLEAR stores it in the shared profile (GAMECLEAR@0x1292) and GAMESTART loads it with bit 3 of G[0xccfe] (GAMESTART@0x13e8..0x1469). Saved. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x2cbd` | replay_titles | high | investigation | SPINIT: the replay's title (SETEROS@0x59). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x2e4d` | music_titles | med | investigation | MUINIT: the track's title. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x2eb1` | option_item_names | high | investigation | OPINIT1: the item's name (CONFIG1@0x339d, CONFIGCV@0xf26). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x3e51` | option_item_descriptions | high | investigation | OPINIT1: two help lines, at 200 x page + 2 x item (CONFIG1@0x3b13). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x5d91` | new_game_option_names | high | investigation | GSINIT: the option's name, チュートリアル, 難易度, ユニット成長 and others. Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x5db9` | new_game_option_help | high | investigation | GSINIT: two help lines (GAMESTART@0x228d). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x5e09` | glossary_titles | high | investigation | VIINIT: the entry's name; a nonempty one marks an entry (SETINFO@0x5b). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x61f1` | glossary_lines | high | investigation | VIINIT: the entry's three lines (INFOVO@0x129e). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x6da9` | profile_names | high | investigation | CIINIT: the entry's name; a nonempty one marks an entry (SETINFO@0x15d). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x7191` | profile_lines | high | investigation | CIINIT: the entry's three lines (INFOCH@0x1297). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x7d49` | rule_book_titles | high | investigation | BIINIT: the entry's name (INFOBA@0x816). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x8131` | rule_book_lines | high | investigation | BIINIT: the entry's three lines (INFOBA@0x1260). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x8ce9` | speaker_names | high | investigation | CNINIT: a speaker's full name, the table's leader (202 speakers 1..973; a speaker id is a unit id). 182 scenes put it on the plate when the name form is 0 ($1$SC2060@0x16f54). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x90d1` | speaker_name_forms | high | investigation | CNINIT: the plate's names by the scene's name form G[0x46e5] 0..5 (column 0 the name, others epithets such as 蒼鎧の天使); out of range the plate shows ？？？？ ($1$SC2060@0x16f63..0x16f92). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xa841` | voice_setting_labels | high | investigation | CVINIT: a setting's name, description and cast (？？？？ for settings 0..3); CONFIG2, CONFIGCV. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xb3f9` | voice_setting_descriptions | high | investigation | CVINIT: what the generic voices 1..3 are for (男性のモブキャラ（…） ..); CONFIG2. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xb7ee` | kind_names | med | investigation | AFINIT: names by row and number, rows 1 to 8: rows 1 to 4 the kinds of item classes 1 to 4 (row 1: 重要 回復 絵札 成長 素材 本; row 2: 拳 杖 短剣 剣 連接 斧 槍 弓), rows 5 and 6 the groups of skill kinds 2 and 3, row 7 the groups of kinds 4 to 6, row 8 天 冥 理 造 神, the factions of G[0x8e3c1] in order (CHECKSS2@0xca..0xdf, $3$CHECKSS2@0x1b7..0x29b). The records' values fit the rows; no script reads the grid by an operand in its range. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xb911` | adaptation_names | high | investigation | INIT2: 0 移動不可, then the six adaptations in the order of skill_adaptations' columns, 空中適応 to 荒地適応 (INIT2@0xa0..0xbe); FIELD draws the one of a land kind's G[0x2d5405] value (FIELD@0x116a0..0x116a7). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xb918` | unit_names | high | investigation | EBINIT: a unit's name (201 units); DRAWRESUME@0x5c2 and eight other screens. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xbd00` | unit_race_names | med | investigation | EBINIT: the unit's kind shown under its name (貴族睡魔, 睡魔, 大天使; 201 units). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xc0e8` | class_names | high | investigation | CLINIT: a class's name, the table's leader (人間と成った魔族 ..); DRAWRESUME@0x631 under the unit's name, INFOCL, SHOWRECRUIT. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xc4d0` | class_change_texts | high | investigation | BRINIT: the rule's two condition lines (輪廻条件：LV１５以上, 素材条件：LV１０以上の【理】); SELCC. Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0xcca0` | awakening_goal_names | high | investigation | AWINIT: a goal's name, the table's leader, keyed by 30 x character + goal (114 goals, 31..633); an empty name is no goal (CAMP@0x10b8). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x141d0` | item_names | high | investigation | ITINIT: the item's name (DRAWTIP, DRAWARM@0x1277, DRAWEQUIP@0x255, ARMORY@0xcfd). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x15170` | item_lines | high | investigation | ITINIT: the description's lines, columns 0 to 2 (DRAWTIP@0x53a, DRAWARM@0x12dd). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x18ff0` | skill_names | high | investigation | SKINIT: the skill's name (DRAWTIP, DRAWARM@0x13a3, DRAWEQUIP@0x1d7, DRAWSKILL; 16 sites). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x197c0` | skill_lines | high | investigation | SKINIT: the description's three lines (DRAWTIP@0x527, DRAWSKILL@0x1338). Not saved; INIT2 rebuilds it on every boot and load. |
| `GS 0x1af30` | land_kind_names | high | investigation | LAINIT's land kind names, ids 0 to 91 (断崖, 平地, 川 …): FIELD's cell panel shows the name of the land under the cursor (FIELD@0x11665). Not saved. |
| `GS 0x1af94` | object_kind_names | high | investigation | OBINIT's object kind names, ids 1 to 947 (スタート地点① to ⑤, 財宝, 目的地, 壁 …): FIELD's cell panel shows it for a listed kind (FIELD@0x11769). Not saved. |
| `GS 0x1bf34` | unit_setup_labels | med | investigation | USINIT's label of each slot (クラウス, 自由枠 for 988 slots, a unit's name …). No script reads it. Not saved. |
| `GS 0x1bf66` | stage_names | high | investigation | STINIT's stage titles, ids 1 to 503 (序説　闇の力を操りし者 …): CAMP shows the chosen stage's (CAMP@0x1d68), DRAWMISSION the current one's (DRAWMISSION@0x1a2), SAVE a slot's (SAVE@0x2abf). Not saved. |
| `GS 0x1c34e` | stage_goal_texts | med | investigation | STINIT's goal lines by stage: column 0 the victory goal and 1 a second line, 3 the defeat goal and 4 a second line; DRAWMISSION shows them (DRAWMISSION@0x216). Not saved. |
| `GS 0x1dabe` | stage_briefing_lines | high | investigation | STINIT2's briefing, up to ten lines a stage: CAMP draws each non-empty line of the chosen stage (CAMP@0x1cc6..0x1d37). Not saved. |
| `GS 0x201ce` | mission_texts | high | investigation | MIINIT's mission text by stage and slot 1 to 5 (敵を３体撃破 …): CHECKMISSION treats a slot with an empty one as no mission (CHECKMISSION@0x1d..0x2f). Not saved. |
| `GS 0x228de` | mission_display_texts | high | investigation | MIINIT's second copy of the mission texts, which RESULT and DRAWMISSION show (RESULT@0xb94, DRAWMISSION@0x5f9); three cells differ from mission_texts in a count. Not saved. |
| `GS 0x24fee` | scenario_names | high | investigation | 本編 (INIT2@0x23f), 第二部 ($2$AUTORUN@0x96), 第三部 ($3$AUTORUN@0x87), by scenario_id (SAVE@0x2a88). Not saved; INIT2 rebuilds it at every boot and load. |
| `GS 0x3ea` | — | med | auto-shape | string-table (written by SN0000) |
| `0x3ee` | — | med | auto-shape | string-table (written by CHECKCONFIG) |
| `GS 0x3f0` | — | med | auto-shape | string-table (written by SETEROS) |
| `GS 0x3f2` | — | med | auto-shape | string-table (written by CONFIG) |
| `GS 0x4cf` | — | med | auto-shape | string-table (written by BUNKI) |
| `GS 0x5ac` | — | med | auto-shape | string-table (written by CONFIG1) |
| `GS 0x2cbe` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cbf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cc9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cca` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ccb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ccc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ccd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cce` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ccf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd7` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd8` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cd9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cda` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cdb` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cdc` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cdd` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cde` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2cdf` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce0` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce1` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce2` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce3` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce4` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce5` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2ce6` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2de9` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2dea` | — | med | auto-shape | string-table (written by SPINIT) |
| `GS 0x2e4e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e4f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e50` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e51` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e52` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e53` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e54` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e55` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e56` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e57` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e58` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e59` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5a` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5b` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5c` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5d` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5e` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e5f` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e60` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e61` | — | med | auto-shape | string-table (written by MUINIT) |
| `GS 0x2e62` | — | med | auto-shape | string-table (written by MUINIT) |
| `0x2f16` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f17` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f18` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f19` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f1a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f1b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x2f1c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2f7a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2f7b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2f7c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2f7d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2f7e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fde` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fdf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fe0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fe1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fe2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fe3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x2fe4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3042` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3043` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3044` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3046` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x310a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x310c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x310d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x310e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x310f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3110` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x316e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x316f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3170` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3171` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3172` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x31d2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x31d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x31d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x31d5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3236` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3237` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3238` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3239` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x323a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x323b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x323c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x323d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x329a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x329b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x329c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x329d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x32fe` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x32ff` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3362` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3363` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33c6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33c7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33c8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33c9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33ca` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33cb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x33cc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3ace` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3acf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3ad0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3ad1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f1b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f1c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f1d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f1e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f1f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f20` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f21` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f22` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f23` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f24` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f25` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f26` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f27` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3f28` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3fe3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3fe5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3fe7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3fe8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3fe9` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x3feb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40ab` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40ac` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40ad` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40ae` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40af` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b7` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x40b8` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4173` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4174` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4175` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4176` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4177` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4178` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x417b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x417c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4303` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4307` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4308` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4309` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430a` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x430f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4310` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43cb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43cc` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43cd` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43ce` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43cf` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43d0` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43d1` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43d2` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43d3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x43d4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4493` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4495` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4497` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4499` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x455b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x455d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x455f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4560` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4561` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4562` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4563` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4564` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4565` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4567` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4569` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4623` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4625` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4627` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4629` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x46eb` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x46ec` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x46ed` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x46ee` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x47b3` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x47b4` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x47b5` | — | med | auto-shape | string-table (written by OPINIT1) |
| `0x47b6` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x487b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x487c` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x487d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x487e` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x487f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4881` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4883` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4884` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4885` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4887` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x4888` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x568b` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x568d` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x568f` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5691` | — | med | auto-shape | string-table (written by OPINIT1) |
| `GS 0x5d92` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d93` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d94` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d9c` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d9d` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d9e` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5d9f` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5da0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5da6` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5da8` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5db0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dbb` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dbc` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dbd` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dbe` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dbf` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dc0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dcf` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd0` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd1` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd2` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd3` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd4` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd5` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd6` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd7` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5dd8` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5de3` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5de4` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5de7` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5de8` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5df7` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5df8` | — | med | auto-shape | string-table (written by GSINIT) |
| `GS 0x5e0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e0c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e0d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e11` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e13` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e14` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e16` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e19` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e1f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e20` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e21` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x5e24` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61f9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61fa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61fb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61fc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61fd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61fe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x61ff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6200` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6201` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6202` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6203` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6204` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6205` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6206` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6207` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6208` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6209` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x620f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6210` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6211` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6212` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6213` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6214` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6215` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6216` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6217` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6218` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6219` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x621f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6220` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6221` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6222` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6223` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6224` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6225` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6226` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6227` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6228` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6229` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x622f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6230` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6231` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6232` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6233` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6234` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6235` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6236` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6237` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6238` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6239` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x623f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6240` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6241` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6242` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6243` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6244` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x6daa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6dab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6dac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6dad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6dae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6daf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x6db7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7194` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7195` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7196` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7197` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7198` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7199` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x719f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71a9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71aa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71ab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71ac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71ad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71ae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71af` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71b9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71ba` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71bb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71bc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x71bd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x7d4a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d4b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d4c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d4d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d4e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d4f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d50` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d51` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d52` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d53` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d54` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d55` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d56` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d57` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d58` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d59` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d5a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d5b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d5c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d5d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d5e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d60` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d61` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d62` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d63` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d64` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d65` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d66` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d67` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d68` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d69` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d6f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d70` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d71` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d72` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d73` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d74` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d75` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d76` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d77` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d78` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d79` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d7f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d80` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d81` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d82` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d83` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x7d84` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8134` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8135` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8136` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8137` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8138` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8139` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x813f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8140` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8141` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8142` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8143` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8144` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8145` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8146` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8147` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8148` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8149` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x814f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8150` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8151` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8152` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8153` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8154` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8155` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8156` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8157` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8158` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8159` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x815a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x815b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x815c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x815e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x815f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8161` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8162` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8163` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8164` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8165` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8166` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8167` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8168` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8169` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x816f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8170` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8171` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8172` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8176` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8177` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8178` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8179` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x817f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8180` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8181` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8182` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8183` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8184` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8185` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8186` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8187` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8188` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8189` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x818f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8190` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8191` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8192` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8193` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8194` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8195` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8196` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8197` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8198` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8199` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819a` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819b` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819c` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819d` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819e` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x819f` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81a9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81aa` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ab` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ac` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ad` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ae` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81af` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81b9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ba` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81bb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81bc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81bd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81be` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81bf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81c9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ca` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81cb` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81cc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81cd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81ce` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81cf` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d5` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d6` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d7` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d8` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81d9` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81da` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81db` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81dc` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81dd` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81de` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81df` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81e0` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81e1` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81e2` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81e3` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x81e4` | — | med | auto-shape | string-table (written by BIINIT) |
| `GS 0x8cea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ceb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cec` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ced` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cee` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cf0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cf1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cf2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cf3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8cf9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8db2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8db3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8db4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ede` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8edf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ee0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ee1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ee8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ee9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8eea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ef2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ef3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ef4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8ef5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8efc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8efd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8efe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8eff` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f00` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f06` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f07` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f10` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f11` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f12` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f1f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f20` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f21` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f22` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f23` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f24` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f25` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f26` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f27` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f28` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f29` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f2a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f2e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f2f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f38` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f42` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f43` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f44` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f4c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f4d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f56` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f57` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f60` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f61` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f62` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f74` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f75` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f76` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f7e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f7f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f80` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8f81` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fa6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fa7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fa8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fb0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fb1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fb2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fba` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fbb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fd8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x8fd9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x900a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9014` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9015` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x901e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x901f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x903c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x903d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x903e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x903f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9040` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x906e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x906f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90a0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90aa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90ab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90d7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90e3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90e9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90ea` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90ef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90f5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90fb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x90fc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9101` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9102` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9107` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9108` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x910d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9131` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9587` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x958d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9593` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9c8f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9c95` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9c9b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9ca1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9ccb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9cd1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9cd7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d07` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d0d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d13` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d19` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d43` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d44` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d45` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d49` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d4f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d55` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d5b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d7f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9d85` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9dbb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9dc1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9dc7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9df7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9dfd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e03` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e09` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e0f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e15` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e1b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e21` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e27` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e2d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e33` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e39` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e3f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e45` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e4b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e51` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e57` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e6f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9e75` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9eab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9ee7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9eed` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9ef3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9f23` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9f29` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9f5f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9f65` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9f9b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fa1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fa7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa013` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa019` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa01f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa04f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa055` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa05b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa061` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa13f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa145` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa14b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa17b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa181` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa187` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa1b7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa1bd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa26b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa271` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa397` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa3d3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa3d9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa40f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa415` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa4c3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa4c9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa4cf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa4d5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa4db` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5ef` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa5f5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa71b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa757` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa75d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa843` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa844` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa846` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa847` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa849` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa84a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa84c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa84d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa84e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa84f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa850` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa851` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa852` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa853` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa854` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa855` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa856` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa857` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa858` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa859` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa85f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa860` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa861` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa862` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa863` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa864` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa865` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa866` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa867` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa868` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa869` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86a` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86b` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86c` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86d` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86e` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa86f` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xa870` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xb3fa` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xb3fb` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xb3fc` | — | med | auto-shape | string-table (written by CVINIT) |
| `GS 0xb80f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb810` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb811` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb812` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb813` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb814` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb82e` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb82f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb830` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb831` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb832` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb833` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb834` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb835` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb836` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb84f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb850` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb851` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb86f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb870` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb871` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb872` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb873` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb874` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb875` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb88f` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb890` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb891` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb892` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8af` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8b0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8b1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8b2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8b3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8b4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8cf` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d4` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d5` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8d6` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8ef` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8f0` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8f1` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8f2` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb8f3` | — | med | auto-shape | string-table (written by AFINIT) |
| `GS 0xb912` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb913` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb914` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb915` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb916` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb917` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0xb919` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb91f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb920` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb921` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb922` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb9e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb9e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xb9e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb0d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb0e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb0f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb10` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb17` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb18` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb19` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb21` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb22` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb23` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb24` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb2b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb2c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb2d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb2e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb2f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb35` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb36` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb3f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb49` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb50` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb51` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb52` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb53` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb54` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb55` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb56` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb57` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb58` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb59` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb5d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb5e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb67` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb71` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb72` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb73` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb85` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb90` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbb91` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbba3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbba4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbba5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbad` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbae` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbaf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbb0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbd5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbd6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbd7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbdf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbe0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbe1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbe9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbbea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc07` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc08` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc39` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc43` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc44` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc4d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc4e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc6b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc6c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc6d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc6e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc6f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc9d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbc9e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbccf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbcd9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbcda` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd01` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd02` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd03` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd04` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd05` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd06` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd07` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd08` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd09` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbd0a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbdc9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbdca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbdcb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbef5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbef6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbef7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbef8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbeff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf00` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf01` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf09` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf0a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf0b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf0c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf13` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf14` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf15` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf16` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf17` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf1d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf1e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf27` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf28` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf29` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf31` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf32` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf33` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf34` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf35` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf36` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf37` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf38` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf39` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf3f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf40` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf41` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf45` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf46` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf4f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf59` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf5a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf5b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf63` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf64` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf6d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf6e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf77` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf78` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf79` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf95` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf96` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf97` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbf98` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfbd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfbe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfbf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfc7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfc8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfc9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfd1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfd2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbfef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xbff0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc021` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc02b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc02c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc035` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc036` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc053` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc054` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc055` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc056` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc057` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc085` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc086` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc0b7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc0c1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc0c2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0xc0f3` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0f4` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0f5` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0f6` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0fd` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0fe` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc0ff` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc100` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc107` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc108` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc109` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc111` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc112` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc113` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc11b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc11c` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc11d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc125` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc126` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc127` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc12f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc130` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc131` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc139` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc13a` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc13b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc143` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc144` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc145` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc14d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc14e` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc14f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc279` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc27a` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc27b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2dd` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2de` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2df` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2e7` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2e8` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2e9` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2f1` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2f2` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2fb` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2fc` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2fd` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc2fe` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc305` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc306` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc30f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc310` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc311` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc319` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc31a` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc31b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc31c` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc31d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc323` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc324` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc327` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc32d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc32e` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc337` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc341` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc342` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc34b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc34c` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc355` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc356` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc35f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc360` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc373` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc374` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc37d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc37e` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc37f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3a5` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3a6` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3af` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3b0` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3b9` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3ba` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3d7` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc3d8` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc409` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc413` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc414` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc41d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc41e` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc43b` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc43c` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc43d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc43f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc46d` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc46e` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc49f` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc4a9` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc4aa` | — | med | auto-shape | string-table (written by CLINIT) |
| `GS 0xc4d1` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4d2` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4d3` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4e8` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4e9` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4ea` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4eb` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4ec` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4ed` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4fc` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4fd` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4fe` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc4ff` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc500` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc501` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc510` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc511` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc512` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc513` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc524` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc525` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc526` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc527` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc538` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc539` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc53a` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc53b` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc54c` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc54d` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc54e` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc54f` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc560` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc561` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc562` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc563` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc574` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc575` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc576` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc577` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc588` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc589` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc58a` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc58b` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc59c` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc59d` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc59e` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc59f` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8bc` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8bd` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8be` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8bf` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8d0` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8d1` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8d2` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8d3` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8e4` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8e5` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8f8` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8f9` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8fa` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc8fb` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc90c` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc90d` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc920` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc921` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc922` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc923` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc934` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc935` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc936` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc937` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc938` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc939` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc93a` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc93b` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc946` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc947` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc948` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc949` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc984` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc985` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc998` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc999` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9c0` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9c1` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9e8` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9e9` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9fc` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9fd` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9fe` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xc9ff` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca4c` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca4d` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca60` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca61` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca74` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xca75` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcab0` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcab1` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb28` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb29` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb3c` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb3d` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb78` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb79` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb7a` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcb7b` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcbdc` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcbdd` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcc54` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xcc55` | — | med | auto-shape | string-table (written by BRINIT) |
| `GS 0xccbf` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccc0` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccc1` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccc2` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccc3` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccc4` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccdd` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccde` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xccdf` | — | med | auto-shape | string-table (written by AWINIT) |
| `0xccfb` | — | med | auto-shape | string-table (written by AWINIT) |
| `0xccfc` | — | med | auto-shape | string-table (written by AWINIT) |
| `0xcd19` | — | med | auto-shape | string-table (written by AWINIT) |
| `0xcd37` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd38` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd55` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd56` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd73` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd74` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd91` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcd92` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcdaf` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcdb0` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcdcd` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0xcdce` | — | med | auto-shape | string-table (written by AWINIT) |
| `GS 0x14235` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14236` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14237` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1423a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1423b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1423c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14299` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1429a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1429e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1429f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14361` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143ca` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143cb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14429` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1442a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145ba` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145bb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1461d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1461e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1461f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14620` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14621` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14622` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14623` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14681` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14682` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14683` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14684` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14685` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14686` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146eb` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14749` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1474e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x147b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14811` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14812` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14813` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14814` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14815` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14816` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14875` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14876` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14877` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14878` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14879` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1487a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x148da` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x148db` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x148dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x148dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x149a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x149a2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x149a3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x149a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x149a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14a05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14a06` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14a07` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14a08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14a09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14acd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ace` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14acf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ad0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ad1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ded` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14def` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14df0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14df1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14df2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14df4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e52` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e56` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e57` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e5b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14e5c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14eb5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14eb6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14eb7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ebf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ec0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ec1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14ec2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f1e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f1f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f23` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f24` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14f7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14fe6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x14fe8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15045` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15046` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15047` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15048` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15049` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150ab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150af` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x150b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15304` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15305` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15306` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15308` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15309` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1530a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1530c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1530d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1530e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15318` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15319` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1531a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1531c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1531d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1531e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15320` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15321` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15322` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15494` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15495` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15496` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15498` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15499` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1549a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154ae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154be` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154c2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154d6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154ea` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154fa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154fc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154fd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x154fe` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x157b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15944` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15945` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15946` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15948` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15949` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1594a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1594c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1594d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1594e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15950` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15951` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15952` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15954` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15955` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15956` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15958` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15959` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1595a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1595c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1595d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1595e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15960` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15961` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15962` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15964` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15965` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15966` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ad4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ad5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ad6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ad8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ad9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x15ada` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1611c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1611d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16125` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16128` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16129` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162a4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162a5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162aa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x162bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16434` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16438` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16439` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1643c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1643d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16440` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16441` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16444` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16445` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16448` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16449` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165cc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165cd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165d9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165dc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165dd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x165e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16754` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16758` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16759` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1675a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1675c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1675d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1675e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16760` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16761` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16762` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16764` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16765` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16766` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16768` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16769` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1676a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168e8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168e9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x168f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a74` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a75` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a78` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a79` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a7a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a7c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a7d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a7e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a80` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a81` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a82` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a84` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a85` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a86` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a88` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a89` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16a8a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c04` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c05` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c08` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c09` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c0a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c0c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c0d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c0e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c10` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c11` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c12` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c14` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c15` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c16` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c18` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c19` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16c1a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d98` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16d9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16da0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16da4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x16da5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170b4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170b5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170b8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170b9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x170c6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17244` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17245` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17248` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17249` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1724c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1724d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17250` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17251` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17254` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17255` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17564` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17565` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17568` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17569` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1756c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1756d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17570` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17571` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17574` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x17575` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181e4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181e5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181ec` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181ed` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x181f9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18200` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18201` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18374` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18375` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18378` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18379` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18388` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18389` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1838c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1838d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1839c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1839d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183a0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x183a1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18504` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18505` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18508` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18509` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1850c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1850d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1850e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1852c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x1852d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18530` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18531` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18534` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18535` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18538` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18539` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18694` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18695` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18698` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18699` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186a8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186a9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186ac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186ad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186bc` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186bd` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186c0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x186c1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18824` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18825` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18828` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18829` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189c8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189c9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189d0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x189d1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b44` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b45` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b48` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b49` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b4c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b4d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b50` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b51` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b54` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18b55` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x18ff1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x18ff2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x18ff3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19055` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19056` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19057` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19058` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19059` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1905f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19060` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19061` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19062` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19063` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19064` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19065` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19066` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19067` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19068` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19069` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1906a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1906b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x190cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1911d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1911e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1911f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19120` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19121` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19122` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19123` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19127` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19128` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19129` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1912f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19130` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19131` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19132` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19133` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19134` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19135` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19136` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19137` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19138` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19139` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1913a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19181` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19182` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19183` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19184` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19185` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19186` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19187` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19188` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19195` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x192b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19375` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19376` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19377` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19378` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19389` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1938a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1938b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x193d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x193d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1940b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1940c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1943d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1943e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1943f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19440` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19441` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19442` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19443` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19444` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19445` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19446` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19447` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19448` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19449` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1944f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19450` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19451` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19452` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19453` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19454` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19455` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19456` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19457` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x194c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19505` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19506` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19507` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19508` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19569` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1956f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19570` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19571` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19572` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19573` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19577` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19578` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19579` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1957a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1957b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1957c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1957d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1957f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19580` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19581` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19582` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19583` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19584` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19586` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19587` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19588` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19589` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1958f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x195cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x195ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19600` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19601` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19602` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19603` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19604` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19631` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19632` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19633` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19634` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19635` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19636` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19637` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19638` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19639` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1963a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1963b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1963c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1963d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19695` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19696` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19697` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19698` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19699` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1969a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1969c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1969d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1969e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x196a0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1975e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1975f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x197c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x197c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x197c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x197c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198fb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198fe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x198ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19901` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19902` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19903` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19904` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19905` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19907` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19908` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19909` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1990a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1990b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1990d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1990e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19910` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19911` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19913` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19914` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19916` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19917` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19919` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1991a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1991c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1991d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1991f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19920` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19921` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19922` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19923` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19924` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19925` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19926` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19927` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19928` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19929` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1992f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19931` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19932` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a1b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a1c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a1e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a1f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a20` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a21` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a22` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a23` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a24` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a25` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a26` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a2d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a2e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a2f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a30` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a31` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a33` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a34` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a3c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a3d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a3f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a40` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a41` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a42` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a43` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a44` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a45` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a46` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a4c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a4f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a55` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a5d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19a5e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b47` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b48` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b49` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b4a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b4b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b4d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b4e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b50` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b51` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b53` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b54` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b56` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b57` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b59` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b5a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b65` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b66` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b68` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b69` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b6b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b6c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b6e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b6f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b71` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b72` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b75` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b78` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b81` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19b9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c73` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c74` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c76` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c77` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c79` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c7a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c7c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c7d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c7f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c80` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c82` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c85` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c88` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19c89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19caf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19cb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ff7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ff8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ffa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ffb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ffd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x19ffe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a000` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a001` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a003` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a004` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a006` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a007` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a24f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a250` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a252` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a253` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a255` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a256` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a258` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a259` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a28b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a28c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a28d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a28e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a28f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a290` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a291` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a292` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a293` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a378` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a37b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a37c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a411` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a414` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4d8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4da` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4db` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ea` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4ef` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4f2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4f5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a4f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5d3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5d4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5d6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5d9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5df` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5e9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5eb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5ec` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a5fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a600` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a603` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a606` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a609` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a60c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a60f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a612` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a615` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a618` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a61b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a61e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a621` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a624` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a627` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a62a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a62d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a630` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a633` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a636` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a639` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a63c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a63d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a63f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a642` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a645` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a648` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a6ff` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a700` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a701` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a702` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a703` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a704` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a705` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a706` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a707` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a708` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a709` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a70a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a82b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a82c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a82e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a82f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a831` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a832` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a834` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a835` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a837` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a838` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a83a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a83b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a83d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a83e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a840` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a841` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a843` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a844` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a846` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a847` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a849` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a84a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a855` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a856` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a858` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a859` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a85b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a85c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a85e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a85f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a861` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a862` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a864` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a865` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a867` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a868` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a86d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a86e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a870` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a871` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a873` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a874` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a876` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a877` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a879` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a87a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a87c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a87d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a882` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a883` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a885` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a886` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a888` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a889` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a88b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a88c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a88e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a88f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a890` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a891` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a892` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a893` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a894` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a895` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a896` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a897` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a898` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a899` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a89a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a89b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a89d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a89e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a957` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a958` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9ed` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9ee` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9f9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9fa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9fc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1a9fd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa83` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa84` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa86` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa87` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa89` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa8a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa8c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa8d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa8f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa90` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa92` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa93` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa95` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa96` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa98` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa99` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa9b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa9c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa9e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aa9f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1aaa8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abaf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abb9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abbb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abbc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abbe` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abbf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abc4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abc5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abc7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abc8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abcb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abd0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1abd1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ae0a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ae0b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ae0d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1ae0e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x1af31` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af32` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af33` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af3b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af45` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af46` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af47` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af48` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af49` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af4a` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af4f` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af50` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af51` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af52` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af59` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af5a` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af5b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af63` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af64` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af65` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af6d` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af6e` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af6f` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af70` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af77` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af78` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af8b` | — | med | auto-shape | string-table (written by LAINIT) |
| `GS 0x1af95` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1af96` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1af97` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1af98` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1af99` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1afa0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b05d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b05e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b05f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0c6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0cb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0cc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0cd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0ce` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0cf` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0d0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b0d2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b189` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b18a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b193` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b194` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b19d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b19e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b19f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1a9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1aa` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1b9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1ba` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1bb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1bc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1bd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1be` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1bf` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1c9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1ca` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1d9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1da` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1db` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1dc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1dd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1de` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1df` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1e8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1ed` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1ee` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1ef` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b1f7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b201` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b202` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b203` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b204` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b205` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b206` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b207` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b208` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b209` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b20a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b20b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b215` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b216` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b217` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b222` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b224` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b229` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22b` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22c` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b22f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b230` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b231` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b232` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b23d` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b23e` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b23f` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b240` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b241` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b242` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b243` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b244` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b245` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b246` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b247` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b248` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b249` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b24a` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2e8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2e9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2ea` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2eb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2ec` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2ed` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2ee` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2ef` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f0` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f1` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f2` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f3` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f4` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f5` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f6` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f7` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f8` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2f9` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2fa` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2fb` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2fc` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1b2fd` | — | med | auto-shape | string-table (written by OBINIT) |
| `GS 0x1bf35` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf36` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf37` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf38` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf39` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3a` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3b` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3c` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3d` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3e` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf3f` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf40` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf41` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf42` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf43` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf44` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf45` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf46` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf47` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf48` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf49` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4a` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4b` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4c` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4d` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4e` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf4f` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf50` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf51` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf52` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf53` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf54` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf55` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf56` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf57` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf58` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf59` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5a` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5b` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5c` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5d` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5e` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf5f` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf60` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf61` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf62` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf63` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf64` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf65` | — | med | auto-shape | string-table (written by USINIT) |
| `GS 0x1bf67` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf68` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf69` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf6f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf70` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf71` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf72` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf73` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf74` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf75` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf76` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf77` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf78` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf79` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf7f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf80` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf81` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf82` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf83` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf84` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf85` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf86` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf87` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf88` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf89` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf8f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf90` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf91` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf92` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf93` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf94` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf95` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf96` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf97` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf98` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf99` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf9a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1bf9b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c354` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c357` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c35a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c35d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c360` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c363` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c366` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c369` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c36c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c36f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c372` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c375` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c378` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c37b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c37c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c37e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c381` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c384` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c387` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c38a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c38d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c390` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c393` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c396` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c399` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c39c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c39f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3a2` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3a5` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3a8` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ab` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ae` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3b1` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3b4` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3b7` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ba` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3bd` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3c0` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3c3` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3c6` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3c9` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3cc` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3cf` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3d0` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3d2` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3d3` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3d5` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3d8` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3db` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3de` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3e1` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3e4` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3e7` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ea` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ed` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3f0` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3f3` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3f6` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3f9` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3fc` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c3ff` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c402` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c405` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c408` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c40b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c40e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c411` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c412` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c414` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c417` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c41a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c41d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c420` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c423` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c426` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c429` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c42c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c42f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c432` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c435` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c438` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c43b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c43e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c441` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c444` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c447` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c44a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c44d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c450` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c453` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c456` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c459` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c45c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c45f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c462` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c465` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c468` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c46b` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c46e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c471` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c474` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c477` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c478` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c47a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c47d` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c47e` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c480` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c483` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c484` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c486` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c489` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c48a` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c48c` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1c48f` | — | med | auto-shape | string-table (written by STINIT) |
| `GS 0x1dad2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dad9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dada` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dadc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dadd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dade` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dadf` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dae8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daea` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daeb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daec` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daf6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dafa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dafb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dafc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dafe` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1daff` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db00` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db04` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db05` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db06` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db08` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db09` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db0a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db0e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db0f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db10` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db12` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db13` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db14` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db18` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db19` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db1a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db1c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db1d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db1e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db22` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db23` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db24` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db26` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db27` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db28` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db2c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db2d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db2e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db30` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db31` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db32` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db36` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db37` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db38` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db3a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db3b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db3c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db40` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db41` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db42` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db44` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db45` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db46` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db4a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db4b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db4c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db4e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db4f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db50` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db54` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db55` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db56` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db58` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db59` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db5a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db5e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db5f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db60` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db62` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db63` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db64` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db65` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db68` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db69` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db6a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db6b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db6d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db6e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db6f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db72` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db73` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db74` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db75` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db77` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db78` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db79` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db7c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db7d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db7e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db80` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db81` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db82` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db86` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db87` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db88` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db89` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db8b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db8c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db8d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db90` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db91` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db92` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db94` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db95` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db96` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db9a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db9b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db9c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db9d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1db9f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dba9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbaa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbab` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbae` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbaf` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbb9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbba` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbbc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbbd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbbe` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbc9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbcc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbcd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbce` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbd8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbda` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbdb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbdc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbdd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbe6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbea` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbeb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbec` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbed` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbef` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbf9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbfa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbfe` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dbff` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc00` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc02` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc03` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc04` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc05` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc08` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc09` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc0a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc0b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc0d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc0e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc0f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc10` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc12` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc13` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc14` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc15` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc17` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc18` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc19` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc1c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc1d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc1e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc20` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc21` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc22` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc26` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc27` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc28` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc2a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc2b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc2c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc30` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc31` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc32` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc34` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc35` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc36` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc3a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc3b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc3c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc3e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc3f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc40` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc44` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc45` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc46` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc48` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc49` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc4a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc4e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc4f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc50` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc51` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc53` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc54` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc55` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc58` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc59` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc5a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc5c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc5d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc5e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc62` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc63` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc64` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc66` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc67` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc68` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc6c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc6d` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc6e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc70` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc71` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc72` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc76` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc77` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc78` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc7a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc7b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc7c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc80` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc81` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc82` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc84` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc85` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc86` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc87` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc8a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc8b` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc8c` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc8e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc8f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc90` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc94` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc95` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc96` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc98` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc99` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc9a` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc9e` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dc9f` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dca9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcaa` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcac` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcad` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcae` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcb9` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcbc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcbd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcbe` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc3` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc7` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcc8` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcca` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dccb` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dccc` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dccd` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd0` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd1` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd2` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd4` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd5` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x1dcd6` | — | med | auto-shape | string-table (written by STINIT2) |
| `GS 0x201d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201dc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201e3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201e4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201e6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201e7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201ed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201ee` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201ef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201f0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201f1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201fa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x201fb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20201` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20202` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20203` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20204` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20205` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2020b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2020c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2020d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2020e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2020f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20215` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20216` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20217` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20218` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20219` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2021f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20220` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20221` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20222` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20223` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20229` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2022a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2022b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2022c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2022d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20233` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20234` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20235` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20236` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20237` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2023d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2023e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2023f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20240` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20241` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20247` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20248` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20249` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2024a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2024b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20251` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20252` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20253` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20254` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20255` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2025b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2025c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2025d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2025e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2025f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20265` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20266` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20267` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20268` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20269` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2026f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20270` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20271` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20272` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20273` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20279` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2027a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2027b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2027c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2027d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20283` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20284` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20285` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20286` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20287` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2028d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2028e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2028f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20290` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20291` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20297` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20298` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20299` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2029a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2029b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202a1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202a2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202a3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202a4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202a5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ad` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ae` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202af` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202b5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202b6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202b7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202b8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202b9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202bf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202c0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202c1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202c2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202c3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202c9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202cb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202cc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202cd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202d3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202d4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202d5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202d6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202d7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202de` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202df` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202e0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202e1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202e7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202e8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202e9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202eb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202f1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202f2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202f3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202f4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202f5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202fb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202fc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202fd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202fe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x202ff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20305` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20306` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20307` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20308` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20309` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2030f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20310` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20311` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20312` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20313` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20319` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2031a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2031b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2031c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2031d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20323` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20324` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20325` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20326` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20327` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2032d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2032e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2032f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20330` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20331` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20337` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20338` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20339` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2033a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2033b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20341` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20342` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20343` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20344` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20345` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2034b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2034c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2034d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2034e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2034f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20355` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20356` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20357` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20358` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20359` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2035f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20360` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20361` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20362` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20363` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20369` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2036a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2036b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2036c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2036d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20373` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20374` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20375` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20376` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20377` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2037d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2037e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2037f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20380` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20381` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20387` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20388` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20389` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2038a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2038b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20391` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20392` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20393` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20394` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x20395` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2039b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2039c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2039d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2039e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2039f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203a5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203a6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203a7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203a8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203a9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203af` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203b0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203b1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203b2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203b3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203b9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203ba` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203bb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203bc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203bd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203c3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203c4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203c5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203c6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203cd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203ce` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203cf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203d0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203d1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203d7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203d8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203e1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203e2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203e3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203e4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x203e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228e9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228ea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228eb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228ec` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228ed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228f3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228f4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228f5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228f6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228fd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228fe` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x228ff` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22900` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22901` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22907` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22908` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22909` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2290a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2290b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22911` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22912` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22913` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22914` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22915` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2291b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2291c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2291d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2291e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2291f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22925` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22926` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22927` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22928` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22929` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2292f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22930` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22931` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22932` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22933` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22939` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2293a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2293b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2293c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2293d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22943` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22944` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22945` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22946` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22947` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2294d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2294e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2294f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22950` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22951` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22957` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22958` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22959` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2295a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2295b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22961` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22962` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22963` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22964` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22965` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2296b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2296c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2296d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2296e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2296f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22975` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22976` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22977` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22978` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22979` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2297f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22980` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22981` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22982` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22983` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22989` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2298a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2298b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2298c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2298d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22993` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22994` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22995` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22996` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22997` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2299d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2299e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x2299f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229a0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229a1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229a7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229a8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229a9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229aa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229ab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229b1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229b2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229b3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229b4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229b5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229bb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229bc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229bd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229be` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229bf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229c5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229c6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229c7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229c8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229c9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229cf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229d0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229d1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229d2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229d3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229d9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229da` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229db` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229dc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229dd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229e3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229e4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229e5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229e6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229e7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229ed` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229ee` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229ef` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229f0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229f1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229f7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229f8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229f9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229fa` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x229fb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a01` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a02` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a03` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a04` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a05` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a0b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a0c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a0d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a0e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a0f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a15` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a16` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a17` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a18` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a19` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a1f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a20` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a21` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a22` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a23` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a29` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a2a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a2b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a2c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a2d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a33` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a34` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a35` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a36` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a37` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a3d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a3e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a3f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a40` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a41` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a47` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a48` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a49` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a4a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a4b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a51` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a52` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a53` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a54` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a55` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a5b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a5c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a5d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a5e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a5f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a65` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a66` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a67` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a68` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a69` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a6f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a70` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a71` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a72` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a73` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a79` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a7a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a7b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a7c` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a7d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a83` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a84` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a85` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a86` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a87` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a8d` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a8e` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a8f` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a90` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a91` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a97` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a98` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a99` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a9a` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22a9b` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aa1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aa2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aa3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aa4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aa5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aab` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aac` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aad` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aae` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aaf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ab5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ab6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ab7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ab8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ab9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22abf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ac0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ac1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ac2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ac3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ac9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aca` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22acb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22acc` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22acd` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ad3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ad4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ad5` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ad6` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ad7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22add` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ade` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22adf` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ae0` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ae1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ae7` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ae8` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22ae9` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aea` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22aeb` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22af1` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22af2` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22af3` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22af4` | — | med | auto-shape | string-table (written by MIINIT) |
| `GS 0x22af5` | — | med | auto-shape | string-table (written by MIINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x5` | options_stored | high | investigation | 1 once the options have been stored in the shared profile: SYSTEM4 loads it and runs LOADCONFIG when it is set, else INITCONFIG, then sets it and stores it (SYSTEM4@0x17e..0x196). Saved, and kept in the shared profile. |
| `GS 0x3eb` | message_font_name | high | investigation | Option 8/4 ＡＤＶメッセージ, the message font (CONFIG1@0x2a06); INITCONFIG0 writes メイリオ (INITCONFIG0@0x38); SYSTEM4 and 209 scripts set it (SYSTEM4@0x2ab). Saved, and kept in the shared profile. |
| `GS 0x3ec` | ruby_font_name | high | investigation | Option 8/3 ＡＤＶルビ, the ruby font (CONFIG1@0x29f0); INITCONFIG0 writes ＭＳ ゴシック (INITCONFIG0@0x40); op 0x2fe takes it (SYSTEM4@0x2b1). Saved, and kept in the shared profile. |
| `GS 0x3ed` | parameter_font_name | high | investigation | Option 8/1 パラメータ, the parameter font (CONFIG1@0x29c4); INITCONFIG0 writes 游ゴシック (INITCONFIG0@0x48); 45 scripts read it. Saved, and kept in the shared profile. |
| `GS 0x3ef` | description_font_name | high | investigation | Option 8/2 説明文, the description font (CONFIG1@0x29da); INITCONFIG0 writes メイリオ (INITCONFIG0@0x50); 16 scripts read it (BUNKI@0x47). Saved, and kept in the shared profile. |
| `0x57c0` | scene_over_screen | med | investigation | FIELD copies scene_over_screen_flags of the scene here (FIELD@0x11cc5); set, SYSTEM4 keeps the field's screen under the scene (SYSTEM4@0x39c) and INIT2 rebuilds the map on a load (INIT2@0x540). Saved. |
| `0x57c2` | h_scenes_off | high | investigation | Option 1/7 Ｈシーンの実行, on when 0 (CONFIG1@0x1b03); INITCONFIG0 writes 0 (INITCONFIG0@0x30); 102 scene scripts test it ($2$SP0015@0xa39). Saved, and kept in the shared profile. |
| `0xcd02` | joystick_buttons | high | investigation | The ten pad buttons SYSTEM4 maps (SYSTEM4@0x1fe..0x22b), copied by INITCONFIG6 from one of three inline arrays by pad_layout (INITCONFIG6@0xe, 0x24, 0x3a); CONFIGJOY edits them. Saved, and kept in the shared profile. |
| `0xcd1a` | confirm_save_load | high | investigation | Options 4/1 and 4/2 確認メッセージ表示 (save, load), bits 0 and 1 (CONFIG1@0x1c12, 0x1c2a); INITCONFIG0 writes 3 (INITCONFIG0@0x20). Saved, and kept in the shared profile. |
| `0xcd1b` | confirm_commands | high | investigation | Options 4/3 タイトルへ戻る (bit 0) and 4/5 その他 (bit 2) of 確認メッセージ表示 (CONFIG1@0x1c42, 0x1c72); CONFIG1 also tests bits 1 and 4 for items OPINIT1 does not write; INITCONFIG0 writes 31 (INITCONFIG0@0x28). Saved, and kept in the shared profile. |
| `0xcd1c` | cursor_follow_bits | high | investigation | Options 1/5 and 1/6 マウスカーソル自動追尾 (choices, battle), bits 0 and 1 (CONFIG1@0x1aeb); INITCONFIG0 writes 3 (INITCONFIG0@0x8), GAMESTART too (GAMESTART@0x83a). Saved, and kept in the shared profile. |
| `0xcd1d` | screen_change_default_choice | high | investigation | Option 1/4 画面切替時の初期選択 (CONFIG1@0x1ac0); INITCONFIG0 writes 0 (INITCONFIG0@0x18); 59 scripts test it (ARMORY@0x1e5). Saved, and kept in the shared profile. |
| `0xcd1e` | autosave_off | high | investigation | Option 1/2 オートセーブの実行, on when 0 (CONFIG1@0x1a90); INITCONFIG0 writes 0 (INITCONFIG0@0x0); CAMP tests it (CAMP@0x33c). Saved, and kept in the shared profile. |
| `0xcd22` | new_game_tutorial_setting | med | investigation | New-game option 1, チュートリアル: GAMESTART stores the choice (GAMESTART@0x6c9). Saved. |
| `0xcd23` | male_voice_off | high | investigation | Option 11/2 Ｈシーン時の男性ボイス, on when 0 (CONFIG1@0x1e1d); INITCONFIG3 writes 0 (INITCONFIG3@0x8). Saved, and kept in the shared profile. |
| `0xcd24` | save_comment_kept | high | investigation | Option 1/3 上書きセーブ時のコメント削除, on when 0 (CONFIG1@0x1aa8); INITCONFIG0 writes 0 (INITCONFIG0@0x10); SAVE reads it. Saved, and kept in the shared profile. |
| `0xcd25` | effects_off_bits | high | investigation | Page 3's options システムエフェクト to 儀式完了エフェクト: item i on while bit i - 1 is clear (CONFIG1@0x1be5); INITCONFIG1 writes 0 (INITCONFIG1@0x20); 18 scripts test it (CAMP@0x1614). Saved, and kept in the shared profile. |
| `0xcd26` | battle_switch_bits | high | investigation | Options 2/1 ターン自動送り and 2/2 行動キャラ選択自動送り (bits 0, 1), 2/6 長考ボイス (bit 2 clear) and 2/7 常時ターン表示 (bit 3) (CONFIG1@0x1b3e..0x1bc6); INITCONFIG1 writes 3 (INITCONFIG1@0x0); FIELD and FIELDMENU test it. Saved, and kept in the shared profile. |
| `0xcd27` | background_voice_off | high | investigation | Option 12/2, the looping background voice of an event CG, on when 0 (CONFIG1@0x1e5b); INITCONFIG3 writes 0 (INITCONFIG3@0x10). Saved, and kept in the shared profile. |
| `0xcd28` | background_sound_off | high | investigation | Option 12/1, the looping background sound of an event CG, on when 0 (CONFIG1@0x1e43); INITCONFIG3 writes 0 (INITCONFIG3@0x18). Saved, and kept in the shared profile. |
| `0xcd29` | message_window_colour | high | investigation | Options 9/3 to 9/5 色変更 R, G, B: bytes 16, 8 and 0 (CONFIG1@0x279f..0x27e7); INITCONFIG2 writes 0 (INITCONFIG2@0x10); scene scripts draw the window in it ($1$SC2060@0x1626c). Saved, and kept in the shared profile. |
| `0xcd2a` | message_window_frame_off_bits | high | investigation | Options 9/7 ウィンドウ枠表示 and 9/8 ウィンドウ影表示, shown while bits 0 and 1 are clear (CONFIG1@0x1d89); INITCONFIG2 writes 0 (INITCONFIG2@0x18). Saved, and kept in the shared profile. |
| `0xcd2b` | voice_continues_past_page | high | investigation | Option 11/1 文章切替時の音声継続 (CONFIG1@0x1e07); INITCONFIG3 writes 1 (INITCONFIG3@0x0). Saved, and kept in the shared profile. |
| `0xcd2c` | speaker_colour_bits | high | investigation | Options 6/6 and 6/7 キャラクター別縁色 and 文字色, bits 0 and 1 (CONFIG1@0x1d14, 0x1d2c); INITCONFIG2 writes 2 (INITCONFIG2@0x8). Saved, and kept in the shared profile. |
| `0xcd2d` | text_edge_on | high | investigation | Option 6/5 ＡＤＶ文字効果／縁表示 (CONFIG1@0x1cfe); INITCONFIG2 writes 1 (INITCONFIG2@0x0); 192 scene scripts read it. Saved, and kept in the shared profile. |
| `0xcd2e` | message_window_alpha | high | investigation | Option 9/1 透明度【通常】, 0 to 255 (CONFIG1@0x2773); INITCONFIG2 writes 180 (INITCONFIG2@0x20). Saved, and kept in the shared profile. |
| `0xcd2f` | message_window_alpha_cg | high | investigation | Option 9/2 透明度【ＣＧ表示時】, 0 to 255 (CONFIG1@0x2789); INITCONFIG2 writes 180 (INITCONFIG2@0x25). Saved, and kept in the shared profile. |
| `0xcd30` | novel_background_alpha | high | investigation | Option 9/6 透明度【ノベルモード時】, 0 to 255 (CONFIG1@0x2804); INITCONFIG2 writes 128 (INITCONFIG2@0x30). Saved, and kept in the shared profile. |
| `0xcd34` | pad_input_bits | high | investigation | Options 13/3 ＸＩｎｐｕｔ使用 (bit 0), 13/4 ＤｉｒｅｃｔＩｎｐｕｔ使用 (bit 1 clear) and 13/5 マルチ入力対応 (bit 4) (CONFIG1@0x1eb7..0x1ef3); INITCONFIG5 writes 3 (INITCONFIG5@0x0); SYSTEM4 passes it to op 0x30c (SYSTEM4@0x230). Saved, and kept in the shared profile. |
| `0xcd35` | pad_layout | med | investigation | 0 to 2: CONFIGJOY steps it modulo 3 (CONFIGJOY@0xd14), INITCONFIG6 picks the button array by it (INITCONFIG6@0x0..0x3a) and 58 scripts index button pictures by it (ARMORY@0xb42); INITCONFIG writes 1 (INITCONFIG@0x22). Saved, and kept in the shared profile. |
| `0xcd36` | field_input_bits | high | investigation | Options 13/6 to 13/8, bit item - 6 (CONFIG1@0x1f17); INITCONFIG5 writes 2 (INITCONFIG5@0x8); FIELD and SELACT test it (FIELD@0x1333). Saved, and kept in the shared profile. |
| `0xd11f` | voice_name_colors | high | investigation | The player's name colour for each voice setting, negative until set; INIT2@0x281..0x2e2 fills it from voice_setting_colors and stores it in the shared profile, CONFIGCV changes it, and scenes colour the name and text with it by G[0xcd2c]'s bits (SC2010@0x1718b..0x171cf). Saved, and in the shared profile. |
| `0x8b4b2` | field_active | high | investigation | 1 while the game is in the field: FIELD sets it (FIELD@0x18), CAMP clears it (CAMP@0xa9); with G[0x57c0] set, a load reruns SETMAPDATA, SETMAPTEX and SETCUBE (INIT2@0x540..0x554). Saved. |
| `0x8d608` | field_fast_move | high | investigation | Option 2/3 戦場移動高速化 (CONFIG1@0x1b56); INITCONFIG1 writes 0 (INITCONFIG1@0x8); FIELD reads it (FIELD@0x179b). Saved, and kept in the shared profile. |
| `0x8d60b` | field_panels_off_bits | high | investigation | Options 2/4 仲間リスト表示 and 2/5 ミニマップ表示, shown while bits 0 and 1 are clear (CONFIG1@0x1b81); INITCONFIG1 writes 0 (INITCONFIG1@0x10); FIELD tests it (FIELD@0x312c). Saved, and kept in the shared profile. |
| `0x1213b9` | current_voice_muted | high | investigation | 1 when the line's voice is not played: G[0x42f9][current_voice_setting] is 1, or G[0x57c1] is 1, the speaker is male and bit 0 of G[0xcd23] is set (SC2010@0x10c0..0x10f8). Not saved. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x14e26` | field_phase | med | investigation | 0 when a stage starts: FIELD then sets the stage up from STINIT (FIELD@0xa, @0x8a..0x100); FIELD sets 2 and 1 later (FIELD@0x898, @0xacc). CAMP (CAMP@0xaea), SC0000, $2$SC0010, $3$SC0020 and AWAKEEVENT clear it before a stage. Saved. |
| `0x8b4b7` | field_width | high | investigation | The field's columns, from map_width (FIELD@0x11f); SETCUBE and MVSEEK read it (SETCUBE@0x7d, MVSEEK@0x1a2). Saved. |
| `0x8b4b8` | field_height | high | investigation | The field's rows, from map_height (FIELD@0x124); SETCUBE reads it (SETCUBE@0x48). Saved. |
| `0x8b4b9` | field_rotation | med | investigation | A quarter-turn count 0 to 3, cleared on entry (FIELD@0xc6): SETCUBE turns its four directions by it (SETCUBE@0xda..0xe1), FIELD picks object_kind_turn_rows' row from it (FIELD@0xa960), SELSALLY and ASSIGNSALLY read it. Saved. |
| `0x8b4bb` | field_scale | low | investigation | The field's scale, passed to set-gfx-range-scale-target (FIELD@0x1b13..0x1b18); FIELD divides the steps of G[0x8b4b3] and G[0x8b4b4] by it (FIELD@0xda1..0xdc4). Saved. |
| `0x46e2` | — | low | auto-shape | index/counter? |
| `0x46ff` | — | med | auto-shape | record-table[stride 3] |
| `0x47c8` | — | med | auto-shape | record-table[stride 100] |
| `0x4f98` | — | med | auto-shape | record-table[stride 100] |
| `0x8be30` | — | med | auto-shape | record-table[stride 22] |
| `0x8c014` | — | med | auto-shape | record-table[stride 22] |
| `0x8c1f8` | — | med | auto-shape | record-table[stride 22] |
| `0x8cd95` | — | med | auto-shape | record-table[stride 20] |
| `0x8d9fb` | — | low | auto-shape | index/counter? |
| `0x8d9fc` | — | low | auto-shape | index/counter? |
| `0x8dc55` | — | med | auto-shape | record-table[stride 6] |
| `0x8dd81` | — | med | auto-shape | record-table[stride 7] |
| `0x8e06f` | — | med | auto-shape | record-table[stride 8] |
| `0x8e1ff` | — | med | auto-shape | record-table[stride 3] |
| `0x8e295` | — | med | auto-shape | record-table[stride 5] |
| `0x8f00f` | — | med | auto-shape | record-table[stride 3] |
| `0x8f0a5` | — | med | auto-shape | record-table[stride 2] |
| `0xd89fb` | — | low | auto-shape | index/counter? |
| `0xdb942` | — | low | auto-shape | index/counter? |
| `0xdb948` | — | med | auto-shape | current-entity-index? |
| `0x109f3b` | — | low | auto-shape | index/counter? |
| `0x122753` | — | med | auto-shape | record-table[stride 12] |
| `0x122783` | — | med | auto-shape | record-table[stride 4] |
| `0x123513` | — | med | auto-shape | record-table[stride 2] |
| `0x226be1` | — | med | auto-shape | record-table[stride 22] |
| `0x226dc5` | — | med | auto-shape | record-table[stride 22] |
| `0x226fa9` | — | med | auto-shape | record-table[stride 22] |
| `0x227384` | — | med | auto-shape | record-table[stride 22] |
| `0x227cf8` | — | med | auto-shape | record-table[stride 22] |
| `0x227edc` | — | med | auto-shape | record-table[stride 22] |
| `0x2280c0` | — | med | auto-shape | record-table[stride 22] |
| `0x2282a6` | — | med | auto-shape | record-table[stride 22] |
| `0x22848b` | — | med | auto-shape | current-entity-index? |
| `0x229066` | — | med | auto-shape | record-table[stride 22] |
| `0x22924a` | — | med | auto-shape | record-table[stride 22] |
| `0x2294c5` | — | med | auto-shape | record-table[stride 22] |
| `0x2296ad` | — | low | auto-shape | index/counter? |
| `0x2296af` | — | med | auto-shape | current-entity-index? |
| `0x30fb31` | — | low | auto-shape | index/counter? |
| `0x30fb3c` | — | med | auto-shape | record-table[stride 2] |
| `0x311a92` | — | low | auto-shape | index/counter? |
| `0x311a94` | — | med | auto-shape | current-entity-index? |
