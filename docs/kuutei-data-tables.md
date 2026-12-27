# 空帝戦騎 data tables (`*INIT`), maps, battles and saved state

Canonical home for how 空帝戦騎 (kuutei, AGE 3.21F, the fourth SYS3 game) keeps its data. Names for the cells that are
understood live in [`vm-map/globals-kuutei.toml`](../vm-map/globals-kuutei.toml) (generated →
[`global-reference-kuutei.md`](global-reference-kuutei.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Ids of cards, ships and the like are decimal, as the tables count them.

**How far this goes (2026-12-27).** The boot tables are laid out array by array, and every array of cards, ships,
abilities, routines, places and effects has a name. The maps' format, a ship in play, the enemies' routines, the reckoning
of a battle, the shops, the world map and what a save keeps are read from their listings and from the scripts that use
them. "What is not decoded" at the end lists the rest.

The game is a board game with cards. Ships go round a map as far as a roulette says, at one of three heights, and fight
with five crew and the cards these hold. The tables have the form of the other games': one array per field, ids as the
index. Each reading comes from this game's own scripts.

## The start

`SYSTEM3` is the first script:

1. It sets up the text boxes, and reads the options from the shared profile, or writes their defaults on a first run
   (`options_initialized`).
2. It maps the keys and the joystick (`pad_buttons`).
3. It runs `INIT2`, which calls seven table scripts: `AMINIT`, `EBINIT`, `RTINIT`, `CDINIT`, `SPINIT`, `EFINIT`, `MOINIT`.
   A load goes on after this, so the tables run at every boot and on every load.
4. It shows `LOGO` and the opening movie (`OP`) once a run of the program, then runs `INIT`, which calls `CHINIT`, and
   `TITLE`.
5. It loops on `system_mode` `G[0x0]`: 1 runs the scene in `current_scene_script_id` `G[0x2d4]`, 2 `ALLMAP`, 3 `FIELD`, 4
   `BTL`.

**A new game** is the scene `SC000`. `GAMESTART` comes first: the player picks one of four captains (`chosen_captain`) and
one of five entries. The first four are the difficulties, from the hardest (`difficulty` 3 to 0), the fifth is the arena
alone (`arena_mode`). The captain sets story flag 501 to 504, and all other story flags are cleared.

**A play after the ending.** `SC210` adds one to `captain_clears` for the captain. `GAMESTART` gives the cards and values
of the start only to a captain who has finished no play yet: another play with the same one goes on with that ship, its
cards and the storage. The save page keeps the count with every slot.

`TITLE` holds a menu of the developers' (a map, a scene, a battle by number, the card book filled) behind the way out: its
`throw-exit-request` at `TITLE@0x916` ends the program before the menu is reached.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `AMINIT` | boot | the world map's 25 places |
| `EBINIT` | boot | 55 ships, and a list of what each captain starts with, of which only the weapon and the important cards are read: the rest is `CHINIT`'s own |
| `RTINIT` | boot | the routines of the ships the player does not steer |
| `CDINIT` | boot | cards: the crew, the battle, event and important cards, the combination attacks |
| `SPINIT` | boot | abilities, combination attacks |
| `EFINIT` | boot | the effects on the map |
| `MOINIT` | boot | the small picture the save page shows for a scene's picture |
| `CHINIT` | before the title | the four captains' start: values, cards, crew, money |
| `INIT` | before the title | the rest of a new game's start |
| `EIINIT` | `FIELD` | a map in words, its rewards and what a lap pays |
| `EPINIT` | `FIELD` | the ships of a map |
| `MP…` | `FIELD` | a map: its cells, objects and events |

There is no append. `EIINIT` and `EPINIT` are code, a chain of tests on `map_code` and then the writes.

**Saved or not.** A save keeps the integer globals below `0xa715` and the string globals below `0x132`. `CHINIT` and
`INIT` write below, so what they write is the start of a new game only, and a save carries its own. The other tables lie
above, so a load has them as the game's files say.

**Tooling.** All from `age-reimpl/` with `--game kuutei` ([the tools reference](tools-reference.md)): `init_image.py` runs
the eight scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a card, ability, ship, place,
effect, routine or captain table out; `global_map.py` and `story_flags.py` give the access of every global.

## The options

`CONFIG` has one page, and keeps each option in the shared profile. `SYSTEM3` reads them back at the start.

| Cell | On the page |
|---|---|
| `field_frame_time` | ゲームスピード: 50, 40, 33, 25, 20 or 1 ms a frame of the map |
| `field_frames_dropped` | 描画モード: 1 leaves out frames |
| `player_battle_animations_shown`, `cpu_battle_animations_shown` | 戦闘アニメ, for the player's battles and the others' |
| `map_effects_skipped`, `map_talk_skipped`, `enemy_roulette_skipped` | マップの演出: 1 leaves out effects, repeated talk, the others' roulette |
| `hands_free` | ハンズフリー: the pages turn by themselves in a map's events, and in the repeated talk |
| `portrait_effect`, `name_plate_fixed`, `effects_skipped` | ADVエフェクト, 画面切り替えフェード |
| `read_messages_skipped_only` | 既読のみスキップ |
| `scene_window_picture`, `window_side_buttons_shown`, `window_frame_shown` | the look of a scene's window |
| `confirm_questions_shown`, `save_questions_shown`, `guide_messages_shown` | the questions, the guide's talk |

## Cards

`card` in the registry: one id space of 1,000, 462 named. `card_types` says what a card is.

| Ids | Type | What |
|---|---|---|
| 1–37 | 1 | crew with a name |
| 51–81 | 1 | other crew |
| 101–122 | 5 | monsters that serve as crew |
| 151–161 | 7 | attacks only enemies have |
| 171–199 | 8 | enemies' basic attacks |
| 201–206 | 6 | the ships' basic weapons |
| 301–428 | 2 | battle cards |
| 451–480 | – | the combination attacks (合体攻撃) |
| 501–616 | 3 | event cards |
| 901–952 | 4 | important cards |

`card_seen` says which cards any play ever had, in the shared profile: the card book (`CDMODE`) shows those.
`card_numbers` is a card's number there. `captain_cards_owned` is the same for one captain's play, and the shops go by it.

**Crew.** A crew card has six ranks (`captain_crew_ranks`, 0 to 5), and starts at `card_rarities`. Each rank has a name,
an ability with the chance that it sets in, a percent for the strength of an attack and a bonus for the chance to hit. 熟練度
(`captain_crew_progress`) raises it at 100.

**Battle cards.** `card_kinds` is the reach: 1 対空 (one that is higher), 2 水平, 3 対地 (one that is lower), 4 全方位, 5 support.
A crew may use a card whose rank (`card_rarities`) is not above its own. After each use the card is lost in 100 −
`card_durabilities` of 100 cases, unless the player marked it (`captain_battle_card_marks`).

| Support cards | What |
|---|---|
| 409–416 | give HP back (`card_repairs`) |
| 417–424 | more hits and speed, strength, armor, speed: one battle or three |
| 425 | the side's crew follow one after another |
| 426 | the side's crew strike all at once |
| 427 | the other side's repairs and support cards do nothing |
| 428 | the other side hits nothing |

**Event cards** are used on the map, or work while they are held. `card_kinds` says on what: 0 any ship, 7 one enemy, 8
oneself, 9 a cell it is laid on, 10 every ship, 11 one's own force, 12 all enemies, 13 nothing, it works by itself. With
`card_act_again_flags` 1 the ship may still act after it. `card_powers` and `card_repairs` are percents of the largest HP,
`card_durations` turns; an effect with a `card_durabilities` may also end earlier. `ship_effects` holds the turns that are
left by the card's id.

| Ids | What |
|---|---|
| 501, 502 | a thing to throw away; saves anywhere |
| 503–512 | the roulette gives 0 to 9 |
| 513–516 | one or two heights up, down |
| 517, 518, 593, 594 | ships go elsewhere: one, all; all change places; all come to the user |
| 519–528 | raise a value of the ship at home for good |
| 529–531 | attack from afar, take money, take a card |
| 532–539 | the roulette twice, three times, with 推進力; small or large numbers; even or odd ones; back, onwards |
| 540–549 | laid on a cell: mines (5, 10, 20 % of the HP), pillows (a turn of rest), anchors (stop who passes, 3 or 5 turns) |
| 550–554 | the other cannot use cards, battle cards, event cards; all enemies; everyone |
| 555–560 | destroy cards |
| 561–566 | damage from afar, one or all |
| 567–569 | give HP back on the map |
| 570–574 | see what the other sets; shops 30 % cheaper; 572 buys the way out of a battle; 573 no battles; 574 the roulette gives 0 |
| 575–577 | a card from the enemy on the same cell; takes laid cards away |
| 578–587 | effects that go on: rain, angels, spirits; 582 opens the storage on the map |
| 588 | a number the player picks, as the height allows |
| 589–592 | 589 crew that sit out; 590 to 592 hold what is lost when sunk |
| 595–616 | no shops, a shop here, every 闇住人 gone, one more of the cards ever had, all effects off, 603 and 604 the roulette gives 0 or 1, turns of rest, what the other may not do, 616 turns round |

**Important cards.** 904 to 928 are the pieces of the world map for places 1 to 25: `CHECKCARDEVENT` opens the place of
the card's id less 903. Whoever gets one also sets the story flag of its id (`PUTCARD`).

**Combination attacks** (`combo`, 30). In `CALCBTL` the first one counts whose crew all act in the same step while the
ship's HP are at or below `combo_max_hp_percents`. Only the player has them. Its card (`combo_cards`) strikes besides, and
the step hits and is critical.

## Abilities

`ability` in the registry, 34 of them. `ability_kinds` 1 works in a battle, 2 on the map. A crew draws for it once a round
of a battle, or once a turn (`SETMAPSP`).

| Battle | What it does (`CALCBTL`) |
|---|---|
| 1 狙い撃ち | the step hits, and no armor lessens it; the other side's blow of the step meets no armor either |
| 2 弾幕 | the other side's blow of the step misses |
| 3 先制攻撃 | acts before all others |
| 4 一斉攻撃 | the crew after it strike in the same step |
| 5 連続攻撃 | the crew after it follow without a gap |
| 6 見切り | the other side hits nothing the whole round |
| 7 貫通 | the side's blows meet no armor the whole round |
| 8 神秘の防護 | twice the armor |
| 9 威圧 | the other side acts two places later |
| 10 戦闘指揮 | hits + 10 |
| 11 戦意高揚 | the step does twice the damage, on both sides |
| 12 応援 | the other side's hits − 15 |
| 13 必殺の一撃 | the step hits and is critical |
| 18 複製 | no card of the side is used up |
| 24 臆病, 25 引退 | the crew does not act |
| 30 逆境 | from half of the HP down: strength, critical chance and armor + 10, + 20 below 30 %, + 30 below 10 %. For the armor only the first step is ever reached |
| 33 営業スマイル | the other side's hits and damage × 0.8 |

| Map | What it does |
|---|---|
| 14 再行動 | another turn follows, once |
| 15 宣戦布告 | fights whom it passes, once |
| 16 仕掛け回避 | laid cards do nothing to the ship |
| 17 金運アップ | half as much money again (`ship_extra_income`) |
| 19 罠仕掛け | lays a mine: 540 in 60, 542 in 30, 544 in 10 of 100 cases |
| 21 修理能力 | gives back a tenth of the HP |
| 22 悪い手癖 | a tenth of the money of an enemy on the same cell |
| 23 錨使い | the ship stops where it passes an enemy |
| 26 高度操船 | the ship may still act after it changed its height |
| 27 探索 | takes what lies on a cell from any height |
| 29 逃げの一手 | no battle begins (`ship_avoids_battles`) |
| 31, 32 値切る | shops 10 and 20 % cheaper |
| 34 闇の住人 | pays no toll |

No crew has 20 (操船技術) or 28 (操船機転), and no script reads them.

## Ships and captains

`ship_type` in the registry: 0 to 3 are the captains' own (ギルティニア号, ラヴニール号, パージファイアス号, インディヴュール号), the others those of
enemies and friends. Each of the ten values is a row of 21 numbers: the start, and what every level adds. Above 20 the
last number is added again. `SETENP` makes a ship in play from it, `BACKCHP` a captain's.

`captain` is what a save keeps of the four: the values, how many cards the ship holds, the crew and who stands at the five
posts (`captain_crew_order`), the cards, the money, the storage.

**Levels.** A captain's level is EX / 50 + 1, 20 at most. EX comes from a map's points (`STAGECLEAR`).

**The dock** (`BASE`: 船体改造, `DOCK`). It raises each of the ten values by one step at a time, up to the captain's level
(`captain_dock_…`). A step costs `captain_upgrade_costs`' first cell plus the value's own cell times the level it is
raised to.

**The storage** (カード保管所, `STORAGE`) holds up to 99 of each card (`captain_storage`). A crew card that is put away loses
its 熟練度. `DISPOSE` (出張買取サービス) sells from it at the shops' price.

## A map

`FIELD` runs a map. When it begins it clears the arrays, and then runs in turn the map's script (`map_script_id`, `MP…`),
`EIINIT`, `EPINIT`, `SETENP`, `APFIELD` and `CALCCONTRACT`. Every array of cells is `[y][x]`, 23 rows of 23.

| Cells | What |
|---|---|
| `map_code` `GS[0xce]` | the number and letter in the scripts' names: 05, 09A, 19D |
| `map_tiles` `G[0x7b8]` | the kind of each cell, a number the map's own `tile` records explain |
| `map_ways` `G[0x141e]` | where it leads: 1 up, 2 right, 3 down, 4 left, 5 a fork, 6 a crossing that is flown through, 7 both ways |
| `map_floors` `G[0x1a51]` | how high it lies, 1 to 3; 0 where there is none. A lower ship cannot come there |
| `map_reinforcement_forces` `G[0xdeb]` | whose ships come on a cell of kind 5 |
| `map_cell_events` `G[0x2084]` | the number of the event of the cell |
| `map_objects` `G[0x2295]` | what lies there: an object of the map below 200, from 200 on a laid card |
| `map_…_first` | kinds, ways and heights as the map began |
| `map_…_changes` | a script writes the new kind, way or height here and sets `map_changed`; `APFIELD` takes them over |

**Kinds of cell** (`map_tile`, `tile_kinds`):

| Kind | What a stop does |
|---|---|
| 0 | nothing; a 闇住人 can be set there |
| 1 | a force's start (`tile_values`) |
| 2, 3 | carries the ship up, down |
| 4 | Eushully's shop |
| 5 | another ship comes |
| 6, 7 | good and bad luck (`GOODEV`, `BADEV`) |
| 8, 9 | gives cards, takes them |
| 10 | a warp to `tile_warp_x`, `tile_warp_y` |
| 11 | a battle |
| 12 | a checkpoint; its bit goes into `ship_checkpoints` |

A cell with `tile_max_uses` works only so often (`map_cell_uses`).

**A turn.** The ships go in `turn_order`. The roulette gives 0 to 9 steps. Where cells are laid with a card, or an event
waits, the ship meets them on its way; what the cell does comes at the stop. What lies on a cell is taken only at the
cell's own height. A ship that stops where ships of another force are fights each of them. Where a ship goes on a fork is
up to the player or its routine: `MVSEEK` counts the steps from every cell to the one asked for (`map_steps_to`),
`MVSEEK2` those from the ship, whatever the cells' height (`map_steps_from`).

**A lap.** A ship that has every checkpoint of `checkpoint_mask` and comes to its start has made a lap. `FORT` then pays
laps × `map_lap_income`, `map_lap_income_max` at most, more by the percent of the cells its force holds, and half as much
again with ability 17. It also mends the ship for 10 money each HP, as far as the money goes. This is also where one who
was sunk comes back, for `ship_type_repair_costs`.

**闇住人.** On a cell of kind 0 a ship may set one, which then belongs to it (`map_dweller_owners`), and raise its level when
it stops there again. Others pay a toll there. They may try to take it over: ten fields of the roulette, of which some
count.

| Level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Toll | 50 | 100 | 200 | 400 | 800 | 1600 | 3200 | 6400 |
| To raise it to this level | 0 | 15 | 30 | 60 | 120 | 240 | 480 | 960 |
| To try to take it | 10 | 20 | 40 | 80 | 160 | 320 | 640 | 1280 |
| Fields that count | 5 | 5 | 4 | 4 | 3 | 3 | 2 | 1 |

`CALCCONTRACT` works out what percent of the cells each force holds (闇住人占拠, `force_dweller_percents`), which adds to its
attack, its critical chance and its income.

**Objects** (`map_object`): money, cards, something the story needs, a battle. Each has its amount by difficulty
(`map_object_money`, `map_object_counts`), and a bit for each difficulty it is there on.

**Events** (`map_event`). `FIELD` runs the map's event script (`map_event_script_id`, `MPEV…`) with the number in
`map_event_in_play`. When an event comes is in `map_event_flags`:

| Bit | |
|---|---|
| 0x1 | only as often as `map_event_uses` says |
| 0x2, 0x4 | a ship stops on its cell; passes it |
| 0x8 | an object is taken |
| 0x10 | before a battle |
| 0x20, 0x40, 0x80 | after a victory, a defeat, a battle both survive |
| 0x100 | a ship is sunk |
| 0x200, 0x400 | at the start of the round in `map_event_rounds`, of the lap in `map_event_laps` |
| 0x10000, 0x20000 | only for the ships named, not for them |
| 0x40000, 0x80000, 0x100000 | not at height 3, 2, 1 |
| 0x200000 | the story flags named are set |

An event that did nothing says so (`map_event_passed_over`) and does not count. `map_over` ends the map. The events'
longer scenes are `MPSC…`, which begin at `scene_page_label`.

**Winning.** `EIINIT` says in words what it takes for gold, silver and bronze, and how the map is lost. The events decide
it, and set `map_won_rank`. `STAGECLEAR` gives the rank's points, money and cards (`map_rewards`) and writes the page of
results (`won_map_…`). `captain_money` can end below 0, and then the scene `SC400` (破産) follows. `FIELD` keeps a save of
its own in slot 200, and a map's end deletes it.

| `MP…` | Map | `MP…` | Map |
|---|---|---|---|
| 05 | ハインズ島 | 15 | 研究所跡地 |
| 06 | 自由貿易島エタニティ | 16 | 龍の裁き |
| 07 | 裏切りの島サダルキア | 17 | 生と死の狭間 |
| 08 | ロスタロット帝国・軍港島 | 18A, 18B | 空の楔, 深淵 |
| 09A, 09B | 火山列島・入口 | 19A–19D | 闘技島ブロッサム, the arena |
| 09C | 火山列島・最深部 | 21 | コルミア遺跡 |
| 10A, 10B | 凍結の島ユーパロ, its cave | 22 | バザー |
| 11A, 11B, 11C | ロスタロット帝国: 城下町, 城門, 王城 | 23 | 魔王の島 |
| 12 | 想い出の島 | 24 | 囚人島 |
| 13 | 未開の地 | 25 | 狂人島カリビア |
| 14 | 黄金の島・紅葉 | 99 | テストマップ, of the developers |

### The ships in play

Up to nine, numbered from 1, the player's (`map_ship` for what the map sets down, `ship` for what `SETENP` works out of
it). `ship_forces` is the force, 1 to 4: ships of one force do not fight each other. Difficulties 0 to 3 make the enemies
0, 1, 2 and 4 levels stronger; in the arena their values are halved.

A sunk ship with `ship_comes_back` starts again from its force's start, the others are gone. The winner takes 30 % of its
money, or 5 % where both live. The player gets 5 points for an enemy with `ship_main_flags`, 1 for the others.

### Shops and cards

`SHOPSUB` sells the player every tradable card the captain ever had and that has a number in the book. `SHOPEN` does it
for the others by `ship_shopping` (how much of its money, the most money, the most cards) and the ten cards it wants, each
with a chance.

`GETCARD` gives the player battle and event cards the captain had before, and an enemy one that it wants. `PUTCARD` puts a
card away: into the ship's slots, or home; with no room the player chooses what goes. `LOSTCARD` takes battle or event
cards by chance, `SEIZECARDSUB` those of the highest rank first.

## Routines

`routine` in the registry, ids 0 to 115. A ship has one for the map and one for its battles (`EPINIT`). Each has ten
steps: a kind of action, the chance in percent that it is tried, and three numbers a, b, c. Under card 602 routine 99 is
used for both, and under cards 550, 551, 553 and 554 routine 0 for a battle.

**On the map** (`MAPRTN`) the steps are tried from the first, until one says where to go. A step that rises or sinks also
ends it, unless ability 26 works, and so does a card after which the ship may not act. The action's number is that of its
script, `RTN_M001` to `RTN_M045`:

| Action | Does |
|---|---|
| 1 | goes any way |
| 2, 3 | goes to the start of force a; to ship a |
| 4, 5 | to the nearest ship of force a; of any other |
| 6, 7, 8 | away from ship a; from force a; from all others |
| 9, 10 | to the nearest shop when it has a or fewer battle cards; event cards |
| 11 | to cell (a, b) |
| 12, 13 | once story flag a is set: to ship b; to cell (b, c) |
| 14, 15, 16 | rises where a cell within a steps is too high; where ship a is; where the nearest ship of force a is |
| 17, 18, 19 | sinks when it can still reach ship a, the nearest ship of force a, any cell |
| 20, 21, 22 | goes to height 3; to height 2; as low as its cell lies |
| 23 | rises when cell (a, b) is too high |
| 26, 27 | uses any event card it can; card a |
| 28, 29, 30 | uses card a on ship b; on one of force b; on one of another |
| 31, 32, 33 | uses the card for the exact number of steps to ship a; to the nearest of force a; of another |
| 34, 35 | uses card c on ship a when that has b percent of its HP or less; or more |
| 36, 37 | uses card b on itself when it has a percent or less; or more |
| 38, 39 | uses card a on ship b, and then sets story flag c; map flag c |
| 40 | sets, raises or takes a 闇住人 when it has a money and the price |
| 41 | uses the card for the exact steps to a free cell on the way to its start |
| 42 | goes to the nearest free cell |
| 43, 44 | uses card c on itself, or on ship b, when ship b is a steps away or nearer |
| 45 | goes to its next checkpoint, and to cell (a, b) once it has all |

Rising and sinking use the event cards 513 to 516 first, if the ship has them. The tables use 36 of these.

**In a battle** (`BTLRTN`) each of the five posts gets a card in turn. The routine sees the ship's basic weapon and five
of its battle cards that reach the other, drawn by chance (`battle_hand`). When no step gives a card, the posts that are
left get none. The script is `RTN_B001` to `RTN_B040`; except for the last four they take only cards that strike, of a
rank the crew may use:

| Action | Sets |
|---|---|
| 1, 2 | the basic weapon; any card |
| 3, 4 | the highest rank; the lowest |
| 5, 6 | the strongest; the weakest |
| 7, 8 | the one it has most of; fewest |
| 9, 10 | the dearest; the cheapest |
| 11, 12 | the fastest; the slowest |
| 13 | card a |
| 14, 15 | card a when its own HP are b percent or less; or more |
| 16, 17 | card a when the other's HP are b percent or less; or more |
| 18–21 | both: the other's by b (or less in 18 and 19, or more in 20 and 21), its own by c (or more in 18 and 20, or less in 19 and 21) |
| 22, 23 | while the other lost a HP or fewer: the one it has most of; the lowest rank |
| 24 | the strongest, when the other's are a percent or less and its own b or more |
| 25, 26 | the fastest, when the other's are a percent or less; and its own b or less |
| 27–30 | for a crew with ability a: card b; the strongest; the fastest; the one with most shots |
| 31–34 | the same where the ability's chance is b or more; the card is c |
| 35, 36 | cards for several posts at once, so that their crew strike in one step; or close together |
| 37, 38 | a card that repairs; from post b on, when its HP are a percent or less |
| 39, 40 | any other support card; under the same conditions |

The tables use 13 of these.

## A battle

`BTL` runs up to three rounds, and `CALCBTL` works each out before it is shown. The first ship is the one with the lower
number, so the player where they take part; pairs of cells go by it, not by who attacked. A battle neither loses goes to
`JUDGE`: more damage, more damage as a percent of the other's HP and a better share of hits, two of the three win.

**The order.** Support cards come first. Each other card has a place:

    place = 9 less one for each crew before it (the ship with more 旋回力 first, post by post) + the card's speed + the support's

The highest place acts first, and crew of the same place strike in one step.

**A blow**, for every card of the step:

    hits     = the card's + 推進力 − the other's 旋回力 + 0, 10, 20, 30 or 50 for the crew that struck before it in a row
               + the support's + the crew's bonus + abilities        (30 less once the other has no card left)
    strength = (the card's + the support's) × (100 + the force's 闇住人占拠) % × the crew's % × the ship's attack upward, level or downward %
    critical = the card's + 加護 − the other's 加護 + the support's + 闇住人占拠

Each of the card's shots draws for a hit, and adds the strength. The sum of the step is lessened by the other's armor
against that height, in percent and 99 at most; a critical blow leaves the armor out. A blow does 1 at least and 999 at
most.

**After it** the crew that took part gain 熟練度, less the higher their rank.

## The world map

`ALLMAP` shows the places a captain has the map piece for (`place_states` bit 0x1), whether their map can be fought (0x4)
and whether the story goes on there (0x8). It first calls the scene of each with `place_entry_asking` on: that script only
answers whether something is offered (`place_has_event`), by the story flags. So what a place offers is code, not a table.
`BASE` is the captain's ship at home.

| Place | Scene | Place | Scene |
|---|---|---|---|
| 1 忘却の島 | `SC330` | 14 黄金の島　紅葉 | `SC240` |
| 2 グラン空挺団の根城 | `SC335` | 15 研究所跡地 | `SC245` |
| 3 ベンベスター家の根城 | `SC340` | 16 龍の裁き | `SC150` |
| 4 廃棄島 | `SC345` | 17 生と死の狭間 | `SC170` |
| 5 ハインズ島 | `SC020` | 18 空の楔 | `SC190` |
| 6 自由貿易島　エタニティ | `SC030` | 19 闘技島　ブロッサム | `SC250` |
| 7 裏切りの島　サダルキア | `SC050` | 20 ルヒエル神殿 | `SC320` |
| 8 ロスタロット帝国　軍港 | `SC060` | 21 コルミア遺跡 | `SC270` |
| 9 火山列島 | `SC070` | 22 バザー | `SC280` |
| 10 凍結の島　ユーパロ | `SC100` | 23 魔王の島 | `SC260` |
| 11 ロスタロット帝国 | `SC120` | 24 囚人島 | `SC310` |
| 12 想い出の島 | `SC230` | 25 狂人島　カリビア | `SC300` |
| 13 未開の地 | `SC235` | | |

## The story

`SC000` is the prologue, and the nine chapters are scenes that hand over to a map and to one another:

| Chapter | Scenes (maps) | Chapter | Scenes (maps) |
|---|---|---|---|
| 1 | `SC020` (05) | 6 | `SC100` (10A), `SC110` (10B) |
| 2 | `SC030` (06) | 7 | `SC120` (11A), `SC130` (11B), `SC140` (11C), `SC350` |
| 3 | `SC050` (07) | 8 | `SC150` (16), `SC170` (17) |
| 4 | `SC060` (08) | 9 | `SC190` (18A), `SC210` (18B), the ending |
| 5 | `SC070` (09A, 09B), `SC090` (09C) | | |

The other places' scenes stand beside the story. `system_mode` 3 sends a scene to its map, and 2 to the world map.

`story_flags` `G[0x30b]` has 1,000 cells:

| Flags | What |
|---|---|
| a scene's number and on | `SC020` sets 20 as it begins and 21 as it ends; `SC250` has 250 to 257, `SC000` 1 |
| 500 | one of the four islands with a guard (`SC230`, `SC235`, `SC240`, `SC245`) is done |
| 501–504 | the captain in play |
| 505–610 | what happened on a map, set by `MPEV…` and `MPSC…` or by the scene before it. 551 to 571 are the arena's |
| 901–952 | the important card of that id was had |

`scene_flags` belong to the scene in play, which clears them.

**Pages and helpers.** `MENU` is the ring a right click opens, `SAVE` and `CONFIG` its pages, `INFO` the results, `CARD`
the cards, `MAPINFO` the map's goal, `STATUS` a ship. `BUNKI` and `SBUNKI` ask a question (`choice_texts`,
`small_choice_texts`), `MES` shows a box. `…MES` scripts hold what is said when something happens on a map. `FANIME` moves
the portraits' eyes and mouths, `SETAM1` and `SETAM2` say where these are. `EUSHULLY` has the extras. The engine runs
`CALLBACK_LOAD` after a load and `CALLBACK_TEXT` when the player steps back through the text
([engine-re.md](engine-re.md)).

## Effects

`effect` in the registry: what plays on the map. Most have the id of the card that causes them, the first ones are the
map's own. `effect_in_play` and `effect_ships` tell `MAPANIME` and the `CDEFF…` scripts what to play and on whom. `ECA…`
scripts are the ways a scene's portraits come and go.

## What is saved

A save holds the integer globals below `0xa715` and the string globals below `0x132`, with the scripts' positions. What is
in there, by address:

| From | What |
|---|---|
| `0x0`–`0x30a` | the mode, the options, the save page's lines, the message windows, the portraits on the screen |
| `0x30b`, `0x6f3` | story flags, the scene's own flags |
| `0x757`–`0x7a0` | the portraits, the plays finished |
| `0x7a1`–`0x3c25` | the map in play: pictures, cells, kinds, events, objects |
| `0x3c2e`–`0x640f` | the places' states, the four captains |
| `0x6410` | which cards were ever had (the shared profile has them too) |
| `0x67f8`–`0x9980` | the ships in play |
| `0x9981`–`0x9a1d` | the difficulty, the results of the maps |
| `0x9a1e`–`0xa28d` | the crew that sit out, the uses of the cells, the 闇住人 |
| `0xa28e`–`0xa32d` | the abilities at work, options, what the map pays, the arena |
| `GS[0x0]`–`GS[0x131]` | the save page's lines, names of the chapter, the map and its ships, the results, the map's goal and objects |

The map in play is in the save as it is, with its kinds of cell, objects and ships. A load goes on with those and does not
run `MP…` or `EPINIT` again. It starts the saved round over: the round's events run once more, and the first ship of the
round is in turn, but `map_round` stays and no new ships come. The world map's places, the ships' types, the cards,
abilities, effects and routines are not in it, only the ids that point at them.

The save page keeps its lines, and each slot's captain, level, difficulty and finished plays, beside the saves in the
shared profile.

## What is not decoded

- `G[0x28c8]`, an array of the map's cells that is cleared and drawn and that no script writes.
- The bits of `map_draw_flags` and `map_input_flags`, and `G[0x79a]`.
- How each effect moves (`effect_motions`, `card_battle_effect_kinds` and the numbers beside them), beyond that `MAPANIME`
  and `BTL` read them.
- What most of the story flags from 572 on stand for: the map's events set them, and nothing reads them.
