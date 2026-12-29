<!-- DO NOT EDIT -- generated from vm-map/globals-soukaiv.toml by tools/globals_build.py --build -->
# Global Variable Reference — soukaiv (generated)

748 globals (165 curated, 583 auto shape-inferred). Source of truth: `vm-map/globals-soukaiv.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### scene[2000]

Built by: `boot`.

SCINIT's scenes keyed by number, 0 to 609. Flag n of story_flags says that scene n was begun in this play, scenes_seen that it was in any.

| field | global | address | type |
|---|---|---|---|
| script | scene_scripts | `0x435a` | `int[2000]` |
| kind | scene_kinds | `0x6a6a` | `int[2000]` |
| place | scene_places | `GS 0xde2` | `string[2000]` |
| date | scene_dates | `GS 0x15b2` | `string[2000]` |
| time | scene_times | `GS 0x1d82` | `string[2000]` |

### speaker[1000]

Built by: `boot`.

CNINIT's names over the text keyed by speaker. 1 to 13 are the characters themselves, 101 to 113 the same while nobody knows them, 201 and up people without a name of their own.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | speaker_names | `GS 0xdd` | `string[1000]` | |
| full_name | speaker_full_names | `GS 0x612` | `string[1000]` | |
| rank | speaker_ranks | `GS 0x9fa` | `string[1000]` | |
| character | speaker_characters | `0x1cff` | `int[1000]` | `speaker` (0 names record 0) |
| history_picture | speaker_history_pictures | `0x20e7` | `int[1000]` | |
| is_woman | speaker_is_woman | `0x3f71` | `int[1000]` | |
| voice_group | character_voice_groups | `0x24cf` | `int[1000]` | |

### voice_group[30]

Built by: `boot`.

CVINIT's groups of voices keyed by group, 0 to 14.

| field | global | address | type | refers to |
|---|---|---|---|---|
| character | voice_group_characters | `0x28b7` | `int[30]` | `speaker` (0 names record 0) |
| sample | voice_group_samples | `0x28d5` | `int[30]` | |
| colour | voice_group_colours | `0x28f3` | `int[30]` | |

### character_info[100]

Built by: `boot`.

CIINIT's characters of the information page keyed by entry, 1 to 14. The text of each is in CIMES.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | info_character_names | `GS 0x2552` | `string[100]` | |
| speaker | info_character_speakers | `0x89ab` | `int[100]` | `speaker` (0 names record 0) |
| pictures | info_character_pictures | `0x8a0f` | `int[100][10]` | |
| facts | info_character_facts | `GS 0x25b6` | `string[100][18]` | |

### term_info[200]

Built by: `boot`.

VIINIT's terms of the information page keyed by entry, 1 to 135. The text of each is in VIMES.

| field | global | address | type |
|---|---|---|---|
| name | info_term_names | `GS 0x2cbe` | `string[200]` |
| scenes | info_term_scenes | `0x8df8` | `int[200][3]` |
| picture | info_term_pictures | `0x9050` | `int[200]` |

### gallery_picture[1000]

Built by: `boot`.

CGINIT's pictures of the gallery keyed by entry, 1 to 516.

| field | global | address | type |
|---|---|---|---|
| pictures | gallery_pictures | `0x2916` | `int[1000][2]` |
| tab | gallery_tabs | `0x30e6` | `int[1000]` |
| set | gallery_sets | `0x34ce` | `int[1000]` |
| position | gallery_positions | `0x38b6` | `int[1000]` |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3cef` | choice_result | high | investigation | The answer. Set by BUNKI@0x71; read by BUNKI@0xfc2, SC0000@0x5c0, SC0100@0x5c0, SC0110@0x5c0 and 42 more scripts. |
| `0x3e9b` | question_result | high | investigation | The answer. Set by SBUNKI@0x36; read by MENU@0x46b, SAVE@0x804, SBUNKI@0xd09. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xb` | window_colour | high | investigation | The colour of the message window and the pages, 0x1c1e25 at first. Kept in the shared profile. Set by CONFIG@0x919, INITCONFIG@0x18, LOADCONFIG@0x9; read by BUNKI@0x762, CALLBACK_LOAD@0x1e0, CALLBACK_SETTING@0x16b, CONFIG@0x91e and 54 more scripts. |
| `0x11` | window_alpha | med | investigation | The window's opacity, as the engine's option says. Set by BUNKI@0x10ea, CALLBACK_LOAD@0x1cf, CALLBACK_SETTING@0x15a, CONFIG@0x2aa6 and 52 more scripts; read by BUNKI@0x10ed, CALLBACK_LOAD@0x1d2, CALLBACK_SETTING@0x15d, CONFIG@0x2aa9 and 52 more scripts. |
| `0x14` | cursor_step | med | investigation | A key's step of the cursor. Set by SYSTEM4@0x351, SC0000@0x448, SC0100@0x448, SC0110@0x448 and 43 more scripts; read by SC0000@0x42e, SC0100@0x42e, SC0110@0x42e, SC0200@0x42e and 41 more scripts. |
| `0x15` | cursor_x | high | investigation | The cursor's column. Set by SYSTEM4@0x347, SC0000@0x74f, SC0100@0x74f, SC0110@0x74f and 15 more scripts; read by SC0000@0x3c0, SC0100@0x3c0, SC0110@0x3c0, SC0200@0x3c0 and 41 more scripts. |
| `0x16` | cursor_y | high | investigation | The cursor's row. Set by SYSTEM4@0x34c, SC0000@0x754, SC0100@0x754, SC0110@0x754 and 15 more scripts; read by SC0000@0x3c0, SC0100@0x3c0, SC0110@0x3c0, SC0200@0x3c0 and 41 more scripts. |
| `0x46d` | mission_over_crew | high | investigation | Where ルツィア puts the weight: a choice for the mission adds 1, one for the crew takes 1 away. From 1 up it is the mission, below 0 the crew, and 0 counts as the mission in some scenes and as the crew in others. It decides how scene 523 goes. Set by SC0100@0x157cf, SC0210@0xee93, SC0300@0x505b, SC0310@0x599b and 2 more scripts; read by SC0100@0x157cf, SC0200@0xbeb4, SC0210@0xee93, SC0300@0x505b and 3 more scripts. |
| `0xfdd` | music_volume | med | investigation | How loud the scene wants its music. Set by CALLBACK_LOAD@0x74, CONFIG@0x2910, SC0000@0x935, SC0100@0x972 and 27 more scripts; read by CALLBACK_LOAD@0x32, CONFIG@0x28ce. |
| `0xfe0` | cover_colour | med | investigation | The colour of that cover. Set by SYSTEM4@0x32f, SC0000@0x737, SC0100@0x737, SC0110@0x737 and 43 more scripts; read by DEBUGADV2@0x285e. |
| `0xfe1` | cover_alpha | med | investigation | How dense it is, 0 to 255. Set by SYSTEM4@0x32a, SC0000@0x732, SC0100@0x732, SC0110@0x732 and 43 more scripts; read by DEBUGADV2@0x2857. |
| `0x10d9` | caption_line_count | high | investigation | How many of them. SETTXT sets it back to 0. Set by SETTXT@0x1c9, SC0000@0x9b9, SC0100@0x2da9, SC0110@0x957 and 12 more scripts; read by SETTXT@0x1, SC0000@0x9ad, SC0100@0x2d9d, SC0110@0x94b and 12 more scripts. |
| `0x1c97` | button_state | med | investigation | What the engine says of a button of the strip while it is drawn: whether there is a quick save, or a skip is on. Set by BUNKI@0x115d, CALLBACK_LOAD@0x242, CALLBACK_SETTING@0x1cd, CONFIG@0x2b19 and 52 more scripts; read by BUNKI@0x1177, CALLBACK_LOAD@0x25c, CALLBACK_SETTING@0x1e7, CONFIG@0x2b33 and 52 more scripts. |
| `0x1c98` | save_query_unused | med | investigation | Takes the parts of a save slot nobody asked for. Set by BUNKI@0x115d, CALLBACK_LOAD@0x242, CALLBACK_SETTING@0x1cd, CONFIG@0x2b19 and 52 more scripts. |
| `0x1cb0` | scratch | med | investigation | A cell for numbers on their way: the character whose colour a line takes, SETTXT's layer. Set by CONFIG@0x2e2c, SC0000@0x9c0, SC0100@0x2db0, SC0110@0x95e and 41 more scripts; read by CONFIG@0x2e56, SETTXT@0xb5, SC0000@0xad33, SC0100@0x1e858 and 42 more scripts. |
| `0x1cb4` | layer_step | low | investigation | The counter of a loop over layers. Set by SC0000@0x975d, SC0100@0x1d23b, SC0110@0x1f391, SC0200@0x18384 and 41 more scripts; read by SC0000@0x9765, SC0100@0x1d243, SC0110@0x1f399, SC0200@0x1838c and 41 more scripts. |
| `0x1cb6` | picture_width | high | investigation | The width of the picture just loaded. Set by SC0000@0xad3, SC0100@0x993, SC0110@0x9aa, SC0200@0x993 and 40 more scripts; read by SC0000@0x9da8, SC0100@0x1d886, SC0110@0xbeb, SC0200@0x189cf and 40 more scripts. |
| `0x1cb7` | picture_height | high | investigation | Its height. Set by SC0000@0xad8, SC0100@0x998, SC0110@0x9af, SC0200@0x998 and 40 more scripts; read by SC0000@0x9da8, SC0100@0x1d886, SC0110@0xbf9, SC0200@0x189cf and 40 more scripts. |
| `0x1cd4` | position_x | high | investigation | Where the next picture goes, or a figure is: its column. Set by SC0000@0x1199, SC0100@0xa71, SC0110@0xc0e, SC0200@0xa71 and 40 more scripts; read by SC0000@0x1180, SC0100@0x9ee, SC0110@0xba2, SC0200@0x9ee and 40 more scripts. |
| `0x1cd5` | position_y | high | investigation | Its row. Set by SC0000@0x11a7, SC0100@0xa7f, SC0110@0xc1c, SC0200@0xa7f and 40 more scripts; read by SC0000@0x1180, SC0100@0x9ee, SC0110@0xba2, SC0200@0x9ee and 40 more scripts. |
| `0x1cd6` | position_z | med | investigation | Its depth. Read by SC0000@0x1180, SC0100@0x9ee, SC0110@0xba2, SC0200@0x9ee and 40 more scripts. |
| `0x1cd7` | centre_x | high | investigation | The column a figure is scaled and turned around. Set by HIDEWIN@0x5cb, SC0000@0x11ae, SC0100@0xa86, SC0110@0xbcc and 41 more scripts; read by HIDEWIN@0x5bb, SC0000@0x1189, SC0100@0xa61, SC0110@0xbab and 41 more scripts. |
| `0x1cd8` | centre_y | high | investigation | The row. Set by HIDEWIN@0x5d9, SC0000@0x11b3, SC0100@0xa8b, SC0110@0xbd3 and 41 more scripts; read by HIDEWIN@0x5bb, SC0000@0x1189, SC0100@0xa61, SC0110@0xbab and 41 more scripts. |
| `0x1cd9` | centre_z | med | investigation | The depth. Set by SC0000@0xa9f9, SC0100@0x1dfe9, SC0110@0x20822, SC0200@0x1973c and 13 more scripts; read by HIDEWIN@0x5bb, SC0000@0x1189, SC0100@0xa61, SC0110@0xbab and 41 more scripts. |
| `0x1cdc` | transition_ms | high | investigation | How long the change takes, in milliseconds. Set by SC0000@0x611, SC0100@0x611, SC0110@0x611, SC0200@0x611 and 41 more scripts; read by SC0000@0x97ac, SC0100@0x1d28a, SC0110@0x1f3e0, SC0200@0x183d3 and 41 more scripts. |
| `0x1cdf` | pattern_size | med | investigation | How large a tile is. Set by SC0100@0xac1, SC0110@0x1240, SC0200@0xac1, SC0300@0xa97 and 4 more scripts; read by SC0100@0x1da82, SC0110@0x2015a, SC0200@0x18bcb, SC0300@0x1d89b and 4 more scripts. |
| `0x1cf8` | motion_longest_ms | med | investigation | The longest of the motions waited for. Set by SC0000@0x99c9, SC0100@0x1d4a7, SC0110@0x1f5fd, SC0200@0x185f0 and 41 more scripts; read by SC0000@0x99f2, SC0100@0x1d4d0, SC0110@0x1f626, SC0200@0x18619 and 41 more scripts. |
| `0x1cfe` | text_colour | high | investigation | The colour of the page's text: white, or the group's with speaker_colours_on. Set by CONFIG@0x2de8, SYSTEM4@0x3e6, SC0000@0x7ee, SC0100@0x7ee and 44 more scripts; read by BUNKI@0x3e, CALLBACK_LOAD@0x5c0, CONFIG@0x296e, HISTORY@0x120b and 53 more scripts. |
| `0x2911` | loop_index | med | investigation | The counter of a loop over layers or gallery entries; for SETTXT the size of the letters. Set by SYSTEM4@0x430, SC0000@0x838, SC0100@0x838, SC0110@0x838 and 43 more scripts; read by SETTXT@0x8f, SYSTEM4@0x438, SC0000@0x840, SC0100@0x840 and 44 more scripts. |
| `0x2912` | loop_index_inner | med | investigation | The counter of the loop inside it; for SETTXT where the lines stand: 0 to the left, 1 in the middle, 2 to the right. Set by SYSTEM4@0x471, SC0000@0x879, SC0100@0x879, SC0110@0x879 and 15 more scripts; read by SETTXT@0x12a, SYSTEM4@0x479, SC0000@0x881, SC0100@0x881 and 16 more scripts. |
| `0x3cee` | choice_count | high | investigation | How many lines there are. BUNKI sets it back to 0. Set by BUNKI@0x1061, SC0000@0x58d, SC0100@0x58d, SC0110@0x58d and 42 more scripts; read by BUNKI@0x78, SC0000@0x570, SC0100@0x570, SC0110@0x570 and 42 more scripts. |
| `0x3d04` | choice_note_count | high | investigation | How many of them. Set by BUNKI@0x1066; read by BUNKI@0xb06. |
| `0x3e96` | choice_time_limit | high | investigation | The time for the answer in milliseconds, 0 for as long as it takes. If it runs out, choice_result is -1. Set by BUNKI@0x1072, SC0210@0xa6a8, SC0300@0x18580, SC0400@0x116c8 and 3 more scripts; read by BUNKI@0x7, BUNKIMOVE@0x33, CONFIG@0x29e9. |
| `0x3e9a` | question_count | high | investigation | How many buttons. Set by MENU@0x43d, SAVE@0x7d6, SBUNKI@0xda8; read by MENU@0x420, SAVE@0x7b9, SBUNKI@0x3d. |
| `0x3ea6` | question_note_count | med | investigation | How many of them. Set by SBUNKI@0xdad; read by SBUNKI@0xae0. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xbdc` | voices_muted | high | investigation | 1 silences a voice, by character_voice_groups. The settings hold 15. Kept in the shared profile. Set by INITCONFIG@0x28, CONFIG@0xf30, LOADCONFIG@0x2c; read by PROLOGUE@0x82, CONFIG@0xf3c, HISTORY@0x99b, INITCONFIG@0x4a and 43 more scripts. |
| `0xfe2` | layer_surfaces | high | investigation | The surfaces of each layer: two pictures and the one a change is made of. 0 when the layer is free. Set by SYSTEM4@0x4d0, SC0000@0x9c92, SC0100@0x1d770, SC0110@0x1f8c6 and 16 more scripts; read by CALLBACK_LOAD@0xf2, SETTXT@0xb5, SYSTEM4@0x48e, SC0000@0x3290 and 45 more scripts. |
| `0x1060` | layer_movies | high | investigation | The movie a layer plays, 0 for none. Set by SYSTEM4@0x44d, SC0000@0x3299, SC0100@0x2356, SC0110@0x2351 and 43 more scripts; read by CALLBACK_LOAD@0xe4. |
| `0x1074` | layer_movie_flags | med | investigation | How it is played. Set by SYSTEM4@0x459, SC0000@0x329e, SC0100@0x235b, SC0110@0x2356 and 43 more scripts; read by CALLBACK_LOAD@0x114. |
| `0x1088` | layer_movie_positions | med | investigation | Where it was when the page was saved. Read by CALLBACK_LOAD@0x149, SC0000@0xb08, SC0100@0x9c8, SC0110@0x9df and 11 more scripts. |
| `0x109c` | layer_motion_ms | med | investigation | How long the layer's motion takes, in milliseconds. Set by SYSTEM4@0x465, SC0000@0x32a3, SC0100@0x2360, SC0110@0x235b and 43 more scripts; read by SC0000@0x99eb, SC0100@0x1d4c9, SC0110@0x1f61f, SC0200@0x18612 and 41 more scripts. |
| `0x10b1` | layer_widths | med | investigation | The width of each layer's picture. Set by SC0000@0x9dea, SC0100@0x1d8c8, SC0110@0x1fa1e, SC0200@0x18a11 and 10 more scripts; read by CALLBACK_LOAD@0xfd. |
| `0x10c5` | layer_heights | med | investigation | Its height. Set by SC0000@0x9df6, SC0100@0x1d8d4, SC0110@0x1fa2a, SC0200@0x18a1d and 10 more scripts; read by CALLBACK_LOAD@0x104. |
| `0x10db` | scenes_seen | high | investigation | 1 once scene n was begun in any play, kept in the shared profile. INFOCH, CIMES and INFOVO show what the player may know by it. Set by INFO@0x24, SYSTEM4@0x2dc, SC0000@0x6e4, SC0100@0x6e4 and 16 more scripts; read by CIMES@0x3d6, INFOVO@0xa35, SYSTEM4@0x2e8, SC0000@0x6f0 and 17 more scripts. |
| `0x18ab` | speakers_heard | high | investigation | 1 once the speaker had a line in any play, kept in the shared profile. INFOCH shows a character, and CONFIG the switch of a voice, only then. Set by INFOCH@0xb01, CONFIG@0x40, SC0000@0xa48f, SC0100@0x1ddcd and 42 more scripts; read by CONFIG@0x1422, INFOCH@0xccd, SC0000@0xa47a, SC0100@0x1ddb8 and 42 more scripts. |
| `0x1ca6` | sound_channels | med | investigation | The channels a scene plays its sounds on: SYSTEM4 sets 0, 4, 5, 6 and 9. Set by SYSTEM4@0x195; read by SYSTEM4@0x405, SC0000@0x80d, SC0100@0x80d, SC0110@0x80d and 41 more scripts. |
| `0x1cb9` | layer_objects | high | investigation | The display object of each layer. Set by INIT2@0x15, HIDEWIN@0x4a; read by HIDEWIN@0x9b, SETTXT@0xc9, SC0000@0x328b, SC0100@0x2348 and 43 more scripts. |
| `0x1cff` | speaker_characters | high | investigation | The character who speaks under this name, a speaker's id too: speaker 101 is still unknown, and she is character 1. Set by CNINIT@0xa; read by CONFIG@0x2e09, HISTORY@0x988, SC0000@0xeed, SC0100@0xf00 and 42 more scripts. |
| `0x20e7` | speaker_history_pictures | high | investigation | The small picture HISTORY shows beside the lines, 0 for none. Set by CNINIT@0x5; read by HISTORY@0x10c9. |
| `0x24cf` | character_voice_groups | high | investigation | The character's group of voices: its switch in voices_muted, and its colour. Character 0 is the women without a name, 999 the men. Set by CVINIT@0xf5; read by CONFIG@0x2e10, HISTORY@0x98f, SC0000@0xef4, SC0100@0xf07 and 42 more scripts. |
| `0x28b7` | voice_group_characters | high | investigation | The character the group is named after, 0 for the two groups of people without a name. Set by CVINIT@0x5; read by CONFIG@0x39, HISTORY@0x1158, SC0000@0xacf4, SC0100@0x1e819 and 42 more scripts. |
| `0x28d5` | voice_group_samples | high | investigation | The voice CONFIG plays as the group's sample. Set by CVINIT@0xa; read by CONFIG@0xd8e. |
| `0x28f3` | voice_group_colours | high | investigation | The colour of the group's lines, used with speaker_colours_on. Set by CVINIT@0xf; read by CONFIG@0x2e5d, HISTORY@0x119e, SC0000@0xad3a, SC0100@0x1e85f and 42 more scripts. |
| `0x2916` | gallery_pictures | high | investigation | The picture, and the small one a slot of SAVE may show in its place, 0 for none. Set by CGINIT@0xf and 1 more script; read by SAVE@0xa81 and 1 more script. |
| `0x30e6` | gallery_tabs | high | investigation | The tab the picture is on, from 1. Set by CGINIT@0x0; read by CGMODE@0x7b7. |
| `0x34ce` | gallery_sets | high | investigation | Which set of the tab it belongs to, from 1. Set by CGINIT@0x5; read by CGMODE@0x7c5. |
| `0x38b6` | gallery_positions | high | investigation | Its place in the set, from 1. Set by CGINIT@0xa; read by CGMODE@0x7a9. |
| `0x3c9e` | gallery_scenes | high | investigation | The scenes the gallery can show again: scripts, eight to a page. Set by SPINIT@0x0 and 1 more script; read by HMODE@0x74a. |
| `0x3cf0` | choice_values | high | investigation | What each line answers. Set by SC0000@0x57c, SC0100@0x57c, SC0110@0x57c, SC0200@0x57c and 41 more scripts; read by BUNKI@0x399. |
| `0x3d05` | choice_note_columns | med | investigation | Over which letters of the line each stands, twice the column of its middle. Read by BUNKI@0xb2e. |
| `0x3dcd` | choice_note_rows | high | investigation | Which line it stands over, -1 for the title. Read by BUNKI@0xb58. |
| `0x3e9c` | question_values | high | investigation | What each button answers. Set by MENU@0x42c, SAVE@0x7c5; read by SBUNKI@0x307. |
| `0x3ea7` | question_note_columns | med | investigation | Over which letters each stands. Read by SBUNKI@0xb08. |
| `0x3f0b` | question_note_rows | med | investigation | Which line it stands over. Read by SBUNKI@0xb32. |
| `0x3f71` | speaker_is_woman | med | investigation | 1 for the women. Whoever has no character of their own speaks in the colour of the women without a name, or the men. Set by CNINIT@0x19; read by CONFIG@0x2e34, HISTORY@0x1175, SC0000@0xad11, SC0100@0x1e836 and 42 more scripts. |
| `0x435a` | scene_scripts | high | investigation | The scene's script. The array has room for 10,000. Set by SCINIT@0x0; read by SCJUMP@0x3c. |
| `0x6a6a` | scene_kinds | med | investigation | What the scene belongs to. Nothing reads it. Set by SCINIT@0x5. Values: 1 The story: all of them. |
| `0x89ab` | info_character_speakers | high | investigation | The speaker who must have been heard before the entry is shown. Set by CIINIT@0x0, INFOCH@0xcc6; read by INFOCH@0xb28. |
| `0x8a0f` | info_character_pictures | high | investigation | The entry's pictures, up to ten, 0 after the last. Set by CIINIT@0xa, INFOCH@0xd0a; read by INFOCH@0xcf8. |
| `0x8df8` | info_term_scenes | high | investigation | What must have been seen before the entry is shown: scene + 1, 0 for nothing; any of the three will do. Set by VIINIT@0x0, INFOVO@0xa15; read by INFOVO@0x9fc. |
| `0x9050` | info_term_pictures | high | investigation | The entry's picture. Set by VIINIT@0xa; read by INFOVO@0xed9. |
| `0x1ce2` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | What SYSTEM4 runs next, once a pass of its loop. Only 1 exists; 0 is right after the start. Set by SC0000@0x6b4, SC0100@0x6b4, SC0110@0x6b4, SC0200@0x6b4 and 15 more scripts; read by BUNKI@0x18, CALLBACK_LOAD@0xb2, CALLBACK_SETTING@0x5, CONFIG@0x295d and 5 more scripts. Values: 1 A scene: scene_id's script. |
| `0x3` | save_page | high | investigation | The page of slots last shown, 0 to 9. Kept in the shared profile. Set by SAVE@0x19; read by SAVE@0x738. |
| `0x7` | scene_script_id | high | investigation | The script of scene_id, from scene_scripts. What sets the one sets the other. Set by SYSTEM4@0x2ac, SCJUMP@0x43; read by SYSTEM4@0x27e. |
| `0x9` | window_picture | high | investigation | The picture of the message window: SYSTEM4 sets it once. Set by SYSTEM4@0x190; read by SYSTEM4@0x215. |
| `0xa` | current_scene_script | med | investigation | A scene's own script id, which it writes as it begins. Nothing reads it. Set by SC0000@0x8cb, SC0100@0x8cb, SC0110@0x8cb, SC0200@0x8cb and 13 more scripts. |
| `0xbd9` | scene_loop | med | investigation | SCJUMP clears it, and nothing reads it. Set by SCJUMP@0x32. |
| `0xfc4` | font_set | med | investigation | Which of the text layouts is in use. Set by BUNKI@0x66, CALLBACK_LOAD@0x20, CONFIG@0x2996, HISTORY@0x1032 and 27 more scripts; read by BUNKI@0x41, CALLBACK_LOAD@0x576, CONFIG@0x2971, HISTORY@0x100a and 27 more scripts. |
| `0xfc5` | current_speaker | high | investigation | Who speaks on this page, a speaker's id; -1 for nobody. Set by SYSTEM4@0x37e, SC0000@0x786, SC0100@0x786, SC0110@0x786 and 43 more scripts; read by BUNKI@0x1447, CALLBACK_LOAD@0x52c, CALLBACK_SETTING@0x4b7, CONFIG@0x299e and 49 more scripts. |
| `0xfc7` | story_search_kind | high | investigation | What SCJUMP is asked for. Set by GAMESTART@0x0, SYSTEM4@0x28c; read by SCJUMP@0x0. Values: 1 The next scene of the story, 2 Asked by no script, and SCJUMP finds nothing for it. |
| `0xfdc` | loop_sound | high | investigation | The sound that goes on under the scene, 0 for none. Set by CALLBACK_LOAD@0x9c, CONFIG@0x7b9, SYSTEM4@0x400, SC0000@0x808 and 43 more scripts; read by CALLBACK_LOAD@0x95, CONFIG@0x7b2. |
| `0x101e` | slot_picture | med | investigation | The picture on the screen, for a slot's small picture. Set by SAVE@0xa58; read by SAVE@0xa5d. |
| `0x1c96` | save_page_mode | high | investigation | What SAVE is opened for. Set by MENU@0x60d, TITLE@0x38e; read by SAVE@0x762. Values: 0 To save, 1 To load. |
| `0x1c9b` | strip_button_held | high | investigation | The button of the strip being held down, 1 to 6 as strip_button_lit counts them, 0 for none. Set by SYSTEM4@0x374, SC0000@0x23b, SC0100@0x23b, SC0110@0x23b and 43 more scripts; read by CALLBACK_SETTING@0x40. |
| `0x1c9c` | next_picture | high | investigation | The picture a layer is to change to. Set by SC0000@0xe3f, SC0100@0xa3d, SC0110@0xb84, SC0200@0xa3d and 40 more scripts; read by SC0000@0x9e95, SC0100@0x1d96c, SC0110@0x1fac9, SC0200@0x18ab5 and 40 more scripts. |
| `0x1cb3` | layer | high | investigation | The layer the next picture goes to: 0 and 1 the background, the others what stands before it. Set by CALLBACK_LOAD@0xc7, SC0000@0xace, SC0100@0x98e, SC0110@0x9a5 and 42 more scripts; read by CALLBACK_LOAD@0xcf, SC0000@0xaf0, SC0100@0x9b0, SC0110@0x9c7 and 42 more scripts. |
| `0x1cb5` | surface | high | investigation | The surface the next picture is loaded to. Set by SAVE@0xa4c, SC0000@0xb2e, SC0100@0xa45, SC0110@0xa05 and 42 more scripts; read by SAVE@0xa51, SC0000@0xae7, SC0100@0x9a7, SC0110@0x9be and 42 more scripts. |
| `0x1cda` | picture_anchor | med | investigation | Which of nine points of the picture position_x and position_y name, 0 the upper left one. Set by SC0000@0x12f0, SC0100@0x1e34, SC0110@0x2e99, SC0200@0x49bf and 13 more scripts; read by SC0000@0xa8c7, SC0100@0x1deb7, SC0110@0x206f0, SC0200@0x1960a and 13 more scripts. |
| `0x1cdb` | transition_kind | med | investigation | How the change is drawn: 0 a fade, else a mask picture. Set by SC0000@0xeb2, SC0100@0xab0, SC0110@0xcef, SC0200@0xab0 and 39 more scripts; read by SC0000@0xa047, SC0100@0x1db1a, SC0110@0x1fc41, SC0200@0x18c63 and 39 more scripts. |
| `0x1cde` | pattern_kind | med | investigation | How the tiles of such a change go over the picture, as op 0x37 counts it. Set by SC0100@0xaba, SC0110@0x1239, SC0200@0xaba, SC0300@0xa90 and 4 more scripts; read by SC0100@0x1da66, SC0110@0x2013e, SC0200@0x18baf, SC0300@0x1d87f and 4 more scripts. |
| `0x1cf9` | movie_flags | med | investigation | How the next movie is played. Set by SC0000@0xae0, SC0100@0x9a0, SC0110@0x9b7, SC0200@0x9a0 and 10 more scripts; read by SC0000@0xae7, SC0100@0x9a7, SC0110@0x9be, SC0200@0x9a7 and 10 more scripts. |
| `0x1cfb` | info_button | med | investigation | The button used on an information page, -1 for none; INFO goes to the other page by 0 and 1. Set by INFO@0x46, INFOCH@0x52, INFOVO@0x806; read by INFO@0x64, INFOCH@0x14, INFOVO@0x1a2. |
| `0x1cfc` | extra_page_asked | high | investigation | The page of the extras the player goes to, -1 for none. Set by INFOCH@0x91f, INFOVO@0x7ff, MMODE@0x7b2, ROOM@0x35e and 2 more scripts; read by INFO@0x105, INFOCH@0xaaf, INFOVO@0x966, MMODE@0x7f2 and 3 more scripts. Values: 0 The pictures, 1 The scenes, 2 The music, 3 The information. |
| `0x1cfd` | extra_page | med | investigation | The page of the extras just left, -1 at first: the next one keeps its button lit. Set by INFO@0x129, MMODE@0xc16, ROOM@0x357 and 2 more scripts; read by INFOCH@0x33, MMODE@0x0 and 2 more scripts. |
| `0x2915` | scene_id | high | investigation | The scene to show: SCINIT's row. A scene's script goes to the part of this number. Set by SCJUMP@0x37; read by SYSTEM4@0x2c0, SC0000@0x6c8, SC0100@0x6c8, SC0110@0x6c8 and 16 more scripts. |
| `0x3e95` | choice_line | high | investigation | The line the caller added last, which it uses to place that line's notes. BUNKI sets it back to -1. Set by BUNKI@0x106b, SC0000@0x588, SC0100@0x588, SC0110@0x588 and 42 more scripts. |
| `0x3f6f` | question_line | high | investigation | The button the caller added last. Nothing reads it. Set by MENU@0x419, SAVE@0x7a3, SBUNKI@0xdb2. |
| `0x89aa` | info_character | high | investigation | The entry INFOCH shows, a row of info_character_names. CIMES draws its text. Set by INFOCH@0xcb7; read by CIMES@0x6, INFOCH@0xcc6. |
| `0x8df7` | info_term | high | investigation | The entry INFOVO shows, a row of info_term_names. VIMES draws its text. Set by INFOVO@0xeb5; read by INFOVO@0xeba, VIMES@0x6. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x21` | story_flags | high | investigation | Flag n is 1 once scene n was begun: a scene sets it at its first line. SCJUMP leads to the first scene in its order whose flag is not 1. What a choice leaves behind has names of its own, from 0x409. Set by SC0000@0x8ec, SC0100@0x924, SC0110@0x932, SC0200@0x924 and 12 more scripts; read by SCJUMP@0x1f, SC0900@0xb63f and 1 more script. |
| `0x409` | took_the_detour | high | investigation | 1 if ルツィア went around in scene 100, 迂回する, 0 if straight on. Set by SC0100@0x3b06; read by SC0100@0x5407. |
| `0x40a` | spoke_of_the_hull | med | investigation | Meant for the answer in scene 202 that the hull was made stronger. Scene 300 asks for it, but nothing sets it, so its line is never said. Read by SC0300@0x15b2. |
| `0x40b` | kept_radio_silence | high | investigation | 0 if the headquarters were radioed in scene 520, 司令部に無電, 1 if not. Nothing reads it. Set by SC0520@0x211b. |
| `0x40d` | took_the_gun | high | investigation | 1 if ルツィア grabs the gun in scene 302, 銃を奪う, 0 if she gives in or waits too long. Set by SC0300@0x185e4; read by SC0300@0x19301. |
| `0x46e` | miniam_alive | high | investigation | 1 from scene 523 on, 0 if ミニアム dies in it. Scenes 523, 600 and 601 go by it. Set by SC0520@0x386b1; read by SC0520@0x3cd88, SC0600@0x18d0. |
| `0x46f` | stayed_hidden | high | investigation | 0 if ルツィア runs out in scene 401, 飛び出す, 1 if she stays hidden or waits too long. Scene 410 begins by it. Set by SC0400@0x11b36; read by SC0410@0x927. |
| `0x470` | accepted_in_321 | med | investigation | 1 if the offer in scene 321 was accepted. Nothing reads it. Set by SC0320@0xb559. |
| `0x471` | surfaced_at_once | high | investigation | 1 if the ship surfaced at once in scene 520, 浮上する. The choice about the radio is asked only then. Set by SC0520@0x106e; read by SC0520@0x1ef4. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | The title a slot shows: chapter_part and chapter_title. Kept in the shared profile. Set by SAVE@0xb44; read by SAVE@0xb50. |
| `GS 0x64` | save_texts | high | investigation | The line of text a slot shows. Kept in the shared profile. Set by SAVE@0xb81; read by SAVE@0xb8d. |
| `GS 0xc8` | chapter_part | high | investigation | The part of the story, 序章 at first. SAVE writes it into a slot's title. Set by INIT@0x0, SC0100@0x929, SC0200@0x929, SC0300@0x8ff and 5 more scripts; read by SAVE@0xb36. |
| `GS 0xca` | chapter_title | high | investigation | The chapter's title. Set by SC0000@0x8f5, SC0100@0x932, SC0110@0x93b, SC0200@0x932 and 13 more scripts; read by SAVE@0xb3d. |
| `GS 0xcc` | scene_place | high | investigation | Where the scene plays, shown beside its date. Set by SCJUMP@0x5d and 1 more script; read by CALLBACK_LOAD@0x59d, HISTORY@0x1663 and 1 more script. |
| `GS 0xce` | scene_date | high | investigation | The scene's date. Set by SCJUMP@0x69 and 1 more script; read by CALLBACK_LOAD@0x5a6, HISTORY@0x166c and 1 more script. |
| `GS 0xd0` | scene_time | high | investigation | The scene's time of day. Set by SCJUMP@0x75 and 1 more script; read by CALLBACK_LOAD@0x5ad, HISTORY@0x1673 and 1 more script. |
| `GS 0xd2` | caption_lines | high | investigation | The lines SETTXT draws in the middle of the picture. Set by SC0000@0x9ad, SC0100@0x2d9d, SC0110@0x94b, SC0200@0xc22 and 11 more scripts; read by SETTXT@0x25. |
| `GS 0xdd` | speaker_names | high | investigation | The name over the text. Set by CNINIT@0x0; read by CONFIG@0x2e94, SC0000@0xad71, SC0100@0x1e896, SC0110@0x209ae and 41 more scripts. |
| `GS 0x4c5` | text_scratch | med | investigation | A string on its way. Set by CALLBACK_LOAD@0x5a6, CONFIG@0x2e8c, HISTORY@0x166c, SC0000@0xad69 and 43 more scripts; read by CALLBACK_LOAD@0x5ad, CONFIG@0x2eb5, HISTORY@0x1673, SC0000@0xad92 and 43 more scripts. |
| `GS 0x4c6` | choice_texts | high | investigation | The lines of BUNKI's choice. Set by SC0000@0x570, SC0100@0x570, SC0110@0x570, SC0200@0x570 and 41 more scripts; read by BUNKI@0xb8. |
| `GS 0x4da` | choice_notes | high | investigation | Small lines beside the choice. Read by BUNKI@0xb14. |
| `GS 0x5a2` | choice_title | high | investigation | The line over the choice. Set by BUNKI@0x105c; read by BUNKI@0xe1. |
| `GS 0x5a3` | question_labels | high | investigation | The buttons of SBUNKI's question. Set by MENU@0x420, SAVE@0x7b9; read by SBUNKI@0x69. |
| `GS 0x5ad` | question_notes | med | investigation | Small lines of the question. Read by SBUNKI@0xaee. |
| `GS 0x611` | question_text | high | investigation | The question. Set by MENU@0x414, SAVE@0x79e, SBUNKI@0xda3; read by SBUNKI@0x92. |
| `GS 0x612` | speaker_full_names | high | investigation | The full name. The page shows it in place of the short one with bit 1 of speaker_name_style. Set by CNINIT@0xf; read by CONFIG@0x2e85, SC0000@0xad62, SC0100@0x1e887, SC0110@0x2099f and 41 more scripts. |
| `GS 0x9fa` | speaker_ranks | high | investigation | The rank, shown behind the name with bit 2 of speaker_name_style. 1 to 13 have one, but for 11. Set by CNINIT@0x14; read by CONFIG@0x2eae, SC0000@0xad8b, SC0100@0x1e8b0, SC0110@0x209c8 and 41 more scripts. |
| `GS 0xde2` | scene_places | high | investigation | Where the scene plays. Set by SCINIT@0xa; read by SCJUMP@0x56. |
| `GS 0x15b2` | scene_dates | high | investigation | Its date. Set by SCINIT@0xf; read by SCJUMP@0x62. |
| `GS 0x1d82` | scene_times | high | investigation | Its time of day. Set by SCINIT@0x14; read by SCJUMP@0x6e. |
| `GS 0x2552` | info_character_names | high | investigation | The name in the list. Set by CIINIT@0x5; read by INFOCH@0xff1. |
| `GS 0x25b6` | info_character_facts | high | investigation | Eighteen lines: full name, rank, post, country, birthday, sex, age, height, weight, blood type, measurements, birthplace, hobby, treasure, likes, dislikes, skill, voice actor. Set by CIINIT@0x23; read by INFOCH@0x10c4. |
| `GS 0x2cbe` | info_term_names | high | investigation | The name in the list, its kind in 【】 before it. Set by VIINIT@0x5; read by INFOVO@0xdc3. |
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
| `0x14d` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x14e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1a6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1a7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1a8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1a9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1aa` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1ab` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1af` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1b0` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x1b1` | — | med | auto-shape | string-table (written by CNINIT) |
| `0x1b2` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1b3` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x1b4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x613` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x614` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x615` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x616` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x617` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x618` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x619` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x61f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x677` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x678` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x679` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67a` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67b` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67c` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67d` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67e` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x67f` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x680` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x681` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x682` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x683` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6db` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6dc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6dd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6de` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6df` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e0` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e4` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e5` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e6` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e7` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e8` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x6e9` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fb` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fc` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fd` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9fe` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0x9ff` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa00` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa01` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa02` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa03` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa04` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa06` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xa07` | — | med | auto-shape | string-table (written by CNINIT) |
| `GS 0xde3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe46` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe47` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe48` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe49` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe4a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe4b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe50` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe52` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe55` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe56` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0xe58` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x15b3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1616` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1617` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1618` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x161a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x161b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1620` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1621` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1622` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1624` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1625` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1626` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1627` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x167f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1684` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1686` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16de` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16df` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16e0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16e8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16e9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16ea` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16f2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x16f3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1742` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1743` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x174c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x174d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x174e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x174f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1751` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17a6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17b0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17b1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17ba` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17bc` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x17bd` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x180b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1d83` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1de6` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1de7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1de8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1dea` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1deb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1df0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1df1` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1df2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1df4` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1df7` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4b` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e4f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e54` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1e56` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eae` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eaf` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eb0` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eb8` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eb9` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1eba` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ec2` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1ec3` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f12` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f13` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f1c` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f1d` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f1e` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f1f` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f21` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f76` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f80` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1f8a` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x1fdb` | — | med | auto-shape | string-table (written by SCINIT) |
| `GS 0x2553` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2554` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2555` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2556` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2557` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2558` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2559` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x255f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2560` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25c8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25c9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ca` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25cb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25cc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25cd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ce` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25cf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25d9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25da` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25db` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25dc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25dd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25de` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25df` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25e9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ea` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25eb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ec` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ed` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ee` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ef` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25f9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25fa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25fb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25fc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25fd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25fe` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x25ff` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2600` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2601` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2602` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2603` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2604` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2605` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2606` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2607` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2608` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2609` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x260f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2610` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2611` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2612` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2613` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2614` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2615` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2616` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2617` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2618` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2619` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x261f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2620` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2621` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2622` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2623` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2624` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2625` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2626` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2627` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2628` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2629` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x262f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2630` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2631` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2632` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2633` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2634` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2635` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2636` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2637` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2638` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2639` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x263f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2640` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2641` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2642` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2643` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2644` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2645` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2646` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2647` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2648` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2649` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x264f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2650` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2651` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2652` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2653` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2654` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2655` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2656` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2657` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2658` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2659` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x265f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2660` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2661` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2662` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2663` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2664` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2665` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2666` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2667` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2668` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2669` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x266f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2670` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2671` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2672` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2673` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2674` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2675` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2676` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2677` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2678` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2679` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x267f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2680` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2681` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2682` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2683` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2684` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2685` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2686` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2687` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2688` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2689` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x268f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2690` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2691` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2692` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2693` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2694` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2695` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2696` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2697` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2698` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2699` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269a` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269b` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269c` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269d` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269e` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x269f` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26a9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26aa` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26ab` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26ac` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26ad` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26ae` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26af` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b4` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b5` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b6` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b7` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b8` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26b9` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26ba` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26bb` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26bc` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26bd` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26be` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26bf` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26c0` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26c1` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26c2` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x26c3` | — | med | auto-shape | string-table (written by CIINIT) |
| `GS 0x2cbf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cc9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cca` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ccb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ccc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ccd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cce` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ccf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cd9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cda` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cdb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cdc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cdd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cde` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cdf` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ce9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cea` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ceb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cec` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2ced` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cee` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cef` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf0` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf1` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf2` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf3` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf4` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf5` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf6` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf7` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf8` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cf9` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cfa` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cfb` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cfc` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cfd` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cfe` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2cff` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d00` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d01` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d02` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d03` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d04` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d05` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d06` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d07` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d08` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d09` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d0f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d10` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d11` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d12` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d13` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d14` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d15` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d16` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d17` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d18` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d19` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d1f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d20` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d21` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d22` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d23` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d24` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d25` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d26` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d27` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d28` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d29` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d2f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d30` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d31` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d32` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d33` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d34` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d35` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d36` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d37` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d38` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d39` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3a` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3b` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3c` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3d` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3e` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d3f` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d40` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d41` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d42` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d43` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d44` | — | med | auto-shape | string-table (written by VIINIT) |
| `GS 0x2d45` | — | med | auto-shape | string-table (written by VIINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1` | choice_closing | high | investigation | 0 while a choice's box opens, 1 while it closes. Set by BUNKI@0x2ae, SBUNKI@0x25f; read by BUNKIMOVE@0xc3, SBUNKIMOVE@0x77. |
| `0x2` | settings_initialized | high | investigation | 1 once the first start has stored the settings' defaults (INITCONFIG). Kept in the shared profile. Set by SYSTEM4@0x175; read by SYSTEM4@0x178. |
| `0x4` | save_questions_shown | high | investigation | 1 asks before a slot is written over or loaded. Kept in the shared profile. Set by CONFIG@0x8d5, INITCONFIG@0x8, LOADCONFIG@0x3; read by CONFIG@0x8da, INITCONFIG@0xd, MENU@0x3f3, SAVE@0x754. |
| `0xc` | motion_running | med | investigation | Whether the figure asked about still moves; also a scratch cell. Set by SC0900@0x8f68 and 1 more script; read by SC0000@0x690, SC0100@0x690, SC0110@0x690, SC0200@0x690 and 14 more scripts. |
| `0xd` | window_shown | high | investigation | 1 while the message window is on the screen. Set by SAVE@0xb04, SYSTEM4@0x385, SC0000@0x604, SC0100@0x604 and 44 more scripts; read by BUNKI@0x10d2, CALLBACK_LOAD@0x1b7, CALLBACK_SETTING@0x123, CONFIG@0x29a5 and 52 more scripts. |
| `0xf` | strip_shown | high | investigation | 1 while the strip of buttons is on the screen. Set by SYSTEM4@0x33d, SC0000@0x745, SC0100@0x745, SC0110@0x745 and 15 more scripts; read by BUNKI@0x1104, CALLBACK_LOAD@0x1e9, CALLBACK_SETTING@0x174, CONFIG@0x2ac0 and 52 more scripts. |
| `0x10` | place_plate_shown | high | investigation | 1 while the plate with place, date and time is on the screen. Set by DEBUGADV2@0x1477; read by CALLBACK_LOAD@0x552, HISTORY@0x1618 and 1 more script. |
| `0x13` | auto_enabled | med | investigation | 1 while the text goes on by itself. Set by SYSTEM4@0x342, SC0000@0x39c, SC0100@0x39c, SC0110@0x39c and 43 more scripts; read by SC0000@0x399, SC0100@0x399, SC0110@0x399, SC0200@0x399 and 41 more scripts. |
| `0x17` | strip_button_lit | high | investigation | 1 while the cursor is on the button of the strip: quick save, quick load, hide, skip, skip what was read, auto. Set by CALLBACK_SETTING@0x22, SYSTEM4@0x356, BUNKI@0x123d, CALLBACK_LOAD@0x322 and 52 more scripts; read by BUNKI@0x1244, CALLBACK_LOAD@0x329, CALLBACK_SETTING@0x2b4, CONFIG@0x2c00 and 52 more scripts. |
| `0xbda` | voice_continues | med | investigation | 1 lets the voice go on through the next page. Set by SC0000@0xa463, SC0100@0x1dda1, SC0110@0x1fbcd, SC0200@0x18d32 and 40 more scripts; read by SC0000@0xa454, SC0100@0x1dd92, SC0110@0x1fbbe, SC0200@0x18d23 and 40 more scripts. |
| `0xfc6` | text_shown | high | investigation | 1 while the page has text. Set by SYSTEM4@0x8e5, SC0000@0x669, SC0100@0x669, SC0110@0x669 and 43 more scripts; read by BUNKI@0x1436, CALLBACK_LOAD@0x51b, CALLBACK_SETTING@0x4a6, HISTORY@0x15e1 and 48 more scripts. |
| `0xfde` | music_ducked | low | investigation | Whether the music is lowered under a voice. Set by CALLBACK_LOAD@0x64, CONFIG@0x2900, SYSTEM4@0x418, SC0000@0x820 and 30 more scripts; read by CALLBACK_LOAD@0x28. |
| `0xfdf` | cursor_moves | med | investigation | 1 lets the choice move the cursor to itself. Read by BUNKI@0x2e3, BUNKIMOVE@0x19b, SBUNKI@0x277, SBUNKIMOVE@0x14e. |
| `0x101f` | effects_skipped | high | investigation | 1 leaves the transitions out. Kept in the shared profile. Set by CONFIG@0x8a3, INITCONFIG@0x0, LOADCONFIG@0x0; read by BUNKI@0x299, CONFIG@0x390, HISTORY@0xb6d, INFO@0x12e and 16 more scripts. |
| `0x1032` | display_kept | med | investigation | 1 makes the next scene keep what is on the screen. Set by SYSTEM4@0x3c1, SC0000@0x7c9, SC0100@0x7c9, SC0110@0x7c9 and 15 more scripts; read by SYSTEM4@0x2f5, SC0000@0x6fd, SC0100@0x6fd, SC0110@0x6fd and 15 more scripts. |
| `0x10b0` | screen_cover | med | investigation | Whether a plain colour lies over the picture. Set by SYSTEM4@0x334, SC0000@0x73c, SC0100@0x73c, SC0110@0x73c and 43 more scripts; read by SC0000@0xb7f, SC0100@0xccd, SC0110@0xa56, SC0200@0xd40 and 41 more scripts. |
| `0x1c93` | speaker_name_style | high | investigation | What stands over the text, bit by bit: 1 the full name, 2 the rank behind it. Kept in the shared profile. Set by CONFIG@0xe81, INITCONFIG@0x20, LOADCONFIG@0xc; read by CONFIG@0xe86, INITCONFIG@0x25, SC0000@0xad54, SC0100@0x1e879 and 42 more scripts. |
| `0x1c94` | speaker_colours_on | high | investigation | 1 draws a line in the colour of the speaker's group. Kept in the shared profile. Set by CONFIG@0xe4f, INITCONFIG@0x10, LOADCONFIG@0x6; read by CONFIG@0xe54, HISTORY@0x113c, INITCONFIG@0x15, SC0000@0xacca and 43 more scripts. |
| `0x1c99` | skip_enabled | high | investigation | 1 while all text is skipped. Set by SC0000@0x9a1e, SC0100@0x1d4fc, SC0110@0x1f652, SC0200@0x18645 and 41 more scripts; read by SC0000@0x9a24, SC0100@0x1d502, SC0110@0x1f658, SC0200@0x1864b and 41 more scripts. |
| `0x1c9a` | read_skip_enabled | high | investigation | 1 while text already read is skipped. Set by BUNKI@0x1233, CALLBACK_LOAD@0x318, CALLBACK_SETTING@0x2a3, CONFIG@0x2bef and 52 more scripts; read by BUNKI@0x1236, CALLBACK_LOAD@0x31b, CALLBACK_SETTING@0x2a6, CONFIG@0x2bf2 and 52 more scripts. |
| `0x1c9d` | hide_asked | high | investigation | 1 once the player asked to hide the window. Read by SC0000@0x621, SC0100@0x621, SC0110@0x621, SC0200@0x621 and 41 more scripts. |
| `0x1c9e` | extras_running | high | investigation | 1 while the page Extra runs, and with it a scene from the gallery: the right button then asks whether to leave the scene, and nothing can be saved. Set by ROOM@0x0; read by BUNKI@0x110b, CALLBACK_LOAD@0x1f0, CALLBACK_SETTING@0x17b, CONFIG@0x2ac7 and 53 more scripts. |
| `0x1ca0` | menu_open | high | investigation | 1 while MENU is open. Set by MENU@0x33; read by CONFIG@0xf7c, HISTORY@0x123b, SAVE@0xf5b. |
| `0x1ca1` | config_open | high | investigation | 1 while CONFIG is open: CALLBACK_WINDOW then asks it to draw itself again. Set by CONFIG@0x0; read by CALLBACK_WINDOW@0x5. |
| `0x1ca2` | page_open | high | investigation | 1 while MENU, HISTORY or a choice lies over the scene. Set by BUNKI@0x31, HISTORY@0x9, MENU@0x2e, PROLOGUE@0x2e; read by CALLBACK_SETTING@0x14. |
| `0x1ca3` | redraw_asked | med | investigation | 1 once the display was lost and has to be drawn again. Set by BUNKI@0xe04, CALLBACK_SETTING@0x1b, CALLBACK_WINDOW@0xc, CONFIG@0x48e and 53 more scripts; read by BUNKI@0xdf7, CONFIG@0x481, HISTORY@0x14a, INFOCH@0x1619 and 49 more scripts. |
| `0x1cdd` | pattern_covers | med | investigation | Whether a change in tiles ends with the cover over the picture, 1, or without it, 0. Set by SC0100@0xac6, SC0110@0x1245, SC0200@0xac6, SC0300@0xa9c and 4 more scripts; read by SC0100@0x1da17, SC0110@0x200ef, SC0200@0x18b60, SC0300@0x1d830 and 4 more scripts. |
| `0x1ce0` | present_asked | high | investigation | 1 makes the page show what was drawn. Set by SC0000@0x619, SC0100@0x619, SC0110@0x619, SC0200@0x619 and 41 more scripts; read by SC0000@0x99b6, SC0100@0x1d494, SC0110@0x1f5ea, SC0200@0x185dd and 41 more scripts. |
| `0x1cf6` | picture_shift_reset_asked | low | investigation | 1 when the next page is to put the whole picture back in its place, after a shake or a shift. Set by SC0000@0x9c3b, SC0100@0x1d719, SC0110@0x1f86f, SC0200@0x18862 and 41 more scripts; read by SC0000@0x9c34, SC0100@0x1d712, SC0110@0x1f868, SC0200@0x1885b and 41 more scripts. |
| `0x1cf7` | motion_waited | med | investigation | 1 makes the page wait for its movies and motions. Set by SC0000@0x9a19, SC0100@0x1d4f7, SC0110@0x1f64d, SC0200@0x18640 and 41 more scripts; read by SC0000@0x99c2, SC0100@0x1d4a0, SC0110@0x1f5f6, SC0200@0x185e9 and 41 more scripts. |
| `0x3e97` | choice_options | med | investigation | How BUNKI shows itself: 1 the strip stays as it is, 2 in the middle, 4 the right button gives the last answer, 8 at the upper right, 0x20 at once, 0x40 it goes at once, 0x80 without its sound. 0x10000 while it runs. Set by BUNKI@0x0, SC0000@0x5b8, SC0100@0x5b8, SC0110@0x5b8 and 42 more scripts; read by BUNKI@0x0, CONFIG@0x29d2, HISTORY@0x1242, MENU@0x7 and 2 more scripts. |
| `0x3f70` | question_options | med | investigation | How SBUNKI shows itself, with the bits of choice_options. Set by MENU@0x40f, SAVE@0x78b, SBUNKI@0xdb9; read by SBUNKI@0x118. |
| `0x9118` | section_asked | med | investigation | The developers' switch: a scene then asks for the part to begin at. Set by SC0000@0x6ac, SC0100@0x6ac, SC0110@0x6ac, SC0200@0x6ac and 13 more scripts; read by INFO@0x1d, INFOCH@0xb3d, SYSTEM4@0x2b2, SC0000@0x673 and 17 more scripts. |
