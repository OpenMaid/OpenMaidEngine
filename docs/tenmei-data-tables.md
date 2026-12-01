# 天冥のコンキスタ data tables (`*INIT`)

Canonical home for how 天冥のコンキスタ (tenmei, SYS4482, AGE 4.82J) stores its static game data: which `*INIT` scripts exist,
how they are layered, where each table lives in the global bank, and what is known of its fields. Names for the fields
that are understood live in [the tenmei globals registry](../vm-map/globals-tenmei.toml) (generated → [its global
reference](global-reference-tenmei.md)). Its boot has the shape of 封緘のグラセスタ's ([its tables](fuukan-data-tables.md)):
INIT2 calls the tables, then each append calls its own layer of every table, and hook chains of 32 slots carry the
tables that are built on demand. Its four appends have the selectors 1, 2, 3 and 11, and an append's slot of a chain is
its selector. The other games' tables are in [封緘のグラセスタ's](fuukan-data-tables.md),
[天結いキャッスルマイスター's](amayui-data-tables.md), [Kamidori's](kamidori-data-tables.md), [珊海王の円環's](sankai-data-tables.md),
[神のラプソディ's](rhapsody-data-tables.md), [La DEA's](ladea-data-tables.md), [魔導巧殻's](koukaku-data-tables.md),
[Arterial's](arterial-data-tables.md), [Verita's](verita-data-tables.md) and [戦女神ZERO's](bg0-data-tables.md), and
Himegari's in [its registry](../vm-map/globals.toml). A reading here rests on tenmei's own data or consumers, never on a
likeness alone: many tables have the names of other games' tables (EBINIT, ITINIT, SKINIT, CLINIT, STINIT, MPINIT and
others) and are laid out in their own way.

The game's modes are SYSTEM4's: a scene (1), NOVEL (2), a stage's battle field FIELD (4) and the camp CAMP (5), where a
new game starts and the next stage is chosen (`SYSTEM4@0x334`..`0x75a`, `GAMESTART@0x2390`; "Scenes, extras and
progression" below). A stage (STINIT) is fought on a map of at most 22 by 22 cells (MPINIT) with the units its setup
places (USINIT); a unit is an EBINIT record and has a class (CLINIT); items and skills are ITINIT's and SKINIT's; the
computer moves a unit by its routine (RTINIT), whose steps run the RTN_M providers. The base game and the second and
third appends are three scenarios, 本編, 第二部 and 第三部 ("The appends' drivers" below).

## How the data gets into memory

Like the other games, tenmei has no data files. Every table is a script of constant writes into the flat global bank:
`mov` for integers (a negative value is written as `sub X 0 N`), `set-string` for text, `copy-inline-int-array` for a
few bulk arrays; some tables write through pointers (`lookup-array-2d` into a local pointer, then `mov` to it). Runtime
code reads the bank with `lookup-array` (`base + id`) and `lookup-array-2d` (`base + row * stride + column`).

**One array per field.** A table is a set of parallel arrays. A record's field is the cell `base + cells_per_id * id +
column`: one cell per id for a scalar, several for a short list. Each array is allocated for the table's *capacity*
whether or not an id is used, and the arrays of a table lie back to back. Ids are sparse and mostly start at 1.

**Boot order.** `INIT2.BIN` writes its constants (`INIT2@0x0`..`0xbe`), then calls 30 initializers in this order
(`INIT2@0xc3`..`0x11a`): SCINIT, AFINIT, CNINIT, EBINIT, ITINIT, SKINIT, CLINIT, RTINIT, IMINIT, BRINIT, AWINIT, CVINIT,
OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, SNINIT, EUINIT, BIINIT, VIINIT, CIINIT, TUINIT, LAINIT, OBINIT,
STINIT, STINIT2, MIINIT, BTANINIT2. It fills the hook chains' slot 0 and its lists (`INIT2@0x11d`..`0x27b`). Op `0x143`
then runs each mounted append catalog's AUTORUN, in selector order (`INIT2@0x280`): `$1$AUTORUN`, `$2$AUTORUN`,
`$3$AUTORUN` and `$11$AUTORUN`, which call their own `$n$<TABLE>.BIN` for all 30 tables, in the same order, with no test
before any call (`$1$AUTORUN@0x0`..`0x57` and the same in the others). The install has the four appends, so a table's
runtime image is the **base, then `$1$`, `$2$`, `$3$` and `$11$`**, later writes winning. Of the 120 fragments, 38 write
nothing in the executed image ("The appends' drivers" below).

**On demand.** Fourteen scripts are not run by INIT2's calls, so they are not in the boot image: the tables BTANINIT,
MPINIT, USINIT and CPINIT, and the chain scripts SCJUMP, TUMES, CHECKSS1 to CHECKSS4, SETSSBONUS, SETSSDAMAGE,
SETSSABSORB and SKACT. INIT2 puts each in slot 0 of a hook chain (or a column of slot 0), and each append its fragment
in the slot of its selector ("Hook chains" below); the screen that uses the table walks the chain. INIT2 also lists the
34 routine providers RTN_M001 to RTN_M062 by kind (`INIT2@0x163`..`0x208`), which no append extends.

## Which files are authored data

`games/tenmei/` holds the archives `DATA1`–`5.ALF` and the four appends `APPEND01.ALF`, `APPEND02.ALF`,
`APPEND03_01.ALF` with `APPEND03_02.ALF` (one append's records in two archives) and `APPEND11.ALF`, each append with its
`.AAI` index (selectors 1, 2, 3 and 11; 362, 5,565, 6,674 and 263 entries), the engine (`AGE.EXE`, `AGERC.DLL`), the
launchers `Autorun.exe` and `startup.exe`, six uninstallers, a readme and a manual, and 113 loose game files in its
root: `SYS4INI.BIN`, 94 scripts (27 of them append records) and 18 pictures. Native AGE reads a loose file before the
archive, and the data tooling reads the install the same way (`tools/paths.py`'s `scripts()`), so every count below
includes them. INIT2 and twenty of the tables and chain scripts have a loose copy: BIINIT, BTANINIT, CHECKSS1, CHECKSS4,
CIINIT, CLINIT, EBINIT, ITINIT, MPINIT, OPINIT1, RTINIT, SCJUMP, SETSSABSORB, SKINIT, SPINIT, STINIT, STINIT2, TUMES,
USINIT and VIINIT; so do fifteen fragments, `$1$MPINIT`, `$1$SKINIT`, `$2$BRINIT`, `$2$CIINIT`, `$2$CLINIT`,
`$2$CNINIT`, `$2$EBINIT`, `$2$ITINIT`, `$2$MIINIT`, `$2$MPINIT`, `$2$SPINIT`, `$2$STINIT`, `$2$STINIT2`, `$2$USINIT` and
`$2$VIINIT`. The script catalog is `S4IC482`, with 605 scripts (336 base, 269 append: 42 `$1$`, 94 `$2$`, 93 `$3$` and
40 `$11$`). Where the loose files come from is not established here.

## Tooling

All commands run from `age-reimpl/` with `py -3.11 -X utf8` and `--game tenmei` ([the tools
reference](tools-reference.md)):

1. `parse_sys4ini.py` → the asset index and call-script names.
2. `extract_phase2.py` → `build/games/tenmei/disasm/*.asm` and the text corpora.
3. `init_image.py` → `build/games/tenmei/init-image.json`, the **executed** boot image: the port's VM runs the boot
   order above and records what each of the 150 scripts INIT2 and the appends call wrote (30 tables and 30 fragments
   of each append), INIT2's own cells aside. Every one of them ends at its `exit`: no boot table uses an opcode the
   port has no handler for (the game's eleven such opcodes are in its backlog item).
4. `init_layout.py` → each table's layout, inferred from the write order and the image, with 天冥のコンキスタ's leaders
   (`TENMEI` in the tool). `init_layout.py <TABLE>` prints a table's arrays column by column, `--markdown` the layout
   tables below, and `--write` saves them as `build/games/tenmei/data/<TABLE>.layout.json`. The tool reads an append's
   selector of more than one digit (`$11$`) since this game.
5. `global_map.py` → `build/games/tenmei/global-var-map.{json,md}`, the access shape of every global, and
   `story_flags.py` → `build/games/tenmei/story-flags-candidates.json`, the globals the scripts branch on.

`scjump_decode.py` is written for Himegari's SCJUMP and its cells; run on this game (static, no `--verify`) it printed
nothing in three minutes and was stopped, so SCJUMP's rules are read from the listings ("Scenes, extras and progression"
below).

`init_layout.py` is given the array each record writes first (the *leader*) and the table's capacity, takes a record's
id from the leader cell, and finds every other field as the `(stride, base)` on which the most records agree. Where that
cannot work, the leader declares the array (`arrays=` in the tool), and a declared array keeps its base. Tables with no
single leader are shown by the arrays the scripts index (`lookup-array` operands), which is a weaker view: an array no
script indexes with a variable is not seen, its cells are counted in the array before it, and the base shown is the
indexed array's, not always the field's. The tool does not lay out the on-demand tables, which are not in the boot
image; their sections are read from their listings.

**The grid, and `†`.** A table's arrays lie back to back, each a whole number of capacities long, so their bases agree
modulo the capacity. The tool marks an array whose base does not: `†` in the layouts below. Such an array either has
another table's cells between it and the rest, or is not indexed by the record's id at all, and then the base and the
ids in its row are wrong. Each `†` row says which.

**The saved prefix.** A save keeps the integer globals below `0xd89c4` (887,236), the string globals below `0x3f2`
(1,010) and float global 0, the profile's `persistence.bankDimensions` ([the format notes](sys4-format-notes.md)); the
banks hold 3,231,372 integers, 30 floats and 151,567 strings. Every boot table's arrays lie above it (the lowest cell a
boot table writes is SCINIT's `G[0xdbcc5]`, the lowest string SPINIT's `GS[0x2cbd]`), so a save carries none of them,
and INIT2 writes them on every boot and every load ("Boot" below): a change to a table reaches a saved game too. A
table's section says where the game copies a field into a cell below the prefix, which a save then keeps. The on-demand
tables write above it as well; the game copies what a stage needs from the map in play and its unit setup into saved
cells ("Stages and maps", "What is saved").

## Table inventory

"boot" means INIT2 runs the table and then `$1$AUTORUN`, `$2$AUTORUN`, `$3$AUTORUN` and `$11$AUTORUN` run its layers
("Boot" below; 38 of the 120 layers write nothing). "On demand" tables sit in slot 0 of a hook chain and their layers in
slots 1, 2, 3 and 11; the scripts that walk the chain are named. Some rows are not tables but chain scripts that the
tables' screens walk, listed with the tables they serve.

| table | holds | runs |
|---|---|---|
| SCINIT | scenes, ids 0..5556 (630: 265 base, 13 `$1$`, 173 `$2$`, 172 `$3$`, 7 `$11$`): the script, the offer context, the priority and the over-screen flag | boot |
| SCJUMP | chain script: the scene offers, rules by context 1..12 (5, 9 and 12 empty) that choose the scene with the least priority, queue and list scenes (context 2) or mark them (context 3); a layer's rules test its scenario (base, `$1$`, `$11$` 0; `$2$` 1; `$3$` 2) | on demand: `scjump_chain_script_ids` (FIELD, CAMP; every slot) |
| OPINIT1 | option items, 100 x page + item (68, base only): tab, order, name, help, and by 200 x page + item the control, a gauge's group, maximum and divisor | boot |
| OPINIT2 | the option pages' order, pages 1..4 and 6..13 (base only) | boot |
| GSINIT | new-game options 1..31 (11, base only): kind, name, two help lines | boot |
| CGINIT | CG gallery entries 1..1255 (601 base, 10 `$1$`, 11 `$11$`, 309 `$2$`, 324 `$3$`): two pictures, tab, thumbnail, picture within it | boot |
| SPINIT | replays, 10 x page + slot (103: 44 base, 27 `$2$`, 31 `$3$`, 1 `$11$`): the SP script or movie, kind, title | boot |
| MUINIT | music room tracks 1..21 (base only): unlocking resource, BGM, page, slot, title | boot |
| SNINIT | BGM positions by track, columns 1..3 of four (18 base, 1 `$3$` at row 61) | boot |
| EUINIT | extras room guides 1..4 (base, `$1$`, `$11$`, `$2$`): character, weight, BGM, picture, background, five voices | boot |
| BIINIT | rules book entries 1..59 (58 base; entry 22 from `$2$` and `$3$`): sort key, name, three lines | boot |
| VIINIT | glossary entries 1..36 (27 base, 2 `$1$`, 1 `$11$`, 3 `$2$`, 2 `$3$`): sort key, unlocking scenes, name, three lines | boot |
| CIINIT | character book entries 1..24 (14 base, 1 `$1$`, 1 `$11$`, 5 `$2$`, 3 `$3$`): sort key, unlock mark, unlocking scenes (one entry), picture, name, three lines | boot |
| TUINIT | tutorials 1..5, 11..17, 101..109, 201..206 (26 base, 1 `$3$`): the window's x and y | boot |
| TUMES | chain script: the tutorials' windows, by `tutorial_id` (base and `$3$`; `$1$`, `$2$`, `$11$` bare exits) | on demand: `tumes_chain_script_ids` (TUTORIAL; until `tutorial_handled`) |
| CNINIT | speakers 1..973, a speaker id a unit id (202: 97 base, 3 `$1$`, 54 `$2$`, 44 and speaker 16 again `$3$`, 4 `$11$`): full name, six name forms, history pictures | boot |
| EBINIT | units 1..973 (202, as CNINIT; `$3$` adds unit 16's faction): sex, voice character, append stamp, sort key, gauge maximum, faction, class, start level, base HP and SP and their growth, seven stats and their growth, three items, three skills, name, race name | boot |
| CVINIT | voice settings 0..21 (16 base, 1 `$1$`, 3 `$2$`, 1 `$3$`, 1 `$11$`): name colour, speaker, sort key, sample voice, two pictures, name, description, cast; the setting of each voice character | boot |
| CLINIT | classes 11..973 (228: 98 base, 3 `$1$`, 65 `$2$`, 57 `$3$`, 5 `$11$`): name, sort key, faction, six terrain adaptations, move, jump, HP, SP and stat bonuses and growth, stat and level caps, equip masks, default weapon, four skills and their levels, research requirement, summon cost, picture, 40 voices | boot |
| BRINIT | class changes by target class 0..965, 0 and 1 the resets 輪始 and 廻清 (145: 56 base, 2 `$1$`, 43 `$2$`, 43 `$3$`, 1 `$11$`): cost, and for the unit and the material its class, faction, sex, least level and least stats; two text lines | boot |
| AWINIT | awakening goals, 30 x character + goal, of 14 characters (114: 25 base, 6 `$1$`, 28 `$2$`, 51 `$3$`, 4 `$11$`): name, sort key, notice, level, scene or battle, skill, money and capacity rewards; a portrait per character | boot |
| CPINIT | chain script: a class's battle look by current_class_id, with unit overrides (234 class branches: 98 base, 6 `$1$`, 66 `$2$`, 59 `$3$`, 5 `$11$`): scale and eight pictures | on demand (SETCP, from SETUN) |
| AFINIT | names by row and number (the kinds of item classes 1..4, the groups of skill kinds 2 to 6, 天 冥 理 造 神), the item kinds' use flags, a signed [9][9] grid no script reads; its four layers are a bare `exit` | boot |
| ITINIT | items, ids 101..3908 (324: 150 base, 9 `$1$`, 38 `$2$`, 119 `$3$`, 8 `$11$`): name, lines, list order and mark, class and kind, wearers and the sex needed, target, area, range and reach, magic flag, move, jump, ＨＰ and ＳＰ bonuses, stat row, ＨＰ and ＳＰ restored, battle animation, the skill given | boot |
| SKINIT | skills, ids 1..1903 (302: 231 base, 3 `$1$`, 41 `$2$`, 27 `$3$`; `$11$` a bare `exit`): name, lines, list order, book flag, kind and group, a kind 4 skill's condition and chance, target, area, range and reach, charm value, adaptations, bonuses, stat row, regeneration, ＨＰ healed, ＳＰ cost, battle animation | boot |
| IMINIT | item growth, by item id 1002..3712 (84: 49 base, 2 `$1$`, 13 `$2$`, 19 `$3$`, 1 `$11$`): the experience each level needs, the skills a level gives in place of the item's, a stat row a level | boot |
| CHECKSS1..CHECKSS4 | rules on the fired skills: CHECKSS1 counts the command skills on the field, CHECKSS2 drops those the action does not meet and counts 突撃 and the appends' counted skills, CHECKSS3 the cancellations, CHECKSS4 the defender's states and nullifiers (base all four; `$1$` 3 and 4, `$2$` all four, `$3$` 1 to 3) | on demand: `checkss_chain_script_ids`, columns 0 to 3 of a [32][4] block (CHECKSS, from CALCDAMAGE; every slot) |
| SETSSBONUS | the fired skills' stat percentages and the damage cut (base, `$2$`) | on demand: `setss_chain_script_ids` column 0 (CALCDAMAGE; every slot) |
| SETSSDAMAGE | 1901..1903's own ＨＰ or ＳＰ amounts, the slayers' extra damage and the charm (base, `$2$`) | on demand: `setss_chain_script_ids` column 1 (CALCDAMAGE, and CALCART for 1901..1903's tip; every slot) |
| SETSSABSORB | reflection, drain, taunt, revival and the judgement items (base, `$1$`) | on demand: `setss_chain_script_ids` column 2 (CALCDAMAGE; every slot) |
| SKACT | the 構え skills' state bits after an action, and item 401's save request (base only) | on demand: `skact_chain_script_ids` column 1 (FIELD; every slot) |
| RTINIT | unit routines, routine × 50 + step (87 routines 1..171 and 901, 1,472 steps: 794 base, 332 `$2$`, 346 `$3$`): each step's provider kind, chance, four parameters and use limit; MVRTN walks the routine SETUN gives a field unit | boot |
| BTANINIT2 | battle animations by id (123, ids 1..1524: 108 base, 2 `$1$`, 11 `$2$`, 2 `$3$`): each of ten parts' effect and start, the hit time and the actor's two frame times | boot |
| BTANINIT | an effect's cells for one part (125 effects 10..713: 111 base, 1 `$1$`, 13 `$2$`): picture, cell size, cell animation, offsets, scale, mirror, sound | FIELD, per part of the animation in play (chain `G[0x314dc6]`) |
| LAINIT | land kinds 0..91: name, colour, adaptation class (38 records) | boot, `INIT2@0x10b`; `$2$` and `$3$` add records, `$1$` and `$11$` write nothing |
| OBINIT | object kinds 1..947: name, picture, size, animation, passability, opening skill (371 records) | boot, `INIT2@0x10e`; every append adds records |
| STINIT | stages 1..503: title, goals, background, overlays, weather, map, variant, BGM, enemy level, turn limit, CAMP's offer rules (129 records) | boot, `INIT2@0x111`; every append adds records |
| STINIT2 | stage briefings 2..325: picture and up to ten lines (102 records) | boot, `INIT2@0x114`; `$2$` and `$3$` add records, `$1$` and `$11$` write nothing |
| MIINIT | missions, five slots a stage 1..503: text, kind, target, count, rewards (129 records) | boot, `INIT2@0x117`; every append adds records |
| MPINIT | the map in play by `current_map_id`: size, tile pictures, five 22 × 22 grids (127 maps) | chain `G[0x314de6]` (slots 0, 1, 2, 3, 11), called by SETMAPDATA on field entry (`FIELD@0x10e`) and after a load (`INIT2@0x54e`) |
| USINIT | the unit setup in play by `current_map_id` and `current_unit_setup_variant`: 49 slots of start cell, faction, unit, level, item, flags and arrival (129 branches) | chain `G[0x314e06]` (slots 0, 1, 2, 3, 11), right after MPINIT's slot in SETMAPDATA |

## Boot

### Boot order

SYSTEM4 sets up the engine and runs the boot tables once per boot; a load restores its saved stack at the restore point,
so everything before it runs on a fresh start and on every load alike.

1. Engine state: voices, the ADV text layouts 1 to 8, the wait indicator and the text object ranges
   (`SYSTEM4@0x0`..`0x177`).
2. The options: SYSTEM4 loads G[0x5] from the shared profile (`SYSTEM4@0x17e`); set, it runs LOADCONFIG
   (`SYSTEM4@0x188`), else INITCONFIG, then sets G[0x5] and stores it (`SYSTEM4@0x18e`..`0x196`). CHECKCONFIG
   follows on both paths (`SYSTEM4@0x199`).
3. Input: 14 actions and their keys (`SYSTEM4@0x1a1`..`0x1f9`), the ten pad buttons from G[0xcd02]
   (`SYSTEM4@0x1fe`..`0x22b`), and op 0x30c with G[0xcd34] (`SYSTEM4@0x230`), an opcode the port does not
   implement.
4. CHECKVICT, BOMBSEEK, ATSEEK, SETROUTE and MVSEEK preloaded into script slots 0x1b to 0x1f
   (`SYSTEM4@0x249`..`0x25d`).
5. INIT2 (`SYSTEM4@0x28c`), then the message font set up once (`SYSTEM4@0x29d`..`0x2ce`, G[0x46e1] = 2).
6. The restore point (`SYSTEM4@0x2d3`). A fresh start goes on: LOGO when the run is the initial one
   (`SYSTEM4@0x2d4`..`0x2de`), INIT (`SYSTEM4@0x2e1`), TITLE (`SYSTEM4@0x2e4`), then the mode loop
   (`SYSTEM4@0x2e7`..`0x75b`, "Scenes, extras and progression").

INIT2's work after the tables runs on a load too, and part of it only on a load: CALLBACK_LOAD sets G[0xd89c6]
(`CALLBACK_LOAD@0x25d`), which INIT2 tests before the unit loop (`INIT2@0x397`) and the BGM restore (`INIT2@0x5bf`).
INIT2 sets G[0xd89c5] = 1 as its last write (`INIT2@0x6c0`).

### INITCONFIG

INITCONFIG runs INITCONFIG0 to INITCONFIG5, writes four input cells, and runs INITCONFIG6 (`INITCONFIG@0x0`..`0x70`).
Each script stores every cell it writes in the shared profile, and LOADCONFIG loads the same cells back
(`LOADCONFIG@0x0`..`0xcb`). INITCONFIGALL runs INITCONFIG0 to INITCONFIG5 and INITREGWIN, INITREGMES, INITREGSOUND and
INITREGINPUT (`INITCONFIGALL@0x0`..`0x1b`); CONFIG1 and CONFIG2 call it. An option item is page/item of OPINIT1 (below);
CONFIG1 reads a page's values at `CONFIG1@0x1a5b`..`0x1f23` and writes them back from `CONFIG1@0x1f24`.

| cell | default | option item | holds |
|---|---|---|---|
| G[0xcd1e] | 0 (`INITCONFIG0@0x0`) | 1/2 オートセーブの実行, on when 0 (`CONFIG1@0x1a90`) | autosave off; CAMP tests it (`CAMP@0x33c`) |
| G[0xcd1c] | 3 (`INITCONFIG0@0x8`) | 1/5, 1/6 マウスカーソル自動追尾, bits 0 and 1 (`CONFIG1@0x1aeb`) | cursor-follow bits; GAMESTART sets 3 (`GAMESTART@0x83a`) |
| G[0xcd24] | 0 (`INITCONFIG0@0x10`) | 1/3 上書きセーブ時のコメント削除, on when 0 (`CONFIG1@0x1aa8`) | save comment kept; SAVE reads it |
| G[0xcd1d] | 0 (`INITCONFIG0@0x18`) | 1/4 画面切替時の初期選択 (`CONFIG1@0x1ac0`) | the default choice on a screen change; 59 scripts read it |
| G[0xcd1a] | 3 (`INITCONFIG0@0x20`) | 4/1, 4/2 確認メッセージ (save, load), bits 0 and 1 (`CONFIG1@0x1c12`, `0x1c2a`) | confirm bits |
| G[0xcd1b] | 31 (`INITCONFIG0@0x28`) | 4/3 タイトルへ戻る, bit 0; 4/5 その他, bit 2 (`CONFIG1@0x1c42`, `0x1c72`) | confirm bits; CONFIG1 also tests bits 1 and 4 for items 4/4 and 4/6, which OPINIT1 does not write |
| G[0x57c2] | 0 (`INITCONFIG0@0x30`) | 1/7 Ｈシーンの実行, on when 0 (`CONFIG1@0x1b03`) | H scenes off; 102 scene scripts test it |
| GS[0x3eb] | メイリオ (`INITCONFIG0@0x38`) | 8/4 ＡＤＶメッセージ (`CONFIG1@0x2a06`) | the message font; SYSTEM4 and 209 scripts set it |
| GS[0x3ec] | ＭＳ ゴシック (`INITCONFIG0@0x40`) | 8/3 ＡＤＶルビ (`CONFIG1@0x29f0`) | the ruby font (op 0x2fe) |
| GS[0x3ed] | 游ゴシック (`INITCONFIG0@0x48`) | 8/1 パラメータ (`CONFIG1@0x29c4`) | the parameter font; 45 scripts |
| GS[0x3ef] | メイリオ (`INITCONFIG0@0x50`) | 8/2 説明文 (`CONFIG1@0x29da`) | the description font; 16 scripts |
| GS[0x3ee] | ＭＳ ゴシック (`INITCONFIG0@0x58`) | none | a fifth font: CHECKCONFIG looks it up (`CHECKCONFIG@0x6c`), CONFIG1 and CONFIGCV set it |
| G[0xcd26] | 3 (`INITCONFIG1@0x0`) | 2/1, 2/2 ターン自動送り and 行動キャラ選択自動送り, bits 0 and 1; 2/6 長考ボイス, bit 2 clear; 2/7 常時ターン表示, bit 3 (`CONFIG1@0x1b3e`..`0x1bc6`) | battle switches; FIELD and FIELDMENU test them |
| G[0x8d608] | 0 (`INITCONFIG1@0x8`) | 2/3 戦場移動高速化 (`CONFIG1@0x1b56`) | fast field movement; FIELD reads it |
| G[0x8d60b] | 0 (`INITCONFIG1@0x10`) | 2/4 仲間リスト表示, 2/5 ミニマップ表示, bits 0 and 1 clear (`CONFIG1@0x1b81`) | field panels hidden |
| G[0x1b6b] | 0 (`INITCONFIG1@0x18`) | none | read by 23 scene scripts of `$2$` and `$3$` (`$2$SC1570@0x190a`) |
| G[0xcd25] | 0 (`INITCONFIG1@0x20`) | page 3, items 1 to 7: bit item - 1 clear (`CONFIG1@0x1be5`) | effects off bits; 18 scripts |
| G[0xcd2d] | 1 (`INITCONFIG2@0x0`) | 6/5 縁表示 (`CONFIG1@0x1cfe`) | text edge on |
| G[0xcd2c] | 2 (`INITCONFIG2@0x8`) | 6/6, 6/7 キャラクター別縁色 and 文字色, bits 0 and 1 (`CONFIG1@0x1d14`, `0x1d2c`) | speaker colour bits |
| G[0xcd29] | 0 (`INITCONFIG2@0x10`) | 9/3 to 9/5 色変更 R, G, B, bytes 16, 8 and 0 (`CONFIG1@0x279f`..`0x27e7`) | the message window colour |
| G[0xcd2a] | 0 (`INITCONFIG2@0x18`) | 9/7, 9/8 ウィンドウ枠 and 影, bits 0 and 1 clear (`CONFIG1@0x1d89`) | window frame and shadow off |
| G[0xcd2e] | 180 (`INITCONFIG2@0x20`) | 9/1 透明度【通常】 (`CONFIG1@0x2773`) | the message window alpha |
| G[0xcd2f] | 180 (`INITCONFIG2@0x25`) | 9/2 透明度【ＣＧ表示時】 (`CONFIG1@0x2789`) | the alpha over an event CG |
| G[0xcd30] | 128 (`INITCONFIG2@0x30`) | 9/6 透明度【ノベルモード時】 (`CONFIG1@0x2804`) | the novel background alpha |
| G[0xcd31] | 0 (`INITCONFIG2@0x38`) | 6/2, bit 0 (`CONFIG1@0x1cb0`), an item OPINIT1 does not write | read by 185 scene scripts |
| G[0xcd2b] | 1 (`INITCONFIG3@0x0`) | 11/1 文章切替時の音声継続 (`CONFIG1@0x1e07`) | voice continues past a page |
| G[0xcd23] | 0 (`INITCONFIG3@0x8`) | 11/2 Ｈシーン時の男性ボイス, on when 0 (`CONFIG1@0x1e1d`) | male voice off |
| G[0xcd27] | 0 (`INITCONFIG3@0x10`) | 12/2 音声 (background loop), on when 0 (`CONFIG1@0x1e5b`) | background voice off |
| G[0xcd28] | 0 (`INITCONFIG3@0x18`) | 12/1 効果音 (background loop), on when 0 (`CONFIG1@0x1e43`) | background sound off |
| G[0x42f9], G[0xcd37], G[0xd11f], 1000 each | 0; 10000; G[0x120fd1 + i] when set, else -1 (`INITCONFIG4@0x0`..`0x76`) | CONFIGCV's page 31 (below) | per-speaker settings that scene scripts index by G[0x1213ba] (`$1$SC2060@0x10c0`, `0x1138`, `0x16eaf`) |
| G[0xcd34] | 3 (`INITCONFIG5@0x0`) | 13/3 ＸＩｎｐｕｔ使用, bit 0; 13/4 ＤｉｒｅｃｔＩｎｐｕｔ使用, bit 1 clear; 13/5 マルチ入力対応, bit 4 (`CONFIG1@0x1eb7`..`0x1ef3`) | pad input bits; op 0x30c's operand (`SYSTEM4@0x230`) |
| G[0xcd36] | 2 (`INITCONFIG5@0x8`) | 13/6 to 13/8, bit item - 6 (`CONFIG1@0x1f17`) | field input bits; FIELD and SELACT test them |
| G[0xcd19] | 3 (`INITCONFIG@0x12`) | none | read by no script but LOADCONFIG |
| G[0xcd33] | 0 (`INITCONFIG@0x1a`) | none; CONFIGJOY sets 0 or 1 (`CONFIGJOY@0xc0a`, `0xc23`) | pad prompts shown; 56 scripts |
| G[0xcd35] | 1 (`INITCONFIG@0x22`) | none; CONFIGJOY steps it modulo 3 (`CONFIGJOY@0xd14`) | the pad layout: INITCONFIG6 picks G[0xcd02]'s inline array by it (`INITCONFIG6@0x0`..`0x3a`); 58 scripts index button pictures by it (`ARMORY@0xb42`) |
| G[0xcd18] | 50 (`INITCONFIG@0x2a`) | none | a stick setting FIELD reads as a float (`FIELD@0x109c`) |
| G[0xcd0c], G[0xcd12], 4 each | an inline array; 0 (`INITCONFIG@0x32`, `0x37`) | none | stick settings (`CONFIRMSTICK@0x2c5`, `0x2d1`) |
| G[0xcd02], 10 | one of three inline arrays (`INITCONFIG6@0xe`, `0x24`, `0x3a`) | CONFIGJOY | the pad buttons SYSTEM4 maps (`SYSTEM4@0x1fe`..`0x22b`) |

The engine holds the other items' values: 1/1 the window (op 0x2ce), 6/1 the text speed, 6/3 and 6/4 the wheel (op
0x2cc), 7/1 to 7/5 the auto message (ops 0x2ea and 0x1b8), 10/1 to 10/4 the volumes and their switches, and 13/1 and
13/2 the effect skip (op 0x306) (`CONFIG1@0x1a7c`, `0x1cc8`, `0x1d52`, `0x1de3`, `0x1e81`, `0x274a`). INITCONFIG2 also
sets G[0x46e1] = 0 (`INITCONFIG2@0x40`), which SYSTEM4 reads as the font not set up yet (`SYSTEM4@0x29d`).

### INIT and INITGAME

INIT writes one cell, G[0x14e27] = 4 (`INIT@0x0`); SYSTEM4 runs it after the restore point, so on a fresh start only
(`SYSTEM4@0x2e1`). FIELD steps it between 0 and 6 (`FIELD@0x1aca`..`0x1afa`) and indexes a local list with it
(`FIELD@0x864`).

INITGAME is the new game's reset; GAMESTART and TITLE call it. It fills G[0xd80ba..0xd811d] with draws of 0 to 99
(`INITGAME@0x0`..`0x29`), which ADDEXP and CAMP read through G[0xd811e] (`ADDEXP@0x2b5`, `CAMP@0x144`), then runs
UNITECH for G[0x31497a] = 1 and 2, each followed by SHOWPOP when G[0x0] = 1 (`INITGAME@0x31`..`0x7e`).

### INIT2

| offset | write | what it is |
|---|---|---|
| `INIT2@0x0`..`0x37` | G[0xd8a01..0xd8a0c] = 0x497c8 to 0x498cc and 0x49f98 | twelve graphic element numbers |
| `INIT2@0x3c`..`0x73` | GF[0x11..0x1c] = 0 or 1.0 | the third float array SYSTEM4's screen polygon takes, after GF[0x9] and GF[0xd] (`SYSTEM4@0x42f`) |
| `INIT2@0x78`..`0x9b` | G[0xdb964], G[0xdb968], G[0x227373], G[0x227378], G[0x12353b], G[0x12354f], G[0x123563], G[0x30fb35] | inline arrays; the same polygon takes G[0xdb964] (`SYSTEM4@0x42f`) |
| `INIT2@0xa0`..`0xbe` | GS[0xb911..0xb917] | the land adaptations' names, 移動不可 to 荒地適応 |
| `INIT2@0xc3`..`0x11a` | 30 tables | SCINIT, AFINIT, CNINIT, EBINIT, ITINIT, SKINIT, CLINIT, RTINIT, IMINIT, BRINIT, AWINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, SNINIT, EUINIT, BIINIT, VIINIT, CIINIT, TUINIT, LAINIT, OBINIT, STINIT, STINIT2, MIINIT, BTANINIT2 |
| `INIT2@0x11d`..`0x15e` | slot 0 of the hook chains | SCJUMP, TUMES, BTANINIT, MPINIT, USINIT, CPINIT, CHECKSS1 to 4, SETSSBONUS, SETSSDAMAGE, SETSSABSORB, SKACT ("Hook chains") |
| `INIT2@0x163`..`0x208` | G[0x229a9e..0x229adb], 34 cells | the RTN_M scripts by routine kind ("Hook chains") |
| `INIT2@0x20d`..`0x23a` | G[0x123515..0x12351e] = SO028AA to SO028EB | two pictures for each of five ids, which PRECC reads as G[0x123513 + 2 x id + k] (`PRECC@0xebb`) |
| `INIT2@0x23f` | GS[0x24fee] = 本編 | scenario 0's name ("Picture lists") |
| `INIT2@0x244`..`0x27b` | G[0x314d84], G[0xf10a0..0xf10a3], G[0x10a25d..0x10a261], G[0x10a27b], G[0x10a5a8] | picture lists ("Picture lists") |
| `INIT2@0x280` | op 0x143 | the appends' AUTORUNs, `$1$`, `$2$`, `$3$`, `$11$` |
| `INIT2@0x281`..`0x2e5` | G[0xd11f + i], i < 1000 | where the shared profile holds a negative value and G[0x120fd1 + i] is positive, copies the latter and stores it |
| `INIT2@0x2e8`..`0x394` | classes 1 to 999 with a level cap G[0x133b30 + class] | add G[0x12356a] to it, capped at 99, and G[0x12356f + k] / 2 to the class's stat cap G[0x131fd8 + 7 x class + k], k < 7: the sums `$2$` and `$3$`AUTORUN raise |
| `INIT2@0x397`..`0x484` | on a load: units 1 to 99 | units whose G[0xbb8dc] bit 0 is set, or whose G[0xbc87c] is positive, and whose G[0xbc0ac] is 0: G[0xbc87c] cleared, and ADDUNIT called for those with bit 0, G[0xdb942] = 0 with bit 1, else 1 |
| `INIT2@0x487`..`0x48d` | CALCFACT, SETCCTABLE, SETLINK | |
| `INIT2@0x490`..`0x53b` | when G[0x8b4b2] is set: slots 1 to 49 of G[0x8d9fd] with bit 0 | CALCSPEC for each, and two copies when G[0x8d60c] is set |
| `INIT2@0x540`..`0x5b2` | SETMAPDATA, SETMAPTEX, SETCUBE when G[0x57c0] and G[0x8b4b2] are set; SETWEATHER in mode 1; SETPOLYGON for G[0x47b4 + i], i 0 to 10, in modes 1 and 2 | the screen a load returns to |
| `INIT2@0x5b5` | G[0x57be] set: the local routine at `INIT2@0x6c7` | it stops voice channel 2 first (op 0x2f6) |
| `INIT2@0x5c6`..`0x6bb` | on a load: the BGM | the current track into G[0x10a993]; a track with its top byte set (an append's) reads SNINIT's row (track & 0xffffff) + 60 through G[0xdb942], others row track; ops 0x35c and 0x35d take columns 0 and 1, then 2 and 3, of G[0x10a994]; G[0x46fe] and G[0x46fd] restore the voice ducking and the fade |
| `INIT2@0x6c0` | G[0xd89c5] = 1 | boot done |

### The appends' drivers

Op 0x143 runs each mounted append's AUTORUN in the order `$1$`, `$2$`, `$3$`, `$11$` (`INIT2@0x280`). Each calls its 30
tables in INIT2's order (`$1$AUTORUN@0x0`..`0x57`), fills its slot of the hook chains, writes its own cells and sets its
bit of G[0x314da4]: bit n for `$n$` (`$1$AUTORUN@0x8c`, `$2$AUTORUN@0x108`, `$3$AUTORUN@0x10a`, `$11$AUTORUN@0x82`). A
table an append does not change is still called; its script writes nothing.

| append | its own writes | at |
|---|---|---|
| `$1$` | CHECKSS slot 1 columns 2 and 3 (G[0x226ac2], G[0x226ac3]), SETSS slot 1 column 2 (G[0x226b41]), G[0xf10b4] | `$1$AUTORUN@0x5a`..`0x87` |
| `$2$` | CHECKSS slot 2 columns 0 to 3, SETSS slot 2 columns 0 and 1; GS[0x24fef] = 第二部, G[0x314d65], G[0x314d85], G[0xf10b5], G[0xf10b6], G[0x10a268..0x10a26a]; G[0x12356a] += 20, G[0x12356d] += 100, G[0x12356e] += 50, G[0x12356f..0x123575] += 10 each | `$2$AUTORUN@0x5a`..`0x105` |
| `$3$` | CHECKSS slot 3 columns 0 to 2; GS[0x24ff0] = 第三部, G[0x314d66], G[0x314d86], G[0xf10b7], G[0xf10b8], G[0x10a26b..0x10a26d], G[0x10a27b] (replacing INIT2's); the same four additions; op 0x1d7 on G[0x1b66] and op 0x1d8 on G[0x12274d] | `$3$AUTORUN@0x5a`..`0x103` |
| `$11$` | G[0xf10be], G[0x10a271] | `$11$AUTORUN@0x5a`..`0x7d` |

So the additions stack: with `$2$` and `$3$` mounted, G[0x12356a] gains 40 and each of G[0x12356f..0x123575] 20, which
INIT2 then adds to every class's level cap and stat caps, the latter halved (`INIT2@0x321`, `0x38a`). INIT2 writes none
of these cells, so without `$2$` and `$3$` they stay 0. ADDEXP, CALCSPEC, DRAWRESUME, DRAWUNITLIST, INFOCL, PRECC,
PRESUMMON, SETPTSORT and TRAININVEST read G[0x12356a], G[0x12356d] or G[0x12356e].

The scenario: G[0x42f4] picks one, 0 本編, 1 第二部, 2 第三部, named by GS[0x24fee + scenario] (`SAVE@0x2a88`). GAMESTART shows
it with G[0x314d64 + scenario] (`GAMESTART@0x1dcf`) and G[0x314d84 + scenario] (`GAMESTART@0xc46`, `0x1519`), and keeps
a bit per scenario in G[0xb2785] (`GAMESTART@0x14ec`, `0x1e26`). SCJUMP's layers test it: the base, `$1$` and `$11$`
rules need 0, `$2$`'s 1 and `$3$`'s 2.

G[0x314da4], the append bits, lies above the saved prefix, so the AUTORUNs rebuild it on every boot and load. SAVE
copies it into a slot's record (`SAVE@0x135f`) and tests a slot's against it (`SAVE@0xdab`, `0x1c40`); GAMESTART loads
the shared profile's copy and puts the running value back (`GAMESTART@0xe`, `0x6c`); TITLE tests a bit of it
(`TITLE@0xc27`); and scene scripts compare a scene's needed appends with it (`$2$SC0010@0x4f1`).

### Hook chains

A chain is an array of 32 script ids. INIT2 fills slot 0, and append `$n$` slot n: `$1$` slot 1, `$2$` slot 2, `$3$`
slot 3, `$11$` slot 11. A walker runs the slots in order and calls each nonzero one; some stop early when a flag the
called script sets is up. The chains' contents (what each script does) are in the owning sections.

| chain | slot 0 (INIT2) | appends | walked by |
|---|---|---|---|
| SCJUMP, G[0x314da6] [32] | SCJUMP (`INIT2@0x11d`) | all four | FIELD (`FIELD@0x6f`) and CAMP (`CAMP@0x80`, `0xfe`), slot in G[0xd8a5d], all 32 slots; CAMP skips the walk when G[0x314e88] bit 0 is set (`CAMP@0x4e`) |
| TUMES, G[0x314e66] [32] | TUMES (`INIT2@0x122`) | all four | TUTORIAL (`TUTORIAL@0x531`), stopping once G[0x12337a] is nonzero, which TUTORIAL clears first (`TUTORIAL@0x501`) and the TUMES scripts set (`$3$TUMES@0x252`) |
| BTANINIT, G[0x314dc6] [32] | BTANINIT (`INIT2@0x127`) | all four | FIELD (`FIELD@0xee48`, `0xfb92`), stopping once G[0x22622a + G[0x219ed6]] is nonzero |
| MPINIT, G[0x314de6] [32] | MPINIT (`INIT2@0x12c`) | all four | SETMAPDATA (`SETMAPDATA@0xba`), slot in G[0xd89eb], all 32 slots, each slot's USINIT after its MPINIT |
| USINIT, G[0x314e06] [32] | USINIT (`INIT2@0x131`) | all four | SETMAPDATA (`SETMAPDATA@0xd2`), with MPINIT |
| CPINIT, G[0x314e46] [32] | CPINIT (`INIT2@0x136`) | all four | SETCP (`SETCP@0x36`), all 32 slots |
| CHECKSS1 to 4, G[0x226abc] [32][4] | columns 0 to 3: CHECKSS1 to CHECKSS4 (`INIT2@0x13b`..`0x14a`) | `$1$` columns 2, 3; `$2$` 0 to 3; `$3$` 0 to 2 | CHECKSS, column by column, all 32 slots of each (`CHECKSS@0xa3`..`0xeb`) |
| SETSSBONUS, SETSSDAMAGE, SETSSABSORB, G[0x226b3c] [32][3] | columns 0 to 2 (`INIT2@0x14f`..`0x159`) | `$1$` column 2; `$2$` 0 and 1 | column 0 by CALCDAMAGE (`CALCDAMAGE@0x59f`); column 1 by CALCDAMAGE (`CALCDAMAGE@0x8b2`) and CALCART (`CALCART@0x315`) |
| SKACT, G[0x226b9c] [32][2] | column 1: SKACT (`INIT2@0x15e`) | none | column 0 by CHECKACT, stopping once G[0x22848e] is nonzero (`CHECKACT@0x8d`); column 1 by FIELD (`FIELD@0x7b36`) |

The RTN_M scripts are no chain: G[0x229a9d + kind] holds one script per routine kind, 34 of kinds 1 to 62 from INIT2
(`INIT2@0x163`..`0x208`), and MVRTN calls the one a routine step names (`MVRTN@0x103`, `0x271`).

## Scenes, extras and progression

### Mode loop and the scene pass

G[0x0] is the mode and G[0x1] the mode a pass leaves for; CAMP copies the mode into G[0x2] before a walk when it is not
1 (`CAMP@0x38`..`0x46`). GAMESTART starts a new game in mode 5 (`GAMESTART@0x2390`).

| G[0x0] | runs | at |
|---|---|---|
| 1 | the scene pass | `SYSTEM4@0x334`..`0x6f2` |
| 2 | NOVEL | `SYSTEM4@0x703` |
| 4 | FIELD | `SYSTEM4@0x738` |
| 5 | CAMP | `SYSTEM4@0x74c` |
| other | 不正な実行モード, and the game exits | `SYSTEM4@0x752`..`0x75a` |

Before each pass, the queue: while G[0x7ed9] < G[0x7ed8], mode 1 and G[0x46e7] = G[0x57c8 + G[0x7ed9]]; past the end
both counts clear and G[0x1] becomes the mode when positive (`SYSTEM4@0x2ee`..`0x32f`).

The scene pass:

1. G[0x1b64] = G[0xdbcc5 + G[0x46e7]], the scene's script, unless G[0x314e86] is set; SC0000 when it is 0
   (`SYSTEM4@0x342`..`0x36a`).
2. Unless G[0x473b] is set: when G[0x57c0] is set, only the elements from 0x497c8 are erased (`SYSTEM4@0x3a3`),
   else every retained object is cleared and the screen polygon rebuilt (`SYSTEM4@0x3fa`..`0x444`).
3. Fonts, then the script (`SYSTEM4@0x51b`), then the sound and the graphic objects released
   (`SYSTEM4@0x52e`..`0x62b`).
4. The seen flag: G[0xaaa85 + scene] = 1, stored in the shared profile, when G[0x12274c], G[0x314e86],
   G[0x314e88], G[0x314e87] and G[0xd89db] are all 0 and the scene is 0 to 9999 (`SYSTEM4@0x647`..`0x6bc`).
5. G[0x7ed9] steps on through the queue, or G[0x1] becomes the mode (`SYSTEM4@0x6c0`..`0x6ed`).

### Played and seen flags

| cell | holds | written by | read by |
|---|---|---|---|
| G[0x1b80 + scene], 10000 | played | the scene's own script, as its body starts (`SC0000@0xe60`, `SC1000@0xe60`, `SC2000@0xe60`) | SCJUMP's rules (`SCJUMP@0xab`), CAMP (`CAMP@0x1240`), CHECKMISSION, FIELD, GAMESTART, MVRTN, ADDITEM |
| G[0xaaa85 + scene], 10000 | seen, kept in the shared profile | the scene pass (`SYSTEM4@0x6a9`) | SETINFO, loading them first (`SETINFO@0x2c`), and 91 scene scripts (`$1$SC2060@0xdb5`) |
| G[0xd8a61 + scene], 10000 | offered: SCJUMP's context 3 marks | SCJUMP | CAMP (`CAMP@0x134b`) |

SETADVFLAG clears the offers before a walk: G[0xd8a60] = 0x7fffffff and G[0x7ed8] = 0 always; in context 2 with
G[0xdb941] set, G[0xdb559..] [1000] to 0x7fffffff and G[0xdb171..] [1000] to 0; in context 3 G[0xd8a61..] [10000] to 0
(`SETADVFLAG@0x0`..`0x3c`). CAMP, FIELD, PRISON and PRISONTREAT call it (`CAMP@0x20ea`, `FIELD@0x11eb3`,
`PRISON@0x22f9`, `PRISONTREAT@0x18ed`).

### SCJUMP

The caller sets the context in G[0x46e8], runs SETADVFLAG and walks the SCJUMP chain. A rule tests played flags and the
scenario G[0x42f4] and does one of four things: choose (G[0x0] = 1, G[0x46e7] = scene, G[0xd8a60] = its priority, only
while G[0xd8a60] is greater, `SCJUMP@0xc7`..`0xdf`, so the first rule of the least priority wins), queue (G[0x57c8 +
G[0x7ed8]] = scene, `SCJUMP@0x1bc`), list (G[0xdb171 + k] = scene, G[0xdb559 + k] = priority; PRISON reads G[0xdb171 +
G[0x123576]], `PRISON@0x139f`) or mark (G[0xd8a61 + scene] = 1). Priorities are 10, or 9 for six rules of context 11.

| context | set by | rules (base, `$1$`, `$2$`, `$3$`, `$11$`) | scenes |
|---|---|---|---|
| 0 | FIELD, four sites (`FIELD@0x6c23`) | none | |
| 1 | CAMP (`CAMP@0xb1`) | choose: 2, 0, 2, 3, 0 | 0, 5; 10, 15; 20, 25, 26 |
| 2 | PRISON (`PRISON@0xa`), PRISONTREAT (`PRISONTREAT@0x6eb`) | queue and list: 28, 0, 12, 6, 0 | 1000 to 1095 |
| 3 | CAMP (`CAMP@0xf6b`) | mark: 25, 0, 23, 39, 1 | 1500 to 1628, 2079 |
| 4 | FIELD, at its start (`FIELD@0x22`) | choose: 53, 6, 29, 36, 3 | 2000 to 2146 |
| 5 | FIELD, when G[0x8b0c9] = 1 (`FIELD@0x11a4a`) | none | |
| 6 | CAMP, at its start (`CAMP@0x33`) | choose: 53, 6, 30, 37, 3 | 3000 to 3146 |
| 7 | FIELD (`FIELD@0x416d`) | choose: 28, 0, 14, 11, 0 | 3500 to 3624 |
| 8 | FIELD (`FIELD@0x474d`) | choose: 10, 0, 4, 6, 0 | 3560 to 3569, 4000 to 4015 |
| 9 | FIELD (`FIELD@0x9239`) | none | |
| 10 | FIELD, for each of G[0x8d186..] (`FIELD@0x695c`) | choose: 98, 0, 82, 32, 0 | 5000 to 5115 |
| 11 | FIELD, four sites (`FIELD@0x6a9b`) | choose: 17, 1, 17, 17, 0 | 2066, 5500 to 5556 |
| 12 | FIELD (`FIELD@0x8eea`) | none | |

The layers keep apart by scenario: the base has 276 tests of G[0x42f4] = 0, `$1$` 13, `$11$` 6, `$2$` 203 of 1 and `$3$`
181 of 2. 622 scenes are reached by a rule.

### SCINIT

Scenes keyed by scene number, 0 to 5556, in four arrays 10000 apart. Records: 265 base, 13 `$1$`, 173 `$2$`, 172 `$3$`,
7 `$11$` (630); the base writes scenes 3560 to 3569's context twice, 7 then 8 (`SCINIT@0xba4`..`0xcc1`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0xdbcc5] | 1 | 630 | script ids, SC0000 to `$11$` scripts | the scene's script; SYSTEM4 plays it (`SYSTEM4@0x350`) |
| G[0xde3d5] | 1 | 630 | 1 to 11 | the SCJUMP context whose rules choose the scene; read by no script |
| G[0xe0ae5] | 1 | 630 | 10, or 9 for 4 | the scene's priority in SCJUMP; read by no script |
| G[0xe31f5] | 1 | 87 | 1 | over the field: FIELD copies it to G[0x57c0] (`FIELD@0x11cc5`), which keeps the field's screen (`SYSTEM4@0x39c`) |

### CGINIT

Gallery entries keyed by entry id, 1 to 1255: 601 base (1 to 601), 10 `$1$` (602 to 611), 11 `$11$` (612 to 622), 309
`$2$` (623 to 931), 324 `$3$` (932 to 1255). Capacity 3000: SETMEMOIR walks ids 1 to 2999 (`SETMEMOIR@0x42`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0xea728] | 3 (columns 0, 1) | 1255 | pictures | column 0 the CG, whose unlock SETMEMOIR checks (`SETMEMOIR@0xaf`); column 1 a second picture, 430 base, drawn over it by CGVIEWER (`CGVIEWER@0x12d5`) and by the scene scripts that show the CG (`$1$SC2060@0x15afb`) |
| G[0xeca50] | 1 | 1255 | 1 to 31 | the tab: row value - 1 of the grid (`SETMEMOIR@0x5e`); the base 1 to 4, `$1$` 21, `$2$` 22 and 23, `$3$` 24 and 25, `$11$` 31 |
| G[0xed608] | 1 | 1255 | 1 to 25 | the thumbnail on the tab (`SETMEMOIR@0x6c`) |
| G[0xee1c0] | 1 | 1255 | 1 to 31 | the picture within the thumbnail; nonzero marks a record (`SETMEMOIR@0x50`) |
| G[0xf04e8] | 1 | 1 (entry 1) | EV003AAL | a second picture whose unlock also counts (`SETMEMOIR@0xc6`..`0xe9`) |

SETMEMOIR builds the gallery grid G[0xf10cb] [40][2500] at 100 x (thumbnail - 1) + picture - 1: the entry id when
unlocked, -1 when not, with per-thumbnail counts G[0x10976b] and G[0x109b53] [40][25] and the totals G[0xf10c9],
G[0xf10ca] and G[0xf10c8], the percent (`SETMEMOIR@0x0`..`0x173`). CGVIEWER reads G[0xeed78] and G[0xef930], which no
table writes (`CGVIEWER@0x1297`, `0x12aa`).

### SPINIT, MUINIT and SNINIT

Replays keyed by 10 x page + slot (`HMODE@0xcc3`): 44 base (pages 0 to 4 and 30), 27 `$2$` (pages 11 to 13 and id 302),
31 `$3$` (pages 14 to 16 and id 303), 1 `$11$` (id 200).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x109f3d] | 1 | 103 | SP scripts; on page 30 movies | what plays (`HMODE@0x1006`); SETMEMOIR counts the unlocked ones into G[0x10a288] [40][10], G[0x10a286] and G[0x10a287] (`SETMEMOIR@0x1cf`..`0x20f`) |
| G[0x10a0cd] | 1 | 103 | 2, or 1 on page 30 | the kind (`HMODE@0x95d`) |
| GS[0x2cbd] | 1 | 103 | titles | the title (`SETEROS@0x59`) |

Music tracks 1 to 21, base only:

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x10a418] | 1 | 21 | resources | the unlock (`SETMEMOIR@0x2b3`) |
| G[0x10a47c] | 1 | 21 | 2 to 52 | the BGM track MMODE plays (`MMODE@0x952`) |
| G[0x10a4e0] | 1 | 21 | 1 | the page (`SETMEMOIR@0x277`) |
| G[0x10a544] | 1 | 21 | 1 to 21 | the slot (`SETMEMOIR@0x285`) |
| GS[0x2e4d] | 1 | 21 | titles | the title; no listing names GS[0x2e4d] itself |

SETMEMOIR builds G[0x10a5d3] [40][24] and the counts G[0x10a5d1], G[0x10a5d2] and G[0x10a5d0] from them
(`SETMEMOIR@0x231`..`0x303`).

BGM positions, G[0x10a994] [100][4] keyed by track: 18 base tracks, rows 3 to 36, and `$3$`'s one at row 61 (track 1 +
60). Columns 1 to 3 are written, column 0 never. INIT2 and MMODE pass columns 0 and 1 to op 0x35c and 2 and 3 to op
0x35d (`INIT2@0x62d`..`0x665`, `MMODE@0x95e`).

### EUINIT and the extras room

Guides keyed by guide id, 1 to 4: 1 base, 2 `$1$`, 3 `$11$`, 4 `$2$`. Capacity 20 (the arrays are 20 apart).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x10ab25] | 1 | 4 | 2, 21, 22, 11 | the character; nonzero marks a guide (`ROOM@0x27`) |
| G[0x10ab39] | 1 | 4 | 25, 50 | the weight ROOM draws the guide by into G[0x10ab24] (`ROOM@0x35`..`0xaf`) |
| G[0x10ab4d] | 1 | 4 | 52 | the BGM track ROOM plays (`ROOM@0xc4`); HMODE and MMODE read it too |
| G[0x10ab61] | 1 | 4 | pictures | the guide's picture (`ROOM@0x7ce`, `CGMODE@0xf50`) |
| G[0x10ab75] | 1 | 4 | pictures | the background (`ROOM@0x857`) |
| G[0x10ab89] | 5 | 3 (guides 2 to 4) | voices | five voices (`ROOM@0x72e`, `INFO@0xca`) |

### Picture lists

| list | written by | read by |
|---|---|---|
| G[0x314d84 + scenario], G[0x314d64 + scenario] | INIT2 (`INIT2@0x244`, 0x314d84 only), `$2$` and `$3$`AUTORUN | GAMESTART (`GAMESTART@0xc46`, `0x1dcf`) |
| G[0xf10a0 + tab] | INIT2, tabs 0 to 3; `$1$` 20; `$2$` 21, 22; `$3$` 23, 24; `$11$` 30 | CGMODE (`CGMODE@0xc99`, `0x1827`) |
| G[0x10a25d + page] | INIT2, pages 0 to 4; `$2$` 11 to 13; `$3$` 14 to 16; `$11$` 20 | HMODE (`HMODE@0xb23`, `0x1cb4`) |
| G[0x10a27b] | INIT2 (SO042Z), replaced by `$3$` | HMODE's page 30, the movies |
| G[0x10a5a8] | INIT2 (SO043A) | MMODE (`MMODE@0xb4a`) |
| G[0x123515..0x12351e] | INIT2 | PRECC (`PRECC@0xebb`) |

### VIINIT, CIINIT and BIINIT

Three books with the same frame: a current entry, a sort key per entry, the entry's name and three lines, 1000 ids.
SETINFO marks what is unlocked (INFO calls it): an entry with no condition is unlocked; otherwise the seen flags of the
scenes it names, scene + 1, decide (`SETINFO@0x46`..`0x131`, `0x148`..`0x27b`).

The glossary, keyed by entry id 1 to 36: 27 base, 2 `$1$` (28, 29), 1 `$11$` (30), 3 `$2$` (32 to 34), 2 `$3$` (35, 36).
The base also writes unlocking scenes for 31, which has no name and so no entry. G[0x1167d3] is the current entry
(`INFOVO@0x129e`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x1167d4] | 1 | 35 | 10 to 2120 | the sort key |
| G[0x116bbc] | 18 | 36 | scene + 1, or 1 | the unlocking scenes: SETINFO reads columns 0 to 5 (`SETINFO@0x70`, `0xb5`); each record writes columns 0, 6 and 12 alike |
| GS[0x5e09] | 1 | 35 | names | the name; a nonempty one marks an entry (`SETINFO@0x5b`) |
| GS[0x61f1] | 3 | 35 | lines | three lines (`INFOVO@0x129e`) |

G[0x11b20c] [1000], read by INFOVO with the current entry (`INFOVO@0x1203`), lies between the glossary and the character
book and is written by no table. SETINFO keeps the unlocks in G[0x312e20] [1000] and counts them in G[0x1167c8] and
G[0x1167ce].

The character book, keyed by entry id 1 to 24: 14 base, 1 `$1$` (15), 1 `$11$` (16), 5 `$2$` (17 to 21), 3 `$3$` (22 to
24). G[0x11b5f4] is the current entry (`INFOCH@0x1203`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x11b5f5] | 1 | 24 | 10 to 240 | the sort key |
| G[0x11b9dd] | 3 | 23 | the entry id | column 0 names a cell of G[0xaa69d], kept in the shared profile, that must also be set (`SETINFO@0x20b`..`0x24c`) |
| G[0x11c595] | 9 | 1 (`$3$`, entry 22) | scene + 1 | the unlocking scenes: SETINFO reads columns 0 to 2 (`SETINFO@0x172`, `0x1b7`); the record writes columns 0, 3 and 6 alike |
| G[0x11e8bd] | 1 | 18 | pictures | the picture (`INFOCH@0x1203`) |
| GS[0x6da9] | 1 | 24 | names | the name (`SETINFO@0x15d`) |
| GS[0x7191] | 3 | 24 | lines | three lines (`INFOCH@0x1297`) |

SETINFO keeps the character book's unlocks in G[0x313208] [1000] and counts them in G[0x1167c9] and G[0x1167cf].

The rules book, keyed by entry id 1 to 59: 58 base, and entry 22, 【システム】燐光石, whose sort key and name `$2$BIINIT` writes
(`$2$BIINIT@0x0`, `0x5`) and `$3$BIINIT` writes again with its three lines (`$3$BIINIT@0x0`..`0x14`). G[0x11eca5] is the
current entry (`INFOBA@0x1260`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x11eca6] | 1 | 59 | 10 to 590 | the sort key |
| GS[0x7d49] | 1 | 59 | names | the name (`INFOBA@0x816`) |
| GS[0x8131] | 3 | 59 | lines | three lines (`INFOBA@0x1260`) |

### GSINIT, OPINIT1 and OPINIT2

New-game options keyed by option id 1 to 31, base only (1 to 3, 11 to 15, 21, 23, 31); capacity 40.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x116797] | 1 | 11 | 1 to 4 | the kind: GAMESTART tests kind 1 (`GAMESTART@0x69e`) |
| GS[0x5d91] | 1 | 11 | チュートリアル, 難易度, ユニット成長 and others | the name |
| GS[0x5db9] | 2 | 11 | help | two lines (`GAMESTART@0x228d`) |

GAMESTART stores option 1's choice, the tutorial, in G[0xcd22] (`GAMESTART@0x6c9`).

Option items keyed by 100 x page + item, base only: 68 items on pages 1 to 4, 6 to 13 and 31. CONFIG1 shows pages 1 to
13, the page in its local 0x57b9 and the item in 0x57ba; CONFIGCV shows page 31, a speaker's colour and voice volume
(`CONFIGCV@0xf26`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| G[0x10abef] | 1 | 68 | 1 to 6 | the tab (`CONFIG1@0x139f`) |
| G[0x10bb8f] | 1 | 68 | 2 to 80 | the order within the page (`CONFIG1@0x13db`) |
| GS[0x2eb1] | 1 | 68 | names | the name (`CONFIG1@0x339d`) |
| GS[0x3e51] | 2 | 68 | help | two lines, at 200 x page + 2 x item (`CONFIG1@0x3b13`) |

Five arrays are keyed by 200 x page + item, [40][200]:

| array | ids | values | holds |
|---|---|---|---|
| G[0x10cb2f] | 64 | 1 to 7 | the control (`CONFIG1@0x1544`): 1 a gauge, 2 the master volume, 3 the other volumes, 4 a font, 5 a switch, 7 the one choice, 13/6 |
| G[0x10ea6f] | 19 | 1 to 4 | by gauge: 1 the text speed, 2 the auto-message times, 3 the colours and volumes, 4 the alphas (`CONFIG1@0x2d56`) |
| G[0x1109af] | 0 | | read beside the greatest value (`CONFIG1@0x103b`); no table writes it, so it is 0 |
| G[0x1128ef] | 19 | 100 to 10000 | the gauge's greatest value (`CONFIG1@0x10b3`) |
| G[0x11482f] | 19 | 1 to 100 | the divisor CONFIG1 shows the value by (`CONFIG1@0x35f1`) |

OPINIT2 writes the page order, G[0x11676f + page] = 10 to 120 for pages 1 to 4 and 6 to 13 (`CONFIG1@0x13cd`).

### TUINIT and TUMES

Tutorials keyed by tutorial id: 26 base (1 to 5, 11 to 17, 101 to 108, 201 to 206) and `$3$`'s 109. Each record writes
the window's x, 413, into G[0x11f476 + id] and its y, 655, into G[0x11f85e + id]. TUTORIAL places its window there for
G[0x123378] (`TUTORIAL@0x0`, `0xc`), then walks the TUMES chain (`TUTORIAL@0x531`), whose scripts read the same two
cells (`TUMES@0x45`, `0x61`). AWAKE, AWAKEEVENT, BREED, CAMP, FIELD and eight other scripts call TUTORIAL.

### What is saved

The saved prefix is G below 0xd89c4, GS below 0x3f2 and GF below 1. Of this section's cells:

- Saved: the mode cells G[0x0], G[0x1] and G[0x2], the scene G[0x46e7] and context G[0x46e8], the queue G[0x57c8]
  and its counts G[0x7ed8] and G[0x7ed9], the played flags G[0x1b80], the seen flags G[0xaaa85], the scenario
  G[0x42f4], and every option cell of INITCONFIG, which also live in the shared profile (the fonts, GS[0x3eb] to
  GS[0x3ef], fall in the string prefix).
- Not saved, and rebuilt on every boot and load: this section's tables (all at G[0xdbcc5] and above), the
  chains and the RTN_M list, the picture lists, the append bits G[0x314da4], the offers G[0xd8a61], the listed
  scenes G[0xdb171] and G[0xdb559], the priority G[0xd8a60], and what SETMEMOIR and SETINFO build.
- G[0xd80ba], INITGAME's draws, are saved; GF[0x11..0x1c] are not.

## People: units, speakers, voices, classes and the characters' state

Six boot tables and one chain table, read for 天冥のコンキスタ (tenmei, AGE 4.82J) from its listings and the executed boot image
(base, then `$1$`, `$2$`, `$3$` and `$11$`, later writes winning). INIT2 runs CNINIT `INIT2@0xc9`, EBINIT `@0xcc`,
CLINIT `@0xd5`, BRINIT `@0xde`, AWINIT `@0xe1` and CVINIT `@0xe4`; each append's AUTORUN runs its own `$n$` layer of
each. CPINIT is slot 0 of the hook chain `cpinit_chain_script_ids` `G[0x314e46]` (`INIT2@0x136`), and each append's
AUTORUN puts its own layer in its selector's slot (`$1$AUTORUN@0x73` slot 1, `$2$` slot 2, `$3$` slot 3, `$11$` slot
11); SETCP clears its cells and calls every nonzero slot in order, with no stop flag (`SETCP@0x0`..`0x4e`): code run on
demand, with no cell in the boot image.

The part serves five mechanisms:

- **A speaker on the ADV page.** A scene sets the speaker `G[0x46e2]` and the name form `G[0x46e5]`; the page's routine
  (SC2010@0x1004..0x114b and the same in every scene) reads the speaker's sex and voice character from two arrays EBINIT
  writes on CNINIT's grid, picks a voice setting from CVINIT's map by voice character (else by sex), and mutes or arms
  the voice from the player's settings. The name plate comes from CNINIT's names and name forms.
- **Units and classes.** A unit id is an EBINIT record: a name, a sex, a faction, a class and a start level, base values
  and growth for HP, SP and seven stats, three items and three skills. A class id is a CLINIT record: a name, a faction,
  move and jump, terrain adaptation, flat and per-level bonuses, stat caps, a level cap, four skills with the levels
  that teach them, a lab research requirement and a summon cost, a picture and 40 voices. A character is a unit below
  100 (1..13, 16, 21 and 22), whose class is 10 × unit + 1 (unit 1 class 11). 144 of the other units have the class of
  their own id.
- **The roster.** ADDUNIT puts a unit into one of 1,000 roster slots, a character into the slot of its own id, and
  computes its HP, SP and stats from the unit's base and growth and the class's growth bonus times the level; UNITECH
  joins a character. CALCSPEC copies a slot's class into a battle slot. All of it is saved.
- **輪廻 (class change).** BRINIT's rules say which class a unit can turn into, from which class, at what level and stats,
  for what money, and what other unit it consumes; SETCCTABLE lists each class's targets, SETLINK the class trees, and
  SELCC and PRECC carry the change out. Rules 0 and 1 are the two resets, 輪始 and 廻清.
- **Awakening (覚醒).** AWINIT gives 14 characters 3 to 14 goals each (goal numbers 1..24): a scene or a battle, unlocked
  at a level, that pays money, a skill, or a raise of two army capacities CALCFACT sums.

| table | records | ids | capacity | leader | base | `$1$` | `$2$` | `$3$` | `$11$` |
|---|---|---|---|---|---|---|---|---|---|
| CNINIT (speakers) | 203 | 1..973 | 1000 | `GS[0x8ce9]` | 97 | 3 | 54 | 45 | 4 |
| EBINIT (units) | 203 | 1..973 | 1000 | `G[0x120801]` | 97 | 3 | 54 | 45 | 4 |
| CVINIT (voice settings) | 22 | 0..21 | 1000 | `G[0x120fd1]` | 16 | 1 | 3 | 1 | 1 |
| CLINIT (classes) | 228 | 11..973 | 1000 | `GS[0xc0e8]` | 98 | 3 | 65 | 57 | 5 |
| BRINIT (class changes) | 145 | 0..965 | 1000 | `G[0x1415f9]` | 56 | 2 | 43 | 43 | 1 |
| AWINIT (awakening goals) | 114 | 30 × character + goal, 31..633 | 1000 × 30 | `GS[0xcca0]` | 25 | 6 | 28 | 51 | 4 |
| CPINIT (a class's look, on demand) | 234 class branches | classes 11..973 | one at a time | | 98 | 6 | 66 | 59 | 5 |

The `$3$` layers of CNINIT and EBINIT restate speaker and unit 16 (`$3$CNINIT@0x0`..`0xa` writes its picture and name
again, the same values), which makes 203 records of 202 ids; `$3$EBINIT` adds the one cell base EBINIT leaves out, unit
16's faction (5). No other layer of these six tables writes a cell an earlier layer wrote: every layer adds records.
CPINIT's layers do overlap: classes 501..503 have a branch in the base and in `$1$`, 534 in the base and in `$2$`, 706
and 707 in `$2$` and in `$3$`; SETCP runs every slot in order, so the later layer's writes win. Every boot array of the
part lies above the saved prefix (integers below `0xd89c4`, strings below `0x3f2`), so none of it is saved; INIT2
rebuilds them at every boot and every load. The roster, the characters' join states, the awakening goals' states and
several marks the game copies out of the tables lie below the prefix and are saved ("The characters' state" and "What is
saved" below).

### Where the arrays lie

CNINIT, EBINIT and CVINIT interleave on one grid, 697 mod 1000: `speaker_history_pictures` `G[0x11fc49]` `[1000][2]`
(CNINIT), then `unit_sexes` `G[0x120419]` and `unit_voice_characters` `G[0x120801]` (EBINIT; the sexes are † in EBINIT's
own layout, off its grid), `voice_setting_by_character` `G[0x120be9]` and `voice_setting_colors` `G[0x120fd1]` (CVINIT).
The ADV page's three cells `G[0x1213b9]` .. `G[0x1213bb]` follow, and they shift the rest of CVINIT's arrays by three
(700 mod 1000): `G[0x1213bc]`, `G[0x1217a4]`, `G[0x121b8c]` and `G[0x121f74]` `[1000][2]`. Their strings run
`GS[0x8ce9]`, `GS[0x90d1]` `[1000][6]` (CNINIT), `GS[0xa841]` `[1000][3]` and `GS[0xb3f9]` (CVINIT), 1,000 apart.

EBINIT's other arrays lie on a grid of 335 mod 1000, from `unit_append_stamps` `G[0x123577]` to `unit_initial_skills`
`G[0x12a2d7]` `[1000][3]`, with one unwritten array between `G[0x12395f]` and `G[0x12412f]` (`G[0x123d47]`, which no
script names). `current_unit_id` `G[0x123576]` is the cell just below the grid and `current_class_id` `G[0x12ae8f]` the
cell just above it. CLINIT's arrays run on from `G[0x12ae90]` (336 mod 1000) to `class_voices` `G[0x1379b0]`
`[1000][40]`, which ends at CPINIT's nine cells `G[0x1415f0]` .. `G[0x1415f8]`; BRINIT's follow from `G[0x1415f9]` (345
mod 1000), with one unwritten array `G[0x1419e1]` after the costs, to `class_change_stats` `G[0x143d09]` `[1000][14]`.
AWINIT's portraits `G[0x1473b9]` `[1000]` start 32 cells later on the same grid, and its goal arrays follow 30,000 cells
each, `G[0x1477a1]` to `awakening_goal_bonuses` `G[0x17abf1]` `[30000][2]`. The strings run on: EBINIT's `GS[0xb918]`
and `GS[0xbd00]`, CLINIT's `GS[0xc0e8]`, BRINIT's `GS[0xc4d0]` `[1000][2]` and AWINIT's `GS[0xcca0]` `[30000]`.

init_layout marks CLINIT's 140 cells `G[0x136c05]` .. `G[0x136ddd]` outside its arrays: they are
`class_research_requirements` `G[0x136a10]` for the 140 classes 501..973 (each record writes it just before its summon
cost, `CLINIT@0x31f1`), an array no record below 501 writes. BRINIT's 45 cells outside are `class_change_stats`, which
the records write through pointers (`BRINIT@0x262`..`0x27b`: row 82, column 7 × 1 + 4).

### CNINIT (speakers)

Speakers are 1-based: speaker 1 writes `GS[0x8cea]`. The full name leads, since every record writes it. 18 records write
a history picture before the name (`G[0x11fc4b]` for speaker 1, `CNINIT@0x0`), which gives init_layout's 5 writes before
a layer's first record; the leader declares that array (`arrays=`). The ids are EBINIT's (below), layer by layer.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x11fc49]` | 2 | 18 (col 0) | 18 distinct pictures | `speaker_history_pictures`: the face shown in the text history; HISTORY@0x15c7..0x15f9 takes column 1 when the line's history value is 4 or more (no record writes column 1) |
| `GS[0x8ce9]` | 1 | 202 | full names | `speaker_names`: 182 scenes read it ($1$SC2060@0x16f54 puts it on the plate) |
| `GS[0x90d1]` | 6 | 202 (col 0; col 1 13, cols 2 and 4 one each) | names, epithets (`蒼鎧の天使`) | `speaker_name_forms`: the plate's text by the scene's name form `G[0x46e5]` 0..5 ($1$SC2060@0x16f63..0x16f92) |

The plate ($1$SC2060@0x16f38..0x16f97): the full name when the routine's own test passes and the form is 0, else name
form `G[0x46e5]` when it is 0..5, else `？？？？`; it goes into `GS[0x3f2]`. When the form is 0 the scene sets
`speaker_met_marks` `G[0xaa69d + speaker]` to 1 and stores it in the shared profile (SC2010@0x16d71..0x16da7): the
speakers the player has met, which the voice options read (CVINIT below).

A speaker id is an EBINIT unit id: the page reads `unit_sexes[G[0x46e2]]` and `unit_voice_characters[G[0x46e2]]`
(SC2010@0x1036, @0x1042). EBINIT writes those two for 202 ids, the same ids CNINIT names.

### EBINIT (units)

Units are 1-based, by `current_unit_id` `G[0x123576]`: unit 1 writes `G[0x120802]`. Every record writes the voice
character first, which leads; it and the sex lie on CNINIT's grid (†, "Where the arrays lie"), the rest on EBINIT's.

- base 97: 1..10, 16, 201..203, 501..504, 511..513, 521..524, 531..535, 541, 542, 551..553, 561..577, 581, 582, 591,
  601..603, 611, 612, 621, 622, 631..633, 651..653, 661..664, 701..703, 711..713, 721, 722, 751, 752, 801, 811, 812,
  821, 822, 851..855, 901, 902, 951, 961 and 962;
- `$1$` 3: 21, 505 and 506;
- `$2$` 54: 11..13, 101, 204..208, 515, 516, 518, 519, 525..528, 536..540, 543, 546..548, 550, 578..580, 583, 596, 623,
  656, 657, 665, 666, 704, 706, 707, 723, 731, 732, 802, 824, 903, 906, 911..913, 916, 917, 952 and 963;
- `$3$` 45: 16 (restated), 102, 103, 209..211, 507, 508, 517, 529, 530, 544, 554, 584..586, 592, 593, 597..599, 613,
  624, 654, 667, 705, 708..710, 714, 724, 741..744, 753, 803, 856, 857, 904, 907, 908, 918, 964 and 965;
- `$11$` 4: 22 and 971..973.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x120419]` † | 1 | 201 | 1..3 (1×44, 2×95, 3×62) | `unit_sexes`: every scene's speaker routine (SC2010@0x1036), SETCCTABLE@0x13d |
| `G[0x120801]` | 1 | 202 | 1..973, 171 distinct | `unit_voice_characters`, the leader: a speaker id, the key of `voice_setting_by_character` (SC2010@0x1042..0x1065); 31 units name another (unit 211 names 16) |
| `G[0x123577]` | 1 | 106 | 1, 2, 3, 11 | `unit_append_stamps`: the append a record comes from (`$n$` writes n); no script reads it |
| `G[0x12395f]` | 1 | 202 | 10..9730 | `unit_sort_keys`: SETLINK@0x118 walks the units in this order |
| `G[0x12412f]` | 1 | 170 | 5..300 | `unit_gauge_maxima`: SETUN@0xb4 copies it into the battle slot's `G[0x8eeb1]`, the most `G[0x8eee3]` fills to (FIELD@0x7513..0x75fd), drawn as a bar (DRAWSTATUS@0x3da); what a full gauge does is not decoded |
| `G[0x124517]` | 1 | 201 | 1..5 | `unit_factions`: AFINIT's names 天, 冥, 理, 造, 神 (`GS[0xb8ef]` ..); SETUN@0x8e takes it where the class has none |
| `G[0x1248ff]` | 1 | 201 | 11..973 | `unit_classes`: a CLINIT id; UNITECH@0x35, INIT2@0x43c, SETLINK@0x14a |
| `G[0x124ce7]` | 1 | 201 | 1..90 | `unit_start_levels`: UNITECH@0x46 gives it to ADDUNIT; CALCSPEC@0x14f takes it as an enemy's least level |
| `G[0x1250cf]` | 1 | 201 | 8..356 | `unit_base_hp`: ADDUNIT@0x192, × 100 |
| `G[0x1254b7]` | 1 | 200 | 2..148 | `unit_hp_growth`: hundredths of HP a level (ADDUNIT@0x1a0) |
| `G[0x12589f]` | 1 | 201 | 3..156 | `unit_base_sp`: ADDUNIT@0x1ca, × 100 |
| `G[0x125c87]` | 1 | 198 | 2..60 | `unit_sp_growth`: hundredths of SP a level (ADDUNIT@0x1d8) |
| `G[0x12606f]` | 7 | 201 | 1..50 | `unit_base_stats`: seven stats, ADDUNIT@0x21f, × 100 |
| `G[0x127bc7]` | 7 | 198 | 2..100 | `unit_stat_growth`: hundredths a level (ADDUNIT@0x231) |
| `G[0x12971f]` | 3 | 37 | items 101..3302 | `unit_initial_equipment`: UNITECH@0xcb..0x180 gives each with ADDITEM and puts it in a roster equipment slot when its kind allows; SETUN@0x215 for an enemy |
| `G[0x12a2d7]` | 3 | 199 | skills 1..1903 | `unit_initial_skills`: ADDUNIT@0x31c learns each and sets up to three |
| `GS[0xb918]` | 1 | 201 | names | `unit_names`: DRAWRESUME@0x5c2 and eight other screens |
| `GS[0xbd00]` | 1 | 201 | `貴族睡魔`, `睡魔`, `大天使` | `unit_race_names`: the unit's kind under its name |

**HP, SP and the seven stats.** ADDUNIT keeps two pools and seven stats, all × 100: `base × 100 + (growth + class
growth) × level`. The two pools are taken to be HP and SP: they are kept as a current value under a maximum in the
battle slot (`G[0x8dedf]` under `G[0x8df11]`, `G[0x8df75]` under `G[0x8dfa7]`, INIT2@0x512..0x533), and the skills'
texts name ＨＰ and ＳＰ as what a skill restores (`自身のＨＰを「５」回復` at SKINIT@0x87a, `自身のＳＰを「３」回復` at SKINIT@0x8a2). BRINIT's
texts name six of the seven stats by column ("BRINIT (class changes) and SETCCTABLE, SETLINK" below): 0 腕力, 1 魔力, 2 敏捷,
3 技量, 4 幸運 and 5 防御; no text names column 6. INIT2's inline array `G[0x123563]` (0, 1, 2, 3, 5, 6, 4; `INIT2@0x96`) is
the order DRAWRESUME@0xb9 and DRAWUNITLIST@0x1045 show them in.

### CVINIT (voice settings)

Settings are 0-based: 0 ナレーション, 1..3 the generic voices (一般男性, 一般女性, 一般その他), 4..21 the characters'. The colour leads.
Base 0..15; `$1$` 16; `$2$` 18..20; `$3$` 21; `$11$` 17. CVINIT writes the map by voice character too, a record's
character's cell (setting 4, クラウス, writes `G[0x1213c0]` = 1 and `G[0x120bea]` = 4, `CVINIT@0xb4`..`0xb9`); the leader
declares that array, which is keyed by voice character, not by setting.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x120be9]` † | 1 | 18 (characters) | settings 4..21 | `voice_setting_by_character`: keyed by voice character; SC2010@0x1049..0x1065 takes it for `unit_voice_characters[speaker]`, else the generic setting by sex (1 → 1, 2 → 2, else 3) |
| `G[0x120fd1]` | 1 | 22 | RGB colours (`0xffffff`, `0xffe100` ..) | `voice_setting_colors`, the leader: a setting's default name colour; INIT2@0x281..0x2e2 copies it into `voice_name_colors[setting]` where that is negative and stores it in the shared profile; INITCONFIG4, CONFIGCV |
| `G[0x1213bc]` | 1 | 18 | speakers 1..203 | `voice_setting_speakers`: CONFIG2@0x1119..0x114d hides a setting until `speaker_met_marks` of its speaker is set (loaded from the shared profile) |
| `G[0x1217a4]` | 1 | 22 | 10..1000 | `voice_setting_sort_keys`: CONFIG2@0x10c2 |
| `G[0x121b8c]` | 1 | 21 | voice resources | `voice_setting_samples`: the sample voice (the asset index names `.XWM` voices); CONFIG2, CONFIGCV |
| `G[0x121f74]` | 2 | 22 | pictures | `voice_setting_pictures`: CONFIG2, CONFIGCV |
| `GS[0xa841]` | 3 | 22 | name, description, cast (`？？？？` for 0..3) | `voice_setting_labels`: CONFIG2, CONFIGCV |
| `GS[0xb3f9]` | 1 | 3 (1..3) | `男性のモブキャラ（…）` .. | `voice_setting_descriptions`: what the generic voices are for; CONFIG2 |

The page (SC2010@0x101b..0x114b): with no speaker (`G[0x46e2]` < 0) `current_speaker_sex` `G[0x1213bb]` and
`current_voice_setting` `G[0x1213ba]` are 0; otherwise the sex is `unit_sexes[speaker]` and the setting comes from the
map or the sex. `current_voice_muted` `G[0x1213b9]` is 1 when the option `G[0x42f9][setting]` is 1, or when `G[0x57c1]`
is 1, the speaker is male and bit 0 of `male_voice_off` `G[0xcd23]` is set; then no voice plays, else the volume is
`G[0xcd37][setting]` (SC2010@0x1138). `voice_name_colors` `G[0xd11f]` `[setting]` colours the name and the text by
`speaker_colour_bits` `G[0xcd2c]` (SC2010@0x1718b..0x171cf into `G[0xd8a5a]` and `G[0xd8a59]`).

### CLINIT (classes)

Classes are keyed by class id, `current_class_id` `G[0x12ae8f]`: class 11 writes `GS[0xc0f3]`. The name leads. A
character's classes are 10 × unit + 1 and on (unit 1: 11..17), the summonable classes 501..973 (the 140 that have a
summon cost).

- base 98: 11..14, 21..24, 31..33, 41..43, 51..53, 61..63, 71..73, 81..83, 91..93, 101..103, 401..403, 501..503,
  511..513, 521, 522, 531..534, 541, 542, 551..553, 561..565, 571, 572, 575, 581, 582, 591, 601, 602, 611, 612, 621,
  622, 631, 632, 651, 652, 661..663, 701, 702, 711, 712, 721, 722, 751, 752, 801, 811, 812, 821, 822, 851..853, 855,
  901, 902, 951, 961 and 962;
- `$1$` 3: 211..213;
- `$2$` 65: 15, 25, 34, 44, 54, 64, 74, 84, 94, 104, 111..113, 115, 116, 121, 122, 131, 132, 404..408, 515, 516, 518,
  519, 525..528, 536..539, 543, 546, 547, 550, 578, 579, 583, 596, 623, 656, 657, 665, 666, 704, 706, 707, 723, 731,
  732, 802, 824, 903, 906, 911, 912, 916, 917, 952 and 963;
- `$3$` 57: 16, 17, 26, 35, 45, 55, 65, 75, 85, 95, 105, 117, 118, 123, 133, 161, 409, 410, 412, 413, 507, 508, 517,
  529, 530, 544, 554, 584..586, 592, 593, 597..599, 613, 624, 654, 667, 705, 708, 709, 714, 724, 741..743, 753, 803,
  856, 857, 904, 907, 908, 918, 964 and 965;
- `$11$` 5: 221, 222 and 971..973.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x12ae90]` | 1 | 228 | 110..9730 | `class_sort_keys`: SETLINK@0xf, INFOCL@0x8f0, LABO@0x9e4 |
| `G[0x12b278]` | 1 | 228 | 1 | `class_listed`: SETLINK, SETCCTABLE@0x3c, INFOCL@0x922 and GAMESTART@0x13b9 skip a class without it |
| `G[0x12b660]` | 1 | 228 | 1..5 | `class_factions`: SETUN@0x6a puts it in the slot's `G[0x8e3c1]`, else the unit's; BRINIT's faction rules test it |
| `G[0x12ba48]` | 6 | 228 | 1..2 | `class_terrain_adaptation`: CALCSPEC@0xa4 copies it into the slot's `G[0x8dc55]` `[6]`, adds the skills' rows of `skill_adaptations` `G[0x20eb25]` (CALCSPEC@0x6db..0x6fc) and clamps it to 0..2; INIT2 writes six adaptation names after 移動不可 (`GS[0xb912]` .. `GS[0xb917]`: 空中, 地上, 水上, 雪原, 溶岩, 荒地), taken to be the columns' |
| `G[0x12d1b8]` | 1 | 228 | 1..5 | `class_moves`: CALCSPEC@0x7 into the slot's `G[0x8e00b]`, clamped 0..9; MVSEEK@0xbb |
| `G[0x12d5a0]` | 1 | 228 | 1..9 | `class_jumps`: CALCSPEC@0x1a into `G[0x8e03d]`; FIELD@0x53e0..0x53f3 compares it with the difference of two `field_height_grid` `G[0x8b884]` cells |
| `G[0x12d988]` | 1 | 140 | −4..30 | `class_hp_bonuses`: CALCSPEC@0x2d into the slot's `G[0x8df11]` before the level's |
| `G[0x12dd70]` | 1 | 139 | −6..80 | `class_hp_growth`: added to the unit's (ADDUNIT@0x1a7) |
| `G[0x12e158]` | 1 | 125 | −2..25 | `class_sp_bonuses`: CALCSPEC@0x40 into `G[0x8dfa7]` |
| `G[0x12e540]` | 1 | 119 | −4..34 | `class_sp_growth`: ADDUNIT@0x1df |
| `G[0x12e928]` | 7 | 143 | −1..14 | `class_stat_bonuses`: CALCSPEC@0x69 into `G[0x8dd81]` `[7]` |
| `G[0x130480]` | 7 | 143 | −6..28 | `class_stat_growth`: ADDUNIT@0x23c |
| `G[0x131fd8]` | 7 | 228 | 8..50 | `class_stat_caps`: INIT2@0x366..0x38a adds half of each append bonus (`G[0x12356f]`); CALCSPEC, PRECC, ADDEXP |
| `G[0x133b30]` | 1 | 228 | 60 | `class_level_caps`: INIT2@0x305..0x344 adds `G[0x12356a]` and clamps it to 99; ADDUNIT@0x9d, CALCSPEC@0x170 |
| `G[0x133f18]` | 2 | 204 | bit masks | `class_equip_masks`: SETADAPT@0x11..0x2c copies the two words into `G[0x12278e]` and `G[0x12278f]`; taken to be the item kinds a class may equip |
| `G[0x1346e8]` | 1 | 228 | items 1001..1814 | `class_default_weapons`: weapons (ITINIT kind 2); SETUN@0xa8 puts it in the slot's `G[0x8e38f]` unless the unit equips a weapon |
| `G[0x134ad0]` | 4 | 226 | skills 1..1903 | `class_skills`: column 0 the class's own skill, learned at once; 1..3 learned at the level in `class_skill_levels` (ADDUNIT@0x3c9..0x53a) |
| `G[0x135a70]` | 4 | 207 (cols 1..3) | 5..80 | `class_skill_levels` |
| `G[0x136a10]` | 1 | 140 (501..973) | 1..94 | `class_research_requirements`: LABO@0x707 and LABOSTUDY compare `class_research_progress` with it ("outside" in init_layout) |
| `G[0x136df8]` | 1 | 140 | 300..50000 | `class_summon_costs`: LABO@0x7a6 and PRESUMMON@0x7e3 charge it × (10 + 2n) / 10; ADDUNIT@0x53d marks a slot whose class has none |
| `G[0x1371e0]` | 1 | 191 | 50..20000 | Not decoded: BARRACKEQUIP, PRISON, PRISONTREAT, ASSIGNSALLY, SELCC and three list builders read it |
| `G[0x1375c8]` | 1 | 228 | pictures | `class_pictures`: INFOCL, REMAINLIST |
| `G[0x1379b0]` | 40 | 158 (cols 0..31) | voice resources | `class_voices`: FIELD, PLAYCRY, ADDEXP, ASSIGNSALLY, DEFEATCH, SELSALLY, SHOWRECRUIT |
| `GS[0xc0e8]` | 1 | 228 | `人間と成った魔族` .. | `class_names`, the leader: DRAWRESUME@0x631 under the unit's name, INFOCL, SHOWRECRUIT |

**The appends' bonuses.** `$2$AUTORUN@0xbe`..`0xfe` and `$3$AUTORUN@0xb4`..`0xf4` each add 20 to `level_cap_bonus`
`G[0x12356a]`, 100 to `hp_cap_bonus` `G[0x12356d]`, 50 to `sp_cap_bonus` `G[0x12356e]` and 10 to each of
`stat_cap_bonuses` `G[0x12356f]` `[7]`. INIT2, after the AUTORUNs, adds the first to every class's level cap (capped at
99) and half of the last to its stat caps (`INIT2@0x2e8`..`0x394`); CALCSPEC caps a slot's HP at 200 plus the second and
its SP at 100 plus the third (CALCSPEC@0x942..0x9b3), and ADDEXP the same (ADDEXP@0x18c). With both appends the level
cap is 99, HP's cap 400 and SP's 200.

### BRINIT (class changes) and SETCCTABLE, SETLINK

Rules are keyed by the class they lead to: rule 12 makes class 12 (`BRINIT@0x23`..`0x41`). The cost leads. Rules 0 and 1
are the two resets SELCC offers beside the changes (`輪始`, `廻清`): 輪始 at level 2 or more returns a unit to level 1 for a
輪の宝珠, 廻清 returns it to its first class for a 廻の宝珠 (their texts, `BRINIT@0xa`..`0x1e`).

- base 56: 0, 1, 12..14, 22..24, 32, 33, 42, 43, 52, 53, 62, 63, 72, 73, 82, 83, 92, 93, 102, 103, 502, 503, 512, 513,
  522, 532, 533, 542, 552, 553, 562..565, 571, 572, 602, 612, 632, 652, 662, 663, 702, 712, 722, 752, 812, 822, 852,
  853, 902 and 962;
- `$1$` 2: 212 and 213; `$11$` 1: 222;
- `$2$` 43: 15, 25, 34, 44, 54, 64, 74, 84, 94, 104, 112, 113, 115, 116, 122, 132, 516, 519, 525, 527, 528, 534, 536,
  538, 539, 543, 547, 578, 583, 623, 657, 665, 666, 704, 707, 723, 732, 802, 903, 912, 917, 952 and 963;
- `$3$` 43: 16, 17, 26, 35, 45, 55, 65, 75, 85, 95, 105, 117, 118, 123, 133, 517, 529, 530, 544, 554, 584..586, 593,
  613, 624, 654, 667, 705, 708, 709, 714, 724, 742, 743, 753, 803, 856, 857, 904, 918, 964 and 965.

Each pair of columns is the unit's (0) and the material's (1), the unit the change consumes.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1415f9]` | 1 | 145 | 100..8000 | `class_change_costs`, the leader: money; SETBREEDLIST@0x15f compares it with `G[0xb27ec]`, SELCC@0x1ada shows it, PRECC@0xb23 |
| `G[0x141dc9]` | 2 | 143 (col 0), 17 (col 1) | classes | `class_change_sources`: column 0 the class the unit must have (12 needs 11), column 1 a class the material must have (`冥の素体` 550, `天の素体` 596) |
| `G[0x142599]` | 2 | 85 (col 1) | factions 1..4 | `class_change_factions`: column 1 the material's faction (`【理】` 3); CHECKVICT@0xa6 tests it against `class_factions`; column 0, the unit's, is never written (SETCCTABLE@0xda tests it) |
| `G[0x142d69]` | 2 | 8 (col 1) | 1, 2 | `class_change_sexes`: column 1 the material's sex (`【男】` 1, `【女】` 2); column 0 never written (SETCCTABLE@0x10d tests it against `unit_sexes`) |
| `G[0x143539]` | 2 | 126, 114 | levels 2..75 | `class_change_levels`: the unit's and the material's least level (12: 15 and 10) |
| `G[0x143d09]` | 14 | 45 cells | 6..40 | `class_change_stats`: columns 0..6 the unit's least stats, 7..13 the material's (rule 82 `幸運１５以上`: column 11 = 15); CHECKVICT@0x15d, SETVICTLIST, SETBREEDLIST |
| `GS[0xc4d0]` | 2 | 145 | `輪廻条件：LV１５以上`, `素材条件：LV１０以上の【理】` | `class_change_texts`: the two condition lines SELCC shows |

The texts follow the numbers but for one: rule 904's says `防御８以上`, its column 5 holds 9. Rule 539's second line reads
`基礎条件：敏捷２４以上の【理】`, but the 24 is in column 9, the material's.

**SETCCTABLE** (INIT2@0x48a) lists each class's targets in `class_change_targets` `G[0x311a98]` `[1000][4]`, the count
in `class_change_target_counts` `G[0x312a38]`: for every listed rule t with a cost, it adds t to its source class, or to
every class with a level cap where the rule names none; a class takes at most four, never itself, and not one whose
faction or sex differs from the rule's column 0 (SETCCTABLE@0x0..0x17f). **SETLINK** (INIT2@0x48d) builds the class
trees: `class_parents` `G[0x122ba6]` (the rule's source), `class_child_counts` `G[0x122f8e]`, and `class_root_units`
`G[0x1227be]`, the unit a class's tree starts from: a summonable class's own unit, else the first unit in sort order
whose class it is, else its root's (SEARCHROOT; SETLINK@0x0..0x1eb). PRECC and SELCC read all three. None is saved.

### AWINIT (awakening goals) and CALCFACT

Goals are keyed by 30 × character + goal (the records use goals 1..24): character 1's goal 2 writes `GS[0xccc0]`
(`指揮系統の高まり`, `AWINIT@0x23`). The name leads (`GS[0xcca0]`, capacity 30,000 in rows of 30). 14 characters have goals:
base 25 (character 1 six, 2 three, 3..10 two each), `$1$` 6 (characters 1 and 21, three each), `$2$` 28 (1..13,
character 11 four), `$3$` 51 (1..13, four each but 1's three) and `$11$` 4 (character 2). Each character's first record
writes its portrait first (`G[0x1473ba]`, `AWINIT@0x0`), which gives init_layout's one write before a layer's first
record; the portraits are keyed by character, not by goal, and not in the layout.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1473b9]` | 1 (per character) | 14 | pictures | `awakening_portraits`: a character with goals; AWAKE@0xdc2, AWAKEEVENT@0xc03, CALCFACT@0x27 and CAMP@0x1071 skip one without |
| `G[0x1477a1]` | 1 | 113 | 10..240 | `awakening_goal_sort_keys`: AWAKE@0x764, AWAKEEVENT@0x9f8 list the goals by it |
| `G[0x14ecd1]` | 1 | 113 | 1 | `awakening_goal_notices`: CAMP@0x10ed shows a notice while such a goal is open |
| `G[0x156201]` | 1 | 93 | 10..70 | `awakening_goal_levels`: the goal opens when the character's best level reaches it (CAMP@0x12e3) |
| `G[0x15d731]` | 1 | 88 | scenes 1500..2079 | `awakening_goal_scenes`: AWAKEEVENT@0x979 plays it (`current_scene_id` `G[0x46e7]`, `system_mode` 1); CAMP@0x133b opens the goal only while `scene_offer_marks` `G[0xd8a61]` `[scene]` is set |
| `G[0x164c61]` | 1 | 26 | stages 101..503 | `awakening_goal_battles`: AWAKEEVENT@0x94e starts it (`current_stage_id` `G[0x8d9fa]`, `system_mode` 4); CAMP@0x1304 checks the stage first |
| `G[0x16c191]` | 1 | 32 | skills 101..1901 | `awakening_goal_skills`: the reward, through ADDSKILL (AWAKEEVENT@0x224) |
| `G[0x1736c1]` | 1 | 45 | 2500..5000 | `awakening_goal_money`: the reward, added to `G[0xb27ec]` and held in 0..999999 (AWAKEEVENT@0x182..0x1c2) |
| `G[0x17abf1]` | 2 | 9 (14 cells) | 4..30 | `awakening_goal_bonuses`: the reward, added to the two army capacities by CALCFACT |
| `GS[0xcca0]` | 1 | 114 | goal names | `awakening_goal_names`: an empty name is no goal (CAMP@0x10b8) |

**The goals' state** is saved: `awakening_goal_states` `G[0xd50c]` `[30000]` and `awakening_achieved_bits` `G[0x14a3c]`
`[1000]` (bit g for goal g), with the selected character and goal in `awakening_selected_unit` `G[0xd50a]` and
`awakening_selected_goal` `G[0xd50b]`. CAMP recomputes `character_best_levels` `G[0x314592]` (the best level among the
roster's own units of each character, CAMP@0xfd8..0x1051), then for every goal not marked bit 4 clears bit 0 and sets
bits 0 and 16 again when the goal is open (CAMP@0x12b9..0x137c); a selected goal whose bit 0 is clear gets bit 4
(CAMP@0x1118..0x115f). AWAKEEVENT lists the goals with bit 0 or 4 set (AWAKEEVENT@0xa65); choosing one sets bit 1 and
plays its scene or battle (AWAKEEVENT@0x8f5..0x98e); a goal with bit 4 and no achieved bit pays its rewards, sets the
achieved bit and runs CALCFACT (AWAKEEVENT@0x108..0x261). **CALCFACT** (also INIT2@0x487 and GAMESTART@0x14bc) sets the
army capacities `army_capacities` `G[0x314590]` to 24 and 30 and adds each achieved goal's two bonuses
(CALCFACT@0x0..0xdf). CAMP shows them beside the counts `G[0x31030c]` `[2]` (CAMP@0x17f0..0x183a), and while the second
count is over the second capacity CAMP refuses its first menu entry with a buzzer (CAMP@0xaa1..0xad3) and AWAKEEVENT
refuses to start a goal (AWAKEEVENT@0x8de..0x8f4). What the two counts count is not decoded.

### CPINIT (a class's look, on demand)

Run by SETCP for `current_class_id` (and `current_unit_id`), from SETUN@0x127 when a unit takes a battle slot. SETCP
first sets `class_look_scale` `G[0x1415f0]` to 100 and the eight pictures `class_look_pictures` `G[0x1415f1]` `[8]` to 0
(`SETCP@0x0`..`0x14`). A branch per class writes the scale (mostly 50, 28..60) and the pictures (CPINIT@0x0..0x3b for
class 11); 28 of the base's branches, 3 of `$1$`'s, 11 of `$2$`'s and 14 of `$3$`'s then test a unit and write that
unit's own pictures over them (CPINIT@0x897: unit 504 in class 501). The classes: base 98 (11..962), `$1$` 6 (211..503),
`$2$` 66 (15..963), `$3$` 59 (16..965), `$11$` 5 (221..973).

| cell | holds |
|---|---|
| `G[0x1415f0]` | the scale, a percentage: SETUN@0x12a into the slot's `G[0x8efdd]`, which ASSIGNSALLY@0xce8 and DRAWGROW@0x27b pass to `gfx-set-scale-current` |
| `G[0x1415f1]` .. `G[0x1415f3]` | three pictures (the asset index's `CP…` files), SETUN into the slot's `G[0x8f00f]` `[3]` |
| `G[0x1415f4]`, `G[0x1415f5]` | two pictures (`CB…`), SETUN into `G[0x8f0a5]` `[2]` |
| `G[0x1415f6]` | a picture (`CB…AC`) that DRAWRESUME@0x40b, DRAWUNITLIST, PRECC, PRISON and SHOWPOP read |
| `G[0x1415f7]` | a picture (`CI…`), SETUN into `G[0x8f109]` |
| `G[0x1415f8]` | a picture (`CR…`), SETUN into `G[0xd895c]` |

What the eight pictures show, from decoding the files of unit 1's look (2026-11-30); a value is an asset index raw
index (`0x1c0d` is `CP001AA.AGF`). The look of each of the 228 classes and the 201 units writes pictures 2 and 5;
80 of the classes' looks and 38 of the units' write a bust, and 77 and 33 the standing picture (the rest leave them 0).

| picture | file | size | what it is |
|---|---|---|---|
| 0 | `CP…AA` | 1000 × 1000 | the walking sheet, 4 × 4 frames |
| 1 | `CP…AB` | 750 × 1000 | the acting sheet |
| 2 | `CP…AZ` | 800 × 250 (a few looks' frames are 210 to 240 wide) | a strip of four standing frames |
| 3 | `CB…AA` | 500 × 480 | the bust |
| 4 | `CB…AB` | 920 × 1000 | the full standing picture |
| 5 | `CB…AC` | 256 × 300 | the captured sprite: the unit's head bound in rope, as it is shown captured (the user) |
| 6 | `CI…A` | 1800 × 1100 | the cut-in |
| 7 | `CR…A` | 520 × 160 | the retreat banner, a spoken line drawn into it |

None is saved, and SETCP rebuilds them for every slot.

### The characters' state

**The roster.** 1,000 slots, keyed by `current_roster_slot` `G[0x31497b]`, all below the prefix and saved:

| array | cells per slot | holds |
|---|---|---|
| `G[0xbb8dc]` | 1 | `roster_flags`: bit 0 in use, bit 1 the army's own (ADDUNIT kind 0), bit 2 kind 1 (ADDUNIT@0xd1..0x10f); CAMP@0x1001 tests `& 7 == 3` |
| `G[0xbbcc4]` | 1 | `roster_join_order`: one more than the largest (ADDUNIT@0x114..0x130); a slot from 100 up whose join order is 0 is free |
| `G[0xbc0ac]` | 1 | `roster_units`: the unit id |
| `G[0xbc494]` | 1 | `roster_classes`: the class id |
| `G[0xbc87c]` | 1 | `roster_levels` |
| `G[0xbcc64]` | 1 | `roster_exp`: 0 at joining; ADDEXP reads and writes it |
| `G[0xbd04c]` | 1 | `roster_hp`: HP × 100 (ADDUNIT@0x1bc) |
| `G[0xbd434]` | 1 | `roster_sp`: SP × 100 |
| `G[0xbd81c]` | 7 | `roster_stats`: the seven stats × 100 |
| `G[0xbf374]` | 3 | `roster_equipment`: items; UNITECH@0x163 |
| `G[0xbff2c]` | 3 | `roster_skills`: the skills set, up to three (ADDUNIT@0x3af, @0x523) |
| `G[0xc0ae4]` | 65 | `roster_learned_skills`: bits, skill s at bit s mod 31 of word s ÷ 31 (ADDUNIT@0x33e..0x357) |
| `G[0xd0cb4]` | 1 | `roster_unsummonable`: 1 when the class has no summon cost (ADDUNIT@0x53d..0x54b); BARRACKEQUIP, PRISON, SELCC |

`G[0xd08cc]` `[1000]`, between the learned skills and `roster_unsummonable`, is read by ASSIGNSALLY, SELSALLY, FIELD and
DEFEATCH and not decoded. `G[0xbb8db]`, the cell below the flags, is not a slot: PRISON, BARRACK, BREED and SELSALLY set
and reset its bit 16, and GAMECLEAR stores it.

**ADDUNIT** takes the unit in `current_unit_id`, the class in `current_class_id`, a kind in `G[0xdb942]` (0 or 1) and a
level in `G[0xdb943]` (clamped to 1..`class_level_caps`). A unit below 100 takes the slot of its own id, and fails (slot
0) when that slot has a level; another takes the first free slot from 100 (ADDUNIT@0x1e..0x15f). It writes the slot's
unit, class and level, zeroes its experience, equipment, skills and learned skills, computes HP, SP and stats, learns
the unit's three skills and the class's first, then each class skill whose level the unit has reached
(ADDUNIT@0x162..0x53a). Unless `G[0x12274c]` or `G[0x314e88]` is set, it marks each skill in `skill_known_flags`
`G[0xae135]` `[2000]` and the class in `class_joined_marks` `G[0xd37ad]` and `class_seen_marks` `G[0xae905]` (the second
two shared-profile marks too), and it raises `class_best_levels` `G[0xd8152]` to the level (ADDUNIT@0x53d..0x5db).

**UNITECH** joins the unit in `join_unit_id` `G[0x31497a]`, with a kind in `G[0xdb942]`. A unit of 100 or more is added
at its start level and class. A character (below 100) is added only while bit 0 of its `character_join_states`
`G[0xbb877]` `[100]` is clear and the kind is not 2; it then gets its initial equipment (UNITECH@0x58..0x183). Then its
state gets bit 0, bit 1 unless the kind is 1, bit 2 for kind 2 (cleared otherwise) and bit 16, and loses bit 17; with
bits 0..2 at 3 it sets `character_joined_marks` `G[0xb2786]` (UNITECH@0x186..0x210). FIELD copies the join states to
`G[0xd109c]` and back (FIELD@0xa14c, @0xa4b0).

**INIT2 and GAMESTART re-add the characters.** After the AUTORUNs, while `load_restore_pending` `G[0xd89c6]` is set
(CALLBACK_LOAD@0x25d sets it), INIT2 walks slots 1..99: a slot in use, or with a level, whose unit is 0 loses its level
and is added again from EBINIT, kind 0 when bit 1 is set and kind 1 otherwise (INIT2@0x397..0x484); GAMESTART does the
same (GAMESTART@0x127b..0x135e). GAMESTART first loads the roster from the shared profile, where GAMECLEAR stores it, by
the new game's carry-over bits `G[0xccfe]`: bit 1 the slots' units, classes, flags and skills, bit 2 their levels,
experience, HP, SP and stats (else level 1, recomputed), bit 3 their equipment; it loads the awakening goals achieved,
`class_research_progress` `G[0xb27ee]`, `class_joined_marks` and `class_best_levels` (GAMESTART@0xfe8..0x13e5). INIT2
then runs CALCFACT, SETCCTABLE and SETLINK, and while `field_active` `G[0x8b4b2]` is set recomputes every battle slot
through CALCSPEC (INIT2@0x487..0x53b).

**CALCSPEC** fills battle slot `G[0x30fb32]` from its unit, class and roster slot: the class's move, jump, HP, SP and
stat bonuses and terrain adaptation, the level (the roster's, else the stage's enemy level, at least the unit's start
level, at most the class's cap), then the pools and stats with their caps (CALCSPEC@0x0..0x9ba). **SETUN** copies the
slot, class and unit into the battle slot, the faction, the default weapon and the gauge, runs SETCP and copies its
pictures (SETUN@0x0..0x199).

### What is saved

Every array of the six boot tables, CPINIT's cells, the class trees and change lists, `army_capacities`,
`character_best_levels`, the appends' bonuses and the page's three voice cells lie above the prefix and are rebuilt.
Below the prefix, and so in a save: the roster (`G[0xbb8dc]` .. `G[0xd0cb4]`, with `G[0xd08cc]`),
`character_join_states`, `character_joined_marks`, `class_research_progress`, `class_joined_marks`, `class_best_levels`,
`skill_known_flags`, `class_seen_marks`, `speaker_met_marks`, `voice_name_colors`, `awakening_selected_unit`,
`awakening_selected_goal`, `awakening_goal_states` and `awakening_achieved_bits`. Of these, `speaker_met_marks`,
`voice_name_colors`, `skill_known_flags` and `class_seen_marks` are also stored in the shared profile as they change,
and GAMECLEAR stores there the roster and the other cells GAMESTART loads.

What a table field reaches in a saved game: a unit's or class's growth, base values and skills are copied into a slot
only when ADDUNIT adds it, so a patched value reaches units added after it; CALCSPEC reads the class's bonuses, caps,
move, jump and adaptation, and SETUN the faction, default weapon and gauge, each time a battle slot is filled, so those
reach every saved unit. A changed class change rule, awakening goal or voice setting applies at once; a goal's bonus
reaches the capacities at the next CALCFACT.

## Items and skills

This part covers what a unit carries, what it can do and the skills that fire in a fight. Four boot tables hold the
records: ITINIT the items, IMINIT the items' growth ("arm" levels), SKINIT the skills, and AFINIT a grid of kind names,
the item kinds' use flags and a signed grid no script reads. INIT2 itself writes the names of the seven movement
adaptations. Three hook-chain blocks carry the rules of the skills that fire (CHECKSS1 to 4, SETSSBONUS, SETSSDAMAGE,
SETSSABSORB) and of the skills that act (SKACT); CHECKSS, CALCDAMAGE, CALCART, CHECKACT and FIELD walk them. Every boot
table lies above the saved prefix; the item counts, the items' growth, what is known and what each character learned and
wears lie below it (see "What is saved").

**The eight stats.** An item's or a skill's stat row and a unit's battle row are eight columns: hit, evasion, critical
hit, critical evasion, physical attack, magic attack, physical defence and magic defence (命中, 回避, 必命, 必回, 物攻, 魔攻, 物防,
魔防, the words the records' descriptions use). CALCDAMAGE takes the hit chance as column 0 of the attacker less column 1
of the defender and the critical chance as column 2 less column 3 (CALCDAMAGE@0x603..0x700), and the damage as column 4
less column 6, or 5 less 7 for a magic action (@0x61f..0x674, the columns chosen by `G[0x2262ce]`); SETSSBONUS cuts
column 6 for 貫通 and column 7 for 障壁崩し (SETSSBONUS@0x0..0x49).

**Items, their counts and their growth.** An ITINIT record is an item kind; the party holds a count of each, saved in
`G[0xb2bd6 + item]`, and there are no instances. ADDITEM adds `G[0x189652]` of the item in `G[0x189651]`: it clamps the
count to 0..999, or to 1 for a class 1 kind 1 item, marks it obtained (`G[0xb3b76 + item]`), marks it known in the
shared profile (`G[0xad195 + item]`) with the skill it gives (`G[0xae135 + skill]`) while `G[0x12274c]` and
`G[0x314e88]` are 0, mirrors a class 1 kind 1 item's count into the flag `G[0x1b80 + 9000 + item]`, and counts it
towards a stage mission whose kind is 5 (ADDITEM@0x1..0x24b). An item's growth is per item kind, not per copy:
FIELD@0x852c..0x8645 adds 1, and 1 more for each skill 116 (追求) in the unit's list, to the experience
`G[0xb4b16 + item]` of a player unit's first equipped item (`G[0x8e1ff]` [50][3], column 0), and raises the item's level
`G[0xb5ab6 + item]` when the experience reaches IMINIT's need for the level. CALCARM turns an item and its level into
what it gives: the stat row plus the growth rows of the levels reached, four bonuses (move, jump, ＨＰ, ＳＰ) and the skill
it gives, which a level may replace (CALCARM@0x0..0xfc). CALCSPEC puts the skill of the first of the two items it walks
into column 1 of the unit's skill list `G[0x8e295]` [50][5] (CALCSPEC@0x523..0x64a).

**Skills: kinds and groups.** A SKINIT record is one skill, with a kind `G[0x2075f5]` and a group `G[0x207dc5]`. By
kind: 1 the plain actions (1000 なし, 1001 防御); 2 the techniques (武技) and 3 the magic (魔術), the actions a unit chooses,
with a target, range, power, ＳＰ cost and animation; 4 the skills that fire in a fight, by chance or on a condition
(CHECKSS keeps only kind 4, CHECKSS@0x117); 5 the movement skills 1..3; 6 the skills always in force (command skills,
adaptations, regeneration, the equipment kinds). The groups of kinds 4 to 6 line up with the names in row 7 of AFINIT's
grid (攻撃 1, 防御 2, 移動 3, 特殊 4, 条件 5, 強化 7, 指揮 8), those of kind 2 with row 5 and those of kind 3 with row 6. A
character's learned skills are bits in `G[0xc0ae4 + 65 × entry + skill / 31]`, bit `skill mod 31` (ADDSKILL@0x78..0x91);
a battle unit's skills are its five columns of `G[0x8e295]`.

**What an action shows and does.** CALCART describes an action for the tips: the skill in `G[0x2056b4]` or, when that is
0, the item in `G[0x189651]`; it returns the target kind, the area, the range, the reach up and down, hit, critical,
power or amount and ＳＰ cost in `G[0x1227b2]`..`G[0x1227bd]`, `G[0x1227b4]` and `G[0x1227b5]` aside (CALCART@0x0..0x4b9),
which DRAWTIP, DRAWART, DRAWEQUIP and SELACT draw. Those two are picture numbers (CALCART@0x4be..0x53c): `G[0x1227b5]`
is 1 for a physical action, 2 for magic (a kind 3 skill or a magic item, the power then from stat column 5 rather than
4, CALCART@0x127..0x167) and 3 for a class 1 item, plus 3 when it has an area; `G[0x1227b4]` is 3 for an action that
heals or restores, 1 for target kind 1 and 2 otherwise. DRAWTIP takes a frame 54 pixels apart by each
(DRAWTIP@0xf3..0x116). An item heals the amount in its own arrays, raised 50 % for each support skill 303 (支援) the user
has (CALCART@0x227..0x281). CALCDAMAGE resolves one exchange: the skill `G[0x2262c0]` or item `G[0x2262c1]` of the
attacker `G[0x30fb31]` against the defender `G[0x8d9fc]` (with no skill and no item, the attacker's weapon
`G[0x8e38f + u]`), the defender countering with its action `G[0x8ede9 + u]` (1001 while its state has bit 13, 1000 while
bit 27, CALCDAMAGE@0x52..0x93). It sums each side's unit row and action row into `G[0x226aa2]` [2][8], runs CHECKSS and
adds the fired skills' rows, then rolls hit and critical against the defender's pre-drawn values `G[0x8cd95]` [?][20]
(an attacker whose force is 1 that misses rolls once more at half the chance, CALCDAMAGE@0x746..0x787), computes the
damage and walks the SETSS chains (below). The results are cleared at its start (CALCDAMAGE@0x0..0x41):

| cell | holds |
|---|---|
| `G[0x2262c4]` | hit chance, 0..100 |
| `G[0x2262c5]` | critical chance, 0..100, for every action but kind 3 groups 3 and above (@0x6ab..0x700) |
| `G[0x2262c6]` | outcome: 0 missed, 1 hit but fully cut, 2 hit, 3 critical (the attack value doubled, @0x78e..0x816) |
| `G[0x2262c7]` | the defender's ＨＰ loss, −999..999; a heal is negative (an item's amount, @0x23c) |
| `G[0x2262c8]` | the attacker's ＨＰ gain: 精気吸収 adds 30 % of the damage; a reflected hit makes it the negated damage (SETSSABSORB) |
| `G[0x2262c9]` | the defender's ＳＰ loss; an item's or skill's ＳＰ restore is negative (@0x277, SETSSDAMAGE@0x39..0x87) |
| `G[0x2262ca]` | the attacker's ＳＰ gain: 魔力吸収 adds 10 % of the damage (SETSSABSORB@0x5a..0x82) |
| `G[0x2262cb]` | the action's charm value, `G[0x20e355 + skill]` (@0x86f), plus 5 per count of 923 (SETSSDAMAGE@0x8f..0xab) |
| `G[0x2262cc]` | the ＨＰ a falling defender revives with: 1 for 復活, its maximum for 不死者 (SETSSABSORB@0xb1..0xcb) |
| `G[0x2262cd]` | the item 301 or 302 (最後の審判, 最後の大審判) whose blast the defender's 218 or 220 sets off (SETSSABSORB@0xd0..0xe3) |
| `G[0x2262ce]` | 1 for a magic action: a kind 3 skill, or an item or weapon with `G[0x19bf34]` (@0x10f..0x1ad) |
| `G[0x2262cf]`, `G[0x2262d0]`, `G[0x2262d1]` | the action's target kind, area and (for an item) range maximum (@0x129..0x1c5) |

`G[0x2262c3]` is the exchange's mode: bit 0 skips the rolls (the action hits, no chance skill fires, CHECKSS@0x56b and
CALCDAMAGE@0x705), bits 4 and 5 keep side 0's or side 1's skills out of CHECKSS (CHECKSS@0x1d..0x32), and with both set
no SETSS chain runs (CALCDAMAGE@0x56d..0x57b); CALCDAMAGE clears it at its end (@0xa78). `G[0x2262c2]` is the actor's
`G[0x8ef79 + u]` (FIELD@0x6d22..0x6d29; PREACT@0x545 sets it too), and CHECKSS2@0x2e1 makes it the count of 突撃 (105),
`$2$CHECKSS2`@0x132 that of 突貫 (124), whose descriptions give their row per step moved (移動歩数).

### Where the arrays lie

Each table's arrays lie back to back, a whole number of capacities each, so the bases agree modulo the capacity. The
item grid runs on from ITINIT into IMINIT, and SKINIT's starts one cell after IMINIT's end, at the skill-in-work cell:

| bank | from | to | holds |
|---|---|---|---|
| `GS` | `0x141d0` | `0x18ff0` | ITINIT's name and four description lines (≡ 2,384 mod 4,000) |
| `GS` | `0x18ff0` | `0x1af30` | SKINIT's name and three description lines (≡ 384 mod 2,000) |
| `G` | `0x189651` | `0x189653` | the item in work and its count (ADDITEM, CALCART) |
| `G` | `0x189654` | `0x1ac8d4` | ITINIT's 25 integer arrays, two of them rows (≡ 3,348 mod 4,000) |
| `G` | `0x1ac8d4` | `0x2056b4` | IMINIT's three row arrays, on ITINIT's grid |
| `G` | `0x2056b4` | | the skill in work (CALCART, CHECKACT, ADDSKILL, SETSSDAMAGE) |
| `G` | `0x2056b5` | `0x219ed5` | SKINIT's 30 integer arrays, two of them rows (≡ 1,349 mod 2,000) |
| `G` | `0x12337e` | `0x1234bf` | AFINIT's signed grid [9][9] and the kind use flags [5][32] |
| `GS` | `0xb7ee` | `0xb90e` | AFINIT's name grid [9][32] |
| `GS` | `0xb911` | `0xb918` | INIT2's seven adaptation names |

Every base is the base operand of a `lookup-array` or `lookup-array-2d` somewhere, except the arrays the tables below
mark as unread. No record writes `G[0x18d4d4]`, `G[0x1951d4]`, `G[0x19ced4]`, `G[0x211a05]`, `G[0x2129a5]` or
`G[0x213175]`; they are columns of the grid all the same, by the modulus and their readers.

### ITINIT (items)

Layers: base 150 records, `$1$` 9, `$2$` 38, `$3$` 119, `$11$` 8; ids 101 to 3908 in a capacity of 4,000 (324 items). No
layer rewrites another's record. The leader is the name `GS[0x141d0]`. An item's class is 1 to 4: consumables and other
goods (ids below 1000), weapons (1001..1814), armour (2001..) and accessories (3101..). Its kind is a number within the
class whose name is row `class` of AFINIT's name grid (class 2: 拳 杖 短剣 剣 連接 斧 槍 弓; the records use only the kinds each
row names). The 134 records without a list mark are never listed: the basic weapons such as 1001 and 1101, 301 and 302,
and the accessories from 3801.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x141d0]` | 1 | 324 | text | the name (DRAWTIP, DRAWARM@0x1277, DRAWEQUIP@0x255, ARMORY@0xcfd) |
| `GS[0x15170]` | 4 | 214 | text, columns 0..2 | the description's lines (DRAWTIP@0x53a, DRAWARM@0x12dd) |
| `G[0x189654]` | 1 | 190 | 1010..37180 | list order, the sort key (ARMORY@0x7ea, INFOIT@0x7e4, SELITEM@0x9b7) |
| `G[0x18a5f4]` | 1 | 190 | 1..2 | 1 listed in the item book and the item lists (INFOIT@0x816, SELITEM@0xb93, SETINFO@0x309); 2 for the nine growth stones 501..509; GAMESTART carries the counts of both into a new game (GAMESTART@0x1413) |
| `G[0x18b594]` | 1 | 324 | 1..4 | class (ADDITEM@0x1, SELITEM, CALCART@0x16c, CALCSPEC, ARMORY; 53 sites) |
| `G[0x18c534]` | 1 | 311 | 1..8 | kind within the class (ADDITEM@0xf, SELITEM@0xc09, DRAWARM, DRAWEQUIP; 22 sites) |
| `G[0x18d4d4]` | 1 | 0 | – | GAMESTART@0x1421 carries an item's count only while this is 0; no record writes it |
| `G[0x18e474]` | 1 | 152 | 1..4 | no script reads it |
| `G[0x18f414]` | 5 | 16 | 1..16, column 0 | the characters who may wear it, matched against the wearer's `G[0xbc0ac + entry]` (SELITEM@0xc26..0xc86, SELCC@0x1098) |
| `G[0x194234]` | 1 | 5 | 2 | the wearer's `G[0x120419 + character]` must equal it (SELITEM@0xc98..0xcbb, SELCC@0x10fe); all five records' descriptions say 女性専用 |
| `G[0x1951d4]` | 1 | 0 | – | no record writes it and no script reads it |
| `G[0x196174]` | 1 | 117 | 1..3 | target kind: 1 enemies, 2 allies, 3 none (CALCART@0x22, CALCDAMAGE@0x129, ATSEEK@0x126, FIELD, SETBOMBTARGET) |
| `G[0x197114]` | 1 | 14 | 1..5 | area shape, 0 a single target (CALCART@0x2e; DRAWTIP@0x394 multiplies it by 60 for its picture; CALCDAMAGE@0x135, BOMBSEEK, ATSEEK) |
| `G[0x1980b4]` | 1 | 106 | 1..3 | range minimum (CALCART@0x85, ATSEEK@0x240, BOMBSEEK) |
| `G[0x199054]` | 1 | 116 | 1..9 | range maximum (CALCART@0xb7, ATSEEK@0x272, CALCDAMAGE@0x141) |
| `G[0x199ff4]` | 1 | 116 | 2..99 | reach upward: ATSEEK@0xbaf..0xbf6 keeps a cell only while the difference of its `G[0x8b884]` value and the actor's is at most this (ATSEEK@0x2a4, CALCART@0xe9, DRAWARM@0x10d9) |
| `G[0x19af94]` | 1 | 116 | 2..99 | reach downward: that difference must be at least minus this (ATSEEK@0x2d6, @0xbda; CALCART@0x11b, DRAWARM@0x1104) |
| `G[0x19bf34]` | 1 | 18 | 1 | it attacks with magic (CALCART@0x13c, CALCDAMAGE@0x10f, @0x198; RTN_M022, RTN_M026, RTN_M036) |
| `G[0x19ced4]` | 1 | 0 | – | the move bonus CALCARM@0x43 returns (`G[0x12279d]`, added to the unit's `G[0x8e00b]` by CALCSPEC@0x5a7); no record writes it |
| `G[0x19de74]` | 1 | 1 | 2 | the jump bonus (CALCARM@0x4f → `G[0x12279e]`, added to `G[0x8e03d]` by CALCSPEC@0x5bc) |
| `G[0x19ee14]` | 1 | 101 | 5..450 | the ＨＰ bonus (CALCARM@0x5b → `G[0x12279f]`, added to the maximum `G[0x8df11]` by CALCSPEC@0x5d1) |
| `G[0x19fdb4]` | 1 | 70 | 5..100 | the ＳＰ bonus (CALCARM@0x67 → `G[0x1227a0]`, added to the maximum `G[0x8dfa7]` by CALCSPEC@0x5e6) |
| `G[0x1a0d54]` | 8 | 279 | −45..150 | the stat row (CALCARM@0x29; CALCART@0x181 takes columns 0 and 2 for a class 1 item, @0x20f column 5 for its power; CALCDAMAGE, FIELD) |
| `G[0x1a8a54]` | 1 | 9 | 10..100 | the ＨＰ it restores (CALCART@0x1a1, CALCDAMAGE@0x23c as a negative loss) |
| `G[0x1a99f4]` | 1 | 5 | 10..50 | the ＳＰ it restores (CALCART@0x1ca, CALCDAMAGE@0x277) |
| `G[0x1aa994]` | 1 | 117 | 1..1008 | its battle animation, a BTANINIT2 id: FIELD@0xecc4 puts the item's, or the weapon's (@0xecf7), in `G[0x219ed7]` |
| `G[0x1ab934]` | 1 | 155 | 1..1712 | the skill it gives (CALCARM@0x0 → `G[0x122794]`, drawn by DRAWARM@0x13a3; ADDITEM@0x11b marks it known; FIELD) |

CALCARM takes the item and its level in `G[0x122791]` and `G[0x122792]` and returns the skill it gives in `G[0x122794]`,
the stat row in `G[0x122795]` [8] and the four bonuses in `G[0x12279d]` [4] (CALCARM@0x0..0xfc). ARMORY
(ARMORY@0x150a..0x1522), CALCSPEC (@0x561..0x596), ASSIGNSALLY, BARRACKEQUIP, PRISONTREAT, INFOCLEX and INFOIT fill the
inputs, the level from `G[0xb5ab6]`, and set the experience from `G[0xb4b16]` in `G[0x122793]` beside them, which
CALCARM does not read. DRAWARM, which ARMORY, SELITEM, SELCC and the others run after it, draws the item from these
cells: its growth bar, 138 × experience / need (DRAWARM@0x2c3..0x35d), its levels (@0x4b2), the stat row
(@0x54c..0xe60), its reach (@0x10d9, @0x1104), name and lines (@0x1277, @0x12dd) and the skill (@0x13a3).

### IMINIT (item growth)

Layers: base 49 records, `$1$` 2, `$2$` 13, `$3$` 19, `$11$` 1; 84 items in all, ids 1002 to 3712, all of them ITINIT
items. Its three arrays continue ITINIT's grid, keyed by the item id.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1ac8d4]` | 10 | 84 | 5..99, columns 0..6 | the experience the item needs to leave each level (FIELD@0x85e8; DRAWARM@0x2c3 draws the bar as 138 × experience / need). The levels are the nonzero columns plus 1 (DRAWARM@0x4b2); 14 records end in 99 |
| `G[0x1b6514]` | 9 | 8 | 102..312, columns 4..6 | a skill: column c replaces the skill the item gives once its level passes c (CALCARM@0x90..0xa2) |
| `G[0x1bf1b4]` | 72 | 84 | 1..20, columns 0..53 | a stat row [9][8] per level: CALCARM@0xdd adds rows 0 to level − 1 to the item's row |

### SKINIT (skills)

Layers: base 231 records, `$1$` 3, `$2$` 41, `$3$` 27, `$11$` none (a bare `exit`); ids 1 to 1903 in a capacity of 2,000
(302 skills). No layer rewrites another's record. The leader is the name `GS[0x18ff0]`. By id: 1..3 movement (kind 5),
101..126 the skills that fire when attacking (kind 4, group 1), 201..226 those that fire when attacked (kind 4, group
2), 301..342 特殊 (kinds 4 and 6, group 4), 401..421 the equipment kinds a unit may wear (kind 6, group 5), 701..707 the
adaptations (kind 6, group 7), 901..928 the command skills (kind 6, group 8), 1000 and 1001 the plain actions, then the
techniques (kind 2: 1051..1616 and 1901) and the magic (kind 3: 1401..1803, 1902, 1903).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x18ff0]` | 1 | 302 | text | the name (DRAWTIP, DRAWARM@0x13a3, DRAWEQUIP@0x1d7, DRAWSKILL; 16 sites) |
| `GS[0x197c0]` | 3 | 302 | text | the description's three lines (DRAWTIP@0x527, DRAWSKILL@0x1338) |
| `G[0x2056b5]` | 1 | 302 | 10..18020 | list order, the sort key (FIELD@0x622, INFOSK, SELSKILL) |
| `G[0x205e85]` | 1 | 300 | 1 | listed in the skill book (SETINFO@0x377 counts the known ones, INFOSK@0x816) |
| `G[0x206655]` | 1 | 2 | 50, 90 | the highest chance to fire (CHECKSS@0x76e..0x79f) |
| `G[0x206e25]` | 1 | 26 | 1 | dropped on both sides when the action missed (CALCDAMAGE@0xa0e..0xa70) |
| `G[0x2075f5]` | 1 | 302 | 1..6 | kind (above; CHECKSS@0x117, CALCDAMAGE, CALCART, CALCSPEC; 20 scripts) |
| `G[0x207dc5]` | 1 | 300 | 1..8 | group (above; CHECKSS@0x12d keeps group 1 for the attacker and 2 for the defender) |
| `G[0x208595]` | 1 | 13 | 1..9 | the stat a condition compares between the two units (CHECKSS@0x178..0x528): 1 `G[0x8db5b]`, 2 `G[0x8e00b]`, 3 `G[0x8e03d]`, 4 `G[0x8dedf]` (the ＨＰ, which `$2$CHECKSS2`@0xa0..0xb5 divides by the maximum `G[0x8df11]`), 5 `G[0x8df75]` (the ＳＰ, CHECKACT@0x3e), 6..12 columns 0..6 of `G[0x8dd81]` [50][7] |
| `G[0x208d65]` | 1 | 13 | 1..2 | the test: 1 its own stat higher, 2 lower (CHECKSS@0x528..0x547); 0 no test |
| `G[0x209535]` | 1 | 17 | 6..12 | the stat its chance comes from, coded as above (CHECKSS@0x588..0x754) |
| `G[0x209d05]` | 1 | 17 | 40..500 | the chance in percent of that stat; 0 fires without a roll (CHECKSS@0x55d, @0x759) |
| `G[0x20a4d5]` | 1 | 181 | 1..4 | target kind: 1 enemies, 2 allies, 3 none, 4 for 1051 and 1052 (解錠, 破壊) (CALCART@0x7, CALCDAMAGE@0x17d) |
| `G[0x20aca5]` | 1 | 32 | 1..5 | area shape, 0 a single target (CALCART@0x13, CALCDAMAGE@0x189) |
| `G[0x20b475]` | 1 | 140 | 1..4 | range minimum plus 1; at 0 CALCART and ATSEEK take the item's in work instead (CALCART@0x5f, ATSEEK@0x21a) |
| `G[0x20bc45]` | 1 | 140 | 1..10 | range maximum plus 1, likewise (CALCART@0x91, ATSEEK@0x24c) |
| `G[0x20c415]` | 1 | 140 | 1..10 | reach upward plus 1, likewise (CALCART@0xc3, ATSEEK@0x27e) |
| `G[0x20cbe5]` | 1 | 140 | 1..11 | reach downward plus 1, likewise (CALCART@0xf5, ATSEEK@0x2b0) |
| `G[0x20d3b5]` | 1 | 31 | 1 | read by FIELD@0xeb63 for the action's skill; the records with 1 say 吹き飛ばす. Not decoded further |
| `G[0x20db85]` | 1 | 2 | 1 | read by FIELD@0x76a5 for the action's skill; 1201 says it takes the enemy it defeats prisoner. Not decoded further |
| `G[0x20e355]` | 1 | 7 | 5..50 | charm value (CALCDAMAGE@0x86f → `G[0x2262cb]`); CHECKACT@0x1a refuses the skill to a unit whose force is not 1 |
| `G[0x20eb25]` | 6 | 7 | 2, columns 0..5 | adaptation per terrain (空中, 地上, 水上, 雪原, 溶岩, 荒地), added to the unit's `G[0x8dc55]` [50][6] (CALCSPEC@0x6db..0x6fc) |
| `G[0x211a05]` | 1 | 0 | – | a move bonus, added to `G[0x8e00b]` (CALCSPEC@0x714); no record writes it |
| `G[0x2121d5]` | 1 | 1 | 6 | a jump bonus, added to `G[0x8e03d]` (CALCSPEC@0x730) |
| `G[0x2129a5]` | 1 | 0 | – | an ＨＰ bonus, added to `G[0x8df11]` (CALCSPEC@0x74c); no record writes it |
| `G[0x213175]` | 1 | 0 | – | an ＳＰ bonus, added to `G[0x8dfa7]` (CALCSPEC@0x768); no record writes it |
| `G[0x213945]` | 8 | 203 | −60..50 | the stat row: CALCDAMAGE adds the action's (@0xc0) and each fired skill's times its count (@0x492); CALCSPEC@0x79e adds a group 7 skill's to the unit; CALCART@0x3c6, DRAWSKILL |
| `G[0x2177c5]` | 1 | 3 | 5..15 | ＨＰ regenerated, added to the unit's `G[0x8df43]` (CALCSPEC@0x7cc) |
| `G[0x217f95]` | 1 | 3 | 3..8 | ＳＰ regenerated, added to `G[0x8dfd9]` (CALCSPEC@0x7e8) |
| `G[0x218765]` | 1 | 12 | 15..999 | the ＨＰ it heals (CALCART@0x35d, CALCDAMAGE@0x36d, ATSEEK@0x14c, FIELD, RTN_M012, RTN_M013) |
| `G[0x218f35]` | 1 | 177 | −60..−1 | its ＳＰ cost, negative: CHECKACT@0x3e refuses it when the unit's `G[0x8df75]` plus it is below 0; CALCART@0x48e draws it |
| `G[0x219705]` | 1 | 199 | 21..1524 | its battle animation, a BTANINIT2 id (FIELD@0xecd3 → `G[0x219ed7]`; FIELD@0x654..0x66e tests column 8 of that animation's `G[0x219eda]` [?][10] row) |

Kind 4's conditions run in CHECKSS: a skill below 1000 not yet fired, of kind 4, of group 1 on the attacker's side or 2
on the defender's (CHECKSS@0xf5..0x177), must pass its stat test, and then fires unless its chance roll fails; the roll
draws the next of the defender's twenty pre-drawn values `G[0x8cd95 + 20u + G[0x8d60a]]` (CHECKSS@0x7a4..0x7c9), and
`G[0x314e88]` set skips it (@0x57a).

### AFINIT (name grid, kind flags and a signed grid)

Base layer only: `$1$`, `$2$`, `$3$` and `$11$AFINIT` are a bare `exit`. It holds grids rather than records.

| array | cells | values | holds |
|---|---|---|---|
| `GS[0xb7ee]` | [9][32], rows 1..8 | text | names by row and number: rows 1..4 the kinds of item classes 1..4 (row 1: 重要 回復 絵札 成長 素材 本), rows 5 and 6 the groups of skill kinds 2 and 3, row 7 the groups of kinds 4 to 6, row 8 天 冥 理 造 神, the factions of `G[0x8e3c1]` in order (天殺し 110 tests faction 1, CHECKSS2@0xca..0xdf; `$3$CHECKSS2`@0x1b7..0x29b gives 天脈 the count of faction 1, 冥脈 of faction 2, 理脈 of 3 and 造脈 of 4). No script reads the grid by a `global-string` operand in its range |
| `G[0x12341f]` | [5][32], by class and kind | 1 | item kinds' use flags; AFINIT sets class 1's kinds 2, 3 and 6 (回復, 絵札, 本, AFINIT@0x32..0x50). The readers test row 1 alone: SELITEM@0x98c offers the item, SETACTLIST@0x108 puts it in the action list, UNITECH@0x109 |
| `G[0x12337e]` | [9][9], rows 1..8, columns 0..7 | −50..50 | eight inline rows of eight (AFINIT@0x0..0x23). No script reads a cell of it |

### INIT2's adaptation names

INIT2 writes seven names at `GS[0xb911]`..`GS[0xb917]` (INIT2@0xa0..0xbe): 0 移動不可, then the six adaptations in the order
of SKINIT's adaptation columns (空中適応 to 荒地適応). FIELD@0x116a0..0x116a7 draws `GS[0xb911 + G[0x2d5405 + k]]` for a land
kind k; ATSEEK@0xb61..0xb6f leaves out a cell whose land kind's `G[0x2d5405]` value is 0. INIT2's eight inline arrays
(INIT2@0x78..0x9b) are not item or skill records; how far `G[0x30fb35]`'s reaches, into cells SELITEM reads, is open.

### The skills that fire (the SS hook chains)

The SS scripts are hook chains in three blocks of 32 slots. INIT2 fills slot 0 (INIT2@0x13b..0x15e) and each append its
own slot in `$n$AUTORUN`, the values carrying the append's number in the top byte; a walker calls every nonzero slot in
slot order, testing nothing else, so every layer runs. `$11$AUTORUN` fills no slot.

| block | columns | walker | layers |
|---|---|---|---|
| `G[0x226abc]` [32][4] | CHECKSS1 to CHECKSS4 | CHECKSS, one column after another (CHECKSS@0x94..0xf1) | base all four; `$1$` CHECKSS3 and 4; `$2$` all four; `$3$` CHECKSS1 to 3 |
| `G[0x226b3c]` [32][3] | SETSSBONUS, SETSSDAMAGE, SETSSABSORB | CALCDAMAGE@0x59f, @0x8b2, @0x955; CALCART@0x315 walks column 1 for 1901..1903's tip | base all three; `$1$` SETSSABSORB; `$2$` SETSSBONUS and SETSSDAMAGE |
| `G[0x226b9c]` [32][2] | (none), SKACT | CHECKACT@0x8d walks column 0, which no layer fills; FIELD@0x7b36 walks column 1 | base column 1 |

The fired skills are counts in `G[0x2262d2]` [2][1000], side 0 the attacker; CALCDAMAGE clears it (@0x46) and CHECKSS
sets a passing kind 4 skill's to 1 (CHECKSS@0x7d1). The CALCDAMAGE step multiplies each skill's stat row by its count
and doubles a command skill's while its side has 311 (使霊, CALCDAMAGE@0x4af..0x4eb).

| script | layer | what it does |
|---|---|---|
| CHECKSS1 | base | counts the command skills of the other units on the field: 901, 903, 904 of the attacker's side and 921, 922, 923 that both share, for the attacker; 902 of the defender's side and 911 of the other side, for the defender (CHECKSS1@0x0..0x286) |
| CHECKSS1 | `$2$` | the same for 924 to 927, with tests of the units' faction `G[0x8e3c1 + u]` |
| CHECKSS1 | `$3$` | the same for 928 |
| CHECKSS2 | base | drops the fired skills the action does not meet: the single-target ones for an area action, the physical ones for magic and the magic ones otherwise, the melee or ranged ones by `G[0x2262d1]`, a slayer by the defender's faction (110 unless `G[0x8e3c1 + defender]` is 1, CHECKSS2@0xca..0xdf); sets 突撃's count (CHECKSS2@0x0..0x2e6) |
| CHECKSS2 | `$2$` | drops 125 (狙撃の名手) and the defender's 224 (長射程無効) for an area action or a target nearer than 4 and 5 cells; 124 (突貫) and the defender's 225 for magic; 124 for anything but a single-target action of range 1, and the defender's 204 and 210 for one; 334 (氷巧者) unless the attacker's land is of class 4 (雪原); 332 (万全体躯) on a side whose unit has lost ＨＰ; 331 (守護霊) on a side with no ally within two cells; gives 突貫 its step count and 奮激 (333) the sum of `G[0x8f13c]` over the other forces (`$2$CHECKSS2`@0x0..0x345) |
| CHECKSS2 | `$3$` | drops 335 (クラウスを崇拝) unless one of the four cells next to the attacker holds a unit whose `G[0x8dbbf]` is 1, and the defender's 336 (警戒心) with no ally within two cells; gives 冥脈, 天脈, 理脈 and 造脈 (339 to 342) the count of the allies on the field whose faction `G[0x8e3c1]` is 2, 1, 3 and 4 (`$3$CHECKSS2`@0x0..0x29b) |
| CHECKSS3 | base | the cancellations: 威圧 drops 反撃, 反射無効 the reflections, 浄化 復活 and 不死者, 邪気相殺 the judgements; 咆哮 drops the other side's command skills (CHECKSS3@0x0..0xf5) |
| CHECKSS3 | `$1$`, `$2$`, `$3$` | 浄化 drops 219 (`$1$`); 咆哮 drops 924..927 (`$2$`) and 928 (`$3$`) |
| CHECKSS4 | base | the defender's state bits 13 or 14 drop its 反撃; 不死者 drops 復活; a defender skill that nullifies or reflects drops all the attacker's group 1 skills (CHECKSS4@0x0..0xb5) |
| CHECKSS4 | `$1$`, `$2$` | 不死者 drops 219 (`$1$`); 221, 224 and 226 drop the attacker's group 1 skills (`$2$`) |
| SETSSBONUS | base, `$2$` | the percentages: `G[0x226ab2]` [8] starts at 100 per stat (CALCDAMAGE@0x561); 貫通 and 障壁崩し take 100 per count from columns 6 and 7, 破竹之勢 adds 30 and 凶暴化 and 精神集中 50 to columns 4 and 5; `G[0x226abb]`, the damage cut, takes the highest of 30, 50 or 100 that a fired defence skill grants, and 50 for a physical hit on a unit with state bit 14 (SETSSBONUS@0x0..0x29d) |
| SETSSDAMAGE | base, `$2$` | 1901..1903 set their own ＨＰ or ＳＰ amounts; 923 raises the charm; 110..115 add 5 damage each; `$2$`: 126 adds 10 |
| SETSSABSORB | base, `$1$` | reflection, drain, taunt (`G[0x8ef47 + defender]` = attacker), revival and the judgement items (SETSSABSORB@0x0..0xe3); `$1$`: 219 revives with 1 ＨＰ |
| SKACT | base | for the action's skill `G[0x2262c0]` sets the actor's (`G[0x8d9fb]`) state bit: 12 for 1301 and 1303 (and `G[0x8d1bb]` = 1), 13 for 1302, 14 for 1304, the 構え skills; item 401 sets `G[0xd895b]` = 1, which FIELD@0x92b5 tests and clears (SKACT@0x0..0x5f) |

CALCDAMAGE applies the boost `G[0x226aba]` and the cut `G[0x226abb]` to the damage, at least 1 while the cut is below
100 (CALCDAMAGE@0x81d..0x86a), then clamps the ＨＰ loss, the attacker's ＨＰ gain and the ＳＰ loss to −999..999
(@0x978..0xa0e). All these cells lie above the saved prefix.

### What is saved

None of the boot tables, the hook blocks or the battle cells: they lie above the saved prefix, and INIT2 and the drivers
rebuild them on every boot and load. A save keeps these cells below the prefix:

- **The items held**: the count `G[0xb2bd6 + item]` and the obtained flag `G[0xb3b76 + item]` (ADDITEM); the growth, the
  level `G[0xb5ab6 + item]` and experience `G[0xb4b16 + item]` (FIELD@0x8629..0x8645). FIELD@0xa130..0xa145 copies the
  four to `G[0xd3f7d]`, `G[0xd4f1d]`, `G[0xd5ebd]` and `G[0xd6e5d]` [4000] with the roster, and FIELD@0xa48d..0xa4a2
  copies them back. GAMECLEAR stores the four in the shared profile (GAMECLEAR@0x1253, @0x1292, @0x12d1, @0x1310) and
  GAMESTART loads them for a new game by the bits of `G[0xccfe]`, for items with a list mark: counts and obtained flags
  with bit 3, growth with bit 4 (GAMESTART@0x13e8..0x1469).
- **What is known**, `G[0xad195 + item]` and `G[0xae135 + skill]` (skills 1 to 1999, ADDSKILL@0xb2..0xc0), saved and
  also stored in the shared profile one cell at a time (ADDITEM@0x100..0x148, ADDSKILL@0xce..0xe6,
  ADDUNIT@0x394..0x3ac); SETINFO loads them and counts them for the books (SETINFO@0x309..0x3b0), and `G[0x314e88]` set
  makes all known.
- **What each character wears and learned**: three equipment slots `G[0xbf374 + 3 × entry + slot]` and the learned skill
  bits `G[0xc0ae4 + 65 × entry + word]`, for the roster's 1,000 entries. SETEQUIP counts each item worn by the roster's
  entries whose `G[0xbb8dc + entry]` & 7 is 3 into `G[0x3135f0 + item]`, not saved (SETEQUIP@0x0..0x87), which ARMORY
  reads. GAMECLEAR stores both arrays in the shared profile (GAMECLEAR@0x108c, @0x1118).
- **A class 1 kind 1 item's flag** `G[0x1b80 + 9000 + item]`, which ADDITEM sets while the count is above 0, and item
  401's `G[0xd895b]`.

## The battle: unit routines and animations

A battle in 天冥のコンキスタ is played on FIELD's 22 × 22 grid of cells (index 22 × y + x) by up to 50 field units (0..49). This
part covers how a unit the computer moves chooses what to do (MVRTN and the RTINIT routines it walks, through the
providers RTN_M001 to RTN_M062), and how FIELD draws an action's animation (BTANINIT2 and the BTANINIT chain). USINIT
names the routine of each unit a stage places ("Stages and maps"); SKINIT and ITINIT name an action's animation ("Items,
skills and the battle").

### How a field unit chooses its action (MVRTN)

FIELD sets bit 0x20000 (`bit-set … 0x11`) of the acting unit's `G[0x8d9fd + u]` and calls MVRTN for the unit
`G[0x8d9fb]` (`FIELD@0x4827`..`0x4836`); FIELD's other call sites of the walkers are listed under "The helpers" below.

**The routine.** The routine in work `G[0x229a9b]` is 901 when the unit's `G[0x8ef47 + u]` is nonzero
(`MVRTN@0x5`..`0x13`), else the unit's routine `G[0x8e3f3 + u]` (`MVRTN@0x1b`..`0x22`). SETUN gives a unit its routine
from `G[0x2d9c7e + G[0x2d9abb]]` (`SETUN@0x57`..`0x65`), a cell of the 50 that SETMAPDATA clears (`SETMAPDATA@0x3e`) and
USINIT's branches write for the units a stage places. `G[0x8ef47 + u]` holds another unit's number: SETSSABSORB writes
the acting unit `G[0x30fb31]` into the cell of `G[0x8d9fc]` (`SETSSABSORB@0xa5`..`0xac`), FIELD clears the acting unit's
own cell (`FIELD@0x7629`..`0x763e`), RETREATUN clears every cell that names the unit leaving (`RETREATUN@0xe5`..`0x114`)
and FIELD clears all 50 at its start (`FIELD@0x1b8`). So a unit taken over by another walks routine 901 until that ends.

**Before the walk** (`MVRTN@0x27`..`0xc2`): MVRTN zeroes the 484 cells of `G[0x227edc]` and `G[0x2282a4]`, puts the
unit's cell `G[0x8da93 + u]`, `G[0x8dac5 + u]` into `G[0x22737f]`, `G[0x227380]` and runs SETRANGE, then copies
SETRANGE's distances `G[0x227930]` into `G[0x227b14]`, the map the providers read. With `G[0x30fb32]` = the unit it runs
SETACTLIST, which lists the unit's actions, zeroes the 2,000 action scores `G[0x2284aa]`, and for each listed action
`G[0x22849d + n]` (`n` below `G[0x2284a9]`) runs CHECKACT with the action in `G[0x2056b4]`; an action CHECKACT allows
(`G[0x22848e]` = 0) scores 100 + the action's `G[0x218f35]`.

**The walk** (`MVRTN@0xc5`..`0x2a9`). The step in work `G[0x229a9c]` runs 0 to 49. For each step:

1. Kind 0 ends the routine (`MVRTN@0xe5`..`0xfc`); a kind with no provider, `G[0x229a9d + kind]` = 0, is skipped
   (`MVRTN@0x103`..`0x10a`).
2. Each of the step's three required flags, when nonzero, must have `G[0x1b80 + flag − 1]` = 1 (`MVRTN@0x116`..`0x188`),
   and none of its three barring flags may (`MVRTN@0x190`..`0x202`); the flags are read at
   `G[base + 150 × routine + 3 × step + n]`. No layer of RTINIT writes a flag.
3. A step with a use limit is skipped once the unit's use count `G[0x8e425 + 50 × u + step]` has reached it
   (`MVRTN@0x20a`..`0x247`).
4. `random(100)` must be below the step's chance (`MVRTN@0x253`..`0x26a`).
5. MVRTN calls the provider script `G[0x229a9d + kind]` (`MVRTN@0x271`..`0x278`), presents a frame when 16 ms have
   passed (`MVRTN@0x27b`..`0x29b`), and stops at the first provider that leaves a nonzero result (`MVRTN@0x2a2`).

At the end it copies `G[0x227b14]` back into `G[0x227930]` and turns a result of 0 into 1 (`MVRTN@0x2ac`..`0x2c8`). Each
routine ends with a kind-1 step (wait), so the walk always ends in a result.

**The result** `G[0x229a9a]` is a set of bits that FIELD acts on after MVRTN (`FIELD@0x4839`..`0x48aa`):

| value | set by | FIELD then |
|---|---|---|
| 1 | RTN_M001; MVRTN when no provider succeeded | nothing more: the unit waits |
| 2 | the moving providers, kinds 51 to 62 (`bit-set … 0x1`) and kinds 14, 31 to 33, 35, 36, 38, 39, 41, 42 (result 6) | moves the unit to `G[0x8d180]`, `G[0x8d181]` (`FIELD@0x4847`..`0x4873`); when `label_553a` leaves FIELD's local `0xc41` nonzero, bits 0x2 and 0x4 are cleared (`FIELD@0x4854`..`0x4860`) |
| 4 | the acting providers (result 4 or 6), and ATRTN after a move (`ATRTN@0x1f9`) | the action `G[0x8ede9 + u]` on the cell `G[0x8d182]`, `G[0x8d183]` (`FIELD@0x487e`..`0x488c`) |
| 8 | no script read here | sets `G[0x30fb31]` to the unit and runs `label_63d6` (`FIELD@0x4897`..`0x48aa`) |

A provider that acts writes the action into `G[0x8ede9 + u]`, its target cell into `G[0x8d182]`, `G[0x8d183]`, 0 into
`G[0x8ee4d + u]`, and adds one to the step's use count (for example `RTN_M013@0xf1`..`0x13e`).

### The helpers

| script | called from | does |
|---|---|---|
| SETRANGE | MVRTN, RTN_M027, 031..033, 035, 036, 038, 039, 041, 058; FIELD (`FIELD@0x6414`, `@0x717d`) | a breadth-first fill of `G[0x227930]` from the cell `G[0x22737f]`, `G[0x227380]` (1 there, +1 a step) over the four neighbours `G[0x227373 + d]`, `G[0x227378 + d]` (d = 1..4); it does not enter a cell whose land `G[0x8b4bc + cell]` has `G[0x2d5405 + land]` = 0 (`SETRANGE@0x0`..`0x139`) |
| SETACTLIST | MVRTN, SELACT (`SELACT@0x7c6`), FIELD (`FIELD@0xc5d0`) | the unit `G[0x30fb32]`'s actions: entry 0 is 0, the plain attack; then each of its five skills `G[0x8e295 + 5 × u + n]` whose `G[0x2075f5]` is 1 to 3, once each, with its slot n + 1 in `G[0x2284a3]`; the count in `G[0x2284a9]`. Its items `G[0x8e1ff + 3 × u + n]`, n = 1, 2, whose `G[0x18b594]` is 1 and whose bit 0 of `G[0x12341f + 0x20 + G[0x18c534 + item]]` is set go to `G[0x228490]` and their slot to `G[0x228496]`, the count in `G[0x22849c]` (`SETACTLIST@0x0`..`0x143`) |
| CHECKACT | MVRTN, SELACT (`SELACT@0x80a`) | sets `G[0x22848e]` to 1 when the action `G[0x2056b4]` may not be used: its `G[0x20e355]` is above 0 for a unit whose `G[0x8da2f]` is not 1, or the unit's `G[0x8df75]` + the action's `G[0x218f35]` is below 0; else it runs the 32 hook scripts `G[0x226b9c + 2 × n]` while the cell stays 0 (`CHECKACT@0x0`..`0xb0`) |
| ATSEEK, BOMBSEEK, SETROUTE, MVSEEK, CHECKVICT | preloaded into slots 0x1d, 0x1c, 0x1e, 0x1f, 0x1b (`SYSTEM4@0x249`..`0x25d`) and run by `call-preloaded-script-slot` | the providers set the unit `G[0x227383]`, the action `G[0x227381]`, the item `G[0x227382]` and a mode `G[0x22737d]` (1, 0x10000 or 0x20000) first (`RTN_M014@0x10`..`0x27`); after ATSEEK a cell whose `G[0x227568]` has bit 0x10 can be targeted and bit n of `G[0x22774c]` says that action list entry n reaches it (`ATRTN@0xd8`..`0x143`). Their own steps are not decoded here |
| ATRTN | RTN_M051..054, 056, 058, 060..062 | after a move (bit 2), looks from the destination for a unit on a targetable cell and the best listed action that reaches it, sorted by `G[0x227cf8]` of the cell and the action's score; sets the action, the target cell and bit 4 (`ATRTN@0x0`..`0x1f9`) |
| CHECKSTAY | the moving providers; FIELD (`FIELD@0x24d0`, `@0x958f`, `@0x96b4`) | `G[0x2282a5]` = 0 when the cell `G[0x22737f]`, `G[0x227380]` of `G[0x8be30]` holds a unit other than `G[0x22737e]`, else 1 (`CHECKSTAY@0x0`..`0x37`) |
| SETBOMBTARGET | RTN_M012, 034, 037; FIELD (`FIELD@0x118a8`) | the area actions' cells for BOMBSEEK; not decoded here |
| PREACT | FIELD (`FIELD@0x24a5`) | not decoded here |

SEARCHROOT is not a battle script: BREED, INFOCL, SELCC and SETLINK call it.

### INIT2's provider list

INIT2 writes `G[0x229a9d + kind]`, the provider script of each step kind, for 34 kinds: 1, 11 to 14, 21 to 28, 31 to 39,
41, 42, 51 to 56, 58 and 60 to 62, the scripts RTN_M<kind> (ids 0x1fd1 to 0x1ff2, `INIT2@0x163`..`0x208`). No append
writes the list. The list is 100 cells: RTINIT's arrays start at `G[0x229a9d + 100]`. RTINIT uses 24 of the kinds; no
step uses 11, 23 to 25, 27, 34, 38, 42, 54 or 62.

### RTINIT (unit routines)

Leader `G[0x229b01]`, the kind (each step writes its kind first, then its chance and parameters: `RTINIT@0x0`..`0x14`),
keyed routine × 50 + step, capacity 50,000: MVRTN reads `lookup-array-2d (G[0x229b01]) routine 0x32 step` with steps
below 50 (`MVRTN@0xd7`..`0xe5`); no strings. 87 routines with 1,472 steps, up to 25 steps each (0..24): 48 routines in
the base layer (1..8, 101..139 and 901; 794 steps), 18 from `$2$RTINIT` (140..157; 332 steps) and 21 from `$3$` (11..17,
158..171; 346 steps). `$1$` and `$11$` are bare exits. No layer writes another's cell. The arrays lie 50,000 apart from
`G[0x229b01]`; the two flag arrays hold three cells a step. USINIT's writes name 83 routines, all defined; routines 8,
103 and 104 are named by none, and 901 is MVRTN's own.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x229b01]` | 50 | 0..24 | 1,472 | 1..61, 24 distinct | The step's provider kind (`MVRTN@0xe5`); 0 ends the routine. 41 ×232, 37 ×228, 36 ×152, 1 ×113, 32 ×101, 35 ×83, 33 ×80, 31 ×79, 13, 14 and 52 ×78, 12 ×77, 21 ×31, 56 ×26, 61 ×14, the rest five times or fewer. The leader. |
| `G[0x235e51]` | 50 | 0..24 | 1,472 | 10..100 | The chance in percent: `random(100)` must be below it (`MVRTN@0x253`..`0x26a`). 100 ×985. |
| `G[0x2421a1]` | 50 | 0..23 | 1,144 | −1..1427 | The first parameter (below). |
| `G[0x24e4f1]` | 50 | 0..23 | 936 | −1..50 | The second parameter. |
| `G[0x25a841]` | 50 | 0..22 | 199 | −1..596 | The third parameter. |
| `G[0x266b91]` | 50 | 15, 16 | 3 | 6, 8 | The fourth parameter, kind 51's only; RTN_M051 and RTN_M062 read it (`RTN_M051@0x34`, `RTN_M062@0x32`). |
| `G[0x272ee1]` | 50 |  | 0 |  | Never written and read by no script. |
| `G[0x27f231]` | 50 | 6..21 | 38 | 1..10 | The use limit: 0 none (`MVRTN@0x20a`..`0x247`). 26 of the 38 are on kind-1 steps. |
| `G[0x28b581]` | 150 |  | 0 |  | Three required flags a step, `3 × step + n` (`MVRTN@0x141`, `@0x161`); never written. |
| `G[0x2aff71]` | 150 |  | 0 |  | Three barring flags a step (`MVRTN@0x1bb`, `@0x1db`); never written. |

77 of the 87 routines share one pattern, for example routine 1: the healing steps 12, 14 and 13 and the three item steps
41 (items 101, 102, 103), then area actions 37 (at least 4, 3, 2 targets, chance 100, 70, 40), skill actions 36, actions
35, 33 and 31, sometimes a skill of kind 21, and a move (52 or 56) before the final wait. Routine 8 is the wait alone;
routine 901, the taken-over unit's, is kinds 28, 39, 55 and 1. A kind-1 step with a use limit placed before the moves
(26 steps) stops the walk there until the unit has used it that many times, so the unit stays put for that many turns
when nothing before it applies. Routine 143 (`$2$`) has no steps 10 and 11: its step 10 reads kind 0, which ends the
walk, so its steps 12 to 15 (a wait limited to six uses, kinds 53 and 52 and the final wait) are never reached.

**The providers and their parameters.** "Targetable" is a unit 1..49 whose `G[0x8d9fd]` has bits 0 and 1 set on a cell
ATSEEK marked (bit 0x10 of `G[0x227568]`). A "side filter" keeps a unit whose `G[0x8da2f]` equals the parameter, any
unit when it is negative. A percentage compares 100 × `G[0x8dedf]` / `G[0x8df11]` of the unit with the parameter, and 0
takes any unit below its `G[0x8df11]`.

| kind | steps | provider | does | parameters |
|---|---|---|---|---|
| 1 | 113 | RTN_M001 | waits: counts the use and sets result 1 (`RTN_M001@0x0`..`0x1d`) | none |
| 12 | 77 | RTN_M012 | an area action (SETBOMBTARGET, BOMBSEEK) when at least p2 units of the mover's group (the same `G[0x8f141 + side]`) are at or below the percentage p1, the cell with most of them (`RTN_M012@0x20`..`0x95`, `@0x205`..`0x2a5`); result 4 | p1 50, p2 2 |
| 13 | 78 | RTN_M013 | on itself, when it is at or below p1 percent, the best-scored listed action whose `G[0x218765]` is above 0 and `G[0x20b475]` at most 1 (`RTN_M013@0x0`..`0x13e`); result 4 | p1 50 |
| 14 | 78 | RTN_M014 | moves if needed (MVSEEK, ATSEEK in mode 0x10000, SETROUTE) and acts on a targetable unit at or below p1 percent (`RTN_M014@0x10`..`0xd6`); result 4 or 6 | p1 50 (70 once) |
| 21 | 31 | RTN_M021 | from where it stands, the action p1 (its score must be above 0) on the targetable unit with the least `G[0x227b14]`, a random one of equals (`RTN_M021@0x0`..`0x19f`); result 4 | p1 1301 or 1303 (skills) |
| 22 | 4 | RTN_M022 | as 21 with the action p1, and the test kind 36 makes for p2 = 1 (`RTN_M022@0xe5`..`0x101`) | none written: p1 0, the plain attack |
| 26 | 5 | RTN_M026 | acts in place (ATSEEK) | p1 −1 |
| 28, 39, 55 | 1 each | RTN_M028, 039, 055 | routine 901's steps; read `G[0x8ef47]` | none |
| 31 | 79 | RTN_M031 | moves if needed and acts with the action p1 (0 the plain attack) on a targetable unit (`RTN_M031@0x0`..`0x9f`); result 4 or 6 | p1 0 (1409, 1410 once each), p2 side filter (−1 ×77) |
| 32 | 101 | RTN_M032 | as 31, and the target's `G[0x8dbbf]` must equal p3 (`RTN_M032@0xaf`..`0xb6`) | p1 skills 1110..1427, p2 side filter 1 or 2, p3 11, 2, 550, 596, … |
| 33 | 80 | RTN_M033 | as 31 on a target at or below the percentage p2 (`RTN_M033@0xe7`..`0x10a`) | p1 0, p2 50 (20, 10, 30), p3 side filter −1 |
| 35 | 83 | RTN_M035 | moves if needed and acts with any listed action (ATSEEK in mode 0x20000) on a targetable unit (`RTN_M035@0x0`..`0x82`) | p1 side filter (−1 ×78, 2) |
| 36 | 152 | RTN_M036 | as 35 with the list's skills (entries 1 on); p2 = 1 keeps a skill whose `G[0x2075f5]` is 3, or the plain attack when the weapon's `G[0x19bf34 + G[0x8e38f + u]]` is 1, and weighs the target's `G[0x8e06f + 8 × t + 7]` (`RTN_M036@0xd1`..`0x160`) | p1 side filter −1, p2 1 (76) |
| 37 | 228 | RTN_M037 | an area action that hits at least p1 units (`RTN_M037@0x20`..`0xb0`) passing the side filter p2 (`RTN_M037@0x262`..`0x270`); result 4 | p1 2..4, p2 −1 |
| 41 | 232 | RTN_M041 | the item p1, when the unit carries it (`G[0x228490]`, `RTN_M041@0x27`..`0x66`), on a unit at or below p2 percent (`RTN_M041@0x10f`..`0x116`); result 4 or 6 | p1 101..103, p2 50 |
| 52 | 78 | RTN_M052 | moves toward a unit 1..49 with bits 0 and 1 of `G[0x8d9fd]` set and of another group (`G[0x8f141]` of its side differs), passing the side filter p2, at a `G[0x227b14]` distance from 2 to p1 + 1 (`RTN_M052@0x0`..`0xee`); then ATRTN | p1 99 ×55, 3..10; p2 −1, 1, 2 |
| 51, 53, 56, 58, 60, 61 | 3, 3, 26, 2, 2, 14 | RTN_M051 … 061 | move (CHECKSTAY, MVSEEK, SETROUTE; bit 2), then ATRTN; their parameters are not decoded | 53: p1 99, p2 20; 56: p1 1; 61: p1 3, p2 1, p3 as kind 32's |

### BTANINIT2 (battle animations)

Leader `G[0x22528a]`, stride 2 (each record writes these two cells first: `BTANINIT2@0x0`..`0x5`), capacity 2,000: the
five arrays lie back to back from `G[0x219eda]` at the sizes FIELD indexes (`lookup-array-2d … 0xa`, `… 0x2`). Layers:
base 91 records, `$1$` 2, `$2$` 8, `$3$` 2 (`$11$` is a bare exit); no layer writes another's cell. 20 more ids write
only one effect cell and no leader: 1505..1521 in the base layer (`BTANINIT2@0xf00`..`0xf50`) and 1522..1524 in `$2$`
(`$2$BTANINIT2@0x15e`..`0x168`), so 123 animations, ids 1 to 1524. Every animation SKINIT (`G[0x219705 + skill]`, 88
values) or ITINIT (`G[0x1aa994 + item]`, 27 values) names is defined; 601, 1007, 1009, 1101, 1104, 1107..1109, 1514 and
1517 are named by neither.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x219eda]` | 10 | 123 | effect ids 10..713, 124 distinct | Part p's effect, the selector of the BTANINIT chain (`FIELD@0xedf4`..`0xee11`). Written parts: 0 (105 ids, 14 ×48, 13 ×23), 1 (38), 2 (10, effects 201..208), 5 (26), 6 (66), 7 (3), 8 (110). |
| `G[0x21ecfa]` | 10 | 103 | 100..1400 ms | Part p's start: the cell animation's delay (`FIELD@0xf030`..`0xf057`) and the sound's, with the effect's sound delay (`FIELD@0xfa9f`..`0xfab8`); start + duration over the parts gives the animation's length (`FIELD@0xee63`..`0xee98`). |
| `G[0x223b1a]` | 2 |  | never written | Parts 0 and 1: nonzero draws the part on an object tied to the actor's cell, `0x226 + G[0x226be1 + cell] + part`, else on `0x2ea18 + part` (`FIELD@0xeefa`..`0xef3e`). No script writes it. |
| `G[0x224aba]` | 1 | 103 | 750..1900 ms (1000 ×49) | The hit: FIELD starts the targets' result marks (`set-anim-transform-abs`, `gfx-blit-color`) and a sound at this time (`FIELD@0xff7a`..`0xff81`, `@0x100a7`..`0x100cb`, `@0x10356`..`0x1035b`). |
| `G[0x22528a]` | 2 | 103 | 100 and 300, every record | When FIELD steps the actor's frame from texture slot 350 to its second and third column (`FIELD@0x10b3d`..`0x10bae`). The leader. |

FIELD picks the animation in play `G[0x219ed7]` (`FIELD@0xecbd`..`0xecfe`): the item's `G[0x1aa994 + G[0x2262c1]]` when
`G[0x2262c1]` is set, else the skill's `G[0x219705 + G[0x2262c0]]` when that is set, else the animation of the acting
unit's `G[0x8e38f + G[0x30fb31]]` item. It sets the direction `G[0x219ed8]` = (`G[0x8daf7 + actor]` − `G[0x8b4b9]` + 4)
mod 4 and `G[0x219ed9]` = 1 when the actor and the target are farther apart on the screen vertically than horizontally
(`FIELD@0xed03`..`0xed4d`). Bit 0x2 of `G[0xcd25]` skips the animation (`FIELD@0xedc2`..`0xedd0`).

Where FIELD draws each part (`FIELD@0xeeb4`..`0xfa5b`): parts 0 and 1 at the actor's cell (`G[0x8da93]`, `G[0x8dac5]` of
`G[0x30fb31]`, `FIELD@0xebfb`..`0xec0e`); part 2 between the actor and the target, laid out by `G[0x219ed9]`
(`FIELD@0xf067`..`0xf34e`); parts 3 and 4 at the target cell `G[0x8d182]`, `G[0x8d183]` (`FIELD@0xf351`..`0xf497`); part
5 on every cell set in the 22 × 22 grid `G[0x2282a6]` (`FIELD@0xf49a`..`0xf6ff`); part 6 at the target cell when bit 0x2
of FIELD's local `0xc46a` is set (`FIELD@0xf702`..`0xf848`); parts 7 and 8 on each unit FIELD's local list `0xc65f`
marks, part 8 only where its low 16 bits are 2 or more (`FIELD@0xf84b`..`0xfa58`). Part 9 is filled later for each unit
that FIELD's local list `0xc759` gives a skill: the skill's animation's part 0 for the acting unit, part 8 for any other
(`FIELD@0xfac9`..`0xfbaa`).

### BTANINIT (an effect's cells; chain)

On demand: for parts 0 to 8 (`FIELD@0xedd7`..`0xee9d`), and again for part 9 (`FIELD@0xfb60`..`0xfbaa`), FIELD puts the
part's effect in `G[0x219ed5]` and the part in `G[0x219ed6]` and walks the 32 slots of `G[0x314dc6]` while the part's
picture `G[0x22622a + part]` is 0, so an earlier layer wins; it tests no stop flag. INIT2 puts BTANINIT in slot 0
(`INIT2@0x127`) and each append's AUTORUN its layer in slot n, the append's number (`$1$AUTORUN@0x64`,
`$2$AUTORUN@0x64`, `$3$AUTORUN@0x64`, `$11$AUTORUN@0x64`). Before the walks FIELD clears the 15 part arrays of ten
cells, `G[0x22622a]` to `G[0x2262b6]` (`FIELD@0xed5e`..`0xeda4`).

A branch tests the effect, for 25 effects also the direction `G[0x219ed8]` (0..3) and for the part-2 effects 201..208
the layout `G[0x219ed9]` (0, 1), writes the part's cells and jumps to the exit. Branches: base 194 (111 effects, 10 to
603; `BTANINIT@0x0`..`0x7b09`), `$1$` 1 (effect 512), `$2$` 16 (effects 701 to 713, 703 by direction); `$3$` and `$11$`
are bare exits. 125 effects; no effect is in two layers; effect 11 is named by no animation. The appends' pictures carry
the append's number in the high byte (`$1$`: 0x100012c, `$2$`: 0x20010ce to 0x20010dc), and so do two of `$2$`'s sounds.

| array | cells | branches | holds |
|---|---|---|---|
| `G[0x22622a]` | [10] | 211 | the part's picture, loaded into texture slot 0x84 + part (`FIELD@0xeed0`..`0xeee5`); a set cell stops the walk |
| `G[0x226234]` | [10] | 211 | 2 in every branch; read by no script |
| `G[0x22623e]` | [10] | 9 | 1 or 3; read by no script |
| `G[0x226248]`, `G[0x226252]` | [10] each | 211 | one cell's width and height: the source rectangle and its placement (`FIELD@0xefdc`..`0xf014`) |
| `G[0x22625c]`, `G[0x226270]`, `G[0x22627a]` | [10] each | 211 | columns, frame count and duration in ms of the cell animation (`animate-gfx-srcrect-target`, `FIELD@0xf042`..`0xf057`); the duration is 33 or 20 ms a frame |
| `G[0x226266]` | [10] | 211 | read by no script; columns × it = the frame count in 210 of the 211 branches, so the rows |
| `G[0x226284]`, `G[0x22628e]` | [10] each | 211 | horizontal and vertical offsets (`set-gfx-geom3-c`, `FIELD@0xefb3`..`0xefc1`) |
| `G[0x226298]` | [10] | 5 | the scale, 100 + it percent (`FIELD@0xef59`..`0xef9f`); −50 where written |
| `G[0x2262a2]` | [10] | 50 | nonzero mirrors the part (the horizontal scale negated, `FIELD@0xef7f`..`0xef8d`) |
| `G[0x2262ac]`, `G[0x2262b6]` | [10] each | 208, 30 | a sound effect and its delay after the part's start (`FIELD@0xfa5b`..`0xfab8`) |

### What is saved

The saved prefix ends at `G[0xd89c4]`. RTINIT's arrays, the provider list, BTANINIT2's arrays, the BTANINIT part cells
and the walkers' work cells (`G[0x2056b4]`, `G[0x219ed5]` and up) lie above it: not saved; INIT2 rebuilds the tables on
every boot and load, and FIELD the rest. The field units' cells lie below it and are saved: the routine
`G[0x8e3f3 + u]`, the step use counts `G[0x8e425 + 50 × u + step]`, the taking unit `G[0x8ef47 + u]`, the action
`G[0x8ede9 + u]` and the move and target cells `G[0x8d180]`..`G[0x8d183]`. FIELD zeroes the use counts and `G[0x8ef47]`
at its start (`FIELD@0x1b8`..`0x1d8`) and copies the three into `G[0x93ea5]`, `G[0x93f3b]`, `G[0x93f6d]`
(`FIELD@0xa034`..`0xa065`) and back (`FIELD@0xa391`..`0xa3c2`); what that copy is for is not decoded.

## Stages and maps

A battle is a **stage** (STINIT, ids 1..503, capacity 1000), held in `current_stage_id` `G[0x8d9fa]`. A stage names a
**map** (`stage_maps`), held in `current_map_id` `G[0x14e25]`, and a unit setup variant (`stage_unit_variants`), held in
`current_unit_setup_variant` `G[0x8d9f9]`. Seven tables serve them: STINIT describes the stages, STINIT2 the briefing
CAMP shows before one, MIINIT each stage's missions; LAINIT the land kinds and OBINIT the object kinds the cells hold;
the chains MPINIT and USINIT the map in play and the units it starts with. A field is a grid of up to 20 by 20 cells,
rows and columns from 1 in a 22 by 22 array (cell `22 × row + column`), in five layers: land kind, tile texture, height,
object kind and a marker number. Every boot table lies above the saved prefix, and so do the arrays the chains fill;
what a save keeps is the field's own state below the prefix, listed in "What is saved".

**The boot and the chains.** INIT2 calls LAINIT, OBINIT, STINIT, STINIT2 and MIINIT (`INIT2@0x10b`..`0x117`), each
append's AUTORUN its own layer of them. MPINIT and USINIT run only through their hook chains: INIT2 puts MPINIT (script
0x1fc6) in slot 0 of `G[0x314de6]` and USINIT (0x1fc7) in slot 0 of `G[0x314e06]` (`INIT2@0x12c`, `0x131`), and each
append's AUTORUN puts its layer in the slot of its selector (`$1$AUTORUN@0x69`, `0x6e`; the same offsets in `$2$`, `$3$`
and `$11$AUTORUN`, slots 2, 3 and 11).

**Choosing a stage.** CAMP offers one stage, `next_stage_id` `G[0xb27ed]`. It clears it, orders the 1000 stage ids by
`stage_sort_keys` with sort-indices-by-key-sum (`CAMP@0xefe`, `0xf03`) and takes the first in that order that has no
`stage_side_flags` (`CAMP@0xf43`..`0xf51`) and passes its test (`CAMP@0x1165`..`0x12b8`): the stage has a map
(`CAMP@0x116a`), is not in `stage_cleared_flags` `G[0x8b0ca]` (`CAMP@0x1180`), has bit `G[0x42f4]` of its
`stage_route_bits` set when it has route bits (`CAMP@0x118f`..`0x11b9`), its prerequisite, if any, has a map and is
cleared (`CAMP@0x11ba`..`0x11fe`), both its `stage_required_flags` are set (`CAMP@0x121c`) and neither of its
`stage_barring_flags` (`CAMP@0x1276`); a flag v is `G[0x1b80 + v − 1]` = 1. CAMP draws the offered stage's title and its
STINIT2 picture and lines (`CAMP@0x1c73`..`0x1d37`, `0x1d68`). A sortie clears `field_phase` `G[0x14e26]`
(`CAMP@0xaea`), sets `G[0]` to 4 and copies the offer into `current_stage_id` (`CAMP@0xaef`..`0xafe`). Scenes set the
stage themselves, each clearing `field_phase` first: SC0000 stage 1 (`SC0000@0xea6`, `0xeba`), `$2$SC0010` stage 201
(`$2$SC0010@0x7710`, `0x7724`), `$3$SC0020` stage 301 (`$3$SC0020@0x83ac`, `0x83c0`) and AWAKEEVENT one from
`G[0x164c61]` (`AWAKEEVENT@0x93a`..`0x959`); so do DEBUGFIELD and DEBUGFIELD2. The 26 side stages (`stage_side_flags`:
101..106, 231..235, 331..342 and 501..503) are never CAMP's offer.

**Entering the field.** FIELD sets `field_active` `G[0x8b4b2]` (`FIELD@0x18`) and walks SCJUMP's context 4; when the
walk chose a scene it leaves for it (`FIELD@0x8a`). Otherwise, whatever `field_phase` is, it takes the map, the variant
and the BGM from STINIT (`FIELD@0xa2`, `0xae`, `0xba`..`0xc1`), `field_rotation` 0 (`FIELD@0xc6`) and the tint
(`FIELD@0xcb`..`0xf4`), and runs SETMAPDATA unless `G[0x57c0]` is set (`FIELD@0x100`..`0x10e`). While `field_phase` is
0 it then sets the stage up (`FIELD@0x111`..`0x210`): it copies the map's size into `field_width` and `field_height`
(`FIELD@0x11f`, `0x124`) and its five grids into the saved `field_*_grid` cells (`FIELD@0x14c`..`0x193`), and clears
`field_enemy_count` (`FIELD@0x16f`), the 50-cell unit arrays (`FIELD@0x19a`..`0x1b8` and on) and
`field_object_kind_textures` and `field_object_kind_counts` (`FIELD@0x20b`, `0x210`).

**SETMAPDATA** (the chain walker). It clears `map_tile_pictures`, `map_land_grid` and the 50-cell unit setup arrays
`G[0x2d9abc]`..`G[0x2d9fd0]` (`SETMAPDATA@0x0`..`0x98`), then walks the 32 slots of both chains with `G[0xd89eb]` as the
counter, calling MPINIT's slot k and then USINIT's slot k when set (`SETMAPDATA@0x9d`..`0xea`). For each setup slot 1 to
49 with a start kind it takes the first cell, row by row, whose `map_object_grid` is the slot's `unit_setup_start_kinds`
and whose `map_marker_grid` is its `unit_setup_markers`, into `unit_setup_columns` and `unit_setup_rows`
(`SETMAPDATA@0xed`..`0x1cb`). Of the five grids it clears only the land grid; the chains write every row of the map's
size.

**Placing the units.** FIELD sorts the slots 1 to 49 whose `unit_setup_arrivals` is not 1 into three lists
(`FIELD@0x231`..`0x2f5`), after an entry test (`FIELD@0x34b5`..`0x35c2`): the slot has a faction or a unit, its
`unit_setup_difficulty_masks` lacks bit `G[0xcd00]`, both `unit_setup_required_flags` are set and neither
`unit_setup_barring_flags`. A slot of another faction than 1 goes to list 0; a faction-1 slot to list 1 when its unit is
below 100 and that unit's `G[0xbb8dc]` state is 3, else to list 2. After SETUNITLIST (`FIELD@0x304`) FIELD gives each
list-1 slot the roster entry whose unit `G[0xbc0ac]` is the slot's (`FIELD@0x307`..`0x3e7`), then places lists 0 and 1
(`FIELD@0x3ea`..`0x459`); list 2, the slots `unit_setup_labels` calls 自由枠, is left for the sortie screens, which read
`unit_setup_cursor` (`SELSALLY@0x7a9`, `ASSIGNSALLY@0x87e`). Placing a slot (`FIELD@0x36ae`..`0x37a6`): a list-1 slot's
unit comes from its roster entry, another's is `unit_setup_units` (`FIELD@0x36ef`); FIELD makes the setup slot the
unit's slot (`G[0x30fb32]`) and `unit_setup_cursor` (`FIELD@0x3716`, `0x371b`), writes the unit's column, row and
`unit_setup_facings` value (`FIELD@0x3720`..`0x3746`) and runs SETUN, which copies the faction, `unit_setup_unit_flags`,
`unit_setup_params`, the item and the level into the unit (`SETUN@0x2c`..`0x5e`, `0x233`..`0x28c`, `0x37e`..`0x40b`). A
slot with `unit_setup_objects` then writes that object kind into `field_object_grid` at its cell and stops
(`FIELD@0x374e`..`0x3773`); any other runs SALLYUN, and a unit whose faction is hostile (`G[0x8f141][faction]` not
`G[0x8f142]`) adds 1 to `field_enemy_count` (`FIELD@0x3774`..`0x3798`).

**Arrivals.** At the start of a faction's turn `G[0x8f13b]`, FIELD runs the entry test and the arrival test for each
unplaced slot of that faction whose `unit_setup_arrivals` is 1 and places those that pass (`FIELD@0x4387`..`0x440e`).
The arrival test (`FIELD@0x35c3`..`0x36ac`): a non-zero `unit_setup_arrival_turns` must equal `field_turn`, both
`unit_setup_arrival_flags` must be set and neither `unit_setup_arrival_barring_flags`. A placed unit whose slot has
arrival 2 runs the arrival test too, then FIELD's `label_93aa` (`FIELD@0x9338`..`0x939e`), not decoded.

**Objects.** After the units FIELD scans the cells (`FIELD@0x45c`..`0x5ca`): each object kind on the map gets a texture
slot from 500 up in `field_object_kind_textures` (`FIELD@0x54e`..`0x584`), which SETMAPTEX fills from
`object_kind_pictures` (`SETMAPTEX@0x162`..`0x185`), and `field_object_kind_counts` counts, per kind, the cells whose
`map_cell_states` value is 0 (`FIELD@0x599`..`0x5c0`). `map_cell_states` `G[0x14e29]` keeps a value per map and cell
(`G[0x14e29] + 484 × map + cell`); FIELD backs up the current map's row with the flags and three grids and restores them
(`FIELD@0x9e79`..`0x9eb3`, `0xa1d6`..`0xa210`). FIELD then runs CHECKMISSION (`FIELD@0x5d2`).

**Pictures.** SETMAPTEX loads the field's textures: the background as 0x52 (`SETMAPTEX@0x2a`), the overlay layers as
0x53 and 0x54 (`SETMAPTEX@0x6a`), the tile pictures as 0x190 + k (`SETMAPTEX@0x118`), the object kinds' pictures
(`SETMAPTEX@0x162`..`0x185`) and the stage's 3D weather unless `G[0xcd25]` bit 3 is set (`SETMAPTEX@0x18f`..`0x364`); it
ends with ops 0x384, 0x387 (with `GS[0x3ed]`) and 0x388 (`SETMAPTEX@0x367`..`0x386`), which the port has no handler for.
FIELD animates the overlays from STINIT's overlay arrays (`FIELD@0xab49`..`0xadb0`). SETCUBE copies `field_land_grid`
into a work grid and runs a queue from cell `G[0x8d17d]`, `G[0x8d17e]` over four directions turned by `field_rotation`,
reading `land_kind_adaptations` (`SETCUBE@0x0`..`0x84`, `0x87`..`0xda`, `0x2c6`); what it computes is not decoded.

**Winning and losing.** FIELD's goal check (`FIELD@0x2b1f`..`0x2e41`) ends the battle, in this order: no unit left on
the player's side (`G[0x8f13d]` 0, 味方全滅) or the leader withdrawn (味方リーダー撤退敗北), a defeat; `stage_goals` column 3, a flag
set, a defeat; column 2, a flag set, a victory; column 1, an object kind whose `field_object_kind_counts` is 0, a
victory (38 stages: kind 202, 目的地); column 0, a victory: −1 when every hostile faction is gone (`G[0x8f13c]`,
`G[0x8f141]` against `G[0x8f142]`), −2 when every living side-1 unit of a hostile faction is, v > 0 when unit v
(`G[0x8dbbf]` by slot) is defeated. A turn limit ends it too, when `field_turn` reaches `stage_turn_limits`: a victory
for the four stages with `stage_turn_limit_wins`, else a defeat (`FIELD@0x3f7e`..`0x3fd2`). The outcome goes into
`battle_result` `G[0x8b0c9]` and `G[0x227372]`, 1 won, 2 lost. FIELD then runs RESULT (`FIELD@0x11ae1`); a non-zero
`battle_result` after it marks the stage in `stage_cleared_flags`, raises `field_victories`, adds 1 to `G[0x7eda + i]`
for each set flag `G[0x1b80 + i]` and raises `G[0xb27eb]` (`FIELD@0x11ae4`..`0x11b55`); RESULT itself writes 0 into it
(`RESULT@0x594`, `0x654`).

**Missions.** A stage has up to five missions, slots 1 to 5 of a row of ten (MIINIT), and their state is saved:
`mission_states` (bit 0 open, bit 1 achieved) and `mission_progress`. CHECKMISSION runs from FIELD (`FIELD@0x5d2`),
RESULT (`RESULT@0x65f`), MAPINFO and ORGANIZE (`MAPINFO@0x200`, `ORGANIZE@0x9b`). For each slot with a `mission_texts`
entry (`CHECKMISSION@0x1d`..`0x2f`) it opens a closed mission when its tests pass: the unit `mission_required_units`,
the bit `mission_required_bits` and the three `mission_open_flags` and `mission_open_barring_flags`, none of which any
layer writes (`CHECKMISSION@0x19e`..`0x328`); it marks an open one achieved when its kind's test passes and its three
`mission_goal_flags` are set (`CHECKMISSION@0x329`..`0x45e`); then a kind-8 mission takes the number of achieved
missions as progress and the number of open ones as its count, and is achieved when they are equal
(`CHECKMISSION@0xe6`..`0x19a`). The kind tests: kind 9 needs a won battle and `field_turn` no greater than the count
(`CHECKMISSION@0x346`..`0x388`); kind 1 progress of at least `field_enemy_count` (`CHECKMISSION@0x38b`..`0x3be`); the
others progress of at least `mission_counts` (`CHECKMISSION@0x3c1`..`0x3e5`). FIELD counts progress for open, unachieved
missions: kind 1 with target 0, and kinds 2 and 3 when the target is 0 or the unit `G[0x8dbbf][G[0x8d9fc]]`, kind 4 when
it is `G[0x8dbbf][G[0x30fb31]]` (`FIELD@0x7d91`..`0x8030`), kind 6 when it is the object kind
(`FIELD@0x8e26`..`0x8e6a`); ADDITEM counts kind 5's items (`ADDITEM@0x1b5`..`0x252`). RESULT pays every open, achieved
mission: it adds the `mission_rewards` to `G[0xb27ec]`, kept within 0 to 999,999 (`RESULT@0x667`..`0x7cc`), and gives
`mission_reward_items` through ADDITEM (`RESULT@0x6f9`..`0x77b`).

**Reloading.** A load reruns SETMAPDATA, SETMAPTEX and SETCUBE when `G[0x57c0]` and `field_active` are both set
(`INIT2@0x540`..`0x554`). So the map's chain tables come from the current scripts after a load, keyed by the saved
`current_map_id` and `current_unit_setup_variant`; the field's grids, units and objects come from the save.

| table | ids | capacity | base | `$1$` | `$2$` | `$3$` | `$11$` | records |
|---|---|---|---|---|---|---|---|---|
| LAINIT | land kinds 0..91 | 100 | 28 | — | 1 | 9 | — | 38 |
| OBINIT | object kinds 1..947 | 1000 | 156 | 5 | 52 | 142 | 16 | 371 |
| STINIT | stages 1..503 | 1000 | 53 | 6 | 30 | 37 | 3 | 129 |
| STINIT2 | stages 2..325 | 1000 | 52 | — | 25 | 25 | — | 102 |
| MIINIT | stages 1..503 | 1000 | 53 | 6 | 30 | 37 | 3 | 129 |
| MPINIT (chain) | maps 1..503 | one map | 51 | 6 | 30 | 37 | 3 | 127 branches |
| USINIT (chain) | (map, variant) | 50 slots | 53 | 6 | 30 | 37 | 3 | 129 branches, 4,331 slots |

A dash is a layer that writes nothing in the executed image: `$1$` and `$11$LAINIT`, `$1$` and `$11$STINIT2`.

**Where the arrays lie.** The integer arrays are one run from `G[0x2d4961]` to `G[0x30fb31]`:

- MPINIT's `map_width`, `map_height`, the five `[22][22]` grids and `map_tile_pictures` `[100]`, `G[0x2d4961]` to
  `G[0x2d533b]`; `G[0x2d533b]` and `G[0x2d533c]` are written and read by no script;
- LAINIT, three arrays of 100 from `G[0x2d533d]`, all at 29 mod 100;
- two unnamed cells, `G[0x2d5469]` and `G[0x2d546a]`, then OBINIT, 18 capacities of 1000 from `G[0x2d546b]`, all at 731
  mod 1000;
- `unit_setup_cursor` `G[0x2d9abb]`, then USINIT's 26 runs of 50 cells (`[50]` and `[50][2]` arrays) from `G[0x2d9abc]`;
- STINIT2's picture `G[0x2d9fd0]` and STINIT's 49 capacities from `G[0x2da3b8]`, all at 32 mod 1000;
- `mission_slot_cursor` `G[0x2e6320]`, then MIINIT's 17 runs of 10,000 from `G[0x2e6321]` (`[1000][10]` and `[1000][30]`
  arrays), all at 33 mod 10,000, up to `G[0x30fb31]`.

The strings run from `GS[0x1af30]` to `GS[0x24fee]`: LAINIT's names, OBINIT's from `GS[0x1af94]` (484 mod 1000), three
capacities on OBINIT's grid that no script writes or reads (`GS[0x1b37c]`..`GS[0x1bf33]`), USINIT's 50 labels from
`GS[0x1bf34]`, and from `GS[0x1bf66]` STINIT's, STINIT2's and MIINIT's, all at 534 mod 1000. Every base above agrees
with the `lookup-array` operands that read it.

### LAINIT (land kinds)

Leader `GS[0x1af30]`, capacity 100. 38 land kinds: 28 by the base table, 1 by `$2$LAINIT` (12, 穴) and 9 by `$3$LAINIT`
(4, 13..15, 27..30, 35). The ids go by tens with the adaptation class: 0..4 none (断崖, 絶壁, 橋, 壁, 隠し地形), 11..15 class 1 (空
…), 21..35 class 2 (平地, 草地 … and 26, 目的地), 41..43 class 3 (川, 湖, 水), 51..53 class 4 (雪, 氷, 目的地), 61..64 class 6 (砂地, 沼地,
荒地, 目的地), 71..72 class 5 (溶岩, 炎床), 91 none (テーマパーク). INIT2 names the classes in `GS[0xb911 + class]`: 0 移動不可, 1 空中適応, 2
地上適応, 3 水上適応, 4 雪原適応, 5 溶岩適応, 6 荒地適応 (`INIT2@0xa0`..`0xbe`). Indexed by a cell's `field_land_grid` value.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x1af30]` | 1 | 38 | 断崖 / 平地 / 川 … | `land_kind_names`: FIELD's cell panel (`FIELD@0x11665`) |
| `G[0x2d533d]` | 1 | 37 | 11 colours, 0xff48 to 0xffffff | `land_kind_colors`: a non-zero one goes to gfx-draw-color for the cell (`FIELD@0xb117`..`0xb12c`) |
| `G[0x2d53a1]` | 1 | 1 | 1 (land 91, `LAINIT@0x186`) | `land_kind_draw_flags`: a set one sends the cell's tile down another drawing path (`FIELD@0xa765`..`0xa7f5`) |
| `G[0x2d5405]` | 1 | 32 | 1..6 (1×5, 2×15, 3×3, 4×3, 5×2, 6×4) | `land_kind_adaptations`: FIELD's panel shows its name (`FIELD@0x116a0`); 0 ends FIELD's land checks (`FIELD@0x4ca8`, `0x11158`); MVSEEK, SETRANGE, SETROUTE, ATSEEK, SETCUBE, CHECKSS2 and `$2$CHECKSS2` read it (`MVSEEK@0x47a`, `SETRANGE@0x100`, `SETROUTE@0xac`, `ATSEEK@0xb61`, `SETCUBE@0x2c6`, `CHECKSS2@0x15a`) |

### OBINIT (object kinds)

Leader `GS[0x1af94]`, capacity 1000. 371 object kinds, ids 1 to 947: 156 by the base table, 5, 52, 142 and 16 by `$1$`,
`$2$`, `$3$` and `$11$OBINIT`. Kinds 1 to 5 are the start points スタート地点① to ⑤, which have only a name; the others are
treasure (12, 財宝), events (201, イベント), goals (202, 目的地; 203, 危険地帯), doors, walls, pillars and props. All 18 arrays lie
on the grid (731 mod 1000) from `GS[0x1af94]` and `G[0x2d546b]` to `G[0x2d9abb]`. Indexed by a cell's
`field_object_grid` value (FIELD's local `0xc06`, `FIELD@0x4c5d`, `0x67a3`), and by kind in SETMAPTEX's loop.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x1af94]` | 1 | 371 | スタート地点① / 財宝 / 目的地 … | `object_kind_names`: FIELD's cell panel (`FIELD@0x11769`); `$2$SC2090`, `$2$SC3080`, `$3$SC2130` read it |
| `G[0x2d546b]` | 1 | 366 | 360 pictures | `object_kind_pictures`: loaded into the kind's `field_object_kind_textures` slot (`SETMAPTEX@0x162`..`0x185`; `FIELD@0x54e`) |
| `G[0x2d5853]` | 2 | 62 | 7 sounds | `object_kind_sounds`: column 0 played at `FIELD@0x86fe`..`0x871b`, column 1 at `FIELD@0x67dd`..`0x67fa` |
| `G[0x2d6023]` | 1 | 366 | 32..1020 | `object_kind_widths`: draw-texture width (`FIELD@0xaa74`, `0x8838`) |
| `G[0x2d640b]` | 1 | 366 | 90..2000 | `object_kind_heights`: draw-texture height and frame row offset (`FIELD@0xa96e`, `0xaa7b`) |
| `G[0x2d67f3]` | 1 | 29 | −340..540 | `object_kind_y_offsets` (`FIELD@0xaa9e`, `0x885b`) |
| `G[0x2d6bdb]` | 1 | 366 | 1..60 | `object_kind_frames`: above 1, with `G[0xcd25]` bit 2 clear, the picture is animated (`FIELD@0xa890`..`0xa8c8`) |
| `G[0x2d6fc3]` | 1 | 38 | 50..120 | `object_kind_frame_times` (`FIELD@0xa8ba`) |
| `G[0x2d73ab]` | 1 | 0 | | `object_kind_turn_rows`: never written; a set one picks the picture row (4 − `field_rotation`) mod 4 (`FIELD@0xa952`..`0xa97c`) |
| `G[0x2d7793]` | 1 | 48 | 1×32, −1×16 | `object_kind_depth_sides`: 1 draws at the cell's depth `G[0x226be1]` + 100, −1 takes the other branch (`FIELD@0xaa07`..`0xaa31`, `0x878d`, `0x6802`) |
| `G[0x2d7b7b]` | 1 | 25 | 1 | `object_kind_draw_modes`: passed to gfx-draw-color (`FIELD@0x88be`..`0x88cc`, `0xaacb`); Not decoded |
| `G[0x2d7f63]` | 1 | 38 | 1×19, 2×19 | `object_kind_classes`: 1 目的地, 危険地帯 …; 2 財宝, イベント, 鉄扉 …; tested by the map scan (`FIELD@0x4e4`), the second sound for 0 or 2 (`FIELD@0x67b3`), 3 (`FIELD@0xa984`); Not decoded |
| `G[0x2d834b]` | 1 | 74 | 1 | `object_kind_passable`: MVSEEK blocks a cell whose kind has 0 (`MVSEEK@0x1b7`..`0x1f5`); SETROUTE and FIELD read it (`SETROUTE@0x1aa`, `FIELD@0x8be2`) |
| `G[0x2d8733]` | 1 | 219 | 1 | `object_kind_attack_blocks`: ATSEEK stops at the cell (`ATSEEK@0xb87`); the panel shows × for it, else ○ (`FIELD@0x117e6`..`0x117fc`) |
| `G[0x2d8b1b]` | 1 | 2 | 1 (12 財宝, 202 目的地) | `object_kind_player_only`: FIELD skips the object for a unit whose faction `G[0x8da2f]` is not 1 (`FIELD@0x8ea1`..`0x8ecb`) |
| `G[0x2d8f03]` | 1 | 71 | 1051×17, 1052×54 | `object_kind_opening_skills`: SKINIT's skill (`GS[0x18ff0]`: 1051 解錠, 1052 破壊) that ATSEEK lets target the cell (`ATSEEK@0x611`..`0x646`); the panel shows its name (`FIELD@0x117a4`) |
| `G[0x2d92eb]` | 1 | 306 | 1 | `object_kind_listed`: the cell panel shows the object only for these (`FIELD@0x11743`..`0x11822`); `FIELD@0x4c6d` tests it |
| `G[0x2d96d3]` | 1 | 15 | −7..−1 (−4×5, −2×7 …) | `object_kind_height_offsets`: moves the drawn object 30 a step, a height step's 30 (`FIELD@0xa71e`..`0xa73a`, `0xa74c`) |

### STINIT (stages)

Leader `GS[0x1bf66]`, capacity 1000. 129 stages: base 1 to 53, `$1$` 101 to 106, `$2$` 201 to 225 and 231 to 235, `$3$`
301 to 325 and 331 to 342, `$11$` 501 to 503. A stage's map is its id except base stages 27 to 53: 27 has map 26 and 34
map 32, each with unit variant 2, so they replay stages 26 and 33's maps with other units; 28 to 33 have their id less
1, 35 to 53 less 2. The 33 arrays the layers write and the never-written `G[0x2dd298]` lie on the grid (32 mod 1000)
from `GS[0x1bf66]` and `G[0x2da3b8]` to `G[0x2e6320]`; the leader declares `G[0x2daf70]`, which no lookup reads, and
`G[0x2e5b50]`, which one record writes. Indexed by `current_stage_id` (FIELD, SETMAPTEX, SETUN, CHECKMISSION and the
others) or by CAMP's candidate.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x1bf66]` | 1 | 129 | 序説　闇の力を操りし者 … | `stage_names` (`CAMP@0x1d68`, `DRAWMISSION@0x1a2`, `SAVE@0x2abf`) |
| `GS[0x1c34e]` | 6 | 129 | 目的地で味方ユニットの待機 … | `stage_goal_texts`: 0 the victory goal, 1 a second line, 3 the defeat goal, 4 a second line (`DRAWMISSION@0x216`) |
| `G[0x2da3b8]` | 1 | 129 | 21 pictures | `stage_backgrounds`: texture 0x52 (`SETMAPTEX@0x2a`; `FIELD@0x9b60`, `0x9d70`, `0xa609`) |
| `G[0x2da7a0]` | 2 | 112 | 19 pictures | `stage_overlay_pictures`: textures 0x53 + k (`SETMAPTEX@0x6a`) |
| `G[0x2daf70]` | 1 | 103 | 10..3250 | `stage_sort_keys`: CAMP's order (`CAMP@0xf03`) |
| `G[0x2db358]` | 2 | 59 | 1, 3 | `stage_overlay_draw_values`: gfx-draw-color (`FIELD@0xacc9`) |
| `G[0x2dbb28]` | 2 | 4 | 100 (column 1) | `stage_overlay_fades` (`FIELD@0xacef`) |
| `G[0x2dc2f8]` | 2 | 4 | 4000 | `stage_overlay_color_times`: animate-gfx-color-loop (`FIELD@0xacdd`) |
| `G[0x2dcac8]` | 2 | 4 | 40 | `stage_overlay_shifts` (`FIELD@0xadb0`) |
| `G[0x2dd298]` | 2 | 0 | | `stage_overlay_shift_times`: never written; read with the shift (`FIELD@0xad8c`) |
| `G[0x2dda68]` | 2 | 108 | 1, 5, 6 | `stage_overlay_columns`: frame columns (`FIELD@0xab49`) |
| `G[0x2de238]` | 2 | 108 | 1, 6, 7 | `stage_overlay_rows`: frame rows (`FIELD@0xab72`) |
| `G[0x2dea08]` | 2 | 108 | 1, 35, 36 | `stage_overlay_cells`: animation cells (`FIELD@0xac35`) |
| `G[0x2df1d8]` | 2 | 108 | 2000, 3000 | `stage_overlay_cell_times` (`FIELD@0xac4e`) |
| `G[0x2df9a8]` | 2 | 108 | 110..410 | `stage_overlay_scales` (`FIELD@0xac8a`) |
| `G[0x2e0178]` | 1 | 45 | 2×18, 3×4, 4×23 | `stage_weather_kinds`: 2 snow, 3 and 4 leaves, other non-zero rain (`SETMAPTEX@0x18f`..`0x364`) |
| `G[0x2e0560]` | 1 | 45 | 50..500 | `stage_weather_amounts` (the same) |
| `G[0x2e0948]` | 2 | 45 | 5 resources (0x1f04 HAPPA.CMO …) | `stage_weather_resources` (the same) |
| `G[0x2e1118]` | 1 | 129 | maps 1..503 | `stage_maps`: into `current_map_id` (`FIELD@0xa2`); CAMP's test (`CAMP@0x116a`) |
| `G[0x2e1500]` | 1 | 76 | 16 colours | `stage_tints`: into `field_tint`, 0xffffff when 0 (`FIELD@0xcb`..`0xf4`) |
| `G[0x2e18e8]` | 1 | 129 | BGM032..BGM052, 0x1000001 | `stage_bgm`: into `field_bgm` (`FIELD@0xba`..`0xc1`); SC5510, `$2$SC5520`, `$3$SC5540` |
| `G[0x2e1cd0]` | 1 | 129 | 1×127, 2×2 | `stage_unit_variants`: into `current_unit_setup_variant` (`FIELD@0xae`) |
| `G[0x2e20b8]` | 1 | 129 | 1..90 | `stage_enemy_levels`: SETUN's base level (`SETUN@0x37e`..`0x40b`); CALCSPEC |
| `G[0x2e24a0]` | 1 | 22 | 1×20, 4, 9 | `stage_voice_units`: into `G[0xdb95a]` for the opening voice (`FIELD@0x3981`..`0x39d0`) |
| `G[0x2e2888]` | 1 | 32 | 32 voices | `stage_voices`: played (`FIELD@0x3a37`), else PLAYCRY 0x19 (`FIELD@0x3a48`) |
| `G[0x2e2c70]` | 4 | 129 | column 0 −1×60, −2×26, units 5, 505, 506; 1 202×38; 2 one flag; 3 20 flags | `stage_goals` (see above; `FIELD@0x2b1f`..`0x2e41`) |
| `G[0x2e3c10]` | 1 | 14 | 5..30 | `stage_turn_limits` (`FIELD@0x3f7e`..`0x3fd2`; `FIELDMENU@0x1da`) |
| `G[0x2e3ff8]` | 1 | 4 | 1 | `stage_turn_limit_wins` (the same) |
| `G[0x2e43e0]` | 1 | 100 | stages 1..324 | `stage_prerequisites` (`CAMP@0x11ba`..`0x11fe`) |
| `G[0x2e47c8]` | 1 | 129 | 1×62, 2×30, 4×37 | `stage_route_bits` (`CAMP@0x118f`..`0x11b9`) |
| `G[0x2e4bb0]` | 2 | 28 | flags 3001..7011 | `stage_required_flags` (`CAMP@0x121c`) |
| `G[0x2e5380]` | 2 | 19 | flags 3101..7018 | `stage_barring_flags` (`CAMP@0x1276`) |
| `G[0x2e5b50]` | 1 | 1 | 1 (stage 1) | `stage_organize_flags`: ORGANIZE reads it (`ORGANIZE@0x802`); Not decoded |
| `G[0x2e5f38]` | 1 | 26 | 1 | `stage_side_flags`: skipped by CAMP's offer (`CAMP@0xf43`); CAMP's camera move on return needs 0 (`CAMP@0x2a4`..`0x2c8`) |

### STINIT2 (the briefings)

Leader `G[0x2d9fd0]`, capacity 1000. 102 stages, ids 2 to 325: 52 by the base table, 25 by `$2$STINIT2` and 25 by
`$3$STINIT2`, stages 2..53, 201..225 and 301..325; `$1$` and `$11$STINIT2` write nothing, so stage 1, the side stages
and `$1$`'s and `$11$`'s have no briefing. Its picture lies on STINIT's integer grid (32 mod 1000, just below
`G[0x2da3b8]`) and its lines on STINIT's string grid (534 mod 1000). CAMP reads it for `next_stage_id`.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x2d9fd0]` | 1 | 102 | 0x1f1e for all | `stage_briefing_pictures`: set as texture 0x4a and drawn when non-zero (`CAMP@0x1c73`..`0x1c96`) |
| `GS[0x1dabe]` | 10 | 102 | 魔王崩御の報せを受け、… | `stage_briefing_lines`: up to ten lines (column 9 for 7 stages), each non-empty one drawn (`CAMP@0x1cc6`..`0x1d37`) |

### MIINIT (missions)

Leader `GS[0x201ce]` (stride 10), capacity 1000. 129 stages, the same ids as STINIT's, layer for layer; each writes
slots 1 to 5 of its row of ten, slot 5 kind 8 (全てのミッションを達成) for every stage. The 13 arrays lie from `GS[0x201ce]` and
`G[0x2e6321]` to `G[0x30fb31]` on one grid (33 mod 10,000); five of them, CHECKMISSION's opening and goal tests, are
written by no layer. Indexed by `current_stage_id` and a slot (`CHECKMISSION`, `RESULT`, `DRAWMISSION`) or
`mission_slot_cursor` (`FIELD@0x7d91`, `ADDITEM@0x1bc`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x2e6321]` | 10 | 129 | 20..30000 | `mission_rewards`: added to `G[0xb27ec]` (`RESULT@0x6de`..`0x7cc`); `DRAWMISSION@0x662` |
| `G[0x2e8a31]` | 10 | 109 | items 216..3714 | `mission_reward_items`: through ADDITEM (`RESULT@0x73b`..`0x77b`); `DRAWMISSION@0x6a4` |
| `G[0x2eb141]` | 10 | 109 | 1 | `mission_reward_item_counts` (`RESULT@0x76b`, `DRAWMISSION@0x74b`) |
| `G[0x2ed851]` | 10 | 0 | | `mission_required_units`: never written (`CHECKMISSION@0x19e`..`0x1dc`) |
| `G[0x2eff61]` | 10 | 0 | | `mission_required_bits`: never written (`CHECKMISSION@0x1dd`..`0x275`) |
| `G[0x2f2671]` | 30 | 0 | | `mission_open_flags`: never written; three per slot at `3 × slot + k` (`CHECKMISSION@0x276`..`0x2da`) |
| `G[0x2f9ba1]` | 30 | 0 | | `mission_open_barring_flags`: never written (`CHECKMISSION@0x2db`..`0x314`) |
| `G[0x3010d1]` | 10 | 129 | 1..9 | `mission_kinds`: 1 defeat every enemy, 2 defeat units, 3 capture units, 4 a unit defeats units, 5 obtain items, 6 take objects, 8 every other mission, 9 win within the turns |
| `G[0x3037e1]` | 10 | 118 | 1..3414 | `mission_targets`: a unit (2, 3, 4), an item (5) or an object kind (6), 0 any (`FIELD@0x7de0`..`0x8e55`, `ADDITEM@0x1fc`) |
| `G[0x305ef1]` | 10 | 129 | 1..30, slots 1..4 | `mission_counts`: the progress needed, or the turns for kind 9; CHECKMISSION writes kind 8's (`CHECKMISSION@0x14c`..`0x157`) |
| `G[0x308601]` | 30 | 0 | | `mission_goal_flags`: never written (`CHECKMISSION@0x3e6`..`0x44b`) |
| `GS[0x201ce]` | 10 | 129 | 敵を３体撃破 … | `mission_texts`: a slot without one has no mission (`CHECKMISSION@0x1d`..`0x2f`) |
| `GS[0x228de]` | 10 | 129 | the same, three cells with another count | `mission_display_texts` (`RESULT@0xb94`, `DRAWMISSION@0x5f9`) |

### MPINIT (the map in play, on demand)

A chain table: SETMAPDATA calls its five layers through `G[0x314de6]` (slots 0, 1, 2, 3 and 11) on field entry and after
a load. Each branch tests `current_map_id` alone (`MPINIT@0x0`: `eq G[0x14e25] 1`) and runs to the next; no map has two
branches. The base has maps 1 to 51 (`MPINIT@0x0`..`0x6420`), `$1$` 101 to 106, `$2$` 201 to 225 and 231 to 235, `$3$`
301 to 325 and 331 to 342, `$11$` 501 to 503: 127 maps. Every branch writes the size with `mov`, the tile pictures it
uses (slots 0 to at most 34) with `mov`, and rows 1 to the height of all five grids with copy-inline-int-array, a row's
columns 1 to the width at `22 × row + 1`, in the order height, land, tile, marker, object (map 1: `MPINIT@0xe`..`0x2c`
and on).

| array | cells | maps | values | holds |
|---|---|---|---|---|
| `G[0x2d4961]` | 1 | 127 | 5..20 | `map_width`: into `field_width` (`FIELD@0x11f`); `SETMAPDATA@0x14b` |
| `G[0x2d4962]` | 1 | 127 | 10..20 (20 for 44) | `map_height`: into `field_height` (`FIELD@0x124`); `SETMAPDATA@0x127` |
| `G[0x2d4963]` | 484 | 127 | land kinds 0..72 | `map_land_grid`: into `field_land_grid` (`FIELD@0x14c`) |
| `G[0x2d4b47]` | 484 | 127 | 0, 400..434 | `map_tile_grid`: texture 400 + k, slot k of `map_tile_pictures`; into `field_tile_grid` (`FIELD@0x15a`) |
| `G[0x2d4d2b]` | 484 | 127 | 0..20 | `map_height_grid`: into `field_height_grid` (`FIELD@0x168`) |
| `G[0x2d4f0f]` | 484 | 127 | object kinds (1, 2, 4, 5 start points; 12; 202 …) | `map_object_grid`: the slots' cells (`SETMAPDATA@0x160`); into `field_object_grid` (`FIELD@0x185`) |
| `G[0x2d50f3]` | 484 | 127 | 0..about 170 | `map_marker_grid`: the slots' cells (`SETMAPDATA@0x179`); into `field_marker_grid` (`FIELD@0x193`) |
| `G[0x2d52d7]` | 100 | 127 | pictures | `map_tile_pictures`: texture 0x190 + k (`SETMAPTEX@0x118`) |

### USINIT (the unit setup in play, on demand)

A chain table: SETMAPDATA calls its five layers through `G[0x314e06]` right after MPINIT's. Each branch tests
`current_map_id` and `current_unit_setup_variant` (`USINIT@0x0`..`0x15`: `eq G[0x14e25] 1`, `eq G[0x8d9f9] 1`): the same
maps as MPINIT, layer for layer, with variant 1, and the base also maps 26 and 32 with variant 2 (stages 27 and 34); 129
branches. A branch writes slots 1 to 49, 10 to 48 of them, 4,331 in all, with `mov` and `set-string`, a slot's start
kind, marker, faction, value 0 to 3, label and unit first (slot 1 of map 1: `USINIT@0x1c`..`0x35`). The arrays are 50
cells a slot array (100 for the two-column ones), cleared by SETMAPDATA; the label is not.

| array | cells per slot | slots written | values | holds |
|---|---|---|---|---|
| `G[0x2d9abc]` | 1 | 4,331 | 2×2876, 1×1209, 4×203, 5×42, 3×1 | `unit_setup_start_kinds`: the start point object kind (`SETMAPDATA@0x10a`, `0x16b`) |
| `G[0x2d9aee]` | 1 | 4,331 | 1..about 170 | `unit_setup_markers` (`SETMAPDATA@0x184`) |
| `G[0x2d9b20]` | 1 | 77 | object kinds 557..926 | `unit_setup_objects`: written into `field_object_grid` in place of SALLYUN (`FIELD@0x374e`..`0x3773`) |
| `G[0x2d9b52]` | 1 | 4,277 | 2×2903, 1×1170, 4×203, 3×1 | `unit_setup_factions`: into the unit's `G[0x8da2f]` (`SETUN@0x38`); FIELD's lists (`FIELD@0x265`) |
| `G[0x2d9b84]` | 1 | 4,331 | 0..3 | `unit_setup_facings`: into the unit's `G[0x8daf7]` (`FIELD@0x373f`..`0x3746`) |
| `G[0x2d9bb6]` | 1 | 3,343 | 198 units, 1..973 | `unit_setup_units`: the unit of a non-player slot (`FIELD@0x36ef`); a joined unit below 100 a player slot takes (`FIELD@0x27f`..`0x2bc`, `0x334`); SETUN's match bit (`SETUN@0x536`..`0x56e`) |
| `G[0x2d9be8]` | 1 | 15 | 1 | `unit_setup_marks`: bit 5 of the unit's `G[0x8d9fd]` (`SETUN@0x573`), bit 1 of the roster entry's `G[0xd08cc]` (`FIELD@0x3b2`); Not decoded |
| `G[0x2d9c1a]` | 1 | 48 | 1 | `unit_setup_unit_flags`: into the unit's `G[0x8da61]` (`SETUN@0x4b`); Not decoded |
| `G[0x2d9c4c]` | 1 | 1,376 | 1..10 | `unit_setup_level_bonuses`: added to the level (`SETUN@0x3ab`..`0x3b9`); CALCSPEC |
| `G[0x2d9c7e]` | 1 | 3,161 | 1..171 | `unit_setup_params`: into the unit's `G[0x8e3f3]` (`SETUN@0x5e`); Not decoded |
| `G[0x2d9cb0]` | 2 | 3,571 cells | 158 items, 1002..3908 | `unit_setup_items`: by difficulty `G[0xcd00]`, the unit's first `G[0x8e1ff]` cell (`SETUN@0x233`..`0x28c`) |
| `G[0x2d9d14]` | 1 | 987 | 1×868, 2×119 | `unit_setup_difficulty_masks` (`FIELD@0x34e5`..`0x3508`) |
| `G[0x2d9d46]` | 2 | 249 cells | 7 flags, 5515..7027 | `unit_setup_required_flags` (`FIELD@0x3509`..`0x3560`) |
| `G[0x2d9daa]` | 2 | 203 cells | 9 flags, 5515..7027 | `unit_setup_barring_flags` (`FIELD@0x3563`..`0x35ba`) |
| `G[0x2d9e0e]` | 1 | 203 | 1 | `unit_setup_ambush_flags`: FIELD offers 待ち構える or 身を隠してやり過ごす for the unit (`FIELD@0x96d9`..`0x972a`); Not decoded further |
| `G[0x2d9e40]` | 1 | 819 | 1×812, 2×7 | `unit_setup_arrivals`: 1 arrives later, 2 rechecked (`FIELD@0x246`, `0x43c6`, `0x9369`) |
| `G[0x2d9e72]` | 1 | 812 | turns 1..30 | `unit_setup_arrival_turns` (`FIELD@0x35c8`..`0x35f2`) |
| `G[0x2d9ea4]` | 2 | 7 cells | flag 5507 | `unit_setup_arrival_flags` (`FIELD@0x35f3`..`0x364a`) |
| `G[0x2d9f08]` | 2 | 0 | | `unit_setup_arrival_barring_flags`: never written (`FIELD@0x364d`..`0x36a4`) |
| `G[0x2d9f6c]` | 1 | — | | `unit_setup_columns`: SETMAPDATA's (`SETMAPDATA@0x1a0`); `FIELD@0x43b`; RTN_M027, RTN_M038, RTN_M054 |
| `G[0x2d9f9e]` | 1 | — | | `unit_setup_rows`: the same (`SETMAPDATA@0x1ac`; `FIELD@0x447`) |
| `GS[0x1bf34]` | 1 | 4,331 | 自由枠×988, unit names | `unit_setup_labels`: no script reads it |

### What is saved

None of the tables: every array of LAINIT, OBINIT, STINIT, STINIT2 and MIINIT lies above the prefix, and so do the
MPINIT and USINIT arrays and the cursors `unit_setup_cursor` and `mission_slot_cursor`, which SETMAPDATA and the loops
rebuild. A save keeps the field's state, all below `0xd89c4`:

| saved cell | from | written by |
|---|---|---|
| `current_stage_id` `G[0x8d9fa]`, `next_stage_id` `G[0xb27ed]` | CAMP's offer | `CAMP@0xafe`, `0xf62`; the scenes above |
| `current_map_id` `G[0x14e25]`, `current_unit_setup_variant` `G[0x8d9f9]` | `stage_maps`, `stage_unit_variants` | `FIELD@0xa2`, `0xae` |
| `field_phase` `G[0x14e26]`, `field_active` `G[0x8b4b2]` | | FIELD, CAMP, the scenes |
| `field_land_grid` `G[0x8b4bc]`, `field_tile_grid` `G[0x8b6a0]`, `field_height_grid` `G[0x8b884]`, `field_object_grid` `G[0x8ba68]`, `field_marker_grid` `G[0x8bc4c]` `[22][22]` | MPINIT's grids | `FIELD@0x14c`..`0x193`; `unit_setup_objects` (`FIELD@0x375c`) |
| `field_width` `G[0x8b4b7]`, `field_height` `G[0x8b4b8]` | `map_width`, `map_height` | `FIELD@0x11f`, `0x124` |
| `field_rotation` `G[0x8b4b9]`, `field_bgm` `G[0x8b4ba]`, `field_scale` `G[0x8b4bb]`, `field_tint` `G[0x8f146]` `[5]` | `stage_bgm`, `stage_tints` | FIELD (`FIELD@0xc6`, `0xc1`, `0x1b13`, `0xcb`) |
| `map_cell_states` `G[0x14e29]` `[504][484]` | | FIELD |
| `field_object_kind_textures` `G[0x8c5c0]`, `field_object_kind_counts` `G[0x8c9a8]` `[1000]` | | `FIELD@0x54e`..`0x5c0` |
| `field_turn` `G[0x8cd90]`, `field_enemy_count` `G[0x8d60d]` | | FIELD |
| `battle_result` `G[0x8b0c9]`, `stage_cleared_flags` `G[0x8b0ca]` `[1000]`, `field_victories` `G[0xb27ea]` | the goals | FIELD, RESULT |
| `mission_states` `G[0xb6a57]`, `mission_progress` `G[0xb9167]` `[1000][10]` | | CHECKMISSION, FIELD, ADDITEM |
| the placed units' cells (`G[0x8da2f]`, `G[0x8da93]`, `G[0x8dac5]`, `G[0x8daf7]`, `G[0x8d9fd]` …) | USINIT's slots | SETUN, FIELD (the units' own section) |

So a change to STINIT, STINIT2, MIINIT, LAINIT or OBINIT reaches a saved game; a change to MPINIT reaches it only
through the chain tables a load rebuilds, while the saved grids keep the old map until the next stage starts.

## What is not decoded

**Boot, scenes, extras and progression**

- Op 0x30c, which SYSTEM4 runs with pad_input_bits on every boot (`SYSTEM4@0x230`), is not implemented in the port;
  what it does with the bits is not decoded. No boot table stops on an unimplemented opcode: all 150 table scripts of
  the boot image run to their exit.
- The state cells the scene pass tests before it sets a seen flag, G[0x12274c], G[0x314e86], G[0x314e87],
  G[0x314e88] and G[0xd89db] (`SYSTEM4@0x647`..`0x686`): G[0x314e86] also skips the scene's script lookup
  (`SYSTEM4@0x342`) and every scene script clears it (`$2$SC0010@0xa6e`); G[0x314e88] bit 0 skips CAMP's SCJUMP walk
  (`CAMP@0x4e`) and unlocks every book entry (`SETINFO@0x109`). What sets them is not traced.
- G[0x14e27], INIT's one cell, which FIELD steps between 0 and 6 (`FIELD@0x1aca`..`0x1afa`).
- Option cells with no option item: G[0x1b6b] (23 scene scripts of `$2$` and `$3$`), G[0xcd31] (CONFIG1's item 6/2,
  185 scene scripts), G[0xcd19] (read by no script but LOADCONFIG), G[0xcd33] (CONFIGJOY, 56 scripts), G[0xcd18],
  G[0xcd0c] and G[0xcd12] (the stick), GS[0x3ee] (CHECKCONFIG and CONFIGCV's font).
- The per-speaker arrays INITCONFIG4 resets, G[0x42f9], G[0xcd37] and G[0xd11f], and how CONFIGCV's page 31 maps
  onto them.
- `scenario_alt_pictures` (G[0x314d64]) against `scenario_pictures` (G[0x314d84]): GAMESTART draws both; which screen
  each belongs to, and the per-scenario bits of G[0xb2785], are not decoded.
- SCJUMP's contexts are named only by the code that sets them (FIELD, CAMP, PRISON offsets); what each moment is in
  play terms is not decoded. G[0xd8a61], the offer marks of context 3, has one reader (`CAMP@0x134b`), not traced.
- The CG gallery: G[0xeed78] and G[0xef930], which CGVIEWER reads by entry (`CGVIEWER@0x1297`, `0x12aa`) and no table
  writes; column 2 of cg_gallery_pictures, never written.
- New-game options: what kinds 2 to 4 of new_game_option_kinds do in GAMESTART, and which cells hold options other
  than 1 (チュートリアル, `GAMESTART@0x6c9`).
- option_item_minimums (G[0x1109af]) is written by no table; the reading at `CONFIG1@0x103b` is not traced.
- The glossary's G[0x11b20c], read by INFOVO like a picture (`INFOVO@0x1203`) and written by no table; columns 6 and
  12 of glossary_line_conditions and 3 and 6 of profile_line_conditions, written alike with column 0 and read by no
  script; G[0xaa69d], the shared-profile marks profile_unlock_marks names (`SETINFO@0x22d`), and what sets them.
- The tutorials: the contents TUMES and `$3$TUMES` show, G[0x123379] (TUMES's second key), and the column 2 walker of
  setss_chain_script_ids (SETSSABSORB), which no listing reads through a two-dimensional lookup.
- PRECC's pictures G[0x123515..0x12351e], read as G[0x123513 + 2 x G[0x8e3c1 + k] + k], and the five ids they serve.

**People: units, speakers, voices, classes and the characters' state**

- The appends' cap bonuses `G[0x12356a]`, `G[0x12356d]`, `G[0x12356e]` and `G[0x12356f]` `[7]`: `$2$AUTORUN` and
  `$3$AUTORUN` add to them on every run and no script zeroes them. Whether a load, which runs INIT2 and the AUTORUNs
  again, adds them a second time in the same process is not established (the level cap is held at 99, but the HP, SP
  and stat caps are not). `G[0x12356b]` and `G[0x12356c]`, between them, are named by no script found.
- `G[0x1371e0]`, a CLINIT array (191 classes, 50..20000) that BARRACKEQUIP, PRISON, PRISONTREAT, ASSIGNSALLY, SELCC
  and three list builders read, is not decoded.
- `G[0xd08cc]` `[1000]`, a saved per-slot array beside the roster that ASSIGNSALLY, SELSALLY, FIELD and DEFEATCH use,
  and `G[0xbb8db]`'s bit 16, which PRISON, BARRACK, BREED and SELSALLY set and reset, are not decoded.
- `unit_gauge_maxima` `G[0x12412f]`: what the battle slot's gauge `G[0x8eee3]` does when it reaches the maximum is not
  decoded.
- The army counts `G[0x31030c]` `[2]` that CAMP shows against `army_capacities`: what they count is not decoded.
- Stat column 6: no BRINIT text names it (columns 0..5 are 腕力, 魔力, 敏捷, 技量, 幸運, 防御).
- The awakening goal state's bit 16 (CAMP sets it with bit 0) and the character join state's bits 16 and 17
  (UNITECH): what reads them is not decoded. `awakening_goal_notices` is 1 for every goal.
- CPINIT's pictures: what each of the eight shows is seen in the files (the table in CPINIT's section), but the
  battle slot cells they go into (`G[0x8f00f]`, `G[0x8f0a5]`, `G[0x8f109]`, `G[0xd895c]`) are not traced into the
  battle's drawing, so where a battle draws each is not decoded.
- HP and SP: the two pools are taken to be HP and SP from the skills' texts and the current-under-maximum clamps; no
  text names a pool's cell. `class_equip_masks` is taken to be the item kinds a class may equip (SETADAPT), and the
  six terrain adaptation names to be the columns of `class_terrain_adaptation`.

**Items and skills**

- **Items and skills: the fields no script uses.** No script reads ITINIT's `G[0x18e474]`, which 152 records set to
  1..4, or AFINIT's signed grid `G[0x12337e]` [9][9] (AFINIT@0x0..0x23). No record writes `G[0x1951d4]`, which no script
  reads either, nor `G[0x18d4d4]` (GAMESTART@0x1421), `G[0x19ced4]` (CALCARM@0x43), `G[0x211a05]`, `G[0x2129a5]` or
  `G[0x213175]` (CALCSPEC@0x714, @0x74c, @0x768), which scripts read. What they would hold is open.
- **Items and skills: AFINIT's name grid has no reader.** No script names a cell of `GS[0xb7ee]` [9][32] by a
  `global-string` operand. That the rows name the item kinds, the skill groups and the factions rests on the records'
  values and on B's EBINIT faction field (`GS[0xb8ef]`). How a screen gets a kind's or a group's name is not found.
- **Items and skills: two skill flags FIELD reads.** `G[0x20d3b5]` (31 records, whose descriptions say 吹き飛ばす;
  FIELD@0xeb63) and `G[0x20db85]` (1201 and 1440; FIELD@0x76a5) are not followed past the reading site. Skill 1440's
  description has not been checked against the flag.
- **Items and skills: the area shapes.** Items' `G[0x197114]` and skills' `G[0x20aca5]` hold shapes 1 to 5, which
  ATSEEK, BOMBSEEK and CALCDAMAGE read. Which cells each shape covers is not decoded.
- **Items and skills: target kinds 4 and 6.** Skills 1051 and 1052 (解錠, 破壊) have target kind 4, and no record has 6.
  CALCART tests 6 beside 1 (CALCART@0x1fa, @0x51a). Neither is followed into ATSEEK or FIELD.
- **Items and skills: stat code 1.** A kind 4 skill's condition compares one of five unit cells or a column of
  `G[0x8dd81]` (CHECKSS@0x178..0x528). Code 1, `G[0x8db5b]`, is named only by that use. Codes 2 to 5 are the move, the
  jump, the ＨＰ and the ＳＰ.
- **Items and skills: CHECKSS2's base rules.** The section names the base rules by kind: area, magic, range and slayer.
  The skill-by-skill list of CHECKSS2@0x0..0x2e6 is not written out, unlike the append layers'.
- **Items and skills: the unit 335 needs.** `$3$CHECKSS2` keeps 335 (クラウスを崇拝) only while a unit stands next to the
  attacker whose state has bits 0 and 1 and whose `G[0x8dbbf]` is 1 (`$3$CHECKSS2`@0x0..0xbd). The description names
  クラウス. That `G[0x8dbbf]` marks him is not established.
- **Items and skills: FIELD's copy of the items.** FIELD copies the counts, obtained flags, experience and levels into
  `G[0xd3f7d]`..`G[0xd6e5d]` and back (FIELD@0xa130..0xa145, @0xa48d..0xa4a2), with the roster. When each copy runs, and
  why, is not decoded.
- **Items and skills: INIT2's inline block at `G[0x30fb35]`.** Its length is not settled. It reaches into cells SELITEM
  uses: `G[0x30fb3b]` is the equipment slot being chosen.
- **Items and skills: the use flags past class 1.** `G[0x12341f]` is [5][32], by class and kind. AFINIT sets only class
  1's kinds 2, 3 and 6, and every reader tests class 1 (SELITEM@0x98c, SETACTLIST@0x108, UNITECH@0x109). What the other
  rows are for is open.

**The battle: unit routines and animations**

- **The seek scripts.** ATSEEK, MVSEEK, SETROUTE, BOMBSEEK and CHECKVICT (the preloaded slots 0x1d, 0x1f, 0x1e, 0x1c,
  0x1b), SETBOMBTARGET and PREACT are read here only through their callers: what the mode `G[0x22737d]` (1, 0x10000,
  0x20000) selects, the other bits of `G[0x227568]`, the key `G[0x227cf8]` ATRTN sorts by, and how a route is built.
- **The moving providers' parameters.** RTN_M051, 053, 056, 058, 060 and 061 are read only as far as their calls and
  their result bit; their parameters (kind 51's four, kind 61's 3, 1 and a `G[0x8dbbf]` value) are not decoded.
- **The unit cells the providers test.** What `G[0x8da2f]` (the "side filter"), `G[0x8f141]` (a side's group),
  `G[0x8dbbf]`, `G[0x8dedf]` and `G[0x8df11]` (the percentage), bits 0 and 1 of `G[0x8d9fd]`, and the action cells
  `G[0x218f35]`, `G[0x218765]`, `G[0x20b475]`, `G[0x2075f5]` and `G[0x20e355]` mean belongs to the unit and skill
  tables; here they are named by address only.
- **Result value 8.** FIELD runs `label_63d6` for the unit when `G[0x229a9a]` has 0x8 (`FIELD@0x4897`..`0x48aa`); no
  script read here sets it.
- **The unread cells.** RTINIT's `G[0x272ee1]` array (never written, never read), its flag arrays `G[0x28b581]` and
  `G[0x2aff71]` (read, never written), BTANINIT2's `G[0x223b1a]` (read, never written), and BTANINIT's `G[0x226234]`
  (2 in every branch), `G[0x22623e]` and `G[0x226266]` (no reader; the rows by their values).
- **The appends' ids.** The appends' pictures and two sounds carry the append's number in the high byte; that the engine
  reads these from the append's archive follows `set-texture`'s contract in `vm-map/opcodes.toml` and was not checked
  in a run.
- **Part 2's layout.** How FIELD lays out part 2 between the actor and the target for each `G[0x219ed9]`
  (`FIELD@0xf067`..`0xf34e`, float operands), and what the local lists `0xc65f` and `0xc759` that choose the units of
  parts 7 to 9 hold.
- **The units' snapshot.** Why FIELD copies the routine, the use counts and `G[0x8ef47]` into `G[0x93ea5]`..
  (`FIELD@0xa034`..`0xa065`) and back (`FIELD@0xa391`..`0xa3c2`).
- **Routine 143.** Its steps 12 to 15 are unreachable because steps 10 and 11 are missing; whether native AGE behaves
  that way was not checked in a run.

**Stages and maps**

- **The side stages.** CAMP's offer skips the 26 stages with `stage_side_flags` (101..106, 231..235, 331..342 and
  501..503); which script lets the player start them, and what CAMP's camera move on return after a stage without the
  flag shows (`CAMP@0x2a4`..`0x2c8`), is not traced.
- **The object kinds' finer fields.** `object_kind_classes` (1, 2, and the 3 FIELD tests), `object_kind_draw_modes`, the
  sign of `object_kind_depth_sides`, which event plays each of `object_kind_sounds`, and what `object_kind_listed` does
  besides the cell panel (`FIELD@0x4c6d`) are not decoded. `land_kind_draw_flags`' other drawing path, for land 91 only,
  is not either.
- **The overlays' animation.** The overlay fields are named from the operations FIELD passes them to
  (`FIELD@0xab49`..`0xadb0`); how each combines on screen, and `stage_overlay_shift_times`, which no layer writes, are
  not checked against native.
- **SETCUBE.** It copies `field_land_grid` and runs a queue from `G[0x8d17d]`, `G[0x8d17e]` over four directions,
  reading `land_kind_adaptations`; what it builds in `G[0x226be1]`, `G[0x226dc5]` and `G[0x226fa9]` is not decoded.
- **USINIT's undecoded slot values.** `unit_setup_marks` (bit 5 of `G[0x8d9fd]`, bit 1 of `G[0xd08cc]`),
  `unit_setup_unit_flags` (`G[0x8da61]`), `unit_setup_params` (`G[0x8e3f3]`, 1..171) and `unit_setup_facings`
  (`G[0x8daf7]`, 0..3, named as a facing without proof) are copied into unit state whose meaning belongs to the units'
  section. `unit_setup_ambush_flags`' choice and what arrival 2 does (`FIELD@0x9338`..`0x939e`, `label_93aa`) are not
  decoded. `unit_setup_labels` is written and never read.
- **List 2.** The free player slots (自由枠) are not placed by FIELD's entry; how SELSALLY and ASSIGNSALLY fill them is not
  traced.
- **`map_cell_states`.** What a non-zero value means (an object taken, a door opened) and who writes it (through a local
  pointer in FIELD) is not traced; its extent, `[504][484]`, follows the largest map id, and no script names a cell
  between it and `G[0x50709]`.
- **The goal check's details.** The leader-withdrawal test, side 1 in goal −2 and `G[0x227372]` are read from FIELD's
  goal code without tracing the cells they test; the unit arrays `G[0x8dbbf]`, `G[0x8f13c]`..`G[0x8f142]` belong to the
  units' section.
- **After a cleared stage.** `G[0xb27eb]` and the counts `G[0x7eda + i]` FIELD raises for each set flag
  (`FIELD@0x11b0b`..`0x11b55`) are not named; `field_victories` has no reader.
- **Mission kinds 1 and 7.** Which event FIELD's kind-1 counter follows (`FIELD@0x7d91`..`0x7e36`) is not traced; kind 7
  appears in no record. `G[0xb27ec]`, where RESULT adds the mission rewards (kept within 0..999,999), is not named here.
  The five MIINIT arrays no layer writes are tested by CHECKMISSION but always 0.
- **The two mission texts.** Why the game keeps two copies (`mission_texts` for CHECKMISSION's test,
  `mission_display_texts` for display), three cells of which differ in a count, is not known.
- **`field_rotation`, `field_scale` and `G[0x8b4b3]`..`G[0x8b4b6]`.** Their writers during play are not traced;
  `G[0x8b4b3]` and `G[0x8b4b4]` (stepped by FIELD, `FIELD@0xda1`..`0xdc4`, `0x1499`) are left unnamed.
- **The unused cells.** `G[0x2d533b]`, `G[0x2d533c]`, `G[0x2d5469]`, `G[0x2d546a]` and the 3,000 strings
  `GS[0x1b37c]`..`GS[0x1bf33]` on OBINIT's grid are neither written nor read.
- **Opcodes.** SETMAPTEX ends with ops 0x384, 0x387 and 0x388 (`SETMAPTEX@0x367`..`0x386`), and CAMP's briefing and
  title use 0x384, 0x387, 0x388, 0x389, 0x38f and 0x392 (`CAMP@0x1ca7`..`0x1dc1`); FIELD's cell panel uses 0x389 and
  0x38f (`FIELD@0x116c1`..`0x11815`). All six are among the game's opcodes the port has no handler for; what they draw
  is not decoded here.
