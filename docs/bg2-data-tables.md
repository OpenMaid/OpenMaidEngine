# 戦女神2 data tables (`*INIT`), maps, story and saved state

Canonical home for how 戦女神2 (bg2, AGE 3.37C, the second SYS3 game) keeps its data. Names for the cells that are
understood live in [`vm-map/globals-bg2.toml`](../vm-map/globals-bg2.toml) (generated →
[`global-reference-bg2.md`](global-reference-bg2.md)). `G[…]` is an integer global and `GS[…]` a string global, in hex;
`SCRIPT@0x…` is the offset the listings show.

**How far this goes (2026-12-26).** The boot tables are laid out array by array and every array of items, characters
and enemies has a name; the tables that run on demand, the map scripts' format, a battle's state and what a save
keeps are read from their listings and from the scripts that use them. "What is not decoded" at the end lists the
rest.

The game is the first SYS3 game with data tables. They have the form of the SYS4 games' (one array per field, ids as
the index), and 戦女神ZERO's ([its data tables](bg0-data-tables.md)) hold much the same things at other addresses. Nothing
here rests on that likeness: each reading comes from this game's own scripts. めいどいんばに～, the other SYS3 game, has none
([its data](maidinbunny-data-tables.md)).

## The start

`SYSTEM3` is the first script (`SYSTEM3@0x0`):

1. It sets up the text boxes, and reads the options from the shared profile, or writes their defaults on a first run
   (`options_initialized`, `@0x70`).
2. It maps the keys and the joystick (`@0x1ad`).
3. It runs five table scripts: `ITINIT`, `AMINIT`, `EPINIT`, `CHINIT2`, `INIT2` (`@0x1ec`..`0x1f8`). Op `0xae` follows, where
   a load goes on: so the five run at every boot and on every load.
4. It shows `LOGO` once a run of the program, then runs `FINIT`, `CHINIT` and `INIT`, then `TITLE` (`@0x23e`..`0x247`).
5. It loops on `system_mode` `G[0x0]`: 1 runs the scene in `current_scene_script_id` `G[0x20c]`, 2 `ALLMAP`, 3 `FIELD`,
   4 `BTL`. Anything else shows "不正な実行モード".

Unlike the SYS4 games, `SYSTEM3` calls the tables itself; `INIT2` is a table of its own and calls none. There is no
`SCINIT`: a scene is named by its script id.

**A new game** is `SC2990` (`TITLE@0x241`). The first one clears nothing: `SC2990@0x857` goes straight to the prologue
(`@0xd66`). Its values are those `FINIT`, `CHINIT` and `INIT` wrote before the title. `INIT` gives セリカ alone to the party,
3,000 in money and the key items 300, 301, 321 and 322, puts what each character wears into its bag (`INIT@0x1a0`..`0x251`),
runs `CALCBATP` for all 16 and fills their HP, MP and TP (`@0x254`..`0x2af`).

**A play after the ending** comes back to `SC2990` with `game_cleared` set (`SC0730@0xa189`). It asks whether to save. A player
who does is asked two questions for the next play: whether the maps have encounters (`encounters_off`), and how strong the
enemies are (`enemy_strength_level`, 1 to 5 times). Then it clears the story flags, what the maps remember, the places, the
rites, the party's key items and the character flags (`SC2990@0xbcf`..`0xc85`), gives セリカ alone to the party and the four key
items back, runs `CALCBATP` for all 16, and opens the save page (`@0xd07`). What it does not clear stays from the play before:
levels, equipment, bags, the store, affection and money.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `ITINIT` | boot | items, equipment, magic, techniques, the enemies' attacks; skills; affinities |
| `AMINIT` | boot | the world map's places |
| `EPINIT` | boot | enemies |
| `CHINIT2` | boot | the characters' short names and battle pictures |
| `INIT2` | boot | words: element, target and display names; four items marked as found |
| `FINIT` | before the title | where a field starts |
| `CHINIT` | before the title | the characters' start: parameters, equipment, skill ranks, limits |
| `INIT` | before the title | the rest of a new game's start: bags, money, affection, and the worked-out values |
| `DBINIT` | the title's test entry | the developers' own start, with all characters; the player cannot reach it, but `example.bg2-test-start` can ([the modding guide](modding/games/bg2.md), "A test start") |
| `EEINIT` | `FIELD`, `SETENPTY` | the encounters of the map in play |
| `ELSEL` | `BTL` | the enemies of the set drawn, and where they stand |
| `MLINIT` | character pages, `BTLRES` | how much experience each rank of a skill takes, for one character and skill |
| `SHINIT` | `SHOP` | what the shop in play sells |
| `CIINIT` | `SHOPI` | what an item becomes with the chosen crystal |
| `DTINIT` | `BTL` | the pictures and frames of the action's effects |
| `ITMES` | the lists | an item's two lines of description |
| `MP…` | `FIELD` | a map: its chips, objects, events and pictures |

