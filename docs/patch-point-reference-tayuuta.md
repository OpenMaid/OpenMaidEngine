<!-- DO NOT EDIT -- generated from vm-map/patch-points-tayuuta.toml by tools/patch_points_build.py --build -->
# Named patch points — tayuuta (generated)

Stable site names for OMS fragments (`before site <name> { … }`; mod loader spec §5,
`docs/superpowers/specs/2026-11-03-mod-loader-design.md`). Each point lists its site per script revision;
a fragment compiles only against a revision its point lists.

## `tayuuta.animation.filled`

Script: `BTANINIT.BIN`

BTANINIT's exit: clip holds what the animation shown is made of, a clip for each of its five layers, by animation[…].clips, or nothing in a layer that has none. motion_animation is the animation x 6 + the rank. BTANIME plays the clips next. It runs BTANINIT for each animation of an attack or an item, and not with the animations of that side turned off.

| Revision | Site |
|---|---|
| `sha256:76b1e844cc6a86fbd8ad2ea28a3452b2ffd7bc06d9300a95113c859d0002e9d5` | `0x2881c` |

## `tayuuta.battle.began`

Script: `BTL.BIN`

A battle begins: screen_combatants holds who stands where, screen_enemy_count how many enemies there are, and their values are in combatant. Combatant 1 is the member who fights, active_member. The music is chosen and OUTBREAK has shown the battle's start. The first round comes next.

| Revision | Site |
|---|---|
| `sha256:6f5a1f9dcc20483cd9512393b8d433e7e0ab24b5c1d08e449ee9d14d6f9b0774` | `0x8bc` |
| `sha256:ccb245ec535323928648b8506b0983628df1992fed0215daa733a2ed02c1ed40` | `0x8bc` |

## `tayuuta.battle.done`

Script: `BTL.BIN`

The battle is over: battle_state is 1 when it was won, 2 when the party fled, 3 when it lost or used the way back, and 4 when the countdown ran out. member_earned_experience is what each member gets, the share for the rounds it took included, and level_up_changes the values they had. SETTLE comes next: it gives the experience and the levels, and shows them. What a mod changes in member_earned_experience is given.

| Revision | Site |
|---|---|
| `sha256:6f5a1f9dcc20483cd9512393b8d433e7e0ab24b5c1d08e449ee9d14d6f9b0774` | `0x630e` |
| `sha256:ccb245ec535323928648b8506b0983628df1992fed0215daa733a2ed02c1ed40` | `0x62d8` |

## `tayuuta.battle.round_done`

Script: `BTL.BIN`

A round of a battle is over: the party and every enemy have acted, and what ails them has taken or given its HP. What the round costs in party_vigor is taken next, then the countdown of a battle that has one (battle_countdown), and the next round begins. The round that ends a battle does not come here.

| Revision | Site |
|---|---|
| `sha256:6f5a1f9dcc20483cd9512393b8d433e7e0ab24b5c1d08e449ee9d14d6f9b0774` | `0x3f5d` |
| `sha256:ccb245ec535323928648b8506b0983628df1992fed0215daa733a2ed02c1ed40` | `0x3f27` |

## `tayuuta.boot.data_layered`

Script: `SYSTEM3.BIN`

After SYSTEM3 has run INIT2, which runs the sixteen table scripts. The game has no append and no script that runs an append catalog's scripts, so with a mod that has a startup script the link puts op 0x143 here, before everything mods insert: an insertion here, and a hook here, find the tables as the startup scripts left them. Control reaches here at every boot, and again while a load restores, with the save's cells back already (docs/tayuuta-data-tables.md, "The start" and "Saved state"). At a boot SYSTEM3 goes on to LOGO and OP, then to INIT, which writes the start values, and to TITLE.

Role `startup-scripts`: the link puts the call that runs the mods' startup scripts here.

| Revision | Site |
|---|---|
| `sha256:f5af6f147059ed345d6dddd02a06e3542cf580390e3b97a9c7d81ea61c19c37b` | `0x163` |

## `tayuuta.damage.calculated`

Script: `CALCDMG.BIN`

CALCDMG's exit: one attack is reckoned: attack_damage is the damage, below 0 for HP given back, and attack_result whether it hit: below -1 and above 1 it worked, 3 is a critical hit. acting_combatant attacks target_combatant, with the skill in used_skill_slot (0 a plain attack); combatant 1 is the member who fights. An item used or thrown comes here too, and then acting_combatant is 0. BTL takes the HP later.

