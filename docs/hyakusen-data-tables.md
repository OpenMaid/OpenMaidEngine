# 百千の定にかわたれし剋 data tables (`*INIT`), the field, battles and saved state

Canonical home for how 百千の定にかわたれし剋 (hyakusen, AGE 5.02, the first SYS5 game) keeps its data. Names for the cells
that are understood live in [`vm-map/globals-hyakusen.toml`](../vm-map/globals-hyakusen.toml) (generated →
[`global-reference-hyakusen.md`](global-reference-hyakusen.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Ids of items, units, maps and the like are decimal, as the tables count
them.

**How far this goes (2026-12-29).** Nearly every array the table scripts fill has a name. What the field, a battle, the
routines, the towns and the shops do with them is read from the scripts that use them. "What is not decoded" at the end
lists the rest. The offsets are those of the files as installed, with appends 1 and 2.

The game is a role-playing game by the makers' line that led to 封緘のグラセスタ and 天結いラビリンスマイスター: a party of members
walks over dungeon maps, and meets enemies in battles by turns, five places wide. The tables have the form of those games':
one array per field, ids as the index, written from scratch at every start. Where a script is the older games' too, this
game's own copy was read.

## The start

`SYSTEM5` is the first script:

1. It reads the options from the shared profile (`LOADCONFIG`), or writes their defaults on a first run (`INITCONFIG` and
   its seven parts), told apart by `options_stored`.
2. It runs `INIT2`, which sets names and constants of its own, then calls the table scripts (below), then each installed
   append's `AUTORUN`, and last maps the pad and preloads the scripts the page calls without a wait.
3. It shows `LOGO`, runs `INIT` and opens `TITLE`.
4. It loops over `system_mode` `G[0x0]`: 1 the scene in `current_scene_id`, 2 the novel page, 3 the world map (`ALLMAP`),
   4 the field (`FIELD`), 5 a battle (`BTL`), 6 a town (`TOWN`), 7 a shop's front (`DEAL`), 8 and 9 the minigames (`EXTRA`,
   `EXTRA2`). Any other number stops the game with 不正な実行モード. `system_next_mode` holds the mode that follows a scene.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `SCINIT` | boot | 529 scenes: their scripts |
| `EBINIT` | boot | 376 units: members, enemies, and those who only speak |
| `CNINIT`, `CVINIT` | boot | 60 speakers' names; the voices of the option page |
| `ITINIT` | boot | the items, and with them the arts, the spells and what enemies do |
| `SKINIT`, `FOINIT`, `ILINIT`, `CLINIT` | boot | the skills, 15 formations, the conditions, the titles |
| `AFINIT` | boot | how elements meet, how races resist |
| `MPINIT` | boot | 287 maps and the 88 floors they make up |
| `ATINIT`, `LAINIT`, `OBINIT`, `OBINIT2`, `SYINIT` | boot | the small maps, 14 kinds of ground, 139 kinds of object, 23 enemy symbols |
| `MBINIT`, `MSINIT` | boot | 48 people who stand about, and where |
| `AMINIT`, `WDINIT` | boot | 45 areas of the world map and its 16 moving pictures |
| `DIINIT`, `EEINIT` | boot | what a place to gather gives; how often an encounter comes |
| `RTINIT`, `GAINIT` | boot | how enemies fight; the rules a player gives a member |
| `MIINIT`, `FAINIT`, `TUINIT` | boot | the missions, the objectives, the tutorials |
| `BTEFINIT2` | boot | 919 effects of a battle, each up to nine parts |
| `VIINIT`, `CIINIT`, `BIINIT` | boot | the glossary, the character book, the rules book |
| `CGINIT`, `SPINIT`, `MUINIT`, `SNINIT`, `EUINIT`, `ININIT` | boot | the extras: pictures, replays, music, the guide |
| `OPINIT1`, `OPINIT2`, `GSINIT` | boot | the lines of the option pages; the choices of a new game |
| `HUINIT2`, `FIINIT2`, `MNINIT2` | boot | what every hunting ground, fishing ground and mine shares |
| the hook chains | on demand | what the thing in play has: see "Hook chains" |
| `MPnnn`, `MPEVnnn` | on a map | a map's sprites, walls, ground, objects and events; what its events do |

**Appends.** Each table exists as `$1$…` and `$2$…` too, and an append's `AUTORUN` runs its own after the base game's, in
the same order. They only add or overwrite records. The files hold a third set, `$12$…`, that belongs to an append made up
of two: `AUTORUN` calls it only when the append before it is there as well, and in this install it is not.

**Saved or not.** A save keeps the integer globals below `0x17e709`, the string globals below `0xbc2` and 21 floats. Every
table named above lies higher, so a load has them as the game's files say, a mod's change included. What a play makes of
them lies below: the members with their levels, skills and what they wear, the stock, the flags, and the state of every map
and floor. One thing crosses over: each time it comes up, `FIELD` copies a floor's object kinds into
`floor_object_state_kinds`, which is saved. It leaves out an object that was used (`floor_object_flags`), which keeps the kind
it became.

**Tooling.** All from `age-reimpl/` with `--game hyakusen` ([the tools reference](tools-reference.md)): `init_image.py` runs
the scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `global_map.py` and
`story_flags.py` give the access of every global.

**A flag in a table is its number + 1**, because 0 stands for none. The events of a map alone name a flag as it is
numbered (`map_event_required_flags`).

## Hook chains

Data that is needed only for the thing in play comes from a chain: 32 slots, slot 0 the base game's script and slot n that
of append n. A loader clears the cells, then runs the slots in order. Where the table says "first", the walk stops at the
script that sets `chain_handled`; else every slot is asked.

| Chain | Asked by | About | Walk |
|---|---|---|---|
| `SCJUMP` | the modes | `scjump_context_id`: which scene comes next | all |
| `TUMES` | `TUTORIAL` | `tutorial_id`: a page | all |
| `EVINIT`, `CSINIT` | the scenes | an event picture's parts; a speaker's standing picture | all |
| `ABINIT` | `SETABI` | `growth_unit_id`: its values and skills by level | all |
| `FLINIT` | `SETFLOOROBJ` | `field_current_floor`: its objects | all |
| `COINIT` | `SETMAPTEX` | the leader's sprites | all |
| `SIINIT` | `SETSITE` | `town_in_play`: its places | all |
| `SHINIT` | `SETSALE` | `shop_in_play`: its wares | all |
| `DUINIT` | `BTL` | `fixed_battle_id`: enemies, background, music, levels, what follows | all |
| `FSINIT` | `SETGUEST` | `guest_sortie_in_play`: the party of a battle that has its own | first |
| `ENINIT` | `SETENC` | `encounter_group`: the parties that may come | first |
| `ESINIT` | `SETPARTY` | `enemy_formation`: up to ten enemies | first |
| `BFINIT` | `SETBF` | a battle's background | first |
| `LOINIT` | `SETLOGIC` | a member's first rules for fighting alone | first |
| `SAINIT` | `BTLMAIN` | `battle_talk_in_play`: what an enemy says and does | first |
| `SLINIT`, `RLINIT`, `HUINIT`, `FIINIT`, `MNINIT` | `SETSLAB` and the like | a puzzle, a ground, a mine | all |
| `SGINIT`, `MGINIT` | `SORTGAME`, `MOWGAME` | the sorting game, the gathering game | all |
| `BTANINIT` | `ANIME` | how a unit moves in its attack | first |
| `BTEFINIT` | `ANIME`, `BTLMAIN` | an effect's parts | all |
| `BTLEND` | `BTL` | run after every battle | all |

## The options

The shared profile keeps the options; `INITCONFIG0` to `INITCONFIG6` write the defaults, a page each. The names of the cells
in the registry say which option each is. Some are not the usual kind:

- `cursor_follow_bits`, `animations_off_bits`, `confirm_save_load` and `confirm_commands` hold several switches as bits.
- `maze_frame_rate` 迷宮ＦＰＳ (60 or 30), `always_run` 常時俊足移動 and `random_encounters_off` ランダムエンカウントを無効 are the field's.
  The last two lie in the saved cells, so they belong to a play.
- `battle_message_time` and `battle_message_waits_voice` are a battle's.
- Two items of the first page that later games of the line have, Live2D and the effect movies, are left out of the list;
  their cells are there and nothing changes them.

## The scenes

`SCINIT` gives a scene its script. After each one `ADDPROG` counts, for every scene played, how much came since, and
`SCJUMP` is asked with `scjump_context_id`:

| Context | Asked | For |
|---|---|---|
| 1 | `ALLMAP`, before the world map shows | a scene that comes by itself |
| 2 | `FIELD`, on entering an area | the same in a dungeon |
| 3 | `ALLMAP`, for a town | the scenes that wait at the town's places: `town_site_scenes` with their order, kind and speakers |
| 4 | `DEAL` | a scene in a shop, by town and place |
| 5, 6 | `BTL` | before and after a battle |

Each rule carries a number, `scjump_priority`: the lowest wins, and an append's rule can win over the base game's.

`scene_played_flags` has one flag for each scene, 1 once it was played. Above the scenes' own numbers it holds what else the
story keeps:

| Flag | Meaning |
|---|---|
| 8000 | a play was finished before |
| 8001 | 周回イベント, the events of a second play |
| 8002 | the menu's pages, the save and the options are shut |
| 8003 | the easier battles: 1 or 2 |
| 8602 to 8631 | a formation's second and third level |
| 9000 + i | key item i is held, for i below 1000 |

`scene_seen_flags` is the same over all plays. It lies in the shared profile and opens the glossary, the character book and
the replay list.

## A new game

`GAMESTART` shows `GSINIT`'s choices: the tutorials, the difficulty, and after a finished play what it takes over and four
switches (`new_game_switch_bits`): クローンモード lets the members of the play before fight from the beginning, 周回イベント, no
upper limit for the enemies' levels, and doubled enemies.

`INITGAME` then clears the saved cells. Members 1 マルク and 3 ルイリ join, the roster is empty, 1, empty, 3, empty,
formation 1 is known, the world map stands at area 5, and scene 0 plays.

`GAMECLEAR` stores what can be taken over in the shared profile: for each member level, experience, row, trust, what stones
added, what is worn, the learned skills and arts, the rules; for the party the money, the formations, the stock (without
`item_not_carried_flags`) and what the shops sold and got.

## The gallery

`CGINIT` lists event pictures by 250 x tab + 10 x thumbnail + place, `SPINIT` the replays by 10 x page + place, `MUINIT` the
music, `EUINIT` the guide. `cg_seen_bits` has a bit for each part of a variant seen. `SETMEMOIR` counts all of them.

## The information pages

`VIINIT` (84 entries), `CIINIT` (31) and `BIINIT` (90) fill the glossary, the character book and the rules book; `SETINFO`
opens an entry by `scene_seen_flags`, or by a speaker met. The rules book is the best description of the rules there is: it
names 信頼値, TRUST連撃, BOOST解放 and AUTO.

`FAINIT` has the 135 objectives of ルートマップ. `SETFATE` works out `objective_states` from three pairs of flag lists: when it
appears, when it is done, and when it is closed without that. `TUINIT` has 28 tutorials; `SETTUTORIAL` picks one whose flags
fit, and `TUMES` draws its pages.

## Speakers and voices

`CNINIT` names a speaker: the whole name, and up to six forms, some for before it is known. `speaker_met_marks` says which
one the page may use. A speaker's voice is the unit's with the same number (`unit_voice_characters`), and `CVINIT` puts voices
together into the settings of the option page, each with a volume and a text colour.

## Units

`EBINIT` keeps members, enemies and speakers in one table:

- **Values.** `stat_names`' order is HP, SP, 命中, 回避, 物攻, 物防, 魔攻, 魔防, 運, 痛打, 敏捷, 詠唱. `unit_base_stats` hold at
  `unit_start_levels`, and `unit_growth` adds hundredths for each level above.
- **What it is.** Two races of fifteen, two body types (a dragon, a slime, a flier), an element.
- **What it fights with.** `unit_default_weapons`, one for each hand, while no weapon is worn; `unit_initial_equipment`,
  `unit_skills`, `unit_moves`.
- **What it leaves.** `unit_drop_items` with chances in thousandths. For a member the same cells hold what it brings along.
- **Its routine**, for an enemy.
- `unit_battle_bgm` makes a unit a boss: no fleeing, some conditions do not touch it, some skills work only on it.

An enemy's level (`SETEN`) starts from `enemy_base_level`, the highest level in the party, is kept between the least and
the most level the map or the fixed battle gives, and gets `party_slot_level_offsets`. The hard difficulty adds a twentieth of
the growth to each value. Flag 8003 leaves three quarters or half of all values but 命中 and 回避.

## The members

| Id | Member | Id | Member |
|---|---|---|---|
| 1 | マルク | 9 | セレストラヴィ |
| 2 | ソフィア | 10 | ヴェラ |
| 3 | ルイリ | 16 | エウシュリーちゃん |
| 4 | ロラン | 17 | アセリア |
| 5 | シャルロット | 21 | セラヴァルウィ (append 1) |
| 6 | アルヴィナ | 22 | メティサーナ (append 2) |
| 7 | エルネス | 23 | ヴィオレット (append 2) |
| 8 | ルーデンステルグ | 24 | ルフィナ (append 2) |

As speakers, ヴィオレット is 33 and ルフィナ 35: `CNINIT` gives their names there, and the scenes use those numbers. `LEAVECH` takes
a member out of the party for the story, and `RECALLCH` brings one back.

`character_join_states` says where each stands. `roster_unit_ids` is the order: the first five fight, and the place in the
list is the place in the row; `character_rows` puts a member in front or behind.

`CALCREVISE` works out a member again whenever something changed: `SETABI`'s growth for the level, the bonuses from stones,
what is worn, the skills, then the conditions and the formation. It writes `character_stats`, `character_skill_levels`,
`character_moves_known` and the rest of the cells a battle copies.

**信頼値** (`character_trust`) is kept in tenths, 0 to 999: 2 more for a won battle, 5 less for falling, 1 less for fleeing.

**Titles** (`CLINIT`) are ranked by `title_sort_keys`: `SETCLASS` gives the highest whose level and flags fit.

## Items

`ITINIT` has everything a unit can do or hold in one table, told apart by its number and by `item_kinds`:

| Ids | What | Kinds |
|---|---|---|
| 1 to 1999 | what can be held | 1 key item, 2 to use, 3 material, 4 weapon, 5 armour, 6 shield, shoes or headgear, 7 accessory |
| 2001 and up | arts | 8 必殺 |
| 3001 and up | spells | 9 魔術 |
| 4001 and up | what enemies do | 8 and 9 |

`item_stock` has 2,000 cells, so an item with a higher number can't be held. The party holds 99 of a thing, one of a key
item, and a key item sets flag 9000 + its number.

An art needs a weapon of `item_needed_weapons` in a hand and adds that weapon's values to its own; its element is the
weapon's when it has none. `item_waits` is the time until the user's next turn, never below `item_wait_floors`.
`item_conditions_given` adds levels of a condition to the target, `item_worn_conditions` gives them while it is worn.

## Skills, formations and conditions

**Skills** (`SKINIT`) have levels 1 to 9 and one column for each. `skill_groups` says when a skill counts: 1 on the field, 2
for its owner, 3 for the owner's values in a battle, 4 as it attacks, 5 as it is attacked, 6 immunity, 7 for the whole party
(戦闘指揮), 8 for a comrade (援護防御). What a skill does is in the scripts, by its number; the table has its chance, its amount
and what it adds to the twelve values. So a new row of the table can add values, a chance and an icon, but no new effect.

**Formations** (`FOINIT`): 1 双鷹, 2 堅牢, 3 狙撃, 4 練術, 5 剣舞, 6 軍破, 7 突貫, 8 瞬天, 9 狂闘, 10 奉仕, 11 殲滅, 12 精密,
13 博打, 14 王女, 15 護衛. `formation_places` has five places in front and five behind: 1 must be taken, 2 may be. While the
members stand so (`formation_in_force`), those on places 1 gain `formation_core_boosts` and those on places 2
`formation_other_boosts`. A book teaches the first level, and flags 8602 to 8631 open the other two, 改 and 極.

**Conditions** (`ILINIT`) have five levels. Those the scripts know by their number:

| Id | Does |
|---|---|
| 2, 3 | gives the attacker HP, or SP, out of the damage |
| 4, 5 | keeps the unit from acting, and so from TRUST連撃 |
| 6 | no arts and spells |
| 7 鈍速 | `condition_second_values` more until the next turn |
| 8 衰弱, 9 再生 | takes or gives a part of the HP each turn, and on the field |
| 10 集中 | gives SP each turn |

A race resists a condition by its group (`race_condition_rates`, `condition_resist_groups`), and a boss some altogether.

## The field

The leader walks over a map larger than the screen. `field_x` and `field_y` are places on the floor; `map_origin_x` and
`map_origin_y` say where on it a map lies, so that the small map can show all of them.

**Encounters.** `EEINIT` gives the chance at a step, by how far the leader walked and by `map_encounter_columns`. `SETENC`
then asks for the map's group, and one of its parties is drawn by weight among those whose level and flag fit.
`field_encounters_off` stops them for a visit, `random_encounters_off` for good.

**Objects.** `FLINIT` places a floor's objects, by the floor's number. The map says where: `map_object_floor_slots` names
the object by its place in the floor's list. `OBJACT` does what `floor_object_actions` says:

| Action | Does | Params |
|---|---|---|
| 1 | an item | item, how many |
| 2 | money | how much |
| 3 | recovers the party | |
| 4 | a locked door | the key item, then the map event |
| 5 | a place to gather | the row of `DIINIT`, how often |
| 6 | a place to dig: the row + 200, with member 8 | as 5 |
| 7 | a battle | `fixed_battle_id`, the strength its colour shows |
| 8 | a trap that gives 衰弱 | its level |
| 9 | a gathering game (`EXTRA2`) | its number |
| 10 | a mine | its number |

`object_next_kinds` is the kind an object becomes once it was used, so an opened chest is another kind than a shut one.
`floor_object_flags` keeps what happened to it, and is saved.

**Gathering.** A row of `DIINIT` has six finds with a chance and two flags each. `gathering_draws` holds numbers drawn ahead,
so that a load does not change what a place gives.

## The maps

`MPINIT` has what a map is, and names two scripts. `SETMAPDATA` runs the first, `MPnnn`, which lays down:

- **Sprites**, up to 100, with a motion or a second place a script can move them to (`map_sprite_flags`).
- **Walls** as lines through points. `map_wall_states` opens and shuts them.
- **Ground** of a kind of `LAINIT`'s, as shapes. A kind changes the leader's speed, carries it along, and has its own steps.
- **Objects** with their places.
- **Events** with their shapes. `map_event_flags` says what starts one and what it needs. The second script, `MPEVnnn`, does
  what the event says, by `map_event_in_play`.
- **Enemy symbols** with a kind of `SYINIT`'s, and the party or the event each stands for.

`MBINIT` and `MSINIT` put people on the maps, by a group and a number: a sheet, two lines in a balloon, and up to five flags
each way. `CHECKMOB` works out who is there.

The points of walls and shapes are the maps' data in the scripts' code: a change of one is a change to its `MPnnn`.

## The world map and the towns

`AMINIT`'s areas are 1 to 12 the towns (サンタリア, アムレシィ, アムレント, ユイドラ, コテエリル, カレンリ, ラキメル, リヤマ, ケーナ,
ケルテレス, ソメカ, レイシアメイル), 21 エウシュリーちゃんの家, and from 31 the dungeons with the map each is entered by. Two flags
open an area, two keep it away and two close it while it still shows.