The rows from `EEINIT` on hold their data as code: a chain of tests on the map, the town, the item or the character, and
then the writes. A table of that kind keeps nothing when the next one is asked for.

**Saved or not.** A save keeps the integer globals below `0x27e2a` and the string globals below `0x387`. The boot tables lie
above both, so a load rebuilds them. `FINIT`, `CHINIT` and `INIT` write below, so what they write is the start of a new
game only, and a save carries its own. The shared profile keeps some cells for all saves: the options, the save pages'
lines, and `item_found_flags`.

**Tooling.** All from `age-reimpl/` with `--game bg2` ([the tools reference](tools-reference.md)): `init_image.py` runs the
eight scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays an item, enemy, place or character
table out; `global_map.py` and `story_flags.py` give the access of every global. `init_layout.py` leaves `enemy_ex`
(`G[0x84155]`) out of its rows and counts its cells as outside.

## Items

One id space of 6,000 (`item` in the registry), 1,016 written, for all that can be used, worn or cast:

| Ids | What |
|---|---|
| 100–125 | healing |
| 126–159 | aids in battle |
| 160–180 | cards |
| 181–187 | raise a parameter for good, one item each |
| 200–247 | materials: 200 支配の杖, 210–239 the crystals of the fusion |
| 300–331 | key items |
| 1000, 1100, 1200 | small and medium one-handed weapons, two-handed weapons |
| 1300, 1400, 1500 | ranged weapons for one and two hands, the attack of a magic armor (魔導鎧) |
| 1999 | 素手, bare hands |
| 2000, 2100, 2200, 2300 | light, medium, heavy and magic armor |
| 2400, 2500, 2600 | small shields, large shields, accessories |
| 3000–3299 | magic: 秘印術 first, 3200–3215 the summons |
| 3300, 3500 | 神聖 magic, the enemies' own magic |
| 4000–4105 | techniques |
| 5000–5184 | the enemies' attacks |

The hundred is the kind: a character's skill in a weapon, and what an item requires (`item_required_items`), go by it.
Counts and the found flags exist below 3000 alone.

**What an action needs and does.** `item_mp_costs`, `item_tp_costs`; the rank in its skill (`item_ranks`, 1 to 6 for E, D,
C, B, A, S); a bit for each character who may (`item_user_masks`). It reaches `item_area_widths` × `item_area_heights` cells
of the battle grid on the side `item_targets` names. The waits before and after it are `item_charge_times` and
`item_recovery_times` less the user's speed (the body's, and the mind's for magic 3000 to 3999), but never under the two
minimums; 麻痺 adds 3, 6, 9, 12 or 15.

**Where it goes on.** `item_equip_slots`: 0 the body, 1 the attacking hand, 2 both hands, 3 the other hand. Accessories
are told by their id, 2600 and up. `item_reach` 1 is a blow that loses strength with each row between.

### Skills

