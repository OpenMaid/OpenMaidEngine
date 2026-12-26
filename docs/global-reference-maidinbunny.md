<!-- DO NOT EDIT -- generated from vm-map/globals-maidinbunny.toml by tools/globals_build.py --build -->
# Global Variable Reference — maidinbunny (generated)

286 globals (250 curated, 36 auto shape-inferred). Source of truth: `vm-map/globals-maidinbunny.toml`.

## Tables

Open Maid Script tables (design spec §5.3): `table[record].field` is the field's array element.

### object[100]

Built by: `room`.

What stands in the room: object 0 is Elena, the others are enemies, things to push or take, and scenery.

| field | global | address | type |
|---|---|---|---|
| x | object_x | `0x2d5` | `int[100]` |
| y | object_y | `0x339` | `int[100]` |
| source_x | object_source_x | `0x39d` | `int[100]` |
| source_y | object_source_y | `0x401` | `int[100]` |
| surface | object_surface | `0x465` | `int[100]` |
| script_slots | object_script_slots | `0x4cb` | `int[100]` |
| width | object_width | `0x52f` | `int[100]` |
| height | object_height | `0x593` | `int[100]` |
| hit_rectangle | object_hit_rectangle | `0x5f7` | `int[100][4]` |
| attack | object_attack | `0x787` | `int[100]` |
| hit_points | object_hit_points | `0x7eb` | `int[100]` |
| death_script | object_death_script | `0x84f` | `int[100]` |
| flags | object_flags | `0x8b4` | `int[100]` |
| timer | object_timer | `0x918` | `int[100]` |
| hit_timer | object_hit_timer | `0xa47` | `int[100]` |
| foot_offset | object_foot_offset | `0xe0c` | `int[100]` |
| counter_a | object_counter_a | `0x1393` | `int[100]` |
| counter_b | object_counter_b | `0x13f7` | `int[100]` |

### room_cell[221]

Built by: `room`.

A cell of the room in play, 17 to a row: what it does, and the script an entrance or event cell runs.

| field | global | address | type |
|---|---|---|---|
| kind | room_grid | `0x4` | `int[221]` |
| script | room_event_scripts | `0x102` | `int[221]` |

### world_room[153]

Built by: `play`.

A room of the world, 17 to a row: whether it was visited and what was taken there.

| field | global | address | type |
|---|---|---|---|
| visited | world_visited | `0x1abc` | `int[153]` |
| taken | world_taken | `0xf79` | `int[153]` |

### dungeon[9]

Built by: `play`.

A dungeon: its rooms' visits and taken objects, and whether its map was found.

| field | global | address | type |
|---|---|---|---|
| visited | dungeon_visited | `0xaab` | `int[9][81]` |
| taken | dungeon_taken | `0x1012` | `int[9][81]` |
| map_owned | dungeon_map_owned | `0x135f` | `int[9]` |

### tower_floor_state[81]

Built by: `play`.

A floor of the 古代の迷宮: whether it was visited and what was taken there.

| field | global | address | type |
|---|---|---|---|
| visited | tower_visited | `0x15a8` | `int[81]` |
| taken | tower_taken | `0x15f9` | `int[81]` |

### item[30]

Built by: `play`.

An item Elena can carry, and what she had of it while the player plays ミーナ.

| field | global | address | type |
|---|---|---|---|
| level | item_levels | `0xa0b` | `int[30]` |
| kept | items_kept | `0x1308` | `int[30]` |

### jewel[5]

Built by: `play`.

A kind of jewel: which of its seven colours were found.

| field | global | address | type |
|---|---|---|---|
| found | jewel_found | `0xe70` | `int[5][7]` |

