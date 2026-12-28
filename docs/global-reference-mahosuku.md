<!-- DO NOT EDIT -- generated from vm-map/globals-mahosuku.toml by tools/globals_build.py --build -->
# Global Variable Reference — mahosuku (generated)

294 globals (179 curated, 115 auto shape-inferred). Source of truth: `vm-map/globals-mahosuku.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### item[100]

Built by: `boot`.

ITINIT's items keyed by id, 1 to 24: 1 to 8 for a battle, 9 to 16 for the training, 17 to 24 accessories. What an item does is in BTL, TRAIN and SETSTAR, by its id.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | item_names | `GS 0x98` | `string[100]` | |
| texts | item_texts | `GS 0xfc` | `string[100][3]` | |
| kind | item_kinds | `0x9641` | `int[100]` | |
| level_bonuses | item_level_bonuses | `0x96a5` | `int[100][3]` | |
| animations | item_animations | `0x97d1` | `int[100][2]` | `animation` (0 names record 0) |

### combatant[30]

Built by: `boot`.

EBINIT's combatants keyed by id: 1 is フローラ as she begins, 2 to 21 her enemies in the order of the story. battle_enemy picks one.

| field | global | address | type | refers to |
|---|---|---|---|---|
| name | combatant_names | `GS 0x7a` | `string[30]` | |
| pictures | combatant_pictures | `0xcdb` | `int[30][3]` | |
| background | combatant_backgrounds | `0xd35` | `int[30]` | |
| cut_in | combatant_cut_ins | `0xd53` | `int[30]` | |
| cut_in_voice | combatant_cut_in_voices | `0xd71` | `int[30]` | |
| balloons | combatant_balloons | `0xd8f` | `int[30]` | |
| levels | combatant_levels | `0xdad` | `int[30][3]` | |
| affinities | combatant_affinities | `0xe07` | `int[30][3]` | |
| attack_animations | combatant_animations | `0xe61` | `int[30][15]` | `animation` (0 names record 0) |
| colour_weights | combatant_colour_weights | `0x1023` | `int[30][3]` | |
| special_animation | combatant_special_animations | `0x107d` | `int[30]` | `animation` (0 names record 0) |
| special_damage | combatant_special_damages | `0x109b` | `int[30]` | |
| attack_seconds | combatant_attack_seconds | `0x10b9` | `int[30]` | |
| routine | combatant_routines | `0x10d7` | `int[30]` | `routine` (0 names record 0) |
| items | combatant_items | `0x10f5` | `int[30][10]` | `item` (0 names record 0) |
| time_limit | combatant_time_limits | `0x1221` | `int[30]` | |

### routine[30]

Built by: `boot`.

RTINIT's routines keyed by id, 1 to 20, up to twenty steps each. RTN goes through the steps from the first and stops at one without an action.

| field | global | address | type |
|---|---|---|---|
| actions | routine_actions | `0x462b` | `int[30][20]` |
| chances | routine_chances | `0x4883` | `int[30][20]` |
| values_a | routine_values_a | `0x4adb` | `int[30][20]` |
| values_b | routine_values_b | `0x4d33` | `int[30][20]` |
| values_c | routine_values_c | `0x4f8b` | `int[30][20]` |
| flags_needed | routine_flags_needed | `0x5693` | `int[30][20]` |
| flags_excluded | routine_flags_excluded | `0x58eb` | `int[30][20]` |

### roulette[36]

Built by: `boot`.

ROINIT's roulettes, ten cells each: 0 to 35 by the level, the other side's affinity and the stars spent (roulette_cells).

| field | global | address | type |
|---|---|---|---|
| cells | roulette_cells | `0x98a2` | `int[36][10]` |

### battle_line[1000]

Built by: `boot`.

BAINIT's lines keyed by number, 1 to 594. BTL takes the first one that fits, so a line put after another that fits as well is never said.

| field | global | address | type | refers to |
|---|---|---|---|---|
| event | battle_line_events | `0x5ba7` | `int[1000]` | |
| actor | battle_line_actors | `0x5f8f` | `int[1000]` | `combatant` (0 names record 0) |
| target | battle_line_targets | `0x6377` | `int[1000]` | `combatant` (0 names record 0) |
| star_limits | battle_line_star_limits | `0x675f` | `int[1000][2]` | |
| colour | battle_line_colours | `0x6f2f` | `int[1000]` | |
| result | battle_line_results | `0x7317` | `int[1000]` | |
| item | battle_line_items | `0x76ff` | `int[1000]` | `item` (0 names record 0) |
| special | battle_line_specials | `0x7ae7` | `int[1000]` | |
| balloons | battle_line_balloons | `0x7ecf` | `int[1000][4]` | |
| voices | battle_line_voices | `0x8e6f` | `int[1000][2]` | |

### animation[1000]

Built by: `boot`.

BTANINIT2's animations keyed by number: up to three clips of BTANINIT, each with the frame it begins at and how far it is moved.

| field | global | address | type |
|---|---|---|---|
| clips | battle_animation_clips | `0x29dd` | `int[1000][3]` |
| starts | battle_animation_starts | `0x3595` | `int[1000][3]` |
| x | battle_animation_x | `0x126d` | `int[1000][3]` |
| y | battle_animation_y | `0x1e25` | `int[1000][3]` |

### gallery_picture[1000]

Built by: `boot`.

CGINIT's pictures of CGMODE keyed by place, 1 to 164.

| field | global | address | type |
|---|---|---|---|
| pictures | gallery_pictures | `0x9a1f` | `int[1000][2]` |
| page | gallery_pages | `0xa1ef` | `int[1000]` |
| set | gallery_sets | `0xa5d7` | `int[1000]` |
| order | gallery_orders | `0xa9bf` | `int[1000]` |

### clip[3]

Built by: `animation_shown`.

The clips of the animation shown (battle_animation), one for each layer. BTANINIT fills them, and BTL has emptied them before.

| field | global | address | type |
|---|---|---|---|
| picture | clip_pictures | `0x414d` | `int[3]` |
| kind | clip_kinds | `0x4150` | `int[3]` |
| columns | clip_columns | `0x4153` | `int[3]` |
| rows | clip_rows | `0x4156` | `int[3]` |
| length | clip_lengths | `0x4159` | `int[3]` |
| x | clip_x | `0x415c` | `int[3][100]` |
| y | clip_y | `0x4288` | `int[3][100]` |
| frames | clip_frames | `0x43b4` | `int[3][100]` |
| opacities | clip_opacities | `0x44e0` | `int[3][100]` |
| sounds | clip_sounds | `0x460c` | `int[3][2]` |
| sound_frames | clip_sound_frames | `0x4612` | `int[3][2]` |
| hits | clip_hits | `0x4618` | `int[3][5]` |

### Scope animation_shown

Ids 1 to 999. A data file reaches each table below as `animation_shown.<id>.<name>.<record>` and not by its own name (data patches spec §6.2).

The animation shown, by battle_animation. BTANINIT fills one clip for each layer.

| name | table |
|---|---|
| clip | clip |

## choice-output

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0xcba` | choice_result | high | investigation | The value of the line chosen in BUNKI, HOSOKUSELECT or STAFFSELECT. Set by BUNKI@0x175, HOSOKUSELECT@0x0, STAFFSELECT@0x0; read by BUNKI@0xd67, GAMECLEAR@0x241, GAMESTART@0x1f9, HOSOKU@0x3118 and 40 more scripts. |
| `0xcbb` | choice_values | high | investigation | What choice_result becomes for each line. Set by GAMECLEAR@0x1e7, GAMESTART@0x19f, HOSOKU@0x30d4, STAFF@0x30d4 and 37 more scripts; read by BUNKI@0x897. |
| `0xcc9` | slot_question_result | high | investigation | The line chosen, from 0. Set by SBUNKI@0x95; read by SAVE@0x496, SBUNKI@0x8d0. |
| `0x989e` | battle_result | high | investigation | How the battle ended. The next section asks for it. Set by BTL@0x5bc; read by BTL@0x1536, SC020@0x1dfb7, SC060@0x1a3dd. Values: 0 Won, 1 Lost, 2 The time ran out (DRAW). |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x6ae` | portrait_x | high | investigation | The left edge of the first portrait. Its lower edge is the screen's. Set by SC000@0x435e, SC020@0x39ee, SC040@0x3bd4, SC060@0x3a7d and 14 more scripts; read by BUNKI@0xed2, CALLBACK_LOAD@0x256, CALLBACK_SETTING@0xfa, CALLBACK_TEXT@0x2fa and 44 more scripts. |
| `0x6af` | portrait_width | high | investigation | Its width. Read by BUNKI@0xed2, CALLBACK_LOAD@0x256, CALLBACK_SETTING@0xfa, CALLBACK_TEXT@0x2fa and 44 more scripts. |
| `0x6b0` | portrait_height | high | investigation | Its height. Read by BUNKI@0xecb, CALLBACK_LOAD@0x24f, CALLBACK_SETTING@0xf3, CALLBACK_TEXT@0x2f3 and 44 more scripts. |
| `0x6b1` | portrait_2_x | high | investigation | The left edge of the second portrait. Set by SC000@0x4640, SC020@0x983f, SC040@0x885c, SC060@0x3f49 and 13 more scripts; read by BUNKI@0xe90, CALLBACK_LOAD@0x214, CALLBACK_SETTING@0xb8, CALLBACK_TEXT@0x2b8 and 44 more scripts. |
| `0x6b2` | portrait_2_width | high | investigation | Its width. Read by BUNKI@0xe90, CALLBACK_LOAD@0x214, CALLBACK_SETTING@0xb8, CALLBACK_TEXT@0x2b8 and 44 more scripts. |
| `0x6b3` | portrait_2_height | high | investigation | Its height. Read by BUNKI@0xe89, CALLBACK_LOAD@0x20d, CALLBACK_SETTING@0xb1, CALLBACK_TEXT@0x2b1 and 44 more scripts. |
| `0x6b4` | portrait_3_x | high | investigation | The left edge of the third portrait. Set by SC000@0x4666, SC020@0x9865, SC040@0x8882, SC060@0x3f6f and 13 more scripts; read by BUNKI@0xeb1, CALLBACK_LOAD@0x235, CALLBACK_SETTING@0xd9, CALLBACK_TEXT@0x2d9 and 44 more scripts. |
| `0x6b5` | portrait_3_width | high | investigation | Its width. Read by BUNKI@0xeb1, CALLBACK_LOAD@0x235, CALLBACK_SETTING@0xd9, CALLBACK_TEXT@0x2d9 and 44 more scripts. |
| `0x6b6` | portrait_3_height | high | investigation | Its height. Read by BUNKI@0xeaa, CALLBACK_LOAD@0x22e, CALLBACK_SETTING@0xd2, CALLBACK_TEXT@0x2d2 and 44 more scripts. |
| `0x6dc` | scene_scratch | med | investigation | A cell the scenes put an answer into that they need no more: a picture's third value, the LABEL of section_asked. Read by STAFF@0x3a9c, SC000@0x34fb, SC020@0x34fb, SC040@0x34fb and 33 more scripts. |
| `0x6e1` | window_transparency | high | investigation | The message window's transparency, 0 (solid) to 16, as op get-message-window-alpha gives it. Set by BUNKI@0xf06, CALLBACK_LOAD@0x28a, CALLBACK_SETTING@0x12e, CALLBACK_TEXT@0x32e and 44 more scripts; read by BUNKI@0xf09, CALLBACK_LOAD@0x28d, CALLBACK_SETTING@0x131, CALLBACK_TEXT@0x331 and 44 more scripts. |
| `0x6e5` | pointer_x | med | investigation | Where the pointer is, read for pointer_nudge. Set by HOSOKU@0x3558, STAFF@0x3558, SYSTEM3@0x181 and 1 more script; read by HOSOKU@0x566, STAFF@0x566, SC000@0x566, SC020@0x566 and 34 more scripts. |
| `0x6e6` | pointer_y | med | investigation | The same, down. Set by HOSOKU@0x355d, STAFF@0x355d, SYSTEM3@0x186 and 1 more script; read by HOSOKU@0x566, STAFF@0x566, SC000@0x566, SC020@0x566 and 34 more scripts. |
| `0xb41` | section_loop | med | investigation | -1 lets a chapter's script look for its section once more instead of ending. Everything that sets it sets 0. Set by BTL@0x3c61, SC000@0x1aad1, SC020@0xe23f, SC040@0x4ada and 11 more scripts; read by SC000@0x34e5, SC020@0x34e5, SC040@0x34e5, SC060@0x34e5 and 12 more scripts. |
| `0xb49` | unread_setting | low | investigation | A setting SYSTEM3 keeps at 40 and nothing reads. Kept in the shared profile. Set by SYSTEM3@0x62; read by SYSTEM3@0x8e. |
| `0xb4d` | levels | high | investigation | フローラ's level in each colour, 1 to 20: 0 紅蓮 (red), 1 翡翠 (green), 2 紺碧 (blue). INIT takes them from combatant 1. The training raises them; an incense (items 14 to 16) can carry one past 20, but what is used stops there. Set by INIT@0x0, GAMESTART@0x229, TRAIN@0x770; read by TRAIN@0x7c4, GAMECLEAR@0x26c, SETENP@0x27, SETSTAR@0x29 and 1 more script. |
| `0xb50` | level_changes | med | investigation | A change of each level that is not her own. No script of this version sets one. Read by SETENP@0x2e, SETSTAR@0x30, STATUS@0x3cd. |
| `0xb53` | affections | high | investigation | How close クロイツ is to each of the heroines, by character: 0 a dream, 1 クロイツ, 2 フローラ, 3 ティーア, 4 マリア, 5 リカ, 6 ミーツ, 7 アンジェラ. A scene adds 5. The chapters from SC080 on ask for 20 to 45, and SC180 for 30 and the right flags to give a heroine her own section. Set by SC020@0xa15d, SC040@0x576d, SC060@0x16172, SC080@0xc9b7 and 5 more scripts; read by SC020@0xa15d, SC040@0x576d, SC060@0x16172, SC080@0xc9b7 and 6 more scripts. |
| `0xc83` | music_volume | high | investigation | The share of the music's volume a scene asked for, in percent; 100 is the whole, 0 silence or a scene that never asked. Set by CALLBACK_LOAD@0x15d, TRAIN@0x9cc, SC000@0x3737, SC020@0x4489 and 20 more scripts; read by CALLBACK_LOAD@0x11b. |
| `0xcb1` | text_view_direction | high | investigation | Which way the player last moved through the text shown before, -1 or 1, as op query-current-text-redraw gives it; 0 while the page's own text is shown. The window's buttons do nothing while it is not 0. Set by BUNKI@0xf3c, CALLBACK_LOAD@0x2c0, CALLBACK_SETTING@0x164, CALLBACK_TEXT@0x364 and 45 more scripts; read by BUNKI@0xf43, CALLBACK_LOAD@0x2c7, CALLBACK_SETTING@0x16b, CALLBACK_TEXT@0x36b and 44 more scripts. |
| `0xcb4` | quick_save_state | high | investigation | What the engine said about slot 0: 0 when it holds a save, or when saving it worked. Set by BUNKI@0xbc0, CALLBACK_LOAD@0x611, CALLBACK_SETTING@0x4b5, CALLBACK_TEXT@0x6b5 and 44 more scripts; read by BUNKI@0x12a0, CALLBACK_LOAD@0x624, CALLBACK_SETTING@0x4c8, CALLBACK_TEXT@0x6c8 and 44 more scripts. |
| `0xcb5` | quick_save_scratch | med | investigation | Takes the seven other answers about slot 0, which nobody needs. Set by BUNKI@0x128d, CALLBACK_LOAD@0x611, CALLBACK_SETTING@0x4b5, CALLBACK_TEXT@0x6b5 and 44 more scripts. |
| `0xcb7` | event_picture_y | high | investigation | The first row of the event picture shown. The hidden window lets the player scroll a taller one by 5 (HIDEWIN). Set by HIDEWIN@0x124, STAFF@0x3ab8, SC000@0x3793, SC020@0x66e8 and 32 more scripts; read by BUNKI@0xe26, CALLBACK_LOAD@0x1aa, CALLBACK_SETTING@0x4e, CALLBACK_TEXT@0x24e and 45 more scripts. |
| `0xcb9` | choice_count | high | investigation | How many lines choice_texts holds. BUNKI clears it as it ends. Set by BUNKI@0xdda, GAMECLEAR@0x1f3, GAMESTART@0x1ab, HOSOKU@0x30e0 and 38 more scripts; read by BUNKI@0xa7, BUNKIMOVE@0x0, GAMECLEAR@0x1db, GAMESTART@0x193 and 39 more scripts. |
| `0xcc5` | choice_mode | high | investigation | How BUNKI shows the choice, as bits: 0 leaves out its SAVE and Q-SAVE buttons, 1 puts it in the middle of the screen, 2 lets the right button take the last line, 3 puts it into the upper right corner, 4 at choice_x and choice_y, 5 opens and 6 closes it without the movement, 7 leaves out the sound of the choice. BUNKI sets bit 16 while the choice waits, and SAVE then keeps the message window with the save. Set by BUNKI@0x7a, GAMECLEAR@0x1d6, GAMESTART@0x18e, HOSOKU@0x3106 and 38 more scripts; read by BUNKI@0x7a, BUNKIMOVE@0x55, SAVE@0x820. |
| `0xcc6` | choice_x | med | investigation | The left edge of the choice's window under bit 4 of choice_mode. No script sets it. Read by BUNKI@0x25d, BUNKIMOVE@0xf1. |
| `0xcc7` | choice_y | med | investigation | Its upper edge. Read by BUNKI@0x262, BUNKIMOVE@0xf6. |
| `0xcc8` | slot_question_count | high | investigation | The same as choice_count for SAVE's questions (SBUNKI). Set by SAVE@0x460, SBUNKI@0x93d; read by SAVE@0x454, SBUNKI@0x9c, SBUNKIMOVE@0x0. |
| `0xcd4` | slot_question_mode | med | investigation | The same as choice_mode for SBUNKI, which has no buttons and no bit 4. Set by SAVE@0x441, SBUNKI@0x95a; read by SBUNKI@0x104, SBUNKIMOVE@0x63. |
| `0x1241` | battle_stars | high | investigation | The stars each side has left, by colour. A side without any has lost. An attack takes one to three of a colour from the attacker, damage takes any. Set by BTL@0x3a7, SETENP@0x111; read by BTL@0x852, RTN_004@0x8a, RTN_005@0x8a, RTN_006@0x30 and 13 more scripts. |
| `0x1247` | battle_max_stars | high | investigation | The stars each side began with: the levels. Set by BTL@0x928, SETENP@0x47; read by BTL@0x9e8, SETENP@0x59. |
| `0x124d` | battle_affinities | high | investigation | How well each side bears a colour: -1 badly, 0, 1 well (combatant_affinities). It picks the other side's roulette. Set by RTN_034@0xab, RTN_035@0x11a, SETENP@0x133; read by BTL@0x94f, RTN_034@0x87. |
| `0x1253` | battle_attack_seconds | high | investigation | The seconds between two attacks of the side (combatant_attack_seconds). Only the enemy's is read. A routine can change it. Set by RTN_031@0x9e, RTN_032@0xd4, RTN_033@0xd4, SETENP@0x146; read by BTL@0x1a9. |
| `0x126c` | battle_animation_frame | high | investigation | Its frame, from 0. Set by BTL@0x3817; read by BTL@0x22f5. |
| `0x4153` | clip_columns | high | investigation | How many frames lie beside each other on the picture. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3635, BTANINIT@0x6b; read by BTL@0x2348. |
| `0x4156` | clip_rows | high | investigation | How many lie below each other. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x363a, BTANINIT@0x77; read by BTL@0x235b. |
| `0x4159` | clip_lengths | high | investigation | How many frames it has. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3657, BTANINIT@0x83; read by BTL@0x377a. |
| `0x4612` | clip_sound_frames | high | investigation | The frame of the clip each begins at, from 1. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3687, BTANINIT@0xf3. |
| `0x4618` | clip_hits | high | investigation | The frames of the clip, from 1, at which the other side loses a star and jerks; 0 for none. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3693, BTANINIT@0x1c2; read by BTL@0x37b0. |
| `0x4627` | routine_result | high | investigation | What the routine has decided so far, as bits: 0 the attack, which ends it, 1 an item (item_chosen), 2 a special action (routine_special). Set by RTN@0x6e, RTN_000@0xd, RTN_001@0x18, RTN_004@0xbc and 16 more scripts; read by RTN@0x1bc, RTN_021@0x0, RTN_022@0x0, RTN_023@0x0 and 8 more scripts. |
| `0x462a` | routine_attack | high | investigation | The attack the routine chose: the number of stars, + 65536 x (colour + 1) where it names a colour. 0 for none. Set by RTN@0x5f, RTN_000@0x8, RTN_001@0x13, RTN_004@0xb5 and 5 more scripts; read by BTL@0x328. |
| `0x9640` | item_amount | high | investigation | How many ADDITEM adds. Set by INIT@0x53, SC020@0xdcdf, SC040@0xe3d2, SC080@0x96e4 and 6 more scripts; read by ADDITEM@0x13. |
| `0x9899` | training_length | high | investigation | How many days the training has. TRAIN puts 30 there if it is 0, counts them down in a cell of its own, and puts 0 there when it ends. Set by TRAIN@0xe; read by TRAIN@0x0. |
| `0x989d` | battle_damage | high | investigation | How many stars the attack takes, 0 to 5. Set by BTL@0x22c; read by BTL@0xc6a. |
| `0x9a0c` | stars | high | investigation | SETSTAR's count of what a level is made of, for the page to draw. Part 0 is the level with the accessory, up to 20; 1 what stays of her own; 2 what a change takes; 3 what a change adds; 4 what the accessory adds. Set by SETSTAR@0x7; read by COUNTSTAR@0x42, ITEM@0x54f, SAVE@0x8e4, SETSTAR@0x5b and 2 more scripts. |
| `0x9a1b` | star_colours_counted | high | investigation | COUNTSTAR adds up the colours whose cell is not 0 (0 紅蓮 (red), 1 翡翠 (green), 2 紺碧 (blue)). SLIDE takes the first cell as the steps of its movement and the second as its direction instead. Set by SC020@0x156ad, SC180@0x3b17, SC240@0x553e, SC280@0x97ce and 1 more script; read by COUNTSTAR@0x0, SLIDE@0x0. |
| `0x9a1e` | stars_counted | high | investigation | COUNTSTAR's answer: the levels of フローラ in the colours asked for, the accessory's among them. SC020 asks for 7, SC180 for 36. Set by COUNTSTAR@0x12; read by COUNTSTAR@0x4d, SC020@0x156bf, SC180@0x3b29, SC240@0x5550 and 1 more script. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x3` | save_chapters | high | investigation | chapter of each slot. Kept in the shared profile. Set by SAVE@0x58a; read by SAVE@0x596. |
| `0x67` | save_covers | high | investigation | scene_cover of each slot. Kept in the shared profile. Set by SAVE@0x5a0; read by SAVE@0x5ac. |
| `0xcb` | save_stars | high | investigation | stars of each slot, colour x 5 + part. Kept in the shared profile. Set by SAVE@0x5d3; read by SAVE@0x5e3. |
| `0xbb9` | item_counts | high | investigation | How many of each item she has. ADDITEM stops at 1 for item 1 and the accessories, at 9 for the others. Set by BTL@0x3c49, ADDITEM@0x5, GAMESTART@0x253, ITEM@0x3da; read by ADDITEM@0xc, GAMECLEAR@0x296, ITEM@0x398. |
| `0xc1d` | item_seen | high | investigation | 1 for each item she ever had. BTL gives item 1 back after a battle by it. Set by ADDITEM@0x6d, GAMESTART@0x25d; read by BTL@0x3c42, GAMECLEAR@0x2a0, ITEM@0x146. |
| `0xc91` | enemies_beaten | high | investigation | 1 for each combatant whose battle ended without a defeat. GAMECLEAR adds them to the shared profile, where a new game reads them. Set by GAMECLEAR@0xb3, BTL@0x1a6b, GAMESTART@0x28; read by BTL@0x21db, GAMECLEAR@0xe8. |
| `0xcdb` | combatant_pictures | high | investigation | Its picture in a battle. By combatant and pose: 0 waiting, 1 acting, 2 hit (or after a miss of its own). Set by EBINIT@0x5; read by BTL@0x1b0d. |
| `0xd35` | combatant_backgrounds | high | investigation | The background of the battle against it. By combatant. Set by EBINIT@0x13d; read by BTL@0x1b01. |
| `0xd53` | combatant_cut_ins | high | investigation | The picture that crosses the screen at a great blow (大成功), at a special action and when item 1 is used. By combatant. Set by EBINIT@0x14; read by BTL@0x33fe. |
| `0xd71` | combatant_cut_in_voices | high | investigation | The voice with its cut-in, or 0. By combatant. Set by EBINIT@0x19; read by BTL@0x3469. |
| `0xd8f` | combatant_balloons | high | investigation | The sheet of its speech balloons, 250 x 130 each and four in a row, which battle_line_balloons counts on. By combatant. Set by EBINIT@0x78, BTL@0x1b79; read by BTL@0x1b6d. |
| `0xdad` | combatant_levels | high | investigation | Its levels, 1 to 20. Row 1 is what フローラ begins with. By combatant and colour: 0 紅蓮 (red), 1 翡翠 (green), 2 紺碧 (blue). Set by EBINIT@0x1e; read by INIT@0x0, SETENP@0xae. |
| `0xe07` | combatant_affinities | high | investigation | How well it bears each colour: -1, 0 or 1. By combatant and colour. Set by EBINIT@0xb4; read by SETENP@0x128. |
| `0xe61` | combatant_animations | high | investigation | The battle_animation of its attacks. By combatant, and by colour x 5 + damage - 1. Set by EBINIT@0x23; read by BTL@0x1088. |
| `0x1023` | combatant_colour_weights | high | investigation | How often it picks each colour where its routine leaves that open. By combatant and colour. Set by EBINIT@0xd4, BTL@0x3cc. |
| `0x107d` | combatant_special_animations | high | investigation | The battle_animation of its special attack. By combatant. Set by EBINIT@0x124; read by BTL@0x278. |
| `0x109b` | combatant_special_damages | high | investigation | The stars its special attack takes. By combatant. Set by EBINIT@0x129, BTL@0x28b. |
| `0x10b9` | combatant_attack_seconds | high | investigation | The seconds between two of its attacks. By combatant. Set by EBINIT@0x12e; read by SETENP@0x154. |
| `0x10d7` | combatant_routines | high | investigation | The routine it goes by. By combatant. Set by EBINIT@0x133; read by RTN@0x7a. |
| `0x10f5` | combatant_items | high | investigation | The items it can use. Row 1 is what フローラ begins with (INIT). By combatant. Set by EBINIT@0x7d; read by INIT@0x31, SETENP@0x163. |
| `0x1221` | combatant_time_limits | high | investigation | The seconds the battle against it lasts at most, or 0 for no limit. By combatant. Set by EBINIT@0x142, BTL@0x33. |
| `0x1255` | battle_items | high | investigation | What the enemy still has (combatant_items); a used one becomes 0. Set by SETENP@0x173, RTN_021@0x93, RTN_022@0xec, RTN_023@0xec and 2 more scripts; read by RTN_021@0x7a, RTN_022@0xd3, RTN_023@0xd3, RTN_024@0x109 and 1 more script. |
| `0x126d` | battle_animation_x | high | investigation | How far right the clip is moved. By animation and layer, three each. Set by BTANINIT2@0x50; read by BTL@0x23dc. |
| `0x1e25` | battle_animation_y | high | investigation | How far down. By animation and layer, three each. Set by BTANINIT2@0x55; read by BTL@0x2400. |
| `0x29dd` | battle_animation_clips | high | investigation | BTANINIT2: the clip on each layer, a number BTANINIT knows; 0 for none. By animation and layer, three each. Set by BTANINIT2@0x0; read by BTANINIT@0x26. |
| `0x3595` | battle_animation_starts | high | investigation | The frame of the animation the clip begins at. By animation and layer, three each. Set by BTANINIT2@0x5, BTL@0x37d7; read by BTL@0x22ea. |
| `0x415c` | clip_x | high | investigation | Where each frame is drawn. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3646; read by BTANINIT@0x8f, BTL@0x23d1. |
| `0x4288` | clip_y | high | investigation | The same, down. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3652; read by BTANINIT@0xa4, BTL@0x23f5. |
| `0x43b4` | clip_frames | high | investigation | The part of the picture each frame shows, from 1; 0 for none. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3663; read by BTANINIT@0xb9, BTL@0x2326. |
| `0x44e0` | clip_opacities | high | investigation | How opaque each frame is, 1 to 16; 0 for 16, too. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x366f; read by BTANINIT@0xce, BTL@0x2419. |
| `0x462b` | routine_actions | high | investigation | RTINIT: what the step does, the number of an RTN script: 1 an attack, 4 and 5 one with a colour, 6 to 9 one that asks for the stars of a side, 21 to 25 an item, 31 to 36 a special action. 0 ends the routine. By routine and step, twenty each. Set by RTINIT@0x0; read by RTN@0xa3. |
| `0x4883` | routine_chances | high | investigation | The chance in percent that the step is tried. By routine and step, twenty each. Set by RTINIT@0x5; read by RTN@0x194. |
| `0x4adb` | routine_values_a | high | investigation | The step's first value: the stars of the attack (1 to 9), the item (21 to 25), the new seconds (31 to 33), or the most stars left (34 to 36). By routine and step, twenty each. Set by RTINIT@0xa; read by RTN_001@0x8, RTN_004@0x0, RTN_005@0x0, RTN_006@0x0 and 14 more scripts. |
| `0x4d33` | routine_values_b | high | investigation | Its second value: the colour + 1 (4, 5, 35), or a number of stars to compare (6 to 9, 22 to 25, 31 to 33). By routine and step, twenty each. Set by RTINIT@0xf; read by RTN_004@0x10, RTN_005@0x10, RTN_006@0x10, RTN_007@0x10 and 10 more scripts. |
| `0x4f8b` | routine_values_c | high | investigation | Its third value: a number of stars of that colour (4, 5), or 2 - the new affinity (35). By routine and step, twenty each. Set by RTINIT@0x37; read by RTN_004@0x22, RTN_005@0x22, RTN_035@0x31. |
| `0x5b43` | routine_actions_used | high | investigation | 1 for an action the enemy will not take again in this battle: 31 to 36 set their own. BTL clears them. By the number of the action. Set by BTL@0x1a, RTN_031@0xaa, RTN_032@0xe0, RTN_033@0xe0 and 3 more scripts; read by RTN@0xdb. |
| `0x5ba7` | battle_line_events | high | investigation | BAINIT's lines, 1 to 594: when it is said. BTL takes the first that fits. By line. Set by BAINIT@0x0; read by BTL@0x16b7. Values: 1 At an attack, 2 At an item, 3 At an enemy's special action. |
| `0x5f8f` | battle_line_actors | high | investigation | The combatant who acts, 0 for any. By line. Set by BAINIT@0x5; read by BTL@0x16d1. |
| `0x6377` | battle_line_targets | high | investigation | The combatant on the other side, 0 for any. By line. Set by BAINIT@0x23; read by BTL@0x1707. |
| `0x675f` | battle_line_star_limits | high | investigation | A side has to have fewer stars than this left, 0 for no limit. BAINIT sets none. By line and side. Read by BTL@0x1789. |
| `0x6f2f` | battle_line_colours | high | investigation | The colour + 1 of the attack, 0 for any. By line. Set by BAINIT@0x28; read by BTL@0x17dd. |
| `0x7317` | battle_line_results | high | investigation | What the roulette gave: 1 to 5 stars, 6 a great blow, 7 a miss, 0 for any. By line. Set by BAINIT@0xa; read by BTL@0x181a. |
| `0x76ff` | battle_line_items | high | investigation | The item used, 0 for any. By line. Set by BAINIT@0x27dd; read by BTL@0x184c. |
| `0x7ae7` | battle_line_specials | high | investigation | The special action (routine_special), 0 for any. BAINIT sets none. By line. Read by BTL@0x187e. |
| `0x7ecf` | battle_line_balloons | high | investigation | The speech balloons shown, a number on the combatant's sheet (combatant_balloons) or 0. Columns 0 and 1 are two places for フローラ's, 2 and 3 two for the enemy's; a line fills at most one of each pair. By line. Set by BAINIT@0xf; read by BTL@0x3b18. |
| `0x8e6f` | battle_line_voices | high | investigation | The voice of each side, or 0. By line and side: 0 フローラ, 1 her enemy. Set by BAINIT@0x14, BTL@0x1915; read by BTL@0x1903. |
| `0x9641` | item_kinds | high | investigation | What it is. By item. Set by ITINIT@0x5; read by ITEM@0x11e, RTN_021@0x23, RTN_022@0x3f, RTN_023@0x3f and 2 more scripts. Values: 1 For a battle (1 to 8), 2 For the training (9 to 16), 3 An accessory (17 to 24). |
| `0x96a5` | item_level_bonuses | high | investigation | What an accessory adds to each level. By item and colour. Set by ITINIT@0x1e0; read by ITEM@0x97b, SETENP@0x3c, SETSTAR@0x3e, STATUS@0x3c2. |
| `0x97d1` | item_animations | high | investigation | The battle_animation of its use. By item and side: 0 フローラ, 1 her enemy. Set by ITINIT@0xa, BTL@0xd53. |
| `0x98a2` | roulette_cells | high | investigation | ROINIT: the ten cells of each roulette: the stars an attack takes, -1 a miss (大失敗), -2 a great blow (大成功), which takes the most there is on the roulette. The row: (level - 1) / 5 x 9 + (the other side's affinity + 1) x 3 + the stars spent - 1. Set by ROINIT@0x0, BTL@0xad9; read by BTL@0xc58. |
| `0x9a1f` | gallery_pictures | high | investigation | CGINIT's pictures, 1 to 164: the picture, and the one SAVE takes for the slot's small picture in its place, or 0. By place. Set by CGINIT@0xf and 1 more script; read by SAVE@0x7be and 1 more script. |
| `0xa1ef` | gallery_pages | high | investigation | The page of CGMODE it is on, 1 to 6. By place. Set by CGINIT@0x0; read by CGMODE@0x51. |
| `0xa5d7` | gallery_sets | high | investigation | The set on the page, 1 to 12. By place. Set by CGINIT@0x5; read by CGMODE@0x5f. |
| `0xa9bf` | gallery_orders | med | investigation | Where in the set it comes. CGMODE goes by the places instead. By place. Set by CGINIT@0xa; read by CGMODE@0x8fd. |
| `0xada7` | gallery_scenes | high | investigation | HLIST: the scripts HMODE runs. By place. Set by HLIST@0x0, HMODE@0x161; read by HMODE@0x14c. |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | system_mode | high | investigation | What SYSTEM3 runs next, once a pass of its loop. BTL and TRAIN set 1 as they end. Any other number stops the game with a message. Set by BTL@0x3c5c, GAMESTART@0x0, HOSOKU@0x34d0, ROOM@0x4c9 and 18 more scripts; read by BUNKI@0x81, CALLBACK_LOAD@0xf, CALLBACK_SETTING@0x5, CALLBACK_TEXT@0x5 and 48 more scripts. Values: 0 The title and the gallery, 1 A chapter (story_section, SCSELECT), 4 A battle (BTL), 5 The training (TRAIN). |
| `0x6a7` | save_page | high | investigation | The page of four slots SAVE shows, 0 to 9. Kept in the shared profile. Set by SAVE@0x1ed; read by SAVE@0x3e7. |
| `0x6a9` | chapter_script_id | high | investigation | The script of the chapter SYSTEM3 runs in mode 1: SCSELECT's list of fifteen (SC000, SC020 ... SC280), by story_section / 20. Set by SCSELECT@0x59; read by SYSTEM3@0x26f. |
| `0x6aa` | frame_picture | high | investigation | The picture on surface 4 behind a scene that shows no other: SYSTEM3 sets 337 on the first start. Kept in the shared profile. Set by CALLBACK_LOAD@0x85, HOSOKU@0x34d5, STAFF@0x34d5, SYSTEM3@0x68; read by CALLBACK_LOAD@0xdc, HOSOKU@0x34f7, STAFF@0x34f7, SYSTEM3@0x9b and 22 more scripts. |
| `0x6ab` | window_picture | high | investigation | The picture of the message window and its buttons, on surface 17: SYSTEM3 sets 338 on the first start. Kept in the shared profile. Set by CALLBACK_LOAD@0x88, SYSTEM3@0x6b; read by CALLBACK_LOAD@0xe1, SYSTEM3@0x9e. |
| `0x6ad` | chapter_script_shown | high | investigation | The chapter script's own id, which it writes as it begins. Nothing reads it. Set by SC000@0x3525, SC020@0x3525, SC040@0x3525, SC060@0x3525 and 12 more scripts. |
| `0x6da` | background_kind | high | investigation | What lies behind a scene's figures. Set by GAMECLEAR@0x0, GAMESTART@0x4a, HOSOKU@0x34ed, STAFF@0x34ed and 37 more scripts; read by BUNKI@0xe11, CALLBACK_LOAD@0x92, CALLBACK_SETTING@0x39, CALLBACK_TEXT@0x239 and 45 more scripts. Values: 0 The picture of the place (place_shown), or frame_picture, 1 The event picture on surface 4 (event_picture), 2 Black, 3 White. |
| `0xb42` | scene_cover | high | investigation | The picture SAVE lays behind a slot saved in this scene: character x 2 + the column of the picture. The character: 0 a dream, 1 クロイツ, 2 フローラ, 3 ティーア, 4 マリア, 5 リカ, 6 ミーツ, 7 アンジェラ, 9 and up others. Set by SC000@0x3d8e, SC020@0x358d, SC040@0x35b7, SC060@0x358d and 10 more scripts; read by SAVE@0x898, SC000@0x3da1, SC020@0x35a0, SC040@0x35ca and 11 more scripts. |
| `0xb43` | chapter | high | investigation | The chapter, 0 (the prologue, SC000) to 14 (SC280). SAVE shows it at a slot. In chapter 0 the message window's STATUS and ITEM buttons are off. Set by SC000@0x352a, SC020@0x352a, SC040@0x352a, SC060@0x352a and 11 more scripts; read by BUNKI@0x1272, CALLBACK_LOAD@0x5f6, CALLBACK_SETTING@0x49a, CALLBACK_TEXT@0x69a and 46 more scripts. |
| `0xb45` | text_style | med | investigation | The set of fonts and colours set last, so that a page sets them only when they change. 2 is the messages'. Set by BUNKI@0x70, HOSOKU@0x363e, ITEM@0x5e2, ROOM@0x48f and 6 more scripts; read by BUNKI@0x4e, HOSOKU@0x361c, ITEM@0x5c6, ROOM@0x46d and 6 more scripts. |
| `0xbb8` | accessory | high | investigation | The accessory she wears (17 to 24), or 0. Set by BTL@0x875, GAMESTART@0x26a, INIT@0xf, ITEM@0x401; read by BTL@0x7fe, GAMECLEAR@0x2ad, ITEM@0xa8, SETENP@0x3c and 2 more scripts. |
| `0xc81` | training_colour | high | investigation | The colour trained last: 0 紅蓮 (red), 1 翡翠 (green), 2 紺碧 (blue). A battle begins with it, too. Set by TRAIN@0x626; read by BTL@0x1f, TRAIN@0x217. |
| `0xc82` | scene_sound | high | investigation | The sound a scene repeats on channel 9, or 0. A loaded save starts it again. Set by CALLBACK_LOAD@0x16a, HOSOKU@0x3541, STAFF@0x3541, SYSTEM3@0x2ca and 28 more scripts; read by CALLBACK_LOAD@0x163. |
| `0xc85` | event_picture | high | investigation | The picture on surface 4 when background_kind is 1. SAVE compares it with gallery_pictures, to put another small picture beside the slot for some of them. Set by STAFF@0x3a6b, SC000@0x3746, SC020@0x669b, SC040@0x7cc1 and 30 more scripts; read by SAVE@0x7c9. |
| `0xcb0` | save_page_mode | high | investigation | How SAVE opens. Set by BUNKI@0xb46, HOSOKU@0x2877, SAVE@0x68e, STAFF@0x2877 and 37 more scripts; read by SAVE@0x418. Values: 0 To save, 1 To load. |
| `0xcb2` | text_view_window | high | investigation | The text box of the message the text view shows, from the same op. Set by BUNKI@0xf3c, CALLBACK_LOAD@0x2c0, CALLBACK_SETTING@0x164, CALLBACK_TEXT@0x364 and 45 more scripts; read by HOSOKU@0x28ae, STAFF@0x28ae, SC000@0x28ae, SC020@0x28ae and 34 more scripts. |
| `0xcb3` | text_view_record | high | investigation | The first record of that message, from the same op. The page hands it on to redraw it. Set by BUNKI@0xf3c, CALLBACK_LOAD@0x2c0, CALLBACK_SETTING@0x164, CALLBACK_TEXT@0x364 and 45 more scripts; read by HOSOKU@0x28ae, STAFF@0x28ae, SC000@0x28ae, SC020@0x28ae and 34 more scripts. |
| `0xcd8` | story_section | high | investigation | The section of the story to show. SCSELECT takes the chapter's script by its twentieth, and that script goes on to the section. A section sets the next one as it ends. 0, set beside a battle, stands for the result: BTL replaces it by battle_result_sections. Set by BTL@0x3c6d, GAMESTART@0x2d5, SC000@0x1aad6, SC020@0xe244 and 12 more scripts; read by SCSELECT@0x4b, SC000@0x3531, SC020@0x3531, SC040@0x3531 and 12 more scripts. |
| `0xcda` | battle_enemy | high | investigation | The combatant フローラ fights in the next battle. Set by SC020@0x18ef1, SC040@0x13835, SC060@0x16150, SC080@0xc995 and 7 more scripts; read by BTL@0x0, SETENP@0x5. |
| `0x123f` | battle_combatants | high | investigation | The combatant on each side: 0 フローラ, 1 her enemy. Set by SETENP@0x0, BTL@0x3c5; read by BTL@0x1b0d, RTN@0x73, SETENP@0x121. |
| `0x1269` | battle_shields | high | investigation | The item that lasts on each side: 7 (防壁の鏡) turns an attack back, 8 (智天使の砂時計) slows the enemy to a fourth for three attacks. 0 for none. Set by SETENP@0x17a, BTL@0xf58; read by BTL@0x20ba, RTN_021@0x48, RTN_022@0x64, RTN_023@0x64 and 2 more scripts. |
| `0x126b` | battle_animation | high | investigation | The animation shown, a row of battle_animation_clips. BTANINIT fills the clips from it. Set by BTL@0x227; read by BTANINIT@0x26, BTL@0x139d. |
| `0x414d` | clip_pictures | high | investigation | The clip's picture, 0 for an empty layer. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x362b, BTANINIT@0x53; read by BTL@0x22dc. |
| `0x4150` | clip_kinds | high | investigation | How it is drawn. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x3630, BTANINIT@0x5f; read by BTL@0x243c. Values: 0 Its light is added, 1 It covers what is below. |
| `0x460c` | clip_sounds | high | investigation | Two sounds of the clip, 0 for none. By layer, of the row of battle_animation (BTANINIT). Set by BTL@0x367b, BTANINIT@0xe3; read by BTL@0x36fb. |
| `0x4628` | current_routine | high | investigation | The routine RTN goes through. Set by RTN@0x81; read by RTN@0xa3, RTN_001@0x8, RTN_004@0x0, RTN_005@0x0 and 15 more scripts. |
| `0x4629` | current_routine_step | high | investigation | The step RTN tries. Set by RTN@0x1ad; read by RTN_001@0x8, RTN_004@0x0, RTN_005@0x0, RTN_006@0x0 and 14 more scripts. |
| `0x963f` | item_chosen | high | investigation | The item ADDITEM adds, or the one chosen in ITEM or by an enemy's routine, which BTL and TRAIN then use; 0 for none. BTL clears it, and ITEM as it opens. Set by BTL@0x87a, INIT@0x4e, ITEM@0x8, RTN@0x64 and 14 more scripts; read by ADDITEM@0x5, BTL@0x302, TRAIN@0x4c4. |
| `0x989a` | acting_side | high | investigation | The side that acts: 0 フローラ, 1 her enemy. Set by BTL@0x136; read by BTL@0x13e, RTN@0x73, RTN_004@0x8a, RTN_005@0x8a and 14 more scripts. |
| `0x989b` | other_side | high | investigation | The other one. Set by BTL@0x1f8; read by BTL@0x10ea, RTN_006@0x30, RTN_008@0x5f, RTN_009@0x30 and 5 more scripts. |
| `0x989f` | battle_result_sections | high | investigation | story_section after the battle, by battle_result. A 0 leaves system_mode at 4, so that the battle begins again. Set by SC020@0x18ee2, SC040@0x1382b, SC060@0x16146, SC080@0xc986 and 7 more scripts; read by BTL@0x3c4e. |
| `0x9a0b` | routine_special | high | investigation | The special action. Set by BTL@0x29f, RTN@0x69, RTN_031@0xaf, RTN_032@0xe5 and 4 more scripts; read by BTL@0x200. Values: 1 Other battle_attack_seconds, 2 Other battle_affinities, 3 The special attack. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x6f5` | story_flags | high | investigation | The flags of the story, 0 or 1. Flag s is 1 once section s has begun: the later chapters ask which sections the player came through. Flags 900 to 999 last for one scene and 1000 to 1099 for one chapter: a scene clears the first and sets 898 + scene_cover, a chapter clears the others. The routines write a flag as its number + 1000. Set by SC000@0x3540, SC020@0x3578, SC040@0x35a2, SC060@0x3578 and 12 more scripts; read by RTN@0x121, SC020@0x35b3, SC040@0x35dd, SC060@0x35b3 and 10 more scripts. |
| `0x5693` | routine_flags_needed | high | investigation | A story flag + 1000 the step waits for, or 0. RTINIT sets none. By routine and step, twenty each. Read by RTN@0xee. |
| `0x58eb` | routine_flags_excluded | high | investigation | A story flag + 1000 that stops it, or 0. RTINIT sets none. By routine and step, twenty each. Read by RTN@0x13b. |

## string-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `GS 0x0` | save_titles | high | investigation | scene_title of each slot. Kept in the shared profile. Set by SAVE@0x574; read by SAVE@0x580. |
| `GS 0x64` | scene_title | high | investigation | The title of the scene, which SAVE writes at the slot and STATUS shows. Set by SC000@0x3549, SC020@0x3581, SC040@0x35ab, SC060@0x3581 and 24 more scripts; read by SAVE@0x86c, STATUS@0x31f. |
| `GS 0x66` | choice_texts | high | investigation | The lines of the choice BUNKI shows next. Set by GAMECLEAR@0x1db, GAMESTART@0x193, HOSOKU@0x30c8, STAFF@0x30c8 and 37 more scripts; read by BUNKI@0x186, BUNKIMOVE@0x5. |
| `GS 0x70` | slot_question_texts | high | investigation | The lines of the question SAVE asks next (SBUNKI). Set by SAVE@0x454; read by SBUNKI@0xa6, SBUNKIMOVE@0x5. |
| `GS 0x7a` | combatant_names | high | investigation | EBINIT's combatants, 1 フローラ, 2 to 21 her enemies in the order of the story. No page shows the names. By combatant. Set by EBINIT@0x0. |
| `GS 0x98` | item_names | high | investigation | ITINIT's items, 1 to 24. By item. Set by ITINIT@0x0; read by ITEM@0x7a3, STATUS@0x36f. |
| `GS 0xfc` | item_texts | high | investigation | The three lines ITEM shows. By item. Set by ITINIT@0xf; read by ITEM@0x894. |
| `GS 0x7b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x7c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x7d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x7e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x7f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x80` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x81` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x82` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x83` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x84` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x85` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x86` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x87` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x88` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x89` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8a` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8b` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8c` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8d` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8e` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x8f` | — | med | auto-shape | string-table (written by EBINIT) |
| `GS 0x99` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x9f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa1` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa2` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa3` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa4` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa5` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa6` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa7` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa8` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xa9` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaa` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xab` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xac` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xad` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xae` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xaf` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xb0` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0xff` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x100` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x101` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x102` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x103` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x104` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x105` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x106` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x107` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x108` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x109` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x10f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x110` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x111` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x112` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x113` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x114` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x115` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x116` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x117` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x118` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x119` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x11f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x120` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x121` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x122` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x123` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x124` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x125` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x126` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x127` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x128` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x129` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x12f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x130` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x132` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x133` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x135` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x136` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x138` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x139` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13a` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13b` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13c` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13d` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13e` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x13f` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x140` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x141` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x142` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x143` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x144` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x145` | — | med | auto-shape | string-table (written by ITINIT) |
| `GS 0x146` | — | med | auto-shape | string-table (written by ITINIT) |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1` | choice_closing | high | investigation | Which way the animation of a choice's window runs (BUNKIMOVE, SBUNKIMOVE). Set by BUNKI@0x77c, SBUNKI@0x4f9; read by BUNKIMOVE@0x1a2, SBUNKIMOVE@0xc9. Values: 0 It opens, 1 It closes. |
| `0x2` | settings_initialized | high | investigation | 1 once SYSTEM3 has stored the settings below in the shared profile, which it does on the first start. Set by CALLBACK_LOAD@0x7b, SYSTEM3@0x4f; read by CALLBACK_LOAD@0x7e, SYSTEM3@0x52. |
| `0x6a8` | save_questions_shown | high | investigation | 1, which SYSTEM3 sets on the first start, makes SAVE ask before it saves, loads, moves, copies or deletes. No page changes it. Kept in the shared profile. Set by SYSTEM3@0x5f; read by SAVE@0x40a, SYSTEM3@0x8b. |
| `0x6d6` | portrait_shown | high | investigation | 1 while the first portrait, on surface 6, is shown. It stands in front of the other two. Set by GAMECLEAR@0x27, GAMESTART@0x71, HOSOKU@0x3511, STAFF@0x3511 and 37 more scripts; read by BUNKI@0xec4, CALLBACK_LOAD@0x248, CALLBACK_SETTING@0xec, CALLBACK_TEXT@0x2ec and 44 more scripts. |
| `0x6d7` | portrait_2_shown | high | investigation | 1 while the second portrait, on surface 7, is shown. Set by GAMECLEAR@0x34, GAMESTART@0x7e, HOSOKU@0x351e, STAFF@0x351e and 37 more scripts; read by BUNKI@0xe82, CALLBACK_LOAD@0x206, CALLBACK_SETTING@0xaa, CALLBACK_TEXT@0x2aa and 44 more scripts. |
| `0x6d8` | portrait_3_shown | high | investigation | 1 while the third portrait, on surface 8, is shown. Set by GAMECLEAR@0x41, GAMESTART@0x8b, HOSOKU@0x352b, STAFF@0x352b and 37 more scripts; read by BUNKI@0xea3, CALLBACK_LOAD@0x227, CALLBACK_SETTING@0xcb, CALLBACK_TEXT@0x2cb and 44 more scripts. |
| `0x6d9` | place_shown | high | investigation | 1 while the picture of the place, on surface 5, is the background. background_kind has to be 0. Set by GAMECLEAR@0x5, GAMESTART@0x4f, HOSOKU@0x34fc, STAFF@0x34fc and 37 more scripts; read by BUNKI@0xe52, CALLBACK_LOAD@0x1d6, CALLBACK_SETTING@0x7a, CALLBACK_TEXT@0x27a and 44 more scripts. |
| `0x6db` | inset_shown | high | investigation | 1 while the picture on surface 10 (456 x 346) lies in the middle of the scene. Set by GAMECLEAR@0x1f, GAMESTART@0x69, HOSOKU@0x3509, STAFF@0x3509 and 37 more scripts; read by BUNKI@0xee5, CALLBACK_LOAD@0x269, CALLBACK_SETTING@0x10d, CALLBACK_TEXT@0x30d and 44 more scripts. |
| `0x6dd` | message_window_shown | high | investigation | 1 while the message window is shown. Set by BUNKI@0xbbb, GAMECLEAR@0x10f, GAMESTART@0xfa, HOSOKU@0x3441 and 41 more scripts; read by BUNKI@0x13f, CALLBACK_LOAD@0x283, CALLBACK_SETTING@0x14, CALLBACK_TEXT@0x14 and 47 more scripts. |
| `0x6de` | window_buttons_shown | high | investigation | 1 shows the eight buttons under the message window. ROOM, GAMESTART, GAMECLEAR, STAFF, HOSOKU and HMODE clear it while they talk. Kept in the shared profile. Set by GAMECLEAR@0x10a, GAMESTART@0xf5, HOSOKU@0x34cb, ROOM@0x4c4 and 3 more scripts; read by BUNKI@0x1067, CALLBACK_LOAD@0x3eb, CALLBACK_SETTING@0x28f, CALLBACK_TEXT@0x48f and 45 more scripts. |
| `0x6df` | window_frame_shown | high | investigation | 1, which SYSTEM3 sets on the first start, draws the message window's frame and its buttons. No page changes it. Kept in the shared profile. Set by SYSTEM3@0x5c; read by BUNKI@0xf22, CALLBACK_LOAD@0x2a6, CALLBACK_SETTING@0x14a, CALLBACK_TEXT@0x34a and 45 more scripts. |
| `0x6e0` | effects_skipped | high | investigation | 1 shows pictures and pages at once instead of fading them. SYSTEM3 reads it from the shared profile, where nothing puts a 1. Set by SYSTEM3@0x65; read by GAMECLEAR@0x78, GAMESTART@0xc2, HOSOKU@0x3797, HOSOKUSELECT@0x7f and 39 more scripts. |
| `0x6e3` | window_switch | med | investigation | The switch the window's second or third button turns over: the engine's skip of read messages, or its auto mode. Set by HOSOKU@0x446, STAFF@0x446, SYSTEM3@0x17c, SC000@0x446 and 36 more scripts; read by HOSOKU@0x443, STAFF@0x443, SC000@0x443, SC020@0x443 and 34 more scripts. |
| `0x6e4` | pointer_nudge | med | investigation | 0 or 1 by turns: a scene moves the pointer one point up or down so that the engine looks again at what it is on. Set by HOSOKU@0x585, STAFF@0x585, SYSTEM3@0x18b, SC000@0x585 and 36 more scripts; read by HOSOKU@0x56b, STAFF@0x56b, SC000@0x56b, SC020@0x56b and 34 more scripts. |
| `0x6e7` | window_button_pointed | med | investigation | 1 while the pointer is on a button of the message window: 0 skip, 1 skip what was read, 2 auto, 3 back and 4 forward in the text shown before, 5 hide the window, then 6 SAVE, 7 LOAD, 8 Q-SAVE, 9 Q-LOAD, 10 STATUS, 11 ITEM, 12 TITLE, 13 EXIT. Set by BUNKI@0x5, CALLBACK_TEXT@0x1bb, HOSOKU@0x247, STAFF@0x247 and 38 more scripts; read by BUNKI@0x10a0, CALLBACK_LOAD@0x424, CALLBACK_SETTING@0x2c8, CALLBACK_TEXT@0x4c8 and 44 more scripts. |
| `0xb44` | voice_carried_over | med | investigation | 1 lets a voice go on over the next page instead of stopping it. Every page clears it. Set by GAMECLEAR@0x5d, GAMESTART@0xa7, HOSOKU@0x377c, ROOM@0x4e3 and 37 more scripts; read by GAMECLEAR@0x4e, GAMESTART@0x98, HOSOKU@0x376d, ROOM@0x4d4 and 37 more scripts. |
| `0xb46` | portrait_drawn | med | investigation | 1 once the first portrait was drawn, 0 once its picture was released. Nothing reads it. Set by CALLBACK_LOAD@0xfc, GAMECLEAR@0x2c, GAMESTART@0x76, HIDEWIN@0x141 and 41 more scripts. |
| `0xb47` | portrait_2_drawn | med | investigation | The same for the second portrait. Set by CALLBACK_LOAD@0x101, GAMECLEAR@0x39, GAMESTART@0x83, HIDEWIN@0x146 and 41 more scripts. |
| `0xb48` | portrait_3_drawn | med | investigation | The same for the third. Set by CALLBACK_LOAD@0x106, GAMECLEAR@0x46, GAMESTART@0x90, HIDEWIN@0x14b and 41 more scripts. |
| `0xc84` | music_lowered | high | investigation | 1 while the music is lower than usual (music_volume). Set by CALLBACK_LOAD@0x14d, TRAIN@0x9bc, SC000@0x3727, SC020@0x4479 and 20 more scripts; read by CALLBACK_LOAD@0x111. |
| `0xc86` | window_buttons_enabled | high | investigation | Which of the eight buttons under the window can be used, SAVE to EXIT. The window's drawing fills it: STATUS and ITEM are off in chapter 0, Q-LOAD without a quick save. Set by BUNKI@0x1280, CALLBACK_LOAD@0x604, CALLBACK_SETTING@0x4a8, CALLBACK_TEXT@0x6a8 and 44 more scripts; read by BUNKI@0x12bb, CALLBACK_LOAD@0x63f, CALLBACK_SETTING@0x4e3, CALLBACK_TEXT@0x6e3 and 44 more scripts. |
| `0xc8e` | game_cleared | high | investigation | 1 once the game was won (GAMECLEAR). A new game reads it, and SC160 asks for it. Kept in the shared profile. Set by GAMECLEAR@0xab, GAMESTART@0x5; read by GAMECLEAR@0xb0, SC160@0x1c2fe. |
| `0xc8f` | carry_over_stored | high | investigation | 1 once GAMECLEAR stored the levels, items and accessory for a new game. Kept in the shared profile. Set by GAMECLEAR@0x18c, GAMESTART@0x8; read by GAMECLEAR@0x18f, GAMESTART@0x3a. |
| `0xc90` | carry_over_used | high | investigation | 1 when this play began with what was stored. In a battle that was not lost before, that opens the buttons WIN and LOSE, and DRAW where there is a time limit. Set by GAMESTART@0x35; read by BTL@0x1a72. |
| `0xcb8` | event_picture_scrolls | high | investigation | 1 when the event picture is taller than the screen, so that hiding the message window lets the player scroll it (HIDEWIN). Set by GAMECLEAR@0xa, GAMESTART@0x54, HOSOKU@0x34f2, STAFF@0x34f2 and 37 more scripts; read by HOSOKU@0x3463, STAFF@0x3463, SC000@0x3463, SC020@0x3463 and 34 more scripts. |
| `0xcd5` | recollection_running | med | investigation | 1 while HMODE shows a scene again: the menu key then asks whether to end it, and -1 ends it. Set by HOSOKU@0x33f0, STAFF@0x33f0, SC000@0x33f0, SC020@0x33f0 and 35 more scripts; read by HOSOKU@0x1eb, STAFF@0x1eb, SC000@0x1eb, SC020@0x1eb and 35 more scripts. |
| `0xcd6` | window_button_running | med | investigation | 1 while a button of the message window does its work. Nothing reads it. Set by HOSOKU@0x59b, STAFF@0x59b, SC000@0x59b, SC020@0x59b and 34 more scripts. |
| `0xcd7` | page_open | med | investigation | 1 while a choice, STATUS, ITEM or SAVE is open: the engine's 設定 then leaves the screen as it is (CALLBACK_SETTING). Set by BUNKI@0x0, ITEM@0x0, SAVE@0x0, STATUS@0x4b; read by CALLBACK_SETTING@0x23. |
| `0xcd9` | choice_made | med | investigation | 1, which BUNKI and SBUNKI set as they end. Nothing reads it. Set by BUNKI@0xddf, SBUNKI@0x942. |
| `0x9a0a` | routine_affinities_changed | high | investigation | 1 when the routine changed battle_affinities, so that BTL lays out フローラ's roulette anew. Nothing clears it. Set by RTN_034@0xc0, RTN_035@0x12a; read by BTL@0x2a4. |
| `0xadc5` | section_asked | med | investigation | The developers' switch: 1 makes a chapter ask for the LABEL to begin at, and keeps SYSTEM3 from running SCSELECT. Nothing sets 1. Set by SC000@0x3517, SC020@0x3517, SC040@0x3517, SC060@0x3517 and 12 more scripts; read by SYSTEM3@0x16b, SC000@0x34cd, SC020@0x34cd, SC040@0x34cd and 13 more scripts. |

## unknown

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1240` | — | low | auto-shape | index/counter? |
