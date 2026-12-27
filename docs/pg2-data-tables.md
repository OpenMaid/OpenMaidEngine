# 幻燐の姫将軍2 data tables (`*INIT`), maps, story and saved state

Canonical home for how 幻燐の姫将軍2 (pg2, AGE 3.09H, the third SYS3 game) keeps its data. Names for the cells that are
understood live in [`vm-map/globals-pg2.toml`](../vm-map/globals-pg2.toml) (generated →
[`global-reference-pg2.md`](global-reference-pg2.md)). `G[…]` is an integer global and `GS[…]` a string global, in hex;
`SCRIPT@0x…` is the offset the listings show.

**How far this goes (2026-12-26).** The boot tables are laid out array by array, and every array of items, abilities,
terrain, enemies, characters and places has a name. The maps' format, a unit on the field, the enemies' routine, the
shops, the world map and what a save keeps are read from their listings and from the scripts that use them. "What is
not decoded" at the end lists the rest.

The game is older than 戦女神2 ([its data](bg2-data-tables.md)) by one engine version, and its tables have the same form:
one array per field, ids as the index. Nothing here rests on that likeness: each reading comes from this game's own
scripts.

## The start

`SYSTEM3` is the first script:

1. It sets up the text boxes, and reads the options from the shared profile, or writes their defaults on a first run
   (`options_initialized`, `@0x7f`).
2. It maps the keys and the joystick (`@0x12f`).
3. It runs `INIT2` (`@0x1c4`), which calls nine table scripts: `ITINIT`, `CHINIT2`, `EPINIT`, `AMINIT`, `LNINIT`, `SHRINIT`,
   `SPINIT`, `CNINIT`, `NINIT`. Then it writes the elements' and the realms' names itself, and copies terrain kinds 1 to
   10 to 101 to 110 and 111 to 120. A load goes on after this, so the tables run at every boot and on every load.
4. It shows `LOGO` once a run of the program, then runs `INIT`, which calls `CHINIT`, and `TITLE`.
5. It loops on `system_mode` `G[0x0]`: 1 runs the scene in `current_scene_script_id` `G[0x20e]`, 2 `ALLMAP`, 3 `FIELD`, 4
   `BTL`, 10 `NSYSTEM3`, the novel.

`battle_test_mode` `G[0x3bb1f]` starts `BTL` alone in place of the title, for the developers; nothing in the game sets it.

**A new game** is the scene `SC000` (`INIT` puts its id there). `INIT` gives 3,000 in money. `GAMESTART` and `CONFIG` come first:
the player picks the difficulty (`difficulty`), and `CONFIG` clears the story flags.

**A play after the ending.** `SC550` adds one to `plays_finished` at an ending, clears the story flags and goes back to `SC000`,
which offers to save first. `CONFIG` then lets the player take more along (`play_extra_flags`), by how many plays were
finished.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `ITINIT` | boot | items, equipment, magic, techniques, the enemies' attacks |
| `CHINIT2` | boot | the characters' names |
| `EPINIT` | boot | enemies |
| `AMINIT` | boot | the world map's places |
| `LNINIT` | boot | kinds of terrain |
| `SHRINIT` | boot | what the shops' rare finds are drawn from |
| `SPINIT` | boot | abilities |
| `CNINIT` | boot | the characters' classes: names and levels |
| `NINIT` | boot | the layouts of the novel's pages |
| `INIT2` | boot | the names of the elements and the realms; the copies of terrain 1 to 10 |
| `CHINIT` | before the title | the characters' start: values, growth, equipment, actions, abilities, pictures |
| `INIT` | before the title | the rest of a new game's start |
| `CCINIT` | `CHANGECLASS` | what one class gives one character |
| `CIINIT` | `SHOPA` | what an item becomes with the chosen material |
| `CLINIT` | `TITLE`, `CONFIG` | the start of `character_rite` for every character |
| `EIINIT` | `SETEI`, for `FIELD` and `STANDBY1` | a map in words, and who has to go |
| `SHINIT` | `SHOP` | what the shop in play sells |
| `BTANINIT` | `BTL` | the layers and frames of one battle animation |
| `MP…` | `FIELD` | a map: its terrain, units, objects and events |