## counter

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x1fc` | probe_column | high | investigation | The column of the cell FIELD last looked up in room_grid. |
| `0x1fd` | probe_row | high | investigation | The row of the cell FIELD last looked up in room_grid. |
| `0x244` | actor_steps_left | med | investigation | The steps the first actor has left. |
| `0x245` | actor_phase | med | investigation | Which part of its walk the first actor is in. |
| `0x2b5` | actor_frame_interval | med | investigation | The time between two steps of a cutscene walk. |
| `0x4c9` | object_loop_index | high | investigation | The object FIELD's drawing and hit loops are at. |
| `0x4ca` | object_count | high | investigation | How many objects the room has, Elena included. |
| `0x9eb` | map_h07m_position | med | auto-shape | The position of the switch of MAP_H07M, which each hit moves on by one and round again; read by MAP_H07. |
| `0x9ec` | da2_d04m_position | med | auto-shape | The position of the switch of DA2_D04M, which each hit moves on by one and round again; read by DA2_D04. |
| `0xa00` | world_switches_on | high | investigation | How many of the three switches of MAP_B17, MAP_D14 and MAP_E17 are on; their S scripts count it and act when all three are. |
| `0xa01` | map_e17s_position | med | auto-shape | The position of the switch of MAP_E17S, which each hit moves on by one and round again; read by MAP_E17, MAP_E17A. |
| `0xa02` | map_d14s_position | med | auto-shape | The position of the switch of MAP_D14S, which each hit moves on by one and round again; read by MAP_D14, MAP_D14A. |
| `0xa03` | map_b17s_position | med | auto-shape | The position of the switch of MAP_B17S, which each hit moves on by one and round again; read by DA7_B09N, MAP_B17, MAP_B17A. |
| `0xd87` | map_marker_x | high | investigation | The x of Elena's mark on the map (FIELDS). |
| `0xd88` | map_marker_y | high | investigation | The y of Elena's mark on the map (FIELDS). |
| `0xd89` | money | high | investigation | ルドラ, at most 999. |
| `0xd8a` | key_count | high | investigation | Keys for locked doors, at most 9. |
| `0xd8d` | max_hit_points | high | investigation | Elena's most hit points; the status bar shows two as one carrot (6 at the start, and one more for each big carrot found). |
| `0xe0b` | elena_defence | high | investigation | What an enemy's attack is divided by, set by the clothes: 1, 2, 4, 8 and 6. |
| `0x12ef` | da3_f07m_position | med | auto-shape | The position of the switch of DA3_F07M, which each hit moves on by one and round again; read by DA3_F07, DA3_G06. |
| `0x12fe` | shown_hit_points | high | investigation | The hit points the status bar shows; it moves towards object 0's hit points. |
| `0x12ff` | da3_f04m_position | med | auto-shape | The position of the switch of DA3_F04M, which each hit moves on by one and round again; read by DA3_F04, DA3_F04B, DA3_F05, DA3_G05. |
| `0x1370` | map_i07t_count | med | auto-shape | How many times MAP_I07T (a door, a torch or a plate) has counted; read by MAP_I07. |
| `0x1372` | map_f01t_count | med | auto-shape | How many times MAP_F01T (a door, a torch or a plate) has counted; read by MAP_F01. |
| `0x1375` | map_c01t_count | med | auto-shape | How many times MAP_C01T (a door, a torch or a plate) has counted; read by MAP_C01. |
| `0x1376` | map_b06t_count | med | auto-shape | How many times MAP_B06T (a door, a torch or a plate) has counted; read by MAP_B06. |
| `0x1379` | da6_e02m_position | med | auto-shape | The position of the switch of DA6_E02M, which each hit moves on by one and round again; read by DA6_E02. |
| `0x137e` | da6_b07m_position | med | auto-shape | The position of the switch of DA6_B07M, which each hit moves on by one and round again; read by DA6_B07. |
| `0x137f` | da6_c08m_position | med | auto-shape | The position of the switch of DA6_C08M, which each hit moves on by one and round again; read by DA6_C08. |
| `0x1388` | map_h16t_count_1 | med | auto-shape | How many times MAP_H16T (a door, a torch or a plate) has counted; read by MAP_H16. |
| `0x1389` | map_h16t_count_2 | med | auto-shape | How many times MAP_H16T (a door, a torch or a plate) has counted; read by MAP_H16. |
| `0x1392` | da1_g05t_count | med | auto-shape | How many times DA1_G05T (a door, a torch or a plate) has counted; read by DA1_G05. |
| `0x15a7` | frame_interval | high | investigation | The milliseconds of a frame of the field, 33 as shipped (OPTION). |
| `0x164a` | tower_floor | med | investigation | The floor of the 古代の迷宮 Elena is on. |
| `0x1716` | walking_speed | high | investigation | The pixels Elena moves a frame: 5, or 10 while the run button is held. |
| `0x172c` | da2_c06_timer | high | investigation | The frames DA2_C06's puzzle has left, 2700 at the start (DA2_C06L counts them). |
| `0x1737` | da2_d03_timer | high | investigation | The frames DA2_D03's puzzle has left, 2700 at the start (DA2_D03L counts them). |
| `0x1742` | da3_h05_timer | high | investigation | The frames DA3_H05's puzzle has left, 2700 at the start (DA3_H05L counts them). |
| `0x174d` | da3_c03_timer | high | investigation | The frames DA3_C03's puzzle has left, 2700 at the start (DA3_C03L counts them). |
| `0x1758` | da4_i04_timer | high | investigation | The frames DA4_I04's puzzle has left, 2700 at the start (DA4_I04L counts them). |
| `0x1763` | da4_b06_timer | high | investigation | The frames DA4_B06's puzzle has left, 2700 at the start (DA4_B06L counts them). |
| `0x191e` | map_e03m_position | med | auto-shape | The position of the switch of MAP_E03M, which each hit moves on by one and round again; read by MAP_E03A. |
| `0x191f` | map_h08m_position | med | auto-shape | The position of the switch of MAP_H08M, which each hit moves on by one and round again; read by MAP_H08B. |
| `0x1920` | map_g13m_position | med | auto-shape | The position of the switch of MAP_G13M, which each hit moves on by one and round again; read by MAP_G13A. |
| `0x1921` | map_b15m_position | med | auto-shape | The position of the switch of MAP_B15M, which each hit moves on by one and round again; read by MAP_B15A. |
| `0x1922` | map_d06m_position | med | auto-shape | The position of the switch of MAP_D06M, which each hit moves on by one and round again; read by MAP_D06A. |
| `0x1923` | map_a12m_position | med | auto-shape | The position of the switch of MAP_A12M, which each hit moves on by one and round again; read by MAP_A12A. |
| `0x1925` | da5_g03m_position | med | auto-shape | The position of the switch of DA5_G03M, which each hit moves on by one and round again; read by DA5_G03, DA5_G03B. |
| `0x192a` | da5_f07m_position | med | auto-shape | The position of the switch of DA5_F07M, which each hit moves on by one and round again; read by DA5_F07. |
| `0x1930` | da5_c06m_position | med | auto-shape | The position of the switch of DA5_C06M, which each hit moves on by one and round again; read by DA5_C05, DA5_C06. |
| `0x1a2b` | da6_a01_timer | high | investigation | The frames DA6_A01's puzzle has left, 2700 at the start (DA6_A01L counts them). |
| `0x1a36` | da6_b08_timer | high | investigation | The frames DA6_B08's puzzle has left, 2700 at the start (DA6_B08L counts them). |
| `0x1a9b` | da7_g03m_position | med | auto-shape | The position of the switch of DA7_G03M, which each hit moves on by one and round again; read by DA7_G03. |
| `0x1aa6` | da7_d03_timer | high | investigation | The frames DA7_D03's puzzle has left, 2700 at the start (DA7_D03L counts them). |
| `0x1b5f` | map_a17t_count | med | auto-shape | How many times MAP_A17T (a door, a torch or a plate) has counted; read by MAP_A17. |
| `0x1b60` | map_c03t_count | med | auto-shape | How many times MAP_C03T (a door, a torch or a plate) has counted; read by MAP_C03. |
| `0x1b6d` | da8_b03_timer | high | investigation | The frames DA8_B03's puzzle has left, 2700 at the start (DA8_B03L counts them). |
| `0x1b6f` | map_g17m_position | med | auto-shape | The position of the switch of MAP_G17M, which each hit moves on by one and round again; read by MAP_G17. |
| `0x1ca8` | shop_quantity_limit | high | investigation | How many the player asked to buy at most: 5 or 99 (SGET10_*, SGET11). |
| `0x1ca9` | shop_quantity_room | high | investigation | How many more Elena can carry. |
| `0x1caa` | shop_quantity | high | investigation | How many the player buys, after the limits of room and money. |
| `0x1cab` | shop_total | high | investigation | What they cost together. |
| `0x1cac` | shop_price | high | investigation | What one costs. |
| `0x1cad` | shop_owned | high | investigation | How many Elena had. |
| `0x1cae` | map_g07t_count | med | auto-shape | How many times MAP_G07T (a door, a torch or a plate) has counted; read by MAP_G07A. |
| `0x1cb0` | map_h10t_count | med | auto-shape | How many times MAP_H10T (a door, a torch or a plate) has counted; read by MAP_H10A. |
| `0x1cb1` | map_e01t_count | med | auto-shape | How many times MAP_E01T (a door, a torch or a plate) has counted; read by MAP_E01A. |
| `0x1cb2` | map_g08t_count | med | auto-shape | How many times MAP_G08T (a door, a torch or a plate) has counted; read by MAP_G08A. |
| `0x1ce7` | da_k02_timer | high | investigation | The frames DA_K02's puzzle has left, 450 at the start (DA_K02L counts them). |
| `0x1cf2` | da_k03_timer | high | investigation | The frames DA_K03's puzzle has left, 450 at the start (DA_K03L counts them). |
| `0x1cfd` | da_k04_timer | high | investigation | The frames DA_K04's puzzle has left, 450 at the start (DA_K04L counts them). |
| `0x1d75` | casino_coins | high | investigation | The casino's coins. |

## data-table

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x4` | room_grid | high | investigation | What each of the room's 17 x 13 cells of 40 pixels does, row by row (row * 17 + column). An exit is taken only while Elena faces its way. A 7 or 8 in cell (0, 0) runs its event as the room is entered, and a timed room's loop script writes 0 to cell (16, 0) when the time is up. Values: 0 Free, 1 Wall, 2 Exit down, 3 Exit left, 4 Exit up, 5 Exit right, 6 Entrance (no room has one), 7 Entrance, or an event that rebuilds the room, 8 Event in place. |
| `0x102` | room_event_scripts | high | investigation | The script a cell of the same place in room_grid runs, for the cells whose value is 6, 7 or 8. The low word is the script id; the high word indexes a target position, which no room uses. |
| `0x230` | actor_records | med | investigation | The first actor of a cutscene walk: its frames' durations and source x (5 each), its position, size, source and step, and its frame index and counter. Further actors have records of 20 cells from 0x246. |
| `0x2d5` | object_x | high | investigation | The object's left edge, in pixels. |
| `0x339` | object_y | high | investigation | The object's top edge, in pixels. |
| `0x39d` | object_source_x | high | investigation | The x of the object's frame in its picture. |
| `0x401` | object_source_y | high | investigation | The y of the object's frame in its picture. For Elena it also tells which way she faces, in rows of 100. |
| `0x465` | object_surface | high | investigation | The surface the object is drawn from, 0 for an object that is not drawn. |
| `0x4cb` | object_script_slots | high | investigation | The script slots of the object: the low word is the slot called each frame or on contact, the high word the slot called instead while flag 0x8 is set. |
| `0x52f` | object_width | high | investigation | The width of the object's frame, in pixels. |
| `0x593` | object_height | high | investigation | The height of the object's frame, in pixels. |
| `0x5f7` | object_hit_rectangle | high | investigation | The part of the object that touches others, relative to its position. Columns: 0=left, 1=right, 2=top, 3=bottom. |
| `0x787` | object_attack | high | investigation | What the object takes from the other on a hit. An enemy's is divided by elena_defence; Elena's comes from her weapon. |
| `0x7eb` | object_hit_points | high | investigation | The object's hit points. |
| `0x84f` | object_death_script | high | investigation | The script run when the object's hit points reach 0, 0 for none. With bit 0x10000 it runs through FIELDEVN, which rebuilds the room. |
| `0x8b4` | object_flags | high | investigation | The object's state and kind, one bit each; docs/maidinbunny-data-tables.md, "The flags", lists them. |
| `0x918` | object_timer | high | investigation | The object's own frame counter, which its script counts and reads. |
| `0xa0b` | item_levels | high | investigation | What Elena has of each item: 0 for none, 1 for an item, a level for one with several, and a count for bombs (-1 before she has any) and rags (-1 before she has a bucket). docs/maidinbunny-data-tables.md, "Items", names them. |
| `0xa47` | object_hit_timer | high | investigation | The frames left of the object's blinking after a hit; the high word keeps the surface to put back. |
| `0xaab` | dungeon_visited | high | investigation | 1 for each room of the nine dungeons visited, 9 x 9 rooms a dungeon (row * 9 + column). |
| `0xd8e` | weapon_reach | med | investigation | How far the weapon's hit box reaches from Elena, one number for each way she can face. |
| `0xda5` | object_draw_order | high | investigation | The objects' numbers in the order they are drawn, sorted by y + object_foot_offset. |
| `0xe0c` | object_foot_offset | high | investigation | How far below its y the object stands, for the drawing order. |
| `0xe70` | jewel_found | high | investigation | 1 for each jewel found: 5 kinds by 7 colours. |
| `0xeae` | defeated_objects | high | investigation | Which objects were beaten in the last two rooms, so that going back at once does not bring them back (CHECKEN). |
| `0xf79` | world_taken | high | investigation | What was taken in each room of the world: bit n is object n. |
| `0x1012` | dungeon_taken | high | investigation | What was taken in each room of the nine dungeons: bit n is object n. The room's script leaves such an object out. |
| `0x12eb` | weapon_box | high | investigation | The weapon's hit box in the room while Elena attacks. Columns: 0=left, 1=right, 2=top, 3=bottom. |
| `0x1308` | items_kept | high | investigation | Elena's items while the player plays ミーナ: S_030 copies item_levels here and S_035 copies it back. |
| `0x135f` | dungeon_map_owned | high | investigation | 1 once the dungeon's map is found, so that the menu shows its rooms. |
| `0x1393` | object_counter_a | med | investigation | A second counter of each object, used by the bosses' scripts. |
| `0x13f7` | object_counter_b | med | investigation | A third counter of each object, used by the bosses' scripts. |
| `0x159f` | key_assignment | high | investigation | Which key does what (OPTION). |
| `0x15a8` | tower_visited | med | investigation | 1 for each floor of the 古代の迷宮 visited. |
| `0x15f9` | tower_taken | med | investigation | What was taken on each floor of the 古代の迷宮: bit n is object n. |
| `0x1723` | da2_c06_block_positions | high | investigation | Where the blocks of DA2_C06 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x172e` | da2_d03_block_positions | high | investigation | Where the blocks of DA2_D03 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1739` | da3_h05_block_positions | high | investigation | Where the blocks of DA3_H05 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1744` | da3_c03_block_positions | high | investigation | Where the blocks of DA3_C03 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x174f` | da4_i04_block_positions | high | investigation | Where the blocks of DA4_I04 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x175a` | da4_b06_block_positions | high | investigation | Where the blocks of DA4_B06 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1a22` | da6_a01_block_positions | high | investigation | Where the blocks of DA6_A01 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1a2d` | da6_b08_block_positions | high | investigation | Where the blocks of DA6_B08 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1a9d` | da7_d03_block_positions | high | investigation | Where the blocks of DA7_D03 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1abc` | world_visited | high | investigation | 1 for each room of the world visited, 17 x 9 (row * 17 + column; the rows are A to I). |
| `0x1b64` | da8_b03_block_positions | high | investigation | Where the blocks of DA8_B03 stand (x << 16 \| y), 0 for one not pushed yet; cell n is object n + 1. |
| `0x1cd3` | pad_buttons | high | investigation | Which joystick button does what (OPTION). |
| `0x1d04` | picture_seen | med | investigation | 1 for each event picture seen, which CGMODE and KAISO show. |
| `0x1d69` | jewel_colour_complete | med | investigation | 1 once all five jewels of a colour are found, counted from 1 (ITEM_016); cell 0 is not used. |
| `0x3` | — | low | auto-shape | array |
| `0x5` | — | low | auto-shape | array |
| `0x6` | — | low | auto-shape | array |
| `0x8` | — | low | auto-shape | array |
| `0x9` | — | low | auto-shape | array |
| `0xa` | — | low | auto-shape | array |
| `0xc` | — | low | auto-shape | array |
| `0x12` | — | low | auto-shape | array |
| `0x13` | — | low | auto-shape | array |
| `0x1fe` | — | low | auto-shape | array |
| `0x1063` | — | low | auto-shape | array |
| `0x10b4` | — | low | auto-shape | array |
| `0x1105` | — | low | auto-shape | array |
| `0x1156` | — | low | auto-shape | array |
| `0x11a7` | — | low | auto-shape | array |
| `0x11f8` | — | low | auto-shape | array |
| `0x1249` | — | low | auto-shape | array |
| `0x129a` | — | low | auto-shape | array |
| `0x137a` | — | low | auto-shape | array |
| `0x14c0` | — | low | auto-shape | array |
| `0x159c` | — | low | auto-shape | array |
| `0x164c` | — | low | auto-shape | array |
| `0x1717` | — | low | auto-shape | array |
| `0x1764` | — | low | auto-shape | array |
| `0x176f` | — | low | auto-shape | array |
| `0x1779` | — | low | auto-shape | array |
| `0x1855` | — | low | auto-shape | array |
| `0x1926` | — | low | auto-shape | array |
| `0x1931` | — | low | auto-shape | array |
| `0x1a37` | — | low | auto-shape | array |
| `0x1a41` | — | low | auto-shape | array |
| `0x1a69` | — | low | auto-shape | array |
| `0x1a73` | — | low | auto-shape | array |
| `0x1a87` | — | low | auto-shape | array |
| `0x1aa8` | — | low | auto-shape | array |
| `0x1ba4` | — | low | auto-shape | array |

## index-pointer

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x0` | room_script_id | high | investigation | The script id of the room in play. A room script writes its own id here; the FIELDEV* scripts write the next room's before calling it. |
| `0x1` | room_background_picture | high | investigation | The room's background picture (resource id). |
| `0x2` | room_overlay_picture | high | investigation | The picture drawn over the room's background and objects, 0 for none. |
| `0xfe` | room_up | high | investigation | The script id of the room above (FIELDEVU calls it). |
| `0xff` | room_down | high | investigation | The script id of the room below (FIELDEVD calls it). |
| `0x100` | room_left | high | investigation | The script id of the room to the left (FIELDEVL calls it). |
| `0x101` | room_right | high | investigation | The script id of the room to the right (FIELDEVR calls it). |
| `0x22b` | last_save_slot | high | investigation | The save slot last used. |
| `0x8b3` | room_cleared_script | high | investigation | The script run once every enemy of the room is beaten, 0 for none. With bit 0x10000 it runs through FIELDEVK, which rebuilds the room. |
| `0x97c` | current_object | high | investigation | The object whose script is running. |
| `0xa06` | elena_walk_picture | high | investigation | Elena's walking picture in the clothes she wears. |
| `0xa07` | elena_attack_picture | high | investigation | Elena's attack picture in the clothes she wears, first sheet. |
| `0xa08` | weapon_picture | high | investigation | The weapon's attack picture, first sheet. |
| `0xa09` | elena_attack_picture_2 | high | investigation | Elena's attack picture, second sheet. |
| `0xa0a` | weapon_picture_2 | high | investigation | The weapon's attack picture, second sheet. |
| `0xd84` | room_map_index | high | investigation | The room's place in its map's rooms: row * width + column, 17 wide for the world and 9 for a dungeon. The visited and taken arrays use the same index. |
| `0xd8b` | equipped_weapon | high | investigation | The weapon in hand: an item index from 0 to 4. Values: 0 Duster, 1 Broom, 2 Deck brush, 3 Legendary broom, 4 Squeaky hammer. |
| `0xd8c` | equipped_sub_item | high | investigation | The item the second button uses, counted from item 10; above 5 for none. Values: 0 Bombs, 1 Rags, 2 Phantom flute, 3 Magic hand, 4 Carrot cake. |
| `0xd92` | equipped_clothes | high | investigation | The clothes she wears, counted from item 5. Values: 0 Maid uniform, 1 Wedding dress, 2 Moon maid uniform, 3 Eushullytelpa, 4 Ancient uniform. |
| `0xda4` | sub_item_picture | high | investigation | The picture of the items in use (bombs, rags, the magic hand): SO_029, or ミーナ's. |
| `0xe09` | status_bar_picture | high | investigation | The status bar's picture: SO_013, or its versions for ミーナ and one event. |
| `0xe0a` | drops_picture | high | investigation | The picture of what enemies and pots leave behind (carrots, coins, bombs, keys): SO_015, or ミーナ's. |
| `0xe93` | sub_item_script_slot | high | investigation | The script slot the item in use runs from: 17 for bombs, 18 for rags, 19 for the others. |
| `0xf76` | recent_rooms | high | investigation | The two rooms defeated_objects is about. |
| `0xf78` | recent_room_current | high | investigation | Which of the two is the room in play. |
| `0x1305` | save_place | high | investigation | Where the game was saved: a row of the place names' picture, SO_012. The save point's script sets it. Values: 0 Near the west forest, 1 Near the east forest, 2 House in the castle town, 3 Near the mountain entrance, 4 Near the duke's mansion, 5 The maids' room, 6 Nyonnyon nest, 7 Forest labyrinth, 8 Ruins labyrinth, 9 Faith's mansion, 10 Dragon mountain, 11 Volcano labyrinth, 12 Passage to the castle, 13 Ancient labyrinth, 14 Forest labyrinth, jewel room, 15 Ruins labyrinth, jewel room, 16 Faith's mansion, great hall, 17 Faith's mansion, jewel room, 18 Dragon mountain, 8th station, 19 Volcano labyrinth, jewel hall, 20 Passage to the castle, exit, 21 Audience hall, 22 Under the ruins, 23 The head maid's room. |
| `0x1344` | weapon_kept | high | investigation | Elena's equipped_weapon while the player plays ミーナ. |
| `0x1345` | sub_item_kept | high | investigation | Elena's equipped_sub_item while the player plays ミーナ. |
| `0x1346` | pictures_kept | med | investigation | Elena's pictures while the player plays ミーナ. |
| `0x1714` | item_icons_picture | high | investigation | The items' icons: SO_014, or ミーナ's. |
| `0x1715` | carrot_picture | high | investigation | The carrot that raises max_hit_points: SO_017, or ミーナ's. |
| `0x191d` | music_track | high | investigation | The disc's track that plays, so that a room with the same music does not restart it. |

