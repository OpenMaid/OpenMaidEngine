# 蒼海の皇女たち data tables (`*INIT`), the patrols, the battles and saved state

Canonical home for how 蒼海の皇女たち (soukai, AGE 4.14A, a game of the Anastasia label) keeps its data. Names for the
cells that are understood live in [`vm-map/globals-soukai.toml`](../vm-map/globals-soukai.toml) (generated →
[`global-reference-soukai.md`](global-reference-soukai.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Scenes, flags, battles and speakers are decimal, as the tables count
them.

**How far this goes (2026-12-28).** All four table scripts are read whole, and every array they fill has a name. What the
story, the patrols and the battles do is read from the scripts that do it. "What is not decoded" lists the rest.

The game is a novel about a submarine, the ウルディアーナ, with two kinds of play between its scenes: a patrol, a map on
which the captain picks a place to visit, and a battle, in which the captain gives one command at a time. There are no items, no
units and no money. So the tables are few: scenes, names, and the gallery. The battles are not a table but
one script, `BTJUMP`, of 1,693 branches. For the same reason the game has no entity declarations
(`vm-map/entities-soukai.toml`): it has no records for the site's database.

## The start

`SYSTEM4` is the first script:

1. It sets up the text layouts and reads the settings from the shared profile (`LOADCONFIG`), or writes their defaults on a
   first run (`INITCONFIG`, `settings_initialized`).
2. It maps the ten input actions and runs `INIT2`, which calls the four table scripts and sets `layer_objects` and
   `character_voice_groups`.
3. It shows `LOGO`, once after the program starts, then runs `INIT` (`chapter_part` 序章) and `TITLE`.
4. It loops over `system_mode` `G[0x0]`: 1 a scene, 2 a patrol's scene, 4 a battle's next step (`BTL`).

`GAMESTART` sets `story_search_kind` 1 and runs `SCJUMP`, which finds scene 100.

`DEBUGADV`, `DEBUGADV2` and `BENCHMARK` are the developers' own: two test scenes and a measurement. Only the developers' menu in
`TITLE` leads to them, and that stands behind the exit, where
nothing reaches it. A mod can open it ([the modding guide](modding/games/soukai.md), "The debug menu").

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `SCINIT` | boot | the scenes: 172 of the story and the patrols, with place, date and time, and 523 of the battles |
| `CNINIT` | boot | the speakers: names, whose name it is, the picture in the history |
| `CGINIT` | boot | the gallery's 472 pictures |
| `SPINIT` | boot | the scenes the gallery can show again |
| `SCJUMP` | on demand | which scene comes next, as code |
| `BTJUMP` | on demand | the battles, as code |

**Saved or not.** A save keeps the integer globals below `0x18ac` and the string globals below `0xd3`: flags, affections,
the state of a patrol and of a battle. The tables lie above, so a load has them as the game's files say.

**Tooling.** All from `age-reimpl/` with `--game soukai` ([the tools reference](tools-reference.md)): `init_image.py` runs
the scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `scjump_decode.py`,
`global_map.py` and `story_flags.py` give the story's conditions and the access of every global.

## The scenes

`SCINIT` keys a scene by its number:

| Scenes | What | Holds |
|---|---|---|
| 100 to 439 | the story | script, kind 1 or, for 14 of them, 3, place, date, time |
| 700 to 752 | what a patrol leads to | the same, kind 2 or 3, and the people the map shows |
| 800 to 813 | the same, to look at only: `SCJUMP` leads to none of them | the same |
| 1040 to 1999 | what a battle shows | the script only |

A script holds ten scenes: scene 105 is in `SC0100`, scene 1312 in `SC1310`. It goes to the part whose number is `scene_id`
`G[0x24b4]`. The scripts named `SP…` are scenes a part calls. What sets `scene_id` also sets `scene_script_id` from
`scene_scripts`, and for a number below 1000 `scene_place`, `scene_date` and `scene_time`, which the plate at the upper left shows.

`scene_kinds` and the array's room above 1999 are used by nothing.

Each part begins with a note of the developers, ▼ and the scene's number, and for a battle scene what it is for:
▼G1295　状況１　終了　先制攻撃. They are in the listings, and the quickest way to find a scene.

## The speakers

A page sets `current_speaker` `G[0xfc5]`, an id of `CNINIT`, or -1 for nobody.

| Speakers | Who |
|---|---|
| 1 | アアル, the captain |
| 2 to 6 | スティア, リノ, ヴィル, ルアッカ, サフィーヌ |
| 9 to 20 | メリーカ, ドミニク, リリ, ラーニ, ウルリケ, ヴァーニャ, フェラー, ベルクレイン, パウラ, グリーサス, モイア, クレメンス |
| 21 to 24 | ブークハイン, ハイント, the father, a ship's captain |
| 52 to 73 | the same people + 50, while the player does not know the name yet |
| 99 to 121 | people without a name of their own, such as crew |

`speaker_characters` leads from the name to the person: 52 to 2. A voice is silenced by the person:
`voices_muted[character_voice_groups[speaker_characters[speaker]]]`. The thirteen groups are スティア 1, リノ 2, サフィーヌ 3,
メリーカ 4, ウルリケ 5, ラーニ 6, ルアッカ 7, ヴィル 8, リリ 9, ドミニク 10, ヴァーニャ 11, モイア 12 and パウラ 13; group 0
is everybody else.

## The story

`story_flags` `G[0x21]` holds 2,000. Flag n, from 100 up, is set once scene n was shown. The scenes set the low ones:
choices (10 to 13, 32, 41 to 45, 54, 55), and 60 to 69, which describe a battle's enemy for the scenes several battles
share. Flag 69 turns the battle's display around, for an enemy on the other side.

`SCJUMP` looks for the next scene. It goes through its conditions in order and takes the first that holds. `story_search_kind`
says which part of it:

- **1, the story.** Scene n follows once its predecessor's flag is set and its own is not. After a battle the flag of the
  battle's last scene decides (the table below), after a chapter also the choices.
- **2 and 3, a place of a patrol** (`patrol_place`), on board or in the quarters. A place has a scene if the flags, and
  often an affection, allow one.

The last scenes, 418 to 423 and 430 to 435, belong to one woman each: スティア, リノ, サフィーヌ, メリーカ, ラーニ and
ウルリケ by the flags of her earlier scenes; 424 and 436 are the ones without.

**The affections** are six cells, `affection_stia` `G[0x1030]`, `_rino`, `_safine`, `_merika`, `_rani` and `_ulrike`,
0 to 99. A choice adds to them, and so can a branch of a battle. The patrols ask for 2 to 9.

## The patrol

A scene that leads to one sets `patrol_kind` (1 on board, ten places; 2 the quarters, fifteen), `patrol_rounds` (how many
places may be seen, 0 for no limit) and `patrol_rounds_done` 0, and runs `PATROL`. That keeps the chapter's title, place, date and
time, and loops over `MAP` and the scene chosen until `patrol_over` is set. `MAP` asks `SCJUMP` about every place first, so it can show
who is where (`scene_patrol_people`) and dim the places without a scene. The map's own conditions are in `SCJUMP`. Each visit adds one to `patrol_rounds_done`. Scene 709,
見回りをしない, ends the patrol. `PATROL` then puts the four strings back.

## A battle

A scene begins one by clearing `battle_flags`, `battle_situation` and the numbers below, setting `battle` `G[0x1804]`, and
setting `system_mode` 4. From then on `SYSTEM4` runs `BTL` and a battle scene in turn, until a branch leads out.

| Cell | What | Range |
|---|---|---|
| `battle_situation` `G[0x1807]` | five numbers each battle uses in its own way; mostly the first says what the enemy does, and the second what the ship did last | |
| `battle_turn` `G[0x180c]` | turns passed; most commands take one, a few 2, 3 or 5 | many battles end at 20 to 30 |
| `battle_success` `G[0x180d]` | how far the aim is reached: hits, or how long the enemy was followed | |
| `battle_alert` `G[0x180e]` | how much the enemy has noticed | |
| `ship_depth` `G[0x180f]` | 50 metres each | 0 to 5; at 4 and 5 the hull may take damage |
| `enemy_range` `G[0x1810]` | 500 metres each | |
| `ship_damage` `G[0x1811]` | | lost at 5 |

**A step.** `BTL` asks `BTJUMP` up to four questions, one after the other, and stops at the first that leads to a scene:

1. Is the battle over (`battle_step` 10)?
2. What does the passing of the turn bring (11)? This one is left out if it or the enemy was judged already.
3. What does the enemy do (12)?
4. What does the command do (0 to 8), if one was given?

`battle_step_bits` remembers what was judged between the scenes. If nothing fits at all, the battle is stopped by force and
条件を満たすイベントが存在しません is noted for the developers.

**A branch** of `BTJUMP` asks for the battle, the step and any of the numbers above, `battle_flags`, `story_flags` or an
affection; some also draw a number from 0 to 99. The first that fits sets one of `battle_flags` (fifty for each command, from
50 × command; from 501 for the turn; from 601 for the enemy), the scene, and the effects:

| Effects | Do |
|---|---|
| `effect_changes` `G[0x1813][6]` | are added to the turn, success, alert, depth, range and damage |
| `effect_situation` `G[0x1819][5]` | replace `battle_situation`, where they are not 0 |
| `effect_clock_speed` `G[0x181e]` | replaces `battle_clock_speed`, unless 0 |
| `effect_flags_set`, `effect_flags_cleared` | two flags each; 2000 + n is flag n of `battle_flags` |
| `effect_affections` `G[0x1823][6]` | are added to the affections of スティア, リノ, サフィーヌ, メリーカ, ウルリケ, ラーニ |

`SYSTEM4` applies them right before it runs the battle's scene, and clears all of them.

**A command.** A battle scene that sets `command_asked` runs `BBUNKI`: 浮上 (surface), 潜航 (dive), 潜伏 (lie still), 移動・旋回 (move),
後退 (back), 魚雷 (torpedo), 砲撃 (gun) and 通信 (radio), 1 to 8. It first runs `BTJUMP` with `command_windows_asked`, which fills
`command_windows` with the earliest and latest millisecond at which each command has a branch; the others are dimmed. Then
a clock runs at `battle_clock_speed` tenths of real time. The answer is `command_chosen`, and the right button or the end of the last
window gives 0, no command. A branch may ask for its own window of time, so the same command can do something else later.

**The battles and what follows.** Where a cell of the last column is empty, the
battle's last scene or `SCJUMP`'s order leads on without a flag of its own.

| Battle | Begins in | Branches | Ends in | The story goes on with |
|---|---|---|---|---|
| 100, the exercise | `SC0100` | 12 | 1081 | 102 |
| 110 | `SC0100` | 70 | 1295; 1296; 1297, 1298 | 107; 106; 105 |
| 111 | `SC0100` | 91 | 1398; 1399 | 109; 108 |
| 112 | `SC0100` | 115 | 1448, 1449 | 110 |
| 120 | `SC0110` | 64 | 1495; 1496, 1497; 1498, 1499 | 115; 114; 113 |
| 130 | `SC0110` | 125 | 1546, 1548, 1549 | 117 |
| 210 | `SC0200` | 74 | 1597, 1598, 1599 | |
| 220 | `SC0200`, `SC0210` | 163 | 1648; 1649 | 212; 213 |
| 230 | `SC0200`, `SC0210` | 151 | 1697; 1698, 1699 | 214; 213 |
| 240 | `SC0210` | 134 | 1797; 1798; 1799 | 220; 221; 222 |
| 300 | `SC0300` | 138 | 1846; 1848 | 305; 306 |
| 310 | `SC0310`, `SC0320` | 120 | 1898, 1899 | 321 |
| 400 | `SC0410` | 202 | 1999 | |
| 410 | `SC0410` | 234 | 1099, or 416 at damage 5 | |

The battle is lost, and the play over, when the damage reaches 5: with 1294 where the water's pressure did it, and with 1299
where the enemy did (1796 in battle 240, 1845 in 300). Only battle 410 goes on, with scene 416.

## A choice

- **`BUNKI`**: lines in a box. The caller fills `choice_texts`, `choice_values` and `choice_count`; the answer is in
  `choice_result`. With bit 4 of `choice_options` the right button gives the last answer. `choice_time_limit` ends the
  choice by itself, with -1, and `choice_notes` puts small letters over a word.
- **`SBUNKI`**: a question with buttons, which `SAVE` uses: `question_text`, `question_labels`, `question_values`,
  `question_count`, `question_result`.

## What a scene shows

Every scene script has the same beginning and the same procedures at its end, so the scenes differ only in between. A
picture goes to a layer: 0 and 1 the background or an event picture, 11 to 16 the portraits. `layer` and `next_picture` name what is to
change, `transition_kind` and `transition_ms` how, `position_x`, `position_y` and `picture_anchor` where; then
`present_asked` shows it. A layer has three surfaces (`layer_surfaces`), the old picture, the new one and what a change is made of, and
may play a movie (`layer_movies`).

The strip under the window has eight buttons: save, load, skip, auto, history, options, hide and pin
(`strip_buttons_enabled`).

## The settings

`CONFIG` is the game's own page. Most of what it sets is the engine's; these are the game's, in the shared profile:

| Cell | At first |
|---|---|
| `effects_skipped` `G[0x101f]` | 0 |
| `save_questions_shown` `G[0x4]` | 1 |
| `skip_read_only` `G[0x102a]` | 1 |
| `window_colour` `G[0xb]` | `0x1c1e25` |
| `voices_muted` `G[0xbdc]`, 14 of them | 0 |
| `strip_pinned` `G[0x102b]` | 0 |

`INITCONFIG` does not store the last one; it is 0 because nothing has been stored.

## The gallery

`ROOM`, Extra on the title, leads to the pictures and scenes (`HMODE`) and the music (`MMODE`). `gallery_tabs`, `gallery_sets` and
`gallery_positions` say where a picture stands, each from 1. `gallery_pictures[entry][1]` is a small picture `SAVE` shows
in a slot in place of the picture on the screen. `gallery_scenes[tab][4]` are scripts. Whether a picture was seen is the engine's to
know, by the pictures it has loaded.

## Saved state

`SAVE` has 50 slots on five pages of ten, and ten more for the automatic saves, 51 to 60, which a scene makes at a choice and
which go round (`autosave_next`). A slot's title (`chapter_part` and `chapter_title`) and its line of text are in the
shared profile too (`save_titles`, `save_texts`), and the page shows a slot by them.

| In a save | In the shared profile |
|---|---|
| the scene's script and the page it was on, by the engine | the settings |
| `story_flags`, `battle_flags`, the affections | `save_titles`, `save_texts`, `save_page`, `autosave_next` |
| the state of the patrol and of the battle; the strip's save button is off during a battle | |
| `chapter_part`, `chapter_title`, `scene_place`, `scene_date`, `scene_time` | |
| the pictures, movies and sounds of the scene | |

## What is not decoded

- What `battle_situation` means in each battle, number by number: `BTJUMP` and the battle's scenes say it only by what
  they show.
- `affection_unused` `G[0x104e]`: `SC0320` asks for it once, nothing sets it.
- What most of the choice flags below 100 stand for in the story.
- The numbers of `transition_kind` and `picture_anchor` beyond the common ones.