The append adds eight maps with their events and a few inserted scenes; its `$1$AUTORUN` does nothing. From `CCINIT` on the data is code: a chain of tests on the character, the item or the map, and then the writes. A table of
that kind keeps nothing when the next one is asked for.

**Saved or not.** A save keeps the integer globals below `0x2234e` and the string globals below `0x57c`. `CHINIT` and `INIT`
write below, so what they write is the start of a new game only, and a save carries its own. The other tables lie above,
so a load has them as the game's files say. So has the terrain, whose numbers (`terrain_move_costs`, `terrain_water_flags`,
`terrain_bonuses`) lie below, at `0x3c19` to `0x4190`: a load puts the save's cells back first and then starts `SYSTEM3` over,
and `LNINIT` writes them again.

**Tooling.** All from `age-reimpl/` with `--game pg2` ([the tools reference](tools-reference.md)): `init_image.py` runs the ten
scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays an item, ability, terrain, enemy, place, class
or character table out; `global_map.py` and `story_flags.py` give the access of every global.

## Items

One id space of 1,000 (`item` in the registry), 564 named, for all that can be used, worn or done:

| Ids | What |
|---|---|
| 1–16 | what every unit can do: 1 近接攻撃, 8 帰還, 9–11 and 13–15 opening locks and stealing, 12 強制帰還, 16 出撃 |
| 100–115 | healing |
| 116–131 | aids: each gain and cure |
| 132–135 | keys |
| 136–139 | failed fusions |
| 140–145 | things to sell |
| 146–155 | raise a parameter for good |
| 156–163 | 156 転生の紋章, 157–162 the crests of the six elements, 163 ＳＧ－７ |
| 164–195 | what other things are fused with |
| 200–499 | weapons, armor, accessories |
| 500–554 | magic |
| 602–623 | magic on the map |
| 700–748 | techniques |
| 800–818 | techniques on the map |
| 902–945 | the enemies' own attacks |

`item_kinds` tells what a thing is: 1 gloves and claws, 2 daggers, 3 swords, 4 whip swords, 5 axes, 6 spears, 7 bows, 8 light
armor and clothes, 9 medium, 10 heavy, 11 magic armor, 13 accessories, 14 magic, 15 techniques, 16 staffs. A character's
`character_weapon_kinds` and `character_armor_kinds` have a bit for each: 1 << (kind − 1).

**What an action needs and does.** `item_hp_costs`, `item_mp_costs`, `item_sp_costs`; what is worn adds its own to them. It reaches
cells from `item_min_ranges` to `item_max_ranges` away, and `item_radii` cells round the chosen one, in one of the shapes the
item's text calls 有効範囲 (`item_area_shapes`). `item_targets` says who: 1 an enemy, 2 the unit's own side, 4 the map (a door), 5 a
character whose parameter it raises, 6 one whose class it changes. With `item_after_move_flags` 0 it can only be done
before the unit moves. `item_action_costs` is the 行動力 it takes: the frames it adds to the unit's wait.

### Elements and conditions

1 闇, 2 光, 3 地, 4 水, 5 火, 6 風. An advantage is half as much again in damage.

A unit has room for 150 conditions (`unit_conditions`), each a level, an interval or how long it goes on:

| Id | What |
|---|---|
| 41 | 探索, the level of the search |
| 43, 44, 45 | HP, MP, SP come back every 100, 80, 50, 30 or 10 frames, by level |
| 101–106 | 物理攻撃, 物理防御, 敏捷性, 魔法攻撃, 魔法防御, 運 raised: 1000 × how much + how long |
| 110–114, 115–119, 120–124 | HP, MP, SP come back, five levels each |
| 125, 126, 127 | HP, MP and SP come back together, every 100, 80, 50 frames |
| 130–134 | poison: 1 HP lost every 100, 75, 50, 25 or 10 frames |
| 135–139 | the next turn comes 10, 20, 40, 80 or 160 frames later |
| 140–142 | all values down by 1, 2, 3 |
| 143 | on an item: cures 130 to 142 |
| 145 | takes HP |
| 146–148 | experience × 1.5, 1.7, 2 |