A skill is a kind of item: the hundred × 10 for equipment (1000 → 100), the id / 10 for magic and techniques (3000 →
300). `GS[0x1b4d]` names it and `GS[0x1da5]` has two lines on it. Each character has a rank and experience in it, and
`MLINIT` gives the five thresholds, or 0x7fffffff for a rank out of reach. Using an item adds experience by one of the
user's parameters (`item_experience_parameters`).

### Elements

| | | | |
|---|---|---|---|
| 1 物理 | 6 電撃 | 11 抵抗1 | 16 反万能 |
| 2 万能1 | 7 神聖1 | 12 抵抗2 | 17 霊体 |
| 3 万能2 | 8 神聖2 | 13 抵抗3 | 18 不死 |
| 4 火炎 | 9 暗黒1 | 14 神格位 | 19 創造物 |
| 5 冷却 | 10 暗黒2 | 15 魔神 | |

`affinity_percents` `G[0x73011]` is 20 × 20: the attack's element, then the target's. Rows 11 to 13 are not attacks: they say
how well a target of that element resists a condition: 11 混乱, 沈黙, 魅了 and 呪い; 12 拘束; 13 毒, 麻痺, 吸収 and 死.

### Conditions

An item's `item_conditions` and `item_condition_levels` (1 to 5) give one of 39; level 0 takes it away. Their names are in
`ITMES`'s texts.

| Id | Condition | Id | Condition |
|---|---|---|---|
| 1, 2 | 物攻 up, down (attack) | 24 | 呪い (curse) |
| 3, 4 | 物防 (defense) | 25 | 拘束 (bound) |
| 5, 6 | 魔攻 (magic attack) | 26 | 毒: HP −1, 3, 5, 8, 12 a step |
| 7, 8 | 魔防 (magic defense) | 27 | 麻痺: longer waits |
| 9, 10 | 攻回 (number of attacks) | 28 | 高揚: attack +5 a level, defense −5, attacks +1, blocks −1 |
| 11, 12 | 防回 (number of blocks) | 29 | 隠密: no encounters |
| 13, 14 | 肉体抵抗 (resistance of the body) | 30 | 再生: HP +1, 3, 5, 8, 10 a step |
| 15, 16 | 精神抵抗 (resistance of the mind) | 31, 32 | the two summons in play |
| 17, 18 | 肉戦 | 33 | 水 |
| 19, 20 | 精戦 | 34 | more EX after a battle: 12, 15, 17, 20, 30 tenths |
| 21 | 混乱 (confused) | 35 | 成長: EX +1, 2, 3, 5, 10 a step |
| 22 | 沈黙: no magic | 36, 37 | 死, 吸収 |
| 23 | 魅了 (charmed) | 38, 39 | 蘇生 (a tenth of the HP, or all); twice the money |

In the pairs the first is the gain (A) and the second the loss (B). An item's condition 100 to 107 cures a group: 100 拘束 and 麻痺;
101 混乱 and 魅了; 102 all of 21 to 28; 103 the gains 3 and 7; 104 the losses 18 and 20; 105 the losses 4 and 8;
106 the gains 17 and 19; 107 the losses 2 and 4.

A condition from equipment (`item_equip_conditions`) lasts as long as the thing is worn.

## Characters

| | | | |
|---|---|---|---|
| 0 セリカ | 4 サリア | 8 カウラ | 12 レシェンテ |
| 1 エクリア | 5 レヴィア | 9 ウェンディス | 13 イーリッシュ |
| 2 マリーニャ | 6 ロカ | 10 シェンナ | 14 エウシュリーちゃん |
| 3 シュリ | 7 マウア | 11 シェスタ | 15 Ｂエウシュリーちゃん |

Arrays have 20 cells for them, one of each kind a character (`character` in the registry). `character_flags` says who is
there: bit 1 joined once, 2 with the party, 8 cannot leave the formation.

**There is no level-up.** A battle gives EX, the player spends it on one of seven parameters (`CHMODE1`), and the level is
their sum / 20 + 1 (`CALCBATP@0x85`). Each parameter has a price factor and a limit by character:

    limit = level × 10 / level_divisor + sum × 10 / sum_divisor + base      (at most 999; CHMODE1@0x1287)