**A town** (`SIINIT`) is a set of up to 30 places with neighbours, over which the leader walks as over the world map. A
place can lead to a map, keep a shop, or hold a minigame, and scenes wait there (context 3 above).

**A shop** (`SHINIT`) has up to 200 wares. A ware is on the list by one pair of flag lists and can be bought by another. It
can also need the town's trust, a member with a trust and a level, or things that were brought to the shop first:
`shop_ware_delivered_items`, counted in `shop_delivered_counts`. A ware without a stock never runs out;
`shop_sold_counts` is what it sold. The shop pays `item_prices` for what it takes.

## A battle

`BTL` is entered with `fixed_battle_id`, or 0 for an encounter with `fixed_battle_formation` already set. `DUINIT` gives a
fixed one its enemies, background, music, levels, and in `battle_result_scenes` the scene for each end.

There are 20 battlers, 0 to 9 the party's and 10 to 19 the enemies'. The field of battle is a grid; the party stands in row
10, its front, and 11. `BTLMAIN` keeps a list of the coming turns (`turn_order_battlers`): who acts waits for the action's
time, less by 敏捷, or by 詠唱 for a spell.

**Hitting.** `CALCDAMAGE` hits when a number of 0 to 99 is below 命中 less 回避. A near attack from the back row or into it
loses 20 of it.