## story-flag

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x97d` | scene_due | high | investigation | 1 when a scene is due: cell n is scene S_004 + n (0x9c1 is S_072). The scene before sets it, a room's event script runs the scene, and the scene clears it. |
| `0x9c9` | s_004_flag | med | auto-shape | Set and cleared by S_004 and S_005A. |
| `0x9cd` | s_020b_flag | med | auto-shape | 1 from the start until S_020B clears it; read by MAP_F17E. |
| `0x9d0` | wall_opened | med | investigation | 1 for each wall blown up: the wall's W script sets it and the room's script reads it. 0x9d5 is not a wall; DA1_G05E sets it and MAP_G03 reads it. |
| `0x9e3` | da1_e05t_done | med | auto-shape | 1 once DA1_E05T (a door, a torch or a plate) has run; read by DA1_E05. |
| `0x9e4` | da2_d03t_done | med | auto-shape | 1 once DA2_D03T (a door, a torch or a plate) has run; read by DA2_D03. |
| `0x9e5` | da2_d06t_done | med | auto-shape | 1 once DA2_D06T (a door, a torch or a plate) has run; read by DA2_D06. |
| `0x9e6` | da2_c04w_done | med | auto-shape | 1 once DA2_C04W or DA2_C05W (a wall to blow up) has run; read by DA2_C05. |
| `0x9e7` | da3_d03t_done | med | auto-shape | 1 once DA3_D03T (a door, a torch or a plate) has run; read by DA3_D03, DA3_D03F. |
| `0x9e8` | da3_g04t_done | med | auto-shape | 1 once DA3_G04T (a door, a torch or a plate) has run; read by DA3_G04. |
| `0x9e9` | da3_g05t_done | med | auto-shape | 1 once DA3_G05T (a door, a torch or a plate) has run; read by DA3_G05. |
| `0x9ee` | da2_e03v_done | med | auto-shape | 1 once DA2_E03V (a lever) has run; read by DA2_E03. |
| `0x9ef` | da2_e07v_done | med | auto-shape | 1 once DA2_E07V (a lever) has run; read by DA2_E07. |
| `0x9f2` | s_006_flag_1 | med | auto-shape | Set by the scene S_006; read by MAP_E04B. |
| `0x9f3` | s_006_flag_2 | med | auto-shape | Set and cleared by S_006 and S_007; read by MAP_E04B. |
| `0x9f4` | boss_waiting | high | investigation | 1 while a dungeon's boss is still to beat. All are 1 at the start except the fifth, which S_039 sets. |
| `0xd93` | orb_owned | high | investigation | 1 for each of the four dungeons' orbs, set by S_013, S_019B, S_035A and S_045A. |
| `0x12f1` | da3_f03t_done | med | auto-shape | 1 once DA3_F03T (a door, a torch or a plate) has run; read by DA3_F03. |
| `0x12f6` | da3_c05t_done | med | auto-shape | 1 once DA3_C05T (a door, a torch or a plate) has run; read by DA3_C05. |
| `0x12fa` | warp_open | high | investigation | 1 once the warp out of each of the four orb dungeons is open. |
| `0x1300` | s_017a_flag_1 | med | auto-shape | Set by the scene S_017A; read by DA3_F04, DA3_F04B. |
| `0x1301` | s_017a_flag_2 | med | auto-shape | Set by the scene S_017A; read by DA3_F05. |
| `0x1302` | da4_d06t_done | med | auto-shape | 1 once DA4_D06T or DA4_E06T (a door, a torch or a plate) has run; read by DA4_D06, DA4_E06. |
| `0x1303` | da4_f05w_done | med | auto-shape | 1 once DA4_F05W (a wall to blow up) has run; read by DA4_F05. |
| `0x1304` | da4_e05w_done | med | auto-shape | 1 once DA4_E05W or DA4_E06W (a wall to blow up) has run; read by DA4_E05, DA4_E06. |
| `0x134e` | s_061_flag | med | auto-shape | Set by the scene S_061; read by MAP_G09E, T_MES01, T_MES01M, T_MES02. |
| `0x134f` | s_062_flag | med | auto-shape | Set by the scene S_062; read by MAP_G09E, T_MES01, T_MES01M, T_MES02. |
| `0x1350` | s_063_flag | med | auto-shape | Set by the scene S_063; read by MAP_G09E, SGET_H1, T_MES01, T_MES01M and others. |
| `0x1352` | s_036_flag | med | auto-shape | Set and cleared by S_036 and S_038; read by MAP_B10, MAP_C10C, MAP_C10Z. |
| `0x1353` | s_038_flag | med | auto-shape | Set by the scene S_038; read by CA_010K. |
| `0x1355` | ca_010k_flag_1 | med | auto-shape | Set and cleared by CA_010K and MAP_D05I; read by MAP_D05A. |
| `0x1356` | ca_010k_flag_2 | med | auto-shape | Set and cleared by CA_010K and MAP_D05I; read by MAP_D05A. |
| `0x1357` | ca_010k_flag_3 | med | auto-shape | Set and cleared by CA_010K and MAP_D05I; read by MAP_D05A. |
| `0x1358` | s_039a_flag | med | auto-shape | Set by the scene S_039A; read by DA5_D03. |
| `0x1359` | s_039_flag_1 | med | auto-shape | Set and cleared by S_039 and S_039A; read by DA5_D03C. |
| `0x135b` | s_039_flag_2 | med | auto-shape | Set and cleared by S_039 and S_040A; read by MAP_A05I. |
| `0x135d` | s_009_flag | med | auto-shape | Set by the scene S_009; read by MAP_H02C, MAP_I02I. |
| `0x136c` | map_d06f_done | med | auto-shape | 1 once MAP_D06F or MAP_E06F (a hidden passage or a room's puzzle) has run; read by MAP_D06, MAP_E06. |
| `0x136d` | map_e11f_done | med | auto-shape | 1 once MAP_E11F (a hidden passage or a room's puzzle) has run; read by MAP_E11. |
| `0x136e` | map_c16f_done | med | auto-shape | 1 once MAP_C16F (a hidden passage or a room's puzzle) has run; read by MAP_C16, MAP_C16A, MAP_C16B, MAP_C16X and others. |
| `0x136f` | map_a06f_done | med | auto-shape | 1 once MAP_A06F (a hidden passage or a room's puzzle) has run; read by MAP_A06. |
| `0x1373` | map_f05f_done | med | auto-shape | 1 once MAP_F05F (a hidden passage or a room's puzzle) has run; read by MAP_F05. |
| `0x1377` | da6_a02o_done | med | auto-shape | 1 once DA6_A02O or DA6_H02T (an event) has run; read by DA6_H02, DA6_H08, DA6_H08W. |
| `0x1722` | da2_c06w_done | med | auto-shape | 1 once DA2_C06W (a wall to blow up) has run; read by DA2_C06, DA2_C06L, DA2_C06T. |
| `0x172d` | da2_d03w_done | med | auto-shape | 1 once DA2_D03W (a wall to blow up) has run; read by DA2_D03, DA2_D03L, DA2_D03T2. |
| `0x1738` | da3_h05w_done | med | auto-shape | 1 once DA3_H05W (a wall to blow up) has run; read by DA3_H05, DA3_H05L, DA3_H05T. |
| `0x1743` | da3_c03w_done | med | auto-shape | 1 once DA3_C03W (a wall to blow up) has run; read by DA3_C03, DA3_C03L, DA3_C03T. |
| `0x174e` | da4_i04w_done | med | auto-shape | 1 once DA4_I04W (a wall to blow up) has run; read by DA4_I04, DA4_I04L, DA4_I04T. |
| `0x1759` | da4_b06w_done | med | auto-shape | 1 once DA4_B06W (a wall to blow up) has run; read by DA4_B06, DA4_B06L, DA4_B06T. |
| `0x1a0d` | da6_g09t_done | med | auto-shape | 1 once DA6_G09T (a door, a torch or a plate) has run; read by DA6_G09. |
| `0x1a21` | da6_a01w_done | med | auto-shape | 1 once DA6_A01W (a wall to blow up) has run; read by DA6_A01, DA6_A01L, DA6_A01T. |
| `0x1a2c` | da6_b08w_done | med | auto-shape | 1 once DA6_B08W (a wall to blow up) has run; read by DA6_B08, DA6_B08L, DA6_B08T. |
| `0x1a4b` | da5_b02m_done | med | auto-shape | 1 once DA5_B02M (a switch) has run; read by DA5_B02. |
| `0x1a9c` | da7_d03w_done | med | auto-shape | 1 once DA7_D03W (a wall to blow up) has run; read by DA7_D03, DA7_D03L, DA7_D03T. |
| `0x1aa7` | da7_i03f_done | med | auto-shape | 1 once DA7_I03F (a hidden passage or a room's puzzle) has run; read by DA7_I03. |
| `0x1b62` | da8_g05e_done | med | auto-shape | 1 once DA8_G05E or DA8_G05T (an event) has run; read by DA8_G05, DA8_G05A. |
| `0x1b63` | da8_b03w_done | med | auto-shape | 1 once DA8_B03W (a wall to blow up) has run; read by DA8_B03, DA8_B03L, DA8_B03T. |
| `0x1b70` | ca_010y_done | med | auto-shape | 1 once CA_010Y (an event) has run; read by MAP_B02. |
| `0x1b72` | da6_g07m_done | med | auto-shape | 1 once DA6_G07M (a switch) has run; read by DA6_G07. |
| `0x1c80` | da9_f06t_done | med | auto-shape | 1 once DA9_F06T (a door, a torch or a plate) has run; read by DA9_F06. |
| `0x1c9e` | s_019b_flag | med | auto-shape | Set and cleared by S_019B and S_030; read by MAP_D15D. |
| `0x1c9f` | ca_006a_done | med | auto-shape | 1 once CA_006A (an event) has run; read by S_072. |
| `0x1ca4` | da4_e07t_done | med | auto-shape | 1 once DA4_E07T (a door, a torch or a plate) has run; read by DA4_E07A. |
| `0x1ca5` | s_072_flag | med | auto-shape | Set by the scene S_072; read by DA4_E07T. |
| `0x1ca7` | map_b16c_done | med | auto-shape | 1 once MAP_B16C (an event that starts a scene) has run; read by MAP_B16, MAP_B16A, MAP_B16B. |
| `0x1caf` | map_g07e_done | med | auto-shape | 1 once MAP_G07E (an event) has run. |
| `0x1cb4` | map_g08e_done_1 | med | auto-shape | 1 once MAP_G08E (an event) has run. |
| `0x1cb5` | map_d07e_done | med | auto-shape | 1 once MAP_D07E (an event) has run. |
| `0x1cb6` | map_g08e_done_2 | med | auto-shape | 1 once MAP_G08E (an event) has run. |
| `0x1cb8` | map_g08e2_done | med | auto-shape | 1 once MAP_G08E2 (an event) has run. |
| `0x1cbd` | map_d07p_done_1 | med | auto-shape | 1 once MAP_D07P (an event) has run. |
| `0x1cbe` | map_d07p_done_2 | med | auto-shape | 1 once MAP_D07P (an event) has run. |
| `0x1cbf` | map_d07p_done_3 | med | auto-shape | 1 once MAP_D07P (an event) has run. |
| `0x1cc0` | map_d07p_done_4 | med | auto-shape | 1 once MAP_D07P (an event) has run. |
| `0x1cc1` | map_d07p_done_5 | med | auto-shape | 1 once MAP_D07P (an event) has run. |
| `0x1ccc` | s_039_flag_3 | med | auto-shape | Set by the scene S_039; read by MAP_A05. |
| `0x1cdd` | da_k02v_done | med | auto-shape | 1 once DA_K02V (a lever) has run; read by DA_K02, DA_K02L. |
| `0x1ce8` | da_k03v_done | med | auto-shape | 1 once DA_K03V (a lever) has run; read by DA_K03, DA_K03L. |
| `0x1cf3` | da_k04v_done_1 | med | auto-shape | 1 once DA_K04V (a lever) has run; read by DA_K04, DA_K04L. |
| `0x1cfe` | da_k04v_done_2 | med | auto-shape | 1 once DA_K04V (a lever) has run; read by DA_K01E. |
| `0x1d01` | map_d07c_done | med | auto-shape | 1 once MAP_D07C (an event that starts a scene) has run; read by MAP_D07A. |
| `0x1d03` | map_d07c_flag | med | auto-shape | Set and cleared by MAP_D07C; read by MAP_D07A. |
| `0x1d74` | da5_f07v_done | med | auto-shape | 1 once DA5_F07V (a lever) has run; read by DA5_F07. |
| `0x1d7a` | map_c08e_done | med | auto-shape | 1 once MAP_C08E (an event) has run; read by S_060. |
| `0x1d81` | s_074_flag | med | auto-shape | Set by the scene S_074; read by DA7_A09. |
| `0x1d83` | ca_015b_done | med | auto-shape | 1 once CA_015B (an event) has run. |

## ui-toggle

| address | name | conf | source | usage |
|---|---|---|---|---|
| `0x9fd` | room_events_off | high | investigation | 1 while an event script moves Elena into a room: the room's script then leaves its entrance and event cells free, so that arriving does not start them again. |
| `0xd99` | action_lock | med | investigation | Which of Elena's actions holds the input, so that a held button does not start it again. |
| `0xead` | return_to_field | med | investigation | 1 when an event script asks FIELD to rebuild the screen after it. |
| `0x1306` | load_succeeded | high | investigation | 1 when LOAD read a save, which TITLE tests. |
| `0x1307` | playing_as_mina | high | investigation | 1 while the player plays ミーナ, between S_030 and S_035. |
| `0x134d` | save_on_room_change | high | investigation | A test switch, always 0: while it is 1 each room change writes SAVER.DAT. |
| `0x136a` | controls_reverse_due | high | investigation | Set by MOVE_027 and S_051 to have FIELD swap the arrow keys, or swap them back; FIELD clears it. |
| `0x136b` | controls_reversed | high | investigation | 1 while the arrow keys are swapped. |
| `0x1380` | night | high | investigation | 1 at night: outdoors, the pictures are drawn darkened (FIELDNT). |
| `0x1d68` | night_kept | med | investigation | Keeps night while Elena is indoors (FIELDNT). |
| `0x1d82` | opening_seen | high | investigation | 1 once the opening has been shown. |