| Revision | Site |
|---|---|
| `sha256:49755f918812a48f5d99fe17e1fd1d4ce2b16a8383df1dbbfdd82aa88639e97c` | `0x1649` |
| `sha256:eebcb73b445fefc2b879bce8c6f01640d4a853ab53692553203c7aeec903bce7` | `0x162e` |

## `tayuuta.day.passed`

Script: `FORWARDDAY.BIN`

FORWARDDAY's exit: a new day begins, at 6:00 (current_minute): the lodging is paid from money, the members' HP, MP and SP are given back (ADDHP), and the story flags that hold for one day are cleared. The scenes that end a day run it. The game does not count the days.

| Revision | Site |
|---|---|
| `sha256:7471ff14e078cc2080914c7790b7abddb8d2e0f085def82dfe36d3ae878d26cc` | `0x246` |

## `tayuuta.encounters.filled`

Script: `ENINIT.BIN`

ENINIT's exit: encounter_group holds the groups of enemies the floor draws from, the list floor_encounter_tables[current_floor] says, or none at 0. The floor's own map is not there yet. FLOOR runs it each time a floor is entered, and once more when a save made in the dungeon is loaded, for the list is not saved. ENCOUNT draws one of the groups.

| Revision | Site |
|---|---|
| `sha256:df88ac76caf6b3309b11b08dfeff53ac6d91c79bc1cd821aa55a43dbf6a52c59` | `0x5689` |

## `tayuuta.enemy.decided`

Script: `BTRTN.BIN`

BTRTN's exit: an enemy has gone through its routine and decided: acting_combatant is the enemy, current_routine its routine (routine), and routine_result what it will do, by its bits 2 (4) to attack the cell in routine_cell (column << 16 | row on the screen) with the skill in used_skill_slot or its weapon, and 3 (8) to use the item at routine_cell; bit 0 (1) says that it decided. What a mod writes there is what the enemy does. With 0 it walks next (MVRTN).

| Revision | Site |
|---|---|
| `sha256:56c8715cd2e06722fa95e1ed72be679aece8d4fd2085ef0bacd2a86ca5f1420e` | `0x19c` |

## `tayuuta.enemy.defeated`

Script: `BTL.BIN`

An enemy falls: target_combatant is the enemy, and what it is worth is in member_earned_experience already. Its unit is combatant[target_combatant].unit. It is taken off the floor next, and then what it drops is drawn: money, its items and the finds of its unit. The death of the member who fights does not come here.

| Revision | Site |
|---|---|
| `sha256:6f5a1f9dcc20483cd9512393b8d433e7e0ab24b5c1d08e449ee9d14d6f9b0774` | `0x2ffa` |
| `sha256:ccb245ec535323928648b8506b0983628df1992fed0215daa733a2ed02c1ed40` | `0x2ffa` |

## `tayuuta.enemy.made`

Script: `SETENP.BIN`

SETENP's exit: an enemy is made: made_combatant is its number, and combatant[made_combatant] holds its unit, level, HP, MP and SP, attacks, skills, weapon, armour and other items, worked out from unit[made_unit], the level and the difficulty. FLOOR makes a fixed floor's enemies with it, ENCOUNT a group met on the way, and BTL an enemy that joins in a battle.

| Revision | Site |
|---|---|
| `sha256:3234f011dbc9b3692999d4585b60f14010215be6f567ec38f88a22b281b731e3` | `0x97c` |

## `tayuuta.floor.entered`

Script: `FLOOR.BIN`

FLOOR's exit: the floor is there. Its map script has written the map or, for a floor made at random, SETFLOOR has made it; its enemies are made (combatant), its doors and stairs set, and its music chosen (field_music). current_floor is the floor and screen_x and screen_y the screen of the party. Nothing is drawn yet. The loading of a save made in the dungeon comes here too, with the combatants as they were saved.

| Revision | Site |
|---|---|
| `sha256:a6db931a390fbb5e9fac4cb268c62884443a93178e6f38571bab8fac651916f6` | `0xed3` |

## `tayuuta.game.started`

Script: `GAMESTART.BIN`

GAMESTART's exit: a play begins. The player has chosen the difficulty (difficulty) and, after a finished play, what to take over from it. SCJUMP has chosen the first scene (scene_section, 1: the prologue), and SYSTEM3 runs it next. A player who turns back goes to the title without coming here.