Of a kind with levels only the strongest stays (`CALCBTL`).

### Abilities

`ability` in the registry: 1 to 40 support the character with that id less one, who gets a gain while a friend with the
ability stands near; 41 (探索) to 80 (即死の一撃) are the unit's own. Each has five levels, with a name, a text, an icon, a value
(`ability_values`) and a chance, or a distance for a support (`ability_chances`). `ability_battle_flags` marks the ones that may set
in during a battle.

## Characters

`character` in the registry, 47 of ids 0 to 46 and 79. 0 リウイ, 1 イリーナ, 2 ファーミシルス, 3 カーリアン, 4 ティナ, 5 ペテレーネ, 6
リスティ, 7 ラージャ, 8 リネア, 9 エスカーナ, 10 シーマ; 38 and 39 are the maker's own two, 40 to 44 what others summon, 79
エクリア, who comes along only in a play after the ending. `character_names` has the rest.

`character_flags` says who is there: bit 0x1 with the party, 0x2 has joined.

**A level** takes 100 EX (`character_ex`), up to 99. `LVUP` adds the nine growths, which are in hundredths: the whole ones go to
the value, and the rest is kept (`…_growth_rest`) and may give one more by chance. HP, MP and SP are whole, the six others in
hundredths.

**What they wear**: an accessory, an armor and a weapon, and a bag of up to ten.

### Changing class

`CNINIT` gives each character up to six classes, and the level that classes 1 to 5 ask for (`class_levels`). `CHANGECLASS` takes the
crest of the character's element, 157 to 162; `CCINIT` then writes what class `class_change_step` gives this character: what is
added to the values, a new growth, actions, abilities and pictures. 転生の紋章 (156) goes back to class 0, whose numbers replace
the character's. ＳＧ－７ (163) works on five characters and adds 50 to `chaos`.

## Enemies

`enemy` in the registry: 203 of ids 80 to 291. An enemy's values are written for its own level (`enemy_levels`), with a growth
for each; `SETENPSUB` builds the unit:

    level = the party's average (party_level) + unit_extra_levels + (5 + conquest_level) × field_difficulty
    value = its own + growth × (level − enemy_levels)      (its own where the level is lower)

The level the player sees leaves the difficulty out, so a harder play shows the same levels with higher values. Difficulty
−2 (ヘタレ) makes every value 1. With `play_extra_flags`' first cell one value drawn by chance is doubled.

**The routine.** A map gives every unit up to 100 rows. `ENRTN` goes through them from the first for each turn:
a condition, the chance in percent that the row counts, an action, and three numbers for both (a, b, c). A condition is a script
`RTC001` to `RTC060`, and the first that holds decides. Number a is mostly the action's place among the unit's five
(`unit_attacks`), and a unit that cannot pay for it does not take the row.

| Condition | Holds when |
|---|---|
| 1 | an enemy is in reach of action a |
| 2, 3 | one is in reach after a move; one could be walked to |
| 4 | the unit has not moved and can |
| 5 | it carries something that heals HP, and it or a neighbour has a percent of HP or less |
| 6 | it carries 104, 105 or 114, and b of its side have a percent or less |
| 7, 8 | it carries what gives back MP, SP, and has less than its dearest action takes |
| 9 | it carries a cure and has something to cure |
| 10, 11, 12, 13 | one of its side has b percent of HP or less: near enough to walk to; in reach; in reach after a move; farther |
| 14, 47 | c of its side need the healing of an area; one does not have the gain yet |
| 15, 16, 17 | c enemies are inside the area of action a; the same after a move; one enemy is in reach |
| 21, 32, 33 | one would fall by one blow: in reach; after a move; farther |
| 28, 29, 57 | one is in reach after a move, one could be walked to: for the actions 28 to 38 and 57 |
| 39, 41 | a place to take can be walked to; its leader can |
| 40, 58 | it has a percent of HP or less and can move away; and carries something that heals |
| 42, 43 | a camp can be walked to |
| 44, 45, 46, 59 | it needs HP, MP, SP and a cell that gives it can be walked to |
| 48, 54, 55 | until map event c is done: it can walk to cell (a, b); it stands there. Once it is done: it stands there |
| 56 | it stands where the shelling of one map would hit it |
| 49 | it can blow itself up beside c enemies |
| 50, 51, 52 | rules of one map each |
| 60 | cell a of `map_event_done` is b |

