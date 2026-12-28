# 魔法が世界を救います！ data tables (`*INIT`), the battles, the training and saved state

Canonical home for how 魔法が世界を救います！ (mahosuku, AGE 3.32A, a game of the Anastasia label) keeps its data. Names for
the cells that are understood live in [`vm-map/globals-mahosuku.toml`](../vm-map/globals-mahosuku.toml) (generated →
[`global-reference-mahosuku.md`](global-reference-mahosuku.md)). `G[…]` is an integer global and `GS[…]` a string global, in
hex; `SCRIPT@0x…` is the offset the listings show. Sections, flags, items, combatants and routines are decimal, as the
tables count them.

**How far this goes (2026-12-27).** Every array the table scripts fill has a name. What a battle, the training and the
items do with them is read from the scripts that use them. "What is not decoded" at the end lists the rest. The offsets are
those of the installed files, version 1.01.

The game is a novel in fifteen parts. Between scenes フローラ, a mage, trains her three colours, and she fights battles
against 20 enemies: she picks a colour, stakes one to three stars of it and stops a roulette. There is no map and no money. The tables
have the form of the other games': one array per field, ids as the index.

## The start

`SYSTEM3` is the first script:

1. It sets up the text boxes, and reads the settings from the shared profile, or writes their defaults on a first run
   (`settings_initialized`).
2. It maps the keys and runs `INIT2`, which calls the seven table scripts.
3. It shows `LOGO` and the opening movie (`OP`), once after the program starts, then runs `INIT` and `TITLE`. `LOGO` picks
   one of nine films at random, of those whose picture was seen. `TITLE` shows `OP` again when it is left alone.
4. It loops over `system_mode` `G[0x0]`: 1 a chapter, 4 a battle (`BTL`), 5 the training (`TRAIN`). Any other number stops
   the game with 不正な実行モード. `BTL` and `TRAIN` set 1 as they end.

`INIT` sets what a new play begins with: フローラ's levels from combatant 1's (3, 3, 3), and items 1, 2, 5 and 17 through
`ADDITEM`. `TITLE` leads to `GAMESTART`, the gallery (`ROOM`), the saves and the exit.

**A play after a won one.** `GAMECLEAR` sets `game_cleared`, adds `enemies_beaten` to the shared profile, and asks whether to
store the levels, the items and the accessory. `GAMESTART` then asks whether to begin with them (`carry_over_used`). With
them, a battle that was not lost before has more buttons, WIN and LOSE, and DRAW where there is a time limit. Each ends
it that way.

**The game has no page of options of its own.** Volumes, message speed, skip and auto are the engine's; the four settings in
the shared profile (`save_questions_shown`, `window_buttons_shown`, `window_frame_shown`, `effects_skipped`) have no page
that changes them.

## Where the data is

| Script | Runs | Holds |
|---|---|---|
| `ITINIT` | boot | 24 items: names, texts, kinds, what an accessory adds |
| `EBINIT` | boot | 21 combatants, フローラ first |
| `RTINIT` | boot | 20 routines of the enemies |
| `ROINIT` | boot | 36 roulettes of ten cells |
| `BAINIT` | boot | 594 lines of a battle: when, which speech balloons, which voices |
| `BTANINIT2` | boot | the battle animations; the clips they are made of are in `BTANINIT`'s code |
| `CGINIT` | boot | the gallery's 164 pictures |
| `BTANINIT` | on demand | the clips of the animation about to run |
| `SC000`, `SC020` … `SC280` | the story | a chapter each |

**Saved or not.** A save keeps the integer globals below `0xcb0` and the string globals below `0x66`. The levels, items and flags of a play lie there. The
tables lie above, so a load has them as the game's files say. What a battle or a training has reached lies above as well,
and neither lets the player save.

**Tooling.** All from `age-reimpl/` with `--game mahosuku` ([the tools reference](tools-reference.md)): `init_image.py` runs
the scripts of the start and writes what each wrote; `init_layout.py <TABLE>` lays a table out; `global_map.py` and
`story_flags.py` give the access of every global.

## The chapters

