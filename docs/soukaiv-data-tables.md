# 蒼海のヴァルキュリア data tables (`*INIT`), the story and saved state

Canonical home for how 蒼海のヴァルキュリア (soukaiv, AGE 4.24J, a game of the Anastasia label) keeps its data. Names for the
cells that are understood live in [`vm-map/globals-soukaiv.toml`](../vm-map/globals-soukaiv.toml) (generated →
[`global-reference-soukaiv.md`](global-reference-soukaiv.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Scenes, flags and speakers are decimal, as the tables count them.

**How far this goes (2026-12-28).** All seven table scripts are read whole, and every array they fill has a name. The
story's order, its choices and what they lead to are read from the scripts that do it. "What is not decoded" lists the
rest.

The game is a novel about the submarine ジンクウィード and its captain ルツィア, one long story from 13 September to 1 October.
There is no patrol and no battle, as [蒼海の皇女たち](soukai-data-tables.md) has them; the same people made both games, and most
cells of the two do the same thing. So the tables are few: scenes, names, voices, the pages of information, and the
gallery. For the same reason the game has no entity declarations (`vm-map/entities-soukaiv.toml`): it has no records for
the site's database.

## The start

`SYSTEM4` is the first script:

1. It sets up the text layouts and reads the settings from the shared profile (`LOADCONFIG`), or writes their defaults on a
   first run (`INITCONFIG`, `settings_initialized`).
2. It maps the input actions and runs `INIT2`, which calls the seven table scripts and sets `layer_objects`.
3. It runs `LOGO`, once after the program starts, then `INIT` (`chapter_part`) and `TITLE`.
4. It loops while `system_mode` `G[0x0]` is 1: with no scene waiting it asks `SCJUMP` for the next one, marks it in
   `scenes_seen`, clears the picture unless `display_kept` is 1, and runs the scene's script.

`GAMESTART` runs `SCJUMP`, which finds scene 0. `SC0000` plays `PROLOGUE`, a movie of its own with a voice track, and at its
end `OP`. After the last scene `ED` runs, and `SC0600` ends the play: `SYSTEM4` begins again, at the title.

Nothing in the game leads to `DEBUGADV` and `DEBUGADV2`, two test scenes of the developers, nor to `SC0900`.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `SCINIT` | boot | the 54 scenes, with place, date and time |
| `CNINIT` | boot | the speakers: names, ranks, whose name it is, the picture in the history |
| `CVINIT` | boot | the groups of voices: whose they are, a sample, a colour |
| `CIINIT` | boot | the 14 characters of the information page |
| `VIINIT` | boot | its 135 terms |
| `CGINIT` | boot | the gallery's 516 pictures |
| `SPINIT` | boot | the 28 scenes the gallery can show again |
| `CIMES`, `VIMES` | on demand | the texts of the information pages, as code |
| `SCJUMP` | on demand | which scene comes next, as code |

**Saved or not.** A save keeps the integer globals below `0x1c96` and the string globals below `0xdd`: the flags and what the
choices left. The tables lie above, so a load has them as the game's files say. `scenes_seen`, `speakers_heard` and the
settings lie below too, but they live in the shared profile and are read from there.

**Tooling.** All from `age-reimpl/` with `--game soukaiv` ([the tools reference](tools-reference.md)): `init_image.py` runs
the scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `global_map.py` and
`story_flags.py` give the access of every global. `scjump_decode.py` finds nothing here: `SCJUMP` has no conditions of the
kind it reads ("The story").

## The scenes

`SCINIT` keys a scene by its number. A script holds up to ten: scene 105 is in `SC0100`, scene 523 in `SC0520`. It goes to
the part whose number is `scene_id` `G[0x2915]`.

| Scenes | Date |
|---|---|
| 0, 1 | 13 September |
| 100 to 105 | 14 and 15 September |
| 110, 111, 112, 114, 116, 117, 118 | 15 and 16 September |
| 200 to 205, 210, 212 | 16 and 17 September |
| 300 to 302, 310 to 312 | 17 and 18 September |
| 320, 321, 400, 401, 410 to 414 | 21 to 23 September |
| 500, 510, 511, 520, 522, 523 | 28 September |
| 600, 601 | the end, to 1 October |

`SCINIT` also has 113, 115, 119, 211, 415, 501, 521 and 609, which `SCJUMP` never leads to and whose scripts have no part for
them. Many scenes have no place or time; the cells are then empty. What sets `scene_id` also sets `scene_script_id` from `scene_scripts`,
and `scene_place`, `scene_date` and `scene_time`, which the plate at the upper left shows.

Each part begins with a note of the developers, ▼ and the scene's number and title: ▼G0104　狼とのランデブー. A line 【状況】 says
which way through a choice begins there. They are in the listings, and the quickest way to find a place.

## The speakers

A page sets `current_speaker` `G[0xfc5]`, an id of `CNINIT`, or -1 for nobody.

| Speakers | Who |
|---|---|
| 1 to 8 | ルツィア, マリノ, ターニャ, エルカ, ヴィーデ, ミニアム, カタリナ, ドナ |
| 9 to 13 | デイモン, トッシュ, マルク, グリーサス, ダーム |
| 101 to 113 | the same people + 100, while the player does not know the name yet |
| 201 to 206, 210 to 215 | people without a name of their own, such as crew |

`speaker_characters` leads from the name to the person: 101 to 1. The person decides the voice's switch and the colour of the line:
`voices_muted[character_voice_groups[speaker_characters[speaker]]]`. The thirteen characters are groups 0 to 12 in the order
above; group 13 is the men without a name and 14 the women (`speaker_is_woman`).

`speaker_name_style` `G[0x1c93]` lets the page show the full name (1) and the rank behind it (2).

## The story

The story has one order. `SCJUMP` goes through the scenes in the order of the table above and takes the first whose flag in
`story_flags` `G[0x21]` is not 1; a scene sets its flag at its first line, and at its end goes straight on into the next part of its script.
So nothing a player does changes which scene comes next. The choices change what happens inside the scenes:

| Cell | What | Where it counts |
|---|---|---|
| `mission_over_crew` `G[0x46d]` | +1 for a choice for the mission, -1 for one for the crew: one choice each in scenes 105, 300, 301, 310, 401 and 522, three in 212 | 202, 300, 301, 310, 311 and 523 |
| `took_the_detour` `G[0x409]` | scene 100: 迂回する or このまま進む | 100, 101 |
| `spoke_of_the_hull` `G[0x40a]` | an answer in scene 202 | 300 |
| `took_the_gun` `G[0x40d]` | scene 302: 銃を奪う | 302 |
| `stayed_hidden` `G[0x46f]` | scene 401: not 飛び出す | 410 |
| `surfaced_at_once` `G[0x471]` | scene 520: 浮上する | 520 |
| `miniam_alive` `G[0x46e]` | scene 523 | 523, 600, 601 |

**Scene 523 decides the end.** The ship has to be got out of a destroyer's way:

- 回避する with `mission_over_crew` above 0, or no answer in time with it above 0: the diesels are started and ミニアム dies.
- 回避する with it at 0 or below: everybody lives.
- このまま浮上！: a way of its own that leads back to the same end.
- No answer in time with it at 0 or below, or hesitating over the diesels: the ship sinks and the play is over (`SC0520@0x3cbed`).

`spoke_of_the_hull` is a slip of the game's: scene 300 asks for it and has a line for it, but the answer in scene 202 does not
set it. A mod can.

## A choice

- **`BUNKI`**: lines in a box, 28 times in the story. The caller fills `choice_texts`, `choice_values` and `choice_count`;
  the answer is in `choice_result`. `choice_time_limit` ends the choice by itself, with -1, after 4 or 5 seconds in the seven
  places that have one. It can put small letters over a word (`choice_notes`), which this game never asks for.
- **`SBUNKI`**: a question with buttons, which `SAVE` and `MENU` use: `question_text`, `question_labels`, `question_values`,
  `question_count`, `question_result`.

## What a scene shows

Every scene script has the same beginning and the same procedures at its end, so the scenes differ only in between. A
picture goes to a layer. `layer` and `next_picture` name what is to change, `transition_kind` and `transition_ms` how,
`position_x`, `position_y` and `picture_anchor` where; then `present_asked` shows it. A layer has three surfaces
(`layer_surfaces`), the old picture, the new one and what a change is made of, and may play a movie (`layer_movies`). Over it all lies a
cover of one colour (`cover_colour`, `cover_alpha`), which is how the picture goes dark. `SETTXT` draws `caption_lines` in the
middle of the picture, such as a date.

The strip at the window's right has six buttons: quick save, quick load, hide, skip, skip what was read, and auto
(`strip_button_lit`). The right button opens `MENU`.

## The information pages

`INFO`, from `MENU` or from Extra, has two pages. What they tell grows with what was seen in any play.

- **`INFOCH`**, the characters: an entry is shown once its person had a line (`speakers_heard`), before that as ？？？. It has
  up to ten pictures and eighteen lines of facts: full name, rank, post, country, birthday, sex, age, height, weight, blood
  type, measurements, birthplace, hobby, treasure, likes, dislikes, skill and voice actor. `CIMES` adds a text whose
  paragraphs ask for `scenes_seen`. Entries 13 and 14, ダーム・エグルンド and ジムゾ・フェラー, come with ルツィア.
- **`INFOVO`**, the terms: an entry is shown once one of up to three scenes was seen (`info_term_scenes` holds scene + 1). All
  but seven come with scene 0. `VIMES` has the texts.

## The settings

`CONFIG` is the game's own page. Most of what it sets is the engine's; these are the game's, in the shared profile:

| Cell | At first |
|---|---|
| `effects_skipped` `G[0x101f]` | 0 |
| `save_questions_shown` `G[0x4]` | 1 |
| `speaker_colours_on` `G[0x1c94]` | 1 |
| `speaker_name_style` `G[0x1c93]` | 0 |
| `window_colour` `G[0xb]` | `0x1c1e25` |
| `voices_muted` `G[0xbdc]`, 15 of them | 0 |

The switch of a voice can be used once its character had a line.

## The gallery

`ROOM`, Extra on the title, leads to the pictures (`CGMODE`), the scenes (`HMODE`), the music (`MMODE`) and the information.
`gallery_tabs` (1 to 5), `gallery_sets` and `gallery_positions` say where a picture stands, each from 1. 123 entries have a second
picture in `gallery_pictures[entry][1]`. `gallery_scenes[page][8]` are scripts. Whether a picture or a scene was seen is the engine's
to know, by the files it has opened. The first scene, `SP0900`, can always be opened: it is the extra of the game's trial
version, a walk through the ship.

## Saved state

`SAVE` has 100 slots on ten pages. A slot's title (`chapter_part` and `chapter_title`) and its line of text are in the shared
profile too (`save_titles`, `save_texts`), and the page shows a slot by them. The strip's quick save is slot 100. There is no
automatic save.

| In a save | In the shared profile |
|---|---|
| the scene's script and the page it was on, by the engine | the settings |
| `story_flags` and what the choices left | `scenes_seen`, `speakers_heard` |
| `chapter_part`, `chapter_title`, `scene_place`, `scene_date`, `scene_time` | `save_titles`, `save_texts`, `save_page` |
| the pictures, movies and sounds of the scene | |

## What is not decoded

- `G[0x1ce1]` with its array `G[0x1ce2]`, and `G[0x1cef]`: every scene asks for them, and nothing sets them. They look like a
  second way to change several layers at once that this game does not use.
- The numbers of `transition_kind`, `pattern_kind` and `picture_anchor` beyond the common ones.