| Action | Does |
|---|---|
| 1, 2 | attacks one in reach; walks and attacks |
| 4, 39, 41–46, 48, 49, 56 | walks to where its condition found |
| 5 | uses the thing its condition found |
| 11, 12, 14, 16, 47 | heals or strengthens |
| 15 | an attack on an area |
| 17 | attacks the nearest, then the one with the least HP, then the one whose ground protects least |
| 18 | the one with the least HP |
| 19 | the one with the least defense |
| 20 | one that cannot answer |
| 21, 27 | one that would fall |
| 22, 23, 24 | first the characters 1 to 20, 28 to 39 and 50; first 0 and 21 to 27; first character b |
| 26 | the one that moves farthest |
| 28–38, 57 | the same choices after a walk |
| 40 | keeps away from the enemies |
| 50 | walks towards the enemies |
| 51 to 55 | rules of one map each: a wall that falls, a door, something to pick up |

## A battle

`BTL` shows it; `SETBTL`, `CALCBTL` and `CALCSP` work it out for `attacker` and `defender`. In each pair of cells the first is the
attacker's and the second the defender's.

    hit      = the item's hit + agility + luck / 2 + abilities
               − (the target's evasion + its agility + luck / 2 + its ground's 回避 + its support)     (1 to 99)
    damage   = attack × 1.5 with the better element − defense − the ground's 物防 − 3 if it guards      (at least 1)
    critical = the difference in luck                                               (0 to 99; twice the damage)

Magic (kind 14) takes 魔法攻撃, 魔法防御 and 魔防. A condition of the item lands in 99 − (agility + luck) / 2 of 100 cases. The defender
answers with an action that reaches back, if it has one (`SETCOUNTER`).

**EX** (`CALCEXP`) goes by `enemy_experience` and by the difference of the levels, 1.3 times as much for a boss
(`enemy_boss_flags`) and half for a blow on an area.

A character who falls leaves the map. Five of them (24 and 28 to 31) are caught instead, and `SHOPF` at メルキュールの店 (`SC610`)
frees them for 250 × the level × (times caught + 1).

## The maps

`FIELD` runs a map. Its script (`map_script_id`, `MP` + `map_id`) writes all of this:

| Cells | What |
|---|---|
| `map_id` `G[0x766]` | the map's number, 0 to 69, the one in the script's name |
| `GS[0x2bd]` | its name |
| `map_picture`, `map_chip_picture`, `map_object_pictures` | the whole ground in one picture of 40 dots a cell; the pieces drawn over it; ten large objects |
| `map_terrain` `G[0x772]` | 35 × 35: the kind of terrain of each cell |
| `map_units` `G[0x1a96]`, `map_units_at_start` | the unit on each cell |
| `map_objects` `G[0x28f1]` | what is drawn there |
| `map_cell_events` `G[0x15cd]` | the event of each cell |
| `map_ground_items`, `map_treasure_flags`, `map_treasure_values` | what lies there, up to ten things a cell; its box or lock |
| `map_event_flags`, `map_event_rounds` | what starts each event |
| `map_event_script_id` | the script of its events (`MPEV…`) |
| `unit_…` | the enemies: cell, record, equipment, extra levels, routine, the rounds they come in |
| `terrain_battle_pictures` | the battle's background by terrain |
| `map_view_min_x`..`map_view_max_y` | how far the view goes. It shows 21 × 14 cells |

Every array of cells is `[y][x]`. The map's changes go through `APFIELD`: a script writes `map_terrain_changes`, `map_object_changes`
or `map_unit_changes` and sets `map_changes_pending`.

**Units.** The player's are 1 to 29, the enemies 30 to 99 (`unit` in the registry, and `map_unit` for what a map's script sets
down). `unit_records` says who one is: a character below 79, an enemy from there. `SETCHP` fills in the first from the character,
`SETENP` and `SETENPSUB` the others.