`story_section` `G[0xcd8]` says where the story stands. `chapter` counts from 0: プロローグ, 第１章 to 第１２章, エピローグ and
おまけ. A chapter has twenty sections: section 45 is in chapter 2, `SC040`. `SCSELECT` finds the script (`chapter_script_id`, section / 20 in a list of fifteen), and the script goes on to the
section. A section ends by setting the next one, and what runs it:

| Sets | Then |
|---|---|
| `system_mode` 1, `story_section` | the next scene |
| `system_mode` 4, `battle_enemy`, `battle_result_sections` | a battle; its result picks the section after it, and a 0 there runs the battle again |
| `system_mode` 5, `story_section` | the training, then the scene |

`SC260` has only the section numbers: the scenes themselves, one for each ending, are `SP260` to `SP266`. The other `SP…`
scripts are scenes a section calls, named by the section's number.

**The flags.** `story_flags` `G[0x6f5]` holds 1,100. Flag s is set once section s has begun, so a later chapter can ask which
way the player came. Flags 900 to 999 last for a scene: `scene_cover` sets 898 + its own number. Flags 1000 to 1099 last for a
chapter. Flag 1, whose number no section has, is a switch: with it, the sections of `SC020` to `SC260` leave their scene out
and set what comes next at once. No script sets it.

**The heroines.** `affections` `G[0xb53]` counts how close クロイツ is to each: 2 フローラ, 3 ティーア, 4 マリア, 5 リカ, 6 ミーツ,
7 アンジェラ. A choice or a scene adds 5. `SC180` looks for the first of アンジェラ, マリア, ミーツ, リカ and ティーア who has at
least 30 and whose sections the player saw, or did not see. フローラ comes last; she asks for 30 and for levels of 36 in
sum (`COUNTSTAR`), and the story goes to her without them too.

**What is drawn.** `background_kind` picks what lies behind: the picture of the place on surface 5, an event picture on
surface 4, black or white. Up to three portraits stand before it, on surfaces 6 to 8. The message window has fourteen
buttons; the eight under it are SAVE, LOAD, Q-SAVE, Q-LOAD, STATUS, ITEM, TITLE and EXIT (`window_buttons_enabled`).

**A choice** is put into `choice_texts` and `choice_values`, and `BUNKI` shows it and leaves the answer in `choice_result`.

## フローラ

`levels` `G[0xb4d]` holds her level in 紅蓮 (red), 翡翠 (green) and 紺碧 (blue). A level is also the number of stars she
takes into a battle. `accessory` adds to them, and `level_changes` would too; nothing sets it. What is used of the sum is 1
to 20. `SETSTAR` works out how
each level is made up, for the pages that draw it, and `COUNTSTAR` adds the levels up for the story.

## The items

`item_…` is keyed 1 to 24. `ADDITEM` gives one: at most one of ガブキチ召喚 and of each accessory, and nine of the others.

| Item | Kind | What the scripts do |
|---|---|---|
| 1 ガブキチ召喚 | battle | an attack: a random cell that hits, of a random colour's roulette for three stars, and two more, at most 5. It is back after the battle |
| 2, 3, 4 紅蓮, 翡翠, 紺碧の秘文紙 | battle | an attack in that colour without stars: a random cell that hits, of the best level's roulette for three stars |
| 5 輪命の聖水 | battle | gives back 1 to 3 stars of each colour |
| 6 輪命の聖杯 | battle | gives back 5 to 15 |
| 7 防壁の鏡 | battle | turns an attack back; breaks one time in three. A side has one lasting item, so it ends item 8's effect |
| 8 智天使の砂時計 | battle | the enemy's next three attacks take four times as long |
| 9 魔法入門書, 10 魔法専門書 | training | one training takes three quarters, or half, of its days. It is used up by a failure, too |
| 11 師精霊の壷, 12 碧眼魔女の壷 | training | the same for all of the 30 days |
| 13 世渡り上手の書 | training | one to four more great successes on each roulette, for all of the 30 days. Of 9 to 13 the last one used counts |
| 14, 15, 16 鍛錬, 祝福, 転成のお香 | training | one training raises the level by 2, 3 or 4 |
| 17 魔力増幅の杖, 18 地力のマント, 19 知性剣 | accessory | red, green or blue 2 higher |
| 20 結界のローブ | accessory | each colour 1 higher. Its text promises a better affinity as well, and no script gives one |
| 21 夕月夜のローブ | accessory | each colour 2 higher |
| 22 アヌビスの首飾り | accessory | her roulette has great blows and misses only: seven great blows of ten, two fewer for each colour that is higher than the one used |
| 23 人狼の尨毛 | accessory | an attack takes no stars, one time in four |
| 24 双子の護符 | accessory | when she stakes her last star or would lose, she gets stars back as with item 6. It is taken off then |

