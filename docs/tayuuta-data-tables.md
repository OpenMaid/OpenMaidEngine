# 峰深き瀬にたゆたう唄 data tables (`*INIT`), the floors, battles and saved state

Canonical home for how 峰深き瀬にたゆたう唄 (tayuuta, AGE 3.32I, the sixth SYS3 game) keeps its data. Names for the cells that
are understood live in [`vm-map/globals-tayuuta.toml`](../vm-map/globals-tayuuta.toml) (generated →
[`global-reference-tayuuta.md`](global-reference-tayuuta.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Ids of items, units, floors and the like are decimal, as the tables
count them.

**How far this goes (2026-12-27).** Nearly every array the table scripts fill has a name. What the field, a battle, the
routines and the shops do with them is read from the scripts that use them. "What is not decoded" at the end lists the
rest. The offsets are those of the installed files, version 1.01.

The game is a dungeon game with a town. Five members share one HP bar, one bag and one purse; one of them is active and
walks. A floor is seven by seven screens. The party walks over them cell by cell, and when enemies are on a screen, a
battle by turns is fought right there. The tables have the form of the other games': one array per field, ids as the index.
Each reading comes from this game's own scripts.

## The start

`SYSTEM3` is the first script:

1. It sets up the text boxes, and reads the options from the shared profile, or writes their defaults on a first run
   (`options_initialized`).
2. It maps the keys and the joystick, and preloads five scripts that are called without a wait: `ANIME`, `DRAWMAPF`,
   `DRAWMAP`, `MVSEEK` and `CALCMVRANGE`.
3. It runs `INIT2`, which calls 16 table scripts and then sets names of its own (the chapters, elements, kinds) and works
   out `level_experience`.
4. It shows `LOGO` and the opening movie (`OP`), then runs `INIT`, which calls `CHINIT` and sets the first day's time, and
   `TITLE`.
5. It loops over `system_mode` `G[0x0]`: 1 the scene in `scene_script_id`, 2 the town (`ALLMAP`), 3 a floor is entered
   (`FLOOR`), 4 its field (`FIELD`), 5 a battle (`BTL`).

**A new game** goes through `GAMESTART`: the difficulty (VeryEasy, Easy, Normal, Hard, VeryHard, Expert), whether enemies
are met at all (`encounters_off`), and whether the scenes of エウ娘 are in (story flag 933). Once a play was cleared, it can
also take over the members' levels, the skills, the money with the items, and the books, and only then is the line about
エウ娘 there. `GAMECLEAR` stores what is handed on in the shared profile.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `AFFADINIT` | boot | how elements meet, the experience of ranks and levels, the music of battles, how figures are cut |
| `EBINIT` | boot | 180 units: the five members and the enemies |
| `ITINIT` | boot | 402 items, with up to six ranks each; the skills' and the traps' among them |
| `SPINIT` | boot | 75 skills and 28 ailments |
| `MPINIT` | boot | 305 floors: kind, map script, stairs, places in the menu |
| `MPINIT2` | boot | the same floors: names, pictures, music, levels, what is on them |
| `LAINIT`, `OBINIT` | boot | the terrain types and the object types |
| `RTINIT` | boot | 906 routines of the enemies |
| `BTANINIT2` | boot | 644 battle animations with a row for each rank; the clips they are made of are in `BTANINIT`'s code |
| `CHINIT2`, `IMINIT`, `TMINIT` | boot | the books: 40 characters, 45 important things, 99 terms |
| `CGINIT` | boot | the gallery's pictures |
| `OPINIT` | boot | the help for each line of `CONFIG` and `GAMESTART` |
| `CHINIT` | before the title | the members' values at the start |
| `ENINIT`, `TRINIT` | as a floor is entered or a save in it loaded | the groups of enemies and the found things of the floor |
| `SHINIT`, `CIINIT1` to `CIINIT3` | on demand | the goods of a shop; what two items make |
| `CCINIT` | on demand | what a class brings, in tenths where it is a growth |
| `ORINIT` | on demand | the fortune teller's hints |
| `MPccff_…`, `MPEVccff_…` | on a floor | a fixed floor: its map with a script for each screen, and its events |

`AMINIT` is empty.

**Saved or not.** A save keeps the integer globals below `0x7b2be` and the string globals below `0x76f`. `CHINIT` writes
below, so what it writes is the start of a new game only, and a save carries its own. The other tables lie above, so a load
has them as the game's files say. The state of the floors lies below as well: the made floors with all their cells, the
events that have run, what was taken, and all 500 combatants.

**Tooling.** All from `age-reimpl/` with `--game tayuuta` ([the tools reference](tools-reference.md)): `init_image.py` runs
the 17 scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `global_map.py` and
`story_flags.py` give the access of every global.

## The options

`CONFIG` keeps the game's own options in the shared profile and sets the engine's (volumes, message speed, skip, auto, the
window's transparency) through its ops:

| Cell | Option |
|---|---|
| `game_speed` | ゲームスピード: 80, 60, 40, 20 or 1 ms for a step of the field and of a battle |
| `party_animations_skipped`, `enemy_animations_skipped` | 戦闘アニメ, for each side |
| `effects_skipped` | 画面切り替えフェード |
| `cursor_moved_to_choice` | 選択肢へのカーソル自動移動 |
| `item_page_not_kept` | アイテムページ記憶: 1 is OFF, the default |
| `save_questions_shown`, `shop_questions_shown`, `questions_shown` | 確認メッセージ: when saving, in the shops, and as bits for items, the flight home and the stairs |
| `log_clearing` | when the log of battles is cleared, as bits: at a load, in the dungeon, in each battle |
| `window_frame_shown` | メッセージウィンドウ装飾 |

## The scenes

`scene_section` picks a section of the story: `SCSELECT` turns it into the script that holds it (`scene_script_id`), and
`SCJUMP` decides after each one what comes next, by the moment it is asked at (`scene_moment`: the town, a new day, the
dungeon). The story's scripts are `SC####`, and `HOSOKU` holds small talks. A scene's
marks are the story flags `G[0xb3a]`, 2,000 of them; the tables name a flag as its number, and the routines as its number
and 1000. `chapter` counts from 0 (序章) to 15 (終章), and `chapter_texts` has a number, title, season and month for each.

Flags the systems read:

| Flag | Meaning |
|---|---|
| 900 to 903 | which of the two bonds (`member_bonds` 2 セフィリア and 3 ミュリ) is ahead |
| 905, 906 | that bond is above 0 |
| 907 | the money is below 0 |
| 911 to 915, 916 to 920 | a member holds a weapon, wears an armor (`SETADVFLAG`) |
| 923 | a battle was lost; some scenes set it, too |
| 929 | no enemies are made (`ENCOUNT`) |
| 933 | the scenes of エウ娘 are in |
| 960 to 987 | `skill_learned` of the skills 1 to 28 |
| 1001 to 1014 | the chapter is that far (`SETCHAPTER`) |
| 1082 | a member's class can change |
| 1517 to 1526 | the furniture that was bought, items 71 to 80, which `SHOP14` draws into two rooms |
| 1000 | a play was finished once |
| 305, 603, 951, 952, 950, 953, 954, 955 | the keys of the doors, object types 16 to 23 in this order |

## Time

`current_minute` is the minute of the day. `FORWARDTIME` adds `minutes_to_pass`: 2 for a screen known already, 5 for a new
one, more for searching and for what the story does. A battle takes 15 minutes and 3 of the 満腹度. In the town `ALLMAP`
passes 1, 10 or 60 minutes, or goes to 6:00, 12:00, 17:00, 19:00 or 22:00. `time_of_day` changes at 6:00, 12:00, 17:00,
19:00 and 21:00.

In the dungeon each minute also takes the level of 毒 from the HP, and gives five times its rank with accessory 912. Every
five minutes `party_vigor` goes up by one and `party_fullness`, 0 to 99, down by one. At 21:00 the party goes home. Whenever
it flies home, by its own wish, at night or beaten, everything in the bag that is not worn is lost. `FORWARDDAY` begins the
next day and takes the rent, 15 ブロール or 50, and the money can fall to -999,999.

## The members

`member_…` is keyed 1 to 5: フィーノ, セフィリア, ミュリ, クロエ, フォーチェラ. `member_flags` says who is there. Values are kept in tenths,
so that a level can add less than one. `active_member` walks and fights; `SETCHP` writes it into combatant 1, with the
shared `party_hp`, what its weapon and armor add to a fight, and what its accessory adds to its MP and SP and brings as
ailments.

**A level** comes at `level_experience`, the whole experience by member and level. `LVUP` adds the member's growths. A
class ends at `class_level_limits` (50, 100, 200, 500 and 999); `CLASSCHANGE` (shop work 12) sets the next one, whose
growths, animations and skills `CCINIT` holds.

**The bag** has 100 places and a weight the party can carry (`bag_weight`, `party_carry_limit`), to which everybody adds who
joined once. What is worn lies in it too: `member_weapon_slots` and the like are places in the bag. The store holds 500.
`quick_slots` has ten, all shown on the field: a value up to 100 is a place in the bag, from 101 a skill, 100 +
(member - 1) × 5 + its place in `member_skills`.

## Items

`item_…` is keyed by item and rank, 0 to 5 (Ｅ to Ｓ); rank 0 is a broken weapon or armor. Kinds: 1 アイテム, 2 汎用 (the claws
and breaths of enemies), 3 剣, 4 槍, 5 絵札, 6 斧, 7 弓, 8 軽装, 9 重装, 10 装飾, 11 skills, 12 traps. Three shapes of rows:

- `[item][6]` by rank;
- `[item][24]` by rank × 4 + kind of attack: 0 物理, 1 魔法, 2 肉体, 3 精神 (`item_hits`, `item_evasions`, `item_attacks`,
  `item_defenses`);
- `[item][180]` by rank × 30 + ailment (`item_ailment_changes`, `item_ailments_carried`).

**Use and wear.** `item_uses` is how often it can be used. A weapon loses one with each attack; an armor loses one with each
hit and what the attacker's `item_armor_wears` says. Without any left it counts as rank 0 until it is repaired.

**Ranks.** After a battle won every worn thing and every learned skill gains 2 experience, and the rank of accessory 911 on
top; `item_rarities` and `skill_growth_rows` pick the row of `rank_experience`, and `ADDITEXP` and `ADDSKILLEXP` raise the
rank.

**Reach.** `item_near_ranges` to `item_far_ranges` is how far it reaches; a near range of 99 leaves a broken 絵札 none.
`item_reach_modes` is how it gets there, and the column of `terrain_shot_through` and `object_shot_through` that stops it:
0 (most weapons) and 2 (magic, 絵札) every cell near enough that lets it in, 1 (things thrown, bows, breaths) only the eight
straight lines, up to the first cell in the way. `item_area_shapes` and `item_area_sizes` are how it spreads:

| Shape | Hits |
|---|---|
| 0 | the one cell |
| 1 | the straight line through it, as many combatants as the size and one more |
| 2 | everything around the attacker |
| 3, 5 | everything within the size's steps of the target; 5 leaves the attacker's cell out |
| 4, 6 | the same, with the animation on each cell |

**`item_attacks`** is what a worn thing adds to 攻撃 and what a trap strikes with. For a skill it is a percentage of its
user's whole 攻撃.

`dropped_items` and `shop_goods` write an item as item × 10 + rank.

## The skills

`skill_…` has ranks like the items. `skill_uses` says when one works: 1 chosen, 2 chosen by an enemy to summon, 3 by itself
in its owner's attack, 4 when its owner is attacked, 5 on the way, 6 always, 7 by the routines alone. A chosen one is an
item too (`skill_items`), which holds its strength, reach and cost. The members' are 1 to 28:

| Skill | What the scripts do |
|---|---|
| 1 仕掛け | member 1 sees and takes traps apart, opens hidden doors |
| 7 貫通 | the target's defense does not count |
| 8 魔物封鎖, 12 呼び寄せ | fewer or more enemies while its owner is active (members 2 and 3) |
| 10 カウンター, 15 反射 | an attack is answered |
| 14 瞬間転移 | its owner can step to any free cell; an enemy's is drawn anew each round |
| 16 障害物 | member 4 breaks walls, and pushes the rocks of object types 6, 7 and 8 from rank 1, 3 and 5 on |
| 18 ノックバック | the target is pushed back |
| 23 影縫い | the target gets 麻痺 |
| 42 逃亡, 43 分裂, 76 消滅 | enemies' alone, by routines |

## The ailments

`ailment_…` has levels 0 to 5. 1 to 4 are a broken weapon, a broken armor, no MP and no SP. 5 呪い lowers the experience by
a fifth for each level, 6 毒 takes HP, 7 to 10 are 混乱, 麻痺, 束縛 and 酔い. 11 to 28 help: 高揚, 再生 and one each for 命中,
回避, 攻撃 and 防御 of the four kinds. `ailment_attack_kinds` says whose 命中 and 回避 decide whether it takes hold, and
`ailment_endings` when it goes: never by itself, in the town, or with the battle too.

## The floors

`floor_…` is keyed by floor: 1 to 74 are fixed, 100 to 330 made at random. A floor is 7 × 7 screens of 11 × 9 cells whose
edges lead to the next screen, so that 9 × 7 are inside: 63 × 49 for the floor.

**A fixed floor** has a map script (`floor_scripts`). It sets the kinds of the floor's objects, things and events, the
enemies, their places and the difficulties they are there at (`combatant_difficulties`), and `map_screen_scripts`, a
small script for each screen with its cells. A second script, `MPEVccff_…`, holds what its events do, by
`running_event`.

**A floor made at random** is laid out in this order:

1. `SETFLOOR` grows it screen by screen. `floor_sizes` sets the size, and chance the number of screens: 3 to 9 at 1, 3 to 25
   at 2, 3 to 49 at 3. `floor_branchings` says beside how many others a screen may come: 3 exactly one, so that dead ends
   come about, 2 one or two, 1 any number.
2. `SETSTAIRWAY` picks the screens and the cells of the stairs, or takes the fixed ones (`floor_stair_columns`,
   `floor_stair_rows`, counted over the whole floor). For every hundred tries that fail the floor goes one
   size up (`made_floor_extra`).
3. `SETFLOOR` opens the ways between the screens at the cells `floor_way_columns` and `floor_way_rows` allow. A plain
   screen has pillars, and each of them and the wall that grows from it becomes what `floor_wall_weights` draws: 床, a
   high or a low wall, water, 床 with a 飛行結界, or 柱.
4. It puts in what `floor_object_counts` asks for: screens behind a 隠し扉, screens behind a 壊れる壁, the chance of a special
   scene at a dead end (`SELEXTRA` picks one of 1901 to 1923, `SETEXTRA` sets it up), and screens with the large block
   of the object types 95 to 99.
5. It lays `floor_loot_counts` found things, drawn from `TRINIT`'s list.

Twenty floors are kept (`made_floors`), with their cells (`made_floor_cells`: terrain | object << 8 | thing << 16 | event <<
24). The arrays for the state of a hundred floors hold the fixed ones at their own number and these from 80 on.

**A screen** is, in `map_screens`, 1 plain, 3 with the stairs up, 5 with those down. Bit 3 marks a 保存の羽 or a place to come
in, 16 that the party has been there, 17 that the rocks stay where they are.

**Terrain and objects.** `LAINIT` and `OBINIT` describe the types; `FLOOR` copies them to the floor's own numbers, and a map
script can change those. Both say for each way to move (飛行, 水中, 歩行) whether it can go there, and what an attack goes
through. Anyone pushes the 移動岩 of types 4 and 5.

Object types: 1 保存の羽 (saves), 2 記憶の柱 (registers the floor for `DUNGEON`'s list), 3 地図, 4 to 8 移動岩, 9 壊れる壁, 10
隠し扉, 11 仕掛け扉, 12 to 15 doors that are shut while enemies are there, 16 to 23 doors with a key, 24 宝箱, 25 the empty
one, 26 飛行結界, 27 帰還の門, 28 回復の泉, 29 the entrance of the 魔神迷宮.

**Events.** `event_kinds` are bits: 0 it runs once, 1 when the party steps on the cell, 3 when it walks against it, 16
nobody passes the cell until it has run, 17 nobody passes while it can run, 20 it needs the flags of
`event_flags_needed`, 21 those of `event_flags_excluded` stop it. On a made floor `made_floor_event_kinds` has a number
from 1 to 21 instead, which `FLOOR` turns into these bits.

## The field

`FIELD` keeps the party at `screen_x`, `screen_y`, `leader_x` and `leader_y`. It draws through `DRAWMAP` with `field_music`
and lets `game_speed` pass between two steps. Walking against a thing takes, opens, reads or talks.
Its buttons change the member, open the bag and the pages of the members (`ITEM`), the books (`INFO`), the map (`DUNGEON`),
`SAVE` and `CONFIG`, use one of the ten quick slots, whose icons show the rank, the experience or the uses left
(`quick_slot_view`), and fly home. While the space key is held, what is higher than a figure turns half see-through
(`tall_things_faint`).

When a new screen has enemies (`screen_enemy_count`), they get all their HP back, `battle_state` becomes 1 and `system_mode`
5.

## Encounters and treasure

`ENCOUNT` runs on each new screen that is a plain one (`map_screens` 1) without fixed enemies, stairs or things of note.

1. `screens_since_encounter` goes up by one, and picks the column of `floor_encounter_chances`: 1 to 3, 4 to 6, 7 to 9,
   10 to 12, more. The skills 魔物封鎖 and 呼び寄せ of the active member change the chance.
2. One of twelve groups is drawn, which `ENINIT` filled by the floor's `floor_encounter_tables` when `FLOOR` entered it or a
   save in the dungeon was loaded. A group's weight is `encounter_weights`, and
   after eight hours in the dungeon its second value is added every ten minutes.
3. `SETENP` makes the group at combatants 420 to 499, and `encounter_formations` says where it may stand: 0 anywhere, 1 not
   next to the party, 2 at least four steps away, 3 and 4 the same two with each within two steps of the one before. Five
   groups are kept, so that a screen the party comes back to still has its enemies.

**A made enemy** has the level of `floor_levels`, more or less by up to `floor_level_spreads`, within the unit's own
bounds. The difficulty then moves it: by -20, -10, 0, 15, 30 or 50 levels. A value is (base + growth × (level - 1)) / 10
and what it wears.

What it wears (places 0 to 2 of `unit_items`) it always has, at the rank of `difficulty_item_ranks`, and leaves it
behind by `unit_item_chances`. What it carries (places 3 to 7) it has by that chance, at a rank drawn by
`floor_item_rank_weights`, and then always leaves it. `unit_thefts` is the one 盗む can take.

`TRINIT` fills the found things in the same way by `loot_table`, which `FLOOR` sets to the floor's `floor_loot_tables`.
`SETTREASURE` draws one of them. The scenes `SC1900`, `SC1910` and `SC1920` fill another list before it draws.

## The combatants

Everything that fights is one of 500 combatants, on the field and in a battle alike: 1 the active member, 2 to 99 the
enemies of a fixed floor, 100 to 419 those that split or were summoned in a battle, 420 to 499 those `ENCOUNT` made, five
groups of sixteen. `combatant_…` holds
their values, and `floor_combatant_flags` whether one is still there. `combatant_cells` counts over the whole floor.

## A battle

`BTL` is one long script over the same screen. The player's turn comes first: walk (`MVSEEK` marks the cells in
`view_cell_flags`), attack, use a skill or an item, change the member. A step, standing still or an attack ends the turn; an
item or a change of the member does not. Then each enemy runs `BTRTN`, which attacks or uses a skill or an item, and those
that did nothing run `MVRTN` and walk, up to `unit_move_ranges` cells.

**An attack** (`CALCDMG`), for each combatant hit:

1. Hit: 命中 of the attacker - 回避 of the target, in percent, with what the weapon or skill and the ailments add.
2. The defense is a share of the target's 防御: all of it from the front, `combatant_side_defenses` percent from the side,
   `combatant_back_defenses` from behind.
3. Damage: (攻撃 - 防御) × `element_damage_rates[element of the attack][element of the target]` / 100, from 1 to 999. A critical
   hit raises the 攻撃 by half before the 防御 is taken off.
4. `CALCILL` works out the ailments the hit brings.

A trap that goes off has 命中 by its owner's 仕掛け and 障害物, and the target 回避 by its own (`hit_base`, `evasion_base`).

**Its end.** `battle_state` 2: the party fled over the edge. 3: the HP are gone, or the party flew home. 4:
`battle_countdown` ran out, which two floors set to ten turns. When no enemy is left the battle is won.

**Experience.** At an enemy's death each member gets three tenths of its `unit_experience`, the active one three more,
and a fifth is shared by the damage each did. Another fifth is shared at the end by the turns each was active. `SETTLE`
adds it all after a battle won. 呪い takes from a member's experience, accessory 910 adds to it, and accessory 911 adds to
that of its things and skills.

## The routines

An enemy's routine (`unit_routines`, by difficulty) has twenty steps. Each has an action, a chance, three values and two
flags. `BTRTN` goes through the actions from 51 on and `MVRTN` through the ones before, both in a battle (`MVRTN` stays when
nothing decides). Each action is a small script; the first that decides something ends the search. It says what in
`routine_result`: 3 it moves, 5 it attacks and 9 it uses an item, with the cell of the screen (column × 65536 + row) or the
place among its things in `routine_cell`.

| Action | Script | What it does |
|---|---|---|
| 1, 2, 3 | `RTN_M001`, `M002`, `M003` | stays; turns to the player; turns when it stands before a way out |
| 11 | `RTN_M011` | a step at random |
| 12 | `RTN_M012` | walks up to the player |
| 13 | `RTN_M013` | walks to the nearest way out |
| 14 | `RTN_M014` | walks to the nearest thing that lies on the floor |
| 15 | `RTN_M015` | walks to where its weapon reaches the player |
| 16 | `RTN_M016` | walks away from the player when at most a steps away |
| 17 | `RTN_M017` | walks away from the player |
| 18, 19 | `RTN_M018`, `M019` | 15 and 17, when the active member is a |
| 20 | `RTN_M020` | walks to column a, row b |
| 21 | `RTN_M021` | walks to the nearest other enemy |
| 51 | `RTN_B001` | attacks with its weapon |
| 61 | `RTN_B011` | a skill at random |
| 62 | `RTN_B012` | skill a |
| 63, 64 | `RTN_B013`, `B014` | skill a while its HP are at least, or at most, b percent |
| 65 | `RTN_B015` | splits (skill 43) while its HP are at least a percent and fewer than sixteen enemies are there |
| 66 | `RTN_B016` | flees (skill 42) when its HP are at most a percent |
| 67 | `RTN_B017` | summons with a skill of use 2 |
| 68 | `RTN_B018` | vanishes (skill 76) once combatant a is gone |
| 71 | `RTN_B021` | uses item a, of rank b or lower |
| 72 to 74 | `RTN_B022` to `B024` | an item while its HP, MP or SP are at least c percent |
| 75 to 77 | `RTN_B025` to `B027` | an item when its HP, MP or SP are at most c percent |
| 78 | `RTN_B028` | an item that cures what it has of the ailments 6 to 11 |

## The town

`ALLMAP` shows twelve places. Going to one asks `SCJUMP` for the scene there, and `place_events` holds the small
pictures of up to three characters who wait at each. Four of the places are shops, and one leads into the dungeon.
`DUNGEON` is the map of its floors: to look at from the field, a battle and the menu, and to choose a floor from at a
帰還の門 (`dungeon_mode`), one with a touched 記憶の柱 (`floor_marks`, `floor_menu_places`).

## The shops

`SHOPMAIN` opens a list of works by `shop_menu`: 1 to 4 the shops, 5 to 7 rooms. Leaving it heals the party. Each work is a
script:

| Script | Work |
|---|---|
| `SHOP01` | buy; `SHINIT` fills `shop_goods` by the story flags and `shop_entered`: 1 weapons, 2 armor and 3 accessories, all in the workshop, 4 the church's things |
| `SHOP02`, `SHOP06` | sell, from the bag and from the store |
| `SHOP03`, `SHOP07` | 合成, 100 ブロール: a material (items 81 to 111, `item_crafting_kinds` 2), the weapon, armor or other item it goes into (`synthesis_results`) and, if one likes, a third (`synthesis_extra_results`) |
| `SHOP04`, `SHOP08` | repair |
| `SHOP05`, `SHOP09` | 調合, 10 ブロール: two items, by `mixing_results` |
| `SHOP10` | the fortune teller: the first hint of `ORINIT` whose flags are open |
| `SHOP11` | lifts a curse, 100 ブロール |
| `SHOP12` | changes a class |
| `SHOP13` | the store |
| `SHOP15`, `SHOP16` | 改造, 100 ブロール, at the highest rank: one of `item_remodel_results` |
| `SHOP14` | the furniture in a room |
| `SHOP17` | the whole bag: what is worn and the quick slots |

## The books

`INFO` opens them: characters (`character_book_…`), enemies (the units by `unit_book_orders`, once in `units_met`),
items (`items_met`), important things (`treasure_…`), terms (`term_…`) and ailments (`ailment_texts`, three lines a
level). The shared profile keeps which pictures were seen.

## Battle animations

An item has an animation (`item_animations`), and a figure has its own (`combatant_animations`: 0 the attack with the
weapon, 1 to 5 the skill in that place). There are 644 with a row for each rank, and `motion_animation` is the row
shown: animation × 6 + rank. `animation_clips` names the clip on each of five layers and `animation_starts` the frame it
begins at: layer 0 is the acting figure itself, 1 lies over it, 2 to 4 on each cell that is hit, 3 and 4 only where the
attack worked.

`BTANINIT` fills `clip_…` for each layer: picture, grid, place, frames with their opacity, two sounds. `BTANIME` counts
`motion_frame` up, and `DRAWMAP` draws the layers with the field, by `cell_effects`.

## What is not decoded

- Two arrays no script reads: `G[0x122f4f]`, by item and rank, and `G[0x13bbed]`, by unit, which is 0 for all.
- Two more columns of `TRINIT`'s lines (`G[0x8a4a6]`, `G[0x8a4b2]`), which no script reads.
- The clips' own numbers: `BTANINIT` is a chain of tests on 656 of them.
- What the most of the 2,000 story flags mean; the scenes that set them are in the script index.