**Damage** is the attack less the defence, times (level x 5 + 50) / 10, give or take five hundredths. Then come the skill's
`item_powers`, half as much again for a race or body it is made against, the elements (`element_affinities`), 痛打 for a fifth
more when it beats the target's 運, half for a near attack to or from the back row, and the skills of both sides. 99,999 is
the most, or 999,999 with skill 42. The amount of an item to use is fixed.

**TRUST連撃.** When the turn before was a comrade's, and the time between is 3 at most, the attack counts more, by 5
hundredths for each in the row; from a point of 信頼値 on, others join in.

**BOOST.** The members' attacks fill `boost_gauge`. At 100 BOOST解放 makes one action stronger and empties it.

**The end.** `battle_result` is 0 won, 1 lost, 2 fled. Exp, money and drops are summed up in `RESULT`, then `BTLEND` and the
result's scene run.

`SAINIT` gives an enemy up to five talks, each with a moment (the beginning, or its HP falling to a mark), three lines and
their voices. Three kinds go on to change the battle: the enemy's values rise, another unit takes its place, or others come.

## Fighting by rules

`RTN` decides for whoever fights alone. It asks a condition's script, `RTNnnn` by its number, which says whether it holds and
at whom to act.

- **An enemy** follows its routine: up to a hundred steps, tried from the first. A step has a condition with three numbers,
  a chance, a move by its place in `unit_moves`, limits in a battle and in a turn, a first turn, every how many turns, its
  turn in a round, two flags, and whether only the hard difficulty takes it.