## The training

`TRAIN` gives her 30 days (`training_length`). A colour's roulette has twelve cells: ten with a number of days, one great success and one
failure.

- **Days.** With L the colour's own level: (the sum of her three levels + a number from 1 to 2 × L + (2 to 5) × 10 / (1 to L)
  + 30) / 10, rounded up. Items 9 to 12 lower it before the tenth is taken. A cell is between 1 and 15.
- **A cell with days** takes them and raises the level by one. If more days are asked for than are left, it works only by
  chance: ten in ten less one for each day too many, and at least one in ten.
- **A great success** always works, and takes a day less than the cheapest cell, at least one.
- **A failure** takes one to three days and raises nothing.

From 20 on a colour cannot be trained. An incense can carry a level past it. The training ends when no day is left, or by 育成パートを終了する.

## The combatants

`combatant_…` is keyed 1 to 21, フローラ and then her enemies in the order of the story. The same person comes back as another
combatant with higher levels:

| Combatants | Who |
|---|---|
| 1 | フローラ |
| 2, 6, 10 | マリア |
| 3 | 猛悪なる牙 |
| 4, 7 | 兇暴なる刃 |
| 5, 9, 11, 13, 15 | アンジェラ |
| 8, 12, 14, 17 | 暴虐なる翼 |
| 16, 18 | ロルフ |
| 19 | 虚無よりいずる混沌 |
| 20, 21 | アナスタシア |

`combatant_levels` are its stars, `combatant_affinities` how well it bears each colour, and `combatant_attack_seconds` how long
it waits between two attacks, 2 to 6 seconds. Six battles have a time limit (`combatant_time_limits`): 2 and 16 30 seconds, 6
and 10 40, 9 60 and 13 100.

**Its pictures.** `combatant_pictures` has one for waiting, one for acting and one for a hit. The upper 32 rows of each are the
plate with the name, which comes from nowhere else, and the figure stands below. A battle opens and ends with both faces: `BTL`
cuts them out of the picture 866 (`SO019`), 400 × 300 each and four in a row, by the combatant's id from 1. The sheet has 24
places, and those of 22 to 24 are plain green.

## A battle

`SETENP` lays both sides out: `battle_stars` from the levels, `battle_affinities`, `battle_items`. A side without a star has
lost.