`CALCBATP` runs before the title, on the character pages, in the shops and on the save page, and not on a load or in the field.
It works everything else out from the parameters (`str` 筋力, `vit` 体力, `agi` 敏捷性, `dex` 器用度, `int` 知性, `spi`
精神力, `cha` 魅力), then adds the four things worn, with their conditions (`item_equip_conditions`):

| Value | From the parameters |
|---|---|
| Max HP | (5 × level + str/3 + 3 × vit + spi/9) × `character_hp_rates` / 10, at most 9999 |
| Max MP | level + int/8 + spi/2 + cha/25, at most 999; none for characters 2, 8, 11 and 13 |
| Max TP | level + agi/8 + dex/5 + cha/3, at most 999; none for characters 1, 9, 14 and 15 |
| 物理攻撃力 | str/2 + vit/10 |
| 物理防御力 | str/8 + vit/4 + cha/10 |
| 魔法攻撃力 | int/2 + spi/10 |
| 魔法防御力 | int/8 + spi/4 + cha/8 |
| 攻撃回数 | dex/15 + cha/30 |
| 防御回数 | agi/18 + cha/30 |
| 肉体抵抗, 精神抵抗 | vit/18 + cha/30, spi/18 + cha/30 |
| 肉体速度 | str/85 + agi/75 + dex/40 |
| 精神速度 | int/40 + spi/75 + cha/85 |
| 運 | agi/75 + cha/11 |

HP, MP and TP are whole numbers; the rest is kept in hundredths. `CALCBATP2` does the same for a page's preview.
`CALCBATP` also sets three story flags once a level is reached: 2956 (セリカ, 50), 2946 (セリカ, 100), 2947 (サリア, 75).

**What they wear**: 装飾 `0x1f789`, 胴体 `0x1f79d`, right and left hand `0x1f7b1` and `0x1f7c5` (the same id twice for a thing
held in both), and which hand attacks, `0x1f7d9`. Each has a bag of 32; what does not fit goes to the common store, up to
99 of a kind (`ADDITEM`). The party's own bag of 32 is for key items.

**愛情度** is `character_affection` + 10 × the level. Scenes add to it.

## Enemies

`enemy` in the registry: 353 of ids 21 to 467. 50 to 61 are the creatures the summons call: items 3200 to 3205 call 55 down
to 50, 3210 to 3215 61 down to 56.

An enemy has a base and a growth for every value; `SETENPOS` builds the slot:

    level = the party's average level, not under base_level and not over max_level
    value = (base + growth × (level − base_level)) × (enemy_strength_level + 1)

The average counts everyone with the party, not the five in the formation. HP is whole, the growth of MP and TP in
tenths, the rest in hundredths.

**What it does.** Columns 1 to 9 of `enemy_action_chances` add up to 100; the first not under the roll gives the action
(`enemy_action_items`) and whom it is for (`enemy_action_targets`), a rule of `BTLRTN`:

| Rule | Aims at | Not if |
|---|---|---|
| 1 | one of the party | |
| 2 | one of its own side | |
| 3 | the first of its side with half its HP or less | there is none |
| 4 | the party's front in 7 of 10 cases, else the back | |
| 5 | one of its side but itself | it is alone |
| 6, 7 | one of the party | it has more than half, more than a tenth of its HP |
| 8 | one of its side that fell | none has |
| 9, 10 | one of its side | that one has condition 4, condition 7 |
| 11 | one of its side | it has more than half its HP, or that one condition 5 |
| 12 | one of the party that fell | none has |
| 13, 14 | one of the party | that one has condition 28; condition 2 or 4 |
| 15, 16 | one of the party | that one has condition 18; condition 20 |
| 17 | エウシュリーちゃん (character 14) if there, else one of the party | |

Where the last column holds the enemy does nothing with that action.

## A battle