| Revision | Site |
|---|---|
| `sha256:5972819e194a2ff0b10af4102c7f8cfff68bf08cbe3d4c2fe11c9ca19d32e35d` | `0xf4b` |

## `tayuuta.item.added`

Script: `ADDITEM.BIN`

ADDITEM's exit: an item went into the bag or out of it: handled_item is the item, handled_item_rank its rank and handled_item_count how many, below 0 for a loss. script_result is its place in the bag, 0 when there was no room for it. Finds, shops and scenes all give items this way; what goes into the store uses ADDITEM2.

| Revision | Site |
|---|---|
| `sha256:22a73c492ea385313ac071d058bd6a87d838f21cfdb039e7995245171db21ec5` | `0x24a` |

## `tayuuta.loot.filled`

Script: `TRINIT.BIN`

TRINIT's exit: loot holds what found things are drawn from, the list loot_table says. FLOOR runs it with the floor's own (floor_loot_tables) each time a floor is entered, and once more when a save made in the dungeon is loaded, for the list is not saved. The scenes SC1900, SC1910 and SC1920 fill the list 2 or 3, draw from it, and fill the floor's again.

| Revision | Site |
|---|---|
| `sha256:99b6eef693d4e71f4105f7170d55b1257625337f905ed32e0b8f44a3b56f9882` | `0x48b7` |

## `tayuuta.scene.chosen`

Script: `SCJUMP.BIN`

SCJUMP's exit: the scene that comes next is chosen, by the story flags, the time, the chapter and more. scene_section is the section of the story, 0 for none, and system_mode is 1 when the scene starts now. scene_moment says who asked: 1 the start of a play, 2 the town when the party comes to it, 3 the dungeon, on a screen without enemies, after an event and after a lost battle. At 0 the town only asks what waits at each of its places: control comes here twelve times in a row, once for each town_place, and place_events[town_place] holds the characters to show there. What a mod writes to scene_section is what waits there; at the other moments system_mode and page_left have to be 1 too.

| Revision | Site |
|---|---|
| `sha256:7e21e4c8923bbe99a92226f238e86e7a40baf7300075f0693f39df71032f0383` | `0x250c3` |
| `sha256:c63f7f61f3d50ee27762a12fa08db649300f9b5e83b587bbf6723817851864a1` | `0x2506f` |

## `tayuuta.screen.entered`

Script: `ENCOUNT.BIN`

ENCOUNT's exit: the party has entered a screen, and whether enemies wait there is settled. screen_x and screen_y are the screen, screens_since_encounter the screens since the last enemies, 0 when some were made now, and screen_combatants says who stands where. FIELD runs ENCOUNT whenever the party comes to another screen, but not after a load.

| Revision | Site |
|---|---|
| `sha256:171e585c638a0fb3d5f87d4646d6a6b0c02e95be1825705db619d26e10b6ae57` | `0xb44` |

## `tayuuta.shop.stocked`

Script: `SHINIT.BIN`

SHINIT's exit: shop_goods holds what the shop sells, each as the item x 10 + the rank, and shop_goods_count how many there are. SHOP01, the buying page, runs it each time it opens and lists the goods next. What a mod adds there is on sale, for the price of the item.

| Revision | Site |
|---|---|
| `sha256:9b964e77a23a0bbada5705c9fc915ca656d1f28417cac00b887be46556883e52` | `0x1dcb` |

## `tayuuta.start.written`

Script: `INIT.BIN`

INIT's exit: the values a new game starts with are written (CHINIT): the five members (member) with their levels, skills and growths, and the time of the first day. SYSTEM3 runs INIT before each TITLE, so control reaches here at a boot and each time the title comes back. A load does not come here: it brings the save's values.

| Revision | Site |
|---|---|
| `sha256:143f64377040f66948addcc6963a4f9245ad0eaee8ec8b11c7b824d9cea5b93e` | `0x27` |

## `tayuuta.time.passed`

Script: `FORWARDTIME.BIN`

FORWARDTIME's exit: time has passed: current_minute is the minute of the day. In the dungeon the party has its HP, party_vigor and party_fullness changed by it already. Control reaches here with every screen the party enters, and with what the scenes and the town take.

| Revision | Site |
|---|---|
| `sha256:2f813e8922e7f79d5785b1ab7ee02d2d5e3f15833c8c9311bcc998a30f5bd8b3` | `0x11a` |
