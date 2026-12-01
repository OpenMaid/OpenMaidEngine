# 天結いラビリンスマイスター data tables (`*INIT`)

Canonical home for how 天結いラビリンスマイスター (labyrinth, SYS4485, AGE 4.85Q) stores its static game data: which `*INIT`
scripts exist, how they are layered, where each table lives in the global bank, and what is known of its fields. Names
for the fields that are understood live in [the labyrinth globals registry](../vm-map/globals-labyrinth.toml) (generated
→ [its global reference](global-reference-labyrinth.md)). It is the sequel of 天結いキャッスルマイスター, and most of its
tables have the names of [that game's](amayui-data-tables.md) (EBINIT, ITINIT, SKINIT, ILINIT, ALINIT, IMINIT, STINIT2,
STINIT, MPINIT, AMINIT2, CDINIT2 and others); its boot has the same shape, hook chains of 32 slots, here with two
appends. The other games' tables are in [天冥のコンキスタ's](tenmei-data-tables.md), [封緘のグラセスタ's](fuukan-data-tables.md),
[Kamidori's](kamidori-data-tables.md), [珊海王の円環's](sankai-data-tables.md), [神のラプソディ's](rhapsody-data-tables.md),
[La DEA's](ladea-data-tables.md), [魔導巧殻's](koukaku-data-tables.md), [Arterial's](arterial-data-tables.md),
[Verita's](verita-data-tables.md) and [戦女神ZERO's](bg0-data-tables.md), and Himegari's in [its
registry](../vm-map/globals.toml). A reading here rests on labyrinth's own data or consumers, never on a likeness alone:
where a table is amayui's, its section says what is the same and what differs.

The game's modes are SYSTEM4's: a scene (1), NOVEL (2), the world map ALLMAP (3), a labyrinth's stage FIELD (4), the
town TOWN (6) and DEAL (7) (`SYSTEM4@0x730`..`0x7d3`; "Boot" below).

## How the data gets into memory

Like the other games, labyrinth has no data files. Every table is a script of constant writes into the flat global
bank: `mov` for integers (a negative value is written as `sub X 0 N`), `set-string` for text, `copy-inline-int-array`
for a few bulk arrays; some tables write through pointers (`lookup-array-2d` into a local pointer, then `mov` to it).
Runtime code reads the bank with `lookup-array` (`base + id`) and `lookup-array-2d` (`base + row * stride + column`).

**One array per field.** A table is a set of parallel arrays. A record's field is the cell `base + cells_per_id * id +
column`: one cell per id for a scalar, several for a short list. Each array is allocated for the table's *capacity*
whether or not an id is used, and the arrays of a table lie back to back. Ids are sparse and mostly start at 1.

**Boot order.** `INIT2.BIN` writes its constants (`INIT2@0x0`..`0x14f`), then calls 40 initializers in this order
(`INIT2@0x154`..`0x1c9`): SCINIT, AMINIT2, WDINIT, SHINIT2, ALINIT, IMINIT, ORINIT, AFINIT, CNINIT, EBINIT, ITINIT,
SKINIT, ILINIT, COINIT, DUINIT, LAINIT, OBINIT, RTINIT, STINIT2, HAINIT, DIINIT, CDINIT2, MIINIT, GMINIT, GEINIT,
CVINIT, OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, SNINIT, EUINIT, FAINIT, VIINIT, CIINIT, BIINIT, TUINIT,
BTANINIT2. It fills the hook chains' slot 0 and three picture lists (`INIT2@0x1cc`..`0x27b`). Op `0x143` then runs each
mounted append catalog's AUTORUN, in selector order (`INIT2@0x280`): `$1$AUTORUN` and `$2$AUTORUN`, which call their own
`$n$<TABLE>.BIN` for all 40 tables, in the same order, with no test before any call (`$1$AUTORUN@0x0`..`0x75`, the same
in `$2$`). The install has the two appends, so a table's runtime image is the **base, then `$1$`, then `$2$`**, later
writes winning. Of the 80 fragments, 34 write nothing ("The appends' drivers" below).

**On demand.** Twenty-two scripts are not run by INIT2's calls, so they are not in the boot image: twelve tables,
SCJUMP, TUMES, EVINIT, CSINIT, CCINIT, MPINIT, STINIT, CDINIT, AMINIT, SIINIT, SHINIT and BTANINIT, and ten chain
scripts, SETL2DMOC, READY, CLOSE, START, STAGEREADY, STAGECLOSE, STAGEROUND, STAGERAID, SETSTAGEFLAG and STAGESTART.
INIT2 puts each in slot 0 of a hook chain, and each append its fragment in its own slot ("Hook chains" below); the
screen that uses the table walks the chain.

## Which files are authored data

`games/labyrinth/` holds the archives `DATA1`–`5.ALF` and the two appends `APPEND01.ALF` and `APPEND02.ALF`, each with
its `.AAI` index (selectors 1 and 2; 502 and 877 entries), the engine (`AGE.EXE`, `AGERC.DLL`), the launchers
`Autorun.exe` and `startup.exe`, four uninstallers, a readme and a manual, and 106 loose game files in its root:
`SYS4INI.BIN`, 91 scripts (6 of them append records), 13 pictures and one Live2D model (`BM162A.MOC3`). Native AGE reads
a loose file before the archive, and the data tooling reads the install the same way (`tools/paths.py`'s `scripts()`),
so every count below includes them. Twelve tables and chain scripts have a loose copy, BIINIT, CSINIT, EVINIT, FAINIT,
IMINIT, ITINIT, OBINIT, RTINIT, SKINIT, STINIT, STINIT2 and VIINIT, and five fragments, `$1$GEINIT`, `$1$ITINIT`,
`$1$SCINIT`, `$1$SCJUMP` and `$1$SKINIT`; INIT2 and the AUTORUNs have none. The script catalog is `S4IC485`, with 609
scripts (458 base, 151 append: 77 `$1$` and 74 `$2$`). Where the loose files come from is not established here.

## Tooling

All commands run from `age-reimpl/` with `py -3.11 -X utf8` and `--game labyrinth` ([the tools
reference](tools-reference.md)):

1. `parse_sys4ini.py` → the asset index and call-script names.
2. `extract_phase2.py` → `build/games/labyrinth/disasm/*.asm` and the text corpora.
3. `init_image.py` → `build/games/labyrinth/init-image.json`, the **executed** boot image: the port's VM runs the boot
   order above and records what each of the 120 scripts INIT2 and the appends call wrote (40 tables and 40 fragments
   of each append), INIT2's own cells aside. Every one of them ends at its `exit`: no boot table needs an opcode the
   port lacks. INIT2's load restore, after the tables, runs the channel effects `0x358` and `0x35a` ("INIT2" below).
4. `init_layout.py` → each table's layout, inferred from the write order and the image, with 天結いラビリンスマイスター's
   leaders (`LABYRINTH` in the tool). `init_layout.py <TABLE>` prints a table's arrays column by column, `--markdown`
   the layout tables below, and `--write` saves them as `build/games/labyrinth/data/<TABLE>.layout.json`.
5. `global_map.py` → `build/games/labyrinth/global-var-map.{json,md}`, the access shape of every global, and
   `story_flags.py` → `build/games/labyrinth/story-flags-candidates.json`, the globals the scripts branch on.

`scjump_decode.py` is written for Himegari's SCJUMP and its cells, so SCJUMP's rules are read from the listings
("Scenes, extras and progression" below).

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

**The saved prefix.** A save keeps the integer globals below `0xecfc3` (970,691), the string globals below `0xcaa`
(3,242) and float global 0, the profile's `persistence.bankDimensions` ([the format notes](sys4-format-notes.md)); the
banks hold 6,598,415 integers, 30 floats and 135,487 strings. Every boot table's arrays lie above it (the lowest cell a
boot table writes is SCINIT's `G[0xf02c6]`, the lowest string SPINIT's `GS[0x3575]`), so a save carries none of them,
and INIT2 writes them on every boot and every load ("Boot" below): a change to a table reaches a saved game too. A
table's section says where the game copies a field into a cell below the prefix, which a save then keeps. The on-demand
tables write above it as well; the game copies what a stage, a town site or a shop needs into saved cells where it
does (each domain's "What is saved").

## Table inventory

"boot" means INIT2 runs the table and then `$1$AUTORUN` and `$2$AUTORUN` run its layers ("Boot" below; 34 of the 80
layers write nothing). "On demand" tables sit in slot 0 of a hook chain and their layers in slots 1 and 2; the scripts
that walk the chain are named. Some rows are not tables but chain scripts that the tables' screens walk, listed with the
tables they serve.

| table | holds | runs |
|---|---|---|
| SCINIT | scenes 0 to 6871: base 334 (337 records; 6720 to 6722 twice), `$1$` 19, `$2$` 18 | boot |
| SCJUMP | rules offering the next scene by context: base 333, `$1$` 21, `$2$` 18 | on demand: `scjump_chain_script_ids` (ALLMAP, FIELD, SELSTAGE, TOWN, DEAL) |
| READY | nothing: base, `$1$` and `$2$` are each a bare exit | on demand: `ready_chain_script_ids` (SETADVFLAG) |
| EVINIT | a CG's passes by event and variation: base 362 branches (151 events, 1 to 331), `$1$` 6 (events 400 to 402), `$2$` 17 (events 500 to 504) | on demand: `evinit_chain_script_ids` (scenes, INIT2 after a load, SETMEMOIR, CGVIEWER) |
| OPINIT1 | options items, 100 × page + item: base 75 (pages 1 to 4, 6 to 13, 31), `$1$` 0, `$2$` 0 | boot |
| OPINIT2 | options pages 1 to 4 and 6 to 13: base 12, `$1$` 0, `$2$` 0 | boot |
| GSINIT | new-game options 1, 2, 11 to 14, 21 to 23, 31: base 10, `$1$` 0, `$2$` 0 | boot |
| CGINIT | CG gallery cells, 250 × tab + 10 × page + place: base 356 (tabs 0 to 6), `$1$` 6 (tab 20), `$2$` 17 (tab 21) | boot |
| SPINIT | replays, 10 × page + slot: base 44 (pages 0 to 4, 30), `$1$` 1 (page 10), `$2$` 4 (page 11) | boot |
| MUINIT | music tracks 1 to 38: base 38, `$1$` 0, `$2$` 0 | boot |
| SNINIT | BGM ranges, tracks 4 to 62: base 23, `$1$` 0, `$2$` 0 | boot |
| EUINIT | extras room guides 1 to 3: base 1, `$1$` 1, `$2$` 1 | boot |
| FAINIT | objectives: base 82 (1 to 82), `$1$` 2 (83, 84), `$2$` 3 (85 to 87) | boot |
| VIINIT | glossary entries: base 99 (1 to 99), `$1$` 5 (111 to 115), `$2$` 0 | boot |
| CIINIT | character profiles: base 33 (1 to 28, 30 to 34), `$1$` 1 (29), `$2$` 0 | boot |
| BIINIT | information topics 1 to 182: base 91, `$1$` 0, `$2$` 0 | boot |
| TUINIT | tutorials: base 25 (1 to 25), `$1$` 1 (101), `$2$` 0 | boot |
| TUMES | tutorial pages: base 25 tutorials (191 pages), `$1$` tutorial 101 (6 pages), `$2$` empty | on demand: `tumes_chain_script_ids` (TUTORIAL) |
| CNINIT | speakers, ids 1..118, a speaker id a unit id (52: 50 base, `$1$` 1 (21), `$2$` 1 (53)): full name, name forms, CT picture | boot |
| EBINIT | units, ids 1..920 (257: 235 base, of them 23 speakers who are no unit; `$1$` 11 (21, 900..909), `$2$` 11 (53, 911..920)): each speaker's sex and voice character, and a unit's stats, growth, items, skills, pictures and Live2D models | boot |
| CVINIT | voice settings 0..32 (33: 31 base, `$1$` 1 (31), `$2$` 1 (32)): name colour, speaker, sample voice, name, cast; the setting of each voice character | boot |
| COINIT | styles, 30 × character + style, ids 31..2701 (47: 45 base, `$1$` 1 (631), `$2$` 1 (1591)): sort key, pictures, voices | boot |
| DUINIT | bonds, ids 1..34 and 301..307 (41: 36 base, `$1$` 2 (30, 31), `$2$` 3 (32..34)): a unit pair or, for 301..307, an element pair, and the stat rows of five levels | boot |
| CCINIT | chain script: class change rules (62 base, `$1$` 4, `$2$` 2), each a level rule | on demand: `ccinit_chain_script_ids` (CALCCC, from ADDEXP and UNITECH; every slot) |
| CSINIT | chain script: scene picture groups (152 base with 1,738 pictures, `$1$` 1 with 10, `$2$` empty) | on demand: `csinit_chain_script_ids` (the scene scripts' picture routine, DEBUGADV, SETPOLYGON, READCS and INIT2's load restore) |
| SETL2DMOC | chain script: the Live2D models (214 base, `$1$` 7, `$2$` 10) | on demand: `setl2dmoc_chain_script_ids` (BTL, INFOEN) |
| AFINIT | races 1..15 and their percent per condition group, affinity levels 0..11 (name, damage percent), item categories 0..27 (name, icon, equipment slot), skill categories 1..14 (name, icon); its layers write nothing | boot |
| ITINIT | items, ids 1..4125 (531: 463 base, 34 `$1$`, 34 `$2$`): name, texts, sort key, rank, category, ranges, element, affinity changes, wearers, outfit mask, conditions given and worn, granted skill, stat row (12 columns), 痛打 bonus, recovery, battle animation, prices | boot |
| SKINIT | skills, ids 1..988 (586: 535 base, 19 `$1$`, 32 `$2$`): name, texts, sort key, rank-one family, category, ranges, holder and union units, weapon categories, area target and shape, element, conditions, stat row, 痛打 bonus, recovery, experience reward, chance, battle animation, area pictures and sound, field movie | boot |
| ILINIT | conditions, ids 1..27 (26, base only), five levels each: level names and texts, race group, ward skill, two flags, icon, turns, stat and 痛打 changes, per-turn recovery; its layers write nothing | boot |
| RTINIT | unit routines, ids 1..999 (190: 174 base, 5 `$1$`, 11 `$2$`; 106 with battle steps), 50 steps each: the move steps (provider RTN_M, chance, parameters, use limit, forbidden flags) and the battle steps (provider RTN_B, chance, skill) | boot |
| BTANINIT2 | battle animations, ids 1..768 (348: 328 base, 7 `$1$`, 13 `$2$`): six parts' effects and times, the length | boot |
| BTANINIT | a battle animation's six parts: for each part's effect (264 cases 1..760; 7 more in `$1$`, 15 in `$2$`) the part's parameters | on demand: `btaninit_chain_script_ids` (BTL) |
| AMINIT2 | world areas, ids 2..14 (13: 11 base, 12 and 13 from `$1$`): the name, name banner, picture, kind (labyrinth, the town) and the map position | boot |
| AMINIT | the world areas' sort keys, destinations (labyrinths) and state | on demand: `aminit_chain_script_ids` (ALLMAP) |
| WDINIT | the world map's ornaments, ids 1..10, 14, 15 (12, base only): picture, size, animation, move, flags that show or hide it | boot |
| SIINIT | the town (area 2): music, background and 12 sites with picture, place, script, shop, the screen's pictures, keeper and voices, a labyrinth, flags | on demand: `siinit_chain_script_ids` (TOWN, SELSTAGE) |
| SHINIT | the general store (shop 1, `shop_in_play`): 89 offers, an item and a price each, gated by the clear count and flags; `$2$` 18 more | on demand: `shinit_chain_script_ids` (MART) |
| SHINIT2 | bit 4 of the item source bits for SHINIT's 89 items, `$2$` for `$2$SHINIT`'s 18 | boot |
| ORINIT | fortunes, ids 1..29 (15, base only): name, texts, effects, order, price | boot |
| ALINIT | recipes (270): the furnace's 1..66 (base) and the workshop's 501..725 (155 base, 24 `$1$`, 25 `$2$`): product, ingredients, flags, a party character and level, open after a clear, cost; bits 3 and 5 of the item source bits | boot |
| IMINIT | equipment growth, by item id 1001..2768 (273: 215 base, 29 `$1$`, 29 `$2$`): the levels, a price and materials a level, twelve values and a replacement a level | boot |
| CLOSE | no table: a bare exit, as are its fragments | on demand: `close_chain_script_ids`, row 0 of a [2][32] block (ALLMAP, on entering the world map) |
| START | no table: a bare exit, as are its fragments | on demand: `start_chain_script_ids`, row 1 (TOWN, on its first entry) |
| STINIT2 | the stage catalog, stages 11..907: 95 in the base, 5 in `$1$`, 6 in `$2$`; the labyrinths' names 2..14 | boot |
| STINIT | the stage in play: 95 stages in the base, 5 in `$1$`, 6 in `$2$` | on demand: `stinit_chain_script_ids` (SETSTAGE) |
| MPINIT | a floor's map: 94 floors in the base, 5 in `$1$`, 6 in `$2$` | on demand: `mpinit_chain_script_ids` (SETFIELD) |
| LAINIT | terrain kinds 1..39: 36 in the base, none in the appends | boot |
| OBINIT | map object kinds 1..83: 45 in the base, 3 in `$2$` (81..83) | boot |
| HAINIT | hall art 1..158, all in the base | boot |
| DIINIT | dig slots 10..1994 (ten a table): 836 in the base, 33 in `$1$`, 29 in `$2$`; and the item source bits | boot |
| CDINIT2 | field cards 1..133: 91, all in the base | boot |
| CDINIT | a card object's card list: 23 lists in the base, 2 in `$1$`; `$2$` empty | on demand: `cdinit_chain_script_ids` (FIELD) |
| MIINIT | missions 55..4535 (five a stage): 326 in the base, 14 in `$1$`, 18 in `$2$` | boot |
| GMINIT | 玄磨ポイント 1..120, all in the base | boot |
| GEINIT | 玄磨パネル 1..355: 120 in the base, 60 in `$1$`, 72 in `$2$`; their cells on the board | boot |
| STAGEREADY | a floor's setup events: 45 floors in the base; the appends empty | on demand: `stageready_chain_script_ids`, row 0 of a [6][32] block (FIELD) |
| STAGECLOSE | a floor's closing flag checks: 21 floors in the base; the appends empty | on demand: `stageclose_chain_script_ids`, row 1 (FIELD) |
| STAGEROUND | empty in every layer | on demand: `stageround_chain_script_ids`, row 2 (FIELD) |
| STAGERAID | a floor's events while `G[0x3b30]` is 9: 28 floors in the base; the appends empty | on demand: `stageraid_chain_script_ids`, row 3 (FIELD) |
| SETSTAGEFLAG | a floor's flag checks: 18 floors in the base, 1 in `$1$`; `$2$` empty | on demand: `setstageflag_chain_script_ids`, row 4 (FIELD) |
| STAGESTART | a floor's tutorials: 4 floors in the base, 1 in `$1$`; `$2$` empty | on demand: `stagestart_chain_script_ids`, row 5 (FIELD) |

## Boot

### Boot order

SYSTEM4 runs these steps on each root run:

1. It stops voices 0 to 2, cancels the fades of three channels (op `0x35b`), sets the menu delay and the skip and
   present modes, releases the 3D effects, turns off lights 0 to 2 and sets up the eight text layouts, their wait
   indicator, bounds and object ranges (`SYSTEM4@0x4`..`0x1a9`).
2. It loads `options_stored` `G[0x5]` from the shared profile (`SYSTEM4@0x1b0`). If the cell is set it runs
   LOADCONFIG (`@0x1ba`); if not, INITCONFIG (`@0x1c0`), then it sets `G[0x5]` to 1 and stores it (`@0x1c3`, `0x1c8`).
   Then it runs CHECKCONFIG (`@0x1cb`; INITCONFIG below).
3. It copies an inline array into `G[0xecfe0]` (`SYSTEM4@0x1ce`), which 127 scripts release as a sound
   (`sfx-release`, `$1$SC0200@0xc68`); maps 16 input actions to their keys, the twelve pad buttons from `G[0xe873]` …
   `G[0xe87e]` and the pad mode from `G[0xe8a9]` (op `0x30c`); and sets the mouse's third button, the system key mask
   and the touch input (`@0x1d3`..`0x284`).
4. It sets the display background, the tiled surfaces' edge, preloads four script slots and sets three pictures as
   textures 0xf to 0x11 (`SYSTEM4@0x289`..`0x2c6`).
5. It runs INIT2 (`SYSTEM4@0x2cd`, below), then sets up the message font (`@0x2d0`..`0x30f`): size 30, the text and
   effect colours `G[0xed05a]`, `G[0xed05b]`, the font `GS[0xbbc]` in bold, op `0x2fe` with `GS[0xbbd]` as the ruby
   font, ruby size 10, line spacing 16, the render mode and offset `G[0xed058]`, `G[0xed059]`, and the glyph paddings.
   It does so only while `G[0x3b29]` is not 2, which it clears just before (`@0x2d0`) and sets to 2 after (`@0x30f`).
6. It reaches op `0xae continue-save-load-stack-restore` (`SYSTEM4@0x314`). On a numbered load, the engine zeroes every
   bank, copies the saved prefix back, and runs each restored frame from its entry up to `0xae` ([the engine
   notes](engine-re.md), "A load zeroes each bank in full"). So steps 1 to 5 run on every boot and on every load: on a
   load INIT2 runs with the saved cells already in place.
7. On the first root run only, it runs LOGO (`SYSTEM4@0x31f`). Then, on every root run, it runs INIT (`@0x322`, below)
   and TITLE (`@0x325`).
8. It loops on `system_mode` `G[0x0]` (`SYSTEM4@0x328`..`0x7e2`): 1 a scene (`@0x375`; "Scenes, extras and
   progression" below), 2 NOVEL (`@0x762`), 3 ALLMAP, the world map (`@0x797`), 4 FIELD, a labyrinth's stage
   (`@0x7ab`), 6 TOWN (`@0x7bf`) and 7 DEAL (`@0x7d3`); any other value shows 不正な実行モード with the mode and exits
   (`@0x7d9`..`0x7e1`). The loop has no mode 5: BTL sets 5 for the fight it runs and 4 again as it ends (`BTL@0x42b`,
   `@0x6e7c`).

### INITCONFIG (the options)

SYSTEM4 loads `options_stored` `G[0x5]` from the shared profile (`SYSTEM4@0x1b0`): when it is set it runs LOADCONFIG
(`@0x1ba`), else INITCONFIG, then sets the cell and stores it (`@0x1c0`..`0x1c8`); either way CHECKCONFIG follows
(`@0x1cb`). INITCONFIG runs INITCONFIG0 to INITCONFIG5 (INITCONFIG4 before INITCONFIG5, `INITCONFIG@0x0`..`0xf`), sets
and stores five pad cells (`@0x12`..`0x37`), copies two four-cell arrays `G[0xe87f]` and `G[0xe885]` and stores them
(`@0x3a`..`0x75`), and ends with INITCONFIG6 (`@0x78`). Each part sets its cells and stores each in the shared profile;
LOADCONFIG loads the same cells, the five fonts, the three 1000-cell voice arrays, the 12 pad buttons and the two
four-cell arrays (`LOADCONFIG@0x0`..`0x10e`). CHECKCONFIG replaces a font the system lacks (`find-font-family-index`),
ＭＳ 明朝 for the message and description fonts and ＭＳ ゴシック for the other three, and stores it
(`CHECKCONFIG@0x0`..`0x84`); it then sets the text colours and the edge from the options (`@0x94`..`0x10e`) and
`font_setup_state` 0 (`@0x8a`). INITCONFIGALL runs the six parts and the four INITREG scripts (INITREGWIN, INITREGMES,
INITREGSOUND, INITREGINPUT), without INITCONFIG's pad cells and INITCONFIG6 (`INITCONFIGALL@0x0`..`0x1b`).

The options screen, CONFIG1, lists the items OPINIT1 describes ("Scenes, extras and progression" below). It reads an
item's cell by its page and item (`CONFIG1@0x1a99`..`0x1f74`) and writes and stores it (from `@0x2505` on); the item's
name says what the cell does. CONFIG1's reset button resets the tab in view, `config_open_tab` `G[0x1117c4]` (the
tab − 1): 0 INITCONFIG0 and INITREGWIN, 1 INITCONFIG1, 2 INITCONFIG2 and INITREGMES, 3 INITCONFIG3 and INITREGSOUND, 5
INITCONFIG5 and INITREGINPUT, each followed by CHECKCONFIG (`CONFIG1@0xe91`..`0xf08`); its full reset runs INITCONFIGALL
and CHECKCONFIG (`@0xfa3`..`0xfa6`). CONFIG2 resets with INITCONFIG4 or INITCONFIGALL
(`CONFIG2@0xd5c`, `@0xdfa`). The boot runs no INITREG script. Every cell below lies below the saved prefix, so a save
keeps them too; CALLBACK_LOAD loads at least `message_window_colour` back from the shared profile after a load
(`CALLBACK_LOAD@0x122`).

| cell | default | option item (OPINIT1 page, item) | holds |
|---|---|---|---|
| `G[0xe891]` `autosave_off` | 0 | 1, 2 オートセーブの実行 (ON while 0) | ALLMAP autosaves only while it is 0 (`ALLMAP@0x5fa`) (INITCONFIG0). |
| `G[0xe899]` `save_comment_kept` | 0 | 1, 3 上書きセーブ時のコメント削除 (ON while 0) | SAVE tests it for 1 when a slot is overwritten (`SAVE@0xfe2`) (INITCONFIG0). |
| `G[0xe890]` `screen_switch_initial_select` | 0 | 1, 4 画面切替時の初期選択 (ON while set) | Whether a screen puts the cursor on its first choice; 52 reads in 34 scripts (`ATELIER@0x75`, `FELLOWDECK@0x51c`) (INITCONFIG0). |
| `G[0xe88f]` `cursor_follow_bits` | 7 | 1, 5 to 7 マウスカーソル自動追尾 【選択肢】, 【訪問先選択】, 【行動ユニット切替】 (bits 0 to 2, ON while set) | ALLMAP and TOWN test bit 1 before they move the cursor to the chosen site (`ALLMAP@0x4b2`, `TOWN@0x1242`), FIELD bit 2 (`FIELD@0x1d43`) (INITCONFIG0). |
| `G[0xe893]` `live2d_off` | 0 | 1, 8 Ｌｉｖｅ２Ｄ (ON while 0) | BTL and INFOEN test it for 0 (`BTL@0x20df`, `INFOEN@0x2308`) (INITCONFIG0). |
| `G[0xe894]` `effect_movie_off` | 0 | 1, 9 エフェクトムービー (ON while 0) | TITLE tests it (`TITLE@0xb0d`) (INITCONFIG0). |
| `G[0x4c0a]` `h_scene_off` | 0 | 1, 10 Ｈシーンの実行 (ON while 0) | 47 scene scripts test it for 1 (`$1$SP0203@0xa56`); the item's help line is ＯＦＦでシーン回想登録のみ行う (INITCONFIG0). |
| `G[0xf07c]` `labyrinth_switches_off` | 0 | 2, 1 to 6 拠点制圧時の待機・帰還表示, ターン自動送り, 行動キャラ選択自動送り, 視点切り替えスクロール, 長考ナビゲーション, 占有勢力色表示 (ON while bit item − 1 is clear, `CONFIG1@0x1b77`) | FIELD and DRAWMAP test bit 5 (`FIELD@0x1d59`, `DRAWMAP@0xa`); 19 reads in the two (INITCONFIG1). |
| `G[0xe89b]` `hp_gauge_ticks_off` | 0 | 2, 7 戦闘ＨＰゲージの目盛り表示 (ON while bit 0 is clear) | `BTL@0x3572` (INITCONFIG1). |
| `G[0xe89a]` `animations_off_bits` | 0 | 3, 1 システムエフェクト (bit 16); 3, 2 to 6 戦闘アニメ, 迷宮マップアニメ, 選択拠点アニメ, 全体マップアニメ, メニューパレットアニメ (bits 0 to 4); ON while the bit is clear (`CONFIG1@0x1bbc`..`0x1be9`) | 36 reads in 18 scripts: FIELD tests bit 1 and bit 16 (`FIELD@0x39cd`, `@0xe80e`); SELACT clears bit 0 (`SELACT@0x6f3`) (INITCONFIG1). |
| `G[0xe88d]` `confirm_save_load` | 3 | 4, 1 and 2 確認メッセージ表示 【データセーブ】, 【データロード】 (bits 0, 1, ON while set) | `SAVE@0xe08` (INITCONFIG0). |
| `G[0xe88e]` `confirm_commands` | 31 | 4, 3 to 6 【タイトルへ戻る】, 【ゲームを終了】, 【その他】, 【出撃セット】 (bits 0, 1, 2 and 4, ON while set; `CONFIG1@0x1c3f`..`0x1c87`) | MENU tests bit 0 (`MENU@0x8c3`), CONFIG2 bit 2 (`CONFIG2@0xce0`), FELLOWDECK bit 4 (`FELLOWDECK@0xfce`); no item sets bit 3 (INITCONFIG0). |
| `G[0xe8a6]` `speaker_full_name_option` | 0 | 6, 2 フルネーム表記 (bit 0) | 125 scene scripts test bit 0 (`$1$SC0200@0xb7b7`) (INITCONFIG2). |
| `G[0xe8a2]` `text_edge_on` | 1 | 6, 5 ＡＤＶ文字効果／縁表示 | Set: render mode 3, offset 1; clear: mode 1, offset 0 (`CHECKCONFIG@0xf5`..`0x10e`); 168 scene scripts read it (INITCONFIG2). |
| `G[0xe8a1]` `speaker_colour_bits` | 2 | 6, 6 and 7 キャラクター別縁色変更, キャラクター別文字色変更 (bits 0, 1) | Bit 0 puts the speaker's `voice_name_colors[G[0x1398fe]]` into the effect colour `G[0xed05b]`, bit 1 into the text colour `G[0xed05a]` (`CHECKCONFIG@0x9e`..`0xf0`) (INITCONFIG2). |
| `GS[0xbbe]` `parameter_font_name` | 游ゴシック | 8, 1 パラメータ (`CONFIG1@0x2a06`) | CONFIG1's own font (`CONFIG1@0x33c9`) (INITCONFIG0). |
| `GS[0xbc0]` `description_font_name` | メイリオ | 8, 2 説明文 (`CONFIG1@0x2a1c`) | `CONFIG1@0x3b01` (INITCONFIG0). |
| `GS[0xbbd]` `ruby_font_name` | ＭＳ ゴシック | 8, 3 ＡＤＶルビ (`CONFIG1@0x2a32`) | Op `0x2fe`'s font in the scene pass (`SYSTEM4@0x53c`) (INITCONFIG0). |
| `GS[0xbbc]` `message_font_name` | メイリオ | 8, 4 ＡＤＶメッセージ (`CONFIG1@0x2a48`) | The message font of the scene pass (`SYSTEM4@0x536`) (INITCONFIG0). |
| `G[0xe8a3]` `message_window_alpha` | 180 | 9, 1 透明度 【通常】 | `CONFIG1@0x27b5`, `@0x2919`; 181 reads in 176 scripts (INITCONFIG2). |
| `G[0xe8a4]` `message_window_alpha_cg` | 180 | 9, 2 透明度 【ＣＧ表示時】 | `CONFIG1@0x27cb`, `@0x2932`; scenes copy it into `G[0xed05c]` (`$1$SC0200@0xb700`) (INITCONFIG2). |
| `G[0xe89e]` `message_window_colour` | 0x808080 | 9, 3 to 5 色変更 Ｒ, Ｇ, Ｂ | `0xRRGGBB`, split and joined by CONFIG1 (`CONFIG1@0x27e1`..`0x2829`, `@0x2952`..`0x29ab`); 702 reads in 176 scripts (INITCONFIG2). |
| `G[0xe8a5]` `novel_background_alpha` | 128 | 9, 6 透明度 【ノベルモード時】 | `CONFIG1@0x2846`, `@0x29bf` (INITCONFIG2). |
| `G[0xe89f]` `message_window_off_bits` | 0 | 9, 7 and 8 ウィンドウ枠表示, ウィンドウ影表示 (bits 0, 1, ON while clear, `CONFIG1@0x1d86`) | 1219 reads in 174 scripts (`HISTORY@0x1b02`) (INITCONFIG2). |
| `G[0xe8a0]` `voice_continues_past_page` | 1 | 11, 1 文章切替時の音声継続 | `CONFIG1@0x1e04`; 532 reads in 172 scripts (`TUMES@0x231`) (INITCONFIG3). |
| `G[0xe898]` `male_voice_off` | 0 | 11, 2, which OPINIT1 does not list (ON while 0) | CONFIG1 reads and writes it as 1 − the cell (`CONFIG1@0x1e1a`, `@0x2505`). A scene mutes the line (`G[0x1398fd]`) while bit 0 is set and the speaker's sex cell `G[0x1398ff]` is 1 (`SC0140@0x2223`..`0x2246`); 14,508 reads in 127 scripts (INITCONFIG3). |
| `G[0xecfbf]` `shop_voice_off` | 0 | 11, 3 店員ボイス (ON while 0) | `CONFIG1@0x1e32`, `@0x2520`; ATELIER, AUGURATE and SHOP play the keeper's voice only while it is 0 (`SHOP@0x12d`) (INITCONFIG3). |
| `G[0xe89d]` `background_sound_off` | 0 | 12, 1 効果音 (ON while 0) | 108 reads in 48 scripts (`SP0043@0xe6d`) (INITCONFIG3). |
| `G[0xe89c]` `background_voice_off` | 0 | 12, 2 音声 (ON while 0) | 7328 reads in 146 scripts (`SC0000@0x14ad`); INIT2 restores the background voice only while it is 0 (`INIT2@0x922`) (INITCONFIG3). |
| `G[0xe8a9]` `pad_mode_bits` | 3 | 13, 3 ＸＩｎｐｕｔ使用 (bit 0, ON while set), 13, 4 ＤｉｒｅｃｔＩｎｐｕｔ使用 (bit 1, ON while clear), 13, 5 マルチ入力対応 (bit 4, ON while set) (`CONFIG1@0x1ecc`..`0x1f0f`) | SYSTEM4 passes it to op `0x30c` (`SYSTEM4@0x276`) (INITCONFIG5). |
| `G[0xe8a7]` `drag_to_move` | 0 | 13, 6 ドラッグ＆ドロップでキャラ移動 (bit 0, ON while set) | `FIELD@0x347c` (INITCONFIG5). |
| `G[0xe896]` `field_keys_off` | 4 | 13, 7 to 10 Ｃｔｒｌでキャラ移動アニメスキップ, Ｓｈｉｆｔで行動前に戻る, Ｓｐａｃｅで占有勢力色表示切り替え, Ｔａｂでターン送り (bits 0 to 3, ON while clear; `CONFIG1@0x1f49`, `@0x26ae`..`0x26de`) | FIELD tests bit 2 (`FIELD@0x1d01`), DRAWCHP bit 3 (`DRAWCHP@0xc90`), SELACT bit 1 (`SELACT@0x593`); the default leaves the Space key off (INITCONFIG5). |
| `G[0xe8aa]` `pad_button_layout` | 1 | none on CONFIG1 | INITCONFIG6 copies the layout's inline list, 0 to 2, into `pad_button_map` (`INITCONFIG6@0x0`..`0x3a`); CONFIGJOY steps it modulo 3 (`CONFIGJOY@0xe7d`); 127 reads in 37 scripts (INITCONFIG). |
| `G[0xe873]` … +11 `pad_button_map` | layout 1's list | none on CONFIG1 | Twelve buttons, which SYSTEM4 maps with op `0x107` (`SYSTEM4@0x23a`) and CONFIGJOY reads (`CONFIGJOY@0xc85`) (INITCONFIG6). |
| `G[0x3741]` … +999 `voice_mute_switches` | 0 | none on CONFIG1 | 1000 cells, cleared and stored (`INITCONFIG4@0x0`..`0x29`); the scenes read the speaker's cell `[G[0x1398fe]]` (`SC0140@0x12da`), 14,764 reads in 147 scripts. |
| `G[0xe8ab]` … +999 `voice_volumes` | CVINIT's | 31, 4 ボイス音量 | One volume per voice setting: CVINIT's `G[0x139515 + i]`, or −1 where that is 0, each stored (`INITCONFIG4@0x2c`..`0x65`); the scenes read the speaker's (`SC0140@0x12f5`); CONFIGCV changes them. |
| `G[0xec93]` … +999 `voice_name_colors` | CVINIT's | 31, 1 to 3 色変更 Ｒ, Ｇ, Ｂ | One colour per voice setting: CVINIT's `G[0x13912d + i]`, or −1 where that is 0, each stored (`INITCONFIG4@0x68`..`0xa1`); CHECKCONFIG and CONFIGCV read the speaker's (`CHECKCONFIG@0xac`, `CONFIGCV@0x620`). |
| `G[0x3b29]` `font_setup_state` | 0 | none | INITCONFIG2 sets 0 without storing it (`INITCONFIG2@0x40`), CHECKCONFIG 0 (`CHECKCONFIG@0x8a`); the scene pass sets the message font and 2, and skips that at 2 (`SYSTEM4@0x528`..`0x559`); CONFIG1 sets 14 after its own font (`CONFIG1@0x34c5`..`0x34e4`); 571 reads in 185 scripts. |

The other CONFIG1 items are the engine's own settings: ウィンドウ表示 (`get-windowed`, `request-screen-mode`,
`CONFIG1@0x1f74`, `@0x1f85`), page 6 items 3 and 4 (op `0x2cc`, `@0x1cc5`, `@0x1ce0`), page 7 item 1
(`get-auto-message-option`, `@0x1d4f`), page 10 items 2 to 4 (`get-audio-route-enabled` 1 to 3, `@0x1de0`), page 13
items 1 and 2 (op `0x306`, `@0x1e96`, `@0x1eb1`), and the sliders of pages 6, 7 and 10. Page 31's items belong to
CONFIGCV, which reads their names (`CONFIGCV@0xf37`). New-game option 31 sets `screen_switch_initial_select`,
`cursor_follow_bits` and `G[0xe8a8]` for the mouse (0, 7, 0) or the pad (1, 0, 1) and stores them
(`GAMESTART@0x6ee`..`0x715`).

Cells the options write that are not decoded: `G[0xfb3]` (INITCONFIG1 sets and stores 0, LOADCONFIG loads it, no item;
146 reads in 22 scripts test it for 0, `STAGERAID@0x5e8`, `SC0740@0xfd2`); `G[0xe88c]` (INITCONFIG sets 3, stored and
loaded, no reader); `G[0xecfc1]` and `G[0xe8a8]` (INITCONFIG sets 0 and 0, CONFIGJOY 0 and 1, `CONFIGJOY@0xd41`,
`@0xd73`; ALCHEMY and FURNACE test both, `ALCHEMY@0x1471`); `G[0xe88b]` 50 and the four-cell `G[0xe87f]` and
`G[0xe885]` (CONFIRMSTICK, CONFIRMSTICK2 and ALLMAP read them as the stick's settings, `ALLMAP@0xa15`..`0xaae`);
`GS[0xbbf]` ＭＳ ゴシック (a fifth font with no item: CONFIG1 sets it for its help text, `CONFIG1@0x34d3`).

Against amayui: the same scheme and the same parts; labyrinth adds INITCONFIG6 and the pad cells, page 1's cursor,
movie and H-scene items, page 3's map animations and page 13's pad items, and has no INITCHARM.

### INIT and INITGAME (the new game's cells)

INIT runs at every root run, before TITLE (`INIT@0x0`..`0x50`). Its cells lie below the saved prefix, so a save keeps
them; GAMESTART and the screens that own them change them afterwards.

| cell | value | read by |
|---|---|---|
| `G[0xe872]` | 1 | `new_game_difficulty`, which GAMESTART sets to 1 + the choice (`GAMESTART@0x5fe`, `@0xace`); SELSTAGE tests that bit of a stage's mask (`SELSTAGE@0xdfe`), and BTRTN, MVRTN, SETEN, SETOBJ and CALCREVISE read it ("Scenes, extras and progression" below). |
| `G[0xf091]` | 4 | FIELD steps it up to 6 (`FIELD@0x2460`..`0x246f`) and indexes a local list with it (`FIELD@0x684`). Not decoded further. |
| `G[0x50f45]` | 3 | 23 reads in FIELD and DRAWMINIMAP. Not decoded. |
| `GS[0xbb8]`, `GS[0xbb9]` | 第○章 and a debug line | The chapter's title and subtitle, which 169 scene scripts set; INIT's are placeholders. |
| `GS[0xbc8]` … `GS[0xbd0]` | 女神と使徒, then 初期配置なし eight times | The names of the nine decks FELLOWDECK lists, `GS[0xbc7 + deck]` (`FELLOWDECK@0x111f`). |
| `G[0x5aaa6]` | 1 | The deck in use, which FELLOWDECK, ORGANIZE and FIELD read; a deck's 24 slots are `G[0x5aaa7 + 24 × deck + slot]` (`FELLOWDECK@0xd18`). |
| `G[0x5aabf]`, `G[0x5aac1]` | 1, 2 | Deck 1's slots 0 and 2: units 1 and 2. |

TITLE and GAMESTART run INITGAME (`TITLE@0x9ff`, `GAMESTART@0x1a01`). For units 1 and 2 in turn it puts the unit in
`join_unit_ids` `G[0x4afea3]` with `join_count` 1 and `join_modes` 0 and runs UNITECH, which adds the listed units to
the party (`INITGAME@0x22`..`0x65`; "People" below); in a scene (`system_mode` 1) it runs SHOWPOP before each, with
`G[0x13ac94]` 0, `G[0x13ac95]` the unit and `G[0x13ac96]` 2. Last it runs COUNTGEM (`INITGAME@0x68`).

### INIT2

| offset | write | what it is |
|---|---|---|
| `INIT2@0x0`..`0x37` | `scene_graphic_element_numbers` `G[0xed000]` … `G[0xed00b]` = 101000, 101020, 101100 … 101260, 103000 | The graphic element numbers of a scene's layers, as amayui's: 20,000 reads in 169 scripts (`$1$SC0200@0xa1cb`); INIT2's load restore below reads them too. |
| `INIT2@0x3c`..`0x73` | `GF[0x11]` … `GF[0x1c]` = 0 or 1.0 | Three of the float arrays of four the scenes' screen polygon takes, `GF[0x11]`, `GF[0x15]` and `GF[0x19]`, beside `GF[0x9]` and `GF[0xd]` (`$1$SC0200@0xb58`). A save keeps no float but the first. |
| `INIT2@0x78`, `0x7d` | `quad_alphas` `G[0xeff65]` … +3 = 255, `quad_colours` `G[0xeff69]` … +3 = `0xffffff` | The same polygon's alphas and colours: 1007 reads each in 220 scripts. |
| `INIT2@0x82`..`0xaa` | `rarity_labels` `GS[0x20f21]` … = Ｃ, ＵＣ, Ｒ, ＳＲ, ＵＲ; `sex_labels` `GS[0x20f28]` … = ？, 男, 女, 無 | No script reads the rarities by these cells. INFOEN and DRAWSTATUS draw a sex as `GS[0x20f28 + sex]`. |
| `INIT2@0xaf`..`0xd2` | `element_names` `GS[0x20ebd]` … = 無属, 物理, 地脈, 冷却, 火炎, 電撃, 神聖, 暗黒 | The elements ("Items, skills and the battle" below). |
| `INIT2@0xd7`..`0xeb` | `G[0x4a80cf]` … +4 = SO038E, SO038D, SO038C, SO038B, SO038A | Pictures INFOSK reads as `G[0x4a80ce + n]`, n from `G[0x48eca3 + skill]` (`INFOSK@0x14e7`..`0x150a`). Not decoded further. |
| `INIT2@0xf0`, `0xf5` | `G[0x3b1a5a]` … = 0, 0, −1, 0, 1; `G[0x3b1a5f]` … = 0, 1, 0, −1, 0 | A step's x and y by direction 0 to 4: ATSEEK, BOMBSEEK, DRAWMAP, FIELD, MVSEEK, SETROOM and SETROUTE index them by a direction (`ATSEEK@0xb4`, `@0xce`). |
| `INIT2@0xfa` | `G[0x3b1a64]` … = 1, 0, 0 | BTL, CALCSCOPE, FIELD and USEITEM (`BTL@0x6d9`). Not decoded. |
| `INIT2@0xff`..`0x109` | `G[0x3b1a67]` `[2][12]` = 100 × 9, 999, 100, 100, then 200 × 9, 999, 200, 200; `G[0x3b1a7f]` … +11 = −99, −99, 0 × 6, 1, 1, 0, 0 | Two rows of twelve bounds and a row of twelve minimums by stat, the stat row's twelve columns: ADDEXP, CALCCC, DRAWSTATUS, SETEN, UNITECH and USEITEM read row 0 (`ADDEXP@0x9cc`), CALCREVISE row 1 and the minimums (`CALCREVISE@0xc4f`..`0xca2`). Not decoded further. |
| `INIT2@0x10e` | `G[0x3b1ef4]` … +4 = `0x5a5a5a`, `0x0068ff`, `0xaa0000`, `0x24aa00`, `0xaa9100` | Five colours BTL draws by an index (`BTL@0x23cc`, `@0x55a5`). |
| `INIT2@0x113`, `0x118` | `item_category_tabs` `G[0x64ac21]` + 1 … + 27 = 0, 2, 2, 1, 1, 8, 7, 5, 5, 5, 6, 6, 4, 4, 3 × 12, 5 | The item book's tab of each item category 1 to 27 (`INFOIT@0x17b5`; ALCHEMY, IMPROVE, MART and FELLOWPREPARE read it too). Two copies, of 14 and 13 values. |
| `INIT2@0x11d`..`0x131` | `G[0x636768]` `[5][8]` = 401 … 408, 411 … 418, 421 … 428, 431 … 438, 301 … 308 | FURNACE reads the first row by an index (`FURNACE@0x19d`, `@0x26b3`); the other rows have no reader at their own cells. Not decoded. |
| `INIT2@0x136`..`0x14f` | `title_voice_speakers` `G[0x138162]` + 1 … + 3 = 2, 13, 14; `title_voices` `G[0x138176]` + 1 … + 3 = FIA1928.XWM, KUN1723.XWM, ANB1837.XWM | TITLE picks one of the three into `G[0x138161]` and plays its voice (`TITLE@0xc7`..`0x273`). |
| `INIT2@0x154`..`0x1c9` | the 40 base tables | SCINIT, AMINIT2, WDINIT, SHINIT2, ALINIT, IMINIT, ORINIT, AFINIT, CNINIT, EBINIT, ITINIT, SKINIT, ILINIT, COINIT, DUINIT, LAINIT, OBINIT, RTINIT, STINIT2, HAINIT, DIINIT, CDINIT2, MIINIT, GMINIT, GEINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, SNINIT, EUINIT, FAINIT, VIINIT, CIINIT, BIINIT, TUINIT, BTANINIT2 |
| `INIT2@0x1cc`..`0x235` | slot 0 of the 22 hook chains | "Hook chains" below. |
| `INIT2@0x23a`..`0x27b` | `cg_tab_sheets` `G[0x1100bf]` … +6 = SO041A … SO041G; `replay_page_sheets` `G[0x110bdc]` … +4 = SO042A … SO042E and + 30 = SO042Z; `music_page_sheet` `G[0x110f27]` = SO043A | The CG gallery's tab pictures, read by tab (`CGMODE@0xbd2`, `@0x145b`), the replay room's page pictures (`HMODE@0xa74`, `@0x191b`) and the music room's (`MMODE@0xaea`); the appends add index 20 and 21 of the first and 10 and 11 of the second (below). |
| `INIT2@0x280` | op `0x143` | The appends' AUTORUNs, `$1$` then `$2$` (below). |
| `INIT2@0x281`..`0x32c` | for ids 0 to 999: `G[0xec93 + id]` and `G[0xe8ab + id]` | Where the shared profile left a voice setting's value negative and CVINIT's `G[0x13912d + id]` or `G[0x139515 + id]` is positive, INIT2 copies the latter and stores it ("People" below). |
| `INIT2@0x32f`..`0x33d` | in a scene (`system_mode` 1): SETWEATHER | |
| `INIT2@0x340`..`0x41f` | in a scene or NOVEL (modes 1 and 2): the picture slots, the event picture and the polygons | For each of the 20 picture slots `G[0xe858 + slot]` that holds a picture whose element `G[0xed000 + slot]` exists, slots 2 to 10 walk the CSINIT chain to find the picture again and draw it (`INIT2@0x78f`..`0x84c`); while the event picture `G[0xc145]` is set and element 101020 exists, INIT2 clears `G[0xfed2b]` `[32]`, `G[0xfed4b]`, `G[0xfedeb]`, `G[0xfee8b]` `[160]` and `G[0xfef2b]` `[32]`, walks the EVINIT chain and draws the picture's five layers (`INIT2@0x84e`..`0x91d`); then SETPOLYGON for each set `G[0x3bfc + i]`, i 0 to 10 ("Scenes, extras and progression" and "People" below). |
| `INIT2@0x422`..`0x429` | while `G[0x4c06]` is set: the local routine at `INIT2@0x91f` | It stops voice channel 2 and, with the voice option on, schedules the voice `G[0x4c06]` again at the volume of its speaker's setting (`INIT2@0x91f`..`0xa1a`). |
| `INIT2@0x42c`..`0x43f` | while `field_active` `G[0xf082]` is set: SETSTAGE, SETMAPTEX, SETHALLTEX, SETOBJ, RESETMAPAN | On a load inside a stage INIT2 rebuilds the stage from the saved state ("Stages" below). On a cold boot the cell is 0. |
| `INIT2@0x442` | COUNTGEM | Every boot and load ("Stages" below). |
| `INIT2@0x445`..`0x783` | while `load_restore_pending` `G[0xecfc5]` is set: the BGM | The current track into `bgm_track_in_play` `G[0x11156a]`; a track with its top byte set (an append's) reads SNINIT's row (track & `0xffffff`) + 60 through `G[0xeff43]`, others the track's row; ops `0x35c` and `0x35d` take columns 0 and 1, then 2 and 3, of `bgm_track_positions` `G[0x11156b]`, and the track restarts. `G[0x3b46]` and `G[0x3b45]` restore the voice ducking and the fade, and `G[0x4c12]` and `G[0x4c11]` (with `G[0x4c10]`) put back a channel effect, op `0x35a` (an echo) or `0x358` (a reverb), each parameter −1, on the channels of kind 2 or on `G[0x4c10]`'s ([the engine notes](engine-re.md), "Channel effects"). |
| `INIT2@0x788` | `boot_done` `G[0xecfc4]` = 1 | No script reads it. |

`load_restore_pending` is set by CALLBACK_LOAD as it ends (`CALLBACK_LOAD@0x284`) and cleared by no script; it lies
one cell above `boot_done`, both above the saved prefix.

### The appends' drivers

Op `0x143` runs the AUTORUN of each mounted append, in selector order. The install has two, so it runs `$1$AUTORUN`
and `$2$AUTORUN`. Each:

1. Calls its 40 fragments in INIT2's order (`@0x0`..`0x75`), with no test before any of them.
2. Puts its own scripts in its slot of the 22 hook chains (`@0x78`..`0xe1`), and its tab and page pictures in the CG
   gallery's and replay room's lists: `$1$SO041A` at `cg_tab_sheets` index 20 and `$1$SO042A` at `replay_page_sheets`
   index 10 (`$1$AUTORUN@0xe6`, `@0xeb`), `$2$SO041A` at 21 and `$2$SO042A` at 11 (`$2$AUTORUN@0xe6`, `@0xeb`).
3. Sets its bit of `installed_appends_mask` `G[0x64ac47]` (`bit-set (global-int 0x64ac47) 0x1`, `$1$AUTORUN@0xf0`;
   `0x2`, `$2$AUTORUN@0xf0`). 344 reads: the scenes, TITLE, SAVE, ALLMAP and GAMESTART, which compares it with the mask
   GAMECLEAR stores in the shared profile (`GAMESTART@0x6`..`0x69`, `GAMECLEAR@0xbfa`). The cell lies above the prefix,
   so the drivers set it again on every boot and load.

These fragments write nothing, each a bare `exit`:

- `$1$` (16): WDINIT, SHINIT2, ORINIT, AFINIT, ILINIT, LAINIT, OBINIT, HAINIT, CDINIT2, GMINIT, OPINIT1, OPINIT2,
  GSINIT, MUINIT, SNINIT, BIINIT.
- `$2$` (18): AMINIT2, WDINIT, ORINIT, AFINIT, ILINIT, LAINIT, HAINIT, CDINIT2, GMINIT, OPINIT1, OPINIT2, GSINIT,
  MUINIT, SNINIT, VIINIT, CIINIT, BIINIT, TUINIT.

So 34 of the 80 boot fragments write nothing, and 46 write cells; none writes below the saved prefix (each table's
section says what its layers add).

### Hook chains

INIT2 and the appends fill arrays of 32 slots, one slot per layer: slot 0 is the base game's entry and slot n append
n's. A walker loops an index from 0 to 31 and runs every nonzero slot (`call-script (local-ptr …)`), so the order is
**base, `$1$`, `$2$`** (`SETADVFLAG@0x1d`..`0x2b` is the plain form). The fragments' names are the call-script names of
the ids the drivers write (`$1$SCJUMP` is `0x1000133`, and so on in the drivers' order). Every driver fills all 22
chains; a fragment that is a bare `exit` is an empty stub. The chains lie back to back, 0x20 apart, from `G[0x64ac49]`
to `G[0x64af08]`; two groups of them are walked as the rows of one block, `[2][32]` from `G[0x64ade9]` and `[6][32]`
from `G[0x64ae29]`, by a row the walker names. INIT2 fills them in this order (`INIT2@0x1cc`..`0x235`), the drivers in
the same (`@0x78`..`0xe1`).

| chain | slot 0 (`INIT2`) | walked by |
|---|---|---|
| `scjump_chain_script_ids` `G[0x64ac49]` | SCJUMP (`@0x1cc`) | ALLMAP (`@0xee`, `@0x2dd`, `@0x389`), DEAL (`@0x19e`), FIELD (`@0x346`, `@0x7a81`, `@0xe1d3`, `@0x11c77`), SELSTAGE (`@0xc74`, `@0xd67`) and TOWN (`@0x1dc`, `@0xedc`), with `G[0xed05e]` as the index |
| `tumes_chain_script_ids` `G[0x64ac69]` | TUMES (`@0x1d1`) | `TUTORIAL@0x53f` |
| `evinit_chain_script_ids` `G[0x64ac89]` | EVINIT (`@0x1d6`) | CGVIEWER (`@0x232c`), SETMEMOIR (`@0x425`), SETPOLYGON (`@0x507`), 96 scene scripts, and INIT2's load restore (`@0x884`) |
| `csinit_chain_script_ids` `G[0x64aca9]` | CSINIT (`@0x1db`) | READCS, SETPOLYGON, DEBUGADV, 123 scene scripts, and INIT2's load restore (`@0x7db`) |
| `ccinit_chain_script_ids` `G[0x64acc9]` | CCINIT (`@0x1e0`) | `CALCCC@0x36` |
| `mpinit_chain_script_ids` `G[0x64ace9]` | MPINIT (`@0x1ef`) | `SETFIELD@0x33` |
| `stinit_chain_script_ids` `G[0x64ad09]` | STINIT (`@0x1f4`) | `SETSTAGE@0x16a` |
| `cdinit_chain_script_ids` `G[0x64ad29]` | CDINIT (`@0x1f9`) | `FIELD@0xabad` |
| `aminit_chain_script_ids` `G[0x64ad49]` | AMINIT (`@0x1e5`) | `ALLMAP@0x169` |
| `siinit_chain_script_ids` `G[0x64ad69]` | SIINIT (`@0x1ea`) | `TOWN@0x28a`, `SELSTAGE@0xce6` |
| `shinit_chain_script_ids` `G[0x64ad89]` | SHINIT (`@0x1fe`) | `MART@0xa95` |
| `btaninit_chain_script_ids` `G[0x64ada9]` | BTANINIT (`@0x203`) | `BTL@0x497b`, `@0x4a51` |
| `setl2dmoc_chain_script_ids` `G[0x64adc9]` | SETL2DMOC (`@0x208`) | `BTL@0x2130`, `INFOEN@0x2c8f` |
| `close_chain_script_ids` `G[0x64ade9]` | CLOSE (`@0x212`) | row 0 of the `[2][32]` block: `ALLMAP@0x62` |
| `start_chain_script_ids` `G[0x64ae09]` | START (`@0x217`) | row 1: `TOWN@0x154` |
| `stageready_chain_script_ids` `G[0x64ae29]` | STAGEREADY (`@0x21c`) | row 0 of the `[6][32]` block: FIELD's walk at `FIELD@0x3d6c`, the row set first (`FIELD@0xceb`) |
| `stageclose_chain_script_ids` `G[0x64ae49]` | STAGECLOSE (`@0x221`) | row 1: the same walk (`FIELD@0x11a81`) |
| `stageround_chain_script_ids` `G[0x64ae69]` | STAGEROUND (`@0x226`) | row 2: the same walk (`FIELD@0xc83b`) |
| `stageraid_chain_script_ids` `G[0x64ae89]` | STAGERAID (`@0x22b`) | row 3: the same walk (`FIELD@0xe17e`) |
| `setstageflag_chain_script_ids` `G[0x64aea9]` | SETSTAGEFLAG (`@0x230`) | row 4: `FIELD@0xe230` |
| `stagestart_chain_script_ids` `G[0x64aec9]` | STAGESTART (`@0x235`) | row 5: the same walk as row 0 (`FIELD@0xc884`) |
| `ready_chain_script_ids` `G[0x64aee9]` | READY (`@0x20d`) | `SETADVFLAG@0x1d` |

Of the 44 fragments in slots 1 and 2, 23 are bare `exit`s: both layers of CLOSE, START, READY, SIINIT, STAGEREADY,
STAGECLOSE, STAGEROUND and STAGERAID; `$1$SHINIT`; and `$2$` of AMINIT, CDINIT, CSINIT, SETSTAGEFLAG, STAGESTART and
TUMES. The chains' scripts are described with the tables they serve.

## Scenes, extras and progression

SYSTEM4 is the mode loop. A scene runs as a script from SCINIT; the SCJUMP chain chooses it; EVINIT composes a scene's
CG on demand; TUMES is the tutorial chain. The extras room (ROOM) holds the CG gallery (CGINIT), the replays (SPINIT),
the music room (MUINIT); the book (INFO) holds the glossary (VIINIT), the profiles (CIINIT) and the information topics
(BIINIT); INFOFA lists the objectives (FAINIT) and the new-game settings (GSINIT); CONFIG1 shows the options (OPINIT1,
OPINIT2). EUINIT, CGINIT, SPINIT, MUINIT, SNINIT, OPINIT1, OPINIT2, GSINIT, VIINIT, CIINIT, BIINIT, FAINIT and TUINIT
are boot tables. Every table here is amayui's in kind; where its layout differs, the section says so.

### The mode loop and the scene pass

After the boot (under "Boot"), SYSTEM4 loops on `system_mode` `G[0x0]` (`SYSTEM4@0x328`..`0x7e2`):

1. If `scene_queue_count` `G[0x7323]` is set and `scene_queue_index` `G[0x7324]` is below it, mode 1 with
   `current_scene_id` `G[0x3b2f]` = `scene_queue[index]` `G[0x4c13]`; at the end of the queue both are cleared and the
   mode becomes `system_next_mode` `G[0x1]` when that is above 0 (`@0x32f`..`0x370`). No script fills the queue: every
   writer of its count sets 0 (`GAMESTART@0x1a24`, `SETADVFLAG@0x3d`, `SN0000@0x49a3`, `STAGERAID@0x719`), and no script
   but SYSTEM4 reads `scene_queue`.
2. Mode 1, the scene pass (`@0x375`..`0x751`): unless `scene_run_mode` `G[0x64af09]` is set, `current_scene_script_id`
   `G[0xfac]` = `scene_script_ids[current_scene_id]` (`@0x383`..`0x398`); 0 becomes script 0x8a (`@0x39d`..`0x3ab`).
   Unless `G[0x3b83]` is set, it sets up the screen (`@0x3b1`..`0x50d`): with `scene_over_screen` `G[0x4c08]` it erases
   only elements 0x18a88 to 0x30d40 and, in a run mode, draws the run's picture `G[0x64af0d]` or a grey screen
   (`@0x3dd`..`0x427`); without it, it clears everything and lays a black polygon (`@0x43b`..`0x4a2`); then it clears
   `cg_event_id`, `cg_variation` and the scene's message cells (`@0x4ab`..`0x4ff`). It sets the message font unless
   `font_setup_state` is 2 (`@0x528`..`0x559`), calls the script (`@0x56d`), releases the scene's sounds and voices
   (`@0x580`..`0x687`), and sets the scene's seen flag (below, `@0x6a3`..`0x718`). Then it runs SETFATE (`@0x71c`) and
   steps the queue or sets the mode to `system_next_mode` when that is above 0 (`@0x71f`..`0x74c`).
3. Modes 2 NOVEL (`@0x762`, after which mode 2 becomes `system_next_mode` when that is above 0), 3 ALLMAP (`@0x797`),
   4 FIELD (`@0x7ab`), 6 TOWN (`@0x7bf`) and 7 DEAL (`@0x7d3`); any other mode reports 不正な実行モード and ends the
   script (`@0x7d9`..`0x7e1`).

Each walker that starts a scene copies the mode before it into `G[0x2]` when it is not 1 (`ALLMAP@0xb4`, `TOWN@0x11ef`,
`DEAL@0x164`, `FIELD@0x30c`) and sets `system_next_mode` for the return (`TOWN@0x1e79` sets 6). The run switches:

| cell | set by | effect |
|---|---|---|
| `scene_run_mode` `G[0x64af09]` | TITLE 1 for its debug runner, which loads `current_scene_script_id` from the shared profile and runs a scene's labels (`TITLE@0xa3a`..`0xa55`); TITLE −1 with script 0x5896 (`@0xa65`..`0xa71`); HMODE −1 for a replay, then 0 before the call (`HMODE@0xd7c`, `@0xf40`) | The pass keeps the script it is given (`SYSTEM4@0x383`) and sets no seen flag; every scene script runs its own copy of the pass while it is 1 (`SC0000@0xa51`..`0xa63`, the copy `@0xa64`..`0xe04`) |
| `debug_battle_active` `G[0x64af0a]` | TITLE 1 or 2 around its debug battles (`TITLE@0xaae`..`0xad4`) | No seen flag |
| `debug_world_active` `G[0x64af0b]` | DEBUGWORLD, DEBUGFIELD, DEBUGFIELD2 (`DEBUGWORLD@0x14`) | No seen flag; ALLMAP walks no SCJUMP chain (`ALLMAP@0xbc`..`0xca`); INFO opens every entry (`INFO@0x254`) |
| `G[0x13ac91]` | DEBUGWORLD, DEBUGFIELD, DEBUGFIELD2 and FELLOWPREPARE (`FELLOWPREPARE@0x3d3c`, `@0x3dee`) | No seen flag. Not decoded further |
| `extras_room_active` `G[0xecfda]` | ROOM 1 (`ROOM@0x0`), and no script clears it | No seen flag; a scene registers some of its buttons only outside the room (`SC0000@0x11b`..`0x146`); 1975 reads in 176 scripts |
| `G[0x3b83]` | No script sets it; SYSTEM4, NOVEL, HMODE and the scene scripts clear it (`SYSTEM4@0x510`, `SC0000@0xbf8`) | Skips the pass's set-up (`SYSTEM4@0x3b1`) |

`scene_over_screen` holds 1 while the scene plays over the walker's screen: ALLMAP, FIELD and TOWN copy the chosen
scene's `scene_over_screen_flags` cell into it (`ALLMAP@0x240e`, `FIELD@0x11cba`, `TOWN@0x1e85`) and FIELD and TOWN
clear it (`FIELD@0x430`, `TOWN@0x20a`); TITLE copies `G[0xeff6f]` into it for its debug runner (`TITLE@0xa44`).

Against amayui: the same loop and pass; the modes differ (6 TOWN and 7 DEAL here).

### SCINIT (scenes)

Leader `G[0xf02c6]`, capacity 10000. 371 scenes, ids 0 to 6871: 334 by the base table (0 to 6854; it writes 337
records, three ids twice), 19 by `$1$SCINIT` (200 to 203, 800 to 807, 1470 to 1471, 4210 to 4212, 6870 to 6871) and 18
by `$2$SCINIT` (220 to 222, 820 to 822, 1250 to 1257, 6230 to 6233).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0xf02c6]` | 1 |  | 371 | 138..33554829, 76 distinct | `scene_script_ids`: the scene's script (76 scripts; an append's carries its number in the top byte); the scene pass calls it (`SYSTEM4@0x391`). A script holds several scenes and branches on `current_scene_id` |
| `G[0xf29d6]` | 1 |  | 371 | 1..12, 8 distinct | `scene_offer_contexts`: the SCJUMP context that offers the scene (12 for 172 scenes, 11 for 69, 1 for 62, 9 for 27, 2 for 20, 7 for 16, 8 for 4, 10 for 1). No script reads it |
| `G[0xf77f6]` | 1 |  | 64 | 1..1, 1 distinct 1×64 | `scene_over_screen_flags`: 1 for 64 scenes, 4000 to 6871, which play over the walker's screen; ALLMAP, FIELD and TOWN copy it into `scene_over_screen` (`ALLMAP@0x2407`, `FIELD@0x11cb3`, `TOWN@0x1e7e`) |

The arrays lie 10000 cells apart; the third, `G[0xf50e6]`, is never written. SCINIT writes scenes 6720 to 6722 twice,
context 2 and then 9 (`SCINIT@0xba4`, `@0xd43`); the image keeps 9, and SCJUMP offers them in context 2. For the other
367 scenes SCJUMP offers, the context agrees. Against amayui: the same three arrays, without amayui's marks.

### SCJUMP (on demand: choosing the next scene)

SCJUMP and its two fragments are the hook chain `scjump_chain_script_ids` (under "Boot"). Each layer branches on
`scjump_context_id` `G[0x3b30]`, 1 to 13 (`SCJUMP@0x0`..`0xb6`), and holds rules of two forms:

```
form A (every context but 12), e.g. SCJUMP@0xb9..0xdf:
    if <tests> and scjump_priority > P:
        system_mode = 1; current_scene_id = S; scjump_priority = P
form B (context 12, the town's sites), e.g. SCJUMP@0x1e94..0x1ee1:
    if <tests> and town_site_scene_priorities[site] > P:
        town_site_scenes[site] = S; town_site_scene_priorities[site] = P
        town_site_scene_marks[site] = M; town_site_figures[site][0..4] = five cells
```

So the lowest priority wins, and among equals the first rule walked. The tests are mostly played flags: a scene not yet
played (`ne G[0xfc8] 1`, scene 0, `SCJUMP@0xb9`) and the scenes it follows played (`eq G[0x13b0] 1`, scene 1000,
`@0x1e94`); context 12's rules also test `G[0xe3fc8]` = 2, the town (`@0x1e9b`). `scjump_priority` `G[0xed061]` is the
best priority so far. The rules per layer:

| context | set by | base | `$1$SCJUMP` | `$2$SCJUMP` |
|---|---|---|---|---|
| 1 | ALLMAP on arriving at the world map while `G[0xf087]` is 0 (`ALLMAP@0xa1`) | 55 scenes, 0 to 188, priority 10 | 200 to 203, priority 11 | 220 to 222, priority 11 |
| 2 to 10 | FIELD at points of a stage (2 `FIELD@0xc846`; 7 `@0x8fa3`; 8 `@0x8f72`; 9 `@0x6a8a`; 10 `@0x11c2a`; 3 to 6 `@0x9223`..`0xbdf0`) | 2: 20 scenes, 654 to 6722; 7: 14, 5710 to 6179; 9: 23, 6500 to 6854; 10: scene 6400, priority 0 | 2: 4210 to 4212; 7: 6871; 9: three rules for 6870 | 8: 6230 to 6233 |
| 11 | ALLMAP for an area on arrival (`ALLMAP@0x290`, `@0x33c`), FIELD (`@0x2f9`), SELSTAGE (`@0xc27`), TOWN (`@0x18f`) | 64 scenes, 2 to 6690, priority 10 (11 for 2) | 803, 805, priority 11 | 820 to 822, priority 11 |
| 12 | TOWN for its sites (`TOWN@0xe8f`) | 156 scenes, 503 to 1460, form B, priorities 10, 11 and 20 | 8 scenes, 800 to 1471, priorities 11 and 12 | 1250 to 1257, priority 11 |
| 13 | DEAL after a shop (`DEAL@0x151`) | none | none | none |

Contexts 3 to 6 and 13 have no rule in any layer. 370 of SCINIT's 371 scenes have a rule; scene 5861 has none, and
STAGERAID sets it itself (`STAGERAID@0x16e9`). STAGERAID sets 21 scenes this way, each with `system_mode` 1 and the
queue count 0 (`STAGERAID@0x714`..`0x1934`); GAMESTART sets scene 0 (`GAMESTART@0x1a1f`) and SN0000 scene 1
(`SN0000@0x499e`). The walkers of the chain are listed under "Hook chains"; ALLMAP walks it with `scjump_chain_index`
`G[0xed05e]` (`ALLMAP@0xd1`..`0x106`). In the town, a site whose `town_site_scenes` cell is set gets bit 1 of its state
(`TOWN@0xf4b`..`0xf60`); choosing it sets mode 1 and the scene and clears the queue count (`TOWN@0x11cc`..`0x1205`);
TOWN draws the mark (`TOWN@0x15b4`) and the five figures (`TOWN@0x138f`) (the town's part, under "The world map, the
town, the workshop and the shops").

Against amayui: the same form A; form B is per town site here, where amayui has per facility and per character arrays.

### SETADVFLAG and the READY chain

SETADVFLAG, which the walkers run before the chain (`ALLMAP@0x2574`, `DEAL@0x1d4`, `FIELD@0x11f55`,
`SELSTAGE@0x3514`, `TOWN@0x207a`), walks `ready_chain_script_ids` (`SETADVFLAG@0x0`..`0x35`), sets `scjump_priority`
0x7fffffff and the queue count 0 (`@0x38`..`0x3d`), and in context 12 clears the four site arrays, their priorities to
0x7fffffff (`@0x42`..`0x68`). READY, `$1$READY` and `$2$READY` are each a bare `exit`.

### The played and seen flags

`scene_played_flags` `G[0xfc8]` [10000] holds 1 for each scene played. 740 of the 760 title comments in 76 scene
scripts (scenes 0 to 6879) follow the scene's own write of its cell (`SC0000@0xe98`, then the comment `@0xe9d`). Scene
scripts and SETSTAGEFLAG also set cells 7000 to 7120 and 8000 and up, which no SCINIT scene owns, as progress flags (92
writes in 17 scripts, `$1$SETSTAGEFLAG@0x9d`); FAINIT names some of them. The cells lie below the saved prefix, so a
save keeps them; SCJUMP, SETFATE, FIELD, SELSTAGE and 21 other scripts read them.

`scene_seen_flags` `G[0x7bf82]` [10000] holds 1 for each scene ever seen, in the shared profile: the pass sets the
scene's cell and stores it unless one of the run switches is set (`SYSTEM4@0x6a3`..`0x718`), as does the scene scripts'
own copy (`SC0000@0xd8b`..`0xe00`). NOVEL and HMODE test it (`NOVEL@0x3cd`, `HMODE@0x1180`); INFO loads all 10000 from
the shared profile (`INFO@0xc3`..`0xe7`) and opens the glossary and the profiles by it (below).

### EVINIT (on demand: a scene's CG)

EVINIT, `$1$EVINIT` and `$2$EVINIT` are the hook chain `evinit_chain_script_ids`. A scene shows a CG by `cg_event_id`
`G[0xc145]`, `cg_variation` `G[0xc146]` and `cg_pass` `G[0xc147]` (10,143, 10,241 and 5699 uses, written by the scene
scripts). Each layer is a list of branches on the event and the variation (`EVINIT@0x0`..`0x49`), and each branch fills,
by pass (up to 32):

| array | holds |
|---|---|
| `cg_pass_pictures` `G[0xfed2b]` [32] | the base picture of the pass |
| `cg_overlay_pictures` `G[0xfed4b]` [32][5] | up to five pictures laid over it |
| `cg_overlay_x` `G[0xfedeb]`, `cg_overlay_y` `G[0xfee8b]` [32][5] | where each overlay goes |
| `cg_pass_save_pictures` `G[0xfef2b]` [32] | the picture a save uses for the pass |

The base layer has 362 branches for 151 events (1 to 331; 147 events have variation 1, the most has 8 variations and a
branch up to 19 passes); `$1$EVINIT` 6 branches for events 400 to 402, `$2$EVINIT` 17 for 500 to 504. A scene's CG
routine keeps the previous event and variation in `cg_previous_event` `G[0xfed29]` and `cg_previous_variation`
`G[0xfed2a]`, sets the new ones (`SC0000@0x12f0`..`0x1304`), sets the seen bit (`SC0000@0x1309`) and, when either
changed, clears the five arrays and walks the chain (`SC0000@0x130c`..`0x1328`, the walk `@0x26518`..`0x26569`). The
seen bit is bit pass − 1 of `cg_seen_bits` `G[0xc148]` [1000][10] at [event][variation − 1], loaded from and stored
in the shared profile (`SC0000@0x264b2`..`0x26513`). On a load into a scene or NOVEL, INIT2 clears the arrays, walks the
chain again and copies the pass's overlays onto the CG object (`INIT2@0x3d1`..`0x3ee`, `@0x84e`..`0x91d`); SETMEMOIR
and CGVIEWER walk it for the gallery (`SETMEMOIR@0x3ef`..`0x440`); SAVE draws the pass's save picture
(`SAVE@0x10af`..`0x110d`). The five arrays lie above the saved prefix; the event, variation and pass lie below it, so a
save keeps them and INIT2 rebuilds the rest.

Against amayui: amayui's gallery keeps the CG's pictures in CGINIT; here CGINIT names an event and variation and EVINIT
composes the pictures, as in 封緘のグラセスタ.

### TUINIT and the TUMES chain (tutorials)

TUINIT: leader `G[0x13797a]`, capacity 1000. 26 tutorials: 1 to 25 by the base table, 101 by `$1$TUINIT`;
`$2$TUINIT` is empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x13797a]` | 1 |  | 26 | 325..325, 1 distinct 325×26 | `tutorial_window_x`: the window's x; TUTORIAL lays the text at x + 18 (`TUTORIAL@0x0`, `@0x18`), TUMES the picture at x + 10 − half its width (`TUMES@0x45`..`0x5a`) |
| `G[0x137d62]` | 1 |  | 26 | 610..610, 1 distinct 610×26 | `tutorial_window_y`: the window's y; the text at y + 31 (`TUTORIAL@0xc`, `@0x1f`), the picture's bottom at y + 145 (`TUMES@0x61`..`0x6f`) |

A caller sets `tutorial_id` `G[0x13aca0]`, runs TUTORIAL and sets the id 0 again (`STAGERAID@0x39b`..`0x3a0`,
`ALLMAP@0x5b5`..`0x5c0`, `$1$STAGESTART@0x39` for 101); the callers test `tutorials_off` `G[0xe897]` first
(`STAGERAID@0x37f`). TUTORIAL clears the page `tutorial_page` `G[0x13aca1]` (`TUTORIAL@0xc1`) and for each page clears
`tutorial_page_flags` `G[0x13aca2]` and walks `tumes_chain_script_ids` until a layer sets it
(`TUTORIAL@0x50f`..`0x557`).
TUMES (25 tutorials, 191 pages) and `$1$TUMES` (tutorial 101, 6 pages) branch on the id and the page
(`TUMES@0x0`..`0x15`), draw the page and set bit 0; the last page of each tutorial sets bit 1 too (25 sites in TUMES),
which TUTORIAL tests before it steps to the next page (`TUTORIAL@0x4ad`..`0x4c2`); likely the
last page's mark. `$2$TUMES` is empty. 14 scripts call TUTORIAL
(STAGERAID 7 times, STAGESTART 4).

### EUINIT (the extras room's guides)

Leader `G[0x1116fc]`, capacity 20. Three guides: 1 by the base table, 2 by `$1$EUINIT`, 3 by `$2$EUINIT`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1116fc]` | 1 |  | 3 | 20..52, 3 distinct 20×1, 21×1, 52×1 | `room_guide_character_ids`: the guide's character (20, 21, 52); ROOM sets the speaker cells from it (`ROOM@0x759`..`0x78c`) |
| `G[0x111710]` | 1 |  | 3 | 30..50, 2 distinct 30×2, 50×1 | `room_guide_weights`: the guide's chance (50, 30, 30) |
| `G[0x111724]` | 1 |  | 3 | 52..52, 1 distinct 52×3 | `room_guide_bgm_tracks`: the BGM, 52 for all three; ROOM puts it in `bgm_track_in_play` and applies its `bgm_track_positions` (`ROOM@0xc4`..`0xf6`); HMODE and MMODE return to it (`HMODE@0x119d`, `MMODE@0x1299`) |
| `G[0x111738]` | 1 |  | 3 | 1811..16777226, 3 distinct | `room_guide_pictures`: the guide's picture (CS020BAB.AGF, `$1$`'s tenth resource, CS052AAA.AGF), drawn by ROOM, HMODE and CGMODE (`ROOM@0x885`, `HMODE@0x12e7`, `CGMODE@0xe71`) |
| `G[0x11174c]` | 1 |  | 3 | 101..101, 1 distinct 101×3 | `room_guide_backgrounds`: the background, BG001AA.AGF for all three (`ROOM@0x870`, `HMODE@0x12d2`, `CGMODE@0xe5c`) |
| `G[0x111760]` | 5 | 0..4 | 3 | 20885..33555237, 15 distinct | `room_guide_voices`: five voices a guide (ANA0104.XWM to ANA0108.XWM; the appends' own); ROOM plays the one its local 0x1b5 names (`ROOM@0x747`, `@0x80f`) |

ROOM sets `extras_room_active` and draws a guide by weight among the guides with a character (`ROOM@0x0`..`0xb4`,
`random-modulo` at `@0x71`), keeping it in `room_guide_id` `G[0x1116fb]`; it runs SETMEMOIR (`ROOM@0x822`) and opens
CGMODE, HMODE and MMODE (`@0x70e`, `@0x722`, `@0x739`). Against amayui: the same guides, with a BGM and a background a
guide, and no condition on a cleared game for the draw.

### CGINIT (the CG gallery)

Leader `G[0xfef4f]`, capacity 10000 (40 tabs of 25 pages of 10; id = 250 × tab + 10 × page + place). 379 cells: 356 by
the base table (tabs 0 to 5 with 61, 52, 57, 53, 54 and 76 cells over 25 pages each, tab 6 with 3), 6 by
`$1$CGINIT` (tab 20) and 17 by `$2$CGINIT` (tab 21).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0xfef4f]` | 1 |  | 379 | 1..504, 159 distinct | `cg_gallery_events`: the cell's CG event; SETMEMOIR and CGVIEWER set `cg_event_id` from it (`SETMEMOIR@0x8c`, `CGVIEWER@0xcf8`) |
| `G[0x10165f]` | 1 |  | 379 | 1..8, 8 distinct | `cg_gallery_variations`: its variation (`SETMEMOIR@0xaa`, `CGVIEWER@0xd16`); 0 leaves the cell empty (`SETMEMOIR@0xba`) |
| `G[0x108b8f]` | 3 | 0 | 3 | 15877..15877, 1 distinct 15877×3 | `cg_gallery_alt_unlocks`: up to three catalog resources, any of which unlocks every pass of the cell (`SETMEMOIR@0xe2`..`0x150`); only tab 0's cells 121 to 123 have one |

The arrays lie 10000 cells apart: `cg_view_offset_x` `G[0x103d6f]` and `cg_view_offset_y` `G[0x10647f]` between the
variations and the alternatives are read by CGVIEWER as the picture's offset (`CGVIEWER@0x14e5`, `@0x150a`) and never
written. The 379 cells name 379 distinct pairs of 159 events; every pair has an EVINIT branch, and six EVINIT pairs have
no cell. SETMEMOIR (`SETMEMOIR@0x0`..`0x248`) counts each pass of each cell: it zeroes `cg_page_seen_counts`
`G[0x1100ea]` and `cg_page_entry_counts` `G[0x1104d2]` [40][25] and the totals, walks EVINIT for the cell and counts a
pass as seen when its bit in `cg_seen_bits` is set (or an alternative is unlocked, or `G[0x64af0c]` is set, which no
script writes), into `cg_seen_count` `G[0x1100e8]`, `cg_entry_count` `G[0x1100e9]` and `cg_seen_percent` `G[0x1100e7]`.
CGMODE keeps the tab and page in view in `cg_view_tab` `G[0x1108ba]` and `cg_view_page` `G[0x1108bb]`
(`CGMODE@0x96a`, `@0x976`); the tabs' pictures are `cg_tab_sheets` (under "Boot").

Against amayui: amayui's entries carry the pictures and a tab, page and place; here the cell's place is its id and the
pictures come from EVINIT.

### SPINIT (the scene replays)

Leader `G[0x1108bc]`, capacity 400 (40 pages of 10; id = 10 × page + slot). 49 replays: 44 by the base table (pages 0
to 3 full, page 4 slots 0 and 1, page 30 slots 0 and 1), 1 by `$1$SPINIT` (page 10) and 4 by `$2$SPINIT` (page 11).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1108bc]` | 1 |  | 49 | 1082..33554802, 49 distinct | `replay_entries`: a replay script (SP….BIN, 47) or a movie (OP.MP4, ED.MP4 on page 30) |
| `G[0x110a4c]` | 1 |  | 49 | 1..2, 2 distinct 1×2, 2×47 | `replay_kinds`: 1 a movie, which HMODE plays with `play-modal-movie-to-surface` (`HMODE@0x93c`..`0x955`, `@0x123f`); 2 a script, which HMODE runs as a scene with `system_mode` 1 and `scene_run_mode` −1, then 0 and the call (`HMODE@0xd76`..`0xd7c`, `@0xf40`..`0xf50`) |
| `GS[0x3575]` | 1 |  | 49 | 新婚旅行の夜は…… / 新鮮な気持ち、感謝の気持ち / 負の魔力からの回復 | `replay_titles`: the replay's title. A scene sets `replay_title_lookup_script` `G[0xed05f]` to a replay script and runs SETEROS, which puts that replay's title, or ？？？？？？？？, into `GS[0xbba]` (`SC0020@0x21d17`, `SETEROS@0x0`..`0x7d`); 25 scripts run SETEROS |

SETMEMOIR sets `replay_seen_flags` `G[0x110c07]` [40][10] for each replay unlocked in the catalog and counts them into
`replay_seen_count` `G[0x110c05]`, `replay_entry_count` `G[0x110c06]` and `replay_seen_percent` `G[0x110c04]`
(`SETMEMOIR@0x24f`..`0x306`); HMODE reads the flags (`HMODE@0x91a`, `@0x1983`). The pages' pictures are
`replay_page_sheets` (under "Boot"). Against amayui: pages of 10 instead of 8, and the titles.

### MUINIT (the music room)

Leader `G[0x110e5f]`, capacity 100. 38 tracks, ids 1 to 38, all by the base table; `$1$` and `$2$MUINIT` are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x110d97]` | 1 |  | 38 | 2..4036, 38 distinct | `music_unlock_resources`: the catalog resource that unlocks the track (BGM….WAV for 33, BGM….XWM for 3, the scripts OP.BIN and ED.BIN for tracks 1 and 37) (`SETMEMOIR@0x388`..`0x38f`) |
| `G[0x110dfb]` | 1 |  | 38 | 2..52, 38 distinct | `music_bgm_numbers`: the BGM MMODE plays (`MMODE@0x97d`) |
| `G[0x110e5f]` | 1 |  | 38 | 1..1, 1 distinct 1×38 | `music_pages`: the page, 1 for all (`SETMEMOIR@0x353`) |
| `G[0x110ec3]` | 1 |  | 38 | 1..38, 38 distinct | `music_slots`: the place on the page, 1 to 38 (`SETMEMOIR@0x361`) |
| `GS[0x3705]` | 1 |  | 38 | 『innocent knots Ga / 『終わらない物語』 / 『青と蒼の魔法都市』 | `music_titles`: the track's title. No script reads it |

SETMEMOIR fills `music_unlocked_tracks` `G[0x110f52]` [40][39] at [page − 1][slot − 1] with the track when it is
unlocked and −1 when not, and counts `music_unlocked_count` `G[0x110f50]`, `music_track_count` `G[0x110f51]` and
`music_unlocked_percent` `G[0x110f4f]` (`SETMEMOIR@0x30d`..`0x3e6`); MMODE reads the list (`MMODE@0x926`). MMODE's
picture is `music_page_sheet` (under "Boot"). Against amayui: a page and a place a track.

### SNINIT (BGM ranges)

Leader `G[0x11156c]` (column 1 of four cells a track), capacity 100. 23 tracks, 4 to 62, all by the base table, the
appends' tracks among them at their number + 60 (60 to 62); `$1$` and `$2$SNINIT` are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x11156b]` | 4 | 1..3 | 23 | 288..298100, 64 distinct | `bgm_track_positions`: columns 0 and 1 go to op `0x35c` (the first pass), 2 and 3 to op `0x35d` (the loop); column 0 is never written. 116 scripts read it |

On a load INIT2 takes the BGM playing, stops it, keeps it in `bgm_track_in_play` and restarts it with its ranges; for
an append's track (a top byte set) it uses the number + 60 (`INIT2@0x44c`..`0x4f2`). ROOM applies the guide's track the
same way (`ROOM@0xc4`..`0xf6`). Against tenmei: the same table.

### OPINIT1 and OPINIT2 (the options screen)

OPINIT1: leader `G[0x1117c6]`, capacity 4000 (40 pages of 100; id = 100 × page + item). 75 items, all by the base
table: pages 1 (10 items), 2 (7), 3 (6), 4 (6), 6 (7), 7 (5), 8 (4), 9 (8), 10 (4), 11 (items 1 and 3), 12 (2), 13 (10)
and 31 (4). The layers are empty. The control arrays are keyed 200 × page + item (`CONFIG1@0x195e`), which the tool's
grid misreads; they are shown at their real bases below.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1117c6]` | 1 |  | 75 | 1..6, 6 distinct 1×20, 2×13, 3×20, 4×8, 5×4, 6×10 | `option_item_tabs`: the tab, 1 to 6 (1 pages 1, 4 and 8; 2 pages 2 and 3; 3 pages 6, 7 and 9; 4 pages 10 to 12; 5 page 31, CONFIGCV's; 6 page 13) |
| `G[0x112766]` † | 1 |  | 75 | 1..100, 17 distinct | `option_item_sort_codes`: the item's order in its tab (CONFIG1 reads it, `CONFIG1@0x13e5`) |
| `G[0x11376a]` † | 1 |  | 71 | 1..5, 5 distinct 1×11, 2×1, 3×3, 4×4, 5×52 | `option_item_controls` `G[0x113706]` (200 × page + item): 1 a slider, 2 the master volume, 3 a volume, 4 a font list, 5 a switch; none for page 31 |
| `G[0x115641]` | 2 | 0..1 | 11 | 1..4, 4 distinct 1×1, 2×4, 3×11, 4×3 | `option_item_gauge_styles` `G[0x115646]`: a slider's style, 1 to 4 (1 the text speed, 2 the auto times, 3 the colours and volumes, 4 the alphas); not decoded further |
| `G[0x1194c1]` | 2 | 0..1 | 11 | 100..10000, 4 distinct 100×1, 255×9, 1000×2, 10000×7 | `option_item_maximums` `G[0x1194c6]`: a slider's highest value; `option_item_minimums` `G[0x117586]` is never written |
| `G[0x11b401]` | 2 | 0..1 | 11 | 1..100, 3 distinct 1×10, 10×2, 100×7 | `option_item_steps` `G[0x11b406]`: a slider's step |
| `GS[0x3769]` | 1 |  | 75 | ウィンドウ表示 / オートセーブの実行 / 上書きセーブ時のコメント削除 | `option_item_names`: the item's name (`CONFIG1@0x33df`, `CONFIGCV@0xf37`) |
| `GS[0x4709]` | 2 | 0..1 | 75 | ゲーム画面の表示方式を変更 / 迷宮から全体マップに戻った時のオート / セーブ欄のコメント削除方式を変更 | `option_item_descriptions`: two help lines (`CONFIG1@0x3b55`, `@0x3b77`) |

OPINIT2: leader `G[0x11d346]`, capacity 40; pages 1 to 4 and 6 to 13 by the base table, the layers empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x11d346]` | 1 |  | 12 | 10..120, 12 distinct | `option_page_orders`: the order CONFIG1 sorts the pages in (`CONFIG1@0x13d7`) |

What each item's cell is, is under "INITCONFIG (the options)". Item 11, 2 (`male_voice_off`) has a control in CONFIG1
but no OPINIT1 entry. Against amayui: the same layout, 75 items where amayui has 63.

### GSINIT (the new-game options)

Leader `GS[0x6649]`, capacity 40. 10 options, all by the base table; the layers are empty.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x11d36e]` | 1 |  | 10 | 1..4, 4 distinct 1×2, 2×4, 3×3, 4×1 | `new_game_option_kinds`: 1 a choice (1 チュートリアル into `tutorials_off`, 2 難易度 into `new_game_difficulty` as 1 + the choice), 2 a bit of `new_game_carry_over_bits` (11 to 14: 玄磨の導, ユニット, アイテム, 所持金; bit id − 11), 3 a bit of `new_game_switch_bits` (21 to 23: クローンモード, 周回イベント, 敵ＬＶ上限解除; bit id − 21), 4 the recommended settings (31) (`GAMESTART@0x5bd`..`0x715`) |
| `GS[0x6649]` | 1 |  | 10 | チュートリアル / 難易度 / 玄磨の導 | `new_game_option_names`: the name (`GAMESTART@0x15e7`) |
| `GS[0x6671]` | 2 | 0..1 | 10 | ゲームチュートリアルを表示します\n / 標準の難易度でプレイします\nストー / 玄磨の導をクリア時の状態にします | `new_game_option_choice_lines`: the help line of each of the two choices (`GAMESTART@0x1914`) |

GAMESTART starts from tutorials on, difficulty 1, carry-over bits 0xf and switch bits 3 (`GAMESTART@0xac9`..`0xad8`),
clears the carry-over bits while `G[0xe86f]` is 0 and the switch bits while `G[0xe86d]` and `G[0xe86f]` are both 0
(`@0xade`..`0xb0d`), and refuses kinds 2 and 3 while its locals 0x539 and 0x53a are 0 (`@0x620`, `@0x67c`). The four
chosen cells lie below the saved prefix, so a save keeps them. INFOFA lists the options by kind and shows each setting
(`INFOFA@0x7da`..`0x852`, `@0xe65`..`0xef1`); its difficulty test takes 0 and 1 (`INFOFA@0xe91`, `@0xea7`), and
`$1$SC0800` sets the difficulty 0, 1 or 2 (`$1$SC0800@0xbc35`..`0xbc83`). Against amayui: kinds 1 to 3 as
amayui's, kind 4 added, and help lines in place of amayui's help scripts.

### VIINIT (the glossary)

Leader `G[0x121dd0]`, capacity 1000. 104 entries: 1 to 99 by the base table, 111 to 115 by `$1$VIINIT`; `$2$VIINIT`
is empty. VIINIT also names the nine categories in `GS[0xdbf2]` … `GS[0xdbfa]` (歴史・世界観 to 道具・発明品,
`VIINIT@0x0`..`0x28`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x121dd0]` | 1 |  | 104 | 10..4040, 104 distinct | `glossary_sort_keys`: INFOVO's order (`INFOVO@0xc29`) |
| `G[0x1221b8]` | 60 | 0..54 | 104 | 1..1472, 56 distinct | `glossary_line_conditions`: six conditions for each of ten lines. Line l shows when its first condition is 0 or one of its six names a seen scene, `scene_seen_flags[v − 1]` (`INFOVO@0x110f`..`0x1181`); the entry opens by line 0's (`INFO@0x1c5`..`0x24a`) |
| `G[0x130c18]` | 1 |  | 104 | 1..9, 9 distinct | `glossary_categories`: the category, 1 to 9; INFO counts only entries with one (`INFO@0x1b7`, `INFOVO@0xc5b`) |
| `GS[0x7a49]` | 1 |  | 104 | ディル＝リフィーナ（二つの回廊の終わ / 三神戦争（さんじんせんそう） / 先史文明期と機工女神（きこうめがみ） | `glossary_titles`: the title (`INFOVO@0x1060`) |
| `GS[0x7e31]` | 10 | 0..9 | 104 | ディル＝リフィーナとは、古代エルフ語 / 先史文明期に人間族が創り出した『機工 / 万を超える遥か昔、古神の世界『イアス | `glossary_lines`: ten lines (`INFOVO@0x1197`) |

INFO is the book, from MENU and TITLE (`MENU@0x12a3`, `TITLE@0x845`): its tab `info_book_tab` `G[0x13814a]`, 0 to 6,
runs INFOVO, INFOCH, INFOEN, INFOIT, INFOSK, INFOBA or INFOMA (`INFO@0x4c`..`0x9c`). INFO builds
`glossary_unlocked_flags` `G[0x4af6d3]` [1000] (`INFO@0x195`..`0x27c`); `debug_world_active` opens every entry
(`@0x254`). It counts each tab's open and all entries into `info_unlocked_counts` `G[0x138153]` and `info_entry_counts`
`G[0x13815a]` [7] and their percent into `info_unlocked_percents` `G[0x13814c]` [7] (`INFO@0xb4`..`0xbe`,
`@0x5c7`..`0x618`). Against amayui: the same scheme, without a picture.

### CIINIT (the character profiles)

Leader `G[0x131001]`, capacity 1000. 34 profiles: 33 by the base table (1 to 28, 30 to 34), 29 by `$1$CIINIT`;
`$2$CIINIT` is empty. CIINIT names ten categories in `GS[0xdc06]` … `GS[0xdc0f]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x131001]` | 1 |  | 34 | 5..290, 34 distinct | `profile_sort_keys`: INFOCH's order (`INFOCH@0xc7e`) |
| `G[0x1313e9]` | 5 | 0..4 | 34 | 1..118, 29 distinct | `profile_line_characters`: a character for each of five lines; a line with one shows only while that character's opened flag `G[0x7bb9a + c]` is set (`INFOCH@0x1270`..`0x12a0`); INFO opens the profile by line 0's (`INFO@0x345`..`0x357`) |
| `G[0x132771]` | 15 | 0..12 | 17 | 4..1210, 16 distinct | `profile_line_conditions`: three conditions for each of five lines, as the glossary's (`INFOCH@0x11ce`..`0x1268`, `INFO@0x2b6`..`0x314`) |
| `G[0x136209]` | 1 |  | 34 | 1..10, 10 distinct | `profile_categories`: the category, 1 to 10 (`INFO@0x2a8`, `INFOCH@0xcb0`) |
| `G[0x1365f1]` | 1 |  | 34 | 1..2, 2 distinct 1×8, 2×26 | `profile_frames`: 1 or 2, each drawn with its own frame (`INFOCH@0x12fe`..`0x1343`) |
| `G[0x1369d9]` | 1 |  | 34 | 15878..16777552, 34 distinct | `profile_pictures`: the picture (CZ001B.AGF, CZ002B.AGF, …; `INFOCH@0x109d`) |
| `GS[0xa541]` | 1 |  | 34 | “天縁神の使徒”アヴァロ・ルクレール / “縁結びの女神”フィア / “グアラクーナ城砦の化身”精霊クーナ | `profile_names`: the name with its title (`INFOCH@0x1147`) |
| `GS[0xa929]` | 5 | 0..4 | 34 | 城砦の精霊クーナを家族として迎え入れ / 城砦の精霊クーナを家族として迎え入れ / アヴァロとフィアの娘として育てられる | `profile_lines`: five lines (`INFOCH@0x11a1`, `@0x12b3`) |

INFO builds `profile_unlocked_flags` `G[0x4afabb]` [1000] (`INFO@0x286`..`0x3b5`) and counts tab 1. Against amayui: five
lines where amayui has six, a frame kind, and no labels.

### BIINIT (the information topics)

Leader `G[0x136dc2]`, capacity 1000. 91 topics, all by the base table (1 to 8, 11 to 21, 31 to 38, 51 to 75, 101 to
123, 151 to 164, 181 and 182); the layers are empty. BIINIT names eight categories in `GS[0xdc1a]` … `GS[0xdc21]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x136dc2]` | 1 |  | 91 | 10..1820, 91 distinct | `battle_info_sort_keys`: INFOBA's order (`INFOBA@0xc29`) |
| `G[0x1371aa]` | 1 |  | 91 | 1..8, 7 distinct | `battle_info_categories`: the category; INFO counts every topic with one as open (`INFO@0x15e`..`0x18b`) |
| `G[0x137592]` | 1 |  | 91 | 15540..15630, 91 distinct | `battle_info_pictures`: the picture, BI001.AGF to BI182.AGF (`INFOBA@0x1059`) |
| `GS[0xbcb1]` | 1 |  | 91 | 初期設定 / 通貨（メフィス） / 玄磨ポイント | `battle_info_names`: the name (`INFOBA@0x10b0`) |
| `GS[0xc099]` | 7 | 0..6 | 91 | ゲームを開始する時に初めに設定する項 / お店での資材や消耗品、また装備品の購 / 迷宮で『古びた石碑』を制圧することで | `battle_info_lines`: seven lines (`INFOBA@0x110a`) |

INFOBA is tab 5 of INFO's book. Against amayui: the same topics, with a category and seven lines.

### FAINIT and SETFATE (the objectives)

Leader `G[0x11d397]`, capacity 1000. 87 objectives: 1 to 82 by the base table, 83 and 84 by `$1$FAINIT`, 85 to 87 by
`$2$FAINIT`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x11d397]` | 1 |  | 87 | 10..820, 87 distinct | `objective_sort_keys`: INFOFA's order (`INFOFA@0x862`) |
| `G[0x11d77f]` | 3 | 0..2 | 87 | 2..7119, 80 distinct | `objective_required_flags`: played flags (v − 1) that must all be set to open the objective (`SETFATE@0xbe`..`0xf7`) |
| `G[0x11e337]` | 3 | 0..1 | 24 | 7006..7119, 9 distinct | `objective_forbidding_flags`: played flags none of which may be set (`SETFATE@0x118`..`0x151`) |
| `G[0x11eeef]` | 3 | 0 | 85 | 3..6855, 71 distinct | `objective_bit2_required_flags`: flags that set bit 2 (`SETFATE@0x25b`..`0x299`) |
| `G[0x12065f]` | 3 | 0 | 21 | 182..7121, 3 distinct 182×4, 7120×15, 7121×2 | `objective_bit1_required_flags`: flags that set bit 1 (`SETFATE@0x184`..`0x1c2`) |
| `GS[0x66c1]` | 1 |  | 87 | 噂の幽霊を探そう / 服を作る素材を集めよう / 『メフィ・ナック』へ行こう | `objective_names`: the name; SETFATE walks only objectives with one (`SETFATE@0x1d`) |

The six flag arrays lie 3000 cells apart; `objective_bit2_forbidding_flags` `G[0x11faa7]` and
`objective_bit1_forbidding_flags` `G[0x121217]` are never written. SETFATE, run after every scene (`SYSTEM4@0x71c`) and
by GAMESTART (`GAMESTART@0x1a04`), works on `objective_states` `G[0x80a84]` [1000], below the saved prefix
(`SETFATE@0x0`..`0x30f`): while bits 1 and 2 are clear it recomputes bit 0 from the required and forbidding flags; while
only bit 0 is set it sets bit 1 when the bit-1 flags are all set (and their forbidding flags none), then bit 2 the same
way from the bit-2 arrays. INFOFA lists the objectives with bit 0 (all of them in a debug world) by sort key
(`INFOFA@0x862`..`0x8e1`) and draws one mark for bit 1 and another for bit 2 (`INFOFA@0x1108`..`0x1170`). FIELD copies
the states to `G[0xa3f5a]` and back (`FIELD@0xeb70`, `@0xf043`). Against amayui: the same arrays and rules; labyrinth
has no read flags.

### What is saved

- `scene_played_flags`, `objective_states`, `cg_event_id`, `cg_variation`, `cg_pass`, `scene_over_screen`,
  `current_scene_id`, `scjump_context_id`, `current_scene_script_id`, `system_mode`, `system_next_mode`, the scene queue
  and the new-game cells (`new_game_difficulty`, `new_game_carry_over_bits`, `new_game_switch_bits`, `tutorials_off`)
  lie below the saved prefix, so a save keeps them.
- `scene_seen_flags`, `cg_seen_bits` and the option cells under "INITCONFIG (the options)" live in the shared profile,
  across saves; the option cells lie below the prefix too.
- No field of SCINIT, EUINIT, CGINIT, SPINIT, MUINIT, SNINIT, OPINIT1, OPINIT2, GSINIT, VIINIT, CIINIT, BIINIT, FAINIT
  or TUINIT is copied into saved state; INIT2 rebuilds them at every boot and load. EVINIT's arrays, SETMEMOIR's grids
  and counts, INFO's open flags and counts and the tutorial cells lie above the prefix and are rebuilt when used.

## People: units, speakers, voices, styles and bonds

Five boot tables and three scripts run on demand, read for 天結いラビリンスマイスター (labyrinth) from its listings and executed boot
image. INIT2 runs CNINIT, EBINIT, COINIT, DUINIT and CVINIT (`INIT2@0x16c`, `@0x16f`, `@0x17b`, `@0x17e`, `@0x19f`).
CCINIT (the class change rules), CSINIT (how a scene picture is put together) and SETL2DMOC (the Live2D model loader)
are slot 0 of `ccinit_chain_script_ids`, `csinit_chain_script_ids` and `setl2dmoc_chain_script_ids`, and their layers
slots 1 and 2 ("Hook chains" in "Boot"); they are code, run each time, and the boot image has no cell of theirs.

The image is the base script, then `$1$` and `$2$`, later writes winning. Checked against it, no layer writes a cell an
earlier layer wrote; every layer only adds records:

- `$1$` adds unit 21 ミクリ among 11 (21 and 900 to 909), speaker 21, voice setting 31, style 21.1 (魔術師), bonds 30 and 31
  (characters 2 and 14 with 21), four class change rules (character 21), one CSINIT group (CS021, ten pictures) and 7
  Live2D models.
- `$2$` adds unit 53 嵐燐結騎 among 11 (53 and 911 to 920), speaker 53, voice setting 32 (for speaker 52), style 53.1 (結騎),
  bonds 32 to 34 (characters 1, 2 and 7 with 53), two rules (character 53) and 10 models. `$2$CSINIT` is a bare `exit`.

| table | records | ids | capacity | leader | `$1$` | `$2$` |
|---|---|---|---|---|---|---|
| CNINIT (speakers' names) | 52 (50 + 1 + 1) | 1..118 | 1000 | `speaker_full_names` `GS[0xdc2d]` | 21 | 53 |
| EBINIT (units; also the speakers' sex and voice character) | 257 (235 + 11 + 11): 234 units and 23 speakers | 1..920 | 1000 | `speaker_voice_characters` `G[0x13895d]` | 11 | 11 |
| COINIT (styles) | 47 (45 + 1 + 1) | 30 × character + style, 31..2701 | 3000 | `style_sort_keys` `G[0x3dadb8]` | 631 | 1591 |
| DUINIT (bonds) | 41 (36 + 2 + 3) | 1..34, 301..307 | 400 | `bond_character_pairs` `G[0x4a02fa]`, or `bond_element_pairs` `G[0x4a061a]` | 30, 31 | 32..34 |
| CVINIT (voice settings) | 33 (31 + 1 + 1) | 0..32 | 1000 | `voice_setting_name_colors` `G[0x13912d]` | 31 | 32 |
| CCINIT (class change rules, on demand) | 68 rules (62 + 4 + 2) | characters 1..53 | one block | `class_change_title_level` | 4 | 2 |
| CSINIT (scene picture groups, on demand) | 153 groups, 1,748 pictures | picture ids | none | `G[0xecfd7]` | 1 group | none |
| SETL2DMOC (Live2D models, on demand) | 231 models, 244 textures | model files | none | `live2d_model_file_arg` | 7 | 10 |

Every array of these tables lies above the saved prefix (integers below `0xecfc3`, strings below `0xcaa`), so none of it
is saved; INIT2 rebuilds them at every boot and every load ("What is saved" below says what the game copies out of them
into saved state).

Against amayui (the prequel), the tables are the same kind and mostly the same shape, with these differences: the stat
row has 12 columns, not 13 (no ＣＰ, so no party cost anywhere: no `unit_party_costs`, no class change cost delta); CNINIT
writes no voice character and no history pictures, and EBINIT writes the speakers' sex and voice character on CNINIT's
grid; a unit has 15 pictures and one Live2D model and motion (Cubism 3: `.MOC3` and `.MOTION3.JSON`), not 17 and three;
there is no DGINIT (degrees); COINIT (styles) and DUINIT (bonds) are new; and every class change rule is a level rule.

### Where the arrays lie

EBINIT's unit arrays lie on a grid of 1,000 ids, every base 132 mod 1000, from `unit_sounds` `G[0x3b290c]` to
`G[0x3da5c4]`; the class change block (`class_change_title_level` `G[0x3da9ac]` …) follows on the same grid. Three
arrays on the grid are read but written by no script, so they are 0 for every unit: `unit_character_ids` `G[0x3c1f24]`,
`unit_exclusive_slot_masks` `G[0x3c4a1c]` and `unit_drop_excluding_flags` `G[0x3d829c]` `[1000][5]`. EBINIT's names are
`unit_names` `GS[0x14518]` and `unit_titles` `GS[0x14900]`.

The speakers' and voice settings' arrays interleave on a second grid (349 mod 1000, then 352 mod 1000), 1,000 apart:
`speaker_ct_pictures` `G[0x13818d]` (CNINIT), `unit_sexes` `G[0x138575]` and `speaker_voice_characters` `G[0x13895d]`
(EBINIT), `voice_settings_by_character` `G[0x138d45]`, `voice_setting_name_colors` `G[0x13912d]` and
`voice_setting_default_volumes` `G[0x139515]` (CVINIT), then the ADV page's three cells `current_voice_muted` …
`current_speaker_sex` `G[0x1398fd]`..`G[0x1398ff]`, then CVINIT's `voice_setting_speakers` `G[0x139900]`,
`voice_setting_sort_keys` `G[0x139ce8]`, `voice_setting_sample_voices` `G[0x13a0d0]` and `voice_setting_pictures`
`G[0x13a4b8]` `[1000][2]`. Their strings run `speaker_full_names` `GS[0xdc2d]`, `speaker_name_forms` `GS[0xe015]`
`[1000][6]` (CNINIT), `voice_setting_labels` `GS[0xf785]` `[1000][3]` and `voice_setting_descriptions` `GS[0x1033d]`
(CVINIT).

COINIT's arrays follow EBINIT's, 3,000 cells a column, from `style_sort_keys` `G[0x3dadb8]` (one cell after
`style_in_play` `G[0x3dadb7]`) to `style_wide_picture_flags` `G[0x406120]`; its strings are `style_names` `GS[0x158a1]`
(one after `class_change_title_out` `GS[0x158a0]`) and `style_labels` `GS[0x16459]` `[3000][3]`. DUINIT's arrays run
from `bond_character_pairs` `G[0x4a02fa]` `[400][2]` to `bond_level_skills` `G[0x4a688a]` `[400][15]`, its strings
`bond_names` `GS[0x1ff09]` and `bond_descriptions` `GS[0x206d9]`, both `[400][5]`.

### The stat row

A stat row has 12 columns. No label script names them (labyrinth has no REACH; the status screens draw the labels as
pictures), so the columns are read from what the data says of them:

- GEINIT's bonuses name their stat and write it into one column of the 12-column rows `G[0x2b7026]` that COUNTGENMA sums
  (`COUNTGENMA@0x7d`): ＨＰ＋４ column 9 (`GEINIT@0x0`), ＦＳ＋２ 11 (`@0x87`), 物攻 2 (`@0xcd`), ＳＰ 10 (`@0x113`), 回避 1
  (`@0x15b`), 命中 0 (`@0x2fc`), 魔防 5 (`@0x3d2`), 物防 3 (`@0x3f5`), 魔攻 4 (`@0x649`), 敏捷 6 (`@0x876`).
- DUINIT's bonds agree: 師弟の絆Ⅰ writes columns 2 and 3 for "『物攻』『物防』が2" (`DUINIT@0x10e`..`0x127`), and 天縁の絆Ⅰ columns 0, 2
  and 4 for "『命中』が5、『攻撃』… 2" (`DUINIT@0x19`..`0x37`).
- Column 8 is the movement: MVSEEK takes a slot's column 8, plus 1, as its search range (`MVSEEK@0x2c`..`0x37`); the
  units' values are 1 to 5, mostly 3 and 4, and no unit grows it.
- Column 7 is 運: USEITEM raises column 7 for item 289 (`USEITEM@0xf9`..`0x107`), whose book text says it raises 運
  (ITINIT's `item_book_texts` `GS[0x1b1f5]`); "Items, skills and the battle" reads the whole order from USEITEM the same
  way.

So the columns are amayui's 13 without ＣＰ: 0 命中, 1 回避, 2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＨＰ, 10 ＳＰ, 11 ＦＳ.
INFOEN draws them in the order 9, 10, 11, 8, then 2, 3, 4, 5, then 0, 1, 6, 7 (`INFOEN@0x1da0`..`0x1f0b`). The registry
names the columns with amayui's words (`accuracy`, `evasion`, `physical_attack`, `physical_defense`, `magic_attack`,
`magic_defense`, `agility`, `luck`, `movement`, `max_hp`, `max_sp`, `max_fs`). The global row `stat_bounds`
`G[0x3b1a67]` (INIT2) caps every column.

### EBINIT (units)

Units are 1-based, by the unit id `current_unit_id` names: unit 1 writes `G[0x13895e]`. Every record starts with
`speaker_voice_characters` and `unit_sexes` (`EBINIT@0x0`, `@0x5`), the speaker arrays on CNINIT's grid, so the leader
is the voice character. The base writes 235 records: 212 units (1 to 855) and 23 speakers who are no unit and write only
those two cells (30, 31, 36, 52, 60, 61, 100 to 109 and 112 to 118). Each layer's 11 records are all units. The table
ends (`EBINIT@0x136cb` on) by setting bit 2 of 90 cells of the item source bits `G[0x3b0662 + item]` (an enemy drops it;
"The item source bits" in "The town, the world map, the workshop and the shops"), and `$1$EBINIT` one more; init_layout
reports 52 of them as `G[0x3b0472]` off the grid and 39 cells outside. The leader declares `unit_pictures`,
`unit_live2d_models` and `unit_field_object_types` (`arrays=` in `leaders.py`), which the inference otherwise merges
into the pictures or misses.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x138575]` † | 1 |  | 257 | 1..3, 3 distinct 1×55, 2×91, 3×111 | `unit_sexes`: 1 男, 2 女, 3 無 (`sex_labels`); every scene puts the speaker's into `current_speaker_sex` (`SC0000@0x1069`..`0x1070`) |
| `G[0x13895d]` | 1 |  | 257 | 1..919, 225 distinct | `speaker_voice_characters`: whose voice setting the speaker's lines use: its own id for 219 of 257; the other 38 name a story speaker or one of the monster speakers 81..90 (150, 151 → 30, 202 → 81, 855 → 18 …; `$1$` 905..908 → 550, 325, 600, 575; `$2$` 53 and 914 → 52, 915..920 → 914..919); `SC0000@0x1075`..`0x1098` |
| `G[0x3b0472]` † | 1 |  | 52 | 4..28, 3 distinct 4×35, 20×9, 28×8 | the item source bits (above), not EBINIT's |
| `G[0x3b290c]` | 1 |  | 99 | 15385..20676, 19 distinct | `unit_sounds`: SEM###.WAV; FIELD reads it (`FIELD@0x9afa`..`0x9b14`); what for is not decoded |
| `G[0x3b2cf4]` | 40 | 0..29 | 115 | 294..33555184, 1440 distinct | `unit_voices`: voice files (unit 1 AVA0017.XWM … at 0..29); SETEN copies the 40 into `slot_voices` (`SETEN@0xd5`); FELLOWPREPARE plays 0 (`@0x15dd`), STAGECLEAR 6 (`@0x8a`), REWARD a computed one (`@0x39c`) |
| `G[0x3bc934]` | 15 | 0..14 | 237 | 15387..33555230, 1628 distinct | `unit_pictures`: 0 CN###A, 1 CO###A, 2 CR###A, 3..5 CA###AA..AC, 6, 7 CIC###AD, AE, 8, 9 CP###AA, AB, 10, 11 CIC###AA, AC, 12 CB###AA, 13 CE###A, 14 CD###A; SETEN copies them into `slot_pictures` (`SETEN@0xfc`); column 5 DRAWCHP, DRAWUNITLIST, FELLOWDECK; 0, 8 and 12 INFOEN (`@0xcf4`, `@0x190a`, `@0x2250`) |
| `G[0x3c03cc]` | 1 |  | 234 | 15393..33555231, 224 distinct | `unit_live2d_models`: BM###A.MOC3; SETEN copies it into `slot_live2d_models` (`SETEN@0x12a`); INFOEN `@0x2260` |
| `G[0x3c07b4]` | 1 |  | 234 | 15394..33555232, 224 distinct | `unit_live2d_motions`: BM###A.MOTION3.JSON; into `slot_live2d_motions` (`SETEN@0x13d`); INFOEN `@0x226c` |
| `G[0x3c0b9c]` | 1 |  | 22 | 1..2, 2 distinct 1×11, 2×11 | `unit_append_stamps`: `$n$` writes n; no script reads it |
| `G[0x3c0f84]` | 1 |  | 234 | 10..14220, 232 distinct | `unit_sort_keys`: DRAWFIT, INFOEN, SELSTAGE, SETUNITLIST |
| `G[0x3c136c]` | 1 |  | 233 | 1..1, 1 distinct 1×233 | `unit_bestiary_listed`: INFO, INFOEN, SELSTAGE |
| `G[0x3c1754]` | 1 |  | 234 | 1..15, 15 distinct | `unit_races`: `race_names` 1..15; CALCILL `@0x5f`, CALCDMG, SETARMSTATE and six more |
| `G[0x3c1b3c]` | 1 |  | 29 | 1..4, 4 distinct 1×8, 2×15, 3×4, 4×2 | `unit_boss_classes`: a condition whose `G[0x49fa69]` entry is 0 does not take on a unit with one (`CALCILL@0x19`..`0x43`); DRAWCHSTATE draws a mark (`@0xf3`); CALCDMG, FIELD |
| `G[0x3c230c]` | 1 |  | 233 | 1..7, 7 distinct | `unit_elements`: 1..7, `element_names`; CALCREVISE copies it into `slot_elements` (`CALCREVISE@0xf6`..`0x10b`), which the element bonds match (DUINIT) |
| `G[0x3c26f4]` | 8 | 1..7 | 217 | -5..6, 11 distinct | `unit_resistances`: columns by `element_names`; UNITECH into `character_resistances` (`UNITECH@0x15a`..`0x17a`), SETEN into `slot_resistances` (`SETEN@0x5f7`), INFOEN |
| `G[0x3c4634]` | 1 |  | 234 | 3001..3075, 68 distinct | `unit_default_attack_items`: EQUIP, CALCSCOPE, CALCVOL, DRAWSTATUS, FELLOWPREPARE, INFOEN |
| `G[0x3c4e04]` | 1 |  | 30 | 108928..201435264, 17 distinct | `unit_equippable_masks`: an item of slots 0..4 may be equipped only when its `item_categories` bit is set (`SETARMSTATE@0x4f`..`0xc7`); STATUS, DRAWFIT, DRAWSTATUS |
| `G[0x3c51ec]` | 1 |  | 30 | 14..162, 14 distinct | `unit_element_masks`: three elements each; an item of slot 5 (魔術) may be set only when its `item_elements` bit is set (`SETARMSTATE@0x5b`..`0xb6`); DRAWFIT, DRAWSTATUS |
| `G[0x3c55d4]` | 5 | 0..4 | 42 | 1005..3071, 43 distinct | `unit_initial_equipment`: UNITECH into `roster_equipment` (`UNITECH@0x3d5`..`0x3e0`), SETEN into the slot's `G[0x5b381]` (`SETEN@0x627`..`0x632`) |
| `G[0x3c695c]` | 3 | 0..2 | 13 | 4003..4111, 21 distinct | `unit_initial_spells` (med): items 4003..4111; UNITECH into `roster_spells` (`UNITECH@0x410`..`0x41b`), SETEN into `slot_spells` (`SETEN@0x662`..`0x66d`); INFOEN `@0x1baa` |
| `G[0x3c7514]` | 8 | 0..7 | 232 | 2..811, 261 distinct | `unit_skills`: SETEN into `slot_skills` (`SETEN@0x683`..`0x760`); UNITECH sets their `character_learned_skill_flags` (`UNITECH@0x19e`..`0x1cb`); FIELD, INFOEN |
| `G[0x3c9454]` | 1 |  | 234 | 1..70, 42 distinct | `unit_start_levels`: UNITECH into `character_levels` (`UNITECH@0xed`..`0xfb`); SETEN, GAMESTART, INFOEN, SELSTAGE |
| `G[0x3c983c]` | 1 |  | 234 | 99..99, 1 distinct 99×234 | `unit_level_caps`: ADDEXP, SELSTAGE, SETEN |
| `G[0x3c9c24]` | 1 |  | 204 | 1..1, 1 distinct 1×204 | `unit_auto_level_divisors` (med): SETEN `@0x1ea`, SELSTAGE `@0x240c` |
| `G[0x3ca00c]` | 1 |  | 204 | 8..99, 43 distinct | `unit_exp_level_limits` (low): COMMITBTL `@0x1bc`, `@0x1e0` |
| `G[0x3ca3f4]` | 12 | 0..11 | 234 | -20..760, 153 distinct | `unit_base_stats`: the stat row; UNITECH into `character_stats` (`UNITECH@0x10c`..`0x12c`), SETEN into `slot_stats`; INFOEN |
| `G[0x3cd2d4]` | 12 | 0..11 | 230 | 2..540, 112 distinct | `unit_stat_growth`: hundredths a level (アヴァロ's ＨＰ 150); UNITECH `@0x21a`..`0x26d`, SETEN, ADDEXP |
| `G[0x3d01b4]` | 12 | 0..8 | 30 | 7..99, 40 distinct | `unit_stat_caps`: columns 0..8, for the 30 units who join; UNITECH into `character_stat_caps` (`UNITECH@0x133`..`0x153`) |
| `G[0x3d3094]` | 1 |  | 203 | 10..50, 6 distinct 10×57, 15×72, 20×39, 30×1, 40×29, 50×5 | `unit_exp_rewards`: COMMITBTL, DRAWSTATUS, INFOEN |
| `G[0x3d347c]` | 5 | 0..4 | 197 | 201..2742, 91 distinct | `unit_drop_items`: COMMITBTL `@0x4fd`, `@0x717`; INFOEN |
| `G[0x3d4804]` | 5 | 0..4 | 197 | 1..500, 9 distinct | `unit_drop_chances`: COMMITBTL rolls against it (`@0x6fe`); on joining, a drop of 100 or more gives chance / 100 of the item (`UNITECH@0x48e`..`0x4fd`) |
| `G[0x3d5b8c]` | 10 | 0 | 163 | 8001..8001, 1 distinct 8001×163 | `unit_drop_required_flags`: two a drop, story flag + 1; COMMITBTL keeps a drop only while each is set (`COMMITBTL@0x51b`..`0x58d`); every unit writes 8001 for its first drop |
| `G[0x3d9624]` | 1 |  | 25 | 1..1, 1 distinct 1×25 | `unit_wide_picture_flags` (low): SETCOS into `slot_wide_picture_flags` (`SETCOS@0x18e`..`0x19c`); INFOEN `@0x234d`, `@0x23b8` |
| `G[0x3d9a0c]` | 1 |  | 1 | 7..7, 1 distinct 7×1 | `unit_field_object_types` (low): unit 700 only (`EBINIT@0xfb55`); FIELD `@0xad8`, DRAWOBJ, SELSTAGE, SETMAPTEX, STATUS |
| `G[0x3d9df4]` | 1 |  | 204 | 101..215, 93 distinct | `unit_move_routines`: SETEN into `slot_move_routines` |
| `G[0x3da1dc]` | 1 |  | 204 | 101..215, 93 distinct | `unit_battle_routines`: SETEN into `slot_battle_routines` |
| `G[0x3da5c4]` | 1 |  | 234 | 0..2, 2 distinct 0×233, 2×1 | not decoded: written for every unit, 2 for one; no script reads it |
| `GS[0x14518]` | 1 |  | 234 | アヴァロ / フィア / イオル | `unit_names`: BTL, DRAWCHP, DRAWSTATUS, INFOEN and five more |
| `GS[0x14900]` | 1 |  | 234 | 女神の使徒 / 縁結びの女神 / 城砦料理長 | `unit_titles`: UNITECH copies it into `character_titles` on the first join (`UNITECH@0x2c2`..`0x2d0`); DRAWSTATUS, INFOEN, SHOWGROW |

Three arrays on the grid are read and never written: `unit_character_ids` `G[0x3c1f24]` (UNITECH, SETCH, ADDCOS and 30
more take a unit's character from it, else the unit's own id: `UNITECH@0x2a`..`0x47`; so every character is the unit of
the same id), `unit_exclusive_slot_masks` `G[0x3c4a1c]` (SETARMSTATE tests a slot's bit before an item's wearer list,
`SETARMSTATE@0xe3`, DRAWFIT `@0x32a`; so no slot is restricted) and `unit_drop_excluding_flags` `G[0x3d829c]`
`[1000][5]` (COMMITBTL drops a drop whose story flag + 1 is set, `COMMITBTL@0x595`..`0x5ce`; so none is excluded).

### CNINIT (speakers)

Speakers are units, by the same id: speaker 1 アヴァロ is unit 1. A record writes its CT picture first, when it has one,
then its full name and name forms; so the CT picture gives init_layout's three writes before a layer's first record
(`CNINIT@0x0`, `$1$CNINIT@0x0`, `$2$CNINIT@0x0`), and the full name, which every record writes, leads. The base writes
speakers 1 to 118 (50), `$1$` 21 and `$2$` 53.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x13818d]` | 1 |  | 40 | 15911..33555089, 40 distinct | `speaker_ct_pictures`: CT###.AGF; STAGEREADY sets `G[0x9b4dc + s]` for each speaker 0..99 that has one (`STAGEREADY@0x5cc`..`0x5ef`), TOWN tests it (`TOWN@0x13bf`); what draws the picture is not decoded |
| `GS[0xdc2d]` | 1 |  | 52 | アヴァロ・ルクレール / フィア / イオル | `speaker_full_names`: the plate shows it for form 0 while `speaker_full_name_option` bit 0 is set (`SC0000@0x270dc`..`0x27106`) |
| `GS[0xe015]` | 6 | 0..3 | 52 | アヴァロ / フィア / イオル | `speaker_name_forms`: the plate shows column `speaker_name_form` for forms 0..5, else ？？？？ (`SC0000@0x2710e`..`0x2713d`) |

The name forms: 0 the short name (all 52); 1 a description before the name is known (18: 物静かな猫獣人, 可憐な服の少女 …); 2 another
character's name (12: speaker 1 アヴァロ → ロズリーヌ, 7 ロズリーヌ → アンベル, 14 アンベル → アヴァロ, 3 イオル and 4 ミケユ each other's); 3 speaker
1's 嵐燐結騎. The scenes set form 0 18,971 times, 1 83 times, 2 229 times and 3 four times (SC0040 sets speaker 7 with form
2 at `SC0040@0x354bc`..`0x354c1`). The speakers with a form 2 are the eleven characters that have a 精神入替状態 style (COINIT
below), and 52; so form 2 is likely the name of the mind in the body while two characters' minds are swapped.

### CVINIT (voice settings)

A voice setting is a row of the 設定 voice page: 0 ナレーション, 1 一般男性, 2 一般女性, 3 一般その他, then 4 アヴァロ … 30 アナスタシア in the base,
31 ミクリ (`$1$`) and 32 嵐燐結騎 (`$2$`). Every record writes the name colour first. A setting with a speaker also writes
`voice_settings_by_character` for it (`CVINIT@0xd2` for アヴァロ: 4), keyed by voice character, not by setting: the leader
declares it (`arrays=`), and it is no field of the table.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x138d45]` † | 1 |  | 29 | 4..32, 29 distinct | `voice_settings_by_character`: keyed by voice character, the setting; every scene reads it for the speaker's `speaker_voice_characters`, and takes setting 1, 2 or 3 by `current_speaker_sex` where it is 0 (`SC0000@0x1075`..`0x10cc`) |
| `G[0x13912d]` | 1 |  | 33 | 40191..16777215, 30 distinct | `voice_setting_name_colors`: the default name colour; INIT2 copies it into `voice_name_colors` where that is negative (`INIT2@0x29e`..`0x2e2`), INITCONFIG4 resets them all to it (`INITCONFIG4@0x68`..`0xa1`); CONFIGCV `@0x627` |
| `G[0x139515]` † | 1 |  | 33 | 8000..10000, 4 distinct 8000×2, 8500×1, 9000×2, 10000×28 | `voice_setting_default_volumes`: the default volume; into `voice_volumes` the same way (`INIT2@0x2e5`..`0x329`, `INITCONFIG4@0x2c`..`0x65`); CONFIGCV `@0x63a` |
| `G[0x139900]` | 1 |  | 29 | 1..118, 29 distinct | `voice_setting_speakers`: the speaker the row stands for; CONFIG2 `@0x1123`..`0x1149`, CONFIGCV `@0x879` |
| `G[0x139ce8]` | 1 |  | 33 | 10..1000, 33 distinct | `voice_setting_sort_keys`: CONFIG2 sorts the rows by it (`CONFIG2@0x10cc`) |
| `G[0x13a0d0]` | 1 |  | 33 | 318..16777374, 33 distinct | `voice_setting_sample_voices`: CONFIG2 `@0x106e`, CONFIGCV |
| `G[0x13a4b8]` | 2 | 0..1 | 33 | 17635..33555091, 60 distinct | `voice_setting_pictures`: two pictures; CONFIG2 `@0x10fe`, `@0x146a`, CONFIGCV `@0xaf4` |
| `GS[0xf785]` | 3 | 0..2 | 33 | ナレーション / 一般男性 / 一般女性 | `voice_setting_labels`: 0 the name, 1 an epithet (天縁神の使徒 …), 2 the cast credit, ？？？？ for 0..3; CONFIG2 `@0x16c2`, `@0x1bd6`, CONFIGCV `@0xcad` |
| `GS[0x1033d]` | 1 |  | 3 | 男性のモブキャラ（騎士や雄型モンスタ / 女性のモブキャラ（兵士や雌型モンスタ / 性別を持たないモブキャラ（魔物や機械 | `voice_setting_descriptions`: settings 1..3 only; CONFIG2 `@0x1bea` |

### The ADV page's speaker cells

A scene line sets `speaker_id` `G[0x3b2a]` and `speaker_name_form` `G[0x3b2d]`. Each scene script carries its own copy
of the ADV routines; SC0000's are cited. For the voice (`SC0000@0x104e`..`0x112b`): a negative speaker takes setting 0;
otherwise `current_speaker_sex` `G[0x1398ff]` is the speaker's `unit_sexes` and `current_voice_setting` `G[0x1398fe]`
the setting of its voice character (above). `current_voice_muted` `G[0x1398fd]` is set when the setting's
`voice_mute_switches` `G[0x3741]` entry is 1, or when `G[0x4c09]` is 1, the speaker is male and `G[0xe898]` bit 0 is set
(not decoded further); the voice then plays at the setting's `voice_volumes` `G[0xe8ab]` entry
(`SC0000@0x1181`..`0x11a2`), and the name in the setting's `voice_name_colors` `G[0xec93]` entry (`SC0000@0x2707d`..
`0x270c6`). The plate (`SC0000@0x270d6`..`0x2714a`) puts the name into `speaker_name_plate` `GS[0xcaa]` and its half
length into `speaker_name_half_length` `G[0x3b2c]`. A speaker's first plain line (form 0) sets its `speaker_named_flags`
`G[0x7bb9a]` entry and stores it in the shared profile (`SC0000@0x263d4`..`0x2640a`). INIT2 schedules a pending voice
again after a load at its setting's volume (`INIT2@0x91f`..`0xa1a`).

### COINIT (styles)

A style (スタイル) is a look a character can take, with its own pictures, voices and Live2D model. A record is a character's
style, keyed 30 × character + style (styles 1 to 29), so the leader is the 3,000-cell sort key with `group=30`, and it
declares the pictures and voices (`arrays=`). The base writes 45: style 1 for 28 characters (their own look, with no
pictures: 鍛梁師, 魔術師, 結騎 …, and the races 鳥人 … 死霊 for characters 81 to 90), a second for 13 (魔術師, 人形付魔術師, 魔法天使, 城砦精霊, 精霊
for 1, 2, 7, 9, 13, 20; 精神入替状態 for 3, 4, 5, 6, 8, 14, 18) and a third, 精神入替状態, for 1, 2, 7 and 9. `$1$` writes 21.1
(631) and `$2$` 53.1 (1591).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x3dadb8]` | 1 |  | 47 | 10..30, 3 distinct 10×30, 20×13, 30×4 | `style_sort_keys`: INFOEN sorts a character's 30 by it (`INFOEN@0xe17`..`0xe27`); SETTOOLLIST `@0x33e` |
| `G[0x3db970]` | 1 |  | 6 | 1..1, 1 distinct 1×6 | `style_info_listed`: a style 2 or above with 1 is its own entry of the 情報 book (`INFOEN@0xe59`..`0xe79`, `INFO@0x452`..`0x487`) |
| `G[0x3dc528]` | 15 | 0..14 | 17 | 15949..16482, 134 distinct | `style_pictures`: as `unit_pictures` (CN001B …); SETCOS puts each nonzero one into `slot_pictures`, the unit's where 0 (`SETCOS@0x87`..`0x10b`); DRAWCHP, DRAWFIT, INFOEN and five more |
| `G[0x3e74f0]` | 40 | 0..29 | 13 | 15966..16463, 390 distinct | `style_voices`: as `unit_voices` (AVA0047.XWM …), for the 精神入替状態 styles and 魔法天使, 城砦精霊; SETCOS into `slot_voices`, the unit's where 0 (`SETCOS@0x0`..`0x84`); FELLOWPREPARE, REWARD, STAGECLEAR |
| `G[0x4049b0]` | 1 |  | 10 | 15964..16483, 6 distinct 15964×2, 16015×2, 16202×2, 16317×2, 16398×1, 16483×1 | `style_live2d_models`: BM001B.MOC3 …; when set, SETCOS puts it, the motion and `style_wide_picture_flags` into the slot, else the unit's (`SETCOS@0x10e`..`0x19c`); INFOEN `@0x22bd` |
| `G[0x405568]` | 1 |  | 10 | 15965..16484, 6 distinct 15965×2, 16016×2, 16203×2, 16318×2, 16399×1, 16484×1 | `style_live2d_motions`: BM001B.MOTION3.JSON …; SETCOS `@0x137`, INFOEN `@0x22df` |
| `GS[0x158a1]` | 1 |  | 47 | 鍛梁師 / 魔術師 / 精神入替状態 | `style_names`: FELLOWPREPARE `@0x3272`, INFOEN, SETTOOLLIST, SHOWGROW, SHOWPOP |
| `GS[0x16459]` | 3 | 0..1 | 47 | 【 鍛梁師 】 / 【 魔術師 】 / 【 精神入替状態 】 | `style_labels`: 0 the heading, 1 a description line; FELLOWPREPARE `@0x3ebc`..`0x3ef8` |

`style_wide_picture_flags` `G[0x406120]` `[3000]`, the next column, is read (`SETCOS@0x14e`) and never written.

A character's styles are saved state: `character_styles_owned` `G[0x9b478]` `[100]` has bit s for style s; ADDCOS (for
`current_character_id` and `style_in_play` `G[0x3dadb7]`) sets it, sets each roster entry of the character to the new
style in `roster_styles` `G[0x81794]` `[100]` the first time, and ORs the bits into `style_seen_flags` `G[0x801ea]`
`[100]` in the shared profile (`ADDCOS@0x28`..`0x104`). CHANGECOS takes a style below 2 as style 0, the unit's own look
(`CHANGECOS@0x2f`..`0x53`). SETCH puts a roster entry's style into `style_in_play` and runs SETCOS
(`SETCH@0x4b`..`0x57`), which builds the battle slot's voices, pictures and Live2D files from the style and the unit.

### DUINIT (bonds)

A bond (天縁の絆 and its kind) is a pair a battle slot and its partner can form, with five levels (Ⅰ to Ⅴ). A record is a
bond, ids 1 to 34 for pairs of units and 301 to 307 for pairs of one element. Each record writes its pair first,
`bond_character_pairs` or `bond_element_pairs`, so the leader is the one with the other as `also=`, at stride 2; it
declares the level stats (`arrays=`), which the inference splits otherwise. The base writes bonds 1 to 29 and 301 to 307
(大地, 流水, 業火, 雷雲, 光輝, 闇界 の盟 for elements 2 to 7, 鉄の結束 for 1), `$1$` 30 and 31, `$2$` 32 to 34.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x4a02fa]` | 2 | 0..1 | 34 | 1..53, 20 distinct | `bond_character_pairs`: two unit ids, in either order (1 and 2 for 天縁の絆); CALCREVISE matches the slot's unit and its partner's (`CALCREVISE@0x4e8`..`0x502`, `@0xd86`..`0xe06`) |
| `G[0x4a061a]` | 2 | 0..1 | 7 | 1..7, 7 distinct | `bond_element_pairs`: two elements, for the bonds whose unit pair is 0; matched against the slots' `slot_elements` (`CALCREVISE@0x507`..`0x521`, `@0xe09`..`0xe6d`) |
| `G[0x4a093a]` | 1 |  | 41 | 10..3070, 41 distinct | `bond_sort_keys`: CALCREVISE tries the 400 bonds in this order and takes the first that matches (`CALCREVISE@0x526`..`0x55b`) |
| `G[0x4a0aca]` | 5 | 0..3 | 41 | 25..240, 8 distinct | `bond_level_points`: the bond points each level needs (30, 60, 120, 240 for the unit pairs, 25 … 100 for the elements); CALCREVISE raises the level while `bond_points` reach them (`CALCREVISE@0x58d`..`0x5eb`); ADDEXP |
| `G[0x4a129a]` | 45 | 0..44 | 41 | 1..15, 9 distinct | `bond_level_stats`: nine stat columns (0..8) a level, 9 × level + column, added to `slot_stats` (`CALCREVISE@0x5fd`..`0x63a`) |
| `G[0x4a58ea]` | 5 | 0..4 | 11 | 5..15, 3 distinct 5×22, 10×22, 15×11 | `bond_level_critical_bonuses`: 痛打 (the descriptions name it), added to `slot_critical_bonuses` (`CALCREVISE@0x644`..`0x65d`) |
| `G[0x4a60ba]` | 5 | 0..4 | 12 | 2..10, 5 distinct 2×12, 4×12, 6×12, 8×12, 10×12 | `bond_level_activation_bonuses`: 発動率, added to `slot_activation_bonuses` (`CALCREVISE@0x664`..`0x67d`) |
| `G[0x4a688a]` | 15 | 0..14 | 41 | 2..988, 168 distinct | `bond_level_skills`: three skills a level, 3 × level + k; CALCREVISE puts each into the slot's skills from column 12 on (`CALCREVISE@0x698`..`0x6de`) |
| `GS[0x1ff09]` | 5 | 0..4 | 41 | 天縁の絆Ⅰ / 師弟の絆Ⅰ / 父娘の絆Ⅰ | `bond_names`: a level's name; DRAWDUO `@0x80`, FELLOWDECK, FELLOWUNION, SHOWRANKUP |
| `GS[0x206d9]` | 5 | 0..4 | 41 | 天縁の絆で『命中』が5、『攻撃』『発 / 師弟の絆で『物攻』『物防』が2、『痛 / 父娘の絆で『防御』『発動率』が2上昇 | `bond_descriptions`: a level's text; DRAWDUO, DRAWTIP |

CALCREVISE builds a battle slot's bond each time it works out the slot (`CALCREVISE@0x4d3`..`0x6ef`): when the slot's
flags `G[0x5b31d]` have bit 4 or 5, it pairs the slot with its partner `G[0x757d1 + slot]`, finds the first matching
bond, reads its points from `bond_points` `G[0x7ba0a]` `[400]` while the slot is on side 1 (`G[0x758fd + slot]`), else
takes 0 (saved; ADDEXP adds to them, `ADDEXP@0x6bc`..`0x6ca`), works out the level into `G[0x4a02f8]`, applies that
level's stats, bonuses and skills, and keeps the bond in `slot_bond_ids` `G[0x5c8fd]`. `slot_critical_bonuses` is held
between −99 and 200 (`CALCREVISE@0xd2d`..`0xd76`). A slot paired with its partner is what "Items, skills and the battle"
calls a union, and `bond_points` its union experience, which ADDEXP raises with each award (`ADDEXP@0x2dd`..`0x454`).

### CCINIT (class change rules) and CALCCC

CCINIT is code, as in amayui: CALCCC, which ADDEXP and UNITECH run (`ADDEXP@0xa5a`, `UNITECH@0x2d5`), for
`current_character_id`, zeroes the class change block, runs every slot of `ccinit_chain_script_ids`
(`CALCCC@0x0`..`0x4b`) and applies the block when a rule fired (`class_change_title_level` nonzero, `CALCCC@0x51`). The
block lies on EBINIT's grid after `G[0x3da5c4]`:

| cell | type | what a rule does to it | what CALCCC does with it |
|---|---|---|---|
| `class_change_title_level` `G[0x3da9ac]` | int | sets the rule's level when it beats the level so far | runs the rest only when it is nonzero |
| `class_change_title_out` `GS[0x158a0]` | string | sets the title with the level | writes it to `character_titles` (`CALCCC@0x369`..`0x370`) |
| `class_change_resistance_deltas` `G[0x3da9ad]` | int[8] | adds | adds to `character_resistances` (`CALCCC@0x25f`..`0x28a`) |
| `class_change_stat_deltas` `G[0x3da9b5]` | int[12] | adds | adds to `character_stats`, then holds each stat at its cap (`CALCCC@0x136`..`0x153`, `@0x224`..`0x248`) |
| `class_change_stat_cap_deltas` `G[0x3da9c2]` | int[12] | adds | adds to `character_stat_caps`, held at `stat_bounds` (`CALCCC@0x15a`..`0x1b8`) |
| `class_change_skill_learn_flags` `G[0x3da9cf]` | int[1000] | sets 1 | sets `character_learned_skill_flags`; when a roster entry is a unit of the character and `G[0x13ac91]` and `G[0x64af0b]` are 0, also `skill_known_flags` `G[0x7fe02 + skill]` and its linked skills' from `G[0x48b5f3]` `[1000][5]`, kept in the shared profile (`CALCCC@0x2a3`..`0x360`) |

The stat rows are 13 cells apart (`G[0x3da9b5]`, `G[0x3da9c2]`, `G[0x3da9cf]`) but CALCCC clears and adds 12
(`CALCCC@0x5`..`0xa`), so the 13th cell of each, amayui's ＦＳ, is unused. There is no party cost delta and no skill slot
replacement. Before applying, CALCCC keeps the old title (`class_change_previous_title` `GS[0x1412f]`), level, stats and
skill flags (`class_change_previous_level` `G[0x3b2513]`, `class_change_previous_stats` `G[0x3b2514]` `[12]`,
`class_change_previous_skill_flags` `G[0x3b2520]` `[1000]`, `CALCCC@0x58`..`0x97`).

A rule names a character and a column of `character_class_change_state` `G[0xe676b]` `[100][20]` and fires once, when
bit 0 of that cell is clear and `character_levels` has reached its level; it sets bit 0, takes the title when its level
beats the level so far, and adds its deltas (アヴァロ column 1 at 15 城砦団長, `CCINIT@0x0`..`0x125`). Every rule is a level
rule, at 15, 30, 50 or 99. The base has 62: characters 1 to 10, 13, 14 and 18 four each (columns 1 to 4), 15, 16, 17, 20
and 35 two each (columns 1 and 2); `$1$` four (21), `$2$` two (53, at 50 and 99). A character's id is its unit's. The
registry names the output block as the one-record table `class_change`, as amayui's does.

### CSINIT (scene picture groups)

CSINIT is a chain of comparisons on the picture a scene asks for, `G[0xecfd7]`. Pictures come in groups: a group's first
picture is a whole body (CS001AAA.AGF), the others faces drawn on it. For the body, CSINIT sets `scene_picture_body`
`G[0xfef4b]` to it and `scene_picture_face` `G[0xfef4c]` to 0; for a face, the body to the group's body, the face to the
face and `scene_picture_face_x`, `scene_picture_face_y` `G[0xfef4d]`, `G[0xfef4e]` to where the face goes
(`CSINIT@0xca`..`0xf9` for the first group, at 570, 112). The base names 152 groups with 1,738 pictures, `$1$` one
(CS021) with 10; `$2$CSINIT` is empty. Each walker runs the chain's slots while the body is 0 ("Hook chains" in "Boot"
lists them): the picture routine each of 123 scene scripts and DEBUGADV carry (`$1$SC0200@0xa9e4`..`0xaa4e`), SETPOLYGON
(`SETPOLYGON@0x179`..`0x1fa`) and INIT2's load restore for picture slots 2 to 10 (`INIT2@0x78f`..`0x815`), which keep a
face in the slot's `G[0xe858 + slot]` and show the body, INIT2 drawing the face on it (`INIT2@0x817`..`0x833`); and
READCS, which loads the picture into the texture `G[0xeff5f]` with the face drawn on it (`READCS@0x0`..`0xa6`), for
DRAWCHP, DRAWSTATUS, INFOCH, CGMODE, ROOM, SHOP and four more.

### SETL2DMOC (the Live2D models)

SETL2DMOC is a chain of comparisons: for `live2d_model_file_arg` `G[0xeff5d]` equal to a model file, it loads that
`.MOC3` into slot `live2d_slot_arg` `G[0xeff5e]` (op `0x341`) and its textures (op `0x345`), then exits
(`SETL2DMOC@0x0`..`0x1a` for BM744A.MOC3 with BM744A01.PNG). The base names 214 models with 227 textures, `$1$` 7 with
7, `$2$` 10 with 10: 231 models. Of these, 224 are the files `unit_live2d_models` names (every one it names has a
branch), six are the styles' (BM001B, BM002B, BM007B, BM013B, BM019B, BM020B) and one, BM009A, no table names (unit 9's
model is BM019A). The walkers are BTL, for a slot's `slot_live2d_models` while the Live2D option `G[0xe893]` is 0, then
loading `slot_live2d_motions` (`BTL@0x20df`..`0x2165`), and INFOEN (`INFOEN@0x2c68`..`0x2ca4`). The Live2D ops
themselves are in [the engine notes](engine-re.md).

### The characters' state

The tables feed saved per-character, roster and per-slot state, indexed by `current_character_id` `G[0x4afec6]`
(characters below 100), `current_battle_slot` `G[0x3b2909]` (0 to 49) and `current_unit_id` `G[0x3b290b]`:

- **Joining** (UNITECH): it adds the units of `join_unit_ids` `G[0x4afea3]` `[8]`, `join_count` `G[0x4afec3]` of them,
  each with its mode `join_modes` `G[0x4afeab]` and level `join_levels` `G[0x4afeb3]` (`UNITECH@0x10`..`0x64`). INITGAME
  puts units 1 and 2 through it (`INITGAME@0x22`..`0x65`). A character id outside 1..99 is refused
  (`UNITECH@0x6d`..`0xa4`).
- **On the first join** (`character_levels` 0, `UNITECH@0xd8`..`0x2d5`): `character_levels` `G[0x81be0]` `[100]` from
  `unit_start_levels`, `character_exp` `G[0x81c44]` to 0, `character_stats` `G[0x81fc8]` `[100][12]`,
  `character_stat_caps` `G[0x82478]` `[100][12]` and `character_resistances` `G[0x81ca8]` `[100][8]` from the unit's
  rows, `character_learned_skill_flags` `G[0x82dd8]` `[100][1000]` from `unit_skills`; when `join_levels` is higher, the
  growth of the levels between (twice the hundredths a level), the remainders kept in `character_stat_remainders`
  `G[0x82928]` `[100][12]`, each stat held at `stat_bounds`; then `character_titles` `GS[0xbe1]` from `unit_titles`, and
  CALCCC.
- **The roster** (`UNITECH@0x2e5`..`0x6d3`): a free entry 1..99 of `roster_unit_ids` `G[0x81280]` gets the unit, its
  `roster_flags` `G[0x817f8]` (bit 0 set, bit 2 cleared, bits 1 and 8 by the mode: `UNITECH@0x515`..`0x55e`,
  `@0x650`..`0x680`), `roster_equipment` `G[0x812e4]` `[100][5]` from `unit_initial_equipment`, `roster_spells`
  `G[0x814d8]` `[100][3]` from `unit_initial_spells` and `roster_skills` `G[0x81604]` `[100][4]`. A unit that comes back
  gives its listed items to the inventory instead (ADDITEM, `UNITECH@0x563`..`0x647`). CALCCC walks the entries whose
  bit 0 is set to see whether one is a unit of the character (`CALCCC@0xa3`..`0x116`).
- **A class change** adds to them (CALCCC above); `character_class_change_state` `G[0xe676b]` `[100][20]` keeps which
  rules fired.
- **A battle slot** (SETEN, for `current_battle_slot`): `slot_unit_ids` `G[0x5b255]` `[50]` gives the unit,
  `slot_stage_enemies` `G[0x5b2b9]` `[50]` a record (into `current_slot_stage_enemy` `G[0x3b290a]`): SETCH puts a party
  unit's roster entry there (`SETCH@0x3f`..`0x46`), and SETEN, when it is nonzero, reads the stage enemy arrays by it
  (`SETEN@0x54`..`0xb7`; how the two are told apart is not decoded); `slot_union_partners` `G[0x757d1]` pairs a union;
  then `slot_move_routines` `G[0x77d51]` and `slot_battle_routines` `G[0x77e7d]` `[50][3]`, `slot_voices` `G[0xe770b]`
  `[50][40]`, `slot_pictures` `G[0x5abb1]` `[50][15]`, `slot_live2d_models` `G[0x5b18d]` and `slot_live2d_motions`
  `G[0x5b1f1]` `[50]`, `slot_wide_picture_flags` `G[0x7576d]` `[50]`, `slot_stats` `G[0x5bda9]` `[50][12]`,
  `slot_levels` `G[0x5b6a1]` `[50]`, `slot_resistances` `G[0x5b769]` `[50][8]`, the equipment `G[0x5b381]` `[50][5]`,
  `slot_spells` `G[0x5b575]` `[50][3]` and `slot_skills` `G[0x5c961]` `[50][19]` (`SETEN@0x0`..`0x7be`). SETEN raises a
  stage enemy's stats on the hard setting (`G[0xe872]` 2, `SETEN@0x47c`..`0x566`). SETCH then applies the entry's style
  through SETCOS (COINIT above), and CALCREVISE adds the spells' skills (`item_skills`, into skill columns 9..11,
  `CALCREVISE@0x488`..`0x4d0`), the element and the bond.

### What is saved

- **No table here is saved.** Every array of EBINIT, CNINIT, CVINIT, COINIT and DUINIT, the class change block and its
  snapshot, and the Live2D and join arguments lie above the prefix; INIT2 rebuilds the five tables after the restore on
  a load, so a patched table reaches old saves where the game reads it directly: names, pictures, voices, Live2D files,
  drops, rewards, the voice page, the speakers' names and voices, styles' looks, bonds.
- **Copied into saved state, so a patch reaches only what is copied later:** a character's starting level, base stats,
  stat caps, resistances, skills and title are copied on the first join (UNITECH) and changed by class changes; a roster
  entry's equipment, spells and skills when it is made; a battle slot's unit, routines, voices, pictures, Live2D files,
  stats, level, resistances, equipment, spells and skills when SETEN builds it, and the style's when SETCOS runs. A bond
  is worked out again each time CALCREVISE runs, so a patched bond reaches old saves. CCINIT's rules are code, rerun
  each time, but a fired rule is remembered in `character_class_change_state` and does not fire again.
- **Saved:** `speaker_id`, `speaker_name_form`, `speaker_name_half_length`, `bond_points`, `character_styles_owned`,
  `roster_styles` and the per-character, roster and per-slot arrays above, `character_titles` among the strings.
  `speaker_name_plate` `GS[0xcaa]` is the first string above the prefix, so it is not.
- **Kept in the shared profile:** `speaker_named_flags` (`SC0000@0x2640a`), `style_seen_flags` (`ADDCOS@0x104`), the
  skill flags CALCCC and UNITECH store (`skill_known_flags` `G[0x7fe02]`, `CALCCC@0x305`, `UNITECH@0x76b`), and the
  voice options `voice_mute_switches`, `voice_volumes` and `voice_name_colors` ("INIT2" in "Boot").

## Items, skills and the battle

Six boot tables describe what a unit carries and how a battle runs, and one script fills a battle animation's parts on
demand. INIT2 calls them in this order: AFINIT `INIT2@0x169`, ITINIT `@0x172`, SKINIT `@0x175`, ILINIT `@0x178`,
RTINIT `@0x187` and BTANINIT2 `@0x1c9`; IMINIT `@0x163` (an item's growth levels) belongs to "The town" (see there).
INIT2 puts BTANINIT in the first slot of the BTANINIT chain, `btaninit_chain_script_ids` `G[0x64ada9]` (`INIT2@0x203`),
and BTL calls the chain's 32 slots for each animation (`BTL@0x495e`..`0x4993`; see "Boot", hook chains). Each append has
a fragment of every table; what each adds is under its table. Of the twelve fragments these write nothing: `$1$AFINIT`,
`$2$AFINIT`, `$1$ILINIT` and `$2$ILINIT`. Against amayui, labyrinth has no OFINIT (equipment links) and no LKINIT
(formations); COINIT and DUINIT, which INIT2 calls between ILINIT and RTINIT, are described elsewhere.

All of these tables lie above the saved prefix (integers from `G[0xecfc3]`, strings from `GS[0xcaa]`), so a save keeps
none of their cells and INIT2 rebuilds them at every boot and every load. What a save keeps is what the consumers copy
below the prefix; it is listed at the end ("What is saved").

Four column orders recur. A stat row has 12 columns, one fewer than amayui's: there is no ＣＰ. The labels are drawn
from a picture, not from strings; the order follows from USEITEM, which maps each growth item onto a column
(`USEITEM@0x49`..`0x107`: 281 木星石, "最大ＨＰ", onto 9, 282 onto 10, 283 onto 11, 284 onto 2, 285 onto 3, 286 onto 6,
287 onto 4, 288 onto 5, 289 onto 7), and from the skill and condition lines (防御 "回避+10 物防&魔防+3" writes columns 1,
3 and 5; 精神統一 "命中+10" column 0; 詠唱妨害 "魔法攻撃速度-10" column 6; 麻痺 lowers column 8): 0 命中, 1 回避,
2 物攻, 3 物防, 4 魔攻, 5 魔防, 6 敏捷, 7 運, 8 移動, 9 ＨＰ, 10 ＳＰ, 11 ＦＳ. The registry names them in OME's words, as
amayui's does: `accuracy`, `evasion`, `physical_attack`, `physical_defense`, `magic_attack`, `magic_defense`, `agility`,
`luck`, `movement`, `max_hp`, `max_sp`, `max_fs`. INIT2's `stat_bounds` `G[0x3b1a67]` (100 for each column but 999 for
ＨＰ) and `stat_minimums` `G[0x3b1a7f]` have the same 12 columns (see "Boot"). An element row has 8 columns, the element
ids 0 to 7 of INIT2's `element_names` `GS[0x20ebd]` (`INIT2@0xaf`..`0xd2`): 無属 物理 地脈 冷却 火炎 電撃 神聖 暗黒; the
item, unit and skill screens draw them (DRAWSTATUS `@0x19aa`, FELLOWUNION `@0x1932`, INFOIT `@0x17d8`, INFOSK
`@0x15d9`). A condition row has 30 columns, the condition ids of ILINIT. A recovery row has 3 columns: ＨＰ, ＳＰ, ＦＳ.

### AFINIT (races, affinity scale, item and skill categories)

No leader: AFINIT writes six short lists and one grid, each by its own id, cell by cell: 181 integer and 69 string
cells, all in the base layer.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x20ea9]` | 1 |  | 1..15 | 人間 / 亜人 / 一般 / … / 神格 | `race_names`: the race's name (DRAWSTATUS `@0x1a4a`, INFOEN `@0x1a80`, `@0x257b`). |
| `GS[0x20ec5]` | 1 |  | 0..11 | 激弱 / 強弱 / 弱点 / 軽弱 / 微弱 / －－ / 微減 / 軽減 / 強減 / 激減 / 無効 / 吸収 | `affinity_level_names`: an affinity level's name, drawn beside an element (DRAWSTATUS `@0x1ace`, INFOEN `@0x1c64`). |
| `G[0x4a7ffa]` | 1 |  | 0..11 | 150 140 130 120 110 100 90 75 50 25 0 −100 | `affinity_level_percents`: the damage percent of that level (CALCBTPARAM `@0xa75`, BTRTN `@0x2cf`, SELACT `@0x244c`, SETMVWORK `@0x1d3`, nine RTN_M providers). |
| `G[0x4a8006]` | 10 | 1..7 | 1..15 | 0, 10, 25, 100 | `race_condition_percents`: the race's percent for a condition group, `10 × race + group` (the group is ILINIT's `condition_groups`); ADDILLSUB and CALCILL read it (`ADDILLSUB@0x1a`, `CALCILL@0x90`). Copied inline row by row (`AFINIT@0xc5`..). Races 1 to 5 and 9 have 25 on groups 1 to 4 and 6 and 100 on 5 and 7; races 6 to 8 have 10 where those have 25; race 10 has 0 on group 1; races 11 to 13 have 25 on one group only (3, 6 and 1) and 100 on 7; races 14 and 15 only 100 on group 7. |
| `GS[0x20ed1]` | 1 |  | 0..27 | 基本 重要 消費 成長 素材 磨石 玄磨 装飾 軽装 中装 重装 軽靴 重靴 小盾 大盾 拳 杖 機杖 弓 斬包 薙刀 双盾 人形 機銃 槍 投擲 結晶 精装 | `item_category_names`: the item category's name (INFOIT `@0x1765`, `@0x2833`; FIELD `@0xa5eb`). |
| `G[0x4a80d8]` | 1 |  | 0..27 | 21..48 | `item_category_icons`: a frame per item category, its icon (DRAWSTATUS `@0x947`, MART `@0x1e4a`, PAWN `@0x1fc4`, ALCHEMY, FURNACE, IMPROVE and nine more); med. |
| `G[0x4a8100]` | 1 |  | 6..27 | 1 .. 1048576 | `item_category_slot_masks`: the equipment slot a category takes, bit `4 × slot`. SETSLOT puts the item in the first slot `k` of 0 to 5 whose bit `4 × k` is set (`SETSLOT@0x29`..`0x5f`), into `G[0x13ac9e]`; SETARMSTATE offers only items of a category with a mask (`SETARMSTATE@0x84`..`0x92`); CALCSCOPE `@0x31e`, INFO `@0x501` and INFOIT `@0xc8d` read it too. Weapons (拳 to 投擲) and 結晶 have 1 (slot 0), the shields 16 (slot 1), the three armours and 精装 256 (slot 2), the boots 4096 (slot 3), 装飾 65536 (slot 4) and 玄磨 1048576 (slot 5, new against amayui: SETARMSTATE tests the item's element instead of its category for it, `SETARMSTATE@0xa1`..`0xb6`). |
| `GS[0x20ef9]` | 1 |  | 1..14 | 移動 行動 特殊 戦闘 必殺 魔術 回復 支援 範必 範魔 範回 範支 常時 援護 | `skill_category_names`: the skill category's name (INFOSK `@0x1582`, `@0x25c8`). 援護 (援護攻撃, 援護防御) is new against amayui. |
| `G[0x4a8150]` | 1 |  | 1..14 | 71..84 | `skill_category_icons`: a frame per skill category, its icon (DRAWSTATUS `@0xdb5`, DRAWARM `@0x567`, DRAWART `@0x58a`, SELACT `@0x173e`, SELBOMB `@0x163f`, SHOWGROW `@0x798`, FELLOWUNION, SHOWPOP, SHOWRANKUP, FELLOWPREPARE). |

INIT2 writes the element names and two more lists these screens read (INIT2's own cells; the parent's "Boot" names the
rest of INIT2's constants):

- `element_names` `GS[0x20ebd + element]`, 0 to 7, above.
- `skill_area_shape_pictures` `G[0x4a80ce + shape]`, shapes 1 to 5: SO038E.AGF, SO038D, SO038C, SO038B and SO038A
  (`INIT2@0xd7`..`0xeb`). INFOSK draws the picture of the skill's `skill_area_shapes` (`INFOSK@0x14e0`..`0x1503`).
- `item_category_tabs` `G[0x64ac21 + category]` (`INIT2`'s inline copy into categories 1 to 27), `rarity_labels`
  `GS[0x20f21]`..`GS[0x20f25]` (Ｃ ＵＣ Ｒ ＳＲ ＵＲ; no reader at those cells) and `sex_labels` `GS[0x20f28]`.. are
  described under "Boot".

### ITINIT (items)

Leader `GS[0x18781]`, the name, capacity 5000 (amayui's is 4000). 531 items, ids 1 to 4125: 463 in the base layer, 34
from `$1$ITINIT` (1021, 1071..1074, 1121, 1171, 1221, 1271, 1321, 1371, 1421, 1471, 1521, 1571, 1911, 2021, 2022, 2121,
2221, 2321, 2322, 2421, 2521, 2522, 2621, 2761..2765, 3069..3071) and 34 from `$2$ITINIT` (41, 1022, 1023, 1075..1077,
1122, 1172..1174, 1222, 1272, 1322, 1372, 1422, 1472, 1522, 1572, 1912, 2023, 2122, 2222, 2323, 2324, 2422, 2523, 2524,
2622, 2766..2768, 3073..3075). No fragment writes a base id. The ids fall in blocks by category:

| category | ids |
|---|---|
| 0 基本 | 3001..3039, 3041..3069, 3072..3075 (72; 3001 素手, the bare-handed attack) |
| 1 重要 | 1..30, 41 (keys and key items) |
| 2 消費 | 201..218 |
| 3 成長 | 281..289 (the growth items USEITEM maps onto stat columns) |
| 4 素材 | 401..408, 411..418, 421..428, 431..438 |
| 5 磨石 | 301..308 |
| 6 玄磨 | 4001..4125 in blocks of five or six (66) |
| 7 装飾 | 2701..2751, 2761..2768, 3071 |
| 8 to 14 (the armours, boots and shields) | 2001.., 2101.., 2201.., 2301.., 2401.., 2501.., 2601.., each with its appended ids |
| 15 to 26 (the weapons and 結晶) | 1001.., 1051.., 1100.., 1151.., 1201.., 1251.., 1401.. (双盾), 1351.. (人形), 1301.. (機銃), 1451.., 1501.., 1551.. |
| 27 精装 | 1901..1906, 1911, 1912 |

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x406cda]` | 1 |  | 531 | 10..76050, 531 distinct | `item_sort_keys`: the list order; the item screens sort the ids by it (INFOIT `@0xc29`, ALCHEMY `@0xd66`, FURNACE `@0xd61`, IMPROVE `@0xd6f`, MART `@0xb4a`, PAWN `@0xa93`, REWARD, SELSTAGE, SETTOOLLIST). |
| `G[0x408062]` | 1 |  | 531 | 0..4, 5 distinct 0×223, 1×67, 2×79, 3×92, 4×70 | `item_ranks`: the rank 0..4. DIG compares it with the dig level (`DIG@0x118`), REWARD with 4 and 5 (`REWARD@0x8ab`, `@0x121d`), SELSTAGE with a stage's level (`SELSTAGE@0x2b65`). |
| `G[0x4093ea]` | 1 |  | 531 | 0..27, 28 distinct | `item_categories`: the category 0..27 (`item_category_names`; 101 reads in 32 scripts). ADDITEM gives nothing of category 0 (`ADDITEM@0x1`..`0xf`). |
| `G[0x40a772]` | 1 |  | 457 | 1..1, 1 distinct 1×457 | `item_book_flags`: 1 when the item has a book entry (INFO `@0x4ec`, INFOIT `@0xc5b`, SETTOOLLIST `@0x1d4`); SETSLOT gives an item without it no slot (`SETSLOT@0xc`). |
| `G[0x40bafa]` | 1 |  | 27 | 1..1, 1 distinct 1×27 | `item_not_carried_flags`: 1 on the 27 key items 4..30 (the 鍵珠, the 魔神女王's three and twelve materials) that a new game from a cleared one does not carry over (`GAMESTART@0xe62`..`0xf1a`, below). |
| `G[0x40ce82]` | 1 |  | 65 | 1..1, 1 distinct 1×65 | `item_least_ranges`: the weapon's least range (CALCARM `@0x46` into `G[0x3b24f6]`, CALCSCOPE `@0x40`, BTL `@0x266`, INFOIT `@0x2646`). Ranges are stored one above what a line shows, as SKINIT's (skill 312: 2 and 5 for "射程1-4"). |
| `G[0x40e20a]` | 1 |  | 65 | 2..4, 3 distinct 2×36, 3×23, 4×6 | `item_greatest_ranges`: the weapon's greatest range (CALCARM `@0x52` into `G[0x3b24f7]`, CALCSCOPE `@0x4c`, BTL `@0x274`, SELACT `@0x1803`, INFOIT `@0x2611`). |
| `G[0x40f592]` | 1 |  | 237 | 1..7, 7 distinct | `item_elements`: the attack's element 1..7, an `element_names` id (47 reads in 31 scripts; BTRTN takes it as the element of an attack without a skill element, `BTRTN@0x29c`..`0x2b3`). |
| `G[0x41091a]` | 8 | 1..7 | 42 | -1..3, 4 distinct -1×18, 1×69, 2×14, 3×6 | `item_affinity_changes`: an affinity change per element, in levels (CALCARM `@0x0` into `G[0x3b24e0]`.., INFOIT `@0x2680`). |
| `G[0x41a55a]` | 5 | 0 | 41 | 1..53, 20 distinct | `item_wearers`: the characters who may equip it, from column 0; a nonempty list lets only those equip it (`SETARMSTATE@0x100`..`0x154`; DRAWFIT `@0x33f`, SETUSABLE `@0xe7`). |
| `G[0x421a8a]` | 1 |  | 4 | 4..4, 1 distinct 4×4 | `item_outfit_masks`: a mask over the value of the unit's `G[0x138575 + unit]`; SETARMSTATE refuses a nonzero mask's item when that bit is clear (`SETARMSTATE@0x210`..`0x248`; DRAWFIT `@0x42c`). Only 2007, 2307, 2507 and 2716 (the エウシュリ items) have it (med). |
| `G[0x42419a]` | 30 | 1..25 | 91 | -5..5, 5 distinct -5×8, 1×64, 2×9, 3×7, 5×18 | `item_attack_conditions`: the level of each condition an attack or a use gives (CALCDMG `@0x11f8`, USEITEM `@0x467`, INFOIT `@0x183a`); −5 takes the condition off. |
| `G[0x448b8a]` | 30 | 13..17 | 36 | 1..5, 4 distinct 1×21, 2×3, 3×43, 5×1 | `item_worn_conditions`: the level of each condition its wearer has, only 恐怖 and the four of 再生 to 高揚 (EQUIP `@0xd9`, CALCREVISE `@0x370`, INFOIT `@0x18fc`). |
| `G[0x46d57a]` | 1 |  | 202 | 5..814, 119 distinct | `item_skills`: the skill it gives; 66 of the 202 are the 玄磨 stones, whose skill is the spell they hold (CALCARM `@0x3a` into `G[0x3b24f5]`, CALCREVISE `@0x4ad`, DRAWTIP `@0x2c`, FURNACE, INFOIT; ADDITEM marks it known, `ADDITEM@0x169`). |
| `G[0x46e902]` | 12 | 0..11 | 329 | -20..200, 64 distinct | `item_stats`: the stat row (CALCARM `@0x17` into `G[0x3b24e8]`.., INFOIT `@0x1a75`). |
| `G[0x47d362]` | 1 |  | 79 | -50..30, 11 distinct | `item_extra_bonuses`: one more bonus beside the stat row (CALCARM `@0x2e` into `G[0x3b24f4]`, INFOIT `@0x1f76`). The 玄磨 lines call it 痛打 (4001 ルン: "痛打-10"), the critical bonus. |
| `G[0x47e6ea]` | 3 | 0..2 | 13 | -3..999, 6 distinct -3×1, 10×3, 30×3, 100×3, 500×1, 999×6 | `item_recoveries`: the ＨＰ, ＳＰ and ＦＳ a use restores, on 201..212 (USEITEM `@0x27c`, INFOIT `@0x1d51`, CALCSCOPE `@0x363`); 2422 ジェットブーツ has −3 ＳＰ. |
| `G[0x48350a]` | 1 |  | 220 | 4..209, 128 distinct | `item_battle_animations`: the weapon's battle animation, into `battle_animation_in_play` when the skill has none (`CALCDMG@0xe9`..`0x10d`). |
| `G[0x484892]` | 3 | 0..1 | 425 | 5..58000, 132 distinct | `item_prices`: column 1 what it sells for (ADDITEM `@0x86`, ADDSTOCK `@0x3b`, PAWN `@0x9a3`); column 0 is twice column 1 on every priced item, likely the price (no reader of column 0 by this base was found). |
| `GS[0x18781]` | 1 |  | 531 | 青銅の魔鍵 / 白銀の魔鍵 / 黄金の魔鍵 | `item_names`: the item's name, the leader. |
| `GS[0x19b09]` | 1 |  | 175 | 攻撃時『炎症Ⅰ』付与 / 攻撃時『麻痺Ⅰ』付与 / 自身に『再生Ⅰ』付与 | `item_short_lines`: a short line; no script reads it by this base. |
| `GS[0x1ae91]` | 3 | 0..2 | 531 | 【 青銅の魔鍵 】 / 【 白銀の魔鍵 】 / 【 黄金の魔鍵 】 | `item_book_texts`: the book's title line, description and a third line (166 items: the 玄磨 stones' cost), read by column (INFOIT `@0x1a0a`, ALCHEMY `@0x2d95`, DRAWARM `@0x35c`, FELLOWPREPARE `@0x3f45`, IMPROVE, MART). |

Read and never written: `G[0x420702]`, which SETARMSTATE tests as a mask over the unit's race `G[0x3c1754 + unit]`
(`SETARMSTATE@0x1d3`..`0x20b`; amayui's `item_race_masks`), and `G[0x482182]` (USEITEM `@0x2ae`, three reads).

The item in work is `item_in_work` `G[0x406cd8]` (249 reads; ADDITEM, USEITEM, DRAWTIP, the shops) and its count
`item_count_in_work` `G[0x406cd9]`.

CALCARM works out an equipped item's figures from `G[0x3b24de]` (the item) and its growth level `G[0x3b24df]`: the
affinity row into `G[0x3b24e0]`..`G[0x3b24e7]`, the stat row into `G[0x3b24e8]`..`G[0x3b24f3]`, the extra bonus into
`G[0x3b24f4]`, the skill into `G[0x3b24f5]`, the ranges into `G[0x3b24f6]` and `G[0x3b24f7]` (`CALCARM@0x0`..`0x52`),
and adds IMINIT's rows for the growth level (see "The town").

ADDITEM (`ADDITEM@0x0`..`0x254`) gives `item_count_in_work` of `item_in_work`:

1. Nothing for category 0 (`@0x1`..`0xf`).
2. The stock `item_stock` `G[0x9b5a4 + item]` rises by the count; a negative stock becomes 0. The cap is 1 for category
   1 and 99 otherwise; what passes the cap is sold at `item_prices` column 1 into `money` `G[0x80637]` (kept to 0 ..
   999,999,999) and added to `G[0x9dcb4 + item]`, kept to 0..99 (`@0x16`..`0x126`, `@0x25e`).
3. It sets `item_obtained_flags` `G[0x9c92c + item]` to 1 (`@0x12b`).
4. When `G[0x13ac91]` and `G[0x64af0b]` are 0, it sets `item_known_flags` `G[0x7ea7a + item]`, the item's skill in
   `skill_known_flags` `G[0x7fe02 + skill]` and that skill's `skill_bundled_skills` the same way, each also stored in
   the shared profile (`@0x153`..`0x227`).
5. For category 1 it sets `G[0xfc8 + 9000 + item]` to whether the stock is above 0 (`@0x22a`..`0x254`), so a key
   item is a flag that scenes and routines can test.

GAMESTART, for a new game while bit 2 of `G[0xe870]` is set (a new game from a cleared one), loads `item_stock`,
`item_obtained_flags`, `G[0x9dcb4]`, `G[0x9f03c]` and `G[0xa03c4]` of each item of category above 0 whose
`item_not_carried_flags` is 0 from the shared profile (`GAMESTART@0xe62`..`0xf1a`); GAMECLEAR stores them
(`GAMECLEAR@0xd01`..`0xd15`). The item source bits near `G[0x3b0662]` are "The town"'s.

### SKINIT (skills)

Leader `GS[0x1e929]`, the name, capacity 1000. 586 skills, ids 1 to 988: 535 in the base layer, 19 from `$1$SKINIT`
(31..34, 294, 473..477, 724, 871, 872, 901, 902, 951, 952, 981, 982) and 32 from `$2$SKINIT` (271..282, 420, 481, 482,
725, 811..814, 903..908, 983..988). The categories: 移動 16, 行動 6, 特殊 71, 戦闘 50, 必殺 129, 魔術 237, 回復 7, 支援
23, 範必 19, 範魔 17, 範回 3, 常時 6, 援護 2; 範支 has none. Skills 841 to 988 (☆ and Ω) are union attacks of two
characters.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x489a9b]` | 1 |  | 586 | 10..9999, 577 distinct | `skill_sort_keys`: the list order (INFOSK `@0xc29`, BTL `@0x1d8` and CALCDMG `@0x504` sort by it; CALCREVISE `@0x885` keeps the higher of two). |
| `G[0x489e83]` | 1 |  | 3 | 56..231, 2 distinct 56×2, 231×1 | `skill_rank_one_ids`: for a ranked skill, the first of its family: 56 再行動 and 57 二回行動 have 56, 273 料理長 has 231 調理. BTL and CALCREVISE keep only the family member with the higher sort key (`BTL@0x331`..`0x35d`, `CALCREVISE@0x864`..`0x88c`). |
| `G[0x48a653]` | 1 |  | 586 | 1..14, 13 distinct | `skill_categories`: the category 1..14 (`skill_category_names`; 124 reads in 26 scripts: BTL `@0x2b2`, CALCBTPARAM `@0x22a`, CALCDMG `@0x60`, CALCREVISE `@0x78c`, FIELD, DRAWART …). |
| `G[0x48aa3b]` | 1 |  | 6 | 2..3, 2 distinct 2×1, 3×5 | On the six transfer skills (4 合流 3, 416 強制転送 2, 417 転送, 418 強制帰還, 419 転送救助, 420 引き寄せ 3); FIELD and SELACT test it for 1 (`FIELD@0x4a55`, `SELACT@0xe2b`), CALCBTPARAM for 3 (`@0x2a7`); not decoded. |
| `G[0x48ae23]` | 1 |  | 581 | 1..1, 1 distinct 1×581 | `skill_book_flags`: 1 when the skill has a book entry (INFO `@0x57d`, INFOSK `@0xc5b`). |
| `G[0x48b5f3]` | 5 | 0..3 | 23 | 2..231, 35 distinct | `skill_bundled_skills`: the skills it brings with it (飛行転移: 16 and 17; 盗賊: 11 探索 and 52); ADDSKILL and ADDITEM mark them learned and known (`ADDSKILL@0x132`, `ADDITEM@0x1db`); FIELD reads them 33 times, INFOSK and DRAWART draw them. |
| `G[0x48c97b]` | 1 |  | 428 | 1..6, 5 distinct 1×137, 2×277, 3×5, 4×6, 6×3 | `skill_least_ranges`: the least range, one above the line's (CALCSCOPE `@0x16b`, CALCBTPARAM `@0x325`, CALCREVISE `@0x7b6`, DRAWART `@0xa9e`, SELACT, SELBOMB). |
| `G[0x48cd63]` | 1 |  | 428 | 1..6, 6 distinct 1×137, 2×27, 3×78, 4×126, 5×51, 6×9 | `skill_greatest_ranges`: the greatest range (CALCSCOPE `@0x187`, CALCREVISE `@0x7ee`, INFOSK `@0x22de`, DRAWART, SELACT, SELBOMB). |
| `G[0x48d14b]` | 5 | 0 | 136 | 1..53, 20 distinct | `skill_holder_units`: on the union attacks 841..988, the unit that holds it, column 0; CALCREVISE counts the skill only for a slot whose unit `G[0x5b255 + slot]` is in the list (`CALCREVISE@0xe8e`..`0xee7`). |
| `G[0x48e4d3]` | 1 |  | 27 | 131072..33554432, 8 distinct | `skill_weapon_category_masks`: on 27 必殺 skills (301..), a mask over item categories, bit 17 機杖 to bit 25 投擲: CALCSCOPE sets the bit of the category of each weapon the unit holds and compares (`CALCSCOPE@0x511`..`0x549`); 炎槍神天撃 has bit 24 槍, エルフェングロウ bit 18 弓. |
| `G[0x48e8bb]` | 1 |  | 39 | 1..3, 3 distinct 1×21, 2×15, 3×3 | `skill_area_targets`: for an area skill, whom it strikes, 3 on the 範回 ones (BOMBSEEK `@0xc`, SETBOMBTARGET `@0x9f`, FIELD `@0x8b95`); med. |
| `G[0x48eca3]` | 1 |  | 39 | 1..5, 5 distinct 1×15, 2×9, 3×8, 4×3, 5×4 | `skill_area_shapes`: the area's shape 1..5 (BOMBSEEK `@0x50`); INFOSK draws `skill_area_shape_pictures` for it (`INFOSK@0x14e0`). |
| `G[0x48f08b]` | 1 |  | 366 | 1..8, 8 distinct | `skill_elements`: the attack's element plus 1 (0: the weapon's). INFOSK draws `element_names` at the value − 1 (`INFOSK@0x15bd`..`0x15d9`), BTRTN and CALCBTPARAM take the value − 1 (`BTRTN@0x27d`..`0x292`, `CALCBTPARAM@0x250`..`0x26c`); the lines agree (炎槍神天撃, 5: "火炎"). |
| `G[0x48f473]` | 30 | 1..23 | 135 | -5..5, 6 distinct -5×8, 1×83, 2×39, 3×33, 4×6, 5×9 | `skill_conditions`: the level of each condition it gives (CALCDMG `@0x11ed`, FIELD `@0x7641`, INFOSK `@0x163b`). |
| `G[0x4969a3]` | 12 | 0..7 | 457 | -70..150, 47 distinct | `skill_stats`: the stat row while it acts, columns 0 to 7 only (INFOSK, 36 reads; CALCDMG `@0x795`, CALCBTPARAM `@0x7bf`, CALCREVISE `@0x8de`, CALCSUPPORT `@0x1aa`). |
| `G[0x499883]` | 1 |  | 169 | -20..50, 20 distinct | `skill_extra_bonuses`: the 痛打 bonus, as the lines say (71 闇の守護者, 5: "痛打+5"; CALCDMG `@0x8d8`, CALCBTPARAM `@0x86d`, CALCREVISE `@0x90c`, CALCSUPPORT `@0x852`). |
| `G[0x499c6b]` | 3 | 0..2 | 435 | -50..999, 35 distinct | `skill_recoveries`: ＨＰ healed (or, negative, paid), the ＳＰ it costs as a negative, ＦＳ (BTL `@0x5f5`, CALCBTPARAM `@0x411`, CALCSCOPE `@0x415`, FIELD, INFOSK, SELACT, SELBOMB); 603 エアルネール: 100, −8, 20. |
| `G[0x49a823]` | 1 |  | 33 | 5..5, 1 distinct 5×33 | `skill_exp_rewards`: 5 on the 支援 and 回復 skills (401..) and a few area ones: the experience FIELD gives for using it (`FIELD@0x780a`..`0x7843`; see "Experience"). |
| `G[0x49ac0b]` | 1 |  | 144 | 1..14, 10 distinct | `skill_context_bits`: a bit set; FIELD, CHECKOBJ and CALCSUPPORT count a held skill only with bit 0 (`FIELD@0x3f7a`, `CHECKOBJ@0x144`, `CALCSUPPORT@0x776`), CALCDMG tests bit 2 (`@0x13b`..`0x150`), BTL a bit it computes (`BTL@0x31c`); INFOSK and DRAWART draw the union of a skill's and its bundled skills' bits (`INFOSK@0x2421`..`0x2436`). Likely where the skill works (low). |
| `G[0x49aff3]` | 1 |  | 8 | 1..3, 3 distinct 1×5, 2×1, 3×2 | On eight counter and guard skills (126 見切り, 136 カウンター …); BTL and CALCDMG read it; not decoded. |
| `G[0x49b3db]` | 1 |  | 27 | 5..100, 8 distinct | `skill_chances`: the percent the lines state ("確率10％"; BTL `@0x9bd`, CALCDMG `@0x642`, INFOSK `@0x2337`, DRAWART `@0x32b`). |
| `G[0x49b7c3]` | 1 |  | 389 | 125..768, 190 distinct | `skill_battle_animations`: the battle animation, into `battle_animation_in_play` (`BTL@0x4952`, `CALCDMG@0xe9`). |
| `G[0x49bbab]` | 4 | 0..1 | 5 | -1..4, 5 distinct -1×1, 1×2, 2×1, 3×1, 4×1 | On 251 援護防御 (−1) and four affection skills (274, 276, 277, 292); BTL and CALCDMG read it; not decoded. |
| `G[0x49cb4b]` | 2 | 0..1 | 136 | 1..53, 20 distinct | `skill_union_units`: the two units of a union attack (BTL `@0x4370`, CALCSCOPE, SELACT, SELBOMB). |
| `G[0x49d31b]` | 1 |  | 9 | 1..1, 1 distinct 1×9 | On nine area skills (721..725, 753, 801, 811, 812): FIELD passes it to `gfx-draw-color` for the area effect (`FIELD@0x8415`); not decoded further. |
| `G[0x49e2bb]` | 4 | 0..1 | 39 | 15464..33555295, 21 distinct | `skill_area_pictures`: up to four pictures (MA###.AGF) FIELD sets as textures for an area skill (`FIELD@0x8440`..`0x84a6`); a value from 0x1000000 names an append's file. |
| `G[0x49f25b]` | 1 |  | 39 | 15463..33555294, 11 distinct | `skill_area_sounds`: a sound (SEB###.WAV) FIELD plays with the area effect (`FIELD@0x8b0d`); med. |
| `G[0x49f643]` | 1 |  | 30 | 15876..22372, 4 distinct 15876×5, 22069×1, 22099×17, 22372×7 | `skill_field_movies`: a movie (MVS041.MP4 on the 支援 skills, MVS115 on 回復) FIELD plays when the skill is used on the map (`FIELD@0x317e`); med. |
| `GS[0x1e929]` | 1 |  | 586 | 防御 / 鉄壁 / 不動 | `skill_names`: the skill's name, the leader (33 reads in 16 scripts). |
| `GS[0x1ed11]` | 1 |  | 506 | 回避+10 物防&魔防+3　攻撃不可 / … | `skill_short_lines`: a short line; no script reads it by this base. |
| `GS[0x1f0f9]` | 3 | 0..2 | 585 | 【 防御 】 / 【 鉄壁 】 / 【 不動 】 | `skill_book_texts`: the book's title line, description and a third line (INFOSK `@0x16f3`, DRAWART `@0xc23`, FELLOWPREPARE `@0x3f12`). |

Read and never written: `G[0x48b20b]`, where amayui's `skill_set_on_learn_flags` lies (ADDSKILL tests it for 1,
`ADDSKILL@0x51`; FELLOWPREPARE `@0x1bea`, SETTOOLLIST `@0x2f1`), and `G[0x49d703]`, `G[0x49daeb]` and `G[0x49ded3]`: a
movie and its width and height, which FIELD would play for an area skill in place of its pictures
(`FIELD@0x8381`..`0x843d`). CALCSUPPORT reads single cells of `skill_extra_bonuses` and of `skill_context_bits` for
fixed skills (`G[0x4998a2]`.., `G[0x49ac2a]`..), and many routines read `skill_context_bits` of skills 78 and 92
(`G[0x49ac59]`, `G[0x49ac67]`).

The skill in work is `skill_in_work` `G[0x4896b2]` (ADDSKILL, BOMBSEEK, FIELD, FELLOWPREPARE, RTN_M071, RTN_M072).
ADDSKILL sets a character's `G[0x82dd8 + 1000 × character + skill]` (saved; see "People") and marks the skill known
(`ADDSKILL@0x28`..`0xff`), then its bundled skills.

### ILINIT (conditions)

Leader `GS[0x1fcb1]`, five cells an id (the level names Ⅰ..Ⅴ), capacity 30. 26 conditions, ids 1 to 4 and 6 to 27,
all in the base layer. ILINIT writes condition 1's group and ward skill first (`ILINIT@0x0`, `@0x5`), the two writes
before its first record. Condition 1 即死 and 27 帰還不可 have one level only.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x49fa2d]` | 1 |  | 26 | 2..7, 6 distinct 2×2, 3×2, 4×2, 5×3, 6×3, 7×14 | `condition_groups`: the group whose `race_condition_percents` entry applies (`ADDILLSUB@0x13`, `CALCILL@0x89`). |
| `G[0x49fa4b]` | 1 |  | 12 | 22..85, 10 distinct | `condition_ward_skills`: the skill that keeps it off (79 即死無効, 80 吸収無効 for the three drains, 81 魅了無効 … 85 恐怖無効, 76 毒無効, 22 潜水 for 水流, 23 耐熱 for 炎症; `ADDILLSUB@0x33`). |
| `G[0x49fa69]` | 1 |  | 15 | 1..1, 1 distinct 1×15 | `condition_unrestricted_flags`: 1 on the helpful ones; CALCILL gives a condition without it to no unit whose `G[0x3c1b3c + unit]` is set (`CALCILL@0x19`..`0x43`). |
| `G[0x49fa87]` | 1 |  | 8 | 1..1, 1 distinct 1×8 | `condition_recover_flags`: 1 on 6..13; RECOVER resets the unit's level of these (`RECOVER@0x71`..), EQUIP reads it (`@0x14e`). |
| `G[0x49faa5]` | 1 |  | 22 | 2..19, 11 distinct | `condition_icons`: a frame, the condition's icon (DRAWCHSTATE `@0x162`, DRAWILLTIP `@0x16f`, DRAWSTATUS `@0xacd`). |
| `G[0x49fac3]` | 5 | 0..4 | 25 | -1..10, 7 distinct | `condition_turns`: per level, the turns it lasts when given, −1 until taken off (`ADDILLSUB@0x179`); med. |
| `G[0x49fb59]` | 45 | 0..44 | 11 | -50..20, 22 distinct | `condition_stat_changes`: the change to stat columns 0..8 per level, `9 × (level − 1) + stat` (`CALCREVISE@0xae4`). |
| `G[0x4a009f]` | 5 | 0..4 | 3 | -10..10, 10 distinct | `condition_critical_changes`: per level, the 痛打 change of 高揚 and 痛打 (2..10) and 能低 (`CALCREVISE@0xb2f`); amayui keeps one cell a condition instead. |
| `G[0x4a0135]` | 15 | 0..14 | 11 | -5..10, 13 distinct | `condition_turn_recoveries`: the ＨＰ, ＳＰ and ＦＳ change per turn and level, `3 × (level − 1) + k` (CALCDMG `@0x12c2`, FIELD `@0xcd2d`). |
| `GS[0x1fcb1]` | 5 | 0..4 | 26 | 即死 / ＨＰ吸Ⅰ / ＳＰ吸Ⅰ | `condition_level_names`: the name of each level, the leader (DRAWILLTIP `@0x11c`, DRAWSTATUS `@0x1c1b`, INFOIT `@0x1865`, INFOSK `@0x1666`). |
| `GS[0x1fd47]` | 15 | 0..14 | 26 | 【特殊効果：即死】 / 【付与効果：ＨＰ吸Ⅰ】 / 【付与効果：ＳＰ吸Ⅰ】 | `condition_level_texts`: three lines per level, a heading, a description and a third, `3 × (level − 1) + k` (`DRAWILLTIP@0x206`). |

The condition in work is `condition_in_work` `G[0x49fa2b]` and the level to give `condition_level_in_work`
`G[0x49fa2c]` (ADDILLSUB, CALCILL, CALCDMG, EQUIP, DRAWILLTIP, FIELD, STATUS, USEITEM). A slot's levels are the saved
`G[0x75a29 + 30 × slot + condition]`, and RECOVER resets them from `G[0x77199 + …]` (see "People").

### BTANINIT2 and BTANINIT (battle animations)

BTANINIT2: leader `G[0x4a889e]`, six cells an id, capacity 1000; no strings. 348 animations, ids 1 to 768: 328 in the
base layer (1..91, 125..129, 131..137, 151..208, 301..313, 401..444, 501..519, 522..531, 601..623, 701..730, 733..760),
7 from `$1$BTANINIT2` (92, 520, 521, 731, 732, 761, 762) and 13 from `$2$` (93..96, 209, 624, 625, 763..768). The three
arrays lie back to back. Skills name 190 of them (`skill_battle_animations`), weapons 128 (`item_battle_animations`).
The animation in play is `battle_animation_in_play` `G[0x4a889c]`: the skill's, else the weapon's (`CALCDMG@0xe9`..
`0x10d`), or the skill's when BTL starts it (`BTL@0x4952`..`0x4959`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x4a889e]` | 6 | 0..5 | 348 | 1..768, 283 distinct | `battle_animation_part_effects`: the effect of each of its six parts, a BTANINIT case (0 none). Columns 0 and 1 hold 21 or 22 on most, columns 2 and 3 an effect near the id (animation 1: 102, 101), column 5 a small number 1..63; 125..137 have column 5 only. |
| `G[0x4aa00e]` | 6 | 2..5 | 336 | 300..2400, 18 distinct | `battle_animation_part_times`: a time per part, in milliseconds; BTL adds it to the part's sound delay (`BTL@0x49fd`..`0x4a16`); likely when the part starts (med). |
| `G[0x4ab77e]` | 1 |  | 336 | 600..2600, 17 distinct | `battle_animation_lengths`: the animation's length in milliseconds (`BTL@0x4358`; `@0x63fb` schedules a voice by it); med. |

BTANINIT is not a table: it runs on demand, from the BTANINIT chain, for the animation in play. It clears the part
cells first (`BTANINIT@0x0`..`0x50`: sixteen arrays of six from `G[0x4abb66]` to `G[0x4abbc0]` and eighteen cells from
`G[0x4abbc6]`), then for each part 0 to 5 reads the effect `G[0x4a889e + 6 × animation + part]` and, on a case per
effect, writes that part's parameters into the part cells (`BTANINIT@0x7b`..; effect 1 at `@0x9a` writes 0x3d0f into
`G[0x4abb66 + part]`). BTL reads them back (`BTL@0x4996`..`0x4a16`: the picture `G[0x4abb66]`, the sound `G[0x4abbba]`
and its delay `G[0x4abbc0]`). The base script has 264 cases, 1 to 760; `$1$BTANINIT` adds 129, 520, 521, 731, 732, 761
and 762 (`$1$BTANINIT@0x26`..), `$2$BTANINIT` 15, 16, 130..134, 569, 570 and 763..768. BTL walks the chain's 32 slots
after setting the animation (`BTL@0x495e`..`0x4993`, again at `@0x4a51`), so an append's case for an effect the base
also has runs after the base's.

### RTINIT (unit routines)

Leader `G[0x1416c6]`, fifty cells an id, capacity 1000, with the battle half's first array `G[0x1ec526]` as a second
leader; no strings. 190 routines, ids 1 to 999: 174 in the base layer (1..87, 101..181, 301..305, 999), 5 from
`$1$RTINIT` (201..205) and 11 from `$2$RTINIT` (206..216). 106 of them have battle steps too (1..12, 101..179,
201..215). init_layout counts a routine once in each half (297). The leader names every array, since most have a
record or none.

A routine is a list of up to 50 steps (the column). The arrays fall in two halves of 14 slots of 50000 cells (amayui's
halves have 24): the move half from `G[0x1416c6]`, which MVRTN walks, and the battle half from `G[0x1ec526]`, which
BTRTN walks. Each half has eight arrays of one cell a step and two of three. The slot's routine is
`G[0x77d51 + 3 × slot + G[0xe872]]` for moving (`MVRTN@0xcd`) and `G[0x77e7d + …]` for battle (`BTRTN@0x23`); the
routine and step in work are `routine_in_work` `G[0x1416c4]` and `routine_step_in_work` `G[0x1416c5]`.

MVRTN (`MVRTN@0x10e`..`0x1ae`): for each step, the provider `p` = `G[0x1416c6 + 50 × routine + step]` (0 ends the
list), a roll below the chance `G[0x14da16 + …]` out of 100, then the step's tests (`MVRTN@0x1c5`..`0x2f9`), then it
calls RTN_M`p` through its local list of script ids (`MVRTN@0x0`..`0xc3`: the provider numbers are the scripts'
numbers, RTN_M001..RTN_M030, RTN_M051..RTN_M057, RTN_M061, RTN_M071 and RTN_M072). The tests: each nonzero flag of
the step's three `G[0x1a3146 + …]` must be set and each of its three `G[0x1c7b36 + …]` clear (the flag bank
`G[0xfc8 + flag − 1]`), and a step with a use limit `G[0x196df6 + …]` above 0 is skipped once the slot's count
`G[0x77fa9 + 50 × slot + step]` has reached it. BTRTN does the same with the provider `G[0x1ec526 + …]` and RTN_B`p`
(RTN_B001..RTN_B006, `BTRTN@0x0`..`0x19`), the chance `G[0x1f8876 + …]` against the slot's pre-rolled number
`G[0x50fad + 20 × slot + step]` (`BTRTN@0x2de`..`0x366`), and the tests on `G[0x24dfa6]`, `G[0x272996]` and
`G[0x241c56]` against `G[0x79331 + 50 × slot + step]` (`BTRTN@0x3ad`..`0x4e1`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x1416c6]` | 50 | 0..12 | 190 | 1..72, 27 distinct | `routine_move_providers`: the move step's provider, RTN_M`p` (`MVRTN@0x12b`). |
| `G[0x14da16]` | 50 | 0..12 | 190 | 20..100, 12 distinct | `routine_move_chances`: its chance in percent (`MVRTN@0x15c`). |
| `G[0x159d66]` | 50 | 0..11 | 131 | -1..690, 20 distinct | `routine_move_first_params`: the step's first parameter, read by 29 providers (RTN_M004.., RTN_B006). |
| `G[0x1660b6]` | 50 | 0..9 | 82 | 1..100, 19 distinct | `routine_move_second_params`: its second parameter (18 providers). |
| `G[0x172406]` | 50 | 1..10 | 34 | 1..99, 6 distinct 1×2, 2×2, 3×2, 4×2, 90×4, 99×28 | `routine_move_third_params`: its third parameter (RTN_M011 and 7 more). |
| `G[0x196df6]` | 50 | 0..1 | 29 | 1..1, 1 distinct 1×29 | `routine_move_use_limits`: how many times the step runs for a slot (`MVRTN@0x2b6`..`0x2f3`; 9 providers read it too). |
| `G[0x1c7b36]` | 150 | 18 | 1 | 21..21, 1 distinct 21×1 | `routine_move_forbidden_flags`: three flags a step, `3 × step + k`, that must be clear (`MVRTN@0x26b`..`0x2b2`); one cell, routine 127's step 6. |
| `G[0x1ec526]` | 50 | 0..5 | 106 | 1..5, 5 distinct 1×4, 2×96, 3×98, 4×17, 5×95 | `routine_battle_providers`: the battle step's provider, RTN_B`p` (`BTRTN@0x2fb`). |
| `G[0x1f8876]` | 50 | 0..5 | 106 | 40..100, 6 distinct 40×1, 50×12, 60×1, 70×1, 75×1, 100×294 | `routine_battle_chances`: its chance in percent (`BTRTN@0x332`). |
| `G[0x204bc6]` | 50 | 0..2 | 13 | 5..792, 16 distinct | `routine_battle_skills`: the battle step's skill (5 回避, 353.., 685..689; `RTN_B004@0x0`); 788..792, amayui's ids, name no SKINIT record here. |

Read and never written: the move half's fourth parameter `G[0x17e756]` (RTN_M011) and required flags `G[0x1a3146]`
(three a step, `MVRTN@0x1f5`), and the battle half's use limits `G[0x241c56]`, required flags `G[0x24dfa6]` and
forbidden flags `G[0x272996]` (`BTRTN@0x3dd`..`0x4bb`). The move half's seventh array `G[0x18aaa6]` and the battle
half's fourth to seventh (`G[0x210f16]`..`G[0x235906]`) are neither written nor read.

### Experience (COMMITBTL, FIELD and ADDEXP)

ADDEXP adds `experience_award_amounts` `G[0x13ac99]`, two cells, to the slot in work `G[0x3b2909]` and, when that slot
is a union (bit 4 of `G[0x5b31d + slot]`), to its partner `G[0x757d1 + slot]`: cell 0 for the slot, cell 1 for the
partner (`ADDEXP@0xa2`..`0xf0`). Its three callers set the amounts just before calling it:

- **A fight.** BTL calls COMMITBTL as it ends. COMMITBTL sets `battle_outcome_bits` `G[0x7b239]`: 1 when the target
  slot `G[0x5abb0]` is down (its `G[0x5c709 + 3 × slot]` is 0), else 2 when the acting slot `G[0x5abaf]` is, else 4
  (`COMMITBTL@0x0`..`0x4c`). It gives nothing when neither slot is on side 1 (`G[0x758fd]`), or when the other slot
  is not on side 1 and its side's `G[0x13acd7 + side]` is 0 or differs from `G[0x13acd8]` (`@0x51`..`0xfa`; likely
  the hostility test). When the side-1 slot is the one that went down, it counts that in `G[0x819ec]` and stops
  (`@0x12f`..`0x167`); when the other went down, it counts the defeat in `G[0x81988]` (`@0x16a`..`0x1a2`; both keyed by
  `G[0x5b2b9 + slot]`, to 999). For the side-1 slot and its union partner, the level gap is the other slot's level
  `G[0x5b6a1]`, lowered to its unit's limit `G[0x3ca00c]`, less the member's level, and it picks a percentage
  (`@0x1a9`..`0x32f`):

  | Level gap | 3 or more | 2 | 1 | 0 | −1 | −2 | −3 or less |
  |---|---|---|---|---|---|---|---|
  | The other slot went down | 250 | 200 | 150 | 100 | 75 | 40 | 20 |
  | Neither went down | 40 | 30 | 20 | 10 | 10 | 10 | 10 |

  `battle_exp_awards` `G[0x4a8897]` (two cells) is the other unit's experience reward `G[0x3d3094 + unit]` × the
  percentage / 100, at least 1 (`@0x334`..`0x36c`); the table is amayui's. In mode 5 (the fight BTL runs) COMMITBTL
  copies the two into `experience_award_amounts` and calls ADDEXP for the side-1 slot (`@0x374`..`0x38e`). It then
  counts the defeated unit (`G[0x7b23a + unit]`, to 999) and rolls the unit's drops into the reward lists that
  REWARD shows (`@0x391`..`0x79b`; the drops are EBINIT's columns).
- **An attack on several targets** in the stage itself (mode 4). FIELD runs COMMITBTL once for each target of its list
  `G[0x56df7]` (`G[0x56e5b]` targets); in mode 4 COMMITBTL does not call ADDEXP. FIELD adds `(award − 1) / 2 + 1`, half
  of each target's rounded up, into each member's amount, and when the user is on side 1 calls ADDEXP once
  (`FIELD@0x8cf9`..`0x8da6`). An enemy's area attack gives its targets nothing.
- **A skill used in the stage**: its `skill_exp_rewards` into both cells, when that is above 0 and the user is on side
  1 (`FIELD@0x77f5`..`0x7843` for one target, `@0x8dda`..`0x8e28` for several).

ADDEXP (`ADDEXP@0x0`..`0x163a`) then, for each member:

1. It takes the slot's unit (`G[0x5b255]`) and that unit's character (`G[0x3c1f24]`, or the unit itself), into
   `G[0x4afec6]` (`@0x112`..`0x15a`).
2. It raises the amount by a percentage: 100, plus column 0 of ORINIT's `G[0x63cebf + 10 × x]` for each `x` whose saved
   `G[0x80a20 + x]` is above 0 (`@0x0`..`0x4e`; see "The town"), plus 50 for skill 50 努力家 ("獲得経験値50%増量") and
   20 for skill 89 エリート (`G[0x5d0cd + 1000 × slot + skill]`, `@0x19f`..`0x1d8`); the result is kept to 0..999
   (`@0x1d8`..`0x239`).
3. It goes on only while the character's level `G[0x81be0]` is below its unit's cap `G[0x3c983c]` (99) and the amount
   is above 0; the amount stops at what the cap leaves (`@0x239`..`0x2cb`).
4. A union also gains union experience: `G[0x7ba0a + union]` rises by 1 plus column 1 of the same ORINIT rows, and its
   level follows DUINIT's thresholds `G[0x4a0aca + 5 × union]` (`@0x2dd`..`0x454`, `@0x641`..`0x769`, SHOWRANKUP).
5. It counts the experience up in hundredths: `G[0x81c44 + character]` is the part of a level, and at 100 the level
   `G[0x81be0]` rises (`@0x58d`..`0x63e`); the level's growth follows (SHOWGROW, CALCCC, SHOWCC, `@0xa4d`..`0xa6b`),
   then COMMITGROW and CALCREVISE (`@0x162d`, `@0x163a`).

The characters' levels, experience and growth are "People"'s; the union tables are DUINIT's.

### What is saved

None of these tables: every array lies above the saved prefix, and INIT2 rebuilds them at every boot and every load. A
change to a record reaches old saves. What a save keeps of them is what the scripts copy below the prefix:

- The items held: `item_stock` `G[0x9b5a4 + item]`, `item_obtained_flags` `G[0x9c92c + item]`, `G[0x9dcb4 + item]`
  (what ADDITEM could not keep; the shops read it), `G[0x9f03c + item]` and `G[0xa03c4 + item]` (an item's growth
  level, "The town"), and the money `money` `G[0x80637]`. GAMECLEAR stores the five item arrays in the shared profile
  and GAMESTART loads them for a new game from a cleared one. `item_known_flags` `G[0x7ea7a + item]` is kept in the
  shared profile too (ADDITEM), and so are key items as flags `G[0xfc8 + 9000 + item]`.
- The skills: a character's learned skills `G[0x82dd8 + 1000 × character + skill]` (ADDSKILL); `skill_known_flags`
  `G[0x7fe02 + skill]` is kept in the shared profile.
- A slot's condition levels `G[0x75a29 + 30 × slot + condition]`, its routines `G[0x77d51]` and `G[0x77e7d]`
  (`3 × slot + G[0xe872]`) and its routine step counts `G[0x77fa9]` and `G[0x79331]` (`50 × slot + step`).
- `battle_outcome_bits` `G[0x7b239]`, the counts `G[0x819ec]` and `G[0x81988]` (`G[0x5b2b9 + slot]`), the defeated
  units `G[0x7b23a + unit]` and the union experience `G[0x7ba0a]`.

What these copies mean beyond the tables, and who else writes them, is under "People" and "The town".

## The town, the world map, the workshop and the shops

The world map is ALLMAP (SYSTEM4's mode 3, `SYSTEM4@0x797`), the town TOWN (mode 6, `@0x7bf`) and a town site's
screen DEAL (mode 7, `@0x7d3`). One area is a town, 2 メフィ・リウェロン; its sites are SIINIT's. Three sites run a
script of their own: 占い屋 runs AUGURATE, which sells ORINIT's fortunes; 雑貨屋 runs SHOP, whose buy screen MART
sells SHINIT's offers; 工房 runs ATELIER, which offers ALCHEMY (ALINIT's workshop recipes), IMPROVE (IMINIT's
equipment growth) and FURNACE (ALINIT's furnace recipes) (`ATELIER@0x973`..`0xa81`). The boot tables of this part
are AMINIT2, WDINIT, SHINIT2, ALINIT, IMINIT and ORINIT, which INIT2 calls in that order (`INIT2@0x157`..`0x166`);
AMINIT, SIINIT and SHINIT are on demand, each in slot 0 of its hook chain (`INIT2@0x1e5`, `@0x1ea`, `@0x1fe`).

### AMINIT2 (world areas)

Leader `GS[0x20f2c]` (the name), capacity 100; 13 records, ids 2..14: 11 in the base (2..11, 14) and 2 from `$1$`
(12 ヘタレス遺跡, 13 睡魔女王の隠し迷宮); `$2$AMINIT2` is a bare exit. The grid is seven arrays of 100 back to back,
`G[0x63566e]` to `G[0x635929]`, after ALLMAP's list and SETORN's cells (below): AMINIT2 writes five of them, AMINIT
the other two. The base's areas are 2 メフィ・リウェロン, 3 獣戦迷宮エボベテ, 4 夜神の街ラジェル・リノト, 5 魔錬火山,
6 幻魔の裂け谷, 7 歯車の街デファル, 8 神霞塔, 9 ジレール水宮, 10 傀儡の森セア, 11 柩冥神殿ヴィルキース and
14 グアラクーナ城砦の転移装置.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x63566e]` | 1 |  | 13 | 15519..16777482, 13 distinct | `world_area_banners`: the name banner LN###.AGF; an append's carries its layer in the top byte (`$1$` 0x1000000 +). ALLMAP loads each listed area's as texture 0x12c + list index (`ALLMAP@0x1984`), SHOWALLMAP draws it 0x140 × 0x44 under the area (`SHOWALLMAP@0x1ac`..`0x1f2`). |
| `G[0x6356d2]` | 1 |  | 13 | 15518..16777481, 13 distinct | `world_area_pictures`: the picture LT###.AGF that SELSTAGE shows as texture 0xc0 (`SELSTAGE@0x1215`). |
| `G[0x63579a]` | 1 |  | 13 | 1..2, 2 distinct 1×12, 2×1 | `world_area_kinds`: 1 a labyrinth, 2 a town (area 2 only). ALLMAP@0x1b0, @0x1f9, @0x31d, @0x142d, @0x1453, @0x1566, @0x1597; FIELD@0x11edd; SELSTAGE@0xcb4, @0x1177. |
| `G[0x635862]` | 1 |  | 13 | 335..2182, 13 distinct | `world_area_map_x`: the map x (ALLMAP@0x403, @0x15e7; SHOWALLMAP). |
| `G[0x6358c6]` | 1 |  | 13 | 182..1163, 13 distinct | `world_area_map_y`: the map y (ALLMAP@0x411, @0x15fa; SHOWALLMAP). |
| `GS[0x20f2c]` | 1 |  | 13 | メフィ・リウェロン / 獣戦迷宮エボベテ / 夜神の街ラジェル・リノト | `world_area_names`: the name; SELSTAGE shows the area in play's (`SELSTAGE@0x1cb9`). |

What choosing an area does (`ALLMAP@0x13df`..`0x14f0`): an area without bit 1 of its state gets an error sound. A
town (kind 2) becomes the area in play `G[0xe3fc8]`, and ALLMAP keeps the mode in `G[0x2]` and sets mode 6, TOWN
(`label_2757`). A labyrinth sets the labyrinth in play `G[0xf084]` to the area's destination and runs SELSTAGE
(`@0x1480`). SELSTAGE itself walks the SIINIT chain for a town area (`SELSTAGE@0xcb4`..`0xd01`) and goes on to a scene
search when the chain set no background.

Against amayui: the same seven arrays of 100 and the same reading of state bits, but amayui's four kinds (castle and
水闘獣の針団 too) are two here, and labyrinth adds the banner LN###.AGF as a second picture.

### AMINIT (the areas' state, on demand)

AMINIT sits in slot 0 of `aminit_chain_script_ids` (`INIT2@0x1e5`) and `$1$AMINIT` in slot 1 (`$1$AUTORUN@0x91`);
`$2$AMINIT` is a bare exit. ALLMAP first clears all but bit 0 of every area's state `G[0xe3fc9 + area]` (areas 1..99,
`ALLMAP@0x117`..`0x149`), then calls each chain slot's script (`@0x14c`..`0x181`). AMINIT does not clear: it writes,
area by area, the sort key, the destination and state 3 (bits 0 and 1) where the area's story flags hold.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x635736]` | 1 |  | 11 + 2 | 10 × id | `world_area_sort_keys`: ALLMAP lists the areas in its order (`ALLMAP@0x1534` sorts the 100). |
| `G[0x6357fe]` | 1 |  | 10 + 2 | 2..14 | `world_area_destinations`: the labyrinth a kind 1 area leads to (`ALLMAP@0x240`, `@0x1468`); the town has none. |

The destinations: 3→3, 4→5, 5→6, 6→9, 7→2, 8→7, 9→8, 10→4, 11→11, 14→12; `$1$` 12→13, 13→14. The states: area 2 is open
always (`AMINIT@0x5`); areas 3..6 and 8..10 when two story flags are set, one of 9006..9012 (`G[0x32f5]`..`G[0x32fb]`)
and one of 21, 61, 81 or 1041, and flags 7005 (`G[0x2b24]`) and 7010 (`G[0x2b29]`) are not; area 7 when flag 1002 is set
and the two are not; area 11 flag 121 and not 7010 (`AMINIT@0x23e`); area 14 flag 1181 alone (`@0x269`); `$1$`'s 12 and
13 flags 801 and 803 with 7005 and 7010 not set.

On the map (`ALLMAP@0x1521`..`0x160d`), ALLMAP lists in the order of the sort keys every area with a kind and bit 0;
an area with a kind of 3 or more would also need bit 1, and none has one. `G[0x63553f]` [100] holds the list,
`G[0x6355a3]` its count and `G[0x6355a4]` the selected entry. So an area once opened stays listed, and bit 1 says
whether it can be entered now. On arrival ALLMAP looks at each area with bit 1, using `G[0xe3fc8]` as its counter and
restoring it after (`ALLMAP@0x187`..`0x3c6`): for a labyrinth, the first open stage whose labyrinth is the area's
destination and whose saved state has bit 1 becomes the labyrinth and the stage slot in play (`G[0xf084]`,
`G[0xf085]`), and SCJUMP looks for a scene in context 11 (`G[0x3b30]` = 11); for the town, SCJUMP looks with both
cells 0. A queued scene sets bit 2 of the area's state (`@0x30d`, `@0x3b9`). With the debug cell `G[0x64af0b]` = 1
(DEBUGWORLD@0x14) every area with a kind gets bits 0 and 1 (`@0x1a9`..`0x1df`). `G[0xe3fc5]` and `G[0xe3fc6]` are the
map's scroll: ALLMAP scrolls to the area's x − 0x320 and y − 0x1c2 (`ALLMAP@0x403`..`0x411`).

### WDINIT (the world map's ornaments)

Leader `G[0x63592a]`, the picture, capacity 100. 12 ornaments, ids 1..10, 14 and 15, all in the base; `$1$WDINIT` and
`$2$WDINIT` are bare exits. SETORN, which ALLMAP and SHOWALLMAP run (`ALLMAP@0x1657`, `SHOWALLMAP@0x116`), clears the
countdowns `G[0x63560a]` [100], lists the ornaments shown in `G[0x6355a5]` [100] (count `G[0x635609]`) in the order
of `G[0x635c4a]` (`SETORN@0xa`) and loads each picture as texture 400 + list index (`SETORN@0x3c`..`0x69`); DRAWORN,
which SYSTEM4 preloads into script slot 0x1c (`SYSTEM4@0x28f`), draws and animates them.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x63592a]` | 1 |  | 12 | 22668..22677, 10 distinct | `ornament_pictures`: the picture (WE###.AGF; `SETORN@0x3c`..`0x69`); an id without one is skipped. |
| `G[0x63598e]` | 1 |  | 12 | 48..1152, 8 distinct | `ornament_widths`: the width drawn (`DRAWORN@0x99`..`0xb5`). |
| `G[0x6359f2]` | 1 |  | 12 | 48..640, 9 distinct | `ornament_heights`: the height drawn. |
| `G[0x635a56]` | 1 |  | 12 | 1..10, 5 distinct 1×2, 4×2, 5×4, 8×1, 10×3 | `ornament_frame_columns`: the last argument of the animations (`DRAWORN@0x1cc`, `@0x251`, `@0x289`). |
| `G[0x635aba]` | 1 |  | 12 | 1..8, 4 distinct 1×4, 5×1, 6×3, 8×4 | `ornament_frame_rows`: read by no script; perhaps the frame rows, as amayui's. |
| `G[0x635b1e]` | 1 |  | 12 | 1..60, 4 distinct 1×2, 4×2, 40×5, 60×3 | `ornament_frame_counts`: the frame count (`DRAWORN@0x112`, `@0x1b7`, `@0x24a`). |
| `G[0x635b82]` | 1 |  | 10 | 500..3000, 3 distinct 500×2, 1000×6, 3000×2 | `ornament_animation_lengths`: the animation's length; a frame lasts this ÷ the frame count (`DRAWORN@0x1b0`, `@0x243`). |
| `G[0x635be6]` | 1 |  | 12 | 100..100, 1 distinct 100×12 | `ornament_scales`: the scale in percent (`DRAWORN@0xd6`..`0x109`). |
| `G[0x635c4a]` | 1 |  | 12 | 50..130, 5 distinct 50×8, 70×1, 100×1, 110×1, 130×1 | `ornament_orders`: the order SETORN lists them in (`SETORN@0xa`). |
| `G[0x635cae]` | 1 |  | 8 | 1..1, 1 distinct 1×8 | `ornament_layer_flags`: which layer: object 100 + index when set, else 0x76c + index; 0x1d4c0 more with `G[0xed056]` set (`DRAWORN@0x29`..`0x4f`). |
| `G[0x635d76]` | 1 |  | 12 | -2304..2400, 12 distinct | `ornament_x`: the x. |
| `G[0x635dda]` | 1 |  | 12 | -150..1500, 12 distinct | `ornament_y`: the y. |
| `G[0x635e3e]` | 1 |  | 4 | 800..2752, 3 distinct 800×1, 1800×1, 2752×2 | `ornament_move_x`: the x it moves to (`DRAWORN@0x1dc`..`0x20d`). |
| `G[0x635ea2]` | 1 |  | 4 | -150..1500, 4 distinct -150×1, -100×1, 600×1, 1500×1 | `ornament_move_y`: the y it moves to. |
| `G[0x635f06]` | 1 |  | 4 | 30000..120000, 3 distinct 30000×1, 80000×2, 120000×1 | `ornament_move_lengths`: the move's length; 0 for an ornament that does not move (`DRAWORN@0x119`, `@0x1a2`). |
| `G[0x636032]` | 5 | 0 | 1 | 8002..8002, 1 distinct 8002×1 | `ornament_required_flags`: story flags that must all be set (ornament 15: flag 8002; `SETORN@0xa9`..`0xe2`). |
| `G[0x636226]` | 5 | 0 | 1 | 1230..1230, 1 distinct 1230×1 | `ornament_barring_flags`: story flags any of which hides it (ornament 15: flag 1230; `SETORN@0x103`..`0x13c`). |

Read and never written: `G[0x635d12]`, the draw mode (`DRAWORN@0xc6`), and `G[0x635f6a]` [2], the pause before each
run, a random time from column 0 to column 1 (`DRAWORN@0x133`..`0x19b`), which the countdown `G[0x63560a + index]`
counts down (`@0x2b6`..`0x2ec`). Against amayui: the same nineteen arrays in the same order. One difference: with
bit 3 (value 8) of the option `G[0xe89a]` set, DRAWORN erases every ornament (`DRAWORN@0x56`..`0x75`), where amayui
hides only the moving ones.

### SIINIT (the town's sites, on demand)

SIINIT sits in slot 0 of `siinit_chain_script_ids` (`INIT2@0x1ea`); `$1$SIINIT` and `$2$SIINIT`, in slots 1 and 2
(`$n$AUTORUN@0x96`), are bare exits. TOWN clears the town's cells and walks the chain on every pass
(`TOWN@0x210`..`0x2a2`), SELSTAGE for a town area too (`SELSTAGE@0xcb4`..`0xd01`). The selector is the area in play:
SIINIT writes only for area 2 (`SIINIT@0x0`, `eq G[0xe3fc8] 2`). Capacity 30, keyed by site id; the strings are not
cleared. The tool cannot lay out an on-demand table; this one is from the listing.

| cells | area 2 | holds |
|---|---|---|
| `G[0x63641b]` | 3 | `town_bgm`: the music TOWN plays (`TOWN@0x2b1`, `@0x2f5`). |
| `G[0x63641a]` | 0x33f (BG015AA.AGF) | `town_background`: TOWN's background (`TOWN@0x1321`); SELSTAGE tests it (`SELSTAGE@0xd01`). |

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x20f90]` | 1 | 1..12 | 街を出る / メフィの塔 / 占い屋 / 雑貨屋 / 研究所 / 酒場 / 広場 / 裏路地 / 工房 / グアラクーナ城砦 / メフィの塔 / 正門 | `town_site_names`: the name; DEAL draws it for a site without a script (`DEAL@0x13b`). |
| `G[0x63641c]` | 1 | 1..12 | MTS002A..K.AGF (11 and 2 share B) | `town_site_pictures`: the picture, texture 0x12c + site (`TOWN@0x1356`..`0x136b`); a site without one is skipped (`TOWN@0x10b0`). |
| `G[0x63643a]` | 1 | 1..12 | 150..1500 | `town_site_x`: the x; TOWN sorts the sites by it (`TOWN@0xf0f`, `@0x106c`). |
| `G[0x636458]` | 1 | 1..12 | 339..800 | `town_site_y`: the y (`TOWN@0x107f`). |
| `G[0x636476]` | 1 | 3, 4, 9 | AUGURATE.BIN, SHOP.BIN, ATELIER.BIN | `town_site_scripts`: the site's script, which DEAL calls (`DEAL@0xc8`..`0xcf`); TOWN offers DEAL for a site with one (`TOWN@0xfed`). |
| `G[0x636494]` | 1 | 4 | 1 | `town_site_shops`: the shop number DEAL copies into `shop_in_play` (`DEAL@0x4b`). |
| `G[0x6364b2]` | 2 | 3, 4, 9 | BG018AA / CS060AAC, BG019AA / CS105AAB, BG021AA / CS112AAB | `town_site_scene_pictures`: column 0 the background, column 1 the keeper's figure, copied by DEAL to `G[0x637cac]` and `G[0x637cab]`. |
| `G[0x6364ee]` | 1 | 3, 4, 9 | 60, 105, 112 | `town_site_keepers`: the keeper's character (60 サリナ・シフォル, 112 ポポルン・ロッツ), copied to `G[0x637caa]`, which the site's script puts in `G[0xeff5b]` for its lines (`AUGURATE@0x2e4`, `SHOP@0x142`). |
| `G[0x63650c]` | 7 | 3, 4, 9 | SAR0096..0098, HMD0001..0007, POP0098..0102 (.XWM) | `town_site_voices`: the keeper's voices, copied to `G[0x637cad + k]` (`DEAL@0x4b`..`0xc5`); the scripts play them by column (`ATELIER@0x965`, `ALCHEMY@0x133c`, `SHOP@0xdc8`). |
| `G[0x6365de]` | 1 | 11 | 10 | `town_site_labyrinths`: a labyrinth the site leads to (メフィの塔, labyrinth 10; `TOWN@0xf68`..`0xfdc`, `@0x1222`). |
| `G[0x6365fc]` | 2 | 3, 5, 9, 11 | 1008, 1003, 1007, 101 | `town_site_required_flags`: story flags that must all be set for the site to show (`TOWN@0x10f1`..`0x112b`). |
| `G[0x636638]` | 2 | 1, 11 | 7015, 104 | `town_site_barring_flags`: story flags any of which hides it (`TOWN@0x114b`..`0x1185`). |

How the town works (`TOWN@0xe8c`..`0x1058`): after CHECKSTAGE, SETADVFLAG and the SCJUMP chain (context 12), TOWN sets
each site's state `G[0xe402f + site]` to −1 and goes through the sites in the order of x. A site shows only with a
picture and, unless the debug cell `G[0x64af0b]` is set, its required flags set and its barring flags not
(`TOWN@0x10ab`..`0x118d`). It then gets a bit for what choosing it does: bit 1 when SCJUMP queued a scene there
(`G[0x636674 + site]`, `@0xf4b`); otherwise bit 2 when it leads to a labyrinth with an open stage (`G[0x13bcec + stage]`
the labyrinth and `G[0xf094 + stage]` bit 0, `@0xf68`..`0xfdc`), bit 3 when it has a script (`@0xfdf`..`0x1010`), bit 4
for site 1 (`@0x1015`..`0x103f`); a site with a bit gets bit 0 and is listed (`@0x1059`..`0x10aa`). Choosing it
(`@0x11cc`.. `0x12d3`): bit 1 plays the scene (mode 1, scene `G[0x3b2f]`); bit 2 sets `G[0xf084]` to the labyrinth and
runs SELSTAGE; bit 3 sets mode 7, DEAL (`@0x207f`); bit 4 sets mode 3, the world map. So sites 2, 5..8, 10 and 12 show
only while a scene waits there. `G[0xe402e]` is the site in play.

Four arrays of 30 by site are SCJUMP's, not SIINIT's: SETADVFLAG clears them (`SETADVFLAG@0x50`..`0x68`) and SCJUMP's
layers write them for the scene they queue at a site: `G[0x636674]` the scene, `G[0x636692]` its priority (SETADVFLAG
sets 0x7fffffff; SCJUMP writes only over a larger one, `SCJUMP@0x1f10`..`0x1f2d`), `G[0x6366b0]` the mark drawn
over the site (texture x 0x164 + 0x56 × value, `TOWN@0x15b4`..`0x15e5`) and `G[0x6366ce]` [5] the characters drawn
at it (`TOWN@0x138f`..`0x1405`).

DEAL (mode 7) plays music 4 and runs SETEQUIP; for a site with a script it copies the shop number, the background,
the figure, the keeper and the seven voices into `G[0x637b19]` and `G[0x637caa]`..`G[0x637cb3]`
(`DEAL@0x4b`..`0xc5`) and calls the script (`@0xc8`..`0xcf`); then SCJUMP looks for a scene in context 13 and DEAL
returns to mode 6 (`@0x151`..`0x1f9`). Its other branch, the site's name in the message history and MES
(`@0xd5`..`0x14e`), is for a site without a script, which TOWN never sends to DEAL.

Against amayui: amayui has no town of sites (its castle is REIGN); this is closer to Kamidori's SIINIT, keyed by town
site. TOWN first walks `start_chain_script_ids` (below).

### SHINIT (the general store's offers, on demand) and SHINIT2 (the shop mark)

SHINIT sits in slot 0 of `shinit_chain_script_ids` (`INIT2@0x1fe`) and `$2$SHINIT` in slot 2 (`$2$AUTORUN@0xaa`);
`$1$SHINIT` is a bare exit. MART, the buy screen SHOP runs (`SHOP@0x878`), clears the offers (`MART@0xa6e`..`0xa73`)
and walks the chain (`@0xa78`..`0xaad`). The selector is `shop_in_play` `G[0x637b19]`: both write only for shop 1
(`SHINIT@0x0`, `$2$SHINIT@0x0`), the 雑貨屋.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x637b1a]` | 1 | 1..89; `$2$` 90..107 | 107 items, 107 distinct | `shop_offer_items`: the item offered. |
| `G[0x637be2]` | 1 | 1..89; `$2$` 90..107 | 96..62400; `$2$` 40..4400 | `shop_offer_prices`: its price; MART keeps the price by item (`MART@0xab0`..`0xb37`) and charges the sum (`@0x99f`..`0x9eb`). |

Offers are gated as they are written: 51 of the base's 89 open when the clear count `G[0xe86e]` is at least 1 or a story
flag is set (flags 21, 41, 61, 81, 101, 104, 511, 514, 515, 531, 1021, 1041, 7012 and 9008..9011, by `G[0xfc8 + n −
1]`), the other 38 always; all 18 of `$2$SHINIT` need flag 8001 (`G[0x2f08]`), 17 of them or a clear. MART lists an
offer only when its item and price are set and its item's category `G[0x4093ea + item]` has a tab in
`item_category_tabs` (`MART@0xab0`..`0xb37`), and sorts by `G[0x406cda]` (`MART@0xb4a`). PAWN sells; SHOP sets
`G[0x637b18]` to the choice − 3 before it (`SHOP@0x87e`). A purchase leaves no record of its own.

SHINIT2 (boot) is 89 `bit-set`s of bit 4 into the item source bits, one for each item SHINIT offers, and
`$2$SHINIT2` 18 more for `$2$SHINIT`'s; `$1$SHINIT2` is a bare exit.

Against amayui: one shop instead of two, prices in the table instead of ITINIT's three columns, gates on the clear
count instead of the goddess rank; the background, keeper and voices come from the site (SIINIT), not from SHINIT.

### ORINIT (fortunes)

Leader `GS[0x20fae]`, the name, capacity 100. 15 fortunes, all in the base, in five kinds of three grades (人, 地,
天): 1..3 経験の占術, 11..13 相性の占術, 21..23 成長の占術, 24..26 判定の占術, 27..29 個数の占術. `$1$ORINIT` and
`$2$ORINIT` are bare exits. AUGURATE, the 占い屋's script, sells them.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x63cebf]` | 10 | 0..5 | 15 | 1..100, 8 distinct | `fortune_effects`, summed over the fortunes in effect: 0 the experience bonus in percent (`ADDEXP@0x37`, used as 100 + sum, `@0x19f`), 1 the union proficiency gained, 1 + sum (`ADDEXP@0x31b`..`0x335`), 2 the growth bonus in percent on a level-up (`ADDEXP@0x88`, `@0x7d0`), 3 more drop rolls (`COMMITBTL@0x62e`), 4 and 5 the least and most extra items when gathering or digging (`FIELD@0x3a6`, `@0x3f7`, applied `@0xb25c`..`0xb289`). DRAWFRAME marks the kinds in effect (`DRAWFRAME@0x86`..`0xbb`). |
| `G[0x63d2a7]` | 1 |  | 15 | 10..290, 15 distinct | `fortune_orders`: AUGURATE sorts the 100 by it (`AUGURATE@0xa91`). |
| `G[0x63d30b]` | 1 |  | 15 | 50..15000, 8 distinct | `fortune_prices`: the price; AUGURATE lists the fortunes with one (`AUGURATE@0xac3`) and charges it per use bought (`@0x9b3`, `@0x195a`). |
| `GS[0x20fae]` | 1 |  | 15 | 経験の占術・人 / 経験の占術・地 / 経験の占術・天 | `fortune_names`: the name (`AUGURATE@0x17db`). |
| `GS[0x21012]` | 3 | 0..1 | 15 | 【 経験の占術・人 】 / 【 経験の占術・地 】 / 【 経験の占術・天 】 | `fortune_texts`: column 0 the heading, 1 the description, drawn for the fortune in view `G[0x63cebe]` (`AUGURATE@0x1cc0`). |

How fortunes work: AUGURATE lets the player buy uses, at most 99 − held (`AUGURATE@0xad1`..`0xae6`), adds them to the
fortune's count `G[0x80a20 + fortune]` (`@0xd29`..`0xd3e`) and takes the money, `G[0x80637]` (`@0x1e95`); the money
spent is added to `G[0xecbd5]` (`@0xe5c`). A fortune is in effect while its count is above 0. On leaving a
labyrinth's stage FIELD takes one from every count (`FIELD@0x11e81`..`0x11ecd`). The counts are saved, and also kept
in the shared profile at a clear (`GAMECLEAR@0xd22`) and loaded back at a new game (`GAMESTART@0x10c4`). Amayui has
no fortunes.

### ALINIT (recipes: the furnace and the workshop)

Leader `G[0x637cb6]`, the product, capacity 1000. 270 recipes, in two ranges: 1..66 (66, base only) are the
furnace's, whose products are items 4001..4125 of category 6 (ルン, レルン, ケール …) made from items 301..418;
501..725 (204: base 155, `$1$` 24, `$2$` 25; `$2$` is 701..725) are the workshop's, any other item. FURNACE lists the
recipes whose product's category `G[0x4093ea + item]` is 6 (`FURNACE@0xcf2`..`0xd5e`), ALCHEMY those whose product's
category has one of its tabs (`ALCHEMY@0xd00`..`0xd60`). Every array sits on the 1000 grid from `G[0x637cb6]` up to
`G[0x63cebd]`; one read array is never written. The two † rows are not recipe arrays: each layer ends with a run of
`bit-set` into the item source bits `G[0x3b0662 + item]` for each product, bit 5 for the furnace's 66 and bit 3 for
the workshop's 204 (`ALINIT@0x2df5`..), which the tool reads at other bases.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x3b05e4]` † | 3 | 0..2 | 76 | 8..24, 2 distinct 8×114, 24×21 | Not ALINIT's: bits 3 and 5 of the item source bits (above). |
| `G[0x3b0e5b]` † | 1 |  | 69 | 8..24, 2 distinct 8×54, 24×15 | Not ALINIT's: the same. |
| `G[0x637cb6]` | 1 |  | 270 | 1..4125, 270 distinct | `recipe_outputs`: the item it makes, through ADDITEM (`ALCHEMY@0x11f2`..`0x1255`); FURNACE and ALCHEMY skip a recipe without one. |
| `G[0x63809e]` | 5 | 0..4 | 270 | 201..2750, 155 distinct | `recipe_ingredient_items`: the ingredients, items (`ALCHEMY@0xb6e`..`0xbb7`, `@0xc32`..`0xc6d`; DRAWMIX, SELNUM). |
| `G[0x639426]` | 5 | 0..4 | 270 | 1..30, 11 distinct | `recipe_ingredient_counts`: how many of each. |
| `G[0x63a7ae]` | 3 | 0..1 | 142 | 21..8001, 11 distinct | `recipe_required_flags`: story flags that must all be set (`ALCHEMY@0x10eb`..`0x1142`); workshop recipes only, 8001 on 47. |
| `G[0x63bf1e]` | 1 |  | 144 | 1..53, 20 distinct | `recipe_characters`: a character who must be in the party: ALCHEMY marks the characters of the party's units (`G[0x817f8 + slot]` bit 0, `G[0x81280]`, `G[0x3c1f24]`; `ALCHEMY@0xc90`..`0xcff`) and drops the recipe when its character is not among them (`@0x119f`..`0x11ce`). 52 furnace recipes name 13 (クーナ). |
| `G[0x63c306]` | 1 |  | 103 | 8..50, 9 distinct | `recipe_character_min_levels`: the character's level, `character_levels` `G[0x81be0 + character]`, must be at least this (`ALCHEMY@0x11cf`..`0x11e4`). |
| `G[0x63c6ee]` | 1 |  | 205 | 1..1, 1 distinct 1×205 | `recipe_open_after_clear`: with it set and the clear count `G[0xe86e]` at least 1, the flag and character tests are skipped (`ALCHEMY@0x10c8`..`0x10e4`); every furnace recipe and 139 of the workshop's. |
| `G[0x63cad6]` | 1 |  | 204 | 30..10000, 69 distinct | `recipe_costs`: the workshop's price per make (`ALCHEMY@0xa28`, `@0x2375`); the furnace's recipes have none, and FURNACE reads none. |

Read and never written: `G[0x63b366]` [3], story flags any of which bars the recipe (`ALCHEMY@0x1145`..`0x119c`).

How recipes work: there is no unlocked flag. ALCHEMY and FURNACE test each recipe as they list it
(`ALCHEMY@0x1098`..`0x11f1`, `FURNACE@0x10a9`..): a recipe whose product's category is 1 is dropped while the player
holds one (ALCHEMY allows 1 − held of such an item and 99 − held of others, `ALCHEMY@0xdb2`..`0xde9`); then the
clear test, the flags and the character. ALCHEMY takes the ingredients, gives the product through ADDITEM
(`@0x11f2`..`0x1255`), takes the summed cost from the money (`@0x1365`..`0x136c`) and adds it to `G[0xecbd4]`
(`@0x136f`). FURNACE draws its materials as a grid of five rows of eight: INIT2 writes the forty items into
`G[0x636768]` [40] (401..408, 411..418, 421..428, 431..438, 301..308; `INIT2@0x11d`..`0x131`), and FURNACE fills
`G[0x636790 + item]` [5000] with each one's grid index, −1 for the rest (`FURNACE@0x172`..`0x1b0`), which it and DRAWMIX
read; it draws each one's name `GS[0x18781 + item]` and holding (`FURNACE@0x266c`..`0x27e6`).

Against amayui: amayui's 1000 grid carries a kind (item or facility), goddess rank, held items, five and five flags
and the first make's 女神力, and keeps the unlocked flags and made counts in saved cells; labyrinth's has no kind, three
and three flags, a character and level, a cost and the open-after-clear flag, and keeps nothing.

### IMINIT (equipment growth)

No name array: IMINIT keys its arrays by item id on ITINIT's 5000 grid. Leader `G[0x61ce9f]`, the price of each level,
stride 10, capacity 5000, with the other six written arrays declared: a level's twelve values are written through a
local pointer (`lookup-array-2d (local-ptr) (global-int 0x52ee07) item 0x78 (12 × L + k)`, `IMINIT@0xe`) ahead of the
price, and its material counts too. 273 items, ids 1001..2768: base 215, `$1$` 29 (1071..2765), `$2$` 29
(1022..2768). The grid runs from `G[0x4b395f]` up to `G[0x62904e]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x4b395f]` | 11 | 0..8 | 273 | 1..20, 4 distinct 1×6, 4×96, 17×104, 20×1230 | `equipment_growth_levels`: set for each level the item has (up to 9). IMPROVE offers an item with column 0 and counts its levels (`IMPROVE@0xcab`..`0xd63`, `@0x20bb`); DRAWARM draws a mark per level (`DRAWARM@0xb9d`..`0xc37`). Only whether a column is set is read; what the value means is not established. |
| `G[0x4c1037]` | 10 | 2..8 | 110 | 5..242, 35 distinct | `equipment_growth_skills`: from level L on, it replaces the item's skill, `item_skills` `G[0x46d57a + item]`, in `G[0x3b24f5]` (`CALCARM@0x133`..`0x150`), which CALCREVISE copies into the unit (`CALCREVISE@0x442`) and DRAWARM draws (`DRAWARM@0x3d8`..). Likely a skill, as amayui's; not established. |
| `G[0x52ee07]` | 120 | 0..105 | 271 | 1..30, 10 distinct | `equipment_growth_stat_bonuses`: twelve values a level, level L at 12 × L + k: CALCARM adds the levels reached to ITINIT's twelve `G[0x46e902 + 12 × item + k]` (`CALCARM@0xce`..`0x119`). |
| `G[0x5c15c7]` | 10 | 0..6 | 38 | 1..10, 5 distinct 1×1, 2×2, 3×2, 5×34, 10×13 | `equipment_growth_extra_values`: one value a level added to ITINIT's 痛打 bonus, `item_extra_bonuses` `G[0x47d362 + item]`, in `G[0x3b24f4]` (`CALCARM@0x11c`..`0x12e`; CALCREVISE@0x429). |
| `G[0x5d9c67]` | 5 | 0..2 | 251 | 217..2735, 47 distinct | `equipment_growth_material_items`: up to three materials, items (`IMPROVE@0xa8c`..`0xac3`, `@0xb7d`..`0xbc2`). |
| `G[0x5dfe0f]` | 50 | 0..42 | 251 | 1..24, 18 distinct | `equipment_growth_material_counts`: how many of material k level L takes, at 5 × L + k (`IMPROVE@0xac3`, `@0xbc2`, `@0xc5c`). |
| `G[0x61ce9f]` | 10 | 0..8 | 273 | 100..30000, 11 distinct | `equipment_growth_prices`: the price of level L (`IMPROVE@0xaed`, `@0xb24`, `@0x2248`). |

Read and never written: `G[0x4cd387]` [80], eight values a level that CALCARM adds to ITINIT's `G[0x41091a + 8 × item +
k]` (`CALCARM@0x9d`..`0xcb`). `G[0x5cd717]`..`G[0x5d9c66]` (50,000 cells), between the extra values and the materials,
is neither written nor read. The level reached is `G[0xa03c4 + item]`, saved: IMPROVE adds the levels bought to it
(`IMPROVE@0x10a6`..`0x10bb`) and adds the money spent to `G[0xecbd4]` (`@0x126c`); GAMECLEAR keeps it in the shared
profile (`GAMECLEAR@0xd15`) and GAMESTART loads it back (`GAMESTART@0xedf`). CALCARM sums up to the level `G[0x3b24df]`
for the item `G[0x3b24de]`.

Against amayui: the same plan (levels by item, a price and values a level), but labyrinth's level has twelve values
instead of thirteen, a price and three materials instead of none, and no next item.

### The item source bits

`G[0x3b0662 + item]` [5000] gathers where an item can be had, one bit each, from five tables and their fragments: bits 0
and 1 DIINIT (gathering and digging; "Stages, their maps and the field"), bit 2 EBINIT (an enemy drops it), bit 3 ALINIT
(a workshop recipe makes it), bit 4 SHINIT2 (the shop sells it), bit 5 ALINIT (a furnace recipe makes it). INFOIT draws
one mark for each of bits 0..4, lit when set (`INFOIT@0x272d`..`0x279c`); no script reads bit 5. Against amayui: the
same array and bits 0..4; bit 5 is new.

### CLOSE and START (chains without a table)

- **CLOSE** (`close_chain_script_ids` `G[0x64ade9]`, `INIT2@0x212`): ALLMAP walks it on entering the world map
  (`ALLMAP@0x45`..`0x82`, as row 0 of `lookup-array-2d (global-int 0x64ade9) 0x0 0x20`). CLOSE and its two fragments
  are bare exits.
- **START** (`start_chain_script_ids` `G[0x64ae09]`, `INIT2@0x217`): TOWN walks it on its first entry, when
  `G[0xe402d]` is 0, which it then sets to 1 (`TOWN@0x11f`..`0x174`, as row 1 of the same array, which is
  `G[0x64ae09]`). START and its fragments are bare exits.

### What is saved

- **Not saved:** every array of AMINIT2, WDINIT, SIINIT, SHINIT, SHINIT2, ORINIT, ALINIT and IMINIT, the item source
  bits, the town's music and background, the furnace's grid (`G[0x636768]`, `G[0x636790]`), DEAL's copies and
  `shop_in_play` (`G[0x637b18]`..`G[0x637cb3]`), the fortune in view `G[0x63cebe]`, the map's list
  (`G[0x63553f]`..`G[0x6355a4]`) and the ornament list and countdowns (`G[0x6355a5]`..`G[0x63566d]`): all above the
  prefix.
- **Saved, fed by these tables** (below the prefix):

| cells | holds | written by | read by |
|---|---|---|---|
| `G[0xe3fc9 + area]` | the area's state: bit 0 listed, 1 open, 2 a scene queued on arrival | AMINIT, ALLMAP@0x117..0x149, @0x30d, @0x3b9 | ALLMAP |
| `G[0xe3fc8]` | the area in play | ALLMAP, FIELD@0x11f0d | SIINIT, SELSTAGE, FIELD |
| `G[0xe3fc5]`, `G[0xe3fc6]` | the map's scroll | ALLMAP@0x403..0x411 | ALLMAP |
| `G[0xe402d]` | the town was entered (START walked) | TOWN@0x12d | TOWN |
| `G[0xe402e]` | the site in play | TOWN, SC1000 | DEAL, TOWN |
| `G[0xe402f + site]` | the site's state bits (rebuilt on every pass) | TOWN@0xef7..0x1060 | TOWN |
| `G[0x80a20 + fortune]` | uses left of a fortune; also in the shared profile | AUGURATE@0xd29..0xd3e, FIELD@0x11e81..0x11ecd | ADDEXP, COMMITBTL, FIELD, DRAWFRAME |
| `G[0xa03c4 + item]` | the item's growth level; also in the shared profile | IMPROVE@0x10a6..0x10bb | CALCARM via `G[0x3b24df]`, CALCREVISE, DRAWARM |
| `G[0xecbd4]` [2] | money spent at the workshop (0) and the fortune teller (1); also in the shared profile | ALCHEMY@0x136f, IMPROVE@0x126c, AUGURATE@0xe5c | CHECKCONSUME (sets story flags at four sums each) |

## Stages, their maps and the field

A labyrinth's floor is a stage. FIELD, mode 4 of SYSTEM4 ("Boot"), plays it. Nine tables of this section are built at
boot by INIT2, in this order: LAINIT, OBINIT, STINIT2, HAINIT, DIINIT, CDINIT2, MIINIT, GMINIT and GEINIT (`INIT2@0x154`
..`0x1c9`); each append's AUTORUN then runs its layers of them ("Boot" above). Three are on demand, branch scripts the
game walks through a hook chain: MPINIT, a floor's map (`mpinit_chain_script_ids` `G[0x64ace9]`); STINIT, the stage in
play (`stinit_chain_script_ids` `G[0x64ad09]`); and CDINIT, a card object's card list (`cdinit_chain_script_ids`
`G[0x64ad29]`). Six more chains are a floor's events ("The stage chains" below). Most of the layout is amayui's,
shifted to other addresses; where a table is the same, its section says so and gives what differs.

### How FIELD plays a stage

A stage is `current_stage_id` `G[0xf07e]` (FIELD's own comment `Field StageNo=`). Its labyrinth and floor are STINIT2's
`G[0x13bcec]` and `G[0x13c0d4]`, which FIELD@0x7 and `@0x13` copy into `current_labyrinth_id` `G[0xf084]` and
`current_floor_number` `G[0xf085]` (ORGANIZE@0x7, `@0x13` do the same; SELSTAGE@0x10b3..0x10c6 too). The ids follow
the labyrinth: labyrinth L's floor f is stage 20 × (L − 2) + 10 + f (labyrinth 2 is 11..21, labyrinth 14 is 251 and
252), and labyrinth −1, the event battles (INFOEN@0x203b..0x21b5 shows イベント戦闘), is 900 + f (901..907).

On entry FIELD sets `field_active` `G[0xf082]` (FIELD@0x2aa), marks the stage visited in `stage_visited_flags`
`G[0x8024e]`, kept in the shared profile (FIELD@0x2d5; SELSTAGE@0x7c7..0x7da does the same), then builds the floor:
SETFIELD (FIELD@0x546) clears the floor map and its size and walks the MPINIT chain; SETSTAGE (FIELD@0x549) clears
STINIT's arrays and walks the STINIT chain (SETSTAGE@0x0..0x182). On a fresh entry (`floor_resume_state` `G[0xf087]`
0), FIELD@0x5e3..0x643 copies the BGM and the condition texts, FIELD@0x690..0x6bd the sortie limit, and FIELD@0x6d0
..0x6e3 clears `G[0x5280f]` [32][32] and copies MPINIT's map into the live `floor_map` `G[0x5178e]`. The floor's events
then run through the stage chains. SELSTAGE@0x9ca and ORGANIZE@0x7b..0x7e build the same stage for a preview and for
the sortie list.

### STINIT2 (the stage catalog)

Leader `G[0x13bcec]` (the labyrinth), capacity 1000. 106 records, ids 11..907: 95 in the base, 5 in `$1$` (231..233,
251, 252: labyrinths 13 and 14) and 6 in `$2$` (78, 79, 116, 117, 159, 160: two more floors of labyrinths 5, 7 and 9).
No layer writes a base id. The same as amayui's catalog but for the missing picture, progress cost and required units.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x13bcec]` | 1 |  | 106 | -1..14, 14 distinct | `stage_labyrinth_ids`: the labyrinth, −1 for the event battles 901..907; FIELD@0x7, ALLMAP@0x239, CHECKSTAGE@0x1d, INFOEN@0x10a0, ORGANIZE@0x7, SELSTAGE@0x735, TOWN@0xf93 |
| `G[0x13c0d4]` | 1 |  | 106 | 1..16, 16 distinct | `stage_floor_numbers`: its floor; FIELD@0x13, ALLMAP@0x284, CHECKSTAGE@0x167, ORGANIZE@0x13, SELSTAGE@0xc16 |
| `G[0x13c4bc]` | 1 |  | 21 | 2..9, 8 distinct | `stage_prerequisite_labyrinth_ids`: with the next, the stage that must be cleared first (CHECKSTAGE@0x127..0x196) |
| `G[0x13c8a4]` | 1 |  | 21 | 1..9, 7 distinct | `stage_prerequisite_floor_numbers`: that stage's floor |
| `G[0x13cc8c]` | 7 | 0..3 | 80 | 12..6605, 69 distinct | `stage_required_story_flag_ids`: flags that must all be set (CHECKSTAGE@0x90..0xc9) |
| `G[0x13e7e4]` | 7 | 0..1 | 18 | 141..7014, 4 distinct 141×15, 182×1, 7013×1, 7014×1 | `stage_forbidden_story_flag_ids`: flags none of which may be set (CHECKSTAGE@0xea..0x123) |
| `G[0x14033c]` | 1 |  | 105 | 1..70, 46 distinct | `stage_select_numbers`: a number SELSTAGE@0x1e43..0x1eb8 draws (draw-decimal-glyphs); likely the recommended level, as amayui's |
| `G[0x140724]` | 1 |  | 26 | 1..1, 1 distinct 1×26 | `stage_treat_as_cleared_flags`: 1 plays the stage with its cleared row of the turn limit and texts (FIELD@0x616, `@0xc893`; SETSTAGE@0x198; DRAWCHP@0x115a; SELSTAGE@0x1b8b, `@0x228a`) |
| `G[0x140b0c]` | 1 |  | 1 | 1..1, 1 distinct 1×1 | `stage_event_entry_flags`: stage 21 only; SELSTAGE@0x10a5..0x10f4 enters it at once (labyrinth, floor, `G[0x3b30]` 11), ALLMAP@0x22b..0x271 lists it on the world map; SELSTAGE@0x76d, `@0xc08`, `@0x1b16`, `@0x1d77`, `@0x20ca`, `@0x3443` |
| `G[0x140ef4]` | 1 |  | 105 | 6..12, 2 distinct 6×1, 12×104 | `stage_sortie_limits`: the most units the party deploys; FIELD@0x690..0x6bd copies it, clamped to 1..15, into `G[0x3b1a53]` (FELLOWDECK@0x1659 the same), which DRAWCHP@0x11ae and FIELD@0x54fe, `@0x5c82` read |
| `G[0x1412dc]` | 1 |  | 106 | 10..260, 24 distinct | `stage_sort_keys`: SELSTAGE@0x703 orders the floors by it (sort-indices-by-key-sum); INFOEN@0x10b5 |
| `GS[0x10713]` | 2 | 0..1 | 7 | 歯車の街デファル / 傀儡の森セア / 魔錬火山 | not an array: the labyrinths' names `labyrinth_names` `GS[0x10727]` [100], keyed by labyrinth, 13 names for 2..14 (INFOEN@0x214f) |
| `GS[0x1079b]` | 1 |  | 106 | 機械仕掛けの巡回廊 / 巨大歯車回廊 / 魔術源流の中枢部 | `stage_display_names`: AIM@0x445, INFOEN@0x21c8, SELSTAGE@0x1c95, STAGECLEAR@0x705 |

- The labyrinths' names come first in the base; the tool shows them as a stray string array of stride 2.
- A unit's stages: STINIT2 also writes `unit_stage_appearances` `G[0x2bc422]` [unit][1000], 1 where a unit appears in
  a stage (749 cells); INFOEN@0x203b..0x21b5 lists them as a unit's 出現ステージ, with イベント戦闘 for labyrinth −1.
- Opening: CHECKSTAGE (ALLMAP@0x184, TOWN@0xe8c) walks stages 0..999 with a labyrinth above 0. When the required flags
  are set, no forbidden flag is, and the prerequisite stage is cleared (`stage_cleared_flags` `G[0xf864]`), or the debug
  switch `G[0x64af0b]` is on, it sets bits 0 and 1 of `stage_availability_bits` `G[0xf094][stage]`; otherwise it clears
  bit 1 (CHECKSTAGE@0x1d..0x65). SELSTAGE@0x743 lists the stages of the labyrinth in play with bit 0 set.
- The cleared row: FIELD and SETSTAGE use row `stage_cleared_flags[stage] | stage_treat_as_cleared_flags[stage]` of
  STINIT's turn limit and condition texts, and SETSTAGE@0x185..0x1c2 the cleared conditions (STINIT below).

### STINIT (the stage in play)

STINIT is a branch per stage, each `eq (local-int 0x0) (global-int 0xf07e) N` then fixed writes, so a stage is a
branch, not a record: all 35,450 statically evaluable writes of the base sit under one such test. 106 stages, the same
as STINIT2's: 95 in the base (11..907), 5 in `$1$` (231..233, 251, 252) and 6 in `$2$` (78, 79, 116, 117, 159, 160);
no append rewrites a base stage. SETSTAGE clears every array below before it walks the chain (SETSTAGE@0x0..0x148), so a
stage keeps only what its branch writes. The layout is amayui's with more slots: 50 enemies (amayui 30) and 20
deployment points (amayui 10).

The header, single cells and short rows (`G[0x13acc3]`..`G[0x13acef]`), and the condition texts:

| cell | cells | stages | values | holds |
|---|---|---|---|---|
| `G[0x13acc3]` | 1 | 105 | 38 distinct (22502 most) | `stage_background_picture_id`: loaded on texture 0x48 (SETMAPTEX@0x7) |
| `G[0x13acc4]` | 1 | 105 | 0 (69), 10 colours | `stage_map_tint_color`: `set-polygon-color` (SETMAPTEX@0x233, DRAWMAP@0x198); SETSTAGE@0x0 clears it |
| `G[0x13acc5]` | 1 | 106 | 18 distinct (27, 24, 20 most) | `stage_bgm_id`: the BGM; FIELD@0x5e3..0x5e8 copies it into `G[0x57311]` and `G[0x57310]` on a fresh entry |
| `G[0x13acc6]` | 2 | 106 | 44, 45 (102 each); 50, 61, 62 | `stage_battle_bgm_ids`: by the side fighting, column 0 for side 1 and its allies, 1 for a hostile side (FIELD@0xbd5b..0xbd94), copied into `G[0x5177d]`, which BTL@0x10b6 takes; likely the battle BGM |
| `G[0x13acc8]` | 1 | 106 | 0 (103), −20 (3) | `stage_map_y_offset`: DRAWMAP@0x29b, `@0x2c9`, `@0x1734` and FIELD@0x10702..0x10874 subtract it from a drawn y |
| `G[0x13acc9]` | 1 | 105 | 128 (93), 80 (9), 153 (3) | `stage_cell_alpha`: the alpha DRAWMAP@0x56a colours a cell with (SETSTAGE@0x5 default 0xc0) |
| `G[0x13acca]` | 1 | 105 | 0x808080 (79), 9 more | `stage_cell_color`: that colour (SETSTAGE@0xa default 0xffffff) |
| `G[0x13accb]` | 2 | 0, 98 | 1 | `stage_turn_limit_outcome`: by cleared, 1 wins at the turn limit, 0 loses (FIELD@0xc8b6) |
| `G[0x13accd]` | 2 | 105 (177 cells) | 30 (97), 50 (75), 20, 15 | `stage_turn_limit`: by cleared, the turn limit (FIELD@0xc8a1) |
| `G[0x13accf]` | 1 | 106 | 0 | `stage_cleared_conditions_kept`: 0 lets SETSTAGE overwrite the conditions of a cleared stage (SETSTAGE@0x1ad) |
| `G[0x13acd0]` | 3 | 0 | — | `stage_victory_capture_object_slots`: one of these object slots held by side 1 wins, −1 every base (FIELD@0xe489..0xe598); only SETSTAGE's override writes it |
| `G[0x13acd3]` | 1 | 39 | −1 (20), −2 (19) | `stage_victory_defeat_unit`: the enemies to defeat to win (FIELD@0xe599..0xe769) |
| `G[0x13acd4]` | 1 | 40 | flags | `stage_victory_story_flag`: a flag that must be set to win (FIELD@0xe76a..0xe78e) |
| `G[0x13acd5]` | 1 | 79 | 2 | `stage_defeat_base_loss_mode`: how losing bases loses (FIELD@0xe306..0xe42b) |
| `G[0x13acd6]` | 1 | 0 | — | `stage_defeat_story_flag`: a flag that loses the stage (FIELD@0xe42c..0xe45d) |
| `G[0x13acd7]` | 5 | 2 (`$2$`) | 2, 1 (slots 1..4) | `stage_side_alliances`: by side, its alliance (FIELD@0xbd5b, `@0xe5e7`; CALCBTPARAM@0xcc, CALCREVISE@0x20e, CALCSUPPORT@0xd47, COMMITBTL@0xd0, SETEN@0x30a, STATUS@0x1e34) |
| `G[0x13acdc]` | 20 | 106 (205 cells) | −1 (32), pictures | `stage_tile_picture_ids`: by tile graphic 1..19, the floor's picture for it (SETMAPTEX@0xa2..0xd6, DRAWMAP@0x9f9) |
| `GS[0x1078b]` | 2 × 6 | 106 | 全ての敵の撃破, 自軍拠点の制圧, ５０ターン経過 … | `stage_condition_texts`: by cleared, three victory and three defeat texts |
| `GS[0x10797]` | 4 | 106 | empty | written empty by every stage, not read |

- The cleared conditions: SETSTAGE@0x185..0x1c2 sets `G[0x3b1efa]` to 90, then, when the stage is cleared or treated
  as cleared and `stage_cleared_conditions_kept` is 0 (every stage), copies 0, 0, 0, 0, 0, 1, 0 over `G[0x13acd0]`..
  `G[0x13acd6]`: a cleared stage has no victory condition and is lost only by losing every base, so it is won by
  lasting to the turn limit, which `stage_turn_limit_outcome[1]` (1 in 98 stages) makes a win. The victory and defeat
  rules are amayui's (see its STINIT section); FIELD's own 全滅 test (FIELD@0xe2e9..0xe305) loses whatever the stage
  writes.
- The turn limit: when the turn `G[0xf092]` equals `stage_turn_limit[row]`, FIELD@0xc88c..0xc8dd ends the battle, won
  (`G[0x3b1a9b]` 1) when `stage_turn_limit_outcome[row]` is set, else lost (2).
- The condition texts: on a fresh entry FIELD@0x5f2..0x63b copies row (cleared or treated as cleared) of
  `GS[0x1078b][2][6]` into `GS[0xbc1]`..`GS[0xbc6]`; STAGEREADY rewrites them for 19 floors.
- The pictures: SETMAPTEX@0x94..0xd6 loads tile graphic k (1 to 19, LAINIT's `terrain_tile_graphics`) from the stage's
  `stage_tile_picture_ids[k]` when positive, else from LAINIT's default `G[0x297567][k]`.

The object slots, 50 a stage (slots 1 to 48 written):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x13acf0]` | 1 | 105 | 2,945 | 1..25 | `stage_object_tile_x`: its x (DRAWOBJ@0x43, FIELD@0x92f, CALCOCC@0x87, SETOCC@0x17d, the RTN_ routines …) |
| `G[0x13ad22]` | 1 | 105 | 2,945 | 1..21 | `stage_object_tile_y`: its y |
| `G[0x13ad54]` | 1 | 105 | 2,945 | 45 distinct (23, 28, 5 most) | `stage_object_type_ids`: its kind (OBINIT id); SETOBJ@0xd copies them into the live `G[0x3b1a21]` [50]; AIM@0x2ee, FIELD@0x577, SELSTAGE@0x9ea, SETMAPTEX@0x131 |
| `G[0x13ad86]` | 1 | 105 | 106 | 1 (slots 1, 2) | `stage_object_base_value`: its weight as a base (FIELD@0xe360, `@0xe38e`) |
| `G[0x13adb8]` | 1 | 105 | 2,155 | 276 distinct (2, 1 most) | `stage_object_primary_param`: its payload by kind: a 玄磨ポイント for 古びた石碑 (FIELD@0xb3bd), a card list (FIELD@0xab73), a dig table (FIELD@0xb2e6); CHECKOBJ@0x2f4, SETOBJ@0x59, SELSTAGE@0xa7f |
| `G[0x13adea]` | 1 | 103 | 778 | 16 distinct (1, 5, 2 most) | `stage_object_secondary_param`: CHECKOBJ@0x388, FIELD@0xa506..0xa61c, the RTN_ routines |
| `G[0x13ae1c]` | 1 | 94 | 274 | 2..7 | `stage_object_reinforcement_interval_turns`: the turns between its spawns (FIELD@0xd743..0xd797) |
| `G[0x13ae4e]` | 1 | 94 | 274 | 3..20 (5, 6 most) | `stage_object_reinforcement_spawn_limit`: how many times it spawns (FIELD@0xd751) |
| `G[0x13ae80]` | 1 | 105 | 2,945 | 7 (2,290), 4, 1, 3 | `stage_object_difficulty_mask`: a bit by difficulty (SETOBJ@0x12b, SELSTAGE@0xf34) |
| `G[0x13aeb2]` | 7 | 2 | 2 (column 0) | 1447, 44 | `stage_object_required_story_flags`: flags that must all be set (SETOBJ@0x171, SELSTAGE@0xf6e) |
| `G[0x13b010]` | 5 | 28 | 44 (column 0) | 28 distinct | `stage_object_forbidden_story_flags`: flags none of which may be set (SETOBJ@0x1d2, SELSTAGE@0xfcf) |
| `G[0x13b10a]` | 5 | 2 (`$2$`) | 10 | 8062, 8063 | `stage_object_use_story_flags_by_side`: by side, a flag its use sets (FIELD@0x9ecd..0x9eed) |

- Placing: SETOBJ@0xd copies the kinds into the live kinds, and SETOBJ marks a slot present by difficulty, flags and its
  kind's mode, as amayui's. INIT2's load restore runs SETOBJ again (below). FIELD@0xa136..0xa1d7 dispatches a used
  object by its kind (`value-switch-jump` on the live kind): 1 base, 2..4, 5 魔物の渦, 6 転移門, 7 宝箱, 8 財宝, 15 and 16
  回復の羽, 17..25 the hazards, 26 出撃の旗, 28 女神カード取得, 29, 31 and 32 採取 and 発掘, 41 古びた石碑, 61..67 the devices.
- 古びた石碑 (kind 41): FIELD@0xb319..0xb408 makes it kind 42 (玄磨の石碑) held by side 1, then gives the 玄磨ポイント its
  primary parameter names (`genma_point_in_play` `G[0x2aef3c]`, ADDGEM; "GMINIT and GEINIT" below).

The enemy slots, 50 a stage (slots 1 to 44 written):

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x13b204]` | 1 | 104 | 1,909 | 1..23 | `stage_enemy_spawn_tile_x`: its x (FIELD@0xaa5) |
| `G[0x13b236]` | 1 | 104 | 1,909 | 1..21 | `stage_enemy_spawn_tile_y`: its y |
| `G[0x13b268]` | 1 | 94 | 486 | 4..18 | `stage_enemy_spawn_object_slot`: the object it is born from (FIELD@0x9a4, `@0xd672`) |
| `G[0x13b29a]` | 1 | 103 | 1,913 | 2 (1,902), 4, 3 | `stage_enemy_side_ids`: its side (FIELD@0x9f8, ADDEN@0x93) |
| `G[0x13b2cc]` | 1 | 104 | 1,937 | 7 (1,704), 4 | `stage_enemy_difficulty_mask`: `check-bit` by the difficulty `G[0xe872]` (FIELD@0x5b4a, SELSTAGE@0xdf7) |
| `G[0x13b2fe]` | 1 | 52 | 308 | 2 (242), 4, 1 | `stage_enemy_excluded_runs_mask`: bit 0 leaves it out of an uncleared run, bit 1 a cleared one, bit 2 once defeated (FIELD@0x5b67..0x5bb9, SELSTAGE@0xe14) |
| `G[0x13b330]` | 1 | 39 | 88 | 1 | read only by SELSTAGE@0x2360; not decoded |
| `G[0x13b362]` | 1 | 93 | 485 | 1 (481), 3 (4) | `stage_enemy_random_selection_weight`: nonzero puts it in its object's spawn list in place of placing it (FIELD@0x9b0, `@0xd65a`) |
| `G[0x13b394]` | 1 | 104 | 1,951 | 204 distinct | `stage_enemy_unit_id`: its unit (FIELD@0x5b34, `@0xa58`; ADDEN@0xb; SELSTAGE@0xda8) |
| `G[0x13b3c6]` | 1 | 104 | 1,951 | 48 distinct (50, 45, 15 most) | `stage_enemy_min_level`: SETEN@0x235..0x251 raises the level to it |
| `G[0x13b3f8]` | 1 | 104 | 1,951 | 49 distinct (55, 60, 25 most) | `stage_enemy_max_level`: copied into `G[0x3b2392]` (SETEN@0x256..0x26b) |
| `G[0x13b42a]` | 1 | 104 | 1,951 | 1 (1,839), 2 (112) | `stage_enemy_auto_level_scale_divisor`: the step of the level's rise with `G[0x50f46]`, else the unit's own (SETEN@0x1cd..0x22e) |
| `G[0x13b45c]` | 3 | 42 | 633 | 87, 80, 61, 304 … | `stage_enemy_movement_routine_ids`: copied into the unit's `G[0x77d51]` [3] (SETEN@0x78..0xa0); likely the move routines |
| `G[0x13b4f2]` | 3 | 0 | 0 | — | `stage_enemy_battle_routine_ids`: copied into `G[0x77e7d]` [3] (SETEN@0xa5..0xc2); never written |
| `G[0x13b588]` | 7 | 10 | 14 (column 0) | 1441..1457 | `stage_enemy_required_story_flags`: flags that must all be set (FIELD@0x5bd7..0x5c17) |
| `G[0x13b6e6]` | 5 | 10 | 14 (column 0) | 6171..6179 | `stage_enemy_forbidden_story_flags`: flags none of which may be set (FIELD@0x5c38..0x5c78) |

- The test: FIELD label_5b2f (`@0x5b2f`..`0x5c7c`) admits a slot with a unit, in the difficulty, not excluded from this
  run, and with its flags; FIELD@0x993..0xce3 places the admitted slots at the floor's start and FIELD@0xd645..0xd70e
  walks them for an object's spawns. `G[0x44bf4][stage][slot]` counts a slot's defeats (FIELD@0x5b99).

The deployment points, 20 a stage (slots 1 to 12 written), and the cells after them:

| array | cells per slot | stages | cells | values | holds |
|---|---|---|---|---|---|
| `G[0x13b7e0]` | 1 | 105 | 1,094 | 1..21 | `stage_deploy_point_tile_x`: its x (FIELD@0xde2, `@0x5a20`; FELLOWDECK@0x16cd) |
| `G[0x13b7f4]` | 1 | 105 | 1,094 | 1..22 | `stage_deploy_point_tile_y`: its y |
| `G[0x13b808]` | 1 | 20 | 66 | 1..14 | `stage_deploy_point_unit_ids`: a party member put on it (FIELD@0xeef..0xf2e; FELLOWDECK@0x1734) |
| `G[0x13b81c]` | 1 | 12 | 34 | 1 | `stage_deploy_point_first_visit_only`: places that member only while the stage is not cleared (FIELD@0xefd; FELLOWDECK@0x1742) |
| `G[0x13b830]` | 5 | 12 | 90 | 10000 (64), 22..45 | `stage_deploy_point_required_story_flags`: flags that must all be set (FIELD@0x5a92..0x5aa4; FELLOWDECK@0x1901) |
| `G[0x13b894]` | 5 | 0 | 0 | — | `stage_deploy_point_forbidden_story_flags`: flags none of which may be set (FIELD@0x5aec; FELLOWDECK@0x195b); never written |
| `G[0x13b8f8]`..`G[0x13b903]` | 12 | 0 | 0 | — | cleared by SETSTAGE, never written by a stage |

### MPINIT (a floor's map)

MPINIT is a branch per floor, each `eq (global-int 0xf084) L` and `eq (global-int 0xf085) F` joined by `and` (labyrinth
−1 compares with a local holding −1, MPINIT@0x3d83). 105 floors: 94 in the base (labyrinths 2..12, 87 floors, and
labyrinth −1's 7), 5 in `$1$` (labyrinth 13 floors 1..3, 14 floors 1..2) and 6 in `$2$` (labyrinth 5 floors 8, 9; 7
floors 6, 7; 9 floors 9, 10). Labyrinth 2 has 7 maps for 8 stages: stage 21 (floor 11) is the event entry and has none.

A branch writes `floor_width` `G[0x58394]` and `floor_height` `G[0x58395]` (8..26 and 8..22), then every cell of rows
1..2h and columns 1..2w of `floor_map_template` `G[0x57313]` [65][65]. A floor's cell (x, y) is entry (2y, 2x) (DRAWCH@
0x174..0x190 reads a unit's cell so), and the entries between two cells hold what lies between them; the odd-odd
corners are always 0. The values are LAINIT terrain ids (0 none): the cells mostly 2, 0, 13; the entries between
mostly 0, then 2, 13, 1. SETFIELD clears the template, the width and the height before the walk. FIELD@0x6dc..0x6e3
copies the template into the live `floor_map` `G[0x5178e]` [65][65] on a fresh entry, which MVSEEK, DRAWCH, BTL,
CALCOCC, CALCSUPPORT, ATSEEK and BOMBSEEK read, and which STAGEREADY and STAGERAID change through SETLAND.

### LAINIT (terrain)

Leader `GS[0x10b83]` (the name), capacity 40. 36 records, ids 1..39, all in the base (no `$n$LAINIT` writes anything).
Several ids share a name (平地 eleven times) and differ in their state and tile graphic. The same table as amayui's, with
a footstep sound added.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x297387]` | 1 |  | 36 | 1..19, 12 distinct | `terrain_tile_graphics`: the tile graphic DRAWMAP@0x77e.. draws (its picture `stage_tile_picture_ids`) |
| `G[0x2973af]` | 1 |  | 34 | 1..1, 1 distinct 1×34 | not decoded: 0 for ids 1 and 3; DRAWMAP@0x527, DRAWMINIMAP@0x999, SETROOM@0x3e5 test it |
| `G[0x2973d7]` | 1 |  | 11 | 1..1, 1 distinct 1×11 | not decoded: 1 for 11 平地 and 進行不可 kinds; DRAWMAP@0x725 |
| `G[0x2973ff]` | 1 |  | 36 | 1..3, 3 distinct 1×18, 2×14, 3×4 | `terrain_layers`: 1 or 2 by pair (the second id of a pair has 2), 3 the 隠し平地 kinds; CALCOCC@0x41c, DRAWMAP, DRAWMINIMAP, FIELD@0x7a2, MVSEEK@0x63d, SETLAND@0x91 and three more |
| `G[0x297427]` | 1 |  | 19 | 2..7, 6 distinct | `terrain_element_ids`: likely the terrain's element by INIT2's element names (冷却 3 for water, 火炎 4 for lava, 電撃 5 for 電撃流, 地脈 2 for 沼地); CALCSUPPORT@0x638, DRAWMINIMAP@0x237, STATUS@0x173c |
| `G[0x29744f]` | 1 |  | 36 | 1..3, 3 distinct 1×23, 2×11, 3×2 | `terrain_movement_costs`: 2 for water and lava, 3 for 沼地 (MVSEEK@0x5cd; FELLOWPREPARE@0x1f50, STATUS@0x167d) |
| `G[0x297477]` | 3 | 0..2 | 22 | 11..40, 8 distinct | `terrain_required_skill_ids`: skills that let a unit in (MVSEEK@0x6af..0x6e3, FIELD@0x42d4): 11 探索 for the hidden, 22 潜水 water, 23 耐熱 lava, 24 耐電, 21 土流 沼地, 16 飛行 崖 and 空中, 40 進行不可 for the impassable |
| `G[0x2974ef]` | 1 |  | 28 | 22023..22033, 5 distinct | `terrain_footstep_sound_ids`: the sound effect FIELD@0x9b7f..0x9bdd plays as a unit steps on it |
| `G[0x297517]` | 1 |  | 20 | 22025..22032, 6 distinct | `terrain_battle_picture_ids`: likely the picture BTL@0x221b..0x2230 loads for a unit standing on it |
| `G[0x29753f]` | 1 |  | 11 | 1..1, 1 distinct 1×11 | `terrain_battle_picture_draw_modes`: BTL@0x2841..0x285d; 1 for the water, lava and 電撃 kinds |
| `GS[0x10b83]` | 1 |  | 36 | 平地 / 平地 / 隠し平地 | `terrain_names` |

- The default tile pictures `terrain_tile_default_picture_ids` `G[0x297567]` [20], keyed by tile graphic, follow the
  records cell by cell (12 cells, `G[0x297568]`..`G[0x29757a]`, reported outside); SETMAPTEX@0x94 uses one where the
  stage has none.
- The skills are SKINIT ids (id 1 防御, 11 探索, 16 飛行, 21 土流, 22 潜水, 23 耐熱, 24 耐電, 26 薄氷, 40 進行不可, 51 発掘,
  52 開錠, 76 毒無効): the 水上 kinds also take 16 and 26.

### OBINIT (map object kinds)

Leader `GS[0x10bab]` (the name), capacity 100. 48 records, ids 1..83: 45 in the base, 3 in `$2$` (81 ロキの扉, 82
嵐燐EV, 83 ロキ家の抜け道). The same table as amayui's: the consumers below are amayui's at the same offsets where both
are cited.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x29757c]` | 1 |  | 48 | 22046..33555281, 45 distinct | `object_type_picture_ids`: SETMAPTEX@0x252 loads it; ロキの扉's id carries layer 2 in its high byte |
| `G[0x2975e0]` | 1 |  | 48 | 60..120, 9 distinct | `object_type_picture_widths`: DRAWOBJ@0x131 |
| `G[0x297644]` | 1 |  | 48 | 60..140, 8 distinct | `object_type_picture_heights`: DRAWOBJ@0x7b |
| `G[0x2976a8]` | 1 |  | 48 | 1..30, 7 distinct | `object_type_frame_counts`: DRAWOBJ@0x241 |
| `G[0x29770c]` | 1 |  | 39 | 1..3, 3 distinct 1×27, 2×10, 3×2 | `object_type_modes`: 1 the bases, gates, doors, hazards and devices, 2 渦, chests, cards and events, 3 採取 and 発掘; 古びた石碑 is 2 (DRAWOBJ@0x5b, FIELD@0x5a3, `@0xa0e1`..`0xa131`, SETOBJ@0x255) |
| `G[0x2977d4]` | 1 |  | 48 | 1..2, 2 distinct 1×42, 2×6 | not decoded: 2 for 転移門 and the doors 11..14, 81; FIELD@0xa07b |
| `G[0x297838]` | 1 |  | 15 | 1..1, 1 distinct 1×15 | `object_type_use_limits`: CHECKOBJ@0x11, FIELD@0xa0c5, SETOBJ@0x21b |
| `G[0x29789c]` | 1 |  | 4 | 1..1, 1 distinct 1×4 | `object_type_uses_reset_each_visit`: FIELD@0x57e..0x597 clears its use counts as the floor starts (魔物の渦, 出撃の旗, 採取ポイント, 発掘ポイント) |
| `G[0x297900]` | 1 |  | 4 | 9002..9042, 4 distinct | `object_type_required_story_flag`: a flag that must be set to use it (CHECKOBJ@0x3f, FIELD@0xb538): 青銅, 白銀, 黄金の扉 9002..9004, ロキの扉 9042 |
| `G[0x297964]` | 1 |  | 18 | 1..1, 1 distinct 1×18 | `object_type_side_1_only`: CHECKOBJ@0x85 |
| `G[0x2979c8]` | 3 | 0 | 2 | 14..914, 2 distinct 14×1, 914×1 | `object_type_allowed_unit_ids`: only these units use it (CHECKOBJ@0xa8); `$2$`'s two events |
| `G[0x297af4]` | 1 |  | 8 | 16..52, 3 distinct 16×1, 51×1, 52×6 | `object_type_required_skill_id`: 52 開錠 for chests and doors, 51 発掘, 16 飛行 for 飛行結界 (CHECKOBJ@0x110, FIELD@0x44f4, MVSEEK@0x2a2) |
| `G[0x297b58]` | 3 | 0..1 | 6 | 16..76, 6 distinct | `object_type_sparing_skill_ids`: skills that spare a unit the hazard (CHECKOBJ@0x204): 16 飛行, 23 耐熱, 24 耐電, 76 毒無効, 22 潜水, 21 土流 |
| `G[0x297c84]` | 7 | 0..5 | 3 | 1..10, 4 distinct | `object_type_unit_bonuses`: for a unit on 拠点, 出撃門 and 玄磨の石碑 (CALCBTPARAM@0x910, STATUS@0xd77) |
| `G[0x297f40]` | 3 | 0..2 | 12 | -10..3, 7 distinct | `object_type_turn_hp_sp_fs`: the change a unit on it gets each turn, bases +3, the 結界 negative (FIELD@0xaa71, STATUS@0xfd8) |
| `G[0x29806c]` | 1 |  | 5 | 1..1, 1 distinct 1×5 | `object_type_barriers`: 1 bars the cell (FIELD@0x46ea, MVSEEK@0x28d): 飛行結界, 全結界, 研究設備１..３ |
| `G[0x2980d0]` | 1 |  | 7 | 1..2, 2 distinct 1×5, 2×2 | `object_type_door_modes`: the doors, 1 those that open, 2 封鎖された扉 and 茸扉 (CALCOCC@0x35c, CHECKOBJ@0x2df, FIELD@0x89d, MVSEEK@0x2e1, SELBOMB@0xa74); likely |
| `G[0x298134]` | 2 | 0..1 | 20 | 22047..22110, 10 distinct | `object_type_state_picture_ids`: FIELD@0xe02c picks one by the object's state |
| `G[0x2981fc]` | 1 |  | 18 | 15867..22099, 16 distinct | `object_type_use_movie_ids`: what FIELD@0xa7a0..0xa7ac passes to label_1067b as it is used, as `card_movie_ids`; likely a movie |
| `GS[0x10bab]` | 1 |  | 48 | 拠点 / 出撃門 / 魔物の渦 | `object_type_names` |
| `GS[0x10c0f]` | 2 | 0..1 | 48 | ユニットの出撃可能な重要拠点 / 制圧でユニットの出撃が可能 / 魔物の出現地点 | `object_type_description_lines`: STATUS@0xd0c |

- The draw mode `object_type_draw_modes` `G[0x297770]` [100] has one record, 回復の羽／赤 (1), too few for an array:
  its cell `G[0x297780]` is reported outside. DRAWOBJ@0x30c reads it.

### HAINIT (hall art)

Leader `G[0x298649]` (the labyrinth), capacity 1000. 158 records, ids 1..158, all in the base. Pictures placed on a
floor's cell or room: SETROOM@0x142..0x290 walks the records of the floor in play (labyrinth and floor), keeps those
whose flags allow, and puts the record on its cell of `G[0x5300f]` [32][32] (when `hall_art_cell_only`) or on the cell's
room in `G[0x54256]` (the room from `G[0x52c0f]`); SETHALLTEX@0x0..0xfb loads their pictures. The same as amayui's.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x298261]` | 1 |  | 158 | 21937..22022, 86 distinct | `hall_art_picture_ids`: SETHALLTEX@0xf4 |
| `G[0x298649]` | 1 |  | 158 | 2..12, 10 distinct | `hall_art_labyrinth_ids`: SETROOM@0x149 |
| `G[0x298a31]` | 1 |  | 158 | 1..16, 12 distinct | `hall_art_floor_numbers`: SETROOM@0x157 |
| `G[0x298e19]` | 1 |  | 158 | 1..18, 18 distinct | `hall_art_tile_x`: SETROOM@0x245 |
| `G[0x299201]` | 1 |  | 158 | 1..18, 16 distinct | `hall_art_tile_y`: SETROOM@0x251 |
| `G[0x2995e9]` | 1 |  | 63 | 1..1, 1 distinct 1×63 | `hall_art_centered`: DRAWMAP@0x1609 |
| `G[0x2999d1]` | 1 |  | 60 | 1..1, 1 distinct 1×60 | `hall_art_cell_only`: SETROOM@0x25d..0x290 |
| `G[0x299db9]` | 1 |  | 1 | 3..3, 1 distinct 3×1 | not decoded: DRAWMAP@0x25a |
| `G[0x29a1a1]` | 1 |  | 1 | 6..6, 1 distinct 6×1 | not decoded: DRAWMAP@0x1f4 |
| `G[0x29a589]` | 1 |  | 1 | 600..600, 1 distinct 600×1 | not decoded: DRAWMAP@0x23e |
| `G[0x29a971]` | 2 | 0 | 7 | 8027..8059, 5 distinct | `hall_art_required_story_flags`: flags that must be set (SETROOM@0x195..0x1d3) |
| `G[0x29b141]` | 2 | 0 | 8 | 8027..8059, 6 distinct | `hall_art_forbidden_story_flags`: flags that must not be (SETROOM@0x1f8..0x236) |

### DIINIT (dig tables: the drops of the gathering points)

Leader `G[0x2acffc]` (the slot's threshold), capacity 2000, ten slots a table: id = 10 × table + slot. 898 slots: 836
in the base, 33 in `$1$`, 29 in `$2$`; ids 10..1994. A 採取ポイント or 発掘ポイント (kinds 31, 32) adds rolls to table
(kind − 31) × 100 + its primary parameter in `dig_table_pending_rolls` `G[0x57248]` [200] (FIELD@0xb2d8..0xb307); DIG
(FIELD@0x11c24) spends them: for each roll and slot, the slot's item when a drawn value `G[0x50fad]` reaches the
threshold (DIG@0x1d..0xd3, `@0x1a2`..`0x1df`). The same as amayui's.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x2acffc]` | 1 |  | 898 | 1..100, 12 distinct | `dig_table_roll_thresholds`: DIG@0x1c0 |
| `G[0x2ad7cc]` | 1 |  | 898 | 301..438, 39 distinct | `dig_table_item_ids`: DIG@0x6c; SELSTAGE@0xaaf lists them for a stage's preview |
| `G[0x3b0033]` | 1 |  | 22 | 1..23, 6 distinct | not a dig array: the layers' `bit-set`s into the item source bits, keyed by item (the town section's) |

### CDINIT2 (field cards)

Leader `G[0x2aa372]` (the kind), capacity 200. 91 records, ids 1..133, all in the base. A card is drawn from a card
object's list (CDINIT below) into `card_in_play` `G[0x2aa371]` and acted on by kind at FIELD@0xad0c..0xb22b. The same
table as amayui's; the cells between its arrays (`G[0x2aa43a]`..`G[0x2aa8e9]`, `G[0x2aaa7a]`..) are never written.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x2aa372]` | 1 |  | 91 | 2..6, 5 distinct 2×77, 3×3, 4×3, 5×7, 6×1 | `card_types`: 2 アイテムのカード, 3 お金のカード, 4 癒しのカード, 5 罠のカード, 6 転送のカード (FIELD@0xafdb) |
| `G[0x2aa8ea]` | 1 |  | 77 | 201..438, 61 distinct | `card_item_ids`: the item given (FIELD@0xae9d..0xaef1, ADDITEM) |
| `G[0x2aa9b2]` | 1 |  | 77 | 1..10, 3 distinct 1×58, 3×3, 10×16 | `card_item_counts`: FIELD@0xaeca, `@0xaee5` |
| `G[0x2aab42]` | 1 |  | 3 | 100..5000, 3 distinct | `card_money_minimums`: FIELD@0xaef4..0xaf3f draws between the two |
| `G[0x2aac0a]` | 1 |  | 3 | 500..10000, 3 distinct | `card_money_maximums` |
| `G[0x2aacd2]` | 3 | 0..2 | 3 | 2..30, 3 distinct | `card_recovery_minimums`: by value, the least recovered (FIELD@0xad13..0xad86) |
| `G[0x2aaf2a]` | 3 | 0..2 | 3 | 5..50, 3 distinct | `card_recovery_maximums` |
| `G[0x2ab182]` | 3 | 0..2 | 4 | 2..10, 4 distinct | `card_damage_minimums`: the trap's damage range (FIELD@0xadb2..0xae25) |
| `G[0x2ab3da]` | 3 | 0..2 | 4 | 5..10, 2 distinct | `card_damage_maximums` |
| `G[0x2ab632]` | 30 | 8..10 | 3 | 1..1, 1 distinct 1×3 | `card_condition_levels`: by condition, the level given (FIELD@0xaf70..0xafd5, ADDILL) |
| `G[0x2acda2]` | 1 |  | 91 | 15867..15876, 10 distinct | `card_movie_ids`: what FIELD@0xae57..0xae6c passes to label_1067b, as amayui's |
| `GS[0x1205f]` | 1 |  | 91 | 癒しのカード・小 / 癒しのカード・中 / 癒しのカード・大 | `card_names`: FIELD@0xb1f6 |
| `GS[0x12127]` | 1 |  | 91 | ステータスが回復した / ステータスが回復した / ステータスが回復した | `card_result_messages`: FIELD@0xb210 |

### CDINIT (a card object's card list, on demand)

CDINIT is a branch per list, keyed by `card_list_in_play` `G[0x2ace6a]`, which FIELD@0xab73..0xab7a sets from the card
object's primary parameter before it walks the chain (FIELD@0xabad..0xabc2). 25 lists: 23 in the base (1..21, 31, 32)
and 2 in `$1$` (22, 23); `$2$CDINIT` is a bare `exit`. A list writes entries 1 up: `card_list_card_ids` `G[0x2acf97]`
[100] and `card_list_weights` `G[0x2ace6b]` [100][3]. FIELD@0xabd2..0xac94 weighs each entry whose card passes FIELD
label_b685 as column 0 + (turn `G[0xf092]` / column 1) × column 2 (column 1 nonzero; mostly 5 and 1 or 2) and
FIELD@0xaca6..0xacee draws one by weight into `card_in_play`. The same as amayui's.

### MIINIT (missions)

Leader `GS[0x10cd7]` (the name), capacity 5000, five slots a stage: id = 5 × stage + slot (slots 0..4). 358 records:
326 in the base, 14 in `$1$`, 18 in `$2$`; ids 55..4535. CHECKMISSION (AIM@0x0, `@0xbbf`; FIELD@0x12b2 and four more;
SELSTAGE@0x795) updates the stage's `mission_states` `G[0x58396]` and `mission_progress` `G[0x5971e]` [5000]; AIM,
SELSTAGE@0x2f47.. and STAGECLEAR show them. Amayui's table has ten slots and more arrays; the kinds differ.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x29b911]` | 1 |  | 358 | 10..50, 5 distinct | `mission_sort_keys`: 10 × (slot + 1); AIM@0x656, DRAWCHP@0x5a4, SELSTAGE@0x1f2f and STAGECLEAR@0x4e4 take the stage's row; likely its order, as amayui's |
| `G[0x29cc99]` | 1 |  | 106 | 300..30000, 21 distinct | `mission_money_rewards`: AIM@0x85a, CHECKMISSION@0x1f5, SELSTAGE@0x2fff, STAGECLEAR@0x91d |
| `G[0x29e021]` | 1 |  | 252 | 201..2764, 65 distinct | `mission_reward_item_ids`: AIM@0x889, SELSTAGE@0x302e, STAGECLEAR@0x94c |
| `G[0x29f3a9]` | 1 |  | 252 | 1..10, 6 distinct | `mission_reward_item_counts`: CHECKMISSION@0x208 and the same readers |
| `G[0x2a1ab9]` | 1 |  | 358 | 1..7, 7 distinct | `mission_kinds`: 1 ミッションコンプリート, 2 初回クリア, 3 clear within N turns, 4 clear with every 出撃門 held or every enemy defeated, 5 占有１００％, 6 collect every object of a kind, 7 defeat N enemies (CHECKMISSION@0x1d..0x3e2; FIELD@0x9f5e; SETOBJ@0xdc) |
| `G[0x2a2e41]` | 1 |  | 133 | 5..917, 22 distinct | `mission_counted_ids`: the object kind kind 6 counts (5, 7, 8, 28, 41 …) or the unit kind 7 counts (466..917) (FIELD@0x9f77, SETOBJ@0xf5) |
| `G[0x2a41c9]` | 1 |  | 333 | 1..100, 13 distinct | `mission_required_counts`: the target: 1 clear, the turns, 100 %, the count (CHECKMISSION@0x199, `@0x2c5`, `@0x350`) |
| `G[0x2a5551]` | 2 | 0 | 21 | 8013..8053, 21 distinct | `mission_required_story_flags`: two a mission, which must be set (CHECKMISSION@0x36a..0x3cf) |
| `GS[0x10cd7]` | 1 |  | 358 | 初回クリア / 占有１００％でクリア / 全ての『玄磨の石碑』を制圧 | `mission_names` |

- The checks: kind 3 compares `G[0xecbd7][stage]`, kind 2 `G[0x10034][stage]`, kind 5 `stage_occupation`
  `G[0x1041c][stage]` and the rest `mission_progress` with the target (CHECKMISSION@0x29e..0x35b). A state's bit 0 is
  set when the mission is offered, bit 1 by `G[0x2a7c61]` [1000][10] (never written), bit 2 when achieved.

### GMINIT and GEINIT (玄磨ポイント and the 玄磨パネル)

New in this game. A 古びた石碑 on a floor gives a 玄磨ポイント once; the points buy panels on a board, the 玄磨パネル, whose
effects (ＨＰ＋４ …) apply to the whole party. GMINIT lists the points, GEINIT the panels.

GMINIT: leader `GS[0x121ef]` (the name), capacity 1000. 120 records, ids 1..120, all in the base.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x2aef3d]` | 1 |  | 120 | 10..1200, 120 distinct | 10 × id; not read |
| `G[0x2af325]` | 1 |  | 120 | 1..1, 1 distinct 1×120 | `genma_point_values`: the points it gives (ADDGEM@0x1, COUNTGEM@0x36, FIELD@0xb3ae, `@0xb3e0`, GENMAPANEL@0x83, DEBUGWORLD@0x111) |
| `G[0x2af70d]` | 1 |  | 120 | 1..1, 1 distinct 1×120 | not read |
| `GS[0x121ef]` | 1 |  | 120 | 玄磨ポイント１ / 玄磨ポイント２ / 玄磨ポイント３ | `genma_point_names`: not read |
| `GS[0x125d7]` | 4 | 0 | 120 | 『玄磨ポイント１』で玄磨の石碑を制圧 … | how to get it; not read |

- The tie to the stage: a 古びた石碑's primary parameter is a point id. FIELD@0xb3bd..0xb3c9 puts it in
  `genma_point_in_play` `G[0x2aef3c]` and calls ADDGEM, which marks it taken in `genma_points_taken` `G[0x80e70]` [1000]
  and calls COUNTGEM (ADDGEM@0x1..0x37).
- COUNTGEM sums the taken points' values into `genma_points_gained` `G[0x80e6f]`, adds the costs of the bought panels
  (state bits 0 and 1 set) to `G[0x80e6e]` into `genma_points_spent` `G[0x80e6d]`, and leaves the difference, clamped to
  0..9999, in `genma_points_available` `G[0x80e6c]` (COUNTGEM@0x1..0xcb). INIT2@0x442 and INITGAME@0x68 run it; so do
  ADDGEM, FIELD@0xe945, GAMESTART@0xc44, GENMAPANEL@0x1453, `@0x15c3` and DEBUGWORLD@0x12e.

GEINIT: leader `GS[0x13577]` (the name), capacity 1000. 252 records: 120 in the base, 60 in `$1$`, 72 in `$2$`; ids
1..355. GENMAPANEL is the board (ALLMAP@0x190e, FELLOWDECK@0xe1f, TOWN@0x12f3). Values are in tenths (ＨＰ＋４ is 40,
耐性＋０．５ is 5; the description's second line says the applied value is rounded down).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x2afaf6]` | 1 |  | 252 | 1..1, 1 distinct 1×252 | `genma_panel_costs`: COUNTGEM@0x85, GENMAPANEL@0xef8 and more |
| `G[0x2afede]` | 1 |  | 246 | 1..4, 3 distinct 1×161, 2×66, 4×19 | not decoded: GENMAPANEL@0x1b27 skips a panel of 0 |
| `G[0x2b1266]` | 8 | 2..7 | 54 | 10..10, 1 distinct 10×54 | `genma_panel_element_power`: by element, the party's power (地脈威力＋１ …) |
| `G[0x2b31a6]` | 8 | 2..7 | 24 | 5..5, 1 distinct 5×24 | `genma_panel_element_resistance`: by element, the party's resistance (地脈耐性＋０．５ …) |
| `G[0x2b50e6]` | 8 | 2..7 | 12 | -5..-5, 1 distinct -5×12 | `genma_panel_enemy_element_resistance`: by element, the enemies' resistance (敵全員の冷却耐性を減少 …) |
| `G[0x2b7026]` | 12 | 0..11 | 129 | 2..40, 5 distinct | `genma_panel_stat_bonuses`: 命中, 回避, 物攻, 物防, 魔攻, 魔防, 敏捷, columns 7 and 8 not named here, ＨＰ, ＳＰ, ＦＳ |
| `G[0x2b9f06]` | 1 |  | 10 | 6..6, 1 distinct 6×10 | `genma_panel_skill_rate`: スキル発動率＋０．６ |
| `G[0x2ba2ee]` | 1 |  | 5 | 4..4, 1 distinct 4×5 | `genma_panel_sp_cost_cut`: 消費SP軽減＋０．４ |
| `G[0x2ba6d6]` | 1 |  | 10 | -6..-6, 1 distinct -6×10 | `genma_panel_enemy_skill_rate`: スキル発動率－０．６ |
| `G[0x2baea6]` | 2 | 0..1 | 8 | 10..10, 1 distinct 10×8 | `genma_panel_gather_levels`: 採取ＬＶ (column 0) and 発掘ＬＶ (column 1) |
| `G[0x2bb676]` | 1 |  | 252 | 0..13, 14 distinct | `genma_panel_icons`: GENMAPANEL@0x9459; likely its icon |
| `G[0x2bbbb8]` † | 1 |  | 141 | 1..333, 141 distinct | not an array: part of the board below |
| `GS[0x13577]` | 1 |  | 252 | ＨＰ＋４ / 地脈威力＋１ / 発掘ＬＶ＋１ | `genma_panel_names`: GENMAPANEL@0x1944, `@0x327d` |
| `GS[0x1395f]` | 2 | 0..1 | 252 | 味方全員の最大ＨＰを上昇。 / 味方全員の地脈威力を上昇。 / 発掘ＬＶを上昇。 | `genma_panel_descriptions`: GENMAPANEL@0x32aa, `@0x32db` |

- The board: `genma_panel_board` `G[0x2bba5e]` [50][50] holds the panel at each position (GENMAPANEL@0x1b56..0x1ca3,
  a row of 50). Every panel has one cell: 252 cells, rows 0..44 and columns 0..22, the base's in rows 9..35 and columns
  4..18, the appends' around them. The tool shows them as the † array and 111 cells outside.
- The state: `genma_panel_states` `G[0x80638]` [1000], bit 1 a bought panel (GENMAPANEL; COUNTGENMA@0x4b);
  GAMECLEAR@0xc0d keeps it in the shared profile, and GAMESTART@0xc37 reads it back.
- The effects: COUNTGENMA (GAMESTART@0xc47, GENMAPANEL@0x909f) sums the bought panels' arrays into party totals:
  `G[0x8126a]` [8] power, `G[0x8125a]` [8] resistance, `G[0x81262]` [8] the enemies' resistance, `G[0x81272]` [12]
  stats, `G[0x8127f]`, `G[0xe676a]`, `G[0xe9a35]` the three singles in that order, and `G[0x81258]` [2] the gathering
  levels (COUNTGENMA@0x1..0x176). BTL, CALCREVISE, CALCSCOPE, DRAWART, FIELD, SELACT and SELBOMB read the totals.

### The stage chains

STAGEREADY, STAGECLOSE, STAGEROUND, STAGERAID, SETSTAGEFLAG and STAGESTART are scripts of a floor's events (rows 0 to 5
of the chain block `G[0x64ae29]` [7][32]; row 6 is READY, the scenes'). FIELD label_3d6c walks the row in local
`0x2ff5`: STAGEREADY at FIELD@0xcf0, STAGECLOSE at FIELD@0x11a86 after DRAWCHP, STAGEROUND at FIELD@0xc840, STAGERAID at
FIELD@0xe183 while `G[0x3b30]` is 9, SETSTAGEFLAG from label_e213 (FIELD@0x1324, `@0x33ef`, `@0x681d`, `@0x90fc`,
`@0x9111`, `@0x9ff9`, `@0xa2ca`, `@0xa394`, `@0xc06f`, `@0xc843`), STAGESTART at FIELD@0xc889. Each fragment is a jump
table on (`G[0xf084]`, `G[0xf085]`), as MPINIT is, so the branches are per floor, not per stage:

| chain | base floors | `$1$` | `$2$` | what the branches do |
|---|---|---|---|---|
| STAGEREADY | 45 | stub | stub | on an uncleared stage (`stage_cleared_flags`), set the BGM (`G[0x13acc5]`, `G[0x57310]`) and the condition texts `GS[0xbc1]`..`GS[0xbc6]` (19 floors); change terrain in a rectangle `G[0xeff43]`..`G[0xeff46]` (SETLAND 17) |
| STAGECLOSE | 21 | stub | stub | set a story flag when object slots of the stage are held by side 1 (`G[0x388a4]`) |
| STAGEROUND | stub | stub | stub | nothing: every layer is a bare `exit` |
| STAGERAID | 28 | stub | stub | change terrain (SETLAND 17), show (LOOK 9, MES 1, RENDERMAP 7), tutorials (TUTORIAL 7), remove an enemy (DELEN 1) |
| SETSTAGEFLAG | 18 | 1 | stub | set a story flag when units stand in a rectangle (COUNTUNIT 17; `$1$` labyrinth 13 floor 1 by held objects) |
| STAGESTART | 4 | 1 | stub | show a tutorial (`G[0x13aca0]`, TUTORIAL) while `G[0xe897]` is 0 and it has not been seen |

A stub is a bare `exit`. What each floor's events do is the scenario's, not decoded here.

### INIT2's load restore

INIT2 rebuilds the stage on every boot and load while `field_active` is set (`INIT2@0x42c`..`0x43f`): SETSTAGE (STINIT's
arrays, which lie above the saved prefix), SETMAPTEX and SETHALLTEX (the textures), SETOBJ (the live object kinds and
flags `G[0x3b1a21]`, `G[0x3b19ef]`, also above it) and RESETMAPAN. It does not call SETFIELD: MPINIT's template, size
and the live map lie below the prefix, so a load keeps them. COUNTGEM follows unconditionally (`INIT2@0x442`).

### What is saved

The nine boot tables and STINIT's arrays lie above the saved prefix: a save keeps none of them, and INIT2 rebuilds the
boot tables at every boot and load and STINIT while a field is active. The state of the stages and the field is in
cells below the prefix:

| cell | holds |
|---|---|
| `G[0xf07e]`, `G[0xf084]`, `G[0xf085]`, `G[0xf087]` | the stage, labyrinth and floor in play, and the resume state |
| `G[0xf092]` | the turn |
| `G[0xf094]` [1000] | `stage_availability_bits`: bit 0 opened once, bit 1 open now (CHECKSTAGE) |
| `G[0xf864]` [1000] | `stage_cleared_flags`; CHECKSTAGE@0x18a, FIELD@0xc88c, SETSTAGE@0x18a |
| `G[0x8024e]` [1000] | `stage_visited_flags`, also kept in the shared profile |
| `G[0x1041c]` [1000] | `stage_occupation`: the percentage SELSTAGE@0x1da1..0x1e34 draws; FIELD@0x6ff clears it on an uncleared stage |
| `G[0x10034]` [1000], `G[0xecbd7]` [1000] | the counts mission kinds 2 and 3 compare (CHECKMISSION@0x309, `@0x2b7`); likely clears and the turns of the last clear |
| `G[0x18504]` [1000][32] | likely the hidden cells found, a row of bits each (MVSEEK@0x668, DRAWMAP@0x3f5 and 13 more) |
| `G[0x20204]` [1000][50] | `stage_object_use_counts` (CHECKOBJ@0x1f, SETOBJ@0x229, FIELD@0x58c) |
| `G[0x2c554]` [1000][50] | `stage_object_restored_flags`: set when a mode-3 object is used (FIELD@0xa126); AIM, DRAWOBJ@0xce, SELSTAGE read it |
| `G[0x388a4]` [1000][50] | `stage_object_owner_sides`: the side holding each object (FIELD@0xa1e4.., STAGECLOSE) |
| `G[0x44bf4]` [1000][50] | `stage_enemy_defeated`: by enemy slot (FIELD@0x5b99, SELSTAGE@0xe46) |
| `G[0x57313]` [65][65], `G[0x58394]`, `G[0x58395]` | MPINIT's template and size |
| `G[0x5178e]` [65][65] | `floor_map`, the live map |
| `G[0x57248]` [200] | `dig_table_pending_rolls` |
| `G[0x58396]`, `G[0x5971e]` [5000] | `mission_states`, `mission_progress` |
| `G[0x80e70]` [1000], `G[0x80e6c]`..`G[0x80e6f]` | the 玄磨ポイント taken and the point counts (COUNTGEM recounts them) |
| `G[0x80638]` [1000] | `genma_panel_states`, also kept in the shared profile at a clear |
| `G[0x81258]`..`G[0x8127f]`, `G[0xe676a]`, `G[0xe9a35]` | the panel totals (COUNTGENMA recounts them) |

A field the scripts copy into a saved cell is saved there: the BGM (`G[0x57310]`, `G[0x57311]`), the condition texts
(`GS[0xbc1]`..`GS[0xbc6]`). The sortie limit `G[0x3b1a53]` and the live objects lie above the prefix and are rebuilt.

## What is not decoded

**Boot**

- INIT's cells `G[0xf091]` (4) and `G[0x50f45]` (3), which FIELD and DRAWMINIMAP read: what each holds in play terms
  is not decoded.
- `rarity_labels` (Ｃ to ＵＲ, `GS[0x20f21]`): no script reads these cells by a variable; where a screen draws a rarity
  is not found.
- `stat_bounds` and `stat_minimums`: which bound each of the twelve columns is, and why row 1 doubles row 0, rest on
  the stat row's reading ("The stat row" below); CALCREVISE's use of row 1 is not traced further.
- INIT2's load restore puts back channel effects by `G[0x4c12]`, `G[0x4c11]` and `G[0x4c10]` (`INIT2@0x546`..
  `0x783`): which screen sets those cells, and what the player hears from them, is not decoded.

**Scenes, extras and progression**

- SCJUMP contexts 2 to 10: FIELD sets them at points of a stage (2 `FIELD@0xc846`, 3 `@0x9223`, 4 `@0x9257`, 5
  `@0x9fbf`, 6 `@0x7a06`, 7 `@0x8fa3`, 8 `@0x8f72`, 9 `@0x6a8a`, 10 `@0x11c2a`); which stage event each stands for is
  not decoded. Contexts 3 to 6 and 13 have no rule in any layer.
- `G[0x2]`: ALLMAP, TOWN, DEAL and FIELD copy the mode into it before a scene (`ALLMAP@0xb4`); its readers are not
  traced. Left unnamed.
- `G[0x13ac91]`: the debug world scripts and FELLOWPREPARE set it 1 and then 0 (`FELLOWPREPARE@0x3d3c`, `@0x3dee`); it
  stops the seen flag (`SYSTEM4@0x6a3`). Its meaning is not decoded; left unnamed.
- `G[0x3b83]`: it skips the scene pass's set-up (`SYSTEM4@0x3b1`), but no script sets it (only 0 is written). Left
  unnamed.
- `G[0x64af0c]`: SETMEMOIR and CGVIEWER treat it as "everything unlocked" (`SETMEMOIR@0x197`, `CGVIEWER@0xe03`); no
  script writes it. Left unnamed.
- `G[0x64af0d]` (the run-mode picture the pass draws, `SYSTEM4@0x3f0`) and `G[0xeff6f]` (TITLE's over-screen copy,
  `TITLE@0xa44`): writers not traced.
- The played-flag cells 7000 to 7120 and 8000 and up (92 writes in 17 scripts, `$1$SETSTAGEFLAG@0x9d`): not decoded
  one by one; FAINIT uses some (7006 to 7121).
- Which of objective_states' bits 1 and 2 means success: INFOFA draws a different mark for each
  (`INFOFA@0x1108`..`0x1170`); not decoded.
- `tutorial_page_flags` bit 1: set on 25 pages, likely each tutorial's last (`TUTORIAL@0x4ad`); confidence med.
- `option_item_gauge_styles` 1 to 4: grouped by what the slider sets, not by how CONFIG1 draws it; confidence med.
- `male_voice_off` `G[0xe898]`: the item 11, 2 is not in OPINIT1; the reading as the male voice rests on one scene's
  test (`SC0140@0x2223`..`0x2246`); confidence med.
- `G[0xfb3]` (INITCONFIG1 sets 0, no item; 146 reads in 22 scripts, `STAGERAID@0x5e8`), `G[0xe88c]` (INITCONFIG 3, no
  reader), `G[0xecfc1]` and `G[0xe8a8]` (CONFIGJOY, ALCHEMY, FURNACE), `G[0xe88b]`, `G[0xe87f]` [4] and `G[0xe885]`
  [4] (the stick's settings in CONFIRMSTICK and ALLMAP), `GS[0xbbf]` (a fifth font, CONFIG1's help text): left unnamed.
- `G[0xe86d]` and `G[0xe86f]`, which gate GSINIT's kinds 2 and 3 (`GAMESTART@0xade`..`0xb0d`): not decoded; likely a
  cleared game.
- The books' category names (`GS[0xdbf2]`..`GS[0xdbfa]`, `GS[0xdc06]`..`GS[0xdc0f]`, `GS[0xdc1a]`..`GS[0xdc21]`): the
  INIT tables write them outside their arrays; no reader found. Left unnamed.
- `GS[0xbba]` (SETEROS's title) and `G[0xed05c]` (a scene's copy of the CG alpha): readers not traced.
- The six EVINIT pairs with no gallery cell ((21, 4), (220, 3), (240, 2), (242, 2), (320, 2), (321, 2)): whether they
  are unused or shown some other way is not checked.
- Which events `$1$CGINIT`'s and `$2$CGINIT`'s cells name: not listed (expected 400 to 402 and 500 to 504).
- CALLBACK_LOAD's option reloads beyond `message_window_colour` (`CALLBACK_LOAD@0x122`) are not listed.

**People**

- EBINIT's `G[0x3da5c4]`: written for every unit, 2 for one, 0 for the rest; no script reads it.
- `unit_sounds` `G[0x3b290c]` (SEM###.WAV): FIELD reads it (`FIELD@0x9afa`..`0x9b14`); what it plays for is not decoded.
- What each column of `unit_voices` and `style_voices` says: only columns 0 (FELLOWPREPARE) and 6 (STAGECLEAR) are tied
  to a moment.
- `speaker_ct_pictures` (CT###.AGF): STAGEREADY marks the speakers that have one (`STAGEREADY@0x5cc`..`0x5ef`) and TOWN
  tests the mark (`TOWN@0x13bf`); what draws the picture is not decoded.
- Name form 2 is likely the name of the mind in the body while two characters' minds are swapped (the speakers with one
  are the characters with a 精神入替状態 style); the scenes that set it were not read through.
- `current_voice_muted`'s second condition: `G[0x4c09]` 1, a male speaker and `G[0xe898]` bit 0 (`SC0000@0x10f3`..
  `0x112b`); which options those are is not decoded.
- `slot_stage_enemies` `G[0x5b2b9]`: SETCH puts a party unit's roster entry there (`SETCH@0x3f`..`0x46`), while SETEN
  reads the stage enemy arrays by it when it is nonzero (`SETEN@0x54`..`0xb7`); how the two meanings are told apart is
  not decoded.
- `roster_flags` bits 1, 2 and 8 and `join_modes`: UNITECH sets them (`UNITECH@0x515`..`0x680`); what they stand for is
  not decoded.
- `G[0x81b7c]`: UNITECH writes character flags there (`UNITECH@0x6ec`..`0x7cc`); not decoded.
- `unit_boss_classes`, `unit_auto_level_divisors`, `unit_wide_picture_flags` and `unit_field_object_types` are named
  after amayui's arrays of the same place and use; what labyrinth's values 1 to 4 and 7 mean is not decoded.
- What the Live2D option `G[0xe893]` and the hard setting `G[0xe872]` are on the options page is not decoded here.

**Items, skills and the battle**

- ITINIT: column 0 of `item_prices` has no reader by its base (likely the price, twice column 1 everywhere);
  `item_short_lines` and SKINIT's `skill_short_lines` have no reader by their bases; `G[0x482182]` is read by USEITEM
  and never written; the value `item_outfit_masks` tests, `G[0x138575 + unit]`, is "People"'s and its meaning is
  not confirmed (four エウシュリ items, mask 4).
- SKINIT: `G[0x48aa3b]` on the six transfer skills, `G[0x49aff3]` on eight counter and guard skills, `G[0x49bbab]`
  on 援護防御 and four affection skills, and `G[0x49d31b]` (a draw mode for nine area effects) are not decoded;
  `skill_context_bits` is a low-confidence reading; `G[0x48b20b]` (amayui's set-on-learn flags) and the area movie
  `G[0x49ded3]` with its size `G[0x49d703]`, `G[0x49daeb]` are read and never written.
- ILINIT: `condition_turns` is likely the turns a condition lasts (med); condition 5 has no record.
- RTINIT: the move half's fourth parameter `G[0x17e756]` (RTN_M011) is read and never written; what each provider
  RTN_M001..RTN_M072 and RTN_B001..RTN_B006 does with the parameters is not decoded; the battle skills 788..792 name
  no SKINIT record (amayui's ids).
- BTANINIT2 and BTANINIT: what each effect case draws (the sixteen part arrays `G[0x4abb66]`..`G[0x4abbc0]` and
  `G[0x4abbc6]`) is read only for the picture, the sound and its delay; the part times and the length are med.
- Experience: the hostility test of COMMITBTL (`G[0x13acd7 + side]` against `G[0x13acd8]`) is likely; what
  `G[0x819ec]` and `G[0x81988]`, keyed by `G[0x5b2b9 + slot]`, count beyond going down and defeating is not shown on a
  screen here; the drop roll and REWARD are only outlined.

**The town, the world map, the workshop and the shops**

- **Growth level values.** `equipment_growth_levels` holds 20 on most levels, 17, 4 or 1 on others, but IMPROVE and
  DRAWARM test only that a column is set (`IMPROVE@0xd34`, `DRAWARM@0xbcc`); what the value means is not decoded.
- **Fortune 相性's effect.** Column 1 of `fortune_effects` gives ADDEXP a bound of 1 + sum (`ADDEXP@0x335`,
  `@0x43e`); the fortune's text calls it ユニオン熟練値, but how the bound is used is not traced.
- **`ornament_frame_rows`** (`G[0x635aba]`, 1..8) is read by no script.
- **Keeper 105.** The 雑貨屋's keeper has no name in CNINIT's names; who it is is not decoded.
- **Item source bit 5** (a furnace recipe makes the item) is written by ALINIT and read by no script.
- **Story flag 8001** (`G[0x2f08]`) gates all 18 offers of `$2$SHINIT`, 47 workshop recipes and every unit's first
  drop (`unit_drop_required_flags`); which script sets it is not traced.
- **`G[0x637b18]`**, the sell mode SHOP gives PAWN (choice − 3, `SHOP@0x87e`), and the workshop's UI cells
  `G[0x636764]`..`G[0x636766]`, `G[0x637cb4]` and `G[0x637cb5]` are left unnamed.

**Stages, their maps and the field**

- LAINIT's `G[0x2973af]` (1 on all kinds but 1 and 3; DRAWMAP@0x527, DRAWMINIMAP@0x999, SETROOM@0x3e5) and
  `G[0x2973d7]` (1 on 11 kinds; DRAWMAP@0x725), and what `terrain_layers` 1 and 2 tell apart. `terrain_element_ids` is
  a likely reading.
- OBINIT's `G[0x2977d4]` (2 for 転移門 and the doors; FIELD@0xa07b).
- HAINIT's three single-record arrays `G[0x299db9]`, `G[0x29a1a1]`, `G[0x29a589]` (DRAWMAP@0x25a, `@0x1f4`, `@0x23e`).
- STINIT's enemy array `G[0x13b330]` (88 cells of 1; SELSTAGE@0x2360 only) and the singles `G[0x13b8f8]`..`G[0x13b903]`
  (cleared by SETSTAGE, never written); `stage_battle_bgm_ids`, `stage_select_numbers` and
  `stage_enemy_movement_routine_ids` are likely readings.
- The per-stage cells `G[0xf47c]` (AIM@0x1a, CHECKMISSION@0x6b, SETOBJ@0x98) and `G[0x10804]` [1000][32]
  (FIELD@0x720); `G[0x10034]`, `G[0xecbd7]` and `G[0x18504]` are likely readings.
- GMINIT's `G[0x2aef3d]` (10 × id) and `G[0x2af70d]` (all 1), never read; GEINIT's `G[0x2afede]` (1, 2 or 4;
  GENMAPANEL@0x1b27); GEINIT's stat columns 7 and 8.
- What each floor's stage-chain branch does: the scenario's, not decoded.
- `G[0x3b30]`'s value 9 (STAGERAID runs then) and 11 (SELSTAGE's event entry).