`BTL` runs it. The grid is 5 columns by 7 rows: rows 0 to 4 the enemies', 5 and 6 the party's. The party stands three in front
and two behind, or two and three (`formation_front_size`). There are 20 slots (`battle_slot`): 0 to 4 the party, 5 and 6
what it summoned, 7 to 19 the enemies.

Time runs in waits. Each slot counts `battle_waits` down; at 0 it acts, and the item's waits are put in. At the start the
wait is 100 less both speeds, scaled and shifted by the difference of the two sides' average luck and number and by
`control`.

**A blow** hits when a roll of 100 is not over 100 + the difference of luck ± `control` / 2 + the item's hit − the target's
evasion (99 always misses, `BTL@0x5349`), and is a critical one, twice as strong, by the same sum with
`item_critical` in place of 100 (`@0x5424`). Then (`BTL@0x5487`):

    strength = ((attack + random) × affinity / 100 − defense) × critical        (at least 1)
    damage   = strength × max(1, attacks − blocks) × row factor / 100 × (100 ± control / 2) / 100

The row factor falls with each row that stands between, for a blow of reach 1 (from the back row, over a row of enemies
in front, or at the party's back row). Defending halves the damage. **Magic** uses its own strength:
(power + max(1, magic attack − magic defense) × power rate + random) × affinity.

**支配力** (`control`, −30 to 30) is how far セリカ rules the body he has: fifty steps on a map raise it by one, 支配の杖 lowers it
by ten, and entering a dungeon sets it to 0. Above 0 it helps the enemies, below it the party.

**After it** `BTLRES` shares out: every character with the party gets a fifth of the EX won and what they earned alone,
more with condition 34. Skills gain experience, and what the enemies dropped goes through `ADDITEM`.

### Which enemies

1. `FIELD` counts steps since the last battle. Beside each of six limits (`encounter_step_limits`) stands a chance;
   the first limit not yet passed counts, and a roll of 100 at or under its chance starts a battle (`FIELD@0x1081`).
2. `EEINIT` turns the same roll, plus `control` where that is above 0, into one of the map's sets (`battle_set_id`).
3. `ELSEL` writes the set's enemies with their columns and rows, by map and set: 1 to 5, or 0 for one that `SETENPOS` picks
   among the free ones. Row 5 is next to the party. A large enemy covers `enemy_sizes` × `enemy_sizes` cells from there. Those
   with a cell of their own go first, then those with a row, those with a column, and the rest, the large ones first.

An event sets `battle_set_id` itself. Set 0 is a meeting with one of the four demons (281 ラテンニール, 282 ディスペルンネ, 283
ハーマール, 284 アグニッツァ), who come one after another (`demons_beaten`); `MAJINSUB` asks first whether to fight.

## A map

`FIELD` runs a map. Its script (`map_script_id`, `MP…`) writes all of this each time the party enters:

| Cells | What |
|---|---|
| `map_id` `G[0xec3]` | the map's number, 0 to 199: what is remembered goes by it |
| `0xebb`..`0xebf` | the pictures of its chips, backdrop, minimap and objects |
| `0xec2` | the script of its events (`MPEV…`) |
| `GS[0x2bd]` | its name, and `GS[0x2be]` + `map_id` that of its teleport circle |
| `map_chips` `G[0x27e37]` | 58 × 58: the chip kind of each cell |
| `map_upper_chips` `G[0x2987f]` | a second layer over it |
| `map_events` `G[0x2a5a3]` | the event of each cell |
| `map_objects` `G[0x2b2c7]` | the object kind on each cell; −n is moving object n |
| `chip_*` | up to 200 chip kinds: the piece of the picture, its little one for the minimap, and in `chip_flags` whether it blocks the way (1) |
| `map_object_*` | up to 100 object kinds: the piece, how high it stands, its next frame |
| `chip_battle_backgrounds` | the battle's background by the chip underfoot |

The map is drawn at an angle: `x` grows to the right and up, `y` to the right and down (`DRAWMAP`). Every array of cells is
`[y][x]`. The outer five cells are never walked.

**Events.** `map_event_flags` says what starts one: stepping on its cell (2), the talk key on it (4) or in front of it (16),
or walking against it (8), as with doors and chests. 1 marks it as done afterwards, and an object kind with flag 1 is
gone from then on. An event's cell can block the way too: until it is done (0x10000) or for good (0x20000). `FIELD` sets `map_event_id` and the cell,
and calls the event script. What the script leaves decides what follows:

| Cell | |
|---|---|
| `map_reload_request` | 1: go to the map in `map_script_id`, at `next_field_x`, `_y` and `_facing` |
| `field_leave_request` | 1: leave `FIELD`, for a battle, a scene or the world map in `system_mode` |
| `field_enter_kind` | how the next map appears |
| `map_event_stay_undone` | 1: do not mark it as done |

**What stays changed.** A chest opened, a wall gone, a stone pushed: `REGFIELD` keeps the change by map (up to 199 each)
and `APFIELD` carries them all out on the next visit. `OPENBOX` opens a chest: its object kind becomes the next one,
and `item_arg_id` goes to the bags.

**Teleport circles.** Stepping on a map's circle registers it (`warp_circle_flags`, by map), with the place, the facing and the
map's script. A dungeon's entrance and the circles themselves list the registered ones.

**The two teams.** In 古神七魔神's 中央封鎖地 (`MP700` to `MP706`) the party splits in two (`DIVPART`): each team has its formation,
its flags, its place and its map, and the player changes between them (`team_in_play`).

**The tower.** セバスの門 (`MP630` to `MP634`) has 100 floors. Its maps are the same few; the floor is `tower_floor`, and its battle is
set floor + 100.

### The maps

| `MP…` | `map_id` | Place |
|---|---|---|
| 000–005, 110–115 | 0–5, 42–47 | 古神七魔神, 北東部 and 東部封鎖地 |
| 320–324, 410–413 | 94–98, 105–108 | 古神七魔神, 西部 and 北西部封鎖地 |
| 510–516, 800–805 | 114–120, 148–153 | 古神七魔神, 南西部 and 南東部封鎖地 |
| 700–709 | 138–147 | 古神七魔神, 中央封鎖地 and 最下層 |
| 010–014 | 6–10 | 地虫の巣 |
| 020–023 | 11–14 | シャウア公爵邸 |
| 030, 040 | 15, 16 | 王都の地下水路, 転移の遺跡 |
| 050–054 | 17–21 | エネドラー迷宮 |
| 060–075 | 22–37 | 突然変異の森 |
| 100–103, 120–124 | 38–41, 48–52 | 森林地帯の洞窟, リブリィール山脈 |
| 130 | 156 | 紅き月神殿跡 |
| 200–206 | 53–59 | 魔導戦艦イラストリアス |
| 210–215 | 60–65 | アルーノ大渓谷 |
| 220–228 | 66–74 | ザルワルトの塔 |
| 300–313, 314–318 | 75–88, 89–93 | カドラ鉱山跡, 大樹のイラストリアス |
| 400–405, 420–421 | 99–104, 109–110 | ドムスギア城, 海賊の洞窟 |
| 500–502 | 111–113 | マーズテリア神殿 |
| 600–606, 610–613, 620 | 121–132 | 忘焔の山, セロ遺跡, 海岸の鍾乳洞 |
| 630–634 | 133–137 | セバスの門, the tower |
| 710–711, 810–811 | 157–158, 154–155 | 約束の地, 精霊王の谷 |

That is all 159 map scripts.

## Places and towns

`AMINIT` names 35 places and says where each arrow key goes from them. `place_states` says which are open; the scenes set it.
`ALLMAP` is the world map the player moves on, `ALLMAPMV` the one a scene moves the party on (`travel_target_place_id`).

**A town** is a scene script with up to 50 places, each a piece of its own code (`place_entry_labels`). While
`place_chooser_on` is 1 the town calls all 50 with `place_entry_asking` on, and each sets its `place_entry_shown` when the
story flags allow it. `SELMOVE` then offers those that are 1, and the town calls the chosen one's code again to run it: the
next event, or a place such as a shop. When the first place (0) is offered, `SELMOVE` asks nothing and it runs at once; that
is how a scene plays by itself. So the town and its events are one script, and what it offers is code, not a table.

**Shops** go by `current_place_id`. `SHINIT` fills three pages of eight items for the kind (`shop_kind`). All 24 rows of each
are taken. A row of the third page can wait for a story flag (`shop_item_story_flags`). There are 16:

| Kind | Scene | Places |
|---|---|---|
| 0, goods | `SC0140` | 1 王都プレイア, 8 セーリオの街, 13 王都ファラクライナ, 16 帝都インヴィティア, 21 王都ランヴァーナ, 32 ソダの村 |
| 1, arms | `SC0210` | 1 王都プレイア, 7 ルスカの街, 8 セーリオの街, 9 レンストの街, 13 王都ファラクライナ, 16 帝都インヴィティア, 19 ミルフェの街 |
| 2, fusion | `SC0280` | 1 王都プレイア, 16 帝都インヴィティア, 28 キートの村 |

`SHOPT` buys what the player sells at `item_sell_prices`. `DETOXIFY` lifts the curses of a character: the thing worn is
lost, and its condition with it, for 100 × the condition's level × the character's. `SHOPI` fuses: `CIINIT` says what
each item becomes with the chosen crystal.

## Story

There is no table of scenes. A scene is `SC` + a number (66 of them), `SP` + a number an inserted one (78).
`story_flags` `G[0x235]` has 3,000 flags. A scene sets its own when it ends, and the towns read them. What a flag stands for
is only in the scripts that set and read it; none is named yet.

The chapters, as the save page shows them:

| Chapter | Set by | Chapter | Set by |
|---|---|---|---|
| 序章　失われし記憶への鎮魂歌 | `SC2990` | 第七章　戦乱の予兆 | `SC0130` |
| 第一章　真実への旅立ち | `SC1000` | 第八章　反撃の狼煙 | `SC1370` |
| 第二章　珊瑚森の娘 | `SC1590` | 第九章　主を求めて | `SC0550` |
| 第三章　紫水晶の奥に眠りし者 | `SC1370` | 第十章　動き出した運命 | `SC2590` |
| 第四章　暴風雨の魔導帝国 | `SC1370` | 第十一章　神なる者 | `SC1000` |
| 第五章　戦艦イラストリアス | `SC1480` | 第十二章　求めていた存在 | `SC1370` |
| 第六章　束の間の休息 | `SC0450` | 終章　魂の記憶 | `SC2730` |

`SC2990` calls the prologue 序章　ふたたび in a play after the ending.

`RITE` is where セリカ takes strength from a companion: five rites a character, by `character_affection`, each once
(`character_rite_flags`).

## Pages and helpers

| Script | What it does |
|---|---|
| `MENU`, `MENUMOVE` | the menu a right click opens anywhere, and its slide in and out |
| `CHMODE` | the characters' pages: status, and the way into the five below |
| `CHMODE1` to `CHMODE5` | raise parameters; items and equipment; skills; magic and techniques; the common store |
| `YAKATA` | opens the store from a scene |
| `FORM`, `DRAWFORM` | the formation page, and the formation drawn on a scene's page |
| `SAVE`, `CONFIG` | the save and load pages, the options |
| `SELMOVE` | a town's places to choose from |
| `BUNKI`, `BUNKIMOVE` | a question with rows (`choice_texts`), and its slide. `SBUNKI` and `SBUNKIMOVE` are the save page's own |
| `MES` | a box with a few lines |
| `EXPUP` | slides in what a scene raised (`ex_gain_rows`) |
| `HIDEWIN` | hides the text window until the next key |
| `SCROLL` | moves a tall picture up or down behind the text |
| `DRAWCHPA` | a character's block on the pages |
| `ADDITEM` | puts an item in a character's bag, the party's or the store |
| `CALCBATP`, `CALCBATP2` | a character's values from parameters and equipment; the same for a preview |
| `BTLMENU`, `BTLMMOVE` | the ring of commands in a battle, and its turn |
| `BTLCHANGE` | swaps a fighter for one who waits |
| `SETCHPOS`, `SETENPOS` | put the party, and the enemies, into the battle's slots |
| `BTLRTN` | whom an enemy's action is for |
| `BTLRES` | the end of a battle won |
| `DRAWMAP` | draws the map. `DRAWMAP3` is a variant that one event uses, and nothing calls `DRAWMAP2` |
| `MOVECH` | an object that moves a cell, such as a stone pushed |
| `WARPU`, `WARPD` | the party goes up in a teleport circle, and comes down |
| `EUSHULLY` | the extras: `CGMODE`, `HMODE`, `MMODE`, `ITMODE` (the item book) |
| `OP`, `END`, `GAMEOVER` | the opening, the ending, a battle lost |

**Scripts the engine runs by name** ([engine-re.md](engine-re.md)): `CALLBACK_LOAD` after a load, `CALLBACK_TEXT` when the
player steps back through the text, `CALLBACK_MESWINA` and `CALLBACK_USEANTIFONT` when the window's opacity or the font's
smoothing changes. `CALLBACK_LOAD` draws the scene's picture again, and it also corrects a save: of item 300 it leaves
one in the party's bag (`@0x115`).

## What is saved

A save holds the integer globals below `0x27e2a` and the string globals below `0x387`, with the scripts' positions. What is
in there, by address:

| From | What |
|---|---|
| `0x0`–`0x234` | the mode, the options, the text box, the portraits on the screen |
| `0x235`, `0xded` | story flags, the scene's own flags |
| `0xe51`–`0xeb6` | the place chooser |
| `0xeb7`–`0xec5` | the place on the map, and the map's scripts and pictures |
| `0xec6`, `0x6966`, `0xb786`, `0x153c6`, `0x1f006` | by map: what was seen, which events are done, what changed |
| `0x1f0ce`–`0x1f4b5` | the teleport circles |
| `0x1f4df`, `0x1f507` | the places open, the place now |
| `0x1f530` | money |
| `0x1f531`–`0x25ae9` | the characters |
| `0x25aeb`, `0x25b0c` | the party's bag, the store |
| `0x266c4`–`0x266c9` | the formation |
| `0x266ca`–`0x26854` | the demons' battles, the tower |
| `0x268d8`–`0x27258` | conditions |
| `0x27269` | which items were ever found (the shared profile has them too) |

A record a mod adds to the items or the enemies is therefore not in a save, only the ids that point at it: in bags, on
characters, in the store.

The save pages keep their lines beside the saves, in the shared profile: chapter, place, and the names and levels of the
formation, for 100 slots.

## Tables

`init_layout.py --game bg2 ITINIT --markdown` and the same for `EPINIT`, `AMINIT`, `CHINIT2` and `CHINIT` give each array with
its values. The registry's order is the arrays' order, so the layouts are not repeated here. A field's array in `ITINIT` is
6,000 cells, in `EPINIT` 1,000, and `enemy_action_*` have ten columns, of which the first is not used, and `enemy_drop_*`
three.

## What is not decoded

- What each story flag stands for.
- `DTINIT` and the 19 `DT…` scripts beyond their outline: which picture, in which frames, for which action.
- What the maps write and nobody reads: `G[0x1f4bd]`, `G[0x1f4d2]`, `G[0xec5]`.
- `G[0x27e23]`, which only `SETENPTY@0x5` reads and nothing writes.
- `item_experience_parameters`' exact share in the gain, and conditions 17 to 20 (肉戦, 精戦) and 33 (水).
- What the condition arrays of a battle at `0x8c5d4`, `0x8c8f4` and `0x8cc14` count, in detail.
- `CGMODE`, `HMODE`, `MMODE` and `ITMODE` were not read.