**Time.** A round is 500 frames (`round`, `round_frame`). `round` counts from 0, and the game shows one more: a unit or an event
of round 1 comes as the screen says Round 02. The unit whose wait is over acts, and its next wait is the sum of
`unit_turn_actions`: 60 less its agility and what the things it wears add to that, then the 行動力 of each thing it did, 5 for each
change of its things, and the delay of conditions 135 to 139. A unit that guards (`unit_guard`) stands aside until the
player calls it back.

**Terrain** (`terrain`, 81 kinds). A cell takes from the move by how the unit goes: on foot, in water, flying
(`terrain_move_costs`; 9999 cannot be entered), and gives 回避, 物防 and 魔防 (`terrain_bonuses`). Kinds 1 to 10 can belong to a side: +100 is
the player's, +110 the enemies'. 1 玉座, 2 本拠地, 3 陣地, 4 砦, 5 and 6 魔力の柱, 7 出撃の旗, 8 異界の門, 9 魔物の渦, 10 魔物の巣.
Units come out of 7 to 10 at a round's start (`NEXTROUND`): those the map's script put on the cell, between their first and
last round. When these two are the enemies', a story flag can also be asked for (`unit_needed_flags`).

**Events.** `map_event_flags` says when `FIELD` calls the event script with the number in `map_event_id`:

| Bit | |
|---|---|
| 0x1 | once only (`map_event_done`) |
| 0x2, 0x8 | one of the player's ends its move on the cell; walks onto it |
| 0x10 | the cell is searched |
| 0x20 | the round of `map_event_rounds` begins |
| 0x40 | the last enemy falls |
| 0x80 | a key opens the cell's door |
| 0x100 | the unit stands on it as it begins to act |
| 0x200 | one of the enemies ends its move on it |

What the script leaves decides what follows: `field_leave_request` ends the map for the scene or the world map in
`system_mode`; `map_event_refused` says nothing happened. A unit's own event runs when it falls (`unit_fall_events`).

**The demon.** On eight maps (5, 8, 14, 22, 23, 38, 39, 40) a demon may come once: at most 5 of 100 a round (`NEXTROUND`).

**Losing it.** What `EIINIT` says in words is done by the events. One rule holds on every map: the enemies win once they hold
every base (`CHECKOCC`).

**Before it** `STANDBY` is the formation page: `STANDBY1` shows the map's goal and what loses it, `STANDBY2` is for the units and
their things, and `STANDBY3` picks who goes. The player can change the difficulty there (`field_difficulty`). `FIELD` writes save slot
200 as it opens, and the page offers to go back to that; `STAGECLEAR`, which the events call for a map won, deletes it.

| `MP…` | Map | `MP…` | Map |
|---|---|---|---|
| 00 | リウイの根城跡　最下層 | 32–35 | 北森街道, ペステの街, サンターフの街, エスト川上流部 |
| 01 | 闇の訓練場 | 36 | 王都ザイファーン |
| 02 | 辺境街道の監視所 | 37 | イオメルの樹塔 |
| 03 | 夜爪団のアジト | 38, 39 | ブレジ銀山, マータ砂漠 |
| 04–07 | ラクの街, コール遺跡, サラン街道, ルミアの街 | 40 | 貪欲の間 |
| 08 | 霊腐の間 | 41, 42 | ブロノス砦, ユーリエの街 |
| 09, 10 | シーマの孤児院, 王都レティカ | 43 | 王都ルクシリア |
| 11, 12 | 幽霊海賊の岬, ルブシア街道 | 44–46 | フェミリンス神殿 |
| 13, 14 | 王都ホトス, 海欧の間 | 47 | エウシュリーちゃんの家 |
| 15–17 | コルナ河, ルブシア山, 王都ミエーリ | 48, 49 | 黒天使の塔 |
| 18–20 | 黒魔女の祭壇跡, クラナ渓谷, ヴォード城 | 50, 51 | 王都ミルス, 酒場MAP |
| 21, 22 | 王都コーステント, 深紅の間 | 52–58 | 野望の間, seven grounds |
| 23–25 | ドラクール遺跡, ガツマ山, ロッド砦 | 59, 60 | a wood for any use, ミラと一騎打ち |
| 26–28 | 背徳の塔 | 61 | ベルゼビュート宮殿 |
| 29–31 | ニーノの街, リークメイル, ミレティア国境付近 | 62–69 | the append's eight (`$1$MP…`) |

