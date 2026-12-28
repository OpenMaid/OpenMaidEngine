# みんな大好き子づくりばんちょう data tables (`*INIT`), the battles, the town map, the story and saved state

Canonical home for how みんな大好き子づくりばんちょう (kozukuri, AGE 3.35E, a game of the Anastasia label) keeps its data. Names
for the cells that are understood live in [`vm-map/globals-kozukuri.toml`](../vm-map/globals-kozukuri.toml) (generated →
[`global-reference-kozukuri.md`](global-reference-kozukuri.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Sections, flags, units, places, items and skills are decimal, as the
tables count them.

**How far this goes (2026-12-28).** Every array the table scripts fill has a name. What the town map, the hero's home and a
battle do with them is read from the scripts that use them. "What is not decoded" at the end lists the rest. The offsets are
those of the installed files, version 1.01 with the three appends.

The game is a story told in sections. Between them the player chooses a place on a town map, and most places lead to a battle
in which units push each other about until one falls. The points a battle gives are spent at home, on training and on the
people who have joined. The tables have the form of the other games': one array per field, ids as the index.

## The start

`SYSTEM3` is the first script:

1. On a first run it stores the settings' defaults in the shared profile (`INITCONFIG`, `settings_initialized`); later it
   reads them (`LOADCONFIG`). It maps the keys and the pad.
2. It runs `INIT2`, which calls the 23 table scripts, and then each append's `AUTORUN`.
3. It shows `LOGO` and the opening movie (`OP`), once after the program starts, then `INIT` and `TITLE`.
4. It loops over `system_mode` `G[0x0]`: 1 a scene, 2 the town map (`ALLMAP`), 4 a battle (`BTL`), 5 the hero's home
   (`HOME`). Any other number stops the game with 不正な実行モード. After each it runs `CHECKCHSTATE`.

In mode 1 it takes `section_scripts[story_section]`, marks the section in `sections_seen` and runs it. Several sections can share a
script, which looks at `story_section` itself.

**The appends.** Three packages add a girl, her child, a place with three battles, a talk and the scenes: 1 シルフィエッタ, 2 ロボ子,
3 乙姫 萌子. Each has a copy of every table script that writes rows only it has, and its `AUTORUN` runs those copies. It
also sets four things the main game sets in `SKINIT2`, `MPINIT2` and `INIT2`: the scripts of its two skills, the opening of its
third battle, and its talk under the extras (`extra_scripts`). `appends_loaded` has a bit for each, and a save slot
remembers them.

**A play after a won one.** `GAMECLEAR` sets `game_cleared` and stores the points, the units, their fights, their training and what
was spent on them. `GAMESTART` asks for the difficulty, and then offers four things: the extra scenario (flag 999), the points, the
units with their training, and what was spent on them. A unit taken over does not join before the story lets it
(`unit_states` bit 16).

**The extras.** `ROOM` opens the pictures and scenes seen (`HMODE`), the music (`MMODE`), the staff's comments (`STAFF`) and the
extra talks (`HOSOKU`).

## Where the data is

All of it is filled at the start.

| Script | Holds | Rows |
|---|---|---|
| `AMINIT` | the places of the town map | 22, by place |
| `MPINIT`, `MPINIT2` | the battles, and the scripts that open them | 62, by place x 5 + 1 to 5 |
| `ESINIT`, `ISINIT` | a battle's enemies and items | by the number `MPINIT` names |
| `EBINIT`, `EBINIT2` | the units | 193, by unit |
| `TRINIT` | what `HOME` needs of a unit | 30, by unit |
| `SKINIT`, `SKINIT2` | the skills, and their scripts | 36, by skill |
| `ITINIT` | the items | 48, by item |
| `LAINIT`, `OBINIT` | the kinds of ground and the objects of a field | by kind |
| `SCINIT` | the sections of the story | 367, by section |
| `CAINIT`, `CAINIT2`, `EMINIT` | the portraits that move, where they stand, the speech balloons | 261 and 25 |
| `BTANINIT`, `BTANINIT2` | the clips and animations of the skills | 33 and 18 |
| `CGINIT`, `SPINIT`, `VAINIT`, `OPINIT` | the gallery, the page of voices, the help | |

The field of a battle is not in a table: `map_scripts` names a script `MP…`, which places the units and the objects and names a
second one, `FL…`, with the pictures and the grounds.

**Saved or not.** A save keeps the integer globals below `0x2355` and the string globals below `0x67`. What a play has lies
there, and so do the pairs of a battle and what a scene shows. The tables lie above, so a load has them as the game's files
say. What a battle has reached lies above as well; the game does not let the player save in one.

**Tooling.** All from `age-reimpl/` with `--game kozukuri` ([the tools reference](tools-reference.md)): `init_image.py` runs
the scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out, with the appends as layers;
`global_map.py` and `story_flags.py` give the access of every global.

## The story

`story_section` `G[0xbfc0]` is the section to show, and `story_flags` `G[0x78d]` has a flag for each: flag s is 1 once section s
was shown. A table names a flag, and often a section, by its number + 1, because 0 there stands for none.

**What leads to a section** is `section_kinds`:

| Kind | Sections | When |
|---|---|---|
| 1 | 0 to 2, 34, 44 … 114, 120 to 125, 130 … 150, 200 to 224 | before the town map |
| 2 | 132, 142, 152, 500 to 523, 1000 to 1149 | on going home |
| 3 | 133, 143, 153, 270 to 278 | a visit at home that leads to a child |
| 4 | 10, 134 to 157, 300 to 482 | a place, another section or a battle names it |
| 5 | 30 to 33, 40 to 43 … 110 to 113, 530 to 538 | a talk at home |
| 6 | 35, 45 … 115, 131, 141, 151 | after the town map, about a child |
| 7 | 250 to 259, 261 | the places of the ending's map |

- **Kinds 1 and 2** are found by `SCJUMP`, for `scene_search_kind`. It does not read `SCINIT`: their conditions are written out in its
  code, one after another, and the first that holds is taken. The ones from 1000 on come up five times in a hundred each. A new
  section of these kinds therefore needs a change in `SCJUMP`.
- **Kinds 5, 6 and 7** are found by `CHECKSCCOND`, which `HOME` (5) and `ALLMAP` (6, 7) run for each section in turn. It reads the row: up to
  eight flags needed and four that must not be set, a chance, places won, points, children, units that have to be there, and for
  `section_units` the affection and the battles.
- `BTL` sets the section after a battle: `section_after_win` and `section_after_loss`, which the scene before it may have set, or
  `map_sections`. -1 asks whether to try the battle again (`CONTINUE`), from the save `BTL` made as it began.

**Flags that are no section** (`SETADVFLAG` works out most of them):

| Flag | Meaning |
|---|---|
| 900 | a battle was lost once |
| 901 | the play began after a won one |
| 902, 903 | exactly one, or exactly two, of the first three rival schools are beaten, and the event that belongs to it is not done |
| 906 | a place was chosen since the last map |
| 907 to 914, 919 | the child is there |
| 915 | any child is |
| 916, 917, 918 | the difficulty |
| 999 | the extra scenario is on |

## The town map

`ALLMAP` first looks for a section of kind 1 and, once a place was chosen (flag 906), of kind 6. Then it draws the 22 places. A place is shown when its `place_shown_flags` are set and
none of its `place_hidden_flags`; something happens there when the same holds for `place_open_flags` and `place_closed_flags`
and it has the points, children and places won that the row asks for. `place_won_flags` says when it counts as won.

Choosing one sets `place_chosen`, flag 906, and the section `place_sections`. Place 1, the hero's home, sets mode 5 instead. A battle's id is
`battle_map` = place x 5 + `place_level`; the scene before it sets the level. The stars of a place are `place_stars` halves.

| Place | Name | Place | Name |
|---|---|---|---|
| 1 | 馬浪宅, the home | 12 | 私立ボディービル学園 |
| 2 | 私立刀隠学園 | 13 | 水天宮神社 |
| 3 | 私立御坂学園 | 14 | 運河　西側 |
| 4 | 私立萩月学園 | 15 | 市役所 |
| 5 | 私立成心学園 | 16 | 商店街 |
| 6 | 私立背徳学園 | 17 | 運河　東側 |
| 7 | 港の倉庫 | 18 | 格技場, to win points |
| 8 | 私立浩蕩学園 | 19 | スポーツジム, to win points |
| 9 | アルプス酪農学園 | 20 | たるたる国際学園 (append 1) |
| 10 | 聖ソフィーネ天空魔術学園 | 21 | たるたる士官学園 (append 2) |
| 11 | 子宝の湯 | 22 | アイドル養成学園 (append 3) |

In the ending (`ending_map`) the places lead to the sections of kind 7. ALLMAP saves by itself when `autosave_wanted` is set.

## What a play has

- `money` `G[0x10f8]`: 番長ポイント, 0 to 999.
- `unit_states` `G[0x115f]`, by unit: bit 0 its name is known, so the message window shows it, bit 1 it has joined, bit 2 it is away, bit 16 a new play has taken it over and it has
  not joined yet. `SETCHSTATE` sets a bit for a scene and counts `allies` and `children` again; units 50 and 61 are not counted as children. `CHECKCHSTATE` brings a unit back
  once flag `home_flags[2]` is set, and takes units that are not there out of the pairs.
- `unit_money_spent` and `unit_affections`: the affection is the points spent x 100 / `unit_affection_costs`, at most 100.
- `unit_gain_levels`, `unit_brake_levels`, `unit_speed_levels`, `unit_weight_levels`: a unit's training.
- `unit_fights`: the battles it was taken into.

## At home

`HOME` spends points. `home_mode` says on what:

- **Training** (bit 0). A step of 気合, 制動, 速度 or 重量 costs `unit_gain_prices` and so on, 5 for the first step and usually 5 more for each
  after it. It adds 1 to the value in a battle. `unit_gain_limits` and the others end it, at 1 to 10 steps.
- **A visit that leads to a child** (bit 1). It costs nothing or as many points as the player adds, runs section `home_flags[0]` and
  then the battle of place 50. The affection picks which of its five: below 25, 50, 75, 100, and 100. Once it is won, the
  unit is away, and section `home_flags[1]` follows on.
- **A talk** (bit 2). Points raise the affection, and `CHECKSCCOND` looks for a talk with the unit, which asks for an affection of 1, 40, 70 or 100.

A child belongs to one of the people: `unit_partners` has the child at the parent.

## The units

| Units | Who |
|---|---|
| 1 to 11, 20 to 32 | the hero 馬浪　貴劉 and the people who can join: 14 of them have a figure |
| 33 to 49 | names that only speak |
| 50 to 62, 70 to 72 | the children |
| 101 to 294 | enemies, and what is thrown, pushed or protected in a battle (`unit_kinds`) |

Five numbers make a unit: 根性 (`unit_guts`), the size of its gauge; 気合 (`unit_gains`), what a collision adds to it; 制動
(`unit_brakes`), how fast it stops; 速度 (`unit_speeds`) and 重量 (`unit_weights`). `unit_points` is what an enemy's fall gives, or
what taking a unit into a battle costs. A child's numbers are added to those of the one it goes with.

An enemy has a routine and a rule for its skill for each difficulty (`unit_routines`, `unit_skill_routines`). The routines, 1 to 14, are
lists in `BTL`'s own code: steps such as running at the player, following the leader, turning at random, going to a waypoint or back to where it began.

## A battle

`SETORDER` asks for up to five pairs of a fighter and a child (`party_fighters`, `party_partners`). They fight one after another. Some places
have a fixed fighter (`place_fighters`). `BTL` then shows `VERSUS`, the opening of the field (`map_openings`) and
`READYGO`.

**Moving.** The player's unit runs towards the cursor, or by the keys, up to its 速度, and stops by its 制動. A unit's movement is a sum of parts: its
own running, what a collision gave, what a wall gave, what a skill or a blast gave, and what the ground pushes.

**A collision** of two units pushes both by their weights and speeds. Each adds its own 気合 to its gauge, up to 根性. The gauge then stays full for
根性 x 10 milliseconds (at a `battle_speed` of 60) and falls to 0. While it is full:

- 重量 and 制動 are a fifth higher,
- the unit can use its skill, once, which empties the gauge,
- the skill of its child works by itself.

**A fall.** A unit whose middle is over a hole falls, and the next pair comes in. An enemy's fall gives its `unit_points`.

**How it is won and lost.** `map_win_rules` has up to three rules, and any of them wins:

| Rule | Won when | Rule | Won when |
|---|---|---|---|
| 1 | every enemy has fallen; bystanders do not count | 6 | a ball is pushed into its goal |
| 2 | the time runs out | 7 | every leader has fallen (`unit_leaders`) |
| 3 | the player has done `laps_asked` laps | 8 | no item is left |
| 4 | the player reaches the goal | 9 | every object of kind 60 is broken |
| 5 | the player is nearest to a point when the time runs out | 10 | unit 241 reaches the goal |

`map_loss_rules`: 1 the time runs out, 2 every pair has fallen, 3 an enemy has done the laps.

**The points** (`RESULT`): the enemies' + `map_rewards` + 3 for each child + the seconds left, less `unit_points` of each fighter that was taken along, and never below 0.

**The difficulty** picks the number of enemies (`enemy_set_counts`) and their routines. In 簡単, enemies have two thirds of their
重量 and 速度. The lower it is, the longer an enemy waits after a push before it runs again.

## The field

`MP…` sets, for the units, `start_x`, `start_y` and `start_directions`, the player's first; for the objects `object_kinds`, `object_x`, `object_y` and
`object_layers`; and `goal_x`, `goal_y` and `laps_asked` where a rule needs them. `FL…` sets the pictures, the grounds, each a polygon
(`ground_corners_x`, `ground_corners_y`) with its kind, the places where items appear, and the waypoints.

A kind of ground (`LAINIT`) changes the four numbers of who stands on it in per cent, or pushes it:

| Kind | Effect |
|---|---|
| 1 | a hole |
| 5 to 8 | slippery: 制動 and 重量 -80 %, 速度 +100 %, a push to one side |
| 10 to 17 | one number 50 % lower or higher |
| 18, 19, 20 | mixtures |
| 30 to 38 | a push; from 34 on it takes the place of the unit's own running |
| 51 to 54 | walls a unit bounces off: 51, 53 and 54 keep it out, 52 keeps it in (`ground_walls`); 54 throws it back half as hard |
| 55, 58 | the goal, and the goal of a ball |
| 56, 57 | the two marks of a lap |

An object (`OBINIT`) is a circle with a weight, 0 for one that does not move, and `object_hits` it bears before it breaks.

## The items

`item_targets` says whom an item works on: the one who takes it, or every unit on the field. An item appears at a free place of the field every `map_item_seconds`, unless `item_set_empty_chances` keeps the place empty. Whoever touches it takes it.

| Items | Effect |
|---|---|
| 1 to 6, 7 to 12 | the gauge 10 to 100 % of 根性 up, or down |
| 13 to 15, 16 to 18 | 気合 up, or down, for 5 seconds, like the ones below up to 36 |
| 19 to 21, 22 to 24 | 速度 up, or down |
| 25 to 27, 28 to 30 | 制動 up, or down |
| 31 to 33, 34 to 36 | 重量 up, or down |
| 37 to 41 | 5 to 25 points |
| 42, 43 | every number of every unit up, or down |
| 44 to 48 | a blast that pushes everybody near it away |

A unit has one lasting item at a time.

## The skills

`skill_scripts` names two scripts: the second, `SK1…`, puts the units in reach into `skill_targets`, and the first, `SK0…`, does the
work after `ANIME` has shown the cut-in and the animation.

| Skill | What it does | Skill | What it does |
|---|---|---|---|
| 1 | 貴劉's own is his child's parent's | 11 | stops all in a square |
| 2 | sweeps two rows to the sides | 12, 14, 15 | throws those in a circle away |
| 3, 9 | throws those in a circle away | 13, 19, 20 | the same, and the user falls |
| 4 | empties the gauges on the screen and stuns | 16 | draws those in a circle in |
| 5 | pushes those in a circle out and stuns | 17 | removes those above and below |
| 6 | rams the nearest enemy | 18 | one of several at random |
| 7 | a leap ahead | | |
| 8 | throws those in a cross away | | |
| 10 | makes the circles of all on the screen larger for a moment | | |

A child's skill works by itself while the gauge is full, and `BTL` knows it by its id:

| Skill | What it does | Skill | What it does |
|---|---|---|---|
| 51 | 制動 x 2 | 59 | drops a blast every second |
| 52 | draws everything on the field towards it | 60 | the same as 52, stronger |
| 53 | leaves an image behind that the enemies go for | 61 | the enemies' 気合 a quarter |
| 54 | 重量 half as much again | 62 | the time stands still |
| 55 | halves the others' 速度 | 63 | the gauge stays full twice as long |
| 56 | the unit's circle 50 larger | 64 | no skill touches the unit |
| 57 | 速度 half as much again | 65 | halves the others' 重量 |
| 58 | sticks to the nearest enemy, which cannot run then | 66 | the enemies do not see the unit |

## What a scene shows

`background_kind` picks what lies behind: the place, the event picture, black or white. Up to three pictures lie on it
(`inset_…`), and up to four portraits stand before it, each cell with one element for each place. A portrait blinks, moves its mouth while
its voice plays, and can carry a speech balloon. `SETCA` copies the eyes and the mouth of a portrait from `CAINIT`'s row, `SETEM` a balloon from
`EMINIT`'s, and `FANIME` runs them. `SLIDECA`, `SLIDEEC` and `ECA01` to `ECA08` move what is shown. `RELOAD` brings it all back after a load.

**A question** is put into `choice_texts` and `choice_values`; `BUNKI` shows it and leaves the answer in `choice_result`.

## The settings

The game has a page of options of its own (`CONFIG`) with 67 entries of help (`help_texts`). It keeps the game's own settings in the
shared profile: questions, fades, balloons, the place's name, the window's colour, and for a battle the control, the speed, the
displays, the cut-ins and the frames a second. Volumes, message speed and auto are the engine's.

## Saved state

`SAVE` has twelve pages of five slots: ten for the player and two for the automatic saves, slots 51 to 60. Save 0 is the one `BTL`
makes for a second try. At a save it writes what a slot shows into the shared profile (`slot_…`).

| In a save | In the shared profile |
|---|---|
| the scene and its page, by the engine | the settings |
| `story_flags`, `system_mode`'s place in the loop | what a slot shows, `save_page`, `autosave_next` |
| `money`, `unit_states`, `unit_affections`, the training, `unit_fights` | `game_cleared`, `carry_over_stored` and what `GAMECLEAR` stored |
| `place_chosen`, `place_level`, `battle_map`, the pairs, `difficulty` | what was seen: sections, pictures, scenes, units, voices |
| what the scene shows | |

A mod that changes a table changes a running play too, because no table's value is copied into a save.

## What is not decoded

- The steps of the 14 routines one by one, and the four rules for an enemy's skill: they are lists in `BTL`'s code.
- What each story flag means beyond the section it stands for.
- `choice_flags` and `question_flags` bit by bit.
- `test_labels`, `test_sections` and `test_titles`: the developers' list, which one test script reads.