**An attack.** The attacker picks a colour and stakes one to three of its stars, and they are gone. A roulette of ten cells
turns, and the player stops it. `roulette_cells` holds 36 of them, and the row is

    (level - 1) / 5 × 9 + (the other side's affinity + 1) × 3 + stars staked - 1

with the level the side began with. A cell says how many stars the other side loses, 1 to 5; -1 is 大失敗, a miss; -2 is
大成功, a great blow, which takes the most there is on that roulette. The stars lost are drawn at random from all three
colours, one at each frame the animation strikes (`clip_hits`).

**The enemy** does not wait for the player. Its gauge fills in `battle_attack_seconds`, and then it acts by its routine. A
great blow of フローラ's empties the gauge. Either side's great blow also stops the other's roulette, and the stars staked on
it are lost.

**Its end.** `battle_result` is 0 won, 1 lost, 2 out of time; `battle_result_sections` turns it into the next section. A battle
that was not lost sets `enemies_beaten`, one out of time too. Item 1 comes back.

## The routines

`RTN` goes through the steps of the enemy's routine (`combatant_routines`), up to twenty. A step has an action, a chance in
percent and three values, a, b and c. The first action that attacks ends it, and without one `RTN_000` stakes one star. An item and a
special action chosen before the attack, one of each at most, are done first in the same turn. The enemy then picks a colour by
`combatant_colour_weights`, unless the step named one.

b names a colour as its number + 1.

| Action | What it does |
|---|---|
| 1 | attacks with a stars |
| 4, 5 | the same in colour b, while it has at least, or at most, c stars of it |
| 6, 7 | the same, while the other side, or it, has at most b stars in all |
| 8, 9 | the same, while it is ahead, or behind, by at least b stars |
| 21 | uses item a |
| 22 to 25 | the same, under the conditions of 6 to 9 |
| 31, 32, 33 | attacks every a seconds from now on, while it has at most b stars, or is ahead, or behind, by b |
| 34 | bears each colour better by one, while it has at most a stars |
| 35 | bears colour b by 2 - c, while it has at most a stars |
| 36 | the special attack, while it has at most a stars: `combatant_special_damages` stars |

Each is a small script, `RTN_001` to `RTN_036`, whose notes say what it does. Actions 31 to 36 are taken once in a battle
(`routine_actions_used`). `RTINIT` uses 1, 4, 6, 7, 9, 21, 23, 25, 31, 34 and 36.

## What is said in a battle

At each action `BTL` goes through `BAINIT`'s lines, 1 to 594, and takes the first that fits the event (an attack, an item, a
special action), who acts, who is on the other side, the colour, what the roulette gave and the item. It shows a
speech balloon for each side at one of two places, cut from the combatant's sheet (`combatant_balloons`, 250 × 130 each,
four in a row), and plays a voice for each side. The words are drawn on the sheet, not in the script.

`BAINIT` sets neither `battle_line_specials` nor `battle_line_star_limits`: a combatant has one line for all its special
actions.

## The battle animations

`battle_animation_clips[animation][3]` names the clip on each of three layers, `battle_animation_starts` the frame it begins
at, and `battle_animation_x` and `_y` move it. `BTANINIT` runs with `battle_animation` and fills `clip_…` for each layer:
picture, grid, up to 100 frames with their place and opacity, two sounds, and up to five frames at which it strikes. A clip
of kind 0 adds its light to the screen; one of kind 1 covers it.

`combatant_animations` picks the animation of an attack by colour and stars, `combatant_special_animations` that of the special
attack, and `item_animations` that of an item.

## The gallery

`ROOM` opens the pictures (`CGMODE`, six pages of up to twelve sets from `CGINIT`), the scenes (`HMODE`, whose list `HLIST` fills), the
music (`MMODE`), the staff's comments (`STAFF`, twenty) and `HOSOKU`, in which アナスタシア explains thirteen matters of the
world. Whether a picture was seen is the engine's to know, by the pictures it has loaded.

## Saved state

A save has 40 slots on ten pages of four, and one more for the quick save. At a save, `SAVE` also writes the slot's title,
chapter, small picture and stars into the shared profile (`save_titles`, `save_chapters`, `save_covers`, `save_stars`), and shows
a slot by them.

| In a save | In the shared profile |
|---|---|
| `story_section`'s chapter script and the page it was on, by the engine | the settings |
| `story_flags`, `affections`, `chapter`, `scene_cover` | what a slot shows, `save_page` |
| `levels`, `item_counts`, `item_seen`, `accessory`, `training_colour`, `enemies_beaten` | `game_cleared`, and `enemies_beaten` once `GAMECLEAR` adds a play's to it |
| what the scene shows: background, portraits, music | the carry-over: `carry_over_stored`, the levels, the items, the accessory |

## What is not decoded

- `G[0x51e3]` and `G[0x543b]`: by their place and size two more values of a routine's steps. No script writes or reads them.
- `unread_setting` `G[0xb49]`: a setting of 40 that nothing reads.
- What each of the 1,100 story flags means beyond the section it stands for.
- The clips' own numbers: `BTANINIT` is a chain of tests on them.