## The world map

`AMINIT` names 54 places, gives their income and says where each arrow key goes. `place_states` says which are on the map; the
scenes set it. `ALLMAP` runs a week: the player goes to a place, and its scene script runs (`SC050` 王都ミルス to `SC620`, one a place).

**A place** is a scene script that holds everything that can happen there. `ALLMAP` first calls each place's script with
`place_entry_asking` on: it only answers who waits there (`place_visitors`), by the story flags. So what a place offers is code,
not a table.

**A week** passes with `NEXTWEEK`: the income of every place that counts goes to `money` (`ADDMONEY`), `weeks_left` goes down where a
scene set a term, three story events come twelve weeks after another, and the shops' rare finds are drawn. A place can
be invaded (`invasion_scene_script_id`, `INROAD`).

`law` `G[0x759]` and `chaos` `G[0x75a]` are the ruler's two gauges, 0 to 999. Scenes raise them and ask for them. `conquest_level`
`G[0x75b]`, 制圧レベル on the save page, goes up by one with each realm that is taken.

### Shops and fusion

There are two shops (`shop_kind`): 0 ラギールの店 (`SC120`) and 1 秘密の店 (`SC600`). `SHINIT` fills five pages of
sixteen items, each with the story flag it waits for (`shop_item_story_flags`). Beside them stand up to ten rare finds
(`rare_find_stock`): 1000 × the weeks they stay + the item. `NEXTWEEK` fills an empty one: it rolls 0 to 99 and adds twice the
party's level, five for each `conquest_level` after the first and five for each of `plays_finished`; the first entry of `SHRINIT`'s hundred whose
rolls hold the number comes. For each finished play, up to four, it rolls once more, and the rarest counts.

`SHOPA` fuses: a material (`fusion_material_id`, items 164 to 195) turns an item into another, by the table `CIINIT` writes for it.
It costs half of what the result costs to buy, and 500 at least.

## Story

There is no table of scenes. `story_flags` `G[0x253]` has 1,000 flags; a scene sets its own once, and the places read them. What a flag
stands for is only in the scripts that set and read it; none is named yet.

`SC000` holds the story's own scenes, one behind the other, each with its title. `SC050` to `SC620` are the places. `SC650` has the
scenes of the people at リウイ's court, and `RITE` the page that opens them. `SP` + a number is an inserted scene.

**The novel.** `SC0000` to `SC0008` are the prologue and eight chapters, to be read as a book: `NSTART` lists the ones read
(`novel_chapter_…`), `NSYSTEM3` runs them, and `ADVNOVELSYS` shows a page: text in one of nine layouts over up to twelve pictures.

## Pages and helpers

| Script | What it does |
|---|---|
| `MENU`, `MENUMOVE` | the wheel a right click opens, and its slide in and out |
| `INFO`, `INFO1` to `INFO4` | the information pages: `INFO1` the state of the realm, `INFO3` the people, `INFO4` the places |
| `CHSTATUS`, `DRAWCHS` | a character's window |
| `CHANGEIT` | a unit's things on the field; `STANDBY2` does the same off it |
| `CHANGECLASS` | changes a class |
| `SAVE`, `CONFIG` | the save and load pages, the options |
| `BUNKI`, `BUNKIMOVE` | a question with rows (`choice_texts`), and its slide. `SBUNKI` and `SBUNKIMOVE` are the save page's own |
| `MES` | a box with a few lines |
| `ADDCH`, `ADDEN`, `ADDEN100` | put a character, a unit of the map, one of a list on the field |
| `ADDITEM`, `ADDMONEY`, `ADDSP` | an item to the store, the week's income, a level to an ability |
| `MVSEEK`, `MVSEEK2` to `MVSEEK8` | which cells a unit can walk to, and which it could attack from there |
| `ATSEEK`, `ATSEEK2`, `SCSEEK` | which cells an action reaches; its area; the search |
| `MVROUTE` | the way there |
| `ENRTN`, `RTC…`, `RTA…` | the enemies' routine |
| `SETBTL`, `CALCBTL`, `CALCSP`, `SETCOUNTER`, `CALCASSIST`, `CALCEXP` | what a blow does, abilities, the answer, an aid, the EX |
| `LVUP`, `DRAWLVUP`, `EXPUP` | a level, its window, what rises beside a unit |
| `BTL2`, `BTL3` | a blow shown on the map, without the battle's own screen |
| `NEXTROUND`, `SHOWROUND` | a round begins |
| `DRAWMAP`, `FIELDMV`, `MAPANIME`, `MAPCT` | the map, its view, an animation on it, the picture of who does it |
| `ORDERWINMV` | the window with the order of the units |
| `WARPU`, `WARPD` and their second forms | a unit goes and comes |
| `SETAMC`, `SETAML`, `SETAMR`, `FANIME` | where a portrait's eyes and mouth are; moves them, ten times a second by an interval interrupt (`portrait_animation_on`) |
| `…MES` | what the characters say when something happens on a map |
| `EUSHULLY` | the extras: `CGMODE`, `HMODE`, `MMODE`, `ITMODE` (the item book) |
| `END`, `GAMEOVER` | the ending, a battle lost |

