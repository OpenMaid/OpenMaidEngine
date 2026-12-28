<!-- DO NOT EDIT -- generated from vm-map/globals-kozukuri.toml by tools/globals_build.py --build -->
# Global Variable Reference — kozukuri (generated)

1281 globals (523 curated, 758 auto shape-inferred). Source of truth: `vm-map/globals-kozukuri.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### unit[500]

Built by: `boot`.

EBINIT's units keyed by id: 1 to 49 people who can join, 50 to 99 their children, 101 and up the enemies, 2xx and 3xx things of a battle and the ones who stand by. What HOME needs of a unit is in unit_at_home.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | unit_names | `GS 0x357` | `string[500]` | |
| title | unit_titles | `GS 0x54b` | `string[500]` | |
| status_picture | unit_status_pictures | `0x1d511` | `int[500]` | |
| portraits | unit_portraits | `0x1d705` | `int[500][3]` | |
| sheets | unit_sheets | `0x1dce1` | `int[500][2]` | |
| voices | unit_voices | `0x1e0c9` | `int[500][7]` | |
| voice_owner | unit_voice_owners | `0x1ee75` | `int[500]` | `unit` (0 names record 0) |
| order | unit_orders | `0x1f069` | `int[500]` | |
| width | unit_widths | `0x1f25d` | `int[500]` | |
| height | unit_heights | `0x1f451` | `int[500]` | |
| offset_x | unit_offsets_x | `0x1f645` | `int[500]` | |
| offset_y | unit_offsets_y | `0x1f839` | `int[500]` | |
| radius | unit_radii | `0x1fa2d` | `int[500]` | |
| guts | unit_guts | `0x1fc21` | `int[500]` | |
| gain | unit_gains | `0x1fe15` | `int[500]` | |
| brake | unit_brakes | `0x20009` | `int[500]` | |
| speed | unit_speeds | `0x201fd` | `int[500]` | |
| weight | unit_weights | `0x203f1` | `int[500]` | |
| leader | unit_leaders | `0x205e5` | `int[500]` | |
| points | unit_points | `0x207d9` | `int[500]` | |
| affection_cost | unit_affection_costs | `0x209cd` | `int[500]` | |
| kind | unit_kinds | `0x20bc1` | `int[500]` | |
| skill | unit_skills | `0x20db5` | `int[500]` | `skill` (0 names record 0) |
| partner | unit_partners | `0x20fa9` | `int[500]` | `unit` (0 names record 0) |
| routines | unit_routines | `0x2119d` | `int[500][3]` | |
| skill_routines | unit_skill_routines | `0x21779` | `int[500][3]` | |
| title_kind | unit_title_kinds | `0x21d55` | `int[500]` | |

### unit_at_home[100]

Built by: `boot`.

What EBINIT and TRINIT hold of the people and children only, keyed by unit: the pictures of the name, the room and its training.

| field | global | address | type |
|---|---|---|---|
| window_name | unit_window_names | `0x2652` | `int[100]` |
| name_plate | unit_name_plates | `0x25ee` | `int[100]` |
| list_picture | unit_list_pictures | `0x26b6` | `int[100]` |
| home_picture | unit_home_pictures | `0x271a` | `int[100]` |
| training_picture | training_pictures | `0x25084` | `int[100]` |
| training_sound | training_sounds | `0x250e8` | `int[100]` |
| training_frame_count | training_frame_counts | `0x25408` | `int[100]` |
| training_sound_frame | training_sound_frames | `0x2546c` | `int[100]` |
| portraits | home_portraits | `0x2514c` | `int[100][3]` |
| voices | home_voices | `0x25278` | `int[100][4]` |
| texts | training_texts | `GS 0xd7f` | `string[100][9]` |
| gain_limit | unit_gain_limits | `0x254d0` | `int[100]` |
| brake_limit | unit_brake_limits | `0x25534` | `int[100]` |
| speed_limit | unit_speed_limits | `0x25598` | `int[100]` |
| weight_limit | unit_weight_limits | `0x255fc` | `int[100]` |
| gain_prices | unit_gain_prices | `0x25660` | `int[100][10]` |
| brake_prices | unit_brake_prices | `0x25a48` | `int[100][10]` |
| speed_prices | unit_speed_prices | `0x25e30` | `int[100][10]` |
| weight_prices | unit_weight_prices | `0x26218` | `int[100][10]` |
| order | home_orders | `0x26600` | `int[100]` |
| x | home_x | `0x26664` | `int[100]` |
| y | home_y | `0x266c8` | `int[100]` |
| button_x | home_button_x | `0x2672c` | `int[100]` |
| button_y | home_button_y | `0x26790` | `int[100]` |
| button_width | home_button_widths | `0x267f4` | `int[100]` |
| button_height | home_button_heights | `0x26858` | `int[100]` |
| flags | home_flags | `0x268bc` | `int[100][8]` |

### skill[500]

Built by: `boot`.

SKINIT's skills keyed by id: 1 to 20 those of the people, 51 to 66 the children's, which work by themselves while the gauge is full.

| field | global | address | type | refers to |
|---|---|---|---|---|
| texts | skill_texts | `GS 0x7a3` | `string[500][3]` | |
| scripts | skill_scripts | `0x2258b` | `int[500][2]` | |
| pictures | skill_pictures | `0x22973` | `int[500][2]` | |
| voice | skill_voices | `0x22d5b` | `int[500]` | |
| area | skill_areas | `0x22f4f` | `int[500]` | |
| animation | skill_animations | `0x23143` | `int[500]` | `animation` (0 names record 0) |

### item[100]

Built by: `boot`.

ITINIT's items keyed by id, 1 to 48.

| field | global | address | type |
|---|---|---|---|
| name | item_names | `GS 0x73f` | `string[100]` |
| target | item_targets | `0x21f4a` | `int[100]` |
| seconds | item_seconds | `0x21fae` | `int[100]` |
| guts | item_guts | `0x22012` | `int[100]` |
| gain | item_gain | `0x22076` | `int[100]` |
| brake | item_brake | `0x220da` | `int[100]` |
| speed | item_speed | `0x2213e` | `int[100]` |
| weight | item_weight | `0x221a2` | `int[100]` |
| money | item_money | `0x22206` | `int[100]` |
| sheet_x | item_sheet_x | `0x2226a` | `int[100]` |
| sheet_y | item_sheet_y | `0x222ce` | `int[100]` |
| width | item_widths | `0x22332` | `int[100]` |
| height | item_heights | `0x22396` | `int[100]` |
| offset_x | item_offsets_x | `0x223fa` | `int[100]` |
| offset_y | item_offsets_y | `0x2245e` | `int[100]` |
| radius | item_radii | `0x224c2` | `int[100]` |
| label | item_labels | `0x22526` | `int[100]` |

### place[100]

Built by: `boot`.

AMINIT's places of the town map keyed by id, 1 to 22, and 50, the battle that starts at home.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | place_names | `GS 0x1c7` | `string[100]` | |
| picture | place_pictures | `0xc059` | `int[100]` | |
| unit | place_units | `0xc0bd` | `int[100]` | `unit` (0 names record 0) |
| x | place_x | `0xc121` | `int[100]` | |
| y | place_y | `0xc185` | `int[100]` | |
| stars | place_stars | `0xc1e9` | `int[100]` | |
| section | place_sections | `0xc24d` | `int[100]` | |
| fighter | place_fighters | `0xc2b1` | `int[100]` | `unit` (0 names record 0) |
| fighter_sheets | place_fighter_sheets | `0xc315` | `int[100][2]` | |
| won_flag | place_won_flags | `0xc3dd` | `int[100]` | |
| open_flags | place_open_flags | `0xc441` | `int[100][5]` | |
| closed_flags | place_closed_flags | `0xc635` | `int[100][4]` | |
| shown_flags | place_shown_flags | `0xc7c5` | `int[100][5]` | |
| hidden_flags | place_hidden_flags | `0xc9b9` | `int[100][4]` | |
| chance | place_chances | `0xcb49` | `int[100]` | |
| percent | place_percents | `0xcbad` | `int[100]` | |
| wins | place_wins | `0xcc11` | `int[100]` | |
| money | place_money | `0xcc75` | `int[100]` | |
| children | place_children | `0xccd9` | `int[100]` | |

### battle[300]

Built by: `boot`.

MPINIT's battles keyed by place x 5 + 1 to 5 (battle_map). The field itself is in the script the row names.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | map_names | `GS 0x22b` | `string[300]` | |
| script | map_scripts | `0xcd3d` | `int[300]` | |
| picture | map_pictures | `0xce69` | `int[300]` | |
| ready_picture | map_ready_pictures | `0xcf95` | `int[300]` | |
| rule_picture | map_rule_pictures | `0xd0c1` | `int[300]` | |
| leader | map_leaders | `0xd1ed` | `int[300]` | `unit` (0 names record 0) |
| versus_unit | map_versus_units | `0xd319` | `int[300]` | `unit` (0 names record 0) |
| bgm | map_bgm | `0xd445` | `int[300]` | |
| seconds | map_seconds | `0xd571` | `int[300]` | |
| enemy_set | map_enemy_sets | `0xd69d` | `int[300]` | `enemy_set` (0 names record 0) |
| item_set | map_item_sets | `0xd7c9` | `int[300]` | `item_set` (0 names record 0) |
| item_seconds | map_item_seconds | `0xd8f5` | `int[300]` | |
| win_rules | map_win_rules | `0xda21` | `int[300][3]` | |
| loss_rules | map_loss_rules | `0xdda5` | `int[300][3]` | |
| reward | map_rewards | `0xe129` | `int[300]` | |
| section | map_sections | `0xe255` | `int[300]` | |
| opening | map_openings | `0xe381` | `int[300]` | |

### enemy_set[300]

Built by: `boot`.

ESINIT's enemies of a battle keyed by map_enemy_sets.

| field | global | address | type | refers to |
|---|---|---|---|---|
| counts | enemy_set_counts | `0x137a5` | `int[300][3]` | |
| units | enemy_set_units | `0x13b29` | `int[300][20]` | `unit` (0 names record 0) |

### item_set[300]

Built by: `boot`.

ISINIT's items of a battle keyed by map_item_sets.

| field | global | address | type | refers to |
|---|---|---|---|---|
| items | item_set_items | `0x15299` | `int[300][20]` | `item` (0 names record 0) |
| weights | item_set_weights | `0x16a09` | `int[300][20]` | |
| empty_chance | item_set_empty_chances | `0x18179` | `int[300]` | |

### ground[100]

Built by: `boot`.

LAINIT's kinds of ground keyed by id. BTL knows some by their id: 1 a hole, 55 a goal, 56 and 57 the marks of a lap, 58 the goal of a ball.

| field | global | address | type |
|---|---|---|---|
| wall | ground_walls | `0x182a5` | `int[100]` |
| bounce | ground_bounces | `0x18309` | `int[100]` |
| gain | ground_gain | `0x1836d` | `int[100]` |
| brake | ground_brake | `0x183d1` | `int[100]` |
| speed | ground_speed | `0x18435` | `int[100]` |
| weight | ground_weight | `0x18499` | `int[100]` |
| push_x | ground_push_x | `0x184fd` | `int[100]` |
| push_y | ground_push_y | `0x18561` | `int[100]` |
| drives | ground_drives | `0x185c5` | `int[100]` |

### object[100]

Built by: `boot`.

OBINIT's objects of a field keyed by id.

| field | global | address | type |
|---|---|---|---|
| sheet_x | object_sheet_x | `0x1868d` | `int[100]` |
| sheet_y | object_sheet_y | `0x186f1` | `int[100]` |
| width | object_widths | `0x18755` | `int[100]` |
| height | object_heights | `0x187b9` | `int[100]` |
| offset_x | object_offsets_x | `0x1881d` | `int[100]` |
| offset_y | object_offsets_y | `0x18881` | `int[100]` |
| radius | object_radii | `0x188e5` | `int[100]` |
| weight | object_weights | `0x18949` | `int[100]` |
| hits | object_hits | `0x189ad` | `int[100]` |

### section[2000]

Built by: `boot`.

SCINIT's sections of the story keyed by number. Flag s of story_flags says that section s was shown.

| field | global | address | type | refers to |
|---|---|---|---|---|
| script | section_scripts | `0x26bdd` | `int[2000]` | |
| kind | section_kinds | `0x273ad` | `int[2000]` | |
| flags_needed | section_flags_needed | `0x27b7d` | `int[2000][8]` | |
| flags_excluded | section_flags_excluded | `0x2b9fd` | `int[2000][4]` | |
| chance | section_chances | `0x2d93d` | `int[2000]` | |
| places_won | section_places_won | `0x2e10d` | `int[2000]` | |
| money | section_money | `0x2e8dd` | `int[2000]` | |
| children | section_children | `0x2f0ad` | `int[2000]` | |
| units_needed | section_units_needed | `0x2f87d` | `int[2000][100]` | |
| unit | section_units | `0x605bd` | `int[2000]` | `unit` (0 names record 0) |
| affection | section_affections | `0x60d8d` | `int[2000]` | |
| fights | section_fights | `0x6155d` | `int[2000]` | |
| place | section_places | `0x61d2d` | `int[2000]` | `place` (0 names record 0) |

### portrait[1000]

Built by: `boot`.

CAINIT's portraits that blink and speak, keyed by number.

| field | global | address | type |
|---|---|---|---|
| pictures | portrait_pictures | `0x2795` | `int[1000][2]` |
| unit | portrait_units | `0x2f65` | `int[1000]` |
| eye_x | portrait_eye_x | `0x334d` | `int[1000]` |
| eye_y | portrait_eye_y | `0x3735` | `int[1000]` |
| eye_width | portrait_eye_widths | `0x3b1d` | `int[1000]` |
| eye_height | portrait_eye_heights | `0x3f05` | `int[1000]` |
| eye_frame_count | portrait_eye_frame_counts | `0x42ed` | `int[1000]` |
| eye_frames | portrait_eye_frames | `0x46d5` | `int[1000][10]` |
| mouth_x | portrait_mouth_x | `0x6de5` | `int[1000]` |
| mouth_y | portrait_mouth_y | `0x71cd` | `int[1000]` |
| mouth_width | portrait_mouth_widths | `0x75b5` | `int[1000]` |
| mouth_height | portrait_mouth_heights | `0x799d` | `int[1000]` |
| mouth_frame_count | portrait_mouth_frame_counts | `0x7d85` | `int[1000]` |
| mouth_frames | portrait_mouth_frames | `0x816d` | `int[1000][10]` |

### balloon[50]

Built by: `boot`.

EMINIT's speech balloons keyed by kind.

| field | global | address | type |
|---|---|---|---|
| picture | balloon_kind_pictures | `0xa87d` | `int[50]` |
| sound | balloon_kind_sounds | `0xa8af` | `int[50]` |
| anchor | balloon_kind_anchors | `0xa8e1` | `int[50]` |
| frames | balloon_kind_frames | `0xa913` | `int[50]` |

### gallery_picture[1000]

Built by: `boot`.

CGINIT's pictures of the gallery keyed by entry.

| field | global | address | type |
|---|---|---|---|
| pictures | gallery_pictures | `0xa945` | `int[1000][2]` |
| tab | gallery_tabs | `0xb115` | `int[1000]` |
| page | gallery_pages | `0xb4fd` | `int[1000]` |
| position | gallery_positions | `0xb8e5` | `int[1000]` |

### voice[100]

Built by: `boot`.

VAINIT's entries of CONFIG's page of voices keyed by unit.

| field | global | address | type |
|---|---|---|---|
| sample | voice_samples | `0xbe72` | `int[100]` |
| actor | voice_actors | `0xbed6` | `int[100]` |
| position | voice_positions | `0xbf3a` | `int[100]` |

### animation[100]

Built by: `boot`.

BTANINIT2's animations keyed by number: up to five clips, each with the frame it begins at and how far it is moved.

| field | global | address | type | refers to |
|---|---|---|---|---|
| clips | animation_clips | `0x628e7` | `int[100][5]` | `clip` (0 names record 0) |
| starts | animation_starts | `0x62adb` | `int[100][5]` | |
| x | animation_x | `0x624ff` | `int[100][5]` | |
| y | animation_y | `0x626f3` | `int[100][5]` | |
| shake_start | animation_shake_starts | `0x62ccf` | `int[100]` | |
| shake_length | animation_shake_lengths | `0x62d33` | `int[100]` | |

### clip[500]

Built by: `boot`.

BTANINIT's clips keyed by number.

| field | global | address | type |
|---|---|---|---|
| picture | clip_pictures | `0x62d97` | `int[500]` |
| kind | clip_kinds | `0x62f8b` | `int[500]` |
| columns | clip_columns | `0x6317f` | `int[500]` |
| rows | clip_rows | `0x63373` | `int[500]` |
| length | clip_lengths | `0x63567` | `int[500]` |
| frames | clip_frames | `0x6375b` | `int[500][100]` |
| opacities | clip_opacities | `0x6faab` | `int[500][100]` |
| sounds | clip_sounds | `0x7bdfb` | `int[500][2]` |
| sound_frames | clip_sound_frames | `0x7c1e3` | `int[500][2]` |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x236d` | choice_result | high | investigation | What BUNKI gives back: choice_values of the answer. Set by BUNKI@0xd3, CONTINUE@0x15b, GAMESTART@0xace, STAFFSELECT@0x0; read by BTL@0x8c18, BUNKI@0xab2, CONTINUE@0x397, GAMECLEAR@0x37d and 67 more scripts. |
| `0x2518` | question_result | high | investigation | The button of SBUNKI that was used. Set by SBUNKI@0x85; read by SAVE@0x943, SBUNKI@0xa37, HOSOKU@0x59c. |
| `0x2793` | scene_allowed | high | investigation | CHECKSCCOND's answer: 1 when every condition of scene_candidate is met. Set by CHECKSCCOND@0x0; read by ALLMAP@0x148, HOME@0x1ba0. |
| `0x2794` | menu_answer | med | investigation | The button of MENU that was used. Set by MENU@0x0; read by ALLMAP@0xc5e, HOME@0x18f4, SETORDER@0xfc0. |
| `0xbfc6` | battle_result | high | investigation | The result. Set by BTL@0x353d; read by BTL@0x8b86, JUDGE@0x13. Values: 0 Won, 1 Lost. |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x6a9` | autosave_next | high | investigation | The automatic save to write next, 0 to 9. Kept in the shared profile. Set by ALLMAP@0xc88, SAVE@0x52; read by ALLMAP@0xc8b, SAVE@0x72. |
| `0x6b3` | inset_x | med | investigation | The middle of each picture. Set by SC0000@0x11ace, SC0020@0x9de8, SC0040@0x1ce8a, SC0050@0x16b5f and 31 more scripts; read by CALLBACK_LOAD@0x2e2, CALLBACK_SETTING@0x140, CALLBACK_WINDOW@0x151, ECA@0x1f6 and 116 more scripts. |
| `0x6b6` | inset_widths | high | investigation | Their widths. Read by CALLBACK_LOAD@0x2d4, CALLBACK_SETTING@0x132, CALLBACK_WINDOW@0x143, ECA@0x1e8 and 116 more scripts. |
| `0x6b9` | inset_heights | high | investigation | Their heights. Read by CALLBACK_LOAD@0x2db, CALLBACK_SETTING@0x139, CALLBACK_WINDOW@0x14a, ECA@0x1ef and 116 more scripts. |
| `0x6bc` | event_picture_x | high | investigation | The event picture's first column shown. A slide moves it. Set by SLIDEEC@0x91, SC0000@0x208c3, SC0030@0x16a81, SC0040@0x25dff and 26 more scripts; read by CALLBACK_LOAD@0x330, CALLBACK_SETTING@0x18e, CALLBACK_WINDOW@0x19f, ECA@0x244 and 116 more scripts. |
| `0x6bd` | event_picture_y | high | investigation | Its first row shown. Set by SLIDEEC@0xb4, SC0000@0x208c8, SC0030@0x16a86, SC0040@0x25e04 and 26 more scripts; read by CALLBACK_LOAD@0x330, CALLBACK_SETTING@0x18e, CALLBACK_WINDOW@0x19f, ECA@0x244 and 116 more scripts. |
| `0x6be` | event_picture_width | high | investigation | Its width. Read by CALLBACK_LOAD@0x330, CALLBACK_SETTING@0x18e, CALLBACK_WINDOW@0x19f, ECA@0x244 and 116 more scripts. |
| `0x6bf` | event_picture_height | high | investigation | Its height. Read by CALLBACK_LOAD@0x330, CALLBACK_SETTING@0x18e, CALLBACK_WINDOW@0x19f, ECA@0x244 and 116 more scripts. |
| `0x6c0` | portrait_x | high | investigation | The middle of each portrait. Set by GAMECLEAR@0x7b, SLIDECA@0x0, SYSTEM3@0x2ca, HOSOKU@0x1c8 and 104 more scripts; read by CALLBACK_LOAD@0x37c, CALLBACK_SETTING@0x1da, CALLBACK_WINDOW@0x1eb, ECA@0x290 and 125 more scripts. |
| `0x6c4` | portrait_y | high | investigation | The lower edge of each portrait. Set by GAMECLEAR@0x80, SLIDECA@0x7, SYSTEM3@0x2cf, HOSOKU@0x1cd and 104 more scripts; read by CALLBACK_LOAD@0x38a, CALLBACK_SETTING@0x1e8, CALLBACK_WINDOW@0x1f9, ECA@0x29e and 125 more scripts. |
| `0x6c8` | portrait_widths | high | investigation | Their widths. Read by CALLBACK_LOAD@0x36e, CALLBACK_SETTING@0x1cc, CALLBACK_WINDOW@0x1dd, ECA@0x22 and 125 more scripts. |
| `0x6cc` | portrait_heights | high | investigation | Their heights. Read by CALLBACK_LOAD@0x391, CALLBACK_SETTING@0x1ef, CALLBACK_WINDOW@0x200, ECA@0x29 and 125 more scripts. |
| `0x6d0` | shown_eye_widths | high | investigation | The width of its eyes, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x98; read by FANIME@0x2a8. |
| `0x6d4` | shown_eye_heights | high | investigation | The height of its eyes, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0xab; read by FANIME@0x2b6. |
| `0x6d8` | shown_eye_x | high | investigation | The left edge of the portrait's eyes, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x72; read by FANIME@0x29a. |
| `0x6dc` | shown_eye_y | high | investigation | The upper edge of its eyes, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x85; read by FANIME@0x28c. |
| `0x6e0` | shown_mouth_widths | high | investigation | The width of its mouth, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x11e; read by FANIME@0x35c. |
| `0x6e4` | shown_mouth_heights | high | investigation | The height of its mouth, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x131; read by FANIME@0x36a. |
| `0x6e8` | shown_mouth_x | high | investigation | The left edge of the portrait's mouth, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0xf8; read by FANIME@0x34e. |
| `0x6ec` | shown_mouth_y | high | investigation | The upper edge of its mouth, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x10b; read by FANIME@0x340. |
| `0x6f0` | shown_eye_frame_counts | high | investigation | How many frames its eyes have, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0xbe; read by FANIME@0x235. |
| `0x6f4` | blink_frames | high | investigation | The frame the eyes are at. Set by FANIME@0x243, SETCA@0x17e; read by FANIME@0x26e. |
| `0x6f8` | blink_waits | high | investigation | Frames until the portrait blinks again. Set by FANIME@0x227, SC0000@0xa37c, SC0010@0x9d87, SC0030@0x9dc8 and 61 more scripts; read by FANIME@0x206. |
| `0x6fc` | shown_mouth_frame_counts | high | investigation | How many frames its mouth has, which SETCA takes from CAINIT's table for the picture shown. Set by SETCA@0x144; read by FANIME@0x3ac. |
| `0x700` | mouth_frames | high | investigation | The frame the mouth is at. Set by FANIME@0x3bb, SETCA@0x18a; read by FANIME@0x339. |
| `0x758` | balloon_frames | high | investigation | The frame the balloon is at. Set by GAMECLEAR@0x2de, FANIME@0x785, HOSOKU00@0x986c, SC0000@0x9eee and 105 more scripts; read by FANIME@0x748. |
| `0x760` | balloon_frame_counts | high | investigation | How many frames it has. Set by SETEM@0x45; read by FANIME@0x72e. |
| `0x768` | portrait_frame | med | investigation | The frames FANIME has counted on this page. Set by FANIME@0x949, GAMECLEAR@0x2c8, HOSOKU00@0x9856, SC0000@0x9ed8 and 105 more scripts; read by FANIME@0x917. |
| `0x76a` | portrait_interval | med | investigation | Milliseconds between two frames of a portrait: 80. Set by SYSTEM3@0x435, HOSOKU@0x333, SC0000@0x9a72, SC0010@0x9a72 and 62 more scripts; read by CALLBACK_LOAD@0x169, CALLBACK_WINDOW@0x7fe, GAMECLEAR@0x21b, MENUMOVE2@0xfa4 and 112 more scripts. |
| `0x77d` | window_opacity | med | investigation | How solid the window is, from CONFIG's setting. Set by CALLBACK_LOAD@0x57a, CALLBACK_SETTING@0x3d8, CALLBACK_WINDOW@0x3e9, ECA@0x48e and 117 more scripts; read by CALLBACK_LOAD@0x57d, CALLBACK_SETTING@0x3db, CALLBACK_WINDOW@0x3ec, ECA@0x491 and 117 more scripts. |
| `0x781` | cursor_x | med | investigation | The cursor while it is moved so. Set by SYSTEM3@0x1eb, HOSOKU@0xe9, SC0000@0x9828, SC0010@0x9828 and 62 more scripts; read by HOSOKU00@0x1180, SC0000@0x1180, SC0010@0x1180, SC0020@0x1180 and 104 more scripts. |
| `0x782` | cursor_y | med | investigation | The same downwards. Set by SYSTEM3@0x1f0, HOSOKU@0xee, SC0000@0x982d, SC0010@0x982d and 62 more scripts; read by HOSOKU00@0x1180, SC0000@0x1180, SC0010@0x1180, SC0020@0x1180 and 104 more scripts. |
| `0x103a` | inset_shifts_x | med | investigation | How far a picture is moved while it is shaken or slid. Set by GAMECLEAR@0x24, SYSTEM3@0x273, SLIDECS@0xab, HOSOKU@0x171 and 98 more scripts; read by CALLBACK_LOAD@0x2e9, CALLBACK_SETTING@0x147, CALLBACK_WINDOW@0x158, ECA@0x1fd and 116 more scripts. |
| `0x103d` | inset_shifts_y | med | investigation | The same downwards. Set by GAMECLEAR@0x29, SYSTEM3@0x278, SLIDECS@0xb7, HOSOKU@0x176 and 98 more scripts; read by CALLBACK_LOAD@0x305, CALLBACK_SETTING@0x163, CALLBACK_WINDOW@0x174, ECA@0x219 and 116 more scripts. |
| `0x1040` | event_slide_x | high | investigation | Where SLIDEEC moves event_picture_x to. Set by SC0000@0x208cd, SC0030@0x16a8b, SC0040@0x25e09, SC0050@0x14c5d and 25 more scripts; read by SLIDEEC@0x75. |
| `0x1041` | event_slide_y | high | investigation | Where SLIDEEC moves event_picture_y to. Set by SC0000@0x208d2, SC0030@0x16a90, SC0040@0x25e0e, SC0050@0x14c62 and 25 more scripts; read by SLIDEEC@0x98. |
| `0x1042` | portrait_slide_x | high | investigation | Where SLIDECA moves portrait_x to. Set by GAMECLEAR@0x85, SYSTEM3@0x2d4, HOSOKU@0x1d2, SC0000@0x9911 and 103 more scripts; read by SLIDECA@0x9b. |
| `0x1046` | portrait_slide_y | high | investigation | Where SLIDECA moves portrait_y to. Set by GAMECLEAR@0x8a, SYSTEM3@0x2d9, HOSOKU@0x1d7, SC0000@0x9916 and 103 more scripts; read by SLIDECA@0xd3. |
| `0x104a` | portrait_shifts_x | high | investigation | How far an effect has moved the portrait (ECA). Set by SC0000@0x56c3c, SC0010@0xb749, SC0030@0x1bbec, SC0040@0x2b0cf and 27 more scripts; read by CALLBACK_LOAD@0x3c2, CALLBACK_SETTING@0x220, CALLBACK_WINDOW@0x231, ECA@0x2d6 and 116 more scripts. |
| `0x104e` | portrait_shifts_y | high | investigation | The same downwards. Set by SC0000@0x56c48, SC0010@0xb755, SC0030@0x1bbf8, SC0040@0x2b0db and 27 more scripts; read by CALLBACK_LOAD@0x3c9, CALLBACK_SETTING@0x227, CALLBACK_WINDOW@0x238, ECA@0x2dd and 116 more scripts. |
| `0x1052` | portrait_opacities | high | investigation | 0 draws the portrait as it is, another number blends it with that strength of 255. Set by GAMECLEAR@0x8f, SLIDECA@0xe, SYSTEM3@0x2de, HOSOKU@0x1dc and 103 more scripts; read by CALLBACK_LOAD@0x39f, CALLBACK_SETTING@0x1fd, CALLBACK_WINDOW@0x20e, ECA@0x2b3 and 117 more scripts. |
| `0x1056` | portrait_slide_opacities | high | investigation | Where SLIDECA brings portrait_opacities to. Set by GAMECLEAR@0x94, SYSTEM3@0x2e3, HOSOKU@0x1e1, SC0000@0x9920 and 102 more scripts; read by SLIDECA@0x10b. |
| `0x105a` | portrait_scales_x | high | investigation | Per cent added to its width, 0 for its own size. Set by GAMECLEAR@0x99, SLIDECA@0x15, SYSTEM3@0x2e8, HOSOKU@0x1e6 and 103 more scripts; read by CALLBACK_LOAD@0x40f, CALLBACK_SETTING@0x26d, CALLBACK_WINDOW@0x27e, ECA@0x323 and 117 more scripts. |
| `0x105e` | portrait_scales_y | high | investigation | Per cent added to its height. Set by GAMECLEAR@0x9e, SLIDECA@0x1c, SYSTEM3@0x2ed, HOSOKU@0x1eb and 103 more scripts; read by CALLBACK_LOAD@0x416, CALLBACK_SETTING@0x274, CALLBACK_WINDOW@0x285, ECA@0x32a and 117 more scripts. |
| `0x1062` | portrait_slide_scales_x | high | investigation | Where SLIDECA brings portrait_scales_x to. Set by GAMECLEAR@0xa3, SYSTEM3@0x2f2, HOSOKU@0x1f0, SC0000@0x992f and 102 more scripts; read by SLIDECA@0x143. |
| `0x1066` | portrait_slide_scales_y | high | investigation | Where SLIDECA brings portrait_scales_y to. Set by GAMECLEAR@0xa8, SYSTEM3@0x2f7, HOSOKU@0x1f5, SC0000@0x9934 and 102 more scripts; read by SLIDECA@0x17b. |
| `0x1076` | bgm_volume | med | investigation | The volume of the music a scene has faded to, in per cent, 0 for the full one. Set by ALLMAP@0x20b2, CALLBACK_LOAD@0x1bd, CONTINUE@0x74, HOME@0x3c05 and 35 more scripts; read by CALLBACK_LOAD@0x17b. |
| `0x1077` | bgm_duck | med | investigation | How far a voice lowers the music, where a scene has set it. Set by ALLMAP@0x20a2, CALLBACK_LOAD@0x1ad, CONTINUE@0x64, HOME@0x3bf5 and 66 more scripts; read by CALLBACK_LOAD@0x171. |
| `0x1089` | battle_speed | high | investigation | How fast a battle's units and clock go: 40, 50, 60, 75 or 90, and 60 at first. Kept in the shared profile. Set by CONFIG@0x1292, INITCONFIG@0x42, LOADCONFIG@0x15; read by BTL@0x284, CONFIG@0x1284, INITCONFIG@0x47. |
| `0x10f3` | places_won_percent | high | investigation | How many places of a hundred are won. SAVE shows it at a slot. Set by ALLMAP@0x182; read by ALLMAP@0xd50, SAVE@0xd41. |
| `0x10f4` | places_won | high | investigation | The places won, which open further places and scenes. Set by ALLMAP@0xdd; read by ALLMAP@0x173, CHECKSCCOND@0x11e, SAVE@0xd57. |
| `0x10f5` | places_total | high | investigation | The places there are. Set by ALLMAP@0x17d; read by ALLMAP@0x289, SAVE@0xd6d. |
| `0x10f8` | money | high | investigation | 番長ポイント, the points battles give and HOME spends: 0 to 999. Set by GAMESTART@0x562, HOME@0x143, RESULT@0x620 and 1 more script; read by ALLMAP@0xd0e, CHECKSCCOND@0x141, GAMECLEAR@0x38b, HOME@0x1668 and 3 more scripts. |
| `0x10f9` | allies | high | investigation | How many people have joined (SETCHSTATE counts them). Set by SETCHSTATE@0x60; read by ALLMAP@0xd24, SAVE@0xd15, SETCHSTATE@0xa3. |
| `0x10fa` | children | high | investigation | How many children are there (SETCHSTATE counts them). Set by SETCHSTATE@0x65; read by ALLMAP@0xd3a, CHECKSCCOND@0x164, RESULT@0x14, SAVE@0xd2b and 2 more scripts. |
| `0x1482` | battle_frame_rate | high | investigation | The frames a second a battle works out: 60 or 30. Kept in the shared profile. Set by CONFIG@0x13ec, INITCONFIG@0x5a, LOADCONFIG@0x1e; read by BTL@0x27d, CONFIG@0x13f1, INITCONFIG@0x5f. |
| `0x148d` | party_current | high | investigation | The place in party_order of the pair that is fighting. Set by BTL@0x1e2, SETORDER@0x2eb2; read by BTL@0x22a, RESULT@0x3be, VERSUS@0x3. |
| `0x148e` | party_size | high | investigation | How many pairs were taken. Set by BTL@0x1e7, SETORDER@0x2eb7; read by BTL@0x5e41, RESULT@0x31, SETORDER@0x2ee7. |
| `0x235c` | window_bar_position | high | investigation | How far the bar is open. Set by CALLBACK_LOAD@0x12b, MENUMOVE2@0x7d6, SYSTEM3@0x1dc, HOSOKU@0xda and 64 more scripts; read by CALLBACK_LOAD@0x5f7, CALLBACK_SETTING@0x455, CALLBACK_WINDOW@0x466, ECA@0x50b and 116 more scripts. |
| `0x2369` | event_scroll | med | investigation | How far HIDEWIN has scrolled it. Set by HIDEWIN@0x34d; read by HIDEWIN@0x33f. |
| `0x236c` | choice_count | high | investigation | How many answers BUNKI shows. Set by BUNKI@0xb24, GAMECLEAR@0x34f, SETORDER@0xd10, TITLE@0x579 and 7 more scripts; read by BUNKI@0xda, GAMECLEAR@0x332, SETORDER@0xcf3, TITLE@0x55c and 7 more scripts. |
| `0x2382` | choice_line_count | med | investigation | How many lines of text stand above the answers. Set by BUNKI@0xb29, TITLE@0x555; read by BUNKI@0x573, TITLE@0x531. |
| `0x2517` | question_count | high | investigation | How many buttons SBUNKI shows. Set by SAVE@0x921, SBUNKI@0xaa9, HOSOKU@0x572; read by SAVE@0x910, SBUNKI@0x8c, HOSOKU@0x553. |
| `0x2523` | question_line_count | med | investigation | How many lines of text SBUNKI shows. Set by SBUNKI@0xaae; read by SBUNKI@0x525. |
| `0x278c` | window_scratch | low | investigation | Cells a scene works out where the window's parts go in. Set by CALLBACK_LOAD@0x296, CALLBACK_SETTING@0xf4, CALLBACK_WINDOW@0x105, ECA@0x1aa and 116 more scripts; read by CALLBACK_LOAD@0x29e, CALLBACK_SETTING@0xfc, CALLBACK_WINDOW@0x10d, ECA@0x1b2 and 116 more scripts. |
| `0x2791` | effect_step | med | investigation | Milliseconds of one step of a portrait's effect. Set by SC0000@0x10a20, SC0040@0x21c36, SC0050@0xad5c, SC0060@0x1890b and 11 more scripts; read by ECA01@0x3c, ECA02@0x3c, ECA03@0x3c, ECA04@0x3c and 4 more scripts. |
| `0xbfbc` | call_arguments | high | investigation | What a scene passes to SLIDE, SLIDECA, SLIDECS, ECA, SHOWBN and SETCHSTATE. Set by SC0000@0x9ca4, SC0010@0x9d34, SC0030@0x9d75, SC0040@0x9d75 and 44 more scripts; read by ECA@0xcd, SETCHSTATE@0x0, SHOWBN@0x0, SLIDE@0x1b and 34 more scripts. |
| `0xbfc4` | camera_x | high | investigation | The field's column at the left edge of the screen. Set by BTL@0xac2; read by ANIME@0x50, BTL@0xe7e, SK002@0x4c, SK003@0x4c and 31 more scripts. |
| `0xbfc5` | camera_y | high | investigation | Its row at the upper edge. Set by BTL@0xac9; read by ANIME@0x5e, BTL@0xe8c, SK002@0x83, SK003@0x83 and 31 more scripts. |
| `0xbfc7` | battle_points | high | investigation | 番長ポイント earned in the battle so far. Set by BTL@0x5b7; read by BTL@0x4619, RESULT@0x3. |
| `0xbfc8` | battle_time | high | investigation | Milliseconds left. Set by BTL@0x5bc; read by BTL@0x261c, RESULT@0x1b. |
| `0xbfc9` | battle_time_added | low | investigation | Milliseconds to add. Nothing sets it. Read by BTL@0x351c. |
| `0xbfca` | walk_frame | med | investigation | The frame the figures' walk is at. Set by BTL@0x6b4a; read by ANIME@0x28, BTL@0x7342. |
| `0xc02f` | skill_target_count | high | investigation | How many they are. -1 leaves the animation without a skill. Set by SK101@0x94, SK102@0x94, SK103@0x94, SK104@0x94 and 20 more scripts; read by ANIME@0x87, BTL@0x26d8, SK001@0x60, SK002@0x0 and 36 more scripts. |
| `0xe4b3` | ground_count | high | investigation | How many grounds it has. Set by FL001@0xa5, FL002@0x181, FL006@0x159, FL007@0xe1 and 58 more scripts; read by BTL@0x30b. |
| `0xe4b4` | item_place_count | high | investigation | How many places for items. Set by FL001@0xf0, FL002@0x2ee, FL006@0x21c, FL007@0x14a and 58 more scripts; read by BTL@0x9c8. |
| `0xe4b5` | object_count | high | investigation | How many objects. Set by MP001@0x41, MP002@0x91, MP006@0xcd, MP007@0x20d and 58 more scripts; read by BTL@0x885. |
| `0xe4b6` | unit_count | high | investigation | How many units, the player's among them. Set by BTL@0x6fb, MP001@0xa0, MP002@0xe1, MP006@0x13b and 59 more scripts; read by BTL@0x711, SK058@0xa4, SK061@0xf, SK106@0x14. |
| `0xe4b7` | waypoint_count | high | investigation | How many points a routine walks to. Set by FL001@0x127, FL002@0x34d, FL006@0x271, FL007@0x177 and 58 more scripts; read by BTL@0x1cd1. |
| `0x13620` | battle_item_empty_chance | high | investigation | item_set_empty_chances of the battle. Set by BTL@0x528; read by BTL@0x9c1. |
| `0x137a0` | goal_x | high | investigation | The point win rule 5 measures from and routines head for. Set by BTL@0x2b4, MP022@0x5a, MP026@0x226, MP032@0xf5 and 15 more scripts; read by BTL@0xaa6. |
| `0x137a1` | goal_y | high | investigation | The same downwards. Set by BTL@0x2bb, MP022@0x5f, MP026@0x22b, MP032@0xfa and 15 more scripts; read by BTL@0xaad. |
| `0x137a2` | second_goal_x | high | investigation | A point a routine heads for instead, where a field sets it. -1 for none. Set by BTL@0x2a6, MP052@0x1db, MP061@0x2b2; read by BTL@0x1f38. |
| `0x137a3` | second_goal_y | low | investigation | The same downwards. Set by BTL@0x2ad, MP052@0x1e0, MP061@0x2b7; read by BTL@0x1f3f. |
| `0x137a4` | laps_asked | high | investigation | The laps win rule 3 and loss rule 3 ask for. Set by BTL@0x2c2, MP023@0xaa, MP051@0x78, $2$MP098@0x2f3; read by BTL@0x471b. |
| `0x23337` | fighter_count | high | investigation | The places in use: the units, and after them the objects. Set by BTL@0x997; read by BTL@0x9ad, SK052@0xf, SK055@0xf, SK060@0xf and 19 more scripts. |
| `0x624fe` | animation_frame | high | investigation | The frame it is at. Set by ANIME@0x59c; read by ANIME@0x947. |
| `0x7c6f9` | speed_scale | med | investigation | The speeds of the field are counted in tenths: 10. Set by BTL@0x18; read by BTL@0x3a66, SK006@0xf9, SK007@0xe5. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3` | slot_difficulties | high | investigation | difficulty. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xcf1, SAVE@0xce2; read by ALLMAP@0xcfd, SAVE@0xcee. |
| `0x67` | slot_money | high | investigation | money. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd07, SAVE@0xcf8; read by ALLMAP@0xd13, SAVE@0xd04. |
| `0xcb` | slot_allies | high | investigation | allies. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd1d, SAVE@0xd0e; read by ALLMAP@0xd29, SAVE@0xd1a. |
| `0x12f` | slot_children | high | investigation | children. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd33, SAVE@0xd24; read by ALLMAP@0xd3f, SAVE@0xd30. |
| `0x193` | slot_places_won_percent | high | investigation | places_won_percent. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd49, SAVE@0xd3a; read by ALLMAP@0xd55, SAVE@0xd46. |
| `0x1f7` | slot_places_won | high | investigation | places_won. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd5f, SAVE@0xd50; read by ALLMAP@0xd6b, SAVE@0xd5c. |
| `0x25b` | slot_places_total | high | investigation | places_total. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xd75, SAVE@0xd66; read by ALLMAP@0xd81, SAVE@0xd72. |
| `0x2bf` | slot_fighters | high | investigation | party_fighters. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xda8, SAVE@0xd99; read by ALLMAP@0xdbf, SAVE@0xdb0. |
| `0x4b3` | slot_partners | high | investigation | party_partners. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xdcd, SAVE@0xdbe; read by ALLMAP@0xde4, SAVE@0xdd5. |
| `0x708` | shown_eye_frames | high | investigation | The order the frames of the eyes are shown in, from CAINIT's table. Read by FANIME@0x281, SETCA@0xd1. |
| `0x730` | shown_mouth_frames | high | investigation | The order the frames of the mouth are shown in, from CAINIT's table. Read by SETCA@0x157. |
| `0xf5d` | scene_scratch | med | investigation | Cells for one scene, which each scene clears as it begins. Nothing reads them. Set by SC0000@0x97b9, SC0010@0x97b9, SC0020@0x97b9, SC0030@0x97b9 and 58 more scripts. |
| `0xfc4` | voices_muted | high | investigation | 1 silences the voice of a unit, by unit; CONFIG's page of voices sets it. Kept in the shared profile. Set by INITCONFIG@0x92, CONFIG@0x18c5, LOADCONFIG@0x50, SETORDER@0xbaa; read by MMODE@0x1, ROOM@0x72, ANIME@0x3ae, BTL@0x4662 and 116 more scripts. |
| `0x108d` | place_states | high | investigation | What the map shows of a place, by place: bit 0 something happens there, bit 1 not now, bit 2 won, bit 3 shown. Set by ALLMAP@0xc1; read by ALLMAP@0x266. |
| `0x10c0` | places_visited | med | investigation | 1 once the player has chosen the place, by place. Set by INIT@0x0, ALLMAP@0x2068; read by ALLMAP@0x13f9. |
| `0x10fb` | unit_affections | high | investigation | How close a unit is, by unit: unit_money_spent x 100 / unit_affection_costs, at most 100. Set by GAMESTART@0x62a, HOME@0x1847, $1$SC0130@0xec38, $2$SC0140@0x10311 and 1 more script; read by CHECKSCCOND@0x222, GAMECLEAR@0x3e7, HOME@0xa7, SCJUMP@0x48cb. |
| `0x115f` | unit_states | med | investigation | A unit's state, by unit: bit 0 its name is hidden, bit 1 it has joined, bit 2 it is away, bit 3 it is taken already, bit 16 a new play has taken it over, and it has not joined yet. Set by SETORDER@0xfe4, BTL@0x122, CHECKCHSTATE@0x60, GAMESTART@0x590 and 3 more scripts; read by CALLBACK_LOAD@0x5a4, CALLBACK_SETTING@0x402, CALLBACK_WINDOW@0x413, CHECKCHSTATE@0x1d and 124 more scripts. |
| `0x11c3` | unit_money_spent | high | investigation | 番長ポイント spent on a unit at home, by unit. Set by GAMESTART@0x634, HOME@0x1824, $1$SC0130@0xec33, $2$SC0140@0x1030c and 1 more script; read by GAMECLEAR@0x3f1, HOME@0x182b. |
| `0x1227` | unit_fights | high | investigation | The battles a unit was taken into, by unit. Set by BTL@0x8c8b, GAMESTART@0x5ca; read by BTL@0x8c99, CHECKSCCOND@0x24c, GAMECLEAR@0x3b5, HOME@0x3186 and 2 more scripts. |
| `0x128b` | slot_appends | high | investigation | appends_loaded. A slot saved with an append that is missing now says so. A save slot shows it, by slot. Kept in the shared profile. Set by ALLMAP@0xdf5, SAVE@0xde6; read by ALLMAP@0xe01, SAVE@0xdf2. |
| `0x12ef` | unit_gain_levels | high | investigation | How often 気合 was trained, by unit. Each step adds 1 in a battle. Set by GAMESTART@0x5d4, HOME@0x1aa0; read by BTL@0x2c45, GAMECLEAR@0x3bf, HOME@0x1180, SETORDER@0x1607 and 1 more script. |
| `0x1353` | unit_brake_levels | high | investigation | How often 制動 was trained, by unit. Set by GAMESTART@0x5de, HOME@0x1aac; read by BTL@0x2c61, GAMECLEAR@0x3c9, HOME@0x1231, SETORDER@0x1567 and 1 more script. |
| `0x13b7` | unit_speed_levels | high | investigation | How often 速度 was trained, by unit. Set by GAMESTART@0x5e8, HOME@0x1ab8 and 1 more script; read by BTL@0x2c29, GAMECLEAR@0x3d3, HOME@0x11bb, SETORDER@0x1517 and 1 more script. |
| `0x141b` | unit_weight_levels | high | investigation | How often 重量 was trained, by unit. Set by GAMESTART@0x5f2, HOME@0x1ac4; read by BTL@0x2c0d, GAMECLEAR@0x3dd, HOME@0x11f6, SETORDER@0x15b7 and 1 more script. |
| `0x14a0` | place_states_shown | med | investigation | place_states as the map last drew them, so that it can point out what is new. Set by ALLMAP@0xb9; read by ALLMAP@0x3e3. |
| `0x14d3` | gallery_pictures_seen | high | investigation | 1 once a scene has shown it, by entry. Kept in the shared profile. Set by ENTRYCG@0x36 and 1 more script; read by ENTRYCG@0x42. |
| `0x18bb` | recollections_seen | high | investigation | 1 once the story has shown it, by entry. Kept in the shared profile. Set by ENTRYSP@0x36 and 1 more script; read by ENTRYSP@0x42. |
| `0x191f` | units_met | high | investigation | 1 once a battle had the unit, by unit. Kept in the shared profile. Set by BTL@0x6047, TITLE@0xbd; read by BTL@0x6053. |
| `0x1b15` | voices_met | high | investigation | Bit 0: the unit has spoken in a scene, by unit, so CONFIG plays its sample and LOGO and TITLE may use its voice. Kept in the shared profile. Set by CONFIG@0x708, LOGO@0xd4, TITLE@0xd06, SC0000@0x11291 and 94 more scripts; read by CONFIG@0x1851, LOGO@0xe5, TITLE@0xd10, SC0000@0x11296 and 94 more scripts. |
| `0x1b84` | sections_seen | high | investigation | 1 once SYSTEM3 has begun the section, by section. Kept in the shared profile. Set by SYSTEM3@0x452, SC0010@0xa60d; read by SYSTEM3@0x45e, SC0010@0xa617. |
| `0x2360` | portrait_places_x | high | investigation | Where the portraits stand at first: 110, 690 and two unset (CAINIT2). Set by CAINIT2@0x0; read by GAMECLEAR@0x7b, SYSTEM3@0x2ca, HOSOKU@0x1c8, SC0000@0x9907 and 102 more scripts. |
| `0x2364` | portrait_places_y | high | investigation | The lower edge they have at first: 400, 400 and two unset (CAINIT2). Set by CAINIT2@0x5; read by GAMECLEAR@0x80, SYSTEM3@0x2cf, HOSOKU@0x1cd, SC0000@0x990c and 102 more scripts. |
| `0x236e` | choice_values | high | investigation | The value of an answer, by its place. Set by GAMECLEAR@0x33e, SETORDER@0xcff, TITLE@0x568, SC0000@0x16631 and 6 more scripts; read by BUNKI@0x796. |
| `0x2383` | choice_line_x | med | investigation | Where such a line begins. Set by TITLE@0x53d; read by BUNKI@0x594. |
| `0x244b` | choice_line_y | med | investigation | Its upper edge. Set by TITLE@0x549; read by BUNKI@0x5be. |
| `0x2524` | question_line_x | med | investigation | Where such a line begins. Read by SBUNKI@0x546. |
| `0x2588` | question_line_y | med | investigation | Its upper edge. Read by SBUNKI@0x570. |
| `0x25ee` | unit_name_plates | med | investigation | The picture of the name in the list of what was said, by unit. 0 is the hero's thought. Set by CAINIT2@0x14, EBINIT@0x0, $1$EBINIT@0x0, $2$EBINIT@0x0 and 1 more script; read by HISTORY@0x1011. |
| `0x2652` | unit_window_names | med | investigation | The picture of the name in the message window, by unit. Set by CAINIT2@0x19, EBINIT@0x5, $1$EBINIT@0x5, $2$EBINIT@0x5 and 1 more script; read by CALLBACK_LOAD@0x121, RELOAD@0xfa, HOME@0x22ee, CONFIG@0x27b3 and 95 more scripts. |
| `0x26b6` | unit_list_pictures | high | investigation | Its small picture in HOME, SETORDER and STATUS, by unit. Set by TRINIT@0x0, $1$TRINIT@0x0, $2$TRINIT@0x0, $3$TRINIT@0x0; read by HOME@0x2151, SETORDER@0x14d1, STATUS@0x12a4. |
| `0x271a` | unit_home_pictures | high | investigation | Its figure in the room, by unit. Set by TRINIT@0x5, $1$TRINIT@0x5, $2$TRINIT@0x5, $3$TRINIT@0x5; read by HOME@0x2054. |
| `0x2782` | slide_steps | med | investigation | Pixels a picture is slid by in each step: 0, 4, 5, 6, 9, which SYSTEM3 sets. Set by SYSTEM3@0xf8; read by SC0000@0xc90f, SC0030@0x1355a, SC0040@0xb3ec, SC0050@0x1c362 and 44 more scripts. |
| `0x2795` | portrait_pictures | med | investigation | 0 the portrait a scene names, 1 the picture with its eyes and mouth, by portrait. Set by CAINIT@0x5, $1$CAINIT@0x5, $2$CAINIT@0x5, $3$CAINIT@0x5; read by SETCA@0x1d. |
| `0x2f65` | portrait_units | med | investigation | The unit it shows, by portrait. Set by CAINIT@0x0, $1$CAINIT@0x0, $2$CAINIT@0x0, $3$CAINIT@0x0; read by SETCA@0x66. |
| `0x334d` | portrait_eye_x | high | investigation | The left edge of its eyes, by portrait. Set by CAINIT@0xf, $1$CAINIT@0xf, $2$CAINIT@0xf, $3$CAINIT@0xf; read by SETCA@0x79. |
| `0x3735` | portrait_eye_y | high | investigation | The upper edge of its eyes, by portrait. Set by CAINIT@0x14, $1$CAINIT@0x14, $2$CAINIT@0x14, $3$CAINIT@0x14; read by SETCA@0x8c. |
| `0x3b1d` | portrait_eye_widths | high | investigation | The width of its eyes, by portrait. Set by CAINIT@0x19, $1$CAINIT@0x19, $2$CAINIT@0x19, $3$CAINIT@0x19; read by SETCA@0x9f. |
| `0x3f05` | portrait_eye_heights | high | investigation | The height of its eyes, by portrait. Set by CAINIT@0x1e, $1$CAINIT@0x1e, $2$CAINIT@0x1e, $3$CAINIT@0x1e; read by SETCA@0xb2. |
| `0x42ed` | portrait_eye_frame_counts | high | investigation | The frames of its eyes, by portrait. Set by CAINIT@0x23, $1$CAINIT@0x23, $2$CAINIT@0x23, $3$CAINIT@0x23; read by SETCA@0xc5. |
| `0x46d5` | portrait_eye_frames | high | investigation | The order the frames of the eyes are shown in, by portrait. Set by CAINIT@0x28, $1$CAINIT@0x28, $2$CAINIT@0x28, $3$CAINIT@0x28; read by SETCA@0xe1. |
| `0x6de5` | portrait_mouth_x | high | investigation | The left edge of its mouth, by portrait. Set by CAINIT@0x2d, $1$CAINIT@0x2d, $2$CAINIT@0x2d, $3$CAINIT@0x2d; read by SETCA@0xff. |
| `0x71cd` | portrait_mouth_y | high | investigation | The upper edge of its mouth, by portrait. Set by CAINIT@0x32, $1$CAINIT@0x32, $2$CAINIT@0x32, $3$CAINIT@0x32; read by SETCA@0x112. |
| `0x75b5` | portrait_mouth_widths | high | investigation | The width of its mouth, by portrait. Set by CAINIT@0x37, $1$CAINIT@0x37, $2$CAINIT@0x37, $3$CAINIT@0x37; read by SETCA@0x125. |
| `0x799d` | portrait_mouth_heights | high | investigation | The height of its mouth, by portrait. Set by CAINIT@0x3c, $1$CAINIT@0x3c, $2$CAINIT@0x3c, $3$CAINIT@0x3c; read by SETCA@0x138. |
| `0x7d85` | portrait_mouth_frame_counts | high | investigation | The frames of its mouth, by portrait. Set by CAINIT@0x41, $1$CAINIT@0x41, $2$CAINIT@0x41, $3$CAINIT@0x41; read by SETCA@0x14b. |
| `0x816d` | portrait_mouth_frames | high | investigation | The order the frames of the mouth are shown in, by portrait. Set by CAINIT@0x46, $1$CAINIT@0x46, $2$CAINIT@0x46, $3$CAINIT@0x46; read by SETCA@0x167. |
| `0xa87d` | balloon_kind_pictures | high | investigation | The balloon's picture, by kind of balloon. Set by EMINIT@0x0; read by SETEM@0x1d. |
| `0xa8af` | balloon_kind_sounds | high | investigation | Its sound, by kind of balloon. Set by EMINIT@0x1e; read by SETEM@0x5f. |
| `0xa8e1` | balloon_kind_anchors | med | investigation | Which of nine points of the portrait it sits at, 0 to 8, by kind of balloon. Set by EMINIT@0x5; read by SETEM@0x39. |
| `0xa913` | balloon_kind_frames | high | investigation | Its frames, by kind of balloon. Set by EMINIT@0xa; read by FANIME@0x917, SETEM@0x4c. |
| `0xa945` | gallery_pictures | high | investigation | 0 the picture, 1 its small one, by entry. Set by CGINIT@0xf, $1$CGINIT@0xf, $2$CGINIT@0xf, $3$CGINIT@0xf; read by ENTRYCG@0x1d, SAVE@0xc08 and 1 more script. |
| `0xb115` | gallery_tabs | med | investigation | The tab of the gallery it is on, by entry. Set by CGINIT@0x0, $1$CGINIT@0x0, $2$CGINIT@0x0, $3$CGINIT@0x0; read by SAVE@0xc24 and 1 more script. |
| `0xb4fd` | gallery_pages | high | investigation | The page of the tab, by entry. Set by CGINIT@0x5, $1$CGINIT@0x5, $2$CGINIT@0x5, $3$CGINIT@0x5; read by HMODE@0x6b3. |
| `0xb8e5` | gallery_positions | high | investigation | The place on the page, by entry. Set by CGINIT@0xa, $1$CGINIT@0xa, $2$CGINIT@0xa, $3$CGINIT@0xa and 1 more script; read by SAVE@0xc38. |
| `0xbccd` | recollection_scenes | high | investigation | 0 the script of a scene the gallery shows again, 1 its small picture, by entry. Set by SPINIT@0xa, $1$SPINIT@0xa, $2$SPINIT@0xa, $3$SPINIT@0xa; read by ENTRYSP@0x1d and 1 more script. |
| `0xbd95` | recollection_tabs | med | investigation | The tab it is on, by entry. Set by SPINIT@0x0, $1$SPINIT@0x0, $2$SPINIT@0x0, $3$SPINIT@0x0; read by HMODE@0x5f8. |
| `0xbdf9` | recollection_positions | high | investigation | The place on it, by entry. Set by SPINIT@0x5, $1$SPINIT@0x5, $2$SPINIT@0x5, $3$SPINIT@0x5 and 1 more script. |
| `0xbe5e` | voice_page_pictures | med | investigation | CONFIG's page of voices: the picture of an actor, by actor. 0 ends the list. Set by VAINIT@0x177, CONFIG@0x737, $2$VAINIT@0x1e, $1$VAINIT@0x1e and 1 more script; read by CONFIG@0x26f6. |
| `0xbe72` | voice_samples | high | investigation | The voice CONFIG plays as a sample, by unit. Set by VAINIT@0xfa, $1$VAINIT@0xa, $2$VAINIT@0xa, $3$VAINIT@0xa; read by CONFIG@0x1843. |
| `0xbed6` | voice_actors | high | investigation | The actor whose list the unit is in, by unit. Set by VAINIT@0xf0, $1$VAINIT@0x0, $2$VAINIT@0x0, $3$VAINIT@0x0; read by CONFIG@0x767. |
| `0xbf3a` | voice_positions | high | investigation | Its place in that list, by unit; 0 leaves it out. Set by VAINIT@0xf5, $1$VAINIT@0x5, $2$VAINIT@0x5, $3$VAINIT@0x5; read by CONFIG@0x775. |
| `0xbfcb` | skill_targets | high | investigation | The places of the units a skill reaches. Set by BTL@0x5c5a, SK106@0xbc, SK107@0x0, SK101@0x142 and 17 more scripts; read by BTL@0x2988, ANIME@0x8f0, SK006@0x1f, SK001@0x84 and 17 more scripts. |
| `0xc031` | camera_stops_x | high | investigation | Where the camera goes in the opening. Set by ST023@0xc, ST051@0xc, $2$ST098@0xc; read by BTL@0x8a20. |
| `0xc045` | camera_stops_y | high | investigation | The same downwards. Set by ST023@0x11, ST051@0x11, $2$ST098@0x11; read by BTL@0x8a3c. |
| `0xc059` | place_pictures | high | investigation | Its picture, by place. Set by AMINIT@0x5, $1$AMINIT@0x5, $2$AMINIT@0x5, $3$AMINIT@0x5; read by ALLMAP@0xe0c. |
| `0xc0bd` | place_units | high | investigation | The unit that stands for the place, by place. On the ending's map section_units takes its place. Set by ALLMAP@0x96, AMINIT@0x1e, $1$AMINIT@0x37, $2$AMINIT@0x37 and 1 more script. |
| `0xc121` | place_x | high | investigation | Where it lies on the map, by place. Set by AMINIT@0x14, $1$AMINIT@0x28, $2$AMINIT@0x28, $3$AMINIT@0x28; read by ALLMAP@0x4a8. |
| `0xc185` | place_y | high | investigation | The same downwards. Set by AMINIT@0x19, $1$AMINIT@0x2d, $2$AMINIT@0x2d, $3$AMINIT@0x2d; read by ALLMAP@0x4bd. |
| `0xc1e9` | place_stars | med | investigation | How hard it is, in half stars, by place: 2 to 20. Set by AMINIT@0x4b, $1$AMINIT@0x32, $2$AMINIT@0x32, $3$AMINIT@0x32; read by ALLMAP@0x1a51. |
| `0xc24d` | place_sections | high | investigation | The section the place leads to + 1, by place. Set by ALLMAP@0x9d, AMINIT@0x55, $1$AMINIT@0x3c, $2$AMINIT@0x3c and 1 more script. |
| `0xc2b1` | place_fighters | high | investigation | The unit that has to fight there, by place, 0 for the player's choice. Set by AMINIT@0x35c; read by BTL@0x1ab, CONTINUE@0x19. |
| `0xc315` | place_fighter_sheets | high | investigation | Sheets the player's figure is cut from instead of unit_sheets, by place. Only place 50 has them. Set by AMINIT@0x4d8; read by BTL@0x6905. |
| `0xc3dd` | place_won_flags | high | investigation | The flag that says it is won + 1, by place. Set by AMINIT@0x2d, ALLMAP@0xad3, $1$AMINIT@0xa, $2$AMINIT@0xa and 1 more script; read by ALLMAP@0x1b8. |
| `0xc441` | place_open_flags | high | investigation | The flags + 1 that have to be set for something to happen there, by place. Set by AMINIT@0xa, $1$AMINIT@0xf, $2$AMINIT@0xf, $3$AMINIT@0xf; read by ALLMAP@0xfdb. |
| `0xc635` | place_closed_flags | high | investigation | The flags + 1 that must not be set for it, by place. Set by AMINIT@0x37, $1$AMINIT@0x19, $2$AMINIT@0x19, $3$AMINIT@0x19; read by ALLMAP@0x1035. |
| `0xc7c5` | place_shown_flags | high | investigation | The flags + 1 that have to be set for the place to be shown, by place. Set by AMINIT@0xf, $1$AMINIT@0x1e, $2$AMINIT@0x1e, $3$AMINIT@0x1e; read by ALLMAP@0xe3f. |
| `0xc9b9` | place_hidden_flags | high | investigation | The flags + 1 that must not be set for it, by place. Read by ALLMAP@0xe99. |
| `0xcb49` | place_chances | med | investigation | The chance in per cent that it is open, by place. Read by ALLMAP@0xf66. |
| `0xcbad` | place_percents | high | investigation | places_won_percent it asks for, by place. Read by ALLMAP@0xed6. |
| `0xcc11` | place_wins | high | investigation | places_won it asks for, by place. Read by ALLMAP@0xefa. |
| `0xcc75` | place_money | high | investigation | money it asks for, by place. Read by ALLMAP@0xf1e. |
| `0xccd9` | place_children | high | investigation | children it asks for, by place. Set by AMINIT@0x33e; read by ALLMAP@0xf42. |
| `0xcd3d` | map_scripts | high | investigation | The script that lays its field out (MP…), by battle_map. Set by MPINIT@0x0, $1$MPINIT@0x0, $2$MPINIT@0x0, $3$MPINIT@0x0; read by BTL@0x131, SETORDER@0x107. |
| `0xce69` | map_pictures | high | investigation | The small picture of the field, by battle_map. Set by MPINIT@0x5, $1$MPINIT@0x5, $2$MPINIT@0x5, $3$MPINIT@0x5; read by SETORDER@0x1323. |
| `0xcf95` | map_ready_pictures | high | investigation | The picture READYGO shows, by battle_map. Set by MPINIT@0x46, $1$MPINIT@0xa, $2$MPINIT@0xa, $3$MPINIT@0xa; read by READYGO@0x0. |
| `0xd0c1` | map_rule_pictures | high | investigation | The picture that says how it is won and lost, by battle_map. Set by MPINIT@0x4b, $1$MPINIT@0xf, $2$MPINIT@0xf, $3$MPINIT@0xf; read by PAUSE@0x17b, SETORDER@0x1359. |
| `0xd1ed` | map_leaders | high | investigation | The unit whose portrait stands for the enemies, by battle_map. Set by MPINIT@0xf, $1$MPINIT@0x19, $2$MPINIT@0x19, $3$MPINIT@0x19; read by BTL@0x675f. |
| `0xd319` | map_versus_units | high | investigation | The unit VERSUS shows against the player's, by battle_map. Set by MPINIT@0x5a, $1$MPINIT@0x1e, $2$MPINIT@0x1e, $3$MPINIT@0xbe; read by BTL@0x234, VERSUS@0x2b. |
| `0xd445` | map_bgm | high | investigation | Its music, by battle_map. Set by MPINIT@0x5f, $1$MPINIT@0x23, $2$MPINIT@0x23, $3$MPINIT@0x1e; read by BTL@0x594. |
| `0xd571` | map_seconds | high | investigation | Its time in seconds, by battle_map. Set by MPINIT@0x14, $1$MPINIT@0x28, $2$MPINIT@0x28, $3$MPINIT@0x23; read by BTL@0x245, SETORDER@0x1d43. |
| `0xd69d` | map_enemy_sets | high | investigation | The row of ESINIT with its enemies, by battle_map. Set by MPINIT@0x19, $1$MPINIT@0x2d, $2$MPINIT@0x2d, $3$MPINIT@0x28; read by BTL@0x6aa, SETORDER@0x148. |
| `0xd7c9` | map_item_sets | high | investigation | The row of ISINIT with its items, by battle_map. Set by MPINIT@0x1e, $1$MPINIT@0x32, $2$MPINIT@0x32, $3$MPINIT@0x2d; read by BTL@0x515. |
| `0xd8f5` | map_item_seconds | high | investigation | Seconds until an empty place gets an item again, by battle_map. Set by MPINIT@0x73, $1$MPINIT@0x37, $2$MPINIT@0x37, $3$MPINIT@0x32; read by BTL@0x3484. |
| `0xda21` | map_win_rules | high | investigation | How it is won, any of up to three: 1 every enemy has fallen, 2 the time runs out, 3 the laps are done, 4 the goal is reached, 5 to be nearest to a point when the time runs out, 6 a ball is pushed into the goal, 7 the leaders have fallen, 8 every item is used up, 9 every object of kind 60 is broken, 10 unit 241 reaches the goal, by battle_map. Set by MPINIT@0x23, $1$MPINIT@0x3c, $2$MPINIT@0x3c, $3$MPINIT@0x37; read by BTL@0x16d, PAUSE@0x1bf, SETORDER@0x1a66. |
| `0xdda5` | map_loss_rules | high | investigation | How it is lost, any of up to three: 1 the time runs out, 2 every pair has fallen, 3 an enemy has done its laps, by battle_map. Set by MPINIT@0x28, $1$MPINIT@0x41, $2$MPINIT@0x41, $3$MPINIT@0x3c; read by BTL@0x188, PAUSE@0x212, SETORDER@0x1ab9. |
| `0xe129` | map_rewards | high | investigation | 番長ポイント it gives beside the enemies', by battle_map. Set by MPINIT@0x32, $1$MPINIT@0x4b, $2$MPINIT@0x4b, $3$MPINIT@0x46; read by RESULT@0x8, SETORDER@0x1d60. |
| `0xe255` | map_sections | med | investigation | The section after a won battle + 1, where the scene before set none, by battle_map. Set by MPINIT@0x37, $1$MPINIT@0x50, $2$MPINIT@0x50, $3$MPINIT@0x4b; read by SC0000@0x17030, SC0020@0xa195, SC0310@0x11c8c, SC0320@0xe748 and 21 more scripts. |
| `0xe381` | map_openings | high | investigation | The script that shows the field before the fight (ST…), 0 for none, by battle_map. Set by MPINIT2@0x0, $1$AUTORUN@0x4d, $2$AUTORUN@0x4d, $3$AUTORUN@0x57; read by BTL@0xa98. |
| `0xe4b8` | ground_kinds | high | investigation | What a ground is, LAINIT's row, by ground. Set by BTL@0x29c, FL001@0x19, FL002@0x19, FL006@0x19 and 58 more scripts; read by BTL@0x319. |
| `0xe51c` | ground_corner_counts | high | investigation | How many corners it has, by ground. Set by BTL@0x2a1, FL001@0x1e, FL002@0x1e, FL006@0x1e and 58 more scripts; read by BTL@0x374. |
| `0xe580` | ground_corners_x | high | investigation | The corners, by ground. Set by BTL@0x4e1, FL001@0x23, FL002@0x23, FL006@0x23 and 58 more scripts; read by BTL@0x397. |
| `0x10c90` | ground_corners_y | high | investigation | The same downwards. Set by BTL@0x4ee, FL001@0x28, FL002@0x28, FL006@0x28 and 58 more scripts; read by BTL@0x412. |
| `0x133a0` | ground_x | med | investigation | The rectangle a ground is in, by ground: its left edge. Set by FL001@0x2d, FL002@0x2d, FL006@0x2d, FL013@0x2d and 50 more scripts; read by BTL@0x6cfb. |
| `0x13404` | ground_y | med | investigation | Its upper edge. Set by FL001@0x32, FL002@0x32, FL006@0x32, FL013@0x32 and 50 more scripts; read by BTL@0x6d10. |
| `0x13468` | ground_widths | med | investigation | Its width. Set by FL001@0x37, FL002@0x37, FL006@0x37, FL013@0x37 and 50 more scripts; read by BTL@0x6d25. |
| `0x134cc` | ground_heights | med | investigation | Its height. Set by FL001@0x3c, FL002@0x3c, FL006@0x3c, FL013@0x3c and 50 more scripts; read by BTL@0x6d2c. |
| `0x13530` | item_place_x | high | investigation | Where items appear, by place. Set by BTL@0x6237, FL001@0xaa, FL002@0x186, FL006@0x15e and 52 more scripts; read by BTL@0x55a6. |
| `0x13594` | item_place_y | high | investigation | The same downwards. Set by BTL@0x624e, FL001@0xaf, FL002@0x18b, FL006@0x163 and 52 more scripts; read by BTL@0x55bb. |
| `0x135f8` | battle_items | high | investigation | item_set_items of the battle. Set by BTL@0x53d; read by BTL@0x61c6. |
| `0x1360c` | battle_item_weights | high | investigation | item_set_weights of the battle. Set by BTL@0x554; read by BTL@0x57d. |
| `0x13621` | object_kinds | high | investigation | The objects of the field, OBINIT's rows. Set by BTL@0x297, MP001@0x5, MP002@0x5, MP006@0x5 and 46 more scripts; read by BTL@0x913. |
| `0x13653` | object_x | high | investigation | Where they stand. Set by MP001@0xa, MP002@0xa, MP006@0xa, MP011@0xa and 45 more scripts; read by BTL@0x93c. |
| `0x13685` | object_y | high | investigation | The same downwards. Set by MP001@0xf, MP002@0xf, MP006@0xf, MP011@0xf and 45 more scripts; read by BTL@0x94f. |
| `0x136b7` | object_layers | high | investigation | The layer an object is drawn in, before the ones with a lower number. Set by MP001@0x14, MP002@0x14, MP006@0x14, MP011@0x14 and 45 more scripts; read by BTL@0x8a1. |
| `0x136e9` | battle_enemy_counts | high | investigation | enemy_set_counts of the battle, by difficulty. Set by BTL@0x6c1; read by BTL@0x6e6. |
| `0x136ec` | battle_units | high | investigation | enemy_set_units of the battle. Set by BTL@0x292; read by BTL@0x5f44. |
| `0x13700` | start_x | high | investigation | Where the units begin, the player's first. Set by MP001@0x46, MP002@0x96, MP006@0xd2, MP007@0x212 and 58 more scripts; read by BTL@0x1bc1. |
| `0x13714` | start_y | high | investigation | The same downwards. Set by MP001@0x4b, MP002@0x9b, MP006@0xd7, MP007@0x217 and 58 more scripts; read by BTL@0x1bc6. |
| `0x13728` | start_directions | high | investigation | Which way they look. Set by MP001@0x50, MP002@0xa0, MP006@0xdc, MP007@0x21c and 58 more scripts; read by BTL@0x5e7a. |
| `0x1373c` | waypoint_x | high | investigation | The points a routine walks to. Set by FL001@0xf5, FL002@0x2f3, FL006@0x221, FL007@0x14f and 51 more scripts; read by BTL@0x1cfc. |
| `0x1376e` | waypoint_y | high | investigation | The same downwards. Set by BTL@0x1e79, FL001@0xfa, FL002@0x2f8, FL006@0x226 and 52 more scripts; read by BTL@0x1d0f. |
| `0x137a5` | enemy_set_counts | high | investigation | How many of the row's units take part, by set and difficulty. Set by ESINIT@0x5, $1$ESINIT@0x5, $2$ESINIT@0x5, $3$ESINIT@0x5; read by BTL@0x6b1, SETORDER@0x14f. |
| `0x13b29` | enemy_set_units | high | investigation | Its units, by set. Set by ESINIT@0x0, $1$ESINIT@0x0, $2$ESINIT@0x0, $3$ESINIT@0x0; read by BTL@0x6cf. |
| `0x15299` | item_set_items | high | investigation | The items that can appear, by set. Set by ISINIT@0x5, $1$ISINIT@0x5, $2$ISINIT@0x5, $3$ISINIT@0x5; read by BTL@0x52d. |
| `0x16a09` | item_set_weights | high | investigation | How likely each is, by set. Set by ISINIT@0xa, $1$ISINIT@0xa, $2$ISINIT@0xa, $3$ISINIT@0xa; read by BTL@0x544. |
| `0x18179` | item_set_empty_chances | high | investigation | The chance in per cent that a place stays empty, by set. Set by ISINIT@0x0, $1$ISINIT@0x0, $2$ISINIT@0x0, $3$ISINIT@0x0; read by BTL@0x521. |
| `0x182a5` | ground_walls | high | investigation | Whether it holds a unit, by ground_kinds. Set by LAINIT@0x178, BTL@0x333; read by BTL@0x341. Values: 0 No, 1 A unit cannot get in, 2 A unit cannot get out. |
| `0x18309` | ground_bounces | med | investigation | How hard a unit bounces off its edge, in per cent, by ground_kinds. Set by LAINIT@0x17d; read by BTL@0x4195. |
| `0x1836d` | ground_gain | high | investigation | What it adds to 気合 of who stands on it, in per cent, by ground_kinds. Set by LAINIT@0x64; read by BTL@0x32a6. |
| `0x183d1` | ground_brake | high | investigation | The same for 制動, by ground_kinds. Set by LAINIT@0x5, $2$LAINIT@0x29; read by BTL@0x32d0. |
| `0x18435` | ground_speed | high | investigation | The same for 速度, by ground_kinds. Set by LAINIT@0x0, $2$LAINIT@0x22; read by BTL@0x327c. |
| `0x18499` | ground_weight | high | investigation | The same for 重量, by ground_kinds. Set by LAINIT@0xc; read by BTL@0x3252. |
| `0x184fd` | ground_push_x | high | investigation | Where it pushes who stands on it, by ground_kinds. Set by LAINIT@0x13, $2$LAINIT@0x0, $3$LAINIT@0xa; read by BTL@0x3dc9. |
| `0x18561` | ground_push_y | high | investigation | The same downwards, by ground_kinds. Set by LAINIT@0x45, $2$LAINIT@0x7, $3$LAINIT@0x0; read by BTL@0x3dd0. |
| `0x185c5` | ground_drives | med | investigation | 1 for a ground whose push replaces the unit's own drive, by ground_kinds. Set by LAINIT@0xe1, $2$LAINIT@0xe, $3$LAINIT@0x5; read by BTL@0x3de5. |
| `0x1868d` | object_sheet_x | high | investigation | Its picture on the field's sheet, by object_kinds. Set by OBINIT@0x1e, $2$OBINIT@0x23, $3$OBINIT@0x0; read by BTL@0x7581. |
| `0x186f1` | object_sheet_y | high | investigation | The same downwards, by object_kinds. Set by OBINIT@0xd4, $2$OBINIT@0x0, $3$OBINIT@0x5; read by BTL@0x7594. |
| `0x18755` | object_widths | high | investigation | Its width, by object_kinds. Set by OBINIT@0x0, $2$OBINIT@0x5, $3$OBINIT@0xa; read by BTL@0x2e65. |
| `0x187b9` | object_heights | high | investigation | Its height, by object_kinds. Set by OBINIT@0x5, $2$OBINIT@0xa, $3$OBINIT@0xf; read by BTL@0x2e78. |
| `0x1881d` | object_offsets_x | high | investigation | Where in the picture it stands, by object_kinds. Set by OBINIT@0xa, $2$OBINIT@0xf, $3$OBINIT@0x14; read by BTL@0x2e8b. |
| `0x18881` | object_offsets_y | high | investigation | The same downwards, by object_kinds. Set by OBINIT@0xf, $2$OBINIT@0x14, $3$OBINIT@0x19; read by BTL@0x2e9e. |
| `0x188e5` | object_radii | high | investigation | The radius of the circle that collides, by object_kinds. Set by OBINIT@0x14, $2$OBINIT@0x19, $3$OBINIT@0x1e; read by BTL@0x2eb1. |
| `0x18949` | object_weights | high | investigation | Its weight, 0 for one that does not move, by object_kinds. Set by OBINIT@0x19, $3$OBINIT@0x23; read by BTL@0x2ec4. |
| `0x189ad` | object_hits | high | investigation | The collisions it bears before it breaks, 0 or -1 for any number, by object_kinds. Set by OBINIT@0x5f, $2$OBINIT@0x1e; read by BTL@0x929. |
| `0x1d511` | unit_status_pictures | high | investigation | The large portrait of STATUS, HOME and SETORDER, by unit. Set by EBINIT@0xa, EBINIT2@0x0, $1$EBINIT@0xa, $2$EBINIT@0xa and 1 more script; read by SETORDER@0x12a9, VERSUS@0x49, STATUS@0xc8f and 1 more script. |
| `0x1d705` | unit_portraits | med | investigation | The portraits of a battle, by unit. 0 for VERSUS, 1 for the display beside the field, 2 the small one for SETORDER and SAVE. Set by EBINIT@0xf, $1$EBINIT@0xf, $2$EBINIT@0xf, $3$EBINIT@0xf; read by BTL@0x5f4f, CONFIG@0x2854, SAVE@0x1d33, VERSUS@0x1b. |
| `0x1dce1` | unit_sheets | high | investigation | The sheets its figure is cut from, by unit. Set by EBINIT@0x1e, $1$EBINIT@0x1e, $2$EBINIT@0x1e, $3$EBINIT@0x1e; read by ALLMAP@0x1117, BTL@0x110, HOME@0x20e9, SETORDER@0x124b and 3 more scripts. |
| `0x1e0c9` | unit_voices | high | investigation | Its voices, by unit. 0 chosen, 1 and 2 as a battle begins, 3 and 4 in a pause, 5 it wins, 6 it falls. Set by EBINIT@0x109, $1$EBINIT@0x82, $2$EBINIT@0x82, $3$EBINIT@0x82; read by BTL@0x4631, JUDGE@0x26, PAUSE@0x24, READYGO@0xbb and 1 more script. |
| `0x1ee75` | unit_voice_owners | high | investigation | The unit whose entry in voices_muted counts, by unit. Set by EBINIT@0x1360, $1$EBINIT@0x172, $2$EBINIT@0x177, $3$EBINIT@0x1ef; read by ANIME@0x394, BTL@0x4648, JUDGE@0x3d, PAUSE@0xa and 2 more scripts. |
| `0x1f069` | unit_orders | high | investigation | Its place in the lists, by unit. Set by SETORDER@0x5, EBINIT@0x28, $1$EBINIT@0x28, $2$EBINIT@0x28 and 3 more scripts. |
| `0x1f25d` | unit_widths | high | investigation | Its figure's width, by unit. Set by EBINIT@0x55, $1$EBINIT@0x5f, $2$EBINIT@0x5f, $3$EBINIT@0x5f; read by ALLMAP@0x112e, BTL@0x2b86, HOME@0x2f9c, SETORDER@0x1262 and 3 more scripts. |
| `0x1f451` | unit_heights | high | investigation | Its figure's height, by unit. Set by EBINIT@0x5a, $1$EBINIT@0x64, $2$EBINIT@0x64, $3$EBINIT@0x64; read by ALLMAP@0x1127, BTL@0x2b99, HOME@0x2faa, SETORDER@0x125b and 3 more scripts. |
| `0x1f645` | unit_offsets_x | high | investigation | Where in the figure the unit stands, by unit. Set by EBINIT@0x5f, $1$EBINIT@0x69, $2$EBINIT@0x69, $3$EBINIT@0x69; read by BTL@0x2bac, TITLE@0xae1. |
| `0x1f839` | unit_offsets_y | high | investigation | The same downwards, by unit. Set by EBINIT@0x64, $1$EBINIT@0x6e, $2$EBINIT@0x6e, $3$EBINIT@0x6e; read by BTL@0x2bbf, TITLE@0xaf6. |
| `0x1fa2d` | unit_radii | high | investigation | The radius of the circle that collides, by unit. Set by EBINIT@0x69, $1$EBINIT@0x73, $2$EBINIT@0x73, $3$EBINIT@0x73; read by BTL@0x27aa. |
| `0x1fc21` | unit_guts | high | investigation | 根性: how much 気合 fills the gauge, by unit. Set by EBINIT@0x37, $1$EBINIT@0x37, $2$EBINIT@0x37, $3$EBINIT@0x37; read by BTL@0x2be5, HOME@0x31aa, SETORDER@0x29a6, STATUS@0x10e0. |
| `0x1fe15` | unit_gains | high | investigation | 気合: what a collision adds to the gauge, by unit. Set by EBINIT@0x3c, $1$EBINIT@0x3c, $2$EBINIT@0x3c, $3$EBINIT@0x3c; read by BTL@0x2c3e, HOME@0x228a, SETORDER@0x1600, STATUS@0xf0c. |
| `0x20009` | unit_brakes | high | investigation | 制動: how fast it stops, by unit. Set by EBINIT@0x46, $1$EBINIT@0x46, $2$EBINIT@0x46, $3$EBINIT@0x46; read by BTL@0x2c5a, HOME@0x21ea, SETORDER@0x1560, STATUS@0xe6c. |
| `0x201fd` | unit_speeds | high | investigation | 速度: how fast it runs, by unit. Set by EBINIT@0x41, $1$EBINIT@0x41, $2$EBINIT@0x41, $3$EBINIT@0x41; read by BTL@0x2c22, HOME@0x219a, SETORDER@0x1510, TITLE@0x837 and 1 more script. |
| `0x203f1` | unit_weights | high | investigation | 重量: how hard it is to push, by unit. Set by EBINIT@0x4b, $1$EBINIT@0x4b, $2$EBINIT@0x4b, $3$EBINIT@0x4b; read by BTL@0x2c06, HOME@0x223a, SETORDER@0x15b0, STATUS@0xebc. |
| `0x205e5` | unit_leaders | high | investigation | 1 for an enemy win rule 7 counts, by unit. Set by EBINIT@0x11da, $1$EBINIT@0x12c, $2$EBINIT@0x131, $3$EBINIT@0x19f; read by BTL@0xad3. |
| `0x207d9` | unit_points | high | investigation | For an enemy the points its fall gives, for the player's unit what taking it costs, by unit. Set by EBINIT@0xc8, SETORDER@0x1084, $1$EBINIT@0x50, $2$EBINIT@0x50 and 1 more script; read by BTL@0x4612, HOME@0x3162, RESULT@0x52, SETORDER@0x102a and 1 more script. |
| `0x209cd` | unit_affection_costs | high | investigation | The points that make its affection full, by unit. Set by EBINIT@0x181, HOME@0x1b04, $1$EBINIT@0x55, $2$EBINIT@0x55 and 1 more script; read by HOME@0x184e, $1$SC0130@0xec33, $2$SC0140@0x1030c, $3$SC0150@0xe5f1. |
| `0x20bc1` | unit_kinds | high | investigation | What it is, by unit. Set by EBINIT@0x50, $1$EBINIT@0x5a, $2$EBINIT@0x5a, $3$EBINIT@0x5a; read by BTL@0x823. Values: 1 A fighter, 2 A thing that is thrown, 3 A ball to push, 4 A bystander. |
| `0x20db5` | unit_skills | high | investigation | Its skill, SKINIT's row, by unit. Set by EBINIT@0x6e, $1$EBINIT@0x78, $2$EBINIT@0x78, $3$EBINIT@0x78; read by BTL@0x2cc4, STATUS@0x15fd. |
| `0x20fa9` | unit_partners | high | investigation | For one of the people the child it can have, for a child its parent, by unit. Set by EBINIT@0xf0, SETORDER@0x3c, $1$EBINIT@0x7d, $2$EBINIT@0x7d and 2 more scripts; read by ANIME@0x366, BTL@0x2cf0. |
| `0x2119d` | unit_routines | high | investigation | How an enemy moves, 1 to 14, by unit and difficulty. Set by EBINIT@0xf5, $1$EBINIT@0x159, $2$EBINIT@0x15e, $3$EBINIT@0x1cc; read by BTL@0x7e2. |
| `0x21779` | unit_skill_routines | high | investigation | When it uses its skill, by unit and difficulty. Set by EBINIT@0x1216, BTL@0x257c, $1$EBINIT@0x339, $2$EBINIT@0x33e and 1 more script. |
| `0x21d55` | unit_title_kinds | high | investigation | Whether its figure may run over TITLE's picture, by unit. Set by EBINIT@0x73, $1$EBINIT@0xf5, $2$EBINIT@0xfa, $3$EBINIT@0x168; read by TITLE@0x8b. Values: 0 Never, 1 Always, 2 Once it was met in a battle (units_met). |
| `0x21f4a` | item_targets | high | investigation | Whom it works on, by item. Set by ITINIT@0x0; read by BTL@0x6279, $3$SK018@0x1fe. Values: 1 The one who takes it, 2 Every unit on the field, 3 A blast that pushes away. |
| `0x21fae` | item_seconds | high | investigation | How long it lasts, 0 for at once, by item. Set by ITINIT@0x27d; read by BTL@0x3149, $3$SK018@0x20c. |
| `0x22012` | item_guts | high | investigation | What it adds to the gauge, in per cent of 根性, by item. Set by ITINIT@0x5; read by BTL@0x64a9. |
| `0x22076` | item_gain | high | investigation | What it adds to 気合 in per cent, by item. Set by ITINIT@0x278; read by BTL@0x31c8. |
| `0x220da` | item_brake | high | investigation | What it adds to 制動 in per cent, by item. Set by ITINIT@0x54a; read by BTL@0x31f2. |
| `0x2213e` | item_speed | high | investigation | What it adds to 速度 in per cent, by item. Set by ITINIT@0x3e1; read by BTL@0x319e. |
| `0x221a2` | item_weight | high | investigation | What it adds to 重量 in per cent, by item. Set by ITINIT@0x6b3; read by BTL@0x3174. |
| `0x22206` | item_money | high | investigation | What it adds to 番長ポイント, by item. Set by ITINIT@0x81c; read by BTL@0x64f6. |
| `0x2226a` | item_sheet_x | high | investigation | Its picture on the sheet, by item. Set by ITINIT@0x37; read by BTL@0x6daf. |
| `0x222ce` | item_sheet_y | high | investigation | The same downwards, by item. Set by ITINIT@0x167; read by BTL@0x6db6. |
| `0x22332` | item_widths | high | investigation | Its width, by item. Set by ITINIT@0xa; read by BTL@0x6dbd. |
| `0x22396` | item_heights | high | investigation | Its height, by item. Set by ITINIT@0xf; read by BTL@0x6dc4. |
| `0x223fa` | item_offsets_x | high | investigation | Its middle in the picture, by item. Set by ITINIT@0x14; read by BTL@0x6dd2. |
| `0x2245e` | item_offsets_y | high | investigation | The same downwards, by item. Set by ITINIT@0x19; read by BTL@0x6dee. |
| `0x224c2` | item_radii | high | investigation | The radius it is taken in, by item. Set by ITINIT@0x1e; read by BTL@0x5551. |
| `0x22526` | item_labels | med | investigation | Which text flies up as it is taken, by item. Set by ITINIT@0x23; read by BTL@0x7e00. |
| `0x2258b` | skill_scripts | high | investigation | 0 what it does (SK0…), 1 whom it reaches (SK1…), by skill. A child's skill, 51 to 66, has the first only. Set by SKINIT2@0x0, $1$AUTORUN@0x3e, $2$AUTORUN@0x3e, $3$AUTORUN@0x3e; read by BTL@0x26b0, SKILL@0x0. |
| `0x22973` | skill_pictures | med | investigation | The pictures of its cut-in, by skill. Set by SKINIT@0x5, $1$SKINIT@0x5, $2$SKINIT@0x5, $3$SKINIT@0x5; read by ANIME@0x9c, BTL@0x5f5f, ST001@0x7d, ST007@0xa9 and 13 more scripts. |
| `0x22d5b` | skill_voices | high | investigation | The voice of its cut-in, by skill. Set by SKINIT@0x0, $1$SKINIT@0x0, $2$SKINIT@0x0, $3$SKINIT@0x0; read by ANIME@0x304. |
| `0x22f4f` | skill_areas | high | investigation | The middle of what it reaches, by skill. Set by SKINIT@0x14, $1$SKINIT@0x14, $2$SKINIT@0x14, $3$SKINIT@0x14; read by ANIME@0x839, BTL@0x6f34, SK002@0x7, SK003@0x7 and 28 more scripts. Values: 0 The screen's, 1 The one who uses it, 2 The screen's, at the height of the one who uses it, 3 The screen's, above or below the one who uses it. |
| `0x23143` | skill_animations | high | investigation | The animation of BTANINIT2, by skill. Set by SKINIT@0xf, $1$SKINIT@0xf, $2$SKINIT@0xf, $3$SKINIT@0xf; read by ANIME@0x43c. |
| `0x23338` | fighter_units | high | investigation | The unit or, for an object, its kind, by place on the field: 0 the player's, 1 and up the others, then the objects. Set by BTL@0x81c; read by BTL@0x27aa, JUDGE@0x21, PAUSE@0x0, READYGO@0x16 and 1 more script. |
| `0x2339c` | fighter_widths | high | investigation | Its figure's width, by place. Set by BTL@0x2b7f; read by BTL@0x5f81, ANIME@0x21, ST001@0x26, ST007@0x6c and 13 more scripts. |
| `0x23400` | fighter_heights | high | investigation | Its figure's height, by place. Set by BTL@0x2b92; read by BTL@0x5f88, ANIME@0x3b, ST001@0x18, ST007@0x5e and 13 more scripts. |
| `0x23464` | fighter_gains | high | investigation | 気合 now, with training, item, ground and skill, by place. Set by BTL@0x2c37, SK061@0x47; read by BTL@0x2e20, SK061@0x4e. |
| `0x234c8` | fighter_brakes | high | investigation | 制動 now, by place. Set by BTL@0x2c53, SK051@0x0; read by BTL@0xf2b, SK051@0x7. |
| `0x2352c` | fighter_speeds | high | investigation | 速度 now, by place. Set by BTL@0x2c1b, SK055@0x47, SK057@0xe; read by BTL@0xebb, SK006@0xf2, SK007@0xde, SK055@0x4e and 1 more script. |
| `0x23590` | fighter_weights | high | investigation | 重量 now, 0 for one that nothing moves, by place. Set by BTL@0x2bff, SK054@0xe, $2$SK065@0x47; read by BTL@0x973, SK054@0x0, $2$SK065@0x4e. |
| `0x235f4` | fighter_offsets_x | high | investigation | Where in the figure it stands, by place. Set by BTL@0x2ba5; read by ANIME@0xde, BTL@0x70c7, ST001@0x34, ST007@0x7a and 13 more scripts. |
| `0x23658` | fighter_offsets_y | high | investigation | The same downwards, by place. Set by BTL@0x2bb8; read by ANIME@0xec, BTL@0x70e3, ST001@0x42, ST007@0x88 and 13 more scripts. |
| `0x236bc` | fighter_radii | high | investigation | The radius of the circle that collides, by place. Set by BTL@0x2bcb, SK056@0x0; read by BTL@0x2ae5, SK056@0x7. |
| `0x23720` | fighter_guts | high | investigation | 根性: what the gauge holds, by place. Set by BTL@0x2bde; read by BTL@0xc75. |
| `0x23784` | fighter_gauges | high | investigation | The gauge, which each collision fills. Full, it lets the unit use its skill, by place. Set by BTL@0x62c, SK001@0x21a, SK002@0x175, SK003@0x19e and 17 more scripts; read by BTL@0xc75. |
| `0x237e8` | fighter_skills | high | investigation | Its skill, by place. Set by BTL@0x2c9c; read by BTL@0xc6e. |
| `0x2384c` | fighter_partners | high | investigation | The child it has along, by place. Set by BTL@0x2c82; read by BTL@0x5f8f, ANIME@0x32c. |
| `0x238b0` | object_hits_left | high | investigation | The collisions an object still bears, by place. Set by BTL@0x922; read by BTL@0x4b82. |
| `0x23914` | fighter_x | high | investigation | Where it is, by place. Set by BTL@0x5e7f; read by BTL@0xaf7, ANIME@0x49, SK001@0x14f, SK002@0x1c and 38 more scripts. |
| `0x23978` | fighter_y | high | investigation | The same downwards, by place. Set by BTL@0x5e84; read by BTL@0xafe, ANIME@0x57, SK001@0x164, SK002@0x28 and 38 more scripts. |
| `0x239dc` | fighter_past_x | high | investigation | Where it was in the last ten frames, by place. Set by BTL@0x792; read by BTL@0x120f. |
| `0x23dc4` | fighter_past_y | high | investigation | The same downwards, by place. Set by BTL@0x7a9; read by BTL@0x121f. |
| `0x241ac` | fighter_velocity_x | high | investigation | How it moves, by place. Set by BTL@0x5e1; read by BTL@0xeed, SK007@0x0. |
| `0x24210` | fighter_velocity_y | high | investigation | The same downwards, by place. Set by BTL@0x5e6; read by BTL@0xef4, SK007@0x7. |
| `0x24274` | fighter_drive_x | high | investigation | The part of the movement that is its own running, by place. Set by BTL@0x5eb, SK001@0x0, SK002@0xec, SK003@0xec and 17 more scripts; read by BTL@0xed7. |
| `0x242d8` | fighter_drive_y | high | investigation | The same downwards, by place. Set by BTL@0x5f0, SK001@0xc, SK002@0xf8, SK003@0xf8 and 17 more scripts; read by BTL@0xede. |
| `0x2433c` | fighter_push_x | high | investigation | The part a collision gave, by place. Set by BTL@0x5f5, SK001@0x18, SK002@0x104, SK003@0x104 and 17 more scripts; read by BTL@0x8911. |
| `0x243a0` | fighter_push_y | high | investigation | The same downwards, by place. Set by BTL@0x5fa, SK001@0x24, SK002@0x110, SK003@0x110 and 17 more scripts; read by BTL@0x8927. |
| `0x24404` | fighter_bounce_x | med | investigation | The part a wall gave, by place. Set by BTL@0x5ff, SK001@0x30, SK002@0x11c, SK003@0x11c and 17 more scripts; read by BTL@0x893d. |
| `0x24468` | fighter_bounce_y | med | investigation | The same downwards, by place. Set by BTL@0x604, SK001@0x3c, SK002@0x128, SK003@0x128 and 17 more scripts; read by BTL@0x8953. |
| `0x244cc` | fighter_blast_x | med | investigation | The part a skill or a blast gave, by place. Set by BTL@0x609, SK001@0x48, SK002@0x149, SK003@0x178 and 17 more scripts; read by BTL@0x8969. |
| `0x24530` | fighter_blast_y | med | investigation | The same downwards, by place. Set by BTL@0x60e, SK001@0x54, SK002@0x166, SK003@0x18d and 17 more scripts; read by BTL@0x897f. |
| `0x24594` | fighter_wind_x | med | investigation | The part a lasting skill gives anew in each frame, by place. Set by BTL@0x613, SK052@0xa0, SK060@0xa0; read by BTL@0x38be, SK052@0xa7, SK060@0xa7. |
| `0x245f8` | fighter_wind_y | med | investigation | The same downwards, by place. Set by BTL@0x618, SK052@0xc3, SK060@0xc3; read by BTL@0x38ca, SK052@0xca, SK060@0xca. |
| `0x2465c` | fighter_directions | high | investigation | Which way it looks, by place. Set by BTL@0x61d; read by ANIME@0x34, BTL@0x19ad, SK007@0x37, ST001@0x11 and 14 more scripts. |
| `0x246c0` | fighter_states | med | investigation | Its state, by place. Bit 0 it is on the field, 1 it collided in this frame, 2 with another one, 3 it is not in play yet, 4 a leap carries it, 5 nothing moves it, 7 no skill touches it, 8 its full gauge lasts twice as long, 9 it is falling, 16 a unit, 17 an object. 6 and 10 come from its routine. Set by BTL@0x627, SK006@0x138, SK007@0x11d, SK013@0x19e and 5 more scripts; read by BTL@0xe25, ANIME@0x8fc, SK001@0x90, SK002@0xc4 and 42 more scripts. |
| `0x24724` | fighter_past_states | high | investigation | fighter_states of the last ten frames, by place. Set by BTL@0xd01; read by BTL@0xcf6. |
| `0x24b0c` | fighter_braking | med | investigation | Whether it is running or braking, by place. Set by BTL@0x622; read by BTL@0x3abd. |
| `0x24b70` | fighter_auto_skills | high | investigation | The child's skill that works in this frame, 51 to 66, by place. Set by BTL@0x631, SK051@0x15, SK052@0xdb, SK053@0x38 and 13 more scripts; read by BTL@0x11cf. |
| `0x24bd4` | fighter_auto_skills_before | high | investigation | The same in the frame before, by place. Set by BTL@0x636; read by SK053@0x0, SK058@0x7. |
| `0x24c38` | fighter_auto_skill_values | high | investigation | What that skill keeps: the place it began at, or the unit it follows, by place. Set by BTL@0x63b, SK053@0x23, SK058@0x16e; read by BTL@0x11f9, SK058@0x35. |
| `0x24c9c` | fighter_grounds | high | investigation | The kind of ground it stands on, by place. Set by BTL@0x640; read by BTL@0x369e. |
| `0x24d00` | fighter_grounds_before | high | investigation | The kind it stood on before, by place. Set by BTL@0x4531; read by BTL@0x46a3. |
| `0x24d64` | fighter_waypoints | high | investigation | The point its routine walks to, by place. Set by BTL@0x645; read by BTL@0x1cd8. |
| `0x24dc8` | fighter_laps | high | investigation | The laps it has done, by place. Set by BTL@0x64a; read by BTL@0x46c6. |
| `0x24e2c` | fighter_items | high | investigation | The item that works on it, by place. Set by BTL@0x64f, $3$SK018@0x28f; read by BTL@0x8564. |
| `0x24e90` | fighter_item_times | high | investigation | When it took the item, by the engine's clock, by place. Set by BTL@0x654, $3$SK018@0x29b; read by BTL@0x313b. |
| `0x24ef4` | fighter_gauge_times | high | investigation | When its gauge became full, by the engine's clock, by place. Set by BTL@0x659, SK004@0x5a; read by BTL@0x3332. |
| `0x24f58` | fighter_free_frames | med | investigation | Frames it has been free to run; a skill sets it below 0 and stuns it so long, by place. Set by BTL@0x65e, SK002@0xe0, SK003@0xe0, SK004@0x4c and 13 more scripts; read by BTL@0xe33. |
| `0x24fbc` | fighter_fall_frames | high | investigation | The frame its fall is at, by place. Set by BTL@0x663, SK013@0x1aa, SK019@0x1aa, $2$SK017@0xf8; read by BTL@0x5c70. |
| `0x25020` | fighter_entry_frames | high | investigation | Frames left of its entry, by place. Set by BTL@0x668; read by BTL@0x5b09. |
| `0x25084` | training_pictures | high | investigation | The frames of its training, side by side, by unit. A unit without one is not at home. Set by TRINIT@0xa, $1$TRINIT@0xa, $2$TRINIT@0xa, $3$TRINIT@0xa; read by HOME@0x165. |
| `0x250e8` | training_sounds | high | investigation | The sound of its training, by unit. Set by TRINIT@0x14, $1$TRINIT@0x14, $2$TRINIT@0x14, $3$TRINIT@0x14; read by HOME@0x3627. |
| `0x2514c` | home_portraits | high | investigation | Its portrait while it speaks, for each activity, by unit. Set by TRINIT@0xb9, $1$TRINIT@0xbe, $2$TRINIT@0xdc, $3$TRINIT@0xdc; read by HOME@0x2335, STATUS@0xcf9. |
| `0x25278` | home_voices | high | investigation | Its voices, by unit. 0 as training is chosen, 1 as it is done, 2 and 3 for the two activities that spend points. Set by TRINIT@0x154, $1$TRINIT@0xd7, $2$TRINIT@0xfa, $3$TRINIT@0xfa; read by HOME@0x1454. |
| `0x25408` | training_frame_counts | high | investigation | How many frames that picture has, by unit. Set by TRINIT@0xf, $1$TRINIT@0xf, $2$TRINIT@0xf, $3$TRINIT@0xf; read by HOME@0x3687. |
| `0x2546c` | training_sound_frames | high | investigation | The frame the sound comes at, by unit. Set by TRINIT@0x19, $1$TRINIT@0x19, $2$TRINIT@0x19, $3$TRINIT@0x19; read by HOME@0x3814. |
| `0x254d0` | unit_gain_limits | high | investigation | The highest unit_gain_levels, by unit. Set by TRINIT@0x1e, $1$TRINIT@0x1e, $2$TRINIT@0x1e, $3$TRINIT@0x1e; read by HOME@0x126c. |
| `0x25534` | unit_brake_limits | high | investigation | The highest unit_brake_levels, by unit. Set by TRINIT@0x5a, $1$TRINIT@0x55, $2$TRINIT@0x64, $3$TRINIT@0x64; read by HOME@0x131d. |
| `0x25598` | unit_speed_limits | high | investigation | The highest unit_speed_levels, by unit. Set by TRINIT@0x3c, $1$TRINIT@0x2d, $2$TRINIT@0x55, $3$TRINIT@0x41; read by HOME@0x12a7. |
| `0x255fc` | unit_weight_limits | high | investigation | The highest unit_weight_levels, by unit. Set by TRINIT@0x78, $1$TRINIT@0x7d, $2$TRINIT@0x73, $3$TRINIT@0x87; read by HOME@0x12e2. |
| `0x25660` | unit_gain_prices | high | investigation | 番長ポイント for each step of 気合, by unit. Set by TRINIT@0x23, $1$TRINIT@0x23, $2$TRINIT@0x23, $3$TRINIT@0x23; read by HOME@0x1995. |
| `0x25a48` | unit_brake_prices | high | investigation | The same for 制動, by unit. Set by TRINIT@0x5f, $1$TRINIT@0x5a, $2$TRINIT@0x69, $3$TRINIT@0x69; read by HOME@0x19d3. |
| `0x25e30` | unit_speed_prices | high | investigation | The same for 速度, by unit. Set by TRINIT@0x41, $1$TRINIT@0x32, $2$TRINIT@0x5a, $3$TRINIT@0x46; read by HOME@0x1a11. |
| `0x26218` | unit_weight_prices | high | investigation | The same for 重量, by unit. Set by TRINIT@0x7d, $1$TRINIT@0x82, $2$TRINIT@0x78, $3$TRINIT@0x8c; read by HOME@0x1a4f. |
| `0x26600` | home_orders | high | investigation | Its place in the lists, and which figure stands before which, by unit. Set by TRINIT@0x96, $1$TRINIT@0x8c, $2$TRINIT@0xaa, $3$TRINIT@0xaa; read by HOME@0x1d3. |
| `0x26664` | home_x | high | investigation | Where its figure stands in the room, by unit. Set by TRINIT@0x9b, $1$TRINIT@0x91, $2$TRINIT@0xaf, $3$TRINIT@0xaf; read by HOME@0x342. |
| `0x266c8` | home_y | high | investigation | The same downwards, by unit. Set by TRINIT@0xa0, $1$TRINIT@0x96, $2$TRINIT@0xb4, $3$TRINIT@0xb4; read by HOME@0x35e. |
| `0x2672c` | home_button_x | high | investigation | The part of the figure that answers a click, from its corner, by unit. Set by TRINIT@0xa5, $1$TRINIT@0x9b, $2$TRINIT@0xb9, $3$TRINIT@0xb9; read by HOME@0x349. |
| `0x26790` | home_button_y | high | investigation | The same downwards, by unit. Set by TRINIT@0xaa, $1$TRINIT@0xa0, $2$TRINIT@0xbe, $3$TRINIT@0xbe; read by HOME@0x365. |
| `0x267f4` | home_button_widths | high | investigation | Its width, by unit. Set by TRINIT@0xaf, $1$TRINIT@0xa5, $2$TRINIT@0xc3, $3$TRINIT@0xc3; read by HOME@0x30e. |
| `0x26858` | home_button_heights | high | investigation | Its height, by unit. Set by TRINIT@0xb4, $1$TRINIT@0xaa, $2$TRINIT@0xc8, $3$TRINIT@0xc8; read by HOME@0x32f. |
| `0x268bc` | home_flags | high | investigation | Sections and flags + 1, by unit. 0 the section of the visit that leads to a child, 1 the one after the battle of place 50, 2 the flag after which the visit is not offered again, 3 to 7 the flags of its talks: with all of them set, no talk is left. Set by TRINIT@0x230, HOME@0x1c40, $1$TRINIT@0xaf, $2$TRINIT@0xcd and 1 more script; read by CHECKCHSTATE@0x32, HOME@0x28. |
| `0x26bdd` | section_scripts | high | investigation | The script that shows it. Several sections share one, by section. Set by SCINIT@0x0, $1$SCINIT@0x0, $2$SCINIT@0x0, $3$SCINIT@0x0; read by CHECKSCCOND@0x5, SYSTEM3@0x468. |
| `0x273ad` | section_kinds | high | investigation | When it is looked for, by section. Set by SCINIT@0x5, $1$SCINIT@0x5, $2$SCINIT@0x5, $3$SCINIT@0x5; read by ALLMAP@0x4e, CHECKSCCOND@0x1a, HOME@0x1b73. Values: 1 Before the town map, 2 On going home, 3 Points spent on a unit (home_flags), 4 Never: a section, a place or a battle leads to it, 5 A talk at home, as a unit's affection grows, 6 After the town map, about a child, 7 The town map of the ending. |
| `0x27b7d` | section_flags_needed | high | investigation | The flags + 1 that have to be set, by section. Set by SCINIT@0x19, $1$SCINIT@0x14, $2$SCINIT@0x14, $3$SCINIT@0x14; read by CHECKSCCOND@0x4c. |
| `0x2b9fd` | section_flags_excluded | high | investigation | The flags + 1 that must not be set, by section. Set by SCINIT@0xa, $1$SCINIT@0x1e, $2$SCINIT@0x1e, $3$SCINIT@0x1e; read by CHECKSCCOND@0xa5. |
| `0x2d93d` | section_chances | high | investigation | Its chance in per cent, 0 for always, by section. Set by SCINIT@0x122f, $1$SCINIT@0x154, $2$SCINIT@0x154, $3$SCINIT@0x154; read by CHECKSCCOND@0xe1. |
| `0x2e10d` | section_places_won | high | investigation | places_won it asks for, by section. No section uses it. Read by CHECKSCCOND@0x109. |
| `0x2e8dd` | section_money | high | investigation | money it asks for, by section. Set by SCINIT@0x1b26, $1$SCINIT@0x262, $2$SCINIT@0x262, $3$SCINIT@0x262; read by CHECKSCCOND@0x12c. |
| `0x2f0ad` | section_children | high | investigation | children it asks for, by section. Set by SCINIT@0x226; read by CHECKSCCOND@0x14f. |
| `0x2f87d` | section_units_needed | high | investigation | 1 for each unit that has to be there, by section and unit. Set by SCINIT@0x21fc, $1$SCINIT@0x23, $2$SCINIT@0x23, $3$SCINIT@0x23; read by CHECKSCCOND@0x188. |
| `0x605bd` | section_units | high | investigation | The unit it is about, by section. Set by SCINIT@0x2206; read by ALLMAP@0x76, CHECKSCCOND@0x1d7, HOME@0x1b81. |
| `0x60d8d` | section_affections | high | investigation | That unit's affection it asks for, by section. Set by SCINIT@0x220b; read by CHECKSCCOND@0x214. |
| `0x6155d` | section_fights | high | investigation | That unit's battles it asks for, by section. No section uses it. Read by CHECKSCCOND@0x23e. |
| `0x61d2d` | section_places | high | investigation | The place of the ending's map that leads to it, by section. Set by ALLMAP@0x63, SCINIT@0x1fae; read by ALLMAP@0x14f. |
| `0x624ff` | animation_x | high | investigation | How far a clip is moved, by animation. Set by BTANINIT2@0xc0; read by ANIME@0xc49. |
| `0x626f3` | animation_y | high | investigation | The same downwards, by animation. Set by BTANINIT2@0xa, $2$BTANINIT2@0xa; read by ANIME@0xc70. |
| `0x628e7` | animation_clips | high | investigation | Up to five clips, by animation. Set by BTANINIT2@0x0, ANIME@0xab0, $1$BTANINIT2@0x0, $2$BTANINIT2@0x0 and 1 more script; read by ANIME@0x46a. |
| `0x62adb` | animation_starts | high | investigation | The frame each begins at, by animation. Set by BTANINIT2@0x5, $1$BTANINIT2@0x5, $2$BTANINIT2@0x5, $3$BTANINIT2@0x5; read by ANIME@0x505. |
| `0x62ccf` | animation_shake_starts | high | investigation | The frame the picture begins to shake at, by animation. Set by BTANINIT2@0x34, $1$BTANINIT2@0x14, $2$BTANINIT2@0x34, $3$BTANINIT2@0x14; read by ANIME@0x548. |
| `0x62d33` | animation_shake_lengths | high | investigation | How long it shakes, by animation. Set by BTANINIT2@0x39, $1$BTANINIT2@0x19, $2$BTANINIT2@0x39, $3$BTANINIT2@0x19; read by ANIME@0x55d. |
| `0x62d97` | clip_pictures | high | investigation | The sheet of a clip, by clip. Set by BTANINIT@0x0, $1$BTANINIT@0x0, $2$BTANINIT@0x0, $3$BTANINIT@0x0; read by ANIME@0x47a. |
| `0x62f8b` | clip_kinds | med | investigation | How it is drawn, by clip. Set by BTANINIT@0x5, $1$BTANINIT@0x5, $2$BTANINIT@0x5, $3$BTANINIT@0x5; read by ANIME@0xcba. |
| `0x6317f` | clip_columns | high | investigation | The columns of the sheet, by clip. Set by BTANINIT@0xa, $1$BTANINIT@0xa, $2$BTANINIT@0xa, $3$BTANINIT@0xa; read by ANIME@0xbc0. |
| `0x63373` | clip_rows | high | investigation | Its rows, by clip. Set by BTANINIT@0xf, $1$BTANINIT@0xf, $2$BTANINIT@0xf, $3$BTANINIT@0xf; read by ANIME@0xbd3. |
| `0x63567` | clip_lengths | high | investigation | How many frames it runs, by clip. Set by BTANINIT@0x14, $1$BTANINIT@0x14, $2$BTANINIT@0x14, $3$BTANINIT@0x14; read by ANIME@0x510. |
| `0x6375b` | clip_frames | high | investigation | The cell of the sheet each frame shows, by clip. Set by BTANINIT@0x19, $1$BTANINIT@0x19, $2$BTANINIT@0x19, $3$BTANINIT@0x19; read by ANIME@0xb9e. |
| `0x6faab` | clip_opacities | high | investigation | How solid it is in each frame, by clip. Set by BTANINIT@0x1e, $1$BTANINIT@0x1e, $2$BTANINIT@0x1e, $3$BTANINIT@0x1e; read by ANIME@0xc97. |
| `0x7bdfb` | clip_sounds | high | investigation | Up to two sounds, by clip. Set by BTANINIT@0x23, ANIME@0x4ca, $1$BTANINIT@0x23, $2$BTANINIT@0x23 and 1 more script; read by ANIME@0x4b8. |
| `0x7c1e3` | clip_sound_frames | high | investigation | The frames they come at, by clip. Set by BTANINIT@0x28, $1$BTANINIT@0x28, $2$BTANINIT@0x28, $3$BTANINIT@0x28; read by ANIME@0xaf9. |
| `0x7c5cb` | help_pictures | med | investigation | The figure beside them, by entry. Set by OPINIT@0x0; read by CONFIG@0x2a09, GAMESTART@0x9e2. |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | What SYSTEM3 runs next, once a pass of its loop. Any other number stops the game with 不正な実行モード. Set by ALLMAP@0x389, BTL@0x8cee, GAMESTART@0xb28, HOME@0x8f and 69 more scripts; read by ALLMAP@0x312, BUNKI@0x39, CALLBACK_LOAD@0xa, CALLBACK_SETTING@0x5 and 7 more scripts. Values: 1 A scene: story_section's, 2 The town map (ALLMAP), 4 A battle (BTL), 5 The hero's home (HOME). |
| `0x6a7` | save_page | med | investigation | The page of slots SAVE showed last: twelve of five slots, the last two for the automatic saves. Kept in the shared profile. Set by SAVE@0xa6; read by SAVE@0x21b. |
| `0x6ab` | scene_script_id | high | investigation | The script of the scene SYSTEM3 is about to run, section_scripts of story_section. Set by SYSTEM3@0x46f, TITLE@0x742; read by SYSTEM3@0x474, TITLE@0x745. |
| `0x6ad` | window_picture | high | investigation | The picture of the message window and its buttons: SYSTEM3 sets SO001. Set by SYSTEM3@0xf3; read by HOME@0x20a4, MENU@0x4c5, RELOAD@0x104, SYSTEM3@0x187. |
| `0x6ae` | scene_number_shown | low | investigation | A number each scene writes as it begins. Nothing reads it. Set by SC0000@0x9c5a, SC0010@0x9c5a, SC0020@0x9c5a, SC0030@0x9c5a and 58 more scripts. |
| `0x6af` | window_colour | high | investigation | The colour of the message window: 1336450 blue, 6901377 purple, 1842725 black. Kept in the shared profile. Set by CONFIG@0x1043, INITCONFIG@0x32, LOADCONFIG@0xf; read by BUNKI@0x213, CONFIG@0x1048, GAMESTART@0x94f, HISTORY@0xbf9 and 6 more scripts. |
| `0x6b0` | inset_order | high | investigation | The order the three pictures are drawn in. Set by SYSTEM3@0x3ec, HOSOKU@0x2ea, SC0000@0x9a29, SC0010@0x9a29 and 62 more scripts; read by CALLBACK_LOAD@0x2b3, CALLBACK_SETTING@0x111, CALLBACK_WINDOW@0x122, ECA@0x1c7 and 116 more scripts. |
| `0x75c` | balloon_anchors | med | investigation | Where the balloon sits at the portrait, balloon_kind_anchors. Set by SETEM@0x32, SC0000@0xa46f, SC0030@0x9f98, SC0040@0xb517 and 55 more scripts; read by FANIME@0x4db. |
| `0x764` | balloon_sounds | high | investigation | The sound it makes. Set by SETEM@0x58; read by FANIME@0x801. |
| `0x76c` | background_kind | med | investigation | What lies behind a scene's figures. Set by GAMECLEAR@0x0, SYSTEM3@0x257, HOSOKU@0x155, SC0000@0x9894 and 104 more scripts; read by CALLBACK_LOAD@0x85, CALLBACK_SETTING@0x6c, CALLBACK_WINDOW@0x7d, ECA@0x122 and 119 more scripts. Values: 0 The place's picture, or none, 1 The event picture, 2 Black, 3 White. |
| `0x779` | scene_label | med | investigation | The label a scene goes on at, where the script gives it one instead of scene_entry_label. Read by SC0000@0x97f0, SC0010@0x97f0, SC0020@0x97f0, SC0030@0x97f0 and 100 more scripts. |
| `0xfc1` | scene_entry_label | med | investigation | The label a scene's script begins at: 0 for its first page, another for a section that shares a script with others. Set by ALLMAP@0x38e, GAMESTART@0xb2d, HOME@0x94, TITLE@0x76d and 62 more scripts; read by SC0000@0x97d6, SC0010@0x97d6, SC0020@0x97d6, SC0030@0x97d6 and 58 more scripts. |
| `0x1028` | text_style | med | investigation | The style the text is drawn in; a page keeps it here while it uses another. Set by ALLMAP@0x190e, BTL@0x858d, BUNKI@0x28, CALLBACK_LOAD@0x5 and 73 more scripts; read by ALLMAP@0x18ef, BTL@0x856e, BUNKI@0x3, CONFIG@0x29a0 and 72 more scripts. |
| `0x1029` | speaker | med | investigation | The unit that speaks, whose name and face the window shows. Set by SYSTEM3@0x240, HOSOKU@0x13e, SC0000@0x987d, SC0010@0x987d and 106 more scripts; read by CALLBACK_LOAD@0xf3, CALLBACK_SETTING@0x3f4, CALLBACK_WINDOW@0x405, ECA@0x4aa and 117 more scripts. |
| `0x1032` | shown_voice_units | med | investigation | portrait_units of the picture shown. Set by SETCA@0x5f; read by SC0000@0x9f14, SC0010@0x9f86, SC0030@0x9ff3, SC0040@0x9ff3 and 91 more scripts. |
| `0x1075` | loop_sound | high | investigation | The sound that is repeated behind a scene; CALLBACK_LOAD starts it again after a load. Set by CALLBACK_LOAD@0x1ca, CONFIG@0xdfc, SYSTEM3@0x635, HOSOKU@0x503 and 87 more scripts; read by CALLBACK_LOAD@0x1c3, CONFIG@0xdf5. |
| `0x1079` | fill_colour | med | investigation | The colour CALLBACK_LOAD fills the background with after a load. Set by SC0000@0x1c13b, SC0060@0x1776a, SC0070@0x1efc9, SC0080@0xbe4f and 9 more scripts; read by CALLBACK_LOAD@0xe6, SC0000@0x1c140, SC0060@0x1776f, SC0070@0x1efce and 10 more scripts. |
| `0x107b` | section_after_win | high | investigation | The section that follows a won battle. The scene before the battle may set it, otherwise map_sections does. Set by SC0000@0x17037, SC0020@0xa18b, SC0310@0x11c93, SC0320@0xe74f and 21 more scripts; read by BTL@0x8ce2. |
| `0x107c` | section_after_loss | high | investigation | The section that follows a lost battle. -1 asks whether to try again (CONTINUE). Set by SC0000@0x1703e, SC0020@0xa190, SC0310@0x11c9a, SC0320@0xe756 and 21 more scripts; read by BTL@0x8c07. |
| `0x107d` | section_after_third | low | investigation | A third result's section. No battle has a third result. Set by SC0000@0x17045, SC0020@0xa19c, SC0310@0x11ca1, SC0320@0xe75d and 21 more scripts. |
| `0x107f` | party_fighters | high | investigation | The people taken into the battle, up to five: units. Set by BTL@0x1b9, CHECKCHSTATE@0xaf, SETORDER@0x87a; read by SETORDER@0xcb3, ALLMAP@0xdb3, BTL@0x69e, CHECKCHSTATE@0x8c and 3 more scripts. |
| `0x1084` | party_partners | high | investigation | The child each of them takes along, 0 for none: units. Set by BTL@0x1c0, CHECKCHSTATE@0xde, SETORDER@0x88d; read by ALLMAP@0xdd8, BTL@0x2c76, CHECKCHSTATE@0xbb, SAVE@0xdc9 and 1 more script. |
| `0x108b` | place_chosen | high | investigation | The place chosen on the town map: AMINIT's row, 1 to 22 (1 is the hero's home, 2 the school, 50 the battle that starts at home). Set by ALLMAP@0xa4b, HOME@0x6b, INIT@0xa and 2 more scripts; read by ALLMAP@0xa50, BTL@0x1ab, CONTINUE@0x19, HOME@0x5d and 24 more scripts. |
| `0x108c` | place_level | high | investigation | Which of the place's five battles, 1 to 5. Set by ALLMAP@0xaed, BTL@0x8cdb, HOME@0xbc, INIT@0xf and 2 more scripts; read by BTL@0x1ef, PAUSE@0x147, READYGO@0x8d, SC0000@0x17029 and 21 more scripts. |
| `0x10f6` | battle_map | high | investigation | The battle: MPINIT's row, place x 5 + place_level. Set by BTL@0x146, SC0000@0x17029, SC0020@0xa186, SC0310@0x11c85 and 22 more scripts; read by BTL@0x131, PAUSE@0x17b, READYGO@0x0, RESULT@0x8 and 26 more scripts. |
| `0x147f` | difficulty | high | investigation | The difficulty GAMESTART asks for. Set by GAMESTART@0x535; read by ALLMAP@0xcf8, BTL@0x6e6, SAVE@0xce9, SETADVFLAG@0x90 and 1 more script. Values: 0 簡単, 1 通常, 2 難しい. |
| `0x1480` | battle_control | high | investigation | How a battle is played. Kept in the shared profile. Set by CONFIG@0x1252, INITCONFIG@0x3a, LOADCONFIG@0x12; read by BTL@0xe48, CONFIG@0x1257, INITCONFIG@0x3f. Values: 0 The keyboard or the pad, 1 The mouse. |
| `0x1487` | map_refresh | med | investigation | What ALLMAP has to draw again as it comes back. Set by ALLMAP@0x32d, SC0000@0x9c90, SC0010@0x9c74; read by ALLMAP@0xa4. |
| `0x1488` | party_order | high | investigation | The order the pairs fight in: places in party_fighters. Set by BTL@0x1dd, SETORDER@0x2ee7; read by BTL@0x697, RESULT@0x3f, VERSUS@0x3. |
| `0x1490` | place_picture | high | investigation | The background's picture, which RELOAD loads again after a load. Set by SC0000@0x9ce9, SC0010@0x9c94, SC0020@0x9ca6, SC0030@0x9cd5 and 65 more scripts; read by RELOAD@0x37. |
| `0x1491` | event_picture | high | investigation | The event picture. ENTRYCG marks it as seen in the gallery. Set by CONTINUE@0x3c9, SC0000@0x12462, SC0030@0x1714d, SC0040@0x26510 and 57 more scripts; read by CONTINUE@0x3ce, ENTRYCG@0x28, RELOAD@0x16, SAVE@0xbe7. |
| `0x1492` | inset_pictures | high | investigation | The three pictures laid over the background, by picture. Set by SC0000@0x11ab4, SC0020@0x9dce, SC0040@0x1ce70, SC0050@0x16b45 and 31 more scripts; read by RELOAD@0x7c. |
| `0x1495` | effect_picture | med | investigation | A picture of an effect, which RELOAD loads again. Set by SC0000@0x208dc, SC0030@0x16a6e, SC0040@0x25dec, SC0050@0x14c40 and 26 more scripts; read by RELOAD@0xb5. |
| `0x1496` | portraits | high | investigation | The portrait at each of the four places: a picture, 0 for none. Set by SC0000@0xa356, SC0010@0x9d61, SC0030@0x9da2, SC0040@0x9e2e and 60 more scripts; read by RELOAD@0x141. |
| `0x149a` | balloons | high | investigation | The balloon over each portrait: a picture, 0 for none. Set by SC0000@0xa440, SC0030@0x9f69, SC0040@0xb4e8, SC0050@0xa149 and 54 more scripts; read by RELOAD@0x19c. |
| `0x149e` | home_unit | high | investigation | The unit chosen at HOME. Set by ALLMAP@0xac6, HOME@0x1145, TITLE@0x7ea, SC0500@0x10831 and 20 more scripts; read by CHECKSCCOND@0x1ff, HOME@0x28. |
| `0x1b7a` | pad_buttons | high | investigation | The pad's button for each of six keys, which SYSTEM3 maps at the start. Kept in the shared profile. Set by INITCONFIG@0x62, LOADCONFIG@0x21, CONFIG@0x1776; read by CONFIG@0xd9f, INITCONFIG@0x80, SYSTEM3@0x128. |
| `0x2355` | save_mode | high | investigation | What SAVE was opened for. Set by MENU@0x3d7, TITLE@0x46c, HOSOKU00@0x5644, SC0000@0x5644 and 106 more scripts; read by SAVE@0x342. Values: 0 To save, 1 To load. |
| `0x2356` | portrait_asked | high | investigation | The place of the portrait SETCA, SETEM, ECA and the effects are asked about, 0 to 3. Set by RELOAD@0x186, SC0000@0xa016, SC0010@0x9d96, SC0030@0x9dd7 and 61 more scripts; read by ECA@0x1b, ECA01@0x5, ECA02@0x5, ECA03@0x5 and 22 more scripts. |
| `0x2358` | history_text | med | investigation | What step_text_history gives first for the page looked at. Set by SYSTEM3@0x1ff, HOSOKU@0xfd, HOSOKU00@0x5628, SC0000@0x5628 and 107 more scripts. |
| `0x2359` | history_group | med | investigation | The group of text to draw again for it. Set by SYSTEM3@0x204, HOSOKU@0x102, HOSOKU00@0x5628, SC0000@0x5628 and 107 more scripts; read by HOSOKU00@0x5634, SC0000@0x5634, SC0010@0x5634, SC0020@0x5634 and 104 more scripts. |
| `0x2368` | picture_asked | high | investigation | The picture SETCA or SETEM looks up. Set by RELOAD@0x181, SC0000@0xa002, SC0010@0x9d82, SC0030@0x9dc3 and 61 more scripts; read by SETCA@0x28, SETEM@0x24. |
| `0x2513` | choice_default | med | investigation | The answer a right click gives. Set by BUNKI@0xb2e, GAMECLEAR@0x34a, SETORDER@0xcec, TITLE@0x52a and 7 more scripts; read by TITLE@0x550. |
| `0x25ec` | question_default | low | investigation | A setting of SBUNKI that nothing reads. Set by SAVE@0x8fa, SBUNKI@0xab3, HOSOKU@0x56d. |
| `0x2792` | scene_search_kind | high | investigation | Which of section_kinds SCJUMP or CHECKSCCOND looks for. Set by ALLMAP@0x10e, HOME@0x1b51; read by ALLMAP@0x137, CHECKSCCOND@0x21, HOME@0x1b7a, SCJUMP@0x0. Values: 1 Before the town map, 2 On going home, 5 A talk with a unit at home, 6 After the town map, about a child, 7 The town map of the ending. |
| `0xbe5d` | recollection_script | high | investigation | The script ENTRYSP marks as seen. Set by SC0000@0x166bb, SC0030@0x1700e, SC0040@0x2638f, SC0050@0x1c1fe and 27 more scripts; read by ENTRYSP@0x28. |
| `0xbf9e` | extra_scripts | high | investigation | The scripts of the extra talks HOSOKU lists: 0 the game's own, 1 to 3 one for each append. Set by INIT2@0x45, HOSOKU@0x22, $1$AUTORUN@0x57, $2$AUTORUN@0x5c and 1 more script; read by HOSOKU@0x342. |
| `0xbfa8` | test_labels | low | investigation | The developers' list of scenes: the label. INIT2 fills it for one test script. Set by INIT2@0x4a; read by SC0010@0xa5d7. |
| `0xbfb2` | test_sections | low | investigation | The developers' list of scenes: the section. Set by INIT2@0x4f; read by SC0010@0xa5ea. |
| `0xbfc0` | story_section | high | investigation | The section of the story mode 1 shows, SCINIT's row. What sets it sets system_mode 1 and scene_entry_label too. Set by ALLMAP@0x393, BTL@0x8ce9, GAMESTART@0xb32, HOME@0x99 and 63 more scripts; read by SYSTEM3@0x452, SC0000@0x9c61, SC0010@0x9c61, SC0020@0x9c64 and 57 more scripts. |
| `0xbfc1` | battle_fighter | high | investigation | The place of the unit BTL, a skill or an animation is working on. Set by BTL@0x702, ST001@0x0, ST007@0x0, ST013@0x0 and 12 more scripts; read by ANIME@0x21, BTL@0x70a, SK001@0x0, SK002@0x1c and 69 more scripts. |
| `0xbfc2` | battle_item_taker | high | investigation | The place of the unit that has just taken an item. Set by BTL@0x628e; read by BTL@0x62cd. |
| `0xe4ad` | floor_script | high | investigation | The script with the field's grounds (FL…). Set by MP001@0x0, MP002@0x0, MP006@0x0, MP007@0x0 and 58 more scripts; read by BTL@0x2d3. |
| `0xe4ae` | floor_picture | high | investigation | The picture of the field. Set by FL001@0x0, FL002@0x0, FL006@0x0, FL007@0x0 and 58 more scripts; read by BTL@0x6723. |
| `0xe4af` | floor_back_picture | med | investigation | The picture that shows through it, whole or in the rectangles of moving grounds. Set by FL001@0x5, FL002@0x5, FL006@0x5, FL007@0x5 and 58 more scripts; read by BTL@0x6728. |
| `0xe4b0` | object_sheet | med | investigation | The sheet its objects are cut from. Set by FL001@0xa, FL002@0xa, FL006@0xa, FL007@0xa and 58 more scripts; read by BTL@0x672d. |
| `0xe4b1` | item_sheet | high | investigation | The sheet the items are cut from, 5576 where the field names none. Set by BTL@0x2e4, FL001@0xf, FL002@0xf, FL006@0xf and 59 more scripts; read by BTL@0x2d6. |
| `0xe4b2` | small_map_picture | high | investigation | The small map of the field, 5577 where the field names none. Set by BTL@0x2f7, FL001@0x14, FL002@0x14, FL006@0x14 and 59 more scripts; read by BTL@0x2e9. |
| `0x21f49` | battle_item_near | med | investigation | The item whose distance from a unit BTL is working out. Set by BTL@0x554c; read by BTL@0x5551. |
| `0x2258a` | skill_running | high | investigation | The skill SKILL, its scripts and ANIME work on. Set by BTL@0x26ab, ST001@0x5, ST007@0x5, ST013@0x5 and 12 more scripts; read by ANIME@0x9c, BTL@0x26b0, SK002@0x7, SK003@0x7 and 44 more scripts. |
| `0x26bdc` | scene_candidate | high | investigation | The section CHECKSCCOND is asked about. Set by ALLMAP@0x113, HOME@0x1b56; read by ALLMAP@0x11b, CHECKSCCOND@0x5, HOME@0x1b5e. |
| `0x624fd` | animation_shown | high | investigation | The animation ANIME shows, skill_animations of the skill. Set by ANIME@0x443; read by ANIME@0x46a. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x78d` | story_flags | high | investigation | The flags of the story, 0 or 1. Flag s is 1 once section s was shown. 900: a battle was lost. 901: this play began after a won one. 902 and 903: the first one and two of the three rival schools are beaten. 906: a place was chosen since the last map. 907 to 914 and 919: a child is there. 915: any child is. 916 to 918: the difficulty, set as a play begins. 999: the extra scenario is on. The tables name a flag by its number + 1, because 0 there stands for none. Set by TITLE@0x759, ALLMAP@0x504, BTL@0x8c02, GAMESTART@0x53a and 61 more scripts; read by SETADVFLAG@0x5a, ALLMAP@0x341, CHECKCHSTATE@0x52, CHECKSCCOND@0x70 and 25 more scripts. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | slot_titles | high | investigation | place_title of a save slot, by slot. Kept in the shared profile. Set by ALLMAP@0xcdb, SAVE@0xccc; read by ALLMAP@0xce7, SAVE@0xcd8. |
| `GS 0x65` | place_title | high | investigation | The name a save slot shows: the place or the scene's title. Set by ALLMAP@0x51a, HOME@0x18c, SC0000@0x9c99, SC0010@0x9c7d and 98 more scripts; read by ALLMAP@0xce2, SAVE@0xcd3. |
| `GS 0x67` | choice_texts | high | investigation | The answers BUNKI shows, by place. Set by GAMECLEAR@0x332, SETORDER@0xcf3, TITLE@0x55c, SC0000@0x16625 and 6 more scripts; read by BUNKI@0xfc. |
| `GS 0x7b` | choice_lines | high | investigation | The lines above them. Set by TITLE@0x531; read by BUNKI@0x581. |
| `GS 0x143` | choice_title | high | investigation | The question BUNKI asks. Set by BUNKI@0xb1f, SETORDER@0xce7, TITLE@0x525, SC0010@0xa5ae; read by BUNKI@0x125. |
| `GS 0x144` | question_texts | high | investigation | The buttons SBUNKI shows. Set by SAVE@0x910, HOSOKU@0x553; read by SBUNKI@0xae. |
| `GS 0x14e` | question_lines | high | investigation | Its lines of text. Read by SBUNKI@0x533. |
| `GS 0x1b2` | question_title | high | investigation | Its title. Set by SAVE@0x8f5, SBUNKI@0xaa4; read by SBUNKI@0xd7. |
| `GS 0x1b3` | extra_titles | high | investigation | Their titles. The first is unset; the appends set theirs. Set by $1$AUTORUN@0x52, $2$AUTORUN@0x57, $3$AUTORUN@0x5c; read by HOSOKU@0x561. |
| `GS 0x1bd` | test_titles | low | investigation | The developers' list of scenes: the title. Set by INIT2@0x54; read by SC0010@0xa631. |
| `GS 0x1c7` | place_names | high | investigation | A place's name, by place. Set by AMINIT@0x0, $1$AMINIT@0x0, $2$AMINIT@0x0, $3$AMINIT@0x0; read by ALLMAP@0x1924. |
| `GS 0x22b` | map_names | high | investigation | A battle's name, by battle_map. Set by MPINIT@0xa, $1$MPINIT@0x14, $2$MPINIT@0x14, $3$MPINIT@0x14; read by ALLMAP@0x19cd. |
| `GS 0x357` | unit_names | high | investigation | A unit's name, by unit. Set by EBINIT@0x2d, $1$EBINIT@0x2d, $2$EBINIT@0x2d, $3$EBINIT@0x2d; read by BTL@0x8642. |
| `GS 0x54b` | unit_titles | high | investigation | What stands before the name, by unit. Set by EBINIT@0x32, $1$EBINIT@0x32, $2$EBINIT@0x32, $3$EBINIT@0x32. |
| `GS 0x73f` | item_names | high | investigation | An item's name, by item. Set by ITINIT@0x28; read by BTL@0x8595. |
| `GS 0x7a3` | skill_texts | high | investigation | The skill's name and two lines about it, by skill. Set by SKINIT@0x19, $1$SKINIT@0x19, $2$SKINIT@0x19, $3$SKINIT@0x19; read by STATUS@0x161e. |
| `GS 0xd7f` | training_texts | high | investigation | What the unit says at home, three lines for each of its activities, by unit. 0 to 2 the training, 3 to 5 and 6 to 8 the two that spend points on it. Set by TRINIT@0xbe, $1$TRINIT@0xc3, $2$TRINIT@0xe1, $3$TRINIT@0xe1; read by HOME@0x2e38. |
| `GS 0x1103` | help_texts | med | investigation | Three lines of help about a button of CONFIG and GAMESTART, by entry. Set by OPINIT@0xa; read by CONFIG@0x29cd, GAMESTART@0x9a6. |
| `GS 0x1be` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1bf` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1c0` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1c1` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1c2` | — | med | auto-shape | string-table (written by INIT2) |
| `GS 0x1c8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1c9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1ca` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1cb` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1cc` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1cd` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1ce` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1cf` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d0` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d1` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d2` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d3` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d4` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d5` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d6` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d7` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d8` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1d9` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x1da` | — | med | auto-shape | string-table (written by AMINIT) |
| `GS 0x231` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x236` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x23b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x23c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x240` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x241` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x242` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x245` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x246` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x247` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x24a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x24b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x24c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x24f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x250` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x251` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x254` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x255` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x256` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x257` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x259` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x25a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x25e` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x25f` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x260` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x261` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x262` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x263` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x264` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x268` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x269` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x26a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x26d` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x272` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x277` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x278` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x279` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x27a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x27b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x27c` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x281` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x286` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x28b` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x326` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x327` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x328` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x329` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x32a` | — | med | auto-shape | string-table (written by MPINIT) |
| `GS 0x358` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x359` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x35a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x35b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x35c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x35e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x35f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x360` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x361` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x362` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x36f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x370` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x371` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x37e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x37f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x380` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x381` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x382` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x383` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x384` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x385` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x386` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x387` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x388` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x389` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x38f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x390` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x391` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x392` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x393` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x394` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x395` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3cb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3df` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3ee` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x3ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x400` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x401` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x402` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x403` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x405` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x406` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x407` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x408` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x409` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x40f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x416` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x417` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x419` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x420` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x421` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x422` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x423` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x424` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x425` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x42f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x430` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x431` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x432` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x433` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x434` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x435` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x436` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x437` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x438` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x43e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x43f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x440` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x441` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x442` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x443` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x444` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x445` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x446` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x448` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x449` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x44c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x451` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x452` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x453` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x454` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x455` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x456` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x457` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x458` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x459` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x45f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x460` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x461` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x54c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x54d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x54e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x54f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x550` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x552` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x553` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x554` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x555` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x556` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x55f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x560` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x561` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x562` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x563` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x564` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x565` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x572` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x573` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x574` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x575` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x576` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x577` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x578` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x579` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x57f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x580` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x581` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x582` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x583` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x584` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x585` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x586` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x587` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x588` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x589` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5b0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5b1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5b2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ba` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5bb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5bc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5bd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5be` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5bf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5c9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ca` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ce` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5cf` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5d9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5da` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5db` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5dc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5dd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5de` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e8` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5e9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ea` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ec` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ed` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ef` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f0` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f1` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f2` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f3` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f4` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f5` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f6` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f7` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5f9` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5fa` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5fb` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5fc` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5fd` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5fe` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x5ff` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x600` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x601` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x602` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x603` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x60a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x60b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x60d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x614` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x615` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x616` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x617` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x618` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x619` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x61e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x61f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x620` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x621` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x622` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x623` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x624` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x625` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x626` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x627` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x628` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x629` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x62a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x62b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x62c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x632` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x633` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x634` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x635` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x636` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x637` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x638` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x639` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x63a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x63c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x63d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x63e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x63f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x640` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x645` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x646` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x647` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x648` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x649` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x64f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x650` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x651` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x652` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x653` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x654` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x655` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x740` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x741` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x742` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x743` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x744` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x745` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x746` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x747` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x748` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x749` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x74f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x750` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x751` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x752` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x753` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x754` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x755` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x756` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x757` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x759` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x75a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x75b` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x75d` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x75e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x75f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x761` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x762` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x763` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x765` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x766` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x767` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76e` | — | med | auto-shape | string-table (written by ITINIT) |
| `0x76f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x7a6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7a7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7a8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7a9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7aa` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ab` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ac` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ad` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ae` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7af` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7b9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ba` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7bb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7bc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7bd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7be` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7bf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c3` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c4` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c5` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c6` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c7` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c8` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7c9` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ca` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7cb` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7cc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7cd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7ce` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7cf` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7d0` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7d1` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7d2` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7dc` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7dd` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x7de` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x83c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x83d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x83f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x840` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x842` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x843` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x845` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x846` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x848` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x849` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x84b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x84c` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x84d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x84e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x84f` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x851` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x852` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x854` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x855` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x856` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x857` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x858` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x85a` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x85b` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x85d` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x85e` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x860` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0x861` | — | med | auto-shape | string-table (written by SKINIT) |
| `GS 0xd88` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd89` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd91` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd92` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd9a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd9b` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd9d` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xd9e` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda0` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda1` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda3` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda4` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda6` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda7` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xda9` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdaa` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdac` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdad` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdaf` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdb0` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdb2` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdb3` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdc7` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdc8` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdca` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdcb` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdcd` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdce` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd0` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd1` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd3` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd4` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd6` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd7` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdd9` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xdda` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xddc` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xddd` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xddf` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde0` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde2` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde3` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde5` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde6` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde8` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xde9` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe33` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe34` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe36` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe37` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe39` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe3a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe3c` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe3d` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe3f` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe40` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe42` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe43` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe45` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe46` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe69` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xe6a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf41` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf42` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf44` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf47` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf4a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf4b` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf4d` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf50` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf53` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf54` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf56` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf59` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf5c` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf5d` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf5f` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf62` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf65` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf66` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf68` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf6b` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf6e` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf6f` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf71` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf74` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf77` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf78` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf7a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf7d` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf80` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf81` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf83` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf86` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf89` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf8a` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf8c` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xf8f` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfa4` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfa5` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfa7` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfaa` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfad` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfae` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfb0` | — | med | auto-shape | string-table (written by TRINIT) |
| `GS 0xfb3` | — | med | auto-shape | string-table (written by TRINIT) |
| `0x1106` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1107` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1109` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x110a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x110c` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x110f` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1110` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1112` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1113` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1115` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1116` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1117` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1118` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1119` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x111a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x111b` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x111c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x111e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x111f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1121` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1122` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1124` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1125` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1127` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1128` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x112a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x112b` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x112d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x112e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1136` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1137` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1139` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x113a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x113c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x113d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x113f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1140` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1142` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1143` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1145` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1146` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1148` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1149` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x114b` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x114c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x114e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x114f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1151` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1152` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1154` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1155` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1157` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1158` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x115a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x115b` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x115d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x115e` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1160` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1161` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1163` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1164` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1165` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1166` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1167` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1168` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1169` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x116a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x116c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x116d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x116f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1170` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1172` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1173` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1175` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1176` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1178` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1179` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x117b` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x117c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x117d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x117e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x117f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1181` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1182` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1184` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1185` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1187` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1188` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x118a` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x118b` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x118d` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x118e` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1190` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1191` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1193` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1194` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1196` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1197` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x1199` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x119a` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x119c` | — | med | auto-shape | string-table (written by OPINIT) |
| `0x119d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x119f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a0` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a2` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a3` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a5` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a6` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a8` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11a9` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11ab` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11ae` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11b1` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11b4` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11b7` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11ba` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11bb` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11bd` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11c0` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11c3` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11c6` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11c9` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11ca` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11cb` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11cc` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x11cd` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x135e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1361` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1364` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1367` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x136a` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x136d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1370` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1371` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1373` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1376` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1377` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1379` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x137c` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x137d` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x137e` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x137f` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1382` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1383` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1385` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1386` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1388` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x1389` | — | med | auto-shape | string-table (written by OPINIT) |
| `GS 0x138a` | — | med | auto-shape | string-table (written by OPINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1` | choice_closing | high | investigation | Which way the animation of a question's window or of MENU runs. Set by BUNKI@0x664, MENU@0x18, MENUMOVE@0x116, SBUNKI@0x616; read by BUNKIMOVE@0x92, MENUMOVE@0x11, SBUNKIMOVE@0x92. Values: 0 It opens, 1 It closes. |
| `0x2` | settings_initialized | high | investigation | 1 once the first start has stored the settings' defaults (INITCONFIG). Kept in the shared profile. Set by CALLBACK_LOAD@0x74, SYSTEM3@0xd8; read by CALLBACK_LOAD@0x77, SYSTEM3@0xdb. |
| `0x6a8` | questions_shown | high | investigation | 1 asks before a save, a load or a battle. Kept in the shared profile. Set by CONFIG@0xf21, INITCONFIG@0x0, LOADCONFIG@0x0; read by CONFIG@0xf26, INITCONFIG@0x5, SAVE@0x8ab, SETORDER@0xcd9. |
| `0x6aa` | autosave_wanted | high | investigation | 1 makes ALLMAP save by itself, into slot 51 + autosave_next. Set by ALLMAP@0xc83, BTL@0x8cf3, SC0460@0xb477, SC0470@0xc8f2 and 2 more scripts; read by ALLMAP@0xc78. |
| `0x769` | portraits_move | high | investigation | 1 lets portraits blink and speak (FANIME). Set by SYSTEM3@0x43a, HOSOKU@0x338, SC0000@0x9a77, SC0010@0x9a77 and 62 more scripts; read by CALLBACK_LOAD@0x162, CALLBACK_WINDOW@0x5d, GAMECLEAR@0x1a2, MENUMOVE2@0x5 and 110 more scripts. |
| `0x76b` | place_shown | high | investigation | 1 while the picture of the place is the background. Set by GAMECLEAR@0x5, SYSTEM3@0x261, HOSOKU@0x15f, SC0000@0x989e and 104 more scripts; read by CALLBACK_LOAD@0x24f, CALLBACK_SETTING@0xad, CALLBACK_WINDOW@0xbe, ECA@0x163 and 119 more scripts. |
| `0x76d` | insets_shown | high | investigation | 1 while the picture is shown. Set by GAMECLEAR@0x1f, SYSTEM3@0x26e, HOSOKU@0x16c, SC0000@0x98ab and 97 more scripts; read by CALLBACK_LOAD@0x2bf, CALLBACK_SETTING@0x11d, CALLBACK_WINDOW@0x12e, ECA@0x1d3 and 117 more scripts. |
| `0x770` | event_picture_shown | high | investigation | 1 while the event picture is shown. Set by GAMECLEAR@0x55, SYSTEM3@0x2a4, HOSOKU@0x1a2, SC0000@0x98e1 and 104 more scripts; read by CALLBACK_LOAD@0x329, CALLBACK_SETTING@0x187, CALLBACK_WINDOW@0x198, ECA@0x23d and 117 more scripts. |
| `0x771` | portraits_shown | high | investigation | 1 while the portrait is shown. Set by GAMECLEAR@0x5d, SYSTEM3@0x2ac, ECA@0x76, HOSOKU@0x1aa and 104 more scripts; read by CALLBACK_LOAD@0x360, CALLBACK_SETTING@0x1be, CALLBACK_WINDOW@0x1cf, ECA@0x274 and 118 more scripts. |
| `0x775` | balloons_shown | high | investigation | 1 while the balloon over the portrait is shown. Set by CALLBACK_WINDOW@0x80c, GAMECLEAR@0x4a5, MENUMOVE2@0xfb2, SLIDEEC@0x118 and 110 more scripts; read by CALLBACK_WINDOW@0x805, GAMECLEAR@0x49e, MENUMOVE2@0xfab, SLIDEEC@0x111 and 111 more scripts. |
| `0x77a` | window_shown | high | investigation | 1 while the message window is shown. Set by GAMECLEAR@0x225, SAVE@0xc9a, SYSTEM3@0x3fb, HOSOKU@0x2f9 and 109 more scripts; read by BUNKI@0x9d, CALLBACK_LOAD@0x573, CALLBACK_SETTING@0x4e, CALLBACK_WINDOW@0x3e2 and 119 more scripts. |
| `0x77b` | window_bar_shown | med | investigation | 1 while the bar of buttons under the window is open. Set by CALLBACK_LOAD@0x126, GAMECLEAR@0x220, MENUMOVE2@0x817, SYSTEM3@0x1e1 and 65 more scripts; read by MENUMOVE2@0x4a, HOSOKU00@0x6e, SC0000@0x6e, SC0010@0x6e and 105 more scripts. |
| `0x77c` | fades_off | high | investigation | 1 changes the screen without fading. Kept in the shared profile. Set by CONFIG@0xf53, INITCONFIG@0x8, LOADCONFIG@0x3; read by CONFIG@0x868, GAMECLEAR@0x1d7, GAMESTART@0x66, HISTORY@0xb06 and 121 more scripts. |
| `0x77f` | window_redraw | med | investigation | Not 0 while the window is being drawn again. Set by SYSTEM3@0x1e6, HOSOKU@0xe4, HOSOKU00@0x116c, SC0000@0x116c and 107 more scripts; read by CALLBACK_LOAD@0x611, CALLBACK_SETTING@0x46f, CALLBACK_WINDOW@0x480, ECA@0x525 and 116 more scripts. |
| `0x780` | cursor_nudge | med | investigation | Which way the scene moves the cursor by a pixel, so that the button under it is noticed. Set by SYSTEM3@0x1f5, HOSOKU@0xf3, HOSOKU00@0x119f, SC0000@0x119f and 107 more scripts; read by HOSOKU00@0x1185, SC0000@0x1185, SC0010@0x1185, SC0020@0x1185 and 104 more scripts. |
| `0x783` | window_buttons_lit | high | investigation | 1 lights a button of the bar, by button. Set by CALLBACK_SETTING@0x26, CALLBACK_WINDOW@0x30, MENUMOVE2@0x10, SYSTEM3@0x213 and 110 more scripts; read by CALLBACK_LOAD@0x61b, CALLBACK_SETTING@0x479, CALLBACK_WINDOW@0x48a, ECA@0x52f and 116 more scripts. |
| `0xfc2` | voice_continues | med | investigation | 1 lets the voice go on through the scene's next page; the page clears it. Set by GAMECLEAR@0x1bc, HOSOKU00@0x97d8, SC0000@0x9d12, SC0010@0x9cbd and 106 more scripts; read by GAMECLEAR@0x1ad, HOSOKU00@0x97c9, SC0000@0x9d03, SC0010@0x9cae and 106 more scripts. |
| `0x102a` | portraits_drawn | med | investigation | 1 once the portrait stands on the picture without its moving parts. Set by CALLBACK_LOAD@0x146, GAMECLEAR@0x62, HIDEWIN@0x84, SLIDE@0x204 and 115 more scripts; read by FANIME@0x52. |
| `0x102e` | balloons_running | high | investigation | 1 while the balloon runs through its frames. Set by GAMECLEAR@0x2d9, HOSOKU00@0x9867, SC0000@0x9ee9, SC0010@0x9f5b and 104 more scripts; read by FANIME@0xc2. |
| `0x1036` | portraits_speaking | high | investigation | Above 0 while the portrait's mouth moves. Set by SYSTEM3@0x23b, HOSOKU@0x139, SC0000@0x9878, SC0010@0x9878 and 106 more scripts; read by FANIME@0xec. |
| `0x106a` | menu_buttons_enabled | high | investigation | Which of MENU's buttons answer, by button. Set by ALLMAP@0xa, BTL@0x0, HOME@0x182, MENU@0x83; read by MENU@0x2d6, MENUMOVE@0x9b. |
| `0x1072` | game_cleared | high | investigation | 1 once the game was won: GAMESTART then offers what a play can begin with. Kept in the shared profile. Set by GAMECLEAR@0x406, GAMESTART@0x4; read by GAMECLEAR@0x40b, GAMESTART@0xa. |
| `0x1073` | carry_over_stored | high | investigation | 1 once GAMECLEAR has stored the points, the units and what was spent on them, for a new play. Kept in the shared profile. Set by GAMECLEAR@0x2ee, GAMESTART@0x7; read by GAMECLEAR@0x2f1, GAMESTART@0x20. |
| `0x1078` | choice_cursor_moves | med | investigation | 1 would move the cursor to the first answer of a question. No script sets it. Read by BUNKI@0x70d, BUNKIMOVE@0x27c, SBUNKI@0x6bf, SBUNKIMOVE@0x27c. |
| `0x107a` | balloons_kept | med | investigation | 1 lets the balloons start again on the next page instead of ending. Set by GAMECLEAR@0x2e3, HOSOKU00@0x9871, SC0000@0x9ef3, SC0010@0x9f65 and 104 more scripts; read by GAMECLEAR@0x2d2, HOSOKU00@0x9860, SC0000@0x9ee2, SC0010@0x9f54 and 104 more scripts. |
| `0x1481` | battle_displays | high | investigation | What a battle shows: bit 0 the units' portraits, bit 1 the small map, bit 2 the pictures a second. Kept in the shared profile. Set by CONFIG@0x1356, INITCONFIG@0x4a, LOADCONFIG@0x18; read by BTL@0x377f, CONFIG@0x135b, INITCONFIG@0x4f. |
| `0x1483` | cut_ins_shown | high | investigation | 1 shows the picture and the animation of a skill. Kept in the shared profile. Set by CONFIG@0x13ba, INITCONFIG@0x52, LOADCONFIG@0x1b; read by ANIME@0x80, CONFIG@0x13bf, INITCONFIG@0x57. |
| `0x1484` | balloon_setting | high | investigation | エモーション演出: bit 0 shows the speech balloons, bit 1 lets them sound. Kept in the shared profile. Set by CONFIG@0xf85, INITCONFIG@0x10, LOADCONFIG@0x6; read by CONFIG@0xf8f, FANIME@0x4cd, INITCONFIG@0x1a. |
| `0x1485` | voice_balloon_setting | high | investigation | Bit 0 shows a balloon over the one who speaks, while the voice plays. Kept in the shared profile. Set by CONFIG@0xfdf, INITCONFIG@0x1d, LOADCONFIG@0x9; read by CONFIG@0xfe4, FANIME@0xde, INITCONFIG@0x22. |
| `0x1486` | place_name_setting | high | investigation | Bit 1 leaves out the place's name as a background appears. Bit 0 lets a click end an effect; no page changes it. Kept in the shared profile. Set by CONFIG@0x1011, INITCONFIG@0x25, LOADCONFIG@0xc; read by CONFIG@0x1016, ECA01@0x57, ECA02@0x57, ECA03@0x57 and 10 more scripts. |
| `0x148f` | battle_saved | med | investigation | 1 once BTL has kept save 0, from which CONTINUE begins a lost battle again. Set by ALLMAP@0x0, BTL@0x21d; read by BTL@0x20f, SAVE@0xdfc. |
| `0x149f` | home_mode | high | investigation | What HOME is doing: bit 0 training, bit 1 the visit that leads to a child, bit 2 a talk, bit 16 a unit is being chosen, bit 17 the battle of place 50 was won. Set by ALLMAP@0xacb, BTL@0x8d22, HOME@0x7e, TITLE@0x7ef and 21 more scripts; read by CHECKSCCOND@0x1f1, HOME@0x13. |
| `0x1b13` | home_entered | med | investigation | 1 once HOME has shown its first page in this visit. Set by HOME@0x130; read by HOME@0x5. |
| `0x1b14` | ending_map | med | investigation | 1 makes ALLMAP the ending's map, whose places lead to the sections of kind 7. Set by SC0380@0x2498c; read by ALLMAP@0x2a. |
| `0x1b79` | extra_scene_running | med | investigation | 1 while HOSOKU or STAFF runs a scene of theirs: its background is then the page's own. Set by HOSOKU@0xa3, STAFF@0x9822; read by CALLBACK_LOAD@0x26c, CALLBACK_SETTING@0xca, CALLBACK_WINDOW@0xdb, ECA@0x180 and 117 more scripts. |
| `0x235d` | window_drawing | med | investigation | 1 while the window is being drawn, which keeps a second drawing out. Set by CALLBACK_LOAD@0x209, CALLBACK_SETTING@0x67, CALLBACK_WINDOW@0x78, ECA@0x11d and 116 more scripts; read by CALLBACK_LOAD@0x1ff, CALLBACK_SETTING@0x5d, CALLBACK_WINDOW@0x6e, ECA@0x113 and 116 more scripts. |
| `0x235e` | portrait_drawing | med | investigation | The same for FANIME. Set by FANIME@0x15; read by FANIME@0xe. |
| `0x235f` | effect_skipped | med | investigation | 1 once a click has ended the effect. Set by ECA01@0x120, ECA02@0x120, ECA03@0x194, ECA04@0x140 and 114 more scripts; read by ECA@0x0, SLIDECA@0x28, SLIDEEC@0x1f. |
| `0x236a` | event_picture_scrolls | med | investigation | 1 when the event picture is larger than the screen, so that hiding the message window lets the player scroll it (HIDEWIN). Set by HIDEWIN@0x310, SC0000@0x12609, SC0030@0x172f4, SC0040@0x266b7 and 57 more scripts; read by CALLBACK_LOAD@0x223, CALLBACK_SETTING@0x81, CALLBACK_WINDOW@0x92, ECA@0x137 and 117 more scripts. |
| `0x236b` | page_turn_pending | low | investigation | 1 while a scene leaves its page to the menu. Set by GAMECLEAR@0xa, SYSTEM3@0x25c, HOSOKU@0x15a, SC0000@0x9899 and 104 more scripts; read by HOSOKU00@0x9729, SC0000@0x9729, SC0010@0x9729, SC0020@0x9729 and 104 more scripts. |
| `0x2514` | choice_flags | med | investigation | How BUNKI's window behaves. Set by BUNKI@0x32, GAMECLEAR@0x32d, SETORDER@0xd3b, TITLE@0x6fd and 7 more scripts; read by BUNKI@0x32, BUNKIMOVE@0x1e, SAVE@0xc87. |
| `0x25ed` | question_flags | med | investigation | How SBUNKI's window behaves. Set by SAVE@0x8e2, SBUNKI@0xaba, HOSOKU@0x594; read by SBUNKI@0x12e, SBUNKIMOVE@0x1e. |
| `0x277e` | extras_open | med | investigation | 1 while ROOM is open: the talks of the extras then have no save and load buttons under the window. Set by ROOM@0x0; read by CALLBACK_LOAD@0x5b9, CALLBACK_SETTING@0x417, CALLBACK_WINDOW@0x428, ECA@0x4cd and 117 more scripts. |
| `0x2780` | window_redraw_held | med | investigation | 1 keeps CALLBACK_WINDOW and CALLBACK_SETTING from drawing the window. Set by CALLBACK_LOAD@0x15d, CALLBACK_WINDOW@0x58, GAMECLEAR@0x19d, MENUMOVE2@0x0 and 110 more scripts; read by CALLBACK_SETTING@0x19, CALLBACK_WINDOW@0x1e. |
| `0xc030` | opening_state | med | investigation | 1 once the opening of the field (ST…) is over. Set by ANIME@0xd45, BTL@0xb0d, ST001@0xf7, ST007@0x135 and 29 more scripts; read by BTL@0xb1c. |
| `0x7c6f7` | section_asked | med | investigation | The developers' switch: 1 makes a scene ask for the label to begin at, and keeps SYSTEM3 from looking the script up. The dead debugging menu of TITLE sets it. Set by TITLE@0x738, SC0000@0x980c, SC0010@0x980c, SC0020@0x980c and 59 more scripts; read by SYSTEM3@0x444, SC0000@0x97be, SC0010@0x97be, SC0020@0x97be and 59 more scripts. |
| `0x7c6f8` | debug_play | med | investigation | The developers' switch: 1 gives HOME every unit and 999 points, and a battle its test keys. The dead debugging menu of TITLE sets it. Set by TITLE@0x782; read by BTL@0xe5, HOME@0x135. |
| `0x7c6fa` | appends_loaded | high | investigation | The append packages this start has loaded, a bit each: 1, 2 and 3. Each append's AUTORUN sets its own. Set by $1$AUTORUN@0x0, $2$AUTORUN@0x0, $3$AUTORUN@0x0; read by ALLMAP@0xdfc, SAVE@0xded. |
| `0x7c6fc` | page_redraw | med | investigation | 1 once the engine's settings or window have changed, so that a page draws itself again. Set by ALLMAP@0x11b4, BTL@0x6b2c, CALLBACK_SETTING@0x13, CALLBACK_WINDOW@0x18 and 13 more scripts; read by CONFIG@0x903, GAMESTART@0x9f, HISTORY@0x127, MENU@0xde and 5 more scripts. |
| `0x7c6fd` | window_changed | med | investigation | 1 once the window was switched between the full screen and a window. Set by ALLMAP@0x1175, BTL@0x6b10, CALLBACK_WINDOW@0x13, CONFIG@0x1e1a and 13 more scripts; read by ALLMAP@0x11ba, BTL@0x6b32, CONFIG@0x1e13, CONTINUE@0x3e8 and 13 more scripts. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1103` | — | med | auto-shape | record-table[stride 3] |
