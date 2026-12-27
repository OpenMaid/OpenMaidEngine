# 冥色の隷姫 data tables (`*INIT`), the map, battles and saved state

Canonical home for how 冥色の隷姫 (reiki, AGE 3.30D, the fifth SYS3 game) keeps its data. Names for the cells that are
understood live in [`vm-map/globals-reiki.toml`](../vm-map/globals-reiki.toml) (generated →
[`global-reference-reiki.md`](global-reference-reiki.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Ids of units, items, plots and the like are decimal, as the tables
count them.

**How far this goes (2026-12-27).** Every array the table scripts fill has a name. What the week's end, the countries, the
legions, the plots, a battle and the routines do with them is read from the scripts that use them. "What is not decoded"
at the end lists the rest. The offsets are those of the installed files, version 1.

The game is a strategy game on one map. Twelve countries hold 28 bases; a week is 100 frames in which each acts when its
turn comes. Legions of up to four units march over the roads and fight, and plots (策略) do everything else. The tables have
the form of the other games': one array per field, ids as the index. Each reading comes from this game's own scripts.

## The start

`SYSTEM3` is the first script:

1. It sets up the text boxes, and reads the options from the shared profile, or writes their defaults on a first run
   (`options_initialized`).
2. It maps the keys and the joystick (`pad_buttons`).
3. It runs `INIT2`, which calls 21 table scripts and then sets names of its own (relations, races, kinds, difficulties).
   Last, `INIT2` fits the legions to the units' table: no more people than `unit_people`, and `legion_unit_max_hp` anew.
   A load leaves `SYSTEM3` before this step, but `CALLBACK_LOAD`, which the engine runs first, runs `INIT2` too. So these
   tables run at every boot and at every load, and at a load the saved cells are back by then.
4. It shows `LOGO` and the opening movie (`OP`), then runs `INIT`, which calls `CHINIT`, `MPINIT` and `CNINIT` and fills
   the other half of the tables of relations, and `TITLE`.
5. It loops: `CHECKADV`, which starts the next scene that waits, then what `system_mode` `G[0x0]` says: 1 the scene in
   `current_scene_script_id` `G[0x4d4]`, 2 `ALLMAP`, 4 `BTL`, 5 `BREAK`, 6 `AFFAIR`.

**A new game** goes through `GAMESTART`: the difficulty (普通, 難しい, 達人, 保証外), what a cleared play's points buy, and the
entry (`start_kind`). It puts the start of `CNINIT` into the countries' cells, makes their first legions of templates and
asks `SCJUMP` for the first scene, section 480 of the story (プロローグ, `SC480`).

**The extra plays.** `extra_mode` is 0 for the story and 1 to 3 for the extra entries, which open once a play was cleared.
A cleared play leaves its legions, units and items in the shared profile (`GAMECLEAR`), and a new play can begin with
them. `battle_points` buy the 29 options of `EXINIT`.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `MPINIT2` | boot | where the map's places lie, the roads between them and the points these run through |
| `AMINIT` | boot | the places' names, kinds and pictures, what a level of a base adds; the roads' names and kinds |
| `BRINIT2`, `COINIT2` | boot | the break events and the looks of their screen |
| `CNINIT2` | boot | the countries' names, their leaders' names and capitals |
| `EBINIT` | boot | 264 units, and which races stand together |
| `LBINIT` | boot | 398 templates of legions |
| `RTINIT` | boot | the routines of the countries, of a march and of a battle |
| `SPINIT` | boot | 173 skills |
| `ITINIT` | boot | 90 items, and the names of the 30 important things |
| `MOINIT` | boot | the small picture the save page shows for a scene's picture |
| `PLINIT`, `PLINIT2` | boot | 48 plots and what each asks for; the 12 labyrinths; the countries' guards |
| `AFINIT` | boot | 155 affairs |
| `FOINIT` | boot | the seven formations |
| `ACINIT` | boot | seven lists that the shop's goods and the gifts are drawn from |
| `BTANINIT2` | boot | 333 battle animations; the pictures they are made of are in `BTANINIT`'s code |
| `CGINIT` | boot | the gallery's pictures and the layers a scene's picture can have |
| `IFINIT` | boot | the dictionary's characters and terms |
| `ORINIT` | boot | the legions each country raises |
| `EXINIT` | boot | the options of a new play |
| `CHINIT` | before the title | the heroines' vitality and the leader's values at the start |
| `MPINIT` | before the title | what each base is at the start: owner, level, people, values |
| `CNINIT` | before the title | relations and friendship at the start, and each country's money, items, legions and units |

No table is made of an append's files: the installed game has none, and Ver 2.0, which its disc carries, is the same
scripts anew with 30 more ([the game's guide](modding/games/reiki.md)).

**Saved or not.** A save keeps the integer globals below `0x26ae4` and the string globals below `0x74`. `CHINIT`, `MPINIT`
and `CNINIT` write below, so what they write is the start of a new game only, and a save carries its own. The tables of
the boot lie above, so a load has them as the game's files say. The exception is `AMINIT`'s `map_types` `G[0xdac]`: it
lies below, so a save brings the kinds it was made with.

**Tooling.** All from `age-reimpl/` with `--game reiki` ([the tools reference](tools-reference.md)): `init_image.py` runs
the 24 scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `global_map.py` and
`story_flags.py` give the access of every global.

## The options

`CONFIG` keeps the game's own options in the shared profile and sets the engine's (volumes, message speed, skip, auto, the
window's transparency) through its ops:

| Cell | Option |
|---|---|
| `map_frame_time`, `map_ticks_waited` | フレームの進行速度: a frame lasts 50, 100, 200 or 400 ms, or 1 ms |
| `map_effects_skipped` | 戦略マップ上での演出 |
| `map_place_kept` | whether the map moves back after another country's plot |
| `effects_skipped` | 画面切り替えフェード |
| `save_questions_shown`, `confirm_questions_shown` | the two 確認の選択肢 |
| `player_battle_display`, `other_battle_display` | how battles are shown: in full, without animations, each round's result, only who won |
| `break_scenes_shown` | which scenes of break events are shown |
| `window_frame_shown` | メッセージウィンドウの装飾 |
| `read_messages_skipped_only` | the skip runs over read messages alone |

`map_marks_shown` (the map's three buttons for its marks) and `default_target_choice` (a battle's order) are kept the same
way, set where they are used.

## The map

`map_…` is keyed by place: 1 to 28 are the bases (本拠, 街, 砦), 31 to 65 points in the field, whose kind (空, 海, 草原, 森, 山岳,
荒野) is the ground of a battle there. `map_neighbors[place][8]` lists the places a road leads to, and
`map_roads[place][70]` names the road. A road is a line of up to 30 points; `MPINIT2` works out the lengths of its parts
at the start. Damage and battles give a place as its number, or a road's number and 100.

**A base** has a level of 1 to 9. `ADDMAPLV` and `BUILD` add for each level what `AMINIT` says: `map_evasion_steps`,
`map_defense_steps`, `map_income_steps` and `map_control_steps`. A level costs 100 for a 砦, twice that for a 街 and three
times for a 本拠. It brings people too: `map_population_growths` × level a week.

`CALCMAPDATA` sums up, after every change:

- a base's income: `map_income_bases` + people / 100, at most 9999. It was to grow with the country's control, but the
  division leaves nothing of a control below 100;
- a country's control: a tenth of each of its bases' `map_controls`, `country_control_bonus`, and in the story a tenth of
  the sum of five of the leader's values for the player's, from 0 to 100;
- its income, people, number of bases and of legions.

**The way.** `SEARCHMINPATH` looks for the way with the fewest places from `path_from` to `path_to` and leaves
`path_found`, `path_length` and, unless `path_only_asked` is set, the way itself in `legion_paths`. A way leads through
the bases of the country's own and of its friends. An enemy's base can only be its end, and a neutral one not even that,
unless `path_through_all` is set. Some roads (`road_kinds` 1) are only for a legion whose units all fly.

## A week

`ALLMAP` counts `frame` up while no page is open (`map_command_flags`). At each frame it moves the legions, notes the
battles that came about (`battles`, `battle_kinds`, `battle_places`) and lets `BTL` fight them, and runs `CNRTN` for each
country that has waited its `country_frames_left`, which count down. The player's own commands (建設, 策略, 軍事, 編集, 調教, 待機,
次週) take frames too: they add to the player's.

After 100 frames `AFFAIR` ends the week:

1. `DECIDESUMMON` (which units can join the player now), `DECIDEREL` (relations and friendship), `DECIDESUMMON` again.
2. `DECIDEAFFAIR`, `LIMITAFFAIR`, `COMMITAFFAIR` (the affairs) and `SETTLEMENT`. What the player learned of other
   countries (`country_known`), the units' plots (`legion_unit_plots`) and the proposal (`player_proposal`) end with the
   week.
3. An autosave, in slots 100 to 109 by turns (`autosave_index`).
4. The review of the week with the `…_last_week` cells, each affair's page, and `AFSC` for those with a scene.
5. `SCJUMP`, then `week` goes up by one and `frame` back to 0. `week` counts from 0, and the pages show one more.

`SETTLEMENT` adds each base's people, each country's income (half of it for a country subject to the player; money ends at
9,999,999) and half its control to its magic (at most 100; a play begins with 20).

## The affairs

`affair_…` holds the week's events (事件), up to 1000. `DECIDEAFFAIR` is a chain of tests, one for each: the week, chance,
the country's control and bases, story flags, or `affair_forced`, which plots and `DECIDEREL` set. It writes
`affairs_now`. `LIMITAFFAIR` leaves one of each `affair_groups`: one that was there last week stays by
`affair_stay_chances`, otherwise `affair_weights` decide. It also marks the ones whose page has to be opened before the
week can end (`affair_must_open`: each time, or the first time in a play). `COMMITAFFAIR` is the code of what each does.

## The countries

1 is the player's (ザルフ＝グレイス), 2 to 12 the others on the map, 13 to 17 special ones without a base. A country falls when
its capital (`country_capital`) is taken.

`country_relations[a][b]` is what b is to a: 1 the same, 2 its subject, 3 an ally, 4 neutral, 5 an enemy, 6 the country it
is subject to. `country_friendship` goes from 0 to 100, and `country_friendship_drift` is what a week adds to it, one less
from 70 on and one more below 30. `DECIDEREL` moves both, answers `player_proposal` (同盟, 中立, 隷属 and 敵対) and asks for the
affairs that tell of it.

A country's units in reserve are counts per unit (`country_units`, `country_unit_morale`), its items counts per item
(`country_items`). `CALCCNPO` works out its 戦力 (`country_strength`): the hit points of its legions and of its reserve, for
each unit (`country_unit_strength`) and in all.

## The units

`EBINIT`'s 264 units, 1 to 295:

| Field | Meaning |
|---|---|
| `unit_names`, `unit_texts` | name, three lines |
| `unit_races` | 1 魔人 to 12 英雄 (`race_names`) |
| `unit_commands` | 配属: how many units besides itself it can lead as general, 0 to 3 |
| `unit_people` | 人数: the most people it has; 1 for a single hero |
| `unit_durabilities` | 耐久: the hit points of one of them |
| `unit_hits`, `unit_attacks`, `unit_defenses`, `unit_speeds` | the values |
| `unit_skills` | 1 for each skill |
| `unit_prices`, `unit_items_needed` | its price, and the item (a summoning stone) that each of its people needs |
| `unit_changes` | what it can be changed into (`CLASSCHANGE`) |
| `unit_country_weights` | how likely each country draws it; below 0 it can have it but does not draw it |

`unit_player_may_have` is `DECIDESUMMON`'s answer: which units the troop page can raise and a random gift can be. A single
hero with −1 is not among them, and an affair gives it only while the country has none.

The pages that list units (`MILITARY`, `SHOP`, `MENU8`) put the ids 0 to 289 in order by `unit_order`, so a unit from 290 on is in none
of them. Each unit's small picture is a place on the sheet `SO025.AGF` by its id, and 124 to 129 have an empty frame there and
no record.

`race_joins_race` says which races stand in one legion.

## The legions

A country's ten legions are (country − 1) × 10 + 1 and the nine after it; 171 to 290 are the guards of the labyrinths (160
+ ten for each labyrinth + the floor). The fields are in `legion_…`; `legion_states` 0 means that there is none.

A legion has up to `legion_unit_slots` units: its general, and as many as the general's 配属 and its item's allow.
`legion_places` is where it is or was last, `legion_next_places` the next place, `legion_goals` where the march ends. From
a place to the next it takes `legion_frames_per_step` frames, 100 less the speed of the slowest unit, 50 to 100;
`legion_frames_gone` counts them.

`ORGANIZE` makes one of a **template** (`LBINIT`): four units with an item and its chance each, the general's slot and the
two routines. A unit of −1 is the one the country has most of in reserve, or else one drawn by `unit_country_weights`.
`template_strengths` was to say how full the units are, but `ORGANIZE` divides before it multiplies, and they are always
full. `ORINIT` lists each country's templates (`country_templates`), with routines that replace the template's own.
`DECIDEORGANIZE` says which of them it may raise now, by story flags.

`country_guards` are twelve templates a country, from weak to strong. A base's own guard is made of one of them, picked by
chance and the base's level, as legion 291. It fights each enemy legion that attacks the base, whether legions stand there
or not. `defence_order` is the order in which the player's legions and the guard take their turns.

## The items

`ITINIT`'s 90 items: 武具, 財宝, 宝珠, 紋章, 喚石 (`item_kinds`), a rank, a price, what each adds to its bearer's values, and skills
it gives (`item_skills`). `item_commands` adds to the bearer's 配属. The 30 important things (`key_item_names`) are not
items: the story gives them (`key_item_had`, with the story flag `key_item_story_flags`), and what they open is in
`DECIDESUMMON`.

## The skills

`SPINIT`'s skills have a form (0 no attack, 1 物理, 2 魔法), a kind (`skill_kinds`), numbers that they add, and a reach
(`skill_ranges`: 0 one unit, 1 all of the other legion, 4 all). `skill_moments` says when `CALCDMG` asks for one: the
remainder by three is the side (1 both, 2 the attacker, 0 the defender); 1 to 3 always, 4 to 6 on a condition of their
own, 7 to 9 by chance. The conditions, and all that a skill does beyond its numbers, are code in `CALCDMG` and `CALCBTL`.

## The plots

`PLINIT`'s 48 plots, 1 動静偵察 to 48 闇神殿牽制, twelve of them hidden from the player's lists.

`plot_questions[plot][8]` says what has to be settled, one cell for each kind of choice: 0 a legion, 1 a unit of a legion,
2 an item, 3 a labyrinth, 4 a country, 5 a base, 6 the legion it is aimed at, 7 an option. 2 is a choice to make, 1
follows from the others. `GETPLOTTARGET` lists what can be chosen (`plot_choices`), by `plot_targets` among other things,
and `CHECKPLOT` says whether the plot can be carried out and what is in the way (`plot_obstacles`): magic, money, item,
skill, a condition of its own, no target.

`PLOT` is the code of what each does. It takes the costs, and with `plot_battle_chances` it can come to a battle. The
arrays for each country (`plot_countries` to `plot_people_losses`) hold how likely each country picks it, the story flag a
success sets, and what it does to friendship, people and levels, the last three by the owner of the base. `PLOTMES`,
`PLOTMESEX` and `PLOTMESEN` tell of it.

## The labyrinths

A plot searches a labyrinth floor by floor (`labyrinth_depths`). Each floor's guard is a legion made of `labyrinth_guards`
at the start of the play, and the winner finds `labyrinth_treasures`. `labyrinth_states` says which were found, begun and
done.

## The shop and the gifts

`LIST` draws from one of `ACINIT`'s seven lists. An entry is an item, a unit or money, and its weight is the step from the
entry before in `gift_weight_sums`. Lists 1 and 3 are the shop's, twelve goods at a time (`gifts_drawn`), some at a lower
price (`gift_price_cuts`, percent), and the country's control lets the draw reach further down the list. A gift is one
item, or a unit with all its people. Lists 2 and 4 to 7 give what plots and affairs find:
2 goes further with the control too, 4 with each use of plot 18, 5 to 7 with one of the leader's values.

## A battle

`BTL` fights `battle_now`, up to three rounds. `battles` names the attacker and the defender; in the battle itself side 1
is the player's whenever the player or a friend is in it.

Before the first round each side picks one of seven **formations** (`SELECTFORM`; `FOINIT`). A formation says where the
four units stand (`formation_columns`, `formation_rows`), has numbers against each of the seven (hits, attack, magic), and
says which places reach which (`formation_reach`). Then, in each round:

1. Each unit picks a skill and whom it goes for (`BTRTN` for those the player does not lead).
2. `CALCBTL` works out the round in up to eight actions, into the `action_…` arrays. It goes through the places of the
   formation; of the two units that stand first, second and so on, the faster one acts first (`unit_speeds` and
   `item_speeds`, 100 more with skill 39 or 40).
3. The screen plays them.

Who is left has won. When both are, it is the side that lost fewer hit points (`side_losses`).

`CALCDMG` reckons one attack:

- **The chance to hit** is the attacker's hits: the unit's and the item's, half its morale, the skills', the formation's.
  From it come off half the target's morale, a tenth of its base's `map_evasions`, and 20 for a target with skill 隠密.
- **The attack** is the unit's own, or the skill's (`skill_magic_attacks`) for 魔法 and for a skill that reaches several,
  and the item's; half a percent more for each point of morale; then the skills' and the formation's. A wind and a skill
  made against the target's race multiply it.
- **The defence** is the unit's and the item's, the same way with morale, for a 物理 attack; none of it counts against 魔法. A
  tenth of the base's `map_defenses`, the skills' and a wind come to both.
- The damage is the attack less the defence, at least 1.
- A step of the difficulty (0 to 3) gives everyone but the player 12.5 points to hit and to evade, and 12.5% to attack and
  defence.

**The wind** (`battle_wind`) is drawn for each week: none, a 戦風 of 地, 嵐, 闇, 森 or 光, or the same five as a blessing. A unit
with that wind's skill (43 to 47) attacks and defends a fifth better, half as much again under a blessing, and twice that
with option 5 of a new play.

## The routines

`RTINIT` holds three sets of rows with twenty steps each. A step has an action (the number of its script), the chance that
it is tried, up to five numbers for it and something it waits for (`…_routine_conditions`: 1000 and a story flag, 2000 and
a break flag, 3000 and an affair that has come, 4000 and an affair that was asked for).

**A country** (`CNRTN`, row (country − 1) × 4 + the difficulty) goes through all its steps; `routine_done` lets it do each
kind of thing once. Where a step costs money, a is how much the country must have:

| `RTN_C` | Does | Numbers |
|---|---|---|
| 001 | nothing more this week | |
| 002 | waits | a the frames |
| 003 | waits while no enemy legion is near a place | a the place, b the frames |
| 004 | the same, with money and few legions free | a the place, b the money, c the legions, d the frames |
| 011 | builds a base, any | a, b the highest level |
| 012, 013 | builds the base with the lowest level; with the highest below b | a, b |
| 014 | builds a given base | a, b the base, c the highest level |
| 015 to 017 | the same as 011 to 013, only the bases an enemy can reach | a, b |
| 031 | a plot, by `plot_countries` | |
| 032 | a given plot on any target | a the plot |
| 033 to 036 | a given plot on the country with the most 戦力, income, control, people | a the plot |
| 037 | on the country it likes least | a the plot |
| 038 | on a given country | a the plot, b the country |
| 039 to 041 | from a week on, with enough enemies: on any target, on the strongest country, on a given one | a the plot, b the week, c the enemies, d the country |
| 042 | a given plot on a given legion | a the plot, b the country, c its number |
| 051 | raises a legion of `country_templates`, any that is allowed | a, b the most legions free |
| 052 | raises the legion of a given line | a, b, c the line |
| 053 | fills up to four of its legions | a, b to e the legions |
| 054, 055 | 051 and 052, when enough enemy legions are near a place | a, b, c the place, d the enemies, e the line |
| 059 | fills up all its legions | a |
| 061 | gives an item to a unit without one | |
| 062 | gives a general without one an item with a skill for generals | |
| 063 | gives a given item to a given unit | a the item, b the legion, c the slot |

**A march** (`MVRTN`, row `legion_march_routines`) goes through its steps until one gave the legion a way or let it wait.
A legion on its way keeps to it, unless e is set or relations changed (`routes_outdated`):

| `RTN_M` | Goes to |
|---|---|
| 001 | nowhere: it stands on guard until the week ends |
| 002, 003 | nowhere: it waits a frames; or b frames while no enemy legion is near place a |
| 011 | one of its own bases, by chance |
| 012, 013 | the enemy legion nearest to the capital, or to itself |
| 018 | an enemy legion within a places, by chance |
| 014, 023, 024 | the nearest base of an enemy: of the nearest enemy country, of any, of country a |
| 015, 016 | its capital: when no more than a legions stand there, or when it has no more than a units left |
| 017, 022 | its nearest base: when b units have no more than a% left, to wait c frames there; or when it has no more than a units left |
| 019, 020 | where legion b of country a is, or place a |
| 021 | place b by way of place a |
| 025 | the capital of country a, an enemy, as far along the shortest way as it is free |
| 031 to 035 | the player's: the capital, a given legion, the nearest, the strongest or the weakest |

Three steps do not do what they were made for. 003 reads its numbers from the countries' rows, 014 looks at the country
before the one it found, and 017 divides the hit points by themselves, so it never finds a unit hurt.

**A battle** (`BTRTN`, row `legion_battle_routines`) goes through its steps for each unit until one picked something:

| `RTN_B` | Picks |
|---|---|
| 001 | any skill it can still use |
| 002 | by a: 1 a plain attack, 2 a 物理 or 3 a 魔法 skill on one unit, 4 a 物理 or 5 a 魔法 one on several; b is whom |
| 003 to 017 | the same when something holds on the other side: how many units, how hurt, how durable, how many people, a given unit, a given skill or none, the skill of the wind, the 守護者 skill of the ground |
| 031, 032 | healing for all, when b units have no more than a% left; 032 from round c on |
| 036 to 038 | a 必殺 skill for all, by the other side's number, people or durability |
| 041, 042 | 自爆 (skill 114) on c, 増殖 (skill 220), once no more than a units are left and this one has no more than b%; for 042 its morale at most c |

## The break events

`BREAK` is the week's other page: the two heroines have a vitality (`heroine_vitality`), and an event costs some of it and
gives the country magic, moves the leader's seven values and sets flags. The events are `BRINIT2`'s (`break_event_…`); an
event is offered when vitality and magic allow it, the values lie in its bounds and its flags hold. The queue
`break_queue` keeps the ones chosen, `CHECKADV` runs their scenes and `SETBREAKFLAG` sets the flags. These scenes are
adult content; nothing here describes them.

## The scene dispatch

The story is 31 scripts `SC000` to `SC600`, one for each twenty **sections**: section n is in `SC` n / 20 × 20. `SCSELECT`
runs the script of `scene_section`, and the script goes to the section (label G and three digits in the scripts' notes). A
section sets `story_flags[n]` as it begins.

`SCJUMP` picks the sections. It is one long chain of 333 tests, each with the moment it belongs to (`scjump_moment`), the
flags that have to be set or not, the leader's values, the countries' relations, the battle just won
(`battle_winner_country`, `battle_loser_country`, `chosen_map`). What holds goes into `scene_queue`, and `CHECKADV` shows
one after the other before the map goes on.

The flags from 900 on are states; the scenes and plots set them. `SC600` holds the last battle, and `GAMECLEAR` ends a
play that was cleared: its rank, its points, and what it leaves for the next one.

## The pages

`MENU` is the right click's page: twelve lists (`MENU1` countries, 2 legions, 3 items, 4 plots, 5 skills, 6 characters, 7
bases, 8 units, 9 important things, 10 break events, 11 formations, 12 terms), then save, load, options and back. `CHMES`,
`IMMES` and `TERMMES` hold the texts of the dictionary, one for each `dictionary_entry`.

The small scripts that change one thing take their arguments in `call_arg1` to `call_arg3`:

| Script | 1 | 2 | 3 |
|---|---|---|---|
| `ADDPOP` people, `ADDMAPLV` levels | which bases | how much | |
| `ADDUNIT` | the country, 0 for one of the others by chance | the unit, 0 for one by `unit_country_weights` | how many |
| `ADDMORALE` | the country | how much | |
| `BUILDEN` | the level | the base | |
| `ADDCN` | the country | | |

Which bases: 1 all, 2 the player's, 3 one by chance, 4 one of the player's, 5 one of the others', 6 `chosen_map`, 7 the
target country's. `ADDPOP` spreads the number over the bases for 1, 2 and 7; with 10 more it is a percentage of each
base's people.

## Saved state

A numbered save holds the integer globals below `0x26ae4` and the string globals below `0x74`: the options and the save
page's columns, `story_flags`, the queues, the bases, the heroines, the affairs, the countries, the legions, the battles
of the frame, and what a scene shows. `SAVE` keeps for each of 110 slots what its line shows (`save_…`) in the shared
profile. Slots 0 to 99 are the player's, 100 to 109 the autosaves, and 110 is where a slot stands while two are exchanged.

The shared profile has the options, what was seen in any play (`unit_seen`, `item_seen`, `affair_seen`, `character_seen`,
`term_seen`, `break_event_shown`), and what a cleared play leaves.

## What is not decoded

- What the story flags from 900 on mean, each for itself: `story_flags.py` lists where each is set and asked for.
- The conditions of single skills, plots and affairs: they are code (`CALCDMG`, `PLOT`, `DECIDEAFFAIR`).
- `map_recoveries`: a base's value that grows by steps of 0 and that no rule reads.
- `G[0x3933c]`, `G[0x313c4]`, `G[0x69de2]` and `G[0x6578d]`: arrays between the named ones that no script reads.
- `EDITOR`'s, `MILITARY`'s and `BTL`'s own working cells, and the developers' (`DEBUGBTL`, `scene_label_asked`,
  `everything_open`).