**Scripts the engine runs by name** ([engine-re.md](engine-re.md)): `CALLBACK_LOAD` after a load, `CALLBACK_TEXT` when the player
steps back through the text. In the novel they hand over to `NCALLBACK_LOAD` and `NCALLBACK_TEXT`.

## What is saved

A save holds the integer globals below `0x2234e` and the string globals below `0x57c`, with the scripts' positions. What is in
there, by address:

| From | What |
|---|---|
| `0x0`–`0x252` | the mode, the options, the save pages' lines, the text box, the portraits on the screen |
| `0x253`, `0x63b` | story flags, the scene's own flags |
| `0x759`–`0x75c` | law and chaos, the conquest level, the plays finished |
| `0x75d`–`0x3c18` | the map in play: pictures, terrain, units, objects, events |
| `0x3c19`–`0x4190` | the terrain's numbers, which a load writes over again |
| `0x4191`–`0x4454` | the map's events and what `FIELD` is at |
| `0x4455`–`0x4be6` | the week, the known people and places, the known items, the rare finds |
| `0x4bee`–`0x13842`, `0x20486`–`0x21a67` | the units and their routine |
| `0x14238`–`0x18376` | what lies on the map, the growths |
| `0x18377`–`0x1c5de` | abilities, conditions |
| `0x1c5df` | which items were ever found (the shared profile has them too) |
| `0x1e981`, `0x1e9fa` | the places' states, money |
| `0x1e9fb`–`0x2007b`, `0x22282`–`0x22349` | the characters |
| `0x2009e` | the store |
| `0x21acc`–`0x21cd9` | the novel |
| `0x21d4e`–`0x21d50` | the difficulty |

A record a mod adds to the items, abilities or enemies is therefore not in a save, only the ids that point at it: in bags, on
characters and units, in the store. An enemy on a map is in the save with its values, a character always.

The save pages keep their lines beside the saves, in the shared profile: title, date and five lines for each slot.

## What is not decoded

- What the 1,000 story flags stand for.
- The arrays `BTANINIT` fills for the parts of an animation beyond the pictures, frames and places: `G[0x3b2bc]` to
  `G[0x3b2f6]` and `G[0x3bac7]` to `G[0x3bb11]`, all by layer.
- What the enemies' numbers in `enemy_attack_animations` and its two neighbours stand for; `BTANINIT` knows them.
- What bits 0x4 to 0x20 of `character_flags` do in every case.
- Cells that are written and read by nothing: `EPINIT`'s present HP, MP and SP (`G[0x310cf]`, `G[0x316ab]`, `G[0x31c87]`), beside the
  largest ones; `AMINIT`'s second income (`G[0x238b7]`), always twice the id; `G[0x212]`, `G[0x21d4d]`, `G[0x2236f]`.
- `CGLIST` and `HLIST` hold the title's lists of pictures and scenes (`cg_list`, `G[0x3c774]`).
