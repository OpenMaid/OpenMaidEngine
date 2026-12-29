<!-- DO NOT EDIT -- generated from vm-map/globals-soukai.toml by tools/globals_build.py --build -->
# Global Variable Reference — soukai (generated)

695 globals (180 curated, 515 auto shape-inferred). Source of truth: `vm-map/globals-soukai.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[2000]

Built by: `boot`.

SCINIT's scenes keyed by number. 100 to 999 are the story and the patrols; 1040 to 1999 are what BTJUMP shows of a battle, and have a script only. Flag n of story_flags says that scene n was shown.

| field | global | address | type | refers to |
|---|---|---|---|---|
| script | scene_scripts | `0x3eeb` | `int[2000]` | |
| kind | scene_kinds | `0x65fb` | `int[2000]` | |
| patrol_people | scene_patrol_people | `0x6dcb` | `int[2000][3]` | `speaker` (0 names record 0) |
| place | scene_places | `GS 0x9f0` | `string[2000]` | |
| date | scene_dates | `GS 0x11c0` | `string[2000]` | |
| time | scene_times | `GS 0x1990` | `string[2000]` | |

### speaker[1000]

Built by: `boot`.

CNINIT's names over the text keyed by speaker. 1 to 24 are the characters themselves, 52 to 73 the same while nobody knows them, 99 and up people without a name of their own.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | speaker_names | `GS 0xd3` | `string[1000]` | |
| full_name | speaker_full_names | `GS 0x608` | `string[1000]` | |
| character | speaker_characters | `0x18f8` | `int[1000]` | `speaker` (0 names record 0) |
| history_picture | speaker_history_pictures | `0x1ce0` | `int[1000]` | |
| is_woman | speaker_is_woman | `0x3b02` | `int[1000]` | |
| voice_group | character_voice_groups | `0x20c8` | `int[1000]` | |

### gallery_picture[1000]

Built by: `boot`.

CGINIT's pictures of the gallery keyed by entry, 1 to 472.

| field | global | address | type |
|---|---|---|---|
| pictures | gallery_pictures | `0x24b5` | `int[1000][2]` |
| tab | gallery_tabs | `0x2c85` | `int[1000]` |
| set | gallery_sets | `0x306d` | `int[1000]` |
| position | gallery_positions | `0x3455` | `int[1000]` |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3866` | choice_result | high | investigation | The answer. Set by BUNKI@0x75; read by BUNKI@0xfc4, TITLE@0x533, SC0100@0x9555, SC0110@0x4a63 and 17 more scripts. |
| `0x3a12` | question_result | high | investigation | The answer. Set by SBUNKI@0x33; read by SAVE@0x7f3, SBUNKI@0xac4. |
| `0x3ae8` | command_chosen | high | investigation | The command, as battle_step counts them; 0 for none. Set by BBUNKI@0x1e, BENCHMARK@0x2ab; read by BBUNKI@0x617, BTL@0xb6. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xb` | window_colour | high | investigation | The colour of the message window and the pages, 0x1c1e25 at first. Kept in the shared profile. Set by CONFIG@0x8fe, INITCONFIG@0x18, LOADCONFIG@0x9; read by BENCHMARK@0x1246, BUNKI@0x76f, CALLBACK_LOAD@0x290, CALLBACK_SETTING@0x2a5 and 147 more scripts. |
| `0xe` | window_y | high | investigation | The window's top row. Set by BENCHMARK@0xa6, MAP@0xc89, PATROL@0x10d, SYSTEM4@0x365 and 120 more scripts; read by BENCHMARK@0x1184, BUNKI@0x13e0, CALLBACK_LOAD@0xbf, CALLBACK_SETTING@0x1e3 and 145 more scripts. |
| `0x11` | window_alpha | med | investigation | The window's opacity, as the engine's option says. Set by BENCHMARK@0x1235, BUNKI@0x1491, CALLBACK_LOAD@0x27f, CALLBACK_SETTING@0x294 and 145 more scripts; read by BENCHMARK@0x1238, BUNKI@0x1494, CALLBACK_LOAD@0x282, CALLBACK_SETTING@0x297 and 145 more scripts. |
| `0x14` | cursor_step | med | investigation | A key's step of the cursor. Set by BENCHMARK@0x54, PATROL@0xbb, SYSTEM4@0x313, TITLE@0x655 and 137 more scripts; read by SC0000@0x3c5, SC0100@0x3c5, SC0110@0x3c5, SC0120@0x3c5 and 132 more scripts. |
| `0x15` | cursor_x | high | investigation | The cursor's column. Set by BENCHMARK@0x4a, PATROL@0xb1, SYSTEM4@0x309, TITLE@0x64b and 119 more scripts; read by CALLBACK_SETTING@0x61, SC0000@0x3c0, SC0100@0x3c0, SC0110@0x3c0 and 133 more scripts. |
| `0x16` | cursor_y | high | investigation | The cursor's row. Set by BENCHMARK@0x4f, PATROL@0xb6, SYSTEM4@0x30e, TITLE@0x650 and 119 more scripts; read by CALLBACK_SETTING@0x61, SC0000@0x3c0, SC0100@0x3c0, SC0110@0x3c0 and 133 more scripts. |
| `0xfdd` | music_volume | med | investigation | How loud the scene wants its music. Set by CALLBACK_LOAD@0x69, CONFIG@0x1ced, MAP@0xff6, SC0100@0xca5 and 72 more scripts; read by CALLBACK_LOAD@0x27, CONFIG@0x1cab. |
| `0x1030` | affection_stia | high | investigation | How close スティア is to the captain, 0 to 99. Set by BENCHMARK@0x9e4, PATROL@0x46a, SYSTEM4@0x6a2, TITLE@0xdef and 119 more scripts; read by BENCHMARK@0x9e4, PATROL@0x46a, SYSTEM4@0x6a2, TITLE@0xdef and 120 more scripts. |
| `0x1031` | affection_rino | high | investigation | How close リノ is, 0 to 99. Set by BENCHMARK@0xa14, PATROL@0x49a, SYSTEM4@0x6d2, TITLE@0xe1f and 119 more scripts; read by BENCHMARK@0xa14, BTJUMP@0x2f02b, PATROL@0x49a, SYSTEM4@0x6d2 and 121 more scripts. |
| `0x1034` | affection_safine | high | investigation | How close サフィーヌ is, 0 to 99. Set by BENCHMARK@0xa44, PATROL@0x4ca, SYSTEM4@0x702, TITLE@0xe4f and 119 more scripts; read by BENCHMARK@0xa44, PATROL@0x4ca, SYSTEM4@0x702, TITLE@0xe4f and 120 more scripts. |
| `0x1037` | affection_merika | high | investigation | How close メリーカ is, 0 to 99. Set by BENCHMARK@0xa74, PATROL@0x4fa, SYSTEM4@0x732, TITLE@0xe7f and 119 more scripts; read by BENCHMARK@0xa74, PATROL@0x4fa, SYSTEM4@0x732, TITLE@0xe7f and 120 more scripts. |
| `0x103a` | affection_rani | high | investigation | How close ラーニ is, 0 to 99. Set by BENCHMARK@0xad4, PATROL@0x55a, SYSTEM4@0x792, TITLE@0xedf and 119 more scripts; read by BENCHMARK@0xad4, PATROL@0x55a, SYSTEM4@0x792, TITLE@0xedf and 120 more scripts. |
| `0x103b` | affection_ulrike | high | investigation | How close ウルリケ is, 0 to 99. Set by BENCHMARK@0xaa4, PATROL@0x52a, SYSTEM4@0x762, TITLE@0xeaf and 119 more scripts; read by BENCHMARK@0xaa4, PATROL@0x52a, SYSTEM4@0x762, TITLE@0xeaf and 120 more scripts. |
| `0x104e` | affection_unused | low | investigation | By its place the affection of character 32. SC0320 reads it once and nothing sets it. Read by SC0320@0x2420. |
| `0x1800` | patrol_rounds | high | investigation | How many places may be seen, 0 for no limit. Set by TITLE@0x5a4, SC0100@0xf1be, SC0110@0x14d50, SC0120@0xf5af and 7 more scripts; read by MAP@0xf, SC0700@0x51fc, SC0710@0x1123, SC0740@0xf946 and 3 more scripts. |
| `0x1801` | patrol_rounds_done | high | investigation | How many were seen. Set by MAP@0x763, TITLE@0x5a9, SC0100@0xf1c3, SC0110@0x14d55 and 8 more scripts; read by MAP@0x9, SC0700@0x51fc, SC0710@0x1123, SC0740@0xf946 and 3 more scripts. |
| `0x1807` | battle_situation | med | investigation | Five numbers each battle uses in its own way. The first is mostly what the enemy does, the second what the ship did last. Set by TITLE@0xc15, BENCHMARK@0x8a5, PATROL@0x32b, SYSTEM4@0x563 and 119 more scripts; read by BTJUMP@0x161, SC1310@0x1338, SC1490@0x1885, SC1040@0x3967 and 4 more scripts. |
| `0x180c` | battle_turn | high | investigation | How many turns have passed. Set by BENCHMARK@0x824, PATROL@0x2aa, SYSTEM4@0x4e2, TITLE@0xbf2 and 119 more scripts; read by BENCHMARK@0x81d, BTJUMP@0xa5d, PATROL@0x2a3, SYSTEM4@0x4db and 120 more scripts. |
| `0x180d` | battle_success | med | investigation | How far the aim is reached. Set by BENCHMARK@0x830, PATROL@0x2b6, SYSTEM4@0x4ee, TITLE@0xbf7 and 119 more scripts; read by BENCHMARK@0x829, BTJUMP@0x45da, PATROL@0x2af, SYSTEM4@0x4e7 and 120 more scripts. |
| `0x180e` | battle_alert | med | investigation | How much the enemy has noticed. Set by BENCHMARK@0x83c, PATROL@0x2c2, SYSTEM4@0x4fa, TITLE@0xbfc and 119 more scripts; read by BENCHMARK@0x835, BTJUMP@0x453a, PATROL@0x2bb, SYSTEM4@0x4f3 and 120 more scripts. |
| `0x180f` | ship_depth | high | investigation | How deep the ship is, 0 to 5, 50 metres each. Set by BENCHMARK@0x848, PATROL@0x2ce, SYSTEM4@0x506, TITLE@0xc01 and 119 more scripts; read by BENCHMARK@0x841, BTJUMP@0xba8, PATROL@0x2c7, SYSTEM4@0x4ff and 120 more scripts. |
| `0x1810` | enemy_range | high | investigation | How far the enemy is, 500 metres each. Set by BENCHMARK@0x854, PATROL@0x2da, SYSTEM4@0x512, TITLE@0xc06 and 119 more scripts; read by BENCHMARK@0x84d, BTJUMP@0xd8e, PATROL@0x2d3, SYSTEM4@0x50b and 120 more scripts. |
| `0x1811` | ship_damage | high | investigation | The ship's damage. At 5 the battle is lost. Set by BENCHMARK@0x860, PATROL@0x2e6, SYSTEM4@0x51e, TITLE@0xc0b and 119 more scripts; read by BENCHMARK@0x859, BTJUMP@0x4424, PATROL@0x2df, SYSTEM4@0x517 and 120 more scripts. |
| `0x1812` | battle_clock_speed | high | investigation | How fast the time for a command runs, in tenths: 10, 15 or 20. Set by BENCHMARK@0x8bb, PATROL@0x341, SYSTEM4@0x579, TITLE@0xc10 and 119 more scripts; read by BBUNKI@0x432. |
| `0x1813` | effect_changes | high | investigation | What the branch adds to battle_turn, battle_success, battle_alert, ship_depth, enemy_range and ship_damage. The scene applies it at its end. Set by BENCHMARK@0xb04, BTJUMP@0x102b, PATROL@0x58a, SYSTEM4@0x7c2 and 120 more scripts; read by BENCHMARK@0x81d, PATROL@0x2a3, SYSTEM4@0x4db, TITLE@0xc28 and 119 more scripts. |
| `0x1819` | effect_situation | high | investigation | What the branch sets battle_situation to. Set by BTJUMP@0x99. |
| `0x181e` | effect_clock_speed | high | investigation | What it sets battle_clock_speed to. Set by BTJUMP@0xb2; read by BENCHMARK@0x8b4, PATROL@0x33a, SYSTEM4@0x572, TITLE@0xcbf and 119 more scripts. |
| `0x1823` | effect_affections | high | investigation | What it adds to the affections of スティア, リノ, サフィーヌ, メリーカ, ウルリケ and ラーニ, in this order. Set by BTJUMP@0x1153; read by BENCHMARK@0x9e4, PATROL@0x46a, SYSTEM4@0x6a2, TITLE@0xdef and 119 more scripts. |
| `0x18c5` | scratch | med | investigation | A cell for numbers on their way. Set by BENCHMARK@0x865, BTJUMP@0x2a, PATROL@0x2eb, SYSTEM4@0x523 and 120 more scripts; read by BENCHMARK@0x86d, BTJUMP@0x2f, PATROL@0x2f3, SYSTEM4@0x52b and 120 more scripts. |
| `0x18c9` | layer_step | low | investigation | The counter of a loop over layers. Set by SC0100@0x3c6af, SC0110@0x31e39, SC0120@0x1c652, SC0200@0x37de4 and 37 more scripts; read by SC0100@0x3c6b7, SC0110@0x31e41, SC0120@0x1c65a, SC0200@0x37dec and 37 more scripts. |
| `0x18cb` | picture_width | high | investigation | The width of the picture just loaded. Set by BENCHMARK@0x123, SC0100@0x10a5, SC0110@0x53cc, SC0120@0x522a and 121 more scripts; read by BENCHMARK@0x1677, SC0100@0x10ac, SC0110@0x53d3, SC0120@0xeaec and 121 more scripts. |
| `0x18cc` | picture_height | high | investigation | Its height. Set by BENCHMARK@0x128, SC0100@0x10a5, SC0110@0x53cc, SC0120@0x522f and 121 more scripts; read by BENCHMARK@0x1685, SC0100@0x10ba, SC0110@0x53e1, SC0120@0xeafa and 121 more scripts. |
| `0x18e1` | moving_position | med | investigation | Where a figure is while it moves, as the engine says: column, row, depth. Read by SC0100@0x1f87b, SC0200@0x32d52 and 2 more scripts. |
| `0x18e4` | moving_turn | med | investigation | How far a figure is turned while it moves, as the engine says. Read by SC0210@0xd80d, SC0310@0x12359, SC0320@0x19b83. |
| `0x18e8` | position_x | high | investigation | Where the next picture goes, or a figure is: its column. Set by BENCHMARK@0x190, SC0100@0xedf, SC0110@0xe0d, SC0120@0xde1 and 121 more scripts; read by BENCHMARK@0x177, SC0100@0xbfb, SC0110@0xdf4, SC0120@0xdc8 and 121 more scripts. |
| `0x18e9` | position_y | high | investigation | Its row. Set by BENCHMARK@0x19e, SC0100@0xeed, SC0110@0xe1b, SC0120@0xdef and 121 more scripts; read by BENCHMARK@0x177, SC0100@0xbfb, SC0110@0xdf4, SC0120@0xdc8 and 121 more scripts. |
| `0x18ea` | position_z | med | investigation | Its depth. Read by BENCHMARK@0x177, SC0100@0xbfb, SC0110@0xdf4, SC0120@0xdc8 and 121 more scripts. |
| `0x18eb` | centre_x | high | investigation | The column a figure is scaled and turned around. Set by BENCHMARK@0x1a5, HIDEWIN@0x5cb, SC0100@0xef4, SC0110@0xe22 and 122 more scripts; read by BENCHMARK@0x180, HIDEWIN@0x5bb, SC0100@0xba2, SC0110@0xdfd and 122 more scripts. |
| `0x18ec` | centre_y | high | investigation | The row. Set by BENCHMARK@0x1aa, HIDEWIN@0x5d9, SC0100@0xef9, SC0110@0xe27 and 122 more scripts; read by BENCHMARK@0x180, HIDEWIN@0x5bb, SC0100@0xba2, SC0110@0xdfd and 122 more scripts. |
| `0x18ed` | centre_z | med | investigation | The depth. Set by SC0100@0x3c4f0, SC0110@0x31d71, SC0120@0x1c4d7, SC0200@0x38125 and 108 more scripts; read by BENCHMARK@0x180, HIDEWIN@0x5bb, SC0100@0xba2, SC0110@0xdfd and 122 more scripts. |
| `0x18f0` | transition_ms | high | investigation | How long the change takes, in milliseconds. Set by SC0000@0x7d0, SC0100@0x7d0, SC0110@0x7d0, SC0120@0x7d0 and 132 more scripts; read by SC0000@0x1213, SC0100@0x3b47e, SC0110@0x30bb0, SC0120@0x1b316 and 132 more scripts. |
| `0x18f6` | motion_longest_ms | med | investigation | The longest of the motions waited for. Set by SC0000@0x1443, SC0100@0x3b6ae, SC0110@0x30de0, SC0120@0x1b546 and 132 more scripts; read by SC0000@0x146c, SC0100@0x3b6d7, SC0110@0x30e09, SC0120@0x1b56f and 132 more scripts. |
| `0x24b0` | loop_index | med | investigation | The counter of a loop over layers or gallery entries. Set by PATROL@0x1ca, SYSTEM4@0x422, TITLE@0x764, SC0000@0x9ec and 118 more scripts; read by PATROL@0x1d2, SYSTEM4@0x42a, TITLE@0x76c, SC0000@0x9f4 and 118 more scripts. |
| `0x24b1` | loop_index_inner | med | investigation | The counter of the loop inside it. Set by PATROL@0x20b, SYSTEM4@0x463, TITLE@0x7a5, SC0000@0xa2d and 118 more scripts; read by PATROL@0x213, SYSTEM4@0x46b, TITLE@0x7ad, SC0000@0xa35 and 118 more scripts. |
| `0x3865` | choice_count | high | investigation | How many lines there are. BUNKI sets it back to 0. Set by BUNKI@0x1063, TITLE@0x32a, SC0100@0x94e7, SC0110@0x4a1c and 17 more scripts; read by BUNKI@0x7c, TITLE@0x30d, SC0100@0x94ca, SC0110@0x49ff and 17 more scripts. |
| `0x387b` | choice_note_count | high | investigation | How many of them. Set by BUNKI@0x1068, TITLE@0x355; read by BUNKI@0xcd0, TITLE@0x331. |
| `0x3a0d` | choice_time_limit | high | investigation | The time for the answer in milliseconds, 0 for as long as it takes. If it runs out, choice_result is -1. Set by BUNKI@0x1074, SC0110@0x303b4, SC0120@0xdb01, SC0200@0xc786 and 4 more scripts; read by BUNKI@0x2c. |
| `0x3a11` | question_count | high | investigation | How many buttons. Set by SAVE@0x7c5, SBUNKI@0xb63; read by SAVE@0x7a8, SBUNKI@0x3a. |
| `0x3a1d` | question_note_count | med | investigation | How many of them. Set by SBUNKI@0xb68; read by SBUNKI@0x89b. |
| `0x3ae9` | command_elapsed | high | investigation | The milliseconds that have passed, at battle_clock_speed. Set by BBUNKI@0x23, BENCHMARK@0x2b0; read by BBUNKI@0x195, BENCHMARK@0x5ed, BTJUMP@0x13e. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xbdc` | voices_muted | high | investigation | 1 silences a voice, by character_voice_groups. The settings hold 14. Kept in the shared profile. Set by INITCONFIG@0x20, CONFIG@0xe8f, LOADCONFIG@0x29; read by CONFIG@0xe9b, HISTORY@0x960, INITCONFIG@0x42, SC0100@0xdc7 and 122 more scripts. |
| `0xfe2` | layer_surfaces | high | investigation | The surfaces of each layer: two pictures and the one a change is made of. 0 when the layer is free. Set by BENCHMARK@0x10f7, PATROL@0xb7d, SYSTEM4@0xdb5, TITLE@0x1502 and 119 more scripts; read by BENCHMARK@0x1643, CALLBACK_LOAD@0xf8, PATROL@0x228, SYSTEM4@0x480 and 138 more scripts. |
| `0x1832` | layer_movies | high | investigation | The movie a layer plays, 0 for none. Set by BENCHMARK@0x147, PATROL@0x1e7, SYSTEM4@0x43f, TITLE@0x781 and 137 more scripts; read by CALLBACK_LOAD@0xea. |
| `0x1846` | layer_movie_flags | med | investigation | How it is played. Set by BENCHMARK@0x153, PATROL@0x1f3, SYSTEM4@0x44b, TITLE@0x78d and 137 more scripts; read by CALLBACK_LOAD@0x11a. |
| `0x185a` | layer_movie_positions | med | investigation | Where it was when the page was saved. Read by BENCHMARK@0x15f, CALLBACK_LOAD@0x14f, SC0100@0x4683, SC0110@0x18129 and 58 more scripts. |
| `0x186e` | layer_motion_ms | med | investigation | How long the layer's motion takes, in milliseconds. Set by BENCHMARK@0x16b, PATROL@0x1ff, SYSTEM4@0x457, TITLE@0x799 and 137 more scripts; read by SC0000@0x1465, SC0100@0x3b6d0, SC0110@0x30e02, SC0120@0x1b568 and 132 more scripts. |
| `0x1883` | layer_widths | med | investigation | The width of each layer's picture. Set by BENCHMARK@0x1799, SC0100@0x3c812, SC0110@0x31f52, SC0120@0x1c577 and 57 more scripts; read by CALLBACK_LOAD@0x103. |
| `0x1897` | layer_heights | med | investigation | Its height. Set by BENCHMARK@0x17a5, SC0100@0x3c81e, SC0110@0x31f5e, SC0120@0x1c583 and 57 more scripts; read by CALLBACK_LOAD@0x10a. |
| `0x18bb` | sound_channels | med | investigation | The channels a scene plays its sounds on: SYSTEM4 sets 0, 4, 5, 6 and 9. Set by SYSTEM4@0x176; read by SC0210@0xd97e, SC0100@0x1242, SC0110@0x17754, SC0120@0x98bd and 20 more scripts. |
| `0x18cd` | layer_objects | high | investigation | The display object of each layer. Set by INIT2@0xc, HIDEWIN@0x4a; read by BENCHMARK@0x177, HIDEWIN@0x9b, SC0100@0xba2, SC0110@0x1864 and 134 more scripts. |
| `0x18f8` | speaker_characters | high | investigation | The character who speaks under this name, a speaker's id too: speaker 52 is still unknown, and she is character 2. Set by CNINIT@0xa; read by HISTORY@0x94d, SC0100@0xdb9, SC0110@0xc81, SC0120@0xbba and 120 more scripts. |
| `0x1ce0` | speaker_history_pictures | high | investigation | The small picture HISTORY shows beside the lines, 0 for none. Set by CNINIT@0x5; read by HISTORY@0x105b. |
| `0x20c8` | character_voice_groups | high | investigation | The switch of voices_muted a character's voice goes by; 0 is everybody without a switch. Set by INIT2@0x34; read by HISTORY@0x954, SC0100@0xdc0, SC0110@0xc88, SC0120@0xbc1 and 120 more scripts. |
| `0x24b5` | gallery_pictures | high | investigation | The picture, and the small one a slot of SAVE may show in its place, 0 for none. Set by CGINIT@0xf and 1 more script; read by SAVE@0xa27, SC0100@0x17cfe, SC0110@0x1a446, SC0200@0x1c1b1 and 5 more scripts. |
| `0x2c85` | gallery_tabs | high | investigation | The tab the picture is on, from 1. Set by CGINIT@0x0; read by HMODE@0x7fd. |
| `0x306d` | gallery_sets | high | investigation | Which set of the tab it belongs to, from 1. Set by CGINIT@0x5; read by HMODE@0x80b. |
| `0x3455` | gallery_positions | high | investigation | Its place in the set, from 1. Set by CGINIT@0xa; read by HMODE@0x819. |
| `0x383d` | gallery_scenes | high | investigation | The scenes the gallery can show again: scripts, by tab. Set by SPINIT@0x0 and 1 more script; read by HMODE@0x77a. |
| `0x3867` | choice_values | high | investigation | What each line answers. Set by TITLE@0x319, SC0100@0x94d6, SC0110@0x4a0b, SC0120@0x30b9 and 16 more scripts; read by BUNKI@0x3fa. |
| `0x387c` | choice_note_columns | med | investigation | Over which letters of the line each stands, twice the column of its middle. Set by TITLE@0x33d; read by BUNKI@0xcf8. |
| `0x3944` | choice_note_rows | high | investigation | Which line it stands over, -1 for the title. Set by TITLE@0x349; read by BUNKI@0xd22. |
| `0x3a13` | question_values | high | investigation | What each button answers. Set by SAVE@0x7b4; read by SBUNKI@0x304. |
| `0x3a1e` | question_note_columns | med | investigation | Over which letters each stands. Read by SBUNKI@0x8c3. |
| `0x3a82` | question_note_rows | med | investigation | Which line it stands over. Read by SBUNKI@0x8ed. |
| `0x3aea` | command_windows | high | investigation | When a command may be given, by command: from and to, in milliseconds. Both 0: not at all. Set by BBUNKI@0x28, BTJUMP@0x199; read by BTJUMP@0x18b, BBUNKI@0x57. |
| `0x3b02` | speaker_is_woman | med | investigation | 1 for the women. Nothing reads it. Set by CNINIT@0x28. |
| `0x3eeb` | scene_scripts | high | investigation | The scene's script. The array has room for 10,000. Set by SCINIT@0x0; read by BTJUMP@0x51, BTL@0xe4, MAP@0x780, SC0200@0x36603 and 1 more script. |
| `0x65fb` | scene_kinds | med | investigation | What the scene belongs to. Nothing reads it. Set by SCINIT@0x5. Values: 1 The story, 2 A patrol on board, 3 A patrol in the quarters. |
| `0x6dcb` | scene_patrol_people | high | investigation | The people the patrol map shows at the place, by character, 0 for none. Set by SCINIT@0xaa5; read by MAP@0xaec. |
| `0x64` | — | low | auto-shape | array |
| `0x599` | — | low | auto-shape | array |
| `0x5a3` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | What SYSTEM4 runs next, once a pass of its loop. Set by BTJUMP@0x42, BTL@0xd5, MAP@0x7b, PATROL@0x287 and 121 more scripts; read by BBUNKI@0x0, BTL@0x21, BUNKI@0x0, CALLBACK_LOAD@0xb1 and 16 more scripts. Values: 1 A scene: scene_id's script, 2 A patrol: the scene of a place of the map, 4 A battle's next step (BTL). |
| `0x3` | save_page | high | investigation | The page of slots last shown. Kept in the shared profile. Set by SAVE@0xc2; read by SAVE@0x6f6. |
| `0x5` | autosave_next | high | investigation | Which of the ten slots the next automatic save goes to. Kept in the shared profile. Set by SAVE@0x6e, SC0100@0x17c6b, SC0110@0x1a3b3, SC0200@0x1c11e and 4 more scripts; read by SAVE@0x8e, SC0100@0x17c6e, SC0110@0x1a3b6, SC0200@0x1c121 and 4 more scripts. |
| `0x7` | scene_script_id | high | investigation | The script of scene_id, from scene_scripts. What sets the one sets the other. Set by BTJUMP@0x58, BTL@0xeb, MAP@0x787, PATROL@0x62 and 4 more scripts; read by PATROL@0x33, SYSTEM4@0x28b, TITLE@0x54a. |
| `0x9` | window_picture | high | investigation | The picture of the message window: SYSTEM4 sets it once. Set by SYSTEM4@0x171; read by MENU@0x4ab, SYSTEM4@0x25c. |
| `0xa` | current_scene_script | med | investigation | A scene's own script id, which it writes as it begins. Nothing reads it. Set by SC0000@0xa82, SC0100@0xa82, SC0110@0xa82, SC0120@0xa82 and 114 more scripts. |
| `0xbd9` | scene_loop | med | investigation | -1 makes a scene's script begin again at its first line, for another part of the same script. Set by BTJUMP@0x47, BTL@0xda, MAP@0x76f, SC0100@0xf1af and 24 more scripts; read by SC0000@0x843, SC0100@0x843, SC0110@0x843, SC0120@0x843 and 114 more scripts. |
| `0xfc4` | font_set | med | investigation | Which of the text layouts is in use. Set by BENCHMARK@0xe4, BUNKI@0x6d, CALLBACK_LOAD@0x15, CONFIG@0x1d87 and 127 more scripts; read by BENCHMARK@0xbc, BUNKI@0x45, CALLBACK_LOAD@0x388, CONFIG@0x1d5f and 127 more scripts. |
| `0xfc5` | current_speaker | high | investigation | Who speaks on this page, a speaker's id; -1 for nobody. Set by BENCHMARK@0x9f, PATROL@0x106, SYSTEM4@0x35e, TITLE@0x6a0 and 137 more scripts; read by CALLBACK_LOAD@0x337, CALLBACK_SETTING@0x34c, HISTORY@0x1319, SC0000@0x1f81 and 135 more scripts. |
| `0xfc7` | story_search_kind | high | investigation | What SCJUMP is asked for. Set by GAMESTART@0x0, MAP@0x26, PATROL@0x41, SYSTEM4@0x299; read by SCJUMP@0x0. Values: 1 The next scene of the story, 2 The scene of a place on board, 3 The scene of a place in the quarters. |
| `0xfc8` | patrol_place | high | investigation | The place of the patrol map SCJUMP is asked about, from 0. Set by MAP@0x47; read by MAP@0x4f, SCJUMP@0x2ffb. |
| `0xfdc` | loop_sound | high | investigation | The sound that goes on under the scene, 0 for none. Set by CALLBACK_LOAD@0x76, CONFIG@0x844, PATROL@0x1a9, SYSTEM4@0x401 and 131 more scripts; read by CALLBACK_LOAD@0x6f, CONFIG@0x83d. |
| `0x101e` | slot_picture | med | investigation | The picture on the screen, for a slot's small picture. Set by SAVE@0x9fe, SC0100@0x17cd5, SC0110@0x1a41d, SC0200@0x1c188 and 4 more scripts; read by SAVE@0xa03, SC0100@0x17cda, SC0110@0x1a422, SC0200@0x1c18d and 4 more scripts. |
| `0x17ff` | patrol_kind | high | investigation | Which map the patrol goes over. Set by TITLE@0x59f, SC0100@0xf1b9, SC0110@0x14d4b, SC0120@0xf5aa and 7 more scripts; read by MAP@0x3. Values: 1 On board, ten places, 2 The quarters, fifteen places. |
| `0x1804` | battle | high | investigation | The battle, which BTJUMP's branches ask for: 100 the exercise, 110, 111, 112, 120, 130, 210, 220, 230, 240, 300, 310, 400 and 410. Set by TITLE@0x5dd, SC0100@0x17fac, SC0110@0x1a549, SC0200@0x1c2b4 and 6 more scripts; read by BTJUMP@0x0. |
| `0x1806` | battle_step | high | investigation | What BTJUMP is asked to judge. Set by BBUNKI@0x37, BTL@0x19, TITLE@0xbed, SC0100@0x3c832 and 8 more scripts; read by BBUNKI@0x3f, BTJUMP@0xe. Values: 0 No command given, 1 浮上, 2 潜航, 3 潜伏, 4 移動・旋回, 5 後退, 6 魚雷, 7 砲撃, 8 通信, 10 The battle's end, 11 The passing of the turn, 12 The enemy. |
| `0x181f` | effect_flags_set | high | investigation | The flags it sets; a number from 2000 up is one of battle_flags. Set by BTJUMP@0x79fc; read by BENCHMARK@0x8c0, PATROL@0x346, SYSTEM4@0x57e, TITLE@0xccb and 119 more scripts. |
| `0x1821` | effect_flags_cleared | high | investigation | The flags it clears, numbered the same. Set by BTJUMP@0x19c00; read by BENCHMARK@0x952, PATROL@0x3d8, SYSTEM4@0x610, TITLE@0xd5d and 119 more scripts. |
| `0x18ac` | save_page_mode | high | investigation | What SAVE is opened for. Set by MENU@0x3df, TITLE@0x2b9, SC0000@0x308, SC0100@0x308 and 134 more scripts; read by SAVE@0x71e. Values: 0 To save, 1 To load. |
| `0x18ad` | text_message | med | investigation | The message of the text history the page began. Set by BENCHMARK@0x59, PATROL@0xc0, SYSTEM4@0x318, TITLE@0x65a and 119 more scripts. |
| `0x18ae` | text_first | med | investigation | Where the page's text begins in the history. SAVE takes a slot's line from there. Set by BENCHMARK@0x5e, PATROL@0xc5, SYSTEM4@0x31d, TITLE@0x65f and 119 more scripts; read by SC0100@0x17db4, SC0110@0x1a4fc, SC0200@0x1c267, SC0210@0x1b2f and 3 more scripts. |
| `0x18af` | text_last | med | investigation | Where it ends. Set by BENCHMARK@0x63, PATROL@0xca, SYSTEM4@0x322, TITLE@0x664 and 119 more scripts; read by SC0100@0x17db4, SC0110@0x1a4fc, SC0200@0x1c267, SC0210@0x1b2f and 3 more scripts. |
| `0x18b2` | next_picture | high | investigation | The picture a layer is to change to. Set by BENCHMARK@0x116, SC0100@0xb34, SC0110@0xb2e, SC0120@0xacc and 121 more scripts; read by BENCHMARK@0x1693, SC0100@0x3c2ca, SC0110@0x319fc, SC0120@0x1c162 and 121 more scripts. |
| `0x18c8` | layer | high | investigation | The layer the next picture goes to: 0 and 1 the background, 11 to 16 the portraits. Set by BENCHMARK@0x111, CALLBACK_LOAD@0xcd, SC0000@0x1448, SC0100@0xb2f and 134 more scripts; read by BENCHMARK@0x147, CALLBACK_LOAD@0xd5, SC0000@0x1450, SC0100@0x3685 and 134 more scripts. |
| `0x18ca` | surface | high | investigation | The surface the next picture is loaded to. Set by BENCHMARK@0x1171, BUNKI@0x13cd, CALLBACK_LOAD@0x1bb, CALLBACK_SETTING@0x1d0 and 145 more scripts; read by BENCHMARK@0x13e, BUNKI@0x13d2, CALLBACK_LOAD@0x1c0, CALLBACK_SETTING@0x1d5 and 145 more scripts. |
| `0x18ee` | picture_anchor | med | investigation | Which of nine points of the picture position_x and position_y name, 0 the upper left one. Set by SC0100@0xb9a, SC0110@0xef9, SC0120@0xdb7, SC0200@0x1881 and 108 more scripts; read by SC0100@0x3c3be, SC0110@0x31c3f, SC0120@0x1c3a5, SC0200@0x37ff3 and 108 more scripts. |
| `0x18ef` | transition_kind | med | investigation | How the change is drawn: 0 a fade, else a mask picture. Set by SC0100@0xb39, SC0110@0xb33, SC0120@0xad1, SC0200@0xb46 and 120 more scripts; read by SC0100@0x3c1f5, SC0110@0x31927, SC0120@0x1c08d, SC0200@0x37ba8 and 120 more scripts. |
| `0x18f7` | movie_flags | med | investigation | How the next movie is played. Set by BENCHMARK@0x137, SC0100@0x465b, SC0110@0x18101, SC0120@0x5237 and 57 more scripts; read by BENCHMARK@0x13e, SC0100@0x4662, SC0110@0x18108, SC0120@0x523e and 57 more scripts. |
| `0x24b4` | scene_id | high | investigation | The scene to show: SCINIT's row. A scene's script goes to the part of this number. Set by BTJUMP@0x4c, BTL@0xdf, MAP@0x64, TITLE@0x542 and 25 more scripts; read by BTJUMP@0x51, BTL@0xe4, MAP@0x73, SC0000@0xa89 and 108 more scripts. |
| `0x3a0c` | choice_line | high | investigation | The line the caller added last, which it uses to place that line's notes. BUNKI sets it back to -1. Set by BUNKI@0x106d, TITLE@0x306, SC0100@0x94e2, SC0110@0x4a17 and 17 more scripts; read by TITLE@0x350. |
| `0x3ae6` | question_line | high | investigation | The button the caller added last. Nothing reads it. Set by SAVE@0x792, SBUNKI@0xb6d. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x21` | story_flags | high | investigation | The flags of the story, 0 or 1 but for a few low ones. Flag n, from 100 up, is 1 once scene n was shown. 10 to 13, 32, 41 to 45, 54 and 55 are choices SCJUMP asks for; 60 to 69 describe the enemy of the battle for the battle scenes that several battles share. Set by BENCHMARK@0x8dc, PATROL@0x362, SYSTEM4@0x59a, TITLE@0xce7 and 119 more scripts; read by BTJUMP@0x3626f, BENCHMARK@0xb18, PATROL@0x59e, SYSTEM4@0x7d6 and 121 more scripts. |
| `0x7f1` | battle_flags | high | investigation | The flags of one battle, cleared as it begins: 1 once a branch of BTJUMP was taken. 0 to 499 fifty for each command, 501 to 599 what the passing turns bring, 601 and up what the enemy does. An effect names them by their number + 2000. Set by TITLE@0xc1f, BENCHMARK@0x8f9, BTJUMP@0x2f, PATROL@0x37f and 120 more scripts; read by BTJUMP@0xf73. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | The title a slot shows: chapter_part and chapter_title. Kept in the shared profile. Set by SAVE@0xb00, SC0100@0x17d84, SC0110@0x1a4cc, SC0200@0x1c237 and 4 more scripts; read by SAVE@0xb0c, SC0100@0x17d90, SC0110@0x1a4d8, SC0200@0x1c243 and 4 more scripts. |
| `GS 0x64` | save_texts | high | investigation | The line of text a slot shows. Kept in the shared profile. Set by SAVE@0xb3d, SC0100@0x17dbd, SC0110@0x1a505, SC0200@0x1c270 and 4 more scripts; read by SAVE@0xb49, SC0100@0x17dc9, SC0110@0x1a511, SC0200@0x1c27c and 4 more scripts. |
| `GS 0xc8` | chapter_part | high | investigation | The part of the story, 序章 at first. SAVE writes it into a slot's title. Set by INIT@0x0, SC0100@0x49f9, SC0110@0xfd99, SC0200@0xb27 and 5 more scripts; read by SAVE@0xaf2, SC0100@0x17d76, SC0110@0x1a4be, SC0200@0x1c229 and 4 more scripts. |
| `GS 0xca` | chapter_title | high | investigation | The chapter's title. Set by MAP@0x2b, PATROL@0x28c, SC0100@0xb1e, SC0110@0xfd9e and 10 more scripts; read by PATROL@0x0, SAVE@0xaf9, SC0100@0x17d7d, SC0110@0x1a4c5 and 5 more scripts. |
| `GS 0xcb` | chapter_title_kept | high | investigation | chapter_title while PATROL runs, which puts it back at its end. Set by PATROL@0x0; read by PATROL@0x28c. |
| `GS 0xcc` | scene_place | high | investigation | Where the scene plays, shown beside its date. Set by BTJUMP@0x72, BTL@0x105, MAP@0x7a1, PATROL@0x291 and 16 more scripts; read by CALLBACK_LOAD@0x3af, HISTORY@0x1391, PATROL@0x5, SC0100@0x3c63e and 17 more scripts. |
| `GS 0xcd` | scene_place_kept | high | investigation | scene_place while PATROL runs. Set by PATROL@0x5; read by PATROL@0x291. |
| `GS 0xce` | scene_date | high | investigation | The scene's date. Set by BTJUMP@0x7e, BTL@0x111, MAP@0x7ad, PATROL@0x296 and 16 more scripts; read by CALLBACK_LOAD@0x3b8, HISTORY@0x139a, PATROL@0xa, SC0100@0x3c647 and 17 more scripts. |
| `GS 0xcf` | scene_date_kept | high | investigation | scene_date while PATROL runs. Set by PATROL@0xa; read by PATROL@0x296. |
| `GS 0xd0` | scene_time | high | investigation | The scene's time of day. Set by BTJUMP@0x8a, BTL@0x11d, MAP@0x7b9, PATROL@0x29b and 16 more scripts; read by CALLBACK_LOAD@0x3bf, HISTORY@0x13a1, PATROL@0xf, SC0100@0x3c64e and 17 more scripts. |
| `GS 0xd1` | scene_time_kept | high | investigation | scene_time while PATROL runs. Set by PATROL@0xf; read by PATROL@0x29b. |
| `GS 0xd3` | speaker_names | high | investigation | The name over the text. Set by CNINIT@0x0; read by MAP@0xccd, SC0100@0xd6e, SC0110@0xc36, SC0120@0xb6f and 121 more scripts. |
| `GS 0x4bb` | text_scratch | med | investigation | A string on its way. Set by CALLBACK_LOAD@0x3b8, HISTORY@0x139a, SC0100@0x17d76, SC0110@0x1a4be and 16 more scripts; read by CALLBACK_LOAD@0x3bf, HISTORY@0x13a1, SC0100@0x17d7d, SC0110@0x1a4c5 and 16 more scripts. |
| `GS 0x4bc` | choice_texts | high | investigation | The lines of BUNKI's choice. Set by TITLE@0x30d, SC0100@0x94ca, SC0110@0x49ff, SC0120@0x30ad and 16 more scripts; read by BUNKI@0xbc. |
| `GS 0x4d0` | choice_notes | high | investigation | Small lines beside the choice. Set by TITLE@0x331; read by BUNKI@0xcde. |
| `GS 0x598` | choice_title | high | investigation | The line over the choice. Set by BUNKI@0x105e, TITLE@0x301; read by BUNKI@0xe5. |
| `GS 0x599` | question_labels | high | investigation | The buttons of SBUNKI's question. Set by SAVE@0x7a8; read by SBUNKI@0x66. |
| `GS 0x5a3` | question_notes | med | investigation | Small lines of the question. Read by SBUNKI@0x8a9. |
| `GS 0x607` | question_text | high | investigation | The question. Set by SAVE@0x78d, SBUNKI@0xb5e; read by SBUNKI@0x8f. |
| `GS 0x608` | speaker_full_names | high | investigation | The full name, for the developers. Nothing reads it. Set by CNINIT@0xf. |
| `GS 0x9f0` | scene_places | high | investigation | Where the scene plays. Set by SCINIT@0xa; read by BTJUMP@0x6b, BTL@0xfe, MAP@0x79a, SC0200@0x3661d and 1 more script. |
| `GS 0x11c0` | scene_dates | high | investigation | Its date. Set by SCINIT@0xf; read by BTJUMP@0x77, BTL@0x10a, MAP@0x7a6, SC0200@0x36629 and 1 more script. |
| `GS 0x1990` | scene_times | high | investigation | Its time of day. Set by SCINIT@0x14; read by BTJUMP@0x83, BTL@0x116, MAP@0x7b2, SC0200@0x36635 and 1 more script. |
| `GS 0xd4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xd5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xd6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xd7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xd8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xd9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xde` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xdf` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe1` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xe8` | — | med | auto-shape | string-table (written by CNINIT) |
| `0xe9` | — | med | auto-shape | string-table (written by CNINIT) |
| `0xea` | — | med | auto-shape | string-table (written by CNINIT) |
| `0xeb` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x107` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x108` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x109` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x10f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x110` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x111` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x112` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x113` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x114` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x115` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x116` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x117` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x118` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x119` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x11a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x11b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x11c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x136` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x137` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x138` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x13b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x13c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x13d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x13e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x13f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x140` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x141` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x142` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x143` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x144` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x145` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x146` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x147` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x148` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x149` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x14a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x14b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x14c` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x4bb` | — | med | auto-shape | string-table (written by SC0100) |
| `0x607` | — | med | auto-shape | string-table (written by SAVE) |
| `GS 0x609` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x60a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x60b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x60c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x60d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x60e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x611` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x612` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x613` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x614` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x615` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x616` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x617` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x618` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x619` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61b` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x63c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x63d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x63e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x63f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x640` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x643` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x644` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x645` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x646` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x647` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x648` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x649` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x64a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x64b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x64c` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x64d` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x64e` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x64f` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x650` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x651` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x66b` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x676` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x681` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa54` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa55` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa56` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa57` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa58` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa59` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa5f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa60` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa61` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa62` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa63` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa64` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa65` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa66` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa67` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa68` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa69` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xa6a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xab8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xab9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xaba` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xabb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xabc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xabd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xabe` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xabf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xac8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xaca` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xacb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xacc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xacd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xace` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xacf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xad7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb1c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb1d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb1e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb1f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb20` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb21` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb22` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb26` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb27` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb28` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb29` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb30` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb31` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb32` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb33` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb34` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb3a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb80` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb81` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb82` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb83` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb84` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb85` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb8c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb8d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb8e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb8f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb90` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb91` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb92` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb93` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb94` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb95` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb96` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb97` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xb98` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcac` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcad` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcae` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcaf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcb9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcba` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcbb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcbc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcbd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcbe` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcc5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcca` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xccb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xccc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xccd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcce` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xccf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcd7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcde` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xcdf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xce0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd10` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd11` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd12` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd13` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd14` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd15` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd16` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd17` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd18` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd19` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd1a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd1b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd1c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xd1d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1224` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1225` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1226` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1227` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1228` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1229` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x122f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1230` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1231` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1232` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1233` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1234` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1235` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1236` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1237` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1238` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1239` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x123a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1288` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1289` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x128f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1290` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1291` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1292` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1293` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1294` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1295` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1296` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1297` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1298` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1299` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x129f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12a7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12ec` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12ed` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12ee` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12ef` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x12f9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1300` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1301` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1302` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1303` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1304` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x130a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1350` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1351` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1352` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1353` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1354` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1355` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1356` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1357` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1358` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1359` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x135f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1360` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1361` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1362` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1363` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1364` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1365` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1366` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1367` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1368` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x147c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x147d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x147e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x147f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1480` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1481` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1482` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1483` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1484` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1489` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x148a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x148b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x148c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x148d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x148e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1490` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1491` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1492` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1493` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1494` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1495` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14e9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14ea` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14eb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14ec` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x14ed` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19f9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19fa` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19fb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19fc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19fd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19fe` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x19ff` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a00` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a01` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a02` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a03` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a04` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a05` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a06` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a07` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a08` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a09` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a0a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a58` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a59` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a5f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a60` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a61` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a62` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a63` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a64` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a65` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a66` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a67` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a68` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a69` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a6f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a70` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a71` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a72` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a73` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a74` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a75` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a76` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1a77` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1abc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1abd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1abe` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1abf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ac9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ad0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ad1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ad2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ad3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ad4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ada` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b20` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b21` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b22` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b23` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b24` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b25` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b26` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b27` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b28` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b29` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b2f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b30` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b31` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b32` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b33` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b34` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b35` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b36` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b37` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1b38` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c4c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c4d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c4e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c4f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c50` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c51` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c52` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c53` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c54` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c59` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c5a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c5b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c5c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c5d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c5e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c60` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c61` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c62` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c63` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c64` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1c65` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb5` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cb9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cba` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cbb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cbc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1cbd` | — | med | auto-shape | string-table (written by SCINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1` | choice_closing | high | investigation | 0 while a choice's box opens, 1 while it closes. Set by BUNKI@0x316, SBUNKI@0x25c; read by BUNKIMOVE@0xd0, SBUNKIMOVE@0x6e. |
| `0x2` | settings_initialized | high | investigation | 1 once the first start has stored the settings' defaults (INITCONFIG). Kept in the shared profile. Set by SYSTEM4@0x156; read by SYSTEM4@0x159. |
| `0x4` | save_questions_shown | high | investigation | 1 asks before a slot is written over or loaded. Kept in the shared profile. Set by CONFIG@0x894, INITCONFIG@0x8, LOADCONFIG@0x3; read by CONFIG@0x899, INITCONFIG@0xd, SAVE@0x743. |
| `0x6` | just_loaded | med | investigation | 1 right after a load: the page then does not save again. Set by SC0100@0x17c66, SC0110@0x1a3ae, SC0200@0x1c119, SC0210@0x19e1 and 3 more scripts; read by SC0100@0x17c54, SC0110@0x1a39c, SC0200@0x1c107, SC0210@0x19cf and 3 more scripts. |
| `0xc` | motion_running | med | investigation | Whether the figure asked about still moves; also a scratch cell. Set by SC0000@0x15ba, SC0100@0x17c86, SC0110@0x1a3ce, SC0120@0x1b6bd and 132 more scripts; read by SC0000@0x85d, SC0100@0x85d, SC0110@0x85d, SC0120@0x85d and 132 more scripts. |
| `0xd` | window_shown | high | investigation | 1 while the message window is on the screen. Set by BENCHMARK@0xab, MAP@0xc84, PATROL@0x112, SAVE@0xaab and 139 more scripts; read by BENCHMARK@0x121d, BUNKI@0x1281, CALLBACK_LOAD@0x267, CALLBACK_SETTING@0x27c and 145 more scripts. |
| `0xf` | strip_shown | high | investigation | 1 while the strip of buttons is on the screen. Set by BENCHMARK@0x40, CALLBACK_LOAD@0xac, CALLBACK_SETTING@0x89, MAP@0xc91 and 141 more scripts; read by BENCHMARK@0x12dc, BUNKI@0x10b1, BUNKIMOVE@0x0, CALLBACK_LOAD@0x423 and 146 more scripts. |
| `0x10` | place_plate_shown | high | investigation | 1 while the plate with place, date and time is on the screen. Set by SC0100@0xd30, SC0110@0x796e, SC0120@0x57a2, SC0200@0xcff and 14 more scripts; read by CALLBACK_LOAD@0x364, HISTORY@0x1346, SC0100@0x3c5f3, SC0110@0x31d7d and 16 more scripts. |
| `0x13` | auto_enabled | med | investigation | 1 while the text goes on by itself. Set by BENCHMARK@0x45, PATROL@0xac, SYSTEM4@0x304, TITLE@0x646 and 137 more scripts; read by SC0000@0x426, SC0100@0x426, SC0110@0x426, SC0120@0x426 and 132 more scripts. |
| `0x17` | strip_button_lit | high | investigation | 1 while the cursor is on the button of the strip. Set by BENCHMARK@0x72, BUNKI@0xdd0, CALLBACK_SETTING@0x25, CALLBACK_WINDOW@0x27 and 142 more scripts; read by BENCHMARK@0x13ec, BUNKI@0x11c1, CALLBACK_LOAD@0x533, CALLBACK_SETTING@0x48e and 145 more scripts. |
| `0xbda` | voice_continues | med | investigation | 1 lets the voice go on through the next page. Set by SC0100@0x3c731, SC0110@0x31ab2, SC0120@0x1c218, SC0200@0x37e66 and 121 more scripts; read by SC0100@0x3c722, SC0110@0x31aa3, SC0120@0x1c209, SC0200@0x37e57 and 121 more scripts. |
| `0xfc6` | text_shown | high | investigation | 1 while the page has text. Set by BENCHMARK@0x1602, PATROL@0x1088, SYSTEM4@0x12c0, TITLE@0x1a0d and 137 more scripts; read by CALLBACK_LOAD@0x326, CALLBACK_SETTING@0x33b, HISTORY@0x1308, SC0000@0x1f70 and 135 more scripts. |
| `0xfc9` | strip_buttons_enabled | high | investigation | Whether the button of the strip can be used: save, load, skip, auto, history, options, hide, pin. Set by BENCHMARK@0xb, BUNKI@0x20, MAP@0x13, PATROL@0x72 and 123 more scripts; read by BENCHMARK@0x12f4, BUNKI@0x10c9, CALLBACK_LOAD@0x43b, CALLBACK_SETTING@0x396 and 146 more scripts. |
| `0xfd1` | strip_buttons_kept | high | investigation | strip_buttons_enabled while a choice is open. Set by BUNKI@0x20, SAVE@0xab7. |
| `0xfde` | music_ducked | low | investigation | Whether the music is lowered under a voice. Set by CALLBACK_LOAD@0x59, CONFIG@0x1cdd, MAP@0xfe6, PATROL@0x1b2 and 130 more scripts; read by CALLBACK_LOAD@0x1d. |
| `0xfdf` | cursor_moves | med | investigation | 1 lets the choice move the cursor to itself. Read by BBUNKI@0x15d, BENCHMARK@0x38d, BUNKI@0x34b, BUNKIMOVE@0x1a8 and 2 more scripts. |
| `0x101f` | effects_skipped | high | investigation | 1 leaves the transitions out. Kept in the shared profile. Set by CONFIG@0x862, INITCONFIG@0x0, LOADCONFIG@0x0; read by BUNKI@0x301, CONFIG@0x46a, HISTORY@0xb2b, INITCONFIG@0x5 and 144 more scripts. |
| `0x102a` | skip_read_only | high | investigation | 1 lets the skip button pass text already read only. Kept in the shared profile. Set by CONFIG@0x8c9, INITCONFIG@0x10, LOADCONFIG@0x6; read by CONFIG@0x8ce, INITCONFIG@0x15, MENU@0x411, SC0000@0x399 and 135 more scripts. |
| `0x102b` | strip_pinned | high | investigation | 1 keeps the strip of buttons on the screen. Kept in the shared profile. Set by LOADCONFIG@0x36, MAP@0xc8e, MENU@0x493, SC0000@0x583 and 135 more scripts; read by BENCHMARK@0x40, BUNKI@0x14e0, CALLBACK_LOAD@0xac, CALLBACK_SETTING@0x66 and 145 more scripts. |
| `0x1802` | patrol_over | high | investigation | 1 once the patrol is to end. Set by PATROL@0x14, SC0700@0x5220, SC0710@0x1147, SC0720@0x4f37 and 5 more scripts; read by PATROL@0x27d. |
| `0x1803` | display_kept | med | investigation | 1 makes the next scene keep what is on the screen. Set by BENCHMARK@0xea, PATROL@0x151, SYSTEM4@0x3a9, TITLE@0x6eb and 119 more scripts; read by BENCHMARK@0x2a, PATROL@0x91, SYSTEM4@0x2e9, TITLE@0x62b and 119 more scripts. |
| `0x1805` | battle_step_bits | high | investigation | What this turn of the battle has judged already: 1 the end, 2 the passing of the turn, 4 the enemy. 0x10000: a command was given. Set by BTL@0x2f, TITLE@0xbe8, SC0000@0x142b, SC0100@0x3b696 and 134 more scripts; read by BTL@0x0. |
| `0x1831` | battle_display_shown | high | investigation | 1 while the display with depth, range and damage is on the screen. Set by BENCHMARK@0x29a, SC1040@0xb21, SC1050@0xadb, SC1060@0xae9 and 21 more scripts; read by BENCHMARK@0xb11, PATROL@0x597, SYSTEM4@0x7cf, TITLE@0xf1c and 119 more scripts. |
| `0x1882` | screen_cover | med | investigation | Whether a plain colour lies over the picture. Set by BENCHMARK@0x9a, PATROL@0x101, SYSTEM4@0x359, TITLE@0x69b and 136 more scripts; read by SC0100@0xb72, SC0110@0xba1, SC0120@0xb0a, SC0200@0xb7f and 111 more scripts. |
| `0x18b0` | skip_enabled | high | investigation | 1 while all text is skipped. Set by BENCHMARK@0x68, PATROL@0xcf, SYSTEM4@0x327, TITLE@0x669 and 119 more scripts; read by BENCHMARK@0x120d, BUNKI@0x1469, CALLBACK_LOAD@0x257, CALLBACK_SETTING@0x26c and 145 more scripts. |
| `0x18b1` | read_skip_enabled | high | investigation | 1 while text already read is skipped. Set by BENCHMARK@0x6d, PATROL@0xd4, SYSTEM4@0x32c, TITLE@0x66e and 119 more scripts; read by BENCHMARK@0x1210, BUNKI@0x146c, CALLBACK_LOAD@0x25a, CALLBACK_SETTING@0x26f and 145 more scripts. |
| `0x18b3` | hide_asked | high | investigation | 1 once the player asked to hide the window. Set by DEBUGADV2@0x11e3; read by SC0000@0x7e0, SC0100@0x7e0, SC0110@0x7e0, SC0120@0x7e0 and 132 more scripts. |
| `0x18b4` | gallery_running | high | investigation | 1 while the gallery runs a scene. Set by ROOM@0x0; read by BENCHMARK@0x4, PATROL@0x6b, SYSTEM4@0x2c3, TITLE@0x605 and 119 more scripts. |
| `0x18b6` | battle_running | med | investigation | 1 during a battle. Set by BTL@0x122, TITLE@0x5e2, SC0100@0x17fb1, SC0110@0x1a54e and 21 more scripts; read by BENCHMARK@0x13, PATROL@0x7a, SYSTEM4@0x2d2, TITLE@0x614 and 137 more scripts. |
| `0x18b7` | page_open | high | investigation | 1 while a page such as SAVE lies over the scene. Set by SC0000@0x7e8, SC0100@0x7e8, SC0110@0x7e8, SC0120@0x7e8 and 132 more scripts; read by CALLBACK_SETTING@0xc, CALLBACK_WINDOW@0x1a. |
| `0x18b8` | redraw_asked | med | investigation | 1 once the display was lost and has to be drawn again. Set by BUNKI@0xe06, CALLBACK_SETTING@0x1a, CALLBACK_WINDOW@0x14, CONFIG@0xf7a and 8 more scripts; read by BUNKI@0xdfc, CONFIG@0x508, HISTORY@0x140, MAP@0x37f and 4 more scripts. |
| `0x18c7` | menu_answered | med | investigation | 1 once MENU did something. Set by MENU@0x0; read by BUNKI@0x72d, MAP@0x7d6. |
| `0x18f1` | present_asked | high | investigation | 1 makes the page show what was drawn. Set by SC0000@0x7d8, SC0100@0x7d8, SC0110@0x7d8, SC0120@0x7d8 and 132 more scripts; read by SC0000@0x1430, SC0100@0x3b69b, SC0110@0x30dcd, SC0120@0x1b533 and 132 more scripts. |
| `0x18f2` | picture_shift_reset_asked | low | investigation | 1 when the next page is to put the whole picture back in its place, after a shake or a shift. Set by SC0000@0x1556, SC0100@0x3b7c1, SC0110@0x30ef3, SC0120@0x1b659 and 132 more scripts; read by SC0000@0x154f, SC0100@0x3b7ba, SC0110@0x30eec, SC0120@0x1b652 and 132 more scripts. |
| `0x18f3` | skip_shown | med | investigation | 1 while the strip shows that text is skipped. Set by BENCHMARK@0x1213, BUNKI@0x146f, CALLBACK_LOAD@0x25d, CALLBACK_SETTING@0x272 and 145 more scripts; read by BENCHMARK@0x1256, BUNKI@0x14b2, CALLBACK_LOAD@0x2a0, CALLBACK_SETTING@0x2b5 and 145 more scripts. |
| `0x18f4` | auto_shown | med | investigation | 1 while it shows that the text goes on by itself. Read by BENCHMARK@0x121a, BUNKI@0x1476, CALLBACK_LOAD@0x264, CALLBACK_SETTING@0x279 and 145 more scripts. |
| `0x18f5` | motion_waited | med | investigation | 1 makes the page wait for its movies and motions. Set by SC0000@0x1570, SC0100@0x3b7db, SC0110@0x30f0d, SC0120@0x1b673 and 132 more scripts; read by SC0000@0x143c, SC0100@0x3b6a7, SC0110@0x30dd9, SC0120@0x1b53f and 132 more scripts. |
| `0x3a0e` | choice_options | med | investigation | How BUNKI shows itself: 1 the strip stays as it is, 2 in the middle, 4 the right button gives the last answer, 8 at the upper right, 0x20 at once, 0x40 it goes at once, 0x80 without its sound. 0x10000 while it runs. Set by BUNKI@0x19, TITLE@0x4fd, SC0100@0x9539, SC0110@0x4a47 and 17 more scripts; read by BENCHMARK@0x14b3, BUNKI@0x19, CALLBACK_LOAD@0x5fa, CALLBACK_SETTING@0x555 and 145 more scripts. |
| `0x3ae7` | question_options | med | investigation | How SBUNKI shows itself, with the bits of choice_options. Set by SAVE@0x77a, SBUNKI@0xb74; read by SBUNKI@0x115. |
| `0x3afe` | command_windows_asked | high | investigation | 1 makes BTJUMP only fill command_windows. Set by BBUNKI@0x32; read by BTJUMP@0x137. |
| `0x3aff` | command_asked | high | investigation | 1 makes the page ask for a command (BBUNKI). Set by SC0000@0x140d, SC0100@0x3b678, SC0110@0x30daa, SC0120@0x1b510 and 132 more scripts; read by SC0000@0x1406, SC0100@0x3b671, SC0110@0x30da3, SC0120@0x1b509 and 132 more scripts. |
| `0x853b` | section_asked | med | investigation | The developers' switch: a scene then asks for the part to begin at. Set by TITLE@0x53d, SC0000@0x879, SC0100@0x879, SC0110@0x879 and 115 more scripts; read by SC0000@0x82b, SC0100@0x82b, SC0110@0x82b, SC0120@0x82b and 114 more scripts. |