- **A member** with AUTO on follows its own rules, up to ten in each of two sets: `character_logic_ids` names whom to choose
  (`GAINIT`), `character_logic_moves` what to do, an item's number or a kind of action below 0. `LOINIT` gives a member the
  first ones on joining.

## The minigames

`minigame_kind` and `minigame_id` say which one and where. `EXTRA` has the sliding puzzle and the drum puzzle (`SLINIT`,
`RLINIT`), hunting (`HUINIT`), fishing (`FIINIT`) and the mine (`MNINIT`); `EXTRA2` the sorting and the gathering game (`SGINIT`,
`MGINIT`). Four of them need a member with the party: hunting 1, fishing 7, the mine 8 and the sorting game 17.

- A solved puzzle sets a flag, which opens the thing on the map.
- Hunting: each prey comes at a moment, stands for a while, and scores. Below 0 is one to spare. Five scores bring a reward.
- Fishing: by the bait, the ground, and how far the line goes. The longest of each fish is kept.
- A mine is a field of cells under up to a few layers, with seven finds that show once their cell is bare enough.

`minigame_results` keeps the best of each.

## The missions

`MIINIT` has eight pages of missions. `CHECKMISSION` shows one when its flags fit and the missions before it are done, and
`mission_kinds` says what it asks for. What must be counted is counted by `COUNTMISRECORD` in `mission_counts`, from the day the
mission is open; the others are looked up (`GETMISRECORD`). A done page brings a reward of its own.

## What is not decoded

- The motions of `BTANINIT` and the parts of `BTEFINIT` are read as branches of code, not as tables.
- The page's graphic slots and most of the cells a single screen draws with have no name: they are the screen's own.
- The effects of skills are in `CALCDAMAGE`, `CALCREVISE` and `BTLMAIN` by the skill's number; only those named above were
  followed.
- Some columns nobody reads: `unit_unread_marks`, `skill_unread_marks`, `skill_unread_flags`, `profile_groups`, `profile_sexes`,
  `scene_kinds`, `scene_orders`.
- The explicit scenes and the scripts that only serve them were not read.
