# 封緘のグラセスタ data tables (`*INIT`)

Canonical home for how 封緘のグラセスタ (fuukan, SYS4472, AGE 4.72) stores its static game data: which `*INIT` scripts exist,
how they are layered, where each table lives in the global bank, and what is known of its fields. Names for the fields
that are understood live in [the fuukan globals registry](../vm-map/globals-fuukan.toml) (generated → [its global
reference](global-reference-fuukan.md)). Its boot has the shape of 天結いキャッスルマイスター's ([its
tables](amayui-data-tables.md)): INIT2 calls the tables, then each of four appends calls its own layer of every table,
and hook chains of 32 slots carry the tables that are built on demand. The walks of ten chains stop at the first layer
that handles a request, where all of amayui's run every layer ("Hook chains" below). The other games' tables are in
[Kamidori's](kamidori-data-tables.md), [珊海王の円環's](sankai-data-tables.md), [神のラプソディ's](rhapsody-data-tables.md), [La
DEA's](ladea-data-tables.md), [魔導巧殻's](koukaku-data-tables.md), [Arterial's](arterial-data-tables.md),
[Verita's](verita-data-tables.md) and [戦女神ZERO's](bg0-data-tables.md), and Himegari's in [its
registry](../vm-map/globals.toml). A reading here rests on fuukan's own data or consumers, never on a likeness alone:
many tables have the names of other games' tables (EBINIT, ITINIT, SKINIT, CDINIT, MPINIT, SHINIT and others) and are
laid out in their own way.

The game's modes are SYSTEM4's: a scene (1), NOVEL (2), a labyrinth FIELD (3), a battle BTL (4), ARENA (5), the map
ALLMAP (6), BROTHEL (7), GUILD (8), STUDIO (9), STAY (10) and TRADE (11) (`SYSTEM4@0x31f`..`0x7f5`).

**This document rests on a static image.** The layouts below were inferred from a static evaluation of the boot tables'
constant writes, not from the executed boot image other games' documents use: `init_image.py` has not been run for this
game yet ("Tooling" below). Every boot table is straight-line code, so the two should agree; where a fact waits for the
executed image, its section says so.

## How the data gets into memory

Like the other games, fuukan has no data files. Every table is a script of constant writes into the flat global bank:
`mov` for integers (a negative value is written as `sub X 0 N`), `set-string` for text, `copy-inline-int-array` for a
few bulk arrays. SKINIT and FOINIT write through pointers (`lookup-array-2d` into a local pointer, then `mov` to it).
Runtime code reads the bank with `lookup-array` (`base + id`) and `lookup-array-2d` (`base + row * stride + column`).

**One array per field.** A table is a set of parallel arrays. A record's field is the cell
`base + cells_per_id * id + column`: one cell per id for a scalar, several for a short list. Each array is allocated
for the table's *capacity* whether or not an id is used, and the arrays of a table lie back to back. Ids are sparse
and mostly start at 1.

**Boot order.** `INIT2.BIN` writes its constants (`INIT2@0x0`..`0xc3`), then calls 49 initializers in this order
(`INIT2@0xc8`..`0x158`): SCINIT, MBINIT, MSINIT, CNINIT, EBINIT, ITINIT, SKINIT, CDINIT, AFINIT, CCINIT, CLINIT, GMINIT,
FOINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, EUINIT, SNINIT, FAINIT, VIINIT, CIINIT, BIINIT,
TUINIT, MPINIT, OBINIT, OBINIT2, LAINIT, SYINIT, ATINIT, FLINIT2, AMINIT, DIINIT, EEINIT, CMINIT, GAINIT, RTINIT,
ARINIT, MIINIT, PRINIT, HAINIT, QUINIT, FCINIT, CKINIT, BTANINIT2, BFANINIT. Op `0x143` then runs each mounted append
catalog's AUTORUN, in selector order (`INIT2@0x2cd`): `$1$AUTORUN` to `$4$AUTORUN`, which call their own
`$n$<TABLE>.BIN` for all 49 tables, in the same order, with no test before any call. The install has four appends, so a
table's runtime image is the **base, then `$1$` to `$4$`**, later writes winning. Of the 196 fragments, 96 write nothing
("The appends' drivers" below).

**On demand.** Twenty-nine scripts are not run by INIT2's calls, so they are not in the boot image: sixteen tables,
SCJUMP, EVINIT, CSINIT, NKINIT, FLINIT, MZINIT, COINIT, ENINIT, ESINIT, PAINIT, DUINIT, AGINIT, LOINIT, FSINIT, SHINIT
and BTANINIT, and thirteen chain scripts, TUMES, CLOSE, START, READY, PREPARESS, CHECKSS1 to CHECKSS4, SETSSBONUS,
SETSSFLAG, REACTSS and SETSSBOOST. INIT2 puts each in slot 0 of a hook chain, and each append its fragment in its own
slot ("Hook chains" below); the screen that uses the table walks the chain.

## Which files are authored data

`games/fuukan/` holds the archives `DATA1`–`6.ALF` and the four appends `APPEND01.ALF` to `APPEND04.ALF`, each with its
`.AAI` index (selectors 1 to 4; 928, 2,694, 119 and 1,244 entries), the engine (`AGE.exe`, `AGERC.DLL`), the launchers
`Autorun.exe` and `startup.exe`, six uninstallers, a readme and a manual, and 206 loose game files in its root:
`SYS4INI.BIN`, 195 scripts (22 of them append records) and ten pictures. Native AGE reads a loose file before the
archive, and the data tooling reads the install the same way (`tools/paths.py`'s `scripts()`), so every count below
includes them. INIT2, INITCONFIG and nineteen tables have a loose copy: AFINIT, CDINIT, CIINIT, CVINIT, DUINIT,
EBINIT, FAINIT, GAINIT, GMINIT, ITINIT, MBINIT, NKINIT, OPINIT1, PAINIT, QUINIT, RTINIT, SCJUMP, SHINIT and SKINIT; so
do ten fragments, `$1$AFINIT`, `$1$AGINIT`, `$1$CDINIT`, `$1$ITINIT`, `$2$CDINIT`, `$2$FAINIT`, `$2$FCINIT`,
`$2$ITINIT`, `$2$MIINIT` and `$2$SKINIT`, and the chain script `$2$READY`. The script catalog is `S4IC472`, with 1,531
scripts (1,119 base, 412 append: 90 `$1$`, 142 `$2$`, 73 `$3$` and 107 `$4$`). Where the loose files come from is not
established here.

## Tooling

All commands run from `age-reimpl/` with `py -3.11 -X utf8` and `--game fuukan`
([the tools reference](tools-reference.md)):

1. `parse_sys4ini.py` → the asset index and call-script names.
2. `extract_phase2.py` → `build/games/fuukan/disasm/*.asm` and the text corpora.
3. `init_image.py` → `build/games/fuukan/init-image.json`, the **executed** boot image: the port's VM runs the boot
   order above and records what each of the 245 scripts INIT2 and the appends call wrote (49 tables and 49
   fragments of each append), INIT2's own cells aside. It was first compared with the layouts below on 2026-11-30;
   see below.
4. `init_layout.py` → each table's layout, inferred from the write order and the image, with 封緘のグラセスタ's leaders
   (`FUUKAN` in the tool). `init_layout.py <TABLE>` prints a table's arrays column by column, `--markdown` the layout
   tables below, and `--write` saves them as `build/games/fuukan/data/<TABLE>.layout.json`.
5. `global_map.py` → `build/games/fuukan/global-var-map.{json,md}`, the access shape of every global, and
   `story_flags.py` → `build/games/fuukan/story-flags-candidates.json`, the globals the scripts branch on.

**The static image, and the executed one.** The layouts below were first made with a static evaluation of the
same scripts and INIT2 in the same order: it follows the locals and pointers of each script's straight-line writes
(`mov`, `set-string`, `add`, `sub` and `mul` of constants, `copy-inline-int-array`, and the pointers `lookup-array`
and `lookup-array-2d` give) and records each write that changes a cell. No boot table branches before its last write,
so the evaluation covers every table. The executed image (2026-11-30) agrees with it wherever both wrote: each cell
the static image has, the executed one has with the same value. The executed one has 310 cells more, in eight
scripts, each a write of 0 to a cell nothing had written, which `Ome.Cli init-image` records as new and the static
evaluation did not count: OBINIT2 192, BFANINIT 57, AFINIT 24, ITINIT 20, EEINIT 14, and one each in MBINIT,
`$1$ITINIT` and `$2$MBINIT`. `init_layout.py --markdown` on the executed image gives every array the base and stride
it gave before; the zeros add ids or a value of 0 to `mob_facings`, ITINIT's first crafting array, BFANINIT's
offsets, the element affinity's row 0, EEINIT's column 0 and OBINIT2's points, which the layouts below now count.
INIT2's own cells are not in the executed image, so its section is read from the static image and its listing.
Re-run the comparison after a change to a boot handler: a layout that moves is a mistake here.

`scjump_decode.py` is written for Himegari's SCJUMP and its cells ("Scenes, extras and progression" below says what it
did on this game).

`init_layout.py` is given the array each record writes first (the *leader*) and the table's capacity, takes a
record's id from the leader cell, and finds every other field as the `(stride, base)` on which the most records
agree. Where that cannot work, the leader declares the array (`arrays=` in the tool), and a declared array keeps its
base. Tables with no single leader are shown by the arrays the scripts index (`lookup-array` operands), which is a
weaker view: an array no script indexes with a variable is not seen, its cells are counted in the array before it, and
the base shown is the indexed array's, not always the field's. The tool does not lay out the on-demand tables, which
are not in the boot image; their sections are read from their listings.

**The grid, and `†`.** A table's arrays lie back to back, each a whole number of capacities long, so their bases
agree modulo the capacity. The tool marks an array whose base does not: `†` in the layouts below. Such an array
either has another table's cells between it and the rest, or is not indexed by the record's id at all, and then
the base and the ids in its row are wrong. Each `†` row says which.

**The saved prefix.** A save keeps the integer globals below `0x1853a5` (1,594,277), the string globals below `0xbc1`
(3,009) and the float globals below 21, the profile's `persistence.bankDimensions`
([the format notes](sys4-format-notes.md)); the banks hold 9,452,673 integers, 50 floats and 352,406 strings. Every
boot table's arrays lie above it (the lowest cell a boot table writes is SCINIT's `G[0x1857c2]`, INIT2's own lowest
`G[0x1853e5]`, the lowest string MUINIT's `GS[0x348d]`), so a save carries none of them, and INIT2 writes them on every
boot and every load ("The boot order" below): a change to a table reaches a saved game too. A table's section says
where the game copies a field into a cell below the prefix, which a save then keeps. Some on-demand tables write below
the prefix themselves; their sections say which cells.

## Table inventory

"boot" means INIT2 runs the table and then `$1$AUTORUN` to `$4$AUTORUN` run its layers ("Boot" below; 96 of the 196
layers write nothing). "On demand" tables sit in slot 0 of a hook chain and their layers in slots 1 to 4; the scripts
that walk the chain are named. Some rows are not tables but chain scripts that the tables' screens walk, listed with the
tables they serve.

| table | holds | runs |
|---|---|---|
| SCINIT | scenes, ids 0..9003 (927: 816 base, 18 `$1$`, 63 `$2$`, 3 `$3$`, 27 `$4$`): the script, the offer context, the priority, the over-screen flag and the field marker's icon | boot |
| SCJUMP | chain script: the scene offers, rules by context 1..10 (6 empty) that choose the scene with the lowest priority (431 base rules; `$1$` 5, `$2$` 37, `$3$` 2, `$4$` 13), or for context 4 fill the field's marker grid `G[0x16cd04]` | on demand: `scjump_chain_script_ids` (ARENA, BROTHEL, BTL, FIELD, GUILD, STAY, STUDIO, TRADE; every slot) |
| EVINIT | chain script: an event CG by event number and variant (426 base pairs, events 1..800; `$1$` 900..905, `$2$` 911..927, `$4$` 950..956): each difference's base picture, five overlays with their places, and the save picture | on demand: `evinit_chain_script_ids` (the scene library, SETMEMOIR, CGVIEWER, SETPOLYGON, INIT2; every slot) |
| CSINIT | chain script: a standing picture's body and the face pasted on it, with its place (141 base bodies; `$1$` 10, `$2$` 19, `$4$` 3) | on demand: `csinit_chain_script_ids` (the scene library, READCS, INIT2; until a body is set) |
| NKINIT | chain script: swaps a character's standing picture for the other outfit's when SETCLOTH's outfit says so (541 base pictures; `$1$` 38, `$4$` 16) | on demand: `nkinit_chain_script_ids` (the scene library, INIT2; stops on `G[0x903899]`) |
| CLOSE | chain script: event flags on entering the field (floor 1) | on demand: `close_chain_script_ids`, row 0 of a [3][32] block (FIELD; every slot) |
| START | chain script: clears one event flag on floor 0x9b | on demand: `start_chain_script_ids`, row 1 (FIELD; every slot) |
| READY | chain script: event flags by floor and map on a map change; `$2$READY` sets one more | on demand: `ready_chain_script_ids`, row 2 (FIELD; every slot) |
| CGINIT | the CG gallery, 473 entries (426 base, 6 `$1$`, 23 `$2$`, 18 `$4$`) at 250 × tab + 10 × thumbnail + k: an EVINIT event and variant each | boot |
| SPINIT | the replays, 53 entries at 10 × page + slot (pages 0..4 and 30 base, 21 `$2$`, 23 `$4$`): a scene script or a movie | boot |
| MUINIT | the music room, tracks 1..28: the unlocking resource, the BGM and the title | boot |
| SNINIT | BGM positions, 21 tracks (17 base, 4 `$2$` at track + 60): three cells passed to ops 0x35c and 0x35d when a track restarts | boot |
| EUINIT | the extras room's guides 1..4 (base, `$2$`, `$3$`, `$4$`): character, weight, BGM, standing picture, background and five voices | boot |
| VIINIT | the glossary, entries 1..57 (47): tab, sort key, the scenes that unlock each line, picture, name and lines | boot |
| CIINIT | the character book, entries 1..71 (67: 51 base, 4 `$1$`, 12 `$2$`): sort key, unlock marks, the scenes that unlock each line, picture, name and lines | boot |
| BIINIT | the rules and settings book, entries 1..39: tab, sort key, picture, name and lines | boot |
| FAINIT | objectives 1..175 (125: 110 base, 6 `$1$`, 4 `$2$`, 5 `$4$`): sort key, the played flags that open it and set bits 1 and 2 of its state, a floor, name and four lines | boot |
| OPINIT1 | the options panel's 62 items by page and item: tab, order, control kind, gauge style, maximum, step, name and two help lines | boot |
| OPINIT2 | the order of the options panel's pages 1..13 | boot |
| GSINIT | the new-game settings, ids 1, 11, 21, 22: name, kind and the help script | boot |
| TUINIT | the tutorials 1..50 (48): the window's place | boot |
| TUMES | chain script: each tutorial's pages, by tutorial and page (48 tutorials); its layers only exit | on demand: `tumes_chain_script_ids` (TUTORIAL; until bit 0 of `G[0x1d243b]` is set) |
| CNINIT | speakers, ids 1..973 (108: 88 base, 4 `$1$`, 10 `$2$`, 1 `$3$`, 5 `$4$`), a speaker id being a unit id: the full name, six name forms for the ADV plate, the text history's two faces | boot |
| EBINIT | units, ids 1..985 (390: 284 base, 15 `$1$`, 74 `$2$`, 2 `$3$`, 15 `$4$`; 360 with stats, 30 voices only): sex and voice character for the ADV page, names, pictures, footprint, race, routine, equipment, cards, skills, levels, base stats and growth, rewards, drops, voices; the 34 with a person id are the joinable characters | boot |
| CVINIT | voice settings, ids 0..45 (46: 31 base, 4 `$1$`, 10 `$2$`, 1 `$4$`): the default name colour, the speaker whose met mark lists it, the sample voice, the voice options' pictures and labels; a map from voice character to setting | boot |
| CCINIT | rank titles of character 1, ranks 1..5 (base only; `$1$` to `$4$CCINIT` only exit): the certificate item each needs, the title, the stats and skills a rank adds (no layer writes those) | boot |
| CLINIT | alternative clothes, 33 records of 23 characters, clothes 1..3 (1 base, 28 `$2$`, 1 `$3$`, 3 `$4$`; `$1$CLINIT` only exits): sort key, party-skill and flag gates, and the pictures, cards and voices that replace the character's own | boot |
| FOINIT | formations, ids 1..17 (11 base, 4 `$1$`, 2 `$2$`): the 5 × 5 grid of cells and their boost groups, the two groups' stat boosts, the item a formation needs, the picture, name and texts; FELLOWFORM, SETSALLY, CHECKFORM and SETBOOST read them | boot |
| GAINIT | targeting logics, ids 1..244 (93: 75 base, 4 `$1$`, 9 `$2$`, 1 `$3$`, 4 `$4$`): the name, sort key, provider kind and its parameters, the card classes it suits and the person a kind-74 logic waits for; LOINIT's rows name them, RTN runs them for the party | boot |
| RTINIT | unit routines, routine × 100 + step (92 routines 1..100, 541 steps: 284 base, 8 `$1$`, 211 `$2$`, 4 `$3$`, 34 `$4$`): each step's provider kind, chance, card slot, parameters, use limit, interval and first turn; RTN walks the routine EBINIT names for an enemy | boot |
| CMINIT | card combinations, ids 1..59 (47 base, 1 `$1$`, 10 `$2$`, 1 `$4$`): the card two ingredient cards make; SELACT lists the ones the acting unit can play | boot |
| (INIT2) | `routine_provider_scripts` `G[0x301ae7]`: the script of each provider kind RTN001..RTN083 (31 kinds), written by INIT2 itself (`INIT2@0x1ec`..`0x282`) | boot |
| ESINIT | enemy formations, ids 101..1724 (398: 317 base, 11 `$1$`, 54 `$2$`, 1 `$3$`, 15 `$4$`), slots 0..14 of 16: the unit, the field area, a column and a row range, a chance, two story-flag tests, a link to another slot (a fixed drop no layer writes) | on demand: `esinit_chain_script_ids` (SETPARTY, stop flag; run by BTLMAIN and ARENAMATCH for the battle's waves) |
| PAINIT | battle packs, ids 1..58 and 999 (55: 43 base, 1 `$1$`, 10 `$2$`, 1 `$4$`), slots 0..45 of 100: a field or weather card, its chance, wait and uses, a party skill-level range, a character who must take part, a side margin, two story-flag tests | on demand: `painit_chain_script_ids` (SETPACK, every slot, no stop flag; run by BTLMAIN for pack 999 and the battle's pack) |
| LOINIT | the first battle logic of 34 characters (15 base, 4 `$1$`, 9 `$2$`, 1 `$3$`, 5 `$4$`): 3 to 5 of a character's 14 rows, a GAINIT condition and an action each; the cells lie below the prefix and are saved | on demand: `loinit_chain_script_ids` (SETLOGIC, stop flag; run by UNITECH at a character's first join) |
| FSINIT | guest sorties 1..5, base only (`$1$` to `$4$FSINIT` only exit), up to 8 guests: the character, column and row (two flag tests and three equipment items no branch writes) | on demand: `fsinit_chain_script_ids` (SETGUEST, stop flag; run by CHECKSALLY when the battle names a sortie) |
| UNITECH | not a table: makes a character join, copying EBINIT's first-join fields into saved state and running SETLOGIC, CALCCC and CALCREVISE | on demand: INITGAME, EMPLOY, GAMESTART, 29 scenes and four debug scripts |
| SETCLOTH | not a table: picks the clothes a character wears from CLINIT's records | on demand: preload slot `0x1d` (SYSTEM4@0x23e) |
| ITINIT | items: name, class and kind, wearers and the skill needed, element, stat rows, roll maxima, growth caps, the skills a quality gives, prices, the unappraised form, battle animation, icon | boot |
| SKINIT | skill families of nine levels: list order, kind and group, chance and value per level, a stat row per level, level costs, animation, picture, level names | boot |
| CDINIT | cards (the battle's actions): name, kind and effect group, ranged flag, target side and area, element, wait, power row, heal amount, the granting skill and uses per level, battle animation, pictures | boot |
| AFINIT | kind names by class, the card each kind acts with, item kinds' use bits, skill and card group names, races, element affinity, a crafting grid | boot |
| BTANINIT2 | battle animations: up to three parts, an effect per side and a start time each | boot |
| BFANINIT | whole-screen battle animations: picture or movie, size, scale, cell animation, placement, sound | boot |
| EEINIT | the field's encounter chance by a counter's bracket and a level | boot |
| SYINIT | enemy symbols on the field: picture and the scouting values AGERC.DLL takes | boot |
| BTANINIT | one part of an effect: picture or movie, size, scale, cell animation, offsets, sound | on demand: `btaninit_chain_script_ids` (SETEFFECT; until the part's picture is set) |
| DUINIT | a fixed battle: place name, enemy parties, pack, exchange ids, music, backgrounds, weather, guest | on demand: `duinit_chain_script_ids` (BTL; every slot) |
| AGINIT | the exchange of lines before a battle: speaker, face, box, per id and step | on demand: `aginit_chain_script_ids` (ARGUE; until `G[0x3df602]` is set) |
| PREPARESS | rules that cancel rolled skills before they are kept | on demand: `preparess_chain_script_ids` (OPENSS; every slot) |
| CHECKSS1..CHECKSS4 | conditions under which a fired skill is dropped (cover, race slayers, …) | on demand: `checkss_chain_script_ids`, rows 0 to 3 of a [4][32] block (CHECKSS; every slot) |
| SETSSBONUS | fired skills' bonuses to the action's power row | on demand: `setssbonus_chain_script_ids` (CALCSS; every slot) |
| SETSSFLAG | states fired skills leave after the action | on demand: `setssflag_chain_script_ids` (COMMITSS; every slot) |
| REACTSS | fired skills' reactions after the action, card uses given back | on demand: `reactss_chain_script_ids` (CLOSESS; every slot) |
| SETSSBOOST | units' stat boosts from their side's skill levels | on demand: `setssboost_chain_script_ids` (SETBOOST; every slot) |
| FLINIT2 | places, ids 1..182 (120: 97 base, 23 `$2$`): short name, kind (3 a generated maze), DELIVERY and contract flags, the overview's layout, links and show/hide flags, maze exits (place, map, arrival position and facing), picture, maze floor, battle background, BGM, enemy level and spread | boot |
| MPINIT | maps, ids 11..921 (317: 273 base, 5 `$1$`, 27 `$2$`, 12 `$4$`): place, MP### builder and MPEV### event script, BGM, encounter groups, enemy level, encounter-rate column, overview mode, battle background, raw and overlay pictures, effects and .X models, origin, up to 100 tiles; map names, and the places' full names (†) | boot |
| ATINIT | the places' minimaps (122 places: 108 base, 2 `$1$`, 10 `$2$`, 2 `$4$`): up to 20 piece pictures, scales, pieces revealed on the first visit | boot |
| FLINIT | a place's object slots, up to 52, for the current place: kind, type (chest, pop-up, dig spot, gate, symbol enemy), three parameters, the count (122 base branches, 2 `$1$`, 23 `$2$`, 2 `$4$`) | on demand: `flinit_chain_script_ids` (SETFLOOROBJ) |
| OBINIT | object kinds, ids 1..510 (99, base only): picture, sprite anchor and size, animation, the kind it becomes when used, sound, fade, effect; DUNGEON's categories and the party skill each needs | boot |
| OBINIT2 | object kinds, ids 1..510 (110, base only): draw-order offset, wall polygon and event polygon | boot |
| DIINIT | digging, rows 1..87 of five entries (425: 72 rows base, 2 `$1$`, 10 `$2$`, 1 `$4$`): chance, item, count, and the party skill and level it needs | boot |
| LAINIT | land kinds 1..130 (55, base only): footstep sound, sprite set, draw flag, speed, drift, enemy movement limit, encounter-rate column, damage, guard skill | boot |
| MZINIT | the fixed parts of a generated maze for the current place: 29 by 29 template with open, optional and exit cells, the fixed cells of the place's object slots (19 base branches, 14 `$2$`) | on demand: `mzinit_chain_script_ids` (SETMAZE) |
| SETMAZE | chain walker and maze generator: picks the entrance, generates the layout into saved state on a new entry, rebuilds walls, objects and exits | on demand: SETMAPDATA for a map with no MP### script |
| COINIT | the leader's field sprites by sprite set, for the current leader (leaders 1 and 20 base, 7 `$1$`) | on demand: `coinit_chain_script_ids` (CHANGELEADER, FIELD, SETMAPTEX) |
| MBINIT | mobs' looks and conditions, (row, column) appearances in [1000][100] (353 with a sprite: 321 base, 5 `$1$`, 13 `$2$`, 1 `$3$`, 13 `$4$`; 340 with a portrait): portrait, sprite, offsets, facing, speech mode and lines, action and its values, required and forbidding flags | boot |
| MSINIT | mobs' places, the same appearances (351: 319 base, 5 `$1$`, 13 `$2$`, 1 `$3$`, 13 `$4$`): map and position | boot |
| ENINIT | the encounter patterns of the current group, up to 15: weight, the five waves' ESINIT formations and the PAINIT pack (137 base groups, 6 `$1$`, 10 `$2$`, 2 `$4$`; the first layer that knows the group wins) | on demand: `eninit_chain_script_ids` (SETENC) |
| AMINIT | the world map's areas 1..9 (6 base, 2 `$1$`, 1 `$4$`): picture, destination map, position and facing, icon position, required and closing flags; area names into TRADEFACT's strings (†) | boot |
| CKINIT | the facilities' clerks, 10 × facility + slot (7, base only: GUILD 1 and 2, BROTHEL 1 and 2, STUDIO 1 and 2, TRADE 1): character, BGM, figure, background, five voices; SETCLERK copies one by the companion | boot |
| QUINIT | the guild's quests, ids 1..618 (188: 187 base, 1 `$2$`): name, client, eight bill lines, sort key, kind (defeat, delivery, flags, floors), map and target, count, earlier quest, opening, achieving and closing flags, GP and item rewards | boot |
| ARINIT | the arena's matches, ids 1..222 (81: 76 base, 5 `$2$`): the tournament's entrants and seats (1..33), duels with people (101..131) and monsters (201..222); parties, argue scenes, battlefield, scenes, entry fee, lent equipment, mission group, picture | boot |
| MIINIT | the arena's missions, 7 × group + slot, groups 1..5 and 101..222 (348: 327 base, 21 `$2$`): name, kind, least and most value, three medal rewards; a story flag per group | boot |
| PRINIT | the arena's prizes, ids 1..112 (109: 70 base, 1 `$1$`, 33 `$2$`, 1 `$3$`, 4 `$4$`): item, medal and price, purchase limit, level, party skill and flag conditions | boot |
| SHINIT | the studio's wares of the shop in play `G[0x8f196a]` (the clerk slot, shops 1 and 2), by slot: item, stock, restocking interval and chance, two condition sets (character, party skill level, flags), purchase flag; shop 1 92 wares (base, `$1$`), shop 2 28 (base, `$1$`, `$3$`, `$4$`); `$2$` a bare exit | on demand: `shinit_chain_script_ids` (SETSALE, from STUDIO; every slot) |
| GMINIT | the 魔王石, ids 1..133 (100 base, 5 `$1$`, 26 `$2$`, 2 `$4$`): place, sort key, how it is found, a number of marks INFOGM draws; map events give them through ADDGEM | boot |
| FCINIT | the trade facts, ids 3..708 (82: 55 base, 4 `$1$`, 21 `$2$`, 2 `$4$`): name, sort key, cost in 魔王石, earlier fact, kind (bonus, item, storage box, level cap, carried-items limit), target and amount, flags, picture; CALCFACT applies them | boot |
| HAINIT | the brothel's girls, 100 × (brothel − 1) + entry (11, base only: 1..8 and 101..103): name, flags, price, visit counts and scenes, a flag after the visits, picture | boot |

## Boot

### The boot order

SYSTEM4 runs these steps on each root run:

1. It stops voices 0 to 2 and centres their pan (`SYSTEM4@0x4`..`0xd`, `@0x809`), sets the menu delay, the skip and
   present modes, releases the 3D effects and turns off lights 0 to 4 (`@0x10`..`0x2c`), stops ignoring the joystick's
   axes (`@0x2f`) and sets up the eight text layouts, their wait indicators, bounds and object ranges
   (`@0x32`..`0x17d`).
2. It loads `options_stored` `G[0x5]` from the shared profile (`SYSTEM4@0x184`). If the cell is set, it runs
   LOADCONFIG and LOADCHARM (`@0x18e`, `@0x191`); if not, INITCONFIG and INITCHARM (`@0x197`, `@0x19a`), then sets
   `G[0x5]` to 1 and stores it (`@0x19d`, `@0x1a2`). Then it runs CHECKCONFIG (`@0x1a5`).
3. It copies the inline array 0, 4, 5, 7 into `sound_channels` `G[0x1853c5]` (`SYSTEM4@0x1a8`), sets fourteen input
   actions and their keys (`@0x1ad`..`0x1ec`), maps the ten joystick buttons from `joystick_buttons` `G[0xc93e]`
   (`@0x1f1`..`0x21e`, INITCONFIG6 below), maps the mouse's third button, sets the system key mask and turns off
   touch registration (`@0x223`..`0x22e`).
4. It sets the display background, the tiled surfaces' edge, preloads four script slots and sets three pictures as
   textures 0xf to 0x11 (`SYSTEM4@0x233`..`0x270`).
5. It runs INIT2 (`SYSTEM4@0x277`, below), then sets up the message font (`@0x27a`..`0x2b9`): size 30, the text and
   effect colours `G[0x18543d]`, `G[0x18543e]`, and, only while `font_setup_state` `G[0x431f]` is not 2, the font
   `message_font_name` `GS[0xbbb]` in bold, the ruby font `ruby_font_name` `GS[0xbbc]` (op `0x2fe`), ruby size 10, line
   spacing 16, the render mode and offset CHECKCONFIG chose (`G[0x18543b]`, `G[0x18543c]`) and the glyph paddings,
   then `G[0x431f]` = 2.
6. It reaches op `0xae continue-save-load-stack-restore` (`SYSTEM4@0x2be`). On a numbered load, the engine zeroes
   every bank, copies the saved prefix back and runs each restored frame from its entry up to `0xae` ([the engine
   notes](engine-re.md), "A load zeroes each bank in full"), so steps 1 to 5 run on every boot and on every load, as in
   天結いキャッスルマイスター ([its boot](amayui-data-tables.md#the-boot-order)). After a numbered load the engine also runs
   `CALLBACK_LOAD.BIN`, which it looks up by name ([the engine notes](engine-re.md), the numbered load ops); it sets
   `bgm_restore_pending` `G[0x1853a7]` (`CALLBACK_LOAD@0x261`) among other things, and INIT2 restarts the BGM on it
   (below).
7. On the first root run only, it runs LOGO (`SYSTEM4@0x2c9`). Then, on every root run, it runs INIT (`@0x2cc`, below)
   and TITLE (`@0x2cf`), and enters the mode loop at `@0x2d2` ("Scenes, extras and progression" below).

### INITCONFIG (the options)

INITCONFIG runs INITCONFIG0 to INITCONFIG5, sets and stores five settings of its own and four of the stick, and runs
INITCONFIG6 (`INITCONFIG@0x0`..`0x70`). Each part sets its cells and stores each in the shared profile, and LOADCONFIG
loads them back. INITCONFIGALL runs INITCONFIG0 to 5 and the four INITREG scripts (`INITCONFIGALL@0x0`..`0x1b`); the
boot runs no INITREG script, so the engine keeps the message speed, the volumes and the input settings itself. The
options screen CONFIG1 reads an item's cell by its page `(local-int 0x57b9)` and item `(local-int 0x57ba)`
(`CONFIG1@0x196a`..`0x1d86`) and writes and stores it (`@0x1d87`..`0x2412`); the item names are OPINIT1's
([OPINIT1](#opinit1-and-opinit2-the-options-panel)). Every cell below lies below the saved prefix, so a save keeps
them too, but a load reloads them from the shared profile (step 2 above).

| cell | default | option item (OPINIT1 page, item) | holds |
|---|---|---|---|
| `G[0xc95a]` `autosave_off` | 0 | 1, 2 オートセーブの実行 (ON while 0) | FIELD autosaves on the return to town only while it is 0 (`FIELD@0x1677`) (INITCONFIG0). |
| `G[0xc961]` `save_comment_kept` | 0 | 1, 3 上書きセーブ時のコメント削除 (ON while 0) | SAVE tests it when a slot is overwritten (`SAVE@0xefd`, `@0x116a`) (INITCONFIG0). |
| `G[0xc959]` `screen_change_default_choice` | 0 | 1, 4 画面切替時の初期選択 | 72 scripts branch on it as a screen opens (`ALLMAP@0x35`, `ARENAFRONT@0x69`) (INITCONFIG0). |
| `G[0xc958]` `cursor_follow_bits` | 3 | 1, 5 and 1, 6 マウスカーソル自動追尾【選択肢】, 【戦闘】 (bits 0, 1) | `BUNKI@0x29a`, `CASTARM@0xaa3`, `FELLOWCARD@0xe17`; 19 scripts (INITCONFIG0). |
| `G[0xc971]` `maze_frame_rate` | 60 | 2, 1 迷宮ＦＰＳ (ON at 30) | CONFIG1 writes 30 for ON and 60 for OFF (`CONFIG1@0x1e70`, `@0x1e78`); CHECKCONFIG and the frame timing read it (`CHECKCONFIG@0x92`; [the engine notes](engine-re.md), op `0xd4`'s deadlines) (INITCONFIG1). |
| `G[0x16cc9d]` `auto_placement_bits` | 2 | 2, 2 and 2, 3 再加入時の自動配置, 初回加入時の自動配置 (bits 0, 1) | UNITECH tests them as a character joins (`UNITECH@0x34`, `@0x57`) (INITCONFIG1). |
| `G[0xc962]` `battle_effects_off_bits` | 0 | 3, 1 to 6 戦闘アニメ, ヒットエフェクト, スキル発動エフェクト, ラウンド開始演出, 行動中エフェクト, レベルアップ演出 (ON while bit item − 1 is clear) | BTLMAIN (`BTLMAIN@0x1766`, `@0x1e6d`, `@0x49b7`) (INITCONFIG1). |
| `G[0xc956]` `confirm_save_load` | 3 | 4, 1 and 4, 2 確認メッセージ表示 【データセーブ】, 【データロード】 (bits 0, 1) | `SAVE@0xd46`, `@0xe3f`, `@0x1271` (INITCONFIG0). |
| `G[0xc957]` `confirm_commands` | 31 | 4, 3 to 6 【タイトルへ戻る】, 【ゲームを終了】, 【その他】, 【アイテム廃棄】 (bits 0, 1, 2 and 4; `CONFIG1@0x1ac9`..`0x1b11`) | 238 scripts; no item shows bit 3 (INITCONFIG0). |
| `G[0xc96e]` `speaker_full_name_option` | 0 | 6, 2 フルネーム表記 (bit 0) | 203 scenes (INITCONFIG2). |
| `G[0xc96a]` `text_edge_on` | 1 | 6, 5 ＡＤＶ文字効果／縁表示 | 236 scripts and CHECKCONFIG, which picks the render mode and offset from it (INITCONFIG2). |
| `G[0xc969]` `speaker_colour_bits` | 2 | 6, 6 and 6, 7 キャラクター別縁色変更, キャラクター別文字色変更 (bits 0, 1) | 236 scripts (INITCONFIG2). |
| `GS[0xbbd]` `parameter_font_name` | 游ゴシック | 8, 1 パラメータ文字 | `CONFIG1@0x273a`, `@0x27b4` (INITCONFIG0). |
| `GS[0xbbe]` `number_font_name` | ＭＳ ゴシック | 8, 2 パラメータ数字 | `CONFIG1@0x2750` (INITCONFIG0). |
| `GS[0xbbf]` `description_font_name` | メイリオ | 8, 3 説明文 | `CONFIG1@0x2766` (INITCONFIG0). |
| `GS[0xbbc]` `ruby_font_name` | ＭＳ ゴシック | 8, 4 ＡＤＶルビ | Op `0x2fe`'s font (`SYSTEM4@0x29c`) (INITCONFIG0). |
| `GS[0xbbb]` `message_font_name` | メイリオ | 8, 5 ＡＤＶメッセージ | The message font (`SYSTEM4@0x296`); CONFIG1 sets `G[0x431f]` 0 when it changes (`CONFIG1@0x282a`) (INITCONFIG0). |
| `G[0xc96b]` `message_window_alpha` | 0xc0 | 9, 1 透明度 【通常】 | 272 scripts (INITCONFIG2). |
| `G[0xc96c]` `message_window_alpha_cg` | 0xa0 | 9, 2 透明度 【ＣＧ表示時】 | 269 scripts (INITCONFIG2). |
| `G[0xc966]` `message_window_colour` | `0x4040c0` | 9, 3 to 5 色変更 Ｒ, Ｇ, Ｂ | `0xRRGGBB`, split and joined by CONFIG1 (`CONFIG1@0x2515`..`0x26df`); 272 scripts draw with it (INITCONFIG2). |
| `G[0xc96d]` `novel_background_alpha` | 0x80 | 9, 6 透明度 【ノベルモード時】 | 269 scripts (INITCONFIG2). |
| `G[0xc967]` `message_window_frame_off_bits` | 0 | 9, 7 and 9, 8 ウィンドウ枠表示, ウィンドウ影表示 (ON while bit item − 7 is clear) | `CONFIG1@0x1c10`; 270 scripts (INITCONFIG2). |
| `G[0xc968]` `voice_continues_past_page` | 1 | 11, 1 文章切替時の音声継続 | 239 scripts (INITCONFIG3). |
| `G[0xc960]` `male_voice_off` | 0 | 11, 2, which OPINIT1 does not name (CONFIG1 shows 1 − the cell) | `CONFIG1@0x1ca4`; INITREGSOUND and INIT2 mute a voice line while bit 0 is set, `G[0x53ff]` is 1 and the speaker's sex `unit_sexes` `G[0x1c86e9 + G[0x53fb]]`, copied into `G[0x1c968b]`, is 1 (male) (`INITREGSOUND@0x86`, `@0xfc`..`0x126`), as 天結いキャッスルマイスター's `male_voice_off`; 187 scripts (INITCONFIG3). |
| `G[0xc965]` `background_sound_off` | 0 | 12, 1 効果音 (ON while 0) | While it is set INITREGSOUND releases channel 9 instead of looping the page's sound (`INITREGSOUND@0x34`) (INITCONFIG3). |
| `G[0xc964]` `background_voice_off` | 0 | 12, 2 音声 (ON while 0) | INITREGSOUND and INIT2 play the background voice only while it is 0 (`INITREGSOUND@0x58`, `INIT2@0x77f`) (INITCONFIG3). |
| `G[0xc96f]` `battle_click_keeps_auto` | 0 | 13, 3 戦闘中にクリックで自動選択解除 (ON while bit 0 is clear) | `ANIME@0x3d4`, `BTLMAIN@0x364e` (INITCONFIG5). |
| `G[0xc963]` `maze_skip_locked` | 0 | 13, 4 迷宮中スキップ状態固定 (bit 0) | `FIELD@0x1a26` (INITCONFIG5). |
| `G[0xc970]` `battle_skip_locked` | 0 | 13, 5 戦闘中スキップ状態固定 (bit 0) | `ANIME@0x61c`, `BTLMAIN@0x36ee`, `CONTINUE@0x539` (INITCONFIG5). |
| `G[0x1783]` | 0 | none | INITCONFIG1 sets and stores it; 115 scripts test it for 0 before they draw into an off-screen picture (`$1$MP902@0x2487`). Not decoded. |
| `G[0x3f37]` … +999 `voice_mute_switches` | 0 | none on CONFIG1 | 1000 cells, cleared and stored (`INITCONFIG4@0x0`); 211 scripts read one by the line's voice setting before a voice line ("CVINIT (voice settings)" below) (`INITREGSOUND@0xee`). |
| `G[0xc974]` … +999 `voice_volumes` | 10000 | 31, 4 ボイス音量 | One volume per voice setting (`INITCONFIG4@0x5`), armed before a voice plays (`INITREGSOUND@0x13b`); CONFIGCV changes them. |
| `G[0xcd5c]` … +999 `voice_name_colors` | CVINIT's | 31, 1 to 3 色変更 Ｒ, Ｇ, Ｂ | One colour per voice setting: CVINIT's `G[0x1c92a1 + i]`, or −1 where that is 0, each stored (`INITCONFIG4@0x3d`..`0x6f`); INIT2 fills a −1 again once CVINIT has a colour (below). |
| `G[0x431f]` `font_setup_state` | 0 | none | INITCONFIG2 and CALLBACK_LOAD set 0 (`INITCONFIG2@0x40`, `CALLBACK_LOAD@0x19`), SYSTEM4 2 after the font setup, which it skips at 2 (step 5 above); 305 scripts. |
| `G[0xc955]`, `G[0xc972]`, `G[0xc973]` | 3, 0, 1 | none on CONFIG1 | Pad settings CONFIGJOY changes and stores (`CONFIGJOY@0xc04`, `@0xc36`, `@0xd40`); `G[0xc973]`, 0 to 2, picks the button map INITCONFIG6 copies into `joystick_buttons` (below); 26 and 27 scripts test the last two (`ALLMAP@0xa0e`, `@0xb70`). Not decoded further (INITCONFIG). |
| `G[0xc954]`, `G[0xc948]` [4], `G[0xc94e]` [4] | 50; 1, 0, 3, 4; 0 × 4 | none on CONFIG1 | The stick's settings CONFIRMSTICK and CONFIRMSTICK2 read (`CONFIRMSTICK@0x2c0`, `CONFIRMSTICK2@0x265`). Not decoded (INITCONFIG). |
| `G[0xc93e]` [10] `joystick_buttons` | by `G[0xc973]` | none | INITCONFIG6 copies 2, 9, 0, 3, 4, 5, 6, 1, 7, 8 (layout 0), 0, 9, 2, 1, 4, 5, 6, 3, 7, 8 (1) or 0, 11, 3, 1, 4, 5, 6, 2, 7, 10 (2) and stores them (`INITCONFIG6@0x0`..`0x66`); SYSTEM4 maps the ten buttons from it (step 3). |

The other CONFIG1 items are the engine's own settings: ウィンドウ表示 (`get-windowed`, `request-screen-mode`,
`CONFIG1@0x198b`, `@0x1db4`), page 6 items 1, 3 and 4 (the glyph delay and the wheel's advance), page 7 (the auto mode's
option, pitches and times), page 10 (the volumes and routes) and page 13 items 1 and 2 (op `0x307`). INITREGMES sets the
glyph delay 25, the auto times 3000 and 2500, the pitches 300 and 150, option 0 and the wheel's advance 3;
INITREGSOUND the volumes 10000, 5000, 5000 and 7500 and routes 1 to 3 on; INITREGINPUT `set-effect-skip-on-click` 0
(op `0x307`); INITREGWIN gives the window's game area 1600 × 900 (op `0x353 size-window-game-area`,
`INITREGWIN@0x0`).

INITCHARM copies 1, 11, 12, 2, 3, 4, 5, 6, 7 into `G[0x1798]` … +8 and stores them; LOADCHARM loads them, CHARMEDIT
changes them. 236 scripts read them (`$1$SC0290@0x5c8`). Not decoded.

### INIT and INITGAME (the new game's cells)

INIT runs at every root run, before TITLE (`INIT@0x0`..`0x34`). Its cells lie below the saved prefix, so a save keeps
them; GAMESTART and the screens that own them change them afterwards.

| cell | value | read by |
|---|---|---|
| `GS[0xbb8]` `chapter_title`, `GS[0xbb9]` `chapter_subtitle` | 第○章 and a debug line | The chapter's title and subtitle, which 237 scripts set or read; INIT's are placeholders. |
| `G[0xd147]` | 1 | 24 scripts test it (`ARENASHOP@0x11a2`, `$4$SC1700@0xab31`). Not decoded. |
| `G[0xe5438]` `party_leader` | 1 | The leader: CHANGELEADER sets it from `G[0x6d108d]` and copies it into COINIT's selector `character_arg_id` `G[0x185459]` (`CHANGELEADER@0x1`, `@0xd`); DRAWSNEAK picks the leader's picture from `leader_pictures` by it (`DRAWSNEAK@0x23`); CHECKSALLY copies it into the character in play `G[0x6d1090]` (`CHECKSALLY@0x202`). |
| `G[0xd6068]` | 0 | BTL adds 1 to it at each fight (`BTL@0x807`). Not decoded further. |
| `G[0xd60a9]` | −2 | ARENACAP compares it (`ARENACAP@0xc2a`..`0xe22`). Not decoded. |
| `G[0xe5439]` `formation_chosen` | 1 | The formation in use, FOINIT's: CHECKSALLY copies it into the battle's (`CHECKSALLY@0xf1`), and BTLMAIN draws formations 12 to 14 apart (`BTLMAIN@0x71da`) ("FOINIT (formations)" below). |
| `G[0xe545f]`, `G[0xe5653]` | 1, 1 | `formation_placements` and `formation_placement_facings` of formation 1, cell 12, the grid's centre: character 1 stands there, facing 1. |
| `G[0xd149]` `asset_sort_bits` | 1 | GAMECLEAR stores it in the shared profile and GAMESTART loads it (`GAMECLEAR@0x1078`, `GAMESTART@0xba3`); SETASSETSORT tests its low and high halves (`SETASSETSORT@0x6`, `@0xe4`). Not decoded further. |

TITLE and GAMESTART run INITGAME. It sets the character in play `G[0x6d1090]` to 1 and UNITECH's argument
`script_argument` `G[0x185444]` to 0, runs UNITECH, and, in a scene (`system_mode` 1), clears `G[0x1d187b]`, sets
`G[0x1d187d]` to 2 and runs SHOWPOP (`INITGAME@0x0`..`0x25`). The first party is in "People: units, speakers, voices,
classes and parties" below ("The first party").

### INIT2 (the boot driver)

INIT2 writes its constants, calls the 49 base tables (`INIT2@0xc8`..`0x158`), fills slot 0 of the hook chains
(`@0x15b`..`0x1e7`) and the script and picture lists (`@0x1ec`..`0x2c8`), and runs op `0x143
run-mounted-append-autoruns` (`INIT2@0x2cd`). Then it puts back what a load needs. The inline arrays' values are read
from `INIT2.BIN`, where `copy-inline-int-array` reads a block with a count before it at the code offset.

| offset | write | what it is |
|---|---|---|
| `INIT2@0x0`..`0x37` | `scene_graphic_element_numbers` `G[0x1853e5]` … `G[0x1853f0]` = 201000, 201020, 201100, 201120 … 201260 (by 20), 203000 | The graphic element numbers of a scene's layers, as 天結いキャッスルマイスター's: 236 scripts index them by the layer `G[0x1853df]` (`$1$SC0290@0x6d3e`), and SYSTEM4 erases from the first (`SYSTEM4@0x38e`). |
| `INIT2@0x3c`..`0x73` | `GF[0x25]` … `GF[0x30]` = 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 1, 1 | A quad's texture coordinates, which `create-polygon` takes with the alphas and colours below (`SYSTEM4@0x41a`). A save keeps no float above `GF[0x14]`. |
| `INIT2@0x78`, `0x7d` | `quad_alphas` `G[0x185461]` … +3 = 255, `quad_colours` `G[0x185465]` … +3 = `0xffffff` | A quad's vertices' alpha and colour: 398 scripts' `create-polygon`. |
| `INIT2@0x82`..`0x8c` | `G[0x1d2518]` = 20, `G[0x1d2516]` = 36, `G[0x1d2517]` = 80 | Offsets the field's drawings subtract from or add to the screen's centre (`DRAWAIRFLOW@0x132`, `DRAWCH@0xce`, `DRAWSNEAK@0x8f`). Not decoded further. |
| `INIT2@0x91`..`0xb9` | `item_class_names` `GS[0x5271a]` + 1 … + 4 = 道具, 武器, 防具, 装飾; `skill_kind_names` `GS[0x5271f]` + 1 … + 5 = 迷宮, 常時, 特殊, 自動, 発動 | The item classes' and the skill kinds' names: DRAWTIPSK reads the second by a skill's kind (`DRAWTIPSK@0x2e2`); no script reads the first by its base ("Items, skills, cards and the battle" below). |
| `INIT2@0xbe`, `0xc3` | `battle_stat_limits` `G[0x8dc258]` [2][7] = 500 × 7, then 999 × 7 | The seven stats' limits: CALCREVISE clamps a unit's own stats to row 0 and the equipped total to row 1 (`CALCREVISE@0x53d`); CALCDAMAGE reads them too (`CALCDAMAGE@0x416`) ("Units' stats" in "Items, skills, cards and the battle" below). |
| `INIT2@0x15b`..`0x1e7` | the 26 chains' slot 0, 29 cells (CHECKSS has four rows) | "Hook chains" below. |
| `INIT2@0x1ec`..`0x282` | `routine_provider_scripts` `G[0x301ae7]` + n = RTN0nn for n = 1 to 18, 51, 61 to 65, 71 to 74, 81 to 83 | The unit routines' providers: RTN runs the script of a step's provider n (`RTN@0xc1`, `@0x321`, `@0x857`) ("People: units, speakers, voices, classes and parties" below). |
| `INIT2@0x287`..`0x2c8` | `leader_pictures` `G[0x1d24ad]` + 1 = CPS001AA; `cg_tab_sheets` `G[0x1a0575]`, `replay_page_sheets` `G[0x1a1092]` and `G[0x1a1315]` | The picture lists: the leader's below ("Hook chains"), the extras' in "The picture lists INIT2 writes" below. |
| `INIT2@0x2ce`..`0x332` | for ids 0 to 999: if `voice_name_colors[id]` < 0 and CVINIT's `G[0x1c92a1 + id]` > 0, copy it and store it | A colour the shared profile left unset (INITCONFIG4's −1) takes CVINIT's once a table gives it one, the appends' included. |
| `INIT2@0x335`..`0x35b` | if `G[0x903c7a]` is set: copy a 60 × 44 piece of that picture onto texture 0x10 at (504, 0) | Only `$1$AUTORUN` sets the cell, to `$1$SO018` (`$1$AUTORUN@0x115`), so APPEND01 patches one of SYSTEM4's textures (`SYSTEM4@0x262`). |
| `INIT2@0x35e`..`0x3e1` | in a scene (`system_mode` 1): SETWEATHER, then, for each of the 20 layers whose `G[0xda2bf + layer]` is set and whose graphic element exists, the NKINIT and CSINIT walks for layers 2 to 10 and the redraw (`INIT2@0x5a6`, `@0x674`) | A load inside a scene puts its weather and its characters' pictures back ("Scenes, extras and progression" below). |
| `INIT2@0x3e4`..`0x44e` | in a scene or mode 2: if `G[0xd7bac]` is set and element 0x3113c exists, clear the event picture arrays `G[0x8fa9d2]` …, walk EVINIT and draw them (`@0x6ab`, `@0x6fe`); then SETPOLYGON for each of layers 0 to 10 whose `G[0x43f2 + layer]` is set | The same for the event pictures and the polygons. |
| `INIT2@0x451`..`0x464` | if `G[0x53fc]`: the voice in play again (`@0x77c`); then CALCFACT, SETCHLIST, SETASSETSORT and REGULATEBRING | The derived state those four rebuild from the saved cells ("The town: quests, the arena, trade, the brothel and the shops" and "The characters' state" below). |
| `INIT2@0x467`..`0x49b` | if `G[0x53fe]` and `G[0xd15d]`: SETMAPDATA, SETMAPTEX, SETFLOORTEX, SETSSTEX, then DRAWCH | A load inside a labyrinth rebuilds the floor from the saved state ("The labyrinths and the town map: floors, objects, mobs and encounters" below). On a cold boot both cells are 0. |
| `INIT2@0x49e`..`0x59a` | if `G[0x1853a7]`: restart the BGM in play `G[0x1a1386]` with SNINIT's loop row (ops `0x35c`, `0x35d`) and the voice ducking `G[0x433b]`, `G[0x433c]` | After a load (CALLBACK_LOAD sets the cell, step 6 above). |
| `INIT2@0x59f` | `boot_done` `G[0x1853a6]` = 1 | Set at the end of every boot and load, one cell above the prefix; FIELD and 52 map scripts test it (`FIELD@0xc32`). |

### The appends' drivers

Op `0x143` runs the AUTORUN of each mounted append, in selector order: `$1$AUTORUN` to `$4$AUTORUN`. Each:

1. Calls its 49 fragments in INIT2's order (`@0x0`..`0x90`), with no test before any of them.
2. Puts its own scripts and pictures in its slot of the hook chains and lists (from `@0x93`; below).
3. Sets its bit of `installed_appends_mask` `G[0x903898]` (`bit-set (global-int 0x903898) 0x1`, `$1$AUTORUN@0x124`;
   `0x2`, `$2$AUTORUN@0x164`; `0x3`, `$3$AUTORUN@0x10b`; `0x4`, `$4$AUTORUN@0x11a`). 238 scripts read it: the scenes,
   TITLE and SAVE, and GAMESTART, which compares it with the mask GAMECLEAR stores in the shared profile
   (`GAMESTART@0x6`..`0x69`, `GAMECLEAR@0x106c`). The cell lies above the prefix, so the drivers set it again on every
   boot and load.

`$2$AUTORUN` also runs `reset-sound-list` once and `add-to-sound-list` seven times, for `$2$BGM061` to `$2$BGM067`
(ops `0x1d7` and `0x1d8`, `$2$AUTORUN@0x12e`..`0x15d`).

These fragments write nothing, each a bare `exit` (96 of the 196):

- `$1$` (23): CCINIT, CLINIT, OPINIT1, OPINIT2, GSINIT, SPINIT, MUINIT, EUINIT, SNINIT, VIINIT, BIINIT, TUINIT, OBINIT,
  OBINIT2, LAINIT, FLINIT2, EEINIT, ARINIT, MIINIT, HAINIT, QUINIT, CKINIT, BFANINIT.
- `$2$` (17): CCINIT, OPINIT1, OPINIT2, GSINIT, MUINIT, VIINIT, BIINIT, TUINIT, OBINIT, OBINIT2, LAINIT, AMINIT, EEINIT,
  HAINIT, CKINIT, BTANINIT2, BFANINIT.
- `$3$` (34): CCINIT, GMINIT, FOINIT, CVINIT, OPINIT1, OPINIT2, GSINIT, CGINIT, SPINIT, MUINIT, SNINIT, FAINIT, VIINIT,
  CIINIT, BIINIT, TUINIT, MPINIT, OBINIT, OBINIT2, LAINIT, SYINIT, ATINIT, FLINIT2, AMINIT, DIINIT, EEINIT, CMINIT,
  ARINIT, MIINIT, HAINIT, QUINIT, FCINIT, CKINIT, BFANINIT.
- `$4$` (22): CCINIT, FOINIT, OPINIT1, OPINIT2, GSINIT, MUINIT, SNINIT, VIINIT, CIINIT, BIINIT, TUINIT, OBINIT, OBINIT2,
  LAINIT, FLINIT2, EEINIT, ARINIT, MIINIT, HAINIT, QUINIT, CKINIT, BFANINIT.

So OPINIT1, OPINIT2, GSINIT, MUINIT, VIINIT, BIINIT, TUINIT, OBINIT, OBINIT2, LAINIT, EEINIT, HAINIT, CKINIT, CCINIT and
BFANINIT are the base's alone. None of the fragments writes below the saved prefix, and in the static image no
fragment changes a cell an earlier layer wrote, of its own table or another: each adds records, or fields of records,
of its own. That check waits for the executed image ("Tooling" above).

### Hook chains

INIT2 and the appends fill arrays of 32 slots, one slot per layer: slot 0 is the base game's entry and slot n append
n's. A walker loops the slot from 0 to 31 and calls each nonzero slot (`call-script (local-ptr …)`), so the layers run
in the order base, `$1$` … `$4$`; most walkers keep the slot in `G[0x1853cf]`, the mode scripts' SCJUMP walks and the
COINIT walks in `chain_walk_slot` `G[0x185441]` (`ARENA@0x236`..`0x26b`). The walks of six chains, NKINIT, MZINIT,
ENINIT, FSINIT, ESINIT and LOINIT, also stop **once `chain_handled` `G[0x903899]` is 1**: the walker clears it first and
tests it with the slot (`SETPARTY@0x45`..`0x6e`), and a layer sets it when it handles the request (`NKINIT@0x22`,
`FSINIT@0x1d`). There the first layer that knows the request wins. Base and `$1$` to `$4$` ESINIT and LOINIT set it, so
do base, `$1$`, `$2$` and `$4$` ENINIT, base, `$1$` and `$4$` NKINIT and base FSINIT; no MZINIT layer does, so SETMAZE's
walk runs every layer. Four walks stop on a cell of their own, set once a layer has answered: CSINIT's on the body
`G[0x8fabf2]` (`READCS@0x19`..`0x2e`), TUMES's on `G[0x1d243b]` (`TUTORIAL@0x544`..`0x559`), AGINIT's on `G[0x3df602]`
(`ARGUE@0x108`..`0x13c`) and BTANINIT's on the part's picture `G[0x6b4996 + part]` (`SETEFFECT@0xd8`..`0xf4`). Every
other chain is walked over every slot, as all of 天結いキャッスルマイスター's are ([its chains](amayui-data-tables.md#hook-chains)),
and where two layers write one cell the later wins. Two blocks are walked by rows: FIELD walks `[3][32]` from
`G[0x903aba]` on entering a map, row 0 (CLOSE) when `G[0x28b0d3 + G[0xa9965]]` is 1 and row 1 (START) otherwise
(`FIELD@0x1a1`..`0x200`), and row 2 (READY) when the map changes (`@0x563`..`0x5b6`); CHECKSS walks `[4][32]` from
`G[0x903b3a]` by a row it names (`CHECKSS@0x2c3`). The fragments' names are the call-script names of the ids the drivers
write. The chains lie back to back, 0x20 apart, from `G[0x90389a]` to `G[0x903c39]`, then the two picture lists only the
appends fill.

| chain | slot 0 (`INIT2`) | slots 1 to 4 | walked by |
|---|---|---|---|
| `scjump_chain_script_ids` `G[0x90389a]` | SCJUMP (`@0x15b`) | all four | ARENA (`@0x253`), BROTHEL (`@0x3c5`), BTL (`@0xd1`), FIELD (`@0x3b0`), GUILD (`@0x3c5`), STAY (`@0xe5f`), STUDIO and TRADE |
| `evinit_chain_script_ids` `G[0x9038ba]` | EVINIT (`@0x160`) | all four (`$3$` empty) | 151 scripts: the scenes, CGVIEWER, SETMEMOIR, SETPOLYGON, and INIT2 on a load (`@0x6e1`) |
| `csinit_chain_script_ids` `G[0x9038da]` | CSINIT (`@0x165`) | all four (`$3$` empty) | 203 scripts: the scenes, READCS, and INIT2 on a load (`@0x638`) |
| `nkinit_chain_script_ids` `G[0x9038fa]` | NKINIT (`@0x16a`) | all four (`$2$`, `$3$` empty) | 202 scripts: the scenes, and INIT2 on a load (`@0x5f2`) |
| `flinit_chain_script_ids` `G[0x90391a]` | FLINIT (`@0x16f`) | all four (`$3$` empty) | `SETFLOOROBJ@0x46` |
| `mzinit_chain_script_ids` `G[0x90393a]` | MZINIT (`@0x174`) | `$2$` (`$1$`, `$3$`, `$4$` empty) | `SETMAZE@0x220` |
| `coinit_chain_script_ids` `G[0x90395a]` | COINIT (`@0x179`) | `$1$` (`$2$` to `$4$` empty) | `CHANGELEADER@0x37`, `FIELD@0xbad`, `SETMAPTEX@0xe2` |
| `eninit_chain_script_ids` `G[0x90397a]` | ENINIT (`@0x17e`) | all four (`$3$` empty) | `SETENC@0x4d` |
| `fsinit_chain_script_ids` `G[0x90399a]` | FSINIT (`@0x19c`) | all four empty | `SETGUEST@0x63` |
| `esinit_chain_script_ids` `G[0x9039ba]` | ESINIT (`@0x183`) | all four | `SETPARTY@0x75` |
| `painit_chain_script_ids` `G[0x9039da]` | PAINIT (`@0x188`) | all four (`$3$` empty) | `SETPACK@0x62` |
| `duinit_chain_script_ids` `G[0x9039fa]` | DUINIT (`@0x18d`) | all four | `BTL@0x56b` |
| `aginit_chain_script_ids` `G[0x903a1a]` | AGINIT (`@0x192`) | all four | `ARGUE@0x124` |
| `loinit_chain_script_ids` `G[0x903a3a]` | LOINIT (`@0x197`) | all four | `SETLOGIC@0x3e` |
| `shinit_chain_script_ids` `G[0x903a5a]` | SHINIT (`@0x1a1`) | all four (`$2$` empty) | `SETSALE@0x80` |
| `btaninit_chain_script_ids` `G[0x903a7a]` | BTANINIT (`@0x1a6`) | all four (`$2$` empty) | `SETEFFECT@0xfb` |
| `tumes_chain_script_ids` `G[0x903a9a]` | TUMES (`@0x1ab`) | all four empty | `TUTORIAL@0x560` |
| `close_chain_script_ids` `G[0x903aba]` | CLOSE (`@0x1b0`) | all four empty | row 0 of the `[3][32]` block: `FIELD@0x1e0` |
| `start_chain_script_ids` `G[0x903ada]` | START (`@0x1b5`) | all four empty | row 1: the same walk |
| `ready_chain_script_ids` `G[0x903afa]` | READY (`@0x1ba`) | `$2$` (`$1$`, `$3$`, `$4$` empty) | row 2: `FIELD@0x596` |
| `preparess_chain_script_ids` `G[0x903b1a]` | PREPARESS (`@0x1bf`) | `$2$` | `OPENSS@0x360` |
| `checkss_chain_script_ids` `G[0x903b3a]` | CHECKSS1 to CHECKSS4 (`@0x1c4`..`0x1d3`) | CHECKSS2 in all four, CHECKSS3 in `$2$` | the rows of the `[4][32]` block: `CHECKSS@0x2c3` |
| `setssbonus_chain_script_ids` `G[0x903bba]` | SETSSBONUS (`@0x1d8`) | all four | `CALCSS@0x37` |
| `setssflag_chain_script_ids` `G[0x903bda]` | SETSSFLAG (`@0x1dd`) | `$2$` | `COMMITSS@0x7e` |
| `reactss_chain_script_ids` `G[0x903bfa]` | REACTSS (`@0x1e2`) | `$1$`, `$2$` | `CLOSESS@0x1d` |
| `setssboost_chain_script_ids` `G[0x903c1a]` | SETSSBOOST (`@0x1e7`) | `$1$`, `$2$`, `$4$` | `SETBOOST@0x185` |

CHECKSS4 is a bare `exit` in the base and has no append layer.

The drivers also fill lists of pictures by slot. `battle_skill_label_sheets` `G[0x903c3a]` and `board_append_sheets`
`G[0x903c5a]` take `$n$SO053` and `$n$SO046` in slot n of each append ("The appends' picture lists" in "Items, skills,
cards and the battle" below); `cg_tab_sheets` and `replay_page_sheets` take the appends' tabs and pages ("The picture
lists INIT2 writes" in "Scenes, extras and progression" below); and `$1$AUTORUN` puts `$1$CPS007AA` in slot 7 of
`leader_pictures` `G[0x1d24ad]` (`$1$AUTORUN@0x11a`), beside INIT2's CPS001AA in slot 1 (`INIT2@0x287`): DRAWSNEAK draws
the leader's (`DRAWSNEAK@0x23`).

## Scenes, extras and progression

This part covers how 封緘のグラセスタ picks and plays its scenes, and the tables the extras, the books, the options
panel and the tutorials read. It starts at SYSTEM4's mode loop, not at the boot: the boot order and the hook chains
are in "Boot". The tables are SCINIT (the scenes), the chain scripts SCJUMP (the scene
offers), EVINIT, CSINIT and NKINIT (the pictures a scene shows), CLOSE, START and READY (the field's entry hooks),
the extras CGINIT, SPINIT, MUINIT, SNINIT and EUINIT, the books VIINIT, CIINIT, BIINIT and FAINIT, the options
OPINIT1 and OPINIT2, the new-game settings GSINIT, and the tutorials TUINIT and TUMES. Every claim here comes from
the listings and the static image ("Tooling").

**Progression.** SYSTEM4 runs one mode at a time from `G[0x0]` (1 the scene pass, 2 NOVEL, 3 FIELD, 4 BTL and so on).
The game screens decide what plays next: each sets an offer context in `G[0x4326]` and walks the SCJUMP chain, whose
rules test played flags and other state and offer a scene by priority. The winning rule writes `G[0x0]` = 1 and the
scene number to `G[0x4325]`. On the field, context 4 instead fills a grid of map markers that the player walks onto.
The scene pass looks the scene's script up in SCINIT, runs it, and marks the scene seen. A scene script marks its own
played flag `G[0x17bf + scene]`, which is what later rules test: the played flags are the game's story flags.

**A scene's pictures.** The scene library each scene script carries asks three chains for pictures: EVINIT composes
an event CG from its event number, variant and difference; CSINIT splits a standing picture into a body and a face
pasted on it; NKINIT swaps a character's standing picture for another outfit's. INIT2 asks them again after a load to
redraw the scene.

**Extras.** ROOM is the extras room, with a guide drawn from EUINIT. Its screens read the gallery tables: CGMODE the
CG gallery (CGINIT, tab sheets INIT2 lists), HMODE the replays (SPINIT), MMODE the music room (MUINIT). SETMEMOIR
counts what is unlocked for each; the BGM positions of SNINIT serve every screen that restarts a track.

**Books, options and tutorials.** Four of INFO's books come from this part's tables: a glossary (VIINIT, INFOVO),
characters (CIINIT, INFOCH), rules and settings (BIINIT, INFOBA) and objectives (FAINIT, INFOFA, kept up by SETFATE).
CONFIG1 and CONFIGCV draw the options panel from OPINIT1 and OPINIT2; GAMESTART draws the new-game settings from
GSINIT. TUTORIAL places its window from TUINIT and asks the TUMES chain for each tutorial's pages.

### The mode loop and the scene pass (SYSTEM4)

After INIT (`SYSTEM4@0x2cc`) and TITLE (`SYSTEM4@0x2cf`), `SYSTEM4@0x2d2`..`0x804` loops over the mode in `G[0x0]`:

| `G[0x0]` | runs | at |
|---|---|---|
| 1 | the scene pass (below) | `SYSTEM4@0x31f`.. |
| 2 | NOVEL | |
| 3 | FIELD | |
| 4 | BTL | |
| 5 | ARENA | |
| 6 | ALLMAP | |
| 7 | BROTHEL | |
| 8 | GUILD | |
| 9 | STUDIO | |
| 10 | STAY | |
| 11 | TRADE | `..0x7f8` |
| other | prints `不正な実行モード` and runs throw-exit-request | `SYSTEM4@0x7fb`..`0x803` |

Before choosing a mode it reads a scene queue: when the count `G[0x7b15]` is nonzero and the index `G[0x7b16]` is
below it, it sets `G[0x0]` = 1 and `G[0x4325]` = `G[0x5405 + index]` (`SYSTEM4@0x2d9`..`0x2ff`); otherwise it clears
both and takes the next mode `G[0x1]` when it is above 0 (`SYSTEM4@0x302`..`0x31a`). No script fills the queue:
`G[0x5405]` is only read, and `G[0x7b15]` is only cleared (`SETADVFLAG@0x5`, BTL, GAMESTART, BROTHELMAIN, SN0000).

The scene pass:

1. **The script.** Unless the run switch `G[0x903c7b]` is set, the current script `G[0x177c]` becomes
   `G[0x1857c2 + scene]`, SCINIT's script (`SYSTEM4@0x32d`..`0x342`); where that is 0 it uses SC0000.BIN, id 0x69
   (`SYSTEM4@0x347`..`0x355`). Scene 0 in SC0000 sets `G[0x0]` = 2 with SN0000 (0x6a), the opening novel
   (`SC0000@0x12ed`..`0x1318`).
2. **The screen.** Unless `G[0x4379]` is set (no script sets it to anything but 0), it sets the screen up: with the
   over-screen switch `G[0x53fe]` set it erases objects 0x31128..0x61a80 (`SYSTEM4@0x38e`) and, in run mode, lays the
   picture `G[0x903c7f]` or a grey 0x808080 screen over them (`SYSTEM4@0x39a`..`0x3d1`); otherwise it clears the
   retained objects and lays a full-screen polygon (`SYSTEM4@0x3e5`..`0x44c`).
3. **The call.** It clears the event number and variant `G[0xd7bac]`, `G[0xd7bad]` (`SYSTEM4@0x455`, `@0x45a`), runs
   SETCHARM (`SYSTEM4@0x470`) and calls the script (`SYSTEM4@0x55d`). Afterwards it releases the sound channels
   (`SYSTEM4@0x570`..`0x57c`) and the pictures, clears the two cells again (`SYSTEM4@0x66a`), and runs SETWEATHER when
   `G[0x5400]` is set.
4. **The seen flag.** When `G[0x1caa39]`, `G[0x903c7b]`, `G[0x903c7d]`, `G[0x903c7c]` and `G[0x1853bf]` are all 0
   and the scene is 0..9999, it sets `G[0xda6bb + scene]` = 1 and stores it in the shared profile
   (`SYSTEM4@0x690`..`0x705`).
5. **What next.** It runs SETFATE (`SYSTEM4@0x709`, the objectives), then moves the queue index or takes the next mode
   `G[0x1]` when above 0 (`SYSTEM4@0x70c`..`0x72b`).

The switches that skip step 1 or step 4:

| cell | set by | meaning |
|---|---|---|
| `G[0x903c7b]` | 1 at `TITLE@0x8ec` (a debug start of scene 0 with a script typed at a `SC????.BIN` prompt); −1 at `TITLE@0x912`, `@0x930` and `HMODE@0xc6d`; 0 at `HMODE@0xe77`, in the scene library (`SC0000@0xe9d`, in 142 scene scripts) and DEBUGADV/2/3 | run a script given in `G[0x177c]`, not SCINIT's |
| `G[0x903c7c]` | 1 at `DEBUGBTL@0x0` | debug battle |
| `G[0x903c7d]` | 1 at `DEBUGFIELD@0xdb8`, `DEBUGFIELD2@0x0` | debug field; FIELD skips its SCJUMP walks when bit 0 is set (`FIELD@0x37e`) |
| `G[0x1853bf]` | 1 at `ROOM@0x0` | in the extras room |
| `G[0x1caa39]` | 1 at `TITLE@0x88c` (after INITGAME) and `GAMESTART@0xfb6`; 0 at `GAMESTART@0x101b` | not decoded beyond blocking the seen flag |
| `G[0x903c7f]` | 0x5464 at `TITLE@0x8e2` (with `G[0x53fe]` = 1 at `TITLE@0x8dd`) | run mode's backdrop picture |

`G[0x53fe]` takes SCINIT's over-screen flag `G[0x18ccf2 + scene]` where a scene is chosen: FIELD (`FIELD@0x5202`
among others), ALLMAP (`ALLMAP@0xd9c`) and 164 scene and map-event scripts. ALLMAP@0xdc5, BTL@0x13 and FIELD@0x1423
clear it.

### The played and seen flags

| cell | holds | written by | read by |
|---|---|---|---|
| `G[0x17bf]` [10000] | the played flags: flag n is `G[0x17bf + n]`. A scene sets its own (scene 0 `G[0x17bf]` at `SC0000@0x12ed`, scene 1 `G[0x17c0]` at `@0x131e`); the scene scripts carry 1401 `▼Gnnnn` comments, numbers 0..9109, 1342 of them right after the write of their own flag. Flags above the scene range serve as event flags (READY writes up to flag 8627, `G[0x3972]`) | the scene and map-event scripts, READY, CLOSE, START | SCJUMP's rules, SETFATE, SETCLOTH (condition v is flag v − 1: `SETCLOTH@0x11b`, `@0x155`) and about 24 other scripts (ADDITEM, ALLMAP, ARENAMATCH, BTLMAIN, CHECKCONTRACT, DUNGEON, FIELD, GAMESTART …) |
| `G[0xda6bb]` [10000] | the seen flags, one a scene | SYSTEM4 (`@0x6f2`..`0x705`), the scene library (`SC0000@0x1242`..`0x1255`), NOVEL, HMODE (`HMODE@0x1098`), DEBUGADV/2/3; each stores the cell in the shared profile | INFO, INFOCH, INFOVO (the books' unlock tests, below) |
| `G[0xda2d3]` [1000] | `speaker_met_marks`: a mark for each speaker `G[0x4320]`, which the scene library sets when the speaker's line shows (`SC0010@0x26570`..`0x265a6`; "CNINIT (speakers)") | the scene library, shared profile | CONFIG2, CONFIGCV, INFO (CIINIT's unlock test) |
| `G[0xd7baf]` [1000][10] | the event CG seen bits (EVINIT, below) | the scene library, shared profile | SETMEMOIR, CGMODE, CGVIEWER |

The arrays lie back to back: `G[0xd7baf]` + 10000 is `G[0xda2bf]` [20], each picture slot's base picture; + 20 is
`G[0xda2d3]`; + 1000 is `G[0xda6bb]`; + 10000 is `G[0xdcdcb]`, which INFO reads for another book. All lie below the
saved prefix, so a save keeps them; the seen flags and marks also live in the shared profile, so a new game keeps
them too.

### SETADVFLAG (resetting the offers)

`SETADVFLAG@0x0`..`0x2d` sets the best priority `G[0x185443]` to 0x7fffffff and the queue count `G[0x7b15]` to 0; for
context 4 it also fills the marker grid `G[0x16cd04]` with −1 over 1000 × 100 cells. Unlike amayui's it walks no
chain. Every walker calls it right after setting the context and before the walk: FIELD through `FIELD@0x6dc9` (called
at `FIELD@0x37b`, `@0x3e6`, `@0x451`, `@0xb0b` …), and ARENA@0x28b, BROTHEL@0x3fd, BTL@0xb37, GUILD@0x3fd,
STAY@0xe9c, STUDIO@0x3ef, TRADE@0x3f1.

### SCJUMP (the scene offers)

SCJUMP is the chain `G[0x90389a]`. Its walkers loop the slot index `G[0x185441]` over all 32 slots with no stop test
(`FIELD@0x393`..`0x3c8`), so every layer's rules run and the priorities decide; no rule sets `G[0x903899]`. FIELD
skips its walks when bit 0 of `G[0x903c7d]` is set (`FIELD@0x37e`). Each layer dispatches on the context `G[0x4326]`
over contexts 1..10 (`SCJUMP@0x0`..`0x8c`); context 6 is empty in every layer.

| context | set by | when |
|---|---|---|
| 1 | `FIELD@0x363` | the place `G[0xa9963]` changed, the previous place `G[0xa9964]` was 0, and `G[0x28b0d3 + place]` is 1 |
| 2 | `FIELD@0x3ce` | as 1, with `G[0x28b0d3 + place]` not 1 |
| 3 | `FIELD@0x439` | the place changed from a nonzero place |
| 4 | `FIELD@0xaf3`, `@0x2266`, `@0x247b`, `@0x5316` | the map markers (below) |
| 5 | `STAY@0xe12` | STAY, when `G[0x1d187f]` is 0 |
| 6 | `FIELD@0x4ae8` | no layer has a rule for it |
| 7 | `BTL@0x84` | before a battle, when `G[0xbd2bc]` is 0 |
| 8 | `BTL@0x9d0` | after a battle, when `G[0xbd2bc]` is 0 |
| 9 | `FIELD@0xde7` | when `G[0x16cc9c]` is set (FIELD clears it at `@0xde2`) |
| 10 | ARENA@0x206, BROTHEL@0x378, GUILD@0x378, STUDIO@0x36a, TRADE@0x36c | entering a town facility |

The map events (MPEV…) and FIELD set the context back to 0 (for example `FIELD@0xff0`, `@0x51fd`, `MPEV036`).

**Choose rules** (contexts 1–3, 5, 7–10), for example `SCJUMP@0x8f`..`0xc3`:
`if (tests && G[0x185443] > P) { G[0x0] = 1; G[0x4325] = SCENE; G[0x185443] = P }`. The lowest P wins, and at equal P
the first rule walked wins.

**Grid rules** (context 4), for example `SCJUMP@0x1ac4`..`0x1b10`: when the tests hold, the cell
`G[0x16cd04 + 100 × row + column]` takes SCENE if it is below 0, or if its occupant (kept in `G[0x185442]`) has a
larger SCINIT priority `G[0x18a5e2 + scene]` than SCENE's. FIELD lists the map's markers by row `G[0x701e0 + i]` and
column `G[0x70244 + i]` for i below `G[0xa8668]`, sets bit 1 of `G[0x7017c + i]` where the cell holds a scene
(`FIELD@0x4c3f`), and draws the scene's icon `G[0x18f402 + scene]` from texture 0xac, a 0x39 × 0x49 cut at
x = 0x192 + (icon − 1) × 0x3b (`FIELD@0x5a5b`..`0x5ab9`). Stepping on one (`FIELD@0x51de`..`0x5209`) sets `G[0x0]` = 1,
`G[0x1]` = 3, `G[0x3]` = 0, `G[0x4325]` = the cell, `G[0x4326]` = 0 and `G[0x53fe]` = `G[0x18ccf2 + scene]`. DUNGEON
reads the grid too (`DUNGEON@0x1fc9`, `@0x36fd`). A row and a column are a mob's: FIELD lists the present mobs into
the same cells (`field_mob_rows`, `field_mob_columns`), and MBINIT keys an appearance 100 × row + column, so a
context-4 rule puts a scene on a mob ("MBINIT and MSINIT (mobs)"; not checked in play).

| layer | rules | by context (rules / scenes) |
|---|---|---|
| base | 431 | 1: 18/18 (P 10 ×16, 0, 11); 2: 12/12; 3: 62/59; 4: 268 grid rules / 264 scenes on 129 cells; 5: 16/16; 7: 8/8 (all P 11); 8: 27/12 (P 12 ×20); 9: 14/14; 10: 6/6 |
| `$1$` | 5 | 2: 2; 3: 1; 4: 2 |
| `$2$` | 37 | 1: 1; 3: 1 (P 15); 4: 35 / 34 |
| `$3$` | 2 | 4: 2 |
| `$4$` | 13 | 4: 13 |

The tests: of the base context 4's 826 tests, 714 are on played flags; the rest test the place `G[0xa9963]`, the map
`G[0xd151]`, the bits of `G[0x11de81]`..`G[0x11def5]` (`and … 0x7`), `G[0xe5049]`, `G[0x168ee6]`.., `G[0xbd2ba]` and
`G[0xacc7]`. The rules offer 463 distinct scenes, every one of them in SCINIT; 464 SCINIT scenes are offered by no
rule, and the map events start those by writing `G[0x4325]` themselves (for example `MPEV312@0x3dc`..`0x401`).

SCJUMP writes below the saved prefix: `G[0x0]`, `G[0x4325]` and the grid `G[0x16cd04]` [1000][100], which ends at
`G[0x1853a3]`, just below the last saved cell `G[0x1853a4]`. `$3$SCJUMP` and `$4$SCJUMP` have only grid rules. The grid
is refilled by every context-4 walk, so what a save keeps of it matters only until the next one.

`tools/scjump_decode.py --game fuukan` (static, no `--verify`) printed nothing in three minutes and was stopped
(exit 124); it wrote no `scjump-decisions` file. Its constants are Himegari's (the chapter global 0x3234, the decision
global 0x62ccf), so fuukan's rules above come from reading the listings.

### SCINIT (scenes)

Capacity 10000, ids 0..9003. Its layers write 927 scenes: base 816 (0..9003), `$1$` 18 (290..4958), `$2$` 63
(570..4998), `$3$` 3 (1090..1092), `$4$` 27 (1700..5013). No layer writes an id an earlier layer wrote. By thousands:
0xxx 114, 1xxx 300, 2xxx 134, 4xxx 349, 5xxx 10, 6xxx 19, 9xxx 1. The base writes the script of 48 ids twice, each
time the same value (885 writes); `$2$` rewrites 3 and `$4$` 1 the same way. The arrays lie 10000 apart.

| array | cells per id | ids written | values | holds; readers |
|---|---|---|---|---|
| `G[0x1857c2]` | 1 | 927 | script ids, 105 (SC0000) up; 138 distinct scripts; an append's carry its selector in the top byte (`$2$`: 0x2000000 + id) | the scene's script; `SYSTEM4@0x33b` |
| `G[0x187ed2]` | 1 | 1..10 | the offer context: it matches the context of the rule that offers the scene for 467 of 488 rule–scene pairs | no script reads it |
| `G[0x18a5e2]` | 1 | 523 | 4, 5, 9, 10, 11, 12, 14, 15 | the priority; the grid rules compare it (`SCJUMP@0x1ac4`..); the choose rules carry the same P as constants |
| `G[0x18ccf2]` | 1 | 294 (1005..5005) | 1 | over-screen: the scene plays over the screen it starts from; FIELD and the map events copy it into `G[0x53fe]` |
| `G[0x18f402]` | 1 | 339 (413..5005) | 1..14 | the marker icon; `FIELD@0x5a6b`, `@0x6554` |
| `G[0x191b12]` | 1 | none | | no script writes it; `FIELD@0x4fbd` reads it to override a marker's local value (`FIELD@0x4f94`..`0x4fd2`); not decoded |

### EVINIT (event CGs)

The chain `G[0x9038ba]`. It dispatches on the pair of the event number `G[0xd7bac]` and variant `G[0xd7bad]`, blocks
of `eq … and jcc` each ending at the exit. For each difference d (1..31) of the pair a branch fills the arrays
below; EVINIT does not read the difference `G[0xd7bae]`, by which the caller then picks one (SETMEMOIR walks it from
1, `SETMEMOIR@0xe0`..`0xef`):

| array | cells | holds |
|---|---|---|
| `G[0x8fa9d2]` [32] | `+ d` | the base picture (EV…A.AGF and its letters) |
| `G[0x8fa9f2]` [32][5] | `+ 5d + k` | up to five overlay pictures (EV…_AB.AGF …) |
| `G[0x8faa92]` [32][5] | `+ 5d + k` | each overlay's x |
| `G[0x8fab32]` [32][5] | `+ 5d + k` | each overlay's y |
| `G[0x8fabd2]` [32] | `+ d` | the picture a save shows (EVM….AGF); `SAVE@0xfca`..`0x1015`, `FIELD@0x6e16`, `GAMECLEAR@0x19fb` |

| layer | pairs (event, variant) | events | pictures / overlays / save pictures |
|---|---|---|---|
| base | 426 | 137 numbers, 1..800; variants 1..10 | 1294 / 1417 / 660; up to 14 differences |
| `$1$` | 6 | 900..905 | 53 / 121 / 14; up to 29 differences |
| `$2$` | 23 | 911..927 | 127 / 243 / 73 |
| `$3$` | none: a bare exit | | |
| `$4$` | 18 | 950..956 | 46 / 51 / 34 |

The walkers clear the five arrays first (0x20, 0xa0, 0xa0, 0xa0, 0x20 cells) and walk every slot with no stop test:
the scene library when the event changes (`SC0010@0x1738`..`0x1757`, the walk at `SC0010@0x26749`..`0x26797`),
SETMEMOIR (`SETMEMOIR@0x2d8`..`0x329`), CGVIEWER, SETPOLYGON and INIT2 after a load (`INIT2@0x6ab`..`0x6fc`). A scene
sets, for example, `G[0xd7bac]` = 0x320, `G[0xd7bad]` = 1, `G[0xd7bae]` = 2 (`SC0010@0x1729`..`0x1733`); the library
then sets slot 1's request `G[0x1853bc]` to `G[0x8fa9d2 + d]`, and marks bit d − 1 of
`G[0xd7baf + 10 × event + variant − 1]`, loaded from and stored to the shared profile (`SC0010@0x266e3`..`0x26744`).
EVINIT writes nothing below the saved prefix; the cells that select it (`G[0xd7bac]`..`G[0xd7bae]`, `G[0xda2bf]`) lie
below it, and INIT2 rebuilds the scene's pictures from them after a load when `G[0x0]` is 1 or 2
(`INIT2@0x35e`..`0x44e`).

### CSINIT (standing pictures: body and face)

The chain `G[0x9038da]`, selector `G[0x1853bc]`, a standing picture. A branch maps each face picture of a group to its
body: for CS001AAA..CS001AAH the body CS001AAA goes to `G[0x8fabf2]`, the face to `G[0x8fabf3]`, pasted at
`G[0x8fabf4]` = 0x1dc, `G[0x8fabf5]` = 0x66 (`CSINIT@0x0`..`0xa2`); for the body itself `G[0x8fabf3]` = 0.

| layer | bodies | pictures tested | paste positions |
|---|---|---|---|
| base | 141 | 1144 | 66 |
| `$1$` | 10 | 76 | 4 |
| `$2$` | 19 | 153 | 18 |
| `$3$` | none: a bare exit | | |
| `$4$` | 3 | 18 | 1 |

Its walkers stop once `G[0x8fabf2]` is set: the scene library (`SC0010@0x26311`..`0x26354`), which then sets the
slot's `G[0xda2bf + slot]` to the face when one applies and `G[0x1853bc]` to the body (`SC0010@0x26357`..`0x26371`)
and pastes the face (`SC0010@0x264c9`); READCS (`READCS@0x0`..`0xa6`, drawing into texture `G[0x18545d]`); and INIT2
(`INIT2@0x60d`..`0x672`, paste at `INIT2@0x674`). It writes nothing below the saved prefix.

### NKINIT (outfit swaps)

The chain `G[0x9038fa]`, selector `G[0x1853bc]`. For a standing picture (for example CS002AAA) a branch sets the
character `G[0x185459]` (2 here), calls the preloaded slot 0x1d, SETCLOTH (`SYSTEM4@0x23e`), reads
`G[0x185458]` = `G[0x7e8639 + 10 × character + G[0x7e5f28]]` (`NKINIT@0x58c4`..`0x58d2`), and when that is set swaps
the picture for the other outfit's (CS002CAA); it sets the stop flag `G[0x903899]` = 1 (`NKINIT@0x0`..`0x27`).
SETCLOTH picks the outfit `G[0x7e5f28]` from CLINIT's arrays (another part's table). Its walkers stop on
`G[0x903899]`, for picture slots 2..10 (`G[0x1853df]`): the scene library (`SC0010@0x262aa`..`0x2630e`) and INIT2
(`INIT2@0x5a6`..`0x60a`).

| layer | pictures | characters |
|---|---|---|
| base | 541, each with an alternate | 20 characters, 2..78 |
| `$1$` | 38 | 15..18 |
| `$2$`, `$3$` | none: a bare exit | |
| `$4$` | 16 | 48 |

It writes nothing below the saved prefix (`G[0x1853bc]`, `G[0x185458]`, `G[0x185459]` lie above it).

### CLOSE, START and READY (the field's entry hooks)

FIELD walks `G[0x903aba]` as a [3][32] block, every slot of a row with no stop test: on entry, row 0, CLOSE, when
`G[0x28b0d3 + G[0xa9965]]` is 1, else row 1, START, (`FIELD@0x1a1`..`0x200`); row 2, READY, when the map `G[0xd151]`
differs from `G[0xd153]` (`FIELD@0x563`..`0x5b6`). All three write played and event flags, below the saved prefix.

| script | layers with code | what it does |
|---|---|---|
| CLOSE | base | clears `G[0x3772]`; on floor 1 clears `G[0x3732]`..`G[0x3736]` and sets `G[0x333d]` when `G[0x17f1]` is 1 and `G[0x28ce]` 0 (`CLOSE@0x0`..`0x51`) |
| START | base | clears `G[0x3732]` on floor 0x9b |
| READY | base, `$2$` | comments name the FloorNo and MapNo it tests. It counts `G[0x3338]` up to 30, then sets `G[0x3339]`; it sets `G[0x350b]` and `G[0x350c]` from `G[0xa3ea]` and `G[0x7f03]`; on map 0xb it clears `G[0x3732]` and sets `G[0x3323]`, `G[0x334b]`, `G[0x3346]`, `G[0x3348]`, `G[0x3347]` by conditions; by map it writes `G[0x3774]`, `G[0x3335]`, `G[0x373d]`, `G[0x3732]`, by floor `G[0x376b]`, `G[0x376c]` (`READY@0x0`..`0x207`). `$2$READY` sets `G[0x3971]` when six flags `G[0x2b2f]`..`G[0x2b39]` (odd cells) are all 1, and clears `G[0x3972]` on map 0x29 |

The other layers of the three are bare exits.

### CGINIT (the CG gallery)

Two arrays of 10000, read as [40 tabs][25 thumbnails][10]: entry k of thumbnail t on tab p is
`G[0x194225 + 250p + 10t + k]` (the event number) and `G[0x196935 + …]` (the variant). Every entry is one of
EVINIT's (event, variant) pairs, and every pair has one entry.

| layer | entries | tabs |
|---|---|---|
| base | 426 | 0–5: 85, 69, 74, 87, 93, 18 (tabs 0–4 use all 25 thumbnails, tab 5 uses 11) |
| `$1$` | 6 | 20 |
| `$2$` | 23 | 21 |
| `$3$` | none | |
| `$4$` | 18 | 23 |

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x194225]` | 1 | 166 events, 1..956 | the event number; SETMEMOIR, CGVIEWER (`@0xcf3`) |
| `G[0x196935]` | 1 | 1..10 | the variant; SETMEMOIR, CGVIEWER (`@0xd11`) |

SETMEMOIR (`SETMEMOIR@0x0`..`0x194`) loads each entry's seen bits from the shared profile and walks EVINIT for it;
for each difference with a picture it counts the seen ones into `G[0x1a05a0]` [40][25] and all into `G[0x1a0988]`
[40][25], with the totals `G[0x1a059e]` (seen), `G[0x1a059f]` (all) and `G[0x1a059d]` (percent). CGMODE cuts each
thumbnail from the tab's sheet (192 × 108 at (t mod 5) × 200, (t / 5) × 120: `CGMODE@0x13e7`..`0x14e1`), draws the
counts and a locked tile where none is seen, and opens CGVIEWER (`CGMODE@0xaaf`) with the tab `G[0x1a0d70]` and the
thumbnail `G[0x1a0d71]`. ROOM draws the totals (`ROOM@0xdcc`..`0xdfb`).

### SPINIT (the replay gallery)

Capacity 400, id = 10 × page + slot: base pages 0–4 (46 SP….BIN scripts) and page 30 (300 OP.MPG, 301 ED.MPG);
`$2$` page 21 (2 entries); `$4$` page 23 (3 entries). 53 entries.

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x1a0d72]` | 1 | a script or a movie | the entry; `HMODE@0xb09`, `@0xe7c`, `@0x114c`, SETMEMOIR |
| `G[0x1a0f02]` | 1 | 1 (2 entries), 2 (51) | the kind: 1 a movie, played by `HMODE@0x1157`; 2 a script, run as a scene (`HMODE@0x9bc`..`0x9db`, `G[0x0]` = 1 at `HMODE@0xc67`) |

SETMEMOIR (`SETMEMOIR@0x19b`..`0x24b`) sets `G[0x1a10bd]` [40][10] for each entry whose resource the catalog has
unlocked (is-catalog-resource-unlocked, `SETMEMOIR@0x20d`), with the totals `G[0x1a10bb]` (unlocked), `G[0x1a10bc]`
(all) and `G[0x1a10ba]` (percent). HMODE reads `G[0x1a10bd]` (`HMODE@0x99a`, `@0x18a3`).

### MUINIT (the music room)

Capacity 100, ids 1..28, base only (its layers write nothing).

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x1a124d]` | 1 | 23 BGM….WAV, 3 BGM….XWM, OP.BIN, ED.BIN | the resource that unlocks the track; `SETMEMOIR@0x283` |
| `G[0x1a12b1]` | 1 | 2..51 | the BGM track; `MMODE@0x684`, `@0x770`, `@0x821`, `@0x8e0` |
| `GS[0x348c]` | 1 | titles (『…』) | no script reads them; MMODE uses no string global |

SETMEMOIR (`SETMEMOIR@0x252`..`0x2cf`) clears `G[0x1a1322]` [100], then for each id with a resource puts the id in
the slot `G[0x1a1322 + n]`, n the count of tracks with a resource so far, when the catalog has the resource unlocked
(`SETMEMOIR@0x298`..`0x2ab`); `G[0x1a1320]` counts the unlocked, `G[0x1a1321]` all, `G[0x1a131f]` the percent.

### SNINIT (BGM positions)

Capacity 100 tracks of 4 cells, `G[0x1a1387 + 4 × track + k]`; the layers write columns 1..3 of 21 tracks: base 17
(3..60), `$2$` 4 (61, 62, 65, 67). Column 0 is never written. On every row column 1 is column 2 plus column 3.

| array | cells per id | values | readers |
|---|---|---|---|
| `G[0x1a1387]` | 4 | column 1 91000..266000, column 2 300..122000, column 3 80000..166000 | 234 scripts and INIT2: columns 0 and 1 go to op 0x35c, columns 2, 3 and −1 to op 0x35d, before the BGM `G[0x1a1386]` restarts (`INIT2@0x4ca`..`0x54b`, `SC0000@0x132c`..`0x135d`, `ROOM@0x107`..`0x13f`) |

INIT2 takes the playing track (`INIT2@0x4a5`..`0x4a9`); an append's track (a high byte set) reads row
(track & 0xffffff) + 60 (`INIT2@0x4bc`..`0x4c3`), which is where `$2$` writes. The values look like positions, but
what 0x35c and 0x35d do is not decoded: `vm-map/opcodes.toml` has them as compatibility stubs.

### EUINIT (the extras room's guides)

Capacity 10; guide 1 base, 2 `$2$`, 3 `$3$`, 4 `$4$` (`$1$` writes nothing). The arrays lie 10 apart.

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x1a1518]` | 1 | guides 1..4: 14, 19, 51, 2 | the character; its voice setting through `G[0x1c86e9]`, `G[0x1c8ad1]`, `G[0x1c8eb9]`, muted by `G[0x3f37 + group]` (`ROOM@0x68b`..`0x74c`); `ROOM@0x31` |
| `G[0x1a1522]` | 1 | 50, 50, 30, 50 | the weight of the random draw; `ROOM@0x3f` |
| `G[0x1a152c]` | 1 | 41, 52, 52, 41 | the room's BGM, restarted through SNINIT (`ROOM@0xfb`..`0x146`); `HMODE@0x10b5`, `@0x115e`, `MMODE@0xd86` |
| `G[0x1a1536]` | 1 | CS014AAA, `$2$CS019AAA`, CS051AAG, CS002AAA | the standing picture, drawn through READCS centred on x 280, bottom at 900 (`ROOM@0x786`..`0x7b3`, `@0x992`..`0x9bc`); `CGMODE@0xd7a`, `HMODE@0x11ff` |
| `G[0x1a1540]` | 1 | BG016CA for each guide | the background; `ROOM@0x771`, `CGMODE@0xd65`, `HMODE@0x11ea` |
| `G[0x1a154a]` † | 5 | five XWM voices each (EUB…, `$2$FIA…`, `$3$CHE…`, `$4$LIL…`) | the guide's voice lines; `ROOM@0x679`, `@0x741` |

† `init_layout.py` puts the voices at `G[0x1a154e]` stride 4, off the grid: five cells in four records are too few for
stride 5 to win. ROOM indexes `G[0x1a154a]` with 5 cells an id, which lies on the grid (`G[0x1a1540]` + 10).

ROOM's guide is `G[0x1a1517]`, 1 unless `G[0xc939]` is set (from the shared profile; `GAMECLEAR@0xe6f` sets bit 0):
then ROOM draws one by weight (`ROOM@0xa`..`0xc3`, random-modulo at `ROOM@0x7b`), and runs SETMEMOIR (`ROOM@0x149`).

### The picture lists INIT2 writes

INIT2 writes three lists of sheet pictures itself (`INIT2@0x28c`..`0x2c8`), and the appends' AUTORUN scripts add to
them:

| array | holds | entries | readers |
|---|---|---|---|
| `G[0x1a0575]` [40] | the CG gallery's tab sheets | SO041A..F at 0..5; `$1$` at 20 (`$1$AUTORUN@0x11f`, `G[0x1a0589]`), `$2$` at 21 (`$2$AUTORUN@0x124`), `$4$` at 23 (`$4$AUTORUN@0x110`) | `CGMODE@0xc10`, `@0x137f` |
| `G[0x1a1092]` [40] | the replay pages' sheets | SO042A..E at 0..4, SO042Z at 30 (`G[0x1a10b0]`); `$2$` at 21 (`$2$AUTORUN@0x129`), `$4$` at 23 (`$4$AUTORUN@0x115`) | `HMODE@0xab6`, `@0x183b` |
| `G[0x1a1315]` | the music room's sheet | SO043A (`INIT2@0x2c8`) | no script reads it by its address |

The list indexes are CGINIT's tabs and SPINIT's pages. The extras' cells lie together from `G[0x1a0575]` to
`G[0x1a157c]`: the lists, SETMEMOIR's counts, the gallery cursors, SPINIT, MUINIT, the BGM `G[0x1a1386]`, SNINIT,
ROOM's guide and EUINIT.

### VIINIT (the glossary)

Capacity 1000, ids 1..57, 47 entries, base only. Places, states and terms (ラウルバーシュ大陸 …).

| array | cells per id | ids written | values | holds; readers |
|---|---|---|---|---|
| `G[0x1a639e]` | 1 | 47 | 1 (15), 4 (32) | the book's tab; `INFOVO@0xc21`, `@0xc40`, `INFO@0x196` |
| `G[0x1a6786]` | 1 | 47 | 10..1290 | the sort key; `INFOVO@0xbef` (sort-indices-by-key-sum) |
| `G[0x1a6b6e]` | 60 | 47 | scene + 1, up to 4757 | per description line (10 lines of 6): the scenes that unlock it; `INFOVO@0xfa3`..`0x1036`, `INFO@0x1ab` |
| `G[0x1b55ce]` | 1 | 47 | VI001..VI057.AGF | the picture; INFOVO |
| `GS[0x4878]` | 1 | 47 | the name | INFOVO |
| `GS[0x4c60]` | 10 | 47 | the description lines | INFOVO |

A line shows when its first cell is 0 or when one of its scenes v has its seen flag `G[0xda6bb + v − 1]` set
(`INFOVO@0xfa3`..`0x1036`). INFOVO keeps a read mark per entry in `G[0xdf0f3]` [1000], loaded from and stored to the
shared profile.

### CIINIT (the character book)

Capacity 1000, ids 1..71, 67 entries: base 51, `$1$` 4, `$2$` 12.

| array | cells per id | ids written | values | holds; readers |
|---|---|---|---|---|
| `G[0x1b59b7]` | 1 | 67 | 10..810 | the sort key; `INFOCH@0xba4` |
| `G[0x1b5d9f]` | 5 | 46 (base 42, `$1$` 4) | 1..973 | indexes of the marks `G[0xda2d3]`: for INFO's completion count an entry counts as known when its first cell's mark is set (`INFO@0x332`..`0x3a2`); cells 1..4 not decoded |
| `G[0x1b7127]` | 15 | 22 (base 10, `$2$` 12) | scene + 1, up to 4992 | per description line (5 lines of 3): the scenes that unlock it; INFOCH (`@0xe7b`..`0xf0e`), INFO |
| `G[0x1babbf]` | 1 | 67 | CS….AGF | the standing picture; `INFOCH@0xf3b`..`0xf57` |
| `GS[0x7370]` | 1 | 67 | the name | INFOCH, INFO |
| `GS[0x7758]` | 5 | 67 | the description lines | INFOCH |

Its lines unlock as VIINIT's do (`INFOCH@0xe7b`..`0xf0e`). Its read marks are `G[0xdf4db]` [1000], shared profile.

### BIINIT (the rules and settings book)

Capacity 1000, ids 1..39, base only. Entries such as 【初期設定】 チュートリアル explain game settings and rules.

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x1bafa8]` | 1 | 1 | the tab; `INFO@0x136`, INFOBA |
| `G[0x1bb390]` | 1 | 10..390 | the sort key; `INFOBA@0xba4` |
| `G[0x1bb778]` | 1 | BI000.AGF | the picture; INFOBA |
| `GS[0x8ae0]` | 1 | the name | INFOBA |
| `GS[0x8ec8]` | 10 | the description lines | INFOBA |

INFOBA loads `G[0xded0b + id]` from the shared profile; no script writes it by that base, so what unlocks an entry is
not decoded.

### FAINIT (the objectives)

Capacity 1000, ids 1..175, 125 objectives: base 110, `$1$` 6, `$2$` 4, `$4$` 5.

| array | cells per id | ids written | values | holds; readers |
|---|---|---|---|---|
| `G[0x1a157d]` | 1 | 125 | 10..1070 | the sort key; `INFOFA@0xb3f` |
| `G[0x1a1965]` | 3 | 125 (+1: 10, +2: 3) | played flag + 1 | open conditions: all must be played (`SETFATE@0xbe`..`0xf7`) |
| `G[0x1a251d]` | 3 | none | | block conditions: any played keeps it closed (`SETFATE@0x118`..`0x151`) |
| `G[0x1a30d5]` | 3 | 125 (+0 only) | played flag + 1 | the conditions for bit 2 (`SETFATE@0x25b`..`0x299`) |
| `G[0x1a3c8d]` | 3 | none | | the blocks for bit 2 (`SETFATE@0x2ba`..`0x2f8`) |
| `G[0x1a4845]` | 3 | 15 (+1: 1) | played flag + 1 | the conditions for bit 1 (`SETFATE@0x184`..`0x1c2`) |
| `G[0x1a53fd]` | 3 | none | | the blocks for bit 1 (`SETFATE@0x1e3`..`0x221`) |
| `G[0x1a5fb5]` | 1 | 89 | 1..75 | a floor: DUNGEON sets bit 3 of `G[0xa9966 + floor]` for an open objective (`DUNGEON@0x1627`..`0x166b`) |
| `GS[0x34f0]` | 1 | 125 | the objective | `SETFATE@0x1d` (an id with no name is skipped), INFOFA |
| `GS[0x38d8]` | 4 | 125 | four lines of story | `INFOFA@0xdcd` |

The arrays lie back to back (1000, then 3000 apart). SETFATE (`SETFATE@0x0`..`0x30f`), run after every scene and at
the start of a game (`GAMESTART@0x19cc`), keeps each objective's state in `G[0xe3745 + id]` [1000], below the saved
prefix: while bits 1 and 2 are clear it recomputes bit 0, open, from the open and block conditions; for an open one it
sets bit 1 or bit 2 when that bit's conditions are all played and none of its blocks is. A condition v means played
flag v − 1 (`SETFATE@0xdb`). INFOFA draws a different stamp for bit 1 (`INFOFA@0xfdf`) and bit 2 (`INFOFA@0x101d`);
which one is success is not decoded. `G[0xe1803 + id]` is INFOFA's read mark (`INFOFA@0x1557`), saved.

### OPINIT1 and OPINIT2 (the options panel)

OPINIT1 writes 62 option items, base only, keyed by a page p (1..13 and 31) and an item i (1..8). CONFIG1 keeps an
item as p << 16 | i (`CONFIG1@0x136c`..`0x137a`, `@0x14ea`..`0x14f1`) and orders the current tab's items from
`G[0x1c7eb2 + p] << 16` and `G[0x1bd2d2 + 100p + i]` (`CONFIG1@0x1381`..`0x138f`). The arrays are [40][100] and
[40][200]:

| array | cells | values | holds; readers |
|---|---|---|---|
| `G[0x1bc332]` | [40][100] | 1..6 | the tab; CONFIG1 reads it beside `G[0x1bc330]` + 1, the current tab (`CONFIG1@0x134c`..`0x1353`) |
| `G[0x1bd2d2]` | [40][100] | 1..80 | the order within the page; `CONFIG1@0x138f` |
| `G[0x1be272]` | [40][200], items 1..8 | 1..6 (5 ×37, 1 ×11, 4 ×5, 3 ×3, 2, 6) | the control kind; kinds 4 and 6 step a value (`CONFIG1@0x1086`..`0x1103`); `CONFIG1@0x14f8` … |
| `G[0x1c01b2]` | [40][200] | 1..4, 19 items | not decoded (a gauge style); `CONFIG1@0x2afb`, `CONFIGCV@0xe5f` |
| `G[0x1c20f2]` | [40][200] | never written: 0 | the minimum: a value at or below it does not step down (`CONFIG1@0x103b`..`0x1054`) |
| `G[0x1c4032]` | [40][200] | 100, 255, 1000, 10000 | the maximum (`CONFIG1@0x10b3`..`0x10cc`) |
| `G[0x1c5f72]` | [40][200] | 1, 10, 100 | the step: a value moves by it and rounds to it (`CONFIG1@0x105c`..`0x1079`, `@0x10cd`..`0x10fc`) |
| `GS[0xb5d8]` | [40][100] | the item's name (ウィンドウ表示 …) | `CONFIG1@0x300c`, `CONFIGCV@0xf18` |
| `GS[0xc578]` | [40][200], two lines an item | the help | `CONFIG1@0x3785`, `@0x37a7` (lines 2i and 2i + 1) |

OPINIT2 writes `G[0x1c7eb2]` [40], the order of pages 1..13 (values 10..120), read at `CONFIG1@0x1381`. Which game
global an item sets is CONFIG1's code, not the table's: not decoded.

† `init_layout.py` cannot model these arrays: its id is one number, and the [40][100] and [40][200] arrays share the
item i but not a stride. With the leader `G[0x1bc332]`, rows of 100, it marks `G[0x1bd2d2]` and two pieces of the
control array off the grid and leaves nine control cells outside. The bases above are the ones CONFIG1 indexes, and
they lie back to back: 4000, 4000, then 8000 apart, ending at `G[0x1c7eb2]`.

### GSINIT (the new-game settings)

Capacity 30, ids 1, 11, 21 and 22, base only.

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `GS[0xe4b8]` | 1 | チュートリアル, 仲間, クローンモード, 周回イベント | the setting's name; no script reads it |
| `G[0x1c7edc]` | 1 | 1, 2, 3, 3 | the kind: GAMESTART sorts the settings by it (`GAMESTART@0x921`, 30 entries) and draws kind 1 from `G[0xc95f]`, kind 2 from a bit of `G[0xc93c]`, kind 3 from a bit of `G[0xc93d]` (`GAMESTART@0x16fd`..`0x1763`) |
| `G[0x1c7efa]` | 1 | GSMES.BIN | the help script, run when the selection `G[0x1c7eda]` changes (`GAMESTART@0x18d2`..`0x1920`); GSMES dispatches on `G[0x1c7eda]` |

The settings themselves (`G[0xc95f]`, `G[0xc93c]`, `G[0xc93d]`) lie below the saved prefix. TUTORIAL skips a
tutorial when `G[0xc95f]` is 1 (`TUTORIAL@0x0`..`0x28`).

### TUINIT and TUMES (the tutorials)

TUINIT: capacity 1000, ids 1..50, 48 tutorials, base only.

| array | cells per id | values | holds; readers |
|---|---|---|---|
| `G[0x1bbb60]` | 1 | 70, 470, 770 | the window's x; `TUTORIAL@0x29` |
| `G[0x1bbf48]` | 1 | 110..640 | the window's y; `TUTORIAL@0x35` |

A screen asks for a tutorial by setting `G[0x1d2439]` (ARENACAP@0x1ef 0x18, ARENAFRONT@0x107 0x17, BTLMAIN@0x36b 4 …)
and calling TUTORIAL. TUTORIAL clears the request and leaves when `G[0xc95f]` is 1 or the tutorial's seen mark
`G[0xe335b + id]` is 1 (`TUTORIAL@0x0`..`0x28`); otherwise it lays its text window at (x + 7, y + 0x1a) and its frame
at (x, y) (`TUTORIAL@0x41`..`0xae`), and for each page `G[0x1d243a]` walks the chain TUMES `G[0x903a9a]`, slots 0..31
while `G[0x1d243b]` is 0 (`TUTORIAL@0x535`..`0x578`). At the end it sets the seen mark and stores it to the shared
profile (`TUTORIAL@0x12be`..`0x12d1`).

TUMES dispatches on the tutorial `G[0x1d2439]` (48 ids, 1..0x32 without 6 and 0xb) and the page `G[0x1d243a]`, and
sets bit 0 of `G[0x1d243b]` when it handles a page; bit 1, set 48 times (once a tutorial), looks like the last-page
mark: TUTORIAL tests it where it steps the page (`TUTORIAL@0x4ce`..`0x4e3`, `@0xc29`). Its layers are bare exits.
It writes nothing below the saved prefix.

### What is saved

A save keeps the integer globals below `G[0x1853a5]` and the strings below `GS[0xbc1]`. No table of this part lies
there: SCINIT, CGINIT, SPINIT, MUINIT, SNINIT, EUINIT, the picture lists, VIINIT, CIINIT, BIINIT, FAINIT, OPINIT1,
OPINIT2, GSINIT and TUINIT lie above the prefix, and INIT2 rebuilds them on every boot and load. The chains' outputs
(EVINIT's `G[0x8fa9d2]`.., CSINIT's `G[0x8fabf2]`.., NKINIT's `G[0x185458]`, `G[0x185459]`) also lie above it and are
rebuilt on demand.

What a save keeps of this part is the state the tables are read against:

- the mode `G[0x0]`, the next mode `G[0x1]`, the scene `G[0x4325]`, the context `G[0x4326]`, the current script
  `G[0x177c]`, the over-screen switch `G[0x53fe]`, and the unused queue (`G[0x5405]` [10000], `G[0x7b15]`,
  `G[0x7b16]`);
- the played and event flags `G[0x17bf]` [10000], which SCJUMP, SETFATE and READY, CLOSE and START write and test;
- the scene's pictures: the event `G[0xd7bac]`, variant `G[0xd7bad]`, difference `G[0xd7bae]` and the slots' base
  pictures `G[0xda2bf]` [20], from which INIT2 redraws the scene after a load;
- the seen flags and marks `G[0xda6bb]`, `G[0xda2d3]`, `G[0xd7baf]`, the books' read marks `G[0xdf0f3]`,
  `G[0xdf4db]`, `G[0xded0b]`, and the tutorials' `G[0xe335b]`, which also live in the shared profile;
- the objectives' states `G[0xe3745]` [1000] and INFOFA's marks `G[0xe1803]`;
- the new-game settings `G[0xc95f]`, `G[0xc93c]`, `G[0xc93d]`;
- the marker grid `G[0x16cd04]` [1000][100], which every context-4 walk refills.

## People: units, speakers, voices, classes and parties

Nine boot tables and four chain tables, read for 封緘のグラセスタ (fuukan, AGE 4.72) from its listings and the static boot
image (base, then `$1$` .. `$4$`, later writes winning). INIT2 runs CNINIT `INIT2@0xd1`, EBINIT `@0xd4`, CCINIT `@0xe3`,
CLINIT `@0xe6`, FOINIT `@0xec`, CVINIT `@0xef`, CMINIT `@0x137`, GAINIT `@0x13a` and RTINIT `@0x13d`; each append's
AUTORUN runs its own `$n$` layer of each. ESINIT, PAINIT, LOINIT and FSINIT are slot 0 of the hook chains SETPARTY,
SETPACK, SETLOGIC and SETGUEST walk ("Hook chains" in "Boot"): code run on demand, with no cell in the boot image.
SETPARTY, SETLOGIC and SETGUEST test the stop flag `chain_handled` `G[0x903899]` at each slot and stop once a branch
has set it (`SETPARTY@0x59`..`0x6e`, `SETLOGIC@0x22`..`0x37`, `SETGUEST@0x47`..`0x5c`); SETPACK has no test and calls
every nonzero slot (`SETPACK@0x54`..`0x7d`), and no PAINIT layer sets the flag.

The part serves six mechanisms:

- **A speaker on the ADV page.** A scene sets the speaker `G[0x4320]` and the name form `G[0x4323]`; the page's routine
  (SC0010@0x1482..0x15ab and the same in every scene) reads the speaker's sex and voice character from two arrays EBINIT
  writes on CNINIT's grid, picks a voice setting from CVINIT's map by voice character (else by sex), and mutes or arms
  the voice from the player's settings. The name plate comes from CNINIT's full names and name forms (SC0010@0x2710a).
- **A unit in battle.** A unit id is an EBINIT record. SETEN copies an enemy's record into a battle slot `G[0x6b6408]`
  (names, footprint, race, equipment, cards, skills, the level from the leader's level, the stats from base and growth);
  SETCH and SETCHPARAM do it for a party member from the saved character state instead. BTLMAIN plays a boss's battle
  music, rolls an enemy's held item from its drop lists and adds its experience to the battle's pool.
- **The characters.** A character is a unit id below 100: UNITECH puts `current_unit_id` `G[0x6d1176]` equal to the
  character `G[0x6d1090]` (UNITECH@0x2f), and every per-character array of the saved state is indexed by it. The
  joinable characters are the 34 units with a person id (EBINIT `G[0x6d1d2f]`). INITGAME makes character 1 join; EMPLOY
  hires one of nine for a price and a number of stays; LAYOFFCH, LEAVECH, SETRETIRE and STAY take them out again.
- **Ranks and clothes.** CCINIT gives character 1 five rank titles, each gated on holding a rank certificate item;
  CALCCC raises the rank. CLINIT gives 23 characters alternative clothes that replace their battle pictures, cards and
  voices; SETCLOTH picks the clothes a character wears.
- **Formations, guests and the enemy side.** FOINIT's 17 formations are 5 × 5 grids with stat boosts; SETSALLY and
  FELLOWFORM place characters on them (saved), and FSINIT adds a battle's guests. ESINIT's formations place a battle's
  enemy waves, and PAINIT's packs put field and weather cards into the battle's turn order.
- **How a unit acts.** RTN chooses a battle unit's action: a party member walks its character's 14 logic rows (LOINIT's
  first rows, which the player edits and the save keeps; each names a GAINIT targeting logic and a card), an enemy the
  RTINIT routine EBINIT names; both end in one of 31 target providers, RTN001 to RTN083, through a list INIT2 writes.
  CMINIT lists the cards two cards combine into.

| table | records | ids | capacity | leader | base | `$1$` | `$2$` | `$3$` | `$4$` |
|---|---|---|---|---|---|---|---|---|---|
| CNINIT (speakers) | 108 | 1..973 | 1000 | `GS[0xe4d6]` | 88 | 4 | 10 | 1 | 5 |
| EBINIT (units) | 390 | 1..985 | 1000 | `G[0x1c8ad1]` | 284 | 15 | 74 | 2 | 15 |
| CVINIT (voice settings) | 46 | 0..45 | 1000 | `G[0x1c92a1]` | 31 | 4 | 10 | none | 1 |
| CCINIT (rank titles) | 5 | character 1, ranks 1..5 | 100 × 10 | `G[0x7e1108]` | 5 | none | none | none | none |
| CLINIT (clothes) | 33 | 23 characters, clothes 1..3 | 100 × 10 | `G[0x7e5f29]` | 1 | none | 28 | 1 | 3 |
| FOINIT (formations) | 17 | 1..17 | 20 | `G[0x8dbfea]` | 11 | 4 | 2 | none | none |
| GAINIT (targeting logics) | 93 | 1..244 | 1000 | `GS[0x115ad]` | 75 | 4 | 9 | 1 | 4 |
| RTINIT (unit routines) | 541 steps of 92 routines | 100 × routine + step | 100000 | `G[0x31a574]` | 52 (284 steps) | 2 (8) | 27 (211) | 1 (4) | 10 (34) |
| CMINIT (card combinations) | 59 | 1..59 | 1000 | `G[0x300377]` | 47 | 1 | 10 | none | 1 |
| ESINIT (enemy formations, on demand) | 398 | 101..1724 | one at a time, 16 slots | | 317 | 11 | 54 | 1 | 15 |
| PAINIT (battle packs, on demand) | 55 | 1..58, 999 | one at a time, 100 entries | | 43 | 1 | 10 | none | 1 |
| LOINIT (first logic rows, on demand) | 34 characters | 1..59 | 100 × 14 rows | | 15 | 4 | 9 | 1 | 5 |
| FSINIT (guest sorties, on demand) | 5 | 1..5 | one at a time, 8 guests | | 5 | none | none | none | none |

No layer of these tables writes a cell an earlier layer wrote, and no chain layer repeats an id an earlier one defines:
every layer only adds records (RTINIT's base writes routine 4 twice, the second copy winning: "RTINIT (unit routines)"
below). `$1$CLINIT`, `$3$CVINIT`, `$3$CMINIT`, `$3$FOINIT`, `$4$FOINIT`, `$3$PAINIT`, CCINIT's four layers and FSINIT's
four are a bare `exit`. Every boot array of the part lies above the saved prefix (integers below `0x1853a5`, strings
below `0xbc1`), so none of it is saved; INIT2 rebuilds them at every boot and every load. Of the chain tables only
LOINIT writes below the prefix: its logic rows are saved. The characters' state the game copies out of the tables lies
below the prefix and is saved ("The characters' state" and "What is saved" below).

### Where the arrays lie

EBINIT's arrays lie on a grid of 1,000 ids, every base 895 mod 1000, from `unit_append_stamps` `G[0x6d1177]` to
`unit_voices` `G[0x7d9407]` `[1000][31]`; `current_unit_id` `G[0x6d1176]` is the cell just below the grid. Unwritten
gaps in it: `G[0x6d24ff]`, `G[0x6d4057]`, `G[0x7d1aef]` `[1000][10]`, `G[0x7d41ff]` `[1000][5]` and `G[0x7d5587]` (the
last three read by BTLMAIN and CHECKSALLY: "EBINIT (units)" below), and `G[0x7d6527]`. No other script writes
`G[0x7d1aef]` to `G[0x7d596f]`, so the three read gaps are always 0. EBINIT's strings run `GS[0x4273b]`, `GS[0x42b23]`,
`GS[0x42f0b]` `[1000][6]` and `GS[0x4467b]`, 1,000 apart.

CNINIT, EBINIT and CVINIT interleave on a second grid, 545 mod 1000: `speaker_history_pictures` `G[0x1c7f19]`
`[1000][2]` (CNINIT), then `unit_sexes` `G[0x1c86e9]` and `unit_voice_characters` `G[0x1c8ad1]` (EBINIT, †: off EBINIT's
own grid), `voice_setting_by_character` `G[0x1c8eb9]` and `voice_setting_colors` `G[0x1c92a1]` (CVINIT). The ADV page's
three cells `G[0x1c9689]` .. `G[0x1c968b]` follow, and they shift the rest of CVINIT's arrays by three (548 mod 1000):
`G[0x1c968c]`, `G[0x1c9a74]`, `G[0x1c9e5c]` and `G[0x1ca244]` `[1000][2]`. Their strings run `GS[0xe4d6]`, `GS[0xe8be]`
`[1000][6]` (CNINIT), `GS[0x1002e]` `[1000][3]` and `GS[0x10be6]` (CVINIT).

CCINIT and CLINIT are blocks of `[100 characters][10]`, 1,000 cells an array: CCINIT's `G[0x7e0d20]` .. `G[0x7e3818]`
and `GS[0x44a63]`, then CLINIT's `G[0x7e5f29]` .. `G[0x811e49]` `[100][310]`, 10,000 apart, with `G[0x7e5f28]`
(SETCLOTH's result) just below.

### CNINIT (speakers)

Speakers are 1-based: speaker 1 writes `GS[0xe4d7]`. The full name leads, since every record writes it. 71 records write
their history picture first (`G[0x1c7f1b]` for speaker 1, `CNINIT@0x0`), which gives init_layout's 3 writes before a
layer's first record (base, `$1$` and `$2$`): each picture belongs to the record after it, checked by its id
(`$1$CNINIT@0x0` writes `G[0x1c7f37]`, speaker 15, then `GS[0xe4e5]`, speaker 15). The leader declares the picture array
(`arrays=`), which lies on the same grid but is not the leader.

- base 88: speakers 1..14, 20, 30..37, 40, 41, 44..52, 54..58, 60, 62..86, 93..100, 121..125, 370, 501, 635, 640, 646,
  751, 960, 961, 970 and 973;
- `$1$` 15..18; `$2$` 19, 22..29 and 966; `$3$` 38 (names only); `$4$` 39, 42, 43, 53 and 59 (names only).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1c7f19]` | 2 | 71 (col 0), 7 (col 1) | 70 distinct pictures | `speaker_history_pictures`: the face shown in the text history; HISTORY@0x156d takes column 1 when the name form is 4 or more |
| `GS[0xe4d6]` | 1 | 108 | full names | `speaker_names`: 203 scenes read it (SC0010@0x2710a puts it on the plate) |
| `GS[0xe8be]` | 6 | 108 (col 0), 47, 4, 2, 8 (cols 1..4) | short names, epithets | `speaker_name_forms`: the plate's text by the scene's name form `G[0x4323]` 0..5 |

The plate (SC0010@0x2710a): the full name when `speaker_full_name_option` `G[0xc96e]` bit 0 is set and the form is 0,
else name form `G[0x4323]`, else `？？？？`; it goes into `GS[0xbc1]`, its half length into `G[0x4322]`. When the form is 0
and `G[0x1caa39]`, `G[0x903c7b]`, `G[0x903c7c]` and `G[0x903c7d]` are 0, the scene sets `G[0xda2d3 + speaker]` and
stores it in the shared profile (SC0010@0x26538..0x265a6): the speakers the player has met, which the voice options read
(CVINIT below): `speaker_met_marks`. The character book opens a profile by them too (`profile_unlock_marks`, "CIINIT
(the character book)").

A speaker id is an EBINIT unit id: the page reads the speaker's sex `unit_sexes[G[0x4320]]` and voice character
`unit_voice_characters[G[0x4320]]` (SC0010@0x149d, @0x14a9). EBINIT writes those two for 390 ids, CNINIT names 108.

### EBINIT (units)

Units are 1-based, by `current_unit_id` `G[0x6d1176]`: unit 1 writes `G[0x1c8ad2]`. Every record writes the voice
character first, which leads; it and the sex lie on CNINIT's grid (†, "Where the arrays lie"), and the rest on EBINIT's.
The leader declares the skill levels `[1000][1000]` and the voices `[1000][31]`, which the inference splits otherwise.
With them, init_layout finds 41 arrays, 0 cells outside them and 0 writes before a layer's first record.

- base 284: 1..14, 20, 21, 30..37, 40, 41, 44..52, 54..58, 60, 62..86, 93..100, 103, 105..108, 121..125 and 186 ids from
  151 to 985;
- `$1$` 15: 15..18, 381..384, 626..632;
- `$2$` 74: 19, 22..29, 231..245, 311..314, 386, 421..423, 531..534, 624, 625, 681..688, 721, 722, 771, 916..927, 955,
  956, 958, 959, 964..969, 971, 972 and 974;
- `$3$` 2: 38 and 896; `$4$` 15: 39, 42, 43, 53, 59, 689..691, 731..733, 831, 832, 897 and 898.

Of the 390 records, 360 are units with stats; the other 30 (2, 31, 32, 37, 40, 51, 57, 58, 63, 65, 66, 69, 73..80, 85,
86, 93..95 and 121..125) write only the sex, the voice character and the sort key: speakers with a voice and no unit.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1c86e9]` † | 1 | 390 | 1..3 (1×121, 2×150, 3×119) | `unit_sexes`; 270 scripts, every scene's speaker routine (SC0010@0x149d) |
| `G[0x1c8ad1]` | 1 | 390 | 1..985, 318 distinct | `unit_voice_characters`, the leader: the key of `voice_setting_by_character` (SC0010@0x14a9..0x14cc) |
| `G[0x6d1177]` | 1 | 106 | 1..4 | `unit_append_stamps`: the append a record comes from (`$n$` writes n); READBOARD@0x6b, `$2$SETSSBOOST@0x92` |
| `G[0x6d155f]` | 1 | 390 | 10..8160 | `unit_sort_keys`: SETCHLIST@0xb9 |
| `G[0x6d1947]` | 1 | 360 | 1 | `unit_bestiary_listed`: INFO@0x3c9, INFOEN@0xe1d |
| `G[0x6d1d2f]` | 1 | 34 | 1..54 | `unit_person_ids`: SETSALLY@0x7f..0xb9, BTLMAIN@0x8cf, SELLOGIC@0xa0f, RTN010, RTN074 |
| `G[0x6d2117]` | 1 | 360 | 1 | Not decoded: no script reads it |
| `G[0x6d28e7]` | 1 | 360 | 1, 2, 3, 5 | `unit_footprint_columns`: SETEN@0x45 into the slot's `G[0x6d0601]` |
| `G[0x6d2ccf]` | 1 | 360 | 1, 2, 3, 5 | `unit_footprint_rows`: SETEN@0x58 into the slot's `G[0x6d0633]` |
| `G[0x6d30b7]` | 1 | 360 | 1..8 | `unit_armor_types` (low): SETEN, CALCREVISE@0x840, INFOEN@0x15ed |
| `G[0x6d349f]` | 1 | 190 | 27..30, 59 | `unit_battle_bgm`: BGM027..030 and BGM059; BTLMAIN@0x168..0x1aa |
| `G[0x6d3887]` | 1 | 360 | 1..16, 14 distinct | `unit_races`: AFINIT's races; SETEN@0x6b into `G[0x6d06c9]`, DRAWSTATUS@0x1e9, INFOEN@0x162f |
| `G[0x6d3c6f]` | 1 | 360 | 1..100, 99 distinct | `unit_routines`: read by RTN only (RTINIT below) |
| `G[0x6d443f]` | 1 | 34 | 1..3 | `unit_position_classes`: FELLOWFORM@0x1891, SETSALLY@0xc, SETCHLIST@0xf8, CHECKMISSION@0x2eb |
| `G[0x6d4827]` | 3 | 34 | items 1051..1751, 2001..2111, 3504 | `unit_initial_equipment`: SETEN@0x94, UNITECH@0xa3 |
| `G[0x6d53df]` | 1 | 326 | cards 1..155 | `unit_basic_cards`: SETEN@0x417, INFOEN@0x114c |
| `G[0x6d57c7]` | 3 | 349 | cards 101..696 | `unit_cards`: SETEN, UNITECH@0x179, EMPLOY@0x8fa, INFOEN@0x117c |
| `G[0x6d637f]` | 1000 | 351 | 1..9 (1,669 cells, skills 2..557) | `unit_skill_levels`: SETEN, CALCREVISE, INFOEN@0x1cd8 |
| `G[0x7ca5bf]` | 1 | 360 | 1..120 | `unit_start_levels`: SETEN, UNITECH@0x7a, CALCCC@0x93 |
| `G[0x7ca9a7]` | 1 | 360 | 50, 99, 120 | `unit_level_caps`: SETEN, ADDEXP@0x1 |
| `G[0x7cad8f]` | 1 | 263 | 1 | `unit_auto_level_divisors`: SETEN@0x17a |
| `G[0x7cb177]` | 1 | 360 | 2..30 | Not decoded: SETEN@0x366 into the slot's `G[0x6b6567]`, CALCREVISE into `G[0xbd322]`, INFOEN@0x1997 |
| `G[0x7cb55f]` | 7 | 360 | 5..6200 | `unit_base_stats`: the seven stats (below) |
| `G[0x7cd0b7]` | 7 | 296 | 60..2400 | `unit_stat_growth`: per level, in hundredths |
| `G[0x7cec0f]` | 1 | 34 | 6..30 | Not decoded: CALCREVISE@0x367 adds `G[0x11e3f5]` into `G[0xbd642]`; INFOEN@0x18ea |
| `G[0x7ceff7]` | 1 | 326 | 4..202550 | `unit_exp_rewards`: BTLMAIN@0x33eb |
| `G[0x7cf3df]` | 5 | 236 | items 101..3603 | `unit_drop_items`: BTLMAIN@0x34e5, @0xe79, UNITECH@0x112 |
| `G[0x7d0767]` | 5 | 236 | 1..300 | `unit_drop_chances`: percent; BTLMAIN@0x35b4, UNITECH@0x134 |
| `G[0x7d1aef]` | 10 |  |  | unwritten; BTLMAIN@0x352a reads two story flags a drop slot needs |
| `G[0x7d41ff]` | 5 |  |  | unwritten; BTLMAIN@0x3575 reads a story flag that refuses a drop slot |
| `G[0x7d5587]` | 1 |  |  | unwritten; CHECKSALLY@0x169 |
| `G[0x7d596f]` | 1 | 4 (units 5, 7, 10, 12) | story flags 1105..7050 (+1) | `unit_retire_flags`: SETRETIRE@0x27 |
| `G[0x7d5d57]` | 1 | 9 | 2..5 | `unit_hire_stays`: STAY@0x2ad..0x2fa, DRAWSTATUS@0x9da |
| `G[0x7d613f]` | 1 | 9 | 200..1080 | `unit_hire_prices`: EMPLOY@0x790 |
| `G[0x7d690f]` | 1 | 34 | CA###F.AGF | `unit_status_pictures`: DRAWSTATUS@0x31 |
| `G[0x7d6cf7]` | 4 | 34 | CA###A..D | `unit_portraits`: DRAWFELLOW@0xcf, DRAWSTATUS@0xc7, RESULT@0xf14, SELCH@0xc84 and 6 more |
| `G[0x7d7c97]` | 3 | 360 | CDC###A.. | `unit_card_pictures`: SETEN@0x495 into `G[0x6d09b7]`, INFOEN@0x1d5b |
| `G[0x7d884f]` | 2 | 360 (col 0) | CPB###A | `unit_battle_pictures`: SETEN@0x500 into `G[0x6d0953]`; FELLOWFORM, SHOWPOP, STAY, INFOEN |
| `G[0x7d901f]` | 1 | 360 | WTC### | `unit_cut_in_pictures` (low): SETEN@0x46c into `G[0x6d0a4d]` |
| `G[0x7d9407]` | 31 | 215 | voices | `unit_voices`: SETEN@0x53b into `G[0x6d0a7f]`; EMPLOY@0xa7, RESULT@0x17a, SHOWGROW@0x131 |
| `GS[0x4273b]` | 1 | 360 | names | `unit_names`: SETEN@0x1f into the slot's `GS[0x426d7]` |
| `GS[0x42b23]` | 1 | 349 | titles | `unit_titles`: SETEN@0x32 into `GS[0x42709]` |
| `GS[0x42f0b]` | 6 | 9 | the hire screen's lines | `unit_hire_descriptions`: EMPLOY@0xb36 |
| `GS[0x4467b]` | 1 | 9 | a parting line | `unit_hire_farewells`: STAY@0xc6d, @0xd12 |

What the fields are, by their readers:

- **The ids.** The 34 units with a person id are the joinable characters: 1, 3..29, 38, 39, 42, 43, 53 and 59. Their
  person id is the unit itself except units 20 and 59 (person 2) and unit 21 (person 54): two units of one person.
  SETSALLY@0x7f..0xb9 refuses to put a unit in a formation that holds another unit of its person; BTLMAIN@0x8cf,
  SELLOGIC @0xa0f, RTN010 and RTN074 compare it with `G[0x301ecf]`. The other ids are enemies, story variants and the 30
  voices.
- **The append stamp.** Every record of `$n$EBINIT` writes n third (`unit_append_stamps`); READBOARD@0x6b reads it for
  units 1..99 of an append. The base writes none.
- **The footprint.** Both arrays hold the same value for every unit (1, 2, 3 or 5). SETEN@0x3e..0x5f copies them into
  the battle slot's `G[0x6d0601]` and `G[0x6d0633]`; BTLMAIN@0x2b99..0x2c06 marks the slot's cells in a `[rows][5]`
  grid, rows from `G[0x6d0791]` over `G[0x6d0633]` and columns from `G[0x6d075f]` over `G[0x6d0601]`. Which axis the
  game calls width is not decided; the names follow the grid's index.
- **The type.** `G[0x6d30b7]` 1..8 (8 in 104 units) goes into the slot's `G[0x6d0697]` unless the armor's ITINIT
  `G[0x86d33d]` sets one; CALCREVISE@0x840 copies it into the character's `G[0xd5e72]`, and INFOEN@0x15ed, @0x1da8 draw
  it as an icon. CALCDAMAGE@0x24f and RTN011@0x6b read the slot's. Read as an armor or body type; not confirmed.
- **The battle music.** BTLMAIN@0x168..0x1aa puts the highest `unit_battle_bgm` of the enemy groups into
  `G[0x6b17bd + group]` when `G[0xbd2bc]` is 0 and plays it (`play-bgm` BTLMAIN@0x2f6); a set value also marks a boss,
  which skips the continue offer (BTLMAIN@0x265e). SETTARGET@0x21f, CHECKSS2@0x5a, RTN018@0x66 and ARENAMATCH@0x1a3b
  read it too.
- **Position class.** `unit_position_classes` 1, 2 or 3 is ANDed with FOINIT's formation cells (FELLOWFORM@0x1891,
  SETSALLY@0x1d2..0x238: a cell takes a unit whose class bits it allows); SETCHLIST sorts by it (mode 3), DRAWFELLOW,
  SELCH, SELCH2 and FELLOWFORM@0x2c62 colour by it, and CHECKMISSION@0x2eb..0x349 asks classes 1, 3 and 2 for mission
  kinds 0xb, 0xc and 0xd.
- **Equipment and cards.** `unit_initial_equipment` is weapon, armor and accessory: SETEN@0x94 puts them in the slot's
  `G[0x6b69e5]`, and a joining character gets them in `G[0x136db5]` and in the bag (UNITECH@0xa3..0xef, ADDBRING with
  kind 4). `unit_basic_cards` is a CDINIT card (its name `GS[0x505e3 + card]`), slot column 0 of `G[0x6b6a7b]`
  (SETEN@0x417); `unit_cards` are columns 1..3 and a joiner's `G[0x136f45]` (UNITECH@0x179).
- **Skills.** `unit_skill_levels[unit][skill]` is 1..9 for skills 2..557; SETEN copies all 1,000 into the slot's
  `G[0x6b6ba7]`, and INFOEN@0x1cd8 draws the skill's level text `GS[0x49c6b + 9·skill + level − 1]` (SKINIT's).
- **Level.** SETEN@0x17a gives an enemy the leader's level `G[0x11dee1 + party_leader]` (`G[0xe5438]`): level +=
  (leader's level − level) / `unit_auto_level_divisors`, plus a random spread from the floor's table
  (`G[0x2963fb]`/`G[0x2967e3]` by `G[0xd151]`, or `G[0x28cc2b]`/`G[0x28ccf3]` by `G[0xa9963]`), then clamps it between
  `unit_start_levels` and `unit_level_caps`. A unit with no divisor keeps its start level. ADDEXP@0x1..0x25 caps a
  character's level at the lower of `unit_level_caps` (50 for every joinable) and `G[0x8f9a5e]`.
- **Stats.** A stat is base + (level − start level) × growth / 100 (SETEN@0x269..0x2e4, CALCREVISE@0x2a7..0x33c), plus
  the equipment's ITINIT stats `G[0x876f7d + 7·item + c]`. The seven columns, named from FOINIT's formation descriptions
  against the columns their bonuses add to (`$1$FOINIT@0xf`, @0x14 and @0x5a..0x109; SETBOOST@0x314..0x335 adds them to
  the slot's `G[0x6b6887]` by the same column): 0 ＨＰ, 1 物理攻撃, 2 物理防御, 3 魔法攻撃, 4 魔法防御, 5 命中, 6 回避. Column 0
  is also what BIINIT's 総合耐久値 sums (`BIINIT@0x4f6`; UNITECH@0x1ff adds it to `G[0xe504d]`).
- **Experience and drops.** BTLMAIN@0x33ca..0x33f9 adds a defeated enemy's `unit_exp_rewards` to the battle's pool
  `G[0x6b16e3]`, which RESULT@0xba1..0xc69 shares out through ADDEXP. When an enemy is placed and its ESINIT slot gives
  it no fixed drop (`party_slot_drop_items`, never written; BTLMAIN@0xe29..0xe95), BTLMAIN walks its drop slots 4 down
  to 0 (BTLMAIN@0x34e0..0x3634): a slot with an item passes if its two story flags in `G[0x7d1aef]` are set, its flag in
  `G[0x7d41ff]` is not, a roll `random(100)` is below `unit_drop_chances` and the item's floor and unit limits
  (`G[0x8eaff2]`, `G[0x8ed31a]`) allow it; the first that passes is the enemy's held item `G[0x6d07f5 + slot]`, which
  the loot list `G[0x6b16e4]` takes at its defeat (BTLMAIN@0x33fe). The two flag arrays are never written, so only the
  roll and the limits count. A joining character gets each drop item with count chance / 100 (UNITECH@0x104..0x150).
- **Hiring.** The nine hireable units 5, 6, 8..12, 43 and 53 have a price and a number of stays. EMPLOY@0x790 reads the
  price, refuses it above the money `G[0xe5049]` (EMPLOY@0x596), takes it (EMPLOY@0x6c4..0x6d9) and calls UNITECH with
  argument 1 (EMPLOY@0x724..0x72e). STAY@0x298..0x2fa counts the stays in `G[0x168e7d + ch]` and lays the unit off
  (LAYOFFCH) when the count reaches `unit_hire_stays`. EMPLOY@0xb36 draws the six description lines and STAY@0xc6d,
  @0xd12 the parting line.
- **Retirement.** SETRETIRE@0x0..0x85 clears `G[0x6d1112]` `[100]`, then for each unit with a `unit_retire_flags` value
  whose story flag `G[0x17bf + value − 1]` is 1 sets bit 0, and bit 1 too unless `G[0xc93d]` bit 0 is set. DRAWSTATUS,
  STAY, RESULT@0xad3, DRAWFELLOW, SELCH and SELCH2 read it.
- **Pictures and voices.** The status picture and the four portraits are the joinables' (DRAWSTATUS, DRAWFELLOW, RESULT,
  SELACT, SELCH, SELCH2). The card picture `[3]`, battle picture and cut-in picture go into the slot by SETEN, and SETCH
  replaces them from CLINIT for a character in clothes. `unit_voices` `[31]`: columns 0..12 and 14..16 for 215 units,
  13 and 17..26 for 55, 27 and 28 for the nine hireables (EMPLOY@0xa7 column 27, @0x5f6 column 28), 30 for 61 (BTLMAIN
  reads the slot's column 30 at @0x2002); SHOWGROW@0x131 plays column 23. The other columns' situations are not decoded.

**SETEN** (the enemy into a battle slot, unit `G[0x6d1176]`, slot `G[0x6b6408]`): sets the slot's unit `G[0x6b64d1]`,
side `G[0x6b643b]` = 2, level `G[0x6b646d]`, `G[0x6b649f]` = 0 and stats `G[0x6b65cb]` `[50][7]`, clears `G[0x6b6887]`
and `G[0x6b6729]` `[50][7]`, `G[0x6c2ef7]` `[50][1000]`, `G[0x6cf247]` `[50][100]` and `G[0x6d05cf]`, then copies the
fields the table above names. Its cells are battle state above the prefix.

### CVINIT (voice settings)

Voice settings are 0-based: setting 0 is the narration (ナレーション), 1, 2 and 3 the generic male, female and sexless voices,
4..45 the voiced characters. The colour leads, since every record writes it.

- base 31: settings 0..26 and 31..34; `$1$` 27..30; `$2$` 35..44; `$3$` none; `$4$` 45.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x1c8eb9]` † | 1 | 42 voice characters | settings 4..45 | `voice_setting_by_character`: keyed by the voice character, not the setting (setting 4 writes `G[0x1c8eba]`, voice character 1, `CVINIT@0xb9`); SC0010@0x14b0 |
| `G[0x1c92a1]` | 1 | 46 | colours | `voice_setting_colors`, the leader: INIT2@0x2eb..0x32f, INITCONFIG4@0x3d, CONFIGCV@0x61d |
| `G[0x1c968c]` | 1 | 42 | speakers 1..966 | `voice_setting_speakers`: CONFIG2@0x1119, CONFIGCV@0x868 |
| `G[0x1c9a74]` | 1 | 46 | 10..1000 | `voice_setting_sort_keys` (low): no script indexes it |
| `G[0x1c9e5c]` | 1 | 45 | voice files | `voice_setting_samples`: the sample the options play; CONFIG2@0x1064, CONFIGCV@0xfd |
| `G[0x1ca244]` | 2 | 46 | pictures | `voice_setting_pictures`: CONFIG2@0x10f4, CONFIGCV@0xae3 |
| `GS[0x1002e]` | 3 | 46, 42, 46 | names, epithets, `？？？？` | `voice_setting_labels`: CONFIG2@0x16af, CONFIGCV@0xc8e |
| `GS[0x10be6]` | 1 | 3 (settings 1..3) | descriptions | `voice_setting_descriptions`: CONFIG2@0x1bda |

The map by voice character is the only array init_layout marks off the grid (†): it reports the map's records by the
setting that writes them, at base `G[0x1c8eb6]`, and the leader declares the base the scripts index. The grid it finds
is 548 mod 1000, the arrays after the ADV page's three cells; the colour leader, which the tool does not test, and the
map lie on 545 with CNINIT's and EBINIT's arrays ("Where the arrays lie"). Every base but the sort keys' is one the
scripts index. The speaker routine (SC0010@0x1482..0x15ab) takes
`voice_setting_by_character[unit_voice_characters[speaker]]` when it is set, else setting 1, 2 or 3 by the speaker's
sex, into `G[0x1c968a]`; the sex goes into `G[0x1c968b]`; the voice is muted (`G[0x1c9689]` = 1) when the player's
`voice_mute_switches` `G[0x3f37 + setting]` is 1, or for a male speaker when `G[0x53ff]` is 1 and `male_voice_off`
`G[0xc960]` bit 0 is set; it plays at `voice_volumes` `G[0xc974 + setting]`. The options list a setting once its
speaker's mark `G[0xda2d3 + speaker]` is set (CONFIG2@0x1119..0x1135, CONFIGCV@0x868..0x884). INIT2@0x2eb..0x32f copies
a setting's colour into the player's `voice_name_colors` `G[0xcd5c + setting]` where that is still negative, and stores
it in the shared profile.

### CCINIT (rank titles) and CALCCC

CCINIT writes 5 records, `CCINIT@0x0..0x2d`: character 1's ranks 1..5, a required item in `G[0x7e1108 + 10·ch + rank]`
(items 1..5, the 階級証 rank certificates, ITINIT@0x0) and a title in `GS[0x44a63 + 10·ch + rank]` (下隷士 … 迎撃王). The
leader is the item, written first; init_layout finds 2 arrays and 0 cells outside them. Its layers write nothing.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x7e0d20]` | 1 | none | | `rank_required_levels`: CALCCC@0x64..0xb8; never written, so no rank needs a level |
| `G[0x7e1108]` | 1 | character 1, ranks 1..5 | items 1..5 | `rank_required_items`: CALCCC@0xb9..0xf0 |
| `G[0x7e14f0]`, `G[0x7e18d8]` `[100][70]`, `G[0x7e3430]`, `G[0x7e3818]` `[100][50]` | | none | | rank bonuses CALCREVISE reads (below); never written |
| `GS[0x44a63]` | 1 | character 1, ranks 1..5 | titles | `rank_titles`: CALCCC@0x22, SETCH@0x51, DRAWSTATUS@0x16e |

CALCCC (character `G[0x6d1090]`) walks ranks 1..9: a rank with a title whose bit 0 in `G[0x11e00d + 10·ch + rank]` is
clear passes when the level (or the start level, at level 0) is at least its required level and its item's held count
`G[0x11bf3d + item]` is nonzero (ADDITEM@0x14..0x69 keeps that count). A passing rank goes into `G[0x7e0d1f]`, sets its
bit, and raises the character's rank `G[0x11dfa9 + ch]` to it (CALCCC@0xf1..0x122). SETCH@0x3c..0x63 shows the rank's
title in place of the unit's title. CALCREVISE adds, for every rank whose bit is set, `G[0x7e18d8]` to the stats,
`G[0x7e14f0]` to `G[0xbd322]`, `G[0x7e3430]` to `G[0xbd642]` and `G[0x7e3818]` to the skills; no table writes them, so
the ranks give titles only. The survey's "read by 0" for this table came from the bases: the readers index `G[0x7e1108]`
and `GS[0x44a63]`, not the first cell written.

### CLINIT (clothes) and SETCLOTH

CLINIT's ids are 10 · character + clothes, clothes 1..3 (0 is the unit's own look). The sort key leads, since every
record writes it. 33 records: base 1 (character 8), `$2$` 28, `$3$` 1 (character 38), `$4$` 3 (characters 39, 42 and
59); 23 characters: 2..13, 20, 38, 39, 42, 48, 51, 59, 73..75 and 78. The leader declares the two arrays the inference
misses (`G[0x80a919]`, one record, and `G[0x811e49]`, which it splits); with them, init_layout finds 11 arrays, 0 cells
outside them and 0 writes before a layer's first record.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x7e5f29]` | 1 | 33 | 5..100 | `clothes_sort_keys`, the leader: SETCLOTH@0x5..0x60 |
| `G[0x7e8639]` | 1 | 23 | 1 | `clothes_scene_flags` (low): NKINIT@0x58c7, `$1$NKINIT@0x641` read it for the worn clothes into `G[0x185458]` |
| `G[0x7ead49]` | 1 | 23 | skill 290 | `clothes_required_skills`: a party skill (SETCLOTH@0x81) |
| `G[0x7ed459]` | 1 | 23 | 1..9 | `clothes_required_skill_levels`: the level `party_skill_levels` `G[0xe504f + skill]` must reach (SETCLOTH@0xa3..0xbc) |
| `G[0x7efb69]` | 1 | | | `clothes_required_ranks`: must equal the rank `G[0x11dfa9]` (SETCLOTH@0xc4..0xf6); unwritten |
| `G[0x7f2279]` | 1 | 10 | story flags 4473..7109 (+1) | `clothes_required_flags`: `G[0x17bf + value − 1]` must be 1 (SETCLOTH@0xf7..0x130) |
| `G[0x7f4989]` | 1 | | | `clothes_excluding_flags`: must not be 1 (SETCLOTH@0x131..0x16a); unwritten |
| `G[0x7f7099]` | 1 | 26 | pictures | `clothes_status_pictures`: DRAWSTATUS@0xc |
| `G[0x7f97a9]` | 4 | 26 | pictures | `clothes_portraits`: DRAWFELLOW@0xa3, DRAWGROW@0x6e, DRAWSTATUS@0x94, RESULT@0xee1 and 3 more |
| `G[0x8033e9]` | 3 | 26 | CDC pictures | `clothes_card_pictures`: SETCH@0x19a |
| `G[0x80a919]` | 2 | 1 | a CPB picture | `clothes_battle_pictures`: SETCH@0x251, FELLOWFORM@0x2cf8, SHOWPOP@0x21c, STAY@0x4cd |
| `G[0x80f739]` | 1 | 26 | WTC pictures | `clothes_cut_in_pictures`: SETCH@0x130 |
| `G[0x811e49]` | 31 | 26 | voices | `clothes_voices`: SETCH@0x2e4, EMPLOY@0x74, RESULT@0x147, SHOWGROW@0xfe |

The `[100][10]` arrays index `[character][clothes]`; the picture arrays are `[100][10 × n]` (`G[0x7f97a9]` is
`[100][40]`, 4 a clothes). SETCLOTH (character `G[0x185459]`) sorts the ten clothes by sort key and takes the first with
a nonzero key whose conditions pass into `G[0x7e5f28]` (0 for none; SETCLOTH@0x0..0x76). SYSTEM4@0x23e preloads SETCLOTH
into script slot 0x1d, which EMPLOY@0x781 and NKINIT call; EMPLOY@0x77c..0x78b stores the result in the character's
clothes `G[0x136ee1 + ch]`. SETCH (character `G[0x6d108d]`) reads that cell (SETCH@0x1d) and takes the clothes' card
pictures, battle picture, cut-in picture and voices over the unit's where set.

### The characters' state

A character is a unit id 1..99, and the saved state is `[100]` arrays by it, all below the prefix. UNITECH (character
`G[0x6d1090]`, argument `script_argument` `G[0x185444]`) makes one join:

- It sets `current_unit_id` to the character (UNITECH@0x2f). On a first join (level `G[0x11dee1 + ch]` 0) it takes the
  start level, the initial equipment into `G[0x136db5]` `[100][3]` and the bag, the drop items into the bag, the cards
  into `G[0x136f45]` `[100][3]`, then runs SETLOGIC, CALCCC and CALCREVISE (UNITECH@0x5e..0x19d); a returning character
  only reruns CALCCC and CALCREVISE. It then sets bit 0 of the flags `G[0x11de7d + ch]` (UNITECH@0x1bc).
- Unless bits 16 and 17 already read "present" (`flags & 0x30000` = `0x10000`), it sets bit 16, clears bit 17, adds the
  character's ＨＰ to `G[0xe504d]` and runs CALCCLAN (UNITECH@0x1c8..0x216). It clears bit 18.
- By the argument: 0 sets bit 4 (INITGAME, story joins), 1 sets bit 3 and zeroes the stay count `G[0x168e7d + ch]`
  (EMPLOY, hired), 2 sets bit 2 unless bit 1 is set (GAMESTART's carry-over); 0 and 1 also set bit 1 and clear bit 2
  (UNITECH@0x219..0x2cf).
- It runs SETCHLIST, and when `auto_placement_bits` `G[0x16cc9d]` allows (bit 0, or bit 1 on a first join;
  INITCONFIG1@0x8 sets 2) SETSALLY finds a cell of the chosen formation (into `G[0x903897]`) and UNITECH puts the
  character there: `formation_placements` `G[0xe543a + 25 × formation_chosen + cell]` = ch and the facing
  `G[0xe562e + …]` = 1 (UNITECH@0x2d7..0x30a; FOINIT below).

The flag bits, by their writers: 0 in the roster; 1 a full member (UNITECH, cleared by LAYOFFCH for a hired one and by
LEAVECH); 2 carried over or gone with the carry-over option set (UNITECH, LAYOFFCH, LEAVECH); 3 hired (UNITECH argument
1, cleared by LAYOFFCH); 4 joined by the story; 16 present; 17 and 18 left (LEAVECH@0x2a..0x5a sets 17, or 2 and 18 when
`G[0xc93d]` bit 0 is set). SETCHLIST@0x29..0x9f classes a character 3 when bit 17 or 18 is set, 2 when bit 1 is clear, 1
when bit 3 is set and 0 otherwise. LAYOFFCH@0x2a..0x8e clears bit 3, and for a character not joined by the story bit 1
too, setting bit 2 or clearing bit 16 by the option, and zeroes the stay count; both then run REGULATEBRING, CALCCLAN
and SETCHLIST.

SETCHLIST (`SETCHLIST@0x0..0x20f`) lists the characters with bit 0 set into `G[0x1caa3d]` `[100]`, their count into
`G[0x1caaa1]`, sorted by the mode `G[0xd14b]` & 0xffff (1 level, 2 the class above, 3 `unit_position_classes`, else
`unit_sort_keys`), reversed by bit 16 of the mode, and pushes to the end those the filter `G[0xd14a]` hides (bit 30 of
the key). INIT2@0x45e runs it at every boot and load, so the list is rebuilt, not saved.

ADDEXP (character `G[0x6d1090]`, amount `script_argument` `G[0x185444]`; `ADDEXP@0x0..0x150`): below the level cap, it
adds the amount to the experience `G[0x11df45 + ch]` and raises the level while the experience reaches (level² / 2 + 1)
× 120 (capped at 999,999), taking that much off each time; experience is capped at 999,999, and a character at the cap
keeps 0. A changed level reruns CALCCC and CALCREVISE. RESULT@0xba1..0xc69 gives each party member the pool ×
`G[0x8f9a56]` × 10 / 100, at least 10.

CALCREVISE (character `G[0x6d1090]`; `CALCREVISE@0x0..0x947`) recomputes the derived state from the saved inputs. A
joined character (level above 0) uses its level, experience and `character_equipment` (CALCREVISE@0x1a..0x5d); one not
yet joined, its unit's start level and `unit_initial_equipment` (@0xf9..0x135), so EMPLOY can show a unit before hiring
it (EMPLOY@0x776..0x779). A guest's items in `G[0x6d109d]` replace equipment slots (CALCREVISE@0x13a..0x1c2; FSINIT
below). Then: the stats `G[0xbd386]` `[100][7]` = `character_stat_bonuses` `G[0x11e459]` + base + (level − start) ×
growth / 100 (@0x28a..0x343); `G[0xbd322]` = EBINIT's `G[0x7cb177]` and `G[0xbd642]` = EBINIT's `G[0x7cec0f]` +
`G[0x11e3f5]` (@0x346..0x36e); the skill levels = `unit_skill_levels` + `G[0x11e715]` (@0x375..0x3d7); the rank bonuses
(@0x3da..0x512, all zero); the stats capped by row 0 of `G[0x8dc258]` and copied to `G[0x16c9e0]` (@0x515..0x58c); the
effective equipment `G[0xd5d46]` `[100][3]`, column 0 becoming 1000 when empty (@0x5a4..0x5ff); the equipment's skills
(ITINIT's `G[0x87021d]`, `G[0x8730fd]`) and the skill levels `G[0xbd6a6]` `[100][1000]`, capped by `G[0x8f9a5d]`
(@0x604..0x751); each item's stats through CALCARM (@0x754..0x802); `G[0xd5e72]` from the armor or `unit_armor_types`
(@0x805..0x847); then the stats clamped to 0 and capped by row 1 of `G[0x8dc258]`, `G[0xbd322]` to 0..999 and
`G[0xbd642]` to 60 (@0x84c..0x938). SETCHPARAM copies this state into a battle slot (SETCHPARAM@0x1d .. @0x237), and
SETCH adds the clothes' pictures and voices, the rank title, and `character_logic_switches` `G[0x150779 + ch]` bit 0
into the slot's `G[0x6b6409]` bit 8 (SETCH@0x340); FELLOWLOGIC sets and clears that bit (FELLOWLOGIC@0xc07, @0xc4c).

**The first party.** GAMESTART@0x19c6 calls its carry-over routine, then INITGAME (GAMESTART@0x19c9). The carry-over
(GAMESTART@0xad4..0x101b) clears the new-game option words unless their unlocks are set (`G[0xc93c]` unless `G[0xc93b]`,
`G[0xc93d]` unless `G[0xc939]`; GAMECLEAR@0x1807 and @0xe74 store the unlocks in the shared profile); when `G[0xc93c]`
is set it loads from the shared profile the formations, and for characters 1..99 the level, experience, `G[0x11e3f5]`,
`G[0x11e459]`, `G[0x11e715]`, `G[0x137071]`, the equipment, the cards, LOINIT's three `[100][14]` arrays and
`G[0x150779]` (GAMESTART@0xbe5..0xd76), with the items; when `G[0xc93d]` bit 0 is set, every character 2..99 whose
shared-profile cell `G[0x16cc9e + ch]` is set joins with argument 2 (GAMESTART@0xfa8..0x101b). INITGAME@0x0..0xa makes
character 1 join with argument 0, so a new game's party is character 1; SETSALLY places it in the formation when the
`auto_placement_bits` allow a first join (the default, 2, does).

### FOINIT (formations)

Leader `G[0x8dbfea]` (the picture, each record's first write: `FOINIT@0x0`, `$1$FOINIT@0x0`, `$2$FOINIT@0x0`), one
cell an id, capacity 20 (FELLOWFORM walks ids 1 to 19, `FELLOWFORM@0x15d8`; GAMESTART loads 20 formations' cells,
`GAMESTART@0xbf7`). 17 formations, ids 1 to 17: 1..10 and 15 in the base layer, 11..14 from `$1$FOINIT`, 16 and 17
from `$2$`; `$3$` and `$4$FOINIT` are bare `exit`s. The int arrays lie back to back from `G[0x8dbcca]` to
`G[0x8dbffe]`, the strings from `GS[0x52523]` to `GS[0x525af]`. The boosts are written through local pointers
(`lookup-array-2d … (global-int 0x8dbebe) f 0xe …` then `mov`, `FOINIT@0x69`..`0x82`), so init_layout needs them
declared.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x8dbcca]` | 25 | 0..24 | 17 | 0x101, 0x102, 0x200, 0x201, 0x202 | The 5 × 5 grid; a unit's cell is `G[0x6d0791 + unit]` × 5 + `G[0x6d075f + unit]` (`SETBOOST@0x1f5`..`0x20a`). Bits 0x300: a unit may stand there (`SETSALLY@0x55`, `FELLOWFORM@0x1857`); 0x100: the cell must be filled for the boost to apply (`SETBOOST@0x242`..`0x27c`), and CHECKFORM sets the battle's formation to 0 when such a cell's character `G[0x6b16b0 + cell]` fails `G[0x11de7d + ch]` & 0x30001 = 0x10001, or when `G[0x6b16af]` is set (`CHECKFORM@0x0`..`0x79`); bits 0..1: the boost group, 1 or 2 (`SETBOOST@0x2a8`..`0x2f0`). |
| `G[0x8dbebe]` | 14 | 1..13 | 16 | −10..50 | The boosts, seven per group (group 1 at 0..6, group 2 at 7..13): SETBOOST adds `G[0x8dbebe + 14 × formation + 7 × (group − 1) + s]` to the unit's `G[0x6b6887 + 7 × unit + s]` (`SETBOOST@0x2e9`..`0x335`); FELLOWFORM shows them (`FELLOWFORM@0x22d2`). Column 0 of each group is never written; by the descriptions 1 is 物理攻撃, 2 物理防御, 3 魔法攻撃, 4 魔法防御, 5 命中, 6 回避 (med), the columns of EBINIT's `unit_base_stats`. |
| `G[0x8dbfd6]` | 1 |  | 16 | 81..96 | The item (an ITINIT 秘伝書) a formation needs, for 2..17; 1 needs none. FELLOWFORM sorts formations by the item's `G[0x85d93d]` (`FELLOWFORM@0x15e6`..`0x1611`) and lists one only when it needs no item or the item's count `G[0x11bf3d + item]` is above 0 (`FELLOWFORM@0x1651`..`0x167b`). |
| `G[0x8dbfea]` | 1 |  | 17 | FN001.AGF..FN017.AGF | The picture (16864 = FN001.AGF; the appends' pictures carry the layer in the top byte, 0x100030f = `$1$FN011.AGF`); a formation exists when it is nonzero (`FELLOWFORM@0x1643`, `@0x1f44`). The leader. |
| `GS[0x52523]` | 1 |  | 17 | 基本陣形 … | The name. No script indexes this base; it follows from the records' writes (`FOINIT@0x5`) and lies just before `GS[0x52537]`. |
| `GS[0x52537]` | 6 | 0..5 | 17 | text | Text: 0 and 1 the description's lines, 2 and 3 group 1's raised and lowered stats, 4 and 5 group 2's (`FELLOWFORM@0x1f00`, `@0x2280`). |

The battle's formation is `G[0x6b16ae]`: CHECKSALLY copies the chosen one into it (`CHECKSALLY@0xf1`), or sets 0 when
`G[0x6b16ad]` is set, which it hands to SETGUEST (`CHECKSALLY@0xf`..`0x20`), or when `G[0xd5ed6]` is 1 and `G[0xd6067]`
is 1 or 2 (`CHECKSALLY@0xa9`..`0xd3`). SETBOOST first records which side-1 unit stands on each cell from its position
`G[0x6d0791] × 5 + G[0x6d075f]` (`SETBOOST@0x1a7`..`0x218`), gives no boost when a 0x100 cell is empty
(`SETBOOST@0x220`..`0x284`), and otherwise adds the boost of each filled cell's group to that unit
(`SETBOOST@0x28b`..`0x349`); `G[0x6b6887]` is zeroed at its start (`SETBOOST@0x7`) and read by CALCDAMAGE
(`CALCDAMAGE@0x39a`), DRAWTIPCD, DRAWUNITSTATUS and the `$n$SETSSBOOST` hooks. BTLMAIN and DRAWFRAME draw an extra
picture for the chosen formations 12, 13 and 14 (`BTLMAIN@0x71da`..`0x720b`, `DRAWFRAME@0x57a`..`0x5ab`).

### FSINIT (guest sorties, on demand)

FSINIT sits in slot 0 of `G[0x90399a]`; its four layers are bare `exit`s. SETGUEST clears `G[0x2ffe39]`, `0x2ffe41`,
`0x2ffe49`, `0x2ffe51` and `0x2ffe59` [8 each] and `G[0x2ffe61]` [24] (`SETGUEST@0x0`..`0x20`), exits when the
selector `G[0x2ffe38]` is 0, and walks the chain with the stop flag, its slot index in a local, not `G[0x1853cf]`
(`SETGUEST@0x25`..`0x7b`). The selector is a guest sortie, 1 to 5; each branch (`FSINIT@0x0`..`0xc5`, base only) sets
the stop flag and writes one or two guests.

Its only caller is CHECKSALLY: when the battle's sortie `G[0x6b16ad]` is nonzero it copies it into the selector and runs
SETGUEST (`CHECKSALLY@0xf`..`0x20`), then writes each guest with a character into the party grid of 5 × 5,
`G[0x6b16b0 + 5 × (row − 1) + column − 1]`, and sets the same cell of `G[0x6b16c9]` to 1 (`CHECKSALLY@0x23`..`0x9e`),
having cleared both grids (`@0x0`..`0x5`). BTLMAIN places the party from that grid (`BTLMAIN@0x763`..`0x7b2`) and reads
`G[0x6b16c9]` there as the cell's facing (`@0x7ab`..`0x8b4`; "facing" med). DUINIT sets `G[0x6b16ad]` to 1 (6 writes),
3 (5), 4 (1) and 5 (1), `$3$DUINIT` to 1 once; BTL clears it (`BTL@0x426`). Sortie 2 is defined but no script names it.

SETGUEST then checks each guest slot 0..7 with a character (`SETGUEST@0x7e`..`0x12b`, tests `@0x131`..`0x1f5`): a slot
that fails is cleared (`@0x11f`..`0x126`); one that passes sets `G[0x6d1090]` to the character, copies its nonzero
equipment into `G[0x6d109d + i]` with `G[0x6d10a0 + i]` = 0, and runs CALCREVISE (`@0xb3`..`0x119`). CALCREVISE puts
`G[0x6d109d + i]` > 0 into the unit's equipment slot `i` in place of its own `G[0x6d4827 + 3 × unit + i]`, and empties
the slot for a negative value (`CALCREVISE@0x11a`..`0x1c2`).

| array | cells per sortie | values written | holds |
|---|---|---|---|
| `G[0x2ffe39 + g]` | 8 | characters 1, 5, 7, 9, 20 | The guest character; 0 is no guest (`SETGUEST@0x9b`, `CHECKSALLY@0x40`). |
| `G[0x2ffe41 + g]` | 8 | 2..4 | The guest's column, 1..5; outside that range the guest is dropped (`SETGUEST@0x19a`..`0x1c4`, `CHECKSALLY@0x63`). |
| `G[0x2ffe49 + g]` | 8 | 3 | The guest's row, 1..5, the same test (`SETGUEST@0x1c5`..`0x1ef`, `CHECKSALLY@0x4e`). |
| `G[0x2ffe51 + g]` | 8 | never written | A story flag + 1 that must be set, `G[0x17bf + v − 1]` (`SETGUEST@0x136`..`0x167`). |
| `G[0x2ffe59 + g]` | 8 | never written | A story flag + 1 that must not be set (`SETGUEST@0x168`..`0x199`). |
| `G[0x2ffe61 + 3 × g + i]` | 24 | never written | The guest's three equipment items, given to CALCREVISE through `G[0x6d109d + i]` (`SETGUEST@0xe1`..`0x111`). |

Sorties 1, 2, 4 and 5 put one guest at column 3, row 3 (characters 1, 5, 9 and 20); sortie 3 puts character 1 at
column 4 and character 7 at column 2, both on row 3. FSINIT writes no flag and no equipment, so the shipped data gates
and re-equips no guest. The cells lie above the prefix: not saved.

### RTN (how a battle unit chooses its action)

Here a unit is a battle slot (0..49), as RTN indexes it; the slot's unit id is `G[0x6b64d1 + slot]`.

**Choosing an action.** BTLMAIN calls RTN for the acting battle unit `G[0x6a3a7e]` when bit 0x100 of
`G[0x6a3a78]` is set (`BTLMAIN@0x1665`..`0x1678`). RTN clears the provider's result `G[0x301ed2]` (`RTN@0x0`) and takes
1 usable card slot when bit 0x20000 of `G[0x6b6409 + unit]` is set, 4 otherwise (`RTN@0x5`..`0x22`). Battle unit 0 runs
provider 1 at once (`RTN@0x27`..`0x3d`). A unit of side 1 (`G[0x6b643b + unit]`; SETBOOST places only those units in a
formation, `SETBOOST@0x1d9`) walks its character's logic list; any other walks its routine. Each candidate ends in the
same call (`RTN@0x845`..`0x85e`): SETBOUND, then, unless `G[0x6b5849]` is 0, the provider script
`G[0x301ae7 + kind]`, which sets `G[0x301ed2]` to 1 when it found a target. The walk stops at the first success. When
none succeeds the unit takes card 1, CDINIT's 防御, and clears `G[0x6a3a7b]` and `G[0x6a3a81]` (`RTN@0x393`..`0x3ab`).

**The party's logic lists.** The character is the slot's unit id `G[0x6b64d1 + unit]` (`RTN@0x55`). For each of its 14
entries while no provider has succeeded (`RTN@0x70`..`0x85`): an entry whose `G[0x150201 + 14 × ch + n]` is nonzero is
skipped (`RTN@0x8c`..`0x9e`); the logic `G[0x14f711 + …]` goes into `target_logic_in_work` `G[0x3dda74]` and its kind
`G[0x3dde5e + logic]` must have a provider (`RTN@0xa5`..`0xc8`); the command `G[0x14fc89 + …]` picks the card
(`RTN@0xcf`..`0xe2`, below); the logic's three parameters go to `G[0x301ecf]`..`G[0x301ed1]` (`RTN@0xe9`..`0x118`); then
the provider runs. A success adds one to the character's uses of that card (battle's `card_uses_spent`,
`G[0x1507dd + 1000 × ch + card]`, `RTN@0x29b`..`0x2b1`). The three LOINIT arrays and the use counts lie below the saved
prefix (LOINIT below). The command (`RTN@0x3b3`..): 0 is no action; a negative command takes the unit's first card
`G[0x6b6a7b + 6 × unit]` (`RTN@0x3cf`..`0x3e8`); 1 to 999 is a card id, which must be among the unit's usable cards when
its `G[0x8b5780]` is 2 or more (`RTN@0x3f0`..`0x472`); 1000 and more is an item, the command − 1000 (`RTN@0x54a`). The
card must then suit the logic (`RTN@0x673`..`0x739`): RTN sets bit 0 of `G[0x185450]` when the card's `G[0x8b5780]` is
2, bit 1 when it is 1, bit 2 when 3, bit 3 otherwise, and bit 0 also when its `G[0x8b6720]` is 1, 4 or 5; the logic's
`G[0x3dedfe]` ANDed with it goes into `G[0x185458]`, and 0 drops the entry. FELLOWLOGIC and SELCARD run the same test to
draw a misfit in red (`FELLOWLOGIC@0x16a6`..`0x16c5`, `SELCARD@0x14f3`..`0x1512`).

**An enemy's routine.** The routine is EBINIT's `unit_routines` `G[0x6d3c6f + id]` for the slot's unit id, kept in
`routine_in_work` `G[0x301ed3]` (`RTN@0x2bb`..`0x2c9`). RTN walks its steps 0 to 99 while no provider has succeeded
(`RTN@0x2ce`..`0x2f2`). Step kind 0 ends the routine and sets `G[0x301ed2]` to −1 (`RTN@0x309`..`0x317`); a kind with
no provider is skipped (`RTN@0x321`). The step's tests (`RTN@0x74d`..`0x844`) clear the card and skip the step when
the unit has used it its limit of times, before its first turn, off its interval or on a failed chance; else they take
the card in the step's slot. With a card, the step's three parameters go to `G[0x301ecf]`..`G[0x301ed1]`
(`RTN@0x339`..`0x364`) and the provider runs (`RTN@0x369`); a success adds one to the unit's use count of the step,
`G[0x6cf247 + 100 × unit + step]` (`RTN@0x373`..`0x389`).

**The providers.** INIT2 writes `routine_provider_scripts` `G[0x301ae7 + kind]`, the script id of
RTN<kind>, for 31 kinds: 1 to 18, 51, 61 to 65, 71 to 74 and 81 to 83 (`INIT2@0x1ec`..`0x282`). No append writes the
list and there are no `$n$RTN` scripts, so the appends add no provider. A logic's or a step's kind is the provider's
number; every kind GAINIT and RTINIT use has a provider. No provider reads the third parameter `G[0x301ed1]`.

### GAINIT (targeting logics)

Leader `GS[0x115ad]` (the name, each record's first write), one cell an id, capacity 1000; 93 logics, ids 1 to 244:
75 in the base layer (1..17, 21..27, 31..36, 41, 42, 51..53, 55, 57..66, 68, 81..84, 91..93, 101, 111..115,
201..215), 221..224 from `$1$GAINIT`, 231..239 from `$2$`, 240 from `$3$` and 241..244 from `$4$`. No layer rewrites
another's cell. The five int arrays lie back to back from `G[0x3dda76]`; SELLOGIC sorts 0x3e8 keys (`SELLOGIC@0xa3d`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x3dda76]` | 1 |  | 93 | 10..2440, all distinct | The sort key: SELLOGIC sorts the 1000 logics by it for its list (`SELLOGIC@0xa3d`). |
| `G[0x3dde5e]` | 1 |  | 93 | 1..83, 20 distinct | The provider kind: RTN calls `G[0x301ae7 + kind]` for it (`RTN@0xb5`..`0xc8`). |
| `G[0x3de246]` | 3 | 0..1 | 81 | 1..110 | The provider's parameters, copied to `G[0x301ecf + n]` (`RTN@0x106`..`0x118`); column 1 only for kind 11 (110). |
| `G[0x3dedfe]` | 1 |  | 93 | 1 ×51, 8 ×33, 13, 14 ×6, 15 ×2 | The card classes the logic suits, a mask of the four bits RTN derives from the card (`RTN@0x72b`); 0 keeps a logic out of SELLOGIC's list (`SELLOGIC@0xb90`..`0xba5`), which draws a mark per set bit (`SELLOGIC@0xfd9`..`0xfe7`). |
| `G[0x3df1e6]` | 1 |  | 33 | 1..54 | The person a logic of kind 74 waits for, an EBINIT `unit_person_ids` value (ids 201..244; the same as its first parameter): SELLOGIC lists it only when the person is in the party list it builds from `G[0x1caa3d]` (`SELLOGIC@0x9e6`..`0xa2b`, `@0xba6`..`0xbd0`). |
| `GS[0x115ad]` | 1 |  | 93 | ランダムに選んだ敵 … | The name (`FELLOWLOGIC@0x14f5`, `SELLOGIC@0x1048`). |

The kinds, by the names of the logics that use them (the provider scripts themselves are not decoded here): 1 a random
enemy, 2 the nearest, 3 the farthest, 4 the one the unit faces, 5 an enemy in an area (the first parameter 1 to 3 and
more), 6 and 7 the lowest and highest of a stat (the parameter the stat), 11 an enemy weak to an element (the element,
then 110), 12 one that chains, 13 the fastest, 14 a sex, 16 a race (14 logics), 18 a boss, 51 when the card can hit at
least the parameter's count, 61 the unit itself, 63 when its durability is at most the parameter's percentage, 64 and
65 a chain with an ally or against the enemy, 74 when the parameter's person is present, 83 when the enemies outnumber
the allies. Class 1 goes with kinds 1 to 51, 8 with 74, 13 with 64, 14 with 61 and 63, 15 with 65 and 83.

### LOINIT (the characters' first battle logic, on demand)

LOINIT sits in slot 0 of `G[0x903a3a]` and its layers in slots 1 to 4. SETLOGIC walks it with the stop flag when the
character in play `G[0x6d1090]` is nonzero (`SETLOGIC@0x0`..`0x59`); it clears nothing. Its only caller is UNITECH
(`UNITECH@0x197`), which sets up the character `G[0x6d1090]` as a unit of the same id (`UNITECH@0x2f`) and takes the
path to SETLOGIC when the character's flag bit 0 `G[0x11de7d + ch]` is clear (`UNITECH@0x3b`..`0x50`) and its level
`G[0x11dee1 + ch]` is 0 (`@0x5e`..`0x6c`): the character's first set-up. UNITECH is run by 29 scenes, EMPLOY,
GAMESTART, INITGAME and four debug scripts.

| layer | characters | ids |
|---|---|---|
| base | 15 | 1, 3..14, 20, 21 |
| `$1$` | 4 | 15..18 |
| `$2$` | 9 | 19, 22..29 |
| `$3$` | 1 | 38 |
| `$4$` | 5 | 39, 42, 43, 53, 59 |

Every branch sets the stop flag, and no character has two. A branch writes rows 0 to n − 1 of the character's 14 logic
rows (n = 3 for 9 characters, 4 for 14, 5 for 11), through `lookup-array-2d (G[base]) (G[0x6d1090]) 0xe row`; the rows
after n keep what they held.

| array | cells per character | values written | holds |
|---|---|---|---|
| `G[0x14f711 + 14 × ch + row]` | 14 | 22 condition ids: 2 (35 rows), 101 (34), 81 (28), 82 (9), others once to five times | The row's condition, GAINIT's id (names `GS[0x115ad + id]`, for example 一番近い敵). RTN puts it in `G[0x3dda74]` and runs the condition's routine `G[0x3dde5e + id]`, the script `G[0x301ae7 + routine]` (`RTN@0xa5`..`0xc8`). |
| `G[0x14fc89 + 14 × ch + row]` | 14 | −1 (39 rows), 1 (35), 60 card ids 101..586, 1151 (once) | The row's action (`RTN@0xcf`..`0xdf`, decoded at `RTN@0x3b3`..`0x54a`): 0 does nothing; a negative one takes the first of the unit's six cards `G[0x6b6a7b + 6 × unit]` (`RTN@0x3cf`..`0x3ed`); 1..999 a card, CDINIT's (1 is 防御), which must be among the unit's first 1 or 4 of those cards when `G[0x8b5780 + card]` is 2 or more (`RTN@0x3f0`..`0x472`; the count from `RTN@0x0`..`0x22`); 1000 and up the item `action − 1000` (`RTN@0x54a`; 1151 is item 151). |
| `G[0x150201 + 14 × ch + row]` | 14 | not written by LOINIT | The row's off switch: RTN skips a row whose cell is nonzero (`RTN@0x8c`..`0x9e`); FELLOWLOGIC flips it between 0 and 1 (`FELLOWLOGIC@0xe63`..`0xe80`). |

RTN reads the rows in order for a unit of side 1 (`RTN@0x40`..`0x126`; "RTN" above). FELLOWLOGIC is the player's editor
of the rows: SELCARD picks a row's action (`FELLOWLOGIC@0xdc5`..`0xe16`), SELLOGIC its condition (`@0xe19`..`0xe52`),
and `@0xe9d`..`0xf49` exchanges two rows' three cells, all indexed by the character `G[0x6d108d]`.

The three arrays lie **below the saved prefix** (`0x14f711`..`0x150778` < `0x1853a5`): saved. LOINIT's values are
only the starting rows: the player's edits and the off switches are saved with them. GAMECLEAR stores all 1,400 cells
of each array into the shared SAVE.DAT profile (op `0x361`, `GAMECLEAR@0x136e`..`0x1401`), and GAMESTART loads them
back for each character with its other state (`load-shared-profile-int`, `GAMESTART@0xd25`..`0xd69`, beside the levels
and experience at `@0xc53`..`0xc7c`) when the carry-over option `G[0xc93c]` is set ("The first party" above).

### RTINIT (unit routines)

Leader `G[0x31a574]`, the chance (each step writes its chance first, then its card slot, kind and parameters:
`RTINIT@0x0`..`0x14`), keyed routine × 100 + step, capacity 100000: RTN reads `routine × 0x64 + step` with steps below
100 (`RTN@0x2dd`, `@0x2f9`); no strings. 92 routines with 541 steps, ids 100 to 10002 (routines 1 to 100, up to ten
steps each, 0..9): 52 routines in the base layer (1..4, 10..38, 40..45, 47, 49..58, 77, 82; 284 steps), 46 and 48 from
`$1$RTINIT` (8 steps), 27 from `$2$` (61..76, 78..81, 83..89; 211 steps), 90 from `$3$` (4 steps) and 91..100 from
`$4$` (34 steps). The base layer writes routine 4 twice: the second copy (`RTINIT@0x1fe`..`0x299`, eight steps)
replaces the first (`@0x181`..`0x1f9`, seven steps), whose step 5 first parameter (2) is left on a kind-1 step; RTN001
reads no parameter. The nine arrays lie 100000 apart from `G[0x301ed4]` to `G[0x3dda74]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x301ed4]` | 100 | 0..9 | 541 | 1..74, 12 distinct | The step's provider kind (`RTN@0x2f9`); 0 ends the routine. 63 ×191, 1 ×110, 62 ×67, 6 ×64, 2 ×43, 61 ×24, 71 ×18, 15 ×13, 74 ×4, 10 ×3, 13 ×3, 51 ×1. |
| `G[0x31a574]` | 100 | 0..9 | 541 | 10..100 | The chance in percent: a roll of 0..99 at or above it skips the step (`RTN@0x7e9`..`0x807`). The leader. |
| `G[0x332c14]` | 100 | 0..8 | 422 | 1..3 (0 where not written) | The card slot: the card is `G[0x6b6a7b + 6 × unit + slot]` when the slot is below the unit's usable count, else none and the step is skipped (`RTN@0x808`..`0x83f`, `@0x332`). |
| `G[0x34b2b4]` | 100 | 0..8 | 349 | 2..100 | The first parameter, to `G[0x301ecf]` (`RTN@0x339`..`0x344`): kind 63's percentage (25..100), kind 6's stat (2, 4), kind 62's 50..91, kind 71's 30 or 50, kind 74's person, kind 10's 9, kind 51's 2. |
| `G[0x363954]` | 100 | 0..3 | 18 | 1, 2 | The second parameter, to `G[0x301ed0]` (`RTN@0x349`..`0x354`); kind 71's steps only. |
| `G[0x37bff4]` | 100 |  | 0 |  | The third parameter, to `G[0x301ed1]` (`RTN@0x359`..`0x364`); no layer writes it. |
| `G[0x394694]` | 100 | 0..5 | 113 | 1 ×104, 2, 3, 5, 10 | The use limit: the step is skipped once `G[0x6cf247 + 100 × unit + step]` reaches it; 0 no limit (`RTN@0x757`..`0x78d`). |
| `G[0x3acd34]` | 100 | 0..2 | 64 | 2..5 | The interval: when nonzero the step runs only where (`G[0x6d05cf + unit]` − first turn) mod it is 0 (`RTN@0x7b6`..`0x7e8`). |
| `G[0x3c53d4]` | 100 | 0..2 | 62 | 1..6 | The first turn: the step is skipped while `G[0x6d05cf + unit]` is below it (`RTN@0x78e`..`0x7b5`). |

EBINIT gives 360 units a routine, 99 distinct numbers, and each of the 92 routines is some unit's. Every joinable unit
but 20 has its own id as its routine, and the seven numbers with no steps (5..9, 39, 59) are such units': RTN walks a
routine only for a unit off side 1, so these are reached only if such a unit fights on the other side, which is not
checked here. Kinds 10, 15, 62 and 71 have no GAINIT logic; their providers are not decoded.

### CMINIT (card combinations)

Leader `G[0x300377]` (the resulting card, each record's first write), one cell an id, capacity 1000 (SELACT walks ids
below 0x3e8, `SELACT@0xeea`); no strings. 59 combinations, ids 1 to 59: 1..47 in the base layer, 48 from `$1$CMINIT`,
49..58 from `$2$`, 59 from `$4$`; `$3$CMINIT` is a bare `exit`. Each record writes its two ingredients after the
result (`CMINIT@0x0`..`0xa`). The two arrays lie back to back, and the provider list `G[0x301ae7]` follows them.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x300377]` | 1 |  | 59 | 801..983, all distinct | The card the combination makes, a CDINIT card (`SELACT@0xf06`..`0xf1b`). |
| `G[0x30075f]` | 5 | 0..1 | 59 | 701..982 | The ingredient cards, two per combination (twice the same card in some); 0 is no ingredient (`SELACT@0x1250`..`0x125b`). |

SELACT builds the list of combinations the acting unit can play (`SELACT@0xec4`..`0xf5c`): slot 0 is the card in play
`G[0x6a3a7d]`, then, for each combination in id order up to five more, one whose result is not yet counted. For a
combination it counts how many times the ingredients can be found (`SELACT@0x11f3`..`0x122d`): each nonzero ingredient
needs its own entry of the five-cell card list `G[0x6b15d6]`, searched from the last down, not already used for this
result (`SELACT@0x122e`..`0x12fe`); BTLMAIN zeroes that list (`BTLMAIN@0xa5`). What fills it is not decoded here.

### ESINIT (enemy formations, on demand)

ESINIT sits in slot 0 of the chain `G[0x9039ba]` and its four layers in slots 1 to 4. SETPARTY walks it: it clears
eleven arrays of 16 cells, `G[0x2ffe7a]` to `G[0x2fff1a]` (`SETPARTY@0x0`..`0x32`), exits when the selector
`G[0x2ffe79]` is 0 (`SETPARTY@0x37`), and otherwise walks the chain with the stop flag (`SETPARTY@0x45`..`0x8a`). The
selector is a formation id; each branch fills slots 0 to 14 of the arrays (at most 15 of the 16) and sets
`G[0x903899]` to 1. No layer repeats a formation an earlier layer defines, so the stop flag never hides a branch.

| layer | formations | ids |
|---|---|---|
| base | 317 | 101..1503 |
| `$1$` | 11 | 701..1604 |
| `$2$` | 54 | 711..1704 |
| `$3$` | 1 | 801 |
| `$4$` | 15 | 811..1724 |

398 formations in all. Twelve base branches write only the stop flag: 1341..1343, 1361..1363, 1366..1368 and
1401..1403 (`ESINIT@0xe2dc` on); those formations put no enemy on the field. The script ends at `ESINIT@0x11ecb`.

Two scripts set the selector and run SETPARTY:

- BTLMAIN loops the battle's five waves `G[0xbd2af + wave]` (`BTLMAIN@0x12c`..`0x146`), runs SETPARTY for each, and
  keeps slot 0's unit's `G[0x6d3887]` and `G[0x6d349f]`; before placing a wave it sets the selector from the wave in
  play, `G[0xbd2af + G[0x6b16e2]]` (`BTLMAIN@0x915`..`0x921`). DUINIT writes the five wave cells (for example
  `DUINIT@0x18`); FIELD copies an encounter's five from `G[0x2ffbe0 + 5 × encounter + wave]` (`FIELD@0x4a61`..`0x4a73`);
  BTL clears them (`BTL@0x544`) and DEBUGBTL fills them (`DEBUGBTL@0x5`). The wave cells lie below the prefix: saved.
- ARENAMATCH sets it from ARINIT's waves of a match, `G[0x8dc591 + 5 × G[0x8dc270] + wave]`
  (`ARENAMATCH@0x19f7`..`0x1a19`), and reads slot 0's unit (`ARENAMATCH@0x1a1c`).

Every formation id DUINIT names (134) is defined in ESINIT; 206 defined ids are named by no DUINIT write (ENINIT's or
ARINIT's, not checked).

BTLMAIN places a wave's slots `k` (`BTLMAIN@0x935`..`0xe95`, the loop at `label_9c2`), each enemy taking the next
battle slot from 30 (`G[0x6b6408]` = 0x1e, `BTLMAIN@0x935`):

| array | cells per formation | values | holds |
|---|---|---|---|
| `G[0x2ffe7a + k]` | 16 | units 30..985, 326 distinct, all EBINIT ids | The enemy unit, copied to `G[0x6d1176]` (`BTLMAIN@0xa4f`); a slot with 0 is skipped (`BTLMAIN@0x957`). Slot 0's unit is also read at `BTLMAIN@0x149` and `ARENAMATCH@0x1a1c`. |
| `G[0x2ffe8a + k]` | 16 | 1 (1371 slots), 2 (474), 3 (472), 4 (344) | The area of the field the enemy stands in; 0 draws 1..4 (`BTLMAIN@0xb66`..`0xb91`). It indexes the area's width and height `G[0x6b17da]`, `G[0x6b17df]` and the area's block of five rows (`BTLMAIN@0xb96` on). GAINIT's condition names 前方/左側/右側/後方エリア support "area". |
| `G[0x2ffe9a + k]`, `G[0x2ffeaa + k]` | 16 each | 1..5 | The first and last column, 1-based; 0 in the first means any of 0..4; a last not above the first means the first only (`BTLMAIN@0xa86`..`0xaf1`). |
| `G[0x2ffeba + k]`, `G[0x2ffeca + k]` | 16 each | 1..5 | The first and last row, read the same way (`BTLMAIN@0xaf6`..`0xb61`). |
| `G[0x2ffeda + k]` | 16 | 3..100, mostly 100 | The chance in percent: a draw of `random(100)` at or above it skips the slot (`BTLMAIN@0x9c2`..`0x9ea`). |
| `G[0x2ffeea + k]` | 16 | 4056 (12 slots) | A story flag + 1 that must be set: `G[0x17bf + v − 1]` must be 1, or the slot is skipped (`BTLMAIN@0x9eb`..`0xa1c`). |
| `G[0x2ffefa + k]` | 16 | 4056 (2 slots) | A story flag + 1 that must not be set (`BTLMAIN@0xa1d`..`0xa4e`). |
| `G[0x2fff0a + k]` | 16 | never written | The slot's fixed drop: nonzero goes to `G[0x6d07f5 + battle slot]`, else BTLMAIN draws from the unit's `G[0x7cf3df]` list of five (`label_34e0`) (`BTLMAIN@0xe29`..`0xe95`). No script writes a value; SETPARTY's clear leaves it 0, so every drop comes from the unit. |
| `G[0x2fff1a + k]` | 16 | 1 (332 slots), 2 (5), 4 (1), 6 (3), 10 (3) | A 1-based link to another slot: `G[0x6d0827 + battle slot of k]` becomes the battle slot of slot `v − 1` (`BTLMAIN@0x988`..`0x9b9`). What the link does in battle: not decoded. |

Placement also reads the unit's footprint `G[0x6d28e7]` and `G[0x6d2ccf]` (`BTLMAIN@0xa5b`..`0xa85`, `0xbf0`..`0xde7`).

ESINIT writes **no cell of EBINIT's grid**. Its arrays lie inside the survey's span for EBINIT (`0x1c86ea`..`0x7e0b01`)
by address only, after MPINIT's `0x2944c6`..`0x2fd9e7`; they are SETPARTY's own and above the saved prefix: not saved.

### PAINIT (battle packs: the field's cards and events, on demand)

PAINIT sits in slot 0 of `G[0x9039da]` and its layers in slots 1 to 4. SETPACK walks it: it clears eleven arrays of
100 cells from `G[0x2fff2b]` (`SETPACK@0x0`..`0x32`), exits when the selector `G[0x2fff2a]` is 0, and calls every
nonzero slot of the chain, 0 to 31, **without** the stop flag (`SETPACK@0x37`..`0x7d`). No PAINIT branch sets
`G[0x903899]`, and no layer repeats a pack an earlier one defines, so each id has one branch. The selector is a pack id;
a branch fills slots 0 to n − 1 of the arrays, n from 2 to 46.

| layer | packs | ids |
|---|---|---|
| base | 43 | 1..20, 22, 24..33, 35..42, 45..47, 999 |
| `$1$` | 1 | 43 |
| `$2$` | 10 | 48..57 |
| `$3$` | 0 | (a bare `exit`) |
| `$4$` | 1 | 58 |

281 entries in all: 40 packs of 4 entries, 6 of 6, 5 of 5, 2 of 2, 1 of 10 and pack 999's 46.

BTLMAIN is the only caller. At a battle's start, after placing the party (`label_716`, `BTLMAIN@0x29e`) and the enemies
(`label_8f7`, `@0x2a1`), it calls `label_42a` (`@0x2a4`), which loads pack 999 and then, when `G[0xbd2b4]` is nonzero,
that pack (`BTLMAIN@0x42a`..`0x441`). Each load runs SETPACK (`@0x442`) and takes the slots 0..99 with a card
(`@0x445`..`0x476`) through the tests of `label_477` (`@0x477`..`0x5ce`); a slot that passes gets the first free entry
`e` of the battle's 300 entries `G[0x6b1a43]` (`@0x5cf`..`0x62a`, `G[0x6b2277]` the entry, `G[0x6b2278]` the count in
use) and is written into it (`@0x638`..`0x715`). `G[0xbd2b4]` is DUINIT's (95 base writes, 10 `$1$`, 18 `$2$`, 1 `$3$`,
7 `$4$`); BTL and DEBUGBTL write it too, and FIELD copies an encounter's `G[0x2ffdd4 + encounter]` into it
(`FIELD@0x4a7b`..`0x4a82`). It lies below the prefix: saved. Every pack id DUINIT, BTL and DEBUGBTL write is defined;
ten defined packs (6, 11, 12, 19, 28, 33, 39, 40, 41, 48) are written by none of them (FIELD's source not checked).

| array | cells per pack | values | holds |
|---|---|---|---|
| `G[0x2fff2b + k]` | 100 | cards 701..982, 167 distinct | The card (CDINIT's id), the entry's `G[0x6b1a43 + e]` (`BTLMAIN@0x638`..`0x657`); a slot with 0 is skipped (`@0x462`..`0x470`). CDINIT's kind `G[0x8b5398 + card]` is 4 for 263 entries (field cards such as a herb, a wall break, strategy levels) and 5 for 18 (weather such as a lightning strike); kind 4 sets the entry's `G[0x6b201f]` to 2 and `G[0x6b214b]` to 1, kind 5 to 3 and 0 (`@0x6cd`..`0x710`; what those hold: not decoded). |
| `G[0x2fff8f + k]` | 100 | 100 (277), 80 (2), 40 (2) | The chance in percent: `random(100)` at or above it skips the entry (`@0x477`..`0x49f`); 0 is no test. |
| `G[0x2ffff3 + k]` | 100 | 10..120, mostly 14..30 | The entry's wait, `G[0x6b1c9b + e]` (`@0x6a7`..`0x6b5`): the turn order takes the first entry of `G[0x6b17e9]`, adds its wait to the clock `G[0x6a3a79]` and takes it off every entry's (`BTLMAIN@0x138a`..`0x13d4`). |
| `G[0x300057 + k]` | 100 | 4..30 | The entry's uses, `G[0x6b1dc7 + e]` (`@0x6ba`..`0x6c8`): after the entry acts BTLMAIN lowers it by one and at 0 clears its card (`BTLMAIN@0x2249`..`0x228f`). |
| `G[0x3000bb + k]` | 100 | skills 201 (217 entries), 202 (9), 203 (9), 204 (18), 217 (9); 0 for 19 | A skill (SKINIT's id) the party must have at a level from min to max: the party's level `party_skill_levels` `G[0xe504f + skill]`, which CALCCLAN builds from the joined characters' `G[0xbd6a6 + 1000 × ch + skill]` (their sum or their best, `CALCCLAN@0x0`..`0x12c`), is tested at `BTLMAIN@0x4a0`..`0x50f`; 0 is no test. The entry's `G[0x6b1b6f + e]` gets SKINIT's `G[0x89d8af + 9 × skill + level − 1]` (`BTLMAIN@0x668`..`0x6a2`), which `CALCDAMAGE@0x468` reads. |
| `G[0x30011f + k]` | 100 | 1..9 | The skill's lowest level: below it skips the entry (`@0x4ba`..`0x4d6`). |
| `G[0x300183 + k]` | 100 | 1..9 | The skill's highest level: above it skips the entry, when it is not below the lowest (`@0x4d7`..`0x50f`). |
| `G[0x3001e7 + k]` | 100 | characters 1 (217 entries), 3 (9), 4 (9), 10 (18), 20 (9); 0 for 19 | A character who must be in the battle: `G[0x6b15db + character]` must be set (`@0x510`..`0x53f`), which the party placement sets to 1 for each character it places (`BTLMAIN@0x8c3`..`0x8ca`). |
| `G[0x30024b + k]` | 100 | 1..4 (205 entries) | The margin by which one side must outnumber the other: the entry is skipped when `G[0x6b584c] − G[0x6b584b]` is below it (`@0x540`..`0x56a`). `G[0x6b584a + side]` counts the units of each side (`BTLMAIN@0x129d`..`0x12b9`); that `0x6b584c` counts the enemies and `0x6b584b` the party is inference. |
| `G[0x3002af + k]` | 100 | 4482 (1 entry, pack 29 slot 4, `PAINIT@0x1d3c`) | A story flag + 1 that must be set: `G[0x17bf + v − 1]` must be 1 (`BTLMAIN@0x56b`..`0x59c`). |
| `G[0x300313 + k]` | 100 | 4485 (the same entry) | A story flag + 1 that must not be set (`@0x59d`..`0x5ce`). |

Pack 999 (`PAINIT@0x0`), loaded for every battle, holds 46 entries: five groups of nine cards, one card for each level
1 to 9 (lowest = highest) of skill 202, 203, 204 (two groups) or 217, each group tied to one character (3, 4, 10 or
20), and one card for skill 201 at any level. The packs DUINIT names hold field cards for character 1 at any level of
skill 201, often four with margins 1 to 4, and weather cards with no test but their chance. SETPACK's arrays lie above
the prefix: not saved; BTLMAIN reloads them each battle.

### What is saved

None of the boot tables: every array of CNINIT, EBINIT, CVINIT, CCINIT, CLINIT, FOINIT, GAINIT, RTINIT and CMINIT lies
above the prefix, and so do the arrays ESINIT, PAINIT and FSINIT fill, which their walkers clear and refill each time.
The ADV page's cells `G[0x1c9689]` .. `G[0x1c968b]`, `current_unit_id`, SETCLOTH's `G[0x7e5f28]`, CALCCC's
`G[0x7e0d1f]`, the retirement flags `G[0x6d1112]`, the roster list `G[0x1caa3d]` and the battle slots (`G[0x6b6408]` …),
RTN's work cells (`G[0x3dda74]`, `G[0x301ecf]` .. `G[0x301ed3]`) and the step use counts `G[0x6cf247]` are above it too:
recomputed, not saved.

The game copies these fields into saved state (below `0x1853a5`):

| saved cell | from | written by |
|---|---|---|
| `G[0x136db5]` `[100][3]` equipment | `unit_initial_equipment` | UNITECH@0xae..0xb9, then the equipment screens |
| `G[0x136f45]` `[100][3]` cards | `unit_cards` | UNITECH@0x184..0x18f, FELLOWCARD |
| `G[0x11dee1]` level | `unit_start_levels` | UNITECH@0x73..0x81, ADDEXP |
| `G[0x11df45]` experience | | ADDEXP |
| `G[0x11dfa9]` rank, `G[0x11e00d]` `[100][10]` rank bits | CCINIT's gates | CALCCC@0xf1..0x122 |
| `G[0x136ee1]` clothes | CLINIT through SETCLOTH | EMPLOY@0x784 and others |
| `G[0x11de7d]` flags, `G[0x168e7d]` stays | | UNITECH, LAYOFFCH, LEAVECH, STAY |
| `G[0xd5d46]` `[100][3]`, `G[0xd5e72]`, `G[0xbd386]` `[100][7]`, `G[0xbd322]`, `G[0xbd642]`, `G[0xbd6a6]` `[100][1000]`, `G[0x16c9e0]` | base and growth stats, `unit_armor_types`, `G[0x7cb177]`, `G[0x7cec0f]`, `unit_skill_levels` | CALCREVISE (recomputed from the others) |
| `formation_chosen` `G[0xe5439]`, `formation_placements` `G[0xe543a]` and `formation_placement_facings` `G[0xe562e]` `[20][25]` | FOINIT's formations | INIT@0x20 (formation 1), FELLOWFORM, UNITECH@0x2ef..0x30a |
| `logic_conditions` `G[0x14f711]`, `logic_actions` `G[0x14fc89]`, `logic_disabled` `G[0x150201]` `[100][14]` | LOINIT's first rows | SETLOGIC at a first join (UNITECH@0x197), FELLOWLOGIC |
| `character_logic_switches` `G[0x150779]`; battle's `card_uses_spent` `G[0x1507dd]` `[100][1000]` | | FELLOWLOGIC; RTN@0x29b, CHECKCARD and others |
| `G[0xda2d3]` met speakers, `voice_name_colors` `G[0xcd5c]` | `voice_setting_colors` | scenes, INIT2@0x323 (also in the shared profile) |

GAMECLEAR stores the formation state and the logic rows in the shared profile (GAMECLEAR@0x10ba..0x1105,
@0x136e..0x1401) and GAMESTART's carry-over loads them back ("The first party" above). DUINIT's wave cells
`G[0xbd2af]` `[5]` and pack cell `G[0xbd2b4]`, which select ESINIT's formations and PAINIT's pack, lie below the
prefix too (another part's).

A change to EBINIT's stats reaches a saved character only through CALCREVISE, which recomputes the derived arrays from
the base, the growth and the character's level whenever it runs (a join, a level up, equipment); a change to a first
join's fields (start level, equipment, cards, drop items) reaches only a character who joins after it, and so does a
change to LOINIT's rows, which SETLOGIC writes only then. A change to FOINIT, GAINIT, RTINIT, CMINIT, ESINIT, PAINIT
or FSINIT reaches an old save at once: their readers read them each time.

## Items, skills, cards and the battle

This part covers what a unit carries and does in battle, and how a battle starts and is drawn. Eight boot tables hold
the records: ITINIT the items, SKINIT the skill families, CDINIT the cards (a battle's actions), AFINIT the kind grids
and the element affinity, BTANINIT2 and BFANINIT the battle animations, EEINIT the field's encounter chance and SYINIT
the enemy symbols that walk the field. Three chain tables build what a single battle needs on demand: DUINIT a fixed
battle, AGINIT the exchange of lines before it and BTANINIT the parts of one effect. Nine hook chains (PREPARESS,
CHECKSS1 to 4, the rows of one block, SETSSBONUS, SETSSFLAG, REACTSS, SETSSBOOST) carry the rules of the skills that
fire in a fight. INIT2 itself sets the stat limits and the class and skill-kind names. Every boot table lies above the
saved prefix; DUINIT, REACTSS and the item and card scripts write cells below it (see "What is saved").

**Units' stats.** A unit's stats are a row of seven: ＨＰ, physical attack and defence, magic attack and defence, hit and
evasion, in that order (SELTARGET@0x0..0x1e names them; the slayer skills raise columns 1 and 3, a guard skill 2 and 4,
a floating one 6). CALCREVISE@0x515..0x58c clamps a unit's stats `G[0xbd386 + 7u + k]` to row 0 of INIT2's limits
`G[0x8dc258]` (500) and copies them to `G[0x16c9e0 + 7u + k]`, adds the equipment, and clamps the result to row 1 (999,
negatives to 0, CALCREVISE@0x84c..0x8d4). CALCDAMAGE@0x416, DRAWTIPCD@0x23d and SELCH2@0x7d5 read the same limits.

**Items and their instances.** An ITINIT record is an item kind; what a unit carries is an instance, one of 10,000 saved
instance cells. ADDASSET rolls an instance's bonus row up to the item's maxima (ADDASSET@0x108..0x157) and gives an
unappraised item its other form (@0x15f..0x1f6); CALCARM adds the item's base row, the roll and the instance's growth
(CALCARM@0x29..0xfc); CALCREVISE puts the equipped instances' rows, skills and element on the unit
(CALCREVISE@0x64f..0x815). An instance's quality picks which of three skill sets the item gives (below −25, −25 to 25,
above 25, CALCREVISE@0x64f..0x6dd).

**Skill levels and the skills that fire.** A SKINIT record is a skill family with nine levels. A unit's level in each
family is saved (`G[0xbd6a6 + 1000u + family]`, rebuilt by CALCREVISE@0x58f..0x733 from what it learned and wears,
capped by `G[0x8f9a5d]`). In battle a skill fires by chance per action: OPENSS (BTLMAIN@0x1781) rolls the families of
both units in the exchange, CHECKSS (CALCDAMAGE@0x568) keeps those whose conditions hold, CALCSS (CALCDAMAGE@0x56b) adds
their bonuses to the action, COMMITSS (BTLMAIN@0x17f8) and CLOSESS (BTLMAIN@0x1ba2) apply what follows, and SETBOOST
(BTLMAIN@0x308, @0x2210) turns a side's levels into stat boosts for its units. Each of these walks a hook chain in which
the appends add rules (the "SS" system, below).

**Cards.** A unit acts with cards. A CDINIT record is one action: its kind and effect group, its target area, its power
row, its element, its wait and its animation. Skill families of the 条件 group (121 to 162) grant cards: CHECKCARD marks a
card usable when the unit has the family the card names and gives it as many uses as the card's row allows at the unit's
level (CHECKCARD@0x3a..0xf5). Uses spent are saved per character and card; RECOVER@0x1..0x8 clears them all. CALCDAMAGE
copies the card's element and power row into the exchange (CALCDAMAGE@0x243..0x26b) and applies AFINIT's element
affinity (@0x6bd..0x6e8); a 回復 card's amount is a negative damage (@0xbf..0xcd).

**Animations.** BTLMAIN picks a battle animation for the action, the weapon's or item's own if it has one, else the
card's (BTLMAIN@0x620c..0x6230, into `G[0x6b266a]`). SETEFFECT runs up to three parts of the animation, each an effect
chosen by the actor's side, and walks the BTANINIT chain to fill the part's cells (SETEFFECT@0x5c..0x113); ANIME plays
them. BFANINIT's whole-screen animations are drawn by BTLMAIN itself (BTLMAIN@0x7962..0x7c88); a skill names one.

**How a battle starts.** On the field, enemy symbols walk and give chase: FIELD hands SYINIT's arrays to AGERC.DLL's
`_SetScout…` functions (FIELD@0x2e2e..0x2e89). A random encounter fires by EEINIT's chance (FIELD@0x3783..0x37b1). A
fixed battle is chosen by `G[0xbd2bc]`, which map events set; BTL walks the DUINIT chain to fill the battle's cells
(BTL@0x53d..0x586). Before the first move, BTLMAIN runs ARGUE for the battle's exchange id (BTLMAIN@0x323..0x3b7), which
walks AGINIT for the lines.

### ITINIT (items)

Layers: base 452 records, `$1$` 24, `$2$` 62, `$3$` 4, `$4$` 19; ids 1 to 3699 in a capacity of 4,000 (561 items). The
leader is the name `GS[0x44e4b]`. An item's class is 1 to 4 (道具, 武器, 防具, 装飾: INIT2 names them at `GS[0x5271b]`..), and
its kind a number within the class whose name is AFINIT's grid `GS[0x525b8 + 32 × class + kind]` (DRAWTIP@0x57a).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x44e4b]` | 1 | 561 | text | the name (DRAWTIP@0x3de) |
| `GS[0x45deb]` | 4 | 561 | text, columns 0..2 | the description's lines (DRAWTIP@0x3de) |
| `G[0x85d93d]` | 1 | 561 | 10..65240 | list order: the sort key of the item lists (ARENASHOP@0xd3a, INFOIT, RESULT, SELCARD, SETASSETSORT) |
| `G[0x85e8dd]` | 1 | 538 | 1 | listed in the item book (INFO@0x430, INFOIT) |
| `G[0x85f87d]` | 1 | 561 | 1..4 | class (SELITEM@0xba5, DRAWTIP, CASTARM, FELLOWITEM, BTL) |
| `G[0x86081d]` | 1 | 561 | 1..20 | kind within the class (USEITEM@0x22, CALCDAMAGE, SELITEM, SELTREAT, BTLMAIN) |
| `G[0x8617bd]` | 1 | 36 | 1 | read by GAMESTART@0xda7 alone. Not decoded |
| `G[0x86275d]` | 1 | 380 | 1..4 | which of four frames the icon is drawn on (BTLMAIN@0x80f1..0x8122; ARENACAP@0x1e06 and the list drawers) |
| `G[0x8636fd]` | 1 | 70 | 1 | no script reads it |
| `G[0x86469d]` | 5 | 96 | 1..59, columns 0..1 | the characters who may wear it (SETFIT@0xa6, SETUSABLE) |
| `G[0x8694bd]` | 1 | 8 | 2 | a wearer rule tested against `G[0x1c86e9 + character]` (SETFIT@0x10c). Not decoded |
| `G[0x86a45d]` | 1 | 289 | 101..120 | the weapon-mastery skill family needed to wear it (SETFIT@0x143..0x1c5) |
| `G[0x86b3fd]` | 1 | 289 | 1..9 | the level of that family needed (SETFIT@0x143..0x1c5) |
| `G[0x86d33d]` | 1 | 323 | 1..8 | element: CALCREVISE@0x815 puts it on the unit (`G[0xd5e72 + u]`), CALCDAMAGE@0x279 on the attack |
| `G[0x86e2dd]` | 1 | 14 | 25, 30 | read by BTLMAIN@0x262 and the arena (ARENACAP@0x1ab4, ARENAMATCH). Not decoded |
| `G[0x87021d]` | 3 | 274 | 15..510 | the skill family given, one per quality bracket (CALCREVISE@0x64f..0x6dd) |
| `G[0x8730fd]` | 3 | 274 | 1..9 | that skill's level, per bracket (CALCREVISE@0x64f..0x6dd) |
| `G[0x875fdd]` | 1 | 13 | −10..10 | added to the wearer's `G[0xbd322 + u]` (CALCREVISE@0x7f4). Not decoded |
| `G[0x876f7d]` | 7 | 370 | −50..130 | the base stat row (CALCARM@0x29) |
| `G[0x87dcdd]` | 7 | 192 | 3..86 | the most each stat may roll on a new instance (ADDASSET@0x108..0x157) |
| `G[0x884a3d]` | 1 | 40 | 3..1000 | an eighth value CALCARM@0x43 returns beside the row (`G[0x6d10ad]`); the potions' amount |
| `G[0x8859dd]` | 9 | 217 | 2..4000 | growth caps, nine columns (CALCARM@0xb3..0xfc; BTLMAIN@0x80d2 and @0x826a test them for the list's marks) |
| `G[0x88e67d]` | 1 | 335 | 0..8 | read by CASTARM@0x10f4 and SETMATLIST (crafting). Not decoded |
| `G[0x88f61d]` | 1 | 335 | 20..10000 | read by CASTARM@0x10e6 and SETMATLIST (crafting). Not decoded |
| `G[0x8905bd]` | 1 | 17 | 1 | read by SETMATLIST@0x202. Not decoded |
| `G[0x89155d]` | 1 | 17 | 6..14 | read by SETMATLIST@0x234. Not decoded |
| `G[0x8924fd]` | 3 | 437 | 10..80000 | prices, three columns (STUDIOSHOP@0xe40, GUILDSHOP, STUDIOAPPRAISE, DRAWTIP) |
| `G[0x8953dd]` | 1 | 103 | 1050..3600 | the unappraised item's real item id (ADDASSET@0x15f..0x1f6, DRAWTIP@0x106..0x13b, SETFIT@0x5..0x3e) |
| `G[0x89637d]` | 1 | 4 | 8004..8007 | a flag number: BTLMAIN@0x1b62..0x1b95 sets `G[0x17bf + n − 1]` for the item in column 1 of the defender's `G[0x6b69e5]` [3] row |
| `G[0x89731d]` | 1 | 42 | 11..109 | the item's battle animation (BTANINIT2 id), used in place of the card's (BTLMAIN@0x61d3..0x6221: the item in use, or for a 基本 card column 0 of the actor's `G[0x6b69e5]` row) |
| `G[0x8982bd]` | 1 | 561 | picture ids | the icon (BTLMAIN@0x8133..0x8185, RESULT@0x984 and every list drawer) |

CALCARM takes the item and instance in `G[0x6d10a3]` and `G[0x6d10a4]` and returns the row and the eighth value in
`G[0x6d10a5]`..`G[0x6d10ad]`.

### SKINIT (skill families)

Layers: base 119 records, `$1$` 10, `$2$` 27, `$3$` 3, `$4$` 10; ids 2 to 557 in a capacity of 1,000 (169 families),
each with nine levels. The leader is the list order `G[0x899647]`. Each append record first stamps its append's number
in `G[0x89925f]`, a write ahead of the leader that belongs to the record. The level rows `G[0x8a1eff]` are written
through local pointers to the family's row. By id: 2..15 dungeon skills (迷宮), 101..120 weapon masteries, 121..162 the 条件
group (which grant cards), 181..187 resistances, 201..290 特殊, 301..355 指揮, 400..456 attack skills, 501..556 defence
skills.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x89925f]` | 1 | 50 | 1..4 | the append that defined it: BTLMAIN@0x37ca copies its label from that append's sheet (see the picture lists) |
| `G[0x899647]` | 1 | 169 | 10..6140 | list order, the sort key (BTLMAIN@0x1bc, DRAWUNITSTATUS@0xc7f, EMPLOY@0x9d2, INFOEN@0xdd8, INFOSK@0xc07) |
| `G[0x899a2f]` | 1 | 169 | 1 | read by INFO@0x5cd and INFOSK@0xc39 (listed in the book). Not decoded further |
| `G[0x899e17]` | 1 | 169 | 1..5 | kind, named by INIT2's `GS[0x5271f + kind]` (DRAWTIPSK@0x2e2); SETBOOST@0x7a adds up kind 4 across a side |
| `G[0x89a1ff]` | 1 | 169 | 1..8 | group, named by AFINIT's `GS[0x52658 + group]` (DRAWTIPSK@0x2f9; CHECKSS@0xd1, OPENSS) |
| `G[0x89a5e7]` | 1 | 82 | 1..4 | no script reads it |
| `G[0x89a9cf]` | 1 | 79 | 1 | read by CALCCLAN@0x8f, DRAWSKILLLIST@0x173, FELLOWSKILL, SETCHPARAM. Not decoded |
| `G[0x89adb7]` | 1 | 14 | 1 | COMMITSS@0x30 clears the family's fired level when the action missed |
| `G[0x89b19f]` | 1 | 8 | 1 | the family is rolled per action, not per exchange (OPENSS@0x142, CHECKSS@0x8a) |
| `G[0x89b587]` | 9 | 57 | 5..100 | the chance to fire, per level (OPENSS@0xc0, CHECKSS@0x142, DRAWTIPSK) |
| `G[0x89d8af]` | 9 | 11 | −40..300 | a value per level (SETSSBONUS@0x10c; family 209's restores card uses, BTLMAIN@0x1229) |
| `G[0x8a1eff]` | 63 | 47 | −20..60 | a seven-stat row per level, nine levels (SETSSBOOST@0x124, SETSSBONUS) |
| `G[0x8b1517]` | 9 | 155 | 500..10000000 | the cost of each level, columns 1..8 (CASTSKILL@0xc7) |
| `G[0x8b383f]` | 1 | 1 | 8003 | a flag number CLOSESS sets when the skill fires (`G[0x17bf + n − 1]`, CLOSESS@0x145..0x168) |
| `G[0x8b3c27]` | 1 | 58 | 1..128 | its whole-screen animation, a BFANINIT id (BTLMAIN@0x56aa..0x56d2, CLOSESS@0x78, COMMITSS) |
| `G[0x8b400f]` | 1 | 61 | 1..2 | read with a fired skill (BTLMAIN@0x5826, CLOSESS@0x8d, COMMITSS@0x17b). Not decoded per value |
| `G[0x8b43f7]` | 1 | 60 | 10..60 | the order in which fired skills are applied, a sort key (COMMITSS@0x126, CLOSESS@0x38) |
| `G[0x8b47df]` | 1 | 14 | picture ids | a picture (SETSSTEX@0x4a) |
| `GS[0x49c6b]` | 9 | 169 | text | each level's name (DRAWTIPCD@0x4ed, DRAWTIPSK, INFOSK, DRAWSKILLLIST) |
| `GS[0x4bf93]` | 18 | 169 | text | two lines of description per level |

CASTSKILL reads the costs of the family in `G[0x89925d]` (CASTSKILL@0xc7).

### The skills that fire (the SS hook chains)

The SS scripts are hook chains, not tables: each walker calls every nonzero slot of 32, base first, and tests neither
`G[0x903899]` nor a cell of its own, so every layer runs and a later layer's write wins where two write the same cell.
The appends fill their slots in `$n$AUTORUN` (CHECKSS2 in all four, CHECKSS3, PREPARESS and SETSSFLAG in `$2$` only,
REACTSS in `$1$` and `$2$`, SETSSBONUS in all four, SETSSBOOST in `$1$`, `$2$` and `$4$`; CHECKSS1 and CHECKSS4 have no
append slot, and CHECKSS4's base is a bare exit).

| step | caller | walker and chain | what the step and its chain do |
|---|---|---|---|
| OPENSS | BTLMAIN@0x1781 | PREPARESS `G[0x903b1a]` (OPENSS@0x343..0x378) | rolls each family of both units against its chance (`G[0x903c7c]` forces every roll to 0); PREPARESS cancels rolled families whose limits fail (counts in `G[0x6c2ef7]`, the card's group and uses: PREPARESS@0x0..0xc5) |
| CHECKSS | CALCDAMAGE@0x568 | CHECKSS1..4 `G[0x903b3a]` as [4][32] (CHECKSS@0x289..0x2e6) | clears a fired family whose condition fails: CHECKSS1 the cover unit and attacker tests (CHECKSS1@0x0..0x43), CHECKSS2 the race slayers 401..416 unless the defender's race matches (CHECKSS2@0x0..0x50) |
| CALCSS | CALCDAMAGE@0x56b | SETSSBONUS `G[0x903bba]` | clears the bonus cells `G[0x6b15ba]` [10] and adds the fired families' values and rows to the action's power row `G[0x6b15ac]` [7] |
| COMMITSS | BTLMAIN@0x17f8 | SETSSFLAG `G[0x903bda]` | records states the fired skills leave; keeps the highest fired family in `G[0x6a4a58]` and its animation for the defender (`G[0x6a5228 + defender]`) |
| CLOSESS | BTLMAIN@0x1ba2 | REACTSS `G[0x903bfa]` | after the action: animations for the actor, counters `G[0x6c2ef7]` [50][1000]; family 206 takes back a spent card use (REACTSS@0x0..0x7b) |
| SETBOOST | BTLMAIN@0x308, @0x2210 | SETSSBOOST `G[0x903c1a]` (SETBOOST@0x168..0x19d) | builds each side's levels `G[0x6b584d]` [3][1000] (kind 4 summed, other kinds the highest, capped at 9: SETBOOST@0x0..0x15d); SETSSBOOST turns families 206..260 into the units' stat boosts `G[0x6b6887]` [50][7] |

The fired levels live in `G[0x6a3ab8]` [2][1000] (attacker, defender), the per-action families in `G[0x6a4288]`
[2][1000], the units in the exchange in `G[0x6b6405]` and `G[0x6b6406]`, the cover unit in `G[0x6b15c9]`, and each
battle unit's skill levels in `G[0x6b6ba7]` [50][1000]. All lie above the saved prefix. DRAWTIPCD@0x1b9..0x212 adds
three per-unit rows, `G[0x6b65cb]`, `G[0x6b6887]` and `G[0x6b6729]`, to a card's power for its tip.

### CDINIT (cards: the battle's actions)

Layers: base 485 records, `$1$` 28, `$2$` 161, `$3$` 7, `$4$` 30; ids 1 to 983 in a capacity of 1,000 (711 cards). The
leader is the name `GS[0x505e3]`. Cards 1 and 2 are 防御 and 逃亡; the basic attacks follow. A card's kind is named by
AFINIT's `GS[0x52698 + kind]` (基本 is kind 7) and its effect group by `GS[0x52678 + group]` (DRAWTIPCD@0x534; 回復 is group
3).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `GS[0x505e3]` | 1 | 711 | text | the name (DRAWTIPCD@0x3e1) |
| `GS[0x509cb]` | 2 | 711 | text | two lines of description (DRAWTIPCD@0x460) |
| `G[0x8b4bc8]` | 1 | 711 | 10..9180 | list order, the sort key (SETDECK@0xda, SELCARD@0xa9b, INFOCD@0xbea, SETCARDLIST@0x5d) |
| `G[0x8b4fb0]` | 1 | 703 | 1 | listed in the card book, whose known flags are the shared profile's `G[0xe0c4b + card]` (INFOCD@0xc1c..0xc31; INFO@0x54a) |
| `G[0x8b5398]` | 1 | 711 | 1..7 | kind: a 基本 (7) card takes the weapon's animation (BTLMAIN@0x61e7) and the tip shows the unit's `G[0x6d0665]` as its element (DRAWTIPCD@0x122..0x13e); SELACT, CALCDAMAGE, `$2$CHECKSS2` |
| `G[0x8b5780]` | 1 | 711 | 1..7 | effect group: 回復 (3) heals (CALCDAMAGE@0xaa..0xcd), group 1 gets a one-cell area (SETBOUND@0x5..0x2e) |
| `G[0x8b5f50]` | 1 | 311 | 1 | INFOCD@0xc34 files it under its fifth heading. Not decoded further |
| `G[0x8b6338]` | 1 | 567 | 1 | ranged (間接) rather than melee (近接) (DRAWTIPCD@0x509..0x524; CHECKSS2, RTN006, DRAWTIP) |
| `G[0x8b6720]` | 1 | 709 | 1..5 | which side's field it targets, with the actor's side `G[0x6d072d]` (SETBOUND@0x49..0x101; BTLMAIN@0x1b23, RTN, SELTARGET). Not decoded per value |
| `G[0x8b6b08]` | 1 | 681 | 1..8 | element (CALCDAMAGE@0x243 into `G[0x6b15aa]`; its icon, DRAWTIPCD@0xe5, @0x69e) |
| `G[0x8b6ef0]` | 1 | 709 | 1..5 | the target area's width in cells (SETBOUND@0x31, DRAWTIPCD@0x544..0x680) |
| `G[0x8b72d8]` | 1 | 709 | 1..5 | the target area's depth in cells (SETBOUND@0x3d, DRAWTIPCD@0x62b) |
| `G[0x8b76c0]` | 1 | 705 | −3..120 | the wait: BTLMAIN@0x167b adds the unit's `G[0x6b6567]` into `G[0x6a3a80]`; RTN064@0x5 sorts on it |
| `G[0x8d5350]` | 7 | 625 | −50..780, columns 1..6 | the power row in the stat order (CALCDAMAGE@0x25b..0x26b into `G[0x6b15ac]`, DRAWTIPCD@0xfd) |
| `G[0x8d6ea8]` | 1 | 32 | 5..9999 | a 回復 card's amount (CALCDAMAGE@0xbf; FELLOWCARD@0x10c7) |
| `G[0x8d7290]` | 1 | 155 | 121..162 | the skill family that grants the card (CHECKCARD@0x3a, DRAWTIPCD@0x4a4) |
| `G[0x8d7678]` | 9 | 155 | 1..34 | its uses at each level of that family (CHECKCARD@0x89..0xb4, DRAWTIPCD@0x4db) |
| `G[0x8d99a0]` | 1 | 4 | 1..53 | a battle state `G[0x6b163f + n]` the card needs (RTN@0x517, SELACT@0xfe6). Not decoded |
| `G[0x8d9d88]` | 1 | 707 | 11..518 | its battle animation, a BTANINIT2 id (BTLMAIN@0x6229) |
| `G[0x8da170]` | 1 | 226 | picture ids | a picture (INFOCD@0x10cc..0x10e8; BTLMAIN@0x5d88) |
| `G[0x8da558]` | 1 | 711 | picture ids | a picture SELACT draws for each card offered (SELACT@0x173a) |
| `G[0x8da940]` | 1 | 149 | picture ids | a picture (SELACT@0x149f) |
| `G[0x8dad28]` | 1 | 226 | picture ids | a picture (BTLMAIN@0x410e) |

Picture ids at or above `0x1000000` carry an append's number in the top byte, as BTANINIT's `0x10001d4` does; they are
not resolved here against the asset index.

### AFINIT (kind grids and element affinity)

Base layer, and the appends add weapon kinds 13 to 20 (two from `$1$`, four from `$2$`, one each from `$3$` and `$4$`).
It holds grids by class and kind rather than records, and a few short name lists.

| array | cells | values | holds |
|---|---|---|---|
| `GS[0x525b8]` | [5][32] | text | the kind names by class: 1 items (kinds 1..18), 2 weapons (1..20), 3 armour (1..3), 4 accessories (1..7) (DRAWTIP@0x57a) |
| `GS[0x52658]` | 1..8 | text | the skill groups' names (DRAWTIPSK@0x2f9) |
| `GS[0x52678]` | 1..7 | text | the card effect groups' names (DRAWTIPCD@0x534) |
| `GS[0x52698]` | 1..7 | text | the card kinds' names; no script reads them by this base |
| `GS[0x526a2]` | 1..16 | text | the races' names |
| `G[0x8dc1e0]` | 1..16 | 1..16 | a number per race (BTLMAIN@0x3b32, DRAWSTATUS@0x1f0, ARENAMATCH@0x1aba, INFOEN@0x1636). Not decoded |
| `G[0x8dc0a0]` | [5][32] | cards | the card a kind acts with: weapons and item kinds name cards, shields and boots too (DRAWTIP@0x534..0x571, SELCARD@0x10f1, SELITEM@0xd35, RTN@0x598, FELLOWLOGIC@0x1558) |
| `G[0x8dc140]` | [5][32] | 1..3 | item kinds' use bits: bit 0 usable from the menu (SELITEM@0xc51), bit 1 in battle (SELCARD@0xb5a); the list drawers mark a usable item (BTLMAIN@0x8232) |
| `G[0x8dbffe]` | [9][9] | −50..50 | element affinity: `[defender's element][attack element]` is added to 100 % (CALCDAMAGE@0x6bd..0x6e8, RTN011@0x77) |
| `G[0x8dc04f]` | [9][9] | −20..15 | a crafting grid by two elements (CASTARM@0x1197, @0x11e1). Not decoded |

AFINIT also writes `GS[0x526b6]`.. and `G[0x8dc1f4]`.., nine entries FIELD reads (FIELD@0x5a8a, @0x6573); they are
not decoded ("What is not decoded").

### INIT2's battle constants

INIT2 itself writes `battle_stat_limits` and the item classes' and the skill kinds' names (`INIT2@0x91`..`0xc3`; "INIT2
(the boot driver)" in "Boot" above).

### BTANINIT2 (battle animations)

Layers: base 137 records, `$1$` 5, `$3$` 2, `$4$` 2 (`$2$` writes nothing); ids 1 to 518 in a capacity of 1,000 (146
animations). The leader is the effect row `G[0x6b266e]` (stride 6). An animation has up to three parts; each part names
an effect for each side of the actor and a start time.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x6b266e]` | 6 | 146 | effect ids 1..515 | part p's effect in column 2p + s, s = 1 when the actor's side `G[0x6b643b]` is at most 1 (SETEFFECT@0x5c..0xb4) |
| `G[0x6b3dde]` | 3 | 126 | 100..1300 | each part's start time in ms (ANIME@0x229, @0x28c, @0x381) |

Part 0 and 1 are common; only three animations have a third part. BTLMAIN sets the animation in play `G[0x6b266a]`
(BTLMAIN@0x620c..0x6230): the item's `G[0x89731d]` when the action uses one, else the card's `G[0x8d9d88]`.

### BTANINIT (an effect's parts; chain)

On demand: SETEFFECT walks `G[0x903a7a]` for each part (SETEFFECT@0xc2..0x116), the effect in `G[0x6b2668]` and the part
in `G[0x6b2669]`. A branch tests the effect id and writes the part's cells; the walk tests no `G[0x903899]` but stops
once the part's picture `G[0x6b4996 + part]` is set (SETEFFECT@0xd8..0xf4), so an earlier layer wins. Branches: base 130
(effects 1 to 515), `$1$` 8 (114 to 319), `$3$` 4, `$4$` 4; `$2$` is a bare exit. SETEFFECT clears all the cells first
(SETEFFECT@0x0..0x57). It writes nothing below the saved prefix.

| array | cells | holds |
|---|---|---|
| `G[0x6b4996]` | [4] | the part's picture or movie (ANIME@0x78, @0x27e) |
| `G[0x6b499a]` | [4] | nonzero a picture (set-texture, ANIME@0x1bd..0x21b), 0 a movie played to a surface (ANIME@0x260..0x2b5) |
| `G[0x6b499e]` | [4] | a blend mode (gfx-draw-color, ANIME@0x2ba..0x2d6) |
| `G[0x6b49a2]`, `G[0x6b49a6]` | [4] each | width and height (ANIME@0x116..0x132) |
| `G[0x6b49aa]`, `G[0x6b49ae]` | [4] each | the horizontal and vertical scale (ANIME@0x179..0x1a8) |
| `G[0x6b49b2]`, `G[0x6b49ba]`, `G[0x6b49be]` | [4] each | columns, frame count and duration of the cell animation (animate-gfx-srcrect-target, ANIME@0x23b..0x250) |
| `G[0x6b49b6]` | [4] | written by six branches; no script but SETEFFECT reads it |
| `G[0x6b49c2]` | [4] | ANIME@0x86 branches on it. Not decoded |
| `G[0x6b49c6]`, `G[0x6b49ca]` | [4] each | horizontal and vertical offsets (ANIME@0xe2..0xfc) |
| `G[0x6b49ce]`, `G[0x6b49d2]` | [4] each | a sound effect and its delay (ANIME@0x359..0x3a1) |
| `G[0x6b49d6]` | [4][3] | read by ANIME@0x4e0; no layer writes it |

### BFANINIT (whole-screen battle animations)

Layers: base 29 records (ids 1 to 8, 111 to 128, 151 to 154; `$1$` to `$4$` are bare exits); capacity 200. The leader is
the picture `G[0x6b49e3]`. BTLMAIN draws the one in `G[0x6b49e2]`, which it sets from a fired skill's `G[0x8b3c27]`
(BTLMAIN@0x56d2) or to fixed ids (@0x3338, @0x6b10, @0x6b76, @0x6ba4, @0x8012).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x6b49e3]` | 1 | 29 | picture ids | the picture (BTLMAIN@0x7969, @0x79be) |
| `G[0x6b4aab]` | 1 | 29 | 2 | 1 or 2 a picture, otherwise a movie (BTLMAIN@0x79a9..0x7a4d) |
| `G[0x6b4b73]` | 1 | 26 | 1 | a blend mode (BTLMAIN@0x7c44..0x7c59) |
| `G[0x6b4c3b]`, `G[0x6b4d03]` | 1 | 29 | 56..280 | width and height (BTLMAIN@0x7a11, @0x7af4..0x7b25) |
| `G[0x6b4dcb]`, `G[0x6b4e93]` | 1 | 29 | −50..70 | horizontal and vertical scale in %, 100 when 0 (BTLMAIN@0x7bb1..0x7c0b) |
| `G[0x6b4f5b]`, `G[0x6b50eb]`, `G[0x6b51b3]` | 1 | 29 | 2..8, 9..16, 500 | columns, frame count and duration (BTLMAIN@0x7c22..0x7c37) |
| `G[0x6b5023]` | 1 | 29 | 2..8 | no script reads it |
| `G[0x6b527b]` | 1 | 8 | 1 | 1: placed by its bottom centre, else by its centre (BTLMAIN@0x7ad8..0x7b8d) |
| `G[0x6b5343]`, `G[0x6b540b]` | 1 | 29 | 0, −20 | horizontal and vertical offsets (BTLMAIN@0x7ab2, @0x7ac5): 0 for every record but one vertical −20 |
| `G[0x6b54d3]`, `G[0x6b559b]` | 1 | 19 | sounds | a sound effect and its delay (BTLMAIN@0x7a52..0x7aa4); no delay is written |

### EEINIT (encounter chance)

Base layer only, five constant rows: `G[0x3df5ce]` [5][10], 36 nonzero cells of 1 to 50. FIELD picks the row from a
counter of its own, `local 0x57a` (below 10, 20, 40, 70, else row 4: FIELD@0x36be..0x3716), and the column from
`G[0x21e23e + G[0xd15a]]`, or else `G[0x296bcb + G[0xd151]]`, plus `G[0xd170]`, clamped to 0..9 (FIELD@0x371b..0x377e;
column 0 while `G[0xd16f]` is set). An encounter fires when a roll of 0 to 99 is below the cell (FIELD@0x3783..0x37b1).
What `local 0x57a` counts is not decoded.

### SYINIT (enemy symbols on the field)

Layers: base 77 records, `$1$` 5, `$2$` 2, `$4$` 2 (`$3$` writes nothing); ids 1 to 99 in a capacity of 100. The leader
is the picture `G[0x3df60a]`. FIELD hands each array whole to AGERC.DLL (FIELD@0x2e2e..0x2e89, functions bound at
FIELD@0x58..0x7b), so the scripts index only the picture and the option; the map events read the picture for the symbols
the map places (`G[0x3df60a + G[0x778cd + k]]`, MPEV132@0x915, MP011@0x1141 and others).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x3df60a]` | 1 | 86 | picture ids | the symbol's picture (MPEV132@0x915, MP703@0xdb7) |
| `G[0x3df66e]` | 2 | 70 | 100..1000 | `_SetScoutSight`: two sight values (FIELD@0x2e2e) |
| `G[0x3df736]` | 1 | 72 | 1..2 | `_SetScoutType` (FIELD@0x2e3b) |
| `G[0x3df79a]` | 1 | 61 | 1..15 | `_SetScoutOption` (FIELD@0x2e48); DRAWFIELD@0x16a4 reads it too |
| `G[0x3df7fe]` | 1 | 28 | 300..3000 | `_SetScoutTrackWait` (FIELD@0x2e55) |
| `G[0x3df862]` | 1 | 86 | 1..10 | `_SetScoutMv` (FIELD@0x2e62) |
| `G[0x3df8c6]` | 1 | 86 | 1..7 | `_SetScoutMvType` (FIELD@0x2e6f) |
| `G[0x3df92a]` | 1 | 32 | 200..8000 | `_SetScoutMvWait` (FIELD@0x2e7c) |
| `G[0x3df98e]` | 1 | 3 | 1 | `_SetScoutWallThrough` (FIELD@0x2e89) |

What AGERC.DLL makes of each value is not decoded (the names are the exports' own). The map's symbol slots `G[0x778cd]`
[10], which FIELD passes to `_SetSymScout` (FIELD@0x2ee4), lie below the saved prefix.

### DUINIT (fixed battles; chain)

On demand: BTL walks every nonzero slot of `G[0x9039fa]`, with no stop test (BTL@0x55d..0x583), when the fixed battle
`G[0xbd2bc]` is nonzero, after clearing `G[0xbd2af]`..`G[0xbd2b3]` and `G[0xbd2b4]` (BTL@0x53d..0x586). Map events set
`G[0xbd2bc]` (`$1$MPEV905`, `$2$MPEV502` and others). Branches by battle id: base 101 (1 to 104), `$1$` 10 (201 to 210),
`$2$` 18 (221 to 238), `$3$` 1 (241), `$4$` 7 (251 to 257); no id has two branches. A random battle fills the same cells
from other tables (BTL@0x4b6..0x51b).

| cell | written by | holds |
|---|---|---|
| `GS[0x426d5]` | every branch | the battle's place name |
| `G[0xbd2af]` [5] | every branch (row 1 once) | the enemy party of each row (BTLMAIN@0x3cf; rows are taken in turn while nonzero) |
| `G[0xbd2b4]` | 131 of 137 | the pack: BTLMAIN@0x432..0x439 copies it into PAINIT's selector `G[0x2fff2a]` |
| `G[0x6b16ab]` | every branch | battle flags (BTL@0x535 sets bit 6). Not decoded per bit |
| `G[0x6b17b3]` [5][2] | 59 | the exchange ids ARGUE plays for a row, at two moments (BTLMAIN@0x323, @0x3a7) |
| `G[0x6b17bd]` [5] | 136 | the row's music: BTLMAIN@0x2ab..0x2cd copies it to `G[0x1a1386]` and plays the track |
| `G[0x6b17c2]` [5] | every branch | the row's background picture (BTLMAIN@0x3970..0x3985) |
| `G[0x6b17c7]`, `G[0x6b17c8]` | 33 | a weather effect and its count (snow, leaves: BTLMAIN@0x3823..0x38f1) |
| `G[0x6b17c9]`, `G[0x6b17ca]` | 29 | the weather's two pictures (BTLMAIN@0x385a..0x3868) |
| `G[0x6b16ad]` | 14 | a guest who joins (CHECKSALLY@0xf..0x20 calls SETGUEST) |
| `G[0x6b16a3]`..`G[0x6b16aa]` | a few | a battle condition BTLMAIN tests (BTLMAIN@0x26a0..0x2762). Not decoded |

DUINIT writes three cells below the saved prefix: `G[0xbd2af]`, `G[0xbd2b0]` and `G[0xbd2b4]`.

### AGINIT (the exchange before a battle; chain)

On demand: ARGUE, called by BTLMAIN with the exchange id in `G[0x3df600]`, plays it once: a nonzero `G[0xe2f73 + id]`
(saved) skips it (ARGUE@0x0..0x13), and ARGUE sets it at the end (ARGUE@0x1b5..0x1bc). ARGUE sets up three text boxes,
then for each step `G[0x3df601]` = 0, 1, … walks `G[0x903a1a]` while the state `G[0x3df602]` is 0 (its own stop test,
not `G[0x903899]`: ARGUE@0x108..0x13c; the whole loop ARGUE@0xea..0x18d), so for a step the first layer that shows a
line wins. A branch tests the id and the step, sets the speaker's cells and calls SETARGUE, then shows the speaker's
lines (two `show-text` lines in the branches read) and sets bit 0. SETARGUE sets bit 1 when the box `G[0x3df608]` is 0
(no more lines, SETARGUE@0x0..0xe) and bit 2 when a character `G[0x3df603]` is named and its state `G[0x11de7d + c] & 7`
is not 3 (SETARGUE@0x16..0x40); ARGUE then waits for a click on bit 0, moves to the next step on bit 2 or while bit 1 is
clear, and ends on bit 1. Branches by id: base 64 (1 to 62, 71, 72), `$1$` 8 (63 to 70), `$2$` 18 (73 to 90), `$3$` 1
(91), `$4$` 5 (92 to 96); no id has two. AGINIT writes nothing below the saved prefix.

| cell | holds |
|---|---|
| `G[0x3df600]` | the exchange id (BTLMAIN@0x32e from `G[0x6b17b3]`) |
| `G[0x3df601]` | the step |
| `G[0x3df602]` | the state bits above |
| `G[0x3df603]` | a character whose state must be 3 for the line to play (SETARGUE@0x16..0x40) |
| `G[0x3df604]`, `G[0x3df605]` | the speaker, written to the text history (SETARGUE@0x33a..0x346); SETARGUE@0x36d reads the speaker's `G[0x1c86e9]` |
| `G[0x3df606]` | the face picture (SETARGUE@0x1d9..0x1ee) |
| `G[0x3df607]` | SETARGUE@0x3d8 branches on it. Not decoded |
| `G[0x3df608]` | the box, 1 to 3; 0 ends the exchange |

### The appends' picture lists

`G[0x903c3a]` and `G[0x903c5a]` are 32-slot lists that only `$n$AUTORUN` fills, slot n with `$n$SO053.AGF` and
`$n$SO046.AGF` (`$1$AUTORUN@0x10b`, `@0x110`; `$2$AUTORUN@0x11a`, `@0x11f`; `$3$AUTORUN@0x101`, `@0x106`;
`$4$AUTORUN@0x106`, `@0x10b`). For each slot, BTLMAIN loads the sheet and copies the label of every family 301 to 600
whose `G[0x89925f]` is that slot, a 190 × 32 cell in columns of 30 (BTLMAIN@0x378a..0x381a). READBOARD reads the second
list the same way (READBOARD@0x2b..0x47).

### What is saved

None of the boot tables: they lie above the saved prefix, and INIT2 rebuilds them on every boot and load. Nor do the
chain tables' battle cells, the SS working cells or the card checks (`G[0x1d1880]`, `G[0x1d1c68]`, `G[0x1d2050]`, which
CHECKCARD rebuilds on demand). A save keeps these cells below the prefix:

- **Item instances**, 10,000 of them: the item `G[0xe63dd + i]`, flags `G[0xe8aed + i]`, list order `G[0xeb1fd + i]`,
  `G[0xed90d + i]` (not decoded), the rolled bonus row `G[0xf001d + 7i + k]`, growth in hundredths
  `G[0x10118d + 9i + k]` and quality `G[0x11982d + i]`. ADDASSET also sets the item's known flag `G[0x11cedd + item]`
  and the shared profile's `G[0xdd1b3 + item]` (ADDASSET@0x1c9..0x1f6). A unit's equipped instances are
  `G[0xd5d46 + 3u + slot]`.
- **What CALCREVISE writes for each unit**: the stats `G[0xbd386 + 7u + k]` and their base `G[0x16c9e0 + 7u + k]`, the
  skill levels `G[0xbd6a6 + 1000u + family]`, `G[0xbd322 + u]`, `G[0xbd642 + u]` and the element `G[0xd5e72 + u]`. A
  load keeps them as saved; CALCREVISE rebuilds them whenever equipment or skills change.
- **Card uses spent**, `G[0x1507dd + 1000c + card]` for character c: BTLMAIN, SELACT and USEITEM spend them,
  BTLMAIN@0x1205..0x126a and REACTSS@0x65..0x7b give some back, RECOVER@0x1..0x8 clears them all. The units' three
  extra cards `G[0x136f45 + 3u + k]` (CHECKCARD@0x178).
- **Flags the battle sets** in the event flags `G[0x17bf + n − 1]`: an item's `G[0x89637d]` and a skill's `G[0x8b383f]`.
- **The fixed battle** `G[0xbd2bc]` and what DUINIT and BTL write for it (`G[0xbd2af]`..`G[0xbd2b3]`, `G[0xbd2b4]`): BTL
  clears and refills them for each battle.
- **The exchanges played**, `G[0xe2f73 + id]`, so each plays once.
- **The map's symbol slots** `G[0x778cd]` [10] and the encounter modifiers `G[0xd16f]` and `G[0xd170]`.

## The labyrinths and the town map: floors, objects, mobs and encounters

The field is one walking screen for the town of グラセスタ and for the labyrinths under it. Its unit is the **place**
(FLINIT2, ids 1..182, capacity 200), a town district or a labyrinth floor, held in `field_current_place`
`G[0xa9963]`; a place holds one or more **maps** (MPINIT, ids 11..921, capacity 1000), held in `field_current_map`
`G[0xd151]`. A map is drawn from up to 100 pictures of 1000 by 1000 pixels laid on pixel coordinates from the map's
origin; the leader's position `G[0xd154]`, `G[0xd156]` is in the same pixels. Twelve tables and four hook chains serve
it: FLINIT2 and MPINIT describe places and maps; ATINIT a place's minimap; FLINIT (a chain) a place's object slots,
OBINIT and OBINIT2 the object kinds they hold and DIINIT what digging finds; LAINIT the land kinds under the leader;
MZINIT (a chain) the fixed parts of generated mazes; COINIT (a chain) the leader's field sprites; MBINIT and MSINIT the
people standing on the maps (mobs); ENINIT (a chain) the encounter lists; AMINIT the world map's areas. Every boot
table lies above the saved prefix; the chain tables do too. What a save keeps is the field's own state below the
prefix, listed in "What is saved".

**Entering a map.** The scene loop runs FIELD in mode 3 (`SYSTEM4@0x755`) and ALLMAP, the world map, in mode 6
(`SYSTEM4@0x791`); MENU's 迷宮 command opens DUNGEON, the labyrinth overview (`MENU@0x9c`). A move names a destination
map `G[0xd152]`, place `G[0xa9965]` and position `G[0xd155]`, `G[0xd157]`; FIELD copies them into the current cells
(`FIELD@0x216`..`0x22a`), marks the place visited (`G[0xdb44]`, `FIELD@0x24c`..`0x296`), seeds the minimap's revealed
pieces from ATINIT on a first visit (`FIELD@0x26f`..`0x28f`), runs CHECKMOB when the map or the place changed
(`FIELD@0x2ba`..`0x2db`), sets the location label `GS[0x10fd0]` from the map's name, else the place's full name,
else its short name (`FIELD@0x2de`..`0x32d`), and walks the SCJUMP chain for the place (`FIELD@0x34e`..). It then
runs SETFLOOROBJ, which fills FLINIT's slots for the place (`FIELD@0x560`), copies them into the saved object state
(`FIELD@0x6f3`..`0x7b8`), and runs SETMAPDATA (`FIELD@0x5df`): SETMAPDATA runs SETFLOOROBJ again when `G[0x1d5c27]` is
not 0 (`SETMAPDATA@0x0`..`0x7`), clears the map's geometry arrays `G[0x1d6027]`..`G[0x21db35]` when `field_mode` is 0
or `G[0x1d5c27]` is not 0 (`SETMAPDATA@0xa`..`0xb2`), copies six MPINIT cells into the drawing state, one of them
the never-written `G[0x29833b]` (`SETMAPDATA@0xec`..`0x12f`), and calls the map's own script MP### from MPINIT, or
SETMAZE when the map has none (`SETMAPDATA@0x139`..`0x154`). The MP### script writes the walls, event shapes,
symbols and objects of the map into those arrays (`MP011@0x0`..); SETMAZE builds them from a generated maze. FIELD
then hands the geometry to AGERC (`FIELD@0x2d92`..`0x2f18`), loads the map's pictures with SETMAPTEX and the maze
floor with SETFLOORTEX (`FIELD@0x5734`, `0x5737`), and picks the BGM: the map's for the column `G[0xd172]`, else the
place's (`FIELD@0xc3e`..`0xc88`).

**Walking.** Every step FIELD asks AGERC's `_GetLand` for the land kind under the leader into `field_land_kind`
`G[0xd15a]` (`FIELD@0x3808`) and applies LAINIT's row for it: footstep sound, sprite set, speed, drift, damage and
encounter rate (see LAINIT). An object or event shape hit runs OBJACT for an FLINIT slot (`FIELD@0x29bd`) or MAZEACT for
a maze exit (`FIELD@0x29e9`); the map's event script MPEV### (MPINIT's `map_event_scripts`, `FIELD@0x29ce`..`0x29dc`)
handles the rest. DRAWMINIMAP draws the minimap (`FIELD@0x2a48`).

**Encounters.** The map's encounter group for the column `G[0xd171]` (MPINIT's `map_encounter_groups`), or a symbol
enemy's own group, goes into `encounter_group_selector` `G[0x2ffb7b]` (`FIELD@0x32cb`..`0x3355`, `0x4963`); SETENC walks
the ENINIT chain to fill the group's patterns (`FIELD@0x498b`), FIELD draws one by weight and copies its five enemies
and its level into the battle setup `G[0xbd2af]`.. (`FIELD@0x499d`..`0x4a82`), and BTLMAIN's SETEN draws the enemies'
level from the map's or the place's base level and spread (`SETEN@0x139`..`0x234`).

**Reloading.** A load restores the field's saved state and INIT2 rebuilds the map at once when the game was in the
field: if `G[0x53fe]` and `field_active` `G[0xd15d]` are both set (`INIT2@0x467`, `0x46e`) it places the camera
(`INIT2@0x475`, label_879: the fixed camera `G[0xd168]`, `G[0xd169]` when `G[0xd166]` bit 0 is set, else the leader's
position less 800 and 450, `INIT2@0x879`..`0x89b`), sets `G[0xd165]` (`INIT2@0x478`), reruns SETMAPDATA, SETMAPTEX,
SETFLOORTEX and SETSSTEX (`INIT2@0x47d`..`0x486`), erases the picture slots and runs preloaded slot 0x1f
(`INIT2@0x489`, `0x48e`), copies the facing `G[0xd158]` into `G[0xd159]` and the land kind `G[0xd15a]` into
`G[0xd15b]` (`INIT2@0x491`, `0x496`) and draws the leader (`INIT2@0x49b`). So a map's geometry, a maze's walls and
every table here come from the current scripts after a load; only the state below the prefix comes from the save.

### FLINIT2 (the places)

Leader `GS[0x110fd]`, capacity 200. 120 places, ids 1 to 182: 97 by the base table (1..9, 12..23, 25..75, 78..102),
23 by `$2$FLINIT2` (103..110, 112..125, 182); `$1$`, `$3$` and `$4$FLINIT2` write nothing. All 21 arrays lie on the
grid, from `GS[0x110fd]` and `G[0x28b0d3]` to `G[0x28cdbb]`. Indexed by `G[0xa9963]` (the current place) or by
DUNGEON's place under the cursor.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x110fd]` | 1 |  | 120 | 鎮守府迎撃広場 … | `place_names`: the short name; the location label's last choice (`FIELD@0x326`), DUNGEON (`DUNGEON@0x32e1`), DRAWBILL (`DRAWBILL@0xdb`) |
| `G[0x28b0d3]` | 1 |  | 120 | 1..3 (1×29, 2×59, 3×32) | `place_kinds`: 3 is a generated maze: SETFLOORTEX sets the maze floor only then (`SETFLOORTEX@0x0`..`0x3e`), DUNGEON shows view mode 2 (`DUNGEON@0x18d`..`0x1a2`); FIELD reads it on entry (`FIELD@0x10b`, `0x119`, `0x34e`). 1 and 2: Not decoded |
| `G[0x28b19b]` | 1 |  | 10 | 1 | `place_delivery_flags`: 1 makes FIELD run DELIVERY on entry (`FIELD@0x162a`..`0x1644`) |
| `G[0x28b263]` | 1 |  | 90 | 1 | `place_contract_flags`: CHECKCONTRACT tests it with bit 1 of the saved `G[0xdf2c][place]` (`CHECKCONTRACT@0x25`..`0x41`); Not decoded |
| `G[0x28b32b]` | 1 |  | 119 | −47..13 | `place_overview_x`: DUNGEON's layout of the overview (28 reads, `DUNGEON@0x64b`..) |
| `G[0x28b3f3]` | 1 |  | 119 | 1..31 | `place_overview_y`: the same (49 reads, `DUNGEON@0x606`..) |
| `G[0x28b4bb]` | 1 |  | 119 | 3, 4 | `place_overview_sizes`: the same (20 reads, `DUNGEON@0x60d`..) |
| `G[0x28b583]` | 6 | 0..2 | 114 | place ids 1..125 | `place_links`: up to six places linked to this one in the overview (`DUNGEON@0x3036`..`0x3048`) |
| `G[0x28ba33]` | 1 |  | 86 | flags 33..8627 | `place_required_flags`: flag v (`G[0x17bf + v − 1]`) must be 1 for DUNGEON to show the place (`DUNGEON@0x1ef1`..`0x1f22`) and for a maze exit to it to open (`SETMAZE@0xf3e`..`0xf6f`) |
| `G[0x28bafb]` | 1 |  | 15 | flags 7012, 7016 | `place_forbidding_flags`: flag v set hides the place (`DUNGEON@0x1f23`..`0x1f54`, `SETMAZE@0xf70`..`0xfa1`) |
| `G[0x28bbc3]` | 3 | 0..2 | 21 | places 54..125 | `place_maze_exit_places`: the place behind maze exit k (`MAZEACT@0x30`..`0x6f`); SETMAZE takes the exit leading back to the previous place as the entrance (`SETMAZE@0x58`..`0xab`) |
| `G[0x28be1b]` | 3 | 0..2 | 17 | maps 218..571 | `place_maze_exit_maps`: the map behind exit k when it names no place (`MAZEACT@0xe2`..`0xf9`); the entrance test also compares the previous map (`SETMAZE@0x78`..`0x91`) |
| `G[0x28c073]` | 3 | 0..2 | 17 | 130..4440 | `place_maze_exit_x`: arrival x from that map's origin (`MAZEACT@0xfe`..`0x110`) |
| `G[0x28c2cb]` | 3 | 0..2 | 17 | 270..3925 | `place_maze_exit_y`: arrival y (`MAZEACT@0x117`..`0x129`) |
| `G[0x28c523]` | 3 | 0..2 | 17 | 2..7 | `place_maze_exit_facings`: arrival facing, into `G[0xd159]` (`MAZEACT@0x130`..`0x13b`) |
| `G[0x28c77b]` | 1 |  | 119 | FT###.AGF | `place_pictures`: DUNGEON's picture of the place (`DUNGEON@0x2f7c`, `0x2fde`) |
| `G[0x28c843]` | 1 |  | 31 | MU###.AGF | `place_maze_floor_pictures`: a maze's floor picture, MU000 (`0x54b3`) when 0 (`SETFLOORTEX@0x15`..`0x3e`) |
| `G[0x28c90b]` | 1 |  | 31 | MPB###.AGF | `place_battle_backgrounds`: BTLMAIN's background (`BTLMAIN@0x39aa`, `0x39b8`) |
| `G[0x28c9d3]` | 3 | 0..2 | 31 | BGM ids | `place_bgm`: the place's BGM for column `G[0xd172]` when the map has none (`FIELD@0xc63`..`0xc80`; MP### scripts that switch the column, `MP211@0x1dc8`) |
| `G[0x28cc2b]` | 1 |  | 31 | 8..100 | `place_enemy_levels`: SETEN's base enemy level when the map has none (`SETEN@0x162`) |
| `G[0x28ccf3]` | 1 |  | 31 | 2 | `place_enemy_level_spreads`: SETEN adds a random −v..+v to the level (`SETEN@0x16e`, `0x1c7`..`0x1e8`) |

MPINIT writes a twenty-second place array, the full names `GS[0x11035]` (see MPINIT).

Not every place has a FLINIT2 record, and not every record has a map. The places MPINIT's maps name in
`map_place_ids` are 120 too, the same 120 that get a full name, but 32 of them (131..147, 151..158, 161..164, 171,
172, 181) have no FLINIT2 record: no short name, kind, BGM or enemy level of their own. The 32 FLINIT2 places that no
map names are exactly its kind-3 places, the generated mazes (40, 54, 55, 67, 68, 78, 79, 81, 82, 84, 88, 89, 91, 92,
94, 98, 100, 101, 112..125). A maze has no map of its own: a maze exit that names a place moves to it on map 0
(`MAZEACT@0xa8`..`0xb7`), MPINIT writes no map 0, so SETMAPDATA finds no MP### script and runs SETMAZE
(`SETMAPDATA@0x139`..`0x154`). An exit that names no place leaves the maze for its map instead (`MAZEACT@0xbf`..).

### MPINIT (the maps)

Leader `G[0x2944bb]`, capacity 1000. 317 maps, ids 11 to 921: 273 by the base table (11..812), 5 by `$1$MPINIT`
(901..905), 27 by `$2$MPINIT` (501..574, 911..921), 12 by `$4$MPINIT` (671..677, 821..825); `$3$MPINIT` writes
nothing. Indexed by `G[0xd151]` (the current map) or `G[0xd152]` (the destination). 31 arrays, all on the grid, from
`G[0x2944bb]` to `G[0x2e74db]` + 100000; one string array is off it (†).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x2944bb]` | 1 |  | 317 | places 1..182 | `map_place_ids`: the map's place; a move sets `G[0xa9965]` from it (`ALLMAP@0x54c`, `MAZEACT@0xf2`); 1078 reads in 359 scripts, the scenes' and MPEV's tests among them |
| `G[0x2948a3]` | 1 |  | 317 | MP###.BIN | `map_scripts`: the map's builder, run by SETMAPDATA (`SETMAPDATA@0x139`..`0x14e`); 0 runs SETMAZE (`@0x154`) |
| `G[0x294c8b]` | 1 |  | 317 | MPEV###.BIN | `map_event_scripts`: run by FIELD on an event (`FIELD@0x29ce`..`0x29dc`) |
| `G[0x295073]` | 3 | 0..1 | 317 | BGM ids | `map_bgm`: the BGM for column `G[0xd172]`, into `G[0x18544f]` (`FIELD@0xc3e`..`0xc5b`) |
| `G[0x295c2b]` | 2 | 0..1 | 222 | groups 11..632 | `map_encounter_groups`: the ENINIT group for column `G[0xd171]` (`FIELD@0x32cb`, `0x4963`); an action (Not decoded which) buzzes when the group is 0 or `G[0xd174]` is 1 (`FIELD@0x2165`..`0x2194`) |
| `G[0x2963fb]` | 1 |  | 237 | 2..120 | `map_enemy_levels`: SETEN's base enemy level; 0 falls back to the place's (`SETEN@0x139`..`0x14e`) |
| `G[0x2967e3]` | 1 |  | 237 | 2 | `map_enemy_level_spreads`: the random spread (`SETEN@0x153`) |
| `G[0x296bcb]` | 1 |  | 220 | 1..6 | `map_encounter_rate_columns`: the column of EEINIT's chance table `G[0x3df5ce]` [5][10] when the land names none (`FIELD@0x372a`..`0x374e`; see LAINIT) |
| `G[0x296fb3]` | 1 |  | 272 | 1, 2 | `map_overview_modes`: DUNGEON's view mode on a map that is not a maze (`DUNGEON@0x1aa`..`0x1b1`); Not decoded |
| `G[0x29739b]` | 1 |  | 207 | 1 | `map_labyrinth_flags`: into `G[0x1d57cb]` (`SETMAPDATA@0x128`..`0x12f`); OBJACT gives dug items with flag 0x10003 rather than 0x10001 when set (`OBJACT@0xf9e`..`0xfad`); SETMAZE sets the cell itself (`SETMAZE@0x23`); RESULT reads it. Otherwise Not decoded |
| `G[0x297783]` | 1 |  | 316 | MPB###.AGF | `map_battle_backgrounds`: BTLMAIN's background (`BTLMAIN@0x398d`, `0x399b`) |
| `G[0x297b6b]` | 1 |  | 63 | MP#####C.AGF | `map_raw_pictures`: into `G[0x1d57c7]`, loaded as a raw surface into slot 0x70 (`SETMAPDATA@0xec`, `SETMAPTEX@0x186`..`0x194`); SETMAZE uses SO060A (`SETMAZE@0xa`) |
| `G[0x298723]` | 1 |  | 63 | 20 | `map_raw_picture_scales`: into `G[0x1d57c9]` (`SETMAPDATA@0x104`), a divisor in DRAWFIELD's geometry (`DRAWFIELD@0xcd1`..`0xcdf`); Not decoded |
| `G[0x298b0b]` | 1 |  | 56 | SO031A/B/C.AGF | `map_overlay_pictures`: into `G[0x1d57c6]`, set on texture slot 0x74 (`SETMAPDATA@0x110`, `SETMAPTEX@0x1ed`..`0x1fb`) |
| `G[0x298ef3]` | 1 |  | 56 | 100..280 | `map_overlay_factors`: into `G[0xd179]` (`SETMAPDATA@0x11c`), a factor in DRAWFIELD (`DRAWFIELD@0x1821`); SETMAZE sets 100 (`SETMAZE@0x1e`); Not decoded |
| `G[0x2992db]` | 2 | 0..1 | 31 | SO056##.AGF | `map_effect_pictures`: two effect pictures (`SETMAPTEX@0x1b8`..`0x1ca`, `FIELD@0x682b`) |
| `G[0x299aab]` | 2 | 0..1 | 31 | 1 | `map_effect_modes`: (`FIELD@0x689a`, `0x68d9`); Not decoded |
| `G[0x29a27b]` | 2 | 0..1 | 31 | 100 | `map_effect_values`: (`FIELD@0x68c0`); Not decoded |
| `G[0x29c1bb]` | 1 |  | 35 | 1, 3, 4 | `map_model_modes`: SETMAPTEX and BTL (`SETMAPTEX@0x68b`, `BTL@0x589`); Not decoded |
| `G[0x29c5a3]` | 1 |  | 35 | 50, 100 | `map_model_values`: (`SETMAPTEX@0x717`, `BTL@0x5a3`); Not decoded |
| `G[0x29c98b]` | 2 | 0..1 | 29 | ICE.X … CUBE.X | `map_models`: two .X models (`SETMAPTEX@0x6cc`..`0x6de`, `BTL@0x5af`, `0x5bf`) |
| `G[0x29d15b]` | 1 |  | 170 | 80..7880 | `map_origin_x`: the map's origin; every map position is added to it (`FIELD@0x62f`, `DRAWFIELD@0xd10`, `ALLMAP@0x558`, `MAZEACT@0x109`; 1369 reads in 291 scripts, MPEV's among them) |
| `G[0x29d543]` | 1 |  | 162 | 20..7550 | `map_origin_y`: the same for y (`FIELD@0x64b`, `DRAWFIELD@0xd30`) |
| `G[0x29d92b]` | 1 |  | 317 | 1000..7060 | `map_widths`: no script reads it; the values look like the map's size in pixels (Not decoded) |
| `G[0x29dd13]` | 1 |  | 317 | 1000..4900 | `map_heights`: the same |
| `G[0x29e0fb]` | 100 | 0..8 | 317 | MP#####A.AGF | `map_tile_pictures`: picture k, 1000×1000, set on slot 200 + k (`SETMAPTEX@0x21f`..`0x231`) and drawn at the map's origin plus (x, y) (`DRAWFIELD@0xd45`..`0xd65`) |
| `G[0x2b679b]` | 100 | 0..8 | 194 | MP#####B.AGF | `map_tile_upper_pictures`: a second picture for tile k on slot 70000 + k (`SETMAPTEX@0x25e`..`0x270`, `DRAWFIELD@0xd76`..`0xd96`) |
| `G[0x2cee3b]` | 100 | 0..8 | 303 | 6..6060 | `map_tile_x`: tile k's x from the origin (`DRAWFIELD@0xd05`) |
| `G[0x2e74db]` | 100 | 0..8 | 276 | 5..3900 | `map_tile_y`: tile k's y (`DRAWFIELD@0xd25`) |
| `GS[0x111c5]` | 1 |  | 317 | 鎮守府迎撃広場／斡旋所 … | `map_names`: the location label's first choice (`FIELD@0x2de`..`0x2fa`) |
| `GS[0x11035]` † | 1 |  | 120 places | グラセスタ西地区／抜闘街 … | `place_full_names`, keyed by **place**: the label's second choice (`FIELD@0x302`..`0x31e`), DUNGEON (`DUNGEON@0x32bd`), DRAWBILL (`DRAWBILL@0xb7`) |

† `GS[0x11035]` lies 200 cells below FLINIT2's leader `GS[0x110fd]`, on the place grid: MPINIT writes a place's full
name beside its first map (`MPINIT@0x0` writes `GS[0x11036]`, place 1, and `GS[0x111d0]`, map 11), 106 base places, 2 by
`$1$`, 10 by `$2$`, 2 by `$4$`. The layout tool counts it with the map record and infers it at `GS[0x10e36]`, where no
script looks; the scripts index it by place from `GS[0x11035]`. The eight writes before a layer's first record are
these: each layer starts with a full name and a map name (`MPINIT@0x0`, `0x5`; the same in `$1$`, `$2$` and
`$4$MPINIT`), both of which belong to the map that follows. Two arrays on the grid are read but never written:
`G[0x29833b]` [1000], copied into `G[0x1d57c8]` (`SETMAPDATA@0xf8`), an animation's frame count in DRAWFIELD
(`DRAWFIELD@0x963`, `0x98e`), always 0; and `G[0x297f53]` [1000] has neither writes nor reads.

### ATINIT (the places' minimaps)

Per place, capacity 200; leader `G[0x291efb]`, the piece pictures, 40 cells a place, which each place writes first. 108
places by the base table, 2 by `$1$ATINIT` (171, 172), 10 by `$2$ATINIT` (103..110, 181, 182), 2 by `$4$ATINIT` (147,
164); `$3$ATINIT` writes nothing. A minimap is up to 20 pieces; each piece is drawn while it is not revealed. The maze
places have none; places 10, 11 and 24 have one but neither a FLINIT2 record nor a map.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x28cdbb]` | 1 |  | none | | `place_minimap_origin_x`: subtracted from the leader's x before scaling (`DRAWFIELD@0x1870`, `DUNGEON@0x1bf0`); no table writes it |
| `G[0x28ce83]` | 1 |  | 2 (50, 51) | 4000, 7000 | `place_minimap_origin_y`: the same for y (`DRAWFIELD@0x1897`, `DUNGEON@0x1c25`) |
| `G[0x28cf4b]` | 2 | 0..1 | 122 | 3..24 | `place_minimap_scales`: column 0 the field minimap's percent (`DRAWFIELD@0x187e`..`0x18b7`), column 1 DUNGEON's (`DUNGEON@0x1bfe`, `0x1c33`) |
| `G[0x28d0db]` | 20 | 1..8 | 23 | 1 | `place_minimap_initial_pieces`: pieces revealed on the first visit, copied into `field_minimap_pieces` (`FIELD@0x26f`..`0x28f`) |
| `G[0x28e07b]` | 40 | | none | | `place_minimap_piece_x`: piece k's x at column 2k (`DRAWMINIMAP@0xca`, `DUNGEON@0x344b`); no table writes it |
| `G[0x28ffbb]` | 40 | | none | | `place_minimap_piece_y`: the same for y (`DRAWMINIMAP@0xdc`, `DUNGEON@0x346b`) |
| `G[0x291efb]` | 40 | 0..17 | 122 | MPS###A/B.AGF | `place_minimap_pictures`: column 2k piece k's picture, drawn while bit 0 of `field_minimap_pieces[place][k]` is clear (`DRAWMINIMAP@0x39`..`0xe7`); column 0 empty means no minimap (`DRAWMINIMAP@0xa`); column 2k + 1, the B picture, is DUNGEON's (`DUNGEON@0x1a04`, `0x3356`) |

### FLINIT and SETFLOOROBJ (a place's objects)

A chain table: INIT2 puts FLINIT in slot 0 of `flinit_chain_script_ids` `G[0x90391a]`. SETFLOOROBJ clears the
slots (`SETFLOOROBJ@0x0`..`0x16`) and, for a place other than 0, calls every nonzero chain slot 0 to 31 with no stop
flag (`SETFLOOROBJ@0x1b`..`0x5b`). Each layer tests the place `G[0xa9963]` and writes that place's slots: 122 branches
in the base table (places 1..162), 2 in `$1$FLINIT` (171, 172), 23 in `$2$FLINIT` (103..125, 181), 2 in `$4$FLINIT`
(147, 164); `$3$FLINIT` only exits. A branch writes slots 1 to at most 52 and the slot count; no layer sets the stop
flag `G[0x903899]`. Every cell lies above the prefix: a save does not keep them.

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x293e3b]` | 1 (slot, [100]) | 1..52 | kinds 1..510, 57 distinct | `floor_object_kinds`: the OBINIT kind; FIELD copies it into `field_object_kinds` (`FIELD@0x708`..`0x71a`) |
| `G[0x293e9f]` | 1 ([100]) | 1..52 | 1, 2, 5, 6, 7 | `floor_object_types`: OBJACT's case (`OBJACT@0x0`..`0x2b`): 1 a chest, item param 0 and count param 1, ADDINV or ADDBRING (`OBJACT@0x2d5`..`0x32e`); 2 a SHOWPOP of mode 2; 3 RECOVER; 4 a message and key item; 5 a dig spot (DIINIT); 6 a gate keyed by a 魔王石 in param 0 (`gem_found`, `gem_gate_states`; `FIELD@0x742`..`0x7b8`, `OBJACT@0x107b`..); 7 a symbol enemy (`FIELD@0x8a7`..`0x97a`). Types 3 and 4 are not written by FLINIT |
| `G[0x293f03]` | 3 ([100][3]) | 1..52 | | `floor_object_params`: three parameters; for type 7, param 1 is the encounter group (`FIELD@0x32fc`..`0x3319`); for type 5, param 0 is the DIINIT row (`OBJACT@0xede`) |
| `G[0x29402f]` | cell | | 2..52 | `floor_object_count`: one past the last slot; SETMAZE adds six slots for the maze's exits (`SETMAZE@0xe21`) |

### OBINIT and OBINIT2 (object kinds)

Leaders `G[0x221056]` (OBINIT's picture) and `G[0x2227c6]` (OBINIT2's draw-order offset), capacity 1000: OBINIT writes
99 kinds and OBINIT2 110, ids 1 to 510 (OBINIT2 adds 51..55, 301..306 and 341 and lacks OBINIT's 331: 111 kinds in all),
all by the base tables; their layers write nothing. The two lie on one grid from `G[0x21e55e]` to `G[0x284dfe]`. Indexed
by an object slot's current kind, `G[0x1d57bc]` in OBJACT and MPEV.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x221056]` | 1 |  | 99 | MO###A.AGF | `object_pictures`: set on slot 600 + slot (`SETFLOORTEX@0x62`..`0x9b`, `DRAWFIELD@0xfd4`); 727 reads, MPEV's object hooks among them |
| `G[0x21e55e]` | 1 |  | 99 | 8..128 | `object_anchor_x`: the sprite's anchor in its picture (`DRAWFIELD@0xffe`) |
| `G[0x21e946]` | 1 |  | 99 | 16..256 | `object_anchor_y`: (`DRAWFIELD@0x100c`) |
| `G[0x21ed2e]` | 1 |  | 99 | 16..256 | `object_widths`: (`DRAWFIELD@0xff0`, `0x1021`, `0x1056`) |
| `G[0x21f116]` | 1 |  | 99 | 16..256 | `object_heights`: (`DRAWFIELD@0x1013`, `0x1028`; `SETMAZE@0xeb9`) |
| `G[0x21f4fe]` | 1 |  | 13 | 8..30 | `object_animation_a`: an argument of op 0x231 (`DRAWFIELD@0xaaf`..`0xabd`); Not decoded which |
| `G[0x21f8e6]` | 1 |  | 13 | 5..20 | `object_animation_b`: the same (`DRAWFIELD@0xab6`) |
| `G[0x21fcce]` | 1 |  | 13 | 100 | `object_animation_c`: nonzero animates the object (`DRAWFIELD@0xa93`..`0xaa8`) |
| `G[0x22049e]` | 1 |  | 24 | 200, 600 | `object_fade_times`: the sprite's fade on use (`MPEV046@0x613`..`0x668`) |
| `G[0x220886]` | 1 |  | 62 | −1..266 | `object_next_kinds`: the kind an object becomes when used; −1 removes it, setting slot bits 0..2 (`MPEV046@0x50f`..`0x5e0`, `OBJACT@0x10ca`); 1940 reads in 135 scripts |
| `G[0x220c6e]` | 1 |  | 39 | sound ids | `object_use_sounds`: played on use (`MPEV046@0x5f6`..`0x610`) |
| `G[0x22143e]` | 1 |  | 39 | SO027A/C/D.AGF | `object_effect_pictures`: OBJACT and MAZEACT (`MAZEACT@0x386`) |
| `G[0x221826]` | 1 |  | 39 | 15..30 | `object_effect_frames`: (OBJACT, MAZEACT); Not decoded |
| `G[0x221c0e]` | 1 |  | 39 | 5, 6 | `object_effect_columns`: the effect picture's width is divided by it (`MAZEACT@0x3a9`..`0x3be`) |
| `G[0x221ff6]` | 1 |  | 39 | 20, 50 | `object_effect_values`: (OBJACT, MAZEACT); Not decoded |
| `G[0x2223de]` | 1 |  | 31 | 1, 2, 4 | `object_categories`: DUNGEON's category (`DUNGEON@0x171c`, `0x1f60`) |
| `G[0x2227c6]` | 1 |  | 110 | −9999..9999 | `object_draw_order_offsets` (OBINIT2): added to the sprite's sort key (`DRAWFIELD@0x28b`..`0x292`, `0x545`) |
| `G[0x222bae]` | 1 |  | 80 | 5, 6 | `object_wall_point_counts` (OBINIT2): FIELD copies the polygon into the map's walls (`FIELD@0x2b7d`..`0x2c43`) |
| `G[0x222f96]` | 100 | 0..5 | 80 | −80..80 | `object_wall_x` (OBINIT2): point x from the slot's position (`FIELD@0x2bf0`) |
| `G[0x23b636]` | 100 | 0..5 | 80 | −80..10 | `object_wall_y` (OBINIT2): (`FIELD@0x2c26`) |
| `G[0x253cd6]` | 1 |  | 67 | 4, 6 | `object_event_point_counts` (OBINIT2): the polygon copied into the map's event shapes (`FIELD@0x2c6b`..`0x2d5c`) |
| `G[0x2540be]` | 100 | 0..5 | 67 | −130..130 | `object_event_x` (OBINIT2): (`FIELD@0x2d26`) |
| `G[0x26c75e]` | 100 | 0..5 | 67 | −170..45 | `object_event_y` (OBINIT2): (`FIELD@0x2d5c`) |

OBINIT's head writes a category list before its first record, off the kind grid: `GS[0x10fd2]`..`GS[0x10fd5]`,
categories 1 to 4 of `object_category_names` `GS[0x10fd1]` (転移, 財宝 …; no script reads them), and
`object_category_skills` `G[0x284dfe]`, `object_category_skill_levels` `G[0x284e62]`, `object_category_enabled`
`G[0x284ec6]`, each [100]: DUNGEON marks objects of category c only when c is enabled and the party has the category's
skill at its level in `party_skill_levels` `G[0xe504f]` (`DUNGEON@0x1f5b`..`0x1fbe`).

### DIINIT (digging)

Leader `G[0x284f2b]`, capacity 1000 rows of five entries. 85 rows of 1 to 87: 72 by the base table (1..12, 14, 15,
17..58, 61..76), 2 by `$1$DIINIT` (59, 60), 10 by `$2$DIINIT` (77..86), 1 by `$4$DIINIT` (87); `$3$DIINIT` writes
nothing. 425 entries. A dig spot (FLINIT type 5) names its row in param 0 (`OBJACT@0xede`); OBJACT tries the five
entries (`OBJACT@0xf02`..`0x1051`) and says that nothing was found when none gave anything (`OBJACT@0x1054`..`0x1075`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x284f2b]` | 5 | 0..4 | 425 entries | 2..100 | `dig_chances`: percent; the entry gives when a draw below 100 is under it (`OBJACT@0xf60`..`0xf77`) |
| `G[0x2862b3]` | 5 | 0..4 | 425 entries | items 409..3699 | `dig_items`: the item; 0 skips the entry (`OBJACT@0xf10`, `0xf7e`) |
| `G[0x28763b]` | 5 | 0..4 | 425 entries | 1, 2 | `dig_item_counts`: (`OBJACT@0xf8e`) |
| `G[0x2889c3]` | 5 | 0..4 | 190 entries | skill 15 | `dig_required_skills`: a party skill the entry needs in `party_skill_levels` `G[0xe504f]`, 0 for none (`OBJACT@0xf22`..`0xf44`) |
| `G[0x289d4b]` | 5 | 0..4 | 190 entries | 2..9 | `dig_required_skill_levels`: the level to reach (`OBJACT@0xf39`..`0xf4b`) |

### LAINIT (land kinds)

Capacity 200, land kinds 1 to 130, base only; the layers write nothing. 55 kinds are written (1, 2, 4..7, 11..15, 21,
31..33, 61..69, 91, 101..130), but no array is written for all of them: the leader `G[0x21db36]` (the footstep sound)
covers 38, and kinds 11..15 (drift), 31..33 (speed) and 61..69 (encounter rate) write other arrays only. Indexed by
`field_land_kind` `G[0xd15a]`, the kind AGERC's `_GetLand` reports under the leader (`FIELD@0x3808`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x21db36]` | 1 | 38 | WALKA/WALKB.WAV … | `land_step_sounds`: looped while walking on it, `0x5478` when 0 (`FIELD@0x388f`..`0x38b1`, DRAWWALK) |
| `G[0x21dbfe]` | 1 | 7 | 1, 2, 4, 5, 8, 9, 14 | `land_sprite_sets`: the column of the leader's sprites (COINIT) used on it (`FIELD@0x3823`..`0x3881`, `CHANGELEADER@0x52`); DRAWCH, DRAWWALK, DRAWFLY, DRAWJUMP, DRAWAIRFLOW |
| `G[0x21dcc6]` | 1 | 6 | 1 | `land_draw_flags`: bit 0 changes the leader's draw colour (`FIELD@0x70a9`..`0x70cc`; `DRAWCH@0x1d2`); Not decoded |
| `G[0x21dd8e]` | 1 | 39 | −50..−20 | `land_speed_percents`: speed × (100 + v) / 100, at least 25 (`FIELD@0x390a`..`0x393b`) |
| `G[0x21de56]` | 1 | 5 (11..15) | −35, 35 | `land_drift_x`: the leader drifts by v × speed / 1000 a step (`FIELD@0x3d4e`..`0x3d63`) |
| `G[0x21df1e]` | 1 | 4 (11..14) | −35, 35 | `land_drift_y`: (`FIELD@0x3d6a`..`0x3d7f`) |
| `G[0x21dfe6]` | 1 | 4 (11..14) | 1 | `land_drift_free`: 0 stops the leader's own motion against the drift (`FIELD@0x3cf7`..`0x3d49`) |
| `G[0x21e0ae]` | 1 | 1 (91) | 1 | `land_special_flags`: (`FIELD@0x18ba`, `0x1ace`); Not decoded |
| `G[0x21e176]` | 1 | 6 | 1 | `land_enemy_blocked`: passed whole to AGERC's `_SetLandEnMvLimit` (`FIELD@0x2ebd`), so no table script reads a cell |
| `G[0x21e23e]` | 1 | 39 | 1..9 | `land_encounter_rate_columns`: the column of EEINIT's chance table `G[0x3df5ce]` [5][10], else the map's; plus `G[0xd170]`, clamped 0..9; the row, 0..4, grows with a step counter (`FIELD@0x36cc`..`0x3716`); the cell is the percent of an encounter (`FIELD@0x372a`..`0x37b1`); `G[0xd16f]` forces column 0 (`FIELD@0x371b`) |
| `G[0x21e306]` | 1 | 30 | 2..100 | `land_damage`: taken from `G[0xe504d]` every 16 distance units, never below 1 (`FIELD@0x3022`..`0x309a`) |
| `G[0x21e3ce]` | 1 | 31 | skills 5, 9..14 | `land_guard_skills`: the skill at `land_guard_skill_levels` in `party_skill_levels` `G[0xe504f]` sets `G[0xa89c2]`, which cancels the damage, slowdown, drift and the special land (`FIELD@0x38b4`..`0x38ef`, `DRAWFRAME@0x273`) |
| `G[0x21e496]` | 1 | 31 | 1..9 | `land_guard_skill_levels`: (`FIELD@0x38da`) |

With the leader alone, the layout tool infers two arrays at `G[0x21de6d]` and `G[0x21df9d]` and marks them † (no
lookup there), and leaves five cells outside every array: the drift kinds 11..15 write no leader, so their cells fall
outside the records. The scripts index the drift arrays by `G[0xd15a]` from `G[0x21de56]`, `G[0x21df1e]` and
`G[0x21dfe6]`, which lie on the grid; declared as arrays (`leaders.py`), every cell falls in one and nothing is †. The
two writes before the first record (`LAINIT@0x0`, `0x5`: kind 1's sprite set and draw flag) belong to kind 1.

### MZINIT and SETMAZE (the generated mazes)

A chain table: INIT2 puts MZINIT in slot 0 of `mzinit_chain_script_ids` `G[0x90393a]`. SETMAPDATA runs SETMAZE for a map
with no MP### script (`SETMAPDATA@0x154`). SETMAZE clears the grid and the fixed positions (`SETMAZE@0x1d0`..`0x1eb`)
and walks the chain with a local index while the stop flag is 0 (`SETMAZE@0x1f0`..`0x235`); no MZINIT layer sets it, so
every layer runs. Selector `G[0xa9963]`: 19 base branches (places 40, 54, 55, 67, 68, 78, 79, 81, 82, 84, 88..92, 94,
98, 100, 101), 14 in `$2$MZINIT` (112..125); `$1$`, `$3$` and `$4$MZINIT` only exit. Every cell lies above the prefix.

| array | cells | holds |
|---|---|---|
| `G[0x294030]`, `G[0x294031]` | cells | `maze_width`, `maze_height`: 29 by 29 in every branch |
| `G[0x294032]` | [31][31] | `maze_template`: rows 1..29 copied from inline arrays (`MZINIT@0x18`..`0xa4`); 2 a cell the generator may open (`SETMAZE@0x28f`..`0x2e0`), 3 an open cell (`@0x2e3`..`0x30c`), 4 + k exit k, whose cell goes into `G[0xa89b6][k]`, `G[0xa89b9][k]` (`@0x30f`..`0x39e`); read again while carving (`SETMAZE@0xa83`..`0xb54`) |
| `G[0x2943f3]` | [100] | `maze_object_x`: the fixed maze cell of FLINIT slot k (`SETMAZE@0x625`, `0xc7e`) |
| `G[0x294457]` | [100] | `maze_object_y`: (`SETMAZE@0x631`, `0xc8c`) |

SETMAZE sets a maze's raw surface SO060A and overlay SO060B, factor 100 and `G[0x1d57cb]` (`SETMAZE@0xa`..`0x23`).
When the place changed (`G[0xa9963]` ≠ `G[0xa9964]`), it picks the entrance `G[0xa89b2]` from FLINIT2's exits
(`SETMAZE@0x36`..`0xab`), clears the place's object slots of kinds 501..509 and those with bit 0x20000
(`SETMAZE@0xb3`..`0x16d`), generates a new layout into the saved `maze_layout` `G[0xa8669]` [29][29]
(`SETMAZE@0x242`..`0x58c`) and marks the open exits in `G[0xa89b3]` (`SETMAZE@0x373`..`0x396`, label_ee9 tests
FLINIT2's exits and flags); otherwise it rebuilds from the saved layout (`SETMAZE@0x72e`..). In both cases it writes the
maze's walls into the map arrays `G[0x1d6a4f]`, `G[0x1ef0ef]`, `G[0x1d6667]` (`SETMAZE@0x7d6`..`0x98b`) and its objects
and six exit slots (`SETMAZE@0xc47`..`0xe3b`). MAZEACT handles a hit on exit k = `G[0x1d57bd]` − 1 from FLINIT2's
exit k (`MAZEACT@0x24`..`0x155`): an exit that names a place moves there on map 0 at (0, 0), facing 7
(`MAZEACT@0x64`..`0xb7`), and the same place keeps map and position (`MAZEACT@0x7e`..`0xa0`); otherwise it moves to
the exit's map, its place, and the position and facing given from that map's origin (`MAZEACT@0xe2`..`0x13b`).
MZINIT's branch for place 90 (`MZINIT@0xc0c`) is never reached in a static reading: place 90 is of kind 2, its map 462
has the script MP462, and only SETMAPDATA calls SETMAZE.

### COINIT and CHANGELEADER (the leader's field sprites)

A chain table: INIT2 puts COINIT (`0x592c`) in slot 0 of `coinit_chain_script_ids` `G[0x90395a]`
(`INIT2@0x179`). CHANGELEADER copies the leader `G[0xe5438]` (from `G[0x6d108d]`) into the selector `G[0x185459]`
when the field is active and walks all 32 slots with the index `G[0x185441]`, no stop flag
(`CHANGELEADER@0x1`..`0x4c`); FIELD (`FIELD@0xbad`, `0x25cb`) and SETMAPTEX (`SETMAPTEX@0xe2`) walk it too. The base
COINIT clears the four arrays (`COINIT@0x0`..`0xf`); its branches are leaders 1 (eight sprite sets) and 20 (set 0),
`$1$COINIT`'s leader 7 (sets 0 and 14); `$2$`..`$4$COINIT` only exit. Every cell lies above the prefix.

| array | cells | holds |
|---|---|---|
| `G[0x1d2445]` | [26] | `leader_walk_sprites`: CPM###??.AGF for set s, on slot 0x67 (`FIELD@0x385e`..`0x3881`: six frames by eight directions; `DRAWWALK@0x1cb`) |
| `G[0x1d245f]` | [26] | `leader_sprites_w`: CPW###??.AGF (`CHANGELEADER@0x52`..`0x7c`, `FIELD@0x493c`) |
| `G[0x1d2479]` | [26] | `leader_sprites_r`: CPR###??.AGF, on slot 0x66 (`FIELD@0x3849`..`0x3857`) |
| `G[0x1d2493]` | [26] | `leader_jump_sprites`: CPJ###??.AGF (`DRAWJUMP@0x19b`) |

The set s is LAINIT's `land_sprite_sets` for the land under the leader, 0 off any land.

### MBINIT and MSINIT (mobs)

People on the maps, keyed by (row, column), [1000][100]: a row is one person, a column one appearance. MBINIT's
records start at the portrait `G[0x3dfa58]` or, for the 13 appearances with none, at the sprite `G[0x3f80f8]`;
MSINIT's at `G[0x65a698]`; both capacity 100000 with 100 columns a row. MSINIT places 351 appearances (319 base, 5
`$1$`, 13 `$2$`, 1 `$3$`, 13 `$4$`) in 82 rows between 1 and 162; MBINIT gives 353 a sprite (321, 5, 13, 1, 13) and
340 of those a portrait. Three appearances with a sprite have no MSINIT place, so they stand on no map (ids 1305,
4103, 9601 as row × 100 + column), and one placed appearance (1181) has no sprite, so CHECKMOB never shows it; no other
script writes those cells. CHECKMOB clears `mob_present` and sets bit 0 of each appearance whose MBINIT picture
is nonzero, whose required flags are all set, whose forbidding flags are all clear and whose `mob_dismissed` bit 0 is
clear (`CHECKMOB@0x0`..`0x178`); FIELD then lists the present appearances standing on the current map, at most 100,
into `G[0x701e0]`, `G[0x70244]` (`FIELD@0xa33`..`0xae8`, モブ配置上限オーバー).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x65a698]` | 1 | 351 | maps 11..921 | `mob_maps` (MSINIT): the map the appearance stands on (`FIELD@0xa92`, `DUNGEON@0x12db`) |
| `G[0x672d38]` | 1 | 351 | 120..4560 | `mob_x` (MSINIT): x from the map's origin (`FIELD@0x4d2c`, `DUNGEON@0x12f7`, `DRAWFIELD@0x11c7`) |
| `G[0x68b3d8]` | 1 | 351 | 270..3020 | `mob_y` (MSINIT): (`FIELD@0x4d4c`, `DUNGEON@0x1322`, `DRAWFIELD@0x2d8`) |
| `G[0x3dfa58]` | 1 | 340 | CT###?.AGF | `mob_portraits`: DUNGEON's (`DUNGEON@0x3655`) |
| `G[0x3f80f8]` | 1 | 353 | pictures | `mob_pictures`: the field sprite; 0 means no mob (`CHECKMOB@0x46`, `SETMAPTEX@0x4cf`, `DRAWFIELD@0x14c`) |
| `G[0x410798]` | 1 | 353 | 1, 6 | `mob_frame_counts`: (`DRAWFIELD@0xb1e`..`0xb42`); Not decoded |
| `G[0x4414d8]` | 1 | 162 | −120..100 | `mob_offset_x`: (`FIELD@0x5263`, `DUNGEON@0x1310`); Not decoded |
| `G[0x459b78]` | 1 | 162 | −40..110 | `mob_offset_y`: (`FIELD@0x528e`, `DUNGEON@0x133b`) |
| `G[0x472218]` | 1 | 163 | 0..6 | `mob_facings`: (`FIELD@0x52a0`, `DUNGEON@0x134d`); Not decoded |
| `G[0x48a8b8]` | 1 | 63 | 1..3 | `mob_speech_modes`: set where a line of speech is (`FIELD@0x4d0c`, `0x5ea5`..`0x5f91`) |
| `G[0x4bb5f8]` | 1 | 26 | 1..9 | `mob_actions`: what talking to the mob does (13 reads in FIELD, `FIELD@0x4c64`..; `DUNGEON@0x2077`); Not decoded |
| `G[0x4d3c98]` | 1 | 17 | 1 | `mob_dungeon_marks`: (`DUNGEON@0x1fea`); Not decoded |
| `G[0x4ec338]` | 1 | 10 | 454..9003 | `mob_action_values_a`: (`FIELD@0x50b8`, `DUNGEON@0x2003`); Not decoded |
| `G[0x5049d8]` | 1 | 3 | 8062, 8063 | `mob_action_values_b`: (`FIELD@0x50f2`, `DUNGEON@0x203d`); Not decoded |
| `G[0x51d078]` | 5 ([1000][500]) | 122 | flags | `mob_required_flags`: up to five flags v per appearance, all set (`CHECKMOB@0x62`..`0xd4`) |
| `G[0x597198]` | 5 ([1000][500]) | 158 | flags | `mob_forbidding_flags`: any set hides it (`CHECKMOB@0xd8`..`0x14a`) |
| `GS[0x11995]` | 2 ([1000][200]) | 63 | lines of speech | `mob_speech_lines`: two lines drawn over the mob (`FIELD@0x26ad`..`0x273c`); SETMAPTEX measures them (`SETMAPTEX@0x52c`..`0x66a`) |

† MBINIT also writes `G[0x629958]` (value 1) and `G[0x641ff8]` (value 2) for four appearances (rows 6, 9, 10, 12,
column 3 or 4): both lie on the [1000][100] grid, but no script reads either array, so the layout tool finds no lookup
and infers them one cell off (`G[0x629959]`, `G[0x641ff9]`); declared at the grid's bases (`leaders.py`), they line
up. `G[0x428e38]` [1000][100], between `G[0x410798]` and `G[0x4414d8]`, is read by DRAWFIELD (`DRAWFIELD@0x1234`)
and written by no table. Six MBINIT writes come before a layer's first record: the forbidding flags of an appearance
are written before its picture (`MBINIT@0x0`, `G[0x597391]`), so they belong to the record that follows.

### ENINIT and SETENC (encounters)

A chain table: INIT2 puts ENINIT in slot 0 of `eninit_chain_script_ids` `G[0x90397a]`. SETENC clears the three arrays
(`SETENC@0x0`..`0xa`) and, for a group other than 0, walks the chain with the index `G[0x1853cf]` while the stop flag
`G[0x903899]` is 0 (`SETENC@0xf`..`0x65`); every ENINIT branch sets the flag (`ENINIT@0x1d`), so the first layer that
knows the group wins. Selector `encounter_group_selector` `G[0x2ffb7b]`: 137 base groups (1..620), 6 in `$1$ENINIT`
(481, 482, 511..514), 10 in `$2$ENINIT` (621..630), 2 in `$4$ENINIT` (631, 632); `$3$ENINIT` only exits. A group holds
up to 15 patterns k. Every cell lies above the prefix; FIELD copies the chosen pattern below it.

| array | cells | values | holds |
|---|---|---|---|
| `G[0x2ffb7c]` | [100] | weights | `encounter_weights`: pattern k's weight; 0 skips it (`FIELD@0x4bb0`..`0x4bcb`); FIELD draws below the sum (`FIELD@0x499d`..`0x4a41`) |
| `G[0x2ffbe0]` | [100][5] | formations 101..1724 | `encounter_formations`: the five waves' ESINIT formations, copied into `battle_wave_formations` `G[0xbd2af]`..`G[0xbd2b3]` (`FIELD@0x4a44`..`0x4a73`) |
| `G[0x2ffdd4]` | [100] | packs 1..58 | `encounter_packs`: the PAINIT pack, copied into `battle_pack` `G[0xbd2b4]` (`FIELD@0x4a7b`..`0x4a82`); the packs rise with the floors |

FIELD then switches to mode 4 (`FIELD@0x4a9a`). The group comes from the map's `map_encounter_groups` column
`G[0xd171]`, or from a symbol enemy's FLINIT param 1 (`FIELD@0x32e2`..`0x3319`), or from the map's symbol arrays
`G[0x218c47]`, `G[0x218be3]` (`FIELD@0x3321`..`0x3355`); a random encounter takes its chance from EEINIT's table at the
column LAINIT or MPINIT names (`FIELD@0x372a`..`0x37be`).

### AMINIT (the world map's areas)

Capacity 100, areas 1 to 9: 6 by the base table, 2 by `$1$AMINIT` (7, 8), 1 by `$4$AMINIT` (9); `$2$` and `$3$AMINIT`
write nothing. Only ALLMAP reads it. ALLMAP lists the areas 1..99 with a picture and bit 0 of `world_area_states`
(`ALLMAP@0x5c1`..`0x628`); a choice moves the field to the area's map (`ALLMAP@0x4c2`..`0x599`).

| array | cells per id | ids | values | holds |
|---|---|---|---|---|
| `G[0x8f9c24]` | 1 | 9 | MI###.AGF | `world_area_pictures`: (`ALLMAP@0x5e3`, `0x8c8`) |
| `G[0x8f9c88]` | 1 | 9 | maps 11..902 | `world_area_maps`: into `G[0xd152]`, its place into `G[0xa9965]` (`ALLMAP@0x540`..`0x553`); 0 never opens (`ALLMAP@0x7ea`..`0x7ff`) |
| `G[0x8f9cec]` | 1 | 9 | 510..3840 | `world_area_x`: arrival x from the map's origin (`ALLMAP@0x55f`..`0x566`) |
| `G[0x8f9d50]` | 1 | 9 | 195..2145 | `world_area_y`: (`ALLMAP@0x574`..`0x57b`) |
| `G[0x8f9db4]` | 1 | 9 | 1..7 | `world_area_facings`: into `G[0xd159]` (`ALLMAP@0x582`) |
| `G[0x8f9e18]` | 1 | 9 | 616..1259 | `world_area_icon_x`: the icon on the world map (`ALLMAP@0x6d8`) |
| `G[0x8f9e7c]` | 1 | 9 | 98..600 | `world_area_icon_y`: (`ALLMAP@0x6eb`) |
| `G[0x8fa070]` | 2 | 8 | flags | `world_area_required_flags`: all set before bit 0 is set (`ALLMAP@0x71e`..`0x775`) |
| `G[0x8fa200]` | 2 | 3 | flags | `world_area_closing_flags`: any set keeps bit 1, travel, clear (`ALLMAP@0x800`..`0x861`) |

`world_area_forbidding_flags` `G[0x8fa138]` [100][2] (any set keeps bit 0 clear, `ALLMAP@0x778`..`0x7ce`) is written by
no layer. Bit 0 of the saved `world_area_states` `G[0xd7b48]` [100] is sticky (the test runs only while it is clear,
`ALLMAP@0x702`..`0x717`); bit 1 is recomputed each time (`ALLMAP@0x7de`..`0x866`) and a choice without it buzzes
(`ALLMAP@0x4ea`..`0x50e`). † AMINIT also writes the area names into `GS[0x55c49]` + 1000 + area (`GS[0x56032]`..
`GS[0x5603a]`), a string array of TRADEFACT's, which reads it with its own index (`TRADEFACT@0x1384`); ALLMAP does not
read them.

### What is saved

| cell | written by | what |
|---|---|---|
| `G[0xd150]` | FIELD, ALLMAP | `field_mode`: ALLMAP sets 2 around its MENU call and 1 after it (`ALLMAP@0x59f`..`0x5b8`); SETMAPDATA clears the geometry when it is 0, or when `G[0x1d5c27]` is not 0 (`SETMAPDATA@0xa`..`0x26`); otherwise Not decoded |
| `G[0xd151]`, `G[0xd152]`, `G[0xd153]` | FIELD, ALLMAP, MAZEACT, scenes | `field_current_map`, `field_destination_map`, `field_previous_map` |
| `G[0xa9963]`, `G[0xa9965]`, `G[0xa9964]` | FIELD, ALLMAP, MAZEACT | `field_current_place`, `field_destination_place`, `field_previous_place` |
| `G[0xd154]`..`G[0xd157]` | FIELD, ALLMAP, MAZEACT | `field_x`, `field_destination_x`, `field_y`, `field_destination_y` (pixels) |
| `G[0xd158]`, `G[0xd159]` | FIELD, ALLMAP, MAZEACT | `field_facing`, `field_destination_facing` |
| `G[0xd15a]`, `G[0xd15b]` | FIELD | `field_land_kind`, `field_previous_land_kind` |
| `G[0xd15d]` | FIELD | `field_active` (`FIELD@0x14f`); INIT2 rebuilds the map on a load only while it is set |
| `G[0xd171]`, `G[0xd172]` | FIELD, MP###, scenes | `field_encounter_column`, `field_bgm_column`: reset when FIELD starts from outside the field (`FIELD@0x141`..`0x19c`, which also clears `G[0xd153]` and `G[0xa9964]`) |
| `G[0xdb44]`, `G[0xdf2c]` [1000] | FIELD | `place_visit_states`, `place_states`: per place (1000 cells apart); bit 0 of `G[0xdf2c]` and of `G[0xe314][map]` set by FIELD (`FIELD@0x2a2`, `0x2ae`); `G[0xdf2c]` bit 1 for CHECKCONTRACT |
| `G[0xa9966]` [200] | Not decoded | `place_flags`: DUNGEON tests bit 0 (`DUNGEON@0x1e1`) |
| `G[0xa89c3]` [200][20] | FIELD, scenes | `field_minimap_pieces`: bit 0 piece revealed; seeded from ATINIT |
| `G[0xa9a2e]` [200][100] | FIELD, OBJACT, MPEV, SETMAZE | `field_object_states`: per place and slot: bit 0 used, bit 1 wall removed, bit 2 event shape removed, bit 16 present; 0x20000 cleared on entry (`FIELD@0x523`..`0x555`) |
| `G[0xae84e]` [200][100] | FIELD, MPEV, SETMAZE | `field_object_kinds`: the slot's current kind (FLINIT's, or what `object_next_kinds` made it) |
| `G[0xb366e]`, `G[0xb848e]` [200][100] | Not decoded | `field_object_offset_x`, `field_object_offset_y`: added to the slot's map position (`DRAWFIELD@0x1044`, `FIELD@0x2bd7`, `0x2c0d`, `DUNGEON@0x1b2b`) |
| `G[0xe5c0d]`, `G[0xe5ff5]` | ADDGEM, FIELD, SETMAZE, OBJACT | `gem_found` (the town's, "GMINIT (魔王石, the gems)") and `gem_gate_states`: a FLINIT type-6 object's param 0 names a 魔王石; Not decoded further |
| `G[0x57adc]` [1000][100] | FIELD | `map_wall_states`: bit 16 mirrors wall k of the map (`FIELD@0x67b`..`0x6b5`) |
| `G[0xa8669]` [29][29], `G[0xa89b2]`..`G[0xa89c1]` | SETMAZE | `maze_layout`, the entrance and the exits' cells and open bits: the maze survives a save and is rebuilt from it |
| `G[0xa89c2]` | FIELD | `field_land_guarded` (LAINIT's guard skill held) |
| `G[0x77928]` [1000][100] | CHECKMOB | `mob_present`: bit 0 |
| `G[0x8ffc8]` [1000][100] | scenes, FIELD | `mob_dismissed`: bit 0 hides the appearance (`CHECKMOB@0x14e`) |
| `G[0x701e0]`, `G[0x70244]` [100], `G[0xa8668]` | FIELD | `field_mob_rows`, `field_mob_columns`, `field_mob_count`: the mobs on the current map |
| `G[0x778c3]`.., `G[0x77909]`, `G[0x77913]`, `G[0x7791d]`, `G[0x77927]` | FIELD | the field's up to 10 symbol enemies and their count (`FIELD@0x7dc`..`0x97a`) |
| `G[0xd7b48]` [100] | ALLMAP | `world_area_states` |
| `G[0xe504d]` | FIELD, UNITECH | the party's durability, its members' ＨＰ summed (`UNITECH@0x1ff`; "The characters' state"), which land damage lowers (`land_damage`) |
| `G[0xbd2af]`..`G[0xbd2b4]` | FIELD | the battle setup from ENINIT; the battle part's |

- **No table here is saved.** Every array of FLINIT2, MPINIT, ATINIT, OBINIT, OBINIT2, DIINIT, LAINIT, MBINIT, MSINIT
  and AMINIT lies above the prefix and INIT2 rebuilds them on every boot and load; the chain tables FLINIT, MZINIT,
  COINIT and ENINIT also write only above it (`G[0x293e3b]`.., `G[0x294030]`.., `G[0x1d2445]`.., `G[0x2ffb7b]`..), and
  their selectors `G[0x185459]` and `G[0x2ffb7b]` are not saved either. So is the whole map geometry, `G[0x1d6027]` to
  `G[0x21db35]`, which the load-time rebuild regenerates from the map's script.
- **Copied into saved state, so a patch reaches only what is copied later:** an FLINIT slot's kind, copied into
  `field_object_kinds` when FIELD fills a place (a patched kind reaches a slot only while its state lacks bits 0 and
  16, `FIELD@0x6f3`..`0x72a`); `object_next_kinds` once an object is used; ATINIT's initial pieces on a first visit; a
  maze's layout, generated once per entry of the place; ENINIT's chosen pattern for one battle; AMINIT's flags into
  bit 0 of `world_area_states`, which stays set.
- **Read live, so a patch reaches old saves:** names, pictures, sounds, BGM, origins and tiles; the map scripts and
  event scripts; LAINIT's land rules; DIINIT's finds; MBINIT's and MSINIT's people and their conditions (CHECKMOB
  recomputes `mob_present` on each map change); the encounter groups and patterns.

## The town: quests, the arena, trade, the brothel and the shops

The town is five facilities that SYSTEM4 enters by game mode (`SYSTEM4@0x733`..`0x803`): GUILD (mode 8), ARENA (5),
BROTHEL (7), STUDIO (9) and TRADE (11), with STAY (10) beside them. Each facility is a screen with pages: GUILD's page
`G[0xd7374]` picks GUILDFRONT, GUILDREWARD or GUILDSHOP (`GUILD@0x169`..`0x189`), ARENA's `G[0xd6067]` ARENAFRONT,
ARENACAP, ARENAMATCH (pages 2 and 3) or ARENASHOP (`ARENA@0x7b`..`0xab`), BROTHEL's `G[0xd60b3]` BROTHELFRONT or
BROTHELMAIN (`BROTHEL@0x166`..`0x17b`), STUDIO's `G[0xd7375]` STUDIOFRONT, STUDIOSHOP or STUDIOAPPRAISE
(`STUDIO@0x15a`..`0x17b`) and TRADE's `G[0xd7376]` TRADEFRONT, TRADEFACT or TRADESHOP (`TRADE@0x15d`..`0x17d`). The
pages are saved cells.

Eight boot tables and one chain table feed them:

- **CKINIT** holds the clerk of each facility: the character, BGM, figure, background and five voices. GUILD,
  BROTHEL, STUDIO and TRADE name the facility and SETCLERK copies one clerk into the cells the screens draw from.
  The clerk is chosen by the companion the player brought (`G[0x16ba3e]`), and at the studio and the brothel the
  clerk also picks the shop and the brothel.
- **QUINIT** holds the guild's quests (依頼). CHECKCONTRACT opens them by story flags and an earlier quest, counts
  their progress (defeats in BTLMAIN, delivered items, explored floors) and marks them achieved; GUILDREWARD lists
  them and pays the reward, DRAWBILL draws a quest's bill and INFOQU lists the quests reported in any playthrough.
  DELIVERY, called from the field, turns delivered items into GP and the delivered counts kind 2 quests need.
- **ARINIT** holds the arena's matches: the 32-seat tournament (ids 1..33, ARENACAP), the duels against people
  (101..131) and monsters (201..222, ARENAMATCH). A match names its enemy parties, its argue scenes, its scenes before
  and after, its entry fee in GP and the equipment lent for it; BTL plays it and records the win.
- **MIINIT** holds the missions of each arena match (seven slots of a mission group the match names). CHECKMISSION
  grades each arena battle against them and pays medals.
- **PRINIT** holds the arena's prizes, sold by ARENASHOP for the three medals.
- **SHINIT** (on demand, the shop chain walked by SETSALE) holds the studio's wares for the clerk in play, with
  their stock, the restocking SETSALE does by days passed, and the companions, story flags and purchase flag of each.
- **GMINIT** holds the 魔王石 ("gems" in the scripts' names: ADDGEM, COUNTGEM, INFOGM): 133 stones hidden in the
  maps, each found once by a map event (MPEV…) that calls ADDGEM. COUNTGEM counts the stones found and spent.
- **FCINIT** holds the trade facts (TRADE's wares bought with 魔王石): permanent bonuses (EXP rate, skill level cap,
  level cap, storage boxes, carried-items limit) that CALCFACT turns into the cells the rest of the game reads, and
  items sold once each.
- **HAINIT** holds the brothel's girls: story flags, price, the scene of each visit and a story flag set after a
  number of visits; BROTHELMAIN lists them for the brothel in play.

Money is GP in `G[0xe5049]`, clamped to 0..99,999,999 wherever it changes (`GUILDREWARD@0xaf3`..`0xb59`,
`BROTHELMAIN@0x78d`..`0x7b5`, `STUDIOSHOP@0x1533`..`0x1562`). The arena's three medals are `G[0xe504a + c]`, c = 0..2,
capped at 999 (`CHECKMISSION@0x12c`..`0x14d`). 魔王石 are not a cell of their own: COUNTGEM computes the stones in
hand `G[0xe5c0a]` from the stones found less the stones spent (`COUNTGEM@0x0`..`0xf0`). Most of the town's state is
saved and some of it is also kept in the shared profile, so a cleared game carries it into the next ("What is saved").

The facility screens and BTL also walk the SCJUMP chain (`G[0x90389a]`), which is not one of this part's tables.

### CKINIT (the facilities' clerks)

Base only; its four layers write nothing. Seven records, id = 10 × facility + slot, capacity 50: facility 1 GUILD
slots 1 and 2, 2 BROTHEL slots 1 and 2, 3 STUDIO slots 1 and 2, 4 TRADE slot 1. The facility numbers are the ones
the screens write to `clerk_facility` `G[0x8f9a60]` (`GUILD@0x1b`, `BROTHEL@0x1b`, `STUDIO@0x1b`, `TRADE@0x25`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x8f9a62]` | 1 |  | 7 | 51, 75, 73, 74, 11, 80, 14 | the clerk's character; SETCLERK matches it against the companion `G[0x16ba3e]` (`SETCLERK@0x0`..`0x5c`) and copies it to `G[0x8dc267]`, which the screens use as the voice speaker `G[0x185459]` (`BROTHELMAIN@0x7fe`) |
| `G[0x8f9a94]` | 1 |  | 7 | 3, 3, 7, 7, 6, 6, 3 | the BGM, copied to `G[0x8dc266]` |
| `G[0x8f9ac6]` | 1 |  | 7 | CS051AAG.AGF, CS075AAB.AGF … | the clerk's figure, copied to `G[0x8dc268]` (drawn through `G[0x1853bc]`, `BROTHELFRONT@0x6aa`; ARENASHOP sets `G[0x8dc268]` to 0x446 itself, `ARENASHOP@0x1200`) |
| `G[0x8f9af8]` | 1 |  | 7 | BG013AA, BG016AA, BG016BA, BG019AA, BG002AA … | the background, copied to `G[0x8dc269]` and drawn with `set-texture G[0x8dc269] 0x52` (`GUILD@0x1b2`) |
| `G[0x8f9b2a]` | 5 | 0..4 | 7 | CHE0428.XWM … | five voices, copied to `G[0x8dc26a]`..`G[0x8dc26e]`: 0 and 1 played by BROTHEL, GUILD, STUDIO and TRADE (entering and leaving, as GUILD shows; `STUDIO@0x3e`), 2 after a payment by BROTHELMAIN (`BROTHELMAIN@0x7f7`..`0x8ad`), GUILDREWARD, GUILDSHOP, STUDIOAPPRAISE, STUDIOSHOP (`STUDIOSHOP@0x1459`..`0x150f`), TRADEFACT and TRADESHOP, 3 by BROTHELFRONT; 4 is never read |

SETCLERK (`SETCLERK@0x0`..`0xf7`): when `clerk_slot` `G[0x8f9a61]` is 0 and the companion `G[0x16ba3e]` is set, it
looks through slots 1..9 of the facility for the clerk whose character is the companion; a slot still 0 becomes 1.
It then copies the five arrays into `G[0x8dc266]`..`G[0x8dc26e]`. The screens set the slot first:

- GUILD: 2 when `G[0x3f33]` ≥ 6, else 1 (`GUILD@0x1b`..`0x36`); what `G[0x3f33]` counts is not decoded.
- BROTHEL: the saved `brothel_in_play` `G[0xd60b2]`, and back again after SETCLERK (`BROTHEL@0x20`..`0x36`), so the
  first visit picks the brothel by the companion and later visits keep it.
- STUDIO: 0, so the companion picks it; the slot becomes the shop `G[0x8f196a]` SETSALE loads (`STUDIO@0x20`..`0x2d`).
- TRADE: 0 (`TRADE@0x25`..`0x2a`).

The companion `G[0x16ba3e]` is saved: FIELD sets it from a local (`FIELD@0x5723`), DEBUGTOWN copies `G[0x8f9a81]`
(the studio's first clerk's character) into it (`DEBUGTOWN@0x22e`), and SC1500, SC1800, SC4050 and TITLE clear it.

### QUINIT (quests)

Leader `GS[0x53539]` (the name), capacity 1000. 188 records: the base 187 (ids 1..20, 23..34, 101..115, 201..236,
301..350, 401..412, 501..524, 601..618) and `$2$` 1 (id 41); the other layers write nothing. The arrays run back to
back from `G[0x8eac0a]` to `G[0x8f196a]`, where SETSALE's shop selector follows; the strings from `GS[0x53539]` to
`GS[0x55c49]`, where FCINIT's names follow. Just before them, `quest_cursor` `G[0x8eac09]` is the quest in hand:
CHECKCONTRACT's loop index (`CHECKCONTRACT@0x65`..`0x74`) and the quest DRAWBILL draws; scenes (`SC1100@0x4879` …,
`$2$SC1050@0x3b36` sets 41), QUEST@0xb8d and INFOQU@0xf08 set it.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x53539]` | 1 |  | 188 | 調査『…』 … | the name; a quest without one does not exist (CHECKCONTRACT@0x82) |
| `G[0x8eac0a]` | 1 |  | 188 | 10..6180, 188 distinct | the sort key (`sort-indices-by-key-sum`: QUEST@0x9c5, INFOQU@0xc30, GUILDREWARD@0xcf9) |
| `G[0x8eaff2]` | 1 |  | 61 | 2..162, 16 distinct | the place: a kind 1 defeat counts only in the current place `G[0xa9963]` (BTLMAIN@0x35d9); DRAWBILL names it from `place_full_names` `GS[0x11035 + place]`, else `place_names` `GS[0x110fd + place]` (DRAWBILL@0x9d..0xef) |
| `G[0x8eb3da]` | 1 |  | 136 | 101..617, 121 distinct | the quest that must be reported first (its state bit 3; CHECKCONTRACT@0x11b..0x151) |
| `G[0x8eb7c2]` | 3 | 0 | 92 | 21..9003, 44 distinct | story flags all needed to open it (CHECKCONTRACT@0x152..0x1a9) |
| `G[0x8ec37a]` | 3 |  | 0 |  | story flags that keep it closed (CHECKCONTRACT@0x1ac..0x203); never written |
| `G[0x8ecf32]` | 1 |  | 188 | 1×128, 2×15, 3×33, 4×12 | the kind: 1 討伐 (defeats), 2 納品 (deliveries), 3 調査 and 依頼 (flags only), 4 踏破 (explored floors) |
| `G[0x8ed31a]` | 1 |  | 65 | 47..942, 65 distinct | the target: for kind 1 the enemy unit defeated (BTLMAIN@0x3604); for kind 2 the index into the delivered counts `G[0x8fdad7 + target]` (CHECKCONTRACT@0x2a7), 0 in every kind 2 record |
| `G[0x8ed702]` | 1 |  | 142 | 1..5000, 63 distinct | the count needed (CHECKCONTRACT@0x2e5; GUILDREWARD's bar, GUILDREWARD@0x1174..0x1290) |
| `G[0x8edaea]` | 3 | 0 | 46 | 22..9012, 43 distinct | story flags all needed to achieve it (CHECKCONTRACT@0x2fb..0x352); the only test of the 33 kind 3 quests |
| `G[0x8ee6a2]` | 3 | 0 | 11 | 31, 51, 61, 451, 4366 | story flags any of which sets state bit 1 (CHECKCONTRACT@0x213..0x27e); all 11 are kind 3 |
| `G[0x8ef25a]` | 1 |  | 183 | 75..50000, 51 distinct | the reward in GP (GUILDREWARD@0xaf3..0xb59; DRAWBILL@0x1f8) |
| `G[0x8ef642]` | 8 | 0..3 | 40 | items 81..3303 | the reward items, one of each through ADDINV, or ADDBRING when `G[0xd147]` is 1 (GUILDREWARD@0xb5d..0xbc5; DRAWBILL@0x158..0x1d6) |
| `G[0x8f1582]` | 1 |  | 0 |  | a story flag reporting sets (GUILDREWARD@0xbd9..0xbfc); never written |
| `GS[0x53921]` | 1 |  | 188 | | the client (DRAWBILL@0xf8) |
| `GS[0x53d09]` | 8 | 0..7 | 188 | | the bill's eight lines (DRAWBILL@0x133) |

The state of quest q is `quest_states` `G[0xd7377 + q]` and its progress `quest_progress` `G[0xd775f + q]`, both
saved. Bit 0 is open, bit 1 closed by a story flag, bit 2 achieved, bit 3 reported. CHECKCONTRACT (from FIELD,
GUILDREWARD and MENU) first runs COUNTITEM and counts in a local the floors (踏破, by kind 4's name): the i in 1..199 with
`G[0x28b263 + i]` = 1 (FLINIT2's range) and bit 1 of `G[0xdf2c + i]` (`CHECKCONTRACT@0x0`..`0x5d`). Then, for each
named quest:

- not open: it opens when the earlier quest is reported and the opening flags hold (`@0x11b`..`0x203`);
- open and not reported (state & 9 = 1): bit 1 is cleared and set again if a fail flag holds (`@0x213`..`0x27e`);
- open, not closed, not reported (state & 0xb = 1): bit 2 is cleared, the progress is set (kind 2 from the delivered
  counts, kind 4 from the floors), and bit 2 is set when the progress reaches the count and the flags hold
  (`@0x27f`..`0x352`).

It counts the quests with state & 0xf = 5 (open, achieved, not reported) into `G[0x16cd03]` (saved), which DRAWFRAME
(`@0xfa5`) and DUNGEON (`@0x2908`) draw. Kind 1 progress is BTLMAIN's: each defeat adds 1 to every kind 1 quest whose
map and target match the defeated unit, whatever its state (`BTLMAIN@0x3476`..`0x34df`, `@0x35d4`..`0x3634`).

COUNTITEM (`COUNTITEM@0x0`..`0x11c`) rebuilds the delivered counts `G[0x8fdad7 + item]` [4000] (above the prefix):
the saved `G[0x16ba3f + item]` (items delivered for good) plus the inventory slots marked for delivery (bit 1 of
`G[0xe8aed + slot]`, location `G[0xed90d + slot]` not 100 or 200), and in cell 0 the sum over items whose ITINIT
sub-kind `G[0x86081d + item]` is set: the count every kind 2 quest reads through its target 0. DELIVERY
(`DELIVERY@0x123`..`0x266`) delivers the marked slots: it adds ITINIT's `G[0x8924fd + 3 × item + 2]` to GP, adds 1 to
`G[0x16ba3f + item]`, deletes the slot (a consumable whose sub-kind is 3) or moves it to location 100, and reports the
GP (貢献証).

GUILDREWARD lists the open quests sorted with the unachieved first and the closed or reported last
(`GUILDREWARD@0xc75`..`0xd8f`). A quest with state & 0xf = 5 can be reported (`@0xf27`); reporting
(`@0xa07`..`0xc36`) sets bit 3, pays the GP, the items and the flag, and sets `quest_reported_ever` `G[0xde923 + q]`
to 1, storing it in the shared profile when `G[0x1caa39]` is 0. Its stamps show bits 3, 1 and 2, its icon the kind
(source y 0x467 + 40 × (kind − 1)), and a quest is marked new while `quest_seen` `G[0x16b655 + q]` is 0 and bits 1 and
3 are clear (`@0x1379`); leaving sets the seen flag of every listed quest (`@0x181d`), and QUEST sets it for open
quests (`QUEST@0x1452`). INFO loads `G[0xde923]` from the shared profile and counts it into `G[0x1caa2e]`
(`INFO@0x697`..`0x6c2`); INFOQU lists only those quests, tabbed by kind (`INFOQU@0xc98`..`0xcd1`).

### ARINIT (the arena's matches)

Leader `G[0x8dc271]` (the sort key, each record's first write), capacity 400. 81 records: the base 76 (ids 1..33, the
tournament: two qualifiers and the entrants; 101..125, people; 201..218, monsters) and `$2$` 5 (128..131 and 222); the
other layers write nothing. An id's hundreds are its ARENA page less one: the match of page p that must be won first
is 100 × (p − 1) + value (`ARENAMATCH@0x1113`). The arrays run from `G[0x8dc271]` to `G[0x8e13b0]`; MIINIT's follow.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x52729]` | 1 |  | 81 | 予選第一試合 … | the name |
| `G[0x8dc271]` | 1 |  | 81 | 10..330, 33 distinct | the sort key (ARENAMATCH@0xe80, ARENACAP@0xc98) |
| `G[0x8dc401]` | 1 |  | 48 | 101..222, 45 distinct | the mission group, MIINIT's row: usually the id; 119..124 name 122..127, 125 names 106, 130 and 131 name 128 and 129; 0 for 1..33 (CHECKMISSION@0x5, SHOWMISSION@0x0, ARENAMATCH@0x1bb4) |
| `G[0x8dc591]` | 5 | 0..3 | 55 | 895..993 | the enemy party of each round: BTL copies them to `G[0xbd2af + k]` (BTL@0x4b6), BTLMAIN sets the party through SETPARTY's `G[0x2ffe79]` (BTLMAIN@0x12c, @0x915) |
| `G[0x8dcd61]` | 10 | 0, 2, 4 | 5 | 10..19 | two ARGUE ids a round, column 2k before the round and 2k + 1 after a win: BTL copies them to `G[0x6b17b3 + 2k + j]` (BTL@0x4d4..0x518), BTLMAIN runs ARGUE with `G[0x3df600]` (BTLMAIN@0x311..0x3b7) |
| `G[0x8ddd01]` | 1 |  | 55 | 11 | the battlefield: BTL copies it to `G[0xbd2b4]` (BTL@0x51b), which becomes PAINIT's selector `G[0x2fff2a]` (BTLMAIN@0x432) |
| `G[0x8dde91]` | 1 |  | 48 | 1 | may be fought again: with 0 a won match is hidden (ARENAMATCH@0x10e8..0x1112) |
| `G[0x8de021]` | 1 |  | 48 | 1..13 | the slot group: each group lists one eligible match, chosen by weight (ARENAMATCH@0xe93..0xf3f, @0x126b..0x12cc; ARENACAP likewise) |
| `G[0x8de1b1]` | 1 |  | 48 | 5..100, 11 distinct | the weight of that choice |
| `G[0x8de341]` | 1 |  | 45 | 1..23, 19 distinct | the match of the same page that must be won first (bit 1 of `G[0xd5ed7 + match]`; ARENAMATCH@0x1113) |
| `G[0x8de4d1]` | 1 |  | 0 |  | a level the protagonist's must reach (`G[0x11dee2]`; ARENAMATCH@0x115f); never written |
| `G[0x8de661]`, `G[0x8de7f1]` | 1 |  | 0 |  | a party skill and the level `party_skill_levels` `G[0xe504f + skill]` must reach (ARENAMATCH@0x1175); never written |
| `G[0x8de981]` | 2 | 0, 1 | 4 | 2649..4999 | story flags all needed (ARENAMATCH@0x11b1..0x1208) |
| `G[0x8deca1]` | 2 | 0, 1 | 5 | 2649..6909 | story flags that hide the match (ARENAMATCH@0x120b..0x1262) |
| `G[0x8defc1]` | 3 | 0..2 | 9 | 2630..4998 | scenes: 0 before the battle (BTL@0x34..0x6e), 1 after a win (`G[0xbd2ba]` = 0), 2 otherwise (BTL@0x965..0x9ba); each is put in `G[0x4325]` and played with mode 1 |
| `G[0x8df471]` | 1 |  | 31 | 2..32 | the tournament seat of an entrant (ids 3..33): ARENACAP seats it, `G[0xd6069 + seat − 1]` = the entrant (ARENACAP@0xd9d..0xdb2, @0x1006..0x1036) |
| `G[0x8df601]` | 1 |  | 31 | 50×26, 100×5 | the entrant's strength: 100 always beats an NPC rival, otherwise a draw by weights decides (ARENACAP@0xedb..0xf4c) |
| `G[0x8df791]` | 16 | 0..13 | 36 | ITINIT items | the equipment lent: columns 0..3 swords (1214..1220), 4..7 armour (2115..2121), 8..11 a shield, ring, bracelet and shoes, 12 and 13 a potion (151) (ARENAMATCH@0xc11..0xcb9, ARENACAP@0xa9c..) |
| `G[0x8e1091]` | 1 |  | 48 | 50..1000, 11 distinct | the entry fee in GP: refused when above `G[0xe5049]` (GPが足りません), else subtracted (ARENAMATCH@0xb50..0xc06) |
| `G[0x8e1221]` | 1 |  | 55 | AT001.AGF …, append ids | the picture (ARENAMATCH@0x1502, ARENACAP@0x1741) |

Choosing a match sets `arena_match_in_play` `G[0xd60aa]` (saved) from the screen's `G[0x8dc270]` (ARENAMATCH@0xc07,
ARENACAP@0xa5b) and ARENA sets the arena mode `G[0xd5ed6]` = 1, which BTL tests. The player's three chosen columns of
the loadout go to `G[0xd60ab]`..`G[0xd60ad]` and the toggled columns 12..15 to `G[0xd60ae]`..; BTL sets the player's
own equipment aside (location 200, BTL@0x33a) and gives unit 1 the lent items through ADDBRING, equipping a category
≥ 2 into `G[0x136db5 + 3 + category − 2]` (BTL@0x35f..0x3e6). How the screen groups the three picks is not decoded.

BTL's result `G[0xbd2ba]` is 0 for a win. A win sets bit 1 of `arena_match_states` `G[0xd5ed7 + match]` (saved,
BTL@0x7eb..0x815) and, on pages other than 1, adds 1 to `G[0xd6068]` (saved, BTL@0x807; INIT@0x14 clears it; no
other script reads it). On page 1 BTL adds 1 to the tournament round `G[0xd60a9]` (BTL@0x7e4) and sets bit 6 of
`G[0x6b16ab]` (BTL@0x527..0x535). The tournament (`ARENACAP@0xc63`..`0xfea`) is a 32-seat bracket: `G[0xd6069]` [32]
the entrant of each seat (seat 1 the player) and `G[0xd6089]` [32] the rounds each seat has won, both saved; ARENACAP
plays the bracket out to round `G[0xd60a9]` and the next opponent is `G[0x8dc270]`.

### MIINIT (the arena's missions)

Leader `GS[0x528b9]` (the name), capacity 2800 in rows of 7: id = 7 × group + slot, the group being ARINIT's
`G[0x8dc401]`. 348 records on 54 groups (1..5 and 101..222): the base 327 and `$2$` 21; the other layers write nothing.
Groups 1..5 hold only an unrewarded 基本報酬, and no match names them. The arrays run from `G[0x8e13b1]` to
`G[0x8e56e0]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x528b9]` | 1 |  | 348 | 基本報酬 / 戦闘勝利 / … | the name (CHECKMISSION, SHOWMISSION, ARENAMATCH) |
| `G[0x8e13b1]` | 1 |  | 294 | 15×69, 3×58, 14×55, 2×49, 10×40, 4×22, 7×1; 0 for 54 | the kind, the value tested (below) |
| `G[0x8e1ea1]` † | 1 |  | 1 | 50 | the least value; only group 222 slot 2 |
| `G[0x8e2991]` | 1 |  | 222 | 2..600, 24 distinct | the most value |
| `G[0x8e3481]` | 3 | 0..2 | 343 | 1..20, 15 distinct | the medal reward, c = 0..2, added to `G[0xe504a + c]` and capped at 999 (CHECKMISSION@0x12c..0x14d) |
| `G[0x8e5551 + group]` † | per group |  | 1 | 7019 | a story flag set when all named missions of the group are achieved; only group 106 (CHECKMISSION@0xcb..0x10a) |

† `G[0x8e1ea1]` has one record, too few for the inference to find its stride; it lies on the grid
(`G[0x8e13b1]` + 2800). `G[0x8e5551]` is indexed by group, not by id: 400 cells after the rewards' 21 a group.

The kinds name what CHECKMISSION compares: 0 none (基本報酬), 2 a win (value 0), 3 `G[0x6b17ad]` (行動回数), 4
`G[0x6b17ae]` (特技を使用しない), 5 `G[0x6b17af]`, 6 `G[0x6b17b0]`, 7 100 × `G[0xe504d]` / `G[0xe504e]` (ＨＰ％), 8..13 a
count of the party's units in the battle under conditions (10: all of them, 出撃人数), 14 `G[0x6b17b2]` (被ダメージ),
15 `G[0x6b17b1]` (被弾). CHECKMISSION runs after every arena battle (BTL@0x6b6; `CHECKMISSION@0x0`..`0x3ed`). Kinds
below 2 pay every time; kinds 2 and up are achieved once, a bit in `arena_mission_states` `G[0xe4ad1 + group]` (saved).
Every kind but 1 needs a win, and the value must lie between the least and the most. It keeps the group's bits before
the battle in `G[0x6b2666]` and this battle's in `G[0x6b2667]`, which SHOWMISSION shows (BTL@0x94d).

### PRINIT (the arena's prizes)

Leader `G[0x8e56e1]`, capacity 1000. 109 records: the base 70 (ids 1, 4..9, 12..74), `$1$` 1 (11), `$2$` 33
(75..107), `$3$` 1 (108) and `$4$` 4 (109..112). The arrays run from `G[0x8e56e1]` to `G[0x8e89a8]`; HAINIT's follow.
ARENASHOP reads every array (`ARENASHOP@0xb61`..`0x11ff`).

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x8e56e1]` | 1 |  | 109 | 1 | the prize exists: ARENASHOP lists the records with 1 (label_c79, @0xc79..0xcd0); with 2 it would sort by `G[0x899647]` instead (@0xcf2..0xd52), but no record has 2 |
| `G[0x8e5ac9]` | 1 |  | 109 | items 24..3606 | the item, one per purchase through ADDINV or ADDBRING (@0x118c..0x11bb); sorted by ITINIT's `G[0x85d93d + item]` |
| `G[0x8e5eb1]` | 1 |  | 35 | 1×28, 5×7 | how many times it can be bought: the cart refuses it when `G[0xe4c61 + prize]` has reached it (@0xb89..0xbc2) |
| `G[0x8e6299]` | 1 |  | 83 | 1×35, 2×48; 0 in 26 | the medal it costs, c of `G[0xe504a + c]` |
| `G[0x8e6681]` | 1 |  | 109 | 1..100, 13 distinct | the price in that medal (@0xbcb..0xc46) |
| `G[0x8e6a69]` | 1 |  | 29 | 10..70 | a level the protagonist must have reached (`G[0x11dee2]`, @0xfef) |
| `G[0x8e6e51]` | 1 |  | 0 |  | must be at most the tournament round `G[0xd60a9]` + 2; never written |
| `G[0x8e7239]` | 1 |  | 14 | skills 101..120 | a party skill, an index of `party_skill_levels` `G[0xe504f]` (@0x1041) |
| `G[0x8e7621]` | 1 |  | 14 | 5 | the level it must reach |
| `G[0x8e7a09]` | 2 | 0 | 31 | 1093..5006 | story flags all needed |
| `G[0x8e81d9]` | 2 | 0 | 8 | 9025..9091 | story flags that hide the prize |

A prize is listed (label_f85, @0xf85..0x1110) at once when its bought count `G[0xe4c61 + prize]` is not 0; for a
consumable of ITINIT sub-kind 1 that count is first replaced by ADDITEM's per-item count `G[0x11bf3d + item]`
(@0xf96..0xfce). Otherwise the level, the round, the party skill level and the flags must hold. Checkout refuses
the cart when any medal's total exceeds `G[0xe504a + c]` (メダルが足りません, @0xa08..0xa53); otherwise it subtracts the
three totals (@0x1121..0x1152), gives each prize's item and adds 1 to its bought count (@0x11be..0x11cc).

`G[0xe504f]` is `party_skill_levels`, which CALCCLAN clears and fills from the joined characters' skill levels
(`CALCCLAN@0x0`, `@0xdd`..`0x1df`), below the prefix; entries 101..120 are SKINIT's weapon masteries ("SKINIT
(skill families)").

### SHINIT (the studio's wares, on demand)

SHINIT sits in slot 0 of the shop chain `G[0x903a5a]` and `$1$` to `$4$SHINIT` in slots 1 to 4. STUDIO walks it
through SETSALE once per visit, after SETCLERK, with the clerk slot as the shop (`STUDIO@0x25`..`0x2d`). SETSALE clears
the ten arrays (`SETSALE@0x0`..`0x50`), returns when the shop `studio_shop_in_play` `G[0x8f196a]` is 0 (`@0x55`), and
calls every nonzero slot (`@0x63`..`0x98`): it does not test `G[0x903899]`, so all
five layers run. The layers add wares and override none.

| layer | shop 1 (`@0x0`..`0xa09`) | shop 2 (`@0xa0c`..`0xc40`) |
|---|---|---|
| SHINIT | 86 wares, slots 1..119 | 22 wares, slots 21..42 |
| `$1$SHINIT` | 6 wares, slots 131..136 | 4 wares, slots 43..46 |
| `$2$SHINIT` | (bare exit) | |
| `$3$SHINIT` |  | 1 ware, slot 47 |
| `$4$SHINIT` |  | 1 ware, slot 48 |

Each branch writes its slots straight; nothing is written below the saved prefix. The arrays, by slot (capacity 1000):

| cells | shop 1 | shop 2 | holds |
|---|---|---|---|
| `G[0x8f196c + slot]` | 92 items | 28 items | the item sold (STUDIOSHOP@0xdab, @0x15bc) |
| `G[0x8f1d54 + slot]` | 1..10 | 1..5 | the stock: the ware is not listed once the sold count `G[0xe3b2d + 1000 × shop + slot]` reaches it (STUDIOSHOP@0x1279..0x1292) |
| `G[0x8f213c + slot]` | 1..10 | 2..10 | the restocking interval in days (SETSALE@0xf7..0x121) |
| `G[0x8f2524 + slot]` | 10..100 | 10..100 | the chance in % that an interval restocks one (SETSALE@0x15c..0x18c) |
| `G[0x8f290c + 2 × slot + k]` | 30 records, the same in both sets | 12 records, set 0 only | a character who must have joined (bit 0 of `G[0x11de7d + character]`; STUDIOSHOP@0x12b7..0x12f5) |
| `G[0x8f30dc]`, `G[0x8f38ac]` [2] | | | a party skill and the level `party_skill_levels` `G[0xe504f + skill]` must reach (STUDIOSHOP@0x12f6..0x1338); never written |
| `G[0x8f407c + 6 × slot + 3k + j]` | 64 records, the same in both sets in 63 | 21 records, the same in both sets in 18 | story flags all needed (STUDIOSHOP@0x1339..0x13ac) |
| `G[0x8f57ec + 6 × slot + 3k + j]` | 1 record | | story flags that bar the ware (STUDIOSHOP@0x13af..0x1422) |
| `G[0x8f6f5c + slot]` | 4 records, 7007..7010 | | a story flag set when the ware is bought (STUDIOSHOP@0x1619..0x163c) |

STUDIOSHOP tests each ware (`@0x1279`..`0x1440`): no stock left ends the test; then condition set k = 0, 1 (a
character, the party skill level, three needed flags, three barring flags) sets bit k when it holds, and stops at the
first set that fails; bit 2 follows both. A ware with bit 0 is listed (`@0xfb0`); one with all three bits can be bought
(`@0xd86`..`0xdaa`). Buying (`@0x1516`..`0x1641`) takes the cart's total from GP, gives each item through ADDINV or
ADDBRING, adds the count to the sold count and sets the ware's flag. Shop 1 names the same character in both sets,
shop 2 only in set 0; both shops mostly write the same flags into both.

SETSALE restocks after the walk (`SETSALE@0x9b`..`0x196`): it takes the days since the shop's last visit,
`G[0xe3743]` − `G[0xe4acd + shop]`, and stamps the visit; for each ware sold out at least once with an interval, it
tries days / interval times to take one off the sold count with the ware's chance. The day counter `G[0xe3743]` is
saved; STAY adds 1 to it (`STAY@0x185`).

### GMINIT (魔王石, the gems)

Leader `GS[0x5119b]` (the place), capacity 1000. 133 records: the base 100 (ids 1..100), `$1$` 5 (101..105), `$2$` 26
(106..131) and `$4$` 2 (132..133); `$3$GMINIT` writes nothing. The arrays run from `G[0x8db111]` to `G[0x8dbcc8]`, just
after the stone in hand for ADDGEM, `gem_in_play` `G[0x8db110]`; the strings from `GS[0x5119b]` to `GS[0x52522]`.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x5119b]` | 1 |  | 133 | 東ウストーヌ渓谷 … | the place (INFOGM@0xd51, @0x1069) |
| `G[0x8db111]` | 1 |  | 133 | 10..1330 | the sort key (INFOGM@0xb44) |
| `G[0x8db4f9]` | 1 |  | 133 | 2 | the stone exists: INFOGM lists (INFOGM@0xb76) and COUNTGEM counts (COUNTGEM@0x28) the records above 0; the value 2 itself is not decoded |
| `G[0x8db8e1]` | 1 |  | 133 | 1×83, 2×20, 3×11, 4×3, 5×16 | INFOGM draws that many marks (INFOGM@0xe0e..0xe53); what they rate is not decoded |
| `GS[0x51583]` | 4 | 0, 1 | 133 | hint text | how the stone is found, up to four lines (INFOGM@0xdd0) |

Map events test `gem_found` `G[0xe5c0d + gem]` (`MPEV016@0x335` …), name the stone in `G[0x8db110]` and call ADDGEM
(`MPEV012@0x94` …); DEBUGTOWN and DEBUGFIELD give stones too. ADDGEM sets `G[0x1d187d]` to 1 for a new stone,
sets `G[0xe5c0d + gem]` and runs COUNTGEM (`ADDGEM@0x0`..`0x3e`). COUNTGEM (`COUNTGEM@0x0`..`0xf0`) counts the found
stones of existing records into `G[0xe5c0c]`, adds to the stones spent in scenes `G[0x16c9df]` the cost of every
bought fact into `G[0xe5c0b]`, and puts the difference, clamped to 0..999, in `gems_in_hand` `G[0xe5c0a]`. Scenes spend
stones by adding to `G[0x16c9df]` (`SC0220@0x556c`, `SC4850@0x69d4` …), and very many scenes copy `G[0xe5c0a]` into a
local; READY tests the found count above 4 (`READY@0x8a`). INFOGM marks a found stone new while `gem_seen`
`G[0xe1beb + gem]` is 0 (`INFOGM@0x10ad`) and sets it for the listed stones on leaving (`INFOGM@0x15e7`).

### FCINIT (trade facts)

Leader `G[0x8f7345]` (the sort key, each record's first write), capacity 1000. 82 records: the base 55 (ids 3..5,
11..14, 101..102, 111..113, 121..123, 131..133, 141..143, 151..153, 201..205, 401..405, 601..615, 618, 621, 626,
701..702, 708), `$1$` 4 (622..625), `$2$` 21 (6, 103, 114, 124, 134, 144, 154, 206, 207, 406, 407, 627..636) and `$4$`
2 (637, 638); `$3$FCINIT` writes nothing. The arrays run from `G[0x8f7345]` (after SHINIT's last array) to
`G[0x8f966c]`; TRADE's snapshot `G[0x8f966d]` [1000] and CALCFACT's results `G[0x8f9a56]`..`G[0x8f9a5f]` follow, then
CKINIT's selectors.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `G[0x8f7345]` | 1 |  | 82 | 30..7080 | the sort key (`sort-indices-by-key-sum`: TRADEFACT@0xa79, TRADESHOP@0xce5) |
| `GS[0x55c49]` | 1 |  | 82 | 獲得経験値『１．２倍』 … | the name; kind 2 facts take the item's name |
| `G[0x8f772d]` | 1 |  | 82 | 1×69, 2×5, 3×5, 4..6 | the cost in 魔王石: refused above `G[0xe5c0a]` (魔王石が足りません, TRADEFACT@0x840, TRADESHOP@0xa86); COUNTGEM sums it over bought facts (COUNTGEM@0xaa) |
| `G[0x8f7b15]` | 1 |  | 39 | 3..406 | the fact that must be bought first (bit 1 of its state; CHECKFACT@0x55..0x84) |
| `G[0x8f7efd]` | 1 |  | 82 | 1×8, 2×37, 3×23, 4×7, 5×7 | the kind: 1 a fixed bonus, 2 an item, 3 a storage box, 4 the level cap, 5 the carried-items limit; 0 is no fact (CHECKFACT@0x1d) |
| `G[0x8f82e5]` | 1 |  | 60 | 1..6; items | kind 3 the box 1..6; kind 2 the item (TRADESHOP@0x1044) |
| `G[0x8f86cd]` | 1 |  | 74 | 1×37, 10×26, 20×6, 30×5 | kind 2 how many; kinds 3..5 the amount added (CALCFACT@0x17f, @0x1a5, @0x1d0) |
| `G[0x8f8ab5]` | 2 | 0, 1 | 78 | 551, 8910, 9005 …; 4952..8909 | story flags all needed to open it (CHECKFACT@0xa9..0xe2) |
| `G[0x8f9285]` | 1 |  | 45 | TB001.AGF..TB401.AGF | the picture of a bonus (TRADEFACT@0x1269) |

The state of fact f is `trade_fact_states` `G[0xe5822 + f]` (saved): bit 0 open, bit 1 bought. CHECKFACT (from
TRADE, TRADEFACT and TRADESHOP; `CHECKFACT@0x0`..`0xf2`) opens every fact of a nonzero kind whose earlier fact is
bought and whose flags hold. TRADEFACT lists the open facts of kinds other than 2 (`TRADEFACT@0xaab`..`0xafd`),
TRADESHOP those of kind 2 (`TRADESHOP@0xd17`..`0xd41`). TRADE copies the states into `G[0x8f966d]` on entry
(`TRADE@0x1b`), and TRADEFACT marks the facts that were not open then (`TRADEFACT@0x1563`..`0x158d`). Buying sets bit 1,
then CHECKFACT, COUNTGEM and (TRADEFACT) CALCFACT, CALCREVISE and CALCCLAN run (`TRADEFACT@0xd32`..`0xd79`); TRADESHOP
gives the item through ADDINV or ADDBRING first (`TRADESHOP@0x1044`..`0x10a6`).

CALCFACT (from GAMESTART, INIT2 and TRADEFACT; `CALCFACT@0x0`..`0x1e6`) turns the bought facts into cells above the
prefix, rebuilt on every boot and load:

- `G[0x8f9a56]`, the EXP rate in tenths: 20, 15 or 12 when fact 5, 4 or 3 is bought (open and bought), else 10;
  RESULT multiplies by it (`RESULT@0xbb4`). Fact 6 (『３倍』, `$2$`) is not tested, and no script reads its state.
- `G[0x8f9a5d]`, the skill level cap: 9, 8, 7 or 6 for fact 14, 13, 12 or 11, else 5 (CALCREVISE@0x733, CASTSKILL,
  CALCCLAN@0x18a).
- `G[0x8f9a57 + box − 1]` [6], the storage boxes' sizes: 30, 0, 0, 0, 0, 0 from the inline array CALCFACT copies
  (`@0xd5`, count 6), plus the amount of each bought kind 3 fact (`@0x132`..`0x18d`); STORAGEBRING and STORAGEINV
  refuse a box that is full (`STORAGEINV@0x12df`..`0x1303`).
- `G[0x8f9a5e]`, the level cap: 50 plus each kind 4 amount (`@0x190`..`0x1b8`); ADDEXP, DRAWSTATUS, USEITEM and
  SELCH2 cap at it (`ADDEXP@0x8`..`0x38`).
- `G[0x8f9a5f]`: 0 plus each kind 5 amount (`@0x1bb`..`0x1de`); CALCCLAN starts the saved `G[0xe5437]` from it
  (`CALCCLAN@0xa`), which BTLMAIN compares with `G[0x1cca4f]` (`BTLMAIN@0x115b`): by the facts' names, the carried-items
  limit.

MP017 tests the states of the facts that open boxes 2 to 6 (`MP017@0x4af`..`0x637`).

### HAINIT (the brothel)

Leader `GS[0x533a9]` (the name), capacity 400. Base only; its layers write nothing. 11 records: ids 1..8 (the first
brothel) and 101..103 (the second); a record's id is 100 × (brothel − 1) + entry, the brothel being
`brothel_in_play` `G[0xd60b2]` (`BROTHELMAIN@0x8ba`..`0x92a`). The arrays run from `G[0x8e89a9]` (after PRINIT's last)
to `G[0x8eac08]`, and QUINIT's quest cursor follows.

| array | cells per id | columns written | ids | values | holds |
|---|---|---|---|---|---|
| `GS[0x533a9]` | 1 |  | 11 | names | the name |
| `G[0x8e89a9]` | 5 |  | 0 |  | ids whose `G[0xd63d4 + id]` must be nonzero (BROTHELMAIN@0x992..0x9eb); never written |
| `G[0x8e9179]` | 3 | 0..2 | 8 | 51..9035 | story flags all needed (BROTHELMAIN@0x9ef..0xa46) |
| `G[0x8e9629]` † | 3 | 0 | 1 | 6919 | story flags that hide the girl (BROTHELMAIN@0xa49..0xaa0) |
| `G[0x8e9ad9]` | 1 |  | 4 | 2000, 3000, 5000, 10000 | the price in GP: refused above `G[0xe5049]` (GPが足りません), else subtracted (BROTHELMAIN@0x72d..0x7e0) |
| `G[0x8e9c69]` | 4 | 0, 3 | 11 | column 0: 1; column 3: 1, 2, 5 | visit counts: column k = 0..2 is the visit that plays scene k; column 3 the visits charged (BROTHELMAIN@0x70d, @0xe48..0xedc) |
| `G[0x8ea2a9]` | 4 | 0, 3 | 11 | 6900..6918 | scene numbers: column k for the visit column k names, column 3 otherwise (BROTHELMAIN@0xedf..0xf1e) |
| `G[0x8ea8e9]` | 1 |  | 4 | 7015, 7032, 7033, 7044 | a story flag set once the visits exceed column 3 (BROTHELMAIN@0xe68..0xe8b) |
| `G[0x8eaa79]` | 1 |  | 11 | HA001.AGF..HA011.AGF | the picture; a record without one is not listed (BROTHELMAIN@0x8ff, @0xb16..0xb55) |

† `G[0x8e9629]` has one record (id 101), too few for the inference; it lies on the grid (`G[0x8e9179]` + 1200).

BROTHELMAIN lists the brothel's entries with a picture whose tests hold, eight to a page. Choosing one
(`BROTHELMAIN@0x6f3`..`0x7e3`) charges the price while `brothel_visits` `G[0xd6244 + id]` (saved) is at most column 3
(the price shown is 0 after that, `@0xba8`..`0xbd7`). The visit (`@0xe2c`..`0xf1e`) adds 1 to the count, sets the flag
once the count exceeds column 3, picks the scene column whose count matches (column 3 when none does) and plays it:
`G[0x4325]` = the scene, `G[0x7b15]` = 0, mode `G[0x0]` = 1 and `G[0x1]` = 7 (BROTHEL's mode number), keeping the old
mode in `G[0x2]`; the page `G[0xd60b3]` returns to 0 (`@0xf31`). The four records with a price charge 5, 5, 2 and 1
visits.

### What is saved

None of the nine tables is saved: their arrays and strings lie above the saved prefix, and INIT2 rebuilds the boot
tables on every boot and load; SHINIT is rebuilt on each studio visit and writes nothing below the prefix. The cells
filled from them are not saved either: the clerk's copies `G[0x8dc266]`..`G[0x8dc26e]`, the selectors `G[0x8f9a60]`,
`G[0x8f9a61]` and `G[0x8f196a]`, the quest cursor `G[0x8eac09]`, the stone in hand for ADDGEM `G[0x8db110]`, the
delivered counts `G[0x8fdad7]`, TRADE's snapshot `G[0x8f966d]`, CALCFACT's results `G[0x8f9a56]`..`G[0x8f9a5f]` and the
mission bits of the last battle `G[0x6b2666]`, `G[0x6b2667]`.

Saved, fed by these tables (all below `G[0x1853a5]`):

| cells | holds | written by | read by |
|---|---|---|---|
| `G[0xe5049]` | GP | GUILDREWARD, DELIVERY, ARENAMATCH, BROTHELMAIN, STUDIOSHOP, STUDIOAPPRAISE, GUILDSHOP | every price test |
| `G[0xe504a]` [3] | the arena's medals, capped at 999 | CHECKMISSION, ARENASHOP | ARENASHOP, ARENAFRONT |
| `G[0xd7374]`, `G[0xd7375]`, `G[0xd7376]`, `G[0xd6067]`, `G[0xd60b3]` | the page of GUILD, STUDIO, TRADE, ARENA and BROTHEL | the screens | the facilities' dispatch |
| `G[0x16ba3e]` | the companion who picks the clerk | FIELD@0x5723, DEBUGTOWN; cleared by SC1500, SC1800, SC4050, TITLE | SETCLERK |
| `G[0xd7377]` [1000] | quest states (bits: open, closed, achieved, reported) | CHECKCONTRACT, GUILDREWARD | GUILDREWARD, QUEST, DRAWBILL |
| `G[0xd775f]` [1000] | quest progress | CHECKCONTRACT, BTLMAIN | CHECKCONTRACT, GUILDREWARD |
| `G[0x16b655]` [1000] | quests seen | GUILDREWARD@0x181d, QUEST@0x1452 | GUILDREWARD@0x1379 |
| `G[0x16cd03]` | quests ready to report | CHECKCONTRACT | DRAWFRAME, DUNGEON |
| `G[0x16ba3f]` [4000] | items delivered for good | DELIVERY | COUNTITEM |
| `G[0xde923]` [1000] | quests reported in any playthrough (also shared) | GUILDREWARD | INFO, INFOQU |
| `G[0xd5ed7]` [400] | arena match states (bit 1 won) | BTL | ARENAMATCH, ARENACAP |
| `G[0xd6068]` | arena wins outside the tournament | BTL@0x807, INIT@0x14 | none |
| `G[0xd6069]` [32], `G[0xd6089]` [32], `G[0xd60a9]` | the tournament's seats, rounds won by seat, the round reached | ARENACAP, BTL | ARENACAP, PRINIT's test |
| `G[0xd60aa]`, `G[0xd60ab]` [7] | the match in play and the loadout picked | ARENAMATCH, ARENACAP | BTL |
| `G[0xe4ad1]` [400] | missions achieved, a bit per slot, by group | CHECKMISSION | CHECKMISSION, ARENAMATCH |
| `G[0xe4c61]` [1000] | arena prizes bought | ARENASHOP | ARENASHOP |
| `G[0xe3b2d]` [4][1000] | the studio's sold counts by shop and slot | STUDIOSHOP, SETSALE | STUDIOSHOP, SETSALE |
| `G[0xe4acd]` [4], `G[0xe3743]` | the day of each shop's last visit; the day counter | SETSALE; STAY@0x185 | SETSALE |
| `G[0xe5822]` [1000] | trade fact states (bit 0 open, bit 1 bought) (also shared) | CHECKFACT, TRADEFACT, TRADESHOP | CALCFACT, COUNTGEM, MP017 |
| `G[0xe5c0d]` [1000], `G[0xe1beb]` [1000] | 魔王石 found; seen in INFOGM (also shared) | ADDGEM; INFOGM | COUNTGEM, INFOGM, map events, OBJACT, SETMAZE |
| `G[0x16c9df]` | 魔王石 spent in scenes | SC0220, SC4850 | COUNTGEM, INFOGM |
| `G[0xe5c0a]`, `G[0xe5c0b]`, `G[0xe5c0c]` | 魔王石 in hand, spent in all, found | COUNTGEM | scenes, TRADEFACT, TRADESHOP, DRAWFRAME, BTLMAIN, READY |
| `G[0xd60b2]`, `G[0xd6244]` [400] | the brothel in play; visits by girl | BROTHEL, FIELD@0x55aa, SC1800, TITLE; BROTHELMAIN | BROTHELMAIN |
| `G[0xe5437]` | from CALCFACT's carried-items bonus (rebuilt by CALCCLAN) | CALCCLAN | BTLMAIN, DRAWFRAME |

Some of these are derived and recomputed: COUNTGEM rewrites the three stone counts after each find, purchase or
spending scene, and CHECKCONTRACT rewrites the quest states and progress whenever FIELD, GUILDREWARD or MENU calls it.

Kept in the shared profile across playthroughs: GAMECLEAR stores the stones spent `G[0xe5c0b]`
(`store-shared-profile-int`, `GAMECLEAR@0x1742`) and, through op 0x361 with a count of 1000, `G[0xe5c0d]`, `G[0xe1beb]`
and `G[0xe5822]` (`@0x1745`, `@0x1784`, `@0x17c3`). When `G[0xc93c]` is set (`GAMESTART@0xafa`), GAMESTART loads them
for every stone and fact that exists and reruns COUNTGEM and CALCFACT (`GAMESTART@0xf08`..`0xf88`): stones found and
facts bought carry into the next game. GUILDREWARD stores `G[0xde923 + q]` (`@0xa07`..`0xc36`) and STUDIOAPPRAISE
`G[0xdd1b3 + item]` (`STUDIOAPPRAISE@0x1193`..`0x11a6`) when `G[0x1caa39]` is 0; INFOQU loads `G[0xe141b + q]`.

## What is not decoded

**Boot**

- The cells the boot's tables above mark "Not decoded": `G[0x1783]`, INITCHARM's `G[0x1798]` … +8, the pad's and the
  stick's cells, and INIT's `G[0xd147]`, `G[0xd6068]` (counted by BTL and cleared, read by no other script) and
  `G[0xd60a9]`.
- `G[0x1d2516]` .. `G[0x1d2518]`, the offsets the field's drawings take (`DRAWCH@0xce`, `DRAWSNEAK@0x8f`).

**Scenes, extras and progression**

- **The scene queue** `G[0x5405]` [10000], `G[0x7b15]`, `G[0x7b16]`: SYSTEM4 reads it, but no script writes an entry
  and the count is only cleared; it looks vestigial. **`G[0x4379]`** skips the scene pass's screen setup
  (`SYSTEM4@0x35b`) and its release (`@0x5a5`), but every write of it is 0 (a write through a pointer would be missed).
- **`G[0x1caa39]`** blocks the seen flags and the speakers' marks. TITLE sets it (`TITLE@0x88c`), and GAMESTART sets it
  around the carry-over's joins (`GAMESTART@0xfb6`, cleared at `@0x101b`); its other readers are not traced.
- **`system_base_mode`** `G[0x2]` is a copy of `G[0x0]` written by many scene and map scripts, FIELD and GAMESTART; no
  reader was found.
- **The scene markers.** FIELD takes the markers' rows and columns from `G[0x701e0 + i]` and `G[0x70244 + i]`, the
  mobs on the map (`field_mob_rows`, `field_mob_columns`, "MBINIT and MSINIT (mobs)"), and `scjump_marker_grid` is keyed
  100 × row + column, as MBINIT's appearances are: a context-4 rule reads as putting a scene on a mob. Not checked in
  play. `scene_marker_overrides` `G[0x191b12]` is read by FIELD (`FIELD@0x4fbd`) and written by no script.
- **`scene_offer_contexts`** `G[0x187ed2]` has no reader, and 21 of 488 pairs of a rule and its scene disagree with the
  offering rule's context. **464 SCINIT scenes** are offered by no rule; the map events start them by writing
  `G[0x4325]` (`MPEV312@0x3dc`..`0x401`), and which event starts which is not listed.
- **SNINIT's values** and **ops `0x35c` and `0x35d`.** Column 1 is always column 2 + column 3, and column 0 is never
  written. [The opcode registry](../vm-map/opcodes.toml) has both ops as compatibility stubs, and INIT2 and 234 scripts
  call them.
- **`profile_unlock_marks`** cells 1 to 4: INFO reads only cell 0. **BIINIT's unlock** `G[0xded0b + id]`: INFOBA loads
  it from the shared profile, and no script writes it by its address.
- **FAINIT's state bits 1 and 2**: INFOFA draws a stamp for each; which means done and which failed is not decoded.
- **OPINIT1**: `option_item_gauge_styles` 1 to 4, and the control kinds 1 to 6 beyond 4 and 6 stepping a value.
- **GSINIT**: which bit of `G[0xc93c]` and `G[0xc93d]` each setting uses (GAMESTART's local `0x407`).
- **TUMES**: bit 1 of `G[0x1d243b]` (a last page, perhaps), and the picture `G[0x18545a]` it draws.

**People: units, speakers, voices, classes and parties**

- **EBINIT**: `G[0x6d2117]` (1 for every unit with stats, read by no script); `G[0x7cb177]` (2 to 30, into the battle
  slot's `G[0x6b6567]` and a character's `G[0xbd322]`, `SETEN@0x366`); `G[0x7cec0f]` (6 to 30 for the joinables, which
  CALCREVISE caps at 60 in `G[0xbd642]` with `G[0x11e3f5]`; the item, storage and shop screens read the sum, so a
  carrying capacity, perhaps); what `unit_armor_types` 1 to 8 are; the situations of most of `unit_voices`' 31
  columns; and which of the two footprint arrays is the screen's width.
- **`clothes_scene_flags`** (NKINIT reads it for the clothes worn; low), **`character_logic_switches`** bit 0 (a switch
  between the logic rows and the player's commands, as read; medium), and **`G[0x137071]`** [100], per-character state
  GAMESTART carries over (`GAMESTART@0xcd8`) and FELLOWSKILL, CALCCLAN, DRAWSKILLLIST and SETCHPARAM read.
- **Battle units**: RTN's providers 10, 15, 62 and 71, which no GAINIT logic names; the card-class bits RTN takes from
  CDINIT's `G[0x8b5780]` and `G[0x8b6720]`; who advances the turn count `G[0x6d05cf]` and who clears the step uses
  `G[0x6cf247]`; what fills SELACT's card list `G[0x6b15d6]` and where a unit's six cards `G[0x6b6a7b]` come from; a
  formation cell's bit 0x200 alone; what `party_slot_links` does in battle; PAINIT's entry cells `G[0x6b201f]` and
  `G[0x6b214b]`, and which side `G[0x6b584b]` and `G[0x6b584c]` count; FSINIT's `G[0x6d10a0]`.
- Whether a new game zeroes a character's logic rows after the last row its LOINIT branch writes.

**Items, skills, cards and the battle**

- **ITINIT**: `G[0x8617bd]` (GAMESTART alone), `G[0x8636fd]` (unread), `G[0x8694bd]` (a wearer rule), `G[0x86e2dd]`
  (the arena's), `G[0x875fdd]` (added to a unit's `G[0xbd322]`), the four crafting arrays `G[0x88e67d]`, `G[0x88f61d]`,
  `G[0x8905bd]` and `G[0x89155d]` (CASTARM, SETMATLIST), and which price each of `G[0x8924fd]`'s three columns is.
- **SKINIT**: `G[0x899a2f]` (1 throughout), `G[0x89a5e7]` (unread), `G[0x89a9cf]` (CALCCLAN's), `G[0x8b400f]`'s values,
  and what `G[0x89d8af]`'s value means for most families.
- **CDINIT**: `G[0x8b6720]`'s values (SETBOUND branches on 1, 2, 3 …), `G[0x8b5f50]`, `G[0x8d99a0]`, the sign of the
  wait `G[0x8b76c0]` (−3 to 120), and which picture each of the four picture arrays is.
- **AFINIT**: `G[0x8dc1e0]` (a number per race), the crafting grid `G[0x8dc04f]`, and the nine entries
  `GS[0x526b6]` .. and `G[0x8dc1f4]` .. (values 5 to 13) FIELD reads (`FIELD@0x5a8a`, `@0x6573`), which neither the
  battle's part nor the town's decodes.
- **The chains**: BTANINIT's `G[0x6b49b6]` (written, unread), `G[0x6b49c2]` (ANIME branches on it) and `G[0x6b49d6]`
  (read, never written); BFANINIT's `G[0x6b5023]` (unread); DUINIT's `G[0x6b16ab]` bits and `G[0x6b16a3]` ..
  `G[0x6b16aa]` (a condition BTLMAIN tests, `BTLMAIN@0x26a0`..`0x2762`); AGINIT's `G[0x3df605]`, `G[0x3df607]` and
  `G[0x3df609]`; the SS hooks' rules family by family, of which only the outline is written.
- **EEINIT**: what FIELD's local `0x57a` counts.
- **Picture ids with a high byte** (`0x1000000` and up) in CDINIT, ITINIT, SYINIT and BTANINIT read like the packed
  append and index ids the call-script ids use; they are not resolved against the asset index.

**The labyrinths and the town map**

- **FLINIT2**: place kinds 1 and 2 (3 is a generated maze), `place_contract_flags`, and the overview's layout fields.
- **MPINIT**: `map_overview_modes`, `map_labyrinth_flags` beyond the dug items, the raw picture's scales, the overlay
  factors, the effect and model modes and values, and `map_widths` and `map_heights`, which no script reads.
- **OBINIT**: the three animation values (which argument of op `0x231` each is) and the effect's frames and values;
  categories 1 and 4 are never enabled, so DUNGEON never marks their objects.
- **FLINIT**: types 3 (RECOVER) and 4 (a message and a key item) are OBJACT cases no FLINIT layer writes.
- **LAINIT**: `land_draw_flags` and `land_special_flags` (land 91 only); `land_enemy_blocked` goes whole to AGERC's
  `_SetLandEnMvLimit` with a count of 1000 (`FIELD@0x2ebd`) though LAINIT's arrays lie 200 apart, which a decompile of
  the export would settle.
- **MBINIT**: the frame counts, offsets, facings, actions and their values, the dungeon marks, and the speech modes
  beyond "set where a line is".
- **COINIT**: what the W and R sprite sets (CPW, CPR) are.
- **Saved state**: `field_mode` beyond ALLMAP's 1 and 2, `place_flags` `G[0xa9966]`, what `gem_gate_states`'s values
  mean, the maze's exit cells `G[0xa89bc]` and `G[0xa89bf]`, and who writes `field_object_offset_x` and `_y`.
- Seven arrays scripts read are written by no table nor any other script, so they are 0: the minimap's origin and
  piece positions (`G[0x28cdbb]`, `G[0x28e07b]`, `G[0x28ffbb]`), `G[0x29833b]`, `G[0x428e38]` and
  `world_area_forbidding_flags` `G[0x8fa138]` among them.

**The town: quests, the arena, trade, the brothel and the shops**

- **Quests**: state bit 1 (set when a fail flag holds; failed, expired or withdrawn); whether ITINIT's sub-kind
  `G[0x86081d]`, which every kind 2 quest's target 0 sums over, marks a deliverable; what kind 4's `G[0x28b263 + i]`
  counts (floors, by the kind's name 踏破); INFOQU's `G[0xe141b + q]` and its tabs by kind; GUILD's `G[0x3f33]`.
- **The arena**: `G[0x8de4d1]` (a level) and the skill conditions of ARINIT, read and never written; how ARENAMATCH
  groups the three loadout picks into `G[0xd60ab]` .. `G[0xd60ad]`; the tournament's simulated rounds (ARENACAP); the
  mission kinds 5, 6, 8, 9, 11, 12 and 13, which no record uses; PRINIT's kind 2 and round `G[0x8e6e51]`.
- **Trade**: fact 6 (`$2$FCINIT`), which CALCFACT does not test and whose state no script reads; what
  `trade_fact_carry_bonus` does through `G[0xe5437]`, which BTLMAIN compares with `G[0x1cca4f]`; what MP017 does with
  the box facts.
- **The shops and the brothel**: where a studio ware's price comes from (STUDIOSHOP's cart total); GMINIT's
  `G[0x8db4f9]` (2 everywhere) and `G[0x8db8e1]` (a count of marks INFOGM draws); HAINIT's requirement `G[0x8e89a9]`,
  never written, and what `G[0xd63d4]` holds.
- **Op `0x361`** (`GAMECLEAR@0x1745` and others, a count of 1000 after a cell) reads as storing an array in the shared
  profile, beside `store-shared-profile-int`; GAMESTART loads the same cells one at a time.

**Cross-part references not declared.** `encounter_formations` and `battle_wave_formations` name ESINIT's formations
and `encounter_packs` and `battle_pack` PAINIT's packs, which are scopes' selectors, not tables; so do `quest_targets`
(kind 1's enemy units) and `arena_match_parties`. `unit_races` names AFINIT's races, for which no table is declared.
`floor_object_params` names an item, a DIINIT row or an ENINIT group by the slot's type, and `map_encounter_groups`
an ENINIT group. BGM, sounds and `.X` models are resources, not tables. No `[table.refs]` are given for them.

**Waiting for the executed image.** The layouts above come from the static image ("Tooling"). `init_image.py --game
fuukan`, then `init_layout.py --game fuukan --markdown`, would check them, in particular the cells written through
local pointers (FOINIT's 123 boost cells, SKINIT's level rows `G[0x8a1eff]`), the record counts per layer, and that no
fragment changes a cell an earlier layer wrote. A run of CALCFACT would confirm `trade_fact_box_sizes`' start, which
was read from its inline array by hand. The on-demand tables are in no boot image: their outputs need a walk of the
chain with a chosen selector (SETSALE for shops 1 and 2, SETPARTY for a formation), for example in the port driven to
the screen.
